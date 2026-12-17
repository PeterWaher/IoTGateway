using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\AlgorithmObjectIdentifiers.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId nullAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.algorithm, 0);
		public static readonly Asn1.ObjectId encryptionAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.algorithm, 1);
		public static readonly Asn1.ObjectId hashAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.algorithm, 2);
		public static readonly Asn1.ObjectId signatureAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.algorithm, 3);
		public static readonly Asn1.ObjectId id_ea = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.encryptionAlgorithm;
		public static readonly Asn1.ObjectId id_ha = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgorithm;
		public static readonly Asn1.ObjectId id_sa = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.signatureAlgorithm;
		public static readonly Asn1.ObjectId id_ea_rsa = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_ea, 1);
		public static readonly Asn1.ObjectId id_ha_sqMod_n = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_ha, 1);
		public static readonly Asn1.ObjectId id_sa_sqMod_nWithRSA = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sa, 1);
		public static readonly Asn1.ObjectId us_iso = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */);
		public static readonly Asn1.ObjectId ansi_x9_57 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.us_iso, 10040 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_57 */);
		public static readonly Asn1.ObjectId ansi_x9_62 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.us_iso, 10045 /* ansi_x962 */);
		public static readonly Asn1.ObjectId ansi_x9_42 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.us_iso, 10046 /* ansi_x942 */);
		public static readonly Asn1.ObjectId iso_standard = new Asn1.ObjectId(1 /* iso */, 0 /* standard */);
		public static readonly Asn1.ObjectId iso9797 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.iso_standard, 9797 /* message_authentication_codes */);
		public static readonly Asn1.ObjectId iso_organization = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */);
		public static readonly Asn1.ObjectId certicom = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.iso_organization, 132 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom */);
		public static readonly Asn1.ObjectId certicom_curve = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom, 0 /* curve */);
		public static readonly Asn1.ObjectId teletrust = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.iso_organization, 36 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.teletrust */);
		public static readonly Asn1.ObjectId ecStdCurvesAndGen = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.teletrust, 3 /* Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.algorithm */, 3 /* signature_algorithm */, 2 /* ecSign */, 8);
		public static readonly Asn1.ObjectId versionOne = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ecStdCurvesAndGen, 1 /* ellipticCurve */, 1 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne */);
		public static readonly Asn1.ObjectId us_joint = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */);
		public static readonly Asn1.ObjectId usgov = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.us_joint, 1 /* organization */, 101 /* gov */);
		public static readonly Asn1.ObjectId dodAlgorithms = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.usgov, 2 /* dod */, 1 /* infosec */, 1 /* algorithms */);
		public static readonly Asn1.ObjectId csor = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.usgov, 3 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.csor */);
		public static readonly Asn1.ObjectId nistAlgorithms = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.csor, 4 /* nistAlgorithm */);
		public static readonly Asn1.ObjectId aes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.nistAlgorithms, 1);
		public static readonly Asn1.ObjectId hashAlgs = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.nistAlgorithms, 2 /* hashalgs */);
		public static readonly Asn1.ObjectId sigAlgs = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.nistAlgorithms, 3);
		public static readonly Asn1.ObjectId rsadsi = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsadsi */);
		public static readonly Asn1.ObjectId pkcs_1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsadsi, 1 /* pkcs */, 1 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1 */);
		public static readonly Asn1.ObjectId digestAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsadsi, 2 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.digestAlgorithm */);
		public static readonly Asn1.ObjectId id_aes128_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.aes, 2);
		public static readonly Asn1.ObjectId id_aes192_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.aes, 22);
		public static readonly Asn1.ObjectId id_aes256_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.aes, 42);
		public static readonly Asn1.ObjectId id_aes128_wrap = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.aes, 5);
		public static readonly Asn1.ObjectId id_aes192_wrap = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.aes, 25);
		public static readonly Asn1.ObjectId id_aes256_wrap = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.aes, 45);
		public static readonly Asn1.ObjectId rsaEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 1 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsaEncryption */);
		public static readonly Asn1.ObjectId id_keyExchangeAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.dodAlgorithms, 22 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_keyExchangeAlgorithm */);
		public static readonly Asn1.ObjectId id_dsa = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_57, 4 /* x9algorithm */, 1);
		public static readonly Asn1.ObjectId id_ecPublicKey = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 2 /* keyType */, 1);
		public static readonly Asn1.ObjectId id_ecDH = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom, 1 /* schemes */, 12 /* ecdh */);
		public static readonly Asn1.ObjectId id_ecMQV = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom, 1 /* schemes */, 13 /* ecmqv */);
		public static readonly Asn1.ObjectId dh_public_number = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_42, 2 /* number_type */, 1 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.dh_public_number */);
		public static readonly Asn1.ObjectId id_sha1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 14 /* oiw */, 3 /* secsig */, 2 /* algorithms */, 26);
		public static readonly Asn1.ObjectId id_sha256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 1);
		public static readonly Asn1.ObjectId id_sha384 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 2);
		public static readonly Asn1.ObjectId id_sha512 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 3);
		public static readonly Asn1.ObjectId id_sha224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 4);
		public static readonly Asn1.ObjectId id_sha512_224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 5);
		public static readonly Asn1.ObjectId id_sha512_256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 6);
		public static readonly Asn1.ObjectId id_sha3_224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 7);
		public static readonly Asn1.ObjectId id_sha3_256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 8);
		public static readonly Asn1.ObjectId id_sha3_384 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 9);
		public static readonly Asn1.ObjectId id_sha3_512 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 10);
		public static readonly Asn1.ObjectId id_shake128 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 11);
		public static readonly Asn1.ObjectId id_shake256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 12);
		public static readonly Asn1.ObjectId id_shake128_len = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 17);
		public static readonly Asn1.ObjectId id_shake256_len = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.hashAlgs, 18);
		public static readonly Asn1.ObjectId hashAlg = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 4 /* @private */, 1 /* enterprise */, 1722 /* kudelski */, 12 /* cryptography */, 2);
		public static readonly Asn1.ObjectId sha1WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 5 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha1WithRSAEncryption */);
		public static readonly Asn1.ObjectId sha256WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 11 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption */);
		public static readonly Asn1.ObjectId sha384WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 12 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha384WithRSAEncryption */);
		public static readonly Asn1.ObjectId sha512WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 13 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha512WithRSAEncryption */);
		public static readonly Asn1.ObjectId sha224WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 14 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha224WithRSAEncryption */);
		public static readonly Asn1.ObjectId id_RSASSA_PSS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 10);
		public static readonly Asn1.ObjectId id_mgf1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.pkcs_1, 8);
		public static readonly Asn1.ObjectId id_dsa_with_sha1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10040 /* x9_57 */, 4 /* x9algorithm */, 3 /* dsa_with_sha1 */);
		public static readonly Asn1.ObjectId id_dsa_with_sha224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sigAlgs, 1);
		public static readonly Asn1.ObjectId id_dsa_with_sha256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sigAlgs, 2);
		public static readonly Asn1.ObjectId ecdsa_with_SHA224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 1);
		public static readonly Asn1.ObjectId ecdsa_with_SHA256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 2);
		public static readonly Asn1.ObjectId ecdsa_with_SHA384 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 3);
		public static readonly Asn1.ObjectId ecdsa_with_SHA512 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 4);
		public static readonly Asn1.ObjectId secp192r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 3 /* curves */, 1 /* prime */, 1);
		public static readonly Asn1.ObjectId sect163k1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 1);
		public static readonly Asn1.ObjectId sect163r2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 15);
		public static readonly Asn1.ObjectId secp224r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 33);
		public static readonly Asn1.ObjectId sect233k1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 26);
		public static readonly Asn1.ObjectId sect233r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 27);
		public static readonly Asn1.ObjectId secp256r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ansi_x9_62, 3 /* curves */, 1 /* prime */, 7);
		public static readonly Asn1.ObjectId sect283k1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 16);
		public static readonly Asn1.ObjectId sect283r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 17);
		public static readonly Asn1.ObjectId secp384r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 34);
		public static readonly Asn1.ObjectId sect409k1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 36);
		public static readonly Asn1.ObjectId sect409r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 37);
		public static readonly Asn1.ObjectId secp521r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 35);
		public static readonly Asn1.ObjectId sect571k1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 38);
		public static readonly Asn1.ObjectId sect571r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.certicom_curve, 39);
		public static readonly Asn1.ObjectId brainpoolP160r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 1);
		public static readonly Asn1.ObjectId brainpoolP160t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 2);
		public static readonly Asn1.ObjectId brainpoolP192r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 3);
		public static readonly Asn1.ObjectId brainpoolP192t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 4);
		public static readonly Asn1.ObjectId brainpoolP224r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 5);
		public static readonly Asn1.ObjectId brainpoolP224t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 6);
		public static readonly Asn1.ObjectId brainpoolP256r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 7);
		public static readonly Asn1.ObjectId brainpoolP256t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 8);
		public static readonly Asn1.ObjectId brainpoolP320r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 9);
		public static readonly Asn1.ObjectId brainpoolP320t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 10);
		public static readonly Asn1.ObjectId brainpoolP384r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 11);
		public static readonly Asn1.ObjectId brainpoolP384t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 12);
		public static readonly Asn1.ObjectId brainpoolP512r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 13);
		public static readonly Asn1.ObjectId brainpoolP512t1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.versionOne, 14);
		public static readonly Asn1.ObjectId id_hmacWithSHA224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.digestAlgorithm, 8);
		public static readonly Asn1.ObjectId id_hmacWithSHA256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.digestAlgorithm, 9);
		public static readonly Asn1.ObjectId id_hmacWithSHA384 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.digestAlgorithm, 10);
		public static readonly Asn1.ObjectId id_hmacWithSHA512 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.digestAlgorithm, 11);
		public static readonly Asn1.ObjectId id_gmac = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.iso9797, 3 /* part3 */, 4 /* gmac */);
		public static ALGORITHM[] HashAlgorithms = new ALGORITHM[]
		{
			new sha1Algorithm(),
			new sha224(),
			new sha256(),
			new sha384(),
			new sha512()
		};
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(10);
		public static readonly Asn1.Construct.ISet TypeInSet = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.secp192r1), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect163k1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect163r2)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.secp224r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect233k1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect233r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.secp256r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect283k1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect283r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.secp384r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect409k1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect409r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.secp521r1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect571k1)), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sect571r1));
	}

	public partial class X509CurvesValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
	{
		public Asn1.ObjectId Value;

		public static X509CurvesValue Create(Asn1F.AsnReader Reader)
		{
			X509CurvesValue _Result = new X509CurvesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadObjectId(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteObjectId(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X509CurvesValue _Typed)) return false;
			if (this.GetType() == typeof(X509CurvesValue) && Object.GetType() != typeof(X509CurvesValue)) return Object.Equals(this);
			if (!AreEqual(this.Value, _Typed.Value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10045.2.1":   // ecPublicKey
				case "1.3.132.1.12":   // ecDH
				case "1.3.132.1.13":   // ecMQV
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
		{
			return Create(Reader);
		}
	}

	public partial class mD5Algorithm : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.5":   // mD5Algorithm
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public mD5Algorithm()
		{
			this.Type = default(object);
			this.id = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsadsi */, 2 /* Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.digestAlgorithm */, 5 /* md5 */);
		}

		public new static mD5Algorithm Create(Asn1F.AsnReader Reader)
		{
			mD5Algorithm _Result = new mD5Algorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mD5Algorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mD5Algorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha1Algorithm : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.3.14.3.2.26":   // sha1Algorithm
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public sha1Algorithm()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha1;
		}

		public new static sha1Algorithm Create(Asn1F.AsnReader Reader)
		{
			sha1Algorithm _Result = new sha1Algorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha1Algorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha1Algorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha256 : ALGORITHM
	{
		public sha256()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha256;
		}

		public new static sha256 Create(Asn1F.AsnReader Reader)
		{
			sha256 _Result = new sha256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha384 : ALGORITHM
	{
		public sha384()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha384;
		}

		public new static sha384 Create(Asn1F.AsnReader Reader)
		{
			sha384 _Result = new sha384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha512 : ALGORITHM
	{
		public sha512()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512;
		}

		public new static sha512 Create(Asn1F.AsnReader Reader)
		{
			sha512 _Result = new sha512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha224 : ALGORITHM
	{
		public sha224()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha224;
		}

		public new static sha224 Create(Asn1F.AsnReader Reader)
		{
			sha224 _Result = new sha224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha512_224 : ALGORITHM
	{
		public sha512_224()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512_224;
		}

		public new static sha512_224 Create(Asn1F.AsnReader Reader)
		{
			sha512_224 _Result = new sha512_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha512_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha512_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha512_256 : ALGORITHM
	{
		public sha512_256()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512_256;
		}

		public new static sha512_256 Create(Asn1F.AsnReader Reader)
		{
			sha512_256 _Result = new sha512_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha512_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha512_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha3_224 : ALGORITHM
	{
		public sha3_224()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha3_224;
		}

		public new static sha3_224 Create(Asn1F.AsnReader Reader)
		{
			sha3_224 _Result = new sha3_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha3_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha3_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha3_256 : ALGORITHM
	{
		public sha3_256()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha3_256;
		}

		public new static sha3_256 Create(Asn1F.AsnReader Reader)
		{
			sha3_256 _Result = new sha3_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha3_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha3_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha3_384 : ALGORITHM
	{
		public sha3_384()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha3_384;
		}

		public new static sha3_384 Create(Asn1F.AsnReader Reader)
		{
			sha3_384 _Result = new sha3_384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha3_384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha3_384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha3_512 : ALGORITHM
	{
		public sha3_512()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha3_512;
		}

		public new static sha3_512 Create(Asn1F.AsnReader Reader)
		{
			sha3_512 _Result = new sha3_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha3_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha3_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shake128 : ALGORITHM
	{
		public shake128()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_shake128;
		}

		public new static shake128 Create(Asn1F.AsnReader Reader)
		{
			shake128 _Result = new shake128();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shake128 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shake128();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shake256 : ALGORITHM
	{
		public shake256()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_shake256;
		}

		public new static shake256 Create(Asn1F.AsnReader Reader)
		{
			shake256 _Result = new shake256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shake256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shake256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shake128_len : ALGORITHM
	{
		public shake128_len()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_shake128_len;
		}

		public new static shake128_len Create(Asn1F.AsnReader Reader)
		{
			shake128_len _Result = new shake128_len();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shake128_len _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shake128_len();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shake256_len : ALGORITHM
	{
		public shake256_len()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_shake256_len;
		}

		public new static shake256_len Create(Asn1F.AsnReader Reader)
		{
			shake256_len _Result = new shake256_len();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shake256_len _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shake256_len();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ShakeOutputLenValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
	{
		public System.Numerics.BigInteger Value;

		public static ShakeOutputLenValue Create(Asn1F.AsnReader Reader)
		{
			ShakeOutputLenValue _Result = new ShakeOutputLenValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadInteger(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteInteger(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ShakeOutputLenValue _Typed)) return false;
			if (this.GetType() == typeof(ShakeOutputLenValue) && Object.GetType() != typeof(ShakeOutputLenValue)) return Object.Equals(this);
			if (!AreEqual(this.Value, _Typed.Value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.3.4.2.17":   // shake128-len
				case "2.16.840.1.101.3.4.2.18":   // shake256-len
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
		{
			return Create(Reader);
		}
	}

	public partial class aes128_CBC : ALGORITHM
	{
		public aes128_CBC()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_aes128_CBC;
		}

		public new static aes128_CBC Create(Asn1F.AsnReader Reader)
		{
			aes128_CBC _Result = new aes128_CBC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out aes128_CBC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new aes128_CBC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class aes192_CBC : ALGORITHM
	{
		public aes192_CBC()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_aes192_CBC;
		}

		public new static aes192_CBC Create(Asn1F.AsnReader Reader)
		{
			aes192_CBC _Result = new aes192_CBC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out aes192_CBC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new aes192_CBC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class aes256_CBC : ALGORITHM
	{
		public aes256_CBC()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_aes256_CBC;
		}

		public new static aes256_CBC Create(Asn1F.AsnReader Reader)
		{
			aes256_CBC _Result = new aes256_CBC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out aes256_CBC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new aes256_CBC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AES_InitializationVectorValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
	{
		public byte[] Value;

		public static AES_InitializationVectorValue Create(Asn1F.AsnReader Reader)
		{
			AES_InitializationVectorValue _Result = new AES_InitializationVectorValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadOctetString(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteOctetString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AES_InitializationVectorValue _Typed)) return false;
			if (this.GetType() == typeof(AES_InitializationVectorValue) && Object.GetType() != typeof(AES_InitializationVectorValue)) return Object.Equals(this);
			if (!AreEqual(this.Value, _Typed.Value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.3.4.1.2":   // aes128-CBC
				case "2.16.840.1.101.3.4.1.22":   // aes192-CBC
				case "2.16.840.1.101.3.4.1.42":   // aes256-CBC
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
		{
			return Create(Reader);
		}
	}

	public partial class rsaEncryptionAlgorithm : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.1":   // rsaEncryptionAlgorithm
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public rsaEncryptionAlgorithm()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsaEncryption;
		}

		public new static rsaEncryptionAlgorithm Create(Asn1F.AsnReader Reader)
		{
			rsaEncryptionAlgorithm _Result = new rsaEncryptionAlgorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out rsaEncryptionAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new rsaEncryptionAlgorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class keyExchangeAlgorithm : ALGORITHM
	{
		public keyExchangeAlgorithm()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_keyExchangeAlgorithm;
		}

		public new static keyExchangeAlgorithm Create(Asn1F.AsnReader Reader)
		{
			keyExchangeAlgorithm _Result = new keyExchangeAlgorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out keyExchangeAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new keyExchangeAlgorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class KEA_Parms_IdValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
	{
		public byte[] Value;

		public static KEA_Parms_IdValue Create(Asn1F.AsnReader Reader)
		{
			KEA_Parms_IdValue _Result = new KEA_Parms_IdValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadOctetString(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteOctetString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEA_Parms_IdValue _Typed)) return false;
			if (this.GetType() == typeof(KEA_Parms_IdValue) && Object.GetType() != typeof(KEA_Parms_IdValue)) return Object.Equals(this);
			if (!AreEqual(this.Value, _Typed.Value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.2.1.1.22":   // keyExchangeAlgorithm
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
		{
			return Create(Reader);
		}
	}

	public partial class dsa : ALGORITHM
	{
		public dsa()
		{
			this.Type = new DSS_Parms();
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_dsa;
		}

		public new static dsa Create(Asn1F.AsnReader Reader)
		{
			dsa _Result = new dsa();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dsa _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dsa();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DSS_Parms : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
	{
		public System.Numerics.BigInteger p;
		public System.Numerics.BigInteger q;
		public System.Numerics.BigInteger g;

		public static DSS_Parms Create(Asn1F.AsnReader Reader)
		{
			DSS_Parms _Result = new DSS_Parms();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.p = ReadInteger(Reader);
			this.q = ReadInteger(Reader);
			this.g = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DSS_Parms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DSS_Parms();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteInteger(Writer, this.p);
				WriteInteger(Writer, this.q);
				WriteInteger(Writer, this.g);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSS_Parms _Typed)) return false;
			if (this.GetType() == typeof(DSS_Parms) && Object.GetType() != typeof(DSS_Parms)) return Object.Equals(this);
			if (!AreEqual(this.p, _Typed.p)) return false;
			if (!AreEqual(this.q, _Typed.q)) return false;
			if (!AreEqual(this.g, _Typed.g)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.p);
			_Result ^= _Result << 5 ^ CalcHashCode(this.q);
			_Result ^= _Result << 5 ^ CalcHashCode(this.g);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10040.4.1":   // dsa
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
		{
			return Create(Reader);
		}
	}

	public partial class ecPublicKey : ALGORITHM
	{
		public ecPublicKey()
		{
			this.Type = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_ecPublicKey;
		}

		public new static Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ecPublicKey Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ecPublicKey _Result = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ecPublicKey();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ecPublicKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ecPublicKey();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ecDH : ALGORITHM
	{
		public ecDH()
		{
			this.Type = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_ecDH;
		}

		public new static ecDH Create(Asn1F.AsnReader Reader)
		{
			ecDH _Result = new ecDH();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecDH _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecDH();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ecMQV : ALGORITHM
	{
		public ecMQV()
		{
			this.Type = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_ecMQV;
		}

		public new static ecMQV Create(Asn1F.AsnReader Reader)
		{
			ecMQV _Result = new ecMQV();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecMQV _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecMQV();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dh_public_numberAlgorithm : ALGORITHM
	{
		public dh_public_numberAlgorithm()
		{
			this.Type = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.DomainParameters();
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.dh_public_number;
		}

		public new static dh_public_numberAlgorithm Create(Asn1F.AsnReader Reader)
		{
			dh_public_numberAlgorithm _Result = new dh_public_numberAlgorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dh_public_numberAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dh_public_numberAlgorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DomainParameters : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
	{
		public System.Numerics.BigInteger p;
		public System.Numerics.BigInteger g;
		public System.Numerics.BigInteger q;
		public System.Numerics.BigInteger? j;
		public Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms validationParms;

		public static Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.DomainParameters Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.DomainParameters _Result = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.DomainParameters();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.p = ReadInteger(Reader);
			this.g = ReadInteger(Reader);
			this.q = ReadInteger(Reader);
			TryReadInteger(Reader, this.j, out this.j);
			Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms.TryCreate(Reader, out this.validationParms);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.DomainParameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.DomainParameters();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteInteger(Writer, this.p);
				WriteInteger(Writer, this.g);
				WriteInteger(Writer, this.q);
				if (this.j.HasValue)
					WriteInteger(Writer, this.j.Value);
				if (!(this.validationParms is null))
					this.validationParms.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DomainParameters _Typed)) return false;
			if (this.GetType() == typeof(DomainParameters) && Object.GetType() != typeof(DomainParameters)) return Object.Equals(this);
			if (!AreEqual(this.p, _Typed.p)) return false;
			if (!AreEqual(this.g, _Typed.g)) return false;
			if (!AreEqual(this.q, _Typed.q)) return false;
			if (!AreEqual(this.j, _Typed.j)) return false;
			if (!AreEqual(this.validationParms, _Typed.validationParms)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.p);
			_Result ^= _Result << 5 ^ CalcHashCode(this.g);
			_Result ^= _Result << 5 ^ CalcHashCode(this.q);
			_Result ^= _Result << 5 ^ CalcHashCode(this.j);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validationParms);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10046.2.1":   // dh-public-numberAlgorithm
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
		{
			return Create(Reader);
		}
	}

	public partial class ValidationParms : Asn1.Construct
	{
		public byte[] seed;
		public System.Numerics.BigInteger pgenCounter;

		public static Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms _Result = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.seed = ReadBitString(Reader);
			this.pgenCounter = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers.ValidationParms();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteBitString(Writer, this.seed);
				WriteInteger(Writer, this.pgenCounter);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ValidationParms _Typed)) return false;
			if (this.GetType() == typeof(ValidationParms) && Object.GetType() != typeof(ValidationParms)) return Object.Equals(this);
			if (!AreEqual(this.seed, _Typed.seed)) return false;
			if (!AreEqual(this.pgenCounter, _Typed.pgenCounter)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pgenCounter);
			return _Result;
		}
	}

	public partial class sha1WithRSAEncryptionAlgorithm : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.5":   // sha1WithRSAEncryptionAlgorithm
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public sha1WithRSAEncryptionAlgorithm()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha1WithRSAEncryption;
		}

		public new static sha1WithRSAEncryptionAlgorithm Create(Asn1F.AsnReader Reader)
		{
			sha1WithRSAEncryptionAlgorithm _Result = new sha1WithRSAEncryptionAlgorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha1WithRSAEncryptionAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha1WithRSAEncryptionAlgorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha224RSA : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.14":   // sha224RSA
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public sha224RSA()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha224WithRSAEncryption;
		}

		public new static sha224RSA Create(Asn1F.AsnReader Reader)
		{
			sha224RSA _Result = new sha224RSA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha224RSA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha224RSA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha256RSA : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.11":   // sha256RSA
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public sha256RSA()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption;
		}

		public new static sha256RSA Create(Asn1F.AsnReader Reader)
		{
			sha256RSA _Result = new sha256RSA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha256RSA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha256RSA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha384RSA : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.12":   // sha384RSA
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public sha384RSA()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha384WithRSAEncryption;
		}

		public new static sha384RSA Create(Asn1F.AsnReader Reader)
		{
			sha384RSA _Result = new sha384RSA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha384RSA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha384RSA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sha512RSA : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.13":   // sha512RSA
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public sha512RSA()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha512WithRSAEncryption;
		}

		public new static sha512RSA Create(Asn1F.AsnReader Reader)
		{
			sha512RSA _Result = new sha512RSA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sha512RSA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sha512RSA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class rSASSA_PSS : ALGORITHM
	{
		public partial class TypeSeq : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier hashAlgorithm;
			public System.Numerics.BigInteger? saltLength = 20;
			public System.Numerics.BigInteger? trailerField = 1;

			public static TypeSeq Create(Asn1F.AsnReader Reader)
			{
				TypeSeq _Result = new TypeSeq();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader0)
			{
				this.Read(Reader0, null);
			}

			public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
			{
				Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
				this.hashAlgorithm = ReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0);
				TryReadIntegerExplicit(Reader, 2, this.saltLength, out this.saltLength);
				TryReadIntegerExplicit(Reader, 3, this.trailerField, out this.trailerField);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new TypeSeq();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				this.Write(Writer, null);
			}

			public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
			{
				using (Writer.PushSequence(Tag))
				{
					WriteConstructExplicit(Writer, 0, this.hashAlgorithm);
					if (this.saltLength.HasValue && !this.saltLength.Value.Equals(20))
						WriteIntegerExplicit(Writer, 2, this.saltLength.Value);
					if (this.trailerField.HasValue && !this.trailerField.Value.Equals(1))
						WriteIntegerExplicit(Writer, 3, this.trailerField.Value);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeSeq _Typed)) return false;
				if (this.GetType() == typeof(TypeSeq) && Object.GetType() != typeof(TypeSeq)) return Object.Equals(this);
				if (!AreEqual(this.hashAlgorithm, _Typed.hashAlgorithm)) return false;
				if (!AreEqual(this.saltLength, _Typed.saltLength)) return false;
				if (!AreEqual(this.trailerField, _Typed.trailerField)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.hashAlgorithm);
				_Result ^= _Result << 5 ^ CalcHashCode(this.saltLength);
				_Result ^= _Result << 5 ^ CalcHashCode(this.trailerField);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.1.10":   // rSASSA-PSS
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public rSASSA_PSS()
		{
			this.Type = new TypeSeq();
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_RSASSA_PSS;
		}

		public new static rSASSA_PSS Create(Asn1F.AsnReader Reader)
		{
			rSASSA_PSS _Result = new rSASSA_PSS();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out rSASSA_PSS _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new rSASSA_PSS();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dsa_with_sha224 : ALGORITHM
	{
		public dsa_with_sha224()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_dsa_with_sha224;
		}

		public new static dsa_with_sha224 Create(Asn1F.AsnReader Reader)
		{
			dsa_with_sha224 _Result = new dsa_with_sha224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dsa_with_sha224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dsa_with_sha224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dsa_with_sha256 : ALGORITHM
	{
		public dsa_with_sha256()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_dsa_with_sha256;
		}

		public new static dsa_with_sha256 Create(Asn1F.AsnReader Reader)
		{
			dsa_with_sha256 _Result = new dsa_with_sha256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dsa_with_sha256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dsa_with_sha256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ecdsa_with_SHA224_Algorithm : ALGORITHM
	{
		public ecdsa_with_SHA224_Algorithm()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ecdsa_with_SHA224;
		}

		public new static ecdsa_with_SHA224_Algorithm Create(Asn1F.AsnReader Reader)
		{
			ecdsa_with_SHA224_Algorithm _Result = new ecdsa_with_SHA224_Algorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecdsa_with_SHA224_Algorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecdsa_with_SHA224_Algorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ecdsa_with_SHA256_Algorithm : ALGORITHM
	{
		public ecdsa_with_SHA256_Algorithm()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ecdsa_with_SHA256;
		}

		public new static ecdsa_with_SHA256_Algorithm Create(Asn1F.AsnReader Reader)
		{
			ecdsa_with_SHA256_Algorithm _Result = new ecdsa_with_SHA256_Algorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecdsa_with_SHA256_Algorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecdsa_with_SHA256_Algorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ecdsa_with_SHA384_Algorithm : ALGORITHM
	{
		public ecdsa_with_SHA384_Algorithm()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ecdsa_with_SHA384;
		}

		public new static ecdsa_with_SHA384_Algorithm Create(Asn1F.AsnReader Reader)
		{
			ecdsa_with_SHA384_Algorithm _Result = new ecdsa_with_SHA384_Algorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecdsa_with_SHA384_Algorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecdsa_with_SHA384_Algorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ecdsa_with_SHA512_Algorithm : ALGORITHM
	{
		public ecdsa_with_SHA512_Algorithm()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.ecdsa_with_SHA512;
		}

		public new static ecdsa_with_SHA512_Algorithm Create(Asn1F.AsnReader Reader)
		{
			ecdsa_with_SHA512_Algorithm _Result = new ecdsa_with_SHA512_Algorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecdsa_with_SHA512_Algorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecdsa_with_SHA512_Algorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hmacWithSHA224 : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.8":   // hmacWithSHA224
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public hmacWithSHA224()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_hmacWithSHA224;
		}

		public new static hmacWithSHA224 Create(Asn1F.AsnReader Reader)
		{
			hmacWithSHA224 _Result = new hmacWithSHA224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hmacWithSHA224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hmacWithSHA224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hmacWithSHA256 : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.9":   // hmacWithSHA256
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public hmacWithSHA256()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_hmacWithSHA256;
		}

		public new static hmacWithSHA256 Create(Asn1F.AsnReader Reader)
		{
			hmacWithSHA256 _Result = new hmacWithSHA256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hmacWithSHA256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hmacWithSHA256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hmacWithSHA384 : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.10":   // hmacWithSHA384
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public hmacWithSHA384()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_hmacWithSHA384;
		}

		public new static hmacWithSHA384 Create(Asn1F.AsnReader Reader)
		{
			hmacWithSHA384 _Result = new hmacWithSHA384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hmacWithSHA384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hmacWithSHA384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hmacWithSHA512 : ALGORITHM
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.ALGORITHM_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.11":   // hmacWithSHA512
						return Waher.Runtime.Inventory.Grade.Ok;

					default:
						return Waher.Runtime.Inventory.Grade.NotAtAll;
				}
			}

			public override Asn1.IIdentifiableType CreateInstance(Asn1F.AsnReader Reader)
			{
				return Create(Reader);
			}
		}

		public hmacWithSHA512()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_hmacWithSHA512;
		}

		public new static hmacWithSHA512 Create(Asn1F.AsnReader Reader)
		{
			hmacWithSHA512 _Result = new hmacWithSHA512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hmacWithSHA512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hmacWithSHA512();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
