using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Reflection;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Test
{
	[TestClass]
	public class WritingTests
	{
		private static readonly Dictionary<string, Assembly> assemblies = [];

		[TestMethod]
		[DataRow("V06_unicode_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V07_name16_astral_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V07_name16_astral_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V07_name16_astral_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V08_payload_order_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V08_payload_order_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V08_payload_order_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V09_minus1_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V09_minus1_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V09_minus1_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V10_minus128_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V10_minus128_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V10_minus128_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V11_minus129_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V11_minus129_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V11_minus129_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V12_plus127_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V12_plus127_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V12_plus127_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V13_plus255_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V13_plus255_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V13_plus255_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V14_plus256_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V14_plus256_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V14_plus256_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V15_big_positive_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V15_big_positive_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V15_big_positive_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V16_big_negative_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V16_big_negative_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V16_big_negative_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V17_message1000_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V17_message1000_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V17_message1000_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V18_message1001_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V18_message1001_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V18_message1001_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V19_utf8_fragment_split_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V19_utf8_fragment_split_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V19_utf8_fragment_split_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V20_payload_long_unicode_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V20_payload_long_unicode_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V20_payload_long_unicode_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V21_payload_many_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V21_payload_many_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V21_payload_many_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V22_controls_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V22_controls_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V22_controls_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V23_one_astral_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V23_one_astral_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V23_one_astral_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V24_payload1000_1001_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V24_payload1000_1001_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V24_payload1000_1001_DER.bin", AsnEncodingRules.DER)]
		[DataRow("B01_explicit_default.bin", AsnEncodingRules.BER)]
		[DataRow("B02_outer_indefinite_mixed.bin", AsnEncodingRules.BER)]
		[DataRow("B03_speed_indefinite.bin", AsnEncodingRules.BER)]
		[DataRow("B04_payload_indefinite.bin", AsnEncodingRules.BER)]
		[DataRow("B05_constructed_name.bin", AsnEncodingRules.BER)]
		[DataRow("B06_nested_constructed_message.bin", AsnEncodingRules.BER)]
		[DataRow("B07_constructed_payload_string.bin", AsnEncodingRules.BER)]
		[DataRow("B08_nonminimal_outer_length.bin", AsnEncodingRules.BER)]
		[DataRow("B09_explicit_default_cer_framing.bin", AsnEncodingRules.BER)]
		[DataRow("C01_primitive_1001.bin", AsnEncodingRules.BER)]
		[DataRow("C02_constructed_short.bin", AsnEncodingRules.BER)]
		[DataRow("C03_fragment999.bin", AsnEncodingRules.BER)]
		[DataRow("C04_definite_payload.bin", AsnEncodingRules.BER)]
		[DataRow("C05_definite_choice_wrapper.bin", AsnEncodingRules.BER)]
		[DataRow("V01_minimum_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V01_minimum_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V01_minimum_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V02_mph100_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V02_mph100_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V02_mph100_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V03_kmph128_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V03_kmph128_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V03_kmph128_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V04_message_empty_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V04_message_empty_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V04_message_empty_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V05_name16_ascii_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V05_name16_ascii_CER.bin", AsnEncodingRules.CER)]
		[DataRow("V05_name16_ascii_DER.bin", AsnEncodingRules.DER)]
		[DataRow("V06_unicode_BER.bin", AsnEncodingRules.BER)]
		[DataRow("V06_unicode_CER.bin", AsnEncodingRules.CER)]
		public async Task Test_01_WorldSchema(string Binary, AsnEncodingRules Rules)
		{
			Construct Parsed = await ReadingTests.Read("World-Schema.asn1",
				"Test_01_WorldSchema", "World_Schema", "Rocket",
				"Binaries\\World-Schema\\" + Binary, Rules);

			byte[] Encoded = Write(Parsed, Rules);
			Assert.IsNotNull(Encoded);
		}

		[TestMethod]
		[DataRow("Record", "304B020105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109")]
		[DataRow("Record", "3039020105A0030201068103616263A2030101FF010100A40B30090201FFA0040202012CA500A6023100A708020101A003020102A9050C0368656A")]
		[DataRow("Record", "304C020105A0030201068103616263A2030101FFA304040201023003020109A405A003020100A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109")]
		[DataRow("Tagged", "304141010162030C014C630302012E640A300841010262030C0145800103A103410104A2030C0152A30562030C0157A40A300841010562030C0158C5010666030101FF")]
		[DataRow("Region", "63080C064575726F7065")]
		[DataRow("Envelope", "640E300C41010762070C05536576656E")]
		public async Task Test_02_TaggingExplicit(string TypeName, string Encoded)
		{
			await Write("TaggingExplicit.asn1", "Test_02_TaggingExplicit", "TaggingExplicit", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("Record", "304A0201FE800203E8A103020103A207A30506032A0304A306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF")]
		[DataRow("Record", "30250201FE800203E8A103020103A208A206020107020108A306020101020102A400A7030101FF")]
		[DataRow("Record", "304A0201FE800203E8A103020103A207810548656C6C6FA306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF")]
		[DataRow("Message", "302E630B4101016203020102800103A0084101046203020105A10D630B4101066203020107800108300641010941010A")]
		[DataRow("Envelope", "630841010B620302010C")]
		public async Task Test_03_TaggingImplicit(string TypeName, string Encoded)
		{
			await Write("TaggingImplicit.asn1", "Test_03_TaggingImplicit", "TaggingImplicit", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("Record", "3024800101810154A206A2048102496EA309020101020102020103A406800104810105850100")]
		[DataRow("Record", "301780019CA208A106800101810102A300A406800103810104")]
		[DataRow("Record", "3019800100A204800200FFA303020100A4068001008101008501FF")]
		[DataRow("PartiallyTagged", "3013020101850102A603020103A7038001FF010100")]
		public async Task Test_04_TaggingAutomatic(string TypeName, string Encoded)
		{
			await Write("TaggingAutomatic.asn1", "Test_04_TaggingAutomatic", "TaggingAutomatic", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("PKIX1Explicit88", "AlgorithmIdentifier", "300A06082A8648CE3D040302")]
		[DataRow("PKIX1Explicit88", "Validity", "301E170D3236313133303138343131335A170D3237313133303138343131335A")]
		[DataRow("PKIX1Explicit88", "SubjectPublicKeyInfo", "3059301306072A8648CE3D020106082A8648CE3D03010703420004F377BE861F5ACAC3701FCBBFF812AA27B3651DD7C4052C847429C5572670ECA66F78F7A51090D81CA34FC513BBA1326AD7154BAAE0A2C3785217B8F8287DFEEA")]
		[DataRow("PKIX1Explicit88", "Extension", "30120603551D130101FF040830060101FF020102")]
		[DataRow("PKIX1Explicit88", "Name", "30283114301206035504030C0B416C7465726E61746976653110300E060355040A0C074578616D706C65")]
		[DataRow("PKIX1Implicit88", "GeneralName", "820B6578616D706C652E6F7267")]
		[DataRow("PKIX1Implicit88", "GeneralName", "8704C0000201")]
		[DataRow("PKIX1Implicit88", "GeneralName", "811074657374406578616D706C652E6F7267")]
		[DataRow("PKIX1Implicit88", "GeneralName", "861468747470733A2F2F6578616D706C652E6F72672F")]
		[DataRow("PKIX1Implicit88", "GeneralName", "A42A30283114301206035504030C0B416C7465726E61746976653110300E060355040A0C074578616D706C65")]
		[DataRow("PKIX1Implicit88", "GeneralName", "A00E06032A0304A0070C054F74686572")]
		[DataRow("PKIX1Implicit88", "AuthorityKeyIdentifier", "30168014B6D867E359CF1539327ED5AC4029CF3389DB3D23")]
		[DataRow("PKIX1Implicit88", "BasicConstraints", "30060101FF020102")]
		[DataRow("PKIX1Implicit88", "DistributionPoint", "3020A01EA01C861A687474703A2F2F6578616D706C652E6F72672F63726C2E646572")]
		[DataRow("PKIX1Implicit88", "PolicyInformation", "300606042A030405")]
		public async Task Test_05_X509(string ModuleName, string TypeName, string Encoded)
		{
			await Write("X509\\PKIXCRMF.asn1", "Test_05_X509", ModuleName, TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("ClassIdentifiedBy", "integerPayload", "PAYLOAD", "300A80032A0301A103020100")]
		[DataRow("ClassIdentifiedBy", "recordPayload", null, "300F80032A0302A1083006800100810100")]
		[DataRow("ClassIdentifiedBy2", "unnamed1", "PAYLOAD", "300A80032A0303A103010100")]
		[DataRow("ClassDefaultSyntaxTypeField", "integerPayload", "PAYLOAD", "300A80032A0301A103020100")]
		[DataRow("ClassTypeFieldOptional", "sha1", "ALGORITHM_IDENTIFIER", "300780052B0E03021A")]
		[DataRow("ClassTypeFieldOptional", "ed25519", "ALGORITHM_IDENTIFIER", "300580032B6570")]
		[DataRow("ClassValueReference", "aliasPayload", "PAYLOAD", "300A80032A0301A103010100")]
		[DataRow("ClassFieldReferences", "numberSetting", "SETTING", "300AA003020100A10302012A")]
		[DataRow("ClassFieldReferences", "flagSetting", "SETTING", "300AA003010100A1030101FF")]
		[DataRow("ClassValueFieldInlineType", "origin", "POINT_CLASS", "300B800101A106800100810100")]
		[DataRow("ClassValueFieldInlineType", "unit", "POINT_CLASS", "300B800102A106800101810101")]
		[DataRow("ClassObjectSets", "caseIgnoreMatch", "MATCHING_RULE", "30058003550D02")]
		[DataRow("ClassObjectSets", "commonName", "ATTRIBUTE", "300CA0058003550D028103550403")]
		[DataRow("ClassObjectSets", "top", "OBJECT_CLASS", "3018810100A20730058103550400A4050C03746F708503550600")]
		[DataRow("ClassObjectSets", "person", "OBJECT_CLASS", "304FA01A3018810100A20730058103550400A4050C03746F708503550600A20E300CA0058003550D028103550403A31C300CA0058003550D028103550403300CA0058003550D02810355040D8503550606")]
		[DataRow("ClassValueSets", "meter", "UNIT", "300F800101A10A0C016D0C056D65746572")]
		[DataRow("ClassValueSets", "unnamed1", "UNIT", "3009800102A1040C026B6D")]
		[DataRow("ClassValueSets", "length", "QUANTITY", "3031A01C300F800101A10A0C016D0C056D657465723009800102A1040C026B6DA10902010102010A02016482064C656E677468")]
		[DataRow("ClassValueSets", "span", "RANGE", "300FA00602010002010AA1053003800103")]
		public async Task Test_06_ClassObjects(string ModuleName, string ObjectName,
			string ClassName, string Encoded)
		{
			string Namespace = "Test_06_" + ModuleName;
			Type T = await ReadingTests.GetCompiledType(ModuleName + ".asn1", Namespace,
				ModuleName, ObjectName);

			Construct Instance = (Construct)Activator.CreateInstance(T);
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Instance.Write(Writer);

			byte[] Bin = Writer.Encode();
			Assert.AreEqual(Encoded, Convert.ToHexString(Bin));

			if (!string.IsNullOrEmpty(ClassName))
			{
				Construct Parsed = await ReadingTests.Read(ModuleName + ".asn1", Namespace,
					ModuleName, ClassName, Bin, AsnEncodingRules.DER);

				Bin = Write(Parsed, AsnEncodingRules.DER);
				Assert.AreEqual(Encoded, Convert.ToHexString(Bin));
			}
		}

		[TestMethod]
		[DataRow("origin", "3006800100810100")]
		[DataRow("onlyX", "3003800105")]
		[DataRow("line", "301DA006800101810102A1068001008101008208446961676F6E616C8301FF")]
		[DataRow("polygon", "3022A018300680010081010030068001038101003006800100810104A106800103810100")]
		[DataRow("tagged", "64068001078101FF")]
		public async Task Test_07_SequenceValues(string ValueName, string Encoded)
		{
			await WriteValue("SequenceValues.asn1", "Test_07_SequenceValues",
				"SequenceValues", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("item", "301E80010281010082020780A303810103840101A508A006800101810102A600")]
		[DataRow("otherItem", "3021800100810101820100A303800105840100A5068104486F6D65A6060C01610C0162")]
		[DataRow("smallCircle", "800105")]
		[DataRow("permissions", "300B8005416C696365030206C0")]
		[DataRow("custom", "301481010082020780A406800101810100A6030C0161")]
		public async Task Test_08_ValueNotation(string ValueName, string Encoded)
		{
			await WriteValue("ValueNotation.asn1", "Test_08_ValueNotation",
				"ValueNotation", ValueName, Encoded);
		}

		[TestMethod]
		public async Task Test_09_DefaultValues()
		{
			Type T = await ReadingTests.GetCompiledType("ValueNotation.asn1",
				"Test_08_ValueNotation", "ValueNotation", "Settings");
			Type Values = await ReadingTests.GetCompiledType("ValueNotation.asn1",
				"Test_08_ValueNotation", "ValueNotation", "_DefinedValues");

			Construct Expected = (Construct)Values.GetField("defaults").GetValue(null);
			Construct Defaults = (Construct)Activator.CreateInstance(T);
			Construct Decoded = (Construct)ReadingTests.Create(T, Convert.FromHexString("3000"),
				AsnEncodingRules.DER);

			Assert.AreEqual(Expected, Defaults);
			Assert.AreEqual(Expected, Decoded);
			Assert.AreEqual(Convert.ToHexString(Write(Expected, AsnEncodingRules.DER)),
				Convert.ToHexString(Write(Defaults, AsnEncodingRules.DER)));
			Assert.AreEqual("3000", Convert.ToHexString(Write(Defaults, AsnEncodingRules.DER)));
		}

		[TestMethod]
		[DataRow("record", "3003800101")]
		[DataRow("recordV2", "300F8001028101418201FF830100840102")]
		[DataRow("recordV2Partial", "3009800103810142820100")]
		[DataRow("square", "810104")]
		[DataRow("properties", "310A80010C81054142434445")]
		[DataRow("ranges", "30098001078101FF82010F")]
		public async Task Test_10_Extensibility(string ValueName, string Encoded)
		{
			await WriteValue("Extensibility.asn1", "Test_07_Extensibility",
				"Extensibility", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("first", "300B800101A106800101810102")]
		[DataRow("second", "300B800101A106800103810104")]
		[DataRow("third", "A103810105")]
		public async Task Test_11_InlineTypes(string ValueName, string Encoded)
		{
			await WriteValue("InlineTypes.asn1", "Test_11_InlineTypes",
				"InlineTypes", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("parameters", "300F80011081010282010283010C840102")]
		public async Task Test_12_ConstraintReferences(string ValueName, string Encoded)
		{
			await WriteValue("ConstraintReferences.asn1", "Test_08_ConstraintReferences",
				"ConstraintReferences", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("nested", "3006A004A002A000")]
		public async Task Test_13_CircularImports(string ValueName, string Encoded)
		{
			await WriteValue("CircularImportA.asn1", "Test_13_CircularImports",
				"CircularImportA", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("sample", "3009A00780010581026B67")]
		public async Task Test_14_ModuleIdentifiers(string ValueName, string Encoded)
		{
			await WriteValue("ModuleIdentifiers.asn1", "Test_14_ModuleIdentifiers",
				"ModuleIdentifiers", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("nullIdentifier", "300706038837010500")]
		[DataRow("integerIdentifier", "300706020003020105")]
		[DataRow("absentIdentifier", "300606042A864802")]
		public async Task Test_15_OpenTypeValues(string ValueName, string Encoded)
		{
			await WriteValue("InformationObjects.asn1", "Test_15_InformationObjects",
				"InformationObjects", ValueName, Encoded);
		}

		[TestMethod]
		public async Task Test_16_OpenTypeValue_Sequence()
		{
			// Values of open types are decoded generically, and cannot be compared with
			// the original value.

			Type T = await ReadingTests.GetCompiledType("InformationObjects.asn1",
				"Test_15_InformationObjects", "InformationObjects", "_DefinedValues");

			Construct Value = (Construct)T.GetField("parametersIdentifier").GetValue(null);
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Value.Write(Writer);

			Assert.AreEqual("301006042A864802300804020102020203E8",
				Convert.ToHexString(Writer.Encode()));
		}

		[TestMethod]
		[DataRow("AlgorithmIdentifier", "300706038837010500")]
		[DataRow("AlgorithmIdentifier", "301006042A864802300804020102020203E8")]
		[DataRow("Named", "300BA00906020003A003020105")]
		[DataRow("Named", "3016A00906020003A003020105A1090603883701A0020500")]
		public async Task Test_17_InformationObjects(string TypeName, string Encoded)
		{
			await Write("InformationObjects.asn1", "Test_15_InformationObjects",
				"InformationObjects", TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("Record", "301980020081810707000000010080820A00800000000000000001")]
		[DataRow("Record", "301380020081810900800000000000000183020084")]
		public async Task Test_18_NamedBits(string TypeName, string Encoded)
		{
			await Write("NamedBits.asn1", "Test_18_NamedBits", "NamedBits", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("Record", "3007A003800101A100")]
		[DataRow("Record", "301FA003810102A106800141810101A20381010FA3030C01428402300085020055")]
		public async Task Test_19_ComponentConstraints(string TypeName, string Encoded)
		{
			await Write("ComponentConstraints.asn1", "Test_19_ComponentConstraints",
				"ComponentConstraints", TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("Record", "301180010381014282022A0383022A04840104")]
		[DataRow("Record", "301280010381014282032A876783022A04840102")]
		public async Task Test_20_ValueSets(string TypeName, string Encoded)
		{
			await Write("ValueSets.asn1", "Test_20_ValueSets", "ValueSets", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("SignedContent", "300FA0078005416C696365810400AABBCC")]
		[DataRow("DoublySignedContent", "3017A011A00B8005416C69636581024472810200AA810200BB")]
		[DataRow("Record", "3017A00BA0058003426F6281020001A10880022A0381020002")]
		public async Task Test_21_ParameterizedTypes(string TypeName, string Encoded)
		{
			await Write("ParameterizedTypes.asn1", "Test_21_ParameterizedTypes",
				"ParameterizedTypes", TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("PBKDF2_params", "301B040473616C7402020800020120300C06082A864886F70D02090500")]
		[DataRow("PBKDF2_params", "300D040473616C7402020800020120")]
		public async Task Test_22_PKCS_5(string TypeName, string Encoded)
		{
			await Write("PKCS\\PKCS#5\\RFC8018.asn1", "Test_22_PKCS_5", "PKCS5v2_1",
				TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("RSASSA_PSS_params", "3034A00F300D06096086480165030402010500A11C301A06092A864886F70D010108300D06096086480165030402010500A203020120")]
		[DataRow("RSASSA_PSS_params", "3000")]
		public async Task Test_23_PKCS_1(string TypeName, string Encoded)
		{
			await Write("PKCS\\PKCS#1\\RFC8017.asn1", "Test_23_PKCS_1", "PKCS_1",
				TypeName, Encoded);
		}

		internal static async Task WriteValue(string Definition, string Namespace,
			string ModuleName, string ValueName, string Encoded)
		{
			Type T = await ReadingTests.GetCompiledType(Definition, Namespace, ModuleName,
				"_DefinedValues");

			Construct Value = (Construct)T.GetField(ValueName).GetValue(null);
			byte[] Bin = Write(Value, AsnEncodingRules.DER);

			Assert.AreEqual(Encoded, Convert.ToHexString(Bin));
		}

		internal static async Task Write(string Definition, string Namespace,
			string ModuleName, string TypeName, string Encoded)
		{
			Construct Parsed = await ReadingTests.Read(Definition, Namespace, ModuleName,
				TypeName, Convert.FromHexString(Encoded), AsnEncodingRules.DER);

			byte[] Bin = Write(Parsed, AsnEncodingRules.DER);
			Assert.AreEqual(Encoded, Convert.ToHexString(Bin));

			Write(Parsed, AsnEncodingRules.BER);
			Write(Parsed, AsnEncodingRules.CER);
		}

		internal static byte[] Write(Construct Parsed, AsnEncodingRules Rules)
		{
			AsnWriter Writer = new(Rules);
			Parsed.Write(Writer);

			byte[] Encoded = Writer.Encode();
			Assert.IsNotNull(Encoded);

			Console.Out.WriteLine(Convert.ToBase64String(Encoded,
				Base64FormattingOptions.InsertLineBreaks));

			object Parsed2 = ReadingTests.Create(Parsed.GetType(), Encoded, Rules);

			Assert.AreEqual(Parsed, Parsed2);

			return Encoded;
		}

	}
}
