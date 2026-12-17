using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions;
using Waher.Security.PKCS.Certificates.CertificateExtensions;
using Waher.Security.PKCS.Certificates.CryptographicMessageSyntax;
using Waher.Security.PKCS.Certificates.PKCS_1;
using Waher.Security.PKCS.Certificates.PKCS5v2_1;
using Waher.Security.PKCS.Certificates.ANSI_X9_62;
using Waher.Security.PKCS.Certificates.ANSI_X9_42;
using Waher.Security.PKCS.Certificates.PKIXCMP;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-15.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_15
{
	public static partial class _DefinedValues
	{
		public static readonly System.Numerics.BigInteger pkcs15_ub_identifier = 255;
		public static readonly System.Numerics.BigInteger pkcs15_ub_reference = 255;
		public static readonly System.Numerics.BigInteger pkcs15_ub_index = 65535;
		public static readonly System.Numerics.BigInteger pkcs15_ub_label = Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_identifier;
		public static readonly System.Numerics.BigInteger pkcs15_lb_minPinLength = 4;
		public static readonly System.Numerics.BigInteger pkcs15_ub_minPinLength = 8;
		public static readonly System.Numerics.BigInteger pkcs15_ub_storedPinLength = 64;
		public static readonly System.Numerics.BigInteger pkcs15_ub_recordLength = 16383;
		public static readonly System.Numerics.BigInteger pkcs15_ub_userConsent = 15;
		public static readonly System.Numerics.BigInteger pkcs15_ub_securityConditions = 255;
		public static readonly System.Numerics.BigInteger pkcs15_ub_seInfo = 255;
		public static readonly Asn1.ObjectId pkcs15 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 15 /* pkcs_15 */);
		public static readonly Asn1.ObjectId pkcs15_mo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15, 1);
		public static readonly Asn1.ObjectId pkcs15_at = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15, 2);
		public static readonly Asn1.ObjectId pkcs15_ct = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15, 3);
		public static readonly Asn1.ObjectId pkcs15_ct_PKCS15Token = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ct, 1);
		public static readonly Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier alg_id_sha1 = new Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax._DefinedValues.sha_1, _rawparameters = Asn1.Construct.EncodeAny(System.DBNull.Value) };
		public static KEY_IDENTIFIER[] KeyIdentifiers = new KEY_IDENTIFIER[]
		{
			new issuerAndSerialNumber(),
			new issuerAndSerialNumberHash(),
			new subjectKeyId(),
			new subjectKeyHash(),
			new issuerKeyHash(),
			new issuerNameHash(),
			new subjectNameHash()
		};
		public static readonly Asn1.Construct.ISet indexInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_index);
		public static readonly Asn1.Construct.ISet lengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_index);
		public static readonly Asn1.Construct.ISet digestSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(8, 128);
		public static readonly Asn1.Construct.ISet authIdSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_identifier);
		public static readonly Asn1.Construct.ISet andSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(2, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_securityConditions);
		public static readonly Asn1.Construct.ISet orSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(2, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_securityConditions);
		public static readonly Asn1.Construct.ISet labelSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_label);
		public static readonly Asn1.Construct.ISet userConsentInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_userConsent);
		public static readonly Asn1.Construct.ISet accessControlRulesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet iDSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_identifier);
		public static readonly Asn1.Construct.ISet keyReferenceInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_reference);
		public static readonly Asn1.Construct.ISet extKeyUsageSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet applicationNameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_label);
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PrivateRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PrivateRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet referenceInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_reference);
		public static readonly Asn1.Construct.ISet versionInSet2 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PrivateECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PrivateECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet3 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PrivateDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PrivateDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet4 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PrivateDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PrivateDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet5 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PrivateKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PrivateKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PrivateKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet6 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PrivateKeys.direct_protectedSeq.versionEnum>(PrivateKeys.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PrivateKeys.direct_protectedSeq.versionEnum>(PrivateKeys.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet7 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PublicRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PublicRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicRSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet8 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PublicECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PublicECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicECKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize8 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet9 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PublicDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PublicDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicDHKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet10 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PublicDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PublicDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicDSAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize10 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet11 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PublicKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PublicKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PublicKEAKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize11 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet12 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PublicKeys.direct_protectedSeq.versionEnum>(PublicKeys.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PublicKeys.direct_protectedSeq.versionEnum>(PublicKeys.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize12 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet13 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<GenericSecretKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(GenericSecretKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<GenericSecretKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum>(GenericSecretKeyAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize13 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet14 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<SecretKeys.direct_protectedSeq.versionEnum>(SecretKeys.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<SecretKeys.direct_protectedSeq.versionEnum>(SecretKeys.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize14 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet15 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<X509CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(X509CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<X509CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(X509CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize15 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet16 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<X509AttributeCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(X509AttributeCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<X509AttributeCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(X509AttributeCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize16 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet issuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet17 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<SPKICertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(SPKICertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<SPKICertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(SPKICertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize17 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet18 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<PGPCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PGPCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<PGPCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(PGPCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize18 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet19 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<WTLSCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(WTLSCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<WTLSCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(WTLSCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize19 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet20 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<X9_68CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(X9_68CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<X9_68CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(X9_68CertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize20 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet21 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<CVCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(CVCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<CVCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum>(CVCertificateAttributes.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize21 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet22 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<Waher.Security.PKCS.Certificates.PKCS_15.Certificates.direct_protectedSeq.versionEnum>(Waher.Security.PKCS.Certificates.PKCS_15.Certificates.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<Waher.Security.PKCS.Certificates.PKCS_15.Certificates.direct_protectedSeq.versionEnum>(Waher.Security.PKCS.Certificates.PKCS_15.Certificates.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize22 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet23 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<Opaque.direct_protectedSeq.versionEnum>(Opaque.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<Opaque.direct_protectedSeq.versionEnum>(Opaque.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize23 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet24 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<ExternalIDO.direct_protectedSeq.versionEnum>(ExternalIDO.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<ExternalIDO.direct_protectedSeq.versionEnum>(ExternalIDO.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize24 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet25 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<OidDO.@valueChoice.direct_protectedSeq.versionEnum>(OidDO.@valueChoice.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<OidDO.@valueChoice.direct_protectedSeq.versionEnum>(OidDO.@valueChoice.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize25 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet26 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<DataObjects.direct_protectedSeq.versionEnum>(DataObjects.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<DataObjects.direct_protectedSeq.versionEnum>(DataObjects.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize26 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet minLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_lb_minPinLength, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_minPinLength);
		public static readonly Asn1.Construct.ISet storedLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_storedPinLength);
		public static readonly Asn1.Construct.ISet pinReferenceInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_reference);
		public static readonly Asn1.Construct.ISet padCharSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet bioReferenceInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_reference);
		public static readonly Asn1.Construct.ISet authKeyIdSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_identifier);
		public static readonly Asn1.Construct.ISet versionInSet27 = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<AuthObjects.direct_protectedSeq.versionEnum>(AuthObjects.direct_protectedSeq.versionEnum.v0), new Asn1.Construct.SingleValue<AuthObjects.direct_protectedSeq.versionEnum>(AuthObjects.direct_protectedSeq.versionEnum.v1)), new Asn1.Construct.AllValues());
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize27 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet seInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_seInfo);
		public static readonly Asn1.Construct.ISet oDFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static readonly Asn1.Construct.ISet prKDFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static readonly Asn1.Construct.ISet puKDFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static readonly Asn1.Construct.ISet sKDFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static readonly Asn1.Construct.ISet cDFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static readonly Asn1.Construct.ISet dODFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static readonly Asn1.Construct.ISet aODFRecordLengthInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_recordLength);
		public static PKCS15_ALGORITHM[] AlgorithmSet = new PKCS15_ALGORITHM[]
		{
			new pkcs15_alg_null()
		};
		public static readonly Asn1.Construct.ISet algRefInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_reference);
		public static readonly Asn1.Construct.ISet versionInSet28 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet manufacturerIDSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_label);
		public static readonly Asn1.Construct.ISet issuerIdSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_label);
		public static readonly Asn1.Construct.ISet holderIdSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_label);
		public static readonly Asn1.Construct.ISet hintSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_label);
		public static readonly Asn1.Construct.ISet keyIdSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.pkcs15_ub_identifier);
		public static readonly Asn1.Construct.ISet versionInSet29 = new Asn1.Construct.AllValues();
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] KeyDerivationAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed1()
		};
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] KeyEncryptionAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
			new unnamed1(),
			new unnamed2()
		};
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] ContentEncryptionAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed20(),
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed21(),
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed22(),
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed23(),
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed24(),
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed25(),
			new Waher.Security.PKCS.Certificates.PKCS5v2_1.unnamed26()
		};
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] MACAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
			new unnamed4()
		};
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] DigestAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
			new unnamed5()
		};
	}

	public partial class KEY_IDENTIFIER : Asn1.Construct
	{
		public System.Numerics.BigInteger id;
		public object Value;

		public KEY_IDENTIFIER()
		{
		}

		public static KEY_IDENTIFIER Create(Asn1F.AsnReader Reader)
		{
			KEY_IDENTIFIER _Result = new KEY_IDENTIFIER();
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
			this.id = ReadIntegerImplicit(Reader, 0);
			this.Value = ReadAnyExplicit(Reader, 1);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEY_IDENTIFIER _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEY_IDENTIFIER();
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
				WriteIntegerImplicit(Writer, 0, this.id);
				WriteAnyExplicit(Writer, 1, this.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEY_IDENTIFIER _Typed)) return false;
			if (this.GetType() == typeof(KEY_IDENTIFIER) && Object.GetType() != typeof(KEY_IDENTIFIER)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Value, _Typed.Value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			return _Result;
		}
	}

	public partial class CredentialIdentifier : Asn1.Construct
	{
		public System.Numerics.BigInteger idType;
		public object idValue;

		public static CredentialIdentifier Create(Asn1F.AsnReader Reader)
		{
			CredentialIdentifier _Result = new CredentialIdentifier();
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
			this.idType = ReadInteger(Reader);
			this.idValue = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CredentialIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CredentialIdentifier();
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
				WriteInteger(Writer, this.idType);
				WriteAny(Writer, this.idValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CredentialIdentifier _Typed)) return false;
			if (this.GetType() == typeof(CredentialIdentifier) && Object.GetType() != typeof(CredentialIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.idType, _Typed.idType)) return false;
			if (!AreEqual(this.idValue, _Typed.idValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.idType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.idValue);
			return _Result;
		}
	}

	public partial class issuerAndSerialNumber : KEY_IDENTIFIER
	{
		public issuerAndSerialNumber()
		{
			this.Value = default(object);
			this.id = 1;
		}

		public new static issuerAndSerialNumber Create(Asn1F.AsnReader Reader)
		{
			issuerAndSerialNumber _Result = new issuerAndSerialNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuerAndSerialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuerAndSerialNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subjectKeyId : KEY_IDENTIFIER
	{
		public subjectKeyId()
		{
			this.Value = default(byte[]);
			this.id = 2;
		}

		public new static subjectKeyId Create(Asn1F.AsnReader Reader)
		{
			subjectKeyId _Result = new subjectKeyId();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectKeyId _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectKeyId();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class issuerAndSerialNumberHash : KEY_IDENTIFIER
	{
		public issuerAndSerialNumberHash()
		{
			this.Value = default(byte[]);
			this.id = 3;
		}

		public new static issuerAndSerialNumberHash Create(Asn1F.AsnReader Reader)
		{
			issuerAndSerialNumberHash _Result = new issuerAndSerialNumberHash();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuerAndSerialNumberHash _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuerAndSerialNumberHash();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subjectKeyHash : KEY_IDENTIFIER
	{
		public subjectKeyHash()
		{
			this.Value = default(byte[]);
			this.id = 4;
		}

		public new static subjectKeyHash Create(Asn1F.AsnReader Reader)
		{
			subjectKeyHash _Result = new subjectKeyHash();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectKeyHash _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectKeyHash();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class issuerKeyHash : KEY_IDENTIFIER
	{
		public issuerKeyHash()
		{
			this.Value = default(byte[]);
			this.id = 5;
		}

		public new static issuerKeyHash Create(Asn1F.AsnReader Reader)
		{
			issuerKeyHash _Result = new issuerKeyHash();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuerKeyHash _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuerKeyHash();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class issuerNameHash : KEY_IDENTIFIER
	{
		public issuerNameHash()
		{
			this.Value = default(byte[]);
			this.id = 6;
		}

		public new static issuerNameHash Create(Asn1F.AsnReader Reader)
		{
			issuerNameHash _Result = new issuerNameHash();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuerNameHash _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuerNameHash();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subjectNameHash : KEY_IDENTIFIER
	{
		public subjectNameHash()
		{
			this.Value = default(byte[]);
			this.id = 7;
		}

		public new static subjectNameHash Create(Asn1F.AsnReader Reader)
		{
			subjectNameHash _Result = new subjectNameHash();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectNameHash _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectNameHash();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ReferencedValue : Asn1.Construct
	{
		public enum _Options
		{
			path,
			url
		}

		public _Options _choice;
		public Path path;
		public URL url;

		public static ReferencedValue Create(Asn1F.AsnReader Reader)
		{
			ReferencedValue _Result = new ReferencedValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 19: // PrintableString
				case 22: // IA5String
				case 51: // PrintableString, constructed
				case 54: // IA5String, constructed
				case 163: // CONTEXT SPECIFIC [3], constructed
					this.url = URL.Create(Reader);
					this._choice = _Options.url;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReferencedValue _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 19:
				case 22:
				case 48:
				case 51:
				case 54:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ReferencedValue();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.url:
					if (!(this.url is null))
						this.url.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ReferencedValue _Typed)) return false;
			if (this.GetType() == typeof(ReferencedValue) && Object.GetType() != typeof(ReferencedValue)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.url, _Typed.url)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.url);
			return _Result;
		}
	}

	public partial class URL : Asn1.Construct
	{
		public partial class urlChoice : Asn1.Construct
		{
			public enum _Options
			{
				printable,
				ia5
			}

			public _Options _choice;
			public string printable;
			public string ia5;

			public static urlChoice Create(Asn1F.AsnReader Reader)
			{
				urlChoice _Result = new urlChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printable = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						this._choice = _Options.printable;
						break;

					case 22: // IA5String
					case 54: // IA5String, constructed
						this.ia5 = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
						this._choice = _Options.ia5;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out urlChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 51:
					case 54:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new urlChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.printable:
						if (!(this.printable is null))
							WriteString(Writer, this.printable, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.ia5:
						if (!(this.ia5 is null))
							WriteString(Writer, this.ia5, Asn1F.UniversalTagNumber.IA5String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is urlChoice _Typed)) return false;
				if (this.GetType() == typeof(urlChoice) && Object.GetType() != typeof(urlChoice)) return Object.Equals(this);
				if (!AreEqual(this.printable, _Typed.printable)) return false;
				if (!AreEqual(this.ia5, _Typed.ia5)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.printable);
				_Result ^= _Result << 5 ^ CalcHashCode(this.ia5);
				return _Result;
			}
		}

		public partial class urlWithDigestSeq : Asn1.Construct
		{
			public string url;
			public DigestInfoWithDefault digest;

			public static urlWithDigestSeq Create(Asn1F.AsnReader Reader)
			{
				urlWithDigestSeq _Result = new urlWithDigestSeq();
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
				this.url = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
				this.digest = DigestInfoWithDefault.Create(Reader);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out urlWithDigestSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new urlWithDigestSeq();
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
					WriteString(Writer, this.url, Asn1F.UniversalTagNumber.IA5String);
					this.digest.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is urlWithDigestSeq _Typed)) return false;
				if (this.GetType() == typeof(urlWithDigestSeq) && Object.GetType() != typeof(urlWithDigestSeq)) return Object.Equals(this);
				if (!AreEqual(this.url, _Typed.url)) return false;
				if (!AreEqual(this.digest, _Typed.digest)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.url);
				_Result ^= _Result << 5 ^ CalcHashCode(this.digest);
				return _Result;
			}
		}

		public enum _Options
		{
			url,
			urlWithDigest
		}

		public _Options _choice;
		public urlChoice url;
		public urlWithDigestSeq urlWithDigest;

		public static URL Create(Asn1F.AsnReader Reader)
		{
			URL _Result = new URL();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 19: // PrintableString
				case 22: // IA5String
				case 51: // PrintableString, constructed
				case 54: // IA5String, constructed
					this.url = urlChoice.Create(Reader);
					this._choice = _Options.url;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.urlWithDigest = ReadConstructImplicit<urlWithDigestSeq>(Reader, 3);
					this._choice = _Options.urlWithDigest;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out URL _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 19:
				case 22:
				case 51:
				case 54:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new URL();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.url:
					if (!(this.url is null))
						this.url.Write(Writer);
					break;

				case _Options.urlWithDigest:
					if (!(this.urlWithDigest is null))
						WriteConstructImplicit(Writer, 3, this.urlWithDigest);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is URL _Typed)) return false;
			if (this.GetType() == typeof(URL) && Object.GetType() != typeof(URL)) return Object.Equals(this);
			if (!AreEqual(this.url, _Typed.url)) return false;
			if (!AreEqual(this.urlWithDigest, _Typed.urlWithDigest)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.url);
			_Result ^= _Result << 5 ^ CalcHashCode(this.urlWithDigest);
			return _Result;
		}
	}

	public partial class DigestInfoWithDefault : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier digestAlg = Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.alg_id_sha1;
		public byte[] digest;

		public static DigestInfoWithDefault Create(Asn1F.AsnReader Reader)
		{
			DigestInfoWithDefault _Result = new DigestInfoWithDefault();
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
			Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.TryCreate(Reader, out this.digestAlg);
			this.digest = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.digest, _DefinedValues.digestSize)))
				throw new Asn1F.AsnContentException("digest out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DigestInfoWithDefault _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DigestInfoWithDefault();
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
				if (!(this.digestAlg is null) && !AreEqual(this.digestAlg, Waher.Security.PKCS.Certificates.PKCS_15._DefinedValues.alg_id_sha1))
					this.digestAlg.Write(Writer);
				if (!(Asn1.Construct.CheckSize(this.digest, _DefinedValues.digestSize)))
					throw new Asn1F.AsnContentException("digest out of bounds.");
				WriteOctetString(Writer, this.digest);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DigestInfoWithDefault _Typed)) return false;
			if (this.GetType() == typeof(DigestInfoWithDefault) && Object.GetType() != typeof(DigestInfoWithDefault)) return Object.Equals(this);
			if (!AreEqual(this.digestAlg, _Typed.digestAlg)) return false;
			if (!AreEqual(this.digest, _Typed.digest)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digest);
			return _Result;
		}
	}

	public partial class Path : Asn1.Construct
	{
		public byte[] path;
		public System.Numerics.BigInteger? index;
		public System.Numerics.BigInteger? length;

		public static Path Create(Asn1F.AsnReader Reader)
		{
			Path _Result = new Path();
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
			this.path = ReadOctetString(Reader);
			TryReadInteger(Reader, this.index, out this.index);
			if (!(this.index is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.index, _DefinedValues.indexInSet)))
					throw new Asn1F.AsnContentException("index out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 0, this.length, out this.length);
			if (!(this.length is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.length, _DefinedValues.lengthInSet)))
					throw new Asn1F.AsnContentException("length out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Path _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Path();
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
				WriteOctetString(Writer, this.path);
				if (!(this.index is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.index, _DefinedValues.indexInSet)))
						throw new Asn1F.AsnContentException("index out of bounds.");
				}
				if (this.index.HasValue)
					WriteInteger(Writer, this.index.Value);
				if (!(this.length is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.length, _DefinedValues.lengthInSet)))
						throw new Asn1F.AsnContentException("length out of bounds.");
				}
				if (this.length.HasValue)
					WriteIntegerImplicit(Writer, 0, this.length.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Path _Typed)) return false;
			if (this.GetType() == typeof(Path) && Object.GetType() != typeof(Path)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.index, _Typed.index)) return false;
			if (!AreEqual(this.length, _Typed.length)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.index);
			_Result ^= _Result << 5 ^ CalcHashCode(this.length);
			return _Result;
		}
	}

	public partial class CommonObjectAttributes : Asn1.Construct
	{
		public string label;
		public CommonObjectFlags? flags;
		public byte[] authId;
		public System.Numerics.BigInteger? userConsent;
		public AccessControlRule[] accessControlRules;

		public static CommonObjectAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonObjectAttributes _Result = new CommonObjectAttributes();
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
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.label, out this.label);
			if (!(this.label is null))
			{
				if (!(Asn1.Construct.CheckSize(this.label, _DefinedValues.labelSize)))
					throw new Asn1F.AsnContentException("label out of bounds.");
			}
			TryReadEnumeration<CommonObjectFlags>(Reader, Asn1F.UniversalTagNumber.BitString, this.flags, out this.flags);
			TryReadOctetString(Reader, this.authId, out this.authId);
			if (!(this.authId is null))
			{
				if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
					throw new Asn1F.AsnContentException("authId out of bounds.");
			}
			TryReadInteger(Reader, this.userConsent, out this.userConsent);
			if (!(this.userConsent is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.userConsent, _DefinedValues.userConsentInSet)))
					throw new Asn1F.AsnContentException("userConsent out of bounds.");
			}
			TryReadSequenceOf<AccessControlRule>(Reader, (Asn1F.AsnReader _Reader1, out AccessControlRule _Item1) => AccessControlRule.TryCreate(_Reader1, out _Item1), this.accessControlRules, out this.accessControlRules);
			if (!(this.accessControlRules is null))
			{
				if (!(Asn1.Construct.CheckSize(this.accessControlRules, _DefinedValues.accessControlRulesSize)))
					throw new Asn1F.AsnContentException("accessControlRules out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonObjectAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonObjectAttributes();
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
				if (!(this.label is null))
				{
					if (!(Asn1.Construct.CheckSize(this.label, _DefinedValues.labelSize)))
						throw new Asn1F.AsnContentException("label out of bounds.");
				}
				if (!(this.label is null))
					WriteString(Writer, this.label, Asn1F.UniversalTagNumber.UTF8String);
				if (this.flags.HasValue)
					WriteBitString(Writer, this.flags.Value);
				if (!(this.authId is null))
				{
					if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
						throw new Asn1F.AsnContentException("authId out of bounds.");
				}
				if (!(this.authId is null))
					WriteOctetString(Writer, this.authId);
				if (!(this.userConsent is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.userConsent, _DefinedValues.userConsentInSet)))
						throw new Asn1F.AsnContentException("userConsent out of bounds.");
				}
				if (this.userConsent.HasValue)
					WriteInteger(Writer, this.userConsent.Value);
				if (!(this.accessControlRules is null))
				{
					if (!(Asn1.Construct.CheckSize(this.accessControlRules, _DefinedValues.accessControlRulesSize)))
						throw new Asn1F.AsnContentException("accessControlRules out of bounds.");
				}
				if (!(this.accessControlRules is null))
					WriteArray(Writer, this.accessControlRules, (Asn1F.AsnWriter _Writer1, AccessControlRule _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonObjectAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonObjectAttributes) && Object.GetType() != typeof(CommonObjectAttributes)) return Object.Equals(this);
			if (!AreEqual(this.label, _Typed.label)) return false;
			if (!AreEqual(this.flags, _Typed.flags)) return false;
			if (!AreEqual(this.authId, _Typed.authId)) return false;
			if (!AreEqual(this.userConsent, _Typed.userConsent)) return false;
			if (!AreEqual(this.accessControlRules, _Typed.accessControlRules)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.label);
			_Result ^= _Result << 5 ^ CalcHashCode(this.flags);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userConsent);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessControlRules);
			return _Result;
		}
	}

	[System.Flags]
	public enum CommonObjectFlags
	{
		@private = 1,
		modifiable = 2
	}

	public partial class AccessControlRule : Asn1.Construct
	{
		public AccessMode accessMode;
		public SecurityCondition securityCondition;

		public static AccessControlRule Create(Asn1F.AsnReader Reader)
		{
			AccessControlRule _Result = new AccessControlRule();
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
			this.accessMode = ReadEnumeration<AccessMode>(Reader);
			this.securityCondition = SecurityCondition.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AccessControlRule _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AccessControlRule();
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
				WriteBitString(Writer, this.accessMode);
				this.securityCondition.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AccessControlRule _Typed)) return false;
			if (this.GetType() == typeof(AccessControlRule) && Object.GetType() != typeof(AccessControlRule)) return Object.Equals(this);
			if (!AreEqual(this.accessMode, _Typed.accessMode)) return false;
			if (!AreEqual(this.securityCondition, _Typed.securityCondition)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessMode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityCondition);
			return _Result;
		}
	}

	[System.Flags]
	public enum AccessMode
	{
		read = 1,
		update = 2,
		execute = 4
	}

	public partial class SecurityCondition : Asn1.Construct
	{
		public enum _Options
		{
			authId,
			not,
			and,
			or
		}

		public _Options _choice;
		public byte[] authId;
		public SecurityCondition not;
		public SecurityCondition[] and;
		public SecurityCondition[] or;

		public static SecurityCondition Create(Asn1F.AsnReader Reader)
		{
			SecurityCondition _Result = new SecurityCondition();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 4: // OctetString
				case 36: // OctetString, constructed
					this.authId = ReadOctetString(Reader);
					if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
						throw new Asn1F.AsnContentException("authId out of bounds.");
					this._choice = _Options.authId;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.not = ReadConstructExplicit<SecurityCondition>(Reader, 0);
					this._choice = _Options.not;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayImplicit<SecurityCondition>(Reader, 1, (Asn1F.AsnReader _Reader1, out SecurityCondition _Item1) => SecurityCondition.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.and, _DefinedValues.andSize)))
						throw new Asn1F.AsnContentException("and out of bounds.");
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayImplicit<SecurityCondition>(Reader, 2, (Asn1F.AsnReader _Reader1, out SecurityCondition _Item1) => SecurityCondition.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.or, _DefinedValues.orSize)))
						throw new Asn1F.AsnContentException("or out of bounds.");
					this._choice = _Options.or;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecurityCondition _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 4:
				case 36:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SecurityCondition();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.authId:
					if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
						throw new Asn1F.AsnContentException("authId out of bounds.");
					if (!(this.authId is null))
						WriteOctetString(Writer, this.authId);
					break;

				case _Options.not:
					if (!(this.not is null))
						WriteConstructExplicit(Writer, 0, this.not);
					break;

				case _Options.and:
					if (!(Asn1.Construct.CheckSize(this.and, _DefinedValues.andSize)))
						throw new Asn1F.AsnContentException("and out of bounds.");
					if (!(this.and is null))
						WriteArrayImplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, SecurityCondition _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(Asn1.Construct.CheckSize(this.or, _DefinedValues.orSize)))
						throw new Asn1F.AsnContentException("or out of bounds.");
					if (!(this.or is null))
						WriteArrayImplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, SecurityCondition _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecurityCondition _Typed)) return false;
			if (this.GetType() == typeof(SecurityCondition) && Object.GetType() != typeof(SecurityCondition)) return Object.Equals(this);
			if (!AreEqual(this.authId, _Typed.authId)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.authId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			return _Result;
		}
	}

	public partial class CommonKeyAttributes : Asn1.Construct
	{
		public byte[] iD;
		public KeyUsageFlags usage;
		public bool? native = true;
		public KeyAccessFlags? accessFlags;
		public System.Numerics.BigInteger? keyReference;
		public System.DateTimeOffset? startDate;
		public System.DateTimeOffset? endDate;

		public static CommonKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonKeyAttributes _Result = new CommonKeyAttributes();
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
			this.iD = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.iD, _DefinedValues.iDSize)))
				throw new Asn1F.AsnContentException("iD out of bounds.");
			this.usage = ReadEnumeration<KeyUsageFlags>(Reader);
			TryReadBoolean(Reader, this.native, out this.native);
			TryReadEnumeration<KeyAccessFlags>(Reader, Asn1F.UniversalTagNumber.BitString, this.accessFlags, out this.accessFlags);
			TryReadInteger(Reader, this.keyReference, out this.keyReference);
			if (!(this.keyReference is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.keyReference, _DefinedValues.keyReferenceInSet)))
					throw new Asn1F.AsnContentException("keyReference out of bounds.");
			}
			TryReadGeneralizedTime(Reader, this.startDate, out this.startDate);
			TryReadGeneralizedTimeImplicit(Reader, 0, this.endDate, out this.endDate);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonKeyAttributes();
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
				if (!(Asn1.Construct.CheckSize(this.iD, _DefinedValues.iDSize)))
					throw new Asn1F.AsnContentException("iD out of bounds.");
				WriteOctetString(Writer, this.iD);
				WriteBitString(Writer, this.usage);
				if (this.native.HasValue && !this.native.Value.Equals(true))
					WriteBoolean(Writer, this.native.Value);
				if (this.accessFlags.HasValue)
					WriteBitString(Writer, this.accessFlags.Value);
				if (!(this.keyReference is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.keyReference, _DefinedValues.keyReferenceInSet)))
						throw new Asn1F.AsnContentException("keyReference out of bounds.");
				}
				if (this.keyReference.HasValue)
					WriteInteger(Writer, this.keyReference.Value);
				if (this.startDate.HasValue)
					WriteGeneralizedTime(Writer, this.startDate.Value);
				if (this.endDate.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 0, this.endDate.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonKeyAttributes) && Object.GetType() != typeof(CommonKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.iD, _Typed.iD)) return false;
			if (!AreEqual(this.usage, _Typed.usage)) return false;
			if (!AreEqual(this.native, _Typed.native)) return false;
			if (!AreEqual(this.accessFlags, _Typed.accessFlags)) return false;
			if (!AreEqual(this.keyReference, _Typed.keyReference)) return false;
			if (!AreEqual(this.startDate, _Typed.startDate)) return false;
			if (!AreEqual(this.endDate, _Typed.endDate)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.iD);
			_Result ^= _Result << 5 ^ CalcHashCode(this.usage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.native);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessFlags);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyReference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.startDate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.endDate);
			return _Result;
		}
	}

	[System.Flags]
	public enum KeyUsageFlags
	{
		encrypt = 1,
		decrypt = 2,
		sign = 4,
		signRecover = 8,
		wrap = 16,
		unwrap = 32,
		verify = 64,
		verifyRecover = 128,
		derive = 256,
		nonRepudiation = 512
	}

	[System.Flags]
	public enum KeyAccessFlags
	{
		sensitive = 1,
		extractable = 2,
		alwaysSensitive = 4,
		neverExtractable = 8,
		local = 16
	}

	public partial class CommonPrivateKeyAttributes : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Name subjectName;
		public CredentialIdentifier[] keyIdentifiers;

		public static CommonPrivateKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonPrivateKeyAttributes _Result = new CommonPrivateKeyAttributes();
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
			Waher.Security.PKCS.Certificates.UsefulDefinitions.Name.TryCreate(Reader, out this.subjectName);
			TryReadArrayImplicit<CredentialIdentifier>(Reader, 0, (Asn1F.AsnReader _Reader1, out CredentialIdentifier _Item1) => CredentialIdentifier.TryCreate(_Reader1, out _Item1), this.keyIdentifiers, out this.keyIdentifiers);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonPrivateKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonPrivateKeyAttributes();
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
				if (!(this.subjectName is null))
					this.subjectName.Write(Writer);
				if (!(this.keyIdentifiers is null))
					WriteArrayImplicit(Writer, 0, this.keyIdentifiers, (Asn1F.AsnWriter _Writer1, CredentialIdentifier _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonPrivateKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonPrivateKeyAttributes) && Object.GetType() != typeof(CommonPrivateKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.subjectName, _Typed.subjectName)) return false;
			if (!AreEqual(this.keyIdentifiers, _Typed.keyIdentifiers)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyIdentifiers);
			return _Result;
		}
	}

	public partial class CommonPublicKeyAttributes : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Name subjectName;
		public Usage trustedUsage;

		public static CommonPublicKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonPublicKeyAttributes _Result = new CommonPublicKeyAttributes();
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
			Waher.Security.PKCS.Certificates.UsefulDefinitions.Name.TryCreate(Reader, out this.subjectName);
			TryReadConstructImplicit<Usage>(Reader, 0, this.trustedUsage, out this.trustedUsage);
			if (!(this.trustedUsage is null))
			{
				if (!((!(this.trustedUsage.keyUsage is null)) || (!(this.trustedUsage.extKeyUsage is null))))
					throw new Asn1F.AsnContentException("trustedUsage out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonPublicKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonPublicKeyAttributes();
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
				if (!(this.subjectName is null))
					this.subjectName.Write(Writer);
				if (!(this.trustedUsage is null))
				{
					if (!((!(this.trustedUsage.keyUsage is null)) || (!(this.trustedUsage.extKeyUsage is null))))
						throw new Asn1F.AsnContentException("trustedUsage out of bounds.");
				}
				if (!(this.trustedUsage is null))
					WriteConstructImplicit(Writer, 0, this.trustedUsage);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonPublicKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonPublicKeyAttributes) && Object.GetType() != typeof(CommonPublicKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.subjectName, _Typed.subjectName)) return false;
			if (!AreEqual(this.trustedUsage, _Typed.trustedUsage)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.trustedUsage);
			return _Result;
		}
	}

	public partial class CommonSecretKeyAttributes : Asn1.Construct
	{
		public System.Numerics.BigInteger? keyLen;

		public static CommonSecretKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonSecretKeyAttributes _Result = new CommonSecretKeyAttributes();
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
			TryReadInteger(Reader, this.keyLen, out this.keyLen);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonSecretKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonSecretKeyAttributes();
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
				if (this.keyLen.HasValue)
					WriteInteger(Writer, this.keyLen.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonSecretKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonSecretKeyAttributes) && Object.GetType() != typeof(CommonSecretKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.keyLen, _Typed.keyLen)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyLen);
			return _Result;
		}
	}

	public partial class CommonCertificateAttributes : Asn1.Construct
	{
		public byte[] iD;
		public bool? authority = false;
		public CredentialIdentifier identifier;
		public OOBCertHash certHash;
		public Usage trustedUsage;
		public CredentialIdentifier[] identifiers;
		public bool? implicitTrust = false;

		public static CommonCertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonCertificateAttributes _Result = new CommonCertificateAttributes();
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
			this.iD = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.iD, _DefinedValues.iDSize)))
				throw new Asn1F.AsnContentException("iD out of bounds.");
			TryReadBoolean(Reader, this.authority, out this.authority);
			CredentialIdentifier.TryCreate(Reader, out this.identifier);
			TryReadConstructImplicit<OOBCertHash>(Reader, 0, this.certHash, out this.certHash);
			TryReadConstructImplicit<Usage>(Reader, 1, this.trustedUsage, out this.trustedUsage);
			if (!(this.trustedUsage is null))
			{
				if (!((!(this.trustedUsage.keyUsage is null)) || (!(this.trustedUsage.extKeyUsage is null))))
					throw new Asn1F.AsnContentException("trustedUsage out of bounds.");
			}
			TryReadArrayImplicit<CredentialIdentifier>(Reader, 2, (Asn1F.AsnReader _Reader1, out CredentialIdentifier _Item1) => CredentialIdentifier.TryCreate(_Reader1, out _Item1), this.identifiers, out this.identifiers);
			TryReadBooleanImplicit(Reader, 3, this.implicitTrust, out this.implicitTrust);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonCertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonCertificateAttributes();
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
				if (!(Asn1.Construct.CheckSize(this.iD, _DefinedValues.iDSize)))
					throw new Asn1F.AsnContentException("iD out of bounds.");
				WriteOctetString(Writer, this.iD);
				if (this.authority.HasValue && !this.authority.Value.Equals(false))
					WriteBoolean(Writer, this.authority.Value);
				if (!(this.identifier is null))
					this.identifier.Write(Writer);
				if (!(this.certHash is null))
					WriteConstructImplicit(Writer, 0, this.certHash);
				if (!(this.trustedUsage is null))
				{
					if (!((!(this.trustedUsage.keyUsage is null)) || (!(this.trustedUsage.extKeyUsage is null))))
						throw new Asn1F.AsnContentException("trustedUsage out of bounds.");
				}
				if (!(this.trustedUsage is null))
					WriteConstructImplicit(Writer, 1, this.trustedUsage);
				if (!(this.identifiers is null))
					WriteArrayImplicit(Writer, 2, this.identifiers, (Asn1F.AsnWriter _Writer1, CredentialIdentifier _Item1) => _Item1.Write(_Writer1));
				if (this.implicitTrust.HasValue && !this.implicitTrust.Value.Equals(false))
					WriteBooleanImplicit(Writer, 3, this.implicitTrust.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonCertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonCertificateAttributes) && Object.GetType() != typeof(CommonCertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.iD, _Typed.iD)) return false;
			if (!AreEqual(this.authority, _Typed.authority)) return false;
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.certHash, _Typed.certHash)) return false;
			if (!AreEqual(this.trustedUsage, _Typed.trustedUsage)) return false;
			if (!AreEqual(this.identifiers, _Typed.identifiers)) return false;
			if (!AreEqual(this.implicitTrust, _Typed.implicitTrust)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.iD);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authority);
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certHash);
			_Result ^= _Result << 5 ^ CalcHashCode(this.trustedUsage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifiers);
			_Result ^= _Result << 5 ^ CalcHashCode(this.implicitTrust);
			return _Result;
		}
	}

	public partial class Usage : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.CertificateExtensions.KeyUsage? keyUsage;
		public Asn1.ObjectId[] extKeyUsage;

		public static Usage Create(Asn1F.AsnReader Reader)
		{
			Usage _Result = new Usage();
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
			TryReadEnumeration<Waher.Security.PKCS.Certificates.CertificateExtensions.KeyUsage>(Reader, Asn1F.UniversalTagNumber.BitString, this.keyUsage, out this.keyUsage);
			TryReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.extKeyUsage, out this.extKeyUsage);
			if (!(this.extKeyUsage is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extKeyUsage, _DefinedValues.extKeyUsageSize)))
					throw new Asn1F.AsnContentException("extKeyUsage out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Usage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Usage();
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
				if (this.keyUsage.HasValue)
					WriteBitString(Writer, this.keyUsage.Value);
				if (!(this.extKeyUsage is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extKeyUsage, _DefinedValues.extKeyUsageSize)))
						throw new Asn1F.AsnContentException("extKeyUsage out of bounds.");
				}
				if (!(this.extKeyUsage is null))
					WriteArray(Writer, this.extKeyUsage, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Usage _Typed)) return false;
			if (this.GetType() == typeof(Usage) && Object.GetType() != typeof(Usage)) return Object.Equals(this);
			if (!AreEqual(this.keyUsage, _Typed.keyUsage)) return false;
			if (!AreEqual(this.extKeyUsage, _Typed.extKeyUsage)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyUsage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extKeyUsage);
			return _Result;
		}
	}

	public partial class CommonDataObjectAttributes : Asn1.Construct
	{
		public string applicationName;
		public Asn1.ObjectId applicationOID;

		public static CommonDataObjectAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonDataObjectAttributes _Result = new CommonDataObjectAttributes();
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
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.applicationName, out this.applicationName);
			if (!(this.applicationName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.applicationName, _DefinedValues.applicationNameSize)))
					throw new Asn1F.AsnContentException("applicationName out of bounds.");
			}
			TryReadObjectId(Reader, this.applicationOID, out this.applicationOID);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonDataObjectAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonDataObjectAttributes();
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
				if (!(this.applicationName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.applicationName, _DefinedValues.applicationNameSize)))
						throw new Asn1F.AsnContentException("applicationName out of bounds.");
				}
				if (!(this.applicationName is null))
					WriteString(Writer, this.applicationName, Asn1F.UniversalTagNumber.UTF8String);
				if (!(this.applicationOID is null))
					WriteObjectId(Writer, this.applicationOID);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonDataObjectAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonDataObjectAttributes) && Object.GetType() != typeof(CommonDataObjectAttributes)) return Object.Equals(this);
			if (!AreEqual(this.applicationName, _Typed.applicationName)) return false;
			if (!AreEqual(this.applicationOID, _Typed.applicationOID)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.applicationName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.applicationOID);
			return _Result;
		}
	}

	public partial class CommonAuthenticationObjectAttributes : Asn1.Construct
	{
		public byte[] authId;

		public static CommonAuthenticationObjectAttributes Create(Asn1F.AsnReader Reader)
		{
			CommonAuthenticationObjectAttributes _Result = new CommonAuthenticationObjectAttributes();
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
			this.authId = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
				throw new Asn1F.AsnContentException("authId out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonAuthenticationObjectAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonAuthenticationObjectAttributes();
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
				if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
					throw new Asn1F.AsnContentException("authId out of bounds.");
				WriteOctetString(Writer, this.authId);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonAuthenticationObjectAttributes _Typed)) return false;
			if (this.GetType() == typeof(CommonAuthenticationObjectAttributes) && Object.GetType() != typeof(CommonAuthenticationObjectAttributes)) return Object.Equals(this);
			if (!AreEqual(this.authId, _Typed.authId)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.authId);
			return _Result;
		}
	}

	public partial class PKCS15Objects : Asn1.Construct
	{
		public enum _Options
		{
			privateKeys,
			publicKeys,
			trustedPublicKeys,
			secretKeys,
			certificates,
			trustedCertificates,
			usefulCertificates,
			dataObjects,
			authObjects
		}

		public _Options _choice;
		public PrivateKeys privateKeys;
		public PublicKeys publicKeys;
		public PublicKeys trustedPublicKeys;
		public SecretKeys secretKeys;
		public Waher.Security.PKCS.Certificates.PKCS_15.Certificates certificates;
		public Waher.Security.PKCS.Certificates.PKCS_15.Certificates trustedCertificates;
		public Waher.Security.PKCS.Certificates.PKCS_15.Certificates usefulCertificates;
		public DataObjects dataObjects;
		public AuthObjects authObjects;

		public static PKCS15Objects Create(Asn1F.AsnReader Reader)
		{
			PKCS15Objects _Result = new PKCS15Objects();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.privateKeys = ReadConstructExplicit<PrivateKeys>(Reader, 0);
					this._choice = _Options.privateKeys;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.publicKeys = ReadConstructExplicit<PublicKeys>(Reader, 1);
					this._choice = _Options.publicKeys;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.trustedPublicKeys = ReadConstructExplicit<PublicKeys>(Reader, 2);
					this._choice = _Options.trustedPublicKeys;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.secretKeys = ReadConstructExplicit<SecretKeys>(Reader, 3);
					this._choice = _Options.secretKeys;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.certificates = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_15.Certificates>(Reader, 4);
					this._choice = _Options.certificates;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.trustedCertificates = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_15.Certificates>(Reader, 5);
					this._choice = _Options.trustedCertificates;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.usefulCertificates = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_15.Certificates>(Reader, 6);
					this._choice = _Options.usefulCertificates;
					break;

				case 167: // CONTEXT SPECIFIC [7], constructed
					this.dataObjects = ReadConstructExplicit<DataObjects>(Reader, 7);
					this._choice = _Options.dataObjects;
					break;

				case 168: // CONTEXT SPECIFIC [8], constructed
					this.authObjects = ReadConstructExplicit<AuthObjects>(Reader, 8);
					this._choice = _Options.authObjects;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKCS15Objects _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
				case 168:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PKCS15Objects();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.privateKeys:
					if (!(this.privateKeys is null))
						WriteConstructExplicit(Writer, 0, this.privateKeys);
					break;

				case _Options.publicKeys:
					if (!(this.publicKeys is null))
						WriteConstructExplicit(Writer, 1, this.publicKeys);
					break;

				case _Options.trustedPublicKeys:
					if (!(this.trustedPublicKeys is null))
						WriteConstructExplicit(Writer, 2, this.trustedPublicKeys);
					break;

				case _Options.secretKeys:
					if (!(this.secretKeys is null))
						WriteConstructExplicit(Writer, 3, this.secretKeys);
					break;

				case _Options.certificates:
					if (!(this.certificates is null))
						WriteConstructExplicit(Writer, 4, this.certificates);
					break;

				case _Options.trustedCertificates:
					if (!(this.trustedCertificates is null))
						WriteConstructExplicit(Writer, 5, this.trustedCertificates);
					break;

				case _Options.usefulCertificates:
					if (!(this.usefulCertificates is null))
						WriteConstructExplicit(Writer, 6, this.usefulCertificates);
					break;

				case _Options.dataObjects:
					if (!(this.dataObjects is null))
						WriteConstructExplicit(Writer, 7, this.dataObjects);
					break;

				case _Options.authObjects:
					if (!(this.authObjects is null))
						WriteConstructExplicit(Writer, 8, this.authObjects);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKCS15Objects _Typed)) return false;
			if (this.GetType() == typeof(PKCS15Objects) && Object.GetType() != typeof(PKCS15Objects)) return Object.Equals(this);
			if (!AreEqual(this.privateKeys, _Typed.privateKeys)) return false;
			if (!AreEqual(this.publicKeys, _Typed.publicKeys)) return false;
			if (!AreEqual(this.trustedPublicKeys, _Typed.trustedPublicKeys)) return false;
			if (!AreEqual(this.secretKeys, _Typed.secretKeys)) return false;
			if (!AreEqual(this.certificates, _Typed.certificates)) return false;
			if (!AreEqual(this.trustedCertificates, _Typed.trustedCertificates)) return false;
			if (!AreEqual(this.usefulCertificates, _Typed.usefulCertificates)) return false;
			if (!AreEqual(this.dataObjects, _Typed.dataObjects)) return false;
			if (!AreEqual(this.authObjects, _Typed.authObjects)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKeys);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicKeys);
			_Result ^= _Result << 5 ^ CalcHashCode(this.trustedPublicKeys);
			_Result ^= _Result << 5 ^ CalcHashCode(this.secretKeys);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.trustedCertificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.usefulCertificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dataObjects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authObjects);
			return _Result;
		}
	}

	public partial class PrivateKeys : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet6)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize6)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet6)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize6)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			path,
			objects,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public Path path;
		public PrivateKeyType[] objects;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static PrivateKeys Create(Asn1F.AsnReader Reader)
		{
			PrivateKeys _Result = new PrivateKeys();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.objects = ReadArrayImplicit<PrivateKeyType>(Reader, 0, (Asn1F.AsnReader _Reader1, out PrivateKeyType _Item1) => PrivateKeyType.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.objects;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateKeys _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PrivateKeys();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.objects:
					if (!(this.objects is null))
						WriteArrayImplicit(Writer, 0, this.objects, (Asn1F.AsnWriter _Writer1, PrivateKeyType _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateKeys _Typed)) return false;
			if (this.GetType() == typeof(PrivateKeys) && Object.GetType() != typeof(PrivateKeys)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.objects, _Typed.objects)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class SecretKeys : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet14)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize14)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet14)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize14)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			path,
			objects,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public Path path;
		public SecretKeyType[] objects;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static SecretKeys Create(Asn1F.AsnReader Reader)
		{
			SecretKeys _Result = new SecretKeys();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.objects = ReadArrayImplicit<SecretKeyType>(Reader, 0, (Asn1F.AsnReader _Reader1, out SecretKeyType _Item1) => SecretKeyType.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.objects;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecretKeys _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SecretKeys();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.objects:
					if (!(this.objects is null))
						WriteArrayImplicit(Writer, 0, this.objects, (Asn1F.AsnWriter _Writer1, SecretKeyType _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecretKeys _Typed)) return false;
			if (this.GetType() == typeof(SecretKeys) && Object.GetType() != typeof(SecretKeys)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.objects, _Typed.objects)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class PublicKeys : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet12)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize12)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet12)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize12)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			path,
			objects,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public Path path;
		public PublicKeyType[] objects;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static PublicKeys Create(Asn1F.AsnReader Reader)
		{
			PublicKeys _Result = new PublicKeys();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.objects = ReadArrayImplicit<PublicKeyType>(Reader, 0, (Asn1F.AsnReader _Reader1, out PublicKeyType _Item1) => PublicKeyType.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.objects;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicKeys _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PublicKeys();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.objects:
					if (!(this.objects is null))
						WriteArrayImplicit(Writer, 0, this.objects, (Asn1F.AsnWriter _Writer1, PublicKeyType _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicKeys _Typed)) return false;
			if (this.GetType() == typeof(PublicKeys) && Object.GetType() != typeof(PublicKeys)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.objects, _Typed.objects)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class Certificates : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet22)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize22)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet22)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize22)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			path,
			objects,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public Path path;
		public CertificateType[] objects;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static Waher.Security.PKCS.Certificates.PKCS_15.Certificates Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_15.Certificates _Result = new Waher.Security.PKCS.Certificates.PKCS_15.Certificates();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.objects = ReadArrayImplicit<CertificateType>(Reader, 0, (Asn1F.AsnReader _Reader1, out CertificateType _Item1) => CertificateType.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.objects;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_15.Certificates _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_15.Certificates();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.objects:
					if (!(this.objects is null))
						WriteArrayImplicit(Writer, 0, this.objects, (Asn1F.AsnWriter _Writer1, CertificateType _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Certificates _Typed)) return false;
			if (this.GetType() == typeof(Certificates) && Object.GetType() != typeof(Certificates)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.objects, _Typed.objects)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class DataObjects : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet26)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize26)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet26)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize26)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			path,
			objects,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public Path path;
		public DataType[] objects;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static DataObjects Create(Asn1F.AsnReader Reader)
		{
			DataObjects _Result = new DataObjects();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.objects = ReadArrayImplicit<DataType>(Reader, 0, (Asn1F.AsnReader _Reader1, out DataType _Item1) => DataType.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.objects;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DataObjects _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new DataObjects();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.objects:
					if (!(this.objects is null))
						WriteArrayImplicit(Writer, 0, this.objects, (Asn1F.AsnWriter _Writer1, DataType _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DataObjects _Typed)) return false;
			if (this.GetType() == typeof(DataObjects) && Object.GetType() != typeof(DataObjects)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.objects, _Typed.objects)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class AuthObjects : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet27)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize27)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet27)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize27)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			path,
			objects,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public Path path;
		public AuthenticationType[] objects;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static AuthObjects Create(Asn1F.AsnReader Reader)
		{
			AuthObjects _Result = new AuthObjects();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.path = Path.Create(Reader);
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					this._choice = _Options.path;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.objects = ReadArrayImplicit<AuthenticationType>(Reader, 0, (Asn1F.AsnReader _Reader1, out AuthenticationType _Item1) => AuthenticationType.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.objects;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthObjects _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new AuthObjects();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.path:
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
					if (!(this.path is null))
						this.path.Write(Writer);
					break;

				case _Options.objects:
					if (!(this.objects is null))
						WriteArrayImplicit(Writer, 0, this.objects, (Asn1F.AsnWriter _Writer1, AuthenticationType _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthObjects _Typed)) return false;
			if (this.GetType() == typeof(AuthObjects) && Object.GetType() != typeof(AuthObjects)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.objects, _Typed.objects)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objects);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class PrivateKeyType : Asn1.Construct
	{
		public partial class privateRSAKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPrivateKeyAttributes subClassAttributes;
			public PrivateRSAKeyAttributes typeAttributes;

			public static privateRSAKeySeq Create(Asn1F.AsnReader Reader)
			{
				privateRSAKeySeq _Result = new privateRSAKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPrivateKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PrivateRSAKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out privateRSAKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new privateRSAKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is privateRSAKeySeq _Typed)) return false;
				if (this.GetType() == typeof(privateRSAKeySeq) && Object.GetType() != typeof(privateRSAKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class privateECKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPrivateKeyAttributes subClassAttributes;
			public PrivateECKeyAttributes typeAttributes;

			public static privateECKeySeq Create(Asn1F.AsnReader Reader)
			{
				privateECKeySeq _Result = new privateECKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPrivateKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PrivateECKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out privateECKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new privateECKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is privateECKeySeq _Typed)) return false;
				if (this.GetType() == typeof(privateECKeySeq) && Object.GetType() != typeof(privateECKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class privateDHKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPrivateKeyAttributes subClassAttributes;
			public PrivateDHKeyAttributes typeAttributes;

			public static privateDHKeySeq Create(Asn1F.AsnReader Reader)
			{
				privateDHKeySeq _Result = new privateDHKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPrivateKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PrivateDHKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out privateDHKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new privateDHKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is privateDHKeySeq _Typed)) return false;
				if (this.GetType() == typeof(privateDHKeySeq) && Object.GetType() != typeof(privateDHKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class privateDSAKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPrivateKeyAttributes subClassAttributes;
			public PrivateDSAKeyAttributes typeAttributes;

			public static privateDSAKeySeq Create(Asn1F.AsnReader Reader)
			{
				privateDSAKeySeq _Result = new privateDSAKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPrivateKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PrivateDSAKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out privateDSAKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new privateDSAKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is privateDSAKeySeq _Typed)) return false;
				if (this.GetType() == typeof(privateDSAKeySeq) && Object.GetType() != typeof(privateDSAKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class privateKEAKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPrivateKeyAttributes subClassAttributes;
			public PrivateKEAKeyAttributes typeAttributes;

			public static privateKEAKeySeq Create(Asn1F.AsnReader Reader)
			{
				privateKEAKeySeq _Result = new privateKEAKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPrivateKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PrivateKEAKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out privateKEAKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new privateKEAKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is privateKEAKeySeq _Typed)) return false;
				if (this.GetType() == typeof(privateKEAKeySeq) && Object.GetType() != typeof(privateKEAKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public enum _Options
		{
			privateRSAKey,
			privateECKey,
			privateDHKey,
			privateDSAKey,
			privateKEAKey
		}

		public _Options _choice;
		public privateRSAKeySeq privateRSAKey;
		public privateECKeySeq privateECKey;
		public privateDHKeySeq privateDHKey;
		public privateDSAKeySeq privateDSAKey;
		public privateKEAKeySeq privateKEAKey;

		public static PrivateKeyType Create(Asn1F.AsnReader Reader)
		{
			PrivateKeyType _Result = new PrivateKeyType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.privateRSAKey = privateRSAKeySeq.Create(Reader);
					this._choice = _Options.privateRSAKey;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.privateECKey = ReadConstructImplicit<privateECKeySeq>(Reader, 0);
					this._choice = _Options.privateECKey;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.privateDHKey = ReadConstructImplicit<privateDHKeySeq>(Reader, 1);
					this._choice = _Options.privateDHKey;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.privateDSAKey = ReadConstructImplicit<privateDSAKeySeq>(Reader, 2);
					this._choice = _Options.privateDSAKey;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.privateKEAKey = ReadConstructImplicit<privateKEAKeySeq>(Reader, 3);
					this._choice = _Options.privateKEAKey;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateKeyType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PrivateKeyType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.privateRSAKey:
					if (!(this.privateRSAKey is null))
						this.privateRSAKey.Write(Writer);
					break;

				case _Options.privateECKey:
					if (!(this.privateECKey is null))
						WriteConstructImplicit(Writer, 0, this.privateECKey);
					break;

				case _Options.privateDHKey:
					if (!(this.privateDHKey is null))
						WriteConstructImplicit(Writer, 1, this.privateDHKey);
					break;

				case _Options.privateDSAKey:
					if (!(this.privateDSAKey is null))
						WriteConstructImplicit(Writer, 2, this.privateDSAKey);
					break;

				case _Options.privateKEAKey:
					if (!(this.privateKEAKey is null))
						WriteConstructImplicit(Writer, 3, this.privateKEAKey);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateKeyType _Typed)) return false;
			if (this.GetType() == typeof(PrivateKeyType) && Object.GetType() != typeof(PrivateKeyType)) return Object.Equals(this);
			if (!AreEqual(this.privateRSAKey, _Typed.privateRSAKey)) return false;
			if (!AreEqual(this.privateECKey, _Typed.privateECKey)) return false;
			if (!AreEqual(this.privateDHKey, _Typed.privateDHKey)) return false;
			if (!AreEqual(this.privateDSAKey, _Typed.privateDSAKey)) return false;
			if (!AreEqual(this.privateKEAKey, _Typed.privateKEAKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateRSAKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateECKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateDHKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateDSAKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKEAKey);
			return _Result;
		}
	}

	public partial class PrivateRSAKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public RSAPrivateKeyObject direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<RSAPrivateKeyObject>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public object parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = ReadNull(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						WriteNull(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public System.Numerics.BigInteger modulusLength;
		public keyInfoChoice keyInfo;

		public static PrivateRSAKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PrivateRSAKeyAttributes _Result = new PrivateRSAKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			this.modulusLength = ReadInteger(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateRSAKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateRSAKeyAttributes();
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
				this.@value.Write(Writer);
				WriteInteger(Writer, this.modulusLength);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateRSAKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PrivateRSAKeyAttributes) && Object.GetType() != typeof(PrivateRSAKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.modulusLength, _Typed.modulusLength)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modulusLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class RSAPrivateKeyObject : Asn1.Construct
	{
		public System.Numerics.BigInteger? modulus;
		public System.Numerics.BigInteger? publicExponent;
		public System.Numerics.BigInteger? privateExponent;
		public System.Numerics.BigInteger? prime1;
		public System.Numerics.BigInteger? prime2;
		public System.Numerics.BigInteger? exponent1;
		public System.Numerics.BigInteger? exponent2;
		public System.Numerics.BigInteger? coefficient;

		public static RSAPrivateKeyObject Create(Asn1F.AsnReader Reader)
		{
			RSAPrivateKeyObject _Result = new RSAPrivateKeyObject();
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
			TryReadIntegerImplicit(Reader, 0, this.modulus, out this.modulus);
			TryReadIntegerImplicit(Reader, 1, this.publicExponent, out this.publicExponent);
			TryReadIntegerImplicit(Reader, 2, this.privateExponent, out this.privateExponent);
			TryReadIntegerImplicit(Reader, 3, this.prime1, out this.prime1);
			TryReadIntegerImplicit(Reader, 4, this.prime2, out this.prime2);
			TryReadIntegerImplicit(Reader, 5, this.exponent1, out this.exponent1);
			TryReadIntegerImplicit(Reader, 6, this.exponent2, out this.exponent2);
			TryReadIntegerImplicit(Reader, 7, this.coefficient, out this.coefficient);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RSAPrivateKeyObject _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RSAPrivateKeyObject();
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
				if (this.modulus.HasValue)
					WriteIntegerImplicit(Writer, 0, this.modulus.Value);
				if (this.publicExponent.HasValue)
					WriteIntegerImplicit(Writer, 1, this.publicExponent.Value);
				if (this.privateExponent.HasValue)
					WriteIntegerImplicit(Writer, 2, this.privateExponent.Value);
				if (this.prime1.HasValue)
					WriteIntegerImplicit(Writer, 3, this.prime1.Value);
				if (this.prime2.HasValue)
					WriteIntegerImplicit(Writer, 4, this.prime2.Value);
				if (this.exponent1.HasValue)
					WriteIntegerImplicit(Writer, 5, this.exponent1.Value);
				if (this.exponent2.HasValue)
					WriteIntegerImplicit(Writer, 6, this.exponent2.Value);
				if (this.coefficient.HasValue)
					WriteIntegerImplicit(Writer, 7, this.coefficient.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSAPrivateKeyObject _Typed)) return false;
			if (this.GetType() == typeof(RSAPrivateKeyObject) && Object.GetType() != typeof(RSAPrivateKeyObject)) return Object.Equals(this);
			if (!AreEqual(this.modulus, _Typed.modulus)) return false;
			if (!AreEqual(this.publicExponent, _Typed.publicExponent)) return false;
			if (!AreEqual(this.privateExponent, _Typed.privateExponent)) return false;
			if (!AreEqual(this.prime1, _Typed.prime1)) return false;
			if (!AreEqual(this.prime2, _Typed.prime2)) return false;
			if (!AreEqual(this.exponent1, _Typed.exponent1)) return false;
			if (!AreEqual(this.exponent2, _Typed.exponent2)) return false;
			if (!AreEqual(this.coefficient, _Typed.coefficient)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.modulus);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicExponent);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateExponent);
			_Result ^= _Result << 5 ^ CalcHashCode(this.prime1);
			_Result ^= _Result << 5 ^ CalcHashCode(this.prime2);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exponent1);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exponent2);
			_Result ^= _Result << 5 ^ CalcHashCode(this.coefficient);
			return _Result;
		}
	}

	public partial class PrivateECKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet2)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize2)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet2)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize2)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public System.Numerics.BigInteger? direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadIntegerExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (this.direct.HasValue)
							WriteIntegerExplicit(Writer, 0, this.direct.Value);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Parameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Parameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PrivateECKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PrivateECKeyAttributes _Result = new PrivateECKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateECKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateECKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateECKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PrivateECKeyAttributes) && Object.GetType() != typeof(PrivateECKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class PrivateDHKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet3)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize3)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet3)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize3)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public System.Numerics.BigInteger? direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadIntegerExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (this.direct.HasValue)
							WriteIntegerExplicit(Writer, 0, this.direct.Value);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PrivateDHKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PrivateDHKeyAttributes _Result = new PrivateDHKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateDHKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateDHKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateDHKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PrivateDHKeyAttributes) && Object.GetType() != typeof(PrivateDHKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class PrivateDSAKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet4)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize4)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet4)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize4)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public System.Numerics.BigInteger? direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadIntegerExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (this.direct.HasValue)
							WriteIntegerExplicit(Writer, 0, this.direct.Value);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PrivateDSAKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PrivateDSAKeyAttributes _Result = new PrivateDSAKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateDSAKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateDSAKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateDSAKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PrivateDSAKeyAttributes) && Object.GetType() != typeof(PrivateDSAKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class PrivateKEAKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet5)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize5)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet5)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize5)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public System.Numerics.BigInteger? direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadIntegerExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (this.direct.HasValue)
							WriteIntegerExplicit(Writer, 0, this.direct.Value);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PrivateKEAKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PrivateKEAKeyAttributes _Result = new PrivateKEAKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateKEAKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateKEAKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateKEAKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PrivateKEAKeyAttributes) && Object.GetType() != typeof(PrivateKEAKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class PublicKeyType : Asn1.Construct
	{
		public partial class publicRSAKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPublicKeyAttributes subClassAttributes;
			public PublicRSAKeyAttributes typeAttributes;

			public static publicRSAKeySeq Create(Asn1F.AsnReader Reader)
			{
				publicRSAKeySeq _Result = new publicRSAKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPublicKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PublicRSAKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out publicRSAKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new publicRSAKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is publicRSAKeySeq _Typed)) return false;
				if (this.GetType() == typeof(publicRSAKeySeq) && Object.GetType() != typeof(publicRSAKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class publicECKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPublicKeyAttributes subClassAttributes;
			public PublicECKeyAttributes typeAttributes;

			public static publicECKeySeq Create(Asn1F.AsnReader Reader)
			{
				publicECKeySeq _Result = new publicECKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPublicKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PublicECKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out publicECKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new publicECKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is publicECKeySeq _Typed)) return false;
				if (this.GetType() == typeof(publicECKeySeq) && Object.GetType() != typeof(publicECKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class publicDHKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPublicKeyAttributes subClassAttributes;
			public PublicDHKeyAttributes typeAttributes;

			public static publicDHKeySeq Create(Asn1F.AsnReader Reader)
			{
				publicDHKeySeq _Result = new publicDHKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPublicKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PublicDHKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out publicDHKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new publicDHKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is publicDHKeySeq _Typed)) return false;
				if (this.GetType() == typeof(publicDHKeySeq) && Object.GetType() != typeof(publicDHKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class publicDSAKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPublicKeyAttributes subClassAttributes;
			public PublicDSAKeyAttributes typeAttributes;

			public static publicDSAKeySeq Create(Asn1F.AsnReader Reader)
			{
				publicDSAKeySeq _Result = new publicDSAKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPublicKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PublicDSAKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out publicDSAKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new publicDSAKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is publicDSAKeySeq _Typed)) return false;
				if (this.GetType() == typeof(publicDSAKeySeq) && Object.GetType() != typeof(publicDSAKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class publicKEAKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonPublicKeyAttributes subClassAttributes;
			public PublicKEAKeyAttributes typeAttributes;

			public static publicKEAKeySeq Create(Asn1F.AsnReader Reader)
			{
				publicKEAKeySeq _Result = new publicKEAKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonPublicKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PublicKEAKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out publicKEAKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new publicKEAKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is publicKEAKeySeq _Typed)) return false;
				if (this.GetType() == typeof(publicKEAKeySeq) && Object.GetType() != typeof(publicKEAKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public enum _Options
		{
			publicRSAKey,
			publicECKey,
			publicDHKey,
			publicDSAKey,
			publicKEAKey
		}

		public _Options _choice;
		public publicRSAKeySeq publicRSAKey;
		public publicECKeySeq publicECKey;
		public publicDHKeySeq publicDHKey;
		public publicDSAKeySeq publicDSAKey;
		public publicKEAKeySeq publicKEAKey;

		public static PublicKeyType Create(Asn1F.AsnReader Reader)
		{
			PublicKeyType _Result = new PublicKeyType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.publicRSAKey = publicRSAKeySeq.Create(Reader);
					this._choice = _Options.publicRSAKey;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.publicECKey = ReadConstructImplicit<publicECKeySeq>(Reader, 0);
					this._choice = _Options.publicECKey;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.publicDHKey = ReadConstructImplicit<publicDHKeySeq>(Reader, 1);
					this._choice = _Options.publicDHKey;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.publicDSAKey = ReadConstructImplicit<publicDSAKeySeq>(Reader, 2);
					this._choice = _Options.publicDSAKey;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.publicKEAKey = ReadConstructImplicit<publicKEAKeySeq>(Reader, 3);
					this._choice = _Options.publicKEAKey;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicKeyType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PublicKeyType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.publicRSAKey:
					if (!(this.publicRSAKey is null))
						this.publicRSAKey.Write(Writer);
					break;

				case _Options.publicECKey:
					if (!(this.publicECKey is null))
						WriteConstructImplicit(Writer, 0, this.publicECKey);
					break;

				case _Options.publicDHKey:
					if (!(this.publicDHKey is null))
						WriteConstructImplicit(Writer, 1, this.publicDHKey);
					break;

				case _Options.publicDSAKey:
					if (!(this.publicDSAKey is null))
						WriteConstructImplicit(Writer, 2, this.publicDSAKey);
					break;

				case _Options.publicKEAKey:
					if (!(this.publicKEAKey is null))
						WriteConstructImplicit(Writer, 3, this.publicKEAKey);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicKeyType _Typed)) return false;
			if (this.GetType() == typeof(PublicKeyType) && Object.GetType() != typeof(PublicKeyType)) return Object.Equals(this);
			if (!AreEqual(this.publicRSAKey, _Typed.publicRSAKey)) return false;
			if (!AreEqual(this.publicECKey, _Typed.publicECKey)) return false;
			if (!AreEqual(this.publicDHKey, _Typed.publicDHKey)) return false;
			if (!AreEqual(this.publicDSAKey, _Typed.publicDSAKey)) return false;
			if (!AreEqual(this.publicKEAKey, _Typed.publicKEAKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicRSAKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicECKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicDHKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicDSAKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicKEAKey);
			return _Result;
		}
	}

	public partial class PublicRSAKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet7)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize7)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet7)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize7)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public RSAPublicKeyChoice direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<RSAPublicKeyChoice>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public object parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = ReadNull(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						WriteNull(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public System.Numerics.BigInteger modulusLength;
		public keyInfoChoice keyInfo;

		public static PublicRSAKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PublicRSAKeyAttributes _Result = new PublicRSAKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			this.modulusLength = ReadInteger(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicRSAKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PublicRSAKeyAttributes();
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
				this.@value.Write(Writer);
				WriteInteger(Writer, this.modulusLength);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicRSAKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PublicRSAKeyAttributes) && Object.GetType() != typeof(PublicRSAKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.modulusLength, _Typed.modulusLength)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modulusLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class RSAPublicKeyChoice : Asn1.Construct
	{
		public enum _Options
		{
			raw,
			spki
		}

		public _Options _choice;
		public RSAPublicKey raw;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo spki;

		public static RSAPublicKeyChoice Create(Asn1F.AsnReader Reader)
		{
			RSAPublicKeyChoice _Result = new RSAPublicKeyChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.raw = RSAPublicKey.Create(Reader);
					this._choice = _Options.raw;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.spki = ReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo>(Reader, 1);
					this._choice = _Options.spki;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RSAPublicKeyChoice _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new RSAPublicKeyChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.raw:
					if (!(this.raw is null))
						this.raw.Write(Writer);
					break;

				case _Options.spki:
					if (!(this.spki is null))
						WriteConstructImplicit(Writer, 1, this.spki);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSAPublicKeyChoice _Typed)) return false;
			if (this.GetType() == typeof(RSAPublicKeyChoice) && Object.GetType() != typeof(RSAPublicKeyChoice)) return Object.Equals(this);
			if (!AreEqual(this.raw, _Typed.raw)) return false;
			if (!AreEqual(this.spki, _Typed.spki)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.raw);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spki);
			return _Result;
		}
	}

	public partial class PublicECKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet8)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize8)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet8)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize8)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public ECPublicKeyChoice direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<ECPublicKeyChoice>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Parameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Parameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PublicECKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PublicECKeyAttributes _Result = new PublicECKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicECKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PublicECKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicECKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PublicECKeyAttributes) && Object.GetType() != typeof(PublicECKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class ECPublicKeyChoice : Asn1.Construct
	{
		public enum _Options
		{
			raw,
			spki
		}

		public _Options _choice;
		public byte[] raw;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo spki;

		public static ECPublicKeyChoice Create(Asn1F.AsnReader Reader)
		{
			ECPublicKeyChoice _Result = new ECPublicKeyChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 4: // OctetString
				case 36: // OctetString, constructed
					this.raw = ReadOctetString(Reader);
					this._choice = _Options.raw;
					break;

				case 48: // SequenceOf, constructed
					this.spki = Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo.Create(Reader);
					this._choice = _Options.spki;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ECPublicKeyChoice _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 4:
				case 36:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ECPublicKeyChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.raw:
					if (!(this.raw is null))
						WriteOctetString(Writer, this.raw);
					break;

				case _Options.spki:
					if (!(this.spki is null))
						this.spki.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ECPublicKeyChoice _Typed)) return false;
			if (this.GetType() == typeof(ECPublicKeyChoice) && Object.GetType() != typeof(ECPublicKeyChoice)) return Object.Equals(this);
			if (!AreEqual(this.raw, _Typed.raw)) return false;
			if (!AreEqual(this.spki, _Typed.spki)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.raw);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spki);
			return _Result;
		}
	}

	public partial class PublicDHKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet9)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize9)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet9)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize9)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public DHPublicKeyChoice direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<DHPublicKeyChoice>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PublicDHKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PublicDHKeyAttributes _Result = new PublicDHKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicDHKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PublicDHKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicDHKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PublicDHKeyAttributes) && Object.GetType() != typeof(PublicDHKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class DHPublicKeyChoice : Asn1.Construct
	{
		public enum _Options
		{
			raw,
			spki
		}

		public _Options _choice;
		public System.Numerics.BigInteger? raw;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo spki;

		public static DHPublicKeyChoice Create(Asn1F.AsnReader Reader)
		{
			DHPublicKeyChoice _Result = new DHPublicKeyChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 2: // Integer
					this.raw = ReadInteger(Reader);
					this._choice = _Options.raw;
					break;

				case 48: // SequenceOf, constructed
					this.spki = Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo.Create(Reader);
					this._choice = _Options.spki;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DHPublicKeyChoice _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 2:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new DHPublicKeyChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.raw:
					if (this.raw.HasValue)
						WriteInteger(Writer, this.raw.Value);
					break;

				case _Options.spki:
					if (!(this.spki is null))
						this.spki.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DHPublicKeyChoice _Typed)) return false;
			if (this.GetType() == typeof(DHPublicKeyChoice) && Object.GetType() != typeof(DHPublicKeyChoice)) return Object.Equals(this);
			if (!AreEqual(this.raw, _Typed.raw)) return false;
			if (!AreEqual(this.spki, _Typed.spki)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.raw);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spki);
			return _Result;
		}
	}

	public partial class PublicDSAKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet10)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize10)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet10)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize10)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public DSAPublicKeyChoice direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<DSAPublicKeyChoice>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PublicDSAKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PublicDSAKeyAttributes _Result = new PublicDSAKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicDSAKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PublicDSAKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicDSAKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PublicDSAKeyAttributes) && Object.GetType() != typeof(PublicDSAKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class DSAPublicKeyChoice : Asn1.Construct
	{
		public enum _Options
		{
			raw,
			spki
		}

		public _Options _choice;
		public System.Numerics.BigInteger? raw;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo spki;

		public static DSAPublicKeyChoice Create(Asn1F.AsnReader Reader)
		{
			DSAPublicKeyChoice _Result = new DSAPublicKeyChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 2: // Integer
					this.raw = ReadInteger(Reader);
					this._choice = _Options.raw;
					break;

				case 48: // SequenceOf, constructed
					this.spki = Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo.Create(Reader);
					this._choice = _Options.spki;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DSAPublicKeyChoice _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 2:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new DSAPublicKeyChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.raw:
					if (this.raw.HasValue)
						WriteInteger(Writer, this.raw.Value);
					break;

				case _Options.spki:
					if (!(this.spki is null))
						this.spki.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSAPublicKeyChoice _Typed)) return false;
			if (this.GetType() == typeof(DSAPublicKeyChoice) && Object.GetType() != typeof(DSAPublicKeyChoice)) return Object.Equals(this);
			if (!AreEqual(this.raw, _Typed.raw)) return false;
			if (!AreEqual(this.spki, _Typed.spki)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.raw);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spki);
			return _Result;
		}
	}

	public partial class PublicKEAKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet11)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize11)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet11)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize11)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public KEAPublicKeyChoice direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<KEAPublicKeyChoice>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public partial class keyInfoChoice : Asn1.Construct
		{
			public partial class paramsAndOpsSeq : Asn1.Construct
			{
				public Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters parameters;
				public Operations? supportedOperations;

				public static paramsAndOpsSeq Create(Asn1F.AsnReader Reader)
				{
					paramsAndOpsSeq _Result = new paramsAndOpsSeq();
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
					this.parameters = Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters.Create(Reader);
					TryReadEnumeration<Operations>(Reader, Asn1F.UniversalTagNumber.BitString, this.supportedOperations, out this.supportedOperations);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out paramsAndOpsSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new paramsAndOpsSeq();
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
						this.parameters.Write(Writer);
						if (this.supportedOperations.HasValue)
							WriteBitString(Writer, this.supportedOperations.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is paramsAndOpsSeq _Typed)) return false;
					if (this.GetType() == typeof(paramsAndOpsSeq) && Object.GetType() != typeof(paramsAndOpsSeq)) return Object.Equals(this);
					if (!AreEqual(this.parameters, _Typed.parameters)) return false;
					if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
					return _Result;
				}
			}

			public enum _Options
			{
				reference,
				paramsAndOps
			}

			public _Options _choice;
			public System.Numerics.BigInteger? reference;
			public paramsAndOpsSeq paramsAndOps;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.reference = ReadInteger(Reader);
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						this._choice = _Options.reference;
						break;

					case 48: // SequenceOf, constructed
						this.paramsAndOps = paramsAndOpsSeq.Create(Reader);
						this._choice = _Options.paramsAndOps;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.reference:
						if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
							throw new Asn1F.AsnContentException("reference out of bounds.");
						if (this.reference.HasValue)
							WriteInteger(Writer, this.reference.Value);
						break;

					case _Options.paramsAndOps:
						if (!(this.paramsAndOps is null))
							this.paramsAndOps.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.reference, _Typed.reference)) return false;
				if (!AreEqual(this.paramsAndOps, _Typed.paramsAndOps)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.paramsAndOps);
				return _Result;
			}
		}

		public @valueChoice @value;
		public keyInfoChoice keyInfo;

		public static PublicKEAKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			PublicKEAKeyAttributes _Result = new PublicKEAKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			keyInfoChoice.TryCreate(Reader, out this.keyInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PublicKEAKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PublicKEAKeyAttributes();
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
				this.@value.Write(Writer);
				if (!(this.keyInfo is null))
					this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PublicKEAKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(PublicKEAKeyAttributes) && Object.GetType() != typeof(PublicKEAKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class KEAPublicKeyChoice : Asn1.Construct
	{
		public enum _Options
		{
			raw,
			spki
		}

		public _Options _choice;
		public System.Numerics.BigInteger? raw;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo spki;

		public static KEAPublicKeyChoice Create(Asn1F.AsnReader Reader)
		{
			KEAPublicKeyChoice _Result = new KEAPublicKeyChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 2: // Integer
					this.raw = ReadInteger(Reader);
					this._choice = _Options.raw;
					break;

				case 48: // SequenceOf, constructed
					this.spki = Waher.Security.PKCS.Certificates.AuthenticationFramework.SubjectPublicKeyInfo.Create(Reader);
					this._choice = _Options.spki;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEAPublicKeyChoice _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 2:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new KEAPublicKeyChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.raw:
					if (this.raw.HasValue)
						WriteInteger(Writer, this.raw.Value);
					break;

				case _Options.spki:
					if (!(this.spki is null))
						this.spki.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEAPublicKeyChoice _Typed)) return false;
			if (this.GetType() == typeof(KEAPublicKeyChoice) && Object.GetType() != typeof(KEAPublicKeyChoice)) return Object.Equals(this);
			if (!AreEqual(this.raw, _Typed.raw)) return false;
			if (!AreEqual(this.spki, _Typed.spki)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.raw);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spki);
			return _Result;
		}
	}

	public partial class SecretKeyType : Asn1.Construct
	{
		public partial class genericSecretKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static genericSecretKeySeq Create(Asn1F.AsnReader Reader)
			{
				genericSecretKeySeq _Result = new genericSecretKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out genericSecretKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new genericSecretKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is genericSecretKeySeq _Typed)) return false;
				if (this.GetType() == typeof(genericSecretKeySeq) && Object.GetType() != typeof(genericSecretKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class rc2keySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static rc2keySeq Create(Asn1F.AsnReader Reader)
			{
				rc2keySeq _Result = new rc2keySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out rc2keySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new rc2keySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is rc2keySeq _Typed)) return false;
				if (this.GetType() == typeof(rc2keySeq) && Object.GetType() != typeof(rc2keySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class rc4keySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static rc4keySeq Create(Asn1F.AsnReader Reader)
			{
				rc4keySeq _Result = new rc4keySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out rc4keySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new rc4keySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is rc4keySeq _Typed)) return false;
				if (this.GetType() == typeof(rc4keySeq) && Object.GetType() != typeof(rc4keySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class desKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static desKeySeq Create(Asn1F.AsnReader Reader)
			{
				desKeySeq _Result = new desKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out desKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new desKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is desKeySeq _Typed)) return false;
				if (this.GetType() == typeof(desKeySeq) && Object.GetType() != typeof(desKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class des2KeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static des2KeySeq Create(Asn1F.AsnReader Reader)
			{
				des2KeySeq _Result = new des2KeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out des2KeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new des2KeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is des2KeySeq _Typed)) return false;
				if (this.GetType() == typeof(des2KeySeq) && Object.GetType() != typeof(des2KeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class des3KeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static des3KeySeq Create(Asn1F.AsnReader Reader)
			{
				des3KeySeq _Result = new des3KeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out des3KeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new des3KeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is des3KeySeq _Typed)) return false;
				if (this.GetType() == typeof(des3KeySeq) && Object.GetType() != typeof(des3KeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class castKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static castKeySeq Create(Asn1F.AsnReader Reader)
			{
				castKeySeq _Result = new castKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out castKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new castKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is castKeySeq _Typed)) return false;
				if (this.GetType() == typeof(castKeySeq) && Object.GetType() != typeof(castKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class cast3KeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static cast3KeySeq Create(Asn1F.AsnReader Reader)
			{
				cast3KeySeq _Result = new cast3KeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out cast3KeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new cast3KeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is cast3KeySeq _Typed)) return false;
				if (this.GetType() == typeof(cast3KeySeq) && Object.GetType() != typeof(cast3KeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class cast128KeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static cast128KeySeq Create(Asn1F.AsnReader Reader)
			{
				cast128KeySeq _Result = new cast128KeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out cast128KeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new cast128KeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is cast128KeySeq _Typed)) return false;
				if (this.GetType() == typeof(cast128KeySeq) && Object.GetType() != typeof(cast128KeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class rc5KeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static rc5KeySeq Create(Asn1F.AsnReader Reader)
			{
				rc5KeySeq _Result = new rc5KeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out rc5KeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new rc5KeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is rc5KeySeq _Typed)) return false;
				if (this.GetType() == typeof(rc5KeySeq) && Object.GetType() != typeof(rc5KeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class ideaKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static ideaKeySeq Create(Asn1F.AsnReader Reader)
			{
				ideaKeySeq _Result = new ideaKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out ideaKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new ideaKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ideaKeySeq _Typed)) return false;
				if (this.GetType() == typeof(ideaKeySeq) && Object.GetType() != typeof(ideaKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class skipjackKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static skipjackKeySeq Create(Asn1F.AsnReader Reader)
			{
				skipjackKeySeq _Result = new skipjackKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out skipjackKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new skipjackKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is skipjackKeySeq _Typed)) return false;
				if (this.GetType() == typeof(skipjackKeySeq) && Object.GetType() != typeof(skipjackKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class batonKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static batonKeySeq Create(Asn1F.AsnReader Reader)
			{
				batonKeySeq _Result = new batonKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out batonKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new batonKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is batonKeySeq _Typed)) return false;
				if (this.GetType() == typeof(batonKeySeq) && Object.GetType() != typeof(batonKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class juniperKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static juniperKeySeq Create(Asn1F.AsnReader Reader)
			{
				juniperKeySeq _Result = new juniperKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out juniperKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new juniperKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is juniperKeySeq _Typed)) return false;
				if (this.GetType() == typeof(juniperKeySeq) && Object.GetType() != typeof(juniperKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class rc6KeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static rc6KeySeq Create(Asn1F.AsnReader Reader)
			{
				rc6KeySeq _Result = new rc6KeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out rc6KeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new rc6KeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is rc6KeySeq _Typed)) return false;
				if (this.GetType() == typeof(rc6KeySeq) && Object.GetType() != typeof(rc6KeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public enum _Options
		{
			genericSecretKey,
			rc2key,
			rc4key,
			desKey,
			des2Key,
			des3Key,
			castKey,
			cast3Key,
			cast128Key,
			rc5Key,
			ideaKey,
			skipjackKey,
			batonKey,
			juniperKey,
			rc6Key,
			otherKey
		}

		public _Options _choice;
		public genericSecretKeySeq genericSecretKey;
		public rc2keySeq rc2key;
		public rc4keySeq rc4key;
		public desKeySeq desKey;
		public des2KeySeq des2Key;
		public des3KeySeq des3Key;
		public castKeySeq castKey;
		public cast3KeySeq cast3Key;
		public cast128KeySeq cast128Key;
		public rc5KeySeq rc5Key;
		public ideaKeySeq ideaKey;
		public skipjackKeySeq skipjackKey;
		public batonKeySeq batonKey;
		public juniperKeySeq juniperKey;
		public rc6KeySeq rc6Key;
		public OtherKey otherKey;

		public static SecretKeyType Create(Asn1F.AsnReader Reader)
		{
			SecretKeyType _Result = new SecretKeyType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.genericSecretKey = genericSecretKeySeq.Create(Reader);
					this._choice = _Options.genericSecretKey;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.rc2key = ReadConstructImplicit<rc2keySeq>(Reader, 0);
					this._choice = _Options.rc2key;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.rc4key = ReadConstructImplicit<rc4keySeq>(Reader, 1);
					this._choice = _Options.rc4key;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.desKey = ReadConstructImplicit<desKeySeq>(Reader, 2);
					this._choice = _Options.desKey;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.des2Key = ReadConstructImplicit<des2KeySeq>(Reader, 3);
					this._choice = _Options.des2Key;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.des3Key = ReadConstructImplicit<des3KeySeq>(Reader, 4);
					this._choice = _Options.des3Key;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.castKey = ReadConstructImplicit<castKeySeq>(Reader, 5);
					this._choice = _Options.castKey;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.cast3Key = ReadConstructImplicit<cast3KeySeq>(Reader, 6);
					this._choice = _Options.cast3Key;
					break;

				case 167: // CONTEXT SPECIFIC [7], constructed
					this.cast128Key = ReadConstructImplicit<cast128KeySeq>(Reader, 7);
					this._choice = _Options.cast128Key;
					break;

				case 168: // CONTEXT SPECIFIC [8], constructed
					this.rc5Key = ReadConstructImplicit<rc5KeySeq>(Reader, 8);
					this._choice = _Options.rc5Key;
					break;

				case 169: // CONTEXT SPECIFIC [9], constructed
					this.ideaKey = ReadConstructImplicit<ideaKeySeq>(Reader, 9);
					this._choice = _Options.ideaKey;
					break;

				case 170: // CONTEXT SPECIFIC [10], constructed
					this.skipjackKey = ReadConstructImplicit<skipjackKeySeq>(Reader, 10);
					this._choice = _Options.skipjackKey;
					break;

				case 171: // CONTEXT SPECIFIC [11], constructed
					this.batonKey = ReadConstructImplicit<batonKeySeq>(Reader, 11);
					this._choice = _Options.batonKey;
					break;

				case 172: // CONTEXT SPECIFIC [12], constructed
					this.juniperKey = ReadConstructImplicit<juniperKeySeq>(Reader, 12);
					this._choice = _Options.juniperKey;
					break;

				case 173: // CONTEXT SPECIFIC [13], constructed
					this.rc6Key = ReadConstructImplicit<rc6KeySeq>(Reader, 13);
					this._choice = _Options.rc6Key;
					break;

				case 174: // CONTEXT SPECIFIC [14], constructed
					this.otherKey = ReadConstructImplicit<OtherKey>(Reader, 14);
					this._choice = _Options.otherKey;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecretKeyType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 174:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SecretKeyType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.genericSecretKey:
					if (!(this.genericSecretKey is null))
						this.genericSecretKey.Write(Writer);
					break;

				case _Options.rc2key:
					if (!(this.rc2key is null))
						WriteConstructImplicit(Writer, 0, this.rc2key);
					break;

				case _Options.rc4key:
					if (!(this.rc4key is null))
						WriteConstructImplicit(Writer, 1, this.rc4key);
					break;

				case _Options.desKey:
					if (!(this.desKey is null))
						WriteConstructImplicit(Writer, 2, this.desKey);
					break;

				case _Options.des2Key:
					if (!(this.des2Key is null))
						WriteConstructImplicit(Writer, 3, this.des2Key);
					break;

				case _Options.des3Key:
					if (!(this.des3Key is null))
						WriteConstructImplicit(Writer, 4, this.des3Key);
					break;

				case _Options.castKey:
					if (!(this.castKey is null))
						WriteConstructImplicit(Writer, 5, this.castKey);
					break;

				case _Options.cast3Key:
					if (!(this.cast3Key is null))
						WriteConstructImplicit(Writer, 6, this.cast3Key);
					break;

				case _Options.cast128Key:
					if (!(this.cast128Key is null))
						WriteConstructImplicit(Writer, 7, this.cast128Key);
					break;

				case _Options.rc5Key:
					if (!(this.rc5Key is null))
						WriteConstructImplicit(Writer, 8, this.rc5Key);
					break;

				case _Options.ideaKey:
					if (!(this.ideaKey is null))
						WriteConstructImplicit(Writer, 9, this.ideaKey);
					break;

				case _Options.skipjackKey:
					if (!(this.skipjackKey is null))
						WriteConstructImplicit(Writer, 10, this.skipjackKey);
					break;

				case _Options.batonKey:
					if (!(this.batonKey is null))
						WriteConstructImplicit(Writer, 11, this.batonKey);
					break;

				case _Options.juniperKey:
					if (!(this.juniperKey is null))
						WriteConstructImplicit(Writer, 12, this.juniperKey);
					break;

				case _Options.rc6Key:
					if (!(this.rc6Key is null))
						WriteConstructImplicit(Writer, 13, this.rc6Key);
					break;

				case _Options.otherKey:
					if (!(this.otherKey is null))
						WriteConstructImplicit(Writer, 14, this.otherKey);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecretKeyType _Typed)) return false;
			if (this.GetType() == typeof(SecretKeyType) && Object.GetType() != typeof(SecretKeyType)) return Object.Equals(this);
			if (!AreEqual(this.genericSecretKey, _Typed.genericSecretKey)) return false;
			if (!AreEqual(this.rc2key, _Typed.rc2key)) return false;
			if (!AreEqual(this.rc4key, _Typed.rc4key)) return false;
			if (!AreEqual(this.desKey, _Typed.desKey)) return false;
			if (!AreEqual(this.des2Key, _Typed.des2Key)) return false;
			if (!AreEqual(this.des3Key, _Typed.des3Key)) return false;
			if (!AreEqual(this.castKey, _Typed.castKey)) return false;
			if (!AreEqual(this.cast3Key, _Typed.cast3Key)) return false;
			if (!AreEqual(this.cast128Key, _Typed.cast128Key)) return false;
			if (!AreEqual(this.rc5Key, _Typed.rc5Key)) return false;
			if (!AreEqual(this.ideaKey, _Typed.ideaKey)) return false;
			if (!AreEqual(this.skipjackKey, _Typed.skipjackKey)) return false;
			if (!AreEqual(this.batonKey, _Typed.batonKey)) return false;
			if (!AreEqual(this.juniperKey, _Typed.juniperKey)) return false;
			if (!AreEqual(this.rc6Key, _Typed.rc6Key)) return false;
			if (!AreEqual(this.otherKey, _Typed.otherKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.genericSecretKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rc2key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rc4key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.desKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.des2Key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.des3Key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.castKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cast3Key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cast128Key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rc5Key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ideaKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.skipjackKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.batonKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.juniperKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rc6Key);
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherKey);
			return _Result;
		}
	}

	public partial class OtherKey : Asn1.Construct
	{
		public partial class keyAttrSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonKeyAttributes classAttributes;
			public CommonSecretKeyAttributes subClassAttributes;
			public GenericSecretKeyAttributes typeAttributes;

			public static keyAttrSeq Create(Asn1F.AsnReader Reader)
			{
				keyAttrSeq _Result = new keyAttrSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonKeyAttributes.Create(Reader);
				TryReadConstructExplicit<CommonSecretKeyAttributes>(Reader, 0, this.subClassAttributes, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<GenericSecretKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyAttrSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new keyAttrSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteConstructExplicit(Writer, 0, this.subClassAttributes);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyAttrSeq _Typed)) return false;
				if (this.GetType() == typeof(keyAttrSeq) && Object.GetType() != typeof(keyAttrSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public Asn1.ObjectId keyType;
		public keyAttrSeq keyAttr;

		public static OtherKey Create(Asn1F.AsnReader Reader)
		{
			OtherKey _Result = new OtherKey();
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
			this.keyType = ReadObjectId(Reader);
			this.keyAttr = keyAttrSeq.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OtherKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OtherKey();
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
				WriteObjectId(Writer, this.keyType);
				this.keyAttr.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OtherKey _Typed)) return false;
			if (this.GetType() == typeof(OtherKey) && Object.GetType() != typeof(OtherKey)) return Object.Equals(this);
			if (!AreEqual(this.keyType, _Typed.keyType)) return false;
			if (!AreEqual(this.keyAttr, _Typed.keyAttr)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyAttr);
			return _Result;
		}
	}

	public partial class GenericSecretKeyAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet13)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize13)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet13)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize13)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public byte[] direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadOctetStringExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteOctetStringExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;

		public static GenericSecretKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			GenericSecretKeyAttributes _Result = new GenericSecretKeyAttributes();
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
			this.@value = @valueChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out GenericSecretKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new GenericSecretKeyAttributes();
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
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is GenericSecretKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(GenericSecretKeyAttributes) && Object.GetType() != typeof(GenericSecretKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class CertificateType : Asn1.Construct
	{
		public partial class x509CertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public X509CertificateAttributes typeAttributes;

			public static x509CertificateSeq Create(Asn1F.AsnReader Reader)
			{
				x509CertificateSeq _Result = new x509CertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<X509CertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out x509CertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new x509CertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is x509CertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(x509CertificateSeq) && Object.GetType() != typeof(x509CertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class x509AttributeCertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public X509AttributeCertificateAttributes typeAttributes;

			public static x509AttributeCertificateSeq Create(Asn1F.AsnReader Reader)
			{
				x509AttributeCertificateSeq _Result = new x509AttributeCertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<X509AttributeCertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out x509AttributeCertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new x509AttributeCertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is x509AttributeCertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(x509AttributeCertificateSeq) && Object.GetType() != typeof(x509AttributeCertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class spkiCertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public SPKICertificateAttributes typeAttributes;

			public static spkiCertificateSeq Create(Asn1F.AsnReader Reader)
			{
				spkiCertificateSeq _Result = new spkiCertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<SPKICertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out spkiCertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new spkiCertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is spkiCertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(spkiCertificateSeq) && Object.GetType() != typeof(spkiCertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class pgpCertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public PGPCertificateAttributes typeAttributes;

			public static pgpCertificateSeq Create(Asn1F.AsnReader Reader)
			{
				pgpCertificateSeq _Result = new pgpCertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PGPCertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out pgpCertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new pgpCertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is pgpCertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(pgpCertificateSeq) && Object.GetType() != typeof(pgpCertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class wtlsCertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public WTLSCertificateAttributes typeAttributes;

			public static wtlsCertificateSeq Create(Asn1F.AsnReader Reader)
			{
				wtlsCertificateSeq _Result = new wtlsCertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<WTLSCertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out wtlsCertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new wtlsCertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is wtlsCertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(wtlsCertificateSeq) && Object.GetType() != typeof(wtlsCertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class x9_68CertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public X9_68CertificateAttributes typeAttributes;

			public static x9_68CertificateSeq Create(Asn1F.AsnReader Reader)
			{
				x9_68CertificateSeq _Result = new x9_68CertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<X9_68CertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out x9_68CertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new x9_68CertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is x9_68CertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(x9_68CertificateSeq) && Object.GetType() != typeof(x9_68CertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class cvCertificateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonCertificateAttributes classAttributes;
			public object subClassAttributes;
			public CVCertificateAttributes typeAttributes;

			public static cvCertificateSeq Create(Asn1F.AsnReader Reader)
			{
				cvCertificateSeq _Result = new cvCertificateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonCertificateAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<CVCertificateAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out cvCertificateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new cvCertificateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is cvCertificateSeq _Typed)) return false;
				if (this.GetType() == typeof(cvCertificateSeq) && Object.GetType() != typeof(cvCertificateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public enum _Options
		{
			x509Certificate,
			x509AttributeCertificate,
			spkiCertificate,
			pgpCertificate,
			wtlsCertificate,
			x9_68Certificate,
			cvCertificate
		}

		public _Options _choice;
		public x509CertificateSeq x509Certificate;
		public x509AttributeCertificateSeq x509AttributeCertificate;
		public spkiCertificateSeq spkiCertificate;
		public pgpCertificateSeq pgpCertificate;
		public wtlsCertificateSeq wtlsCertificate;
		public x9_68CertificateSeq x9_68Certificate;
		public cvCertificateSeq cvCertificate;

		public static CertificateType Create(Asn1F.AsnReader Reader)
		{
			CertificateType _Result = new CertificateType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.x509Certificate = x509CertificateSeq.Create(Reader);
					this._choice = _Options.x509Certificate;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.x509AttributeCertificate = ReadConstructImplicit<x509AttributeCertificateSeq>(Reader, 0);
					this._choice = _Options.x509AttributeCertificate;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.spkiCertificate = ReadConstructImplicit<spkiCertificateSeq>(Reader, 1);
					this._choice = _Options.spkiCertificate;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.pgpCertificate = ReadConstructImplicit<pgpCertificateSeq>(Reader, 2);
					this._choice = _Options.pgpCertificate;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.wtlsCertificate = ReadConstructImplicit<wtlsCertificateSeq>(Reader, 3);
					this._choice = _Options.wtlsCertificate;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.x9_68Certificate = ReadConstructImplicit<x9_68CertificateSeq>(Reader, 4);
					this._choice = _Options.x9_68Certificate;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.cvCertificate = ReadConstructImplicit<cvCertificateSeq>(Reader, 5);
					this._choice = _Options.cvCertificate;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new CertificateType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.x509Certificate:
					if (!(this.x509Certificate is null))
						this.x509Certificate.Write(Writer);
					break;

				case _Options.x509AttributeCertificate:
					if (!(this.x509AttributeCertificate is null))
						WriteConstructImplicit(Writer, 0, this.x509AttributeCertificate);
					break;

				case _Options.spkiCertificate:
					if (!(this.spkiCertificate is null))
						WriteConstructImplicit(Writer, 1, this.spkiCertificate);
					break;

				case _Options.pgpCertificate:
					if (!(this.pgpCertificate is null))
						WriteConstructImplicit(Writer, 2, this.pgpCertificate);
					break;

				case _Options.wtlsCertificate:
					if (!(this.wtlsCertificate is null))
						WriteConstructImplicit(Writer, 3, this.wtlsCertificate);
					break;

				case _Options.x9_68Certificate:
					if (!(this.x9_68Certificate is null))
						WriteConstructImplicit(Writer, 4, this.x9_68Certificate);
					break;

				case _Options.cvCertificate:
					if (!(this.cvCertificate is null))
						WriteConstructImplicit(Writer, 5, this.cvCertificate);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateType _Typed)) return false;
			if (this.GetType() == typeof(CertificateType) && Object.GetType() != typeof(CertificateType)) return Object.Equals(this);
			if (!AreEqual(this.x509Certificate, _Typed.x509Certificate)) return false;
			if (!AreEqual(this.x509AttributeCertificate, _Typed.x509AttributeCertificate)) return false;
			if (!AreEqual(this.spkiCertificate, _Typed.spkiCertificate)) return false;
			if (!AreEqual(this.pgpCertificate, _Typed.pgpCertificate)) return false;
			if (!AreEqual(this.wtlsCertificate, _Typed.wtlsCertificate)) return false;
			if (!AreEqual(this.x9_68Certificate, _Typed.x9_68Certificate)) return false;
			if (!AreEqual(this.cvCertificate, _Typed.cvCertificate)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.x509Certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.x509AttributeCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spkiCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pgpCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.wtlsCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.x9_68Certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cvCertificate);
			return _Result;
		}
	}

	public partial class X509CertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet15)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize15)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet15)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize15)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.Certificate direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Certificate>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Name subject;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Name issuer;
		public System.Numerics.BigInteger? serialNumber;

		public static X509CertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			X509CertificateAttributes _Result = new X509CertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			Waher.Security.PKCS.Certificates.UsefulDefinitions.Name.TryCreate(Reader, out this.subject);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Name>(Reader, 0, this.issuer, out this.issuer);
			TryReadInteger(Reader, this.serialNumber, out this.serialNumber);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X509CertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new X509CertificateAttributes();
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
				this.@value.Write(Writer);
				if (!(this.subject is null))
					this.subject.Write(Writer);
				if (!(this.issuer is null))
					WriteConstructExplicit(Writer, 0, this.issuer);
				if (this.serialNumber.HasValue)
					WriteInteger(Writer, this.serialNumber.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X509CertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(X509CertificateAttributes) && Object.GetType() != typeof(X509CertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			return _Result;
		}
	}

	public partial class X509AttributeCertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet16)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize16)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet16)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize16)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public AttributeCertificate direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadConstructExplicit<AttributeCertificate>(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteConstructExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;
		public Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName[] issuer;
		public System.Numerics.BigInteger? serialNumber;
		public Asn1.ObjectId[] attrTypes;

		public static X509AttributeCertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			X509AttributeCertificateAttributes _Result = new X509AttributeCertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName _Item1) => Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName.TryCreate(_Reader1, out _Item1), this.issuer, out this.issuer);
			if (!(this.issuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.issuer, _DefinedValues.issuerSize)))
					throw new Asn1F.AsnContentException("issuer out of bounds.");
			}
			TryReadInteger(Reader, this.serialNumber, out this.serialNumber);
			TryReadArrayImplicit<Asn1.ObjectId>(Reader, 0, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.attrTypes, out this.attrTypes);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X509AttributeCertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new X509AttributeCertificateAttributes();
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
				this.@value.Write(Writer);
				if (!(this.issuer is null))
				{
					if (!(Asn1.Construct.CheckSize(this.issuer, _DefinedValues.issuerSize)))
						throw new Asn1F.AsnContentException("issuer out of bounds.");
				}
				if (!(this.issuer is null))
					WriteArray(Writer, this.issuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName _Item1) => _Item1.Write(_Writer1));
				if (this.serialNumber.HasValue)
					WriteInteger(Writer, this.serialNumber.Value);
				if (!(this.attrTypes is null))
					WriteArrayImplicit(Writer, 0, this.attrTypes, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X509AttributeCertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(X509AttributeCertificateAttributes) && Object.GetType() != typeof(X509AttributeCertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.attrTypes, _Typed.attrTypes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attrTypes);
			return _Result;
		}
	}

	public partial class SPKICertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet17)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize17)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet17)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize17)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public object direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteAnyExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;

		public static SPKICertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			SPKICertificateAttributes _Result = new SPKICertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKICertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKICertificateAttributes();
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
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKICertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(SPKICertificateAttributes) && Object.GetType() != typeof(SPKICertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class PGPCertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet18)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize18)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet18)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize18)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public object direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteAnyExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;

		public static PGPCertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			PGPCertificateAttributes _Result = new PGPCertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PGPCertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PGPCertificateAttributes();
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
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PGPCertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(PGPCertificateAttributes) && Object.GetType() != typeof(PGPCertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class WTLSCertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet19)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize19)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet19)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize19)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public object direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteAnyExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;

		public static WTLSCertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			WTLSCertificateAttributes _Result = new WTLSCertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out WTLSCertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new WTLSCertificateAttributes();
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
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is WTLSCertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(WTLSCertificateAttributes) && Object.GetType() != typeof(WTLSCertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class X9_68CertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet20)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize20)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet20)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize20)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public object direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteAnyExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;

		public static X9_68CertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			X9_68CertificateAttributes _Result = new X9_68CertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X9_68CertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new X9_68CertificateAttributes();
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
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X9_68CertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(X9_68CertificateAttributes) && Object.GetType() != typeof(X9_68CertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class CVCertificateAttributes : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet21)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize21)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet21)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize21)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public object direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteAnyExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public @valueChoice @value;

		public static CVCertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			CVCertificateAttributes _Result = new CVCertificateAttributes();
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
			this.@value = @valueChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CVCertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CVCertificateAttributes();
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
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CVCertificateAttributes _Typed)) return false;
			if (this.GetType() == typeof(CVCertificateAttributes) && Object.GetType() != typeof(CVCertificateAttributes)) return Object.Equals(this);
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class DataType : Asn1.Construct
	{
		public partial class opaqueDOSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonDataObjectAttributes classAttributes;
			public object subClassAttributes;
			public Opaque typeAttributes;

			public static opaqueDOSeq Create(Asn1F.AsnReader Reader)
			{
				opaqueDOSeq _Result = new opaqueDOSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonDataObjectAttributes.Create(Reader);
				if (!((!(this.classAttributes.applicationName is null)) || (!(this.classAttributes.applicationOID is null))))
					throw new Asn1F.AsnContentException("classAttributes out of bounds.");
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<Opaque>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out opaqueDOSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new opaqueDOSeq();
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
					this.commonObjectAttributes.Write(Writer);
					if (!((!(this.classAttributes.applicationName is null)) || (!(this.classAttributes.applicationOID is null))))
						throw new Asn1F.AsnContentException("classAttributes out of bounds.");
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is opaqueDOSeq _Typed)) return false;
				if (this.GetType() == typeof(opaqueDOSeq) && Object.GetType() != typeof(opaqueDOSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class externalIDOSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonDataObjectAttributes classAttributes;
			public object subClassAttributes;
			public ExternalIDO typeAttributes;

			public static externalIDOSeq Create(Asn1F.AsnReader Reader)
			{
				externalIDOSeq _Result = new externalIDOSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonDataObjectAttributes.Create(Reader);
				if (!((!(this.classAttributes.applicationName is null)) || (!(this.classAttributes.applicationOID is null))))
					throw new Asn1F.AsnContentException("classAttributes out of bounds.");
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<ExternalIDO>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out externalIDOSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new externalIDOSeq();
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
					this.commonObjectAttributes.Write(Writer);
					if (!((!(this.classAttributes.applicationName is null)) || (!(this.classAttributes.applicationOID is null))))
						throw new Asn1F.AsnContentException("classAttributes out of bounds.");
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is externalIDOSeq _Typed)) return false;
				if (this.GetType() == typeof(externalIDOSeq) && Object.GetType() != typeof(externalIDOSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class oidDOSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonDataObjectAttributes classAttributes;
			public object subClassAttributes;
			public OidDO typeAttributes;

			public static oidDOSeq Create(Asn1F.AsnReader Reader)
			{
				oidDOSeq _Result = new oidDOSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonDataObjectAttributes.Create(Reader);
				if (!((!(this.classAttributes.applicationName is null)) || (!(this.classAttributes.applicationOID is null))))
					throw new Asn1F.AsnContentException("classAttributes out of bounds.");
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<OidDO>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out oidDOSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new oidDOSeq();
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
					this.commonObjectAttributes.Write(Writer);
					if (!((!(this.classAttributes.applicationName is null)) || (!(this.classAttributes.applicationOID is null))))
						throw new Asn1F.AsnContentException("classAttributes out of bounds.");
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is oidDOSeq _Typed)) return false;
				if (this.GetType() == typeof(oidDOSeq) && Object.GetType() != typeof(oidDOSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public enum _Options
		{
			opaqueDO,
			externalIDO,
			oidDO
		}

		public _Options _choice;
		public opaqueDOSeq opaqueDO;
		public externalIDOSeq externalIDO;
		public oidDOSeq oidDO;

		public static DataType Create(Asn1F.AsnReader Reader)
		{
			DataType _Result = new DataType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.opaqueDO = opaqueDOSeq.Create(Reader);
					this._choice = _Options.opaqueDO;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.externalIDO = ReadConstructImplicit<externalIDOSeq>(Reader, 0);
					this._choice = _Options.externalIDO;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.oidDO = ReadConstructImplicit<oidDOSeq>(Reader, 1);
					this._choice = _Options.oidDO;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DataType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new DataType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.opaqueDO:
					if (!(this.opaqueDO is null))
						this.opaqueDO.Write(Writer);
					break;

				case _Options.externalIDO:
					if (!(this.externalIDO is null))
						WriteConstructImplicit(Writer, 0, this.externalIDO);
					break;

				case _Options.oidDO:
					if (!(this.oidDO is null))
						WriteConstructImplicit(Writer, 1, this.oidDO);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DataType _Typed)) return false;
			if (this.GetType() == typeof(DataType) && Object.GetType() != typeof(DataType)) return Object.Equals(this);
			if (!AreEqual(this.opaqueDO, _Typed.opaqueDO)) return false;
			if (!AreEqual(this.externalIDO, _Typed.externalIDO)) return false;
			if (!AreEqual(this.oidDO, _Typed.oidDO)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.opaqueDO);
			_Result ^= _Result << 5 ^ CalcHashCode(this.externalIDO);
			_Result ^= _Result << 5 ^ CalcHashCode(this.oidDO);
			return _Result;
		}
	}

	public partial class Opaque : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet23)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize23)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet23)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize23)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			indirect,
			direct,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public ReferencedValue indirect;
		public object direct;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static Opaque Create(Asn1F.AsnReader Reader)
		{
			Opaque _Result = new Opaque();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 19: // PrintableString
				case 22: // IA5String
				case 48: // SequenceOf, constructed
				case 51: // PrintableString, constructed
				case 54: // IA5String, constructed
				case 163: // CONTEXT SPECIFIC [3], constructed
					this.indirect = ReferencedValue.Create(Reader);
					this._choice = _Options.indirect;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.direct = ReadAnyExplicit(Reader, 0);
					this._choice = _Options.direct;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Opaque _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 19:
				case 22:
				case 48:
				case 51:
				case 54:
				case 160:
				case 161:
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Opaque();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.indirect:
					if (!(this.indirect is null))
						this.indirect.Write(Writer);
					break;

				case _Options.direct:
					if (!(this.direct is null))
						WriteAnyExplicit(Writer, 0, this.direct);
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Opaque _Typed)) return false;
			if (this.GetType() == typeof(Opaque) && Object.GetType() != typeof(Opaque)) return Object.Equals(this);
			if (!AreEqual(this.indirect, _Typed.indirect)) return false;
			if (!AreEqual(this.direct, _Typed.direct)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class ExternalIDO : Asn1.Construct
	{
		public partial class direct_protectedSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum versionEnum : long
			{
				v0 = 0,
				v1 = 1,
				v2 = 2,
				v3 = 3,
				v4 = 4
			}

			public partial class encryptedContentInfoSeq : Asn1.Construct
			{
				public Asn1.ObjectId contentType;
				public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
				public byte[] encryptedContent;

				public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
				{
					encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
					this.contentType = ReadObjectId(Reader);
					this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
					TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new encryptedContentInfoSeq();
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
						WriteObjectId(Writer, this.contentType);
						this.contentEncryptionAlgorithm.Write(Writer);
						if (!(this.encryptedContent is null))
							WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is encryptedContentInfoSeq _Typed)) return false;
					if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
					if (!AreEqual(this.contentType, _Typed.contentType)) return false;
					if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
					if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
					_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
					return _Result;
				}
			}

			public versionEnum version;
			public OriginatorInfo originatorInfo;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
			public encryptedContentInfoSeq encryptedContentInfo;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

			public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
			{
				direct_protectedSeq _Result = new direct_protectedSeq();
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
				this.version = ReadEnumeration<versionEnum>(Reader);
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet24)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
				this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
				this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
				TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize24)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new direct_protectedSeq();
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
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet24)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					WriteInteger(Writer, (long)this.version);
					if (!(this.originatorInfo is null))
						WriteConstructImplicit(Writer, 0, this.originatorInfo);
					WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
					this.encryptedContentInfo.Write(Writer);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize24)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}
					if (!(this.unprotectedAttrs is null))
						WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is direct_protectedSeq _Typed)) return false;
				if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
				if (!AreEqual(this.version, _Typed.version)) return false;
				if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
				if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
				if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
				if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.version);
				_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
				return _Result;
			}
		}

		public enum _Options
		{
			indirect,
			direct,
			indirect_protected,
			direct_protected
		}

		public _Options _choice;
		public ReferencedValue indirect;
		public object direct;
		public ReferencedValue indirect_protected;
		public direct_protectedSeq direct_protected;

		public static ExternalIDO Create(Asn1F.AsnReader Reader)
		{
			ExternalIDO _Result = new ExternalIDO();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 19: // PrintableString
				case 22: // IA5String
				case 48: // SequenceOf, constructed
				case 51: // PrintableString, constructed
				case 54: // IA5String, constructed
				case 163: // CONTEXT SPECIFIC [3], constructed
					this.indirect = ReferencedValue.Create(Reader);
					this._choice = _Options.indirect;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.direct = ReadAnyExplicit(Reader, 0);
					this._choice = _Options.direct;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
					this._choice = _Options.indirect_protected;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
					this._choice = _Options.direct_protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExternalIDO _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 19:
				case 22:
				case 48:
				case 51:
				case 54:
				case 160:
				case 161:
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ExternalIDO();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.indirect:
					if (!(this.indirect is null))
						this.indirect.Write(Writer);
					break;

				case _Options.direct:
					if (!(this.direct is null))
						WriteAnyExplicit(Writer, 0, this.direct);
					break;

				case _Options.indirect_protected:
					if (!(this.indirect_protected is null))
						WriteConstructExplicit(Writer, 1, this.indirect_protected);
					break;

				case _Options.direct_protected:
					if (!(this.direct_protected is null))
						WriteConstructImplicit(Writer, 2, this.direct_protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExternalIDO _Typed)) return false;
			if (this.GetType() == typeof(ExternalIDO) && Object.GetType() != typeof(ExternalIDO)) return Object.Equals(this);
			if (!AreEqual(this.indirect, _Typed.indirect)) return false;
			if (!AreEqual(this.direct, _Typed.direct)) return false;
			if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
			if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
			return _Result;
		}
	}

	public partial class OidDO : Asn1.Construct
	{
		public partial class @valueChoice : Asn1.Construct
		{
			public partial class direct_protectedSeq : Asn1.Construct
			{
				[Asn1.Extensible]
				public enum versionEnum : long
				{
					v0 = 0,
					v1 = 1,
					v2 = 2,
					v3 = 3,
					v4 = 4
				}

				public partial class encryptedContentInfoSeq : Asn1.Construct
				{
					public Asn1.ObjectId contentType;
					public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
					public byte[] encryptedContent;

					public static encryptedContentInfoSeq Create(Asn1F.AsnReader Reader)
					{
						encryptedContentInfoSeq _Result = new encryptedContentInfoSeq();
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
						this.contentType = ReadObjectId(Reader);
						this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

						Reader.ThrowIfNotEmpty();
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedContentInfoSeq _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
						{
							_Result = null;
							return false;
						}

						_Result = new encryptedContentInfoSeq();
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
							WriteObjectId(Writer, this.contentType);
							this.contentEncryptionAlgorithm.Write(Writer);
							if (!(this.encryptedContent is null))
								WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is encryptedContentInfoSeq _Typed)) return false;
						if (this.GetType() == typeof(encryptedContentInfoSeq) && Object.GetType() != typeof(encryptedContentInfoSeq)) return Object.Equals(this);
						if (!AreEqual(this.contentType, _Typed.contentType)) return false;
						if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
						if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
						_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
						_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
						return _Result;
					}
				}

				public versionEnum version;
				public OriginatorInfo originatorInfo;
				public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
				public encryptedContentInfoSeq encryptedContentInfo;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unprotectedAttrs;

				public static direct_protectedSeq Create(Asn1F.AsnReader Reader)
				{
					direct_protectedSeq _Result = new direct_protectedSeq();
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
					this.version = ReadEnumeration<versionEnum>(Reader);
					if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet25)))
						throw new Asn1F.AsnContentException("version out of bounds.");
					TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
					this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
					this.encryptedContentInfo = encryptedContentInfoSeq.Create(Reader);
					TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
					if (!(this.unprotectedAttrs is null))
					{
						if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize25)))
							throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
					}

					Reader.ThrowIfNotEmpty();
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out direct_protectedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new direct_protectedSeq();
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
						if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet25)))
							throw new Asn1F.AsnContentException("version out of bounds.");
						WriteInteger(Writer, (long)this.version);
						if (!(this.originatorInfo is null))
							WriteConstructImplicit(Writer, 0, this.originatorInfo);
						WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
						this.encryptedContentInfo.Write(Writer);
						if (!(this.unprotectedAttrs is null))
						{
							if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize25)))
								throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
						}
						if (!(this.unprotectedAttrs is null))
							WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is direct_protectedSeq _Typed)) return false;
					if (this.GetType() == typeof(direct_protectedSeq) && Object.GetType() != typeof(direct_protectedSeq)) return Object.Equals(this);
					if (!AreEqual(this.version, _Typed.version)) return false;
					if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
					if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
					if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
					if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.version);
					_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
					_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
					_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
					return _Result;
				}
			}

			public enum _Options
			{
				indirect,
				direct,
				indirect_protected,
				direct_protected
			}

			public _Options _choice;
			public ReferencedValue indirect;
			public object direct;
			public ReferencedValue indirect_protected;
			public direct_protectedSeq direct_protected;

			public static @valueChoice Create(Asn1F.AsnReader Reader)
			{
				@valueChoice _Result = new @valueChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 19: // PrintableString
					case 22: // IA5String
					case 48: // SequenceOf, constructed
					case 51: // PrintableString, constructed
					case 54: // IA5String, constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.indirect = ReferencedValue.Create(Reader);
						this._choice = _Options.indirect;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.direct = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.direct;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.indirect_protected = ReadConstructExplicit<ReferencedValue>(Reader, 1);
						this._choice = _Options.indirect_protected;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.direct_protected = ReadConstructImplicit<direct_protectedSeq>(Reader, 2);
						this._choice = _Options.direct_protected;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 19:
					case 22:
					case 48:
					case 51:
					case 54:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new @valueChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.indirect:
						if (!(this.indirect is null))
							this.indirect.Write(Writer);
						break;

					case _Options.direct:
						if (!(this.direct is null))
							WriteAnyExplicit(Writer, 0, this.direct);
						break;

					case _Options.indirect_protected:
						if (!(this.indirect_protected is null))
							WriteConstructExplicit(Writer, 1, this.indirect_protected);
						break;

					case _Options.direct_protected:
						if (!(this.direct_protected is null))
							WriteConstructImplicit(Writer, 2, this.direct_protected);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueChoice _Typed)) return false;
				if (this.GetType() == typeof(@valueChoice) && Object.GetType() != typeof(@valueChoice)) return Object.Equals(this);
				if (!AreEqual(this.indirect, _Typed.indirect)) return false;
				if (!AreEqual(this.direct, _Typed.direct)) return false;
				if (!AreEqual(this.indirect_protected, _Typed.indirect_protected)) return false;
				if (!AreEqual(this.direct_protected, _Typed.direct_protected)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct);
				_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.direct_protected);
				return _Result;
			}
		}

		public Asn1.ObjectId id;
		public @valueChoice @value;

		public static OidDO Create(Asn1F.AsnReader Reader)
		{
			OidDO _Result = new OidDO();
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
			this.id = ReadObjectId(Reader);
			this.@value = @valueChoice.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OidDO _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OidDO();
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
				WriteObjectId(Writer, this.id);
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OidDO _Typed)) return false;
			if (this.GetType() == typeof(OidDO) && Object.GetType() != typeof(OidDO)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class AuthenticationType : Asn1.Construct
	{
		public partial class pinSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonAuthenticationObjectAttributes classAttributes;
			public object subClassAttributes;
			public PinAttributes typeAttributes;

			public static pinSeq Create(Asn1F.AsnReader Reader)
			{
				pinSeq _Result = new pinSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonAuthenticationObjectAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<PinAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out pinSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new pinSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is pinSeq _Typed)) return false;
				if (this.GetType() == typeof(pinSeq) && Object.GetType() != typeof(pinSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class biometricTemplateSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonAuthenticationObjectAttributes classAttributes;
			public object subClassAttributes;
			public BiometricAttributes typeAttributes;

			public static biometricTemplateSeq Create(Asn1F.AsnReader Reader)
			{
				biometricTemplateSeq _Result = new biometricTemplateSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonAuthenticationObjectAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<BiometricAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out biometricTemplateSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new biometricTemplateSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is biometricTemplateSeq _Typed)) return false;
				if (this.GetType() == typeof(biometricTemplateSeq) && Object.GetType() != typeof(biometricTemplateSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class authKeySeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonAuthenticationObjectAttributes classAttributes;
			public object subClassAttributes;
			public AuthKeyAttributes typeAttributes;

			public static authKeySeq Create(Asn1F.AsnReader Reader)
			{
				authKeySeq _Result = new authKeySeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonAuthenticationObjectAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<AuthKeyAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out authKeySeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new authKeySeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is authKeySeq _Typed)) return false;
				if (this.GetType() == typeof(authKeySeq) && Object.GetType() != typeof(authKeySeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public partial class externalSeq : Asn1.Construct
		{
			public CommonObjectAttributes commonObjectAttributes;
			public CommonAuthenticationObjectAttributes classAttributes;
			public object subClassAttributes;
			public ExternalAuthObjectAttributes typeAttributes;

			public static externalSeq Create(Asn1F.AsnReader Reader)
			{
				externalSeq _Result = new externalSeq();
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
				this.commonObjectAttributes = CommonObjectAttributes.Create(Reader);
				this.classAttributes = CommonAuthenticationObjectAttributes.Create(Reader);
				TryReadNullExplicit(Reader, 0, out this.subClassAttributes);
				this.typeAttributes = ReadConstructExplicit<ExternalAuthObjectAttributes>(Reader, 1);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out externalSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new externalSeq();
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
					this.commonObjectAttributes.Write(Writer);
					this.classAttributes.Write(Writer);
					if (!(this.subClassAttributes is null))
						WriteNullExplicit(Writer, 0);
					WriteConstructExplicit(Writer, 1, this.typeAttributes);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is externalSeq _Typed)) return false;
				if (this.GetType() == typeof(externalSeq) && Object.GetType() != typeof(externalSeq)) return Object.Equals(this);
				if (!AreEqual(this.commonObjectAttributes, _Typed.commonObjectAttributes)) return false;
				if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
				if (!AreEqual(this.subClassAttributes, _Typed.subClassAttributes)) return false;
				if (!AreEqual(this.typeAttributes, _Typed.typeAttributes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.commonObjectAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subClassAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.typeAttributes);
				return _Result;
			}
		}

		public enum _Options
		{
			pin,
			biometricTemplate,
			authKey,
			external
		}

		public _Options _choice;
		public pinSeq pin;
		public biometricTemplateSeq biometricTemplate;
		public authKeySeq authKey;
		public externalSeq external;

		public static AuthenticationType Create(Asn1F.AsnReader Reader)
		{
			AuthenticationType _Result = new AuthenticationType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.pin = pinSeq.Create(Reader);
					this._choice = _Options.pin;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.biometricTemplate = ReadConstructImplicit<biometricTemplateSeq>(Reader, 0);
					this._choice = _Options.biometricTemplate;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.authKey = ReadConstructImplicit<authKeySeq>(Reader, 1);
					this._choice = _Options.authKey;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.external = ReadConstructImplicit<externalSeq>(Reader, 2);
					this._choice = _Options.external;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthenticationType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new AuthenticationType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.pin:
					if (!(this.pin is null))
						this.pin.Write(Writer);
					break;

				case _Options.biometricTemplate:
					if (!(this.biometricTemplate is null))
						WriteConstructImplicit(Writer, 0, this.biometricTemplate);
					break;

				case _Options.authKey:
					if (!(this.authKey is null))
						WriteConstructImplicit(Writer, 1, this.authKey);
					break;

				case _Options.external:
					if (!(this.external is null))
						WriteConstructImplicit(Writer, 2, this.external);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthenticationType _Typed)) return false;
			if (this.GetType() == typeof(AuthenticationType) && Object.GetType() != typeof(AuthenticationType)) return Object.Equals(this);
			if (!AreEqual(this.pin, _Typed.pin)) return false;
			if (!AreEqual(this.biometricTemplate, _Typed.biometricTemplate)) return false;
			if (!AreEqual(this.authKey, _Typed.authKey)) return false;
			if (!AreEqual(this.external, _Typed.external)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pin);
			_Result ^= _Result << 5 ^ CalcHashCode(this.biometricTemplate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.external);
			return _Result;
		}
	}

	public partial class PinAttributes : Asn1.Construct
	{
		public PinFlags pinFlags;
		public PinType pinType;
		public System.Numerics.BigInteger minLength;
		public System.Numerics.BigInteger storedLength;
		public System.Numerics.BigInteger? maxLength;
		public System.Numerics.BigInteger? pinReference = 0;
		public byte[] padChar;
		public System.DateTimeOffset? lastPinChange;
		public Path path;

		public static PinAttributes Create(Asn1F.AsnReader Reader)
		{
			PinAttributes _Result = new PinAttributes();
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
			this.pinFlags = ReadEnumeration<PinFlags>(Reader);
			this.pinType = ReadEnumeration<PinType>(Reader);
			this.minLength = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.minLength, _DefinedValues.minLengthInSet)))
				throw new Asn1F.AsnContentException("minLength out of bounds.");
			this.storedLength = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.storedLength, _DefinedValues.storedLengthInSet)))
				throw new Asn1F.AsnContentException("storedLength out of bounds.");
			TryReadInteger(Reader, this.maxLength, out this.maxLength);
			TryReadIntegerImplicit(Reader, 0, this.pinReference, out this.pinReference);
			if (!(this.pinReference is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.pinReference, _DefinedValues.pinReferenceInSet)))
					throw new Asn1F.AsnContentException("pinReference out of bounds.");
			}
			TryReadOctetString(Reader, this.padChar, out this.padChar);
			if (!(this.padChar is null))
			{
				if (!(Asn1.Construct.CheckSize(this.padChar, _DefinedValues.padCharSize)))
					throw new Asn1F.AsnContentException("padChar out of bounds.");
			}
			TryReadGeneralizedTime(Reader, this.lastPinChange, out this.lastPinChange);
			Path.TryCreate(Reader, out this.path);
			if (!(this.path is null))
			{
				if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
					throw new Asn1F.AsnContentException("path out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PinAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PinAttributes();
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
				WriteBitString(Writer, this.pinFlags);
				WriteEnumeration(Writer, this.pinType);
				if (!(Asn1.Construct.CheckInSet(this.minLength, _DefinedValues.minLengthInSet)))
					throw new Asn1F.AsnContentException("minLength out of bounds.");
				WriteInteger(Writer, this.minLength);
				if (!(Asn1.Construct.CheckInSet(this.storedLength, _DefinedValues.storedLengthInSet)))
					throw new Asn1F.AsnContentException("storedLength out of bounds.");
				WriteInteger(Writer, this.storedLength);
				if (this.maxLength.HasValue)
					WriteInteger(Writer, this.maxLength.Value);
				if (!(this.pinReference is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.pinReference, _DefinedValues.pinReferenceInSet)))
						throw new Asn1F.AsnContentException("pinReference out of bounds.");
				}
				if (this.pinReference.HasValue && !this.pinReference.Value.Equals(0))
					WriteIntegerImplicit(Writer, 0, this.pinReference.Value);
				if (!(this.padChar is null))
				{
					if (!(Asn1.Construct.CheckSize(this.padChar, _DefinedValues.padCharSize)))
						throw new Asn1F.AsnContentException("padChar out of bounds.");
				}
				if (!(this.padChar is null))
					WriteOctetString(Writer, this.padChar);
				if (this.lastPinChange.HasValue)
					WriteGeneralizedTime(Writer, this.lastPinChange.Value);
				if (!(this.path is null))
				{
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
				}
				if (!(this.path is null))
					this.path.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PinAttributes _Typed)) return false;
			if (this.GetType() == typeof(PinAttributes) && Object.GetType() != typeof(PinAttributes)) return Object.Equals(this);
			if (!AreEqual(this.pinFlags, _Typed.pinFlags)) return false;
			if (!AreEqual(this.pinType, _Typed.pinType)) return false;
			if (!AreEqual(this.minLength, _Typed.minLength)) return false;
			if (!AreEqual(this.storedLength, _Typed.storedLength)) return false;
			if (!AreEqual(this.maxLength, _Typed.maxLength)) return false;
			if (!AreEqual(this.pinReference, _Typed.pinReference)) return false;
			if (!AreEqual(this.padChar, _Typed.padChar)) return false;
			if (!AreEqual(this.lastPinChange, _Typed.lastPinChange)) return false;
			if (!AreEqual(this.path, _Typed.path)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pinFlags);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pinType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.storedLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maxLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pinReference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.padChar);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastPinChange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			return _Result;
		}
	}

	[System.Flags]
	public enum PinFlags
	{
		case_sensitive = 1,
		local = 2,
		change_disabled = 4,
		unblock_disabled = 8,
		initialized = 16,
		needs_padding = 32,
		unblockingPin = 64,
		soPin = 128,
		disable_allowed = 256,
		integrity_protected = 512,
		confidentiality_protected = 1024,
		exchangeRefData = 2048
	}

	[Asn1.Extensible]
	public enum PinType
	{
		bcd,
		ascii_numeric,
		utf8,
		half_nibble_bcd,
		iso9564_1
	}

	public partial class BiometricAttributes : Asn1.Construct
	{
		public BiometricFlags bioFlags;
		public Asn1.ObjectId templateId;
		public BiometricType bioType;
		public System.Numerics.BigInteger? bioReference = 0;
		public System.DateTimeOffset? lastChange;
		public Path path;

		public static BiometricAttributes Create(Asn1F.AsnReader Reader)
		{
			BiometricAttributes _Result = new BiometricAttributes();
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
			this.bioFlags = ReadEnumeration<BiometricFlags>(Reader);
			this.templateId = ReadObjectId(Reader);
			this.bioType = BiometricType.Create(Reader);
			TryReadInteger(Reader, this.bioReference, out this.bioReference);
			if (!(this.bioReference is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.bioReference, _DefinedValues.bioReferenceInSet)))
					throw new Asn1F.AsnContentException("bioReference out of bounds.");
			}
			TryReadGeneralizedTime(Reader, this.lastChange, out this.lastChange);
			Path.TryCreate(Reader, out this.path);
			if (!(this.path is null))
			{
				if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
					throw new Asn1F.AsnContentException("path out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BiometricAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BiometricAttributes();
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
				WriteBitString(Writer, this.bioFlags);
				WriteObjectId(Writer, this.templateId);
				this.bioType.Write(Writer);
				if (!(this.bioReference is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.bioReference, _DefinedValues.bioReferenceInSet)))
						throw new Asn1F.AsnContentException("bioReference out of bounds.");
				}
				if (this.bioReference.HasValue && !this.bioReference.Value.Equals(0))
					WriteInteger(Writer, this.bioReference.Value);
				if (this.lastChange.HasValue)
					WriteGeneralizedTime(Writer, this.lastChange.Value);
				if (!(this.path is null))
				{
					if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
						throw new Asn1F.AsnContentException("path out of bounds.");
				}
				if (!(this.path is null))
					this.path.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BiometricAttributes _Typed)) return false;
			if (this.GetType() == typeof(BiometricAttributes) && Object.GetType() != typeof(BiometricAttributes)) return Object.Equals(this);
			if (!AreEqual(this.bioFlags, _Typed.bioFlags)) return false;
			if (!AreEqual(this.templateId, _Typed.templateId)) return false;
			if (!AreEqual(this.bioType, _Typed.bioType)) return false;
			if (!AreEqual(this.bioReference, _Typed.bioReference)) return false;
			if (!AreEqual(this.lastChange, _Typed.lastChange)) return false;
			if (!AreEqual(this.path, _Typed.path)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bioFlags);
			_Result ^= _Result << 5 ^ CalcHashCode(this.templateId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bioType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bioReference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastChange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			return _Result;
		}
	}

	[System.Flags]
	public enum BiometricFlags
	{
		local = 2,
		change_disabled = 4,
		unblock_disabled = 8,
		initialized = 16,
		disable_allowed = 256,
		integrity_protected = 512,
		confidentiality_protected = 1024
	}

	public partial class BiometricType : Asn1.Construct
	{
		public enum _Options
		{
			fingerPrint,
			irisScan
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint fingerPrint;
		public IrisScan irisScan;

		public static BiometricType Create(Asn1F.AsnReader Reader)
		{
			BiometricType _Result = new BiometricType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.fingerPrint = Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint.Create(Reader);
					this._choice = _Options.fingerPrint;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.irisScan = ReadConstructImplicit<IrisScan>(Reader, 0);
					this._choice = _Options.irisScan;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BiometricType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new BiometricType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.fingerPrint:
					if (!(this.fingerPrint is null))
						this.fingerPrint.Write(Writer);
					break;

				case _Options.irisScan:
					if (!(this.irisScan is null))
						WriteConstructImplicit(Writer, 0, this.irisScan);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BiometricType _Typed)) return false;
			if (this.GetType() == typeof(BiometricType) && Object.GetType() != typeof(BiometricType)) return Object.Equals(this);
			if (!AreEqual(this.fingerPrint, _Typed.fingerPrint)) return false;
			if (!AreEqual(this.irisScan, _Typed.irisScan)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fingerPrint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.irisScan);
			return _Result;
		}
	}

	public partial class FingerPrint : Asn1.Construct
	{
		public enum handEnum
		{
			left,
			right
		}

		public enum fingerEnum
		{
			thumb,
			pointerFinger,
			middleFinger,
			ringFinger,
			littleFinger
		}

		public handEnum hand;
		public fingerEnum finger;

		public static Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint _Result = new Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint();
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
			this.hand = ReadEnumeration<handEnum>(Reader);
			this.finger = ReadEnumeration<fingerEnum>(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_15.FingerPrint();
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
				WriteEnumeration(Writer, this.hand);
				WriteEnumeration(Writer, this.finger);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FingerPrint _Typed)) return false;
			if (this.GetType() == typeof(FingerPrint) && Object.GetType() != typeof(FingerPrint)) return Object.Equals(this);
			if (!AreEqual(this.hand, _Typed.hand)) return false;
			if (!AreEqual(this.finger, _Typed.finger)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hand);
			_Result ^= _Result << 5 ^ CalcHashCode(this.finger);
			return _Result;
		}
	}

	public partial class IrisScan : Asn1.Construct
	{
		public enum eyeEnum
		{
			left,
			right
		}

		public eyeEnum eye;

		public static IrisScan Create(Asn1F.AsnReader Reader)
		{
			IrisScan _Result = new IrisScan();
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
			this.eye = ReadEnumeration<eyeEnum>(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IrisScan _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new IrisScan();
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
				WriteEnumeration(Writer, this.eye);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IrisScan _Typed)) return false;
			if (this.GetType() == typeof(IrisScan) && Object.GetType() != typeof(IrisScan)) return Object.Equals(this);
			if (!AreEqual(this.eye, _Typed.eye)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.eye);
			return _Result;
		}
	}

	public partial class ExternalAuthObjectAttributes : Asn1.Construct
	{
		public enum _Options
		{
			authKeyAttributes,
			certBasedAttributes
		}

		public _Options _choice;
		public AuthKeyAttributes authKeyAttributes;
		public CertBasedAuthenticationAttributes certBasedAttributes;

		public static ExternalAuthObjectAttributes Create(Asn1F.AsnReader Reader)
		{
			ExternalAuthObjectAttributes _Result = new ExternalAuthObjectAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.authKeyAttributes = AuthKeyAttributes.Create(Reader);
					this._choice = _Options.authKeyAttributes;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.certBasedAttributes = ReadConstructImplicit<CertBasedAuthenticationAttributes>(Reader, 0);
					this._choice = _Options.certBasedAttributes;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExternalAuthObjectAttributes _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ExternalAuthObjectAttributes();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.authKeyAttributes:
					if (!(this.authKeyAttributes is null))
						this.authKeyAttributes.Write(Writer);
					break;

				case _Options.certBasedAttributes:
					if (!(this.certBasedAttributes is null))
						WriteConstructImplicit(Writer, 0, this.certBasedAttributes);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExternalAuthObjectAttributes _Typed)) return false;
			if (this.GetType() == typeof(ExternalAuthObjectAttributes) && Object.GetType() != typeof(ExternalAuthObjectAttributes)) return Object.Equals(this);
			if (!AreEqual(this.authKeyAttributes, _Typed.authKeyAttributes)) return false;
			if (!AreEqual(this.certBasedAttributes, _Typed.certBasedAttributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.authKeyAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certBasedAttributes);
			return _Result;
		}
	}

	public partial class AuthKeyAttributes : Asn1.Construct
	{
		public bool? derivedKey = true;
		public byte[] authKeyId;

		public static AuthKeyAttributes Create(Asn1F.AsnReader Reader)
		{
			AuthKeyAttributes _Result = new AuthKeyAttributes();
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
			TryReadBoolean(Reader, this.derivedKey, out this.derivedKey);
			this.authKeyId = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.authKeyId, _DefinedValues.authKeyIdSize)))
				throw new Asn1F.AsnContentException("authKeyId out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthKeyAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AuthKeyAttributes();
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
				if (this.derivedKey.HasValue && !this.derivedKey.Value.Equals(true))
					WriteBoolean(Writer, this.derivedKey.Value);
				if (!(Asn1.Construct.CheckSize(this.authKeyId, _DefinedValues.authKeyIdSize)))
					throw new Asn1F.AsnContentException("authKeyId out of bounds.");
				WriteOctetString(Writer, this.authKeyId);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthKeyAttributes _Typed)) return false;
			if (this.GetType() == typeof(AuthKeyAttributes) && Object.GetType() != typeof(AuthKeyAttributes)) return Object.Equals(this);
			if (!AreEqual(this.derivedKey, _Typed.derivedKey)) return false;
			if (!AreEqual(this.authKeyId, _Typed.authKeyId)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.derivedKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authKeyId);
			return _Result;
		}
	}

	public partial class CertBasedAuthenticationAttributes : Asn1.Construct
	{
		public byte[] cha;

		public static CertBasedAuthenticationAttributes Create(Asn1F.AsnReader Reader)
		{
			CertBasedAuthenticationAttributes _Result = new CertBasedAuthenticationAttributes();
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
			this.cha = ReadOctetString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertBasedAuthenticationAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertBasedAuthenticationAttributes();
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
				WriteOctetString(Writer, this.cha);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertBasedAuthenticationAttributes _Typed)) return false;
			if (this.GetType() == typeof(CertBasedAuthenticationAttributes) && Object.GetType() != typeof(CertBasedAuthenticationAttributes)) return Object.Equals(this);
			if (!AreEqual(this.cha, _Typed.cha)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.cha);
			return _Result;
		}
	}

	public partial class TokenInfo : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			v1 = 0
		}

		public versionEnum version;
		public byte[] serialNumber;
		public string manufacturerID;
		public string label;
		public TokenFlags tokenflags;
		public SecurityEnvironmentInfo[] seInfo;
		public RecordInfo recordInfo;
		public AlgorithmInfo[] supportedAlgorithms;
		public string issuerId;
		public string holderId;
		public LastUpdate lastUpdate;
		public string preferredLanguage;

		public static TokenInfo Create(Asn1F.AsnReader Reader)
		{
			TokenInfo _Result = new TokenInfo();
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
			this.version = ReadEnumeration<versionEnum>(Reader);
			if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet28)))
				throw new Asn1F.AsnContentException("version out of bounds.");
			this.serialNumber = ReadOctetString(Reader);
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.manufacturerID, out this.manufacturerID);
			if (!(this.manufacturerID is null))
			{
				if (!(Asn1.Construct.CheckSize(this.manufacturerID, _DefinedValues.manufacturerIDSize)))
					throw new Asn1F.AsnContentException("manufacturerID out of bounds.");
			}
			TryReadStringImplicit(Reader, 0, Asn1F.UniversalTagNumber.UTF8String, this.label, out this.label);
			if (!(this.label is null))
			{
				if (!(Asn1.Construct.CheckSize(this.label, _DefinedValues.labelSize)))
					throw new Asn1F.AsnContentException("label out of bounds.");
			}
			this.tokenflags = ReadEnumeration<TokenFlags>(Reader);
			TryReadSequenceOf<SecurityEnvironmentInfo>(Reader, (Asn1F.AsnReader _Reader1, out SecurityEnvironmentInfo _Item1) => SecurityEnvironmentInfo.TryCreate(_Reader1, out _Item1), this.seInfo, out this.seInfo);
			TryReadConstructImplicit<RecordInfo>(Reader, 1, this.recordInfo, out this.recordInfo);
			TryReadArrayImplicit<AlgorithmInfo>(Reader, 2, (Asn1F.AsnReader _Reader1, out AlgorithmInfo _Item1) => AlgorithmInfo.TryCreate(_Reader1, out _Item1), this.supportedAlgorithms, out this.supportedAlgorithms);
			TryReadStringImplicit(Reader, 3, Asn1F.UniversalTagNumber.UTF8String, this.issuerId, out this.issuerId);
			if (!(this.issuerId is null))
			{
				if (!(Asn1.Construct.CheckSize(this.issuerId, _DefinedValues.issuerIdSize)))
					throw new Asn1F.AsnContentException("issuerId out of bounds.");
			}
			TryReadStringImplicit(Reader, 4, Asn1F.UniversalTagNumber.UTF8String, this.holderId, out this.holderId);
			if (!(this.holderId is null))
			{
				if (!(Asn1.Construct.CheckSize(this.holderId, _DefinedValues.holderIdSize)))
					throw new Asn1F.AsnContentException("holderId out of bounds.");
			}
			TryReadConstructExplicit<LastUpdate>(Reader, 5, this.lastUpdate, out this.lastUpdate);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.preferredLanguage, out this.preferredLanguage);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TokenInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TokenInfo();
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
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet28)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				WriteInteger(Writer, (long)this.version);
				WriteOctetString(Writer, this.serialNumber);
				if (!(this.manufacturerID is null))
				{
					if (!(Asn1.Construct.CheckSize(this.manufacturerID, _DefinedValues.manufacturerIDSize)))
						throw new Asn1F.AsnContentException("manufacturerID out of bounds.");
				}
				if (!(this.manufacturerID is null))
					WriteString(Writer, this.manufacturerID, Asn1F.UniversalTagNumber.UTF8String);
				if (!(this.label is null))
				{
					if (!(Asn1.Construct.CheckSize(this.label, _DefinedValues.labelSize)))
						throw new Asn1F.AsnContentException("label out of bounds.");
				}
				if (!(this.label is null))
					WriteStringImplicit(Writer, 0, this.label, Asn1F.UniversalTagNumber.UTF8String);
				WriteBitString(Writer, this.tokenflags);
				if (!(this.seInfo is null))
					WriteArray(Writer, this.seInfo, (Asn1F.AsnWriter _Writer1, SecurityEnvironmentInfo _Item1) => _Item1.Write(_Writer1));
				if (!(this.recordInfo is null))
					WriteConstructImplicit(Writer, 1, this.recordInfo);
				if (!(this.supportedAlgorithms is null))
					WriteArrayImplicit(Writer, 2, this.supportedAlgorithms, (Asn1F.AsnWriter _Writer1, AlgorithmInfo _Item1) => _Item1.Write(_Writer1));
				if (!(this.issuerId is null))
				{
					if (!(Asn1.Construct.CheckSize(this.issuerId, _DefinedValues.issuerIdSize)))
						throw new Asn1F.AsnContentException("issuerId out of bounds.");
				}
				if (!(this.issuerId is null))
					WriteStringImplicit(Writer, 3, this.issuerId, Asn1F.UniversalTagNumber.UTF8String);
				if (!(this.holderId is null))
				{
					if (!(Asn1.Construct.CheckSize(this.holderId, _DefinedValues.holderIdSize)))
						throw new Asn1F.AsnContentException("holderId out of bounds.");
				}
				if (!(this.holderId is null))
					WriteStringImplicit(Writer, 4, this.holderId, Asn1F.UniversalTagNumber.UTF8String);
				if (!(this.lastUpdate is null))
					WriteConstructExplicit(Writer, 5, this.lastUpdate);
				if (!(this.preferredLanguage is null))
					WriteString(Writer, this.preferredLanguage, Asn1F.UniversalTagNumber.PrintableString);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TokenInfo _Typed)) return false;
			if (this.GetType() == typeof(TokenInfo) && Object.GetType() != typeof(TokenInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.manufacturerID, _Typed.manufacturerID)) return false;
			if (!AreEqual(this.label, _Typed.label)) return false;
			if (!AreEqual(this.tokenflags, _Typed.tokenflags)) return false;
			if (!AreEqual(this.seInfo, _Typed.seInfo)) return false;
			if (!AreEqual(this.recordInfo, _Typed.recordInfo)) return false;
			if (!AreEqual(this.supportedAlgorithms, _Typed.supportedAlgorithms)) return false;
			if (!AreEqual(this.issuerId, _Typed.issuerId)) return false;
			if (!AreEqual(this.holderId, _Typed.holderId)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.preferredLanguage, _Typed.preferredLanguage)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.manufacturerID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.label);
			_Result ^= _Result << 5 ^ CalcHashCode(this.tokenflags);
			_Result ^= _Result << 5 ^ CalcHashCode(this.seInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recordInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.supportedAlgorithms);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.holderId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.preferredLanguage);
			return _Result;
		}
	}

	[System.Flags]
	public enum TokenFlags
	{
		@readonly = 1,
		loginRequired = 2,
		prnGeneration = 4,
		eidCompliant = 8
	}

	public partial class SecurityEnvironmentInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger se;
		public Asn1.ObjectId owner;

		public static SecurityEnvironmentInfo Create(Asn1F.AsnReader Reader)
		{
			SecurityEnvironmentInfo _Result = new SecurityEnvironmentInfo();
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
			this.se = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.se, _DefinedValues.seInSet)))
				throw new Asn1F.AsnContentException("se out of bounds.");
			this.owner = ReadObjectId(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecurityEnvironmentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SecurityEnvironmentInfo();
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
				if (!(Asn1.Construct.CheckInSet(this.se, _DefinedValues.seInSet)))
					throw new Asn1F.AsnContentException("se out of bounds.");
				WriteInteger(Writer, this.se);
				WriteObjectId(Writer, this.owner);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecurityEnvironmentInfo _Typed)) return false;
			if (this.GetType() == typeof(SecurityEnvironmentInfo) && Object.GetType() != typeof(SecurityEnvironmentInfo)) return Object.Equals(this);
			if (!AreEqual(this.se, _Typed.se)) return false;
			if (!AreEqual(this.owner, _Typed.owner)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.se);
			_Result ^= _Result << 5 ^ CalcHashCode(this.owner);
			return _Result;
		}
	}

	public partial class RecordInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger? oDFRecordLength;
		public System.Numerics.BigInteger? prKDFRecordLength;
		public System.Numerics.BigInteger? puKDFRecordLength;
		public System.Numerics.BigInteger? sKDFRecordLength;
		public System.Numerics.BigInteger? cDFRecordLength;
		public System.Numerics.BigInteger? dODFRecordLength;
		public System.Numerics.BigInteger? aODFRecordLength;

		public static RecordInfo Create(Asn1F.AsnReader Reader)
		{
			RecordInfo _Result = new RecordInfo();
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
			TryReadIntegerImplicit(Reader, 0, this.oDFRecordLength, out this.oDFRecordLength);
			if (!(this.oDFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.oDFRecordLength, _DefinedValues.oDFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("oDFRecordLength out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 1, this.prKDFRecordLength, out this.prKDFRecordLength);
			if (!(this.prKDFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.prKDFRecordLength, _DefinedValues.prKDFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("prKDFRecordLength out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 2, this.puKDFRecordLength, out this.puKDFRecordLength);
			if (!(this.puKDFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.puKDFRecordLength, _DefinedValues.puKDFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("puKDFRecordLength out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 3, this.sKDFRecordLength, out this.sKDFRecordLength);
			if (!(this.sKDFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.sKDFRecordLength, _DefinedValues.sKDFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("sKDFRecordLength out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 4, this.cDFRecordLength, out this.cDFRecordLength);
			if (!(this.cDFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.cDFRecordLength, _DefinedValues.cDFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("cDFRecordLength out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 5, this.dODFRecordLength, out this.dODFRecordLength);
			if (!(this.dODFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.dODFRecordLength, _DefinedValues.dODFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("dODFRecordLength out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 6, this.aODFRecordLength, out this.aODFRecordLength);
			if (!(this.aODFRecordLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.aODFRecordLength, _DefinedValues.aODFRecordLengthInSet)))
					throw new Asn1F.AsnContentException("aODFRecordLength out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RecordInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RecordInfo();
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
				if (!(this.oDFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.oDFRecordLength, _DefinedValues.oDFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("oDFRecordLength out of bounds.");
				}
				if (this.oDFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 0, this.oDFRecordLength.Value);
				if (!(this.prKDFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.prKDFRecordLength, _DefinedValues.prKDFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("prKDFRecordLength out of bounds.");
				}
				if (this.prKDFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 1, this.prKDFRecordLength.Value);
				if (!(this.puKDFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.puKDFRecordLength, _DefinedValues.puKDFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("puKDFRecordLength out of bounds.");
				}
				if (this.puKDFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 2, this.puKDFRecordLength.Value);
				if (!(this.sKDFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.sKDFRecordLength, _DefinedValues.sKDFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("sKDFRecordLength out of bounds.");
				}
				if (this.sKDFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 3, this.sKDFRecordLength.Value);
				if (!(this.cDFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.cDFRecordLength, _DefinedValues.cDFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("cDFRecordLength out of bounds.");
				}
				if (this.cDFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 4, this.cDFRecordLength.Value);
				if (!(this.dODFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.dODFRecordLength, _DefinedValues.dODFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("dODFRecordLength out of bounds.");
				}
				if (this.dODFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 5, this.dODFRecordLength.Value);
				if (!(this.aODFRecordLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.aODFRecordLength, _DefinedValues.aODFRecordLengthInSet)))
						throw new Asn1F.AsnContentException("aODFRecordLength out of bounds.");
				}
				if (this.aODFRecordLength.HasValue)
					WriteIntegerImplicit(Writer, 6, this.aODFRecordLength.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RecordInfo _Typed)) return false;
			if (this.GetType() == typeof(RecordInfo) && Object.GetType() != typeof(RecordInfo)) return Object.Equals(this);
			if (!AreEqual(this.oDFRecordLength, _Typed.oDFRecordLength)) return false;
			if (!AreEqual(this.prKDFRecordLength, _Typed.prKDFRecordLength)) return false;
			if (!AreEqual(this.puKDFRecordLength, _Typed.puKDFRecordLength)) return false;
			if (!AreEqual(this.sKDFRecordLength, _Typed.sKDFRecordLength)) return false;
			if (!AreEqual(this.cDFRecordLength, _Typed.cDFRecordLength)) return false;
			if (!AreEqual(this.dODFRecordLength, _Typed.dODFRecordLength)) return false;
			if (!AreEqual(this.aODFRecordLength, _Typed.aODFRecordLength)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.oDFRecordLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.prKDFRecordLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.puKDFRecordLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sKDFRecordLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cDFRecordLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dODFRecordLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aODFRecordLength);
			return _Result;
		}
	}

	public partial class AlgorithmInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger reference;
		public System.Numerics.BigInteger algorithm;
		public object parameters;
		public Operations supportedOperations;
		public Asn1.ObjectId algId;
		public System.Numerics.BigInteger? algRef;

		public static AlgorithmInfo Create(Asn1F.AsnReader Reader)
		{
			AlgorithmInfo _Result = new AlgorithmInfo();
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
			this.reference = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
				throw new Asn1F.AsnContentException("reference out of bounds.");
			this.algorithm = ReadInteger(Reader);
			this.parameters = ReadAny(Reader);
			this.supportedOperations = ReadEnumeration<Operations>(Reader);
			TryReadObjectId(Reader, this.algId, out this.algId);
			TryReadInteger(Reader, this.algRef, out this.algRef);
			if (!(this.algRef is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.algRef, _DefinedValues.algRefInSet)))
					throw new Asn1F.AsnContentException("algRef out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AlgorithmInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AlgorithmInfo();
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
				if (!(Asn1.Construct.CheckInSet(this.reference, _DefinedValues.referenceInSet)))
					throw new Asn1F.AsnContentException("reference out of bounds.");
				WriteInteger(Writer, this.reference);
				WriteInteger(Writer, this.algorithm);
				WriteAny(Writer, this.parameters);
				WriteBitString(Writer, this.supportedOperations);
				if (!(this.algId is null))
					WriteObjectId(Writer, this.algId);
				if (!(this.algRef is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.algRef, _DefinedValues.algRefInSet)))
						throw new Asn1F.AsnContentException("algRef out of bounds.");
				}
				if (this.algRef.HasValue)
					WriteInteger(Writer, this.algRef.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AlgorithmInfo _Typed)) return false;
			if (this.GetType() == typeof(AlgorithmInfo) && Object.GetType() != typeof(AlgorithmInfo)) return Object.Equals(this);
			if (!AreEqual(this.reference, _Typed.reference)) return false;
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqual(this.parameters, _Typed.parameters)) return false;
			if (!AreEqual(this.supportedOperations, _Typed.supportedOperations)) return false;
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.algRef, _Typed.algRef)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.supportedOperations);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algRef);
			return _Result;
		}
	}

	public partial class PKCS15_ALGORITHM : Asn1.Construct
	{
		public System.Numerics.BigInteger id;
		public object Parameters;
		public Operations[] Operations;
		public Asn1.ObjectId objectIdentifier;

		public PKCS15_ALGORITHM()
		{
		}

		public static PKCS15_ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			PKCS15_ALGORITHM _Result = new PKCS15_ALGORITHM();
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
			this.id = ReadIntegerImplicit(Reader, 0);
			this.Parameters = ReadAnyExplicit(Reader, 1);
			this.Operations = ReadArrayImplicit<Operations>(Reader, 2, (Asn1F.AsnReader _Reader1, out Operations? _Item1) => TryReadEnumeration<Waher.Security.PKCS.Certificates.PKCS_15.Operations>(_Reader1, Asn1F.UniversalTagNumber.BitString, default, out _Item1));
			TryReadObjectIdImplicit(Reader, 3, this.objectIdentifier, out this.objectIdentifier);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKCS15_ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKCS15_ALGORITHM();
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
				WriteIntegerImplicit(Writer, 0, this.id);
				WriteAnyExplicit(Writer, 1, this.Parameters);
				WriteArrayImplicit(Writer, 2, this.Operations, (Asn1F.AsnWriter _Writer1, Operations _Item1) => WriteBitString(_Writer1, _Item1));
				if (!(this.objectIdentifier is null))
					WriteObjectIdImplicit(Writer, 3, this.objectIdentifier);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKCS15_ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(PKCS15_ALGORITHM) && Object.GetType() != typeof(PKCS15_ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Parameters, _Typed.Parameters)) return false;
			if (!AreEqual(this.Operations, _Typed.Operations)) return false;
			if (!AreEqual(this.objectIdentifier, _Typed.objectIdentifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Parameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Operations);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectIdentifier);
			return _Result;
		}
	}

	public interface IPKCS15_OPAQUE_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class PKCS15_OPAQUE_Type : TYPE_IDENTIFIER_Type, IPKCS15_OPAQUE_Type
	{
	}

	[System.Flags]
	public enum Operations
	{
		compute_checksum = 1,
		compute_signature = 2,
		verify_checksum = 4,
		verify_signature = 8,
		encipher = 16,
		decipher = 32,
		hash = 64,
		generate_key = 128
	}

	public partial class pkcs15_alg_null : PKCS15_ALGORITHM
	{
		public pkcs15_alg_null()
		{
			this.Parameters = default(object);
			this.Operations = new Waher.Security.PKCS.Certificates.PKCS_15.Operations[] { Waher.Security.PKCS.Certificates.PKCS_15.Operations.generate_key };
			this.id = -1;
		}

		public new static pkcs15_alg_null Create(Asn1F.AsnReader Reader)
		{
			pkcs15_alg_null _Result = new pkcs15_alg_null();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkcs15_alg_null _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkcs15_alg_null();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class LastUpdate : Asn1.Construct
	{
		public enum _Options
		{
			generalizedTime,
			referencedTime
		}

		public _Options _choice;
		public System.DateTimeOffset? generalizedTime;
		public ReferencedValue referencedTime;

		public static LastUpdate Create(Asn1F.AsnReader Reader)
		{
			LastUpdate _Result = new LastUpdate();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 24: // GeneralizedTime
				case 56: // GeneralizedTime, constructed
					this.generalizedTime = ReadGeneralizedTime(Reader);
					this._choice = _Options.generalizedTime;
					break;

				case 19: // PrintableString
				case 22: // IA5String
				case 48: // SequenceOf, constructed
				case 51: // PrintableString, constructed
				case 54: // IA5String, constructed
				case 163: // CONTEXT SPECIFIC [3], constructed
					this.referencedTime = ReferencedValue.Create(Reader);
					this._choice = _Options.referencedTime;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LastUpdate _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 19:
				case 22:
				case 24:
				case 48:
				case 51:
				case 54:
				case 56:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new LastUpdate();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.generalizedTime:
					if (this.generalizedTime.HasValue)
						WriteGeneralizedTime(Writer, this.generalizedTime.Value);
					break;

				case _Options.referencedTime:
					if (!(this.referencedTime is null))
						this.referencedTime.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LastUpdate _Typed)) return false;
			if (this.GetType() == typeof(LastUpdate) && Object.GetType() != typeof(LastUpdate)) return Object.Equals(this);
			if (!AreEqual(this.generalizedTime, _Typed.generalizedTime)) return false;
			if (!AreEqual(this.referencedTime, _Typed.referencedTime)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.generalizedTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referencedTime);
			return _Result;
		}
	}

	public partial class EncryptedContentInfo : Asn1.Construct
	{
		public Asn1.ObjectId contentType;
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier contentEncryptionAlgorithm;
		public byte[] encryptedContent;

		public static Waher.Security.PKCS.Certificates.PKCS_15.EncryptedContentInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_15.EncryptedContentInfo _Result = new Waher.Security.PKCS.Certificates.PKCS_15.EncryptedContentInfo();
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
			this.contentType = ReadObjectId(Reader);
			this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
			TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_15.EncryptedContentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_15.EncryptedContentInfo();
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
				WriteObjectId(Writer, this.contentType);
				this.contentEncryptionAlgorithm.Write(Writer);
				if (!(this.encryptedContent is null))
					WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedContentInfo _Typed)) return false;
			if (this.GetType() == typeof(EncryptedContentInfo) && Object.GetType() != typeof(EncryptedContentInfo)) return Object.Equals(this);
			if (!AreEqual(this.contentType, _Typed.contentType)) return false;
			if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
			return _Result;
		}
	}

	public partial class PKCS15Token : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			v1 = 0
		}

		public versionEnum version;
		public KeyManagementInfoSeq[] keyManagementInfo;
		public PKCS15Objects[] pkcs15Objects;

		public static PKCS15Token Create(Asn1F.AsnReader Reader)
		{
			PKCS15Token _Result = new PKCS15Token();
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
			this.version = ReadEnumeration<versionEnum>(Reader);
			if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet29)))
				throw new Asn1F.AsnContentException("version out of bounds.");
			TryReadArrayImplicit<KeyManagementInfoSeq>(Reader, 0, (Asn1F.AsnReader _Reader1, out KeyManagementInfoSeq _Item1) => KeyManagementInfoSeq.TryCreate(_Reader1, out _Item1), this.keyManagementInfo, out this.keyManagementInfo);
			this.pkcs15Objects = ReadSequenceOf<PKCS15Objects>(Reader, (Asn1F.AsnReader _Reader1, out PKCS15Objects _Item1) => PKCS15Objects.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKCS15Token _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKCS15Token();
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
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet29)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				WriteInteger(Writer, (long)this.version);
				if (!(this.keyManagementInfo is null))
					WriteArrayImplicit(Writer, 0, this.keyManagementInfo, (Asn1F.AsnWriter _Writer1, KeyManagementInfoSeq _Item1) => _Item1.Write(_Writer1));
				WriteArray(Writer, this.pkcs15Objects, (Asn1F.AsnWriter _Writer1, PKCS15Objects _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKCS15Token _Typed)) return false;
			if (this.GetType() == typeof(PKCS15Token) && Object.GetType() != typeof(PKCS15Token)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.keyManagementInfo, _Typed.keyManagementInfo)) return false;
			if (!AreEqual(this.pkcs15Objects, _Typed.pkcs15Objects)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyManagementInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pkcs15Objects);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.9.25.1":   // pKCS15Token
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

	public partial class KeyManagementInfoSeq : Asn1.Construct
	{
		public partial class keyInfoChoice : Asn1.Construct
		{
			public enum _Options
			{
				recipientInfo,
				passwordInfo
			}

			public _Options _choice;
			public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo recipientInfo;
			public PasswordInfo passwordInfo;

			public static keyInfoChoice Create(Asn1F.AsnReader Reader)
			{
				keyInfoChoice _Result = new keyInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
					case 161: // CONTEXT SPECIFIC [1], constructed
					case 162: // CONTEXT SPECIFIC [2], constructed
						this.recipientInfo = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.Create(Reader);
						this._choice = _Options.recipientInfo;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.passwordInfo = ReadConstructImplicit<PasswordInfo>(Reader, 0);
						this._choice = _Options.passwordInfo;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out keyInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 48:
					case 160:
					case 161:
					case 162:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new keyInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.recipientInfo:
						if (!(this.recipientInfo is null))
							this.recipientInfo.Write(Writer);
						break;

					case _Options.passwordInfo:
						if (!(this.passwordInfo is null))
							WriteConstructImplicit(Writer, 0, this.passwordInfo);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is keyInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(keyInfoChoice) && Object.GetType() != typeof(keyInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.recipientInfo, _Typed.recipientInfo)) return false;
				if (!AreEqual(this.passwordInfo, _Typed.passwordInfo)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfo);
				_Result ^= _Result << 5 ^ CalcHashCode(this.passwordInfo);
				return _Result;
			}
		}

		public byte[] keyId;
		public keyInfoChoice keyInfo;

		public static KeyManagementInfoSeq Create(Asn1F.AsnReader Reader)
		{
			KeyManagementInfoSeq _Result = new KeyManagementInfoSeq();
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
			this.keyId = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.keyId, _DefinedValues.keyIdSize)))
				throw new Asn1F.AsnContentException("keyId out of bounds.");
			this.keyInfo = keyInfoChoice.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KeyManagementInfoSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KeyManagementInfoSeq();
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
				if (!(Asn1.Construct.CheckSize(this.keyId, _DefinedValues.keyIdSize)))
					throw new Asn1F.AsnContentException("keyId out of bounds.");
				WriteOctetString(Writer, this.keyId);
				this.keyInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KeyManagementInfoSeq _Typed)) return false;
			if (this.GetType() == typeof(KeyManagementInfoSeq) && Object.GetType() != typeof(KeyManagementInfoSeq)) return Object.Equals(this);
			if (!AreEqual(this.keyId, _Typed.keyId)) return false;
			if (!AreEqual(this.keyInfo, _Typed.keyInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyInfo);
			return _Result;
		}
	}

	public partial class PasswordInfo : Asn1.Construct
	{
		public string hint;
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier algId;

		public static PasswordInfo Create(Asn1F.AsnReader Reader)
		{
			PasswordInfo _Result = new PasswordInfo();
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
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.hint, out this.hint);
			if (!(this.hint is null))
			{
				if (!(Asn1.Construct.CheckSize(this.hint, _DefinedValues.hintSize)))
					throw new Asn1F.AsnContentException("hint out of bounds.");
			}
			this.algId = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PasswordInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PasswordInfo();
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
				if (!(this.hint is null))
				{
					if (!(Asn1.Construct.CheckSize(this.hint, _DefinedValues.hintSize)))
						throw new Asn1F.AsnContentException("hint out of bounds.");
				}
				if (!(this.hint is null))
					WriteString(Writer, this.hint, Asn1F.UniversalTagNumber.UTF8String);
				this.algId.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PasswordInfo _Typed)) return false;
			if (this.GetType() == typeof(PasswordInfo) && Object.GetType() != typeof(PasswordInfo)) return Object.Equals(this);
			if (!AreEqual(this.hint, _Typed.hint)) return false;
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			return _Result;
		}
	}

	public partial class CMS3DESwrapValue : Waher.Security.PKCS.Certificates.PKCS5v2_1.ALGORITHM_IDENTIFIER_Type
	{
		public object Value;

		public static CMS3DESwrapValue Create(Asn1F.AsnReader Reader)
		{
			CMS3DESwrapValue _Result = new CMS3DESwrapValue();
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
			if (!(Object is CMS3DESwrapValue)) return false;
			if (this.GetType() == typeof(CMS3DESwrapValue) && Object.GetType() != typeof(CMS3DESwrapValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.16.3.6":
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

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER
	{
		public unnamed1()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax._DefinedValues.id_alg_CMS3DESwrap;
		}

		public new static unnamed1 Create(Asn1F.AsnReader Reader)
		{
			unnamed1 _Result = new unnamed1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKCS5v2_1.ALGORITHM_IDENTIFIER_Type
		{
			public System.Numerics.BigInteger Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
				if (!(Object is TypeValue _Typed)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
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
					case "1.2.840.113549.1.9.16.3.7":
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

		public unnamed2()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax._DefinedValues.id_alg_CMSRC2wrap;
		}

		public new static unnamed2 Create(Asn1F.AsnReader Reader)
		{
			unnamed2 _Result = new unnamed2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed4 : Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKCS5v2_1.ALGORITHM_IDENTIFIER_Type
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
					case "1.3.6.1.5.5.8.1.2":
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

		public unnamed4()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax._DefinedValues.hMAC_SHA1;
		}

		public new static unnamed4 Create(Asn1F.AsnReader Reader)
		{
			unnamed4 _Result = new unnamed4();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed4 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed4();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed5 : Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKCS5v2_1.ALGORITHM_IDENTIFIER_Type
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
					case "1.3.14.3.2.26":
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

		public unnamed5()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax._DefinedValues.sha_1;
		}

		public new static unnamed5 Create(Asn1F.AsnReader Reader)
		{
			unnamed5 _Result = new unnamed5();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed5 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed5();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DDO : Asn1.Construct
	{
		public Asn1.ObjectId oid;
		public Path odfPath;
		public Path tokenInfoPath;
		public Path unusedPath;

		public static DDO Create(Asn1F.AsnReader Reader)
		{
			DDO _Result = new DDO();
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
			this.oid = ReadObjectId(Reader);
			Path.TryCreate(Reader, out this.odfPath);
			if (!(this.odfPath is null))
			{
				if (!((!(this.odfPath.index is null) && !(this.odfPath.length is null)) || (this.odfPath.index is null && this.odfPath.length is null)))
					throw new Asn1F.AsnContentException("odfPath out of bounds.");
			}
			TryReadConstructImplicit<Path>(Reader, 0, this.tokenInfoPath, out this.tokenInfoPath);
			if (!(this.tokenInfoPath is null))
			{
				if (!((!(this.tokenInfoPath.index is null) && !(this.tokenInfoPath.length is null)) || (this.tokenInfoPath.index is null && this.tokenInfoPath.length is null)))
					throw new Asn1F.AsnContentException("tokenInfoPath out of bounds.");
			}
			TryReadConstructImplicit<Path>(Reader, 1, this.unusedPath, out this.unusedPath);
			if (!(this.unusedPath is null))
			{
				if (!((!(this.unusedPath.index is null) && !(this.unusedPath.length is null)) || (this.unusedPath.index is null && this.unusedPath.length is null)))
					throw new Asn1F.AsnContentException("unusedPath out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DDO _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DDO();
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
				WriteObjectId(Writer, this.oid);
				if (!(this.odfPath is null))
				{
					if (!((!(this.odfPath.index is null) && !(this.odfPath.length is null)) || (this.odfPath.index is null && this.odfPath.length is null)))
						throw new Asn1F.AsnContentException("odfPath out of bounds.");
				}
				if (!(this.odfPath is null))
					this.odfPath.Write(Writer);
				if (!(this.tokenInfoPath is null))
				{
					if (!((!(this.tokenInfoPath.index is null) && !(this.tokenInfoPath.length is null)) || (this.tokenInfoPath.index is null && this.tokenInfoPath.length is null)))
						throw new Asn1F.AsnContentException("tokenInfoPath out of bounds.");
				}
				if (!(this.tokenInfoPath is null))
					WriteConstructImplicit(Writer, 0, this.tokenInfoPath);
				if (!(this.unusedPath is null))
				{
					if (!((!(this.unusedPath.index is null) && !(this.unusedPath.length is null)) || (this.unusedPath.index is null && this.unusedPath.length is null)))
						throw new Asn1F.AsnContentException("unusedPath out of bounds.");
				}
				if (!(this.unusedPath is null))
					WriteConstructImplicit(Writer, 1, this.unusedPath);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DDO _Typed)) return false;
			if (this.GetType() == typeof(DDO) && Object.GetType() != typeof(DDO)) return Object.Equals(this);
			if (!AreEqual(this.oid, _Typed.oid)) return false;
			if (!AreEqual(this.odfPath, _Typed.odfPath)) return false;
			if (!AreEqual(this.tokenInfoPath, _Typed.tokenInfoPath)) return false;
			if (!AreEqual(this.unusedPath, _Typed.unusedPath)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.oid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.odfPath);
			_Result ^= _Result << 5 ^ CalcHashCode(this.tokenInfoPath);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unusedPath);
			return _Result;
		}
	}

	public partial class DIRRecord : Asn1.Construct
	{
		public byte[] aid;
		public string label;
		public byte[] path;
		public DDO ddo;

		public static DIRRecord Create(Asn1F.AsnReader Reader)
		{
			DIRRecord _Result = new DIRRecord();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.aid = ReadOctetStringImplicit(Reader, ApplicationTag(15));
			TryReadStringImplicit(Reader, ApplicationTag(16), Asn1F.UniversalTagNumber.UTF8String, this.label, out this.label);
			this.path = ReadOctetStringImplicit(Reader, ApplicationTag(17));
			TryReadConstructImplicit<DDO>(Reader, ApplicationTag(19), this.ddo, out this.ddo);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DIRRecord _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1)))
			{
				_Result = null;
				return false;
			}

			_Result = new DIRRecord();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetStringImplicit(Writer, ApplicationTag(15), this.aid);
				if (!(this.label is null))
					WriteStringImplicit(Writer, ApplicationTag(16), this.label, Asn1F.UniversalTagNumber.UTF8String);
				WriteOctetStringImplicit(Writer, ApplicationTag(17), this.path);
				if (!(this.ddo is null))
					WriteConstructImplicit(Writer, ApplicationTag(19), this.ddo);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DIRRecord _Typed)) return false;
			if (this.GetType() == typeof(DIRRecord) && Object.GetType() != typeof(DIRRecord)) return Object.Equals(this);
			if (!AreEqual(this.aid, _Typed.aid)) return false;
			if (!AreEqual(this.label, _Typed.label)) return false;
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.ddo, _Typed.ddo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.aid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.label);
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ddo);
			return _Result;
		}
	}

	public partial class UnusedSpace : Asn1.Construct
	{
		public Path path;
		public byte[] authId;
		public AccessControlRule[] accessControlRules;

		public static UnusedSpace Create(Asn1F.AsnReader Reader)
		{
			UnusedSpace _Result = new UnusedSpace();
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
			this.path = Path.Create(Reader);
			if (!(!(this.path.index is null) && !(this.path.length is null)))
				throw new Asn1F.AsnContentException("path out of bounds.");
			if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
				throw new Asn1F.AsnContentException("path out of bounds.");
			TryReadOctetString(Reader, this.authId, out this.authId);
			if (!(this.authId is null))
			{
				if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
					throw new Asn1F.AsnContentException("authId out of bounds.");
			}
			TryReadSequenceOf<AccessControlRule>(Reader, (Asn1F.AsnReader _Reader1, out AccessControlRule _Item1) => AccessControlRule.TryCreate(_Reader1, out _Item1), this.accessControlRules, out this.accessControlRules);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UnusedSpace _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UnusedSpace();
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
				if (!(!(this.path.index is null) && !(this.path.length is null)))
					throw new Asn1F.AsnContentException("path out of bounds.");
				if (!((!(this.path.index is null) && !(this.path.length is null)) || (this.path.index is null && this.path.length is null)))
					throw new Asn1F.AsnContentException("path out of bounds.");
				this.path.Write(Writer);
				if (!(this.authId is null))
				{
					if (!(Asn1.Construct.CheckSize(this.authId, _DefinedValues.authIdSize)))
						throw new Asn1F.AsnContentException("authId out of bounds.");
				}
				if (!(this.authId is null))
					WriteOctetString(Writer, this.authId);
				if (!(this.accessControlRules is null))
					WriteArray(Writer, this.accessControlRules, (Asn1F.AsnWriter _Writer1, AccessControlRule _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UnusedSpace _Typed)) return false;
			if (this.GetType() == typeof(UnusedSpace) && Object.GetType() != typeof(UnusedSpace)) return Object.Equals(this);
			if (!AreEqual(this.path, _Typed.path)) return false;
			if (!AreEqual(this.authId, _Typed.authId)) return false;
			if (!AreEqual(this.accessControlRules, _Typed.accessControlRules)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessControlRules);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
