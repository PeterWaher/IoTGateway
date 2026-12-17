using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Console;

namespace Waher.Content.Asn1.Test
{
	[TestClass]
	public class CSharpTests
	{
		public class CSharpResults
		{
			public string CSharp;
			public byte[] Dll;
			public byte[] Pdb;
			public CSharpExportSettings Settings;
			public Dictionary<string, string> Code;
		}

		/// <summary>
		/// Generated code is compiled using C# 7.3, the default language version of
		/// projects targeting .NET Standard 2.0, to make sure it does not require later
		/// versions.
		/// </summary>
		private static readonly CSharpParseOptions parseOptions = new(LanguageVersion.CSharp7_3);

		public static Task<CSharpResults> GenerateCSharp(string FileName)
		{
			return GenerateCSharp(FileName, "Test");
		}

		public static Task<CSharpResults> GenerateCSharp(string FileName, string BaseNamespace)
		{
			return GenerateCSharp(BaseNamespace, null, [], FileName);
		}

		/// <summary>
		/// Generates C# code from ASN.1 files, using the same export settings, and compiles
		/// it into an assembly.
		/// </summary>
		/// <param name="BaseNamespace">Base namespace of generated code. Also the name of
		/// the assembly.</param>
		/// <param name="ReferenceFolders">Folders with ASN.1 files used as references: No
		/// code is generated for modules defined in them. Instead, code generated for them
		/// previously, is referenced.</param>
		/// <param name="References">Images of assemblies compiled previously, from code
		/// generated for modules used as references.</param>
		/// <param name="FileNames">ASN.1 files, relative to the Examples folder.</param>
		/// <returns>Generated code, and compiled assembly.</returns>
		public static async Task<CSharpResults> GenerateCSharp(string BaseNamespace,
			Asn1ReferenceFolder[] ReferenceFolders, byte[][] References, params string[] FileNames)
		{
			CSharpExportSettings Settings = new(BaseNamespace);
			Dictionary<string, string> Code = [];
			List<SyntaxTree> Modules = [];
			string CSharp = null;
			string CSharpFolder = null;

			foreach (string FileName in FileNames)
			{
				Asn1Document Doc = await ParsingTests.ParseAsn1Document(FileName, ReferenceFolders);
				string CSharp2 = await Doc.ExportCSharp(Settings);
				string CSharpFileName = Path.Combine("Examples", Path.ChangeExtension(FileName, ".cs"));

				if (CSharpFolder is null)
				{
					CSharp = CSharp2;
					CSharpFolder = Path.GetDirectoryName(CSharpFileName);

					if (!Directory.Exists(CSharpFolder))
						Directory.CreateDirectory(CSharpFolder);
				}

				File.WriteAllText(CSharpFileName, CSharp2);

				Code[Doc.Root?.Identifier ?? FileName] = CSharp2;
				Modules.Add(CSharpSyntaxTree.ParseText(CSharp2, parseOptions, FileName, Encoding.UTF8));
			}

			foreach (string ImportedModule in Settings.Modules)
			{
				string CSharp2 = Settings.GetCode(ImportedModule);

				Code[ImportedModule] = CSharp2;
				Modules.Add(CSharpSyntaxTree.ParseText(CSharp2, parseOptions, ImportedModule, Encoding.UTF8));

				string CSharpFileName2 = Path.Combine(CSharpFolder, ImportedModule + ".cs");
				File.WriteAllText(CSharpFileName2, CSharp2);
			}

			List<MetadataReference> AllReferences = GetReferences();

			foreach (byte[] Reference in References)
				AllReferences.Add(MetadataReference.CreateFromImage(Reference));

			CSharpCompilation Compilation = CSharpCompilation.Create(
				BaseNamespace, [.. Modules], AllReferences,
				new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

			MemoryStream Output = new();
			MemoryStream PdbOutput = new();

			EmitResult CompilerResults = Compilation.Emit(Output, pdbStream: PdbOutput);

			if (!CompilerResults.Success)
			{
				Diagnostic[] Errors = new Diagnostic[CompilerResults.Diagnostics.Length];
				CompilerResults.Diagnostics.CopyTo(Errors, 0);

				Array.Sort(Errors, (e1, e2) =>
				{
					FileLinePositionSpan p1 = e1.Location.GetLineSpan();
					FileLinePositionSpan p2 = e2.Location.GetLineSpan();
					int i = p1.Path.CompareTo(p2.Path);
					if (i != 0)
						return i;

					i = p1.StartLinePosition.Line - p2.StartLinePosition.Line;
					if (i != 0)
						return i;

					return p1.StartLinePosition.Character - p2.StartLinePosition.Character;
				});

				StringBuilder sb = new();

				foreach (Diagnostic Error in Errors)
				{
					FileLinePositionSpan Pos = Error.Location.GetLineSpan();

					sb.AppendLine();
					sb.Append(Pos.Path);
					sb.Append(", Row ");
					sb.Append(Pos.StartLinePosition.Line + 1);
					sb.Append(", Column ");
					sb.Append(Pos.StartLinePosition.Character + 1);
					sb.Append(": ");
					sb.Append(Error.GetMessage());
				}

				sb.AppendLine();
				sb.AppendLine();
				sb.AppendLine("Code generated:");

				foreach (string CSharp2 in Code.Values)
				{
					sb.AppendLine();
					sb.AppendLine(new string('-', 80));
					sb.AppendLine();
					sb.AppendLine(CSharp2);
				}

				throw new Exception(sb.ToString());
			}

			ConsoleOut.WriteLine(CSharp);

			return new CSharpResults()
			{
				CSharp = CSharp,
				Dll = Output.ToArray(),
				Pdb = PdbOutput.ToArray(),
				Settings = Settings,
				Code = Code
			};
		}

		public static byte[] Compile(string AssemblyName, string Code, params byte[][] References)
		{
			// Compiles C# code, for instance extending generated code. References are
			// images of assemblies referenced by the code.
			List<MetadataReference> AllReferences = GetReferences();

			foreach (byte[] Reference in References)
				AllReferences.Add(MetadataReference.CreateFromImage(Reference));

			CSharpCompilation Compilation = CSharpCompilation.Create(AssemblyName,
				[CSharpSyntaxTree.ParseText(Code, encoding: Encoding.UTF8)], AllReferences,
				new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

			MemoryStream Output = new();
			EmitResult CompilerResults = Compilation.Emit(Output);

			if (!CompilerResults.Success)
			{
				StringBuilder sb = new();

				foreach (Diagnostic Error in CompilerResults.Diagnostics)
					sb.AppendLine(Error.ToString());

				throw new Exception(sb.ToString());
			}

			return Output.ToArray();
		}

		private static List<MetadataReference> GetReferences()
		{
			HashSet<string> Dependencies =
			[
				GetLocation(typeof(object)),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(object))), "System.Runtime.dll"),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(Encoding))), "System.Text.Encoding.dll"),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(MemoryStream))), "System.IO.dll"),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(MemoryStream))), "System.Runtime.Extensions.dll"),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(Task))), "System.Threading.Tasks.dll"),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(AsnReader))), "System.Formats.Asn1.dll"),
				Path.Combine(Path.GetDirectoryName(GetLocation(typeof(BigInteger))), "System.Runtime.Numerics.dll"),
				GetLocation(typeof(Asn1Document)),
				GetLocation(typeof(Duration)),
				GetLocation(typeof(Waher.Runtime.Inventory.Types))
			];

			string s = Path.Combine(Path.GetDirectoryName(GetLocation(typeof(object))), "netstandard.dll");
			if (File.Exists(s))
				Dependencies.Add(s);

			List<MetadataReference> References = [];

			foreach (string Location in Dependencies)
			{
				if (!string.IsNullOrEmpty(Location))
					References.Add(MetadataReference.CreateFromFile(Location));
			}

			return References;
		}

		private static string GetLocation(Type T)
		{
			System.Reflection.TypeInfo TI = T.GetTypeInfo();
			string s = TI.Assembly.Location;

			if (!string.IsNullOrEmpty(s))
				return s;

			return Path.Combine(Path.GetDirectoryName(GetLocation(typeof(CSharpTests))), TI.Module.ScopeName);
		}

		[TestMethod]
		public async Task Test_01_WorldSchema()
		{
			await GenerateCSharp("World-Schema.asn1");
		}

		[TestMethod]
		public async Task Test_02_MyShopPurchaseOrders()
		{
			await GenerateCSharp("MyShopPurchaseOrders.asn1");
		}

		[TestMethod]
		public async Task Test_03_RFC1155()
		{
			await GenerateCSharp("SNMPv1\\RFC1155-SMI.asn1");
		}

		[TestMethod]
		public async Task Test_04_RFC1157()
		{
			await GenerateCSharp("SNMPv1\\RFC1157-SNMP.asn1");
		}

		[TestMethod]
		public async Task Test_05_RFC1158()
		{
			await GenerateCSharp("SNMPv1\\RFC1158-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_06_RFC1212()
		{
			await GenerateCSharp("SNMPv1\\RFC1212.asn1");
		}

		[TestMethod]
		public async Task Test_07_RFC1213()
		{
			await GenerateCSharp("SNMPv1\\RFC1213-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_08_RFC1215()
		{
			await GenerateCSharp("SNMPv1\\RFC1215.asn1");
		}

		[TestMethod]
		public async Task Test_09_RFC1901_COMMUNITY_BASED_SNMPv2()
		{
			await GenerateCSharp("SNMPv2\\COMMUNITY-BASED-SNMPv2.asn1");
		}

		[TestMethod]
		public async Task Test_10_RFC2578_SNMPV2_SMI()
		{
			await GenerateCSharp("SNMPv2\\SNMPV2-SMI.asn1");
		}

		[TestMethod]
		public async Task Test_11_RFC2579_SNMPV2_TC()
		{
			await GenerateCSharp("SNMPv2\\SNMPV2-TC.asn1");
		}

		[TestMethod]
		public async Task Test_12_RFC2580_SNMPV2_CONF()
		{
			await GenerateCSharp("SNMPv2\\SNMPV2-CONF.asn1");
		}

		[TestMethod]
		public async Task Test_13_RFC3416_SNMPV2_PDU()
		{
			await GenerateCSharp("SNMPv2\\SNMPV2-PDU.asn1");
		}

		[TestMethod]
		public async Task Test_14_1451_1()
		{
			await GenerateCSharp("IEEE1451\\P21451-N1-T1-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_15_1451_2()
		{
			await GenerateCSharp("IEEE1451\\P21451-N1-T2-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_16_1451_3()
		{
			await GenerateCSharp("IEEE1451\\P21451-N1-T3-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_17_X509_CertificateRequest()
		{
			await GenerateCSharp("X.509\\PKIXCRMF.asn1");
		}

		[TestMethod]
		public async Task Test_18_Class_Plain()
		{
			await GenerateCSharp("Class.asn1");
		}

		[TestMethod]
		public async Task Test_19_Class_With_Syntax()
		{
			await GenerateCSharp("ClassWithSyntax.asn1");
		}

		[TestMethod]
		public async Task Test_20_Class_IdentifiedBy()
		{
			await GenerateCSharp("ClassIdentifiedBy.asn1");
		}

		[TestMethod]
		public async Task Test_21_Class_Syntax_Groups()
		{
			await GenerateCSharp("ClassSyntaxGroups.asn1");
		}

		[TestMethod]
		public async Task Test_22_Class_Field_References()
		{
			await GenerateCSharp("ClassFieldReferences.asn1");
		}

		[TestMethod]
		public async Task Test_23_PKCS_1()
		{
			await GenerateCSharp("PKCS\\PKCS#1\\RFC8017.asn1");
		}

		[TestMethod]
		public async Task Test_24_PKCS_5()
		{
			await GenerateCSharp("PKCS\\PKCS#5\\RFC8018.asn1");
		}

		[TestMethod]
		public async Task Test_25_PKCS_7()
		{
			await GenerateCSharp("PKCS\\PKCS#7\\RFC2315.asn1");
		}

		[TestMethod]
		public async Task Test_26_PKCS_8()
		{
			await GenerateCSharp("PKCS\\PKCS#8\\RFC5208.asn1");
		}

		[TestMethod]
		public async Task Test_27_PKCS_9()
		{
			await GenerateCSharp("PKCS\\PKCS#9\\RFC2985.asn1");
		}

		[TestMethod]
		public async Task Test_28_PKCS_10()
		{
			await GenerateCSharp("PKCS\\PKCS#10\\RFC2986.asn1");
		}

		[TestMethod]
		public async Task Test_29_PKCS_12()
		{
			await GenerateCSharp("PKCS\\PKCS#12\\RFC7292.asn1");
		}

		[TestMethod]
		public async Task Test_30_PKCS_15()
		{
			await GenerateCSharp("PKCS\\PKCS#15\\PKCS-15.asn1");
		}

		[TestMethod]
		public async Task Test_31_Class_Inline_Objects()
		{
			await GenerateCSharp("ClassIdentifiedBy2.asn1");
		}

		[TestMethod]
		public async Task Test_32_Class_Default_Syntax_Type_Field()
		{
			await GenerateCSharp("ClassDefaultSyntaxTypeField.asn1");
		}

		[TestMethod]
		public async Task Test_33_Class_Optional_Type_Field()
		{
			await GenerateCSharp("ClassTypeFieldOptional.asn1");
		}

		[TestMethod]
		public async Task Test_34_Class_Value_Field_Reference()
		{
			await GenerateCSharp("ClassValueReference.asn1");
		}

		[TestMethod]
		public async Task Test_35_Tagging_Explicit()
		{
			await GenerateCSharp("TaggingExplicit.asn1");
		}

		[TestMethod]
		public async Task Test_36_Tagging_Implicit()
		{
			await GenerateCSharp("TaggingImplicit.asn1");
		}

		[TestMethod]
		public async Task Test_37_Tagging_Automatic()
		{
			await GenerateCSharp("TaggingAutomatic.asn1");
		}

		[TestMethod]
		public async Task Test_38_Class_Value_Field_Inline_Type()
		{
			await GenerateCSharp("ClassValueFieldInlineType.asn1");
		}

		[TestMethod]
		public async Task Test_39_Sequence_Values()
		{
			await GenerateCSharp("SequenceValues.asn1");
		}

		[TestMethod]
		public async Task Test_40_Value_Notation()
		{
			await GenerateCSharp("ValueNotation.asn1");
		}

		[TestMethod]
		public async Task Test_41_Class_Object_Sets()
		{
			await GenerateCSharp("ClassObjectSets.asn1");
		}

		[TestMethod]
		public async Task Test_42_Circular_Imports()
		{
			await GenerateCSharp("CircularImportA.asn1");
		}

		[TestMethod]
		public async Task Test_43_Extensibility()
		{
			await GenerateCSharp("Extensibility.asn1");
		}

		[TestMethod]
		public async Task Test_44_Class_Value_Sets()
		{
			await GenerateCSharp("ClassValueSets.asn1");
		}

		[TestMethod]
		public async Task Test_45_Inline_Types()
		{
			await GenerateCSharp("InlineTypes.asn1");
		}

		[TestMethod]
		public async Task Test_46_Constraint_References()
		{
			await GenerateCSharp("ConstraintReferences.asn1");
		}

		[TestMethod]
		public async Task Test_47_Module_Identifiers()
		{
			await GenerateCSharp("ModuleIdentifiers.asn1");
		}

		[TestMethod]
		public async Task Test_48_Information_Objects()
		{
			await GenerateCSharp("InformationObjects.asn1");
		}

		[TestMethod]
		public async Task Test_49_Named_Bits()
		{
			await GenerateCSharp("NamedBits.asn1");
		}

		[TestMethod]
		public async Task Test_50_Component_Constraints()
		{
			await GenerateCSharp("ComponentConstraints.asn1");
		}

		[TestMethod]
		public async Task Test_51_Value_Sets()
		{
			await GenerateCSharp("ValueSets.asn1");
		}

		[TestMethod]
		public async Task Test_52_Parameterized_Types()
		{
			await GenerateCSharp("ParameterizedTypes.asn1");
		}

		[TestMethod]
		public async Task Test_53_Circular_Classes()
		{
			await GenerateCSharp("CircularClassesA.asn1");
		}

		[TestMethod]
		public async Task Test_54_Time_Types()
		{
			await GenerateCSharp("TimeTypes.asn1");
		}

		[TestMethod]
		public async Task Test_55_String_Types()
		{
			await GenerateCSharp("StringTypes.asn1");
		}

		[TestMethod]
		public async Task Test_56_Set_Components()
		{
			await GenerateCSharp("SetComponents.asn1");
		}

		[TestMethod]
		public async Task Test_57_Choice_Values()
		{
			await GenerateCSharp("ChoiceValues.asn1");
		}

		[TestMethod]
		public async Task Test_58_Initialization_Order()
		{
			await GenerateCSharp("InitializationOrder.asn1");
		}

		[TestMethod]
		public async Task Test_59_Circular_Import_File_Name()
		{
			await GenerateCSharp("CircularImportFileName.asn1");
		}

		[TestMethod]
		public async Task Test_60_Class_Aliases()
		{
			await GenerateCSharp("ClassAliases.asn1");
		}

		[TestMethod]
		public async Task Test_61_Restriction_Names()
		{
			await GenerateCSharp("RestrictionNames.asn1");
		}

		[TestMethod]
		public async Task Test_62_Inline_Type_Names()
		{
			await GenerateCSharp("InlineTypeNames.asn1");
		}

		[TestMethod]
		public async Task Test_63_Object_Set_Imports()
		{
			await GenerateCSharp("ObjectSetImports.asn1");
		}

		[TestMethod]
		public async Task Test_64_Identifiable_Types()
		{
			await GenerateCSharp("IdentifiableTypes.asn1");
		}

		[TestMethod]
		public async Task Test_65_SHA3()
		{
			await GenerateCSharp("SHA3\\RFC9688.asn1");
		}

		[TestMethod]
		public async Task Test_66_SHAKE()
		{
			await GenerateCSharp("SHA3\\RFC8692.asn1");
		}

		[TestMethod]
		public async Task Test_67_Class_Value_Set_Defaults()
		{
			await GenerateCSharp("ClassValueSetDefaults.asn1");
		}

		[TestMethod]
		public async Task Test_68_Object_Set_From_Objects()
		{
			await GenerateCSharp("ObjectSetFromObjects.asn1");
		}

		[TestMethod]
		public async Task Test_69_Duplicate_Imports()
		{
			await GenerateCSharp("DuplicateImports.asn1");
		}

		[TestMethod]
		public async Task Test_70_Class_Parameters()
		{
			await GenerateCSharp("ClassParameters.asn1");
		}

		[TestMethod]
		public async Task Test_71_Class_Type_Field_Inline_Type()
		{
			await GenerateCSharp("ClassTypeFieldInlineType.asn1");
		}

	}
}
