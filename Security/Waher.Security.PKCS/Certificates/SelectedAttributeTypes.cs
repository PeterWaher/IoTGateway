using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.ServiceAdministration;
using Waher.Security.PKCS.Certificates.SchemaAdministration;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.PasswordPolicy;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\SelectedAttributeTypes.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.SelectedAttributeTypes
{
	public static partial class _DefinedValues
	{
		public static readonly System.Numerics.BigInteger ub_telephone_number = 32;
		public static readonly System.Numerics.BigInteger ub_telex_number = 14;
		public static readonly System.Numerics.BigInteger ub_country_code = 4;
		public static readonly System.Numerics.BigInteger ub_answerback = 8;
		public static readonly System.Numerics.BigInteger ub_x121_address = 15;
		public static readonly System.Numerics.BigInteger ub_international_isdn_number = 16;
		public static readonly Asn1.ObjectId id_at_knowledgeInformation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 2);
		public static readonly Asn1.ObjectId id_at_surname = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 4);
		public static readonly Asn1.ObjectId id_at_serialNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 5);
		public static readonly Asn1.ObjectId id_at_countryName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 6);
		public static readonly Asn1.ObjectId id_at_localityName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 7);
		public static readonly Asn1.ObjectId id_at_collectiveLocalityName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 7, 1);
		public static readonly Asn1.ObjectId id_at_stateOrProvinceName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 8);
		public static readonly Asn1.ObjectId id_at_collectiveStateOrProvinceName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 8, 1);
		public static readonly Asn1.ObjectId id_at_streetAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 9);
		public static readonly Asn1.ObjectId id_at_collectiveStreetAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 9, 1);
		public static readonly Asn1.ObjectId id_at_organizationName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 10);
		public static readonly Asn1.ObjectId id_at_collectiveOrganizationName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 10, 1);
		public static readonly Asn1.ObjectId id_at_organizationalUnitName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 11);
		public static readonly Asn1.ObjectId id_at_collectiveOrganizationalUnitName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 11, 1);
		public static readonly Asn1.ObjectId id_at_title = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 12);
		public static readonly Asn1.ObjectId id_at_description = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 13);
		public static readonly Asn1.ObjectId id_at_searchGuide = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 14);
		public static readonly Asn1.ObjectId id_at_businessCategory = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 15);
		public static readonly Asn1.ObjectId id_at_postalAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 16);
		public static readonly Asn1.ObjectId id_at_collectivePostalAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 16, 1);
		public static readonly Asn1.ObjectId id_at_postalCode = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 17);
		public static readonly Asn1.ObjectId id_at_collectivePostalCode = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 17, 1);
		public static readonly Asn1.ObjectId id_at_postOfficeBox = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 18);
		public static readonly Asn1.ObjectId id_at_collectivePostOfficeBox = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 18, 1);
		public static readonly Asn1.ObjectId id_at_physicalDeliveryOfficeName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 19);
		public static readonly Asn1.ObjectId id_at_collectivePhysicalDeliveryOfficeName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 19, 1);
		public static readonly Asn1.ObjectId id_at_telephoneNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 20);
		public static readonly Asn1.ObjectId id_at_collectiveTelephoneNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 20, 1);
		public static readonly Asn1.ObjectId id_at_telexNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 21);
		public static readonly Asn1.ObjectId id_at_collectiveTelexNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 21, 1);
		public static readonly Asn1.ObjectId id_at_facsimileTelephoneNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 23);
		public static readonly Asn1.ObjectId id_at_collectiveFacsimileTelephoneNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 23, 1);
		public static readonly Asn1.ObjectId id_at_x121Address = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 24);
		public static readonly Asn1.ObjectId id_at_internationalISDNNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 25);
		public static readonly Asn1.ObjectId id_at_collectiveInternationalISDNNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 25, 1);
		public static readonly Asn1.ObjectId id_at_registeredAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 26);
		public static readonly Asn1.ObjectId id_at_destinationIndicator = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 27);
		public static readonly Asn1.ObjectId id_at_preferredDeliveryMethod = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 28);
		public static readonly Asn1.ObjectId id_at_presentationAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 29);
		public static readonly Asn1.ObjectId id_at_supportedApplicationContext = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 30);
		public static readonly Asn1.ObjectId id_at_member = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 31);
		public static readonly Asn1.ObjectId id_at_owner = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 32);
		public static readonly Asn1.ObjectId id_at_roleOccupant = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 33);
		public static readonly Asn1.ObjectId id_at_seeAlso = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 34);
		public static readonly Asn1.ObjectId id_at_givenName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 42);
		public static readonly Asn1.ObjectId id_at_initials = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 43);
		public static readonly Asn1.ObjectId id_at_generationQualifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 44);
		public static readonly Asn1.ObjectId id_at_uniqueIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 45);
		public static readonly Asn1.ObjectId id_at_dnQualifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 46);
		public static readonly Asn1.ObjectId id_at_enhancedSearchGuide = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 47);
		public static readonly Asn1.ObjectId id_at_protocolInformation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 48);
		public static readonly Asn1.ObjectId id_at_distinguishedName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 49);
		public static readonly Asn1.ObjectId id_at_uniqueMember = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 50);
		public static readonly Asn1.ObjectId id_at_houseIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 51);
		public static readonly Asn1.ObjectId id_at_dmdName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 54);
		public static readonly Asn1.ObjectId id_at_pseudonym = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 65);
		public static readonly Asn1.ObjectId id_at_communicationsService = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 66);
		public static readonly Asn1.ObjectId id_at_communicationsNetwork = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 67);
		public static readonly Asn1.ObjectId id_at_uuidpair = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 77);
		public static readonly Asn1.ObjectId id_at_tagOid = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 78);
		public static readonly Asn1.ObjectId id_at_uiiFormat = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 79);
		public static readonly Asn1.ObjectId id_at_uiiInUrn = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 80);
		public static readonly Asn1.ObjectId id_at_contentUrl = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 81);
		public static readonly Asn1.ObjectId id_at_uri = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 83);
		public static readonly Asn1.ObjectId id_at_urn = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 86);
		public static readonly Asn1.ObjectId id_at_url = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 87);
		public static readonly Asn1.ObjectId id_at_utmCoordinates = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 88);
		public static readonly Asn1.ObjectId id_at_urnC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 89);
		public static readonly Asn1.ObjectId id_at_uii = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 90);
		public static readonly Asn1.ObjectId id_at_epc = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 91);
		public static readonly Asn1.ObjectId id_at_tagAfi = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 92);
		public static readonly Asn1.ObjectId id_at_epcFormat = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 93);
		public static readonly Asn1.ObjectId id_at_epcInUrn = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 94);
		public static readonly Asn1.ObjectId id_at_ldapUrl = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 95);
		public static readonly Asn1.ObjectId id_at_tagLocation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 96);
		public static readonly Asn1.ObjectId id_at_organizationIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 97);
		public static readonly Asn1.ObjectId id_at_countryCode3c = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 98);
		public static readonly Asn1.ObjectId id_at_countryCode3n = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 99);
		public static readonly Asn1.ObjectId id_at_intEmail = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 104);
		public static readonly Asn1.ObjectId id_at_jid = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 105);
		public static readonly Asn1.ObjectId id_asx_utmCoords = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 4);
		public static readonly Asn1.ObjectId id_asx_uiiForm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 5);
		public static readonly Asn1.ObjectId id_asx_epcForm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 6);
		public static readonly Asn1.ObjectId id_asx_countryString3c = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 7);
		public static readonly Asn1.ObjectId id_asx_countryString3n = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 8);
		public static readonly Asn1.ObjectId id_asx_intEmailString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 11);
		public static readonly Asn1.ObjectId id_asx_jidString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 12);
		public static readonly Asn1.ObjectId id_asx_protInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 13);
		public static readonly Asn1.ObjectId id_asx_uUIDPAIR = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 14);
		public static readonly Asn1.ObjectId id_asx_octetSubstringAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 15);
		public static readonly Asn1.ObjectId id_lsx_attributeTypeDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 3);
		public static readonly Asn1.ObjectId id_lsx_bitString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 6);
		public static readonly Asn1.ObjectId id_lsx_boolean = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 7);
		public static readonly Asn1.ObjectId id_lsx_countryString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 11);
		public static readonly Asn1.ObjectId id_lsx_dn = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 12);
		public static readonly Asn1.ObjectId id_lsx_deliveryMethod = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 14);
		public static readonly Asn1.ObjectId id_lsx_dITContentRuleDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 16);
		public static readonly Asn1.ObjectId id_lsx_dITStructureRuleDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 17);
		public static readonly Asn1.ObjectId id_lsx_enhancedGuide = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 21);
		public static readonly Asn1.ObjectId id_lsx_facsimileTelephoneNr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 22);
		public static readonly Asn1.ObjectId id_lsx_fax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 23);
		public static readonly Asn1.ObjectId id_lsx_generalizedTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 24);
		public static readonly Asn1.ObjectId id_lsx_guide = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 25);
		public static readonly Asn1.ObjectId id_lsx_ia5String = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 26);
		public static readonly Asn1.ObjectId id_lsx_jpeg = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 28);
		public static readonly Asn1.ObjectId id_lsx_matchingRuleDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 30);
		public static readonly Asn1.ObjectId id_lsx_matchingRuleUseDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 31);
		public static readonly Asn1.ObjectId id_lsx_nameAndOptionalUID = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 34);
		public static readonly Asn1.ObjectId id_lsx_nameFormDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 35);
		public static readonly Asn1.ObjectId id_lsx_numericString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 36);
		public static readonly Asn1.ObjectId id_lsx_objectClassDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 37);
		public static readonly Asn1.ObjectId id_lsx_otherMailbox = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 39);
		public static readonly Asn1.ObjectId id_lsx_postalAddr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 41);
		public static readonly Asn1.ObjectId id_lsx_presentationAddr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 43);
		public static readonly Asn1.ObjectId id_lsx_printableString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 44);
		public static readonly Asn1.ObjectId id_lsx_subtreeSpec = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 45);
		public static readonly Asn1.ObjectId id_lsx_telephoneNr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 50);
		public static readonly Asn1.ObjectId id_lsx_telexNr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 52);
		public static readonly Asn1.ObjectId id_lsx_utcTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 53);
		public static readonly Asn1.ObjectId id_lsx_ldapSyntaxDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 54);
		public static readonly Asn1.ObjectId id_oidC1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id, 0);
		public static readonly Asn1.ObjectId id_oidC2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id, 1);
		public static readonly Asn1.ObjectId id_oidC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id, 2);
		public static readonly Asn1.ObjectId id_cat_sequenceMatchType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_cat, 1);
		public static readonly Asn1.ObjectId id_cat_wordMatchType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_cat, 2);
		public static readonly Asn1.ObjectId id_cat_characterMatchTypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_cat, 3);
		public static readonly Asn1.ObjectId id_cat_selectedContexts = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_cat, 4);
		public static readonly Asn1.ObjectId id_not_dSAProblem = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 0);
		public static readonly Asn1.ObjectId id_not_searchServiceProblem = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 1);
		public static readonly Asn1.ObjectId id_not_serviceType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 2);
		public static readonly Asn1.ObjectId id_not_attributeTypeList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 3);
		public static readonly Asn1.ObjectId id_not_matchingRuleList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 4);
		public static readonly Asn1.ObjectId id_not_filterItem = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 5);
		public static readonly Asn1.ObjectId id_not_attributeCombinations = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 6);
		public static readonly Asn1.ObjectId id_not_contextTypeList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 7);
		public static readonly Asn1.ObjectId id_not_contextList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 8);
		public static readonly Asn1.ObjectId id_not_contextCombinations = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 9);
		public static readonly Asn1.ObjectId id_not_hierarchySelectList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 10);
		public static readonly Asn1.ObjectId id_not_searchControlOptionsList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 11);
		public static readonly Asn1.ObjectId id_not_serviceControlOptionsList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 12);
		public static readonly Asn1.ObjectId id_not_multipleMatchingLocalities = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 13);
		public static readonly Asn1.ObjectId id_not_proposedRelaxation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 14);
		public static readonly Asn1.ObjectId id_not_appliedRelaxation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 15);
		public static readonly Asn1.ObjectId id_not_pwdResponse = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 16);
		public static readonly Asn1.ObjectId id_not_ldapDiagnosticMsg = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_not, 17);
		public static readonly Asn1.ObjectId id_pr_targetDsaUnavailable = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 1);
		public static readonly Asn1.ObjectId id_pr_dataSourceUnavailable = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 2);
		public static readonly Asn1.ObjectId id_pr_unidentifiedOperation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 3);
		public static readonly Asn1.ObjectId id_pr_unavailableOperation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 4);
		public static readonly Asn1.ObjectId id_pr_searchAttributeViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 5);
		public static readonly Asn1.ObjectId id_pr_searchAttributeCombinationViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 6);
		public static readonly Asn1.ObjectId id_pr_searchValueNotAllowed = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 7);
		public static readonly Asn1.ObjectId id_pr_missingSearchAttribute = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 8);
		public static readonly Asn1.ObjectId id_pr_searchValueViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 9);
		public static readonly Asn1.ObjectId id_pr_attributeNegationViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 10);
		public static readonly Asn1.ObjectId id_pr_searchValueRequired = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 11);
		public static readonly Asn1.ObjectId id_pr_invalidSearchValue = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 12);
		public static readonly Asn1.ObjectId id_pr_searchContextViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 13);
		public static readonly Asn1.ObjectId id_pr_searchContextCombinationViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 14);
		public static readonly Asn1.ObjectId id_pr_missingSearchContext = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 15);
		public static readonly Asn1.ObjectId id_pr_searchContextValueViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 16);
		public static readonly Asn1.ObjectId id_pr_searchContextValueRequired = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 17);
		public static readonly Asn1.ObjectId id_pr_invalidContextSearchValue = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 18);
		public static readonly Asn1.ObjectId id_pr_unsupportedMatchingRule = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 19);
		public static readonly Asn1.ObjectId id_pr_attributeMatchingViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 20);
		public static readonly Asn1.ObjectId id_pr_unsupportedMatchingUse = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 21);
		public static readonly Asn1.ObjectId id_pr_matchingUseViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 22);
		public static readonly Asn1.ObjectId id_pr_hierarchySelectForbidden = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 23);
		public static readonly Asn1.ObjectId id_pr_invalidHierarchySelect = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 24);
		public static readonly Asn1.ObjectId id_pr_unavailableHierarchySelect = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 25);
		public static readonly Asn1.ObjectId id_pr_invalidSearchControlOptions = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 26);
		public static readonly Asn1.ObjectId id_pr_invalidServiceControlOptions = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 27);
		public static readonly Asn1.ObjectId id_pr_searchSubsetViolation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 28);
		public static readonly Asn1.ObjectId id_pr_unmatchedKeyAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 29);
		public static readonly Asn1.ObjectId id_pr_ambiguousKeyAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 30);
		public static readonly Asn1.ObjectId id_pr_unavailableRelaxationLevel = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 31);
		public static readonly Asn1.ObjectId id_pr_emptyHierarchySelection = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 32);
		public static readonly Asn1.ObjectId id_pr_administratorImposedLimit = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 33);
		public static readonly Asn1.ObjectId id_pr_permanentRestriction = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 34);
		public static readonly Asn1.ObjectId id_pr_temporaryRestriction = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 35);
		public static readonly Asn1.ObjectId id_pr_relaxationNotSupported = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_pr, 36);
		public static readonly Asn1.ObjectId id_coat_uid = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_coat, 1);
		public static readonly Asn1.ObjectId id_coat_mail = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_coat, 3);
		public static readonly Asn1.ObjectId id_coat_dc = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_coat, 25);
		public static readonly Asn1.ObjectId id_mr_caseIgnoreOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 3);
		public static readonly Asn1.ObjectId id_mr_caseExactMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 5);
		public static readonly Asn1.ObjectId id_mr_caseExactOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 6);
		public static readonly Asn1.ObjectId id_mr_caseExactSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 7);
		public static readonly Asn1.ObjectId id_mr_numericStringMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 8);
		public static readonly Asn1.ObjectId id_mr_numericStringOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 9);
		public static readonly Asn1.ObjectId id_mr_numericStringSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 10);
		public static readonly Asn1.ObjectId id_mr_caseIgnoreListMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 11);
		public static readonly Asn1.ObjectId id_mr_caseIgnoreListSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 12);
		public static readonly Asn1.ObjectId id_mr_booleanMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 13);
		public static readonly Asn1.ObjectId id_mr_integerOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 15);
		public static readonly Asn1.ObjectId id_mr_bitStringMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 16);
		public static readonly Asn1.ObjectId id_mr_octetStringOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 18);
		public static readonly Asn1.ObjectId id_mr_octetStringSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 19);
		public static readonly Asn1.ObjectId id_mr_telephoneNumberMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 20);
		public static readonly Asn1.ObjectId id_mr_telephoneNumberSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 21);
		public static readonly Asn1.ObjectId id_mr_presentationAddressMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 22);
		public static readonly Asn1.ObjectId id_mr_uniqueMemberMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 23);
		public static readonly Asn1.ObjectId id_mr_protocolInformationMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 24);
		public static readonly Asn1.ObjectId id_mr_uTCTimeMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 25);
		public static readonly Asn1.ObjectId id_mr_uTCTimeOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 26);
		public static readonly Asn1.ObjectId id_mr_generalizedTimeMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 27);
		public static readonly Asn1.ObjectId id_mr_generalizedTimeOrderingMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 28);
		public static readonly Asn1.ObjectId id_mr_integerFirstComponentMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 29);
		public static readonly Asn1.ObjectId id_mr_objectIdentifierFirstComponentMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 30);
		public static readonly Asn1.ObjectId id_mr_directoryStringFirstComponentMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 31);
		public static readonly Asn1.ObjectId id_mr_wordMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 32);
		public static readonly Asn1.ObjectId id_mr_keywordMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 33);
		public static readonly Asn1.ObjectId id_mr_storedPrefixMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 41);
		public static readonly Asn1.ObjectId id_mr_systemProposedMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 47);
		public static readonly Asn1.ObjectId id_mr_generalWordMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 48);
		public static readonly Asn1.ObjectId id_mr_approximateStringMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 49);
		public static readonly Asn1.ObjectId id_mr_ignoreIfAbsentMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 50);
		public static readonly Asn1.ObjectId id_mr_nullMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 51);
		public static readonly Asn1.ObjectId id_mr_zonalMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 52);
		public static readonly Asn1.ObjectId id_mr_facsimileNumberMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 63);
		public static readonly Asn1.ObjectId id_mr_facsimileNumberSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 64);
		public static readonly Asn1.ObjectId id_mr_uuidpairmatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 68);
		public static readonly Asn1.ObjectId id_mr_uriMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 70);
		public static readonly Asn1.ObjectId id_mr_intEmailMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 75);
		public static readonly Asn1.ObjectId id_mr_jidMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 76);
		public static readonly Asn1.ObjectId id_lmr_caseExactIA5Match = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lmr, 1);
		public static readonly Asn1.ObjectId id_lmr_caseIgnoreIA5Match = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lmr, 2);
		public static readonly Asn1.ObjectId id_lmr_caseIgnoreIA5SubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lmr, 3);
		public static readonly Asn1.ObjectId id_avc_language = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_avc, 0);
		public static readonly Asn1.ObjectId id_avc_temporal = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_avc, 1);
		public static readonly Asn1.ObjectId id_avc_locale = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_avc, 2);
		public static readonly Asn1.ObjectId id_avc_ldapAttributeOption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_avc, 5);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet issuerUUIDSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
		public static readonly Asn1.Construct.ISet subjectUUIDSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet TypeSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(3);
		public static readonly Asn1.Construct.ISet TypeSize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(3);
		public static readonly Asn1.Construct.ISet TypeSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeSize6 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_telephone_number);
		public static readonly Asn1.Construct.ISet telexNumberSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_telex_number);
		public static readonly Asn1.Construct.ISet countryCodeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_country_code);
		public static readonly Asn1.Construct.ISet answerbackSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_answerback);
		public static readonly Asn1.Construct.ISet telephoneNumberSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_telephone_number);
		public static readonly Asn1.Construct.ISet TypeSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_x121_address);
		public static readonly Asn1.Construct.ISet TypeSize8 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_international_isdn_number);
		public static readonly Asn1.Construct.ISet TypeSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fieldsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet timeleftInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet graceRemainingInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet AssertionTypeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.ub_telephone_number);
		public static readonly Asn1.Construct.ISet combinableInSet = new Asn1.Construct.SingleValue<bool>(true);
		public static readonly Asn1.Construct.ISet TypeSize10 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(2, 3);
	}

	public partial class knowledgeInformation : ATTRIBUTE
	{
		public knowledgeInformation()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.obsolete = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_knowledgeInformation;
		}

		public new static knowledgeInformation Create(Asn1F.AsnReader Reader)
		{
			knowledgeInformation _Result = new knowledgeInformation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out knowledgeInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new knowledgeInformation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class surname : ATTRIBUTE
	{
		public surname()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "sn" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_surname;
		}

		public new static surname Create(Asn1F.AsnReader Reader)
		{
			surname _Result = new surname();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out surname _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new surname();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class givenName : ATTRIBUTE
	{
		public givenName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "givenName" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_givenName;
		}

		public new static givenName Create(Asn1F.AsnReader Reader)
		{
			givenName _Result = new givenName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out givenName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new givenName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class initials : ATTRIBUTE
	{
		public initials()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "initials" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_initials;
		}

		public new static initials Create(Asn1F.AsnReader Reader)
		{
			initials _Result = new initials();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out initials _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new initials();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class generationQualifier : ATTRIBUTE
	{
		public generationQualifier()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "generationQualifier" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_generationQualifier;
		}

		public new static generationQualifier Create(Asn1F.AsnReader Reader)
		{
			generationQualifier _Result = new generationQualifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out generationQualifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new generationQualifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uniqueIdentifier : ATTRIBUTE
	{
		public uniqueIdentifier()
		{
			this.Type = default(byte[]);
			this.equality_match = new bitStringMatch();
			this.ldapSyntax = new bitString().id;
			this.ldapName = new string[] { "x500UniqueIdentifier" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uniqueIdentifier;
		}

		public new static uniqueIdentifier Create(Asn1F.AsnReader Reader)
		{
			uniqueIdentifier _Result = new uniqueIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uniqueIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uniqueIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UniqueIdentifierValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public byte[] Value;

		public static UniqueIdentifierValue Create(Asn1F.AsnReader Reader)
		{
			UniqueIdentifierValue _Result = new UniqueIdentifierValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadBitString(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UniqueIdentifierValue _Typed)) return false;
			if (this.GetType() == typeof(UniqueIdentifierValue) && Object.GetType() != typeof(UniqueIdentifierValue)) return Object.Equals(this);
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
				case "2.5.4.45":   // uniqueIdentifier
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

	public partial class dnQualifier : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.4.46":   // dnQualifier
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

		public dnQualifier()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.ordering_match = new caseIgnoreOrderingMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new printableString().id;
			this.ldapName = new string[] { "dnQualifier" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_dnQualifier;
		}

		public new static dnQualifier Create(Asn1F.AsnReader Reader)
		{
			dnQualifier _Result = new dnQualifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dnQualifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dnQualifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class serialNumber : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.4.5":   // serialNumber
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

		public serialNumber()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new printableString().id;
			this.ldapName = new string[] { "serialNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_serialNumber;
		}

		public new static serialNumber Create(Asn1F.AsnReader Reader)
		{
			serialNumber _Result = new serialNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out serialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new serialNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pseudonym : ATTRIBUTE
	{
		public pseudonym()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "Pseudonym" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_pseudonym;
		}

		public new static Waher.Security.PKCS.Certificates.SelectedAttributeTypes.pseudonym Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.SelectedAttributeTypes.pseudonym _Result = new Waher.Security.PKCS.Certificates.SelectedAttributeTypes.pseudonym();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.SelectedAttributeTypes.pseudonym _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.SelectedAttributeTypes.pseudonym();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uUIDPair : ATTRIBUTE
	{
		public uUIDPair()
		{
			this.Type = new UUIDPair();
			this.equality_match = new uUIDPairMatch();
			this.ldapSyntax = new uUIDPAIR().id;
			this.ldapName = new string[] { "uUIDPair" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uuidpair;
		}

		public new static uUIDPair Create(Asn1F.AsnReader Reader)
		{
			uUIDPair _Result = new uUIDPair();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uUIDPair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uUIDPair();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UUIDPair : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public byte[] issuerUUID;
		public byte[] subjectUUID;

		public static UUIDPair Create(Asn1F.AsnReader Reader)
		{
			UUIDPair _Result = new UUIDPair();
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
			this.issuerUUID = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.issuerUUID, _DefinedValues.issuerUUIDSize)))
				throw new Asn1F.AsnContentException("issuerUUID out of bounds.");
			this.subjectUUID = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.subjectUUID, _DefinedValues.subjectUUIDSize)))
				throw new Asn1F.AsnContentException("subjectUUID out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UUIDPair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UUIDPair();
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
				if (!(Asn1.Construct.CheckSize(this.issuerUUID, _DefinedValues.issuerUUIDSize)))
					throw new Asn1F.AsnContentException("issuerUUID out of bounds.");
				WriteOctetString(Writer, this.issuerUUID);
				if (!(Asn1.Construct.CheckSize(this.subjectUUID, _DefinedValues.subjectUUIDSize)))
					throw new Asn1F.AsnContentException("subjectUUID out of bounds.");
				WriteOctetString(Writer, this.subjectUUID);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UUIDPair _Typed)) return false;
			if (this.GetType() == typeof(UUIDPair) && Object.GetType() != typeof(UUIDPair)) return Object.Equals(this);
			if (!AreEqual(this.issuerUUID, _Typed.issuerUUID)) return false;
			if (!AreEqual(this.subjectUUID, _Typed.subjectUUID)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerUUID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectUUID);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.77":   // uUIDPair
				case "2.5.13.68":   // uUIDPairMatch
				case "2.5.40.14":   // uUIDPAIR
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

	public partial class uri : ATTRIBUTE
	{
		public uri()
		{
			this.Type = default(string);
			this.equality_match = new uriMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "uri" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uri;
		}

		public new static uri Create(Asn1F.AsnReader Reader)
		{
			uri _Result = new uri();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uri _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uri();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class URIValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public string Value;

		public static URIValue Create(Asn1F.AsnReader Reader)
		{
			URIValue _Result = new URIValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is URIValue _Typed)) return false;
			if (this.GetType() == typeof(URIValue) && Object.GetType() != typeof(URIValue)) return Object.Equals(this);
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
				case "2.5.4.83":   // uri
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

	public partial class urn : ATTRIBUTE
	{
		public urn()
		{
			this.derivation = new uri();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "urn" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_urn;
		}

		public new static urn Create(Asn1F.AsnReader Reader)
		{
			urn _Result = new urn();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out urn _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new urn();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class url : ATTRIBUTE
	{
		public url()
		{
			this.derivation = new uri();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "url" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_url;
		}

		public new static url Create(Asn1F.AsnReader Reader)
		{
			url _Result = new url();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out url _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new url();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class intEmail : ATTRIBUTE
	{
		public intEmail()
		{
			this.Type = default(string);
			this.equality_match = new intEmailMatch();
			this.single_valued = true;
			this.ldapSyntax = new intEmailString().id;
			this.ldapName = new string[] { "Internationalized Email" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_intEmail;
		}

		public new static intEmail Create(Asn1F.AsnReader Reader)
		{
			intEmail _Result = new intEmail();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out intEmail _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new intEmail();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class IntEmailValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string Value;

		public static IntEmailValue Create(Asn1F.AsnReader Reader)
		{
			IntEmailValue _Result = new IntEmailValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IntEmailValue _Typed)) return false;
			if (this.GetType() == typeof(IntEmailValue) && Object.GetType() != typeof(IntEmailValue)) return Object.Equals(this);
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
				case "2.5.4.104":   // intEmail
				case "2.5.13.75":   // intEmailMatch
				case "2.5.40.11":   // intEmailString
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

	public partial class jid : ATTRIBUTE
	{
		public jid()
		{
			this.Type = default(string);
			this.equality_match = new jidMatch();
			this.single_valued = true;
			this.ldapSyntax = new jidString().id;
			this.ldapName = new string[] { "Jabber identifier" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_jid;
		}

		public new static jid Create(Asn1F.AsnReader Reader)
		{
			jid _Result = new jid();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out jid _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new jid();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class JidValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string Value;

		public static JidValue Create(Asn1F.AsnReader Reader)
		{
			JidValue _Result = new JidValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is JidValue _Typed)) return false;
			if (this.GetType() == typeof(JidValue) && Object.GetType() != typeof(JidValue)) return Object.Equals(this);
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
				case "2.5.4.105":   // jid
				case "2.5.13.76":   // jidMatch
				case "2.5.40.12":   // jidString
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

	public partial class countryName : ATTRIBUTE
	{
		public countryName()
		{
			this.derivation = new name();
			this.Type = default(string);
			this.single_valued = true;
			this.ldapSyntax = new countryString().id;
			this.ldapName = new string[] { "c" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_countryName;
		}

		public new static countryName Create(Asn1F.AsnReader Reader)
		{
			countryName _Result = new countryName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CountryNameValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string Value;

		public static CountryNameValue Create(Asn1F.AsnReader Reader)
		{
			CountryNameValue _Result = new CountryNameValue();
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
			if (!(Object is CountryNameValue _Typed)) return false;
			if (this.GetType() == typeof(CountryNameValue) && Object.GetType() != typeof(CountryNameValue)) return Object.Equals(this);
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
				case "2.5.4.6":   // countryName
				case "1.3.6.1.4.1.1466.115.121.1.11":   // countryString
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

	public partial class countryCode3c : ATTRIBUTE
	{
		public countryCode3c()
		{
			this.derivation = new name();
			this.Type = default(string);
			this.single_valued = true;
			this.ldapSyntax = new countryString3c().id;
			this.ldapName = new string[] { "c3" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_countryCode3c;
		}

		public new static countryCode3c Create(Asn1F.AsnReader Reader)
		{
			countryCode3c _Result = new countryCode3c();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryCode3c _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryCode3c();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CountryCode3cValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string Value;

		public static CountryCode3cValue Create(Asn1F.AsnReader Reader)
		{
			CountryCode3cValue _Result = new CountryCode3cValue();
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
			if (!(Object is CountryCode3cValue _Typed)) return false;
			if (this.GetType() == typeof(CountryCode3cValue) && Object.GetType() != typeof(CountryCode3cValue)) return Object.Equals(this);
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
				case "2.5.4.98":   // countryCode3c
				case "2.5.40.7":   // countryString3c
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

	public partial class countryCode3n : ATTRIBUTE
	{
		public countryCode3n()
		{
			this.derivation = new name();
			this.Type = default(string);
			this.single_valued = true;
			this.ldapSyntax = new countryString3n().id;
			this.ldapName = new string[] { "n3" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_countryCode3n;
		}

		public new static countryCode3n Create(Asn1F.AsnReader Reader)
		{
			countryCode3n _Result = new countryCode3n();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryCode3n _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryCode3n();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CountryCode3nValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string Value;

		public static CountryCode3nValue Create(Asn1F.AsnReader Reader)
		{
			CountryCode3nValue _Result = new CountryCode3nValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.NumericString);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CountryCode3nValue _Typed)) return false;
			if (this.GetType() == typeof(CountryCode3nValue) && Object.GetType() != typeof(CountryCode3nValue)) return Object.Equals(this);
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
				case "2.5.4.99":   // countryCode3n
				case "2.5.40.8":   // countryString3n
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

	public partial class localityName : ATTRIBUTE
	{
		public localityName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "l" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_localityName;
		}

		public new static localityName Create(Asn1F.AsnReader Reader)
		{
			localityName _Result = new localityName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out localityName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new localityName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveLocalityName : ATTRIBUTE
	{
		public collectiveLocalityName()
		{
			this.derivation = new localityName();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-l" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveLocalityName;
		}

		public new static collectiveLocalityName Create(Asn1F.AsnReader Reader)
		{
			collectiveLocalityName _Result = new collectiveLocalityName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveLocalityName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveLocalityName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class stateOrProvinceName : ATTRIBUTE
	{
		public stateOrProvinceName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "st" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_stateOrProvinceName;
		}

		public new static stateOrProvinceName Create(Asn1F.AsnReader Reader)
		{
			stateOrProvinceName _Result = new stateOrProvinceName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out stateOrProvinceName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new stateOrProvinceName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveStateOrProvinceName : ATTRIBUTE
	{
		public collectiveStateOrProvinceName()
		{
			this.derivation = new stateOrProvinceName();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-st" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveStateOrProvinceName;
		}

		public new static collectiveStateOrProvinceName Create(Asn1F.AsnReader Reader)
		{
			collectiveStateOrProvinceName _Result = new collectiveStateOrProvinceName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveStateOrProvinceName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveStateOrProvinceName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class streetAddress : ATTRIBUTE
	{
		public streetAddress()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "street" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_streetAddress;
		}

		public new static streetAddress Create(Asn1F.AsnReader Reader)
		{
			streetAddress _Result = new streetAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out streetAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new streetAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveStreetAddress : ATTRIBUTE
	{
		public collectiveStreetAddress()
		{
			this.derivation = new streetAddress();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-street" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveStreetAddress;
		}

		public new static collectiveStreetAddress Create(Asn1F.AsnReader Reader)
		{
			collectiveStreetAddress _Result = new collectiveStreetAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveStreetAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveStreetAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class houseIdentifier : ATTRIBUTE
	{
		public houseIdentifier()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "houseIdentifier" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_houseIdentifier;
		}

		public new static houseIdentifier Create(Asn1F.AsnReader Reader)
		{
			houseIdentifier _Result = new houseIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out houseIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new houseIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class utmCoordinates : ATTRIBUTE
	{
		public utmCoordinates()
		{
			this.Type = new UtmCoordinates();
			this.single_valued = true;
			this.ldapSyntax = new utmCoords().id;
			this.ldapName = new string[] { "utmCoordinates" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_utmCoordinates;
		}

		public new static utmCoordinates Create(Asn1F.AsnReader Reader)
		{
			utmCoordinates _Result = new utmCoordinates();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out utmCoordinates _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new utmCoordinates();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UtmCoordinates : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string zone;
		public string easting;
		public string northing;

		public static UtmCoordinates Create(Asn1F.AsnReader Reader)
		{
			UtmCoordinates _Result = new UtmCoordinates();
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
			this.zone = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			this.easting = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
			this.northing = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UtmCoordinates _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UtmCoordinates();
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
				WriteString(Writer, this.zone, Asn1F.UniversalTagNumber.PrintableString);
				WriteString(Writer, this.easting, Asn1F.UniversalTagNumber.NumericString);
				WriteString(Writer, this.northing, Asn1F.UniversalTagNumber.NumericString);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UtmCoordinates _Typed)) return false;
			if (this.GetType() == typeof(UtmCoordinates) && Object.GetType() != typeof(UtmCoordinates)) return Object.Equals(this);
			if (!AreEqual(this.zone, _Typed.zone)) return false;
			if (!AreEqual(this.easting, _Typed.easting)) return false;
			if (!AreEqual(this.northing, _Typed.northing)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.zone);
			_Result ^= _Result << 5 ^ CalcHashCode(this.easting);
			_Result ^= _Result << 5 ^ CalcHashCode(this.northing);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.88":   // utmCoordinates
				case "2.5.40.4":   // utmCoords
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

	public partial class organizationName : ATTRIBUTE
	{
		public organizationName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "o" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_organizationName;
		}

		public new static organizationName Create(Asn1F.AsnReader Reader)
		{
			organizationName _Result = new organizationName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out organizationName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new organizationName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveOrganizationName : ATTRIBUTE
	{
		public collectiveOrganizationName()
		{
			this.derivation = new organizationName();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-o" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveOrganizationName;
		}

		public new static collectiveOrganizationName Create(Asn1F.AsnReader Reader)
		{
			collectiveOrganizationName _Result = new collectiveOrganizationName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveOrganizationName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveOrganizationName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class organizationalUnitName : ATTRIBUTE
	{
		public organizationalUnitName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "ou" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_organizationalUnitName;
		}

		public new static organizationalUnitName Create(Asn1F.AsnReader Reader)
		{
			organizationalUnitName _Result = new organizationalUnitName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out organizationalUnitName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new organizationalUnitName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveOrganizationalUnitName : ATTRIBUTE
	{
		public collectiveOrganizationalUnitName()
		{
			this.derivation = new organizationalUnitName();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-ou" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveOrganizationalUnitName;
		}

		public new static collectiveOrganizationalUnitName Create(Asn1F.AsnReader Reader)
		{
			collectiveOrganizationalUnitName _Result = new collectiveOrganizationalUnitName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveOrganizationalUnitName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveOrganizationalUnitName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class title : ATTRIBUTE
	{
		public title()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "title" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_title;
		}

		public new static title Create(Asn1F.AsnReader Reader)
		{
			title _Result = new title();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out title _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new title();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class organizationIdentifier : ATTRIBUTE
	{
		public organizationIdentifier()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.single_valued = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "organizationIdentifier" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_organizationIdentifier;
		}

		public new static organizationIdentifier Create(Asn1F.AsnReader Reader)
		{
			organizationIdentifier _Result = new organizationIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out organizationIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new organizationIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class description : ATTRIBUTE
	{
		public description()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "description" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_description;
		}

		public new static description Create(Asn1F.AsnReader Reader)
		{
			description _Result = new description();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out description _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new description();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class searchGuide : ATTRIBUTE
	{
		public searchGuide()
		{
			this.Type = new Guide();
			this.ldapSyntax = new guide().id;
			this.ldapName = new string[] { "searchGuide" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_searchGuide;
		}

		public new static searchGuide Create(Asn1F.AsnReader Reader)
		{
			searchGuide _Result = new searchGuide();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out searchGuide _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new searchGuide();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class Guide : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Asn1.ObjectId objectClass;
		public Criteria criteria;

		public static Guide Create(Asn1F.AsnReader Reader)
		{
			Guide _Result = new Guide();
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
			TryReadObjectIdExplicit(Reader, 0, this.objectClass, out this.objectClass);
			this.criteria = ReadConstructExplicit<Criteria>(Reader, 1);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Guide _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new Guide();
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
			if (!(this.objectClass is null))
				WriteObjectIdExplicit(Writer, 0, this.objectClass);
			WriteConstructExplicit(Writer, 1, this.criteria);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Guide _Typed)) return false;
			if (this.GetType() == typeof(Guide) && Object.GetType() != typeof(Guide)) return Object.Equals(this);
			if (!AreEqual(this.objectClass, _Typed.objectClass)) return false;
			if (!AreEqual(this.criteria, _Typed.criteria)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criteria);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.14":   // searchGuide
				case "1.3.6.1.4.1.1466.115.121.1.25":   // guide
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

	public partial class Criteria : Asn1.Construct
	{
		public enum _Options
		{
			type,
			and,
			or,
			not
		}

		public _Options _choice;
		public CriteriaItem type;
		public Criteria[] and;
		public Criteria[] or;
		public Criteria not;

		public static Criteria Create(Asn1F.AsnReader Reader)
		{
			Criteria _Result = new Criteria();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.type = ReadConstructExplicit<CriteriaItem>(Reader, 0);
					this._choice = _Options.type;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayExplicit<Criteria>(Reader, 1, (Asn1F.AsnReader _Reader1, out Criteria _Item1) => Criteria.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayExplicit<Criteria>(Reader, 2, (Asn1F.AsnReader _Reader1, out Criteria _Item1) => Criteria.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.or;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.not = ReadConstructExplicit<Criteria>(Reader, 3);
					this._choice = _Options.not;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Criteria _Result)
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
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Criteria();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.type:
					if (!(this.type is null))
						WriteConstructExplicit(Writer, 0, this.type);
					break;

				case _Options.and:
					if (!(this.and is null))
						WriteSetOfExplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, Criteria _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(this.or is null))
						WriteSetOfExplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, Criteria _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.not:
					if (!(this.not is null))
						WriteConstructExplicit(Writer, 3, this.not);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Criteria _Typed)) return false;
			if (this.GetType() == typeof(Criteria) && Object.GetType() != typeof(Criteria)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			return _Result;
		}
	}

	public partial class CriteriaItem : Asn1.Construct
	{
		public enum _Options
		{
			equality,
			substrings,
			greaterOrEqual,
			lessOrEqual,
			approximateMatch
		}

		public _Options _choice;
		public Asn1.ObjectId equality;
		public Asn1.ObjectId substrings;
		public Asn1.ObjectId greaterOrEqual;
		public Asn1.ObjectId lessOrEqual;
		public Asn1.ObjectId approximateMatch;

		public static CriteriaItem Create(Asn1F.AsnReader Reader)
		{
			CriteriaItem _Result = new CriteriaItem();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.equality = ReadObjectIdExplicit(Reader, 0);
					this._choice = _Options.equality;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.substrings = ReadObjectIdExplicit(Reader, 1);
					this._choice = _Options.substrings;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.greaterOrEqual = ReadObjectIdExplicit(Reader, 2);
					this._choice = _Options.greaterOrEqual;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.lessOrEqual = ReadObjectIdExplicit(Reader, 3);
					this._choice = _Options.lessOrEqual;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.approximateMatch = ReadObjectIdExplicit(Reader, 4);
					this._choice = _Options.approximateMatch;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CriteriaItem _Result)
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
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new CriteriaItem();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.equality:
					if (!(this.equality is null))
						WriteObjectIdExplicit(Writer, 0, this.equality);
					break;

				case _Options.substrings:
					if (!(this.substrings is null))
						WriteObjectIdExplicit(Writer, 1, this.substrings);
					break;

				case _Options.greaterOrEqual:
					if (!(this.greaterOrEqual is null))
						WriteObjectIdExplicit(Writer, 2, this.greaterOrEqual);
					break;

				case _Options.lessOrEqual:
					if (!(this.lessOrEqual is null))
						WriteObjectIdExplicit(Writer, 3, this.lessOrEqual);
					break;

				case _Options.approximateMatch:
					if (!(this.approximateMatch is null))
						WriteObjectIdExplicit(Writer, 4, this.approximateMatch);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CriteriaItem _Typed)) return false;
			if (this.GetType() == typeof(CriteriaItem) && Object.GetType() != typeof(CriteriaItem)) return Object.Equals(this);
			if (!AreEqual(this.equality, _Typed.equality)) return false;
			if (!AreEqual(this.substrings, _Typed.substrings)) return false;
			if (!AreEqual(this.greaterOrEqual, _Typed.greaterOrEqual)) return false;
			if (!AreEqual(this.lessOrEqual, _Typed.lessOrEqual)) return false;
			if (!AreEqual(this.approximateMatch, _Typed.approximateMatch)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.equality);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substrings);
			_Result ^= _Result << 5 ^ CalcHashCode(this.greaterOrEqual);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lessOrEqual);
			_Result ^= _Result << 5 ^ CalcHashCode(this.approximateMatch);
			return _Result;
		}
	}

	public partial class enhancedSearchGuide : ATTRIBUTE
	{
		public enhancedSearchGuide()
		{
			this.Type = new EnhancedGuide();
			this.ldapSyntax = new enhancedGuide().id;
			this.ldapName = new string[] { "enhancedSearchGuide" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_enhancedSearchGuide;
		}

		public new static enhancedSearchGuide Create(Asn1F.AsnReader Reader)
		{
			enhancedSearchGuide _Result = new enhancedSearchGuide();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out enhancedSearchGuide _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new enhancedSearchGuide();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class EnhancedGuide : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		[Asn1.Extensible]
		public enum subsetEnum : long
		{
			baseObject = 0,
			oneLevel = 1,
			wholeSubtree = 2
		}

		public Asn1.ObjectId objectClass;
		public Criteria criteria;
		public subsetEnum? subset = EnhancedGuide.subsetEnum.oneLevel;

		public static EnhancedGuide Create(Asn1F.AsnReader Reader)
		{
			EnhancedGuide _Result = new EnhancedGuide();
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
			this.objectClass = ReadObjectIdExplicit(Reader, 0);
			this.criteria = ReadConstructExplicit<Criteria>(Reader, 1);
			TryReadEnumerationExplicit<subsetEnum>(Reader, 2, this.subset, out this.subset);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EnhancedGuide _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EnhancedGuide();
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
				WriteObjectIdExplicit(Writer, 0, this.objectClass);
				WriteConstructExplicit(Writer, 1, this.criteria);
				if (this.subset.HasValue && !this.subset.Value.Equals(EnhancedGuide.subsetEnum.oneLevel))
					WriteIntegerExplicit(Writer, 2, (long)this.subset.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EnhancedGuide _Typed)) return false;
			if (this.GetType() == typeof(EnhancedGuide) && Object.GetType() != typeof(EnhancedGuide)) return Object.Equals(this);
			if (!AreEqual(this.objectClass, _Typed.objectClass)) return false;
			if (!AreEqual(this.criteria, _Typed.criteria)) return false;
			if (!AreEqual(this.subset, _Typed.subset)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criteria);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subset);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.47":   // enhancedSearchGuide
				case "1.3.6.1.4.1.1466.115.121.1.21":   // enhancedGuide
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

	public partial class businessCategory : ATTRIBUTE
	{
		public businessCategory()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "businessCategory" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_businessCategory;
		}

		public new static businessCategory Create(Asn1F.AsnReader Reader)
		{
			businessCategory _Result = new businessCategory();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out businessCategory _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new businessCategory();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class postalAddress : ATTRIBUTE
	{
		public postalAddress()
		{
			this.Type = default(UnboundedDirectoryString[]);
			this.equality_match = new caseIgnoreListMatch();
			this.substrings_match = new caseIgnoreListSubstringsMatch();
			this.ldapSyntax = new postalAddr().id;
			this.ldapName = new string[] { "postalAddress" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_postalAddress;
		}

		public new static postalAddress Create(Asn1F.AsnReader Reader)
		{
			postalAddress _Result = new postalAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out postalAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new postalAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PostalAddressValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public UnboundedDirectoryString[] Value;

		public static PostalAddressValue Create(Asn1F.AsnReader Reader)
		{
			PostalAddressValue _Result = new PostalAddressValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PostalAddressValue _Typed)) return false;
			if (this.GetType() == typeof(PostalAddressValue) && Object.GetType() != typeof(PostalAddressValue)) return Object.Equals(this);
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
				case "2.5.4.16":   // postalAddress
				case "2.5.4.26":   // registeredAddress
				case "1.3.6.1.4.1.1466.115.121.1.41":   // postalAddr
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

	public partial class collectivePostalAddress : ATTRIBUTE
	{
		public collectivePostalAddress()
		{
			this.derivation = new postalAddress();
			this.collective = true;
			this.ldapSyntax = new postalAddr().id;
			this.ldapName = new string[] { "c-PostalAddress" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectivePostalAddress;
		}

		public new static collectivePostalAddress Create(Asn1F.AsnReader Reader)
		{
			collectivePostalAddress _Result = new collectivePostalAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectivePostalAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectivePostalAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class postalCode : ATTRIBUTE
	{
		public postalCode()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "postalCode" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_postalCode;
		}

		public new static postalCode Create(Asn1F.AsnReader Reader)
		{
			postalCode _Result = new postalCode();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out postalCode _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new postalCode();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectivePostalCode : ATTRIBUTE
	{
		public collectivePostalCode()
		{
			this.derivation = new postalCode();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-PostalCode" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectivePostalCode;
		}

		public new static collectivePostalCode Create(Asn1F.AsnReader Reader)
		{
			collectivePostalCode _Result = new collectivePostalCode();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectivePostalCode _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectivePostalCode();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class postOfficeBox : ATTRIBUTE
	{
		public postOfficeBox()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "postOfficeBox" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_postOfficeBox;
		}

		public new static postOfficeBox Create(Asn1F.AsnReader Reader)
		{
			postOfficeBox _Result = new postOfficeBox();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out postOfficeBox _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new postOfficeBox();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectivePostOfficeBox : ATTRIBUTE
	{
		public collectivePostOfficeBox()
		{
			this.derivation = new postOfficeBox();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-PostOfficeBox" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectivePostOfficeBox;
		}

		public new static collectivePostOfficeBox Create(Asn1F.AsnReader Reader)
		{
			collectivePostOfficeBox _Result = new collectivePostOfficeBox();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectivePostOfficeBox _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectivePostOfficeBox();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class physicalDeliveryOfficeName : ATTRIBUTE
	{
		public physicalDeliveryOfficeName()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "physicalDeliveryOfficeName" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_physicalDeliveryOfficeName;
		}

		public new static physicalDeliveryOfficeName Create(Asn1F.AsnReader Reader)
		{
			physicalDeliveryOfficeName _Result = new physicalDeliveryOfficeName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out physicalDeliveryOfficeName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new physicalDeliveryOfficeName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectivePhysicalDeliveryOfficeName : ATTRIBUTE
	{
		public collectivePhysicalDeliveryOfficeName()
		{
			this.derivation = new physicalDeliveryOfficeName();
			this.collective = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "c-PhysicalDeliveryOfficeName" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectivePhysicalDeliveryOfficeName;
		}

		public new static collectivePhysicalDeliveryOfficeName Create(Asn1F.AsnReader Reader)
		{
			collectivePhysicalDeliveryOfficeName _Result = new collectivePhysicalDeliveryOfficeName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectivePhysicalDeliveryOfficeName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectivePhysicalDeliveryOfficeName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class telephoneNumber : ATTRIBUTE
	{
		public telephoneNumber()
		{
			this.Type = default(string);
			this.equality_match = new telephoneNumberMatch();
			this.substrings_match = new telephoneNumberSubstringsMatch();
			this.ldapSyntax = new printableString().id;
			this.ldapName = new string[] { "telephoneNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_telephoneNumber;
		}

		public new static telephoneNumber Create(Asn1F.AsnReader Reader)
		{
			telephoneNumber _Result = new telephoneNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out telephoneNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new telephoneNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TelephoneNumberValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string Value;

		public static TelephoneNumberValue Create(Asn1F.AsnReader Reader)
		{
			TelephoneNumberValue _Result = new TelephoneNumberValue();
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
			if (!(Object is TelephoneNumberValue _Typed)) return false;
			if (this.GetType() == typeof(TelephoneNumberValue) && Object.GetType() != typeof(TelephoneNumberValue)) return Object.Equals(this);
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
				case "2.5.4.20":   // telephoneNumber
				case "2.5.13.20":   // telephoneNumberMatch
				case "2.5.13.63":   // facsimileNumberMatch
				case "1.3.6.1.4.1.1466.115.121.1.50":   // telephoneNr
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

	public partial class collectiveTelephoneNumber : ATTRIBUTE
	{
		public collectiveTelephoneNumber()
		{
			this.derivation = new telephoneNumber();
			this.collective = true;
			this.ldapSyntax = new printableString().id;
			this.ldapName = new string[] { "c-TelephoneNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveTelephoneNumber;
		}

		public new static collectiveTelephoneNumber Create(Asn1F.AsnReader Reader)
		{
			collectiveTelephoneNumber _Result = new collectiveTelephoneNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveTelephoneNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveTelephoneNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class telexNumber : ATTRIBUTE
	{
		public telexNumber()
		{
			this.Type = new TelexNumber();
			this.ldapSyntax = new telexNr().id;
			this.ldapName = new string[] { "telexNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_telexNumber;
		}

		public new static telexNumber Create(Asn1F.AsnReader Reader)
		{
			telexNumber _Result = new telexNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out telexNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new telexNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TelexNumber : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string telexNumber;
		public string countryCode;
		public string answerback;

		public static TelexNumber Create(Asn1F.AsnReader Reader)
		{
			TelexNumber _Result = new TelexNumber();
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
			this.telexNumber = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.telexNumber, _DefinedValues.telexNumberSize)))
				throw new Asn1F.AsnContentException("telexNumber out of bounds.");
			this.countryCode = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.countryCode, _DefinedValues.countryCodeSize)))
				throw new Asn1F.AsnContentException("countryCode out of bounds.");
			this.answerback = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.answerback, _DefinedValues.answerbackSize)))
				throw new Asn1F.AsnContentException("answerback out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TelexNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TelexNumber();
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
				if (!(Asn1.Construct.CheckSize(this.telexNumber, _DefinedValues.telexNumberSize)))
					throw new Asn1F.AsnContentException("telexNumber out of bounds.");
				WriteString(Writer, this.telexNumber, Asn1F.UniversalTagNumber.PrintableString);
				if (!(Asn1.Construct.CheckSize(this.countryCode, _DefinedValues.countryCodeSize)))
					throw new Asn1F.AsnContentException("countryCode out of bounds.");
				WriteString(Writer, this.countryCode, Asn1F.UniversalTagNumber.PrintableString);
				if (!(Asn1.Construct.CheckSize(this.answerback, _DefinedValues.answerbackSize)))
					throw new Asn1F.AsnContentException("answerback out of bounds.");
				WriteString(Writer, this.answerback, Asn1F.UniversalTagNumber.PrintableString);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TelexNumber _Typed)) return false;
			if (this.GetType() == typeof(TelexNumber) && Object.GetType() != typeof(TelexNumber)) return Object.Equals(this);
			if (!AreEqual(this.telexNumber, _Typed.telexNumber)) return false;
			if (!AreEqual(this.countryCode, _Typed.countryCode)) return false;
			if (!AreEqual(this.answerback, _Typed.answerback)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.telexNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.countryCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.answerback);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.21":   // telexNumber
				case "1.3.6.1.4.1.1466.115.121.1.52":   // telexNr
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

	public partial class collectiveTelexNumber : ATTRIBUTE
	{
		public collectiveTelexNumber()
		{
			this.derivation = new telexNumber();
			this.collective = true;
			this.ldapSyntax = new telexNr().id;
			this.ldapName = new string[] { "c-TelexNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveTelexNumber;
		}

		public new static collectiveTelexNumber Create(Asn1F.AsnReader Reader)
		{
			collectiveTelexNumber _Result = new collectiveTelexNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveTelexNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveTelexNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class facsimileTelephoneNumber : ATTRIBUTE
	{
		public facsimileTelephoneNumber()
		{
			this.Type = new FacsimileTelephoneNumber();
			this.equality_match = new facsimileNumberMatch();
			this.substrings_match = new facsimileNumberSubstringsMatch();
			this.ldapSyntax = new facsimileTelephoneNr().id;
			this.ldapName = new string[] { "facsimileTelephoneNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_facsimileTelephoneNumber;
		}

		public new static facsimileTelephoneNumber Create(Asn1F.AsnReader Reader)
		{
			facsimileTelephoneNumber _Result = new facsimileTelephoneNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out facsimileTelephoneNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new facsimileTelephoneNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class FacsimileTelephoneNumber : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string telephoneNumber;
		public byte[] parameters;

		public static FacsimileTelephoneNumber Create(Asn1F.AsnReader Reader)
		{
			FacsimileTelephoneNumber _Result = new FacsimileTelephoneNumber();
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
			this.telephoneNumber = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			if (!(Asn1.Construct.CheckSize(this.telephoneNumber, _DefinedValues.telephoneNumberSize)))
				throw new Asn1F.AsnContentException("telephoneNumber out of bounds.");
			TryReadBitString(Reader, this.parameters, out this.parameters);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FacsimileTelephoneNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FacsimileTelephoneNumber();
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
				if (!(Asn1.Construct.CheckSize(this.telephoneNumber, _DefinedValues.telephoneNumberSize)))
					throw new Asn1F.AsnContentException("telephoneNumber out of bounds.");
				WriteString(Writer, this.telephoneNumber, Asn1F.UniversalTagNumber.PrintableString);
				if (!(this.parameters is null))
					WriteNamedBitString(Writer, this.parameters);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FacsimileTelephoneNumber _Typed)) return false;
			if (this.GetType() == typeof(FacsimileTelephoneNumber) && Object.GetType() != typeof(FacsimileTelephoneNumber)) return Object.Equals(this);
			if (!AreEqual(this.telephoneNumber, _Typed.telephoneNumber)) return false;
			if (!AreEqual(this.parameters, _Typed.parameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.telephoneNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.23":   // facsimileTelephoneNumber
				case "1.3.6.1.4.1.1466.115.121.1.22":   // facsimileTelephoneNr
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

	public partial class collectiveFacsimileTelephoneNumber : ATTRIBUTE
	{
		public collectiveFacsimileTelephoneNumber()
		{
			this.derivation = new facsimileTelephoneNumber();
			this.collective = true;
			this.ldapSyntax = new facsimileTelephoneNr().id;
			this.ldapName = new string[] { "c-FacsimileTelephoneNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveFacsimileTelephoneNumber;
		}

		public new static collectiveFacsimileTelephoneNumber Create(Asn1F.AsnReader Reader)
		{
			collectiveFacsimileTelephoneNumber _Result = new collectiveFacsimileTelephoneNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveFacsimileTelephoneNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveFacsimileTelephoneNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x121Address : ATTRIBUTE
	{
		public x121Address()
		{
			this.Type = default(string);
			this.equality_match = new numericStringMatch();
			this.substrings_match = new numericStringSubstringsMatch();
			this.ldapSyntax = new numericString().id;
			this.ldapName = new string[] { "x121Address" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_x121Address;
		}

		public new static x121Address Create(Asn1F.AsnReader Reader)
		{
			x121Address _Result = new x121Address();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x121Address _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x121Address();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class X121AddressValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public string Value;

		public static X121AddressValue Create(Asn1F.AsnReader Reader)
		{
			X121AddressValue _Result = new X121AddressValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.NumericString);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is X121AddressValue _Typed)) return false;
			if (this.GetType() == typeof(X121AddressValue) && Object.GetType() != typeof(X121AddressValue)) return Object.Equals(this);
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
				case "2.5.4.24":   // x121Address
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

	public partial class internationalISDNNumber : ATTRIBUTE
	{
		public internationalISDNNumber()
		{
			this.Type = default(string);
			this.equality_match = new numericStringMatch();
			this.substrings_match = new numericStringSubstringsMatch();
			this.ldapSyntax = new numericString().id;
			this.ldapName = new string[] { "internationalISDNNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_internationalISDNNumber;
		}

		public new static internationalISDNNumber Create(Asn1F.AsnReader Reader)
		{
			internationalISDNNumber _Result = new internationalISDNNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out internationalISDNNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new internationalISDNNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class InternationalISDNNumberValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public string Value;

		public static InternationalISDNNumberValue Create(Asn1F.AsnReader Reader)
		{
			InternationalISDNNumberValue _Result = new InternationalISDNNumberValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.NumericString);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is InternationalISDNNumberValue _Typed)) return false;
			if (this.GetType() == typeof(InternationalISDNNumberValue) && Object.GetType() != typeof(InternationalISDNNumberValue)) return Object.Equals(this);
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
				case "2.5.4.25":   // internationalISDNNumber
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

	public partial class collectiveInternationalISDNNumber : ATTRIBUTE
	{
		public collectiveInternationalISDNNumber()
		{
			this.derivation = new internationalISDNNumber();
			this.collective = true;
			this.ldapSyntax = new numericString().id;
			this.ldapName = new string[] { "c-InternationalISDNNumber" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_collectiveInternationalISDNNumber;
		}

		public new static collectiveInternationalISDNNumber Create(Asn1F.AsnReader Reader)
		{
			collectiveInternationalISDNNumber _Result = new collectiveInternationalISDNNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveInternationalISDNNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveInternationalISDNNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class registeredAddress : ATTRIBUTE
	{
		public registeredAddress()
		{
			this.derivation = new postalAddress();
			this.Type = default(UnboundedDirectoryString[]);
			this.ldapSyntax = new postalAddr().id;
			this.ldapName = new string[] { "registeredAddress" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_registeredAddress;
		}

		public new static registeredAddress Create(Asn1F.AsnReader Reader)
		{
			registeredAddress _Result = new registeredAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out registeredAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new registeredAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class destinationIndicator : ATTRIBUTE
	{
		public destinationIndicator()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new printableString().id;
			this.ldapName = new string[] { "destinationIndicator" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_destinationIndicator;
		}

		public new static destinationIndicator Create(Asn1F.AsnReader Reader)
		{
			destinationIndicator _Result = new destinationIndicator();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out destinationIndicator _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new destinationIndicator();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DestinationIndicatorValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public string Value;

		public static DestinationIndicatorValue Create(Asn1F.AsnReader Reader)
		{
			DestinationIndicatorValue _Result = new DestinationIndicatorValue();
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
			if (!(Object is DestinationIndicatorValue _Typed)) return false;
			if (this.GetType() == typeof(DestinationIndicatorValue) && Object.GetType() != typeof(DestinationIndicatorValue)) return Object.Equals(this);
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
				case "2.5.4.27":   // destinationIndicator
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

	public partial class communicationsService : ATTRIBUTE
	{
		public communicationsService()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "communicationsService" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_communicationsService;
		}

		public new static communicationsService Create(Asn1F.AsnReader Reader)
		{
			communicationsService _Result = new communicationsService();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out communicationsService _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new communicationsService();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CommunicationsServiceValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId Value;

		public static CommunicationsServiceValue Create(Asn1F.AsnReader Reader)
		{
			CommunicationsServiceValue _Result = new CommunicationsServiceValue();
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
			if (!(Object is CommunicationsServiceValue _Typed)) return false;
			if (this.GetType() == typeof(CommunicationsServiceValue) && Object.GetType() != typeof(CommunicationsServiceValue)) return Object.Equals(this);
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
				case "2.5.4.66":   // communicationsService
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

	public partial class communicationsNetwork : ATTRIBUTE
	{
		public communicationsNetwork()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "communicationsNetwork" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_communicationsNetwork;
		}

		public new static communicationsNetwork Create(Asn1F.AsnReader Reader)
		{
			communicationsNetwork _Result = new communicationsNetwork();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out communicationsNetwork _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new communicationsNetwork();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CommunicationsNetworkValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId Value;

		public static CommunicationsNetworkValue Create(Asn1F.AsnReader Reader)
		{
			CommunicationsNetworkValue _Result = new CommunicationsNetworkValue();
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
			if (!(Object is CommunicationsNetworkValue _Typed)) return false;
			if (this.GetType() == typeof(CommunicationsNetworkValue) && Object.GetType() != typeof(CommunicationsNetworkValue)) return Object.Equals(this);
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
				case "2.5.4.67":   // communicationsNetwork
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

	public partial class preferredDeliveryMethod : ATTRIBUTE
	{
		public preferredDeliveryMethod()
		{
			this.Type = default(PreferredDeliveryMethodEnum[]);
			this.single_valued = true;
			this.ldapSyntax = new deliveryMethod().id;
			this.ldapName = new string[] { "preferredDeliveryMethod" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_preferredDeliveryMethod;
		}

		public new static preferredDeliveryMethod Create(Asn1F.AsnReader Reader)
		{
			preferredDeliveryMethod _Result = new preferredDeliveryMethod();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out preferredDeliveryMethod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new preferredDeliveryMethod();
			_Result.Read(Reader);
			return true;
		}
	}

	[Asn1.Extensible]
	public enum PreferredDeliveryMethodEnum : long
	{
		any_delivery_method = 0,
		mhs_delivery = 1,
		physical_delivery = 2,
		telex_delivery = 3,
		teletex_delivery = 4,
		g3_facsimile_delivery = 5,
		g4_facsimile_delivery = 6,
		ia5_terminal_delivery = 7,
		videotex_delivery = 8,
		telephone_delivery = 9
	}

	public partial class PreferredDeliveryMethodValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public PreferredDeliveryMethodEnum[] Value;

		public static PreferredDeliveryMethodValue Create(Asn1F.AsnReader Reader)
		{
			PreferredDeliveryMethodValue _Result = new PreferredDeliveryMethodValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<PreferredDeliveryMethodEnum>(Reader, (Asn1F.AsnReader _Reader1, out PreferredDeliveryMethodEnum? _Item1) => TryReadEnumeration<PreferredDeliveryMethodEnum>(_Reader1, Asn1F.UniversalTagNumber.Integer, default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, PreferredDeliveryMethodEnum _Item1) => WriteInteger(_Writer1, (long)_Item1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PreferredDeliveryMethodValue _Typed)) return false;
			if (this.GetType() == typeof(PreferredDeliveryMethodValue) && Object.GetType() != typeof(PreferredDeliveryMethodValue)) return Object.Equals(this);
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
				case "2.5.4.28":   // preferredDeliveryMethod
				case "1.3.6.1.4.1.1466.115.121.1.14":   // deliveryMethod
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

	public partial class presentationAddress : ATTRIBUTE
	{
		public presentationAddress()
		{
			this.Type = new PresentationAddress();
			this.equality_match = new presentationAddressMatch();
			this.single_valued = true;
			this.ldapSyntax = new presentationAddr().id;
			this.ldapName = new string[] { "presentationAddress" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_presentationAddress;
		}

		public new static presentationAddress Create(Asn1F.AsnReader Reader)
		{
			presentationAddress _Result = new presentationAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out presentationAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new presentationAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedApplicationContext : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.4.30":   // supportedApplicationContext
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

		public supportedApplicationContext()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "supportedApplicationContext" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_supportedApplicationContext;
		}

		public new static supportedApplicationContext Create(Asn1F.AsnReader Reader)
		{
			supportedApplicationContext _Result = new supportedApplicationContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedApplicationContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedApplicationContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class protocolInformation : ATTRIBUTE
	{
		public protocolInformation()
		{
			this.Type = new ProtocolInformation();
			this.equality_match = new protocolInformationMatch();
			this.ldapSyntax = new protInfo().id;
			this.ldapName = new string[] { "protocolInformation" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_protocolInformation;
		}

		public new static protocolInformation Create(Asn1F.AsnReader Reader)
		{
			protocolInformation _Result = new protocolInformation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out protocolInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new protocolInformation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ProtocolInformation : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public byte[] nAddress;
		public Asn1.ObjectId[] profiles;

		public static ProtocolInformation Create(Asn1F.AsnReader Reader)
		{
			ProtocolInformation _Result = new ProtocolInformation();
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
			this.nAddress = ReadOctetString(Reader);
			this.profiles = ReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ProtocolInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ProtocolInformation();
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
				WriteOctetString(Writer, this.nAddress);
				WriteSetOf(Writer, this.profiles, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ProtocolInformation _Typed)) return false;
			if (this.GetType() == typeof(ProtocolInformation) && Object.GetType() != typeof(ProtocolInformation)) return Object.Equals(this);
			if (!AreEqual(this.nAddress, _Typed.nAddress)) return false;
			if (!AreEqual(this.profiles, _Typed.profiles)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.nAddress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.profiles);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.48":   // protocolInformation
				case "2.5.40.13":   // protInfo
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

	public partial class distinguishedName : ATTRIBUTE
	{
		public distinguishedName()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "distinguishedName" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_distinguishedName;
		}

		public new static distinguishedName Create(Asn1F.AsnReader Reader)
		{
			distinguishedName _Result = new distinguishedName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out distinguishedName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new distinguishedName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class member : ATTRIBUTE
	{
		public member()
		{
			this.derivation = new distinguishedName();
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "member" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_member;
		}

		public new static member Create(Asn1F.AsnReader Reader)
		{
			member _Result = new member();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out member _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new member();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uniqueMember : ATTRIBUTE
	{
		public uniqueMember()
		{
			this.Type = new NameAndOptionalUID();
			this.equality_match = new uniqueMemberMatch();
			this.ldapSyntax = new nameAndOptionalUID().id;
			this.ldapName = new string[] { "uniqueMember" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uniqueMember;
		}

		public new static uniqueMember Create(Asn1F.AsnReader Reader)
		{
			uniqueMember _Result = new uniqueMember();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uniqueMember _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uniqueMember();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class NameAndOptionalUID : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] dn;
		public byte[] uid;

		public static NameAndOptionalUID Create(Asn1F.AsnReader Reader)
		{
			NameAndOptionalUID _Result = new NameAndOptionalUID();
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
			this.dn = ReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			TryReadBitString(Reader, this.uid, out this.uid);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NameAndOptionalUID _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NameAndOptionalUID();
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
				WriteArray(Writer, this.dn, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (!(this.uid is null))
					WriteBitString(Writer, this.uid);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NameAndOptionalUID _Typed)) return false;
			if (this.GetType() == typeof(NameAndOptionalUID) && Object.GetType() != typeof(NameAndOptionalUID)) return Object.Equals(this);
			if (!AreEqual(this.dn, _Typed.dn)) return false;
			if (!AreEqual(this.uid, _Typed.uid)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.dn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uid);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.50":   // uniqueMember
				case "2.5.13.23":   // uniqueMemberMatch
				case "1.3.6.1.4.1.1466.115.121.1.34":   // nameAndOptionalUID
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

	public partial class owner : ATTRIBUTE
	{
		public owner()
		{
			this.derivation = new distinguishedName();
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "owner" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_owner;
		}

		public new static owner Create(Asn1F.AsnReader Reader)
		{
			owner _Result = new owner();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out owner _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new owner();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class roleOccupant : ATTRIBUTE
	{
		public roleOccupant()
		{
			this.derivation = new distinguishedName();
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "roleOccupant" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_roleOccupant;
		}

		public new static roleOccupant Create(Asn1F.AsnReader Reader)
		{
			roleOccupant _Result = new roleOccupant();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out roleOccupant _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new roleOccupant();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class seeAlso : ATTRIBUTE
	{
		public seeAlso()
		{
			this.derivation = new distinguishedName();
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "seeAlso" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_seeAlso;
		}

		public new static seeAlso Create(Asn1F.AsnReader Reader)
		{
			seeAlso _Result = new seeAlso();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out seeAlso _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new seeAlso();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dmdName : ATTRIBUTE
	{
		public dmdName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "dmdName" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_dmdName;
		}

		public new static dmdName Create(Asn1F.AsnReader Reader)
		{
			dmdName _Result = new dmdName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dmdName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dmdName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class oidC1 : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.17.1.2.0":   // oidC1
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

		public oidC1()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.single_valued = true;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "oidC1" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_oidC1;
		}

		public new static oidC1 Create(Asn1F.AsnReader Reader)
		{
			oidC1 _Result = new oidC1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out oidC1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new oidC1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class oidC2 : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.17.1.2.1":   // oidC2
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

		public oidC2()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.single_valued = true;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "oidC2" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_oidC2;
		}

		public new static oidC2 Create(Asn1F.AsnReader Reader)
		{
			oidC2 _Result = new oidC2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out oidC2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new oidC2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class oidC : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.17.1.2.2":   // oidC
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

		public oidC()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.single_valued = true;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "oidC" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_oidC;
		}

		public new static oidC Create(Asn1F.AsnReader Reader)
		{
			oidC _Result = new oidC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out oidC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new oidC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class urnC : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.4.89":   // urnC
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

		public urnC()
		{
			this.Type = default(string);
			this.equality_match = new caseExactMatch();
			this.single_valued = true;
			this.ldapSyntax = new printableString().id;
			this.ldapName = new string[] { "urnC" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_urnC;
		}

		public new static urnC Create(Asn1F.AsnReader Reader)
		{
			urnC _Result = new urnC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out urnC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new urnC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class tagOid : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.4.78":   // tagOid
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

		public tagOid()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "tagOid" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_tagOid;
		}

		public new static tagOid Create(Asn1F.AsnReader Reader)
		{
			tagOid _Result = new tagOid();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out tagOid _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new tagOid();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uiiFormat : ATTRIBUTE
	{
		public uiiFormat()
		{
			this.Type = new UiiFormat();
			this.single_valued = true;
			this.ldapSyntax = new uiiForm().id;
			this.ldapName = new string[] { "uiiFormat" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uiiFormat;
		}

		public new static uiiFormat Create(Asn1F.AsnReader Reader)
		{
			uiiFormat _Result = new uiiFormat();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uiiFormat _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uiiFormat();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UiiFormat : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public enum subsetEnum
		{
			baseObject = 0,
			oneLevel = 1,
			wholeSubtree = 2
		}

		public partial class nextChoice : Asn1.Construct
		{
			public enum _Options
			{
				length,
				filter
			}

			public _Options _choice;
			public System.Numerics.BigInteger? length;
			public UiiFilter filter;

			public static nextChoice Create(Asn1F.AsnReader Reader)
			{
				nextChoice _Result = new nextChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 2: // Integer
						this.length = ReadInteger(Reader);
						this._choice = _Options.length;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
					case 161: // CONTEXT SPECIFIC [1], constructed
					case 162: // CONTEXT SPECIFIC [2], constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.filter = UiiFilter.Create(Reader);
						this._choice = _Options.filter;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out nextChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 2:
					case 160:
					case 161:
					case 162:
					case 163:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new nextChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.length:
						if (this.length.HasValue)
							WriteInteger(Writer, this.length.Value);
						break;

					case _Options.filter:
						if (!(this.filter is null))
							this.filter.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is nextChoice _Typed)) return false;
				if (this.GetType() == typeof(nextChoice) && Object.GetType() != typeof(nextChoice)) return Object.Equals(this);
				if (!AreEqual(this.length, _Typed.length)) return false;
				if (!AreEqual(this.filter, _Typed.filter)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.length);
				_Result ^= _Result << 5 ^ CalcHashCode(this.filter);
				return _Result;
			}
		}

		public string baseObject;
		public subsetEnum? subset = UiiFormat.subsetEnum.baseObject;
		public nextChoice next;

		public static UiiFormat Create(Asn1F.AsnReader Reader)
		{
			UiiFormat _Result = new UiiFormat();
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
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.baseObject, out this.baseObject);
			TryReadEnumeration<subsetEnum>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.subset, out this.subset);
			this.next = nextChoice.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UiiFormat _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UiiFormat();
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
				if (!(this.baseObject is null))
					WriteString(Writer, this.baseObject, Asn1F.UniversalTagNumber.UTF8String);
				if (this.subset.HasValue && !this.subset.Value.Equals(UiiFormat.subsetEnum.baseObject))
					WriteEnumeration(Writer, this.subset.Value);
				this.next.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UiiFormat _Typed)) return false;
			if (this.GetType() == typeof(UiiFormat) && Object.GetType() != typeof(UiiFormat)) return Object.Equals(this);
			if (!AreEqual(this.baseObject, _Typed.baseObject)) return false;
			if (!AreEqual(this.subset, _Typed.subset)) return false;
			if (!AreEqual(this.next, _Typed.next)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.next);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.79":   // uiiFormat
				case "2.5.40.5":   // uiiForm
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

	public partial class UiiFilter : Asn1.Construct
	{
		public enum _Options
		{
			item,
			and,
			or,
			not
		}

		public _Options _choice;
		public UiiItem item;
		public UiiFilter[] and;
		public UiiFilter[] or;
		public UiiFilter not;

		public static UiiFilter Create(Asn1F.AsnReader Reader)
		{
			UiiFilter _Result = new UiiFilter();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.item = ReadConstructExplicit<UiiItem>(Reader, 0);
					this._choice = _Options.item;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayExplicit<UiiFilter>(Reader, 1, (Asn1F.AsnReader _Reader1, out UiiFilter _Item1) => UiiFilter.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayExplicit<UiiFilter>(Reader, 2, (Asn1F.AsnReader _Reader1, out UiiFilter _Item1) => UiiFilter.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.or;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.not = ReadConstructExplicit<UiiFilter>(Reader, 3);
					this._choice = _Options.not;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UiiFilter _Result)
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
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new UiiFilter();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.item:
					if (!(this.item is null))
						WriteConstructExplicit(Writer, 0, this.item);
					break;

				case _Options.and:
					if (!(this.and is null))
						WriteSetOfExplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, UiiFilter _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(this.or is null))
						WriteSetOfExplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, UiiFilter _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.not:
					if (!(this.not is null))
						WriteConstructExplicit(Writer, 3, this.not);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UiiFilter _Typed)) return false;
			if (this.GetType() == typeof(UiiFilter) && Object.GetType() != typeof(UiiFilter)) return Object.Equals(this);
			if (!AreEqual(this.item, _Typed.item)) return false;
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.item);
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			return _Result;
		}
	}

	public partial class UiiItem : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public System.Numerics.BigInteger? length;

		public static UiiItem Create(Asn1F.AsnReader Reader)
		{
			UiiItem _Result = new UiiItem();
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
			TryReadInteger(Reader, this.length, out this.length);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UiiItem _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UiiItem();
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
				if (this.length.HasValue)
					WriteInteger(Writer, this.length.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UiiItem _Typed)) return false;
			if (this.GetType() == typeof(UiiItem) && Object.GetType() != typeof(UiiItem)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.length, _Typed.length)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.length);
			return _Result;
		}
	}

	public partial class uiiInUrn : ATTRIBUTE
	{
		public uiiInUrn()
		{
			this.derivation = new uri();
			this.single_valued = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "uiiInUrn" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uiiInUrn;
		}

		public new static uiiInUrn Create(Asn1F.AsnReader Reader)
		{
			uiiInUrn _Result = new uiiInUrn();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uiiInUrn _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uiiInUrn();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contentUrl : ATTRIBUTE
	{
		public contentUrl()
		{
			this.derivation = new url();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "contentUrl" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_contentUrl;
		}

		public new static contentUrl Create(Asn1F.AsnReader Reader)
		{
			contentUrl _Result = new contentUrl();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contentUrl _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contentUrl();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uii : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public byte[] Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBitString(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBitString(Writer, this.Value);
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
					case "2.5.4.90":   // uii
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

		public uii()
		{
			this.Type = default(byte[]);
			this.equality_match = new bitStringMatch();
			this.ldapSyntax = new bitString().id;
			this.ldapName = new string[] { "uii" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_uii;
		}

		public new static uii Create(Asn1F.AsnReader Reader)
		{
			uii _Result = new uii();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uii _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uii();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class epc : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public byte[] Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBitString(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBitString(Writer, this.Value);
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
					case "2.5.4.91":   // epc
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

		public epc()
		{
			this.Type = default(byte[]);
			this.equality_match = new bitStringMatch();
			this.ldapSyntax = new bitString().id;
			this.ldapName = new string[] { "epc" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_epc;
		}

		public new static epc Create(Asn1F.AsnReader Reader)
		{
			epc _Result = new epc();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out epc _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new epc();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class tagAfi : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public byte[] Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.4.92":   // tagAfi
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

		public tagAfi()
		{
			this.Type = default(byte[]);
			this.equality_match = new octetStringMatch();
			this.ldapSyntax = new octetString().id;
			this.ldapName = new string[] { "tagAfi" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_tagAfi;
		}

		public new static tagAfi Create(Asn1F.AsnReader Reader)
		{
			tagAfi _Result = new tagAfi();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out tagAfi _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new tagAfi();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class epcFormat : ATTRIBUTE
	{
		public epcFormat()
		{
			this.Type = new EpcFormat();
			this.single_valued = true;
			this.ldapSyntax = new epcForm().id;
			this.ldapName = new string[] { "epcFormat" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_epcFormat;
		}

		public new static epcFormat Create(Asn1F.AsnReader Reader)
		{
			epcFormat _Result = new epcFormat();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out epcFormat _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new epcFormat();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class EpcFormat : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public partial class fieldsSeq : Asn1.Construct
		{
			public partial class charFieldChoice : Asn1.Construct
			{
				public enum _Options
				{
					characters,
					maxValue
				}

				public _Options _choice;
				public System.Numerics.BigInteger? characters;
				public System.Numerics.BigInteger? maxValue;

				public static charFieldChoice Create(Asn1F.AsnReader Reader)
				{
					charFieldChoice _Result = new charFieldChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 160: // CONTEXT SPECIFIC [0], constructed
							this.characters = ReadIntegerExplicit(Reader, 0);
							this._choice = _Options.characters;
							break;

						case 161: // CONTEXT SPECIFIC [1], constructed
							this.maxValue = ReadIntegerExplicit(Reader, 1);
							this._choice = _Options.maxValue;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out charFieldChoice _Result)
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
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new charFieldChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.characters:
							if (this.characters.HasValue)
								WriteIntegerExplicit(Writer, 0, this.characters.Value);
							break;

						case _Options.maxValue:
							if (this.maxValue.HasValue)
								WriteIntegerExplicit(Writer, 1, this.maxValue.Value);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is charFieldChoice _Typed)) return false;
					if (this.GetType() == typeof(charFieldChoice) && Object.GetType() != typeof(charFieldChoice)) return Object.Equals(this);
					if (!AreEqual(this.characters, _Typed.characters)) return false;
					if (!AreEqual(this.maxValue, _Typed.maxValue)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.characters);
					_Result ^= _Result << 5 ^ CalcHashCode(this.maxValue);
					return _Result;
				}
			}

			public enum resultEnum
			{
				numericPad = 0,
				numeric = 1,
				alpha7bits = 2
			}

			public System.Numerics.BigInteger bits;
			public charFieldChoice charField;
			public resultEnum? result = EpcFormat.fieldsSeq.resultEnum.numericPad;

			public static fieldsSeq Create(Asn1F.AsnReader Reader)
			{
				fieldsSeq _Result = new fieldsSeq();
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
				this.bits = ReadInteger(Reader);
				this.charField = charFieldChoice.Create(Reader);
				TryReadEnumeration<resultEnum>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.result, out this.result);

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out fieldsSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new fieldsSeq();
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
					WriteInteger(Writer, this.bits);
					this.charField.Write(Writer);
					if (this.result.HasValue && !this.result.Value.Equals(EpcFormat.fieldsSeq.resultEnum.numericPad))
						WriteEnumeration(Writer, this.result.Value);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is fieldsSeq _Typed)) return false;
				if (this.GetType() == typeof(fieldsSeq) && Object.GetType() != typeof(fieldsSeq)) return Object.Equals(this);
				if (!AreEqual(this.bits, _Typed.bits)) return false;
				if (!AreEqual(this.charField, _Typed.charField)) return false;
				if (!AreEqual(this.result, _Typed.result)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.bits);
				_Result ^= _Result << 5 ^ CalcHashCode(this.charField);
				_Result ^= _Result << 5 ^ CalcHashCode(this.result);
				return _Result;
			}
		}

		public fieldsSeq[] fields;
		public System.Numerics.BigInteger? digitShift;
		public System.Numerics.BigInteger? checkCalc;
		public string urnPrefix;

		public static EpcFormat Create(Asn1F.AsnReader Reader)
		{
			EpcFormat _Result = new EpcFormat();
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
			this.fields = ReadSequenceOf<fieldsSeq>(Reader, (Asn1F.AsnReader _Reader1, out fieldsSeq _Item1) => fieldsSeq.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.fields, _DefinedValues.fieldsSize)))
				throw new Asn1F.AsnContentException("fields out of bounds.");
			TryReadIntegerExplicit(Reader, 0, this.digitShift, out this.digitShift);
			TryReadIntegerExplicit(Reader, 1, this.checkCalc, out this.checkCalc);
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.urnPrefix, out this.urnPrefix);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EpcFormat _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EpcFormat();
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
				if (!(Asn1.Construct.CheckSize(this.fields, _DefinedValues.fieldsSize)))
					throw new Asn1F.AsnContentException("fields out of bounds.");
				WriteArray(Writer, this.fields, (Asn1F.AsnWriter _Writer1, fieldsSeq _Item1) => _Item1.Write(_Writer1));
				if (this.digitShift.HasValue)
					WriteIntegerExplicit(Writer, 0, this.digitShift.Value);
				if (this.checkCalc.HasValue)
					WriteIntegerExplicit(Writer, 1, this.checkCalc.Value);
				if (!(this.urnPrefix is null))
					WriteString(Writer, this.urnPrefix, Asn1F.UniversalTagNumber.UTF8String);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EpcFormat _Typed)) return false;
			if (this.GetType() == typeof(EpcFormat) && Object.GetType() != typeof(EpcFormat)) return Object.Equals(this);
			if (!AreEqual(this.fields, _Typed.fields)) return false;
			if (!AreEqual(this.digitShift, _Typed.digitShift)) return false;
			if (!AreEqual(this.checkCalc, _Typed.checkCalc)) return false;
			if (!AreEqual(this.urnPrefix, _Typed.urnPrefix)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fields);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digitShift);
			_Result ^= _Result << 5 ^ CalcHashCode(this.checkCalc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.urnPrefix);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.93":   // epcFormat
				case "2.5.40.6":   // epcForm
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

	public partial class epcInUrn : ATTRIBUTE
	{
		public epcInUrn()
		{
			this.derivation = new urn();
			this.single_valued = true;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "epcInUrn" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_epcInUrn;
		}

		public new static epcInUrn Create(Asn1F.AsnReader Reader)
		{
			epcInUrn _Result = new epcInUrn();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out epcInUrn _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new epcInUrn();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapUrl : ATTRIBUTE
	{
		public ldapUrl()
		{
			this.derivation = new url();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "ldapUrl" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_ldapUrl;
		}

		public new static ldapUrl Create(Asn1F.AsnReader Reader)
		{
			ldapUrl _Result = new ldapUrl();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapUrl _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapUrl();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class tagLocation : ATTRIBUTE
	{
		public tagLocation()
		{
			this.derivation = new utmCoordinates();
			this.single_valued = true;
			this.ldapSyntax = new utmCoords().id;
			this.ldapName = new string[] { "tagLocation" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_at_tagLocation;
		}

		public new static tagLocation Create(Asn1F.AsnReader Reader)
		{
			tagLocation _Result = new tagLocation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out tagLocation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new tagLocation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dSAProblem : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.0":   // dSAProblem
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

		public dSAProblem()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_dSAProblem;
		}

		public new static dSAProblem Create(Asn1F.AsnReader Reader)
		{
			dSAProblem _Result = new dSAProblem();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dSAProblem _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dSAProblem();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class searchServiceProblem : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.1":   // searchServiceProblem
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

		public searchServiceProblem()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_searchServiceProblem;
		}

		public new static searchServiceProblem Create(Asn1F.AsnReader Reader)
		{
			searchServiceProblem _Result = new searchServiceProblem();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out searchServiceProblem _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new searchServiceProblem();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class serviceType : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.2":   // serviceType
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

		public serviceType()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_serviceType;
		}

		public new static serviceType Create(Asn1F.AsnReader Reader)
		{
			serviceType _Result = new serviceType();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out serviceType _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new serviceType();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeTypeList : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.3":   // attributeTypeList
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

		public attributeTypeList()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_attributeTypeList;
		}

		public new static attributeTypeList Create(Asn1F.AsnReader Reader)
		{
			attributeTypeList _Result = new attributeTypeList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeTypeList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeTypeList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class matchingRuleList : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.4":   // matchingRuleList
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

		public matchingRuleList()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_matchingRuleList;
		}

		public new static matchingRuleList Create(Asn1F.AsnReader Reader)
		{
			matchingRuleList _Result = new matchingRuleList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out matchingRuleList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new matchingRuleList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class filterItem : ATTRIBUTE
	{
		public filterItem()
		{
			this.Type = new FilterItem();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_filterItem;
		}

		public new static filterItem Create(Asn1F.AsnReader Reader)
		{
			filterItem _Result = new filterItem();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out filterItem _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new filterItem();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeCombinations : ATTRIBUTE
	{
		public attributeCombinations()
		{
			this.Type = new AttributeCombination();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_attributeCombinations;
		}

		public new static attributeCombinations Create(Asn1F.AsnReader Reader)
		{
			attributeCombinations _Result = new attributeCombinations();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeCombinations _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeCombinations();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextTypeList : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.7":   // contextTypeList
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

		public contextTypeList()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_contextTypeList;
		}

		public new static contextTypeList Create(Asn1F.AsnReader Reader)
		{
			contextTypeList _Result = new contextTypeList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextTypeList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextTypeList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextList : ATTRIBUTE
	{
		public contextList()
		{
			this.Type = new ContextAssertion();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_contextList;
		}

		public new static contextList Create(Asn1F.AsnReader Reader)
		{
			contextList _Result = new contextList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextCombinations : ATTRIBUTE
	{
		public contextCombinations()
		{
			this.Type = new ContextCombination();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_contextCombinations;
		}

		public new static contextCombinations Create(Asn1F.AsnReader Reader)
		{
			contextCombinations _Result = new contextCombinations();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextCombinations _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextCombinations();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hierarchySelectList : ATTRIBUTE
	{
		public hierarchySelectList()
		{
			this.Type = default(HierarchySelections);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_hierarchySelectList;
		}

		public new static hierarchySelectList Create(Asn1F.AsnReader Reader)
		{
			hierarchySelectList _Result = new hierarchySelectList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hierarchySelectList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hierarchySelectList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class searchControlOptionsList : ATTRIBUTE
	{
		public searchControlOptionsList()
		{
			this.Type = default(SearchControlOptions);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_searchControlOptionsList;
		}

		public new static searchControlOptionsList Create(Asn1F.AsnReader Reader)
		{
			searchControlOptionsList _Result = new searchControlOptionsList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out searchControlOptionsList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new searchControlOptionsList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class serviceControlOptionsList : ATTRIBUTE
	{
		public serviceControlOptionsList()
		{
			this.Type = default(ServiceControlOptions);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_serviceControlOptionsList;
		}

		public new static serviceControlOptionsList Create(Asn1F.AsnReader Reader)
		{
			serviceControlOptionsList _Result = new serviceControlOptionsList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out serviceControlOptionsList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new serviceControlOptionsList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class multipleMatchingLocalities : ATTRIBUTE
	{
		public multipleMatchingLocalities()
		{
			this.Type = new MultipleMatchingLocalities();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_multipleMatchingLocalities;
		}

		public new static multipleMatchingLocalities Create(Asn1F.AsnReader Reader)
		{
			multipleMatchingLocalities _Result = new multipleMatchingLocalities();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out multipleMatchingLocalities _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new multipleMatchingLocalities();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class MultipleMatchingLocalities : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId matchingRuleUsed;
		public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion[] attributeList;

		public static MultipleMatchingLocalities Create(Asn1F.AsnReader Reader)
		{
			MultipleMatchingLocalities _Result = new MultipleMatchingLocalities();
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
			TryReadObjectId(Reader, this.matchingRuleUsed, out this.matchingRuleUsed);
			this.attributeList = ReadSequenceOf<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion _Item1) => Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MultipleMatchingLocalities _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MultipleMatchingLocalities();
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
				if (!(this.matchingRuleUsed is null))
					WriteObjectId(Writer, this.matchingRuleUsed);
				WriteArray(Writer, this.attributeList, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MultipleMatchingLocalities _Typed)) return false;
			if (this.GetType() == typeof(MultipleMatchingLocalities) && Object.GetType() != typeof(MultipleMatchingLocalities)) return Object.Equals(this);
			if (!AreEqual(this.matchingRuleUsed, _Typed.matchingRuleUsed)) return false;
			if (!AreEqual(this.attributeList, _Typed.attributeList)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchingRuleUsed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeList);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.35.13":   // multipleMatchingLocalities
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

	public partial class proposedRelaxation : ATTRIBUTE
	{
		public proposedRelaxation()
		{
			this.Type = default(MRMapping[]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_proposedRelaxation;
		}

		public new static proposedRelaxation Create(Asn1F.AsnReader Reader)
		{
			proposedRelaxation _Result = new proposedRelaxation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out proposedRelaxation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new proposedRelaxation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class MRMappingsValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public MRMapping[] Value;

		public static MRMappingsValue Create(Asn1F.AsnReader Reader)
		{
			MRMappingsValue _Result = new MRMappingsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<MRMapping>(Reader, (Asn1F.AsnReader _Reader1, out MRMapping _Item1) => MRMapping.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, MRMapping _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MRMappingsValue _Typed)) return false;
			if (this.GetType() == typeof(MRMappingsValue) && Object.GetType() != typeof(MRMappingsValue)) return Object.Equals(this);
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
				case "2.5.35.14":   // proposedRelaxation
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

	public partial class appliedRelaxation : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.35.15":   // appliedRelaxation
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

		public appliedRelaxation()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_appliedRelaxation;
		}

		public new static appliedRelaxation Create(Asn1F.AsnReader Reader)
		{
			appliedRelaxation _Result = new appliedRelaxation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out appliedRelaxation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new appliedRelaxation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdResponseValue : ATTRIBUTE
	{
		public pwdResponseValue()
		{
			this.Type = new PwdResponse();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_pwdResponse;
		}

		public new static pwdResponseValue Create(Asn1F.AsnReader Reader)
		{
			pwdResponseValue _Result = new pwdResponseValue();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdResponseValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdResponseValue();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PwdResponse : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public partial class warningChoice : Asn1.Construct
		{
			public enum _Options
			{
				timeleft,
				graceRemaining
			}

			public _Options _choice;
			public System.Numerics.BigInteger? timeleft;
			public System.Numerics.BigInteger? graceRemaining;

			public static warningChoice Create(Asn1F.AsnReader Reader)
			{
				warningChoice _Result = new warningChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.timeleft = ReadIntegerExplicit(Reader, 0);
						if (!(Asn1.Construct.CheckInSet(this.timeleft, _DefinedValues.timeleftInSet)))
							throw new Asn1F.AsnContentException("timeleft out of bounds.");
						this._choice = _Options.timeleft;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.graceRemaining = ReadIntegerExplicit(Reader, 1);
						if (!(Asn1.Construct.CheckInSet(this.graceRemaining, _DefinedValues.graceRemainingInSet)))
							throw new Asn1F.AsnContentException("graceRemaining out of bounds.");
						this._choice = _Options.graceRemaining;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out warningChoice _Result)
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
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new warningChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.timeleft:
						if (!(Asn1.Construct.CheckInSet(this.timeleft, _DefinedValues.timeleftInSet)))
							throw new Asn1F.AsnContentException("timeleft out of bounds.");
						if (this.timeleft.HasValue)
							WriteIntegerExplicit(Writer, 0, this.timeleft.Value);
						break;

					case _Options.graceRemaining:
						if (!(Asn1.Construct.CheckInSet(this.graceRemaining, _DefinedValues.graceRemainingInSet)))
							throw new Asn1F.AsnContentException("graceRemaining out of bounds.");
						if (this.graceRemaining.HasValue)
							WriteIntegerExplicit(Writer, 1, this.graceRemaining.Value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is warningChoice _Typed)) return false;
				if (this.GetType() == typeof(warningChoice) && Object.GetType() != typeof(warningChoice)) return Object.Equals(this);
				if (!AreEqual(this.timeleft, _Typed.timeleft)) return false;
				if (!AreEqual(this.graceRemaining, _Typed.graceRemaining)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.timeleft);
				_Result ^= _Result << 5 ^ CalcHashCode(this.graceRemaining);
				return _Result;
			}
		}

		[Asn1.Extensible]
		public enum errorEnum
		{
			passwordExpired = 0,
			changeAfterReset = 1
		}

		public warningChoice warning;
		public errorEnum? error;

		public static PwdResponse Create(Asn1F.AsnReader Reader)
		{
			PwdResponse _Result = new PwdResponse();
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
			warningChoice.TryCreate(Reader, out this.warning);
			TryReadEnumeration<errorEnum>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.error, out this.error);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PwdResponse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PwdResponse();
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
				if (!(this.warning is null))
					this.warning.Write(Writer);
				if (this.error.HasValue)
					WriteEnumeration(Writer, this.error.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PwdResponse _Typed)) return false;
			if (this.GetType() == typeof(PwdResponse) && Object.GetType() != typeof(PwdResponse)) return Object.Equals(this);
			if (!AreEqual(this.warning, _Typed.warning)) return false;
			if (!AreEqual(this.error, _Typed.error)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.warning);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.35.16":   // pwdResponseValue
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

	public partial class ldapDiagnosticMsg : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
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
					case "2.5.35.17":   // ldapDiagnosticMsg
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

		public ldapDiagnosticMsg()
		{
			this.Type = default(string);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_not_ldapDiagnosticMsg;
		}

		public new static ldapDiagnosticMsg Create(Asn1F.AsnReader Reader)
		{
			ldapDiagnosticMsg _Result = new ldapDiagnosticMsg();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapDiagnosticMsg _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapDiagnosticMsg();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uid : ATTRIBUTE
	{
		public uid()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "uid" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_coat_uid;
		}

		public new static uid Create(Asn1F.AsnReader Reader)
		{
			uid _Result = new uid();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uid _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uid();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dc : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "0.9.2342.19200300.100.1.25":   // dc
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

		public dc()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new ia5String().id;
			this.ldapName = new string[] { "dc" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_coat_dc;
		}

		public new static dc Create(Asn1F.AsnReader Reader)
		{
			dc _Result = new dc();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dc _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dc();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mail : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "0.9.2342.19200300.100.1.3":   // mail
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

		public mail()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreIA5Match();
			this.substrings_match = new caseIgnoreIA5SubstringsMatch();
			this.ldapSyntax = new ia5String().id;
			this.ldapName = new string[] { "mail" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_coat_mail;
		}

		public new static mail Create(Asn1F.AsnReader Reader)
		{
			mail _Result = new mail();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mail _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mail();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseExactMatch : MATCHING_RULE
	{
		public caseExactMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "caseExactMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_caseExactMatch;
		}

		public new static caseExactMatch Create(Asn1F.AsnReader Reader)
		{
			caseExactMatch _Result = new caseExactMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseExactMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseExactMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseExactOrderingMatch : MATCHING_RULE
	{
		public caseExactOrderingMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "caseExactOrderingMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_caseExactOrderingMatch;
		}

		public new static caseExactOrderingMatch Create(Asn1F.AsnReader Reader)
		{
			caseExactOrderingMatch _Result = new caseExactOrderingMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseExactOrderingMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseExactOrderingMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseIgnoreOrderingMatch : MATCHING_RULE
	{
		public caseIgnoreOrderingMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "caseIgnoreOrderingMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_caseIgnoreOrderingMatch;
		}

		public new static caseIgnoreOrderingMatch Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreOrderingMatch _Result = new caseIgnoreOrderingMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreOrderingMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreOrderingMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseExactSubstringsMatch : MATCHING_RULE
	{
		public caseExactSubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "caseExactSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_caseExactSubstringsMatch;
		}

		public new static caseExactSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			caseExactSubstringsMatch _Result = new caseExactSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseExactSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseExactSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class numericStringMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public string Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.NumericString);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.8":   // numericStringMatch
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

		public numericStringMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new numericString().id;
			this.ldapName = new string[] { "numericStringMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_numericStringMatch;
		}

		public new static numericStringMatch Create(Asn1F.AsnReader Reader)
		{
			numericStringMatch _Result = new numericStringMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out numericStringMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new numericStringMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class numericStringOrderingMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public string Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.NumericString);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.9":   // numericStringOrderingMatch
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

		public numericStringOrderingMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new numericString().id;
			this.ldapName = new string[] { "numericStringOrderingMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_numericStringOrderingMatch;
		}

		public new static numericStringOrderingMatch Create(Asn1F.AsnReader Reader)
		{
			numericStringOrderingMatch _Result = new numericStringOrderingMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out numericStringOrderingMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new numericStringOrderingMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class numericStringSubstringsMatch : MATCHING_RULE
	{
		public numericStringSubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "numericStringSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_numericStringSubstringsMatch;
		}

		public new static numericStringSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			numericStringSubstringsMatch _Result = new numericStringSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out numericStringSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new numericStringSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseIgnoreListMatch : MATCHING_RULE
	{
		public caseIgnoreListMatch()
		{
			this.AssertionType = default(UnboundedDirectoryString[]);
			this.ldapSyntax = new postalAddr().id;
			this.ldapName = new string[] { "caseIgnoreListMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_caseIgnoreListMatch;
		}

		public new static caseIgnoreListMatch Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreListMatch _Result = new caseIgnoreListMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreListMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreListMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CaseIgnoreListValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
	{
		public UnboundedDirectoryString[] Value;

		public static CaseIgnoreListValue Create(Asn1F.AsnReader Reader)
		{
			CaseIgnoreListValue _Result = new CaseIgnoreListValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CaseIgnoreListValue _Typed)) return false;
			if (this.GetType() == typeof(CaseIgnoreListValue) && Object.GetType() != typeof(CaseIgnoreListValue)) return Object.Equals(this);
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
				case "2.5.13.11":   // caseIgnoreListMatch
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

	public partial class caseIgnoreListSubstringsMatch : MATCHING_RULE
	{
		public caseIgnoreListSubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "caseIgnoreListSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_caseIgnoreListSubstringsMatch;
		}

		public new static caseIgnoreListSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreListSubstringsMatch _Result = new caseIgnoreListSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreListSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreListSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class storedPrefixMatch : MATCHING_RULE
	{
		public storedPrefixMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "storedPrefixMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_storedPrefixMatch;
		}

		public new static storedPrefixMatch Create(Asn1F.AsnReader Reader)
		{
			storedPrefixMatch _Result = new storedPrefixMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out storedPrefixMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new storedPrefixMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class booleanMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public bool Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBoolean(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBoolean(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.13":   // booleanMatch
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

		public booleanMatch()
		{
			this.AssertionType = default(bool);
			this.ldapSyntax = new bitString().id;
			this.ldapName = new string[] { "booleanMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_booleanMatch;
		}

		public new static booleanMatch Create(Asn1F.AsnReader Reader)
		{
			booleanMatch _Result = new booleanMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out booleanMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new booleanMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class integerOrderingMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public System.Numerics.BigInteger Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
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
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.15":   // integerOrderingMatch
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

		public integerOrderingMatch()
		{
			this.AssertionType = default(System.Numerics.BigInteger);
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "integerOrderingMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_integerOrderingMatch;
		}

		public new static integerOrderingMatch Create(Asn1F.AsnReader Reader)
		{
			integerOrderingMatch _Result = new integerOrderingMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out integerOrderingMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new integerOrderingMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class bitStringMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public byte[] Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBitString(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBitString(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.16":   // bitStringMatch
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

		public bitStringMatch()
		{
			this.AssertionType = default(byte[]);
			this.ldapSyntax = new bitString().id;
			this.ldapName = new string[] { "bitStringMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_bitStringMatch;
		}

		public new static bitStringMatch Create(Asn1F.AsnReader Reader)
		{
			bitStringMatch _Result = new bitStringMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out bitStringMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new bitStringMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class octetStringSubstringsMatch : MATCHING_RULE
	{
		public octetStringSubstringsMatch()
		{
			this.AssertionType = default(OctetSubstringAssertionChoice[]);
			this.ldapSyntax = new octetSubstringAssertion().id;
			this.ldapName = new string[] { "octetStringSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_octetStringSubstringsMatch;
		}

		public new static octetStringSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			octetStringSubstringsMatch _Result = new octetStringSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out octetStringSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new octetStringSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class OctetSubstringAssertionChoice : Asn1.Construct
	{
		public enum _Options
		{
			initial,
			any,
			final
		}

		public _Options _choice;
		public byte[] initial;
		public byte[] any;
		public byte[] final;

		public static OctetSubstringAssertionChoice Create(Asn1F.AsnReader Reader)
		{
			OctetSubstringAssertionChoice _Result = new OctetSubstringAssertionChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.initial = ReadOctetStringExplicit(Reader, 0);
					this._choice = _Options.initial;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.any = ReadOctetStringExplicit(Reader, 1);
					this._choice = _Options.any;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.final = ReadOctetStringExplicit(Reader, 2);
					this._choice = _Options.final;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OctetSubstringAssertionChoice _Result)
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
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OctetSubstringAssertionChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.initial:
					if (!(this.initial is null))
						WriteOctetStringExplicit(Writer, 0, this.initial);
					break;

				case _Options.any:
					if (!(this.any is null))
						WriteOctetStringExplicit(Writer, 1, this.any);
					break;

				case _Options.final:
					if (!(this.final is null))
						WriteOctetStringExplicit(Writer, 2, this.final);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OctetSubstringAssertionChoice _Typed)) return false;
			if (this.GetType() == typeof(OctetSubstringAssertionChoice) && Object.GetType() != typeof(OctetSubstringAssertionChoice)) return Object.Equals(this);
			if (!AreEqual(this.initial, _Typed.initial)) return false;
			if (!AreEqual(this.any, _Typed.any)) return false;
			if (!AreEqual(this.final, _Typed.final)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.initial);
			_Result ^= _Result << 5 ^ CalcHashCode(this.any);
			_Result ^= _Result << 5 ^ CalcHashCode(this.final);
			return _Result;
		}
	}

	public partial class OctetSubstringAssertionValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public OctetSubstringAssertionChoice[] Value;

		public static OctetSubstringAssertionValue Create(Asn1F.AsnReader Reader)
		{
			OctetSubstringAssertionValue _Result = new OctetSubstringAssertionValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<OctetSubstringAssertionChoice>(Reader, (Asn1F.AsnReader _Reader1, out OctetSubstringAssertionChoice _Item1) => OctetSubstringAssertionChoice.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, OctetSubstringAssertionChoice _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OctetSubstringAssertionValue _Typed)) return false;
			if (this.GetType() == typeof(OctetSubstringAssertionValue) && Object.GetType() != typeof(OctetSubstringAssertionValue)) return Object.Equals(this);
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
				case "2.5.13.19":   // octetStringSubstringsMatch
				case "2.5.40.15":   // octetSubstringAssertion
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

	public partial class telephoneNumberMatch : MATCHING_RULE
	{
		public telephoneNumberMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new telephoneNr().id;
			this.ldapName = new string[] { "telephoneNumberMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_telephoneNumberMatch;
		}

		public new static telephoneNumberMatch Create(Asn1F.AsnReader Reader)
		{
			telephoneNumberMatch _Result = new telephoneNumberMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out telephoneNumberMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new telephoneNumberMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class telephoneNumberSubstringsMatch : MATCHING_RULE
	{
		public telephoneNumberSubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "telephoneNumberSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_telephoneNumberSubstringsMatch;
		}

		public new static telephoneNumberSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			telephoneNumberSubstringsMatch _Result = new telephoneNumberSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out telephoneNumberSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new telephoneNumberSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class presentationAddressMatch : MATCHING_RULE
	{
		public presentationAddressMatch()
		{
			this.AssertionType = new PresentationAddress();
			this.ldapSyntax = new presentationAddr().id;
			this.ldapName = new string[] { "presentationAddressMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_presentationAddressMatch;
		}

		public new static presentationAddressMatch Create(Asn1F.AsnReader Reader)
		{
			presentationAddressMatch _Result = new presentationAddressMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out presentationAddressMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new presentationAddressMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uniqueMemberMatch : MATCHING_RULE
	{
		public uniqueMemberMatch()
		{
			this.AssertionType = new NameAndOptionalUID();
			this.ldapSyntax = new nameAndOptionalUID().id;
			this.ldapName = new string[] { "uniqueMemberMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_uniqueMemberMatch;
		}

		public new static uniqueMemberMatch Create(Asn1F.AsnReader Reader)
		{
			uniqueMemberMatch _Result = new uniqueMemberMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uniqueMemberMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uniqueMemberMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class protocolInformationMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public byte[] Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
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
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.24":   // protocolInformationMatch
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

		public protocolInformationMatch()
		{
			this.AssertionType = default(byte[]);
			this.ldapSyntax = new octetString().id;
			this.ldapName = new string[] { "protocolInformationMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_protocolInformationMatch;
		}

		public new static protocolInformationMatch Create(Asn1F.AsnReader Reader)
		{
			protocolInformationMatch _Result = new protocolInformationMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out protocolInformationMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new protocolInformationMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class facsimileNumberMatch : MATCHING_RULE
	{
		public facsimileNumberMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new telephoneNr().id;
			this.ldapName = new string[] { "facsimileNumberMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_facsimileNumberMatch;
		}

		public new static facsimileNumberMatch Create(Asn1F.AsnReader Reader)
		{
			facsimileNumberMatch _Result = new facsimileNumberMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out facsimileNumberMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new facsimileNumberMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class facsimileNumberSubstringsMatch : MATCHING_RULE
	{
		public facsimileNumberSubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "facsimileNumberSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_facsimileNumberSubstringsMatch;
		}

		public new static facsimileNumberSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			facsimileNumberSubstringsMatch _Result = new facsimileNumberSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out facsimileNumberSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new facsimileNumberSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uUIDPairMatch : MATCHING_RULE
	{
		public uUIDPairMatch()
		{
			this.AssertionType = new UUIDPair();
			this.ldapSyntax = new uUIDPAIR().id;
			this.ldapName = new string[] { "uUIDPairMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_uuidpairmatch;
		}

		public new static uUIDPairMatch Create(Asn1F.AsnReader Reader)
		{
			uUIDPairMatch _Result = new uUIDPairMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uUIDPairMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uUIDPairMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uTCTimeMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public System.DateTimeOffset Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadUtcTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteUtcTime(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.25":   // uTCTimeMatch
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

		public uTCTimeMatch()
		{
			this.AssertionType = default(System.DateTimeOffset);
			this.ldapSyntax = new utcTime().id;
			this.ldapName = new string[] { "uTCTimeMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_uTCTimeMatch;
		}

		public new static uTCTimeMatch Create(Asn1F.AsnReader Reader)
		{
			uTCTimeMatch _Result = new uTCTimeMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uTCTimeMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uTCTimeMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uTCTimeOrderingMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public System.DateTimeOffset Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadUtcTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteUtcTime(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.26":   // uTCTimeOrderingMatch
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

		public uTCTimeOrderingMatch()
		{
			this.AssertionType = default(System.DateTimeOffset);
			this.ldapSyntax = new utcTime().id;
			this.ldapName = new string[] { "uTCTimeOrderingMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_uTCTimeOrderingMatch;
		}

		public new static uTCTimeOrderingMatch Create(Asn1F.AsnReader Reader)
		{
			uTCTimeOrderingMatch _Result = new uTCTimeOrderingMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uTCTimeOrderingMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uTCTimeOrderingMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class generalizedTimeMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public System.DateTimeOffset Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.27":   // generalizedTimeMatch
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

		public generalizedTimeMatch()
		{
			this.AssertionType = default(System.DateTimeOffset);
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "generalizedTimeMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_generalizedTimeMatch;
		}

		public new static generalizedTimeMatch Create(Asn1F.AsnReader Reader)
		{
			generalizedTimeMatch _Result = new generalizedTimeMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out generalizedTimeMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new generalizedTimeMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class generalizedTimeOrderingMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public System.DateTimeOffset Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.28":   // generalizedTimeOrderingMatch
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

		public generalizedTimeOrderingMatch()
		{
			this.AssertionType = default(System.DateTimeOffset);
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "generalizedTimeOrderingMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_generalizedTimeOrderingMatch;
		}

		public new static generalizedTimeOrderingMatch Create(Asn1F.AsnReader Reader)
		{
			generalizedTimeOrderingMatch _Result = new generalizedTimeOrderingMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out generalizedTimeOrderingMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new generalizedTimeOrderingMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class systemProposedMatch : MATCHING_RULE
	{
		public systemProposedMatch()
		{
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_systemProposedMatch;
		}

		public new static systemProposedMatch Create(Asn1F.AsnReader Reader)
		{
			systemProposedMatch _Result = new systemProposedMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out systemProposedMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new systemProposedMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class integerFirstComponentMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public System.Numerics.BigInteger Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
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
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.29":   // integerFirstComponentMatch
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

		public integerFirstComponentMatch()
		{
			this.AssertionType = default(System.Numerics.BigInteger);
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "integerFirstComponentMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_integerFirstComponentMatch;
		}

		public new static integerFirstComponentMatch Create(Asn1F.AsnReader Reader)
		{
			integerFirstComponentMatch _Result = new integerFirstComponentMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out integerFirstComponentMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new integerFirstComponentMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class objectIdentifierFirstComponentMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public Asn1.ObjectId Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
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
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.30":   // objectIdentifierFirstComponentMatch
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

		public objectIdentifierFirstComponentMatch()
		{
			this.AssertionType = default(Asn1.ObjectId);
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "objectIdentifierFirstComponentMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_objectIdentifierFirstComponentMatch;
		}

		public new static objectIdentifierFirstComponentMatch Create(Asn1F.AsnReader Reader)
		{
			objectIdentifierFirstComponentMatch _Result = new objectIdentifierFirstComponentMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out objectIdentifierFirstComponentMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new objectIdentifierFirstComponentMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class directoryStringFirstComponentMatch : MATCHING_RULE
	{
		public directoryStringFirstComponentMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "directoryStringFirstComponentMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_directoryStringFirstComponentMatch;
		}

		public new static directoryStringFirstComponentMatch Create(Asn1F.AsnReader Reader)
		{
			directoryStringFirstComponentMatch _Result = new directoryStringFirstComponentMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directoryStringFirstComponentMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directoryStringFirstComponentMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class wordMatch : MATCHING_RULE
	{
		public wordMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "wordMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_wordMatch;
		}

		public new static wordMatch Create(Asn1F.AsnReader Reader)
		{
			wordMatch _Result = new wordMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out wordMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new wordMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class keywordMatch : MATCHING_RULE
	{
		public keywordMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "keywordMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_keywordMatch;
		}

		public new static keywordMatch Create(Asn1F.AsnReader Reader)
		{
			keywordMatch _Result = new keywordMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out keywordMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new keywordMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class generalWordMatch : MATCHING_RULE
	{
		public generalWordMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_generalWordMatch;
		}

		public new static generalWordMatch Create(Asn1F.AsnReader Reader)
		{
			generalWordMatch _Result = new generalWordMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out generalWordMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new generalWordMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sequenceMatchType : ATTRIBUTE
	{
		public sequenceMatchType()
		{
			this.Type = default(SequenceMatchType);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_cat_sequenceMatchType;
		}

		public new static sequenceMatchType Create(Asn1F.AsnReader Reader)
		{
			sequenceMatchType _Result = new sequenceMatchType();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sequenceMatchType _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sequenceMatchType();
			_Result.Read(Reader);
			return true;
		}
	}

	[Asn1.Extensible]
	public enum SequenceMatchType
	{
		sequenceExact = 0,
		sequenceDeletion = 1,
		sequenceRestrictedDeletion = 2,
		sequencePermutation = 3,
		sequencePermutationAndDeletion = 4,
		sequenceProviderDefined = 5
	}

	public partial class SequenceMatchTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public SequenceMatchType Value;

		public static SequenceMatchTypeValue Create(Asn1F.AsnReader Reader)
		{
			SequenceMatchTypeValue _Result = new SequenceMatchTypeValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<SequenceMatchType>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteEnumeration(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SequenceMatchTypeValue _Typed)) return false;
			if (this.GetType() == typeof(SequenceMatchTypeValue) && Object.GetType() != typeof(SequenceMatchTypeValue)) return Object.Equals(this);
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
				case "2.5.37.1":   // sequenceMatchType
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

	public partial class wordMatchTypes : ATTRIBUTE
	{
		public wordMatchTypes()
		{
			this.Type = default(WordMatchTypes);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_cat_wordMatchType;
		}

		public new static wordMatchTypes Create(Asn1F.AsnReader Reader)
		{
			wordMatchTypes _Result = new wordMatchTypes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out wordMatchTypes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new wordMatchTypes();
			_Result.Read(Reader);
			return true;
		}
	}

	[Asn1.Extensible]
	public enum WordMatchTypes
	{
		wordExact = 0,
		wordTruncated = 1,
		wordPhonetic = 2,
		wordProviderDefined = 3
	}

	public partial class WordMatchTypesValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public WordMatchTypes Value;

		public static WordMatchTypesValue Create(Asn1F.AsnReader Reader)
		{
			WordMatchTypesValue _Result = new WordMatchTypesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<WordMatchTypes>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteEnumeration(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is WordMatchTypesValue _Typed)) return false;
			if (this.GetType() == typeof(WordMatchTypesValue) && Object.GetType() != typeof(WordMatchTypesValue)) return Object.Equals(this);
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
				case "2.5.37.2":   // wordMatchTypes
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

	public partial class characterMatchTypes : ATTRIBUTE
	{
		public characterMatchTypes()
		{
			this.Type = default(CharacterMatchTypes);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_cat_characterMatchTypes;
		}

		public new static characterMatchTypes Create(Asn1F.AsnReader Reader)
		{
			characterMatchTypes _Result = new characterMatchTypes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out characterMatchTypes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new characterMatchTypes();
			_Result.Read(Reader);
			return true;
		}
	}

	[Asn1.Extensible]
	public enum CharacterMatchTypes
	{
		characterExact = 0,
		characterCaseIgnore = 1,
		characterMapped = 2
	}

	public partial class CharacterMatchTypesValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public CharacterMatchTypes Value;

		public static CharacterMatchTypesValue Create(Asn1F.AsnReader Reader)
		{
			CharacterMatchTypesValue _Result = new CharacterMatchTypesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<CharacterMatchTypes>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteEnumeration(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CharacterMatchTypesValue _Typed)) return false;
			if (this.GetType() == typeof(CharacterMatchTypesValue) && Object.GetType() != typeof(CharacterMatchTypesValue)) return Object.Equals(this);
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
				case "2.5.37.3":   // characterMatchTypes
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

	public partial class selectedContexts : ATTRIBUTE
	{
		public selectedContexts()
		{
			this.Type = new ContextAssertion();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_cat_selectedContexts;
		}

		public new static selectedContexts Create(Asn1F.AsnReader Reader)
		{
			selectedContexts _Result = new selectedContexts();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out selectedContexts _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new selectedContexts();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class approximateStringMatch : MATCHING_RULE
	{
		public approximateStringMatch()
		{
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_approximateStringMatch;
		}

		public new static approximateStringMatch Create(Asn1F.AsnReader Reader)
		{
			approximateStringMatch _Result = new approximateStringMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out approximateStringMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new approximateStringMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ignoreIfAbsentMatch : MATCHING_RULE
	{
		public ignoreIfAbsentMatch()
		{
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_ignoreIfAbsentMatch;
		}

		public new static ignoreIfAbsentMatch Create(Asn1F.AsnReader Reader)
		{
			ignoreIfAbsentMatch _Result = new ignoreIfAbsentMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ignoreIfAbsentMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ignoreIfAbsentMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class nullMatch : MATCHING_RULE
	{
		public nullMatch()
		{
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_nullMatch;
		}

		public new static nullMatch Create(Asn1F.AsnReader Reader)
		{
			nullMatch _Result = new nullMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nullMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nullMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ZONAL_MATCHING : Asn1.Construct
	{
		public Asn1.ObjectId[] selectBy;
		public ATTRIBUTE[] ApplicableTo;
		public bool? subtypesIncluded = true;
		public bool combinable;
		public ZonalResult? mappingResults;
		public bool? userControl = false;
		public bool? exclusive = true;
		public Asn1.ObjectId id;

		public ZONAL_MATCHING()
		{
		}

		public static ZONAL_MATCHING Create(Asn1F.AsnReader Reader)
		{
			ZONAL_MATCHING _Result = new ZONAL_MATCHING();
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
			TryReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.selectBy, out this.selectBy);
			this.ApplicableTo = ReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1));
			TryReadBoolean(Reader, this.subtypesIncluded, out this.subtypesIncluded);
			this.combinable = ReadBoolean(Reader);
			if (!(Asn1.Construct.CheckInSet(this.combinable, _DefinedValues.combinableInSet)))
				throw new Asn1F.AsnContentException("combinable out of bounds.");
			TryReadEnumeration<ZonalResult>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.mappingResults, out this.mappingResults);
			TryReadBoolean(Reader, this.userControl, out this.userControl);
			TryReadBoolean(Reader, this.exclusive, out this.exclusive);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ZONAL_MATCHING _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ZONAL_MATCHING();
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
				if (!(this.selectBy is null))
					WriteArray(Writer, this.selectBy, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				WriteArray(Writer, this.ApplicableTo, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (this.subtypesIncluded.HasValue && !this.subtypesIncluded.Value.Equals(true))
					WriteBoolean(Writer, this.subtypesIncluded.Value);
				if (!(Asn1.Construct.CheckInSet(this.combinable, _DefinedValues.combinableInSet)))
					throw new Asn1F.AsnContentException("combinable out of bounds.");
				WriteBoolean(Writer, this.combinable);
				if (this.mappingResults.HasValue)
					WriteEnumeration(Writer, this.mappingResults.Value);
				if (this.userControl.HasValue && !this.userControl.Value.Equals(false))
					WriteBoolean(Writer, this.userControl.Value);
				if (this.exclusive.HasValue && !this.exclusive.Value.Equals(true))
					WriteBoolean(Writer, this.exclusive.Value);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ZONAL_MATCHING _Typed)) return false;
			if (this.GetType() == typeof(ZONAL_MATCHING) && Object.GetType() != typeof(ZONAL_MATCHING)) return Object.Equals(this);
			if (!AreEqual(this.selectBy, _Typed.selectBy)) return false;
			if (!AreEqual(this.ApplicableTo, _Typed.ApplicableTo)) return false;
			if (!AreEqual(this.subtypesIncluded, _Typed.subtypesIncluded)) return false;
			if (!AreEqual(this.combinable, _Typed.combinable)) return false;
			if (!AreEqual(this.mappingResults, _Typed.mappingResults)) return false;
			if (!AreEqual(this.userControl, _Typed.userControl)) return false;
			if (!AreEqual(this.exclusive, _Typed.exclusive)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.selectBy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ApplicableTo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subtypesIncluded);
			_Result ^= _Result << 5 ^ CalcHashCode(this.combinable);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mappingResults);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userControl);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusive);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ZonalResult
	{
		cannot_select_mapping = 0,
		zero_mappings = 2,
		multiple_mappings = 3
	}

	public partial class zonalMatch : MATCHING_RULE
	{
		public zonalMatch()
		{
			this.uniqueMatchIndicator = new multipleMatchingLocalities();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_zonalMatch;
		}

		public new static zonalMatch Create(Asn1F.AsnReader Reader)
		{
			zonalMatch _Result = new zonalMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out zonalMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new zonalMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uriMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public string Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.13.70":   // uriMatch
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

		public uriMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "uriMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_uriMatch;
		}

		public new static uriMatch Create(Asn1F.AsnReader Reader)
		{
			uriMatch _Result = new uriMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uriMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uriMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class intEmailMatch : MATCHING_RULE
	{
		public intEmailMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new dnsString().id;
			this.ldapName = new string[] { "intEmailMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_intEmailMatch;
		}

		public new static intEmailMatch Create(Asn1F.AsnReader Reader)
		{
			intEmailMatch _Result = new intEmailMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out intEmailMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new intEmailMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class jidMatch : MATCHING_RULE
	{
		public jidMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new dnsString().id;
			this.ldapName = new string[] { "jidMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_mr_jidMatch;
		}

		public new static jidMatch Create(Asn1F.AsnReader Reader)
		{
			jidMatch _Result = new jidMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out jidMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new jidMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseExactIA5Match : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public string Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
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
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "1.3.6.1.4.1.1466.109.114.1":   // caseExactIA5Match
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

		public caseExactIA5Match()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new ia5String().id;
			this.ldapName = new string[] { "caseExactIA5Match" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lmr_caseExactIA5Match;
		}

		public new static caseExactIA5Match Create(Asn1F.AsnReader Reader)
		{
			caseExactIA5Match _Result = new caseExactIA5Match();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseExactIA5Match _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseExactIA5Match();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseIgnoreIA5Match : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public string Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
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
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "1.3.6.1.4.1.1466.109.114.2":   // caseIgnoreIA5Match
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

		public caseIgnoreIA5Match()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new ia5String().id;
			this.ldapName = new string[] { "caseIgnoreIA5Match" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lmr_caseIgnoreIA5Match;
		}

		public new static caseIgnoreIA5Match Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreIA5Match _Result = new caseIgnoreIA5Match();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreIA5Match _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreIA5Match();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseIgnoreIA5SubstringsMatch : MATCHING_RULE
	{
		public caseIgnoreIA5SubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "caseIgnoreIA5SubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lmr_caseIgnoreIA5Match;
		}

		public new static caseIgnoreIA5SubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreIA5SubstringsMatch _Result = new caseIgnoreIA5SubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreIA5SubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreIA5SubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class utmCoords : SYNTAX_NAME
	{
		public utmCoords()
		{
			this.ldapDesc = "UTM Coordinates";
			this.Type = new UtmCoordinates();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_utmCoords;
		}

		public new static utmCoords Create(Asn1F.AsnReader Reader)
		{
			utmCoords _Result = new utmCoords();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out utmCoords _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new utmCoords();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uiiForm : SYNTAX_NAME
	{
		public uiiForm()
		{
			this.ldapDesc = "UII Format";
			this.Type = new UiiFormat();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_uiiForm;
		}

		public new static uiiForm Create(Asn1F.AsnReader Reader)
		{
			uiiForm _Result = new uiiForm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uiiForm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uiiForm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class epcForm : SYNTAX_NAME
	{
		public epcForm()
		{
			this.ldapDesc = "EPC Format";
			this.Type = new EpcFormat();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_epcForm;
		}

		public new static epcForm Create(Asn1F.AsnReader Reader)
		{
			epcForm _Result = new epcForm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out epcForm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new epcForm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class countryString3c : SYNTAX_NAME
	{
		public countryString3c()
		{
			this.ldapDesc = "Country String 3 characters";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_countryString3c;
		}

		public new static countryString3c Create(Asn1F.AsnReader Reader)
		{
			countryString3c _Result = new countryString3c();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryString3c _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryString3c();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class countryString3n : SYNTAX_NAME
	{
		public countryString3n()
		{
			this.ldapDesc = "Country String 3 numeric characters";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_countryString3n;
		}

		public new static countryString3n Create(Asn1F.AsnReader Reader)
		{
			countryString3n _Result = new countryString3n();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryString3n _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryString3n();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class intEmailString : SYNTAX_NAME
	{
		public intEmailString()
		{
			this.ldapDesc = "Internationalized Email";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_intEmailString;
		}

		public new static intEmailString Create(Asn1F.AsnReader Reader)
		{
			intEmailString _Result = new intEmailString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out intEmailString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new intEmailString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class jidString : SYNTAX_NAME
	{
		public jidString()
		{
			this.ldapDesc = "Jabber identifier";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_jidString;
		}

		public new static jidString Create(Asn1F.AsnReader Reader)
		{
			jidString _Result = new jidString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out jidString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new jidString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class protInfo : SYNTAX_NAME
	{
		public protInfo()
		{
			this.ldapDesc = "Protocol information";
			this.Type = new ProtocolInformation();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_protInfo;
		}

		public new static protInfo Create(Asn1F.AsnReader Reader)
		{
			protInfo _Result = new protInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out protInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new protInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class uUIDPAIR : SYNTAX_NAME
	{
		public uUIDPAIR()
		{
			this.ldapDesc = "Universal unique identifier pair";
			this.Type = new UUIDPair();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_uUIDPAIR;
		}

		public new static uUIDPAIR Create(Asn1F.AsnReader Reader)
		{
			uUIDPAIR _Result = new uUIDPAIR();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out uUIDPAIR _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new uUIDPAIR();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class octetSubstringAssertion : SYNTAX_NAME
	{
		public octetSubstringAssertion()
		{
			this.ldapDesc = "Octet string substring assertion";
			this.Type = default(OctetSubstringAssertionChoice[]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_asx_octetSubstringAssertion;
		}

		public new static octetSubstringAssertion Create(Asn1F.AsnReader Reader)
		{
			octetSubstringAssertion _Result = new octetSubstringAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out octetSubstringAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new octetSubstringAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeTypeDescription : SYNTAX_NAME
	{
		public attributeTypeDescription()
		{
			this.ldapDesc = "Attribute Type Description";
			this.Type = new AttributeTypeDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_attributeTypeDescription;
		}

		public new static attributeTypeDescription Create(Asn1F.AsnReader Reader)
		{
			attributeTypeDescription _Result = new attributeTypeDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeTypeDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeTypeDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class bitString : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
		{
			public byte[] Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBitString(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBitString(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.6":   // bitString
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

		public bitString()
		{
			this.ldapDesc = "Bit String";
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_bitString;
		}

		public new static bitString Create(Asn1F.AsnReader Reader)
		{
			bitString _Result = new bitString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out bitString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new bitString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class boolean : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
		{
			public bool Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBoolean(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBoolean(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.7":   // boolean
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

		public boolean()
		{
			this.ldapDesc = "Boolean";
			this.Type = default(bool);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_boolean;
		}

		public new static boolean Create(Asn1F.AsnReader Reader)
		{
			boolean _Result = new boolean();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out boolean _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new boolean();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class countryString : SYNTAX_NAME
	{
		public countryString()
		{
			this.ldapDesc = "Country String";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_countryString;
		}

		public new static countryString Create(Asn1F.AsnReader Reader)
		{
			countryString _Result = new countryString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dn : SYNTAX_NAME
	{
		public dn()
		{
			this.ldapDesc = "DN";
			this.Type = default(Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_dn;
		}

		public new static dn Create(Asn1F.AsnReader Reader)
		{
			dn _Result = new dn();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dn _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dn();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class deliveryMethod : SYNTAX_NAME
	{
		public deliveryMethod()
		{
			this.ldapDesc = "Delevery Method";
			this.Type = default(PreferredDeliveryMethodEnum[]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_deliveryMethod;
		}

		public new static deliveryMethod Create(Asn1F.AsnReader Reader)
		{
			deliveryMethod _Result = new deliveryMethod();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out deliveryMethod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new deliveryMethod();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dITContentRuleDescription : SYNTAX_NAME
	{
		public dITContentRuleDescription()
		{
			this.ldapDesc = "DIT Content Rule Description";
			this.Type = new DITContentRuleDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_dITContentRuleDescription;
		}

		public new static dITContentRuleDescription Create(Asn1F.AsnReader Reader)
		{
			dITContentRuleDescription _Result = new dITContentRuleDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dITContentRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dITContentRuleDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dITStructureRuleDescription : SYNTAX_NAME
	{
		public dITStructureRuleDescription()
		{
			this.ldapDesc = "DIT StructureRule Description";
			this.Type = new DITStructureRuleDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_dITStructureRuleDescription;
		}

		public new static dITStructureRuleDescription Create(Asn1F.AsnReader Reader)
		{
			dITStructureRuleDescription _Result = new dITStructureRuleDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dITStructureRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dITStructureRuleDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class enhancedGuide : SYNTAX_NAME
	{
		public enhancedGuide()
		{
			this.ldapDesc = "Enhanced Guide";
			this.Type = new EnhancedGuide();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_enhancedGuide;
		}

		public new static enhancedGuide Create(Asn1F.AsnReader Reader)
		{
			enhancedGuide _Result = new enhancedGuide();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out enhancedGuide _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new enhancedGuide();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class facsimileTelephoneNr : SYNTAX_NAME
	{
		public facsimileTelephoneNr()
		{
			this.ldapDesc = "Facsimile Telephone Number";
			this.Type = new FacsimileTelephoneNumber();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_facsimileTelephoneNr;
		}

		public new static facsimileTelephoneNr Create(Asn1F.AsnReader Reader)
		{
			facsimileTelephoneNr _Result = new facsimileTelephoneNr();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out facsimileTelephoneNr _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new facsimileTelephoneNr();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class fax : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
					case "1.3.6.1.4.1.1466.115.121.1.23":   // fax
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

		public fax()
		{
			this.ldapDesc = "Fax";
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_fax;
		}

		public new static fax Create(Asn1F.AsnReader Reader)
		{
			fax _Result = new fax();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out fax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new fax();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class generalizedTime : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
		{
			public System.DateTimeOffset Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.24":   // generalizedTime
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

		public generalizedTime()
		{
			this.ldapDesc = "Generalized Time";
			this.Type = default(System.DateTimeOffset);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_generalizedTime;
		}

		public new static generalizedTime Create(Asn1F.AsnReader Reader)
		{
			generalizedTime _Result = new generalizedTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out generalizedTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new generalizedTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class guide : SYNTAX_NAME
	{
		public guide()
		{
			this.ldapDesc = "Guide";
			this.Type = new Guide();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_guide;
		}

		public new static guide Create(Asn1F.AsnReader Reader)
		{
			guide _Result = new guide();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out guide _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new guide();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ia5String : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
					case "1.3.6.1.4.1.1466.115.121.1.26":   // ia5String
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

		public ia5String()
		{
			this.ldapDesc = "IA5 String";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_ia5String;
		}

		public new static ia5String Create(Asn1F.AsnReader Reader)
		{
			ia5String _Result = new ia5String();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ia5String _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ia5String();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class jpeg : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
					case "1.3.6.1.4.1.1466.115.121.1.28":   // jpeg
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

		public jpeg()
		{
			this.ldapDesc = "JPEG";
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_jpeg;
		}

		public new static jpeg Create(Asn1F.AsnReader Reader)
		{
			jpeg _Result = new jpeg();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out jpeg _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new jpeg();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class matchingRuleDescription : SYNTAX_NAME
	{
		public matchingRuleDescription()
		{
			this.ldapDesc = "Matching Rule Description";
			this.Type = new MatchingRuleDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_matchingRuleDescription;
		}

		public new static matchingRuleDescription Create(Asn1F.AsnReader Reader)
		{
			matchingRuleDescription _Result = new matchingRuleDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out matchingRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new matchingRuleDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class matchingRuleUseDescription : SYNTAX_NAME
	{
		public matchingRuleUseDescription()
		{
			this.ldapDesc = "Matching Rule Use Description";
			this.Type = new MatchingRuleUseDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_matchingRuleUseDescription;
		}

		public new static matchingRuleUseDescription Create(Asn1F.AsnReader Reader)
		{
			matchingRuleUseDescription _Result = new matchingRuleUseDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out matchingRuleUseDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new matchingRuleUseDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class nameAndOptionalUID : SYNTAX_NAME
	{
		public nameAndOptionalUID()
		{
			this.ldapDesc = "Name And Optional UID";
			this.Type = new NameAndOptionalUID();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_nameAndOptionalUID;
		}

		public new static nameAndOptionalUID Create(Asn1F.AsnReader Reader)
		{
			nameAndOptionalUID _Result = new nameAndOptionalUID();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nameAndOptionalUID _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nameAndOptionalUID();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class nameFormDescription : SYNTAX_NAME
	{
		public nameFormDescription()
		{
			this.ldapDesc = "Name Form Description";
			this.Type = new NameFormDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_nameFormDescription;
		}

		public new static nameFormDescription Create(Asn1F.AsnReader Reader)
		{
			nameFormDescription _Result = new nameFormDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nameFormDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nameFormDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class numericString : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.NumericString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.NumericString);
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
					case "1.3.6.1.4.1.1466.115.121.1.36":   // numericString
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

		public numericString()
		{
			this.ldapDesc = "Numeric String";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_numericString;
		}

		public new static numericString Create(Asn1F.AsnReader Reader)
		{
			numericString _Result = new numericString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out numericString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new numericString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class objectClassDescription : SYNTAX_NAME
	{
		public objectClassDescription()
		{
			this.ldapDesc = "Object Class Description";
			this.Type = new ObjectClassDescription();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_objectClassDescription;
		}

		public new static objectClassDescription Create(Asn1F.AsnReader Reader)
		{
			objectClassDescription _Result = new objectClassDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out objectClassDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new objectClassDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class otherMailbox : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
					case "1.3.6.1.4.1.1466.115.121.1.39":   // otherMailbox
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

		public otherMailbox()
		{
			this.ldapDesc = "Other Mailbox";
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_otherMailbox;
		}

		public new static otherMailbox Create(Asn1F.AsnReader Reader)
		{
			otherMailbox _Result = new otherMailbox();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out otherMailbox _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new otherMailbox();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class postalAddr : SYNTAX_NAME
	{
		public postalAddr()
		{
			this.ldapDesc = "Postal Address";
			this.Type = default(UnboundedDirectoryString[]);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_postalAddr;
		}

		public new static postalAddr Create(Asn1F.AsnReader Reader)
		{
			postalAddr _Result = new postalAddr();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out postalAddr _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new postalAddr();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class presentationAddr : SYNTAX_NAME
	{
		public presentationAddr()
		{
			this.ldapDesc = "Presentation Address";
			this.Type = new PresentationAddress();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_presentationAddr;
		}

		public new static presentationAddr Create(Asn1F.AsnReader Reader)
		{
			presentationAddr _Result = new presentationAddr();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out presentationAddr _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new presentationAddr();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class printableString : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
					case "1.3.6.1.4.1.1466.115.121.1.44":   // printableString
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

		public printableString()
		{
			this.ldapDesc = "Printable String";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_printableString;
		}

		public new static printableString Create(Asn1F.AsnReader Reader)
		{
			printableString _Result = new printableString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out printableString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new printableString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subtreeSpec : SYNTAX_NAME
	{
		public subtreeSpec()
		{
			this.ldapDesc = "SubtreeSpecification";
			this.Type = new SubtreeSpecification();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_subtreeSpec;
		}

		public new static subtreeSpec Create(Asn1F.AsnReader Reader)
		{
			subtreeSpec _Result = new subtreeSpec();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subtreeSpec _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subtreeSpec();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class telephoneNr : SYNTAX_NAME
	{
		public telephoneNr()
		{
			this.ldapDesc = "Telephone Number";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_telephoneNr;
		}

		public new static telephoneNr Create(Asn1F.AsnReader Reader)
		{
			telephoneNr _Result = new telephoneNr();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out telephoneNr _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new telephoneNr();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class telexNr : SYNTAX_NAME
	{
		public telexNr()
		{
			this.ldapDesc = "Telex Number";
			this.Type = new TelexNumber();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_telexNr;
		}

		public new static telexNr Create(Asn1F.AsnReader Reader)
		{
			telexNr _Result = new telexNr();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out telexNr _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new telexNr();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class utcTime : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
		{
			public System.DateTimeOffset Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadUtcTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteUtcTime(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.53":   // utcTime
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

		public utcTime()
		{
			this.ldapDesc = "UTC Time";
			this.Type = default(System.DateTimeOffset);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_utcTime;
		}

		public new static utcTime Create(Asn1F.AsnReader Reader)
		{
			utcTime _Result = new utcTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out utcTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new utcTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapSyntaxDescription : SYNTAX_NAME
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type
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
					case "1.3.6.1.4.1.1466.115.121.1.54":   // ldapSyntaxDescription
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

		public ldapSyntaxDescription()
		{
			this.ldapDesc = "LDAP Syntax Description";
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_lsx_ldapSyntaxDescription;
		}

		public new static ldapSyntaxDescription Create(Asn1F.AsnReader Reader)
		{
			ldapSyntaxDescription _Result = new ldapSyntaxDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapSyntaxDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapSyntaxDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class languageContext : CONTEXT
	{
		public languageContext()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_avc_language;
		}

		public new static languageContext Create(Asn1F.AsnReader Reader)
		{
			languageContext _Result = new languageContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out languageContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new languageContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class LanguageContextSyntaxValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.CONTEXT_Type
	{
		public string Value;

		public static LanguageContextSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			LanguageContextSyntaxValue _Result = new LanguageContextSyntaxValue();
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
			if (!(Object is LanguageContextSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(LanguageContextSyntaxValue) && Object.GetType() != typeof(LanguageContextSyntaxValue)) return Object.Equals(this);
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
				case "2.5.31.0":   // languageContext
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

	public partial class temporalContext : CONTEXT
	{
		public temporalContext()
		{
			this.Type = new TimeSpecification();
			this.Assertion = new TimeAssertion();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_avc_temporal;
		}

		public new static temporalContext Create(Asn1F.AsnReader Reader)
		{
			temporalContext _Result = new temporalContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out temporalContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new temporalContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TimeAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.CONTEXT_Assertion
	{
		public partial class betweenSeq : Asn1.Construct
		{
			public System.DateTimeOffset startTime;
			public System.DateTimeOffset? endTime;
			public bool? entirely = false;

			public static betweenSeq Create(Asn1F.AsnReader Reader)
			{
				betweenSeq _Result = new betweenSeq();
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
				this.startTime = ReadGeneralizedTimeExplicit(Reader, 0);
				TryReadGeneralizedTimeExplicit(Reader, 1, this.endTime, out this.endTime);
				TryReadBoolean(Reader, this.entirely, out this.entirely);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out betweenSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new betweenSeq();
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
					WriteGeneralizedTimeExplicit(Writer, 0, this.startTime);
					if (this.endTime.HasValue)
						WriteGeneralizedTimeExplicit(Writer, 1, this.endTime.Value);
					if (this.entirely.HasValue && !this.entirely.Value.Equals(false))
						WriteBoolean(Writer, this.entirely.Value);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is betweenSeq _Typed)) return false;
				if (this.GetType() == typeof(betweenSeq) && Object.GetType() != typeof(betweenSeq)) return Object.Equals(this);
				if (!AreEqual(this.startTime, _Typed.startTime)) return false;
				if (!AreEqual(this.endTime, _Typed.endTime)) return false;
				if (!AreEqual(this.entirely, _Typed.entirely)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.startTime);
				_Result ^= _Result << 5 ^ CalcHashCode(this.endTime);
				_Result ^= _Result << 5 ^ CalcHashCode(this.entirely);
				return _Result;
			}
		}

		public enum _Options
		{
			now,
			at,
			between
		}

		public _Options _choice;
		public object now;
		public System.DateTimeOffset? at;
		public betweenSeq between;

		public static TimeAssertion Create(Asn1F.AsnReader Reader)
		{
			TimeAssertion _Result = new TimeAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.now = ReadNull(Reader);
					this._choice = _Options.now;
					break;

				case 24: // GeneralizedTime
				case 56: // GeneralizedTime, constructed
					this.at = ReadGeneralizedTime(Reader);
					this._choice = _Options.at;
					break;

				case 48: // SequenceOf, constructed
					this.between = betweenSeq.Create(Reader);
					this._choice = _Options.between;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TimeAssertion _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 24:
				case 48:
				case 56:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new TimeAssertion();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.now:
					WriteNull(Writer);
					break;

				case _Options.at:
					if (this.at.HasValue)
						WriteGeneralizedTime(Writer, this.at.Value);
					break;

				case _Options.between:
					if (!(this.between is null))
						this.between.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TimeAssertion _Typed)) return false;
			if (this.GetType() == typeof(TimeAssertion) && Object.GetType() != typeof(TimeAssertion)) return Object.Equals(this);
			if (!AreEqual(this.now, _Typed.now)) return false;
			if (!AreEqual(this.at, _Typed.at)) return false;
			if (!AreEqual(this.between, _Typed.between)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.now);
			_Result ^= _Result << 5 ^ CalcHashCode(this.at);
			_Result ^= _Result << 5 ^ CalcHashCode(this.between);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.31.1":   // temporalContext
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

	public partial class localeContext : CONTEXT
	{
		public localeContext()
		{
			this.Type = new LocaleContextSyntax();
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_avc_locale;
		}

		public new static localeContext Create(Asn1F.AsnReader Reader)
		{
			localeContext _Result = new localeContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out localeContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new localeContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class LocaleContextSyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.CONTEXT_Type
	{
		public enum _Options
		{
			localeID1,
			localeID2
		}

		public _Options _choice;
		public Asn1.ObjectId localeID1;
		public UnboundedDirectoryString localeID2;

		public static LocaleContextSyntax Create(Asn1F.AsnReader Reader)
		{
			LocaleContextSyntax _Result = new LocaleContextSyntax();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 6: // ObjectIdentifier
					this.localeID1 = ReadObjectId(Reader);
					this._choice = _Options.localeID1;
					break;

				case 12: // UTF8String
				case 19: // PrintableString
				case 20: // TeletexString
				case 28: // UniversalString
				case 30: // BMPString
				case 44: // UTF8String, constructed
				case 51: // PrintableString, constructed
				case 52: // TeletexString, constructed
				case 60: // UniversalString, constructed
				case 62: // BMPString, constructed
					this.localeID2 = UnboundedDirectoryString.Create(Reader);
					this._choice = _Options.localeID2;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LocaleContextSyntax _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 6:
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

			_Result = new LocaleContextSyntax();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.localeID1:
					if (!(this.localeID1 is null))
						WriteObjectId(Writer, this.localeID1);
					break;

				case _Options.localeID2:
					if (!(this.localeID2 is null))
						this.localeID2.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LocaleContextSyntax _Typed)) return false;
			if (this.GetType() == typeof(LocaleContextSyntax) && Object.GetType() != typeof(LocaleContextSyntax)) return Object.Equals(this);
			if (!AreEqual(this.localeID1, _Typed.localeID1)) return false;
			if (!AreEqual(this.localeID2, _Typed.localeID2)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.localeID1);
			_Result ^= _Result << 5 ^ CalcHashCode(this.localeID2);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.31.2":   // localeContext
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

	public partial class ldapAttributeOptionContext : CONTEXT
	{
		public ldapAttributeOptionContext()
		{
			this.Type = default(string[]);
			this.Assertion = default(string[]);
			this.absentMatch = false;
			this.id = Waher.Security.PKCS.Certificates.SelectedAttributeTypes._DefinedValues.id_avc_ldapAttributeOption;
		}

		public new static ldapAttributeOptionContext Create(Asn1F.AsnReader Reader)
		{
			ldapAttributeOptionContext _Result = new ldapAttributeOptionContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapAttributeOptionContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapAttributeOptionContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeOptionListValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.CONTEXT_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ICONTEXT_Assertion
	{
		public string[] Value;

		public static AttributeOptionListValue Create(Asn1F.AsnReader Reader)
		{
			AttributeOptionListValue _Result = new AttributeOptionListValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeOptionListValue _Typed)) return false;
			if (this.GetType() == typeof(AttributeOptionListValue) && Object.GetType() != typeof(AttributeOptionListValue)) return Object.Equals(this);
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
				case "2.5.31.5":   // ldapAttributeOptionContext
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
