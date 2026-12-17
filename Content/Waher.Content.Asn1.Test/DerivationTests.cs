using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Numerics;
using System.Reflection;
using System.Threading.Tasks;
using Waher.Runtime.Inventory;

namespace Waher.Content.Asn1.Test
{
	/// <summary>
	/// Tests generating code for types identified by the same Object Identifiers as older
	/// types, defined in modules imported directly or indirectly (including modules used as
	/// references):
	///
	/// Classes of types extending older types with optional components, derive from the
	/// classes of the older types, and only declare the components added. They are better at
	/// supporting the Object Identifiers than the classes they derive from. Classes of older
	/// types generated in the same run are obsolete for these Object Identifiers. Classes of
	/// older types are reused for identical types. Other types are generated as unrelated
	/// classes.
	///
	/// Instances of the classes of newer types, without values for the components added, are
	/// equal to the corresponding instances of the classes of the older types, regardless of
	/// which instance is compared with the other.
	///
	/// The code generated for the module used as a reference, is compiled into an assembly
	/// of its own first. The code generated for the modules deriving types from it, is then
	/// compiled with a reference to this assembly.
	/// </summary>
	[TestClass]
	public class DerivationTests
	{
		private const string BaseNamespace = "Test_Derivation_Base";
		private const string DerivingNamespace = "Test_Derivation_Deriving";
		private const string BaseModule = BaseNamespace + ".DerivationBase.";
		private const string ExtensionModule = DerivingNamespace + ".DerivationExtension.";
		private const string DerivingModule = DerivingNamespace + ".Deriving.";

		private const string IdExtendedAlg = "1.3.6.1.4.1.99999.20.1.1";
		private const string IdIdenticalAlg = "1.3.6.1.4.1.99999.20.1.2";
		private const string IdChoiceAlg = "1.3.6.1.4.1.99999.20.1.3";
		private const string IdReidentifiedAlg = "1.3.6.1.4.1.99999.20.1.4";
		private const string IdChangedAlg = "1.3.6.1.4.1.99999.20.1.5";
		private const string IdRestrictedAlg = "1.3.6.1.4.1.99999.20.1.6";
		private const string IdContractedAlg = "1.3.6.1.4.1.99999.20.1.7";
		private const string IdMandatoryAlg = "1.3.6.1.4.1.99999.20.1.8";
		private const string IdChainAlg = "1.3.6.1.4.1.99999.20.1.9";
		private const string IdSetAlg = "1.3.6.1.4.1.99999.20.1.10";
		private const string IdNewAlg = "1.3.6.1.4.1.99999.20.1.100";

		private static readonly Asn1ReferenceFolder[] baseReferences =
		[
			new Asn1ReferenceFolder("Examples\\Derivation\\Base", BaseNamespace)
		];

		/// <summary>
		/// Step 1: Generates code for the module used as a reference, and compiles it into an
		/// assembly of its own.
		/// </summary>
		private static Task<CSharpTests.CSharpResults> GetBaseResults()
		{
			return ReferenceTests.GetResults(BaseNamespace, null, [],
				"Derivation\\Base\\DerivationBase.asn1");
		}

		/// <summary>
		/// Step 2: Generates code for the module deriving types from the types of the module
		/// compiled in step 1 (and for the module it imports from its own folder), and
		/// compiles it, with a reference to the assembly compiled in step 1.
		/// </summary>
		private static async Task<CSharpTests.CSharpResults> GetDerivingResults()
		{
			CSharpTests.CSharpResults Base = await GetBaseResults();

			return await ReferenceTests.GetResults(DerivingNamespace, baseReferences, [Base.Dll],
				"Derivation\\Deriving.asn1");
		}

		private static Task<Assembly> GetBaseAssembly()
		{
			return ReferenceTests.GetAssembly(BaseNamespace, GetBaseResults, true);
		}

		private static async Task<Assembly> GetDerivingAssembly()
		{
			await GetBaseAssembly();
			return await ReferenceTests.GetAssembly(DerivingNamespace, GetDerivingResults, true);
		}

		[TestMethod]
		public async Task Test_01_Generated_Modules()
		{
			CSharpTests.CSharpResults Base = await GetBaseResults();

			// Types of modules not importing modules with types identified by the same
			// Object Identifiers, are generated as usual. Types extending them are not
			// known when their code is generated.

			ReferenceTests.AssertNotContains(Base.CSharp, "Grade.Excellent");
			ReferenceTests.AssertNotContains(Base.CSharp, "Grade.Perfect");
			ReferenceTests.AssertNotContains(Base.CSharp, "Grade.Barely");

			CSharpTests.CSharpResults Deriving = await GetDerivingResults();

			// Modules imported from the folder of the module are generated together with
			// it. Modules used as references are not.

			ReferenceTests.AssertSet(["DerivationExtension"], Deriving.Settings.Modules);
			ReferenceTests.AssertSet(["Deriving", "DerivationExtension"], Deriving.Code.Keys);

			// Classes of types extended by types generated in the same run, are obsolete.

			StringAssert.Contains(Deriving.Code["DerivationExtension"], "return Waher.Runtime.Inventory.Grade.Barely;");
			ReferenceTests.AssertNotContains(Deriving.Code["Deriving"], "Grade.Barely");
		}

		[TestMethod]
		public async Task Test_02_Derived_Class()
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Deriving = await GetDerivingAssembly();

			Type Older = ReferenceTests.GetType(Base, BaseModule + "ExtendedParameters");
			Type Newer = ReferenceTests.GetType(Deriving, DerivingModule + "ExtendedParameters");

			// The class of the type extending the older type derives from the class of the
			// older type, and only declares the component added.

			Assert.AreEqual(Older, Newer.BaseType);
			AssertDeclaredFields(Older, "rounds", "label");
			AssertDeclaredFields(Newer, "salt");

			// The static method creating instances of the class of the older type, is hidden
			// by a method creating instances of the class of the newer type.

			MethodInfo Create = Newer.GetMethod("Create", BindingFlags.Public |
				BindingFlags.Static | BindingFlags.DeclaredOnly, [typeof(AsnReader)]);

			Assert.IsNotNull(Create);
			Assert.AreEqual(Newer, Create.ReturnType);

			// SET types are extended in the same way.

			Older = ReferenceTests.GetType(Base, BaseModule + "SetParameters");
			Newer = ReferenceTests.GetType(Deriving, DerivingModule + "SetParameters");

			Assert.AreEqual(Older, Newer.BaseType);
			AssertDeclaredFields(Older, "number", "text");
			AssertDeclaredFields(Newer, "flag");

			CSharpTests.CSharpResults Results = await GetDerivingResults();
			string CSharp = Results.Code["Deriving"];

			// Names defined in multiple modules are qualified.

			StringAssert.Contains(CSharp, "public partial class ExtendedParameters : Test_Derivation_Base.DerivationBase.ExtendedParameters, Test_Derivation_Base.DerivationBase.IALGORITHM_Params");
			StringAssert.Contains(CSharp, "public new static Test_Derivation_Deriving.Deriving.ExtendedParameters Create(Asn1F.AsnReader Reader)");
			StringAssert.Contains(CSharp, "return Waher.Runtime.Inventory.Grade.Excellent;");
		}

		[TestMethod]
		public async Task Test_03_Derived_Class_Chain()
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Deriving = await GetDerivingAssembly();

			Type Oldest = ReferenceTests.GetType(Base, BaseModule + "ChainParameters");
			Type Older = ReferenceTests.GetType(Deriving, ExtensionModule + "ChainParameters");
			Type Newer = ReferenceTests.GetType(Deriving, DerivingModule + "ChainParameters");

			// Types can extend types defined in modules for which code is generated in the
			// same run, that in turn extend types defined in modules used as references.

			Assert.AreEqual(Oldest, Older.BaseType);
			Assert.AreEqual(Older, Newer.BaseType);

			AssertDeclaredFields(Oldest, "first");
			AssertDeclaredFields(Older, "second");
			AssertDeclaredFields(Newer, "third");
		}

		[TestMethod]
		public async Task Test_04_Identical_Classes()
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Deriving = await GetDerivingAssembly();

			// No classes are generated for types identical to older types, identified by the
			// same Object Identifiers.

			Assert.IsNull(Deriving.GetType(DerivingModule + "IdenticalParameters"));
			Assert.IsNull(Deriving.GetType(DerivingModule + "IdenticalChoice"));

			// References to them use the classes of the older types.

			Type Message = ReferenceTests.GetType(Deriving, DerivingModule + "Message");

			Assert.AreEqual(ReferenceTests.GetType(Base, BaseModule + "IdenticalParameters"),
				Message.GetField("identical").FieldType);

			Assert.AreEqual(ReferenceTests.GetType(Base, BaseModule + "IdenticalChoice"),
				Message.GetField("choice").FieldType);

			CSharpTests.CSharpResults Results = await GetDerivingResults();
			string CSharp = Results.Code["Deriving"];

			ReferenceTests.AssertNotContains(CSharp, "class IdenticalParameters ");
			ReferenceTests.AssertNotContains(CSharp, "class IdenticalChoice ");

			StringAssert.Contains(CSharp, "this.Params = new Test_Derivation_Base.DerivationBase.IdenticalParameters();");
			StringAssert.Contains(CSharp, "this.Params = new Test_Derivation_Base.DerivationBase.IdenticalChoice();");

			// Identical types also identified by Object Identifiers the classes of the older
			// types do not support, derive from them without declaring any components.

			Type Older = ReferenceTests.GetType(Base, BaseModule + "ReidentifiedParameters");
			Type Newer = ReferenceTests.GetType(Deriving, DerivingModule + "ReidentifiedParameters");

			Assert.AreEqual(Older, Newer.BaseType);
			AssertDeclaredFields(Newer);
		}

		[TestMethod]
		[DataRow("ChangedParameters")]
		[DataRow("RestrictedParameters")]
		[DataRow("ContractedParameters")]
		[DataRow("MandatoryParameters")]
		public async Task Test_05_Unrelated_Classes(string TypeName)
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Deriving = await GetDerivingAssembly();

			// Values of the older types are not values of the newer types: The classes are
			// unrelated, and derive from the partial abstract base class of the class of
			// information objects identifying them.

			Type Older = ReferenceTests.GetType(Base, BaseModule + TypeName);
			Type Newer = ReferenceTests.GetType(Deriving, DerivingModule + TypeName);
			Type ParamsBase = ReferenceTests.GetType(Base, BaseModule + "ALGORITHM_Params");

			Assert.AreEqual(ParamsBase, Older.BaseType);
			Assert.AreEqual(ParamsBase, Newer.BaseType);
		}

		[TestMethod]
		[DataRow(BaseModule + "ExtendedParameters", IdExtendedAlg, Grade.Ok)]
		[DataRow(DerivingModule + "ExtendedParameters", IdExtendedAlg, Grade.Excellent)]
		[DataRow(BaseModule + "ChainParameters", IdChainAlg, Grade.Ok)]
		[DataRow(ExtensionModule + "ChainParameters", IdChainAlg, Grade.Barely)]
		[DataRow(DerivingModule + "ChainParameters", IdChainAlg, Grade.Perfect)]
		[DataRow(BaseModule + "SetParameters", IdSetAlg, Grade.Ok)]
		[DataRow(DerivingModule + "SetParameters", IdSetAlg, Grade.Excellent)]
		[DataRow(BaseModule + "ReidentifiedParameters", IdReidentifiedAlg, Grade.Ok)]
		[DataRow(BaseModule + "ReidentifiedParameters", IdNewAlg, Grade.NotAtAll)]
		[DataRow(DerivingModule + "ReidentifiedParameters", IdReidentifiedAlg, Grade.Excellent)]
		[DataRow(DerivingModule + "ReidentifiedParameters", IdNewAlg, Grade.Ok)]
		[DataRow(BaseModule + "IdenticalParameters", IdIdenticalAlg, Grade.Ok)]
		[DataRow(BaseModule + "IdenticalChoice", IdChoiceAlg, Grade.Ok)]
		[DataRow(BaseModule + "ChangedParameters", IdChangedAlg, Grade.Ok)]
		[DataRow(DerivingModule + "ChangedParameters", IdChangedAlg, Grade.Ok)]
		[DataRow(BaseModule + "RestrictedParameters", IdRestrictedAlg, Grade.Ok)]
		[DataRow(DerivingModule + "RestrictedParameters", IdRestrictedAlg, Grade.Ok)]
		[DataRow(BaseModule + "ContractedParameters", IdContractedAlg, Grade.Ok)]
		[DataRow(DerivingModule + "ContractedParameters", IdContractedAlg, Grade.Ok)]
		[DataRow(BaseModule + "MandatoryParameters", IdMandatoryAlg, Grade.Ok)]
		[DataRow(DerivingModule + "MandatoryParameters", IdMandatoryAlg, Grade.Ok)]
		public async Task Test_06_Grades(string TypeName, string Oid, Grade Expected)
		{
			// Classes of newer types are better at supporting the Object Identifiers of
			// older types, than the classes they derive from. Classes known to be superseded
			// by classes of newer types when generated, are obsolete (the class of the
			// extension module, superseded by the class of the deriving module). Classes
			// compiled previously cannot know.

			Type T = await GetTestType(TypeName);
			IIdentifiableType Instance = (IIdentifiableType)Activator.CreateInstance(T);

			Assert.AreEqual(Expected, Instance.Supports(new ObjectId(Oid)));
		}

		[TestMethod]
		public async Task Test_07_Decode_Older_Values()
		{
			// Values encoded using the older type, are decoded using the class of the newer
			// type, which is also an instance of the class of the older type.

			object Parameters = await DecodeParameters(IdExtendedAlg, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteInteger(10);
					Writer.WriteCharacterString(UniversalTagNumber.UTF8String, "Label");
				}
			});

			await AssertInstanceOf(Parameters, DerivingModule + "ExtendedParameters",
				BaseModule + "ExtendedParameters");

			Assert.AreEqual("10", ReadingTests.GetField(Parameters, "rounds").ToString());
			Assert.AreEqual("Label", ReadingTests.GetField(Parameters, "label"));
			Assert.IsNull(ReadingTests.GetField(Parameters, "salt"));
		}

		[TestMethod]
		public async Task Test_08_Decode_Newer_Values()
		{
			object Parameters = await DecodeParameters(IdExtendedAlg, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteInteger(10);
					Writer.WriteOctetString([1, 2, 3]);
				}
			});

			await AssertInstanceOf(Parameters, DerivingModule + "ExtendedParameters",
				BaseModule + "ExtendedParameters");

			Assert.AreEqual("10", ReadingTests.GetField(Parameters, "rounds").ToString());
			Assert.IsNull(ReadingTests.GetField(Parameters, "label"));
			Assert.AreEqual("010203", Convert.ToHexString((byte[])ReadingTests.GetField(Parameters, "salt")));
		}

		[TestMethod]
		public async Task Test_09_Decode_Chain()
		{
			object Parameters = await DecodeParameters(IdChainAlg, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteInteger(1);
					Writer.WriteInteger(2);
					Writer.WriteInteger(3);
				}
			});

			await AssertInstanceOf(Parameters, DerivingModule + "ChainParameters",
				ExtensionModule + "ChainParameters", BaseModule + "ChainParameters");

			Assert.AreEqual("1", ReadingTests.GetField(Parameters, "first").ToString());
			Assert.AreEqual("2", ReadingTests.GetField(Parameters, "second").ToString());
			Assert.AreEqual("3", ReadingTests.GetField(Parameters, "third").ToString());
		}

		[TestMethod]
		public async Task Test_10_Decode_Set()
		{
			object Parameters = await DecodeParameters(IdSetAlg, Writer =>
			{
				using (Writer.PushSetOf())
				{
					Writer.WriteInteger(1, new Asn1Tag(TagClass.ContextSpecific, 0));
					Writer.WriteBoolean(true, new Asn1Tag(TagClass.ContextSpecific, 2));
				}
			});

			await AssertInstanceOf(Parameters, DerivingModule + "SetParameters",
				BaseModule + "SetParameters");

			Assert.AreEqual("1", ReadingTests.GetField(Parameters, "number").ToString());
			Assert.IsNull(ReadingTests.GetField(Parameters, "text"));
			Assert.AreEqual(true, ReadingTests.GetField(Parameters, "flag"));
		}

		[TestMethod]
		public async Task Test_11_Decode_Identical()
		{
			Construct Message = await DecodeMessage(IdIdenticalAlg, WriteIdenticalParameters,
				Writer =>
				{
					WriteIdenticalParameters(Writer);

					using (Writer.PushSequence(new Asn1Tag(TagClass.ContextSpecific, 0, true)))
					{
						Writer.WriteCharacterString(UniversalTagNumber.UTF8String, "Text");
					}
				});

			object Algorithm = ReadingTests.GetField(Message, "algorithm");
			object Parameters = ReadingTests.GetField(Algorithm, "parameters");
			object Identical = ReadingTests.GetField(Message, "identical");
			object Choice = ReadingTests.GetField(Message, "choice");

			Assert.AreEqual(BaseModule + "IdenticalParameters", Parameters.GetType().FullName);
			Assert.AreEqual(BaseModule + "IdenticalParameters", Identical.GetType().FullName);
			Assert.AreEqual(BaseModule + "IdenticalChoice", Choice.GetType().FullName);

			Assert.AreEqual(true, ReadingTests.GetField(Identical, "flag"));
			Assert.AreEqual("5", ReadingTests.GetField(Identical, "size").ToString());
			Assert.AreEqual("Text", ReadingTests.GetField(Choice, "text"));
		}

		[TestMethod]
		[DataRow(IdReidentifiedAlg)]
		[DataRow(IdNewAlg)]
		public async Task Test_12_Decode_Reidentified(string Oid)
		{
			object Parameters = await DecodeParameters(Oid, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteInteger(7);
				}
			});

			await AssertInstanceOf(Parameters, DerivingModule + "ReidentifiedParameters",
				BaseModule + "ReidentifiedParameters");

			Assert.AreEqual("7", ReadingTests.GetField(Parameters, "value").ToString());
		}

		[TestMethod]
		public async Task Test_13_Equals_Derived_Class()
		{
			object Older = await CreateValue(BaseModule + "ExtendedParameters",
				("rounds", new BigInteger(10)), ("label", "Label"));
			object Newer = await CreateValue(DerivingModule + "ExtendedParameters",
				("rounds", new BigInteger(10)), ("label", "Label"));

			// Instances of the class of the newer type, without values for the components
			// added, are equal to the corresponding instances of the class of the older type.

			ReferenceTests.AssertEqualValues(Older, Newer);

			// Components inherited are compared.

			ReferenceTests.SetField(Newer, "label", "Other");
			ReferenceTests.AssertDifferentValues(Older, Newer);

			// Values of components added make the values different.

			ReferenceTests.SetField(Newer, "label", "Label");
			ReferenceTests.SetField(Newer, "salt", new byte[] { 1, 2, 3 });
			ReferenceTests.AssertDifferentValues(Older, Newer);

			// Instances of the class of the newer type compare all components.

			object Newer2 = await CreateValue(DerivingModule + "ExtendedParameters",
				("rounds", new BigInteger(10)), ("label", "Label"));

			ReferenceTests.AssertDifferentValues(Newer, Newer2);

			ReferenceTests.SetField(Newer2, "salt", new byte[] { 1, 2, 3 });
			ReferenceTests.AssertEqualValues(Newer, Newer2);
		}

		[TestMethod]
		public async Task Test_14_Equals_Derived_Class_Chain()
		{
			object Oldest = await CreateValue(BaseModule + "ChainParameters", ("first", new BigInteger(1)));
			object Older = await CreateValue(ExtensionModule + "ChainParameters", ("first", new BigInteger(1)));
			object Newer = await CreateValue(DerivingModule + "ChainParameters", ("first", new BigInteger(1)));

			ReferenceTests.AssertEqualValues(Oldest, Older);
			ReferenceTests.AssertEqualValues(Oldest, Newer);
			ReferenceTests.AssertEqualValues(Older, Newer);

			// Values of components added by a type in the chain, make its values different
			// from the values of the types before it.

			ReferenceTests.SetField(Older, "second", new BigInteger(2));
			ReferenceTests.SetField(Newer, "second", new BigInteger(2));

			ReferenceTests.AssertDifferentValues(Oldest, Older);
			ReferenceTests.AssertDifferentValues(Oldest, Newer);
			ReferenceTests.AssertEqualValues(Older, Newer);

			ReferenceTests.SetField(Newer, "third", new BigInteger(3));

			ReferenceTests.AssertDifferentValues(Oldest, Newer);
			ReferenceTests.AssertDifferentValues(Older, Newer);
		}

		[TestMethod]
		public async Task Test_15_Equals_Derived_Set()
		{
			object Older = await CreateValue(BaseModule + "SetParameters",
				("number", new BigInteger(1)), ("text", "Text"));
			object Newer = await CreateValue(DerivingModule + "SetParameters",
				("number", new BigInteger(1)), ("text", "Text"));

			ReferenceTests.AssertEqualValues(Older, Newer);

			ReferenceTests.SetField(Newer, "flag", true);
			ReferenceTests.AssertDifferentValues(Older, Newer);
		}

		[TestMethod]
		public async Task Test_16_Equals_Reidentified()
		{
			// Classes deriving from classes of older types without declaring any components,
			// have the same values as the classes they derive from.

			object Older = await CreateValue(BaseModule + "ReidentifiedParameters", ("value", new BigInteger(7)));
			object Newer = await CreateValue(DerivingModule + "ReidentifiedParameters", ("value", new BigInteger(7)));

			ReferenceTests.AssertEqualValues(Older, Newer);

			ReferenceTests.SetField(Newer, "value", new BigInteger(8));
			ReferenceTests.AssertDifferentValues(Older, Newer);
		}

		[TestMethod]
		public async Task Test_17_Equals_Information_Objects()
		{
			// Classes of information objects derive from the class of the information object
			// class, without overriding the Equals method.

			object Object1 = await CreateValue(BaseModule + "extendedAlg");
			object Object2 = await CreateValue(BaseModule + "extendedAlg");
			object Object3 = await CreateValue(BaseModule + "identicalAlg");
			object Generic = await CreateValue(BaseModule + "ALGORITHM",
				("id", ReadingTests.GetField(Object1, "id")),
				("Params", ReadingTests.GetField(Object1, "Params")));

			ReferenceTests.AssertEqualValues(Object1, Object2);
			ReferenceTests.AssertEqualValues(Object1, Generic);
			ReferenceTests.AssertDifferentValues(Object1, Object3);
			ReferenceTests.AssertDifferentValues(Generic, Object3);
		}

		private static async Task<object> CreateValue(string TypeName,
			params (string, object)[] Fields)
		{
			object Result = Activator.CreateInstance(await GetTestType(TypeName));

			foreach ((string Name, object Value) in Fields)
				ReferenceTests.SetField(Result, Name, Value);

			return Result;
		}

		private static async Task<Type> GetTestType(string TypeName)
		{
			Assembly Base = await GetBaseAssembly();
			Assembly Deriving = await GetDerivingAssembly();

			return TypeName.StartsWith(BaseNamespace + ".") ?
				ReferenceTests.GetType(Base, TypeName) :
				ReferenceTests.GetType(Deriving, TypeName);
		}

		private static void WriteIdenticalParameters(AsnWriter Writer)
		{
			using (Writer.PushSequence())
			{
				Writer.WriteBoolean(true);
				Writer.WriteInteger(5);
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
			Action<AsnWriter> WriteParameters, Action<AsnWriter> WriteComponents)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);

			using (Writer.PushSequence())
			{
				using (Writer.PushSequence())
				{
					Writer.WriteObjectIdentifier(AlgorithmOid);
					WriteParameters?.Invoke(Writer);
				}

				WriteComponents?.Invoke(Writer);
			}

			byte[] Encoded = Writer.Encode();

			Assembly Deriving = await GetDerivingAssembly();
			Type MessageType = ReferenceTests.GetType(Deriving, DerivingModule + "Message");
			Construct Message = (Construct)ReadingTests.Create(MessageType, Encoded, AsnEncodingRules.DER);

			// Decoded values are encoded using their types.

			Writer = new AsnWriter(AsnEncodingRules.DER);
			Message.Write(Writer);

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(Writer.Encode()));

			return Message;
		}

		private static async Task AssertInstanceOf(object Value, string ExpectedType,
			params string[] BaseTypes)
		{
			Assert.AreEqual(ExpectedType, Value.GetType().FullName);

			foreach (string TypeName in BaseTypes)
				Assert.IsInstanceOfType(Value, await GetTestType(TypeName));
		}

		private static void AssertDeclaredFields(Type T, params string[] Expected)
		{
			List<string> Declared = [];

			foreach (FieldInfo Field in T.GetFields(BindingFlags.Public | BindingFlags.Instance |
				BindingFlags.DeclaredOnly))
			{
				Declared.Add(Field.Name);
			}

			ReferenceTests.AssertSet(Expected, Declared);
		}
	}
}
