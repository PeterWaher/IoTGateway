using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKIX1Implicit_2009;
using Waher.Security.PKCS.Certificates.PKIXAlgs_2009;
using Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009;
using Waher.Security.PKCS.Certificates.PKIX_X400Address_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\PKIX1Explicit-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX1Explicit_2009
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_pkix = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7 /* pkix */);
		public static readonly Asn1.ObjectId id_pe = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_pkix, 1);
		public static readonly Asn1.ObjectId id_qt = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_pkix, 2);
		public static readonly Asn1.ObjectId id_kp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_pkix, 3);
		public static readonly Asn1.ObjectId id_ad = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_pkix, 48);
		public static readonly Asn1.ObjectId id_qt_cps = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_qt, 1);
		public static readonly Asn1.ObjectId id_qt_unotice = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_qt, 2);
		public static readonly Asn1.ObjectId id_ad_ocsp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_ad, 1);
		public static readonly Asn1.ObjectId id_ad_caIssuers = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_ad, 2);
		public static readonly Asn1.ObjectId id_ad_timeStamping = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_ad, 3);
		public static readonly Asn1.ObjectId id_ad_caRepository = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_ad, 5);
		public static readonly Asn1.ObjectId id_at = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 5 /* ds */, 4);
		public static readonly Asn1.ObjectId id_at_name = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 41);
		public static readonly Asn1.ObjectId id_at_surname = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 4);
		public static readonly Asn1.ObjectId id_at_givenName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 42);
		public static readonly Asn1.ObjectId id_at_initials = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 43);
		public static readonly Asn1.ObjectId id_at_generationQualifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 44);
		public static readonly Asn1.ObjectId id_at_commonName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 3);
		public static readonly Asn1.ObjectId id_at_localityName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 7);
		public static readonly Asn1.ObjectId id_at_stateOrProvinceName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 8);
		public static readonly Asn1.ObjectId id_at_organizationName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 10);
		public static readonly Asn1.ObjectId id_at_organizationalUnitName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 11);
		public static readonly Asn1.ObjectId id_at_title = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 12);
		public static readonly Asn1.ObjectId id_at_dnQualifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 46);
		public static readonly Asn1.ObjectId id_at_countryName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 6);
		public static readonly Asn1.ObjectId id_at_serialNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 5);
		public static readonly Asn1.ObjectId id_at_pseudonym = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at, 65);
		public static readonly Asn1.ObjectId id_domainComponent = new Asn1.ObjectId(0 /* itu_t */, 9 /* data */, 2342 /* pss */, 19200300 /* ucl */, 100 /* pilot */, 1 /* pilotAttributeType */, 25);
		public static readonly Asn1.ObjectId pkcs_9 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9);
		public static readonly Asn1.ObjectId id_emailAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.pkcs_9, 1);
		public static readonly System.Numerics.BigInteger ub_state_name = 128;
		public static readonly System.Numerics.BigInteger ub_organization_name = 64;
		public static readonly System.Numerics.BigInteger ub_organizational_unit_name = 64;
		public static readonly System.Numerics.BigInteger ub_title = 64;
		public static readonly System.Numerics.BigInteger ub_serial_number = 64;
		public static readonly System.Numerics.BigInteger ub_pseudonym = 128;
		public static readonly System.Numerics.BigInteger ub_emailaddress_length = 255;
		public static readonly System.Numerics.BigInteger ub_locality_name = 128;
		public static readonly System.Numerics.BigInteger ub_common_name = 64;
		public static readonly System.Numerics.BigInteger ub_name = 32768;
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet teletexStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet printableStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet bmpStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet universalStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet teletexStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet printableStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet bmpStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet universalStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet teletexStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet printableStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet bmpStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet universalStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet teletexStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet printableStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet bmpStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet universalStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet teletexStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet printableStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet bmpStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet universalStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet teletexStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet printableStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet bmpStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet universalStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet teletexStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet printableStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet bmpStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet universalStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet teletexStringSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet printableStringSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet bmpStringSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet universalStringSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet uTF8StringSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet teletexStringSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet printableStringSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet bmpStringSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet universalStringSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet uTF8StringSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_serial_number);
		public static readonly Asn1.Construct.ISet teletexStringSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet printableStringSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet bmpStringSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet universalStringSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet uTF8StringSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet TypeSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.ub_emailaddress_length);
		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE[] SupportedAttributes = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE[]
		{
			new at_name(),
			new at_surname(),
			new at_givenName(),
			new at_initials(),
			new at_generationQualifier(),
			new at_x520CommonName(),
			new at_x520LocalityName(),
			new at_x520StateOrProvinceName(),
			new at_x520OrganizationName(),
			new at_x520OrganizationalUnitName(),
			new at_x520Title(),
			new at_x520dnQualifier(),
			new at_x520countryName(),
			new at_x520SerialNumber(),
			new at_x520Pseudonym(),
			new at_domainComponent(),
			new at_emailAddress()
		};
		public static readonly Asn1.Construct.ISet extensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static SIGNATURE_ALGORITHM[] SignatureAlgorithms = new SIGNATURE_ALGORITHM[]
		{
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_rsaWithMD2(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_rsaWithMD5(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_rsaWithSHA1(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_dsaWithSHA1(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_ecdsaWithSHA1(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_dsaWithSHA224(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_dsaWithSHA256(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_ecdsaWithSHA224(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_ecdsaWithSHA256(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_ecdsaWithSHA384(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.sa_ecdsaWithSHA512(),
			new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.sa_rsaSSA_PSS()
		};
		public static readonly Asn1.Construct.ISet revokedCertificatesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlEntryExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static PUBLIC_KEY[] PublicKeyAlgorithms = new PUBLIC_KEY[]
		{
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_rsa(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_dsa(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_dh(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_kea(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_ec(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_ecDH(),
			new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.pk_ecMQV(),
			new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.pk_rsaSSA_PSS(),
			new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.pk_rsaES_OAEP()
		};
	}

	public partial class at_name : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_name()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_name;
		}

		public new static at_name Create(Asn1F.AsnReader Reader)
		{
			at_name _Result = new at_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_surname : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_surname()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_surname;
		}

		public new static at_surname Create(Asn1F.AsnReader Reader)
		{
			at_surname _Result = new at_surname();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_surname _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_surname();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_givenName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_givenName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_givenName;
		}

		public new static at_givenName Create(Asn1F.AsnReader Reader)
		{
			at_givenName _Result = new at_givenName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_givenName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_givenName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_initials : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_initials()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_initials;
		}

		public new static at_initials Create(Asn1F.AsnReader Reader)
		{
			at_initials _Result = new at_initials();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_initials _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_initials();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_generationQualifier : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_generationQualifier()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_generationQualifier;
		}

		public new static at_generationQualifier Create(Asn1F.AsnReader Reader)
		{
			at_generationQualifier _Result = new at_generationQualifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_generationQualifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_generationQualifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X520name : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
	{
		public enum _Options
		{
			teletexString,
			printableString,
			bmpString,
			universalString,
			uTF8String
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string bmpString;
		public string universalString;
		public string uTF8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 20: // TeletexString
				case 52: // TeletexString, constructed
					this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					this._choice = _Options.teletexString;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					this._choice = _Options.printableString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					this._choice = _Options.uTF8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 19:
				case 20:
				case 28:
				case 30:
				case 44:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520name();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.teletexString:
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					if (!(this.teletexString is null))
						WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
					break;

				case _Options.printableString:
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					if (!(this.printableString is null))
						WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.uTF8String:
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					if (!(this.uTF8String is null))
						WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520name _Typed)) return false;
			if (this.GetType() == typeof(X520name) && Object.GetType() != typeof(X520name)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.41":   // at-name
				case "2.5.4.4":   // at-surname
				case "2.5.4.42":   // at-givenName
				case "2.5.4.43":   // at-initials
				case "2.5.4.44":   // at-generationQualifier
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

	public partial class at_x520CommonName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_x520CommonName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520CommonName();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_commonName;
		}

		public new static at_x520CommonName Create(Asn1F.AsnReader Reader)
		{
			at_x520CommonName _Result = new at_x520CommonName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520CommonName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520CommonName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X520CommonName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
	{
		public enum _Options
		{
			teletexString,
			printableString,
			bmpString,
			universalString,
			uTF8String
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string bmpString;
		public string universalString;
		public string uTF8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520CommonName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520CommonName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520CommonName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 20: // TeletexString
				case 52: // TeletexString, constructed
					this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize2)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					this._choice = _Options.teletexString;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize2)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					this._choice = _Options.printableString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize2)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize2)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize2)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					this._choice = _Options.uTF8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520CommonName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 19:
				case 20:
				case 28:
				case 30:
				case 44:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520CommonName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.teletexString:
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize2)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					if (!(this.teletexString is null))
						WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
					break;

				case _Options.printableString:
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize2)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					if (!(this.printableString is null))
						WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize2)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize2)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.uTF8String:
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize2)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					if (!(this.uTF8String is null))
						WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520CommonName _Typed)) return false;
			if (this.GetType() == typeof(X520CommonName) && Object.GetType() != typeof(X520CommonName)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.3":   // at-x520CommonName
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

	public partial class at_x520LocalityName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public at_x520LocalityName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520LocalityName();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_localityName;
		}

		public new static at_x520LocalityName Create(Asn1F.AsnReader Reader)
		{
			at_x520LocalityName _Result = new at_x520LocalityName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520LocalityName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520LocalityName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X520LocalityName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
	{
		public enum _Options
		{
			teletexString,
			printableString,
			bmpString,
			universalString,
			uTF8String
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string bmpString;
		public string universalString;
		public string uTF8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520LocalityName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520LocalityName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520LocalityName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 20: // TeletexString
				case 52: // TeletexString, constructed
					this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize3)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					this._choice = _Options.teletexString;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize3)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					this._choice = _Options.printableString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize3)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize3)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					this._choice = _Options.uTF8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520LocalityName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 19:
				case 20:
				case 28:
				case 30:
				case 44:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520LocalityName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.teletexString:
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize3)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					if (!(this.teletexString is null))
						WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
					break;

				case _Options.printableString:
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize3)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					if (!(this.printableString is null))
						WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize3)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.uTF8String:
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize3)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					if (!(this.uTF8String is null))
						WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520LocalityName _Typed)) return false;
			if (this.GetType() == typeof(X520LocalityName) && Object.GetType() != typeof(X520LocalityName)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.7":   // at-x520LocalityName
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

	public partial class at_x520StateOrProvinceName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public enum _Options
			{
				teletexString,
				printableString,
				bmpString,
				universalString,
				uTF8String
			}

			public _Options _choice;
			public string teletexString;
			public string printableString;
			public string bmpString;
			public string universalString;
			public string uTF8String;

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 20: // TeletexString
					case 52: // TeletexString, constructed
						this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize4)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize4)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize4)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize4)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize4)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 12:
					case 19:
					case 20:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize4)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize4)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize4)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize4)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize4)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						if (!(this.uTF8String is null))
							WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
				if (!AreEqual(this.printableString, _Typed.printableString)) return false;
				if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
				if (!AreEqual(this.universalString, _Typed.universalString)) return false;
				if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.4.8":   // at-x520StateOrProvinceName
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

		public at_x520StateOrProvinceName()
		{
			this.Type = new TypeChoice();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_stateOrProvinceName;
		}

		public new static at_x520StateOrProvinceName Create(Asn1F.AsnReader Reader)
		{
			at_x520StateOrProvinceName _Result = new at_x520StateOrProvinceName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520StateOrProvinceName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520StateOrProvinceName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X520StateOrProvinceName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			bmpString,
			universalString,
			uTF8String
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string bmpString;
		public string universalString;
		public string uTF8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520StateOrProvinceName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520StateOrProvinceName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520StateOrProvinceName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 20: // TeletexString
				case 52: // TeletexString, constructed
					this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize5)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					this._choice = _Options.teletexString;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize5)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					this._choice = _Options.printableString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize5)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize5)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize5)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					this._choice = _Options.uTF8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520StateOrProvinceName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 19:
				case 20:
				case 28:
				case 30:
				case 44:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520StateOrProvinceName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.teletexString:
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize5)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					if (!(this.teletexString is null))
						WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
					break;

				case _Options.printableString:
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize5)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					if (!(this.printableString is null))
						WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize5)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize5)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.uTF8String:
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize5)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					if (!(this.uTF8String is null))
						WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520StateOrProvinceName _Typed)) return false;
			if (this.GetType() == typeof(X520StateOrProvinceName) && Object.GetType() != typeof(X520StateOrProvinceName)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
			return _Result;
		}
	}

	public partial class at_x520OrganizationName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public enum _Options
			{
				teletexString,
				printableString,
				bmpString,
				universalString,
				uTF8String
			}

			public _Options _choice;
			public string teletexString;
			public string printableString;
			public string bmpString;
			public string universalString;
			public string uTF8String;

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 20: // TeletexString
					case 52: // TeletexString, constructed
						this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize6)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize6)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize6)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize6)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize6)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 12:
					case 19:
					case 20:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize6)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize6)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize6)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize6)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize6)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						if (!(this.uTF8String is null))
							WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
				if (!AreEqual(this.printableString, _Typed.printableString)) return false;
				if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
				if (!AreEqual(this.universalString, _Typed.universalString)) return false;
				if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.4.10":   // at-x520OrganizationName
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

		public at_x520OrganizationName()
		{
			this.Type = new TypeChoice();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_organizationName;
		}

		public new static at_x520OrganizationName Create(Asn1F.AsnReader Reader)
		{
			at_x520OrganizationName _Result = new at_x520OrganizationName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520OrganizationName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520OrganizationName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X520OrganizationName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			bmpString,
			universalString,
			uTF8String
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string bmpString;
		public string universalString;
		public string uTF8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 20: // TeletexString
				case 52: // TeletexString, constructed
					this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize7)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					this._choice = _Options.teletexString;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize7)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					this._choice = _Options.printableString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize7)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize7)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize7)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					this._choice = _Options.uTF8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 19:
				case 20:
				case 28:
				case 30:
				case 44:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.teletexString:
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize7)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					if (!(this.teletexString is null))
						WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
					break;

				case _Options.printableString:
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize7)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					if (!(this.printableString is null))
						WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize7)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize7)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.uTF8String:
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize7)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					if (!(this.uTF8String is null))
						WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520OrganizationName _Typed)) return false;
			if (this.GetType() == typeof(X520OrganizationName) && Object.GetType() != typeof(X520OrganizationName)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
			return _Result;
		}
	}

	public partial class at_x520OrganizationalUnitName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public enum _Options
			{
				teletexString,
				printableString,
				bmpString,
				universalString,
				uTF8String
			}

			public _Options _choice;
			public string teletexString;
			public string printableString;
			public string bmpString;
			public string universalString;
			public string uTF8String;

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 20: // TeletexString
					case 52: // TeletexString, constructed
						this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize8)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize8)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize8)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize8)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize8)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 12:
					case 19:
					case 20:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize8)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize8)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize8)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize8)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize8)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						if (!(this.uTF8String is null))
							WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
				if (!AreEqual(this.printableString, _Typed.printableString)) return false;
				if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
				if (!AreEqual(this.universalString, _Typed.universalString)) return false;
				if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.4.11":   // at-x520OrganizationalUnitName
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

		public at_x520OrganizationalUnitName()
		{
			this.Type = new TypeChoice();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_organizationalUnitName;
		}

		public new static at_x520OrganizationalUnitName Create(Asn1F.AsnReader Reader)
		{
			at_x520OrganizationalUnitName _Result = new at_x520OrganizationalUnitName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520OrganizationalUnitName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520OrganizationalUnitName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X520OrganizationalUnitName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			bmpString,
			universalString,
			uTF8String
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string bmpString;
		public string universalString;
		public string uTF8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationalUnitName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationalUnitName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationalUnitName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 20: // TeletexString
				case 52: // TeletexString, constructed
					this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize9)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					this._choice = _Options.teletexString;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize9)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					this._choice = _Options.printableString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize9)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize9)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize9)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					this._choice = _Options.uTF8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationalUnitName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 19:
				case 20:
				case 28:
				case 30:
				case 44:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.X520OrganizationalUnitName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.teletexString:
					if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize9)))
						throw new Asn1F.AsnContentException("teletexString out of bounds.");
					if (!(this.teletexString is null))
						WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
					break;

				case _Options.printableString:
					if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize9)))
						throw new Asn1F.AsnContentException("printableString out of bounds.");
					if (!(this.printableString is null))
						WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize9)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize9)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.uTF8String:
					if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize9)))
						throw new Asn1F.AsnContentException("uTF8String out of bounds.");
					if (!(this.uTF8String is null))
						WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520OrganizationalUnitName _Typed)) return false;
			if (this.GetType() == typeof(X520OrganizationalUnitName) && Object.GetType() != typeof(X520OrganizationalUnitName)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
			return _Result;
		}
	}

	public partial class at_x520Title : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public enum _Options
			{
				teletexString,
				printableString,
				bmpString,
				universalString,
				uTF8String
			}

			public _Options _choice;
			public string teletexString;
			public string printableString;
			public string bmpString;
			public string universalString;
			public string uTF8String;

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 20: // TeletexString
					case 52: // TeletexString, constructed
						this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize10)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize10)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize10)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize10)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize10)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 12:
					case 19:
					case 20:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize10)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize10)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize10)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize10)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize10)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						if (!(this.uTF8String is null))
							WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
				if (!AreEqual(this.printableString, _Typed.printableString)) return false;
				if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
				if (!AreEqual(this.universalString, _Typed.universalString)) return false;
				if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.4.12":   // at-x520Title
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

		public at_x520Title()
		{
			this.Type = new TypeChoice();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_title;
		}

		public new static at_x520Title Create(Asn1F.AsnReader Reader)
		{
			at_x520Title _Result = new at_x520Title();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520Title _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520Title();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_x520dnQualifier : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.PrintableString);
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
					case "2.5.4.46":   // at-x520dnQualifier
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

		public at_x520dnQualifier()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_dnQualifier;
		}

		public new static at_x520dnQualifier Create(Asn1F.AsnReader Reader)
		{
			at_x520dnQualifier _Result = new at_x520dnQualifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520dnQualifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520dnQualifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_x520countryName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.PrintableString);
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
					case "2.5.4.6":   // at-x520countryName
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

		public at_x520countryName()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_countryName;
		}

		public new static at_x520countryName Create(Asn1F.AsnReader Reader)
		{
			at_x520countryName _Result = new at_x520countryName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520countryName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520countryName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_x520SerialNumber : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.PrintableString);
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
					case "2.5.4.5":   // at-x520SerialNumber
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

		public at_x520SerialNumber()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_serialNumber;
		}

		public new static at_x520SerialNumber Create(Asn1F.AsnReader Reader)
		{
			at_x520SerialNumber _Result = new at_x520SerialNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520SerialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520SerialNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_x520Pseudonym : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public enum _Options
			{
				teletexString,
				printableString,
				bmpString,
				universalString,
				uTF8String
			}

			public _Options _choice;
			public string teletexString;
			public string printableString;
			public string bmpString;
			public string universalString;
			public string uTF8String;

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 20: // TeletexString
					case 52: // TeletexString, constructed
						this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize11)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize11)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize11)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize11)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize11)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 12:
					case 19:
					case 20:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize11)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize11)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize11)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize11)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize11)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						if (!(this.uTF8String is null))
							WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
				if (!AreEqual(this.printableString, _Typed.printableString)) return false;
				if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
				if (!AreEqual(this.universalString, _Typed.universalString)) return false;
				if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.4.65":   // at-x520Pseudonym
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

		public at_x520Pseudonym()
		{
			this.Type = new TypeChoice();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_at_pseudonym;
		}

		public new static at_x520Pseudonym Create(Asn1F.AsnReader Reader)
		{
			at_x520Pseudonym _Result = new at_x520Pseudonym();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_x520Pseudonym _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_x520Pseudonym();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_domainComponent : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.IA5String);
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
					case "0.9.2342.19200300.100.1.25":   // at-domainComponent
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

		public at_domainComponent()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_domainComponent;
		}

		public new static at_domainComponent Create(Asn1F.AsnReader Reader)
		{
			at_domainComponent _Result = new at_domainComponent();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_domainComponent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_domainComponent();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class at_emailAddress : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.IA5String);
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
					case "1.2.840.113549.1.9.1":   // at-emailAddress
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

		public at_emailAddress()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_emailAddress;
		}

		public new static at_emailAddress Create(Asn1F.AsnReader Reader)
		{
			at_emailAddress _Result = new at_emailAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out at_emailAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new at_emailAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class Name : Asn1.Construct
	{
		public enum _Options
		{
			rdnSequence
		}

		public _Options _choice;
		public SingleAttribute[][] rdnSequence;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.rdnSequence = ReadSequenceOf<SingleAttribute[]>(Reader, (Asn1F.AsnReader _Reader1, out SingleAttribute[] _Item1) => TryReadSetOf<SingleAttribute>(_Reader1, (Asn1F.AsnReader _Reader2, out SingleAttribute _Item2) => SingleAttribute.TryCreate(_Reader2, out _Item2), default, out _Item1));
					this._choice = _Options.rdnSequence;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.rdnSequence:
					if (!(this.rdnSequence is null))
						WriteArray(Writer, this.rdnSequence, (Asn1F.AsnWriter _Writer1, SingleAttribute[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, SingleAttribute _Item2) => _Item2.Write(_Writer2)));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Name _Typed)) return false;
			if (this.GetType() == typeof(Name) && Object.GetType() != typeof(Name)) return Object.Equals(this);
			if (!AreEqual(this.rdnSequence, _Typed.rdnSequence)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdnSequence);
			return _Result;
		}
	}

	public partial class Certificate : Asn1.Construct
	{
		public partial class algorithmIdentifierSeq : Asn1.Construct
		{
			public Asn1.ObjectId algorithm;
			public object parameters;

			public static algorithmIdentifierSeq Create(Asn1F.AsnReader Reader)
			{
				algorithmIdentifierSeq _Result = new algorithmIdentifierSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadAny(Reader, this.parameters, out this.parameters);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out algorithmIdentifierSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new algorithmIdentifierSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null))
						WriteAny(Writer, this.parameters);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is algorithmIdentifierSeq _Typed)) return false;
				if (this.GetType() == typeof(algorithmIdentifierSeq) && Object.GetType() != typeof(algorithmIdentifierSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqual(this.parameters, _Typed.parameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
				return _Result;
			}
		}

		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate toBeSigned;
		public algorithmIdentifierSeq algorithmIdentifier;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value signature;
		public byte[] _rawsignature;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Certificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Certificate _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Certificate();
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
			this.toBeSigned = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate.Create(Reader);
			this.algorithmIdentifier = algorithmIdentifierSeq.Create(Reader);
			this._rawsignature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();

			this.signature = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value>(this.algorithmIdentifier?.algorithm, this._rawsignature, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Certificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Certificate();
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
				this.toBeSigned.Write(Writer);
				this.algorithmIdentifier.Write(Writer);
				WriteBitString(Writer, EncodeIdentifiable(this.signature, this._rawsignature, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Certificate _Typed)) return false;
			if (this.GetType() == typeof(Certificate) && Object.GetType() != typeof(Certificate)) return Object.Equals(this);
			if (!AreEqual(this.toBeSigned, _Typed.toBeSigned)) return false;
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqualIdentifiable(this.signature, this._rawsignature, _Typed.signature, _Typed._rawsignature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.toBeSigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			return _Result;
		}
	}

	public partial class TBSCertificate : Asn1.Construct
	{
		public partial class signatureSeq : Asn1.Construct
		{
			public Asn1.ObjectId algorithm;
			public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Params parameters;
			public byte[] _rawparameters;

			public static signatureSeq Create(Asn1F.AsnReader Reader)
			{
				signatureSeq _Result = new signatureSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

				Reader.ThrowIfNotEmpty();

				this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out signatureSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new signatureSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null) || !(this._rawparameters is null))
						WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is signatureSeq _Typed)) return false;
				if (this.GetType() == typeof(signatureSeq) && Object.GetType() != typeof(signatureSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				return _Result;
			}
		}

		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Version? version = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Version.v1;
		public System.Numerics.BigInteger serialNumber;
		public signatureSeq signature;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name issuer;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity validity;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name subject;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo subjectPublicKeyInfo;
		public byte[] issuerUniqueID;
		public byte[] subjectUniqueID;
		public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension[] extensions;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate();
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
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Version>(Reader, 0, this.version, out this.version);
			this.serialNumber = ReadInteger(Reader);
			this.signature = signatureSeq.Create(Reader);
			this.issuer = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name.Create(Reader);
			this.validity = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity.Create(Reader);
			this.subject = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name.Create(Reader);
			this.subjectPublicKeyInfo = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo.Create(Reader);
			TryReadBitStringImplicit(Reader, 1, this.issuerUniqueID, out this.issuerUniqueID);
			TryReadBitStringImplicit(Reader, 2, this.subjectUniqueID, out this.subjectUniqueID);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension.TryCreate(_Reader1, out _Item1), this.extensions, out this.extensions);
			if (!(this.extensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
					throw new Asn1F.AsnContentException("extensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertificate();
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
				if (this.version.HasValue && !this.version.Value.Equals(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Version.v1))
					WriteIntegerExplicit(Writer, 0, (long)this.version.Value);
				WriteInteger(Writer, this.serialNumber);
				this.signature.Write(Writer);
				this.issuer.Write(Writer);
				this.validity.Write(Writer);
				this.subject.Write(Writer);
				this.subjectPublicKeyInfo.Write(Writer);
				if (!(this.issuerUniqueID is null))
					WriteBitStringImplicit(Writer, 1, this.issuerUniqueID);
				if (!(this.subjectUniqueID is null))
					WriteBitStringImplicit(Writer, 2, this.subjectUniqueID);
				if (!(this.extensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
						throw new Asn1F.AsnContentException("extensions out of bounds.");
				}
				if (!(this.extensions is null))
					WriteArrayExplicit(Writer, 3, this.extensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TBSCertificate _Typed)) return false;
			if (this.GetType() == typeof(TBSCertificate) && Object.GetType() != typeof(TBSCertificate)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.validity, _Typed.validity)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.subjectPublicKeyInfo, _Typed.subjectPublicKeyInfo)) return false;
			if (!AreEqual(this.issuerUniqueID, _Typed.issuerUniqueID)) return false;
			if (!AreEqual(this.subjectUniqueID, _Typed.subjectUniqueID)) return false;
			if (!AreEqual(this.extensions, _Typed.extensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPublicKeyInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerUniqueID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectUniqueID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensions);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Version : long
	{
		v1 = 0,
		v2 = 1,
		v3 = 2
	}

	public partial class Validity : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time notBefore;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time notAfter;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity();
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
			this.notBefore = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time.Create(Reader);
			this.notAfter = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Validity();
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
				this.notBefore.Write(Writer);
				this.notAfter.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Validity _Typed)) return false;
			if (this.GetType() == typeof(Validity) && Object.GetType() != typeof(Validity)) return Object.Equals(this);
			if (!AreEqual(this.notBefore, _Typed.notBefore)) return false;
			if (!AreEqual(this.notAfter, _Typed.notAfter)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.notBefore);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notAfter);
			return _Result;
		}
	}

	public partial class Time : Asn1.Construct
	{
		public enum _Options
		{
			utcTime,
			generalTime
		}

		public _Options _choice;
		public System.DateTimeOffset? utcTime;
		public System.DateTimeOffset? generalTime;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 23: // UtcTime
				case 55: // UtcTime, constructed
					this.utcTime = ReadUtcTime(Reader);
					this._choice = _Options.utcTime;
					break;

				case 24: // GeneralizedTime
				case 56: // GeneralizedTime, constructed
					this.generalTime = ReadGeneralizedTime(Reader);
					this._choice = _Options.generalTime;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 23:
				case 24:
				case 55:
				case 56:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.utcTime:
					if (this.utcTime.HasValue)
						WriteUtcTime(Writer, this.utcTime.Value);
					break;

				case _Options.generalTime:
					if (this.generalTime.HasValue)
						WriteGeneralizedTime(Writer, this.generalTime.Value);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Time _Typed)) return false;
			if (this.GetType() == typeof(Time) && Object.GetType() != typeof(Time)) return Object.Equals(this);
			if (!AreEqual(this.utcTime, _Typed.utcTime)) return false;
			if (!AreEqual(this.generalTime, _Typed.generalTime)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.utcTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generalTime);
			return _Result;
		}
	}

	public partial class SubjectPublicKeyInfo : Asn1.Construct
	{
		public partial class algorithmSeq : Asn1.Construct
		{
			public Asn1.ObjectId algorithm;
			public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IPUBLIC_KEY_Params parameters;
			public byte[] _rawparameters;

			public static algorithmSeq Create(Asn1F.AsnReader Reader)
			{
				algorithmSeq _Result = new algorithmSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

				Reader.ThrowIfNotEmpty();

				this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IPUBLIC_KEY_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out algorithmSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new algorithmSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null) || !(this._rawparameters is null))
						WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is algorithmSeq _Typed)) return false;
				if (this.GetType() == typeof(algorithmSeq) && Object.GetType() != typeof(algorithmSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				return _Result;
			}
		}

		public algorithmSeq algorithm;
		public byte[] subjectPublicKey;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo();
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
			this.algorithm = algorithmSeq.Create(Reader);
			this.subjectPublicKey = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.SubjectPublicKeyInfo();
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
				this.algorithm.Write(Writer);
				WriteBitString(Writer, this.subjectPublicKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubjectPublicKeyInfo _Typed)) return false;
			if (this.GetType() == typeof(SubjectPublicKeyInfo) && Object.GetType() != typeof(SubjectPublicKeyInfo)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqual(this.subjectPublicKey, _Typed.subjectPublicKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPublicKey);
			return _Result;
		}
	}

	public partial class CertificateList : Asn1.Construct
	{
		public partial class algorithmIdentifierSeq : Asn1.Construct
		{
			public Asn1.ObjectId algorithm;
			public object parameters;

			public static algorithmIdentifierSeq Create(Asn1F.AsnReader Reader)
			{
				algorithmIdentifierSeq _Result = new algorithmIdentifierSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadAny(Reader, this.parameters, out this.parameters);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out algorithmIdentifierSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new algorithmIdentifierSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null))
						WriteAny(Writer, this.parameters);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is algorithmIdentifierSeq _Typed)) return false;
				if (this.GetType() == typeof(algorithmIdentifierSeq) && Object.GetType() != typeof(algorithmIdentifierSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqual(this.parameters, _Typed.parameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
				return _Result;
			}
		}

		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList toBeSigned;
		public algorithmIdentifierSeq algorithmIdentifier;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value signature;
		public byte[] _rawsignature;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.CertificateList Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.CertificateList _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.CertificateList();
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
			this.toBeSigned = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList.Create(Reader);
			this.algorithmIdentifier = algorithmIdentifierSeq.Create(Reader);
			this._rawsignature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();

			this.signature = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value>(this.algorithmIdentifier?.algorithm, this._rawsignature, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.CertificateList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.CertificateList();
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
				this.toBeSigned.Write(Writer);
				this.algorithmIdentifier.Write(Writer);
				WriteBitString(Writer, EncodeIdentifiable(this.signature, this._rawsignature, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateList _Typed)) return false;
			if (this.GetType() == typeof(CertificateList) && Object.GetType() != typeof(CertificateList)) return Object.Equals(this);
			if (!AreEqual(this.toBeSigned, _Typed.toBeSigned)) return false;
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqualIdentifiable(this.signature, this._rawsignature, _Typed.signature, _Typed._rawsignature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.toBeSigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			return _Result;
		}
	}

	public partial class TBSCertList : Asn1.Construct
	{
		public partial class signatureSeq : Asn1.Construct
		{
			public Asn1.ObjectId algorithm;
			public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Params parameters;
			public byte[] _rawparameters;

			public static signatureSeq Create(Asn1F.AsnReader Reader)
			{
				signatureSeq _Result = new signatureSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

				Reader.ThrowIfNotEmpty();

				this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out signatureSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new signatureSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null) || !(this._rawparameters is null))
						WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is signatureSeq _Typed)) return false;
				if (this.GetType() == typeof(signatureSeq) && Object.GetType() != typeof(signatureSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				return _Result;
			}
		}

		public partial class revokedCertificatesSeq : Asn1.Construct
		{
			public System.Numerics.BigInteger userCertificate;
			public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time revocationDate;
			public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension[] crlEntryExtensions;

			public static revokedCertificatesSeq Create(Asn1F.AsnReader Reader)
			{
				revokedCertificatesSeq _Result = new revokedCertificatesSeq();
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
				this.userCertificate = ReadInteger(Reader);
				this.revocationDate = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time.Create(Reader);
				TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension.TryCreate(_Reader1, out _Item1), this.crlEntryExtensions, out this.crlEntryExtensions);
				if (!(this.crlEntryExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlEntryExtensions, _DefinedValues.crlEntryExtensionsSize)))
						throw new Asn1F.AsnContentException("crlEntryExtensions out of bounds.");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out revokedCertificatesSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new revokedCertificatesSeq();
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
					WriteInteger(Writer, this.userCertificate);
					this.revocationDate.Write(Writer);
					if (!(this.crlEntryExtensions is null))
					{
						if (!(Asn1.Construct.CheckSize(this.crlEntryExtensions, _DefinedValues.crlEntryExtensionsSize)))
							throw new Asn1F.AsnContentException("crlEntryExtensions out of bounds.");
					}
					if (!(this.crlEntryExtensions is null))
						WriteArray(Writer, this.crlEntryExtensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is revokedCertificatesSeq _Typed)) return false;
				if (this.GetType() == typeof(revokedCertificatesSeq) && Object.GetType() != typeof(revokedCertificatesSeq)) return Object.Equals(this);
				if (!AreEqual(this.userCertificate, _Typed.userCertificate)) return false;
				if (!AreEqual(this.revocationDate, _Typed.revocationDate)) return false;
				if (!AreEqual(this.crlEntryExtensions, _Typed.crlEntryExtensions)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.userCertificate);
				_Result ^= _Result << 5 ^ CalcHashCode(this.revocationDate);
				_Result ^= _Result << 5 ^ CalcHashCode(this.crlEntryExtensions);
				return _Result;
			}
		}

		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Version? version;
		public signatureSeq signature;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name issuer;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time thisUpdate;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time nextUpdate;
		public revokedCertificatesSeq[] revokedCertificates;
		public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension[] crlExtensions;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList();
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
			TryReadEnumeration<Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Version>(Reader, Asn1F.UniversalTagNumber.Integer, this.version, out this.version);
			this.signature = signatureSeq.Create(Reader);
			this.issuer = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name.Create(Reader);
			this.thisUpdate = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time.Create(Reader);
			Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Time.TryCreate(Reader, out this.nextUpdate);
			TryReadSequenceOf<revokedCertificatesSeq>(Reader, (Asn1F.AsnReader _Reader1, out revokedCertificatesSeq _Item1) => revokedCertificatesSeq.TryCreate(_Reader1, out _Item1), this.revokedCertificates, out this.revokedCertificates);
			if (!(this.revokedCertificates is null))
			{
				if (!(Asn1.Construct.CheckSize(this.revokedCertificates, _DefinedValues.revokedCertificatesSize)))
					throw new Asn1F.AsnContentException("revokedCertificates out of bounds.");
			}
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension.TryCreate(_Reader1, out _Item1), this.crlExtensions, out this.crlExtensions);
			if (!(this.crlExtensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crlExtensions, _DefinedValues.crlExtensionsSize)))
					throw new Asn1F.AsnContentException("crlExtensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.TBSCertList();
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
				if (this.version.HasValue)
					WriteInteger(Writer, (long)this.version.Value);
				this.signature.Write(Writer);
				this.issuer.Write(Writer);
				this.thisUpdate.Write(Writer);
				if (!(this.nextUpdate is null))
					this.nextUpdate.Write(Writer);
				if (!(this.revokedCertificates is null))
				{
					if (!(Asn1.Construct.CheckSize(this.revokedCertificates, _DefinedValues.revokedCertificatesSize)))
						throw new Asn1F.AsnContentException("revokedCertificates out of bounds.");
				}
				if (!(this.revokedCertificates is null))
					WriteArray(Writer, this.revokedCertificates, (Asn1F.AsnWriter _Writer1, revokedCertificatesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.crlExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlExtensions, _DefinedValues.crlExtensionsSize)))
						throw new Asn1F.AsnContentException("crlExtensions out of bounds.");
				}
				if (!(this.crlExtensions is null))
					WriteArrayExplicit(Writer, 0, this.crlExtensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TBSCertList _Typed)) return false;
			if (this.GetType() == typeof(TBSCertList) && Object.GetType() != typeof(TBSCertList)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.thisUpdate, _Typed.thisUpdate)) return false;
			if (!AreEqual(this.nextUpdate, _Typed.nextUpdate)) return false;
			if (!AreEqual(this.revokedCertificates, _Typed.revokedCertificates)) return false;
			if (!AreEqual(this.crlExtensions, _Typed.crlExtensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nextUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.revokedCertificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crlExtensions);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
