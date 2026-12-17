using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Text;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Pfx;
using Waher.Security.PKCS.SignatureAlgorithms;
using Waher.Security.PQC.Definitions.X509_ML_DSA_2025;
using Waher.Security.PQC.Definitions.X509_ML_KEM_2025;
using Waher.Security.PQC.SignatureAlgorithms;
using CertificationRequest = Waher.Security.PKCS.Certificates.PKCS_10.CertificationRequest;
using CertificationRequestInfo = Waher.Security.PKCS.Certificates.PKCS_10.CertificationRequestInfo;
using DsaOIDs = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues;
using KeyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage;
using PrivateKeyInfo = Waher.Security.PKCS.Certificates.PKCS_8.PrivateKeyInfo;
using SubjectPublicKeyInfo = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo;

namespace Waher.Security.PQC.Test
{
	/// <summary>
	/// Tests the types generated from the ASN.1 modules of ML-DSA (RFC 9881) and ML-KEM
	/// (RFC 9935), deriving from the base classes generated in Waher.Security.PKCS, using
	/// the examples of the RFCs (Appendix C). Also tests the ML-DSA signature algorithms,
	/// used to sign certificate requests, and to export private keys (RFC 9881).
	/// </summary>
	[TestClass]
	public sealed class PkiTests
	{
		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.3.17", typeof(ML_DSA_44_PrivateKey))]
		[DataRow("2.16.840.1.101.3.4.3.18", typeof(ML_DSA_65_PrivateKey))]
		[DataRow("2.16.840.1.101.3.4.3.19", typeof(ML_DSA_87_PrivateKey))]
		[DataRow("2.16.840.1.101.3.4.4.1", typeof(ML_KEM_512_PrivateKey))]
		[DataRow("2.16.840.1.101.3.4.4.2", typeof(ML_KEM_768_PrivateKey))]
		[DataRow("2.16.840.1.101.3.4.4.3", typeof(ML_KEM_1024_PrivateKey))]
		public void Test_01_Private_Key_Types(string AlgorithmOID, Type ExpectedType)
		{
			// Private keys are decoded by the types generated for the PRIVATE-KEY fields of
			// the PUBLIC-KEY objects of the modules. They are found by the Object Identifier
			// of the algorithm, through the interface generated in Waher.Security.PKCS.

			IPUBLIC_KEY_PrivateKey? Key = IdentifiableType.FindBest<IPUBLIC_KEY_PrivateKey>(new ObjectId(AlgorithmOID));

			Assert.IsNotNull(Key);
			Assert.AreEqual(ExpectedType, Key.GetType());
		}

		[TestMethod]
		public void Test_02_Algorithm_Objects()
		{
			// Public keys have no parameters. ML-DSA keys are used for signatures, and
			// ML-KEM keys for key encipherment.

			KeyUsage Signatures = KeyUsage.digitalSignature | KeyUsage.nonRepudiation |
				KeyUsage.keyCertSign | KeyUsage.cRLSign;

			AssertPublicKey(new pk_ml_dsa_44(), "2.16.840.1.101.3.4.3.17", Signatures, typeof(ML_DSA_44_PrivateKey));
			AssertPublicKey(new pk_ml_dsa_65(), "2.16.840.1.101.3.4.3.18", Signatures, typeof(ML_DSA_65_PrivateKey));
			AssertPublicKey(new pk_ml_dsa_87(), "2.16.840.1.101.3.4.3.19", Signatures, typeof(ML_DSA_87_PrivateKey));
			AssertPublicKey(new pk_ml_kem_512(), "2.16.840.1.101.3.4.4.1", KeyUsage.keyEncipherment, typeof(ML_KEM_512_PrivateKey));
			AssertPublicKey(new pk_ml_kem_768(), "2.16.840.1.101.3.4.4.2", KeyUsage.keyEncipherment, typeof(ML_KEM_768_PrivateKey));
			AssertPublicKey(new pk_ml_kem_1024(), "2.16.840.1.101.3.4.4.3", KeyUsage.keyEncipherment, typeof(ML_KEM_1024_PrivateKey));

			// Signature algorithms have no parameters, and use public keys of the same
			// algorithm.

			CollectionAssert.AreEqual(
				new string[] { "2.16.840.1.101.3.4.3.17", "2.16.840.1.101.3.4.3.18", "2.16.840.1.101.3.4.3.19" },
				Array.ConvertAll(DsaOIDs.SignatureAlgorithms, Algorithm => Algorithm.id.Oid));

			foreach (SIGNATURE_ALGORITHM Algorithm in DsaOIDs.SignatureAlgorithms)
			{
				Assert.AreEqual(ParamOptions.absent, Algorithm.paramPresence);
				Assert.AreEqual(1, Algorithm.PublicKeySet.Length);
				Assert.AreEqual(Algorithm.id.Oid, Algorithm.PublicKeySet[0].id.Oid);
			}
		}

		private static void AssertPublicKey(PUBLIC_KEY Key, string AlgorithmOID, KeyUsage Usage, Type PrivateKeyType)
		{
			Assert.AreEqual(AlgorithmOID, Key.id.Oid);
			Assert.AreEqual(ParamOptions.absent, Key.paramPresence);
			Assert.AreEqual(Usage, Key.keyUsage);
			Assert.IsNotNull(Key.PrivateKey);
			Assert.AreEqual(PrivateKeyType, Key.PrivateKey.GetType());
		}

		[TestMethod]
		[DataRow("ML-DSA-44", "2.16.840.1.101.3.4.3.17",
			"C823CB6A31172DAA8AF670A22C0F049AF972BF1CB39A4A95971AA8C0C659DFF4",     // C.1.1.1
			"35CB529103B3A9ED502FECB438A671FF11BB05FB4AFA99301D06240883A74106",     // C.1.1.2
			"E355E29F28E537FCF3AFF28354016415146D7F801A57136C241BB6E9ADDFAA30",     // C.1.1.3
			"837832708C5236D951581F1FDDF2B79991B3424A0486D16DA1DDAD0FD69701BE")]    // C.2
		[DataRow("ML-DSA-65", "2.16.840.1.101.3.4.3.18",
			"AF965903772933B6ACC59764F335FCAD9B5C61CDAB2B368EABF224E7C29E31AC",     // C.1.2.1
			"FAE10810E47ED4B41851065B40BB60547E816EBF31B0738B4ED4AF57337706EC",     // C.1.2.2
			"5259463F8EC68E21B8C179A7E49DBA184FD24280080BD5BB78AF94D7A2A0AC81",     // C.1.2.3
			"B8B62131BFBE84433EFB2273D7F5B87F7A22854A2CFD366FC2AEAD86D837C52D")]    // C.2
		[DataRow("ML-DSA-87", "2.16.840.1.101.3.4.3.19",
			"72CC4260A8D3D7622801EA98636123866D00E236D5F77221039C862325E02754",     // C.1.3.1
			"8E2E40F141D1D6788D074DE4124A744EE3106697AE6C01FACCF855510079ECB3",     // C.1.3.2
			"C71913419EA426E99DA06330E3B06B2AB47448F1AFF520479358E3CB71F5C1D6",     // C.1.3.3
			"07E57C4F14DBAD1267F621EC3777B4E2E6C4FBC4C22FBB87510FF8E0B3C6A642")]    // C.2
		public void Test_03_ML_DSA_Keys_RFC9881(string Model, string AlgorithmOID, string SeedHash,
			string ExpandedHash, string BothHash, string PublicKeyHash)
		{
			// RFC 9881, Appendix C: Private keys in the seed, expanded and both formats, and
			// public keys, generated from the seed 000102...1F. Encodings of keys generated by
			// the library are compared with the SHA-256 hashes of the encodings of the
			// examples, and decoded using the generated types.

			byte[] Seed = CreateSeed(32);
			ML_DSA_Keys Keys = ML_DSA.GetModel(Model).KeyGen_Internal(Seed);

			TestKeys(AlgorithmOID, Seed, Keys.PrivateKey, Keys.PublicKey, SeedHash, ExpandedHash, BothHash, PublicKeyHash);
		}

		[TestMethod]
		[DataRow("ML-KEM-512", "2.16.840.1.101.3.4.4.1",
			"0FC934E3FB800359C219F4EDE9FE4A1AE14018A20DB779DCBAF2C8ABA4FD6156",     // C.1.1.1
			"38BE7FEECBBE6E6E466A0D7B5BB53E09040C3678E22FB2C0772C701C2372C858",     // C.1.1.2
			"8426D7497A2FF1A4854B7D1ECE4E8F976C721F314C3F653189F8E4B2A2BC5B0D",     // C.1.1.3
			"0E3C8B89B54202D2545F7ABA2E2AAA3CFFA7B6191919AD738FAB35B4F313CF71")]    // C.2
		[DataRow("ML-KEM-768", "2.16.840.1.101.3.4.4.2",
			"67D4DC57D8F9E28816F4A3495ABC48DD416B0DA9BD1E1DE4716AD0883B9AD6B8",     // C.1.2.1
			"994F7473B34FAD03C2B36A500AF9002DAD15AFA50473CEF5EA217325C7156F9E",     // C.1.2.2
			"95738D2A0B7252A16B1474B9FB4E0C8DDAA6FE70DB7903ADE4A385909EE0D165",     // C.1.2.3
			"C23E23DD3D485A9256CDA09358A4A286E00B373DB10761EADF99F710649CA31C")]    // C.2
		[DataRow("ML-KEM-1024", "2.16.840.1.101.3.4.4.3",
			"2C19D9D89D8C36FFB9EAB0F3BB18DD90A47AACA3653BEDE67953173514D61234",     // C.1.3.1
			"9CDED660A340A6E7FDB93A4984E1E67764ADE8E59BE4DB48B6921AEEE5E6C795",     // C.1.3.2
			"91004B1817D798DD3972439B8332A3A1B862F89C4E98B4CA2ACCD4F21AFB9ABB",     // C.1.3.3
			"D2B7480AE006A14B37C1E8A8E45EA39022E32A9B1A7B90D594C84D869C6AC420")]    // C.2
		public void Test_04_ML_KEM_Keys_RFC9935(string Model, string AlgorithmOID, string SeedHash,
			string ExpandedHash, string BothHash, string PublicKeyHash)
		{
			// RFC 9935, Appendix C: Private keys in the seed, expanded and both formats, and
			// public keys, generated from the seed 000102...3F. Encodings of keys generated by
			// the library are compared with the SHA-256 hashes of the encodings of the
			// examples, and decoded using the generated types.

			byte[] Seed = CreateSeed(64);
			ML_KEM_Keys Keys = ML_KEM.GetModel(Model).KeyGen_FromSeed(Seed, false);

			TestKeys(AlgorithmOID, Seed, Keys.DecapsulationKey, Keys.EncapsulationKey, SeedHash, ExpandedHash, BothHash, PublicKeyHash);
		}

		[TestMethod]
		public void Test_05_Size_Constraints()
		{
			// Seeds and expanded keys of the wrong size are not decoded. As for other values
			// that cannot be decoded, their encodings are kept by the caller.

			ObjectId Oid = DsaOIDs.id_ml_dsa_44;

			Assert.IsNotNull(DecodePrivateKey(Oid, EncodeSeed(CreateSeed(32))));
			Assert.IsNull(DecodePrivateKey(Oid, EncodeSeed(CreateSeed(31))));
			Assert.IsNull(DecodePrivateKey(Oid, EncodeSeed(CreateSeed(33))));
			Assert.IsNotNull(DecodePrivateKey(Oid, EncodeOctetString(new byte[2560])));
			Assert.IsNull(DecodePrivateKey(Oid, EncodeOctetString(new byte[2559])));

			// The size of the expanded key depends on the parameter set.

			Assert.IsNull(DecodePrivateKey(DsaOIDs.id_ml_dsa_65, EncodeOctetString(new byte[2560])));

			// Values of the wrong size are not encoded either.

			ML_DSA_44_PrivateKey Key = new()
			{
				_choice = ML_DSA_44_PrivateKey._Options.seed,
				seed = CreateSeed(31)
			};

			Assert.Throws<AsnContentException>(() => Construct.EncodeIdentifiable(Key, null, AsnEncodingRules.DER));
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.3.17", typeof(MlDsa44))]
		[DataRow("2.16.840.1.101.3.4.3.18", typeof(MlDsa65))]
		[DataRow("2.16.840.1.101.3.4.3.19", typeof(MlDsa87))]
		public void Test_06_Signature_Algorithms(string AlgorithmOID, Type ExpectedType)
		{
			// Signature algorithms are found by Object Identifier, through the interface
			// defined in Waher.Security.PKCS. The same Object Identifier identifies the key
			// and the signature algorithm (RFC 9881, §2).

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out ISignatureAlgorithm Algorithm));
			Assert.AreEqual(ExpectedType, Algorithm.GetType());
			Assert.AreEqual(AlgorithmOID, Algorithm.HashAlgorithmOID);
			Assert.AreEqual(AlgorithmOID, Algorithm.PkiAlgorithmOID);
			Assert.IsTrue(Algorithm.SupportedByOS);

			// ML-DSA keys are not represented by AsymmetricAlgorithm objects, so the
			// algorithms are not selected for such keys.

			using RSA Key = RSA.Create();

			Assert.AreEqual(Grade.NotAtAll, Algorithm.Supports(Key));
			Assert.Throws<ArgumentException>(() => Algorithm.Create(Key));
		}

		[TestMethod]
		[DataRow("ML-DSA-44", "2.16.840.1.101.3.4.3.17", 2420,
			"837832708C5236D951581F1FDDF2B79991B3424A0486D16DA1DDAD0FD69701BE")]    // C.2
		[DataRow("ML-DSA-65", "2.16.840.1.101.3.4.3.18", 3309,
			"B8B62131BFBE84433EFB2273D7F5B87F7A22854A2CFD366FC2AEAD86D837C52D")]    // C.2
		[DataRow("ML-DSA-87", "2.16.840.1.101.3.4.3.19", 4627,
			"07E57C4F14DBAD1267F621EC3777B4E2E6C4FBC4C22FBB87510FF8E0B3C6A642")]    // C.2
		public void Test_07_CSR(string Model, string AlgorithmOID, int SignatureSize, string PublicKeyHash)
		{
			// A certificate request signed using the keys of the examples of RFC 9881
			// (Appendix C), generated from the seed 000102...1F. The algorithm is found by
			// Object Identifier, and then created with the keys.

			ML_DSA Parameters = ML_DSA.GetModel(Model);
			MlDsa Algorithm = CreateAlgorithm(AlgorithmOID, Parameters.KeyGen_Internal(CreateSeed(32), true));
			PKCS.CertificateRequest Csr = new(Algorithm)
			{
				CommonName = "example.com",
				SubjectAlternativeNames = ["example.com", "www.example.com"]
			};

			CertificationRequest Request = DecodeCertificationRequest(Csr.BuildCSR());
			CertificationRequestInfo Info = Request.certificationRequestInfo;

			// The public key information is that of the example (Appendix C.2): The algorithm
			// has no parameters, and the public key is the encoded key (RFC 9881, §4).

			Assert.AreEqual(AlgorithmOID, Info.subjectPKInfo.algorithm.algorithm.Oid);
			Assert.IsNull(Info.subjectPKInfo.algorithm._rawparameters);
			Assert.AreEqual(Convert.ToHexString(Algorithm.PublicKey), Convert.ToHexString(Info.subjectPKInfo.subjectPublicKey));
			Assert.AreEqual(PublicKeyHash, Sha256(Encode(Info.subjectPKInfo)));

			// The signature algorithm is identified by the same Object Identifier, without
			// parameters (RFC 9881, §3).

			Assert.AreEqual(AlgorithmOID, Request.signatureAlgorithm.algorithm.Oid);
			Assert.IsNull(Request.signatureAlgorithm._rawparameters);
			Assert.AreEqual(SignatureSize, Request.signature.Length);

			// The signature is a pure ML-DSA signature of the encoded request information,
			// created with an empty context string (RFC 9881, §3).

			byte[] Signed = Encode(Info);

			Assert.IsTrue(Parameters.Verify(Algorithm.PublicKey, Signed, Request.signature));
			Assert.IsFalse(Parameters.Verify(Algorithm.PublicKey, Signed, Request.signature, new byte[] { 0 }));
			Assert.IsTrue(Algorithm.Verify(Signed, Algorithm.PublicKey, true, Request.signature));

			Signed[^1] ^= 1;

			Assert.IsFalse(Algorithm.Verify(Signed, Algorithm.PublicKey, true, Request.signature));
		}

		[TestMethod]
		[DataRow("ML-DSA-44", "2.16.840.1.101.3.4.3.17",
			"C823CB6A31172DAA8AF670A22C0F049AF972BF1CB39A4A95971AA8C0C659DFF4",     // C.1.1.1
			"35CB529103B3A9ED502FECB438A671FF11BB05FB4AFA99301D06240883A74106")]    // C.1.1.2
		[DataRow("ML-DSA-65", "2.16.840.1.101.3.4.3.18",
			"AF965903772933B6ACC59764F335FCAD9B5C61CDAB2B368EABF224E7C29E31AC",     // C.1.2.1
			"FAE10810E47ED4B41851065B40BB60547E816EBF31B0738B4ED4AF57337706EC")]    // C.1.2.2
		[DataRow("ML-DSA-87", "2.16.840.1.101.3.4.3.19",
			"72CC4260A8D3D7622801EA98636123866D00E236D5F77221039C862325E02754",     // C.1.3.1
			"8E2E40F141D1D6788D074DE4124A744EE3106697AE6C01FACCF855510079ECB3")]    // C.1.3.2
		public void Test_08_Private_Keys(string Model, string AlgorithmOID, string SeedHash, string ExpandedHash)
		{
			// Private keys are exported in the seed format if the seed is available, as
			// recommended by RFC 9881 (§8.1), and in the expandedKey format otherwise. The
			// private key information is that of the examples of RFC 9881 (Appendix C).

			ML_DSA Parameters = ML_DSA.GetModel(Model);
			byte[] Seed = CreateSeed(32);
			byte[] Encoded = PfxEncoder.EncodePrivateKeyInfo(CreateAlgorithm(AlgorithmOID, Parameters.KeyGen_Internal(Seed, true)));

			Assert.AreEqual(SeedHash, Sha256(Encoded));

			(string Choice, byte[]? DecodedSeed, byte[]? DecodedExpandedKey) = GetContents(DecodePrivateKeyInfo(Encoded, AlgorithmOID));

			Assert.AreEqual("seed", Choice);
			Assert.AreEqual(Convert.ToHexString(Seed), Convert.ToHexString(DecodedSeed!));
			Assert.IsNull(DecodedExpandedKey);

			ML_DSA_Keys Keys = Parameters.KeyGen_Internal(Seed, false);
			Encoded = PfxEncoder.EncodePrivateKeyInfo(CreateAlgorithm(AlgorithmOID, Keys));

			Assert.AreEqual(ExpandedHash, Sha256(Encoded));

			(Choice, DecodedSeed, DecodedExpandedKey) = GetContents(DecodePrivateKeyInfo(Encoded, AlgorithmOID));

			Assert.AreEqual("expandedKey", Choice);
			Assert.IsNull(DecodedSeed);
			Assert.AreEqual(Convert.ToHexString(Keys.PrivateKey), Convert.ToHexString(DecodedExpandedKey!));
		}

		[TestMethod]
		[DataRow(typeof(MlDsa44))]
		[DataRow(typeof(MlDsa65))]
		[DataRow(typeof(MlDsa87))]
		public void Test_09_Generated_Keys(Type AlgorithmType)
		{
			// Algorithms created without keys generate a key pair when first needed. The seed
			// is kept, so that the private key can be exported in the seed format.

			MlDsa Algorithm = (MlDsa)Activator.CreateInstance(AlgorithmType)!;
			ML_DSA_Keys Keys = Algorithm.Keys;

			Assert.AreSame(Keys, Algorithm.Keys);
			Assert.IsTrue(Keys.HasPrivateKey);
			Assert.IsNotNull(Keys.Seed);
			Assert.AreEqual(Convert.ToHexString(Keys.PublicKey),
				Convert.ToHexString(Algorithm.Model.KeyGen_Internal(Keys.Seed).PublicKey));

			(string Choice, byte[]? Seed, _) = GetContents(DecodePrivateKeyInfo(
				PfxEncoder.EncodePrivateKeyInfo(Algorithm), Algorithm.HashAlgorithmOID));

			Assert.AreEqual("seed", Choice);
			Assert.AreEqual(Convert.ToHexString(Keys.Seed), Convert.ToHexString(Seed!));

			// Certificate requests are signed using the generated keys.

			PKCS.CertificateRequest Csr = new(Algorithm)
			{
				CommonName = "example.com"
			};

			CertificationRequest Request = DecodeCertificationRequest(Csr.BuildCSR());

			Assert.AreEqual(Convert.ToHexString(Keys.PublicKey),
				Convert.ToHexString(Request.certificationRequestInfo.subjectPKInfo.subjectPublicKey));
			Assert.IsTrue(Algorithm.Verify(Encode(Request.certificationRequestInfo), Keys.PublicKey, true,
				Request.signature));
		}

		[TestMethod]
		public void Test_10_Signatures()
		{
			// Signatures are pure ML-DSA signatures, created with an empty context string.
			// ML-DSA signatures are byte strings, and have no byte order.

			MlDsa65 Algorithm = new();
			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");
			byte[] PublicKey = Algorithm.PublicKey;
			byte[] Signature = Algorithm.Sign(Data, true);

			Assert.IsTrue(ML_DSA.ML_DSA_65.Verify(PublicKey, Data, Signature));
			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, true, Signature));
			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, false, Signature));
			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, true, Algorithm.Sign(Data, false)));
			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, true, Algorithm.SignPki(Data)));

			// Streams are read from their current position.

			using MemoryStream Input = new();
			Input.Write(new byte[] { 1, 2, 3 }, 0, 3);
			Input.Write(Data, 0, Data.Length);

			Input.Position = 3;
			Signature = Algorithm.Sign(Input, true);

			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, true, Signature));

			Input.Position = 3;

			Assert.IsTrue(Algorithm.Verify(Input, PublicKey, true, Signature));

			// Other data, signatures and public keys are not valid, and neither are
			// signatures and public keys of the wrong size.

			byte[] OtherData = (byte[])Data.Clone();
			OtherData[0] ^= 1;

			byte[] OtherSignature = (byte[])Signature.Clone();
			OtherSignature[0] ^= 1;

			Assert.IsFalse(Algorithm.Verify(OtherData, PublicKey, true, Signature));
			Assert.IsFalse(Algorithm.Verify(Data, PublicKey, true, OtherSignature));
			Assert.IsFalse(Algorithm.Verify(Data, new MlDsa65().PublicKey, true, Signature));
			Assert.IsFalse(Algorithm.Verify(Data, PublicKey, true, Signature[..^1]));
			Assert.IsFalse(Algorithm.Verify(Data, PublicKey[..^1], true, Signature));
		}

		[TestMethod]
		public void Test_11_Keys()
		{
			// Without the private key, the algorithm can export the public key, and verify
			// signatures, but cannot sign data, or export the private key.

			ML_DSA_Keys Keys = ML_DSA.ML_DSA_44.KeyGen();
			MlDsa44 Algorithm = new(ML_DSA_Keys.FromPublicKey(Keys.PublicKey));
			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");
			PKCS.CertificateRequest Csr = new(Algorithm)
			{
				CommonName = "example.com"
			};

			Assert.IsTrue(Algorithm.Verify(Data, Keys.PublicKey, true, new MlDsa44(Keys).SignPki(Data)));
			Assert.Throws<InvalidOperationException>(() => Algorithm.SignPki(Data));
			Assert.Throws<InvalidOperationException>(() => PfxEncoder.EncodePrivateKeyInfo(Algorithm));
			Assert.Throws<InvalidOperationException>(() => Csr.BuildCSR());

			// The public key is required, and the sizes of the keys must match the parameter
			// set.

			Assert.Throws<ArgumentNullException>(() => new MlDsa44(null!));
			Assert.Throws<ArgumentException>(() => new MlDsa44(ML_DSA_Keys.FromPrivateKey(Keys.PrivateKey)));
			Assert.Throws<ArgumentException>(() => new MlDsa65(Keys));
		}

		private static MlDsa CreateAlgorithm(string AlgorithmOID, ML_DSA_Keys Keys)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out ISignatureAlgorithm Prototype));
			return ((MlDsa)Prototype).Create(Keys);
		}

		private static CertificationRequest DecodeCertificationRequest(byte[] Encoded)
		{
			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			CertificationRequest Result = CertificationRequest.Create(Reader);
			Reader.ThrowIfNotEmpty();

			return Result;
		}

		private static byte[] Encode(Construct Object)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Object.Write(Writer);

			return Writer.Encode();
		}

		private static void TestKeys(string AlgorithmOID, byte[] Seed, byte[] ExpandedKey, byte[] PublicKey,
			string SeedHash, string ExpandedHash, string BothHash, string PublicKeyHash)
		{
			string SeedHex = Convert.ToHexString(Seed);
			string ExpandedHex = Convert.ToHexString(ExpandedKey);

			// Seed format: [0] IMPLICIT OCTET STRING

			byte[] Encoded = EncodePrivateKeyInfo(AlgorithmOID, Writer =>
				Writer.WriteOctetString(Seed, new Asn1Tag(TagClass.ContextSpecific, 0)));

			Assert.AreEqual(SeedHash, Sha256(Encoded));

			(string Choice, byte[]? DecodedSeed, byte[]? DecodedExpandedKey) = GetContents(DecodePrivateKeyInfo(Encoded, AlgorithmOID));

			Assert.AreEqual("seed", Choice);
			Assert.AreEqual(SeedHex, Convert.ToHexString(DecodedSeed!));
			Assert.IsNull(DecodedExpandedKey);

			// Expanded format: OCTET STRING

			Encoded = EncodePrivateKeyInfo(AlgorithmOID, Writer => Writer.WriteOctetString(ExpandedKey));

			Assert.AreEqual(ExpandedHash, Sha256(Encoded));

			(Choice, DecodedSeed, DecodedExpandedKey) = GetContents(DecodePrivateKeyInfo(Encoded, AlgorithmOID));

			Assert.AreEqual("expandedKey", Choice);
			Assert.IsNull(DecodedSeed);
			Assert.AreEqual(ExpandedHex, Convert.ToHexString(DecodedExpandedKey!));

			// Both formats: SEQUENCE { seed OCTET STRING, expandedKey OCTET STRING }

			Encoded = EncodePrivateKeyInfo(AlgorithmOID, Writer =>
			{
				using (Writer.PushSequence())
				{
					Writer.WriteOctetString(Seed);
					Writer.WriteOctetString(ExpandedKey);
				}
			});

			Assert.AreEqual(BothHash, Sha256(Encoded));

			(Choice, DecodedSeed, DecodedExpandedKey) = GetContents(DecodePrivateKeyInfo(Encoded, AlgorithmOID));

			Assert.AreEqual("both", Choice);
			Assert.AreEqual(SeedHex, Convert.ToHexString(DecodedSeed!));
			Assert.AreEqual(ExpandedHex, Convert.ToHexString(DecodedExpandedKey!));

			// Public keys: The key is the BIT STRING of the SubjectPublicKeyInfo, without
			// ASN.1 wrapping. The algorithm has no parameters.

			AsnWriter Output = new(AsnEncodingRules.DER);

			using (Output.PushSequence())
			{
				using (Output.PushSequence())
					Output.WriteObjectIdentifier(AlgorithmOID);

				Output.WriteBitString(PublicKey);
			}

			Encoded = Output.Encode();

			Assert.AreEqual(PublicKeyHash, Sha256(Encoded));

			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			SubjectPublicKeyInfo Info = SubjectPublicKeyInfo.Create(Reader);
			Reader.ThrowIfNotEmpty();

			Assert.AreEqual(AlgorithmOID, Info.algorithm.algorithm.Oid);
			Assert.IsNull(Info.algorithm._rawparameters);
			Assert.AreEqual(Convert.ToHexString(PublicKey), Convert.ToHexString(Info.subjectPublicKey));
		}

		private static (string, byte[]?, byte[]?) GetContents(IPUBLIC_KEY_PrivateKey Key)
		{
			return Key switch
			{
				ML_DSA_44_PrivateKey K => (K._choice.ToString(), K.seed ?? K.both?.seed, K.expandedKey ?? K.both?.expandedKey),
				ML_DSA_65_PrivateKey K => (K._choice.ToString(), K.seed ?? K.both?.seed, K.expandedKey ?? K.both?.expandedKey),
				ML_DSA_87_PrivateKey K => (K._choice.ToString(), K.seed ?? K.both?.seed, K.expandedKey ?? K.both?.expandedKey),
				ML_KEM_512_PrivateKey K => (K._choice.ToString(), K.seed ?? K.both?.seed, K.expandedKey ?? K.both?.expandedKey),
				ML_KEM_768_PrivateKey K => (K._choice.ToString(), K.seed ?? K.both?.seed, K.expandedKey ?? K.both?.expandedKey),
				ML_KEM_1024_PrivateKey K => (K._choice.ToString(), K.seed ?? K.both?.seed, K.expandedKey ?? K.both?.expandedKey),
				_ => throw new ArgumentException("Unexpected type: " + Key.GetType().FullName, nameof(Key))
			};
		}

		private static IPUBLIC_KEY_PrivateKey DecodePrivateKeyInfo(byte[] Encoded, string AlgorithmOID)
		{
			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			PrivateKeyInfo Info = PrivateKeyInfo.Create(Reader);
			Reader.ThrowIfNotEmpty();

			Assert.AreEqual(AlgorithmOID, Info.privateKeyAlgorithm.algorithm.Oid);
			Assert.IsNull(Info.privateKeyAlgorithm._rawparameters);

			IPUBLIC_KEY_PrivateKey? Key = DecodePrivateKey(Info.privateKeyAlgorithm.algorithm, Info.privateKey);

			Assert.IsNotNull(Key);

			// Encoding the decoded private key results in the original encoding.

			Assert.AreEqual(Convert.ToHexString(Info.privateKey),
				Convert.ToHexString(Construct.EncodeIdentifiable(Key, null, AsnEncodingRules.DER)));

			return Key;
		}

		private static IPUBLIC_KEY_PrivateKey? DecodePrivateKey(ObjectId AlgorithmOID, byte[] Encoded)
		{
			return Construct.DecodeIdentifiable<IPUBLIC_KEY_PrivateKey>(AlgorithmOID, Encoded, AsnEncodingRules.DER);
		}

		private static byte[] EncodePrivateKeyInfo(string AlgorithmOID, Action<AsnWriter> WritePrivateKey)
		{
			AsnWriter PrivateKey = new(AsnEncodingRules.DER);
			WritePrivateKey(PrivateKey);

			AsnWriter Writer = new(AsnEncodingRules.DER);

			using (Writer.PushSequence())
			{
				Writer.WriteInteger(0);     // v1

				using (Writer.PushSequence())
					Writer.WriteObjectIdentifier(AlgorithmOID);

				Writer.WriteOctetString(PrivateKey.Encode());
			}

			return Writer.Encode();
		}

		private static byte[] EncodeSeed(byte[] Seed)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Writer.WriteOctetString(Seed, new Asn1Tag(TagClass.ContextSpecific, 0));
			return Writer.Encode();
		}

		private static byte[] EncodeOctetString(byte[] Value)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Writer.WriteOctetString(Value);
			return Writer.Encode();
		}

		private static byte[] CreateSeed(int Length)
		{
			byte[] Seed = new byte[Length];
			int i;

			for (i = 0; i < Length; i++)
				Seed[i] = (byte)i;

			return Seed;
		}

		private static string Sha256(byte[] Data)
		{
			return Convert.ToHexString(SHA256.HashData(Data));
		}
	}
}
