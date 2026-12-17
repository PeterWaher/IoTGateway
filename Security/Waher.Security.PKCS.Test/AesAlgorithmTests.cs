using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Formats.Asn1;
using System.Security.Cryptography;
using Waher.Content.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009;

namespace Waher.Security.PKCS.Test
{
	/// <summary>
	/// Tests the AES algorithms of the CMSAesRsaesOaep-2009 module (RFC 5911), generated in
	/// the library, so that libraries extending the object model can reference them, instead
	/// of generating them again.
	/// </summary>
	[TestClass]
	public class AesAlgorithmTests
	{
		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.1.2")]     // id-aes128-CBC
		[DataRow("2.16.840.1.101.3.4.1.22")]    // id-aes192-CBC
		[DataRow("2.16.840.1.101.3.4.1.42")]    // id-aes256-CBC
		public void Test_01_Content_Encryption_Parameters(string AlgorithmOID)
		{
			// The parameters of AES content encryption algorithms (AES-IV) are decoded using
			// the type generated for the PARAMS field of the CONTENT-ENCRYPTION objects, found
			// by the Object Identifier of the algorithm.

			byte[] IV = RandomNumberGenerator.GetBytes(16);
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Writer.WriteOctetString(IV);
			byte[] Encoded = Writer.Encode();

			ICONTENT_ENCRYPTION_Params Parameters = Construct.DecodeIdentifiable<ICONTENT_ENCRYPTION_Params>(
				new ObjectId(AlgorithmOID), Encoded, AsnEncodingRules.DER);

			Assert.IsInstanceOfType<AES_IVValue>(Parameters);
			Assert.AreEqual(Convert.ToHexString(IV), Convert.ToHexString(((AES_IVValue)Parameters).Value));
			Assert.AreEqual(Convert.ToHexString(Encoded),
				Convert.ToHexString(Construct.EncodeIdentifiable(Parameters, null, AsnEncodingRules.DER)));
		}

		[TestMethod]
		public void Test_02_Algorithms()
		{
			// Content encryption algorithms require parameters (the IV). Key wrap algorithms
			// have none.

			CollectionAssert.AreEqual(
				new string[] { "2.16.840.1.101.3.4.1.2", "2.16.840.1.101.3.4.1.22", "2.16.840.1.101.3.4.1.42" },
				Array.ConvertAll(_DefinedValues.AES_ContentEncryption, Algorithm => Algorithm.id.Oid));

			foreach (CONTENT_ENCRYPTION Algorithm in _DefinedValues.AES_ContentEncryption)
				Assert.AreEqual(ParamOptions.required, Algorithm.paramPresence);

			CollectionAssert.AreEqual(
				new string[] { "2.16.840.1.101.3.4.1.5", "2.16.840.1.101.3.4.1.25", "2.16.840.1.101.3.4.1.45" },
				Array.ConvertAll(_DefinedValues.AES_KeyWrap, Algorithm => Algorithm.id.Oid));

			foreach (KEY_WRAP Algorithm in _DefinedValues.AES_KeyWrap)
				Assert.AreEqual(ParamOptions.absent, Algorithm.paramPresence);
		}
	}
}
