using System.IO;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Content.Asn1.Test
{
	[TestClass]
	public class ParsingTests
	{
		internal static readonly string[] ImportFolders =
		[
			"Examples\\SNMPv1",
			"Examples\\SNMPv2",
			"Examples\\IEEE1451"
		];

		public static Task<Asn1Document> ParseAsn1Document(string FileName)
		{
			return Asn1Document.FromFile(Path.Combine("Examples", FileName), ImportFolders);
		}

		public static Task<Asn1Document> ParseAsn1Document(string FileName,
			Asn1ReferenceFolder[] ReferenceFolders)
		{
			return Asn1Document.FromFile(Path.Combine("Examples", FileName), ImportFolders,
				ReferenceFolders);
		}

		[TestMethod]
		public async Task Test_01_WorldSchema()
		{
			await ParseAsn1Document("World-Schema.asn1");
		}

		[TestMethod]
		public async Task Test_02_MyShopPurchaseOrders()
		{
			await ParseAsn1Document("MyShopPurchaseOrders.asn1");
		}

		[TestMethod]
		public async Task Test_03_RFC1155()
		{
			await ParseAsn1Document("SNMPv1\\RFC1155-SMI.asn1");
		}

		[TestMethod]
		public async Task Test_04_RFC1157()
		{
			await ParseAsn1Document("SNMPv1\\RFC1157-SNMP.asn1");
		}

		[TestMethod]
		public async Task Test_05_RFC1158()
		{
			await ParseAsn1Document("SNMPv1\\RFC1158-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_06_RFC1212()
		{
			await ParseAsn1Document("SNMPv1\\RFC1212.asn1");
		}

		[TestMethod]
		public async Task Test_07_RFC1213()
		{
			await ParseAsn1Document("SNMPv1\\RFC1213-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_08_RFC1215()
		{
			await ParseAsn1Document("SNMPv1\\RFC1215.asn1");
		}

		[TestMethod]
		public async Task Test_09_RFC1901_COMMUNITY_BASED_SNMPv2()
		{
			await ParseAsn1Document("SNMPv2\\COMMUNITY-BASED-SNMPv2.asn1");
		}

		[TestMethod]
		public async Task Test_10_RFC2578_SNMPV2_SMI()
		{
			await ParseAsn1Document("SNMPv2\\SNMPV2-SMI.asn1");
		}

		[TestMethod]
		public async Task Test_11_RFC2579_SNMPV2_TC()
		{
			await ParseAsn1Document("SNMPv2\\SNMPV2-TC.asn1");
		}

		[TestMethod]
		public async Task Test_12_RFC2580_SNMPV2_CONF()
		{
			await ParseAsn1Document("SNMPv2\\SNMPV2-CONF.asn1");
		}

		[TestMethod]
		public async Task Test_13_RFC3416_SNMPV2_PDU()
		{
			await ParseAsn1Document("SNMPv2\\SNMPV2-PDU.asn1");
		}

		[TestMethod]
		public async Task Test_14_1451_1()
		{
			await ParseAsn1Document("IEEE1451\\P21451-N1-T1-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_15_1451_2()
		{
			await ParseAsn1Document("IEEE1451\\P21451-N1-T2-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_16_1451_3()
		{
			await ParseAsn1Document("IEEE1451\\P21451-N1-T3-MIB.asn1");
		}

		[TestMethod]
		public async Task Test_17_X509_CertificateRequest()
		{
			await ParseAsn1Document("X.509\\PKIXCRMF.asn1");
		}

		[TestMethod]
		public async Task Test_18_Class_Plain()
		{
			await ParseAsn1Document("Class.asn1");
		}

		[TestMethod]
		public async Task Test_19_Class_With_Syntax()
		{
			await ParseAsn1Document("ClassWithSyntax.asn1");
		}

		[TestMethod]
		public async Task Test_20_Class_IdentifiedBy()
		{
			await ParseAsn1Document("ClassIdentifiedBy.asn1");
		}

		[TestMethod]
		public async Task Test_21_Class_Syntax_Groups()
		{
			await ParseAsn1Document("ClassSyntaxGroups.asn1");
		}

		[TestMethod]
		public async Task Test_22_Class_Field_References()
		{
			await ParseAsn1Document("ClassFieldReferences.asn1");
		}

		[TestMethod]
		public async Task Test_23_PKCS_1()
		{
			await ParseAsn1Document("PKCS\\PKCS#1\\RFC8017.asn1");
		}

		[TestMethod]
		public async Task Test_24_PKCS_5()
		{
			await ParseAsn1Document("PKCS\\PKCS#5\\RFC8018.asn1");
		}

		[TestMethod]
		public async Task Test_25_PKCS_7()
		{
			await ParseAsn1Document("PKCS\\PKCS#7\\RFC2315.asn1");
		}

		[TestMethod]
		public async Task Test_26_PKCS_8()
		{
			await ParseAsn1Document("PKCS\\PKCS#8\\RFC5208.asn1");
		}

		[TestMethod]
		public async Task Test_27_PKCS_9()
		{
			await ParseAsn1Document("PKCS\\PKCS#9\\RFC2985.asn1");
		}

		[TestMethod]
		public async Task Test_28_PKCS_10()
		{
			await ParseAsn1Document("PKCS\\PKCS#10\\RFC2986.asn1");
		}

		[TestMethod]
		public async Task Test_29_PKCS_12()
		{
			await ParseAsn1Document("PKCS\\PKCS#12\\RFC7292.asn1");
		}

		[TestMethod]
		public async Task Test_30_PKCS_15()
		{
			await ParseAsn1Document("PKCS\\PKCS#15\\PKCS-15.asn1");
		}

		[TestMethod]
		public async Task Test_31_Class_Inline_Objects()
		{
			await ParseAsn1Document("ClassIdentifiedBy2.asn1");
		}

		[TestMethod]
		public async Task Test_32_Class_Default_Syntax_Type_Field()
		{
			await ParseAsn1Document("ClassDefaultSyntaxTypeField.asn1");
		}

		[TestMethod]
		public async Task Test_33_Class_Optional_Type_Field()
		{
			await ParseAsn1Document("ClassTypeFieldOptional.asn1");
		}

		[TestMethod]
		public async Task Test_34_Class_Value_Field_Reference()
		{
			await ParseAsn1Document("ClassValueReference.asn1");
		}

		[TestMethod]
		public async Task Test_35_Tagging_Explicit()
		{
			await ParseAsn1Document("TaggingExplicit.asn1");
		}

		[TestMethod]
		public async Task Test_36_Tagging_Implicit()
		{
			await ParseAsn1Document("TaggingImplicit.asn1");
		}

		[TestMethod]
		public async Task Test_37_Tagging_Automatic()
		{
			await ParseAsn1Document("TaggingAutomatic.asn1");
		}

		[TestMethod]
		public async Task Test_38_Class_Value_Field_Inline_Type()
		{
			await ParseAsn1Document("ClassValueFieldInlineType.asn1");
		}

		[TestMethod]
		public async Task Test_39_Sequence_Values()
		{
			await ParseAsn1Document("SequenceValues.asn1");
		}

		[TestMethod]
		public async Task Test_40_Value_Notation()
		{
			await ParseAsn1Document("ValueNotation.asn1");
		}

		[TestMethod]
		public async Task Test_41_Class_Object_Sets()
		{
			await ParseAsn1Document("ClassObjectSets.asn1");
		}

		[TestMethod]
		public async Task Test_42_Circular_Imports()
		{
			await ParseAsn1Document("CircularImportA.asn1");
			await ParseAsn1Document("CircularImportB.asn1");
		}

		[TestMethod]
		public async Task Test_43_Extensibility()
		{
			await ParseAsn1Document("Extensibility.asn1");
		}

		[TestMethod]
		public async Task Test_44_Class_Value_Sets()
		{
			await ParseAsn1Document("ClassValueSets.asn1");
		}

		[TestMethod]
		public async Task Test_45_Inline_Types()
		{
			await ParseAsn1Document("InlineTypes.asn1");
		}

		[TestMethod]
		public async Task Test_46_Constraint_References()
		{
			await ParseAsn1Document("ConstraintReferences.asn1");
		}

		[TestMethod]
		public async Task Test_47_Module_Identifiers()
		{
			await ParseAsn1Document("ModuleIdentifiers.asn1");
		}

		[TestMethod]
		public async Task Test_48_Information_Objects()
		{
			await ParseAsn1Document("InformationObjects.asn1");
		}

		[TestMethod]
		public async Task Test_49_Named_Bits()
		{
			await ParseAsn1Document("NamedBits.asn1");
		}

		[TestMethod]
		public async Task Test_50_Component_Constraints()
		{
			await ParseAsn1Document("ComponentConstraints.asn1");
		}

		[TestMethod]
		public async Task Test_51_Value_Sets()
		{
			await ParseAsn1Document("ValueSets.asn1");
		}

		[TestMethod]
		public async Task Test_52_Parameterized_Types()
		{
			await ParseAsn1Document("ParameterizedTypes.asn1");
		}

		[TestMethod]
		public async Task Test_53_Circular_Classes()
		{
			await ParseAsn1Document("CircularClassesA.asn1");
			await ParseAsn1Document("CircularClassesB.asn1");
		}

		[TestMethod]
		public async Task Test_54_Module_Identifier_Error()
		{
			try
			{
				await ParseAsn1Document("ModuleIdentifierError.asn1");
				Assert.Fail("Missing } in module identifier not detected.");
			}
			catch (Exceptions.Asn1SyntaxException ex)
			{
				Assert.IsTrue(ex.Message.StartsWith("} expected."), ex.Message);
			}
		}

		[TestMethod]
		public async Task Test_55_Time_Types()
		{
			await ParseAsn1Document("TimeTypes.asn1");
		}

		[TestMethod]
		public async Task Test_56_String_Types()
		{
			await ParseAsn1Document("StringTypes.asn1");
		}

		[TestMethod]
		public async Task Test_57_Set_Components()
		{
			await ParseAsn1Document("SetComponents.asn1");
		}

		[TestMethod]
		public async Task Test_58_Choice_Values()
		{
			await ParseAsn1Document("ChoiceValues.asn1");
		}

		[TestMethod]
		public async Task Test_59_Initialization_Order()
		{
			await ParseAsn1Document("InitializationOrder.asn1");
		}

		[TestMethod]
		public async Task Test_60_Circular_Import_File_Name()
		{
			await ParseAsn1Document("CircularImportFileName.asn1");
		}

		[TestMethod]
		public async Task Test_61_Class_Aliases()
		{
			await ParseAsn1Document("ClassAliases.asn1");
		}

		[TestMethod]
		public async Task Test_62_Restriction_Names()
		{
			await ParseAsn1Document("RestrictionNames.asn1");
		}

		[TestMethod]
		public async Task Test_63_Inline_Type_Names()
		{
			await ParseAsn1Document("InlineTypeNames.asn1");
		}

		[TestMethod]
		public async Task Test_64_Object_Set_Imports()
		{
			await ParseAsn1Document("ObjectSetImports.asn1");
		}

		[TestMethod]
		public async Task Test_65_Identifiable_Types()
		{
			await ParseAsn1Document("IdentifiableTypes.asn1");
		}

		[TestMethod]
		public async Task Test_66_SHA3()
		{
			await ParseAsn1Document("SHA3\\RFC9688.asn1");
		}

		[TestMethod]
		public async Task Test_67_SHAKE()
		{
			await ParseAsn1Document("SHA3\\RFC8692.asn1");
		}

		[TestMethod]
		public async Task Test_68_Class_Value_Set_Defaults()
		{
			await ParseAsn1Document("ClassValueSetDefaults.asn1");
		}

		[TestMethod]
		public async Task Test_69_Object_Set_From_Objects()
		{
			await ParseAsn1Document("ObjectSetFromObjects.asn1");
		}

		[TestMethod]
		public async Task Test_70_Duplicate_Imports()
		{
			await ParseAsn1Document("DuplicateImports.asn1");
		}

		[TestMethod]
		public async Task Test_71_Class_Parameters()
		{
			await ParseAsn1Document("ClassParameters.asn1");
		}

		[TestMethod]
		public async Task Test_72_Class_Type_Field_Inline_Type()
		{
			await ParseAsn1Document("ClassTypeFieldInlineType.asn1");
		}

	}
}
