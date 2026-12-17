using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18;
using Waher.Security.PKCS;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKCS_10;
using Waher.Security.PKCS.Certificates.PKCS_8;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Pfx;
using Waher.Security.PKCS.SignatureAlgorithms;
using Waher.Security.SHA3;
using DotNetCertificateRequest = System.Security.Cryptography.X509Certificates.CertificateRequest;
using ECPrivateKeyType = Waher.Security.EllipticCurves.Definitions.ECPrivateKey.ECPrivateKey;

namespace Waher.Security.EllipticCurves.Test
{
	/// <summary>
	/// Tests the use of elliptic curves in Public Key Infrastructure (PKI): Finding curves
	/// by Object Identifier and by key, certificate requests, signatures, private keys and
	/// PFX containers, using the hash functions available, including SHA-3 and SHAKE.
	/// Interoperability is tested using .NET.
	/// </summary>
	[TestClass]
	public class PkiTests
	{
		private const string password = "Unit Test Password";
		private const string friendlyName = "example.org";

		private static readonly byte[] data = Encoding.UTF8.GetBytes(
			"Elliptic curves in Public Key Infrastructure, signed and verified.");

		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			// Algorithms are found using the inventory of types.

			Types.Initialize(
				typeof(Construct).Assembly,                 // Waher.Content.Asn1
				typeof(PKCS.CertificateRequest).Assembly,   // Waher.Security.PKCS
				typeof(EllipticCurve).Assembly,             // Waher.Security.EllipticCurves
				typeof(Keccak1600).Assembly);               // Waher.Security.SHA3
		}

		#region Finding algorithms

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.1", typeof(NistP192))]
		[DataRow("1.3.132.0.33", typeof(NistP224))]
		[DataRow("1.2.840.10045.3.1.7", typeof(NistP256))]
		[DataRow("1.3.132.0.34", typeof(NistP384))]
		[DataRow("1.3.132.0.35", typeof(NistP521))]
		[DataRow("1.3.36.3.3.2.8.1.1.1", typeof(BrainpoolP160))]
		[DataRow("1.3.36.3.3.2.8.1.1.3", typeof(BrainpoolP192))]
		[DataRow("1.3.36.3.3.2.8.1.1.5", typeof(BrainpoolP224))]
		[DataRow("1.3.36.3.3.2.8.1.1.7", typeof(BrainpoolP256))]
		[DataRow("1.3.36.3.3.2.8.1.1.9", typeof(BrainpoolP320))]
		[DataRow("1.3.36.3.3.2.8.1.1.11", typeof(BrainpoolP384))]
		[DataRow("1.3.36.3.3.2.8.1.1.13", typeof(BrainpoolP512))]
		[DataRow("1.3.101.110", typeof(Curve25519))]
		[DataRow("1.3.101.111", typeof(Curve448))]
		[DataRow("1.3.101.112", typeof(Edwards25519))]
		[DataRow("1.3.101.113", typeof(Edwards448))]
		public void Test_01_Find_By_Curve_OID(string CurveOID, Type ExpectedType)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(CurveOID), out ISignatureAlgorithm Algorithm));
			Assert.AreEqual(ExpectedType, Algorithm.GetType());
			Assert.AreEqual(CurveOID, ((EllipticCurve)Algorithm).CurveOID);
			Assert.IsTrue(Algorithm.SupportedByOS);
		}

		[TestMethod]
		[DataRow(typeof(NistP192), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]     // id-ecPublicKey, ecdsa-with-SHA256
		[DataRow(typeof(NistP224), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]
		[DataRow(typeof(NistP256), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]
		[DataRow(typeof(NistP384), "1.2.840.10045.2.1", "1.2.840.10045.4.3.4")]     // ecdsa-with-SHA512
		[DataRow(typeof(NistP521), "1.2.840.10045.2.1", "1.2.840.10045.4.3.4")]
		[DataRow(typeof(BrainpoolP160), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]
		[DataRow(typeof(BrainpoolP192), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]
		[DataRow(typeof(BrainpoolP224), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]
		[DataRow(typeof(BrainpoolP256), "1.2.840.10045.2.1", "1.2.840.10045.4.3.2")]
		[DataRow(typeof(BrainpoolP320), "1.2.840.10045.2.1", "1.2.840.10045.4.3.3")]    // ecdsa-with-SHA384
		[DataRow(typeof(BrainpoolP384), "1.2.840.10045.2.1", "1.2.840.10045.4.3.3")]
		[DataRow(typeof(BrainpoolP512), "1.2.840.10045.2.1", "1.2.840.10045.4.3.4")]
		[DataRow(typeof(Edwards25519), "1.3.101.112", "1.3.101.112")]
		[DataRow(typeof(Edwards448), "1.3.101.113", "1.3.101.113")]
		[DataRow(typeof(Curve25519), "1.3.101.110", null)]                             // Key agreement only.
		[DataRow(typeof(Curve448), "1.3.101.111", null)]
		public void Test_02_Algorithm_Identities(Type CurveType, string PkiAlgorithmOID, string SignatureOID)
		{
			ISignatureAlgorithm Algorithm = (ISignatureAlgorithm)Activator.CreateInstance(CurveType);

			Assert.AreEqual(PkiAlgorithmOID, Algorithm.PkiAlgorithmOID);
			Assert.AreEqual(SignatureOID, Algorithm.HashAlgorithmOID);
		}

		[TestMethod]
		public void Test_03_Custom_Curves_Not_In_PKI()
		{
			// Custom curves have no Object Identity, and are not used in PKI.

			NistP256 P256 = new();
			CustomWeierstrassCurve Custom = CreateCustomCurve(P256);

			Assert.IsNull(Custom.CurveOID);
			Assert.IsNull(Custom.PkiAlgorithmOID);
			Assert.IsNull(Custom.HashAlgorithmOID);
			Assert.Throws<NotSupportedException>(() => Custom.SignPki(data));
			Assert.AreEqual(Grade.NotAtAll, Custom.Supports(new ObjectId(P256.CurveOID)));
		}

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.1", typeof(NistP192))]
		[DataRow("1.3.132.0.33", typeof(NistP224))]
		[DataRow("1.2.840.10045.3.1.7", typeof(NistP256))]
		[DataRow("1.3.132.0.34", typeof(NistP384))]
		[DataRow("1.3.132.0.35", typeof(NistP521))]
		[DataRow("1.3.36.3.3.2.8.1.1.1", typeof(BrainpoolP160))]
		[DataRow("1.3.36.3.3.2.8.1.1.3", typeof(BrainpoolP192))]
		[DataRow("1.3.36.3.3.2.8.1.1.5", typeof(BrainpoolP224))]
		[DataRow("1.3.36.3.3.2.8.1.1.7", typeof(BrainpoolP256))]
		[DataRow("1.3.36.3.3.2.8.1.1.9", typeof(BrainpoolP320))]
		[DataRow("1.3.36.3.3.2.8.1.1.11", typeof(BrainpoolP384))]
		[DataRow("1.3.36.3.3.2.8.1.1.13", typeof(BrainpoolP512))]
		public void Test_04_Select_By_Key(string CurveOID, Type ExpectedType)
		{
			using ECDsa Key = CreateKey(CurveOID);

			Assert.IsTrue(SignatureAlgorithm.TryCreate(Key, out ISignatureAlgorithm Algorithm));
			Assert.AreEqual(ExpectedType, Algorithm.GetType());

			WeierstrassCurve Curve = (WeierstrassCurve)Algorithm;

			Assert.AreEqual(Convert.ToHexString(GetUncompressedPoint(Key)),
				Convert.ToHexString(Curve.EncodeUncompressedPoint(Curve.PublicKeyPoint)));

			// The algorithm creating the key supports it. Other curves do not.

			Assert.AreEqual(Grade.Ok, Algorithm.Supports(Key));

			foreach (Type T in new Type[] { typeof(NistP256), typeof(NistP384), typeof(BrainpoolP256) })
			{
				if (T != ExpectedType)
					Assert.AreEqual(Grade.NotAtAll, ((ISignatureAlgorithm)Activator.CreateInstance(T)).Supports(Key));
			}
		}

		[TestMethod]
		public void Test_05_Select_By_Key_Other_Keys()
		{
			// RSA keys are still supported by RSA with SHA-256.

			using (RSA RsaKey = RSA.Create(2048))
			{
				Assert.IsTrue(SignatureAlgorithm.TryCreate(RsaKey, out ISignatureAlgorithm Algorithm));
				Assert.IsInstanceOfType<RsaSha256>(Algorithm);
			}

			// Keys on curves defined by explicit parameters (not named curves) are not
			// supported.

			ECCurve Explicit;

			using (ECDsa P256 = ECDsa.Create(ECCurve.NamedCurves.nistP256))
			{
				Explicit = P256.ExportExplicitParameters(false).Curve;
			}

			ECDsa ExplicitKey;

			try
			{
				ExplicitKey = ECDsa.Create(Explicit);
			}
			catch (Exception ex) when (ex is PlatformNotSupportedException || ex is CryptographicException)
			{
				Assert.Inconclusive("Explicit curves not supported by the platform: " + ex.Message);
				return;
			}

			using (ExplicitKey)
			{
				Assert.IsFalse(SignatureAlgorithm.TryCreate(ExplicitKey, out _));
				Assert.Throws<NotSupportedException>(() => SignatureAlgorithm.CreateFromKey(ExplicitKey));
			}

			Assert.IsFalse(SignatureAlgorithm.TryCreate(null, out _));
			Assert.Throws<ArgumentNullException>(() => SignatureAlgorithm.CreateFromKey(null));
		}

		[TestMethod]
		public void Test_20_Generated_Types_Preferred()
		{
			// Curves are identifiable types, and therefore candidates when values of
			// identifiable types are decoded by Object Identifier. Curves only support the
			// Object Identifiers of curves, so the type generated for the parameters of
			// elliptic curve public keys is still selected for id-ecPublicKey.

			IIdentifiableType Selected = IdentifiableType.FindBest<IIdentifiableType>(new ObjectId("1.2.840.10045.2.1"));

			Assert.IsNotNull(Selected);
			Assert.IsTrue(Selected.GetType().FullName.StartsWith("Waher.Security.PKCS.Certificates.", StringComparison.Ordinal),
				Selected.GetType().FullName);

			// No types are generated for values identified by the Object Identifiers of
			// curves. Curves create no values, so encodings are kept, as for Object
			// Identifiers without types.

			ObjectId CurveOID = new(new NistP256().CurveOID);
			byte[] EncodedNull = [0x05, 0x00];

			Assert.IsInstanceOfType<NistP256>(IdentifiableType.FindBest<IIdentifiableType>(CurveOID));
			Assert.IsNull(Construct.DecodeIdentifiable<IIdentifiableType>(CurveOID, EncodedNull, AsnEncodingRules.DER));

			// Candidates are instantiated when searched, so only types with a public default
			// constructor are searched. Custom curves require arguments to be created, and are
			// not searched.

			Assert.IsNotNull(Types.GetDefaultConstructor(typeof(NistP256)));
			Assert.IsNotNull(Types.GetDefaultConstructor(typeof(BrainpoolP512)));
			Assert.IsNotNull(Types.GetDefaultConstructor(typeof(Edwards448)));
			Assert.IsNotNull(Types.GetDefaultConstructor(typeof(Curve25519)));
			Assert.IsNull(Types.GetDefaultConstructor(typeof(CustomWeierstrassCurve)));
			CollectionAssert.Contains(Types.GetTypesImplementingInterface(typeof(IIdentifiableType)),
				typeof(CustomWeierstrassCurve));
		}

		[TestMethod]
		public void Test_06_Create_Requires_Matching_Key()
		{
			using ECDsa P384 = ECDsa.Create(ECCurve.NamedCurves.nistP384);
			using RSA RsaKey = RSA.Create(2048);

			Assert.Throws<ArgumentException>(() => new NistP256().Create(P384));
			Assert.Throws<ArgumentException>(() => new NistP256().Create(RsaKey));
			Assert.Throws<ArgumentException>(() => new Edwards25519().Create(P384));
			Assert.AreEqual(Grade.NotAtAll, new Edwards25519().Supports(P384));
			Assert.AreEqual(Grade.NotAtAll, new NistP384().Supports(RsaKey));
		}

		#endregion

		#region Certificate requests

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.1")]
		[DataRow("1.3.132.0.33")]
		[DataRow("1.2.840.10045.3.1.7")]
		[DataRow("1.3.132.0.34")]
		[DataRow("1.3.132.0.35")]
		[DataRow("1.3.36.3.3.2.8.1.1.1")]
		[DataRow("1.3.36.3.3.2.8.1.1.3")]
		[DataRow("1.3.36.3.3.2.8.1.1.5")]
		[DataRow("1.3.36.3.3.2.8.1.1.7")]
		[DataRow("1.3.36.3.3.2.8.1.1.9")]
		[DataRow("1.3.36.3.3.2.8.1.1.11")]
		[DataRow("1.3.36.3.3.2.8.1.1.13")]
		public void Test_07_CSR_ECDSA_Load_DotNet(string CurveOID)
		{
			// The certificate request selects the curve from the key automatically. .NET
			// validates the signature of the request when loading it.

			using ECDsa Key = CreateKey(CurveOID);
			PKCS.CertificateRequest Csr = new(Key)
			{
				CommonName = friendlyName,
				Organization = "Example",
				Country = "SE",
				SubjectAlternativeNames = [friendlyName, "www." + friendlyName]
			};

			byte[] Encoded = Csr.BuildCSR();

			DotNetCertificateRequest DotNetRequest = DotNetCertificateRequest.LoadSigningRequest(
				Encoded, HashAlgorithmName.SHA256, CertificateRequestLoadOptions.Default);

			Assert.AreEqual("CN=" + friendlyName + ", O=Example, C=SE", DotNetRequest.SubjectName.Name);

			using ECDsa PublicKey = DotNetRequest.PublicKey.GetECDsaPublicKey();

			Assert.AreEqual(Convert.ToHexString(GetUncompressedPoint(Key)),
				Convert.ToHexString(GetUncompressedPoint(PublicKey)));

			// Algorithm identifiers: Named curve, and ECDSA with the hash function of the
			// curve, without parameters (RFC 5480, RFC 5758).

			CertificationRequest Request = Decode(Encoded);
			WeierstrassCurve Curve = (WeierstrassCurve)Csr.SignatureAlgorithm;

			Assert.AreEqual("1.2.840.10045.2.1", Request.certificationRequestInfo.subjectPKInfo.algorithm.algorithm.Oid);
			Assert.AreEqual(Curve.HashAlgorithmOID, Request.signatureAlgorithm.algorithm.Oid);
			Assert.IsNull(Request.signatureAlgorithm._rawparameters);

			// The parameters of the public key name the curve, and are decoded by the types
			// generated from the ASN.1 definitions, also with curves in the inventory of
			// types.

			AsnWriter NamedCurve = new(AsnEncodingRules.DER);
			NamedCurve.WriteObjectIdentifier(CurveOID);
			string ExpectedParameters = Convert.ToHexString(NamedCurve.Encode());

			Assert.AreEqual(ExpectedParameters,
				Convert.ToHexString(Request.certificationRequestInfo.subjectPKInfo.algorithm._rawparameters));
			Assert.IsInstanceOfType<Construct>(Request.certificationRequestInfo.subjectPKInfo.algorithm.parameters);
			Assert.AreEqual(ExpectedParameters,
				Convert.ToHexString(Encode((Construct)Request.certificationRequestInfo.subjectPKInfo.algorithm.parameters)));

			Assert.IsTrue(Key.VerifyData(Encode(Request.certificationRequestInfo), Request.signature,
				GetHashAlgorithmName(Curve.HashFunctionOID), DSASignatureFormat.Rfc3279DerSequence));
		}

		[TestMethod]
		public void Test_08_CSR_Ed25519()
		{
			// RFC 8410, §10.3: Example private key, and its public key.

			byte[] Seed = Convert.FromHexString("D4EE72DBF913584AD5B6D8F1F769F8AD3AFE7C28CBF1D4FBE097A88F44755842");
			Edwards25519 Curve = new(Seed);

			Assert.AreEqual("19BF44096984CDFE8541BAC167DC3B96C85086AA30B6B6CB0C5C38AD703166E1",
				Convert.ToHexString(Curve.PublicKey));

			TestEdDsaCsr(Curve, "1.3.101.112");
		}

		[TestMethod]
		public void Test_09_CSR_Ed448()
		{
			// Ed448 keys from secrets of 57 bytes, as defined in RFC 8032.

			byte[] Secret = RandomNumberGenerator.GetBytes(57);
			Edwards448 Curve = new(Secret);

			TestEdDsaCsr(Curve, "1.3.101.113");
		}

		private static void TestEdDsaCsr(EdwardsCurveBase Curve, string CurveOID)
		{
			PKCS.CertificateRequest Csr = new(Curve)
			{
				CommonName = friendlyName
			};

			byte[] Encoded = Csr.BuildCSR();
			CertificationRequest Request = Decode(Encoded);
			CertificationRequestInfo Info = Request.certificationRequestInfo;

			// The key and the signature are identified by the curve, without parameters
			// (RFC 8410, §3). The public key is the encoded point (RFC 8410, §4).

			Assert.AreEqual(CurveOID, Info.subjectPKInfo.algorithm.algorithm.Oid);
			Assert.IsNull(Info.subjectPKInfo.algorithm._rawparameters);
			Assert.AreEqual(Convert.ToHexString(Curve.PublicKey), Convert.ToHexString(Info.subjectPKInfo.subjectPublicKey));

			Assert.AreEqual(CurveOID, Request.signatureAlgorithm.algorithm.Oid);
			Assert.IsNull(Request.signatureAlgorithm._rawparameters);

			// PureEdDSA signature of the encoded request information (RFC 8410, §6).

			Assert.IsTrue(Curve.Verify(Encode(Info), Curve.PublicKey, false, Request.signature));
		}

		[TestMethod]
		[DataRow(typeof(Curve25519))]
		[DataRow(typeof(Curve448))]
		public void Test_10_CSR_Key_Agreement_Curves(Type CurveType)
		{
			// Curves used for key agreement cannot sign certificate requests.

			ISignatureAlgorithm Curve = (ISignatureAlgorithm)Activator.CreateInstance(CurveType);
			PKCS.CertificateRequest Csr = new(Curve)
			{
				CommonName = friendlyName
			};

			Assert.Throws<NotSupportedException>(() => Csr.BuildCSR());
			Assert.Throws<NotSupportedException>(() => Curve.SignPki(data));
		}

		#endregion

		#region Signatures

		/// <summary>
		/// Combinations of named curves and hash algorithms with ECDSA signature algorithms
		/// defined, available in the inventory of types.
		/// </summary>
		public static IEnumerable<object[]> CurveHashCombinations()
		{
			string[] CurveOIDs =
			[
				"1.2.840.10045.3.1.1", "1.3.132.0.33", "1.2.840.10045.3.1.7", "1.3.132.0.34", "1.3.132.0.35",
				"1.3.36.3.3.2.8.1.1.1", "1.3.36.3.3.2.8.1.1.3", "1.3.36.3.3.2.8.1.1.5", "1.3.36.3.3.2.8.1.1.7",
				"1.3.36.3.3.2.8.1.1.9", "1.3.36.3.3.2.8.1.1.11", "1.3.36.3.3.2.8.1.1.13"
			];
			string[] HashOIDs =
			[
				"1.3.14.3.2.26",              // SHA-1
				"2.16.840.1.101.3.4.2.1",     // SHA-256
				"2.16.840.1.101.3.4.2.2",     // SHA-384
				"2.16.840.1.101.3.4.2.3",     // SHA-512
				"2.16.840.1.101.3.4.2.7",     // SHA3-224
				"2.16.840.1.101.3.4.2.8",     // SHA3-256
				"2.16.840.1.101.3.4.2.9",     // SHA3-384
				"2.16.840.1.101.3.4.2.10",    // SHA3-512
				"2.16.840.1.101.3.4.2.11",    // SHAKE128 (256 bits)
				"2.16.840.1.101.3.4.2.12"     // SHAKE256 (512 bits)
			];

			foreach (string CurveOID in CurveOIDs)
			{
				foreach (string HashOID in HashOIDs)
					yield return new object[] { CurveOID, HashOID };
			}
		}

		[TestMethod]
		[DynamicData(nameof(CurveHashCombinations))]
		public void Test_11_ECDSA_Hash_Combinations(string CurveOID, string HashOID)
		{
			// Hash algorithms, including SHA-3 and SHAKE, are found by Object Identifier.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(HashOID), out IHashAlgorithm HashAlgorithm),
				"Hash algorithm not found: " + HashOID);

			using ECDsa Key = CreateKey(CurveOID);
			WeierstrassCurve Curve = (WeierstrassCurve)SignatureAlgorithm.CreateFromKey(Key);

			Curve.PkiHashAlgorithm = HashAlgorithm;

			Assert.IsTrue(ECDSA.TryGetSignatureAlgorithmOID(HashOID, out string SignatureOID));
			Assert.AreEqual(SignatureOID, Curve.HashAlgorithmOID);

			// .NET verifies the signature of the hash value. ECDSA uses the leftmost bits
			// of hash values longer than the order of the curve.

			byte[] Signature = Curve.SignPki(data);
			byte[] Hash = HashAlgorithm.ComputeHash(data);

			Assert.IsTrue(Key.VerifyHash(Hash, Signature, DSASignatureFormat.Rfc3279DerSequence));

			byte[] Modified = (byte[])data.Clone();
			Modified[0] ^= 1;

			Assert.IsFalse(Key.VerifyHash(HashAlgorithm.ComputeHash(Modified), Signature,
				DSASignatureFormat.Rfc3279DerSequence));

			// Algorithms created from the curve, keep the hash algorithm.

			WeierstrassCurve Curve2 = (WeierstrassCurve)Curve.Create(Key);
			Assert.AreSame(HashAlgorithm, Curve2.PkiHashAlgorithm);
			Assert.IsTrue(Key.VerifyHash(Hash, Curve2.SignPki(data), DSASignatureFormat.Rfc3279DerSequence));
		}

		[TestMethod]
		public void Test_12_ECDSA_SHA3_CSR()
		{
			// Certificate request signed using ECDSA with SHA3-256 (NIST CSOR).

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId("2.16.840.1.101.3.4.2.8"), out IHashAlgorithm Sha3));
			Assert.IsInstanceOfType<SHA3.SHA3_256>(Sha3);

			using ECDsa Key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
			WeierstrassCurve Curve = (WeierstrassCurve)SignatureAlgorithm.CreateFromKey(Key);
			Curve.PkiHashAlgorithm = Sha3;

			PKCS.CertificateRequest Csr = new(Curve)
			{
				CommonName = friendlyName
			};

			CertificationRequest Request = Decode(Csr.BuildCSR());

			Assert.AreEqual("2.16.840.1.101.3.4.3.10", Request.signatureAlgorithm.algorithm.Oid);   // id-ecdsa-with-sha3-256
			Assert.IsNull(Request.signatureAlgorithm._rawparameters);
			Assert.IsTrue(Key.VerifyHash(Sha3.ComputeHash(Encode(Request.certificationRequestInfo)),
				Request.signature, DSASignatureFormat.Rfc3279DerSequence));

			if (System.Security.Cryptography.SHA3_256.IsSupported)
			{
				Assert.IsTrue(Key.VerifyData(Encode(Request.certificationRequestInfo), Request.signature,
					HashAlgorithmName.SHA3_256, DSASignatureFormat.Rfc3279DerSequence));
			}
		}

		[TestMethod]
		public void Test_13_ECDSA_Invalid_Hash_Algorithm()
		{
			// Only hash algorithms with ECDSA signature algorithms defined can be used.

			NistP256 Curve = new();

			Assert.Throws<ArgumentException>(() => Curve.PkiHashAlgorithm = new SHAKE128(512));
			Assert.Throws<ArgumentException>(() => Curve.PkiHashAlgorithm = new RawSHAKE128Hash());

			Curve.PkiHashAlgorithm = new SHAKE256();
			Assert.AreEqual("1.3.6.1.5.5.7.6.33", Curve.HashAlgorithmOID);   // id-ecdsa-with-shake256

			Curve.PkiHashAlgorithm = null;
			Assert.AreEqual("1.2.840.10045.4.3.2", Curve.HashAlgorithmOID);  // ecdsa-with-SHA256
		}

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.7")]
		[DataRow("1.3.132.0.34")]
		[DataRow("1.3.132.0.35")]
		[DataRow("1.3.36.3.3.2.8.1.1.7")]
		[DataRow("1.3.36.3.3.2.8.1.1.13")]
		public void Test_14_ECDSA_Verify_DotNet_Signatures(string CurveOID)
		{
			// Signatures created by .NET (IEEE P1363 format: r and s, big-endian) are
			// verified by the curve created from the key, using its hash function.

			using ECDsa Key = CreateKey(CurveOID);
			WeierstrassCurve Curve = (WeierstrassCurve)SignatureAlgorithm.CreateFromKey(Key);
			HashAlgorithmName HashName = GetHashAlgorithmName(Curve.HashFunctionOID);
			byte[] Signature = Key.SignData(data, HashName, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);

			Assert.IsTrue(Curve.Verify(data, Curve.PublicKeyBigEndian, true, Signature));
			Assert.IsTrue(Curve.Verify(new MemoryStream(data), Curve.PublicKeyBigEndian, true, Signature));

			Signature[^1] ^= 1;

			Assert.IsFalse(Curve.Verify(data, Curve.PublicKeyBigEndian, true, Signature));
			Assert.IsFalse(Curve.Verify(new MemoryStream(data), Curve.PublicKeyBigEndian, true, Signature));
		}

		[TestMethod]
		[DataRow(typeof(NistP192), false)]
		[DataRow(typeof(NistP192), true)]
		[DataRow(typeof(NistP256), false)]
		[DataRow(typeof(NistP256), true)]
		[DataRow(typeof(NistP521), false)]
		[DataRow(typeof(NistP521), true)]
		[DataRow(typeof(BrainpoolP160), false)]
		[DataRow(typeof(BrainpoolP160), true)]
		[DataRow(typeof(BrainpoolP320), false)]
		[DataRow(typeof(BrainpoolP320), true)]
		[DataRow(typeof(Edwards25519), false)]
		[DataRow(typeof(Edwards25519), true)]
		[DataRow(typeof(Edwards448), false)]
		[DataRow(typeof(Edwards448), true)]
		public void Test_15_Sign_Verify_Interface(Type CurveType, bool BigEndian)
		{
			// Signatures of binary data and streams, through the signature algorithm
			// interface, in both byte orders.

			ISignatureAlgorithm Signer = (ISignatureAlgorithm)Activator.CreateInstance(CurveType);
			ISignatureAlgorithm Verifier = (ISignatureAlgorithm)Activator.CreateInstance(CurveType);
			EllipticCurve Curve = (EllipticCurve)Signer;
			byte[] PublicKey = BigEndian ? Curve.PublicKeyBigEndian : Curve.PublicKey;

			byte[] Signature = Signer.Sign(data, BigEndian);
			Assert.IsTrue(Verifier.Verify(data, PublicKey, BigEndian, Signature));
			Assert.IsTrue(Verifier.Verify(new MemoryStream(data), PublicKey, BigEndian, Signature));

			Signature = Signer.Sign(new MemoryStream(data), BigEndian);
			Assert.IsTrue(Verifier.Verify(data, PublicKey, BigEndian, Signature));
			Assert.IsTrue(Verifier.Verify(new MemoryStream(data), PublicKey, BigEndian, Signature));

			byte[] Modified = (byte[])data.Clone();
			Modified[^1] ^= 1;

			Assert.IsFalse(Verifier.Verify(Modified, PublicKey, BigEndian, Signature));
			Assert.IsFalse(Verifier.Verify(new MemoryStream(Modified), PublicKey, BigEndian, Signature));
		}

		#endregion

		#region Private keys

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.7")]
		[DataRow("1.3.132.0.33")]
		[DataRow("1.3.132.0.34")]
		[DataRow("1.3.132.0.35")]
		[DataRow("1.3.36.3.3.2.8.1.1.1")]
		[DataRow("1.3.36.3.3.2.8.1.1.9")]
		[DataRow("1.3.36.3.3.2.8.1.1.13")]
		public void Test_16_ECDSA_PrivateKeyInfo_DotNet(string CurveOID)
		{
			// Private keys encoded as ECPrivateKey (RFC 5915) in a PrivateKeyInfo
			// (RFC 5208), imported by .NET.

			using ECDsa Key = CreateKey(CurveOID);
			ISignatureAlgorithm Algorithm = SignatureAlgorithm.CreateFromKey(Key);
			byte[] PrivateKeyInfo = PfxEncoder.EncodePrivateKeyInfo(Algorithm);

			using ECDsa Imported = ECDsa.Create();
			Imported.ImportPkcs8PrivateKey(PrivateKeyInfo, out int NrRead);

			Assert.AreEqual(PrivateKeyInfo.Length, NrRead);

			ECParameters Expected = Key.ExportParameters(true);
			ECParameters Actual = Imported.ExportParameters(true);

			Assert.AreEqual(Convert.ToHexString(Expected.D), Convert.ToHexString(Actual.D));
			Assert.AreEqual(Convert.ToHexString(Expected.Q.X), Convert.ToHexString(Actual.Q.X));
			Assert.AreEqual(Convert.ToHexString(Expected.Q.Y), Convert.ToHexString(Actual.Q.Y));
			Assert.IsTrue(Key.VerifyData(data, Imported.SignData(data, HashAlgorithmName.SHA256), HashAlgorithmName.SHA256));
		}

		[TestMethod]
		public void Test_17_Ed25519_PrivateKeyInfo_RFC8410()
		{
			// RFC 8410, §10.3: Example private key.

			byte[] Seed = Convert.FromHexString("D4EE72DBF913584AD5B6D8F1F769F8AD3AFE7C28CBF1D4FBE097A88F44755842");

			Assert.AreEqual("302E020100300506032B657004220420D4EE72DBF913584AD5B6D8F1F769F8AD3AFE7C28CBF1D4FBE097A88F44755842",
				Convert.ToHexString(PfxEncoder.EncodePrivateKeyInfo(new Edwards25519(Seed))));
		}

		[TestMethod]
		public void Test_18_PrivateKeyInfo_Other_Curves()
		{
			// RFC 8410, §7: CurvePrivateKey in a PrivateKeyInfo, without algorithm parameters.

			byte[] Secret57 = RandomNumberGenerator.GetBytes(57);
			Assert.AreEqual("3047020100300506032B6571043B0439" + Convert.ToHexString(Secret57),
				Convert.ToHexString(PfxEncoder.EncodePrivateKeyInfo(new Edwards448(Secret57))));

			// X25519 and X448: The exported private key (RFC 7748) results in the same
			// public key.

			Curve25519 X25519 = new(RandomNumberGenerator.GetBytes(32));
			byte[] Key = GetCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(X25519), "302E020100300506032B656E04220420");

			Assert.AreEqual(32, Key.Length);
			Assert.AreEqual(32, X25519.PublicKey.Length);
			Assert.AreEqual(Convert.ToHexString(X25519.PublicKey), Convert.ToHexString(new Curve25519(Key).PublicKey));

			Curve448 X448 = new(RandomNumberGenerator.GetBytes(56));
			Key = GetCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(X448), "3046020100300506032B656F043A0438");

			Assert.AreEqual(56, Key.Length);
			Assert.AreEqual(56, X448.PublicKey.Length);
			Assert.AreEqual(Convert.ToHexString(X448.PublicKey), Convert.ToHexString(new Curve448(Key).PublicKey));

			// Ed448 secrets generated by the curve are 57 bytes, as defined in RFC 8032. The
			// exported secret results in the same public key.

			Edwards448 Ed448 = new();
			Key = GetCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(Ed448), "3047020100300506032B6571043B0439");

			Assert.AreEqual(57, Key.Length);
			Assert.AreEqual(Convert.ToHexString(Ed448.PublicKey), Convert.ToHexString(new Edwards448(Key).PublicKey));

			// Private keys of EdDSA curves are only exported if calculated from secrets as
			// defined in RFC 8032. Earlier versions of the library generated Ed448 secrets of
			// 56 bytes.

			Assert.Throws<NotSupportedException>(() => PfxEncoder.EncodePrivateKeyInfo(new Edwards448(RandomNumberGenerator.GetBytes(56))));
			Assert.Throws<NotSupportedException>(() => PfxEncoder.EncodePrivateKeyInfo(new Edwards25519(RandomNumberGenerator.GetBytes(32), false)));

			// Custom curves cannot be exported.

			Assert.Throws<NotSupportedException>(() => PfxEncoder.EncodePrivateKeyInfo(CreateCustomCurve(new NistP256())));
		}

		private static byte[] GetCurvePrivateKey(byte[] PrivateKeyInfo, string ExpectedPrefix)
		{
			string Hex = Convert.ToHexString(PrivateKeyInfo);

			Assert.IsTrue(Hex.StartsWith(ExpectedPrefix, StringComparison.Ordinal), Hex);

			return Convert.FromHexString(Hex[ExpectedPrefix.Length..]);
		}

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.7")]
		[DataRow("1.3.132.0.34")]
		[DataRow("1.3.132.0.35")]
		[DataRow("1.3.36.3.3.2.8.1.1.7")]
		public void Test_19_PFX_ECDSA_Load_DotNet(string CurveOID)
		{
			// PFX container with an elliptic curve key, selected automatically from the key,
			// loaded by the operating system.

			using ECDsa Key = CreateKey(CurveOID);
			using X509Certificate2 Certificate = new DotNetCertificateRequest("CN=" + friendlyName, Key,
				HashAlgorithmName.SHA256).CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(30));

			IPfxEncryption Encryption = null;

			foreach (IPfxEncryption Candidate in PfxEncryption.GetAlgorithms())
			{
				if (Candidate.SupportedByOS)
				{
					Encryption = Candidate;
					break;
				}
			}

			Assert.IsNotNull(Encryption);

			PfxEncoder Encoder = new(password, Encryption);
			byte[] LocalKeyId = Certificate.GetCertHash();

			Encoder.AddPrivateKey(Key, LocalKeyId, friendlyName);
			Encoder.AddCertificate(Certificate, LocalKeyId, friendlyName);

			byte[] Pfx = Encoder.Encode();

			using X509Certificate2 Loaded = new(Pfx, password, X509KeyStorageFlags.EphemeralKeySet);

			Assert.IsTrue(Loaded.HasPrivateKey);
			Assert.AreEqual(Certificate.Thumbprint, Loaded.Thumbprint);

			using ECDsa LoadedKey = Loaded.GetECDsaPrivateKey();

			Assert.IsTrue(Key.VerifyData(data, LoadedKey.SignData(data, HashAlgorithmName.SHA256), HashAlgorithmName.SHA256));
		}

		[TestMethod]
		[DataRow("1.3.101.110")]    // id-X25519
		[DataRow("1.3.101.111")]    // id-X448
		[DataRow("1.3.101.112")]    // id-Ed25519
		[DataRow("1.3.101.113")]    // id-Ed448
		public void Test_21_Generated_Private_Key_Type(string CurveOID)
		{
			// Private keys of the curves of RFC 8410 (CurvePrivateKey) are decoded by the type
			// generated from the Safecurves-pkix-18 module in this library. It is found by the
			// Object Identifier of the algorithm, through the interface generated for the
			// PRIVATE-KEY field of PUBLIC-KEY objects in Waher.Security.PKCS.

			Assert.IsInstanceOfType<CurvePrivateKeyValue>(
				IdentifiableType.FindBest<IPUBLIC_KEY_PrivateKey>(new ObjectId(CurveOID)));
		}

		[TestMethod]
		public void Test_22_CurvePrivateKey_Generated_Type()
		{
			// RFC 8410, §10.3: Example private key, decoded using the generated types.

			byte[] Seed = Convert.FromHexString("D4EE72DBF913584AD5B6D8F1F769F8AD3AFE7C28CBF1D4FBE097A88F44755842");
			CurvePrivateKeyValue Key = DecodeCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(new Edwards25519(Seed)), "1.3.101.112");

			Assert.AreEqual(Convert.ToHexString(Seed), Convert.ToHexString(Key.Value));

			// Decoded private keys of the other curves result in the same public keys.

			Edwards448 Ed448 = new();
			Key = DecodeCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(Ed448), "1.3.101.113");

			Assert.AreEqual(Convert.ToHexString(Ed448.PublicKey), Convert.ToHexString(new Edwards448(Key.Value).PublicKey));

			Curve25519 X25519 = new(RandomNumberGenerator.GetBytes(32));
			Key = DecodeCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(X25519), "1.3.101.110");

			Assert.AreEqual(Convert.ToHexString(X25519.PublicKey), Convert.ToHexString(new Curve25519(Key.Value).PublicKey));

			Curve448 X448 = new(RandomNumberGenerator.GetBytes(56));
			Key = DecodeCurvePrivateKey(PfxEncoder.EncodePrivateKeyInfo(X448), "1.3.101.111");

			Assert.AreEqual(Convert.ToHexString(X448.PublicKey), Convert.ToHexString(new Curve448(Key.Value).PublicKey));
		}

		[TestMethod]
		[DataRow("1.2.840.10045.3.1.7")]
		[DataRow("1.3.132.0.34")]
		[DataRow("1.3.132.0.35")]
		[DataRow("1.3.36.3.3.2.8.1.1.7")]
		public void Test_23_ECPrivateKey_Generated_Type(string CurveOID)
		{
			// RFC 5915: Private keys of curves identified by id-ecPublicKey, exported by the
			// library and by .NET, decoded using the type generated from the ECPrivateKey
			// module in this library.

			using ECDsa Key = CreateKey(CurveOID);
			ECParameters Parameters = Key.ExportParameters(true);
			string D = Convert.ToHexString(Parameters.D);
			string Q = Convert.ToHexString(GetUncompressedPoint(Key));

			// Exported by the library: The named curve and the public key are included.

			ECPrivateKeyType Decoded = DecodeECPrivateKey(
				PfxEncoder.EncodePrivateKeyInfo(SignatureAlgorithm.CreateFromKey(Key)), CurveOID);

			Assert.AreEqual(ECPrivateKeyType.versionEnum.ecPrivkeyVer1, Decoded.version);
			Assert.AreEqual(D, Convert.ToHexString(Decoded.privateKey));
			Assert.IsNotNull(Decoded.parameters);
			Assert.AreEqual(CurveOID, Decoded.parameters.namedCurve.Oid);
			Assert.AreEqual(Q, Convert.ToHexString(Decoded.publicKey));

			// Exported by .NET.

			Decoded = DecodeECPrivateKey(Key.ExportPkcs8PrivateKey(), CurveOID);

			Assert.AreEqual(ECPrivateKeyType.versionEnum.ecPrivkeyVer1, Decoded.version);
			Assert.AreEqual(D, Convert.ToHexString(Decoded.privateKey));
			Assert.AreEqual(Q, Convert.ToHexString(Decoded.publicKey));
		}

		#endregion

		#region Helper methods

		private static CustomWeierstrassCurve CreateCustomCurve(WeierstrassCurve Curve)
		{
			return new CustomWeierstrassCurve("Custom", Curve.Prime, Curve.BasePoint, Curve.A, Curve.B,
				Curve.Order, Curve.Cofactor, Hashes.ComputeSHA256Hash, Hashes.ComputeSHA256Hash);
		}

		private static ECDsa CreateKey(string CurveOID)
		{
			try
			{
				return ECDsa.Create(ECCurve.CreateFromValue(CurveOID));
			}
			catch (Exception ex) when (ex is PlatformNotSupportedException || ex is CryptographicException)
			{
				Assert.Inconclusive("Curve " + CurveOID + " not supported by the platform: " + ex.Message);
				return null;
			}
		}

		private static byte[] GetUncompressedPoint(ECDsa Key)
		{
			ECParameters Parameters = Key.ExportParameters(false);
			return [0x04, .. Parameters.Q.X, .. Parameters.Q.Y];
		}

		private static HashAlgorithmName GetHashAlgorithmName(string HashOID)
		{
			return HashOID switch
			{
				"2.16.840.1.101.3.4.2.1" => HashAlgorithmName.SHA256,
				"2.16.840.1.101.3.4.2.2" => HashAlgorithmName.SHA384,
				"2.16.840.1.101.3.4.2.3" => HashAlgorithmName.SHA512,
				_ => throw new ArgumentException("Unexpected hash algorithm: " + HashOID, nameof(HashOID))
			};
		}

		private static CertificationRequest Decode(byte[] Encoded)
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

		private static PrivateKeyInfo DecodePrivateKeyInfo(byte[] Encoded, string AlgorithmOID)
		{
			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			PrivateKeyInfo Result = PrivateKeyInfo.Create(Reader);
			Reader.ThrowIfNotEmpty();

			Assert.AreEqual(AlgorithmOID, Result.privateKeyAlgorithm.algorithm.Oid);

			return Result;
		}

		private static CurvePrivateKeyValue DecodeCurvePrivateKey(byte[] Encoded, string CurveOID)
		{
			PrivateKeyInfo Info = DecodePrivateKeyInfo(Encoded, CurveOID);

			// RFC 8410, §7: No algorithm parameters.

			Assert.IsNull(Info.privateKeyAlgorithm._rawparameters);

			IPUBLIC_KEY_PrivateKey Key = Construct.DecodeIdentifiable<IPUBLIC_KEY_PrivateKey>(
				Info.privateKeyAlgorithm.algorithm, Info.privateKey, AsnEncodingRules.DER);

			Assert.IsInstanceOfType<CurvePrivateKeyValue>(Key);

			// Encoding the decoded private key results in the original encoding.

			Assert.AreEqual(Convert.ToHexString(Info.privateKey),
				Convert.ToHexString(Construct.EncodeIdentifiable(Key, null, AsnEncodingRules.DER)));

			return (CurvePrivateKeyValue)Key;
		}

		private static ECPrivateKeyType DecodeECPrivateKey(byte[] Encoded, string CurveOID)
		{
			PrivateKeyInfo Info = DecodePrivateKeyInfo(Encoded, "1.2.840.10045.2.1");   // id-ecPublicKey

			// RFC 5480, §2.1.1: The named curve is the parameter of the algorithm.

			AsnWriter Writer = new(AsnEncodingRules.DER);
			Writer.WriteObjectIdentifier(CurveOID);

			Assert.AreEqual(Convert.ToHexString(Writer.Encode()), Convert.ToHexString(Info.privateKeyAlgorithm._rawparameters));

			AsnReader Reader = new(Info.privateKey, AsnEncodingRules.DER);
			ECPrivateKeyType Result = ECPrivateKeyType.Create(Reader);
			Reader.ThrowIfNotEmpty();

			// Encoding the decoded private key results in the original encoding.

			Assert.AreEqual(Convert.ToHexString(Info.privateKey), Convert.ToHexString(Encode(Result)));

			return Result;
		}

		/// <summary>
		/// RawSHAKE128 with an output of 256 bits: A hash function without Object Identity.
		/// </summary>
		private class RawSHAKE128Hash : RawSHAKE128
		{
			public RawSHAKE128Hash()
				: base(256)
			{
			}
		}

		#endregion
	}
}
