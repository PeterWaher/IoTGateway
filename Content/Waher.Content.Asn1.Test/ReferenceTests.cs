using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Numerics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Inventory;

namespace Waher.Content.Asn1.Test
{
	/// <summary>
	/// Tests generating code for modules importing definitions from modules used as
	/// references (see <see cref="Asn1ReferenceFolder"/>, and the -r switch of
	/// Waher.Utility.Asn1ToCSharp). No code is generated for modules used as references.
	/// Instead, code generated for them previously, and compiled into other assemblies, is
	/// referenced.
	///
	/// Each test compiles the code generated for the modules used as references into an
	/// assembly of its own first. The code generated for the modules referencing them, is
	/// then compiled with a reference to this assembly.
	/// </summary>
	[TestClass]
	public class ReferenceTests
	{
		private const string BaseNamespace = "Test_Reference_Base";
		private const string ReferencingNamespace = "Test_Reference_Referencing";
		private const string PkixNamespace = "Test_Reference_PKIX";
		private const string Sha3Namespace = "Test_Reference_SHA3";

		private const string IdBaseAlg = "1.3.6.1.4.1.99999.10.1.1";
		private const string IdLocalAlg = "1.3.6.1.4.1.99999.10.1.100.1";
		private const string IdDerivedAlg = "1.3.6.1.4.1.99999.10.1.100.2";
		private const string IdPlainAlg = "1.3.6.1.4.1.99999.10.1.100.3";
		private const string IdCounterAlg = "1.3.6.1.4.1.99999.10.1.100.4";
		private const string IdLocalContent = "1.3.6.1.4.1.99999.10.1.100.5";

		private static readonly Asn1ReferenceFolder[] baseReferences =
		[
			new Asn1ReferenceFolder("Examples\\References\\Base", BaseNamespace)
		];

		private static readonly Asn1ReferenceFolder[] pkixReferences =
		[
			new Asn1ReferenceFolder("Examples\\SHA3", PkixNamespace)
		];

		private static readonly SemaphoreSlim synchObject = new(1, 1);
		private static readonly Dictionary<string, CSharpTests.CSharpResults> results = [];
		private static readonly Dictionary<string, Assembly> assemblies = [];

		#region Base modules, and module referencing them

		/// <summary>
		/// Step 1: Generates code for the modules used as references, and compiles it into
		/// an assembly of its own.
		/// </summary>
		private static Task<CSharpTests.CSharpResults> GetBaseResults()
		{
			return GetResults(BaseNamespace, null, [], "References\\Base\\ReferenceBase.asn1");
		}

		/// <summary>
		/// Step 2: Generates code for the module referencing the modules compiled in step 1,
		/// and compiles it, with a reference to the assembly compiled in step 1.
		/// </summary>
		private static async Task<CSharpTests.CSharpResults> GetReferencingResults()
		{
			CSharpTests.CSharpResults Base = await GetBaseResults();

			return await GetResults(ReferencingNamespace, baseReferences, [Base.Dll],
				"References\\Referencing.asn1");
		}

		[TestMethod]
		public async Task Test_01_Reference_Assembly()
		{
			CSharpTests.CSharpResults Base = await GetBaseResults();

			// Modules imported by modules for which code is generated, are generated as
			// well, when they are not used as references.

			AssertSet(["ReferenceCommon"], Base.Settings.Modules);

			// Predefined classes are generated in the base namespace.

			StringAssert.Contains(Base.CSharp, "namespace " + BaseNamespace + Environment.NewLine);
			StringAssert.Contains(Base.CSharp, "public partial class TYPE_IDENTIFIER : Asn1.Construct");
		}

		[TestMethod]
		public async Task Test_02_Referencing_Module()
		{
			CSharpTests.CSharpResults Referencing = await GetReferencingResults();
			string CSharp = Referencing.CSharp;

			// No code is generated for modules used as references, or for the modules they
			// import.

			Assert.HasCount(0, Referencing.Settings.Modules);
			Assert.HasCount(1, Referencing.Code);

			AssertNotContains(CSharp, "class ALGORITHM ");
			AssertNotContains(CSharp, "class ALGORITHM_Params ");
			AssertNotContains(CSharp, "class BaseParameters ");
			AssertNotContains(CSharp, "class BaseAlgorithmIdentifier ");
			AssertNotContains(CSharp, "class ContentInfo ");
			AssertNotContains(CSharp, "class TYPE_IDENTIFIER ");
			AssertNotContains(CSharp, "namespace " + BaseNamespace);
			AssertNotContains(CSharp, "namespace " + ReferencingNamespace + Environment.NewLine);

			// Generated code references the code generated for the modules used as
			// references, using the namespaces of the references.

			StringAssert.Contains(CSharp, "using Test_Reference_Base.ReferenceBase;");
			StringAssert.Contains(CSharp, "using Test_Reference_Base.ReferenceCommon;");
			StringAssert.Contains(CSharp, "namespace Test_Reference_Referencing.Referencing");

			// Classes of types defined in this module derive from the base classes
			// generated for the referenced classes.

			StringAssert.Contains(CSharp, "public partial class LocalParameters : Test_Reference_Base.ReferenceBase.ALGORITHM_Params, Test_Reference_Base.ReferenceBase.ICONTENT_TYPE_Type");

			// Instances of parameterized types defined in modules used as references, reuse
			// the class generated for the parameterized type, in the referenced assembly.

			AssertNotContains(CSharp, "class AlgorithmIdentifier ");
			AssertNotContains(CSharp, "class LocalAlgorithmIdentifier ");
			StringAssert.Contains(CSharp, "public AlgorithmIdentifier algorithm;");

			// Types defined in modules used as references, identified by Object Identifiers
			// of information objects defined in this module.

			StringAssert.Contains(CSharp, "public partial class BaseParametersIdentified : Test_Reference_Base.ReferenceBase.BaseParameters, Test_Reference_Base.ReferenceBase.IALGORITHM_Params");
			StringAssert.Contains(CSharp, "public partial class PlainParametersIdentified : Test_Reference_Base.ReferenceBase.PlainParameters, Test_Reference_Base.ReferenceBase.IALGORITHM_Params");
			StringAssert.Contains(CSharp, "public partial class CounterValue : Test_Reference_Base.ReferenceBase.ALGORITHM_Params");
			StringAssert.Contains(CSharp, "public partial class BaseKeyValue : Test_Reference_Base.ReferenceBase.ALGORITHM_Key");
		}

		[TestMethod]
		public async Task Test_03_Referencing_Module_Requires_Reference_Assembly()
		{
			// The code generated for the module refers to code in the assembly compiled
			// from the modules used as references. It does not compile without it.

			Exception ex = await Assert.ThrowsExactlyAsync<Exception>(() =>
				CSharpTests.GenerateCSharp(ReferencingNamespace + "_Unreferenced",
				baseReferences, [], "References\\Referencing.asn1"));

			StringAssert.Contains(ex.Message, "The type or namespace name 'Test_Reference_Base' could not be found");
		}

		[TestMethod]
		public async Task Test_04_Referenced_Assembly_Types()
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Referencing = await GetReferencingAssembly();

			Type BaseParameters = GetType(Base, BaseNamespace + ".ReferenceBase.BaseParameters");
			Type PlainParameters = GetType(Base, BaseNamespace + ".ReferenceBase.PlainParameters");
			Type IAlgorithmParams = GetType(Base, BaseNamespace + ".ReferenceBase.IALGORITHM_Params");
			Type IContentType = GetType(Base, BaseNamespace + ".ReferenceBase.ICONTENT_TYPE_Type");

			Type BaseParametersIdentified = GetType(Referencing, ReferencingNamespace + ".Referencing.BaseParametersIdentified");
			Type PlainParametersIdentified = GetType(Referencing, ReferencingNamespace + ".Referencing.PlainParametersIdentified");
			Type LocalParameters = GetType(Referencing, ReferencingNamespace + ".Referencing.LocalParameters");

			Type AlgorithmIdentifier = GetType(Base, BaseNamespace + ".ReferenceBase.AlgorithmIdentifier");
			Type ContentInfo = GetType(Base, BaseNamespace + ".ReferenceBase.ContentInfo");
			Type Message = GetType(Referencing, ReferencingNamespace + ".Referencing.Message");

			Assert.AreEqual(AlgorithmIdentifier, Message.GetField("algorithm").FieldType);
			Assert.AreEqual(ContentInfo, Message.GetField("content").FieldType);

			Assert.AreEqual(BaseParameters, BaseParametersIdentified.BaseType);
			Assert.AreEqual(PlainParameters, PlainParametersIdentified.BaseType);
			Assert.IsTrue(IAlgorithmParams.IsAssignableFrom(BaseParametersIdentified));
			Assert.IsTrue(IAlgorithmParams.IsAssignableFrom(PlainParametersIdentified));
			Assert.IsTrue(IAlgorithmParams.IsAssignableFrom(LocalParameters));
			Assert.IsTrue(IContentType.IsAssignableFrom(LocalParameters));

			// Types defined in modules used as references are not defined again.

			Assert.IsNull(Referencing.GetType(ReferencingNamespace + ".ReferenceBase.BaseParameters"));
			Assert.IsNull(Referencing.GetType(ReferencingNamespace + ".TYPE_IDENTIFIER"));
		}

		[TestMethod]
		public async Task Test_05_Referenced_Identifications()
		{
			// Object Identifier defined in the referenced module: The referenced class is
			// used.

			object Parameters = await DecodeParameters(IdBaseAlg, WriteBaseParameters);
			Assert.AreEqual(BaseNamespace + ".ReferenceBase.BaseParameters", Parameters.GetType().FullName);
			Assert.AreEqual("10", ReadingTests.GetField(Parameters, "rounds").ToString());
			Assert.AreEqual("Label", ReadingTests.GetField(Parameters, "label"));
		}

		[TestMethod]
		public async Task Test_06_Derived_Identifications()
		{
			// Object Identifier defined in the referencing module, identifying a type
			// defined in the referenced module: The derived class is used.

			object Parameters = await DecodeParameters(IdDerivedAlg, WriteBaseParameters);
			Assert.AreEqual(ReferencingNamespace + ".Referencing.BaseParametersIdentified", Parameters.GetType().FullName);
			Assert.AreEqual("10", ReadingTests.GetField(Parameters, "rounds").ToString());
			Assert.AreEqual("Label", ReadingTests.GetField(Parameters, "label"));

			// Type not identified by Object Identifiers in the referenced module.

			Parameters = await DecodeParameters(IdPlainAlg, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteBoolean(true);
					Writer.WriteInteger(256);
				}
			});

			Assert.AreEqual(ReferencingNamespace + ".Referencing.PlainParametersIdentified", Parameters.GetType().FullName);
			Assert.AreEqual(true, ReadingTests.GetField(Parameters, "flag"));
			Assert.AreEqual("256", ReadingTests.GetField(Parameters, "size").ToString());
		}

		[TestMethod]
		public async Task Test_07_Referenced_Value_Types()
		{
			// Values of types defined in referenced modules, that are not SEQUENCE, SET or
			// CHOICE types, are decoded into value classes generated in the referencing
			// module.

			object Parameters = await DecodeParameters(IdCounterAlg, Writer => Writer.WriteInteger(42));
			Assert.AreEqual(ReferencingNamespace + ".Referencing.CounterValue", Parameters.GetType().FullName);
			Assert.AreEqual("42", ReadingTests.GetField(Parameters, "Value").ToString());
		}

		[TestMethod]
		public async Task Test_08_Local_Identifications()
		{
			object Parameters = await DecodeParameters(IdLocalAlg, WriteLocalParameters);
			Assert.AreEqual(ReferencingNamespace + ".Referencing.LocalParameters", Parameters.GetType().FullName);
			Assert.AreEqual("Local", ReadingTests.GetField(Parameters, "name"));

			object Base = ReadingTests.GetField(Parameters, "base");
			Assert.AreEqual(BaseNamespace + ".ReferenceBase.BaseParameters", Base.GetType().FullName);
			Assert.AreEqual("10", ReadingTests.GetField(Base, "rounds").ToString());
		}

		[TestMethod]
		public async Task Test_09_Referenced_Open_Types()
		{
			// Values of open types in classes generated for modules used as references, are
			// decoded using types generated for referencing modules.

			Construct Message = await DecodeMessage(IdBaseAlg, WriteBaseParameters, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteObjectIdentifier(IdLocalContent);

					using (Writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0, true)))
					{
						WriteLocalParameters(Writer);
					}
				}
			});

			object ContentInfo = ReadingTests.GetField(Message, "content");
			Assert.AreEqual(BaseNamespace + ".ReferenceBase.ContentInfo", ContentInfo.GetType().FullName);

			object Content = ReadingTests.GetField(ContentInfo, "content");
			Assert.AreEqual(ReferencingNamespace + ".Referencing.LocalParameters", Content.GetType().FullName);
			Assert.AreEqual("Local", ReadingTests.GetField(Content, "name"));
		}

		[TestMethod]
		public async Task Test_12_Equals_Derived_Identifications()
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Referencing = await GetReferencingAssembly();

			Type BaseParameters = GetType(Base, BaseNamespace + ".ReferenceBase.BaseParameters");
			Type BaseParametersIdentified = GetType(Referencing, ReferencingNamespace + ".Referencing.BaseParametersIdentified");

			// Classes deriving from generated classes, without overriding the Equals method,
			// compare the components declared by the generated classes.

			object Value1 = CreateBaseParameters(BaseParameters, "Label");
			object Value2 = CreateBaseParameters(BaseParametersIdentified, "Label");
			object Value3 = CreateBaseParameters(BaseParametersIdentified, "Label");

			AssertEqualValues(Value1, Value2);
			AssertEqualValues(Value2, Value3);

			SetField(Value3, "label", "Other");

			AssertDifferentValues(Value1, Value3);
			AssertDifferentValues(Value2, Value3);
		}

		private static object CreateBaseParameters(Type T, string Label)
		{
			object Result = Activator.CreateInstance(T);

			SetField(Result, "rounds", new BigInteger(10));
			SetField(Result, "label", Label);

			return Result;
		}

		private static void WriteBaseParameters(AsnWriter Writer)
		{
			using (Writer.PushSequence())
			{
				Writer.WriteInteger(10);
				Writer.WriteCharacterString(UniversalTagNumber.UTF8String, "Label");
			}
		}

		private static void WriteLocalParameters(AsnWriter Writer)
		{
			using (Writer.PushSequence())
			{
				Writer.WriteCharacterString(UniversalTagNumber.UTF8String, "Local");

				using (Writer.PushSequence())
				{
					Writer.WriteInteger(10);
				}
			}
		}

		private static async Task<object> DecodeParameters(string AlgorithmOid,
			Action<AsnWriter> WriteParameters)
		{
			Construct Message = await DecodeMessage(AlgorithmOid, WriteParameters, null);
			object Algorithm = ReadingTests.GetField(Message, "algorithm");
			object Parameters = ReadingTests.GetField(Algorithm, "parameters");

			Assert.IsNotNull(Parameters, "Parameters not decoded.");
			Assert.IsInstanceOfType<IIdentifiableType>(Parameters);

			return Parameters;
		}

		private static async Task<Construct> DecodeMessage(string AlgorithmOid,
			Action<AsnWriter> WriteParameters, Action<AsnWriter> WriteContent)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);

			using (Writer.PushSequence())
			{
				using (Writer.PushSequence())
				{
					Writer.WriteObjectIdentifier(AlgorithmOid);
					WriteParameters?.Invoke(Writer);
				}

				Writer.WriteCharacterString(UniversalTagNumber.UTF8String, "Alice");
				WriteContent?.Invoke(Writer);
			}

			byte[] Encoded = Writer.Encode();

			Assembly Referencing = await GetReferencingAssembly();
			Type MessageType = GetType(Referencing, ReferencingNamespace + ".Referencing.Message");
			Construct Message = (Construct)ReadingTests.Create(MessageType, Encoded, AsnEncodingRules.DER);

			Assert.AreEqual("Alice", ReadingTests.GetField(Message, "sender"));

			// Decoded values are encoded using their types.

			Writer = new AsnWriter(AsnEncodingRules.DER);
			Message.Write(Writer);

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(Writer.Encode()));

			return Message;
		}

		#endregion

		#region SHA-3 modules, referencing RFC 5912 modules

		/// <summary>
		/// Step 1: Generates code for the RFC 5912 modules, and compiles it into an assembly
		/// of its own. PKIX1Explicit-2009 imports all of them, directly or indirectly.
		/// </summary>
		private static Task<CSharpTests.CSharpResults> GetPkixResults()
		{
			return GetResults(PkixNamespace, null, [], "SHA3\\PKIX1Explicit-2009.asn1");
		}

		/// <summary>
		/// Step 2: Generates code for the SHA-3 and SHAKE modules (RFC 9688 and RFC 8692),
		/// using the RFC 5912 modules as references, and compiles it with a reference to the
		/// assembly compiled in step 1.
		/// </summary>
		private static async Task<CSharpTests.CSharpResults> GetSha3Results()
		{
			CSharpTests.CSharpResults Pkix = await GetPkixResults();

			return await GetResults(Sha3Namespace, pkixReferences, [Pkix.Dll],
				"SHA3\\RFC9688.asn1", "SHA3\\RFC8692.asn1");
		}

		[TestMethod]
		public async Task Test_10_SHA3_Referencing_RFC5912()
		{
			CSharpTests.CSharpResults Pkix = await GetPkixResults();

			AssertSet(
			[
				"AlgorithmInformation-2009",
				"PKIX-CommonTypes-2009",
				"PKIX-X400Address-2009",
				"PKIX1-PSS-OAEP-Algorithms-2009",
				"PKIX1Implicit-2009",
				"PKIXAlgs-2009"
			], Pkix.Settings.Modules);

			CSharpTests.CSharpResults Sha3 = await GetSha3Results();

			// Only code for the SHA-3 and SHAKE modules is generated.

			Assert.HasCount(0, Sha3.Settings.Modules);
			AssertSet(["SHA3-OIDs-2023", "PKIXAlgsForSHAKE-2019"], Sha3.Code.Keys);

			string Sha3OIDs = Sha3.Code["SHA3-OIDs-2023"];
			string Shake = Sha3.Code["PKIXAlgsForSHAKE-2019"];

			StringAssert.Contains(Sha3OIDs, "using Test_Reference_PKIX.AlgorithmInformation_2009;");
			StringAssert.Contains(Sha3OIDs, "using Test_Reference_PKIX.PKIXAlgs_2009;");
			StringAssert.Contains(Sha3OIDs, "public partial class ECDSA_Sig_ValueIdentified : Test_Reference_PKIX.PKIXAlgs_2009.ECDSA_Sig_Value, Test_Reference_PKIX.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value");
			StringAssert.Contains(Shake, "public partial class ECDSA_Sig_ValueIdentified : Test_Reference_PKIX.PKIXAlgs_2009.ECDSA_Sig_Value, Test_Reference_PKIX.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value");
			StringAssert.Contains(Shake, "public partial class RSAPublicKeyIdentified : Test_Reference_PKIX.PKIXAlgs_2009.RSAPublicKey, Test_Reference_PKIX.AlgorithmInformation_2009.IPUBLIC_KEY_KeyValue");

			foreach (string CSharp in Sha3.Code.Values)
			{
				AssertNotContains(CSharp, "class TYPE_IDENTIFIER ");
				AssertNotContains(CSharp, "namespace Test_Reference_SHA3.PKIXAlgs_2009");
				AssertNotContains(CSharp, "namespace Test_Reference_SHA3.AlgorithmInformation_2009");
			}
		}

		[TestMethod]
		[DataRow("1.2.840.10045.4.3.2", PkixNamespace + ".PKIXAlgs_2009.ECDSA_Sig_Value")]
		[DataRow("2.16.840.1.101.3.4.3.10", Sha3Namespace + ".SHA3_OIDs_2023.ECDSA_Sig_ValueIdentified")]
		[DataRow("1.3.6.1.5.5.7.6.32", Sha3Namespace + ".PKIXAlgsForSHAKE_2019.ECDSA_Sig_ValueIdentified")]
		[DataRow("1.3.6.1.5.5.7.6.33", Sha3Namespace + ".PKIXAlgsForSHAKE_2019.ECDSA_Sig_ValueIdentified")]
		public async Task Test_11_SHA3_Signature_Values(string Oid, string ExpectedType)
		{
			// The RFC 5912 types are identified by Object Identifiers used by other tests as
			// well, so these assemblies are not added to the inventory of types, where their
			// types would compete with the types of those tests. Instead, the best type is
			// found among the types of these assemblies implementing the interface, ordered
			// by full name, as in the inventory of types.

			Assembly Pkix = await GetAssembly(PkixNamespace, GetPkixResults, false);
			Assembly Sha3 = await GetAssembly(Sha3Namespace, GetSha3Results, false);

			Type Interface = GetType(Pkix, PkixNamespace + ".AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value");
			SortedDictionary<string, Type> Candidates = [];

			foreach (Assembly A in new Assembly[] { Pkix, Sha3 })
			{
				foreach (Type T in A.GetTypes())
				{
					if (Interface.IsAssignableFrom(T))
						Candidates[T.FullName] = T;
				}
			}

			MethodInfo FindBest = typeof(Types).GetMethod(nameof(Types.FindBest),
				2, [Type.MakeGenericMethodParameter(1), typeof(Type[])]).
				MakeGenericMethod(Interface, typeof(ObjectId));

			IIdentifiableType Best = (IIdentifiableType)FindBest.Invoke(null,
				[new ObjectId(Oid), new List<Type>(Candidates.Values).ToArray()]);

			Assert.IsNotNull(Best, "No type supports " + Oid);

			// ECDSA-Sig-Value ::= SEQUENCE { r INTEGER, s INTEGER }

			AsnReader Reader = new(Convert.FromHexString("3006020101020102"), AsnEncodingRules.DER);
			object Value = Best.CreateInstance(Reader);

			Assert.IsNotNull(Value, "Value not decoded.");
			Assert.AreEqual(ExpectedType, Value.GetType().FullName);
			Assert.AreEqual("1", ReadingTests.GetField(Value, "r").ToString());
			Assert.AreEqual("2", ReadingTests.GetField(Value, "s").ToString());
		}

		#endregion

		#region Helpers

		/// <summary>
		/// Generates code for ASN.1 files, and compiles it into an assembly, if not done.
		/// </summary>
		/// <param name="Namespace">Base namespace, and name of assembly.</param>
		/// <param name="ReferenceFolders">Folders with ASN.1 files used as references.</param>
		/// <param name="References">Images of assemblies compiled previously, from code
		/// generated for modules used as references.</param>
		/// <param name="FileNames">ASN.1 files, relative to the Examples folder.</param>
		/// <returns>Generated code, and compiled assembly.</returns>
		internal static async Task<CSharpTests.CSharpResults> GetResults(string Namespace,
			Asn1ReferenceFolder[] ReferenceFolders, byte[][] References, params string[] FileNames)
		{
			await synchObject.WaitAsync();
			try
			{
				if (!results.TryGetValue(Namespace, out CSharpTests.CSharpResults Result))
				{
					Result = await CSharpTests.GenerateCSharp(Namespace, ReferenceFolders,
						References, FileNames);

					results[Namespace] = Result;
				}

				return Result;
			}
			finally
			{
				synchObject.Release();
			}
		}

		private static Task<Assembly> GetBaseAssembly()
		{
			return GetAssembly(BaseNamespace, GetBaseResults, true);
		}

		private static async Task<Assembly> GetReferencingAssembly()
		{
			await GetBaseAssembly();
			return await GetAssembly(ReferencingNamespace, GetReferencingResults, true);
		}

		/// <summary>
		/// Loads a compiled assembly.
		/// </summary>
		/// <param name="Namespace">Base namespace, and name of assembly.</param>
		/// <param name="GetResults">Generates and compiles the assembly, if not done.</param>
		/// <param name="AddToInventory">If the types of the assembly are added to the
		/// inventory of types, where types identified by Object Identifiers are found when
		/// values are decoded. Only assemblies with Object Identifiers not used by other
		/// tests are added.</param>
		/// <returns>Loaded assembly.</returns>
		internal static async Task<Assembly> GetAssembly(string Namespace,
			Func<Task<CSharpTests.CSharpResults>> GetResults, bool AddToInventory)
		{
			CSharpTests.CSharpResults Results = await GetResults();

			lock (assemblies)
			{
				if (!assemblies.TryGetValue(Namespace, out Assembly A))
				{
					if (assemblies.Count == 0)
					{
						// Assemblies referencing other assemblies loaded from memory, are
						// resolved by name.

						AppDomain.CurrentDomain.AssemblyResolve += (Sender, e) =>
						{
							lock (assemblies)
							{
								return assemblies.TryGetValue(new AssemblyName(e.Name).Name,
									out Assembly Loaded) ? Loaded : null;
							}
						};
					}

					A = Assembly.Load(Results.Dll, Results.Pdb);
					assemblies[Namespace] = A;

					// Types identified by Object Identifiers are found using the inventory
					// of types.

					if (AddToInventory)
						Types.Initialize(A);
				}

				return A;
			}
		}

		internal static Type GetType(Assembly A, string TypeName)
		{
			Type T = A.GetType(TypeName);
			Assert.IsNotNull(T, "Type not found: " + TypeName);
			return T;
		}

		internal static void AssertNotContains(string Value, string Substring)
		{
			Assert.IsFalse(Value.Contains(Substring, StringComparison.Ordinal),
				"Unexpected: " + Substring);
		}

		internal static void AssertSet(string[] Expected, IEnumerable<string> Actual)
		{
			List<string> Sorted = [.. Actual];

			Array.Sort(Expected, StringComparer.Ordinal);
			Sorted.Sort(StringComparer.Ordinal);

			Assert.AreEqual(string.Join(", ", Expected), string.Join(", ", Sorted));
		}

		internal static void SetField(object Object, string Name, object Value)
		{
			FieldInfo Field = Object.GetType().GetField(Name);
			Assert.IsNotNull(Field, "Field not found: " + Name);

			Field.SetValue(Object, Value);
		}

		/// <summary>
		/// Asserts two values are equal, regardless of which value is compared with the
		/// other, and that they have the same hash codes.
		/// </summary>
		internal static void AssertEqualValues(object Value1, object Value2)
		{
			Assert.IsTrue(Value1.Equals(Value2), Value1.GetType().FullName + " not equal to " + Value2.GetType().FullName);
			Assert.IsTrue(Value2.Equals(Value1), Value2.GetType().FullName + " not equal to " + Value1.GetType().FullName);
			Assert.AreEqual(Value1.GetHashCode(), Value2.GetHashCode(), "Hash codes differ.");
		}

		/// <summary>
		/// Asserts two values are different, regardless of which value is compared with the
		/// other.
		/// </summary>
		internal static void AssertDifferentValues(object Value1, object Value2)
		{
			Assert.IsFalse(Value1.Equals(Value2), Value1.GetType().FullName + " equal to " + Value2.GetType().FullName);
			Assert.IsFalse(Value2.Equals(Value1), Value2.GetType().FullName + " equal to " + Value1.GetType().FullName);
		}

		#endregion
	}
}
