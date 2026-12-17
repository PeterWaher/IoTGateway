using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.CertificateExtensions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PkiPmiExternalDataTypes.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_pkix = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.intSecurity, 5 /* mechanisms */, 7 /* pkix */);
		public static readonly Asn1.ObjectId id_pe = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pkix, 1);
		public static readonly Asn1.ObjectId id_ad = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pkix, 48);
		public static readonly Asn1.ObjectId id_pe_authorityInfoAccess = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pe, 1);
		public static readonly Asn1.ObjectId id_pe_subjectInfoAccess = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pe, 11);
		public static readonly Asn1.ObjectId id_ad_caIssuers = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_ad, 2);
		public static readonly Asn1.ObjectId id_ad_ocsp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_ad, 1);
		public static readonly System.Numerics.BigInteger ub_integer_options = 256;
		public static readonly System.Numerics.BigInteger ub_e163_4_number_length = 15;
		public static readonly System.Numerics.BigInteger ub_e163_4_sub_address_length = 40;
		public static readonly System.Numerics.BigInteger ub_unformatted_address_length = 180;
		public static readonly System.Numerics.BigInteger ub_pds_parameter_length = 30;
		public static readonly System.Numerics.BigInteger ub_pds_physical_address_lines = 6;
		public static readonly System.Numerics.BigInteger ub_postal_code_length = 16;
		public static readonly System.Numerics.BigInteger ub_pds_name_length = 16;
		public static readonly System.Numerics.BigInteger ub_universal_surname_length = 64;
		public static readonly System.Numerics.BigInteger ub_universal_given_name_length = 40;
		public static readonly System.Numerics.BigInteger ub_universal_initials_length = 16;
		public static readonly System.Numerics.BigInteger ub_universal_generation_qualifier_length = 16;
		public static readonly System.Numerics.BigInteger ub_common_name_length = 64;
		public static readonly System.Numerics.BigInteger ub_extension_attributes = 256;
		public static readonly System.Numerics.BigInteger ub_domain_defined_attribute_type_length = 8;
		public static readonly System.Numerics.BigInteger ub_domain_defined_attribute_value_length = 128;
		public static readonly System.Numerics.BigInteger ub_domain_defined_attributes = 4;
		public static readonly System.Numerics.BigInteger ub_organizational_unit_name_length = 32;
		public static readonly System.Numerics.BigInteger ub_organizational_units = 4;
		public static readonly System.Numerics.BigInteger ub_generation_qualifier_length = 3;
		public static readonly System.Numerics.BigInteger ub_initials_length = 5;
		public static readonly System.Numerics.BigInteger ub_given_name_length = 16;
		public static readonly System.Numerics.BigInteger ub_surname_length = 40;
		public static readonly System.Numerics.BigInteger ub_numeric_user_id_length = 32;
		public static readonly System.Numerics.BigInteger ub_organization_name_length = 64;
		public static readonly System.Numerics.BigInteger ub_terminal_id_length = 24;
		public static readonly System.Numerics.BigInteger ub_x121_address_length = 16;
		public static readonly System.Numerics.BigInteger ub_domain_name_length = 16;
		public static readonly System.Numerics.BigInteger ub_country_name_alpha_length = 2;
		public static readonly System.Numerics.BigInteger ub_country_name_numeric_length = 3;
		public static readonly Asn1.Construct.ISet visibleStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet utf8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet ExtnTypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet x121_dcc_codeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_country_name_numeric_length);
		public static readonly Asn1.Construct.ISet iso_3166_alpha2_codeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_country_name_alpha_length);
		public static readonly Asn1.Construct.ISet numericSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet printableSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet numericSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet printableSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet surnameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_surname_length);
		public static readonly Asn1.Construct.ISet given_nameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_given_name_length);
		public static readonly Asn1.Construct.ISet initialsSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_initials_length);
		public static readonly Asn1.Construct.ISet generation_qualifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet network_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_x121_address_length);
		public static readonly Asn1.Construct.ISet terminal_identifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_terminal_id_length);
		public static readonly Asn1.Construct.ISet organization_nameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet numeric_user_identifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_numeric_user_id_length);
		public static readonly Asn1.Construct.ISet organizational_unit_namesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organizational_units);
		public static readonly Asn1.Construct.ISet typeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet @valueSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_value_length);
		public static readonly Asn1.Construct.ISet idInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_extension_attributes);
		public static EXTENSION_ATTRIBUTE[] ExtensionAttributeTable = new EXTENSION_ATTRIBUTE[]
		{
			new common_name(),
			new teletex_common_name(),
			new universal_common_name(),
			new teletex_organization_name(),
			new universal_organization_name(),
			new teletex_personal_name(),
			new universal_personal_name(),
			new teletex_organizational_unit_names(),
			new universal_organizational_unit_names(),
			new teletex_domain_defined_attributes(),
			new universal_domain_defined_attributes(),
			new pds_name(),
			new physical_delivery_country_name(),
			new postal_code(),
			new physical_delivery_office_name(),
			new universal_physical_delivery_office_name(),
			new physical_delivery_office_number(),
			new universal_physical_delivery_office_number(),
			new extension_OR_address_components(),
			new universal_extension_OR_address_components(),
			new physical_delivery_personal_name(),
			new universal_physical_delivery_personal_name(),
			new physical_delivery_organization_name(),
			new universal_physical_delivery_organization_name(),
			new extension_physical_delivery_address_components(),
			new universal_extension_physical_delivery_address_components(),
			new unformatted_postal_address(),
			new universal_unformatted_postal_address(),
			new street_address(),
			new universal_street_address(),
			new post_office_box_address(),
			new universal_post_office_box_address(),
			new poste_restante_address(),
			new universal_poste_restante_address(),
			new unique_postal_name(),
			new universal_unique_postal_name(),
			new local_postal_attributes(),
			new universal_local_postal_attributes(),
			new extended_network_address(),
			new terminal_type()
		};
		public static readonly Asn1.Construct.ISet extension_attribute_typeInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_extension_attributes);
		public static readonly Asn1.Construct.ISet built_in_domain_defined_attributesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attributes);
		public static readonly Asn1.Construct.ISet extension_attributesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_extension_attributes);
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_common_name_length);
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_common_name_length);
		public static readonly Asn1.Construct.ISet two_octetsSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_common_name_length);
		public static readonly Asn1.Construct.ISet four_octetsSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_common_name_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet TypeSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet two_octetsSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet four_octetsSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize2 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet surnameSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_surname_length);
		public static readonly Asn1.Construct.ISet given_nameSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_given_name_length);
		public static readonly Asn1.Construct.ISet initialsSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_initials_length);
		public static readonly Asn1.Construct.ISet generation_qualifierSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet two_octetsSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_surname_length);
		public static readonly Asn1.Construct.ISet four_octetsSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_surname_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize3 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet two_octetsSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_given_name_length);
		public static readonly Asn1.Construct.ISet four_octetsSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_given_name_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize4 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet two_octetsSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_initials_length);
		public static readonly Asn1.Construct.ISet four_octetsSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_initials_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize5 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet two_octetsSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet four_octetsSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_universal_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize6 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet TypeSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organizational_units);
		public static readonly Asn1.Construct.ISet TypeSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organizational_units);
		public static readonly Asn1.Construct.ISet two_octetsSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organizational_unit_name_length);
		public static readonly Asn1.Construct.ISet four_octetsSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_organizational_unit_name_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize7 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet TypeSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_pds_name_length);
		public static readonly Asn1.Construct.ISet x121_dcc_codeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_country_name_numeric_length);
		public static readonly Asn1.Construct.ISet iso_3166_alpha2_codeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_country_name_alpha_length);
		public static readonly Asn1.Construct.ISet numeric_codeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_postal_code_length);
		public static readonly Asn1.Construct.ISet printable_codeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_postal_code_length);
		public static readonly Asn1.Construct.ISet printable_stringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet teletex_stringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet two_octetsSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet four_octetsSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize8 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet printable_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_pds_physical_address_lines);
		public static readonly Asn1.Construct.ISet teletex_stringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_unformatted_address_length);
		public static readonly Asn1.Construct.ISet two_octetsSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_unformatted_address_length);
		public static readonly Asn1.Construct.ISet four_octetsSize9 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_unformatted_address_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize9 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet numberSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_e163_4_number_length);
		public static readonly Asn1.Construct.ISet sub_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_e163_4_sub_address_length);
		public static readonly Asn1.Construct.ISet TypeInSet = new Asn1.Construct.Interval<TerminalType>((TerminalType)0, (TerminalType)(int)Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_integer_options);
		public static readonly Asn1.Construct.ISet TypeSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attributes);
		public static readonly Asn1.Construct.ISet typeSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet @valueSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_value_length);
		public static readonly Asn1.Construct.ISet TypeSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attributes);
		public static readonly Asn1.Construct.ISet two_octetsSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet four_octetsSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize10 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
		public static readonly Asn1.Construct.ISet two_octetsSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_value_length);
		public static readonly Asn1.Construct.ISet four_octetsSize11 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.ub_domain_defined_attribute_value_length);
		public static readonly Asn1.Construct.ISet iso_639_language_codeSize11 = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(5));
	}

	public partial class UserNotice : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference noticeRef;
		public Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText explicitText;

		public static Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.UserNotice Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.UserNotice _Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.UserNotice();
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
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference.TryCreate(Reader, out this.noticeRef);
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText.TryCreate(Reader, out this.explicitText);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.UserNotice _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.UserNotice();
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
				if (!(this.noticeRef is null))
					this.noticeRef.Write(Writer);
				if (!(this.explicitText is null))
					this.explicitText.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UserNotice _Typed)) return false;
			if (this.GetType() == typeof(UserNotice) && Object.GetType() != typeof(UserNotice)) return Object.Equals(this);
			if (!AreEqual(this.noticeRef, _Typed.noticeRef)) return false;
			if (!AreEqual(this.explicitText, _Typed.explicitText)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.noticeRef);
			_Result ^= _Result << 5 ^ CalcHashCode(this.explicitText);
			return _Result;
		}
	}

	public partial class NoticeReference : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText organization;
		public System.Numerics.BigInteger[] noticeNumbers;

		public static Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference _Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference();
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
			this.organization = Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText.Create(Reader);
			this.noticeNumbers = ReadSequenceOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.NoticeReference();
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
				this.organization.Write(Writer);
				WriteArray(Writer, this.noticeNumbers, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NoticeReference _Typed)) return false;
			if (this.GetType() == typeof(NoticeReference) && Object.GetType() != typeof(NoticeReference)) return Object.Equals(this);
			if (!AreEqual(this.organization, _Typed.organization)) return false;
			if (!AreEqual(this.noticeNumbers, _Typed.noticeNumbers)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.organization);
			_Result ^= _Result << 5 ^ CalcHashCode(this.noticeNumbers);
			return _Result;
		}
	}

	public partial class DisplayText : Asn1.Construct
	{
		public enum _Options
		{
			visibleString,
			bmpString,
			utf8String
		}

		public _Options _choice;
		public string visibleString;
		public string bmpString;
		public string utf8String;

		public static Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText _Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 26: // ISO646String
				case 58: // ISO646String, constructed
					this.visibleString = ReadString(Reader, Asn1F.UniversalTagNumber.ISO646String);
					if (!(Asn1.Construct.CheckSize(this.visibleString, _DefinedValues.visibleStringSize)))
						throw new Asn1F.AsnContentException("visibleString out of bounds.");
					this._choice = _Options.visibleString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 26:
				case 30:
				case 44:
				case 58:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.DisplayText();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.visibleString:
					if (!(Asn1.Construct.CheckSize(this.visibleString, _DefinedValues.visibleStringSize)))
						throw new Asn1F.AsnContentException("visibleString out of bounds.");
					if (!(this.visibleString is null))
						WriteString(Writer, this.visibleString, Asn1F.UniversalTagNumber.ISO646String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DisplayText _Typed)) return false;
			if (this.GetType() == typeof(DisplayText) && Object.GetType() != typeof(DisplayText)) return Object.Equals(this);
			if (!AreEqual(this.visibleString, _Typed.visibleString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.visibleString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			return _Result;
		}
	}

	public partial class authorityInfoAccess : EXTENSION
	{
		public authorityInfoAccess()
		{
			this.ExtnType = default(AccessDescription[]);
			this.id = Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pe_authorityInfoAccess;
		}

		public new static authorityInfoAccess Create(Asn1F.AsnReader Reader)
		{
			authorityInfoAccess _Result = new authorityInfoAccess();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out authorityInfoAccess _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new authorityInfoAccess();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AuthorityInfoAccessSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public AccessDescription[] Value;

		public static AuthorityInfoAccessSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			AuthorityInfoAccessSyntaxValue _Result = new AuthorityInfoAccessSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<AccessDescription>(Reader, (Asn1F.AsnReader _Reader1, out AccessDescription _Item1) => AccessDescription.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AccessDescription _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthorityInfoAccessSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(AuthorityInfoAccessSyntaxValue) && Object.GetType() != typeof(AuthorityInfoAccessSyntaxValue)) return Object.Equals(this);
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
				case "1.3.6.1.5.5.7.1.1":   // authorityInfoAccess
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

	public partial class AccessDescription : Asn1.Construct
	{
		public Asn1.ObjectId accessMethod;
		public GeneralName accessLocation;

		public static AccessDescription Create(Asn1F.AsnReader Reader)
		{
			AccessDescription _Result = new AccessDescription();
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
			this.accessMethod = ReadObjectId(Reader);
			this.accessLocation = GeneralName.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AccessDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AccessDescription();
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
				WriteObjectId(Writer, this.accessMethod);
				this.accessLocation.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AccessDescription _Typed)) return false;
			if (this.GetType() == typeof(AccessDescription) && Object.GetType() != typeof(AccessDescription)) return Object.Equals(this);
			if (!AreEqual(this.accessMethod, _Typed.accessMethod)) return false;
			if (!AreEqual(this.accessLocation, _Typed.accessLocation)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessMethod);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessLocation);
			return _Result;
		}
	}

	public partial class subjectInfoAccess : EXTENSION
	{
		public subjectInfoAccess()
		{
			this.ExtnType = default(AccessDescription[]);
			this.id = Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pe_subjectInfoAccess;
		}

		public new static subjectInfoAccess Create(Asn1F.AsnReader Reader)
		{
			subjectInfoAccess _Result = new subjectInfoAccess();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectInfoAccess _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectInfoAccess();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SubjectInfoAccessSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public AccessDescription[] Value;

		public static SubjectInfoAccessSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			SubjectInfoAccessSyntaxValue _Result = new SubjectInfoAccessSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<AccessDescription>(Reader, (Asn1F.AsnReader _Reader1, out AccessDescription _Item1) => AccessDescription.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AccessDescription _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubjectInfoAccessSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(SubjectInfoAccessSyntaxValue) && Object.GetType() != typeof(SubjectInfoAccessSyntaxValue)) return Object.Equals(this);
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
				case "1.3.6.1.5.5.7.1.11":   // subjectInfoAccess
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

	public partial class ORAddress : Asn1.Construct
	{
		public BuiltInStandardAttributes built_in_standard_attributes;
		public BuiltInDomainDefinedAttribute[] built_in_domain_defined_attributes;
		public ExtensionAttribute[] extension_attributes;

		public static ORAddress Create(Asn1F.AsnReader Reader)
		{
			ORAddress _Result = new ORAddress();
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
			this.built_in_standard_attributes = BuiltInStandardAttributes.Create(Reader);
			TryReadSequenceOf<BuiltInDomainDefinedAttribute>(Reader, (Asn1F.AsnReader _Reader1, out BuiltInDomainDefinedAttribute _Item1) => BuiltInDomainDefinedAttribute.TryCreate(_Reader1, out _Item1), this.built_in_domain_defined_attributes, out this.built_in_domain_defined_attributes);
			if (!(this.built_in_domain_defined_attributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.built_in_domain_defined_attributes, _DefinedValues.built_in_domain_defined_attributesSize)))
					throw new Asn1F.AsnContentException("built_in_domain_defined_attributes out of bounds.");
			}
			TryReadSetOf<ExtensionAttribute>(Reader, (Asn1F.AsnReader _Reader1, out ExtensionAttribute _Item1) => ExtensionAttribute.TryCreate(_Reader1, out _Item1), this.extension_attributes, out this.extension_attributes);
			if (!(this.extension_attributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extension_attributes, _DefinedValues.extension_attributesSize)))
					throw new Asn1F.AsnContentException("extension_attributes out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ORAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ORAddress();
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
					WriteArray(Writer, this.built_in_domain_defined_attributes, (Asn1F.AsnWriter _Writer1, BuiltInDomainDefinedAttribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.extension_attributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extension_attributes, _DefinedValues.extension_attributesSize)))
						throw new Asn1F.AsnContentException("extension_attributes out of bounds.");
				}
				if (!(this.extension_attributes is null))
					WriteSetOf(Writer, this.extension_attributes, (Asn1F.AsnWriter _Writer1, ExtensionAttribute _Item1) => _Item1.Write(_Writer1));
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
		public Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName country_name;
		public AdministrationDomainName administration_domain_name;
		public string network_address;
		public string terminal_identifier;
		public PrivateDomainName private_domain_name;
		public string organization_name;
		public string numeric_user_identifier;
		public PersonalName personal_name;
		public string[] organizational_unit_names;

		public static BuiltInStandardAttributes Create(Asn1F.AsnReader Reader)
		{
			BuiltInStandardAttributes _Result = new BuiltInStandardAttributes();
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
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName.TryCreate(Reader, out this.country_name);
			AdministrationDomainName.TryCreate(Reader, out this.administration_domain_name);
			TryReadStringExplicit(Reader, 0, Asn1F.UniversalTagNumber.NumericString, this.network_address, out this.network_address);
			if (!(this.network_address is null))
			{
				if (!(Asn1.Construct.CheckSize(this.network_address, _DefinedValues.network_addressSize)))
					throw new Asn1F.AsnContentException("network_address out of bounds.");
			}
			TryReadStringExplicit(Reader, 1, Asn1F.UniversalTagNumber.PrintableString, this.terminal_identifier, out this.terminal_identifier);
			if (!(this.terminal_identifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.terminal_identifier, _DefinedValues.terminal_identifierSize)))
					throw new Asn1F.AsnContentException("terminal_identifier out of bounds.");
			}
			TryReadConstructExplicit<PrivateDomainName>(Reader, 2, this.private_domain_name, out this.private_domain_name);
			TryReadStringExplicit(Reader, 3, Asn1F.UniversalTagNumber.PrintableString, this.organization_name, out this.organization_name);
			if (!(this.organization_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.organization_name, _DefinedValues.organization_nameSize)))
					throw new Asn1F.AsnContentException("organization_name out of bounds.");
			}
			TryReadStringExplicit(Reader, 4, Asn1F.UniversalTagNumber.NumericString, this.numeric_user_identifier, out this.numeric_user_identifier);
			if (!(this.numeric_user_identifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.numeric_user_identifier, _DefinedValues.numeric_user_identifierSize)))
					throw new Asn1F.AsnContentException("numeric_user_identifier out of bounds.");
			}
			TryReadConstructExplicit<PersonalName>(Reader, 5, this.personal_name, out this.personal_name);
			TryReadArrayExplicit<string>(Reader, 6, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.PrintableString, default, out _Item1), this.organizational_unit_names, out this.organizational_unit_names);
			if (!(this.organizational_unit_names is null))
			{
				if (!(Asn1.Construct.CheckSize(this.organizational_unit_names, _DefinedValues.organizational_unit_namesSize)))
					throw new Asn1F.AsnContentException("organizational_unit_names out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BuiltInStandardAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BuiltInStandardAttributes();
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
					WriteStringExplicit(Writer, 0, this.network_address, Asn1F.UniversalTagNumber.NumericString);
				if (!(this.terminal_identifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.terminal_identifier, _DefinedValues.terminal_identifierSize)))
						throw new Asn1F.AsnContentException("terminal_identifier out of bounds.");
				}
				if (!(this.terminal_identifier is null))
					WriteStringExplicit(Writer, 1, this.terminal_identifier, Asn1F.UniversalTagNumber.PrintableString);
				if (!(this.private_domain_name is null))
					WriteConstructExplicit(Writer, 2, this.private_domain_name);
				if (!(this.organization_name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.organization_name, _DefinedValues.organization_nameSize)))
						throw new Asn1F.AsnContentException("organization_name out of bounds.");
				}
				if (!(this.organization_name is null))
					WriteStringExplicit(Writer, 3, this.organization_name, Asn1F.UniversalTagNumber.PrintableString);
				if (!(this.numeric_user_identifier is null))
				{
					if (!(Asn1.Construct.CheckSize(this.numeric_user_identifier, _DefinedValues.numeric_user_identifierSize)))
						throw new Asn1F.AsnContentException("numeric_user_identifier out of bounds.");
				}
				if (!(this.numeric_user_identifier is null))
					WriteStringExplicit(Writer, 4, this.numeric_user_identifier, Asn1F.UniversalTagNumber.NumericString);
				if (!(this.personal_name is null))
					WriteConstructExplicit(Writer, 5, this.personal_name);
				if (!(this.organizational_unit_names is null))
				{
					if (!(Asn1.Construct.CheckSize(this.organizational_unit_names, _DefinedValues.organizational_unit_namesSize)))
						throw new Asn1F.AsnContentException("organizational_unit_names out of bounds.");
				}
				if (!(this.organizational_unit_names is null))
					WriteArrayExplicit(Writer, 6, this.organizational_unit_names, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.PrintableString));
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

		public static Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName _Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes.CountryName();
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

		public static AdministrationDomainName Create(Asn1F.AsnReader Reader)
		{
			AdministrationDomainName _Result = new AdministrationDomainName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AdministrationDomainName _Result)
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

			_Result = new AdministrationDomainName();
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

		public static PrivateDomainName Create(Asn1F.AsnReader Reader)
		{
			PrivateDomainName _Result = new PrivateDomainName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateDomainName _Result)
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

			_Result = new PrivateDomainName();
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

		public static PersonalName Create(Asn1F.AsnReader Reader)
		{
			PersonalName _Result = new PersonalName();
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
			this.surname = ReadStringExplicit(Reader, 0, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.surname, _DefinedValues.surnameSize)))
				throw new Asn1F.AsnContentException("surname out of bounds.");
			TryReadStringExplicit(Reader, 1, Asn1F.UniversalTagNumber.PrintableString, this.given_name, out this.given_name);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			TryReadStringExplicit(Reader, 2, Asn1F.UniversalTagNumber.PrintableString, this.initials, out this.initials);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			TryReadStringExplicit(Reader, 3, Asn1F.UniversalTagNumber.PrintableString, this.generation_qualifier, out this.generation_qualifier);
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
				case 160:
					return 0;

				case 161:
					return 1;

				case 162:
					return 2;

				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new PersonalName();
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
			WriteStringExplicit(Writer, 0, this.surname, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			if (!(this.given_name is null))
				WriteStringExplicit(Writer, 1, this.given_name, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			if (!(this.initials is null))
				WriteStringExplicit(Writer, 2, this.initials, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.generation_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generation_qualifier, _DefinedValues.generation_qualifierSize)))
					throw new Asn1F.AsnContentException("generation_qualifier out of bounds.");
			}
			if (!(this.generation_qualifier is null))
				WriteStringExplicit(Writer, 3, this.generation_qualifier, Asn1F.UniversalTagNumber.PrintableString);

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

		public static BuiltInDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			BuiltInDomainDefinedAttribute _Result = new BuiltInDomainDefinedAttribute();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out BuiltInDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BuiltInDomainDefinedAttribute();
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

		public static ExtensionAttribute Create(Asn1F.AsnReader Reader)
		{
			ExtensionAttribute _Result = new ExtensionAttribute();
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
			this.extension_attribute_type = ReadIntegerExplicit(Reader, 0);
			if (!(Asn1.Construct.CheckInSet(this.extension_attribute_type, _DefinedValues.extension_attribute_typeInSet)))
				throw new Asn1F.AsnContentException("extension_attribute_type out of bounds.");
			this.extension_attribute_value = ReadAnyExplicit(Reader, 1);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtensionAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ExtensionAttribute();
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
				WriteIntegerExplicit(Writer, 0, this.extension_attribute_type);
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

	public partial class EXTENSION_ATTRIBUTE : Asn1.Construct
	{
		public System.Numerics.BigInteger id;
		public object Type;

		public EXTENSION_ATTRIBUTE()
		{
		}

		public static EXTENSION_ATTRIBUTE Create(Asn1F.AsnReader Reader)
		{
			EXTENSION_ATTRIBUTE _Result = new EXTENSION_ATTRIBUTE();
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
			this.id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.id, _DefinedValues.idInSet)))
				throw new Asn1F.AsnContentException("id out of bounds.");
			this.Type = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EXTENSION_ATTRIBUTE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EXTENSION_ATTRIBUTE();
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
				if (!(Asn1.Construct.CheckInSet(this.id, _DefinedValues.idInSet)))
					throw new Asn1F.AsnContentException("id out of bounds.");
				WriteInteger(Writer, this.id);
				WriteAny(Writer, this.Type);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EXTENSION_ATTRIBUTE _Typed)) return false;
			if (this.GetType() == typeof(EXTENSION_ATTRIBUTE) && Object.GetType() != typeof(EXTENSION_ATTRIBUTE)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			return _Result;
		}
	}

	public partial class common_name : EXTENSION_ATTRIBUTE
	{
		public common_name()
		{
			this.Type = default(string);
			this.id = 1;
		}

		public new static common_name Create(Asn1F.AsnReader Reader)
		{
			common_name _Result = new common_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out common_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new common_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class teletex_common_name : EXTENSION_ATTRIBUTE
	{
		public teletex_common_name()
		{
			this.Type = default(string);
			this.id = 2;
		}

		public new static teletex_common_name Create(Asn1F.AsnReader Reader)
		{
			teletex_common_name _Result = new teletex_common_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out teletex_common_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new teletex_common_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_common_name : EXTENSION_ATTRIBUTE
	{
		public universal_common_name()
		{
			this.Type = new UniversalCommonName();
			this.id = 24;
		}

		public new static universal_common_name Create(Asn1F.AsnReader Reader)
		{
			universal_common_name _Result = new universal_common_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_common_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_common_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniversalCommonName : Asn1.Construct
	{
		public partial class character_encodingChoice : Asn1.Construct
		{
			public enum _Options
			{
				two_octets,
				four_octets
			}

			public _Options _choice;
			public string two_octets;
			public string four_octets;

			public static character_encodingChoice Create(Asn1F.AsnReader Reader)
			{
				character_encodingChoice _Result = new character_encodingChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 30: // BMPString
					case 62: // BMPString, constructed
						this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						this._choice = _Options.two_octets;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						this._choice = _Options.four_octets;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new character_encodingChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.two_octets:
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						if (!(this.two_octets is null))
							WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.four_octets:
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						if (!(this.four_octets is null))
							WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is character_encodingChoice _Typed)) return false;
				if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
				if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
				if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
				_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
				return _Result;
			}
		}

		public character_encodingChoice character_encoding;
		public string iso_639_language_code;

		public static UniversalCommonName Create(Asn1F.AsnReader Reader)
		{
			UniversalCommonName _Result = new UniversalCommonName();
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
			this.character_encoding = character_encodingChoice.Create(Reader);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 28:
				case 30:
				case 60:
				case 62:
					return 0;

				case 19:
				case 51:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalCommonName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalCommonName();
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
			this.character_encoding.Write(Writer);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}
			if (!(this.iso_639_language_code is null))
				WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalCommonName _Typed)) return false;
			if (this.GetType() == typeof(UniversalCommonName) && Object.GetType() != typeof(UniversalCommonName)) return Object.Equals(this);
			if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
			if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
			return _Result;
		}
	}

	public partial class teletex_organization_name : EXTENSION_ATTRIBUTE
	{
		public teletex_organization_name()
		{
			this.Type = default(string);
			this.id = 3;
		}

		public new static teletex_organization_name Create(Asn1F.AsnReader Reader)
		{
			teletex_organization_name _Result = new teletex_organization_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out teletex_organization_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new teletex_organization_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_organization_name : EXTENSION_ATTRIBUTE
	{
		public universal_organization_name()
		{
			this.Type = new UniversalOrganizationName();
			this.id = 25;
		}

		public new static universal_organization_name Create(Asn1F.AsnReader Reader)
		{
			universal_organization_name _Result = new universal_organization_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_organization_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_organization_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniversalOrganizationName : Asn1.Construct
	{
		public partial class character_encodingChoice : Asn1.Construct
		{
			public enum _Options
			{
				two_octets,
				four_octets
			}

			public _Options _choice;
			public string two_octets;
			public string four_octets;

			public static character_encodingChoice Create(Asn1F.AsnReader Reader)
			{
				character_encodingChoice _Result = new character_encodingChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 30: // BMPString
					case 62: // BMPString, constructed
						this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize2)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						this._choice = _Options.two_octets;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize2)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						this._choice = _Options.four_octets;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new character_encodingChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.two_octets:
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize2)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						if (!(this.two_octets is null))
							WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.four_octets:
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize2)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						if (!(this.four_octets is null))
							WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is character_encodingChoice _Typed)) return false;
				if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
				if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
				if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
				_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
				return _Result;
			}
		}

		public character_encodingChoice character_encoding;
		public string iso_639_language_code;

		public static UniversalOrganizationName Create(Asn1F.AsnReader Reader)
		{
			UniversalOrganizationName _Result = new UniversalOrganizationName();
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
			this.character_encoding = character_encodingChoice.Create(Reader);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize2)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 28:
				case 30:
				case 60:
				case 62:
					return 0;

				case 19:
				case 51:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalOrganizationName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalOrganizationName();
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
			this.character_encoding.Write(Writer);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize2)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}
			if (!(this.iso_639_language_code is null))
				WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalOrganizationName _Typed)) return false;
			if (this.GetType() == typeof(UniversalOrganizationName) && Object.GetType() != typeof(UniversalOrganizationName)) return Object.Equals(this);
			if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
			if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
			return _Result;
		}
	}

	public partial class teletex_personal_name : EXTENSION_ATTRIBUTE
	{
		public teletex_personal_name()
		{
			this.Type = new TeletexPersonalName();
			this.id = 4;
		}

		public new static teletex_personal_name Create(Asn1F.AsnReader Reader)
		{
			teletex_personal_name _Result = new teletex_personal_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out teletex_personal_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new teletex_personal_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TeletexPersonalName : Asn1.Construct
	{
		public string surname;
		public string given_name;
		public string initials;
		public string generation_qualifier;

		public static TeletexPersonalName Create(Asn1F.AsnReader Reader)
		{
			TeletexPersonalName _Result = new TeletexPersonalName();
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
			this.surname = ReadStringExplicit(Reader, 0, Asn1F.UniversalTagNumber.TeletexString);
			if (!(Asn1.Construct.CheckSize(this.surname, _DefinedValues.surnameSize2)))
				throw new Asn1F.AsnContentException("surname out of bounds.");
			TryReadStringExplicit(Reader, 1, Asn1F.UniversalTagNumber.TeletexString, this.given_name, out this.given_name);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize2)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			TryReadStringExplicit(Reader, 2, Asn1F.UniversalTagNumber.TeletexString, this.initials, out this.initials);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize2)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			TryReadStringExplicit(Reader, 3, Asn1F.UniversalTagNumber.TeletexString, this.generation_qualifier, out this.generation_qualifier);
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
				case 160:
					return 0;

				case 161:
					return 1;

				case 162:
					return 2;

				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TeletexPersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new TeletexPersonalName();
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
			WriteStringExplicit(Writer, 0, this.surname, Asn1F.UniversalTagNumber.TeletexString);
			if (!(this.given_name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.given_name, _DefinedValues.given_nameSize2)))
					throw new Asn1F.AsnContentException("given_name out of bounds.");
			}
			if (!(this.given_name is null))
				WriteStringExplicit(Writer, 1, this.given_name, Asn1F.UniversalTagNumber.TeletexString);
			if (!(this.initials is null))
			{
				if (!(Asn1.Construct.CheckSize(this.initials, _DefinedValues.initialsSize2)))
					throw new Asn1F.AsnContentException("initials out of bounds.");
			}
			if (!(this.initials is null))
				WriteStringExplicit(Writer, 2, this.initials, Asn1F.UniversalTagNumber.TeletexString);
			if (!(this.generation_qualifier is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generation_qualifier, _DefinedValues.generation_qualifierSize2)))
					throw new Asn1F.AsnContentException("generation_qualifier out of bounds.");
			}
			if (!(this.generation_qualifier is null))
				WriteStringExplicit(Writer, 3, this.generation_qualifier, Asn1F.UniversalTagNumber.TeletexString);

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

	public partial class universal_personal_name : EXTENSION_ATTRIBUTE
	{
		public universal_personal_name()
		{
			this.Type = new UniversalPersonalName();
			this.id = 26;
		}

		public new static universal_personal_name Create(Asn1F.AsnReader Reader)
		{
			universal_personal_name _Result = new universal_personal_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_personal_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_personal_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniversalPersonalName : Asn1.Construct
	{
		public partial class surnameSet : Asn1.Construct
		{
			public partial class character_encodingChoice : Asn1.Construct
			{
				public enum _Options
				{
					two_octets,
					four_octets
				}

				public _Options _choice;
				public string two_octets;
				public string four_octets;

				public static character_encodingChoice Create(Asn1F.AsnReader Reader)
				{
					character_encodingChoice _Result = new character_encodingChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 30: // BMPString
						case 62: // BMPString, constructed
							this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize3)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							this._choice = _Options.two_octets;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize3)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							this._choice = _Options.four_octets;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 28:
						case 30:
						case 60:
						case 62:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new character_encodingChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.two_octets:
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize3)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							if (!(this.two_octets is null))
								WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.four_octets:
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize3)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							if (!(this.four_octets is null))
								WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is character_encodingChoice _Typed)) return false;
					if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
					if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
					if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
					_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
					return _Result;
				}
			}

			public character_encodingChoice character_encoding;
			public string iso_639_language_code;

			public static surnameSet Create(Asn1F.AsnReader Reader)
			{
				surnameSet _Result = new surnameSet();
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
				this.character_encoding = character_encodingChoice.Create(Reader);
				TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize3)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						return 0;

					case 19:
					case 51:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out surnameSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new surnameSet();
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
				this.character_encoding.Write(Writer);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize3)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}
				if (!(this.iso_639_language_code is null))
					WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is surnameSet _Typed)) return false;
				if (this.GetType() == typeof(surnameSet) && Object.GetType() != typeof(surnameSet)) return Object.Equals(this);
				if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
				if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
				_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
				return _Result;
			}
		}

		public partial class given_nameSet : Asn1.Construct
		{
			public partial class character_encodingChoice : Asn1.Construct
			{
				public enum _Options
				{
					two_octets,
					four_octets
				}

				public _Options _choice;
				public string two_octets;
				public string four_octets;

				public static character_encodingChoice Create(Asn1F.AsnReader Reader)
				{
					character_encodingChoice _Result = new character_encodingChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 30: // BMPString
						case 62: // BMPString, constructed
							this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize4)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							this._choice = _Options.two_octets;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize4)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							this._choice = _Options.four_octets;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 28:
						case 30:
						case 60:
						case 62:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new character_encodingChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.two_octets:
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize4)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							if (!(this.two_octets is null))
								WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.four_octets:
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize4)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							if (!(this.four_octets is null))
								WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is character_encodingChoice _Typed)) return false;
					if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
					if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
					if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
					_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
					return _Result;
				}
			}

			public character_encodingChoice character_encoding;
			public string iso_639_language_code;

			public static given_nameSet Create(Asn1F.AsnReader Reader)
			{
				given_nameSet _Result = new given_nameSet();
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
				this.character_encoding = character_encodingChoice.Create(Reader);
				TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize4)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						return 0;

					case 19:
					case 51:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out given_nameSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new given_nameSet();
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
				this.character_encoding.Write(Writer);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize4)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}
				if (!(this.iso_639_language_code is null))
					WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is given_nameSet _Typed)) return false;
				if (this.GetType() == typeof(given_nameSet) && Object.GetType() != typeof(given_nameSet)) return Object.Equals(this);
				if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
				if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
				_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
				return _Result;
			}
		}

		public partial class initialsSet : Asn1.Construct
		{
			public partial class character_encodingChoice : Asn1.Construct
			{
				public enum _Options
				{
					two_octets,
					four_octets
				}

				public _Options _choice;
				public string two_octets;
				public string four_octets;

				public static character_encodingChoice Create(Asn1F.AsnReader Reader)
				{
					character_encodingChoice _Result = new character_encodingChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 30: // BMPString
						case 62: // BMPString, constructed
							this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize5)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							this._choice = _Options.two_octets;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize5)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							this._choice = _Options.four_octets;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 28:
						case 30:
						case 60:
						case 62:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new character_encodingChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.two_octets:
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize5)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							if (!(this.two_octets is null))
								WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.four_octets:
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize5)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							if (!(this.four_octets is null))
								WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is character_encodingChoice _Typed)) return false;
					if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
					if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
					if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
					_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
					return _Result;
				}
			}

			public character_encodingChoice character_encoding;
			public string iso_639_language_code;

			public static initialsSet Create(Asn1F.AsnReader Reader)
			{
				initialsSet _Result = new initialsSet();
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
				this.character_encoding = character_encodingChoice.Create(Reader);
				TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize5)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						return 0;

					case 19:
					case 51:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out initialsSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new initialsSet();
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
				this.character_encoding.Write(Writer);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize5)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}
				if (!(this.iso_639_language_code is null))
					WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is initialsSet _Typed)) return false;
				if (this.GetType() == typeof(initialsSet) && Object.GetType() != typeof(initialsSet)) return Object.Equals(this);
				if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
				if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
				_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
				return _Result;
			}
		}

		public partial class generation_qualifierSet : Asn1.Construct
		{
			public partial class character_encodingChoice : Asn1.Construct
			{
				public enum _Options
				{
					two_octets,
					four_octets
				}

				public _Options _choice;
				public string two_octets;
				public string four_octets;

				public static character_encodingChoice Create(Asn1F.AsnReader Reader)
				{
					character_encodingChoice _Result = new character_encodingChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 30: // BMPString
						case 62: // BMPString, constructed
							this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize6)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							this._choice = _Options.two_octets;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize6)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							this._choice = _Options.four_octets;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 28:
						case 30:
						case 60:
						case 62:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new character_encodingChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.two_octets:
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize6)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							if (!(this.two_octets is null))
								WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.four_octets:
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize6)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							if (!(this.four_octets is null))
								WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is character_encodingChoice _Typed)) return false;
					if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
					if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
					if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
					_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
					return _Result;
				}
			}

			public character_encodingChoice character_encoding;
			public string iso_639_language_code;

			public static generation_qualifierSet Create(Asn1F.AsnReader Reader)
			{
				generation_qualifierSet _Result = new generation_qualifierSet();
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
				this.character_encoding = character_encodingChoice.Create(Reader);
				TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize6)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						return 0;

					case 19:
					case 51:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out generation_qualifierSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new generation_qualifierSet();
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
				this.character_encoding.Write(Writer);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize6)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}
				if (!(this.iso_639_language_code is null))
					WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is generation_qualifierSet _Typed)) return false;
				if (this.GetType() == typeof(generation_qualifierSet) && Object.GetType() != typeof(generation_qualifierSet)) return Object.Equals(this);
				if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
				if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
				_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
				return _Result;
			}
		}

		public surnameSet surname;
		public given_nameSet given_name;
		public initialsSet initials;
		public generation_qualifierSet generation_qualifier;

		public static UniversalPersonalName Create(Asn1F.AsnReader Reader)
		{
			UniversalPersonalName _Result = new UniversalPersonalName();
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
			this.surname = ReadConstructExplicit<surnameSet>(Reader, 0);
			TryReadConstructExplicit<given_nameSet>(Reader, 1, this.given_name, out this.given_name);
			TryReadConstructExplicit<initialsSet>(Reader, 2, this.initials, out this.initials);
			TryReadConstructExplicit<generation_qualifierSet>(Reader, 3, this.generation_qualifier, out this.generation_qualifier);

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				case 162:
					return 2;

				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalPersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalPersonalName();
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
			WriteConstructExplicit(Writer, 0, this.surname);
			if (!(this.given_name is null))
				WriteConstructExplicit(Writer, 1, this.given_name);
			if (!(this.initials is null))
				WriteConstructExplicit(Writer, 2, this.initials);
			if (!(this.generation_qualifier is null))
				WriteConstructExplicit(Writer, 3, this.generation_qualifier);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalPersonalName _Typed)) return false;
			if (this.GetType() == typeof(UniversalPersonalName) && Object.GetType() != typeof(UniversalPersonalName)) return Object.Equals(this);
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

	public partial class teletex_organizational_unit_names : EXTENSION_ATTRIBUTE
	{
		public teletex_organizational_unit_names()
		{
			this.Type = default(string[]);
			this.id = 5;
		}

		public new static teletex_organizational_unit_names Create(Asn1F.AsnReader Reader)
		{
			teletex_organizational_unit_names _Result = new teletex_organizational_unit_names();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out teletex_organizational_unit_names _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new teletex_organizational_unit_names();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_organizational_unit_names : EXTENSION_ATTRIBUTE
	{
		public universal_organizational_unit_names()
		{
			this.Type = default(UniversalOrganizationalUnitName[]);
			this.id = 27;
		}

		public new static universal_organizational_unit_names Create(Asn1F.AsnReader Reader)
		{
			universal_organizational_unit_names _Result = new universal_organizational_unit_names();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_organizational_unit_names _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_organizational_unit_names();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniversalOrganizationalUnitName : Asn1.Construct
	{
		public partial class character_encodingChoice : Asn1.Construct
		{
			public enum _Options
			{
				two_octets,
				four_octets
			}

			public _Options _choice;
			public string two_octets;
			public string four_octets;

			public static character_encodingChoice Create(Asn1F.AsnReader Reader)
			{
				character_encodingChoice _Result = new character_encodingChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 30: // BMPString
					case 62: // BMPString, constructed
						this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize7)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						this._choice = _Options.two_octets;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize7)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						this._choice = _Options.four_octets;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new character_encodingChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.two_octets:
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize7)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						if (!(this.two_octets is null))
							WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.four_octets:
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize7)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						if (!(this.four_octets is null))
							WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is character_encodingChoice _Typed)) return false;
				if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
				if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
				if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
				_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
				return _Result;
			}
		}

		public character_encodingChoice character_encoding;
		public string iso_639_language_code;

		public static UniversalOrganizationalUnitName Create(Asn1F.AsnReader Reader)
		{
			UniversalOrganizationalUnitName _Result = new UniversalOrganizationalUnitName();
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
			this.character_encoding = character_encodingChoice.Create(Reader);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize7)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 28:
				case 30:
				case 60:
				case 62:
					return 0;

				case 19:
				case 51:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalOrganizationalUnitName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalOrganizationalUnitName();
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
			this.character_encoding.Write(Writer);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize7)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}
			if (!(this.iso_639_language_code is null))
				WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalOrganizationalUnitName _Typed)) return false;
			if (this.GetType() == typeof(UniversalOrganizationalUnitName) && Object.GetType() != typeof(UniversalOrganizationalUnitName)) return Object.Equals(this);
			if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
			if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
			return _Result;
		}
	}

	public partial class pds_name : EXTENSION_ATTRIBUTE
	{
		public pds_name()
		{
			this.Type = default(string);
			this.id = 7;
		}

		public new static pds_name Create(Asn1F.AsnReader Reader)
		{
			pds_name _Result = new pds_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pds_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pds_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class physical_delivery_country_name : EXTENSION_ATTRIBUTE
	{
		public physical_delivery_country_name()
		{
			this.Type = new PhysicalDeliveryCountryName();
			this.id = 8;
		}

		public new static physical_delivery_country_name Create(Asn1F.AsnReader Reader)
		{
			physical_delivery_country_name _Result = new physical_delivery_country_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out physical_delivery_country_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new physical_delivery_country_name();
			_Result.Read(Reader);
			return true;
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

		public static PhysicalDeliveryCountryName Create(Asn1F.AsnReader Reader)
		{
			PhysicalDeliveryCountryName _Result = new PhysicalDeliveryCountryName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out PhysicalDeliveryCountryName _Result)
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

			_Result = new PhysicalDeliveryCountryName();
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

	public partial class postal_code : EXTENSION_ATTRIBUTE
	{
		public postal_code()
		{
			this.Type = new PostalCode();
			this.id = 9;
		}

		public new static postal_code Create(Asn1F.AsnReader Reader)
		{
			postal_code _Result = new postal_code();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out postal_code _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new postal_code();
			_Result.Read(Reader);
			return true;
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

		public static PostalCode Create(Asn1F.AsnReader Reader)
		{
			PostalCode _Result = new PostalCode();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out PostalCode _Result)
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

			_Result = new PostalCode();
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

	public partial class physical_delivery_office_name : EXTENSION_ATTRIBUTE
	{
		public physical_delivery_office_name()
		{
			this.Type = new PDSParameter();
			this.id = 10;
		}

		public new static physical_delivery_office_name Create(Asn1F.AsnReader Reader)
		{
			physical_delivery_office_name _Result = new physical_delivery_office_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out physical_delivery_office_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new physical_delivery_office_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_physical_delivery_office_name : EXTENSION_ATTRIBUTE
	{
		public universal_physical_delivery_office_name()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 29;
		}

		public new static universal_physical_delivery_office_name Create(Asn1F.AsnReader Reader)
		{
			universal_physical_delivery_office_name _Result = new universal_physical_delivery_office_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_physical_delivery_office_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_physical_delivery_office_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class physical_delivery_office_number : EXTENSION_ATTRIBUTE
	{
		public physical_delivery_office_number()
		{
			this.Type = new PDSParameter();
			this.id = 11;
		}

		public new static physical_delivery_office_number Create(Asn1F.AsnReader Reader)
		{
			physical_delivery_office_number _Result = new physical_delivery_office_number();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out physical_delivery_office_number _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new physical_delivery_office_number();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_physical_delivery_office_number : EXTENSION_ATTRIBUTE
	{
		public universal_physical_delivery_office_number()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 30;
		}

		public new static universal_physical_delivery_office_number Create(Asn1F.AsnReader Reader)
		{
			universal_physical_delivery_office_number _Result = new universal_physical_delivery_office_number();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_physical_delivery_office_number _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_physical_delivery_office_number();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class extension_OR_address_components : EXTENSION_ATTRIBUTE
	{
		public extension_OR_address_components()
		{
			this.Type = new PDSParameter();
			this.id = 12;
		}

		public new static extension_OR_address_components Create(Asn1F.AsnReader Reader)
		{
			extension_OR_address_components _Result = new extension_OR_address_components();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extension_OR_address_components _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extension_OR_address_components();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_extension_OR_address_components : EXTENSION_ATTRIBUTE
	{
		public universal_extension_OR_address_components()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 31;
		}

		public new static universal_extension_OR_address_components Create(Asn1F.AsnReader Reader)
		{
			universal_extension_OR_address_components _Result = new universal_extension_OR_address_components();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_extension_OR_address_components _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_extension_OR_address_components();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class physical_delivery_personal_name : EXTENSION_ATTRIBUTE
	{
		public physical_delivery_personal_name()
		{
			this.Type = new PDSParameter();
			this.id = 13;
		}

		public new static physical_delivery_personal_name Create(Asn1F.AsnReader Reader)
		{
			physical_delivery_personal_name _Result = new physical_delivery_personal_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out physical_delivery_personal_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new physical_delivery_personal_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_physical_delivery_personal_name : EXTENSION_ATTRIBUTE
	{
		public universal_physical_delivery_personal_name()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 32;
		}

		public new static universal_physical_delivery_personal_name Create(Asn1F.AsnReader Reader)
		{
			universal_physical_delivery_personal_name _Result = new universal_physical_delivery_personal_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_physical_delivery_personal_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_physical_delivery_personal_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class physical_delivery_organization_name : EXTENSION_ATTRIBUTE
	{
		public physical_delivery_organization_name()
		{
			this.Type = new PDSParameter();
			this.id = 14;
		}

		public new static physical_delivery_organization_name Create(Asn1F.AsnReader Reader)
		{
			physical_delivery_organization_name _Result = new physical_delivery_organization_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out physical_delivery_organization_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new physical_delivery_organization_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_physical_delivery_organization_name : EXTENSION_ATTRIBUTE
	{
		public universal_physical_delivery_organization_name()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 33;
		}

		public new static universal_physical_delivery_organization_name Create(Asn1F.AsnReader Reader)
		{
			universal_physical_delivery_organization_name _Result = new universal_physical_delivery_organization_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_physical_delivery_organization_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_physical_delivery_organization_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class extension_physical_delivery_address_components : EXTENSION_ATTRIBUTE
	{
		public extension_physical_delivery_address_components()
		{
			this.Type = new PDSParameter();
			this.id = 15;
		}

		public new static extension_physical_delivery_address_components Create(Asn1F.AsnReader Reader)
		{
			extension_physical_delivery_address_components _Result = new extension_physical_delivery_address_components();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extension_physical_delivery_address_components _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extension_physical_delivery_address_components();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_extension_physical_delivery_address_components : EXTENSION_ATTRIBUTE
	{
		public universal_extension_physical_delivery_address_components()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 34;
		}

		public new static universal_extension_physical_delivery_address_components Create(Asn1F.AsnReader Reader)
		{
			universal_extension_physical_delivery_address_components _Result = new universal_extension_physical_delivery_address_components();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_extension_physical_delivery_address_components _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_extension_physical_delivery_address_components();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unformatted_postal_address : EXTENSION_ATTRIBUTE
	{
		public unformatted_postal_address()
		{
			this.Type = new UnformattedPostalAddress();
			this.id = 16;
		}

		public new static unformatted_postal_address Create(Asn1F.AsnReader Reader)
		{
			unformatted_postal_address _Result = new unformatted_postal_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unformatted_postal_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unformatted_postal_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UnformattedPostalAddress : Asn1.Construct
	{
		public string[] printable_address;
		public string teletex_string;

		public static UnformattedPostalAddress Create(Asn1F.AsnReader Reader)
		{
			UnformattedPostalAddress _Result = new UnformattedPostalAddress();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out UnformattedPostalAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UnformattedPostalAddress();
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

	public partial class universal_unformatted_postal_address : EXTENSION_ATTRIBUTE
	{
		public universal_unformatted_postal_address()
		{
			this.Type = new UniversalUnformattedPostalAddress();
			this.id = 35;
		}

		public new static universal_unformatted_postal_address Create(Asn1F.AsnReader Reader)
		{
			universal_unformatted_postal_address _Result = new universal_unformatted_postal_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_unformatted_postal_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_unformatted_postal_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniversalUnformattedPostalAddress : Asn1.Construct
	{
		public partial class character_encodingChoice : Asn1.Construct
		{
			public enum _Options
			{
				two_octets,
				four_octets
			}

			public _Options _choice;
			public string two_octets;
			public string four_octets;

			public static character_encodingChoice Create(Asn1F.AsnReader Reader)
			{
				character_encodingChoice _Result = new character_encodingChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 30: // BMPString
					case 62: // BMPString, constructed
						this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize9)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						this._choice = _Options.two_octets;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize9)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						this._choice = _Options.four_octets;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new character_encodingChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.two_octets:
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize9)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						if (!(this.two_octets is null))
							WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.four_octets:
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize9)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						if (!(this.four_octets is null))
							WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is character_encodingChoice _Typed)) return false;
				if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
				if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
				if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
				_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
				return _Result;
			}
		}

		public character_encodingChoice character_encoding;
		public string iso_639_language_code;

		public static UniversalUnformattedPostalAddress Create(Asn1F.AsnReader Reader)
		{
			UniversalUnformattedPostalAddress _Result = new UniversalUnformattedPostalAddress();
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
			this.character_encoding = character_encodingChoice.Create(Reader);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize9)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 28:
				case 30:
				case 60:
				case 62:
					return 0;

				case 19:
				case 51:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalUnformattedPostalAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalUnformattedPostalAddress();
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
			this.character_encoding.Write(Writer);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize9)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}
			if (!(this.iso_639_language_code is null))
				WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalUnformattedPostalAddress _Typed)) return false;
			if (this.GetType() == typeof(UniversalUnformattedPostalAddress) && Object.GetType() != typeof(UniversalUnformattedPostalAddress)) return Object.Equals(this);
			if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
			if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
			return _Result;
		}
	}

	public partial class street_address : EXTENSION_ATTRIBUTE
	{
		public street_address()
		{
			this.Type = new PDSParameter();
			this.id = 17;
		}

		public new static street_address Create(Asn1F.AsnReader Reader)
		{
			street_address _Result = new street_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out street_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new street_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_street_address : EXTENSION_ATTRIBUTE
	{
		public universal_street_address()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 36;
		}

		public new static universal_street_address Create(Asn1F.AsnReader Reader)
		{
			universal_street_address _Result = new universal_street_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_street_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_street_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class post_office_box_address : EXTENSION_ATTRIBUTE
	{
		public post_office_box_address()
		{
			this.Type = new PDSParameter();
			this.id = 18;
		}

		public new static post_office_box_address Create(Asn1F.AsnReader Reader)
		{
			post_office_box_address _Result = new post_office_box_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out post_office_box_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new post_office_box_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_post_office_box_address : EXTENSION_ATTRIBUTE
	{
		public universal_post_office_box_address()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 37;
		}

		public new static universal_post_office_box_address Create(Asn1F.AsnReader Reader)
		{
			universal_post_office_box_address _Result = new universal_post_office_box_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_post_office_box_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_post_office_box_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class poste_restante_address : EXTENSION_ATTRIBUTE
	{
		public poste_restante_address()
		{
			this.Type = new PDSParameter();
			this.id = 19;
		}

		public new static poste_restante_address Create(Asn1F.AsnReader Reader)
		{
			poste_restante_address _Result = new poste_restante_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out poste_restante_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new poste_restante_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_poste_restante_address : EXTENSION_ATTRIBUTE
	{
		public universal_poste_restante_address()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 38;
		}

		public new static universal_poste_restante_address Create(Asn1F.AsnReader Reader)
		{
			universal_poste_restante_address _Result = new universal_poste_restante_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_poste_restante_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_poste_restante_address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unique_postal_name : EXTENSION_ATTRIBUTE
	{
		public unique_postal_name()
		{
			this.Type = new PDSParameter();
			this.id = 20;
		}

		public new static unique_postal_name Create(Asn1F.AsnReader Reader)
		{
			unique_postal_name _Result = new unique_postal_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unique_postal_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unique_postal_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_unique_postal_name : EXTENSION_ATTRIBUTE
	{
		public universal_unique_postal_name()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 39;
		}

		public new static universal_unique_postal_name Create(Asn1F.AsnReader Reader)
		{
			universal_unique_postal_name _Result = new universal_unique_postal_name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_unique_postal_name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_unique_postal_name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class local_postal_attributes : EXTENSION_ATTRIBUTE
	{
		public local_postal_attributes()
		{
			this.Type = new PDSParameter();
			this.id = 21;
		}

		public new static local_postal_attributes Create(Asn1F.AsnReader Reader)
		{
			local_postal_attributes _Result = new local_postal_attributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out local_postal_attributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new local_postal_attributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class universal_local_postal_attributes : EXTENSION_ATTRIBUTE
	{
		public universal_local_postal_attributes()
		{
			this.Type = new UniversalPDSParameter();
			this.id = 40;
		}

		public new static universal_local_postal_attributes Create(Asn1F.AsnReader Reader)
		{
			universal_local_postal_attributes _Result = new universal_local_postal_attributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_local_postal_attributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_local_postal_attributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PDSParameter : Asn1.Construct
	{
		public string printable_string;
		public string teletex_string;

		public static PDSParameter Create(Asn1F.AsnReader Reader)
		{
			PDSParameter _Result = new PDSParameter();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out PDSParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new PDSParameter();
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

	public partial class UniversalPDSParameter : Asn1.Construct
	{
		public partial class character_encodingChoice : Asn1.Construct
		{
			public enum _Options
			{
				two_octets,
				four_octets
			}

			public _Options _choice;
			public string two_octets;
			public string four_octets;

			public static character_encodingChoice Create(Asn1F.AsnReader Reader)
			{
				character_encodingChoice _Result = new character_encodingChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 30: // BMPString
					case 62: // BMPString, constructed
						this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize8)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						this._choice = _Options.two_octets;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize8)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						this._choice = _Options.four_octets;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new character_encodingChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.two_octets:
						if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize8)))
							throw new Asn1F.AsnContentException("two_octets out of bounds.");
						if (!(this.two_octets is null))
							WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.four_octets:
						if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize8)))
							throw new Asn1F.AsnContentException("four_octets out of bounds.");
						if (!(this.four_octets is null))
							WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is character_encodingChoice _Typed)) return false;
				if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
				if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
				if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
				_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
				return _Result;
			}
		}

		public character_encodingChoice character_encoding;
		public string iso_639_language_code;

		public static UniversalPDSParameter Create(Asn1F.AsnReader Reader)
		{
			UniversalPDSParameter _Result = new UniversalPDSParameter();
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
			this.character_encoding = character_encodingChoice.Create(Reader);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize8)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 28:
				case 30:
				case 60:
				case 62:
					return 0;

				case 19:
				case 51:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalPDSParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalPDSParameter();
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
			this.character_encoding.Write(Writer);
			if (!(this.iso_639_language_code is null))
			{
				if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize8)))
					throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
			}
			if (!(this.iso_639_language_code is null))
				WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalPDSParameter _Typed)) return false;
			if (this.GetType() == typeof(UniversalPDSParameter) && Object.GetType() != typeof(UniversalPDSParameter)) return Object.Equals(this);
			if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
			if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
			return _Result;
		}
	}

	public partial class extended_network_address : EXTENSION_ATTRIBUTE
	{
		public extended_network_address()
		{
			this.Type = new ExtendedNetworkAddress();
			this.id = 22;
		}

		public new static extended_network_address Create(Asn1F.AsnReader Reader)
		{
			extended_network_address _Result = new extended_network_address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extended_network_address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extended_network_address();
			_Result.Read(Reader);
			return true;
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
				this.number = ReadStringExplicit(Reader, 0, Asn1F.UniversalTagNumber.NumericString);
				if (!(Asn1.Construct.CheckSize(this.number, _DefinedValues.numberSize)))
					throw new Asn1F.AsnContentException("number out of bounds.");
				TryReadStringExplicit(Reader, 1, Asn1F.UniversalTagNumber.NumericString, this.sub_address, out this.sub_address);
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
					WriteStringExplicit(Writer, 0, this.number, Asn1F.UniversalTagNumber.NumericString);
					if (!(this.sub_address is null))
					{
						if (!(Asn1.Construct.CheckSize(this.sub_address, _DefinedValues.sub_addressSize)))
							throw new Asn1F.AsnContentException("sub_address out of bounds.");
					}
					if (!(this.sub_address is null))
						WriteStringExplicit(Writer, 1, this.sub_address, Asn1F.UniversalTagNumber.NumericString);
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
		public PresentationAddress psap_address;

		public static ExtendedNetworkAddress Create(Asn1F.AsnReader Reader)
		{
			ExtendedNetworkAddress _Result = new ExtendedNetworkAddress();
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
					this.psap_address = ReadConstructExplicit<PresentationAddress>(Reader, 0);
					this._choice = _Options.psap_address;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtendedNetworkAddress _Result)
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

			_Result = new ExtendedNetworkAddress();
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
						WriteConstructExplicit(Writer, 0, this.psap_address);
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

	public partial class terminal_type : EXTENSION_ATTRIBUTE
	{
		public terminal_type()
		{
			this.Type = default(TerminalType);
			this.id = 23;
		}

		public new static terminal_type Create(Asn1F.AsnReader Reader)
		{
			terminal_type _Result = new terminal_type();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out terminal_type _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new terminal_type();
			_Result.Read(Reader);
			return true;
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

	public partial class teletex_domain_defined_attributes : EXTENSION_ATTRIBUTE
	{
		public teletex_domain_defined_attributes()
		{
			this.Type = default(TeletexDomainDefinedAttribute[]);
			this.id = 6;
		}

		public new static teletex_domain_defined_attributes Create(Asn1F.AsnReader Reader)
		{
			teletex_domain_defined_attributes _Result = new teletex_domain_defined_attributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out teletex_domain_defined_attributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new teletex_domain_defined_attributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TeletexDomainDefinedAttribute : Asn1.Construct
	{
		public string type;
		public string @value;

		public static TeletexDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			TeletexDomainDefinedAttribute _Result = new TeletexDomainDefinedAttribute();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out TeletexDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TeletexDomainDefinedAttribute();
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

	public partial class universal_domain_defined_attributes : EXTENSION_ATTRIBUTE
	{
		public universal_domain_defined_attributes()
		{
			this.Type = default(UniversalDomainDefinedAttribute[]);
			this.id = 28;
		}

		public new static universal_domain_defined_attributes Create(Asn1F.AsnReader Reader)
		{
			universal_domain_defined_attributes _Result = new universal_domain_defined_attributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out universal_domain_defined_attributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new universal_domain_defined_attributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniversalDomainDefinedAttribute : Asn1.Construct
	{
		public partial class typeSet : Asn1.Construct
		{
			public partial class character_encodingChoice : Asn1.Construct
			{
				public enum _Options
				{
					two_octets,
					four_octets
				}

				public _Options _choice;
				public string two_octets;
				public string four_octets;

				public static character_encodingChoice Create(Asn1F.AsnReader Reader)
				{
					character_encodingChoice _Result = new character_encodingChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 30: // BMPString
						case 62: // BMPString, constructed
							this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize10)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							this._choice = _Options.two_octets;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize10)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							this._choice = _Options.four_octets;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 28:
						case 30:
						case 60:
						case 62:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new character_encodingChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.two_octets:
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize10)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							if (!(this.two_octets is null))
								WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.four_octets:
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize10)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							if (!(this.four_octets is null))
								WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is character_encodingChoice _Typed)) return false;
					if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
					if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
					if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
					_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
					return _Result;
				}
			}

			public character_encodingChoice character_encoding;
			public string iso_639_language_code;

			public static typeSet Create(Asn1F.AsnReader Reader)
			{
				typeSet _Result = new typeSet();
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
				this.character_encoding = character_encodingChoice.Create(Reader);
				TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize10)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						return 0;

					case 19:
					case 51:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out typeSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new typeSet();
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
				this.character_encoding.Write(Writer);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize10)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}
				if (!(this.iso_639_language_code is null))
					WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is typeSet _Typed)) return false;
				if (this.GetType() == typeof(typeSet) && Object.GetType() != typeof(typeSet)) return Object.Equals(this);
				if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
				if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
				_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
				return _Result;
			}
		}

		public partial class @valueSet : Asn1.Construct
		{
			public partial class character_encodingChoice : Asn1.Construct
			{
				public enum _Options
				{
					two_octets,
					four_octets
				}

				public _Options _choice;
				public string two_octets;
				public string four_octets;

				public static character_encodingChoice Create(Asn1F.AsnReader Reader)
				{
					character_encodingChoice _Result = new character_encodingChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 30: // BMPString
						case 62: // BMPString, constructed
							this.two_octets = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize11)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							this._choice = _Options.two_octets;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.four_octets = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize11)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							this._choice = _Options.four_octets;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out character_encodingChoice _Result)
				{
					if (!Reader.HasData)
					{
						_Result = null;
						return false;
					}

					switch (ToInt32(Reader.PeekTag()))
					{
						case 28:
						case 30:
						case 60:
						case 62:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new character_encodingChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.two_octets:
							if (!(Asn1.Construct.CheckSize(this.two_octets, _DefinedValues.two_octetsSize11)))
								throw new Asn1F.AsnContentException("two_octets out of bounds.");
							if (!(this.two_octets is null))
								WriteString(Writer, this.two_octets, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.four_octets:
							if (!(Asn1.Construct.CheckSize(this.four_octets, _DefinedValues.four_octetsSize11)))
								throw new Asn1F.AsnContentException("four_octets out of bounds.");
							if (!(this.four_octets is null))
								WriteString(Writer, this.four_octets, Asn1F.UniversalTagNumber.UniversalString);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is character_encodingChoice _Typed)) return false;
					if (this.GetType() == typeof(character_encodingChoice) && Object.GetType() != typeof(character_encodingChoice)) return Object.Equals(this);
					if (!AreEqual(this.two_octets, _Typed.two_octets)) return false;
					if (!AreEqual(this.four_octets, _Typed.four_octets)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.two_octets);
					_Result ^= _Result << 5 ^ CalcHashCode(this.four_octets);
					return _Result;
				}
			}

			public character_encodingChoice character_encoding;
			public string iso_639_language_code;

			public static @valueSet Create(Asn1F.AsnReader Reader)
			{
				@valueSet _Result = new @valueSet();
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
				this.character_encoding = character_encodingChoice.Create(Reader);
				TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.iso_639_language_code, out this.iso_639_language_code);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize11)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 28:
					case 30:
					case 60:
					case 62:
						return 0;

					case 19:
					case 51:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out @valueSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new @valueSet();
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
				this.character_encoding.Write(Writer);
				if (!(this.iso_639_language_code is null))
				{
					if (!(Asn1.Construct.CheckSize(this.iso_639_language_code, _DefinedValues.iso_639_language_codeSize11)))
						throw new Asn1F.AsnContentException("iso_639_language_code out of bounds.");
				}
				if (!(this.iso_639_language_code is null))
					WriteString(Writer, this.iso_639_language_code, Asn1F.UniversalTagNumber.PrintableString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is @valueSet _Typed)) return false;
				if (this.GetType() == typeof(@valueSet) && Object.GetType() != typeof(@valueSet)) return Object.Equals(this);
				if (!AreEqual(this.character_encoding, _Typed.character_encoding)) return false;
				if (!AreEqual(this.iso_639_language_code, _Typed.iso_639_language_code)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.character_encoding);
				_Result ^= _Result << 5 ^ CalcHashCode(this.iso_639_language_code);
				return _Result;
			}
		}

		public typeSet type;
		public @valueSet @value;

		public static UniversalDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			UniversalDomainDefinedAttribute _Result = new UniversalDomainDefinedAttribute();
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
			this.type = typeSet.Create(Reader);
			this.@value = @valueSet.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UniversalDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UniversalDomainDefinedAttribute();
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
				this.type.Write(Writer);
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniversalDomainDefinedAttribute _Typed)) return false;
			if (this.GetType() == typeof(UniversalDomainDefinedAttribute) && Object.GetType() != typeof(UniversalDomainDefinedAttribute)) return Object.Equals(this);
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
