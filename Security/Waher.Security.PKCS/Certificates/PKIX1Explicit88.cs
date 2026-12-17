using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKIX1Explicit88.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX1Explicit88
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_pkix = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7 /* pkix */);
		public static readonly Asn1.ObjectId id_pe = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_pkix, 1);
		public static readonly Asn1.ObjectId id_qt = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_pkix, 2);
		public static readonly Asn1.ObjectId id_kp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_pkix, 3);
		public static readonly Asn1.ObjectId id_ad = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_pkix, 48);
		public static readonly Asn1.ObjectId id_qt_cps = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_qt, 1);
		public static readonly Asn1.ObjectId id_qt_unotice = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_qt, 2);
		public static readonly Asn1.ObjectId id_ad_ocsp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_ad, 1);
		public static readonly Asn1.ObjectId id_ad_caIssuers = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_ad, 2);
		public static readonly Asn1.ObjectId id_ad_timeStamping = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_ad, 3);
		public static readonly Asn1.ObjectId id_ad_caRepository = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_ad, 5);
		public static readonly Asn1.ObjectId id_at = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 5 /* ds */, 4);
		public static readonly Asn1.ObjectId id_at_name = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 41);
		public static readonly Asn1.ObjectId id_at_surname = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 4);
		public static readonly Asn1.ObjectId id_at_givenName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 42);
		public static readonly Asn1.ObjectId id_at_initials = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 43);
		public static readonly Asn1.ObjectId id_at_generationQualifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 44);
		public static readonly Asn1.ObjectId id_at_commonName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 3);
		public static readonly Asn1.ObjectId id_at_localityName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 7);
		public static readonly Asn1.ObjectId id_at_stateOrProvinceName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 8);
		public static readonly Asn1.ObjectId id_at_organizationName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 10);
		public static readonly Asn1.ObjectId id_at_organizationalUnitName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 11);
		public static readonly Asn1.ObjectId id_at_title = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 12);
		public static readonly Asn1.ObjectId id_at_dnQualifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 46);
		public static readonly Asn1.ObjectId id_at_countryName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 6);
		public static readonly Asn1.ObjectId id_at_serialNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 5);
		public static readonly Asn1.ObjectId id_at_pseudonym = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_at, 65);
		public static readonly Asn1.ObjectId id_domainComponent = new Asn1.ObjectId(0, 9, 2342, 19200300, 100, 1, 25);
		public static readonly Asn1.ObjectId pkcs_9 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9);
		public static readonly Asn1.ObjectId id_emailAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.pkcs_9, 1);
		public static readonly System.Numerics.BigInteger common_name = 1;
		public static readonly System.Numerics.BigInteger teletex_common_name = 2;
		public static readonly System.Numerics.BigInteger teletex_organization_name = 3;
		public static readonly System.Numerics.BigInteger teletex_personal_name = 4;
		public static readonly System.Numerics.BigInteger teletex_organizational_unit_names = 5;
		public static readonly System.Numerics.BigInteger pds_name = 7;
		public static readonly System.Numerics.BigInteger physical_delivery_country_name = 8;
		public static readonly System.Numerics.BigInteger postal_code = 9;
		public static readonly System.Numerics.BigInteger physical_delivery_office_name = 10;
		public static readonly System.Numerics.BigInteger physical_delivery_office_number = 11;
		public static readonly System.Numerics.BigInteger extension_OR_address_components = 12;
		public static readonly System.Numerics.BigInteger physical_delivery_personal_name = 13;
		public static readonly System.Numerics.BigInteger physical_delivery_organization_name = 14;
		public static readonly System.Numerics.BigInteger extension_physical_delivery_address_components = 15;
		public static readonly System.Numerics.BigInteger unformatted_postal_address = 16;
		public static readonly System.Numerics.BigInteger street_address = 17;
		public static readonly System.Numerics.BigInteger post_office_box_address = 18;
		public static readonly System.Numerics.BigInteger poste_restante_address = 19;
		public static readonly System.Numerics.BigInteger unique_postal_name = 20;
		public static readonly System.Numerics.BigInteger local_postal_attributes = 21;
		public static readonly System.Numerics.BigInteger extended_network_address = 22;
		public static readonly System.Numerics.BigInteger terminal_type = 23;
		public static readonly System.Numerics.BigInteger teletex_domain_defined_attributes = 6;
		public static readonly System.Numerics.BigInteger ub_name = 32768;
		public static readonly System.Numerics.BigInteger ub_common_name = 64;
		public static readonly System.Numerics.BigInteger ub_locality_name = 128;
		public static readonly System.Numerics.BigInteger ub_state_name = 128;
		public static readonly System.Numerics.BigInteger ub_organization_name = 64;
		public static readonly System.Numerics.BigInteger ub_organizational_unit_name = 64;
		public static readonly System.Numerics.BigInteger ub_title = 64;
		public static readonly System.Numerics.BigInteger ub_serial_number = 64;
		public static readonly System.Numerics.BigInteger ub_match = 128;
		public static readonly System.Numerics.BigInteger ub_emailaddress_length = 128;
		public static readonly System.Numerics.BigInteger ub_common_name_length = 64;
		public static readonly System.Numerics.BigInteger ub_country_name_alpha_length = 2;
		public static readonly System.Numerics.BigInteger ub_country_name_numeric_length = 3;
		public static readonly System.Numerics.BigInteger ub_domain_defined_attributes = 4;
		public static readonly System.Numerics.BigInteger ub_domain_defined_attribute_type_length = 8;
		public static readonly System.Numerics.BigInteger ub_domain_defined_attribute_value_length = 128;
		public static readonly System.Numerics.BigInteger ub_domain_name_length = 16;
		public static readonly System.Numerics.BigInteger ub_extension_attributes = 256;
		public static readonly System.Numerics.BigInteger ub_e163_4_number_length = 15;
		public static readonly System.Numerics.BigInteger ub_e163_4_sub_address_length = 40;
		public static readonly System.Numerics.BigInteger ub_generation_qualifier_length = 3;
		public static readonly System.Numerics.BigInteger ub_given_name_length = 16;
		public static readonly System.Numerics.BigInteger ub_initials_length = 5;
		public static readonly System.Numerics.BigInteger ub_integer_options = 256;
		public static readonly System.Numerics.BigInteger ub_numeric_user_id_length = 32;
		public static readonly System.Numerics.BigInteger ub_organization_name_length = 64;
		public static readonly System.Numerics.BigInteger ub_organizational_unit_name_length = 32;
		public static readonly System.Numerics.BigInteger ub_organizational_units = 4;
		public static readonly System.Numerics.BigInteger ub_pds_name_length = 16;
		public static readonly System.Numerics.BigInteger ub_pds_parameter_length = 30;
		public static readonly System.Numerics.BigInteger ub_pds_physical_address_lines = 6;
		public static readonly System.Numerics.BigInteger ub_postal_code_length = 16;
		public static readonly System.Numerics.BigInteger ub_pseudonym = 128;
		public static readonly System.Numerics.BigInteger ub_surname_length = 40;
		public static readonly System.Numerics.BigInteger ub_terminal_id_length = 24;
		public static readonly System.Numerics.BigInteger ub_unformatted_address_length = 180;
		public static readonly System.Numerics.BigInteger ub_x121_address_length = 16;
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet utf8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_name);
		public static readonly Asn1.Construct.ISet teletexStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet printableStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet universalStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet utf8StringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet bmpStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_common_name);
		public static readonly Asn1.Construct.ISet teletexStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet printableStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet universalStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet utf8StringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet bmpStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_locality_name);
		public static readonly Asn1.Construct.ISet teletexStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet printableStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet universalStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet utf8StringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet bmpStringSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_state_name);
		public static readonly Asn1.Construct.ISet teletexStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet printableStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet universalStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet utf8StringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet bmpStringSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name);
		public static readonly Asn1.Construct.ISet teletexStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet printableStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet universalStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet utf8StringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet bmpStringSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_unit_name);
		public static readonly Asn1.Construct.ISet teletexStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet printableStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet universalStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet utf8StringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet bmpStringSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_title);
		public static readonly Asn1.Construct.ISet teletexStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet printableStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet universalStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet utf8StringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet bmpStringSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pseudonym);
		public static readonly Asn1.Construct.ISet teletexStringSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet printableStringSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet universalStringSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet utf8StringSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet bmpStringSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet extensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlEntryExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet x121_dcc_codeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_country_name_numeric_length);
		public static readonly Asn1.Construct.ISet iso_3166_alpha2_codeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_country_name_alpha_length);
		public static readonly Asn1.Construct.ISet numericSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet printableSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet numericSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet printableSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet surnameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_surname_length);
		public static readonly Asn1.Construct.ISet given_nameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_given_name_length);
		public static readonly Asn1.Construct.ISet initialsSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_initials_length);
		public static readonly Asn1.Construct.ISet generation_qualifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet network_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_x121_address_length);
		public static readonly Asn1.Construct.ISet terminal_identifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_terminal_id_length);
		public static readonly Asn1.Construct.ISet organization_nameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet numeric_user_identifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_numeric_user_id_length);
		public static readonly Asn1.Construct.ISet organizational_unit_namesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_units);
		public static readonly Asn1.Construct.ISet typeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet @valueSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_defined_attribute_value_length);
		public static readonly Asn1.Construct.ISet extension_attribute_typeInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_extension_attributes);
		public static readonly Asn1.Construct.ISet built_in_domain_defined_attributesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_defined_attributes);
		public static readonly Asn1.Construct.ISet extension_attributesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_extension_attributes);
		public static readonly Asn1.Construct.ISet surnameSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_surname_length);
		public static readonly Asn1.Construct.ISet given_nameSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_given_name_length);
		public static readonly Asn1.Construct.ISet initialsSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_initials_length);
		public static readonly Asn1.Construct.ISet generation_qualifierSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet x121_dcc_codeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_country_name_numeric_length);
		public static readonly Asn1.Construct.ISet iso_3166_alpha2_codeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_country_name_alpha_length);
		public static readonly Asn1.Construct.ISet numeric_codeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_postal_code_length);
		public static readonly Asn1.Construct.ISet printable_codeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_postal_code_length);
		public static readonly Asn1.Construct.ISet printable_stringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet teletex_stringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet printable_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_pds_physical_address_lines);
		public static readonly Asn1.Construct.ISet teletex_stringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_unformatted_address_length);
		public static readonly Asn1.Construct.ISet nAddressesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet numberSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_e163_4_number_length);
		public static readonly Asn1.Construct.ISet sub_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_e163_4_sub_address_length);
		public static readonly Asn1.Construct.ISet typeSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet @valueSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.ub_domain_defined_attribute_value_length);
	}

	public partial class Attribute : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public object[] values;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.Attribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Attribute _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Attribute();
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
			this.type = ReadObjectId(Reader);
			this.values = ReadSetOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Attribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Attribute();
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
				WriteObjectId(Writer, this.type);
				WriteSetOf(Writer, this.values, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Attribute _Typed)) return false;
			if (this.GetType() == typeof(Attribute) && Object.GetType() != typeof(Attribute)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.values, _Typed.values)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.values);
			return _Result;
		}
	}

	public partial class AttributeTypeAndValue : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public object @value;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue();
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
			this.type = ReadObjectId(Reader);
			this.@value = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue();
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
				WriteObjectId(Writer, this.type);
				WriteAny(Writer, this.@value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeAndValue _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeAndValue) && Object.GetType() != typeof(AttributeTypeAndValue)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class X520name : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520name Create(Asn1F.AsnReader Reader)
		{
			X520name _Result = new X520name();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520name _Result)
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

			_Result = new X520name();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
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
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520CommonName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520CommonName Create(Asn1F.AsnReader Reader)
		{
			X520CommonName _Result = new X520CommonName();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize2)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize2)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize2)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520CommonName _Result)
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

			_Result = new X520CommonName();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize2)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize2)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize2)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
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
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520LocalityName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520LocalityName Create(Asn1F.AsnReader Reader)
		{
			X520LocalityName _Result = new X520LocalityName();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize3)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize3)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520LocalityName _Result)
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

			_Result = new X520LocalityName();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize3)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize3)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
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
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520StateOrProvinceName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520StateOrProvinceName Create(Asn1F.AsnReader Reader)
		{
			X520StateOrProvinceName _Result = new X520StateOrProvinceName();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize4)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize4)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize4)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520StateOrProvinceName _Result)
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

			_Result = new X520StateOrProvinceName();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize4)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize4)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize4)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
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
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520OrganizationName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520OrganizationName Create(Asn1F.AsnReader Reader)
		{
			X520OrganizationName _Result = new X520OrganizationName();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize5)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize5)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize5)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520OrganizationName _Result)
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

			_Result = new X520OrganizationName();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize5)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize5)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize5)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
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
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520OrganizationalUnitName : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520OrganizationalUnitName Create(Asn1F.AsnReader Reader)
		{
			X520OrganizationalUnitName _Result = new X520OrganizationalUnitName();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize6)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize6)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize6)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520OrganizationalUnitName _Result)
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

			_Result = new X520OrganizationalUnitName();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize6)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize6)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize6)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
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
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520Title : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520Title Create(Asn1F.AsnReader Reader)
		{
			X520Title _Result = new X520Title();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize7)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize7)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize7)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520Title _Result)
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

			_Result = new X520Title();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize7)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize7)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize7)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520Title _Typed)) return false;
			if (this.GetType() == typeof(X520Title) && Object.GetType() != typeof(X520Title)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class X520Pseudonym : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static X520Pseudonym Create(Asn1F.AsnReader Reader)
		{
			X520Pseudonym _Result = new X520Pseudonym();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize8)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize8)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize8)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out X520Pseudonym _Result)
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

			_Result = new X520Pseudonym();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize8)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize8)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize8)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X520Pseudonym _Typed)) return false;
			if (this.GetType() == typeof(X520Pseudonym) && Object.GetType() != typeof(X520Pseudonym)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class Name : Asn1.Construct
	{
		public enum _Options
		{
			rdnSequence
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue[][] rdnSequence;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.rdnSequence = ReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
					this._choice = _Options.rdnSequence;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.rdnSequence:
					if (!(this.rdnSequence is null))
						WriteArray(Writer, this.rdnSequence, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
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

	public partial class DirectoryString : Asn1.Construct
	{
		public enum _Options
		{
			teletexString,
			printableString,
			universalString,
			utf8String,
			bmpString
		}

		public _Options _choice;
		public string teletexString;
		public string printableString;
		public string universalString;
		public string utf8String;
		public string bmpString;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString();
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

				case 28: // UniversalString
				case 60: // UniversalString, constructed
					this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize9)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					this._choice = _Options.universalString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize9)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize9)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString();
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

				case _Options.universalString:
					if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize9)))
						throw new Asn1F.AsnContentException("universalString out of bounds.");
					if (!(this.universalString is null))
						WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize9)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize9)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DirectoryString _Typed)) return false;
			if (this.GetType() == typeof(DirectoryString) && Object.GetType() != typeof(DirectoryString)) return Object.Equals(this);
			if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
			if (!AreEqual(this.printableString, _Typed.printableString)) return false;
			if (!AreEqual(this.universalString, _Typed.universalString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			return _Result;
		}
	}

	public partial class Certificate : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate tbsCertificate;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier signatureAlgorithm;
		public byte[] signature;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate();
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
			this.tbsCertificate = Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate.Create(Reader);
			this.signatureAlgorithm = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate();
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
				this.tbsCertificate.Write(Writer);
				this.signatureAlgorithm.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Certificate _Typed)) return false;
			if (this.GetType() == typeof(Certificate) && Object.GetType() != typeof(Certificate)) return Object.Equals(this);
			if (!AreEqual(this.tbsCertificate, _Typed.tbsCertificate)) return false;
			if (!AreEqual(this.signatureAlgorithm, _Typed.signatureAlgorithm)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tbsCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signatureAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}
	}

	public partial class TBSCertificate : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version? version = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version.v1;
		public System.Numerics.BigInteger serialNumber;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier signature;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name issuer;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity validity;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name subject;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo subjectPublicKeyInfo;
		public byte[] issuerUniqueID;
		public byte[] subjectUniqueID;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension[] extensions;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate();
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
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version>(Reader, 0, this.version, out this.version);
			this.serialNumber = ReadInteger(Reader);
			this.signature = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.issuer = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name.Create(Reader);
			this.validity = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity.Create(Reader);
			this.subject = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name.Create(Reader);
			this.subjectPublicKeyInfo = Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo.Create(Reader);
			TryReadBitStringImplicit(Reader, 1, this.issuerUniqueID, out this.issuerUniqueID);
			TryReadBitStringImplicit(Reader, 2, this.subjectUniqueID, out this.subjectUniqueID);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension.TryCreate(_Reader1, out _Item1), this.extensions, out this.extensions);
			if (!(this.extensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
					throw new Asn1F.AsnContentException("extensions out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.TBSCertificate();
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
				if (this.version.HasValue && !this.version.Value.Equals(Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version.v1))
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
					WriteArrayExplicit(Writer, 3, this.extensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => _Item1.Write(_Writer1));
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
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time notBefore;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time notAfter;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity();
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
			this.notBefore = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time.Create(Reader);
			this.notAfter = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Validity();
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

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time();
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
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier algorithm;
		public byte[] subjectPublicKey;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo();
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
			this.algorithm = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.subjectPublicKey = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo();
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

	public partial class Extension : Asn1.Construct
	{
		public Asn1.ObjectId extnID;
		public bool? critical = false;
		public byte[] extnValue;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension();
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
			this.extnID = ReadObjectId(Reader);
			TryReadBoolean(Reader, this.critical, out this.critical);
			this.extnValue = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension();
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
				WriteObjectId(Writer, this.extnID);
				if (this.critical.HasValue && !this.critical.Value.Equals(false))
					WriteBoolean(Writer, this.critical.Value);
				WriteOctetString(Writer, this.extnValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Extension _Typed)) return false;
			if (this.GetType() == typeof(Extension) && Object.GetType() != typeof(Extension)) return Object.Equals(this);
			if (!AreEqual(this.extnID, _Typed.extnID)) return false;
			if (!AreEqual(this.critical, _Typed.critical)) return false;
			if (!AreEqual(this.extnValue, _Typed.extnValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.extnID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.critical);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extnValue);
			return _Result;
		}
	}

	public partial class CertificateList : Asn1.Construct
	{
		public TBSCertList tbsCertList;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier signatureAlgorithm;
		public byte[] signature;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList();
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
			this.tbsCertList = TBSCertList.Create(Reader);
			this.signatureAlgorithm = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList();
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
				this.tbsCertList.Write(Writer);
				this.signatureAlgorithm.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateList _Typed)) return false;
			if (this.GetType() == typeof(CertificateList) && Object.GetType() != typeof(CertificateList)) return Object.Equals(this);
			if (!AreEqual(this.tbsCertList, _Typed.tbsCertList)) return false;
			if (!AreEqual(this.signatureAlgorithm, _Typed.signatureAlgorithm)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tbsCertList);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signatureAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}
	}

	public partial class TBSCertList : Asn1.Construct
	{
		public partial class revokedCertificatesSeq : Asn1.Construct
		{
			public System.Numerics.BigInteger userCertificate;
			public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time revocationDate;
			public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension[] crlEntryExtensions;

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
				this.revocationDate = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time.Create(Reader);
				TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension.TryCreate(_Reader1, out _Item1), this.crlEntryExtensions, out this.crlEntryExtensions);
				if (!(this.crlEntryExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlEntryExtensions, _DefinedValues.crlEntryExtensionsSize)))
						throw new Asn1F.AsnContentException("crlEntryExtensions out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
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
						WriteArray(Writer, this.crlEntryExtensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => _Item1.Write(_Writer1));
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

		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version? version;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier signature;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name issuer;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time thisUpdate;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time nextUpdate;
		public revokedCertificatesSeq[] revokedCertificates;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension[] crlExtensions;

		public static TBSCertList Create(Asn1F.AsnReader Reader)
		{
			TBSCertList _Result = new TBSCertList();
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
			TryReadEnumeration<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version>(Reader, Asn1F.UniversalTagNumber.Integer, this.version, out this.version);
			this.signature = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.issuer = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name.Create(Reader);
			this.thisUpdate = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time.Create(Reader);
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time.TryCreate(Reader, out this.nextUpdate);
			TryReadSequenceOf<revokedCertificatesSeq>(Reader, (Asn1F.AsnReader _Reader1, out revokedCertificatesSeq _Item1) => revokedCertificatesSeq.TryCreate(_Reader1, out _Item1), this.revokedCertificates, out this.revokedCertificates);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension.TryCreate(_Reader1, out _Item1), this.crlExtensions, out this.crlExtensions);
			if (!(this.crlExtensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crlExtensions, _DefinedValues.crlExtensionsSize)))
					throw new Asn1F.AsnContentException("crlExtensions out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TBSCertList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TBSCertList();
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
					WriteArray(Writer, this.revokedCertificates, (Asn1F.AsnWriter _Writer1, revokedCertificatesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.crlExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlExtensions, _DefinedValues.crlExtensionsSize)))
						throw new Asn1F.AsnContentException("crlExtensions out of bounds.");
				}
				if (!(this.crlExtensions is null))
					WriteArrayExplicit(Writer, 0, this.crlExtensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => _Item1.Write(_Writer1));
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

	public partial class AlgorithmIdentifier : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Asn1.IIdentifiableType parameters;
		public byte[] _rawparameters;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier();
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

			this.parameters = DecodeIdentifiable<Asn1.IIdentifiableType>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier();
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
			if (!(Object is AlgorithmIdentifier _Typed)) return false;
			if (this.GetType() == typeof(AlgorithmIdentifier) && Object.GetType() != typeof(AlgorithmIdentifier)) return Object.Equals(this);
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

	public partial class ORAddress : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes built_in_standard_attributes;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute[] built_in_domain_defined_attributes;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute[] extension_attributes;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress();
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
			this.built_in_standard_attributes = Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes.Create(Reader);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute.TryCreate(_Reader1, out _Item1), this.built_in_domain_defined_attributes, out this.built_in_domain_defined_attributes);
			if (!(this.built_in_domain_defined_attributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.built_in_domain_defined_attributes, _DefinedValues.built_in_domain_defined_attributesSize)))
					throw new Asn1F.AsnContentException("built_in_domain_defined_attributes out of bounds.");
			}
			TryReadSetOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute.TryCreate(_Reader1, out _Item1), this.extension_attributes, out this.extension_attributes);
			if (!(this.extension_attributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extension_attributes, _DefinedValues.extension_attributesSize)))
					throw new Asn1F.AsnContentException("extension_attributes out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress();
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
				this.built_in_standard_attributes.Write(Writer);
				if (!(this.built_in_domain_defined_attributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.built_in_domain_defined_attributes, _DefinedValues.built_in_domain_defined_attributesSize)))
						throw new Asn1F.AsnContentException("built_in_domain_defined_attributes out of bounds.");
				}
				if (!(this.built_in_domain_defined_attributes is null))
					WriteArray(Writer, this.built_in_domain_defined_attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.extension_attributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extension_attributes, _DefinedValues.extension_attributesSize)))
						throw new Asn1F.AsnContentException("extension_attributes out of bounds.");
				}
				if (!(this.extension_attributes is null))
					WriteSetOf(Writer, this.extension_attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ORAddress _Typed)) return false;
			if (this.GetType() == typeof(ORAddress) && Object.GetType() != typeof(ORAddress)) return Object.Equals(this);
			if (!AreEqual(this.built_in_standard_attributes, _Typed.built_in_standard_attributes)) return false;
			if (!AreEqual(this.built_in_domain_defined_attributes, _Typed.built_in_domain_defined_attributes)) return false;
			if (!AreEqual(this.extension_attributes, _Typed.extension_attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.built_in_standard_attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.built_in_domain_defined_attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extension_attributes);
			return _Result;
		}
	}

	public partial class BuiltInStandardAttributes : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName country_name;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName administration_domain_name;
		public string network_address;
		public string terminal_identifier;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName private_domain_name;
		public string organization_name;
		public string numeric_user_identifier;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName personal_name;
		public string[] organizational_unit_names;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes();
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
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName.TryCreate(Reader, out this.country_name);
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName.TryCreate(Reader, out this.administration_domain_name);
			TryReadStringImplicit(Reader, 0, Asn1F.UniversalTagNumber.NumericString, this.network_address, out this.network_address);
			if (!(this.network_address is null))
			{
				if (!(Asn1.Construct.CheckSize(this.network_address, _DefinedValues.network_addressSize)))
					throw new Asn1F.AsnContentException("network_address out of bounds.");
			}
			TryReadStringImplicit(Reader, 1, Asn1F.UniversalTagNumber.PrintableString, this.terminal_identifier, out this.terminal_identifier);
			if (!(this.terminal_identifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.terminal_identifier, _DefinedValues.terminal_identifierSize)))
					throw new Asn1F.AsnContentException("terminal_identifier out of bounds.");
			}
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName>(Reader, 2, this.private_domain_name, out this.private_domain_name);
			TryReadStringImplicit(Reader, 3, Asn1F.UniversalTagNumber.PrintableString, this.organization_name, out this.organization_name);
			if (!(this.organization_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.organization_name, _DefinedValues.organization_nameSize)))
					throw new Asn1F.AsnContentException("organization_name out of bounds.");
			}
			TryReadStringImplicit(Reader, 4, Asn1F.UniversalTagNumber.NumericString, this.numeric_user_identifier, out this.numeric_user_identifier);
			if (!(this.numeric_user_identifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.numeric_user_identifier, _DefinedValues.numeric_user_identifierSize)))
					throw new Asn1F.AsnContentException("numeric_user_identifier out of bounds.");
			}
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName>(Reader, 5, this.personal_name, out this.personal_name);
			TryReadArrayImplicit<string>(Reader, 6, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.PrintableString, default, out _Item1), this.organizational_unit_names, out this.organizational_unit_names);
			if (!(this.organizational_unit_names is null))
			{
				if (!(Asn1.Construct.CheckSize(this.organizational_unit_names, _DefinedValues.organizational_unit_namesSize)))
					throw new Asn1F.AsnContentException("organizational_unit_names out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInStandardAttributes();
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
				if (!(this.country_name is null))
					this.country_name.Write(Writer);
				if (!(this.administration_domain_name is null))
					this.administration_domain_name.Write(Writer);
				if (!(this.network_address is null))
				{
					if (!(Asn1.Construct.CheckSize(this.network_address, _DefinedValues.network_addressSize)))
						throw new Asn1F.AsnContentException("network_address out of bounds.");
				}
				if (!(this.network_address is null))
					WriteStringImplicit(Writer, 0, this.network_address, Asn1F.UniversalTagNumber.NumericString);
				if (!(this.terminal_identifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.terminal_identifier, _DefinedValues.terminal_identifierSize)))
						throw new Asn1F.AsnContentException("terminal_identifier out of bounds.");
				}
				if (!(this.terminal_identifier is null))
					WriteStringImplicit(Writer, 1, this.terminal_identifier, Asn1F.UniversalTagNumber.PrintableString);
				if (!(this.private_domain_name is null))
					WriteConstructExplicit(Writer, 2, this.private_domain_name);
				if (!(this.organization_name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.organization_name, _DefinedValues.organization_nameSize)))
						throw new Asn1F.AsnContentException("organization_name out of bounds.");
				}
				if (!(this.organization_name is null))
					WriteStringImplicit(Writer, 3, this.organization_name, Asn1F.UniversalTagNumber.PrintableString);
				if (!(this.numeric_user_identifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.numeric_user_identifier, _DefinedValues.numeric_user_identifierSize)))
						throw new Asn1F.AsnContentException("numeric_user_identifier out of bounds.");
				}
				if (!(this.numeric_user_identifier is null))
					WriteStringImplicit(Writer, 4, this.numeric_user_identifier, Asn1F.UniversalTagNumber.NumericString);
				if (!(this.personal_name is null))
					WriteConstructImplicit(Writer, 5, this.personal_name);
				if (!(this.organizational_unit_names is null))
				{
					if (!(Asn1.Construct.CheckSize(this.organizational_unit_names, _DefinedValues.organizational_unit_namesSize)))
						throw new Asn1F.AsnContentException("organizational_unit_names out of bounds.");
				}
				if (!(this.organizational_unit_names is null))
					WriteArrayImplicit(Writer, 6, this.organizational_unit_names, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.PrintableString));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BuiltInStandardAttributes _Typed)) return false;
			if (this.GetType() == typeof(BuiltInStandardAttributes) && Object.GetType() != typeof(BuiltInStandardAttributes)) return Object.Equals(this);
			if (!AreEqual(this.country_name, _Typed.country_name)) return false;
			if (!AreEqual(this.administration_domain_name, _Typed.administration_domain_name)) return false;
			if (!AreEqual(this.network_address, _Typed.network_address)) return false;
			if (!AreEqual(this.terminal_identifier, _Typed.terminal_identifier)) return false;
			if (!AreEqual(this.private_domain_name, _Typed.private_domain_name)) return false;
			if (!AreEqual(this.organization_name, _Typed.organization_name)) return false;
			if (!AreEqual(this.numeric_user_identifier, _Typed.numeric_user_identifier)) return false;
			if (!AreEqual(this.personal_name, _Typed.personal_name)) return false;
			if (!AreEqual(this.organizational_unit_names, _Typed.organizational_unit_names)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.country_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.administration_domain_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.network_address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.terminal_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.private_domain_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.organization_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.numeric_user_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.personal_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.organizational_unit_names);
			return _Result;
		}
	}

	public partial class CountryName : Asn1.Construct
	{
		public enum _Options
		{
			x121_dcc_code,
			iso_3166_alpha2_code
		}

		public _Options _choice;
		public string x121_dcc_code;
		public string iso_3166_alpha2_code;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? ExplicitTag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(ExplicitTag ?? new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 18: // NumericString
				case 50: // NumericString, constructed
					this.x121_dcc_code = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
					if (!(Asn1.Construct.CheckSize(this.x121_dcc_code, _DefinedValues.x121_dcc_codeSize)))
						throw new Asn1F.AsnContentException("x121_dcc_code out of bounds.");
					this._choice = _Options.x121_dcc_code;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.iso_3166_alpha2_code = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.iso_3166_alpha2_code, _DefinedValues.iso_3166_alpha2_codeSize)))
						throw new Asn1F.AsnContentException("iso_3166_alpha2_code out of bounds.");
					this._choice = _Options.iso_3166_alpha2_code;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			if (!Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1)))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.CountryName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? ExplicitTag)
		{
			using (Writer.PushSequence(ExplicitTag ?? new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true)))
			{
				switch (this._choice)
				{
					case _Options.x121_dcc_code:
						if (!(Asn1.Construct.CheckSize(this.x121_dcc_code, _DefinedValues.x121_dcc_codeSize)))
							throw new Asn1F.AsnContentException("x121_dcc_code out of bounds.");
						if (!(this.x121_dcc_code is null))
							WriteString(Writer, this.x121_dcc_code, Asn1F.UniversalTagNumber.NumericString);
						break;

					case _Options.iso_3166_alpha2_code:
						if (!(Asn1.Construct.CheckSize(this.iso_3166_alpha2_code, _DefinedValues.iso_3166_alpha2_codeSize)))
							throw new Asn1F.AsnContentException("iso_3166_alpha2_code out of bounds.");
						if (!(this.iso_3166_alpha2_code is null))
							WriteString(Writer, this.iso_3166_alpha2_code, Asn1F.UniversalTagNumber.PrintableString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CountryName _Typed)) return false;
			if (this.GetType() == typeof(CountryName) && Object.GetType() != typeof(CountryName)) return Object.Equals(this);
			if (!AreEqual(this.x121_dcc_code, _Typed.x121_dcc_code)) return false;
			if (!AreEqual(this.iso_3166_alpha2_code, _Typed.iso_3166_alpha2_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.x121_dcc_code);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_3166_alpha2_code);
			return _Result;
		}
	}

	public partial class AdministrationDomainName : Asn1.Construct
	{
		public enum _Options
		{
			numeric,
			printable
		}

		public _Options _choice;
		public string numeric;
		public string printable;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? ExplicitTag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(ExplicitTag ?? new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 2, true));
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 18: // NumericString
				case 50: // NumericString, constructed
					this.numeric = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
					if (!(Asn1.Construct.CheckSize(this.numeric, _DefinedValues.numericSize)))
						throw new Asn1F.AsnContentException("numeric out of bounds.");
					this._choice = _Options.numeric;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printable = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printable, _DefinedValues.printableSize)))
						throw new Asn1F.AsnContentException("printable out of bounds.");
					this._choice = _Options.printable;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			if (!Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 2)))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.AdministrationDomainName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? ExplicitTag)
		{
			using (Writer.PushSequence(ExplicitTag ?? new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 2, true)))
			{
				switch (this._choice)
				{
					case _Options.numeric:
						if (!(Asn1.Construct.CheckSize(this.numeric, _DefinedValues.numericSize)))
							throw new Asn1F.AsnContentException("numeric out of bounds.");
						if (!(this.numeric is null))
							WriteString(Writer, this.numeric, Asn1F.UniversalTagNumber.NumericString);
						break;

					case _Options.printable:
						if (!(Asn1.Construct.CheckSize(this.printable, _DefinedValues.printableSize)))
							throw new Asn1F.AsnContentException("printable out of bounds.");
						if (!(this.printable is null))
							WriteString(Writer, this.printable, Asn1F.UniversalTagNumber.PrintableString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AdministrationDomainName _Typed)) return false;
			if (this.GetType() == typeof(AdministrationDomainName) && Object.GetType() != typeof(AdministrationDomainName)) return Object.Equals(this);
			if (!AreEqual(this.numeric, _Typed.numeric)) return false;
			if (!AreEqual(this.printable, _Typed.printable)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.numeric);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printable);
			return _Result;
		}
	}

	public partial class PrivateDomainName : Asn1.Construct
	{
		public enum _Options
		{
			numeric,
			printable
		}

		public _Options _choice;
		public string numeric;
		public string printable;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 18: // NumericString
				case 50: // NumericString, constructed
					this.numeric = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
					if (!(Asn1.Construct.CheckSize(this.numeric, _DefinedValues.numericSize2)))
						throw new Asn1F.AsnContentException("numeric out of bounds.");
					this._choice = _Options.numeric;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printable = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printable, _DefinedValues.printableSize2)))
						throw new Asn1F.AsnContentException("printable out of bounds.");
					this._choice = _Options.printable;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 18:
				case 19:
				case 50:
				case 51:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PrivateDomainName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.numeric:
					if (!(Asn1.Construct.CheckSize(this.numeric, _DefinedValues.numericSize2)))
						throw new Asn1F.AsnContentException("numeric out of bounds.");
					if (!(this.numeric is null))
						WriteString(Writer, this.numeric, Asn1F.UniversalTagNumber.NumericString);
					break;

				case _Options.printable:
					if (!(Asn1.Construct.CheckSize(this.printable, _DefinedValues.printableSize2)))
						throw new Asn1F.AsnContentException("printable out of bounds.");
					if (!(this.printable is null))
						WriteString(Writer, this.printable, Asn1F.UniversalTagNumber.PrintableString);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateDomainName _Typed)) return false;
			if (this.GetType() == typeof(PrivateDomainName) && Object.GetType() != typeof(PrivateDomainName)) return Object.Equals(this);
			if (!AreEqual(this.numeric, _Typed.numeric)) return false;
			if (!AreEqual(this.printable, _Typed.printable)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.numeric);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printable);
			return _Result;
		}
	}

	public partial class PersonalName : Asn1.Construct
	{
		public string surname;
		public string given_name;
		public string initials;
		public string generation_qualifier;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			this.surname = ReadStringImplicit(Reader, 0, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.surname, _DefinedValues.surnameSize)))
				throw new Asn1F.AsnContentException("surname out of bounds.");
			TryReadStringImplicit(Reader, 1, Asn1F.UniversalTagNumber.PrintableString, this.given_name, out this.given_name);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			TryReadStringImplicit(Reader, 2, Asn1F.UniversalTagNumber.PrintableString, this.initials, out this.initials);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			TryReadStringImplicit(Reader, 3, Asn1F.UniversalTagNumber.PrintableString, this.generation_qualifier, out this.generation_qualifier);
			if (!(this.generation_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generation_qualifier, _DefinedValues.generation_qualifierSize)))
					throw new Asn1F.AsnContentException("generation_qualifier out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 128:
				case 160:
					return 0;

				case 129:
				case 161:
					return 1;

				case 130:
				case 162:
					return 2;

				case 131:
				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PersonalName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			if (!(Asn1.Construct.CheckSize(this.surname, _DefinedValues.surnameSize)))
				throw new Asn1F.AsnContentException("surname out of bounds.");
			WriteStringImplicit(Writer, 0, this.surname, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			if (!(this.given_name is null))
				WriteStringImplicit(Writer, 1, this.given_name, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			if (!(this.initials is null))
				WriteStringImplicit(Writer, 2, this.initials, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.generation_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generation_qualifier, _DefinedValues.generation_qualifierSize)))
					throw new Asn1F.AsnContentException("generation_qualifier out of bounds.");
			}
			if (!(this.generation_qualifier is null))
				WriteStringImplicit(Writer, 3, this.generation_qualifier, Asn1F.UniversalTagNumber.PrintableString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PersonalName _Typed)) return false;
			if (this.GetType() == typeof(PersonalName) && Object.GetType() != typeof(PersonalName)) return Object.Equals(this);
			if (!AreEqual(this.surname, _Typed.surname)) return false;
			if (!AreEqual(this.given_name, _Typed.given_name)) return false;
			if (!AreEqual(this.initials, _Typed.initials)) return false;
			if (!AreEqual(this.generation_qualifier, _Typed.generation_qualifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.surname);
			_Result ^= _Result << 5 ^ CalcHashCode(this.given_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.initials);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generation_qualifier);
			return _Result;
		}
	}

	public partial class BuiltInDomainDefinedAttribute : Asn1.Construct
	{
		public string type;
		public string @value;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute();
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
			this.type = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.type, _DefinedValues.typeSize)))
				throw new Asn1F.AsnContentException("type out of bounds.");
			this.@value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.@value, _DefinedValues.@valueSize)))
				throw new Asn1F.AsnContentException("@value out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.BuiltInDomainDefinedAttribute();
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
				if (!(Asn1.Construct.CheckSize(this.type, _DefinedValues.typeSize)))
					throw new Asn1F.AsnContentException("type out of bounds.");
				WriteString(Writer, this.type, Asn1F.UniversalTagNumber.PrintableString);
				if (!(Asn1.Construct.CheckSize(this.@value, _DefinedValues.@valueSize)))
					throw new Asn1F.AsnContentException("@value out of bounds.");
				WriteString(Writer, this.@value, Asn1F.UniversalTagNumber.PrintableString);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BuiltInDomainDefinedAttribute _Typed)) return false;
			if (this.GetType() == typeof(BuiltInDomainDefinedAttribute) && Object.GetType() != typeof(BuiltInDomainDefinedAttribute)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class ExtensionAttribute : Asn1.Construct
	{
		public System.Numerics.BigInteger extension_attribute_type;
		public object extension_attribute_value;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute();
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
			this.extension_attribute_type = ReadIntegerImplicit(Reader, 0);
			if (!(Asn1.Construct.CheckInSet(this.extension_attribute_type, _DefinedValues.extension_attribute_typeInSet)))
				throw new Asn1F.AsnContentException("extension_attribute_type out of bounds.");
			this.extension_attribute_value = ReadAnyExplicit(Reader, 1);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtensionAttribute();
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
				if (!(Asn1.Construct.CheckInSet(this.extension_attribute_type, _DefinedValues.extension_attribute_typeInSet)))
					throw new Asn1F.AsnContentException("extension_attribute_type out of bounds.");
				WriteIntegerImplicit(Writer, 0, this.extension_attribute_type);
				WriteAnyExplicit(Writer, 1, this.extension_attribute_value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtensionAttribute _Typed)) return false;
			if (this.GetType() == typeof(ExtensionAttribute) && Object.GetType() != typeof(ExtensionAttribute)) return Object.Equals(this);
			if (!AreEqual(this.extension_attribute_type, _Typed.extension_attribute_type)) return false;
			if (!AreEqual(this.extension_attribute_value, _Typed.extension_attribute_value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.extension_attribute_type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extension_attribute_value);
			return _Result;
		}
	}

	public partial class TeletexPersonalName : Asn1.Construct
	{
		public string surname;
		public string given_name;
		public string initials;
		public string generation_qualifier;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexPersonalName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexPersonalName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexPersonalName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			this.surname = ReadStringImplicit(Reader, 0, Asn1F.UniversalTagNumber.TeletexString);
			if (!(Asn1.Construct.CheckSize(this.surname, _DefinedValues.surnameSize2)))
				throw new Asn1F.AsnContentException("surname out of bounds.");
			TryReadStringImplicit(Reader, 1, Asn1F.UniversalTagNumber.TeletexString, this.given_name, out this.given_name);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize2)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			TryReadStringImplicit(Reader, 2, Asn1F.UniversalTagNumber.TeletexString, this.initials, out this.initials);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize2)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			TryReadStringImplicit(Reader, 3, Asn1F.UniversalTagNumber.TeletexString, this.generation_qualifier, out this.generation_qualifier);
			if (!(this.generation_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generation_qualifier, _DefinedValues.generation_qualifierSize2)))
					throw new Asn1F.AsnContentException("generation_qualifier out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 128:
				case 160:
					return 0;

				case 129:
				case 161:
					return 1;

				case 130:
				case 162:
					return 2;

				case 131:
				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexPersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexPersonalName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			if (!(Asn1.Construct.CheckSize(this.surname, _DefinedValues.surnameSize2)))
				throw new Asn1F.AsnContentException("surname out of bounds.");
			WriteStringImplicit(Writer, 0, this.surname, Asn1F.UniversalTagNumber.TeletexString);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize2)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			if (!(this.given_name is null))
				WriteStringImplicit(Writer, 1, this.given_name, Asn1F.UniversalTagNumber.TeletexString);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize2)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			if (!(this.initials is null))
				WriteStringImplicit(Writer, 2, this.initials, Asn1F.UniversalTagNumber.TeletexString);
			if (!(this.generation_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generation_qualifier, _DefinedValues.generation_qualifierSize2)))
					throw new Asn1F.AsnContentException("generation_qualifier out of bounds.");
			}
			if (!(this.generation_qualifier is null))
				WriteStringImplicit(Writer, 3, this.generation_qualifier, Asn1F.UniversalTagNumber.TeletexString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TeletexPersonalName _Typed)) return false;
			if (this.GetType() == typeof(TeletexPersonalName) && Object.GetType() != typeof(TeletexPersonalName)) return Object.Equals(this);
			if (!AreEqual(this.surname, _Typed.surname)) return false;
			if (!AreEqual(this.given_name, _Typed.given_name)) return false;
			if (!AreEqual(this.initials, _Typed.initials)) return false;
			if (!AreEqual(this.generation_qualifier, _Typed.generation_qualifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.surname);
			_Result ^= _Result << 5 ^ CalcHashCode(this.given_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.initials);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generation_qualifier);
			return _Result;
		}
	}

	public partial class PhysicalDeliveryCountryName : Asn1.Construct
	{
		public enum _Options
		{
			x121_dcc_code,
			iso_3166_alpha2_code
		}

		public _Options _choice;
		public string x121_dcc_code;
		public string iso_3166_alpha2_code;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.PhysicalDeliveryCountryName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.PhysicalDeliveryCountryName _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PhysicalDeliveryCountryName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 18: // NumericString
				case 50: // NumericString, constructed
					this.x121_dcc_code = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
					if (!(Asn1.Construct.CheckSize(this.x121_dcc_code, _DefinedValues.x121_dcc_codeSize2)))
						throw new Asn1F.AsnContentException("x121_dcc_code out of bounds.");
					this._choice = _Options.x121_dcc_code;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.iso_3166_alpha2_code = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.iso_3166_alpha2_code, _DefinedValues.iso_3166_alpha2_codeSize2)))
						throw new Asn1F.AsnContentException("iso_3166_alpha2_code out of bounds.");
					this._choice = _Options.iso_3166_alpha2_code;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.PhysicalDeliveryCountryName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 18:
				case 19:
				case 50:
				case 51:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PhysicalDeliveryCountryName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.x121_dcc_code:
					if (!(Asn1.Construct.CheckSize(this.x121_dcc_code, _DefinedValues.x121_dcc_codeSize2)))
						throw new Asn1F.AsnContentException("x121_dcc_code out of bounds.");
					if (!(this.x121_dcc_code is null))
						WriteString(Writer, this.x121_dcc_code, Asn1F.UniversalTagNumber.NumericString);
					break;

				case _Options.iso_3166_alpha2_code:
					if (!(Asn1.Construct.CheckSize(this.iso_3166_alpha2_code, _DefinedValues.iso_3166_alpha2_codeSize2)))
						throw new Asn1F.AsnContentException("iso_3166_alpha2_code out of bounds.");
					if (!(this.iso_3166_alpha2_code is null))
						WriteString(Writer, this.iso_3166_alpha2_code, Asn1F.UniversalTagNumber.PrintableString);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PhysicalDeliveryCountryName _Typed)) return false;
			if (this.GetType() == typeof(PhysicalDeliveryCountryName) && Object.GetType() != typeof(PhysicalDeliveryCountryName)) return Object.Equals(this);
			if (!AreEqual(this.x121_dcc_code, _Typed.x121_dcc_code)) return false;
			if (!AreEqual(this.iso_3166_alpha2_code, _Typed.iso_3166_alpha2_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.x121_dcc_code);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_3166_alpha2_code);
			return _Result;
		}
	}

	public partial class PostalCode : Asn1.Construct
	{
		public enum _Options
		{
			numeric_code,
			printable_code
		}

		public _Options _choice;
		public string numeric_code;
		public string printable_code;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.PostalCode Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.PostalCode _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PostalCode();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 18: // NumericString
				case 50: // NumericString, constructed
					this.numeric_code = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
					if (!(Asn1.Construct.CheckSize(this.numeric_code, _DefinedValues.numeric_codeSize)))
						throw new Asn1F.AsnContentException("numeric_code out of bounds.");
					this._choice = _Options.numeric_code;
					break;

				case 19: // PrintableString
				case 51: // PrintableString, constructed
					this.printable_code = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
					if (!(Asn1.Construct.CheckSize(this.printable_code, _DefinedValues.printable_codeSize)))
						throw new Asn1F.AsnContentException("printable_code out of bounds.");
					this._choice = _Options.printable_code;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.PostalCode _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 18:
				case 19:
				case 50:
				case 51:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PostalCode();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.numeric_code:
					if (!(Asn1.Construct.CheckSize(this.numeric_code, _DefinedValues.numeric_codeSize)))
						throw new Asn1F.AsnContentException("numeric_code out of bounds.");
					if (!(this.numeric_code is null))
						WriteString(Writer, this.numeric_code, Asn1F.UniversalTagNumber.NumericString);
					break;

				case _Options.printable_code:
					if (!(Asn1.Construct.CheckSize(this.printable_code, _DefinedValues.printable_codeSize)))
						throw new Asn1F.AsnContentException("printable_code out of bounds.");
					if (!(this.printable_code is null))
						WriteString(Writer, this.printable_code, Asn1F.UniversalTagNumber.PrintableString);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PostalCode _Typed)) return false;
			if (this.GetType() == typeof(PostalCode) && Object.GetType() != typeof(PostalCode)) return Object.Equals(this);
			if (!AreEqual(this.numeric_code, _Typed.numeric_code)) return false;
			if (!AreEqual(this.printable_code, _Typed.printable_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.numeric_code);
			_Result ^= _Result << 5 ^ CalcHashCode(this.printable_code);
			return _Result;
		}
	}

	public partial class UnformattedPostalAddress : Asn1.Construct
	{
		public string[] printable_address;
		public string teletex_string;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.UnformattedPostalAddress Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.UnformattedPostalAddress _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.UnformattedPostalAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.PrintableString, default, out _Item1), this.printable_address, out this.printable_address);
			if (!(this.printable_address is null))
			{
				if (!(Asn1.Construct.CheckSize(this.printable_address, _DefinedValues.printable_addressSize)))
					throw new Asn1F.AsnContentException("printable_address out of bounds.");
			}
			TryReadString(Reader, Asn1F.UniversalTagNumber.TeletexString, this.teletex_string, out this.teletex_string);
			if (!(this.teletex_string is null))
			{
				if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize2)))
					throw new Asn1F.AsnContentException("teletex_string out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 48:
					return 0;

				case 20:
				case 52:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.UnformattedPostalAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.UnformattedPostalAddress();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			if (!(this.printable_address is null))
			{
				if (!(Asn1.Construct.CheckSize(this.printable_address, _DefinedValues.printable_addressSize)))
					throw new Asn1F.AsnContentException("printable_address out of bounds.");
			}
			if (!(this.printable_address is null))
				WriteArray(Writer, this.printable_address, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.PrintableString));
			if (!(this.teletex_string is null))
			{
				if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize2)))
					throw new Asn1F.AsnContentException("teletex_string out of bounds.");
			}
			if (!(this.teletex_string is null))
				WriteString(Writer, this.teletex_string, Asn1F.UniversalTagNumber.TeletexString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UnformattedPostalAddress _Typed)) return false;
			if (this.GetType() == typeof(UnformattedPostalAddress) && Object.GetType() != typeof(UnformattedPostalAddress)) return Object.Equals(this);
			if (!AreEqual(this.printable_address, _Typed.printable_address)) return false;
			if (!AreEqual(this.teletex_string, _Typed.teletex_string)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.printable_address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletex_string);
			return _Result;
		}
	}

	public partial class PDSParameter : Asn1.Construct
	{
		public string printable_string;
		public string teletex_string;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.PDSParameter Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.PDSParameter _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PDSParameter();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.printable_string, out this.printable_string);
			if (!(this.printable_string is null))
			{
				if (!(Asn1.Construct.CheckSize(this.printable_string, _DefinedValues.printable_stringSize)))
					throw new Asn1F.AsnContentException("printable_string out of bounds.");
			}
			TryReadString(Reader, Asn1F.UniversalTagNumber.TeletexString, this.teletex_string, out this.teletex_string);
			if (!(this.teletex_string is null))
			{
				if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize)))
					throw new Asn1F.AsnContentException("teletex_string out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 19:
				case 51:
					return 0;

				case 20:
				case 52:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.PDSParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PDSParameter();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			if (!(this.printable_string is null))
			{
				if (!(Asn1.Construct.CheckSize(this.printable_string, _DefinedValues.printable_stringSize)))
					throw new Asn1F.AsnContentException("printable_string out of bounds.");
			}
			if (!(this.printable_string is null))
				WriteString(Writer, this.printable_string, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.teletex_string is null))
			{
				if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize)))
					throw new Asn1F.AsnContentException("teletex_string out of bounds.");
			}
			if (!(this.teletex_string is null))
				WriteString(Writer, this.teletex_string, Asn1F.UniversalTagNumber.TeletexString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PDSParameter _Typed)) return false;
			if (this.GetType() == typeof(PDSParameter) && Object.GetType() != typeof(PDSParameter)) return Object.Equals(this);
			if (!AreEqual(this.printable_string, _Typed.printable_string)) return false;
			if (!AreEqual(this.teletex_string, _Typed.teletex_string)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.printable_string);
			_Result ^= _Result << 5 ^ CalcHashCode(this.teletex_string);
			return _Result;
		}
	}

	public partial class ExtendedNetworkAddress : Asn1.Construct
	{
		public partial class e163_4_addressSeq : Asn1.Construct
		{
			public string number;
			public string sub_address;

			public static e163_4_addressSeq Create(Asn1F.AsnReader Reader)
			{
				e163_4_addressSeq _Result = new e163_4_addressSeq();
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
				this.number = ReadStringImplicit(Reader, 0, Asn1F.UniversalTagNumber.NumericString);
				if (!(Asn1.Construct.CheckSize(this.number, _DefinedValues.numberSize)))
					throw new Asn1F.AsnContentException("number out of bounds.");
				TryReadStringImplicit(Reader, 1, Asn1F.UniversalTagNumber.NumericString, this.sub_address, out this.sub_address);
				if (!(this.sub_address is null))
				{
					if (!(Asn1.Construct.CheckSize(this.sub_address, _DefinedValues.sub_addressSize)))
						throw new Asn1F.AsnContentException("sub_address out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out e163_4_addressSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new e163_4_addressSeq();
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
					if (!(Asn1.Construct.CheckSize(this.number, _DefinedValues.numberSize)))
						throw new Asn1F.AsnContentException("number out of bounds.");
					WriteStringImplicit(Writer, 0, this.number, Asn1F.UniversalTagNumber.NumericString);
					if (!(this.sub_address is null))
					{
						if (!(Asn1.Construct.CheckSize(this.sub_address, _DefinedValues.sub_addressSize)))
							throw new Asn1F.AsnContentException("sub_address out of bounds.");
					}
					if (!(this.sub_address is null))
						WriteStringImplicit(Writer, 1, this.sub_address, Asn1F.UniversalTagNumber.NumericString);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is e163_4_addressSeq _Typed)) return false;
				if (this.GetType() == typeof(e163_4_addressSeq) && Object.GetType() != typeof(e163_4_addressSeq)) return Object.Equals(this);
				if (!AreEqual(this.number, _Typed.number)) return false;
				if (!AreEqual(this.sub_address, _Typed.sub_address)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.number);
				_Result ^= _Result << 5 ^ CalcHashCode(this.sub_address);
				return _Result;
			}
		}

		public enum _Options
		{
			e163_4_address,
			psap_address
		}

		public _Options _choice;
		public e163_4_addressSeq e163_4_address;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress psap_address;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtendedNetworkAddress Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtendedNetworkAddress _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtendedNetworkAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.e163_4_address = e163_4_addressSeq.Create(Reader);
					this._choice = _Options.e163_4_address;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.psap_address = ReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress>(Reader, 0);
					this._choice = _Options.psap_address;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtendedNetworkAddress _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.ExtendedNetworkAddress();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.e163_4_address:
					if (!(this.e163_4_address is null))
						this.e163_4_address.Write(Writer);
					break;

				case _Options.psap_address:
					if (!(this.psap_address is null))
						WriteConstructImplicit(Writer, 0, this.psap_address);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtendedNetworkAddress _Typed)) return false;
			if (this.GetType() == typeof(ExtendedNetworkAddress) && Object.GetType() != typeof(ExtendedNetworkAddress)) return Object.Equals(this);
			if (!AreEqual(this.e163_4_address, _Typed.e163_4_address)) return false;
			if (!AreEqual(this.psap_address, _Typed.psap_address)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.e163_4_address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.psap_address);
			return _Result;
		}
	}

	public partial class PresentationAddress : Asn1.Construct
	{
		public byte[] pSelector;
		public byte[] sSelector;
		public byte[] tSelector;
		public byte[][] nAddresses;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress();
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
			TryReadOctetStringExplicit(Reader, 0, this.pSelector, out this.pSelector);
			TryReadOctetStringExplicit(Reader, 1, this.sSelector, out this.sSelector);
			TryReadOctetStringExplicit(Reader, 2, this.tSelector, out this.tSelector);
			this.nAddresses = ReadArrayExplicit<byte[]>(Reader, 3, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.nAddresses, _DefinedValues.nAddressesSize)))
				throw new Asn1F.AsnContentException("nAddresses out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.PresentationAddress();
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
				if (!(this.pSelector is null))
					WriteOctetStringExplicit(Writer, 0, this.pSelector);
				if (!(this.sSelector is null))
					WriteOctetStringExplicit(Writer, 1, this.sSelector);
				if (!(this.tSelector is null))
					WriteOctetStringExplicit(Writer, 2, this.tSelector);
				if (!(Asn1.Construct.CheckSize(this.nAddresses, _DefinedValues.nAddressesSize)))
					throw new Asn1F.AsnContentException("nAddresses out of bounds.");
				WriteSetOfExplicit(Writer, 3, this.nAddresses, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PresentationAddress _Typed)) return false;
			if (this.GetType() == typeof(PresentationAddress) && Object.GetType() != typeof(PresentationAddress)) return Object.Equals(this);
			if (!AreEqual(this.pSelector, _Typed.pSelector)) return false;
			if (!AreEqual(this.sSelector, _Typed.sSelector)) return false;
			if (!AreEqual(this.tSelector, _Typed.tSelector)) return false;
			if (!AreEqual(this.nAddresses, _Typed.nAddresses)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pSelector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sSelector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.tSelector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nAddresses);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum TerminalType : long
	{
		telex = 3,
		teletex = 4,
		g3_facsimile = 5,
		g4_facsimile = 6,
		ia5_terminal = 7,
		videotex = 8
	}

	public partial class TeletexDomainDefinedAttribute : Asn1.Construct
	{
		public string type;
		public string @value;

		public static Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexDomainDefinedAttribute _Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexDomainDefinedAttribute();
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
			this.type = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
			if (!(Asn1.Construct.CheckSize(this.type, _DefinedValues.typeSize2)))
				throw new Asn1F.AsnContentException("type out of bounds.");
			this.@value = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
			if (!(Asn1.Construct.CheckSize(this.@value, _DefinedValues.@valueSize2)))
				throw new Asn1F.AsnContentException("@value out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Explicit88.TeletexDomainDefinedAttribute();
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
				if (!(Asn1.Construct.CheckSize(this.type, _DefinedValues.typeSize2)))
					throw new Asn1F.AsnContentException("type out of bounds.");
				WriteString(Writer, this.type, Asn1F.UniversalTagNumber.TeletexString);
				if (!(Asn1.Construct.CheckSize(this.@value, _DefinedValues.@valueSize2)))
					throw new Asn1F.AsnContentException("@value out of bounds.");
				WriteString(Writer, this.@value, Asn1F.UniversalTagNumber.TeletexString);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TeletexDomainDefinedAttribute _Typed)) return false;
			if (this.GetType() == typeof(TeletexDomainDefinedAttribute) && Object.GetType() != typeof(TeletexDomainDefinedAttribute)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
