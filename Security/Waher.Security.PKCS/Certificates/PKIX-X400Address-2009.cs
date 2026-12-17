using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\PKIX-X400Address-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX_X400Address_2009
{
	public static partial class _DefinedValues
	{
		public static readonly System.Numerics.BigInteger ub_match = 128;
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
		public static readonly System.Numerics.BigInteger ub_surname_length = 40;
		public static readonly System.Numerics.BigInteger ub_terminal_id_length = 24;
		public static readonly System.Numerics.BigInteger ub_unformatted_address_length = 180;
		public static readonly System.Numerics.BigInteger ub_x121_address_length = 16;
		public static readonly Asn1.Construct.ISet x121_dcc_codeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_country_name_numeric_length);
		public static readonly Asn1.Construct.ISet iso_3166_alpha2_codeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_country_name_alpha_length);
		public static readonly Asn1.Construct.ISet numericSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet printableSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet numericSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet printableSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_name_length);
		public static readonly Asn1.Construct.ISet surnameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_surname_length);
		public static readonly Asn1.Construct.ISet given_nameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_given_name_length);
		public static readonly Asn1.Construct.ISet initialsSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_initials_length);
		public static readonly Asn1.Construct.ISet generation_qualifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet network_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_x121_address_length);
		public static readonly Asn1.Construct.ISet terminal_identifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_terminal_id_length);
		public static readonly Asn1.Construct.ISet organization_nameSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet numeric_user_identifierSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_numeric_user_id_length);
		public static readonly Asn1.Construct.ISet organizational_unit_namesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_organizational_units);
		public static readonly Asn1.Construct.ISet typeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet @valueSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_defined_attribute_value_length);
		public static readonly Asn1.Construct.ISet idInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_extension_attributes);
		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE[] SupportedExtensionAttributes = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE[]
		{
			new ea_commonName(),
			new ea_teletexCommonName(),
			new ea_teletexOrganizationName(),
			new ea_teletexPersonalName(),
			new ea_teletexOrganizationalUnitNames(),
			new ea_pDSName(),
			new ea_physicalDeliveryCountryName(),
			new ea_postalCode(),
			new ea_physicalDeliveryOfficeName(),
			new ea_physicalDeliveryOfficeNumber(),
			new ea_extensionORAddressComponents(),
			new ea_physicalDeliveryPersonalName(),
			new ea_physicalDeliveryOrganizationName(),
			new ea_extensionPhysicalDeliveryAddressComponents(),
			new ea_unformattedPostalAddress(),
			new ea_streetAddress(),
			new ea_postOfficeBoxAddress(),
			new ea_posteRestanteAddress(),
			new ea_uniquePostalName(),
			new ea_localPostalAttributes(),
			new ea_extendedNetworkAddress(),
			new ea_terminalType(),
			new ea_teletexDomainDefinedAttributes()
		};
		public static readonly Asn1.Construct.ISet extension_attribute_typeInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_extension_attributes);
		public static readonly Asn1.Construct.ISet built_in_domain_defined_attributesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_defined_attributes);
		public static readonly Asn1.Construct.ISet extension_attributesSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_extension_attributes);
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_common_name_length);
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_common_name_length);
		public static readonly Asn1.Construct.ISet TypeSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_organization_name_length);
		public static readonly Asn1.Construct.ISet surnameSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_surname_length);
		public static readonly Asn1.Construct.ISet given_nameSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_given_name_length);
		public static readonly Asn1.Construct.ISet initialsSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_initials_length);
		public static readonly Asn1.Construct.ISet generation_qualifierSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_generation_qualifier_length);
		public static readonly Asn1.Construct.ISet TypeSize4 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_organizational_units);
		public static readonly Asn1.Construct.ISet TypeSize5 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_pds_name_length);
		public static readonly Asn1.Construct.ISet x121_dcc_codeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_country_name_numeric_length);
		public static readonly Asn1.Construct.ISet iso_3166_alpha2_codeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_country_name_alpha_length);
		public static readonly Asn1.Construct.ISet numeric_codeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_postal_code_length);
		public static readonly Asn1.Construct.ISet printable_codeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_postal_code_length);
		public static readonly Asn1.Construct.ISet printable_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_pds_physical_address_lines);
		public static readonly Asn1.Construct.ISet teletex_stringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_unformatted_address_length);
		public static readonly Asn1.Construct.ISet printable_stringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet teletex_stringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_pds_parameter_length);
		public static readonly Asn1.Construct.ISet numberSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_e163_4_number_length);
		public static readonly Asn1.Construct.ISet sub_addressSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_e163_4_sub_address_length);
		public static readonly Asn1.Construct.ISet nAddressesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_defined_attributes);
		public static readonly Asn1.Construct.ISet typeSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_defined_attribute_type_length);
		public static readonly Asn1.Construct.ISet @valueSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009._DefinedValues.ub_domain_defined_attribute_value_length);
	}

	public partial class ORAddress : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes built_in_standard_attributes;
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute[] built_in_domain_defined_attributes;
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute[] extension_attributes;

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress();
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
			this.built_in_standard_attributes = Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes.Create(Reader);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute _Item1) => Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute.TryCreate(_Reader1, out _Item1), this.built_in_domain_defined_attributes, out this.built_in_domain_defined_attributes);
			if (!(this.built_in_domain_defined_attributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.built_in_domain_defined_attributes, _DefinedValues.built_in_domain_defined_attributesSize)))
					throw new Asn1F.AsnContentException("built_in_domain_defined_attributes out of bounds.");
			}
			TryReadSetOf<Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute _Item1) => Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute.TryCreate(_Reader1, out _Item1), this.extension_attributes, out this.extension_attributes);
			if (!(this.extension_attributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extension_attributes, _DefinedValues.extension_attributesSize)))
					throw new Asn1F.AsnContentException("extension_attributes out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress();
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
					WriteArray(Writer, this.built_in_domain_defined_attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.extension_attributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extension_attributes, _DefinedValues.extension_attributesSize)))
						throw new Asn1F.AsnContentException("extension_attributes out of bounds.");
				}
				if (!(this.extension_attributes is null))
					WriteSetOf(Writer, this.extension_attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute _Item1) => _Item1.Write(_Writer1));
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
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName country_name;
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName administration_domain_name;
		public string network_address;
		public string terminal_identifier;
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName private_domain_name;
		public string organization_name;
		public string numeric_user_identifier;
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName personal_name;
		public string[] organizational_unit_names;

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes();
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
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName.TryCreate(Reader, out this.country_name);
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName.TryCreate(Reader, out this.administration_domain_name);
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName>(Reader, 2, this.private_domain_name, out this.private_domain_name);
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
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName>(Reader, 5, this.personal_name, out this.personal_name);
			TryReadArrayImplicit<string>(Reader, 6, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.PrintableString, default, out _Item1), this.organizational_unit_names, out this.organizational_unit_names);
			if (!(this.organizational_unit_names is null))
			{
				if (!(Asn1.Construct.CheckSize(this.organizational_unit_names, _DefinedValues.organizational_unit_namesSize)))
					throw new Asn1F.AsnContentException("organizational_unit_names out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInStandardAttributes();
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

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.CountryName();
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

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.AdministrationDomainName();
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

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PrivateDomainName();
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

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PersonalName();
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

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.BuiltInDomainDefinedAttribute();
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

	public partial class EXTENSION_ATTRIBUTE : Asn1.Construct
	{
		public System.Numerics.BigInteger id;
		public object Type;

		public EXTENSION_ATTRIBUTE()
		{
		}

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE();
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
			this.id = ReadIntegerExplicit(Reader, 0);
			if (!(Asn1.Construct.CheckInSet(this.id, _DefinedValues.idInSet)))
				throw new Asn1F.AsnContentException("id out of bounds.");
			this.Type = ReadAnyExplicit(Reader, 1);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE();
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
				WriteIntegerExplicit(Writer, 0, this.id);
				WriteAnyExplicit(Writer, 1, this.Type);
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

	public partial class ExtensionAttribute : Asn1.Construct
	{
		public System.Numerics.BigInteger extension_attribute_type;
		public object extension_attribute_value;

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ExtensionAttribute();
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

	public partial class ea_commonName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_commonName()
		{
			this.Type = default(string);
			this.id = 1;
		}

		public new static ea_commonName Create(Asn1F.AsnReader Reader)
		{
			ea_commonName _Result = new ea_commonName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_commonName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_commonName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_teletexCommonName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_teletexCommonName()
		{
			this.Type = default(string);
			this.id = 2;
		}

		public new static ea_teletexCommonName Create(Asn1F.AsnReader Reader)
		{
			ea_teletexCommonName _Result = new ea_teletexCommonName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_teletexCommonName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_teletexCommonName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_teletexOrganizationName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_teletexOrganizationName()
		{
			this.Type = default(string);
			this.id = 3;
		}

		public new static ea_teletexOrganizationName Create(Asn1F.AsnReader Reader)
		{
			ea_teletexOrganizationName _Result = new ea_teletexOrganizationName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_teletexOrganizationName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_teletexOrganizationName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_teletexPersonalName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public partial class TypeSet : Asn1.Construct
		{
			public string surname;
			public string given_name;
			public string initials;
			public string generation_qualifier;

			public static TypeSet Create(Asn1F.AsnReader Reader)
			{
				TypeSet _Result = new TypeSet();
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new TypeSet();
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
				if (!(Object is TypeSet _Typed)) return false;
				if (this.GetType() == typeof(TypeSet) && Object.GetType() != typeof(TypeSet)) return Object.Equals(this);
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

		public ea_teletexPersonalName()
		{
			this.Type = new TypeSet();
			this.id = 4;
		}

		public new static ea_teletexPersonalName Create(Asn1F.AsnReader Reader)
		{
			ea_teletexPersonalName _Result = new ea_teletexPersonalName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_teletexPersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_teletexPersonalName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_teletexOrganizationalUnitNames : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_teletexOrganizationalUnitNames()
		{
			this.Type = default(string[]);
			this.id = 5;
		}

		public new static ea_teletexOrganizationalUnitNames Create(Asn1F.AsnReader Reader)
		{
			ea_teletexOrganizationalUnitNames _Result = new ea_teletexOrganizationalUnitNames();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_teletexOrganizationalUnitNames _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_teletexOrganizationalUnitNames();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_pDSName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_pDSName()
		{
			this.Type = default(string);
			this.id = 7;
		}

		public new static ea_pDSName Create(Asn1F.AsnReader Reader)
		{
			ea_pDSName _Result = new ea_pDSName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_pDSName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_pDSName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_physicalDeliveryCountryName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public partial class TypeChoice : Asn1.Construct
		{
			public enum _Options
			{
				x121_dcc_code,
				iso_3166_alpha2_code
			}

			public _Options _choice;
			public string x121_dcc_code;
			public string iso_3166_alpha2_code;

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

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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

		public ea_physicalDeliveryCountryName()
		{
			this.Type = new TypeChoice();
			this.id = 8;
		}

		public new static ea_physicalDeliveryCountryName Create(Asn1F.AsnReader Reader)
		{
			ea_physicalDeliveryCountryName _Result = new ea_physicalDeliveryCountryName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_physicalDeliveryCountryName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_physicalDeliveryCountryName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_postalCode : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public partial class TypeChoice : Asn1.Construct
		{
			public enum _Options
			{
				numeric_code,
				printable_code
			}

			public _Options _choice;
			public string numeric_code;
			public string printable_code;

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

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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

		public ea_postalCode()
		{
			this.Type = new TypeChoice();
			this.id = 9;
		}

		public new static ea_postalCode Create(Asn1F.AsnReader Reader)
		{
			ea_postalCode _Result = new ea_postalCode();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_postalCode _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_postalCode();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_physicalDeliveryOfficeName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_physicalDeliveryOfficeName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 10;
		}

		public new static ea_physicalDeliveryOfficeName Create(Asn1F.AsnReader Reader)
		{
			ea_physicalDeliveryOfficeName _Result = new ea_physicalDeliveryOfficeName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_physicalDeliveryOfficeName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_physicalDeliveryOfficeName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_physicalDeliveryOfficeNumber : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_physicalDeliveryOfficeNumber()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 11;
		}

		public new static ea_physicalDeliveryOfficeNumber Create(Asn1F.AsnReader Reader)
		{
			ea_physicalDeliveryOfficeNumber _Result = new ea_physicalDeliveryOfficeNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_physicalDeliveryOfficeNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_physicalDeliveryOfficeNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_extensionORAddressComponents : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_extensionORAddressComponents()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 12;
		}

		public new static ea_extensionORAddressComponents Create(Asn1F.AsnReader Reader)
		{
			ea_extensionORAddressComponents _Result = new ea_extensionORAddressComponents();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_extensionORAddressComponents _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_extensionORAddressComponents();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_physicalDeliveryPersonalName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_physicalDeliveryPersonalName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 13;
		}

		public new static ea_physicalDeliveryPersonalName Create(Asn1F.AsnReader Reader)
		{
			ea_physicalDeliveryPersonalName _Result = new ea_physicalDeliveryPersonalName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_physicalDeliveryPersonalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_physicalDeliveryPersonalName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_physicalDeliveryOrganizationName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_physicalDeliveryOrganizationName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 14;
		}

		public new static ea_physicalDeliveryOrganizationName Create(Asn1F.AsnReader Reader)
		{
			ea_physicalDeliveryOrganizationName _Result = new ea_physicalDeliveryOrganizationName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_physicalDeliveryOrganizationName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_physicalDeliveryOrganizationName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_extensionPhysicalDeliveryAddressComponents : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_extensionPhysicalDeliveryAddressComponents()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 15;
		}

		public new static ea_extensionPhysicalDeliveryAddressComponents Create(Asn1F.AsnReader Reader)
		{
			ea_extensionPhysicalDeliveryAddressComponents _Result = new ea_extensionPhysicalDeliveryAddressComponents();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_extensionPhysicalDeliveryAddressComponents _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_extensionPhysicalDeliveryAddressComponents();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_unformattedPostalAddress : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public partial class TypeSet : Asn1.Construct
		{
			public string[] printable_address;
			public string teletex_string;

			public static TypeSet Create(Asn1F.AsnReader Reader)
			{
				TypeSet _Result = new TypeSet();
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
					if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize)))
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new TypeSet();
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
					if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize)))
						throw new Asn1F.AsnContentException("teletex_string out of bounds.");
				}
				if (!(this.teletex_string is null))
					WriteString(Writer, this.teletex_string, Asn1F.UniversalTagNumber.TeletexString);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeSet _Typed)) return false;
				if (this.GetType() == typeof(TypeSet) && Object.GetType() != typeof(TypeSet)) return Object.Equals(this);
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

		public ea_unformattedPostalAddress()
		{
			this.Type = new TypeSet();
			this.id = 16;
		}

		public new static ea_unformattedPostalAddress Create(Asn1F.AsnReader Reader)
		{
			ea_unformattedPostalAddress _Result = new ea_unformattedPostalAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_unformattedPostalAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_unformattedPostalAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_streetAddress : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_streetAddress()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 17;
		}

		public new static ea_streetAddress Create(Asn1F.AsnReader Reader)
		{
			ea_streetAddress _Result = new ea_streetAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_streetAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_streetAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_postOfficeBoxAddress : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_postOfficeBoxAddress()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 18;
		}

		public new static ea_postOfficeBoxAddress Create(Asn1F.AsnReader Reader)
		{
			ea_postOfficeBoxAddress _Result = new ea_postOfficeBoxAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_postOfficeBoxAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_postOfficeBoxAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_posteRestanteAddress : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_posteRestanteAddress()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 19;
		}

		public new static ea_posteRestanteAddress Create(Asn1F.AsnReader Reader)
		{
			ea_posteRestanteAddress _Result = new ea_posteRestanteAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_posteRestanteAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_posteRestanteAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_uniquePostalName : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_uniquePostalName()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 20;
		}

		public new static ea_uniquePostalName Create(Asn1F.AsnReader Reader)
		{
			ea_uniquePostalName _Result = new ea_uniquePostalName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_uniquePostalName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_uniquePostalName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_localPostalAttributes : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_localPostalAttributes()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
			this.id = 21;
		}

		public new static ea_localPostalAttributes Create(Asn1F.AsnReader Reader)
		{
			ea_localPostalAttributes _Result = new ea_localPostalAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_localPostalAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_localPostalAttributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PDSParameter : Asn1.Construct
	{
		public string printable_string;
		public string teletex_string;

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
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
				if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize2)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PDSParameter();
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
				if (!(Asn1.Construct.CheckSize(this.teletex_string, _DefinedValues.teletex_stringSize2)))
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

	public partial class ea_extendedNetworkAddress : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public partial class TypeChoice : Asn1.Construct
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
			public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress psap_address;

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
					case 48: // SequenceOf, constructed
						this.e163_4_address = e163_4_addressSeq.Create(Reader);
						this._choice = _Options.e163_4_address;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.psap_address = ReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress>(Reader, 0);
						this._choice = _Options.psap_address;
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
					case 48:
					case 160:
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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

		public ea_extendedNetworkAddress()
		{
			this.Type = new TypeChoice();
			this.id = 22;
		}

		public new static ea_extendedNetworkAddress Create(Asn1F.AsnReader Reader)
		{
			ea_extendedNetworkAddress _Result = new ea_extendedNetworkAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_extendedNetworkAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_extendedNetworkAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PresentationAddress : Asn1.Construct
	{
		public byte[] pSelector;
		public byte[] sSelector;
		public byte[] tSelector;
		public byte[][] nAddresses;

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.PresentationAddress();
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

	public partial class ea_terminalType : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		[Asn1.Extensible]
		public enum TypeEnum : long
		{
			telex = 3,
			teletex = 4,
			g3_facsimile = 5,
			g4_facsimile = 6,
			ia5_terminal = 7,
			videotex = 8
		}

		public ea_terminalType()
		{
			this.Type = default(TypeEnum);
			this.id = 23;
		}

		public new static ea_terminalType Create(Asn1F.AsnReader Reader)
		{
			ea_terminalType _Result = new ea_terminalType();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_terminalType _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_terminalType();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ea_teletexDomainDefinedAttributes : Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.EXTENSION_ATTRIBUTE
	{
		public ea_teletexDomainDefinedAttributes()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.TeletexDomainDefinedAttribute[]);
			this.id = 6;
		}

		public new static ea_teletexDomainDefinedAttributes Create(Asn1F.AsnReader Reader)
		{
			ea_teletexDomainDefinedAttributes _Result = new ea_teletexDomainDefinedAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ea_teletexDomainDefinedAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ea_teletexDomainDefinedAttributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TeletexDomainDefinedAttribute : Asn1.Construct
	{
		public string type;
		public string @value;

		public static Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.TeletexDomainDefinedAttribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.TeletexDomainDefinedAttribute _Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.TeletexDomainDefinedAttribute();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.TeletexDomainDefinedAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.TeletexDomainDefinedAttribute();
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
