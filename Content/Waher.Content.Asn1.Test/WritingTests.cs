using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Numerics;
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
			await Write("X.509\\PKIXCRMF.asn1", "Test_05_X509", ModuleName, TypeName,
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
			// Values of open types identified by Object Identifiers are decoded using the
			// identifiable types supporting the Object Identifiers, and can be compared
			// with the original values.

			await WriteValue("InformationObjects.asn1", "Test_15_InformationObjects",
				"InformationObjects", "parametersIdentifier",
				"301006042A864802300804020102020203E8");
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
		[DataRow("Record", "301380020081810900800000000000000183020284")]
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
		[DataRow("SignedContent", "3011A00930078005416C696365810400AABBCC")]
		[DataRow("DoublySignedContent", "301BA0153013A00D300B8005416C69636581024472810200AA810200BB")]
		[DataRow("Record", "3019A00DA00730058003426F6281020001A10880022A0381020002")]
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

		[TestMethod]
		[DataRow("Times", "3044180F32303236313230313132333435365A170D3236313230313132333435365A800F32303235303130313030303030305A811132303335313233313233353935392E355A")]
		[DataRow("Times", "3011180F32303236313230313132333435365A")]
		[DataRow("UsefulTimes", "30411F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E355380083230323631323032")]
		[DataRow("UsefulTimes", "30371F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E3553")]
		[DataRow("UsefulTimes", "302B1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F2203543053")]
		[DataRow("UsefulTimes", "302A1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F22023144")]
		[DataRow("Measurement", "300D090380FF038003C0FD03810140")]
		[DataRow("Measurement", "30020900")]
		[DataRow("Measurement", "3003090141")]
		[DataRow("Measurement", "300609048103FF01")]
		public async Task Test_24_TimeTypes(string TypeName, string Encoded)
		{
			await Write("TimeTypes.asn1", "Test_15_TimeTypes", "TimeTypes", TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("Strings", "301E1C0C00000041000000E5000020AC190247781B01651501568004000000F6")]
		[DataRow("Strings", "301E1C0C00000041000000E5000020AC190247781B01E91501568004000000F6")]
		[DataRow("Strings", "30061C040001F600")]
		[DataRow("Alternatives", "3003140154")]
		[DataRow("Alternatives", "30030C0155")]
		[DataRow("Alternatives", "300404020102")]
		[DataRow("Alternatives", "300C1301501401540C0155040101")]
		public async Task Test_25_StringTypes(string TypeName, string Encoded)
		{
			await Write("StringTypes.asn1", "Test_16_StringTypes", "StringTypes", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("LanguageString", "310E1302656E1C080000006100000062")]
		[DataRow("LanguageString", "310A1302656E1E0400610062")]
		[DataRow("Mixed", "31103006020101020102140154A0030101FF")]
		[DataRow("Lists", "30053103020105")]
		[DataRow("Lists", "30053003020105")]
		[DataRow("Lists", "300A30030201053103020106")]
		[DataRow("Calendar", "30143108020207CF020207EAA008300602010102010C")]
		[DataRow("Permissions", "300A310830060C0161020101")]
		public async Task Test_26_SetComponents(string TypeName, string Encoded)
		{
			await Write("SetComponents.asn1", "Test_17_SetComponents", "SetComponents",
				TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("Holder", "300781000500820101")]
		[DataRow("Holder", "3006020105820101")]
		[DataRow("Holder", "30060C0178820102")]
		[DataRow("Holder", "3003820103")]
		[DataRow("Container", "300413024142")]
		[DataRow("Setting", "3003020107")]
		[DataRow("Setting", "30060A0102020107")]
		[DataRow("Tags", "A003020101")]
		[DataRow("Tags", "9F200105")]
		[DataRow("Tags", "9F400106")]
		[DataRow("Tags", "C00107")]
		[DataRow("Tags", "5F640108")]
		public async Task Test_27_ChoiceValues(string TypeName, string Encoded)
		{
			await Write("ChoiceValues.asn1", "Test_18_ChoiceValues", "ChoiceValues", TypeName,
				Encoded);
		}

		[TestMethod]
		[DataRow("Attribute", "300A800101A1050C03426F62")]
		[DataRow("Attribute", "3008800102A10302012A")]
		[DataRow("Labels", "3103800141")]
		[DataRow("Labels", "3106800141810142")]
		[DataRow("Labeled", "3005A003800141")]
		public async Task Test_28_InitializationOrder(string TypeName, string Encoded)
		{
			await Write("InitializationOrder.asn1", "Test_19_InitializationOrder",
				"InitializationOrder", TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("PKCS_1", "RSAES_OAEP_params", "3014A212301006092A864886F70D0101090403616263")]
		[DataRow("UsefulDefinitions", "Period", "300CA2020500A4063104020207EA")]
		[DataRow("PkiPmiExternalDataTypes", "UniversalCommonName", "310E1302656E1C080000004100000042")]
		[DataRow("PkiPmiExternalDataTypes", "PDSParameter", "310414024142")]
		[DataRow("PkiPmiExternalDataTypes", "ORAddress", "30123000310E300CA003020101A1051303426F62")]
		[DataRow("CertificateExtensions", "PrivateKeyUsagePeriod", "3022800F31393934303431383038333733385A810F32303230303931373135303131345A")]
		public async Task Test_29_PKCS_1_Imports(string ModuleName, string TypeName,
			string Encoded)
		{
			await Write("PKCS\\PKCS#1\\RFC8017.asn1", "Test_23_PKCS_1", ModuleName,
				TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("SelectedAttributeTypes", "UiiFormat", "300402020100")]
		[DataRow("SelectedAttributeTypes", "UiiFormat", "30060A0102020102")]
		[DataRow("EnhancedSecurity", "SecurityLabel", "310402020100")]
		[DataRow("EnhancedSecurity", "SecurityLabel", "310B0201031306536563726574")]
		[DataRow("Lightweight_Directory_Access_Protocol_V3", "Control", "30080403312E320101FF")]
		[DataRow("SchemaAdministration", "DITContentRuleDescription", "301B060355060631050603550607A40A31080C06706572736F6E0101FF")]
		[DataRow("DirectoryAbstractService", "EntryInformationSelection", "31050101FF0500")]
		public async Task Test_30_PKCS_10(string ModuleName, string TypeName,
			string Encoded)
		{
			await Write("PKCS\\PKCS#10\\RFC2986.asn1", "Test_21_PKCS_10", ModuleName,
				TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("LanguageString", "310E1C0800000061000000621302656E", "310E1302656E1C080000006100000062")]
		[DataRow("Mixed", "3110A0030101FF1401543006020101020102", "31103006020101020102140154A0030101FF")]
		public async Task Test_31_Set_Order(string TypeName, string Ber, string Der)
		{
			// Components of SET values are written in the order of their tags in DER
			// (X.690, §10.3), regardless of the order in which they were read.

			Construct Parsed = await ReadingTests.Read("SetComponents.asn1",
				"Test_17_SetComponents", "SetComponents", TypeName,
				Convert.FromHexString(Ber), AsnEncodingRules.BER);

			byte[] Bin = Write(Parsed, AsnEncodingRules.DER);
			Assert.AreEqual(Der, Convert.ToHexString(Bin));
		}

		[TestMethod]
		public async Task Test_32_EncodedValues()
		{
			// Values of open types are written using the encoding rules of the writer.

			Construct Parsed = await ReadingTests.Read("InformationObjects.asn1",
				"Test_15_InformationObjects", "InformationObjects", "AlgorithmIdentifier",
				Convert.FromHexString("301006042A864802300804020102020203E8"),
				AsnEncodingRules.DER);

			AsnWriter Writer = new(AsnEncodingRules.CER);
			Parsed.Write(Writer);
			byte[] Cer = Writer.Encode();

			Assert.AreEqual("308006042A864802308004020102020203E800000000",
				Convert.ToHexString(Cer));

			Parsed = (Construct)ReadingTests.Create(Parsed.GetType(), Cer, AsnEncodingRules.CER);

			Writer = new(AsnEncodingRules.DER);
			Parsed.Write(Writer);

			Assert.AreEqual("301006042A864802300804020102020203E8",
				Convert.ToHexString(Writer.Encode()));
		}

		[TestMethod]
		[DataRow("root", "30138004726F6F74A10B300980046C656166810101")]
		public async Task Test_33_CircularImportFileName(string ValueName, string Encoded)
		{
			await WriteValue("CircularImportFileName.asn1", "Test_33_CircularImportFileName",
				"CircularImportRoot", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("integerValue", "300C06052A86480301A003020105")]
		public async Task Test_34_ClassAliases(string ValueName, string Encoded)
		{
			await WriteValue("ClassAliases.asn1", "Test_34_ClassAliases",
				"ClassAliases", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("record", "301C80025345A10C1302534513024E4F1302444BA2080C064E6F72646963")]
		public async Task Test_35_RestrictionNames(string ValueName, string Encoded)
		{
			await WriteValue("RestrictionNames.asn1", "Test_35_RestrictionNames",
				"RestrictionNames", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("record", "3009A007810548656C6C6F")]
		public async Task Test_36_InlineTypeNames(string ValueName, string Encoded)
		{
			await WriteValue("InlineTypeNames.asn1", "Test_36_InlineTypeNames",
				"InlineTypeNames", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("algorithm", "301106052A8648050204080102030405060708")]
		[DataRow("record", "30183003020107300A30030201083003020109300530030C0178")]
		public async Task Test_37_ObjectSetImports(string ValueName, string Encoded)
		{
			await WriteValue("ObjectSetImports.asn1", "Test_37_ObjectSetImports",
				"ObjectSetImports", ValueName, Encoded);
		}

		[TestMethod]
		[DataRow("1.1.3", "DIRRecord")]
		[DataRow("1.2.3", "TokenInfo")]
		[DataRow("1.3.3", "PKCS15Objects")]
		[DataRow("1.4.3", "PrivateKeyType")]
		[DataRow("1.5.3", "CertificateType")]
		[DataRow("1.6.3", "AuthenticationType")]
		[DataRow("1.7.3", "DataType")]
		[DataRow("2.1.3", "DIRRecord")]
		[DataRow("2.2.3", "TokenInfo")]
		[DataRow("2.3.3", "PKCS15Objects")]
		[DataRow("2.4.3", "PrivateKeyType")]
		[DataRow("2.5.3", "PublicKeyType")]
		[DataRow("2.6.3", "CertificateType")]
		[DataRow("2.7.3", "AuthenticationType")]
		[DataRow("2.8.3", "DataType")]
		[DataRow("3.3", "PKCS15Token")]
		public async Task Test_38_PKCS_15(string Section, string TypeName)
		{
			// Test vectors of PKCS #15 v1.1 (testvectors.txt, RSA Laboratories).

			foreach (byte[] Record in await ReadingTests.GetPkcs15TestVector(Section))
			{
				await Write("PKCS\\PKCS#15\\PKCS-15.asn1", "Test_30_PKCS_15", "PKCS_15",
					TypeName, Convert.ToHexString(Record));
			}
		}

		[TestMethod]
		[DataRow("AlgorithmIdentifier", "3016060A2B06010401868D1F0102300804020102020203E8")]
		[DataRow("AlgorithmIdentifier", "300F060A2B06010401868D1F0103020105")]
		[DataRow("AlgorithmIdentifier", "3011060A2B06010401868D1F01030C03616263")]
		[DataRow("AlgorithmIdentifier", "3011060A2B06010401868D1F01043003020103")]
		[DataRow("AlgorithmIdentifier", "3015060A2B06010401868D1F010531078001FF81027879")]
		[DataRow("AlgorithmIdentifier", "300E060A2B06010401868D1F01010500")]
		[DataRow("AlgorithmIdentifier", "300E060A2B06010401868D1F01630500")]
		[DataRow("AlgorithmIdentifier", "3011060A2B06010401868D1F01633003020107")]
		[DataRow("AlgorithmIdentifier", "300C060A2B06010401868D1F0102")]
		[DataRow("PublicKeyInfo", "301E300E060A2B06010401868D1F01010500030C003009020200C50203010001")]
		[DataRow("ContentInfo", "302C060A2B06010401868D1F0102A01E301C3016060A2B06010401868D1F0102300804020102020203E80402AABB")]
		[DataRow("ContentInfo", "3029060A2B06010401868D1F0202A01B30193013060A2B06010401868D1F0201A005040301020303020055")]
		[DataRow("Wrapper", "3029A027060A2B06010401868D1F0202A01930173011060A2B06010401868D1F0201A00304010103020055")]
		[DataRow("Attribute", "301A060A2B06010401868D1F0301310C0C05416C6963651303426F62")]
		[DataRow("Attribute", "3011060A2B06010401868D1F0302310302012A")]
		[DataRow("Extension", "3019060A2B06010401868D1F04010101FF040830060101FF020102")]
		[DataRow("Extension", "3013060A2B06010401868D1F040104053003020101")]
		[DataRow("Extension", "3012060A2B06010401868D1F04020404030205A0")]
		[DataRow("Extension", "301C060A2B06010401868D1F0403040E300C0C05416C6963651303426F62")]
		[DataRow("Extension", "3012060A2B06010401868D1F040404040402AABB")]
		[DataRow("Extension", "3013060A2B06010401868D1F040504056103020105")]
		[DataRow("Attribute", "301D060A2B06010401868D1F0303310F160D61406578616D706C652E6F7267")]
		[DataRow("Legacy", "3014060A2B06010401868D1F040130060101FF020102")]
		[DataRow("Legacy", "300F060A2B06010401868D1F0163020105")]
		public async Task Test_39_Identifiable_Types(string TypeName, string Encoded)
		{
			// Decoded values identified by Object Identifiers are encoded using their
			// identifiable types. Other values are written using their encodings.

			await Write("IdentifiableTypes.asn1", ReadingTests.IdentifiableTypesNamespace,
				"IdentifiableTypes", TypeName, Encoded);
		}

		[TestMethod]
		[DataRow("pbeIdentifier", "3016060A2B06010401868D1F0102300804020102020203E8")]
		[DataRow("rsaIdentifier", "300E060A2B06010401868D1F01010500")]
		[DataRow("nameAttribute", "301A060A2B06010401868D1F0301310C0C05416C6963651303426F62")]
		[DataRow("ageAttribute", "3011060A2B06010401868D1F0302310302012A")]
		[DataRow("caExtension", "3013060A2B06010401868D1F0401040530030101FF")]
		public async Task Test_40_Identifiable_Type_Values(string ValueName, string Encoded)
		{
			// Values of open types (X.681, §14.6) of SEQUENCE, SET and CHOICE types
			// identified by Object Identifiers are assigned to fields for decoded values.
			// Other values, and values of OCTET STRING and BIT STRING types containing
			// values, are assigned to the fields for encoded values.

			await WriteValue("IdentifiableTypes.asn1", ReadingTests.IdentifiableTypesNamespace,
				"IdentifiableTypes", ValueName, Encoded);
		}

		[TestMethod]
		public async Task Test_41_Identifiable_Type_Encoding()
		{
			// Decoded values are encoded, if available. Changes made to decoded values
			// are therefore encoded.

			Construct Parsed = await ReadingTests.ReadIdentifiableType("AlgorithmIdentifier",
				"3016060A2B06010401868D1F0102300804020102020203E8");

			object Parameters = ReadingTests.GetField(Parsed, "parameters");
			Parameters.GetType().GetField("iterations").SetValue(Parameters, new BigInteger(2000));

			Assert.AreEqual("3016060A2B06010401868D1F0102300804020102020207D0",
				Convert.ToHexString(Write(Parsed, AsnEncodingRules.DER)));

			// If decoded values are not available, encoded values are written.

			Parsed.GetType().GetField("parameters").SetValue(Parsed, null);

			Assert.AreEqual("3016060A2B06010401868D1F0102300804020102020203E8",
				Convert.ToHexString(Write(Parsed, AsnEncodingRules.DER)));

			// Values created by code are encoded.

			Type AlgorithmIdentifier = await ReadingTests.GetIdentifiableType("AlgorithmIdentifier");
			Type ChoiceParameters = await ReadingTests.GetIdentifiableType("ChoiceParameters");
			Construct Value = (Construct)Activator.CreateInstance(AlgorithmIdentifier);
			object Choice = Activator.CreateInstance(ChoiceParameters);
			FieldInfo ChoiceField = ChoiceParameters.GetField("_choice");

			ChoiceField.SetValue(Choice, Enum.Parse(ChoiceField.FieldType, "number"));
			ChoiceParameters.GetField("number").SetValue(Choice, new BigInteger(7));
			AlgorithmIdentifier.GetField("algorithm").SetValue(Value, new ObjectId("1.3.6.1.4.1.99999.1.3"));
			AlgorithmIdentifier.GetField("parameters").SetValue(Value, Choice);

			Assert.AreEqual("300F060A2B06010401868D1F0103020107",
				Convert.ToHexString(Write(Value, AsnEncodingRules.DER)));

			// Encoded values are written using the length forms of the encoding rules
			// used.

			Parsed = await ReadingTests.ReadIdentifiableType("AlgorithmIdentifier",
				"3011060A2B06010401868D1F01633003020107");

			Assert.IsNull(ReadingTests.GetField(Parsed, "parameters"));
			Assert.AreEqual("3080060A2B06010401868D1F0163308002010700000000",
				Convert.ToHexString(Write(Parsed, AsnEncodingRules.CER)));
		}

		[TestMethod]
		public async Task Test_42_Identifiable_Value_Class_Encoding()
		{
			// Values of value classes created by code are encoded using the types of the
			// values. (Constraints are checked on encoded values. Constraints of values
			// only available in decoded form are not checked.)

			Type Attribute = await ReadingTests.GetIdentifiableType("Attribute");
			Type EmailAddressValue = await ReadingTests.GetIdentifiableType("EmailAddressValue");
			Array Values = Array.CreateInstance(await ReadingTests.GetIdentifiableType("IATTRIBUTE_Type"), 1);
			Construct Value = (Construct)Activator.CreateInstance(Attribute);
			object Email = Activator.CreateInstance(EmailAddressValue);

			EmailAddressValue.GetField("Value").SetValue(Email, "a@example.org");
			Values.SetValue(Email, 0);
			Attribute.GetField("type").SetValue(Value, new ObjectId("1.3.6.1.4.1.99999.3.3"));
			Attribute.GetField("values").SetValue(Value, Values);

			Assert.AreEqual("301D060A2B06010401868D1F0303310F160D61406578616D706C652E6F7267",
				Convert.ToHexString(Write(Value, AsnEncodingRules.DER)));

			// Contained values are encoded using the encoding rules of the containing
			// values (trailing zero bits of named bits are removed, X.690, §11.2.2).

			Type Extension = await ReadingTests.GetIdentifiableType("Extension");
			Type KeyFlagsValue = await ReadingTests.GetIdentifiableType("KeyFlagsValue");
			Type KeyFlags = await ReadingTests.GetIdentifiableType("KeyFlags");
			object Flags = Activator.CreateInstance(KeyFlagsValue);

			KeyFlagsValue.GetField("Value").SetValue(Flags, Enum.Parse(KeyFlags, "sign, certify"));
			Value = (Construct)Activator.CreateInstance(Extension);
			Extension.GetField("extnId").SetValue(Value, new ObjectId("1.3.6.1.4.1.99999.4.2"));
			Extension.GetField("extnValue").SetValue(Value, Flags);

			Assert.AreEqual("3012060A2B06010401868D1F04020404030205A0",
				Convert.ToHexString(Write(Value, AsnEncodingRules.DER)));

			// Values of NULL types carry no information, and are equal. (Decoded values
			// are represented by DBNull.Value.)

			Type AlgorithmIdentifier = await ReadingTests.GetIdentifiableType("AlgorithmIdentifier");
			Type ParamsValue = await ReadingTests.GetIdentifiableType("rsaLike+ParamsValue");

			Value = (Construct)Activator.CreateInstance(AlgorithmIdentifier);
			AlgorithmIdentifier.GetField("algorithm").SetValue(Value, new ObjectId("1.3.6.1.4.1.99999.1.1"));
			AlgorithmIdentifier.GetField("parameters").SetValue(Value, Activator.CreateInstance(ParamsValue));

			Assert.AreEqual("300E060A2B06010401868D1F01010500",
				Convert.ToHexString(Write(Value, AsnEncodingRules.DER)));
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
