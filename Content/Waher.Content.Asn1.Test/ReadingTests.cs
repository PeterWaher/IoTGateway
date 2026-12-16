using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;

namespace Waher.Content.Asn1.Test
{
	[TestClass]
	public class ReadingTests
	{
		private static readonly Dictionary<string, Assembly> assemblies = [];

		[TestMethod]
		[DataRow("V06_unicode_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V07_name16_astral_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V07_name16_astral_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V07_name16_astral_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V08_payload_order_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V08_payload_order_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V08_payload_order_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V09_minus1_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V09_minus1_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V09_minus1_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V10_minus128_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V10_minus128_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V10_minus128_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V11_minus129_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V11_minus129_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V11_minus129_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V12_plus127_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V12_plus127_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V12_plus127_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V13_plus255_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V13_plus255_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V13_plus255_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V14_plus256_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V14_plus256_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V14_plus256_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V15_big_positive_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V15_big_positive_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V15_big_positive_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V16_big_negative_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V16_big_negative_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V16_big_negative_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V17_message1000_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V17_message1000_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V17_message1000_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V18_message1001_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V18_message1001_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V18_message1001_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V19_utf8_fragment_split_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V19_utf8_fragment_split_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V19_utf8_fragment_split_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V20_payload_long_unicode_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V20_payload_long_unicode_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V20_payload_long_unicode_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V21_payload_many_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V21_payload_many_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V21_payload_many_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V22_controls_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V22_controls_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V22_controls_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V23_one_astral_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V23_one_astral_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V23_one_astral_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V24_payload1000_1001_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V24_payload1000_1001_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V24_payload1000_1001_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("X_both_speed_alternatives_CER.bin", AsnEncodingRules.CER, "CHOICE wrapper contains both alternatives; reject unread inner content.")]
		[DataRow("X_both_speed_alternatives_DER.bin", AsnEncodingRules.DER, "CHOICE wrapper contains both alternatives; reject unread inner content.")]
		[DataRow("X_duplicate_fuel_CER.bin", AsnEncodingRules.CER, "Duplicate fuel field.")]
		[DataRow("X_duplicate_fuel_DER.bin", AsnEncodingRules.DER, "Duplicate fuel field.")]
		[DataRow("X_duplicate_message_CER.bin", AsnEncodingRules.CER, "Duplicate DEFAULT message field.")]
		[DataRow("X_duplicate_message_DER.bin", AsnEncodingRules.DER, "Duplicate DEFAULT message field.")]
		[DataRow("X_duplicate_name_CER.bin", AsnEncodingRules.CER, "Duplicate name field.")]
		[DataRow("X_duplicate_name_DER.bin", AsnEncodingRules.DER, "Duplicate name field.")]
		[DataRow("X_duplicate_speed_CER.bin", AsnEncodingRules.CER, "OPTIONAL speed appears twice.")]
		[DataRow("X_duplicate_speed_DER.bin", AsnEncodingRules.DER, "OPTIONAL speed appears twice.")]
		[DataRow("X_empty_integer_CER.bin", AsnEncodingRules.CER, "INTEGER contents must contain at least one octet.")]
		[DataRow("X_empty_integer_DER.bin", AsnEncodingRules.DER, "INTEGER contents must contain at least one octet.")]
		[DataRow("X_empty_rocket_CER.bin", AsnEncodingRules.CER, "All required fields are absent.")]
		[DataRow("X_empty_rocket_DER.bin", AsnEncodingRules.DER, "All required fields are absent.")]
		[DataRow("X_empty_speed_CER.bin", AsnEncodingRules.CER, "Present CHOICE wrapper contains no alternative.")]
		[DataRow("X_empty_speed_DER.bin", AsnEncodingRules.DER, "Present CHOICE wrapper contains no alternative.")]
		[DataRow("X_explicit_mph_integer_CER.bin", AsnEncodingRules.CER, "mph is IMPLICIT INTEGER; an extra [0] EXPLICIT layer is wrong.")]
		[DataRow("X_explicit_mph_integer_DER.bin", AsnEncodingRules.DER, "mph is IMPLICIT INTEGER; an extra [0] EXPLICIT layer is wrong.")]
		[DataRow("X_missing_fuel_CER.bin", AsnEncodingRules.CER, "Required fuel is missing.")]
		[DataRow("X_missing_fuel_DER.bin", AsnEncodingRules.DER, "Required fuel is missing.")]
		[DataRow("X_missing_name_CER.bin", AsnEncodingRules.CER, "Required name is missing.")]
		[DataRow("X_missing_name_DER.bin", AsnEncodingRules.DER, "Required name is missing.")]
		[DataRow("X_missing_payload_CER.bin", AsnEncodingRules.CER, "Required payload is missing; empty and absent differ.")]
		[DataRow("X_missing_payload_DER.bin", AsnEncodingRules.DER, "Required payload is missing; empty and absent differ.")]
		[DataRow("X_nonminimal_tag_number_CER.bin", AsnEncodingRules.CER, "High-tag-number form used for tag number zero.")]
		[DataRow("X_nonminimal_tag_number_DER.bin", AsnEncodingRules.DER, "High-tag-number form used for tag number zero.")]
		[DataRow("X_payload_context_item_CER.bin", AsnEncodingRules.CER, "Payload entries are universal UTF8Strings; no positional automatic tags.")]
		[DataRow("X_payload_context_item_DER.bin", AsnEncodingRules.DER, "Payload entries are universal UTF8Strings; no positional automatic tags.")]
		[DataRow("X_payload_integer_item_CER.bin", AsnEncodingRules.CER, "Payload contains INTEGER instead of UTF8String.")]
		[DataRow("X_payload_integer_item_DER.bin", AsnEncodingRules.DER, "Payload contains INTEGER instead of UTF8String.")]
		[DataRow("X_primitive_indefinite_name_CER.bin", AsnEncodingRules.CER, "Indefinite length is forbidden for primitive UTF8String.")]
		[DataRow("X_primitive_indefinite_name_DER.bin", AsnEncodingRules.DER, "Indefinite length is forbidden for primitive UTF8String.")]
		[DataRow("X_primitive_outer_sequence_CER.bin", AsnEncodingRules.CER, "Outer SEQUENCE must be constructed.")]
		[DataRow("X_primitive_outer_sequence_DER.bin", AsnEncodingRules.DER, "Outer SEQUENCE must be constructed.")]
		[DataRow("X_primitive_payload_CER.bin", AsnEncodingRules.CER, "SEQUENCE OF must have the constructed bit set.")]
		[DataRow("X_primitive_payload_DER.bin", AsnEncodingRules.DER, "SEQUENCE OF must have the constructed bit set.")]
		[DataRow("X_primitive_speed_wrapper_CER.bin", AsnEncodingRules.CER, "An explicit wrapper must be constructed.")]
		[DataRow("X_primitive_speed_wrapper_DER.bin", AsnEncodingRules.DER, "An explicit wrapper must be constructed.")]
		[DataRow("X_redundant_negative_sign_CER.bin", AsnEncodingRules.CER, "Redundant leading FF is forbidden for INTEGER even under BER.")]
		[DataRow("X_redundant_negative_sign_DER.bin", AsnEncodingRules.DER, "Redundant leading FF is forbidden for INTEGER even under BER.")]
		[DataRow("X_redundant_positive_sign_CER.bin", AsnEncodingRules.CER, "Redundant leading zero is forbidden for INTEGER even under BER.")]
		[DataRow("X_redundant_positive_sign_DER.bin", AsnEncodingRules.DER, "Redundant leading zero is forbidden for INTEGER even under BER.")]
		[DataRow("X_set_instead_sequence_CER.bin", AsnEncodingRules.CER, "Outer tag is SET rather than SEQUENCE.")]
		[DataRow("X_set_instead_sequence_DER.bin", AsnEncodingRules.DER, "Outer tag is SET rather than SEQUENCE.")]
		[DataRow("X_speed_extra_null_CER.bin", AsnEncodingRules.CER, "Extra value follows the selected speed inside the explicit wrapper.")]
		[DataRow("X_speed_extra_null_DER.bin", AsnEncodingRules.DER, "Extra value follows the selected speed inside the explicit wrapper.")]
		[DataRow("X_speed_without_wrapper_CER.bin", AsnEncodingRules.CER, "Selected speed is missing its [3] EXPLICIT wrapper.")]
		[DataRow("X_speed_without_wrapper_DER.bin", AsnEncodingRules.DER, "Selected speed is missing its [3] EXPLICIT wrapper.")]
		[DataRow("X_standalone_eoc_CER.bin", AsnEncodingRules.CER, "End-of-contents appears outside the completed Rocket.")]
		[DataRow("X_standalone_eoc_DER.bin", AsnEncodingRules.DER, "End-of-contents appears outside the completed Rocket.")]
		[DataRow("X_trailing_top_level_value_CER.bin", AsnEncodingRules.CER, "A second top-level value follows Rocket; enforce complete-message consumption.")]
		[DataRow("X_trailing_top_level_value_DER.bin", AsnEncodingRules.DER, "A second top-level value follows Rocket; enforce complete-message consumption.")]
		[DataRow("X_truncated_CER.bin", AsnEncodingRules.CER, "Last byte of the complete encoding is missing.")]
		[DataRow("X_truncated_DER.bin", AsnEncodingRules.DER, "Last byte of the complete encoding is missing.")]
		[DataRow("X_universal_fuel_CER.bin", AsnEncodingRules.CER, "Fuel must use Context-specific [2], not Universal ENUMERATED.")]
		[DataRow("X_universal_fuel_DER.bin", AsnEncodingRules.DER, "Fuel must use Context-specific [2], not Universal ENUMERATED.")]
		[DataRow("X_universal_message_CER.bin", AsnEncodingRules.CER, "Present message must use Context-specific [1].")]
		[DataRow("X_universal_message_DER.bin", AsnEncodingRules.DER, "Present message must use Context-specific [1].")]
		[DataRow("X_universal_name_CER.bin", AsnEncodingRules.CER, "Name must use its implicit Context-specific [0] tag.")]
		[DataRow("X_universal_name_DER.bin", AsnEncodingRules.DER, "Name must use its implicit Context-specific [0] tag.")]
		[DataRow("X_universal_payload_CER.bin", AsnEncodingRules.CER, "Payload's implicit [4] replaces the Universal SEQUENCE identifier.")]
		[DataRow("X_universal_payload_DER.bin", AsnEncodingRules.DER, "Payload's implicit [4] replaces the Universal SEQUENCE identifier.")]
		[DataRow("X_universal_speed_integer_CER.bin", AsnEncodingRules.CER, "mph/kmph require implicit [0]/[1], not Universal INTEGER.")]
		[DataRow("X_universal_speed_integer_DER.bin", AsnEncodingRules.DER, "mph/kmph require implicit [0]/[1], not Universal INTEGER.")]
		[DataRow("X_unknown_speed_CER.bin", AsnEncodingRules.CER, "CHOICE alternative [2] is undefined.")]
		[DataRow("X_unknown_speed_DER.bin", AsnEncodingRules.DER, "CHOICE alternative [2] is undefined.")]
		[DataRow("X_unknown_trailing_field_CER.bin", AsnEncodingRules.CER, "Rocket has no extension marker; unknown extra field is forbidden.")]
		[DataRow("X_unknown_trailing_field_DER.bin", AsnEncodingRules.DER, "Rocket has no extension marker; unknown extra field is forbidden.")]
		[DataRow("X_utf8_overlong_CER.bin", AsnEncodingRules.CER, "Overlong UTF-8 sequence.")]
		[DataRow("X_utf8_overlong_DER.bin", AsnEncodingRules.DER, "Overlong UTF-8 sequence.")]
		[DataRow("X_utf8_surrogate_CER.bin", AsnEncodingRules.CER, "UTF-8 encodes a surrogate, which is not a Unicode scalar value.")]
		[DataRow("X_utf8_surrogate_DER.bin", AsnEncodingRules.DER, "UTF-8 encodes a surrogate, which is not a Unicode scalar value.")]
		[DataRow("X_utf8_truncated_CER.bin", AsnEncodingRules.CER, "Incomplete three-octet UTF-8 sequence.")]
		[DataRow("X_utf8_truncated_DER.bin", AsnEncodingRules.DER, "Incomplete three-octet UTF-8 sequence.")]
		[DataRow("X_wrong_field_order_CER.bin", AsnEncodingRules.CER, "SEQUENCE fields are out of declaration order.")]
		[DataRow("X_wrong_field_order_DER.bin", AsnEncodingRules.DER, "SEQUENCE fields are out of declaration order.")]
		[DataRow("B01_explicit_default.bin", AsnEncodingRules.BER, null)]
		[DataRow("B02_outer_indefinite_mixed.bin", AsnEncodingRules.BER, null)]
		[DataRow("B03_speed_indefinite.bin", AsnEncodingRules.BER, null)]
		[DataRow("B04_payload_indefinite.bin", AsnEncodingRules.BER, null)]
		[DataRow("B05_constructed_name.bin", AsnEncodingRules.BER, null)]
		[DataRow("B06_nested_constructed_message.bin", AsnEncodingRules.BER, null)]
		[DataRow("B07_constructed_payload_string.bin", AsnEncodingRules.BER, null)]
		[DataRow("B08_nonminimal_outer_length.bin", AsnEncodingRules.BER, null)]
		[DataRow("B09_explicit_default_cer_framing.bin", AsnEncodingRules.BER, null)]
		[DataRow("C01_primitive_1001.bin", AsnEncodingRules.BER, null)]
		[DataRow("C02_constructed_short.bin", AsnEncodingRules.BER, null)]
		[DataRow("C03_fragment999.bin", AsnEncodingRules.BER, null)]
		[DataRow("C04_definite_payload.bin", AsnEncodingRules.BER, null)]
		[DataRow("C05_definite_choice_wrapper.bin", AsnEncodingRules.BER, null)]
		[DataRow("N01_empty_name_CER.bin", AsnEncodingRules.CER, "Name violates SIZE(1..16): zero characters.")]
		[DataRow("N01_empty_name_DER.bin", AsnEncodingRules.DER, "Name violates SIZE(1..16): zero characters.")]
		[DataRow("N02_name17_ascii_CER.bin", AsnEncodingRules.CER, "Name violates SIZE(1..16): 17 characters.")]
		[DataRow("N02_name17_ascii_DER.bin", AsnEncodingRules.DER, "Name violates SIZE(1..16): 17 characters.")]
		[DataRow("N03_name17_astral_CER.bin", AsnEncodingRules.CER, "Name violates SIZE(1..16): 17 Unicode scalar values.")]
		[DataRow("N03_name17_astral_DER.bin", AsnEncodingRules.DER, "Name violates SIZE(1..16): 17 Unicode scalar values.")]
		[DataRow("N04_fuel3_CER.bin", AsnEncodingRules.CER, "ENUMERATED has no extension marker: undefined value 3 is forbidden.")]
		[DataRow("N04_fuel3_DER.bin", AsnEncodingRules.DER, "ENUMERATED has no extension marker: undefined value 3 is forbidden.")]
		[DataRow("N05_fuel_negative_CER.bin", AsnEncodingRules.CER, "ENUMERATED value -1 is outside the defined alternatives.")]
		[DataRow("N05_fuel_negative_DER.bin", AsnEncodingRules.DER, "ENUMERATED value -1 is outside the defined alternatives.")]
		[DataRow("V01_minimum_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V01_minimum_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V01_minimum_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V02_mph100_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V02_mph100_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V02_mph100_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V03_kmph128_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V03_kmph128_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V03_kmph128_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V04_message_empty_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V04_message_empty_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V04_message_empty_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V05_name16_ascii_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V05_name16_ascii_CER.bin", AsnEncodingRules.CER, null)]
		[DataRow("V05_name16_ascii_DER.bin", AsnEncodingRules.DER, null)]
		[DataRow("V06_unicode_BER.bin", AsnEncodingRules.BER, null)]
		[DataRow("V06_unicode_CER.bin", AsnEncodingRules.CER, null)]
		public async Task Test_01_WorldSchema(string Binary, AsnEncodingRules Rules,
			string ExpectedError)
		{
			try
			{
				await Read("World-Schema.asn1", "Test_01_WorldSchema", "World_Schema",
					"Rocket", "Binaries\\World-Schema\\" + Binary, Rules);

				if (!string.IsNullOrEmpty(ExpectedError))
					Assert.Fail(ExpectedError);
			}
			catch (AsnContentException ex)
			{
				if (string.IsNullOrEmpty(ExpectedError))
					ExceptionDispatchInfo.Capture(ex).Throw();
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				if (string.IsNullOrEmpty(ExpectedError))
					ExceptionDispatchInfo.Capture(ex).Throw();

				if (ex is not AsnContentException)
					ExceptionDispatchInfo.Capture(ex).Throw();
			}
		}

		[TestMethod]
		[DataRow("Record", "304B020105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", null)]
		[DataRow("Record", "304B8A0105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "untagged is tagged; untagged components use the UNIVERSAL tags of their types.")]
		[DataRow("Record", "30490201058001068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "defaultTagged is implicitly tagged; tags are explicit by default in EXPLICIT TAGS modules.")]
		[DataRow("Record", "304D020105A003020106A1050C03616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "implicitTagged is explicitly tagged; the tag is declared IMPLICIT.")]
		[DataRow("Record", "3049020105A00302010681036162638201FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "explicitTagged is implicitly tagged; the tag is declared EXPLICIT.")]
		[DataRow("Record", "3049020105A0030201068103616263A2030101FF83020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "optionalTagged is implicitly tagged; the tag is explicit.")]
		[DataRow("Record", "304D020105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A5083006020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "implicitList is explicitly tagged; the tag is declared IMPLICIT.")]
		[DataRow("Record", "3049020105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A6060C01610C0162A708020101A003020102A8053003020103A903020109", "explicitSet is implicitly tagged; the tag is explicit.")]
		[DataRow("Record", "304D020105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A70A3008020101A003020102A8053003020103A903020109", "implicitPair is explicitly tagged; the tag is declared IMPLICIT.")]
		[DataRow("Record", "3049020105A0030201068103616263A2030101FFA30404020102A003020107A40481027879A506020101020102A60831060C01610C0162A708020101A003020102A803020103A903020109", "explicitPair is implicitly tagged; the tag is explicit.")]
		[DataRow("Record", "3039020105A0030201068103616263A2030101FF010100A40B30090201FFA0040202012CA500A6023100A708020101A003020102A9050C0368656A", null)]
		[DataRow("Record", "3035020105A0030201068103616263A2030101FF010100A40930070201FF8002012CA500A6023100A706020101800102A9050C0368656A", "Pair.second is implicitly tagged; the tag is explicit.")]
		[DataRow("Record", "304C020105A0030201068103616263A2030101FFA304040201023003020109A405A003020100A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", null)]
		[DataRow("Record", "304A020105A0030201068103616263A2030101FFA304040201023003020109A403800100A506020101020102A60831060C01610C0162A708020101A003020102A8053003020103A903020109", "Selection.number is implicitly tagged; the tag is explicit.")]
		[DataRow("Tagged", "304141010162030C014C630302012E640A300841010262030C0145800103A103410104A2030C0152A30562030C0157A40A300841010562030C0158C5010666030101FF", null)]
		[DataRow("Tagged", "304B610302010162030C014C630302012E640C300A610302010262030C0145A003020103A1056103020104A2030C0152A30562030C0157A40C300A610302010562030C0158C5010666030101FF", "Counter is explicitly tagged; the APPLICATION tag of the type is declared IMPLICIT.")]
		[DataRow("Tagged", "303741010142014C630302012E64083006410102420145800103A103410104820152A303420157A4083006410105420158C5010666030101FF", "Label is implicitly tagged; the APPLICATION tag of the type is explicit.")]
		[DataRow("Tagged", "304141010162030C014C640302012E640A300841010262030C0145800103A103410104A2030C0152A30562030C0157A40A300841010562030C0158C5010666030101FF", "region uses the tag of Envelope; Region has the tag [APPLICATION 3].")]
		[DataRow("Tagged", "303D41010162030C014C630302012E640841010262030C0145800103A103410104A2030C0152A30562030C0157A40841010562030C0158C5010666030101FF", "Envelope is implicitly tagged; the APPLICATION tag of the type is explicit.")]
		[DataRow("Tagged", "303F41010162030C014C630302012E640A300841010262030C0145800103810104A2030C0152A30562030C0157A40A300841010562030C0158C5010666030101FF", "wrappedCounter lacks the APPLICATION tag of Counter inside the explicit tag [1].")]
		[DataRow("Tagged", "304341010162030C014C630302012E640A300841010262030C0145800103A103410104A20562030C0152A30562030C0157A40A300841010562030C0158C5010666030101FF", "replacedLabel has the APPLICATION tag of Label inside [2]; the implicit tag replaces it.")]
		[DataRow("Tagged", "304341010162030C014C630302012E640A300841010262030C0145800103A103410104A2030C0152A30562030C0157A40C640A300841010562030C0158C5010666030101FF", "replacedEnvelope has the APPLICATION tag of Envelope inside [4]; the implicit tag replaces it.")]
		[DataRow("Tagged", "304141010162030C014C630302012E640A300841010262030C0145800103A103410104A2030C0152A30562030C0157A40A300841010562030C015845010666030101FF", "privateTag uses the APPLICATION tag class instead of PRIVATE.")]
		[DataRow("Tagged", "304141010162030C014C630302012E640A300841010262030C0145800103A103410104A2030C0152A30562030C0157A40A300841010562030C0158C50106A6030101FF", "applicationTag uses the CONTEXT SPECIFIC tag class instead of APPLICATION.")]
		[DataRow("Region", "63080C064575726F7065", null)]
		[DataRow("Region", "7E080C064575726F7065", "Region uses the tag [APPLICATION 30] instead of [APPLICATION 3].")]
		[DataRow("Envelope", "640E300C41010762070C05536576656E", null)]
		[DataRow("Envelope", "E40E300C41010762070C05536576656E", "Envelope uses the tag [PRIVATE 4] instead of [APPLICATION 4].")]
		public async Task Test_02_TaggingExplicit(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("TaggingExplicit.asn1", "Test_02_TaggingExplicit", "TaggingExplicit", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Record", "304A0201FE800203E8A103020103A207A30506032A0304A306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", null)]
		[DataRow("Record", "304C0201FEA004020203E8A103020103A207A30506032A0304A306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", "defaultTagged is explicitly tagged; tags are implicit by default in IMPLICIT TAGS modules.")]
		[DataRow("Record", "30480201FE800203E8810103A207A30506032A0304A306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", "explicitTagged is implicitly tagged; the tag is declared EXPLICIT.")]
		[DataRow("Record", "304C0201FE800203E8A103020103A207A30506032A0304A3083006020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", "taggedPair is explicitly tagged; the tag is implicit.")]
		[DataRow("Record", "304C0201FE800203E8A103020103A207A30506032A0304A306020101020102A412301030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", "taggedList is explicitly tagged; the tag is implicit.")]
		[DataRow("Record", "304C0201FE800203E8A103020103A207A30506032A0304A306020101020102A41030060201030201043006020105020106A50B310902010102010202010386095072696E7461626C65A7030101FF", "taggedSet is explicitly tagged; the tag is implicit.")]
		[DataRow("Record", "304C0201FE800203E8A103020103A207A30506032A0304A306020101020102A41030060201030201043006020105020106A509020101020102020103A60B13095072696E7461626C65A7030101FF", "taggedString is explicitly tagged; the tag is implicit.")]
		[DataRow("Record", "304A0201FE800203E8A103020103A207A30584032A0304A306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", "InnerChoice.oid is tagged; the alternative is untagged.")]
		[DataRow("Record", "30250201FE800203E8A103020103A208A206020107020108A306020101020102A400A7030101FF", null)]
		[DataRow("Record", "30270201FE800203E8A103020103A20AA2083006020107020108A306020101020102A400A7030101FF", "Selection.pair is explicitly tagged; the tag is implicit.")]
		[DataRow("Record", "304A0201FE800203E8A103020103A207810548656C6C6FA306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", null)]
		[DataRow("Record", "304C0201FE800203E8A103020103A209A1070C0548656C6C6FA306020101020102A41030060201030201043006020105020106A50902010102010202010386095072696E7461626C65A7030101FF", "Selection.text is explicitly tagged; the tag is implicit.")]
		[DataRow("Message", "302E630B4101016203020102800103A0084101046203020105A10D630B4101066203020107800108300641010941010A", null)]
		[DataRow("Message", "303C630F61030201016203020102A003020103A00A61030201046203020105A111630F61030201066203020107A003020108300A6103020109610302010A", "Counter is explicitly tagged; the APPLICATION tag of the type is implicit.")]
		[DataRow("Message", "30286309410101420102800103A006410104420105A10B6309410106420107800108300641010941010A", "Wrapped is implicitly tagged; the APPLICATION tag of the type is declared EXPLICIT.")]
		[DataRow("Message", "3034630D300B4101016203020102800103A00A30084101046203020105A10F630D300B4101066203020107800108300641010941010A", "Envelope is explicitly tagged; the APPLICATION tag of the type is implicit.")]
		[DataRow("Message", "3032630D4101016203020102A003410103A0084101046203020105A10F630D4101066203020107A003410108300641010941010A", "Envelope.tagged has the APPLICATION tag of Counter inside [0]; the implicit tag replaces it.")]
		[DataRow("Message", "3030630B4101016203020102800103A00A63084101046203020105A10D630B4101066203020107800108300641010941010A", "taggedEnvelope has the APPLICATION tag of Envelope inside [0]; the implicit tag replaces it.")]
		[DataRow("Message", "302C630B4101016203020102800103A0084101046203020105A10B4101066203020107800108300641010941010A", "explicitEnvelope lacks the APPLICATION tag of Envelope inside the explicit tag [1].")]
		[DataRow("Envelope", "630841010B620302010C", null)]
		[DataRow("Envelope", "300841010B620302010C", "Envelope uses the UNIVERSAL SEQUENCE tag instead of [APPLICATION 3].")]
		public async Task Test_03_TaggingImplicit(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("TaggingImplicit.asn1", "Test_03_TaggingImplicit", "TaggingImplicit", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Record", "3024800101810154A206A2048102496EA309020101020102020103A406800104810105850100", null)]
		[DataRow("Record", "3026A003020101810154A206A2048102496EA309020101020102020103A406800104810105850100", "number is explicitly tagged; automatic tags are implicit.")]
		[DataRow("Record", "3026800101A1030C0154A206A2048102496EA309020101020102020103A406800104810105850100", "text is explicitly tagged; automatic tags are implicit.")]
		[DataRow("Record", "3026800101810154A206A2048102496EA30B3009020101020102020103A406800104810105850100", "list is explicitly tagged; automatic tags are implicit.")]
		[DataRow("Record", "3026800101810154A206A2048102496EA309020101020102020103A4083006800104810105850100", "pair is explicitly tagged; automatic tags are implicit.")]
		[DataRow("Record", "3024800101810154A206A2048102496EA309020101020102020103A406800104810105860100", "flag is tagged [6]; automatic tags are numbered in order.")]
		[DataRow("Record", "3026800101810154A208A206A1040C02496EA309020101020102020103A406800104810105850100", "InnerChoice.text is explicitly tagged; automatic tags are implicit.")]
		[DataRow("Record", "3024800101810154A206A3048102496EA309020101020102020103A406800104810105850100", "Selection.inner is tagged [3]; automatic tags are numbered in order.")]
		[DataRow("Record", "30200201010C01540C02496E30090201010201020201033006020104020105010100", "Components are not automatically tagged.")]
		[DataRow("Record", "301780019CA208A106800101810102A300A406800103810104", null)]
		[DataRow("Record", "301980019CA20AA1083006800101810102A300A406800103810104", "Selection.pair is explicitly tagged; automatic tags are implicit.")]
		[DataRow("Record", "3019800100A204800200FFA303020100A4068001008101008501FF", null)]
		[DataRow("Record", "301B800100A206A004020200FFA303020100A4068001008101008501FF", "Selection.number is explicitly tagged; automatic tags are implicit.")]
		[DataRow("PartiallyTagged", "3013020101850102A603020103A7038001FF010100", null)]
		[DataRow("PartiallyTagged", "3013800101850102A603020103A7038001FF010100", "untagged is tagged; automatic tagging is not applied, since other components are tagged.")]
		[DataRow("PartiallyTagged", "3015020101A503020102A603020103A7038001FF010100", "tagged is explicitly tagged; tags are implicit by default in AUTOMATIC TAGS modules.")]
		[DataRow("PartiallyTagged", "3011020101850102860103A7038001FF010100", "explicitTagged is implicitly tagged; the tag is declared EXPLICIT.")]
		[DataRow("PartiallyTagged", "3013020101850102A603020103A7038001FF880100", "flag is tagged; automatic tagging is not applied, since other components are tagged.")]
		public async Task Test_04_TaggingAutomatic(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("TaggingAutomatic.asn1", "Test_04_TaggingAutomatic", "TaggingAutomatic", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("PKIX1Explicit88", "AlgorithmIdentifier", "300A06082A8648CE3D040302", null)]
		[DataRow("PKIX1Explicit88", "Validity", "301E170D3236313133303138343131335A170D3237313133303138343131335A", null)]
		[DataRow("PKIX1Explicit88", "SubjectPublicKeyInfo", "3059301306072A8648CE3D020106082A8648CE3D03010703420004F377BE861F5ACAC3701FCBBFF812AA27B3651DD7C4052C847429C5572670ECA66F78F7A51090D81CA34FC513BBA1326AD7154BAAE0A2C3785217B8F8287DFEEA", null)]
		[DataRow("PKIX1Explicit88", "Extension", "30120603551D130101FF040830060101FF020102", null)]
		[DataRow("PKIX1Explicit88", "Name", "30283114301206035504030C0B416C7465726E61746976653110300E060355040A0C074578616D706C65", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "820B6578616D706C652E6F7267", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "8704C0000201", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "811074657374406578616D706C652E6F7267", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "861468747470733A2F2F6578616D706C652E6F72672F", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "A42A30283114301206035504030C0B416C7465726E61746976653110300E060355040A0C074578616D706C65", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "A00E06032A0304A0070C054F74686572", null)]
		[DataRow("PKIX1Implicit88", "GeneralName", "840B6578616D706C652E6F7267", "directoryName [4] is a CHOICE, and therefore explicitly tagged.")]
		[DataRow("PKIX1Implicit88", "GeneralName", "A20D160B6578616D706C652E6F7267", "dNSName [2] is implicitly tagged.")]
		[DataRow("PKIX1Implicit88", "AuthorityKeyIdentifier", "30168014B6D867E359CF1539327ED5AC4029CF3389DB3D23", null)]
		[DataRow("PKIX1Implicit88", "BasicConstraints", "30060101FF020102", null)]
		[DataRow("PKIX1Implicit88", "DistributionPoint", "3020A01EA01C861A687474703A2F2F6578616D706C652E6F72672F63726C2E646572", null)]
		[DataRow("PKIX1Implicit88", "PolicyInformation", "300606042A030405", null)]
		public async Task Test_05_X509(string ModuleName, string TypeName,
			string Encoded, string ExpectedError)
		{
			await Read("X.509\\PKIXCRMF.asn1", "Test_05_X509", ModuleName, TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		public async Task Test_06_X509_Certificate()
		{
			await Read("X.509\\PKIXCRMF.asn1", "Test_05_X509", "PKIX1Explicit88",
				"Certificate", "Binaries\\X.509\\Certificate.der", AsnEncodingRules.DER);
		}

		[TestMethod]
		[DataRow("Record", "300F8001028101418201FF830100840102", null)]
		[DataRow("RecordV2", "300F8001028101418201FF830100840102", null)]
		[DataRow("RecordV2", "3003800101", null)]
		[DataRow("RecordV2", "3006800101840107", null)]
		[DataRow("Properties", "310A80010C81054142434445", null)]
		[DataRow("Ranges", "30098001078101FF820119", null)]
		[DataRow("Ranges", "300980010C8101FF82010F", "both is not in the intersection of 1..10 and 5..20.")]
		[DataRow("Ranges", "30098001048101FF82010F", "both is not in the intersection of 1..10 and 5..20.")]
		[DataRow("Ranges", "300980010781010082010F", "nonZero is 0.")]
		public async Task Test_07_Extensibility(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("Extensibility.asn1", "Test_07_Extensibility", "Extensibility", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Parameters", "300F80011081010282010283010C840102", null)]
		[DataRow("Parameters", "300F80011081010182010183017F840101", null)]
		[DataRow("Parameters", "300F80010F81010282010283010C840102", "version must be v1-0.")]
		[DataRow("Parameters", "300F80011081010382010283010C840102", "level must be low or medium.")]
		[DataRow("Parameters", "300F80011081010282010083010C840102", "mode must be low or high.")]
		[DataRow("Parameters", "300F800110810102820102830107840102", "rounds must be in 8..127.")]
		[DataRow("Parameters", "300F80011081010282010283010C840103", "format must be v1 or v2.")]
		public async Task Test_08_ConstraintReferences(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("ConstraintReferences.asn1", "Test_08_ConstraintReferences",
				"ConstraintReferences", TypeName, Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Record", "3007A003800101A100", null)]
		[DataRow("Record", "3004A000A100", "period requires notBefore or notAfter.")]
		[DataRow("Record", "300AA003800101A103800141", "pair requires both or none of issuer and serial.")]
		[DataRow("Record", "300CA003800101A100A203800105", "ranges requires high.")]
		public async Task Test_09_ComponentConstraints(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("ComponentConstraints.asn1", "Test_09_ComponentConstraints",
				"ComponentConstraints", TypeName, Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Record", "301180010381014282022A0383022A04840104", null)]
		[DataRow("Record", "301280010381014282032A876783022A04840102", null)]
		[DataRow("Record", "301180010481014282022A0383022A04840104", "prime must be 2, 3, 5 or 7.")]
		[DataRow("Record", "301180010381014482022A0383022A04840104", "grade must be A, B or C.")]
		[DataRow("Record", "301180010381014282022A0383022A04840105", "even must be 2, 4 or 6.")]
		public async Task Test_10_ValueSets(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("ValueSets.asn1", "Test_10_ValueSets", "ValueSets", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Content", "30078005416C696365", null)]
		[DataRow("Content", "300B8009416C6578616E646572", "name is limited to 8 characters.")]
		[DataRow("Content", "300E8005416C696365810550726F662E", "title is limited to 4 characters.")]
		public async Task Test_11_ParameterizedTypes(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("ParameterizedTypes.asn1", "Test_11_ParameterizedTypes",
				"ParameterizedTypes", TypeName, Encoded, ExpectedError);
		}

		[TestMethod]
		public async Task Test_12_CircularClasses()
		{
			Type T = await GetCompiledType("CircularClassesA.asn1", "Test_12_CircularClasses",
				"CircularClassesA", "_DefinedValues");

			Array Extensions = (Array)T.GetField("Extensions").GetValue(null);
			Assert.AreEqual(2, Extensions.Length);

			object Extension = Extensions.GetValue(0);
			Assert.AreEqual("1.2.1", Extension.GetType().GetField("id").GetValue(Extension).ToString());

			Extension = Extensions.GetValue(1);
			Assert.AreEqual("1.2.2", Extension.GetType().GetField("id").GetValue(Extension).ToString());
		}

		[TestMethod]
		public async Task Test_13_OpenType_Null()
		{
			// NULL values of open types identified by Object Identifiers are decoded into
			// value classes. Encoded values are available also.

			Construct Parsed = await Read("InformationObjects.asn1", "Test_13_InformationObjects",
				"InformationObjects", "AlgorithmIdentifier",
				Convert.FromHexString("300706038837010500"), AsnEncodingRules.DER);

			object Parameters = GetField(Parsed, "parameters");
			Assert.IsNotNull(Parameters);
			Assert.AreEqual("TypeValue", Parameters.GetType().Name);
			Assert.AreEqual("nullAlgorithm", Parameters.GetType().DeclaringType?.Name);
			Assert.AreEqual(DBNull.Value, GetField(Parameters, "Value"));
			Assert.AreEqual("0500", Convert.ToHexString((byte[])GetField(Parsed, "_rawparameters")));

			// Absent values.

			Parsed = await Read("InformationObjects.asn1", "Test_13_InformationObjects",
				"InformationObjects", "AlgorithmIdentifier",
				Convert.FromHexString("300606042A864802"), AsnEncodingRules.DER);

			Assert.IsNull(GetField(Parsed, "parameters"));
			Assert.IsNull(GetField(Parsed, "_rawparameters"));
		}

		[TestMethod]
		public async Task Test_14_Value_Order()
		{
			// Values are initialized after the values they reference, even if defined
			// later in the module.

			Type T = await GetCompiledType("PKCS\\PKCS#5\\RFC8018.asn1", "Test_14_Value_Order",
				"PKCS5v2_1", "_DefinedValues");

			Construct Default = (Construct)T.GetField("algid_hmacWithSHA1").GetValue(null);
			Assert.AreEqual("1.2.840.113549.2.7",
				Default.GetType().GetField("algorithm").GetValue(Default).ToString());

			Array PRFs = (Array)T.GetField("PBKDF2_PRFs").GetValue(null);
			Assert.AreEqual(7, PRFs.Length);

			object PRF = PRFs.GetValue(0);
			Assert.AreEqual("1.2.840.113549.2.7",
				PRF.GetType().GetField("id").GetValue(PRF).ToString());
		}

		[TestMethod]
		[DataRow("Times", "3044180F32303236313230313132333435365A170D3236313230313132333435365A800F32303235303130313030303030305A811132303335313233313233353935392E355A", null)]
		[DataRow("Times", "3011180F32303236313230313132333435365A", null)]
		[DataRow("Times", "3010180E3230323631323031313233343536", "GeneralizedTime values are encoded in UTC (Z) in DER.")]
		[DataRow("Times", "3014181232303236313230313132333435362E35305A", "Fractions of seconds have no trailing zeros in DER.")]
		[DataRow("UsefulTimes", "30411F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E355380083230323631323032", null)]
		[DataRow("UsefulTimes", "30371F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E3553", null)]
		[DataRow("UsefulTimes", "30371F1F0832303236313330311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E3553", "DATE has month 13.")]
		[DataRow("UsefulTimes", "30371F1F0832303236313230311F20063132363030301F210E32303236313230313132333435361F220F3159324D3344543448354D362E3553", "TIME-OF-DAY has minute 60.")]
		[DataRow("UsefulTimes", "30381F1F0832303236313230311F20063132333435361F210F3230323631323031543132333435361F220F3159324D3344543448354D362E3553", "DATE-TIME values are encoded without T.")]
		[DataRow("UsefulTimes", "30381F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F2210503159324D3344543448354D362E3553", "DURATION values are encoded without P.")]
		[DataRow("UsefulTimes", "30361A0832303236313230311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E3553", "DATE uses the tag [UNIVERSAL 31], not the tag of VisibleString.")]
		[DataRow("UsefulTimes", "302B1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F2203543053", null)]
		[DataRow("UsefulTimes", "302A1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F22023144", null)]
		[DataRow("UsefulTimes", "302A1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F22023157", null)]
		[DataRow("UsefulTimes", "302B1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F2203314454", "DURATION has an empty time part.")]
		[DataRow("UsefulTimes", "302C1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F22043344324D", "DURATION components are out of order.")]
		[DataRow("UsefulTimes", "302C1F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F220431593159", "DURATION has two Y components.")]
		[DataRow("Measurement", "300D090380FF038003C0FD03810140", null)]
		[DataRow("Measurement", "30020900", null)]
		[DataRow("Measurement", "300609048103FF01", null)]
		[DataRow("Measurement", "300D0903B0FF038003C0FD03810140", "Binary REAL encodings with base indicator 3 are reserved.")]
		[DataRow("Measurement", "300D090380FF038003C0FD03810144", "Special REAL value 44 is reserved.")]
		public async Task Test_15_TimeTypes(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("TimeTypes.asn1", "Test_15_TimeTypes", "TimeTypes", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Strings", "301E1C0C00000041000000E5000020AC190247781B01651501568004000000F6", null)]
		[DataRow("Strings", "301E1C0C00000041000000E5000020AC190247781B01E91501568004000000F6", null)]
		[DataRow("Strings", "30061C040001F600", null)]
		[DataRow("Strings", "30051C03000041", "UniversalString contents consist of 4-octet characters.")]
		[DataRow("Strings", "30061C040000D800", "UniversalString characters are Unicode scalar values.")]
		[DataRow("Strings", "300419024778", "universal is missing.")]
		[DataRow("Alternatives", "3003140154", null)]
		[DataRow("Alternatives", "30030C0155", null)]
		[DataRow("Alternatives", "300404020102", null)]
		[DataRow("Alternatives", "300C1301501401540C0155040101", null)]
		[DataRow("Alternatives", "3000", null)]
		[DataRow("Alternatives", "30031A0154", "No component accepts a VisibleString.")]
		[DataRow("Alternatives", "30060C0155140154", "teletex follows utf8.")]
		public async Task Test_16_StringTypes(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("StringTypes.asn1", "Test_16_StringTypes", "StringTypes", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("LanguageString", "310E1302656E1C080000006100000062", null)]
		[DataRow("LanguageString", "310A1302656E1E0400610062", null)]
		[DataRow("LanguageString", "31111305656E2D47421C080000006100000062", null)]
		[DataRow("LanguageString", "310F1303656E671C080000006100000062", "language has 3 characters.")]
		[DataRow("LanguageString", "31041302656E", "string is missing.")]
		[DataRow("LanguageString", "31121302656E130273761C080000006100000062", "language appears twice.")]
		[DataRow("Mixed", "31103006020101020102140154A0030101FF", null)]
		[DataRow("Mixed", "31053003020101", null)]
		[DataRow("Mixed", "3108140154A0030101FF", "numbers is missing.")]
		[DataRow("Lists", "30053103020105", null)]
		[DataRow("Lists", "30053003020105", null)]
		[DataRow("Lists", "300A30030201053103020106", null)]
		[DataRow("Lists", "300A31030201063003020105", "setOf precedes sequenceOf.")]
		[DataRow("Calendar", "30143108020207CF020207EAA008300602010102010C", null)]
		[DataRow("Calendar", "300E310C020207CF020207D0020207D1", null)]
		[DataRow("Calendar", "3028A026302402010102010202010302010402010502010602010702010802010902010A02010B02010C", null)]
		[DataRow("Calendar", "30123110020207CF020207D0020207D1020207D2", "years has 4 elements.")]
		[DataRow("Calendar", "30023100", "years has no elements.")]
		[DataRow("Calendar", "302BA029302702010102010202010302010402010502010602010702010802010902010A02010B02010C020101", "months has 13 elements.")]
		[DataRow("Calendar", "3004A0023000", "months has no elements.")]
		[DataRow("Permissions", "300A310830060C0161020101", null)]
		[DataRow("Permissions", "3012311030060C016102010130060C0162020102", null)]
		public async Task Test_17_SetComponents(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("SetComponents.asn1", "Test_17_SetComponents", "SetComponents", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Holder", "300781000500820101", null)]
		[DataRow("Holder", "3006020105820101", null)]
		[DataRow("Holder", "30060C0178820102", null)]
		[DataRow("Holder", "3003820103", null)]
		[DataRow("Holder", "30088101000500820101", "NULL values have no contents.")]
		[DataRow("Holder", "30028100", "number is missing.")]
		[DataRow("Container", "300413024142", null)]
		[DataRow("Container", "300302010A", null)]
		[DataRow("Container", "3003020114", "small must be in 0..10.")]
		[DataRow("Container", "3006020105800100", null)]
		[DataRow("Container", "3000", null)]
		[DataRow("Setting", "3003020107", null)]
		[DataRow("Setting", "30060A0102020107", null)]
		[DataRow("Setting", "30060A0103020107", "Level has no value 3.")]
		[DataRow("Setting", "3006020101020107", "level is ENUMERATED, not INTEGER.")]
		[DataRow("Tags", "A003020101", null)]
		[DataRow("Tags", "9F200105", null)]
		[DataRow("Tags", "9F400106", null)]
		[DataRow("Tags", "C00107", null)]
		[DataRow("Tags", "5F640108", null)]
		[DataRow("Tags", "800105", "a is a constructed SEQUENCE.")]
		[DataRow("Tags", "9F1F0105", "No alternative has the tag [31].")]
		[DataRow("Tags", "400105", "No alternative has the tag [APPLICATION 0].")]
		[DataRow("Tags", "BF2003020105", "b is a primitive INTEGER.")]
		public async Task Test_18_ChoiceValues(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("ChoiceValues.asn1", "Test_18_ChoiceValues", "ChoiceValues", TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("Attribute", "300A800101A1050C03426F62", null)]
		[DataRow("Attribute", "3008800102A10302012A", null)]
		[DataRow("Attribute", "3009800102A10402020096", null)]
		[DataRow("Attribute", "3047800101A1420C4078787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878787878", null)]
		[DataRow("Attribute", "3008800165A10302012A", "id must be in 0..ub-id.")]
		[DataRow("Labels", "3103800141", null)]
		[DataRow("Labels", "3106800141810142", null)]
		[DataRow("Labeled", "3005A003800141", null)]
		[DataRow("Labeled", "3005A003810142", null)]
		[DataRow("Labeled", "3002A000", "labels requires at least one label.")]
		public async Task Test_19_InitializationOrder(string TypeName, string Encoded,
			string ExpectedError)
		{
			await Read("InitializationOrder.asn1", "Test_19_InitializationOrder",
				"InitializationOrder", TypeName, Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("PKCS_1", "RSAES_OAEP_params", "3014A212301006092A864886F70D0101090403616263", null)]
		[DataRow("PKCS_1", "RSAES_OAEP_params", "3000", null)]
		[DataRow("UsefulDefinitions", "Period", "300CA2020500A4063104020207EA", null)]
		[DataRow("PkiPmiExternalDataTypes", "UniversalCommonName", "310E1302656E1C080000004100000042", null)]
		[DataRow("PkiPmiExternalDataTypes", "UniversalCommonName", "310A1302656E1E0400410042", null)]
		[DataRow("PkiPmiExternalDataTypes", "PDSParameter", "310414024142", null)]
		[DataRow("PkiPmiExternalDataTypes", "ORAddress", "30123000310E300CA003020101A1051303426F62", null)]
		[DataRow("PkiPmiExternalDataTypes", "ORAddress", "300430003100", "ExtensionAttributes has no elements.")]
		[DataRow("CertificateExtensions", "PrivateKeyUsagePeriod", "3022800F31393934303431383038333733385A810F32303230303931373135303131345A", null)]
		public async Task Test_20_PKCS_1(string ModuleName, string TypeName,
			string Encoded, string ExpectedError)
		{
			await Read("PKCS\\PKCS#1\\RFC8017.asn1", "Test_23_PKCS_1", ModuleName, TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		[DataRow("SelectedAttributeTypes", "UiiFormat", "300402020100", null)]
		[DataRow("SelectedAttributeTypes", "UiiFormat", "30060A0102020102", null)]
		[DataRow("SelectedAttributeTypes", "UiiFormat", "30030A0102", "next is missing.")]
		[DataRow("EnhancedSecurity", "SecurityLabel", "310402020100", null)]
		[DataRow("EnhancedSecurity", "SecurityLabel", "310B0201031306536563726574", null)]
		[DataRow("EnhancedSecurity", "SecurityLabel", "310402020101", null)]
		[DataRow("Lightweight_Directory_Access_Protocol_V3", "Control", "30080403312E320101FF", null)]
		[DataRow("Lightweight_Directory_Access_Protocol_V3", "Control", "300B0403312E320101FF020105", null)]
		[DataRow("SchemaAdministration", "DITContentRuleDescription", "301B060355060631050603550607A40A31080C06706572736F6E0101FF", null)]
		[DataRow("DirectoryAbstractService", "EntryInformationSelection", "31050101FF0500", null)]
		public async Task Test_21_PKCS_10(string ModuleName, string TypeName,
			string Encoded, string ExpectedError)
		{
			await Read("PKCS\\PKCS#10\\RFC2986.asn1", "Test_21_PKCS_10", ModuleName, TypeName,
				Encoded, ExpectedError);
		}

		[TestMethod]
		public async Task Test_22_Null_Values()
		{
			// NULL values are represented by DBNull.Value, and absent values by null.

			Construct Parsed = await Read("ChoiceValues.asn1", "Test_18_ChoiceValues",
				"ChoiceValues", "Holder", Convert.FromHexString("300781000500820101"),
				AsnEncodingRules.DER);

			Assert.AreEqual(DBNull.Value, GetField(Parsed, "marker"));

			object Option = GetField(Parsed, "option");
			Assert.IsNotNull(Option);
			Assert.AreEqual("none", GetField(Option, "_choice").ToString());
			Assert.AreEqual(DBNull.Value, GetField(Option, "none"));
			Assert.IsNull(GetField(Option, "value"));

			Parsed = await Read("ChoiceValues.asn1", "Test_18_ChoiceValues",
				"ChoiceValues", "Holder", Convert.FromHexString("3003820103"),
				AsnEncodingRules.DER);

			Assert.IsNull(GetField(Parsed, "marker"));
			Assert.IsNull(GetField(Parsed, "option"));
		}

		[TestMethod]
		public async Task Test_23_Real_Values()
		{
			Construct Parsed = await Read("TimeTypes.asn1", "Test_15_TimeTypes", "TimeTypes",
				"Measurement", Convert.FromHexString("300D090380FF038003C0FD03810140"),
				AsnEncodingRules.DER);

			Assert.AreEqual(1.5, GetField(Parsed, "value"));
			Assert.AreEqual(-0.375, GetField(Parsed, "min"));
			Assert.AreEqual(double.PositiveInfinity, GetField(Parsed, "max"));

			// Decimal encodings: NR3, NR2 (with a decimal comma) and NR1 (X.690, §8.5.8).

			Parsed = await Read("TimeTypes.asn1", "Test_15_TimeTypes", "TimeTypes",
				"Measurement", Convert.FromHexString("301709070331352E452D318007022D302C3337358103013132"),
				AsnEncodingRules.BER);

			Assert.AreEqual(1.5, GetField(Parsed, "value"));
			Assert.AreEqual(-0.375, GetField(Parsed, "min"));
			Assert.AreEqual(12.0, GetField(Parsed, "max"));
		}

		[TestMethod]
		public async Task Test_24_Time_Values()
		{
			Construct Parsed = await Read("TimeTypes.asn1", "Test_15_TimeTypes", "TimeTypes",
				"Times", Convert.FromHexString("3044180F32303236313230313132333435365A170D3236313230313132333435365A800F32303235303130313030303030305A811132303335313233313233353935392E355A"),
				AsnEncodingRules.DER);

			Assert.AreEqual(new DateTimeOffset(2026, 12, 1, 12, 34, 56, TimeSpan.Zero), GetField(Parsed, "generalized"));
			Assert.AreEqual(new DateTimeOffset(2026, 12, 1, 12, 34, 56, TimeSpan.Zero), GetField(Parsed, "utc"));
			Assert.AreEqual(new DateTimeOffset(2025, 1, 1, 0, 0, 0, TimeSpan.Zero), GetField(Parsed, "notBefore"));
			Assert.AreEqual(new DateTimeOffset(2035, 12, 31, 23, 59, 59, 500, TimeSpan.Zero), GetField(Parsed, "notAfter"));

			Parsed = await Read("TimeTypes.asn1", "Test_15_TimeTypes", "TimeTypes",
				"UsefulTimes", Convert.FromHexString("30411F1F0832303236313230311F20063132333435361F210E32303236313230313132333435361F220F3159324D3344543448354D362E355380083230323631323032"),
				AsnEncodingRules.DER);

			Assert.AreEqual(new DateTime(2026, 12, 1), GetField(Parsed, "date"));
			Assert.AreEqual(new TimeSpan(12, 34, 56), GetField(Parsed, "timeOfDay"));
			Assert.AreEqual(new DateTime(2026, 12, 1, 12, 34, 56), GetField(Parsed, "dateTime"));
			Assert.AreEqual(new DateTime(2026, 12, 2), GetField(Parsed, "tagged"));

			Duration Duration = (Duration)GetField(Parsed, "duration");
			Assert.IsFalse(Duration.Negation);
			Assert.AreEqual(1, Duration.Years);
			Assert.AreEqual(2, Duration.Months);
			Assert.AreEqual(3, Duration.Days);
			Assert.AreEqual(4, Duration.Hours);
			Assert.AreEqual(5, Duration.Minutes);
			Assert.AreEqual(6.5, Duration.Seconds);
		}

		[TestMethod]
		public async Task Test_25_String_Values()
		{
			Construct Parsed = await Read("StringTypes.asn1", "Test_16_StringTypes",
				"StringTypes", "Strings", Convert.FromHexString("301E1C0C00000041000000E5000020AC190247781B01651501568004000000F6"),
				AsnEncodingRules.DER);

			Assert.AreEqual("Aå€", GetField(Parsed, "universal"));
			Assert.AreEqual("Gx", GetField(Parsed, "graphic"));
			Assert.AreEqual("e", GetField(Parsed, "general"));
			Assert.AreEqual("V", GetField(Parsed, "videotex"));
			Assert.AreEqual("ö", GetField(Parsed, "tagged"));

			// Octets are mapped to characters one by one (ISO/IEC 8859-1).

			Parsed = await Read("StringTypes.asn1", "Test_16_StringTypes",
				"StringTypes", "Strings", Convert.FromHexString("301E1C0C00000041000000E5000020AC190247781B01E91501568004000000F6"),
				AsnEncodingRules.DER);

			Assert.AreEqual("é", GetField(Parsed, "general"));

			// Characters outside of the Basic Multilingual Plane.

			Parsed = await Read("StringTypes.asn1", "Test_16_StringTypes",
				"StringTypes", "Strings", Convert.FromHexString("30061C040001F600"),
				AsnEncodingRules.DER);

			Assert.AreEqual("\U0001F600", GetField(Parsed, "universal"));
		}

		[TestMethod]
		public async Task Test_26_Set_Order()
		{
			// Components of SET values can appear in any order in BER.

			Construct Parsed = await Read("SetComponents.asn1", "Test_17_SetComponents",
				"SetComponents", "LanguageString",
				Convert.FromHexString("310E1C0800000061000000621302656E"), AsnEncodingRules.BER);

			Assert.AreEqual("en", GetField(Parsed, "language"));

			object StringChoice = GetField(Parsed, "string");
			Assert.AreEqual("ab", GetField(StringChoice, "universal"));
			Assert.IsNull(GetField(StringChoice, "bmp"));

			Parsed = await Read("SetComponents.asn1", "Test_17_SetComponents",
				"SetComponents", "Mixed",
				Convert.FromHexString("3110A0030101FF1401543006020101020102"), AsnEncodingRules.BER);

			Assert.AreEqual(2, ((Array)GetField(Parsed, "numbers")).Length);
			Assert.AreEqual("T", GetField(Parsed, "text"));
			Assert.AreEqual(true, GetField(Parsed, "flag"));
		}

		[TestMethod]
		public async Task Test_27_Element_Types()
		{
			// Element types defined inside SET OF and SEQUENCE OF types are named after
			// the defined types, using a suffix.

			Type ElementType = await GetCompiledType("SetComponents.asn1", "Test_17_SetComponents",
				"SetComponents", "RightsSeq");

			Construct Parsed = await Read("SetComponents.asn1", "Test_17_SetComponents",
				"SetComponents", "Permissions",
				Convert.FromHexString("300A310830060C0161020101"), AsnEncodingRules.DER);

			Array Rights = (Array)GetField(Parsed, "rights");
			Assert.AreEqual(ElementType.MakeArrayType(), Rights.GetType());
			Assert.AreEqual(1, Rights.Length);

			object Right = Rights.GetValue(0);
			Assert.AreEqual("a", GetField(Right, "name"));
			Assert.AreEqual("1", GetField(Right, "level").ToString());
		}

		[TestMethod]
		[DataRow("A003020101", "a")]
		[DataRow("9F200105", "b")]
		[DataRow("9F400106", "c")]
		[DataRow("C00107", "d")]
		[DataRow("5F640108", "e")]
		public async Task Test_28_Tag_Numbers(string Encoded, string Alternative)
		{
			// Tag numbers above 30 do not collide with lower tag numbers, or with tags of
			// other classes.

			Construct Parsed = await Read("ChoiceValues.asn1", "Test_18_ChoiceValues",
				"ChoiceValues", "Tags", Convert.FromHexString(Encoded), AsnEncodingRules.DER);

			Assert.AreEqual(Alternative, GetField(Parsed, "_choice").ToString());

			foreach (string Name in new string[] { "a", "b", "c", "d", "e" })
			{
				if (Name == Alternative)
					Assert.IsNotNull(GetField(Parsed, Name));
				else
					Assert.IsNull(GetField(Parsed, Name));
			}
		}

		[TestMethod]
		public async Task Test_29_Initialization_Order()
		{
			// Values are initialized before the constraints and information objects
			// referencing them, even if defined later in the module.

			Type T = await GetCompiledType("InitializationOrder.asn1", "Test_19_InitializationOrder",
				"InitializationOrder", "_DefinedValues");

			Assert.AreEqual("100", T.GetField("ub_id").GetValue(null).ToString());
			Assert.AreEqual("64", T.GetField("ub_name").GetValue(null).ToString());
			Assert.AreEqual("150", T.GetField("ub_age").GetValue(null).ToString());

			Array Attributes = (Array)T.GetField("Attributes").GetValue(null);
			Assert.AreEqual(2, Attributes.Length);

			object Attribute = Attributes.GetValue(1);
			Assert.AreEqual("2", GetField(Attribute, "id").ToString());
		}

		[TestMethod]
		public async Task Test_30_Object_Set_Exclusion()
		{
			// Objects excluded from an object set defined in another module are identified
			// by the values of their UNIQUE fields.

			Type T = await GetCompiledType("ObjectSetImports.asn1", "Test_37_ObjectSetImports",
				"ObjectSetImports", "_DefinedValues");

			Array Algorithms = (Array)T.GetField("EncryptionAlgorithms").GetValue(null);
			Assert.AreEqual(2, Algorithms.Length);

			Assert.AreEqual("1.2.840.5.2", GetField(Algorithms.GetValue(0), "id").ToString());
			Assert.AreEqual("1.2.840.5.3", GetField(Algorithms.GetValue(1), "id").ToString());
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
		public async Task Test_31_PKCS_15(string Section, string TypeName)
		{
			// Test vectors of PKCS #15 v1.1 (testvectors.txt, RSA Laboratories).

			foreach (byte[] Record in await GetPkcs15TestVector(Section))
			{
				await Read("PKCS\\PKCS#15\\PKCS-15.asn1", "Test_30_PKCS_15", "PKCS_15",
					TypeName, Record, AsnEncodingRules.DER);
			}
		}

		[TestMethod]
		public async Task Test_32_PKCS_15_TokenInfo()
		{
			// AlgorithmInfo, as corrected by PKCS #15 v1.1 Technical Corrigendum 2.

			Construct Parsed = await Read("PKCS\\PKCS#15\\PKCS-15.asn1", "Test_30_PKCS_15",
				"PKCS_15", "TokenInfo", (await GetPkcs15TestVector("2.2.3"))[0],
				AsnEncodingRules.DER);

			Assert.AreEqual("XY, Inc.", GetField(Parsed, "manufacturerID"));
			Assert.AreEqual("Digital signature card", GetField(Parsed, "label"));

			Array Algorithms = (Array)GetField(Parsed, "supportedAlgorithms");
			Assert.AreEqual(4, Algorithms.Length);

			object Algorithm = Algorithms.GetValue(0);
			Assert.AreEqual("1", GetField(Algorithm, "reference").ToString());
			Assert.AreEqual("1.3.14.3.2.26", GetField(Algorithm, "algId").ToString());

			Algorithm = Algorithms.GetValue(3);
			Assert.AreEqual("4", GetField(Algorithm, "reference").ToString());
			Assert.AreEqual("1.2.840.113549.3.7", GetField(Algorithm, "algId").ToString());
			Assert.AreEqual("encipher, decipher", GetField(Algorithm, "supportedOperations").ToString());
		}

		[TestMethod]
		public async Task Test_33_PKCS_15_URL()
		{
			// URL, as corrected by PKCS #15 v1.1 Technical Corrigendum 1.

			Construct Token = await Read("PKCS\\PKCS#15\\PKCS-15.asn1", "Test_30_PKCS_15",
				"PKCS_15", "PKCS15Token", (await GetPkcs15TestVector("3.3"))[0],
				AsnEncodingRules.DER);

			Array Objects = (Array)GetField(Token, "pkcs15Objects");
			object Certificates = GetField(Objects.GetValue(0), "certificates");
			Array Certs = (Array)GetField(Certificates, "objects");
			Assert.AreEqual(3, Certs.Length);

			object Url = GetCertificateUrl(Certs.GetValue(0));
			Assert.AreEqual("url", GetField(Url, "_choice").ToString());

			object Url2 = GetField(Url, "url");
			Assert.AreEqual("printable", GetField(Url2, "_choice").ToString());
			Assert.AreEqual("http://www.certs-r-us.com/cert1.crt", GetField(Url2, "printable"));

			Url = GetCertificateUrl(Certs.GetValue(2));
			Assert.AreEqual("urlWithDigest", GetField(Url, "_choice").ToString());
			Assert.AreEqual("http://www.certs-r-us.com/ca-cert.crt",
				GetField(GetField(Url, "urlWithDigest"), "url"));
		}

		private static object GetCertificateUrl(object Certificate)
		{
			object Attributes = GetField(GetField(Certificate, "x509Certificate"), "typeAttributes");
			object Value = GetField(Attributes, "value");
			Assert.AreEqual("indirect", GetField(Value, "_choice").ToString());

			object Reference = GetField(Value, "indirect");
			Assert.AreEqual("url", GetField(Reference, "_choice").ToString());

			return GetField(Reference, "url");
		}

		internal const string IdentifiableTypesNamespace = "Test_34_IdentifiableTypes";
		private const string IdPbeLike = "1.3.6.1.4.1.99999.1.2";
		private const string IdRsaLike = "1.3.6.1.4.1.99999.1.1";

		internal static Task<Type> GetIdentifiableType(string TypeName)
		{
			return GetCompiledType("IdentifiableTypes.asn1", IdentifiableTypesNamespace,
				"IdentifiableTypes", TypeName);
		}

		internal static Task<Construct> ReadIdentifiableType(string TypeName, string Encoded)
		{
			return Read("IdentifiableTypes.asn1", IdentifiableTypesNamespace,
				"IdentifiableTypes", TypeName, Convert.FromHexString(Encoded),
				AsnEncodingRules.DER);
		}

		[TestMethod]
		public async Task Test_34_Identifiable_Types()
		{
			// Types identified by Object Identifiers, in information objects of classes
			// having UNIQUE OBJECT IDENTIFIER fields, derive from partial abstract base
			// classes generated for the type fields of the classes, implementing
			// corresponding interfaces.

			Type PbeParameters = await GetIdentifiableType("PbeParameters");
			Type BaseClass = await GetIdentifiableType("ALGORITHM_Params");
			Type Interface = await GetIdentifiableType("IALGORITHM_Params");

			Assert.IsTrue(BaseClass.IsAbstract);
			Assert.IsTrue(Interface.IsInterface);
			Assert.AreEqual(BaseClass, PbeParameters.BaseType);
			Assert.AreEqual(typeof(IdentifiableType), BaseClass.BaseType);
			Assert.IsTrue(Interface.IsAssignableFrom(PbeParameters));
			Assert.IsTrue(typeof(IIdentifiableType).IsAssignableFrom(Interface));

			// SEQUENCE, SET and CHOICE types, also when defined in information objects.
			// Classes with multiple type fields define one class of identifiable types
			// for each type field.

			Assert.IsTrue(Interface.IsAssignableFrom(await GetIdentifiableType("ChoiceParameters")));
			Assert.IsTrue(Interface.IsAssignableFrom(await GetIdentifiableType("UnlistedParameters")));
			Assert.IsTrue(Interface.IsAssignableFrom(await GetIdentifiableType("unnamed1+ParamsSeq")));
			Assert.IsFalse(Interface.IsAssignableFrom(await GetIdentifiableType("RsaLikeKey")));
			Assert.IsTrue((await GetIdentifiableType("IALGORITHM_Key")).IsAssignableFrom(
				await GetIdentifiableType("RsaLikeKey")));

			// Types not identified by Object Identifiers are not identifiable types.

			Assert.AreEqual(typeof(Construct), (await GetIdentifiableType("AlgorithmIdentifier")).BaseType);

			// Aliases of classes define classes of identifiable types of their own,
			// deriving from the classes of identifiable types of the aliased classes.

			Type ContentType = await GetIdentifiableType("ICONTENT_TYPE_Type");
			Type TypeIdentifier = ContentType.Assembly.GetType(IdentifiableTypesNamespace +
				".ITYPE_IDENTIFIER_Type");

			Assert.IsNotNull(TypeIdentifier);
			Assert.IsTrue(TypeIdentifier.IsAssignableFrom(ContentType));
			Assert.IsTrue(ContentType.IsAssignableFrom(await GetIdentifiableType("SignedContent")));
			Assert.IsFalse(ContentType.IsAssignableFrom(PbeParameters));

			// Identifiable types report how well they support Object Identifiers, and
			// create instances of themselves.

			IIdentifiableType Instance = (IIdentifiableType)Activator.CreateInstance(PbeParameters);
			Assert.AreEqual(Grade.Ok, Instance.Supports(new ObjectId(IdPbeLike)));
			Assert.AreEqual(Grade.NotAtAll, Instance.Supports(new ObjectId(IdRsaLike)));

			IIdentifiableType Decoded = Instance.CreateInstance(new AsnReader(
				Convert.FromHexString("300804020102020203E8"), AsnEncodingRules.DER));

			Assert.IsInstanceOfType(Decoded, PbeParameters);
			Assert.AreEqual("1000", GetField(Decoded, "iterations").ToString());
		}

		[TestMethod]
		[DataRow("3016060A2B06010401868D1F0102300804020102020203E8", "PbeParameters", "300804020102020203E8")]
		[DataRow("300F060A2B06010401868D1F0103020105", "ChoiceParameters", "020105")]
		[DataRow("3011060A2B06010401868D1F01030C03616263", "ChoiceParameters", "0C03616263")]
		[DataRow("3011060A2B06010401868D1F01043003020103", "ParamsSeq", "3003020103")]
		[DataRow("3015060A2B06010401868D1F010531078001FF81027879", "UnlistedParameters", "31078001FF81027879")]
		[DataRow("300E060A2B06010401868D1F01010500", "ParamsValue", "0500")]
		[DataRow("300E060A2B06010401868D1F01630500", null, "0500")]
		[DataRow("300C060A2B06010401868D1F0102", null, null)]
		public async Task Test_35_Identifiable_Values(string Encoded, string TypeName, string Raw)
		{
			// Values identified by Object Identifiers are decoded using the identifiable
			// types supporting the Object Identifiers, also if the information objects
			// identifying the types are not included in the object set constraining the
			// values (UnlistedParameters). Values of other types than SEQUENCE, SET and
			// CHOICE types (NULL) are decoded into value classes (ParamsValue). Values
			// identified by Object Identifiers that no identifiable type supports, are
			// only available as encoded values.

			Construct Parsed = await ReadIdentifiableType("AlgorithmIdentifier", Encoded);
			object Parameters = GetField(Parsed, "parameters");
			byte[] Encoding = (byte[])GetField(Parsed, "_rawparameters");

			if (TypeName is null)
				Assert.IsNull(Parameters);
			else
			{
				Assert.IsNotNull(Parameters);
				Assert.AreEqual(TypeName, Parameters.GetType().Name);
			}

			if (Raw is null)
				Assert.IsNull(Encoding);
			else
				Assert.AreEqual(Raw, Convert.ToHexString(Encoding));
		}

		[TestMethod]
		public async Task Test_36_Identifiable_Classes()
		{
			// The same Object Identifier can identify different types in different
			// classes. Only types of the class of identifiable types expected are used.

			Construct Parsed = await ReadIdentifiableType("AlgorithmIdentifier",
				"3016060A2B06010401868D1F0102300804020102020203E8");

			Assert.AreEqual("PbeParameters", GetField(Parsed, "parameters").GetType().Name);

			Parsed = await ReadIdentifiableType("ContentInfo",
				"302C060A2B06010401868D1F0102A01E301C3016060A2B06010401868D1F0102300804020102020203E80402AABB");

			object Content = GetField(Parsed, "content");
			Assert.AreEqual("PbeContent", Content.GetType().Name);
			Assert.AreEqual("PbeParameters", GetField(GetField(Content, "algorithm"), "parameters").GetType().Name);

			// Values of identifiable types containing values identified by Object
			// Identifiers.

			Parsed = await ReadIdentifiableType("ContentInfo",
				"3029060A2B06010401868D1F0202A01B30193013060A2B06010401868D1F0201A005040301020303020055");

			Content = GetField(Parsed, "content");
			Assert.AreEqual("SignedContent", Content.GetType().Name);

			object Inner = GetField(Content, "content");
			object Data = GetField(Inner, "content");
			Assert.AreEqual("TypeValue", Data.GetType().Name);
			Assert.AreEqual("010203", Convert.ToHexString((byte[])GetField(Data, "Value")));
			Assert.AreEqual("0403010203", Convert.ToHexString((byte[])GetField(Inner, "_rawcontent")));

			// INSTANCE OF: Values are identified by type-id (X.681, Annex C).

			Parsed = await ReadIdentifiableType("Wrapper",
				"3029A027060A2B06010401868D1F0202A01930173011060A2B06010401868D1F0201A00304010103020055");

			Assert.AreEqual("SignedContent", GetField(GetField(Parsed, "instance"), "value").GetType().Name);
		}

		[TestMethod]
		public async Task Test_37_Identifiable_Value_Sets()
		{
			// Values in SET OF and SEQUENCE OF types, identified by Object Identifiers.

			Construct Parsed = await ReadIdentifiableType("Attribute",
				"301A060A2B06010401868D1F0301310C0C05416C6963651303426F62");

			Array Values = (Array)GetField(Parsed, "values");
			Array Encodings = (Array)GetField(Parsed, "_rawvalues");

			Assert.AreEqual(2, Values.Length);
			Assert.AreEqual(2, Encodings.Length);

			object Value = Values.GetValue(0);
			Assert.AreEqual("DirectoryName", Value.GetType().Name);
			Assert.AreEqual("Alice", GetField(Value, "utf8"));

			Value = Values.GetValue(1);
			Assert.AreEqual("DirectoryName", Value.GetType().Name);
			Assert.AreEqual("Bob", GetField(Value, "printable"));

			Assert.AreEqual("1303426F62", Convert.ToHexString((byte[])Encodings.GetValue(1)));

			// Values of other types than SEQUENCE, SET and CHOICE types are decoded into
			// value classes.

			Parsed = await ReadIdentifiableType("Attribute",
				"3011060A2B06010401868D1F0302310302012A");

			Values = (Array)GetField(Parsed, "values");
			Encodings = (Array)GetField(Parsed, "_rawvalues");

			Assert.AreEqual(1, Values.Length);
			Assert.AreEqual("TypeValue", Values.GetValue(0).GetType().Name);
			Assert.AreEqual("42", GetField(Values.GetValue(0), "Value").ToString());
			Assert.AreEqual("02012A", Convert.ToHexString((byte[])Encodings.GetValue(0)));
		}

		[TestMethod]
		public async Task Test_38_Identifiable_Contained_Values()
		{
			// Values contained in OCTET STRING and BIT STRING values (X.682, §11).

			Construct Parsed = await ReadIdentifiableType("Extension",
				"3019060A2B06010401868D1F04010101FF040830060101FF020102");

			object Value = GetField(Parsed, "extnValue");
			Assert.AreEqual("BasicLimits", Value.GetType().Name);
			Assert.AreEqual(true, GetField(Value, "ca"));
			Assert.AreEqual("2", GetField(Value, "depth").ToString());
			Assert.AreEqual("30060101FF020102", Convert.ToHexString((byte[])GetField(Parsed, "_rawextnValue")));

			// Values identified by Object Identifiers in components of other components
			// (X.682, §10.7).

			Parsed = await ReadIdentifiableType("PublicKeyInfo",
				"301E300E060A2B06010401868D1F01010500030C003009020200C50203010001");

			Value = GetField(Parsed, "publicKey");
			Assert.AreEqual("RsaLikeKey", Value.GetType().Name);
			Assert.AreEqual("197", GetField(Value, "modulus").ToString());
			Assert.AreEqual("65537", GetField(Value, "exponent").ToString());
		}

		[TestMethod]
		public async Task Test_39_Identifiable_Any_Defined_By()
		{
			// Values of ANY DEFINED BY types can be values of any identifiable type.

			Construct Parsed = await ReadIdentifiableType("Legacy",
				"3014060A2B06010401868D1F040130060101FF020102");

			Assert.AreEqual("BasicLimits", GetField(Parsed, "value").GetType().Name);

			Parsed = await ReadIdentifiableType("Legacy",
				"300F060A2B06010401868D1F0163020105");

			Assert.IsNull(GetField(Parsed, "value"));
			Assert.AreEqual("020105", Convert.ToHexString((byte[])GetField(Parsed, "_rawvalue")));
		}

		[TestMethod]
		public async Task Test_40_Identifiable_Extension_Types()
		{
			// Identifiable types can be defined in other assemblies, for instance to
			// support Object Identifiers not known when the ASN.1 definitions were made, or
			// to provide newer implementations of types (by reporting a higher grade of
			// support). Identifiable types are found using the inventory of types.

			const string Namespace = "Test_40_IdentifiableTypes";

			CSharpTests.CSharpResults Compiled = await CSharpTests.GenerateCSharp(
				"IdentifiableTypes.asn1", Namespace);
			Assembly Generated = Assembly.Load(Compiled.Dll, Compiled.Pdb);

			byte[] Extension = CSharpTests.Compile("Test_40_Extensions", """
				using System.Formats.Asn1;
				using System.Numerics;
				using Waher.Content.Asn1;
				using Waher.Runtime.Inventory;
				using Test_40_IdentifiableTypes.IdentifiableTypes;

				namespace Test_40_Extensions
				{
					public class NewParameters : ALGORITHM_Params
					{
						public BigInteger level;

						public override Grade Supports(ObjectId Oid)
						{
							return Oid?.Oid == "1.3.6.1.4.1.99999.1.99" ? Grade.Ok : Grade.NotAtAll;
						}

						public override IIdentifiableType CreateInstance(AsnReader Reader)
						{
							NewParameters Result = new NewParameters();
							Result.Read(Reader);
							return Result;
						}

						public override void Read(AsnReader Reader)
						{
							AsnReader Inner = Reader.ReadSequence();
							this.level = Inner.ReadInteger();
							Inner.ThrowIfNotEmpty();
						}

						public override void Write(AsnWriter Writer)
						{
							using (Writer.PushSequence())
							{
								Writer.WriteInteger(this.level);
							}
						}
					}

					public class NewPbeParameters : PbeParameters
					{
						public override Grade Supports(ObjectId Oid)
						{
							return base.Supports(Oid) == Grade.Ok ? Grade.Excellent : Grade.NotAtAll;
						}

						public override IIdentifiableType CreateInstance(AsnReader Reader)
						{
							NewPbeParameters Result = new NewPbeParameters();
							Result.Read(Reader);
							return Result;
						}
					}
				}
				""", Compiled.Dll);

			// The extension assembly references the generated assembly, which is not
			// loaded from a file.

			ResolveEventHandler Resolver = (Sender, e) =>
				new AssemblyName(e.Name).Name == Namespace ? Generated : null;

			AppDomain.CurrentDomain.AssemblyResolve += Resolver;
			try
			{
				Assembly Extensions = Assembly.Load(Extension);
				Types.Initialize(Generated, Extensions);

				Type AlgorithmIdentifier = Generated.GetType(Namespace + ".IdentifiableTypes.AlgorithmIdentifier");
				Assert.IsNotNull(AlgorithmIdentifier);

				// Object Identifier not defined in the ASN.1 definitions.

				Construct Parsed = (Construct)Create(AlgorithmIdentifier,
					Convert.FromHexString("3011060A2B06010401868D1F01633003020107"),
					AsnEncodingRules.DER);

				object Parameters = GetField(Parsed, "parameters");
				Assert.AreEqual("NewParameters", Parameters.GetType().Name);
				Assert.AreEqual("7", GetField(Parameters, "level").ToString());

				// Newer implementation of a type defined in the ASN.1 definitions.

				Parsed = (Construct)Create(AlgorithmIdentifier,
					Convert.FromHexString("3016060A2B06010401868D1F0102300804020102020203E8"),
					AsnEncodingRules.DER);

				Parameters = GetField(Parsed, "parameters");
				Assert.AreEqual("NewPbeParameters", Parameters.GetType().Name);
				Assert.AreEqual("1000", GetField(Parameters, "iterations").ToString());

				// Values are encoded using their types.

				AsnWriter Writer = new(AsnEncodingRules.DER);
				Parsed.Write(Writer);

				Assert.AreEqual("3016060A2B06010401868D1F0102300804020102020203E8",
					Convert.ToHexString(Writer.Encode()));
			}
			finally
			{
				AppDomain.CurrentDomain.AssemblyResolve -= Resolver;
			}
		}

		[TestMethod]
		public async Task Test_41_Identifiable_Value_Classes()
		{
			// Values of other types than SEQUENCE, SET and CHOICE types, identified by
			// Object Identifiers, are decoded into value classes, containing the values in
			// fields named Value. Value classes of named types are named after the types.
			// Value classes of types defined in information objects are nested in the
			// classes generated for the information objects, and are named after the
			// type fields.

			Type BaseClass = await GetIdentifiableType("EXTENSION_ExtnType");
			Type ValueClass = await GetIdentifiableType("KeyFlagsValue");

			Assert.AreEqual(BaseClass, ValueClass.BaseType);
			Assert.AreEqual(await GetIdentifiableType("KeyFlags"), ValueClass.GetField("Value").FieldType);

			ValueClass = await GetIdentifiableType("keyId+ExtnTypeValue");

			Assert.AreEqual(BaseClass, ValueClass.BaseType);
			Assert.AreEqual(typeof(byte[]), ValueClass.GetField("Value").FieldType);

			Assert.IsTrue((await GetIdentifiableType("IALGORITHM_Params")).IsAssignableFrom(
				await GetIdentifiableType("rsaLike+ParamsValue")));
			Assert.IsTrue((await GetIdentifiableType("IATTRIBUTE_Type")).IsAssignableFrom(
				await GetIdentifiableType("EmailAddressValue")));

			// BIT STRING types with named bits.

			Construct Parsed = await ReadIdentifiableType("Extension",
				"3012060A2B06010401868D1F04020404030205A0");

			object Value = GetField(Parsed, "extnValue");
			Assert.AreEqual("KeyFlagsValue", Value.GetType().Name);
			Assert.AreEqual("sign, certify", GetField(Value, "Value").ToString());

			// SEQUENCE OF types.

			Parsed = await ReadIdentifiableType("Extension",
				"301C060A2B06010401868D1F0403040E300C0C05416C6963651303426F62");

			Value = GetField(Parsed, "extnValue");
			Assert.AreEqual("NamesValue", Value.GetType().Name);

			Array Names = (Array)GetField(Value, "Value");
			Assert.AreEqual(2, Names.Length);
			Assert.AreEqual("Alice", GetField(Names.GetValue(0), "utf8"));
			Assert.AreEqual("Bob", GetField(Names.GetValue(1), "printable"));

			// Types defined in information objects.

			Parsed = await ReadIdentifiableType("Extension",
				"3012060A2B06010401868D1F040404040402AABB");

			Value = GetField(Parsed, "extnValue");
			Assert.AreEqual(ValueClass, Value.GetType());
			Assert.AreEqual("AABB", Convert.ToHexString((byte[])GetField(Value, "Value")));

			// Tags of types are encoded by the value classes.

			Parsed = await ReadIdentifiableType("Extension",
				"3013060A2B06010401868D1F040504056103020105");

			Value = GetField(Parsed, "extnValue");
			Assert.AreEqual("TaggedLimitsValue", Value.GetType().Name);
			Assert.AreEqual("5", GetField(GetField(Value, "Value"), "depth").ToString());

			// Values in SET OF types.

			Parsed = await ReadIdentifiableType("Attribute",
				"301D060A2B06010401868D1F0303310F160D61406578616D706C652E6F7267");

			Value = ((Array)GetField(Parsed, "values")).GetValue(0);
			Assert.AreEqual("EmailAddressValue", Value.GetType().Name);
			Assert.AreEqual("a@example.org", GetField(Value, "Value"));
		}

		[TestMethod]
		public async Task Test_42_Identifiable_Types_Requiring_Arguments()
		{
			// Identifiable types are instantiated when searched. Types requiring arguments
			// to be created, such as algorithms created with keys, can implement
			// IIdentifiableType, but are not searched, as Types.FindBest only considers
			// types with default constructors.

			const string Namespace = "Test_42_IdentifiableTypes";

			CSharpTests.CSharpResults Compiled = await CSharpTests.GenerateCSharp(
				"IdentifiableTypes.asn1", Namespace);
			Assembly Generated = Assembly.Load(Compiled.Dll, Compiled.Pdb);

			byte[] Extension = CSharpTests.Compile("Test_42_Extensions", """
				using System.Formats.Asn1;
				using Waher.Content.Asn1;
				using Waher.Runtime.Inventory;
				using Test_42_IdentifiableTypes.IdentifiableTypes;

				namespace Test_42_Extensions
				{
					public class KeyedPbeParameters : PbeParameters
					{
						public static int NrCreated = 0;

						public KeyedPbeParameters(byte[] Key)
						{
							NrCreated++;
						}

						public override Grade Supports(ObjectId Oid)
						{
							return base.Supports(Oid) == Grade.Ok ? Grade.Perfect : Grade.NotAtAll;
						}

						public override IIdentifiableType CreateInstance(AsnReader Reader)
						{
							KeyedPbeParameters Result = new KeyedPbeParameters(null);
							Result.Read(Reader);
							return Result;
						}
					}
				}
				""", Compiled.Dll);

			ResolveEventHandler Resolver = (Sender, e) =>
				new AssemblyName(e.Name).Name == Namespace ? Generated : null;

			AppDomain.CurrentDomain.AssemblyResolve += Resolver;
			try
			{
				Assembly Extensions = Assembly.Load(Extension);
				Types.Initialize(Generated, Extensions);

				Type AlgorithmIdentifier = Generated.GetType(Namespace + ".IdentifiableTypes.AlgorithmIdentifier");
				Type KeyedParameters = Extensions.GetType("Test_42_Extensions.KeyedPbeParameters");

				Assert.IsNotNull(AlgorithmIdentifier);
				Assert.IsNotNull(KeyedParameters);

				// The type requiring arguments reports a higher grade of support, but is
				// neither created nor selected.

				Construct Parsed = (Construct)Create(AlgorithmIdentifier,
					Convert.FromHexString("3016060A2B06010401868D1F0102300804020102020203E8"),
					AsnEncodingRules.DER);

				object Parameters = GetField(Parsed, "parameters");
				Assert.AreEqual("PbeParameters", Parameters.GetType().Name);
				Assert.AreEqual("1000", GetField(Parameters, "iterations").ToString());
				Assert.AreEqual(0, KeyedParameters.GetField("NrCreated").GetValue(null));

				Assert.IsNotNull(Types.GetDefaultConstructor(Parameters.GetType()));
				Assert.IsNull(Types.GetDefaultConstructor(KeyedParameters));
				CollectionAssert.Contains(Types.GetTypesImplementingInterface(typeof(IIdentifiableType)),
					KeyedParameters);
			}
			finally
			{
				AppDomain.CurrentDomain.AssemblyResolve -= Resolver;
			}
		}

		[TestMethod]
		[DataRow("302B3011060A2B06010401868D1F080430030201203012060A2B06010401868D1F0802300404020102030200AB",
			"SignatureParameters", "3003020120", "SaltParameters", "300404020102")]
		[DataRow("3022300E060A2B06010401868D1F08030500300C060A2B06010401868D1F0801030200AB",
			"ParamsValue", "0500", null, null)]
		[DataRow("302B3012060A2B06010401868D1F08023004040201023011060A2B06010401868D1F08043003020120030200AB",
			null, "300404020102", null, "3003020120")]
		public async Task Test_43_Class_Parameters(string Encoded, string AlgorithmParameters,
			string AlgorithmRaw, string DigestParameters, string DigestRaw)
		{
			// Classes provided as actual parameters of parameterized types determine the
			// identifiable types used to decode values identified by Object Identifiers.
			// Values identified by Object Identifiers of objects of other classes are only
			// available as encoded values (last row).

			const string Namespace = "Test_43_ClassParameters";

			Construct Parsed = await Read("ClassParameters.asn1", Namespace, "ClassParameters",
				"Signature", Convert.FromHexString(Encoded), AsnEncodingRules.DER);

			object Algorithm = GetField(Parsed, "algorithm");
			object Digest = GetField(Parsed, "digest");

			Assert.AreEqual(await GetCompiledType("ClassParameters.asn1", Namespace,
				"ClassParameters", "ISIGNATURE_ALGORITHM_Params"),
				Algorithm.GetType().GetField("parameters").FieldType);

			Assert.AreEqual(await GetCompiledType("ClassParameters.asn1", Namespace,
				"ClassParameters", "IDIGEST_ALGORITHM_Params"),
				Digest.GetType().GetField("parameters").FieldType);

			AssertParameters(Algorithm, AlgorithmParameters, AlgorithmRaw);
			AssertParameters(Digest, DigestParameters, DigestRaw);
		}

		private static void AssertParameters(object AlgorithmIdentifier, string TypeName, string Raw)
		{
			object Parameters = GetField(AlgorithmIdentifier, "parameters");
			byte[] Encoding = (byte[])GetField(AlgorithmIdentifier, "_rawparameters");

			if (TypeName is null)
				Assert.IsNull(Parameters);
			else
			{
				Assert.IsNotNull(Parameters);
				Assert.AreEqual(TypeName, Parameters.GetType().Name);
			}

			if (Raw is null)
				Assert.IsNull(Encoding);
			else
				Assert.AreEqual(Raw, Convert.ToHexString(Encoding));
		}

		internal static async Task<byte[][]> GetPkcs15TestVector(string Section)
		{
			// DER encodings in the test vectors of PKCS #15 v1.1 (testvectors.txt, RSA
			// Laboratories). The contents of elementary files may consist of multiple
			// records.

			string Text = await Files.ReadAllTextAsync("Examples\\PKCS\\PKCS#15\\testvectors.txt");
			string[] Rows = Text.Split('\n');
			int i = Array.FindIndex(Rows, Row => Row.Trim() == Section + " DER encoding");
			Assert.IsTrue(i >= 0, "Test vector not found: " + Section);

			List<string> Hex = [];

			while (++i < Rows.Length)
			{
				string Row = Rows[i].Replace(" ", string.Empty).Trim();

				if (!string.IsNullOrEmpty(Row))
					Hex.Add(Row);
				else if (Hex.Count > 0)
					break;
			}

			AsnReader Reader = new(Convert.FromHexString(string.Concat(Hex)), AsnEncodingRules.DER);
			List<byte[]> Records = [];

			while (Reader.HasData)
				Records.Add(Reader.ReadEncodedValue().ToArray());

			return [.. Records];
		}

		internal static async Task Read(string Definition, string Namespace,
			string ModuleName, string TypeName, string Encoded, string ExpectedError)
		{
			try
			{
				await Read(Definition, Namespace, ModuleName, TypeName,
					Convert.FromHexString(Encoded), AsnEncodingRules.DER);

				if (!string.IsNullOrEmpty(ExpectedError))
					Assert.Fail(ExpectedError);
			}
			catch (AsnContentException ex)
			{
				if (string.IsNullOrEmpty(ExpectedError))
					ExceptionDispatchInfo.Capture(ex).Throw();
			}
			catch (Exception ex)
			{
				ex = Log.UnnestException(ex);
				if (string.IsNullOrEmpty(ExpectedError))
					ExceptionDispatchInfo.Capture(ex).Throw();

				if (ex is not AsnContentException)
					ExceptionDispatchInfo.Capture(ex).Throw();
			}
		}

		internal static async Task<Construct> Read(string Definition, string Namespace,
			string ModuleName, string TypeName, string Binary, AsnEncodingRules Rules)
		{
			byte[] Bin = await Files.ReadAllBytesAsync(Binary);

			return await Read(Definition, Namespace, ModuleName, TypeName, Bin, Rules);
		}

		internal static async Task<Construct> Read(string Definition, string Namespace,
			string ModuleName, string TypeName, byte[] Bin, AsnEncodingRules Rules)
		{
			Type T = await GetCompiledType(Definition, Namespace, ModuleName, TypeName);

			return (Construct)Create(T, Bin, Rules);
		}

		internal static async Task<Type> GetCompiledType(string Definition, string Namespace,
			string ModuleName, string TypeName)
		{
			if (!assemblies.TryGetValue(Namespace, out Assembly A))
			{
				CSharpTests.CSharpResults Compiled = await CSharpTests.GenerateCSharp(
					Definition, Namespace);

				A = Assembly.Load(Compiled.Dll, Compiled.Pdb);
				assemblies[Namespace] = A;

				// Types identified by Object Identifiers are found using the inventory
				// of types, when decoding values identified by Object Identifiers.

				Types.Initialize(A);
			}

			Type T = A.GetType(Namespace + "." + ModuleName + "." + TypeName);
			Assert.IsNotNull(T);

			return T;
		}

		internal static object Create(Type T, byte[] Bin, AsnEncodingRules Rules)
		{
			MethodInfo Create = T.GetMethod("Create", BindingFlags.Public | BindingFlags.Static);
			Assert.IsNotNull(Create);

			AsnReader Reader = new(Bin, Rules);
			Construct Parsed = (Construct)Create.Invoke(null, [Reader]);
			Assert.IsNotNull(Parsed);

			Reader.ThrowIfNotEmpty();

			return Parsed;
		}

		internal static object GetField(object Object, string Name)
		{
			FieldInfo Field = Object.GetType().GetField(Name);
			Assert.IsNotNull(Field, "Field not found: " + Name);

			return Field.GetValue(Object);
		}

	}
}
