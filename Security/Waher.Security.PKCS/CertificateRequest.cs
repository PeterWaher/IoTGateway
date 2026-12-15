using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using Waher.Content.Asn1;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.CertificateExtensions;
using Waher.Security.PKCS.Certificates.PKCS_10;
using Waher.Security.PKCS.Certificates.PKCS_9;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.PKCS
{
	/// <summary>
	/// Contains information about a Certificate Signing Request (CSR).
	/// </summary>
	/// <remarks>
	/// The request is built in accordance with PKCS #10 (RFC 2986), using the encoding
	/// rules of the Internet X.509 certificate profile (RFC 5280): Directory strings are
	/// encoded as PrintableString or UTF8String, attribute values are checked against
	/// their syntax and upper bounds, the relative distinguished names of the subject are
	/// ordered from the most general to the most specific, and subject alternative names
	/// are encoded using the type of name they represent.
	/// </remarks>
	public class CertificateRequest
	{
		// Upper bounds, as defined by the ASN.1 modules of RFC 5280, X.520 and PKCS #9.

		private static readonly int ubName = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_name;
		private static readonly int ubCommonName = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_common_name;
		private static readonly int ubLocalityName = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_locality_name;
		private static readonly int ubStateName = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_state_name;
		private static readonly int ubOrganizationName = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_organization_name;
		private static readonly int ubOrganizationalUnitName = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_organizational_unit_name;
		private static readonly int ubTitle = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_title;
		private static readonly int ubSerialNumber = (int)Certificates.PKIX1Explicit88._DefinedValues.ub_serial_number;
		private static readonly int ubTelephoneNumber = (int)Certificates.UpperBounds._DefinedValues.ub_telephone_number;
		private static readonly int ubEMailAddress = (int)Certificates.PKCS_9._DefinedValues.pkcs_9_ub_emailAddress;
		private static readonly string[] lineBreaks = new string[] { "\r\n", "\n", "\r" };

		private readonly ISignatureAlgorithm signatureAlgorithm;
		private string commonName = null;                   // 2.5.4.3		CN
		private string surname = null;                      // 2.5.4.4
		private string serialNumber = null;                 // 2.5.4.5
		private string country = null;                      // 2.5.4.6		C
		private string locality = null;                     // 2.5.4.7		L
		private string stateOrProvince = null;              // 2.5.4.8		ST
		private string streetAddress = null;                // 2.5.4.9
		private string organization = null;                 // 2.5.4.10		O
		private string organizationalUnit = null;           // 2.5.4.11		OU
		private string title = null;                        // 2.5.4.12
		private string description = null;                  // 2.5.4.13
		private string postalAddress = null;                // 2.5.4.16
		private string postalCode = null;                   // 2.5.4.17
		private string postOfficeBox = null;                // 2.5.4.18
		private string physicalDeliveryOfficeName = null;   // 2.5.4.19
		private string telephoneNumber = null;              // 2.5.4.20
		private string registeredAddress = null;            // 2.5.4.26
		private string presentationAddress = null;          // 2.5.4.29
		private string name = null;                         // 2.5.4.41
		private string givenName = null;                    // 2.5.4.42
		private string initials = null;                     // 2.5.4.43
		private string dnQualifier = null;                  // 2.5.4.46
		private string distinguishedName = null;            // 2.5.4.49
		private string houseIdentifier = null;              // 2.5.4.51
		private string[] subjectAlternativeNames = null;    // 2.5.29.17
		private string emailAddress = null;                 // 1.2.840.113549.1.9.1

		/// <summary>
		/// Contains information about a Certificate Signing Request (CSR).
		/// </summary>
		/// <param name="SignatureAlgorithm">Signature algorithm.</param>
		public CertificateRequest(ISignatureAlgorithm SignatureAlgorithm)
		{
			this.signatureAlgorithm = SignatureAlgorithm;
		}

		/// <summary>
		/// Contains information about a Certificate Signing Request (CSR), signed using a key.
		/// The signature algorithm best supporting the key is selected automatically. (See
		/// <see cref="SignatureAlgorithms.SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.)
		/// RSA keys use RSA with SHA-256, and elliptic curve keys use ECDSA on their named
		/// curve, if the curve is implemented by a library in the inventory of types, such as
		/// Waher.Security.EllipticCurves.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <exception cref="ArgumentNullException">If <paramref name="Key"/> is null.</exception>
		/// <exception cref="NotSupportedException">If no signature algorithm supports the key.</exception>
		/// <exception cref="CryptographicException">If the private key cannot be exported
		/// from the key, when required by the algorithm selected.</exception>
		public CertificateRequest(AsymmetricAlgorithm Key)
			: this(SignatureAlgorithms.SignatureAlgorithm.CreateFromKey(Key))
		{
		}

		/// <summary>
		/// Signature algorithm.
		/// </summary>
		public ISignatureAlgorithm SignatureAlgorithm => this.signatureAlgorithm;

		/// <summary>
		/// Common Name (OID 2.5.4.3), at most 64 characters.
		/// </summary>
		public string CommonName
		{
			get => this.commonName;
			set => this.commonName = value;
		}

		/// <summary>
		/// Surname (OID 2.5.4.4)
		/// </summary>
		public string Surname
		{
			get => this.surname;
			set => this.surname = value;
		}

		/// <summary>
		/// Serial Number (OID 2.5.4.5), at most 64 characters. Encoded as a
		/// PrintableString, i.e. it can only contain the letters A-Z and a-z, digits,
		/// spaces and the characters ' ( ) + , - . / : = ?
		/// </summary>
		public string SerialNumber
		{
			get => this.serialNumber;
			set => this.serialNumber = value;
		}

		/// <summary>
		/// Country Name (OID 2.5.4.6), as a two-letter ISO 3166-1 alpha-2 country code.
		/// </summary>
		public string Country
		{
			get => this.country;
			set => this.country = value;
		}

		/// <summary>
		/// Locality Name (OID 2.5.4.7), at most 128 characters.
		/// </summary>
		public string Locality
		{
			get => this.locality;
			set => this.locality = value;
		}

		/// <summary>
		/// State or Province Name (OID 2.5.4.8), at most 128 characters.
		/// </summary>
		public string StateOrProvince
		{
			get => this.stateOrProvince;
			set => this.stateOrProvince = value;
		}

		/// <summary>
		/// Street Address (OID 2.5.4.9)
		/// </summary>
		public string StreetAddress
		{
			get => this.streetAddress;
			set => this.streetAddress = value;
		}

		/// <summary>
		/// Organization Name (OID 2.5.4.10), at most 64 characters.
		/// </summary>
		public string Organization
		{
			get => this.organization;
			set => this.organization = value;
		}

		/// <summary>
		/// Organizational Unit Name (OID 2.5.4.11), at most 64 characters.
		/// </summary>
		public string OrganizationalUnit
		{
			get => this.organizationalUnit;
			set => this.organizationalUnit = value;
		}

		/// <summary>
		/// Title (OID 2.5.4.12), at most 64 characters.
		/// </summary>
		public string Title
		{
			get => this.title;
			set => this.title = value;
		}

		/// <summary>
		/// Description (OID 2.5.4.13)
		/// </summary>
		public string Description
		{
			get => this.description;
			set => this.description = value;
		}

		/// <summary>
		/// Postal Address (OID 2.5.4.16). Lines are separated by line breaks, and are
		/// encoded as separate strings.
		/// </summary>
		public string PostalAddress
		{
			get => this.postalAddress;
			set => this.postalAddress = value;
		}

		/// <summary>
		/// Postal Code (OID 2.5.4.17)
		/// </summary>
		public string PostalCode
		{
			get => this.postalCode;
			set => this.postalCode = value;
		}

		/// <summary>
		/// Post Office Box (OID 2.5.4.18)
		/// </summary>
		public string PostOfficeBox
		{
			get => this.postOfficeBox;
			set => this.postOfficeBox = value;
		}

		/// <summary>
		/// Physical Delivery Office Name (OID 2.5.4.19)
		/// </summary>
		public string PhysicalDeliveryOfficeName
		{
			get => this.physicalDeliveryOfficeName;
			set => this.physicalDeliveryOfficeName = value;
		}

		/// <summary>
		/// Telephone number (OID 2.5.4.20), at most 32 characters. Encoded as a
		/// PrintableString, preferably in international format (ITU-T E.123), for
		/// example +46 8 123 456 78.
		/// </summary>
		public string TelephoneNumber
		{
			get => this.telephoneNumber;
			set => this.telephoneNumber = value;
		}

		/// <summary>
		/// Registered Address (OID 2.5.4.26). Lines are separated by line breaks, and
		/// are encoded as separate strings.
		/// </summary>
		public string RegisteredAddress
		{
			get => this.registeredAddress;
			set => this.registeredAddress = value;
		}

		/// <summary>
		/// Presentation Address (OID 2.5.4.29)
		/// </summary>
		[Obsolete("Presentation addresses are OSI addresses, and cannot be represented as strings. The property is not included in certificate requests.")]
		public string PresentationAddress
		{
			get => this.presentationAddress;
			set => this.presentationAddress = value;
		}

		/// <summary>
		/// Name (OID 2.5.4.41)
		/// </summary>
		public string Name
		{
			get => this.name;
			set => this.name = value;
		}

		/// <summary>
		/// Given Name (OID 2.5.4.42)
		/// </summary>
		public string GivenName
		{
			get => this.givenName;
			set => this.givenName = value;
		}

		/// <summary>
		/// Initials (OID 2.5.4.43)
		/// </summary>
		public string Initials
		{
			get => this.initials;
			set => this.initials = value;
		}

		/// <summary>
		/// Distinguished Name Qualifier (OID 2.5.4.46), used to disambiguate subjects
		/// with the same name. Encoded as a PrintableString, i.e. it can only contain
		/// the letters A-Z and a-z, digits, spaces and the characters ' ( ) + , - . / : = ?
		/// </summary>
		public string DnQualifier
		{
			get => this.dnQualifier;
			set => this.dnQualifier = value;
		}

		/// <summary>
		/// Distinguished name (OID 2.5.4.49)
		/// </summary>
		[Obsolete("The value of the distinguishedName attribute is a distinguished name, and not a string. The property is not included in certificate requests. Use DnQualifier to disambiguate subjects with the same name.")]
		public string DistinguishedName
		{
			get => this.distinguishedName;
			set => this.distinguishedName = value;
		}

		/// <summary>
		/// House identifier (OID 2.5.4.51)
		/// </summary>
		public string HouseIdentifier
		{
			get => this.houseIdentifier;
			set => this.houseIdentifier = value;
		}

		/// <summary>
		/// Subject Alternative Names (OID 2.5.29.17), requested using an extension
		/// request. Each name is encoded in accordance with its form (RFC 5280, §4.2.1.6):
		/// IPv4 and IPv6 addresses as IP addresses, names containing a colon as URIs,
		/// names containing an @ character as e-mail addresses, and other names as domain
		/// names. Internationalized domain names are converted to their ASCII form, and
		/// domain names can have a wildcard (*) as their left-most label.
		/// </summary>
		/// <remarks>
		/// If the subject is empty, the extension is marked as critical (RFC 5280,
		/// §4.2.1.6).
		/// </remarks>
		public string[] SubjectAlternativeNames
		{
			get => this.subjectAlternativeNames;
			set => this.subjectAlternativeNames = value;
		}

		/// <summary>
		/// e-Mail Address (OID 1.2.840.113549.1.9.1), at most 255 characters.
		/// </summary>
		/// <remarks>
		/// The address is included in the subject, for compatibility with legacy
		/// implementations. Certificates identifying subjects by e-mail address must
		/// contain the address as a subject alternative name (RFC 5280, §4.1.2.6). Add
		/// the address to <see cref="SubjectAlternativeNames"/> to request this. Note
		/// that some certificate authorities, such as Let's Encrypt, reject requests
		/// containing e-mail addresses as subject alternative names.
		/// </remarks>
		public string EMailAddress
		{
			get => this.emailAddress;
			set => this.emailAddress = value;
		}

		/// <summary>
		/// Building a Certificate Signing Request (CSR) in accordance with RFC 2986
		/// </summary>
		/// <returns>CSR</returns>
		/// <exception cref="ArgumentException">If a property has a value that cannot be
		/// encoded in accordance with the syntax of the corresponding attribute.</exception>
		/// <exception cref="NotSupportedException">If the signature algorithm cannot create
		/// signatures for Public Key Infrastructure (PKI), such as keys used for key agreement
		/// only.</exception>
		public byte[] BuildCSR()
		{
			if (this.signatureAlgorithm.HashAlgorithmOID is null)
			{
				throw new NotSupportedException("The signature algorithm (" + this.signatureAlgorithm.GetType().FullName +
					") cannot sign certificate requests.");
			}

			Certificates.UsefulDefinitions.Name Subject = this.GetSubject();
			CertificationRequestInfo Info = new CertificationRequestInfo()
			{
				version = CertificationRequestInfo.versionEnum.v1,
				subject = Subject,
				subjectPKInfo = this.GetSubjectPublicKeyInfo(),
				attributes = this.GetAttributes(Subject.rdnSequence.Length == 0)
			};

			CertificationRequest Request = new CertificationRequest()
			{
				certificationRequestInfo = Info,
				signatureAlgorithm = GetAlgorithmIdentifier(this.signatureAlgorithm.HashAlgorithmOID,
					this.signatureAlgorithm.ExportHashAlgorithmParameters),
				signature = this.signatureAlgorithm.SignPki(Encode(Info))
			};

			return Encode(Request);
		}

		private static byte[] Encode(Construct Object)
		{
			AsnWriter Writer = new AsnWriter(AsnEncodingRules.DER);
			Object.Write(Writer);

			return Writer.Encode();
		}

		#region Subject

		private Certificates.UsefulDefinitions.Name GetSubject()
		{
			List<AttributeTypeAndValue[]> RelativeNames = new List<AttributeTypeAndValue[]>();

			// Relative distinguished names are ordered from the most general to the most
			// specific, i.e. from the root to the leaf (X.501).

			if (!string.IsNullOrEmpty(this.country))
			{
				string Country = this.country.ToUpperInvariant();

				if (Country.Length != 2 ||
					Country[0] < 'A' || Country[0] > 'Z' ||
					Country[1] < 'A' || Country[1] > 'Z')
				{
					throw new ArgumentException("Country must be a two-letter country code (ISO 3166-1 alpha-2).",
						nameof(this.Country));
				}

				Add(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_countryName,
					new CountryNameValue()
					{
						Value = Country
					});
			}

			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_stateOrProvinceName,
				this.stateOrProvince, nameof(this.StateOrProvince), ubStateName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_localityName,
				this.locality, nameof(this.Locality), ubLocalityName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_postalCode,
				this.postalCode, nameof(this.PostalCode), int.MaxValue);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_streetAddress,
				this.streetAddress, nameof(this.StreetAddress), int.MaxValue);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_houseIdentifier,
				this.houseIdentifier, nameof(this.HouseIdentifier), int.MaxValue);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_postOfficeBox,
				this.postOfficeBox, nameof(this.PostOfficeBox), int.MaxValue);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_physicalDeliveryOfficeName,
				this.physicalDeliveryOfficeName, nameof(this.PhysicalDeliveryOfficeName), int.MaxValue);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_organizationName,
				this.organization, nameof(this.Organization), ubOrganizationName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_organizationalUnitName,
				this.organizationalUnit, nameof(this.OrganizationalUnit), ubOrganizationalUnitName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_title,
				this.title, nameof(this.Title), ubTitle);
			AddDirectoryString(RelativeNames, Certificates.UsefulDefinitions._DefinedValues.id_at_commonName,
				this.commonName, nameof(this.CommonName), ubCommonName);
			AddDirectoryString(RelativeNames, Certificates.UsefulDefinitions._DefinedValues.id_at_name,
				this.name, nameof(this.Name), ubName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_surname,
				this.surname, nameof(this.Surname), ubName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_givenName,
				this.givenName, nameof(this.GivenName), ubName);
			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_initials,
				this.initials, nameof(this.Initials), ubName);

			if (!string.IsNullOrEmpty(this.serialNumber))
			{
				CheckPrintableString(this.serialNumber, nameof(this.SerialNumber), ubSerialNumber);

				Add(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_serialNumber,
					new serialNumber.TypeValue()
					{
						Value = this.serialNumber
					});
			}

			if (!string.IsNullOrEmpty(this.dnQualifier))
			{
				CheckPrintableString(this.dnQualifier, nameof(this.DnQualifier), int.MaxValue);

				Add(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_dnQualifier,
					new dnQualifier.TypeValue()
					{
						Value = this.dnQualifier
					});
			}

			AddDirectoryString(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_description,
				this.description, nameof(this.Description), int.MaxValue);

			if (!string.IsNullOrEmpty(this.telephoneNumber))
			{
				CheckPrintableString(this.telephoneNumber, nameof(this.TelephoneNumber), ubTelephoneNumber);

				Add(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_telephoneNumber,
					new TelephoneNumberValue()
					{
						Value = this.telephoneNumber
					});
			}

			AddPostalAddress(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_postalAddress,
				this.postalAddress, nameof(this.PostalAddress));
			AddPostalAddress(RelativeNames, Certificates.SelectedAttributeTypes._DefinedValues.id_at_registeredAddress,
				this.registeredAddress, nameof(this.RegisteredAddress));

			if (!string.IsNullOrEmpty(this.emailAddress))
			{
				if (!TryGetMailbox(this.emailAddress, out string Mailbox))
				{
					throw new ArgumentException("Invalid e-mail address: " + this.emailAddress,
						nameof(this.EMailAddress));
				}

				CheckLength(Mailbox, nameof(this.EMailAddress), ubEMailAddress);

				Add(RelativeNames, Certificates.PKCS_9._DefinedValues.pkcs_9_at_emailAddress,
					new emailAddress.TypeValue()
					{
						Value = Mailbox
					});
			}

			return new Certificates.UsefulDefinitions.Name()
			{
				_choice = Certificates.UsefulDefinitions.Name._Options.rdnSequence,
				rdnSequence = RelativeNames.ToArray()
			};
		}

		private static void Add(List<AttributeTypeAndValue[]> RelativeNames, ObjectId Type,
			IATTRIBUTE_Type Value)
		{
			RelativeNames.Add(new AttributeTypeAndValue[]
			{
				new AttributeTypeAndValue()
				{
					type = Type,
					@value = Value
				}
			});
		}

		private static void AddDirectoryString(List<AttributeTypeAndValue[]> RelativeNames, ObjectId Type,
			string Value, string PropertyName, int MaxLength)
		{
			if (!string.IsNullOrEmpty(Value))
				Add(RelativeNames, Type, ToDirectoryString(Value, PropertyName, MaxLength));
		}

		private static void AddPostalAddress(List<AttributeTypeAndValue[]> RelativeNames, ObjectId Type,
			string Value, string PropertyName)
		{
			if (string.IsNullOrEmpty(Value))
				return;

			// Postal addresses are sequences of lines (X.520).

			List<UnboundedDirectoryString> Lines = new List<UnboundedDirectoryString>();

			foreach (string Line in Value.Split(lineBreaks, StringSplitOptions.RemoveEmptyEntries))
				Lines.Add(ToDirectoryString(Line, PropertyName, int.MaxValue));

			if (Lines.Count > 0)
			{
				Add(RelativeNames, Type, new PostalAddressValue()
				{
					Value = Lines.ToArray()
				});
			}
		}

		private static UnboundedDirectoryString ToDirectoryString(string Value, string PropertyName,
			int MaxLength)
		{
			CheckLength(Value, PropertyName, MaxLength);

			// Directory strings are encoded as PrintableString or UTF8String (RFC 5280,
			// §4.1.2.4).

			if (DerEncoder.IsPrintable(Value))
			{
				return new UnboundedDirectoryString()
				{
					_choice = UnboundedDirectoryString._Options.printableString,
					printableString = Value
				};
			}
			else
			{
				return new UnboundedDirectoryString()
				{
					_choice = UnboundedDirectoryString._Options.uTF8String,
					uTF8String = Value
				};
			}
		}

		private static void CheckPrintableString(string Value, string PropertyName, int MaxLength)
		{
			if (!DerEncoder.IsPrintable(Value))
			{
				throw new ArgumentException(PropertyName + " can only contain the letters A-Z and a-z, digits, spaces and the characters ' ( ) + , - . / : = ?",
					PropertyName);
			}

			CheckLength(Value, PropertyName, MaxLength);
		}

		private static void CheckLength(string Value, string PropertyName, int MaxLength)
		{
			int NrCharacters = 0;

			foreach (char ch in Value)
			{
				if (!char.IsLowSurrogate(ch))
					NrCharacters++;
			}

			if (NrCharacters > MaxLength)
			{
				throw new ArgumentException(PropertyName + " cannot be longer than " +
					MaxLength.ToString() + " characters.", PropertyName);
			}
		}

		#endregion

		#region Public Key

		private Certificates.PKCS_10.SubjectPublicKeyInfo GetSubjectPublicKeyInfo()
		{
			byte[] PublicKey;

			using (DerEncoder Output = new DerEncoder())
			{
				this.signatureAlgorithm.ExportPublicKey(Output);
				PublicKey = Output.ToArray();
			}

			return new Certificates.PKCS_10.SubjectPublicKeyInfo()
			{
				algorithm = GetAlgorithmIdentifier(this.signatureAlgorithm.PkiAlgorithmOID,
					this.signatureAlgorithm.ExportPkiAlgorithmParameters),
				subjectPublicKey = PublicKey
			};
		}

		private static Certificates.PKCS_10.AlgorithmIdentifier GetAlgorithmIdentifier(string Oid,
			Action<DerEncoder> ExportParameters)
		{
			byte[] Parameters;

			using (DerEncoder Output = new DerEncoder())
			{
				ExportParameters(Output);
				Parameters = Output.ToArray();
			}

			return new Certificates.PKCS_10.AlgorithmIdentifier()
			{
				algorithm = new ObjectId(Oid),
				_rawparameters = Parameters.Length == 0 ? null : Parameters
			};
		}

		#endregion

		#region Attributes

		private Certificates.PKCS_10.Attribute[] GetAttributes(bool EmptySubject)
		{
			GeneralName[] AlternativeNames = this.GetSubjectAlternativeNames();

			if (AlternativeNames.Length == 0)
				return new Certificates.PKCS_10.Attribute[0];

			Extension SubjectAltName = new Extension()
			{
				extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltName,
				extnValue = new GeneralNamesValue()
				{
					Value = AlternativeNames
				}
			};

			if (EmptySubject)
				SubjectAltName.critical = true;     // RFC 5280, §4.2.1.6

			return new Certificates.PKCS_10.Attribute[]
			{
				new Certificates.PKCS_10.Attribute()
				{
					type = Certificates.PKCS_9._DefinedValues.pkcs_9_at_extensionRequest,
					values = new IATTRIBUTE_Type[]
					{
						new ExtensionRequestValue()
						{
							Value = new Extension[] { SubjectAltName }
						}
					}
				}
			};
		}

		private GeneralName[] GetSubjectAlternativeNames()
		{
			List<GeneralName> Result = new List<GeneralName>();

			if (!(this.subjectAlternativeNames is null))
			{
				foreach (string AlternativeName in this.subjectAlternativeNames)
				{
					if (!string.IsNullOrEmpty(AlternativeName))
						Result.Add(GetGeneralName(AlternativeName));
				}
			}

			return Result.ToArray();
		}

		private static GeneralName GetGeneralName(string AlternativeName)
		{
			if (AlternativeName.IndexOf(':') >= 0)
			{
				if (IPAddress.TryParse(AlternativeName, out IPAddress Address) &&
					Address.AddressFamily == AddressFamily.InterNetworkV6)
				{
					if (Address.ScopeId == 0)     // Zone indices cannot be encoded.
					{
						return new GeneralName()
						{
							_choice = GeneralName._Options.iPAddress,
							iPAddress = Address.GetAddressBytes()
						};
					}
				}
				else if (IsUri(AlternativeName))
				{
					return new GeneralName()
					{
						_choice = GeneralName._Options.uniformResourceIdentifier,
						uniformResourceIdentifier = AlternativeName
					};
				}
			}
			else if (AlternativeName.IndexOf('@') >= 0)
			{
				if (TryGetMailbox(AlternativeName, out string Mailbox))
				{
					return new GeneralName()
					{
						_choice = GeneralName._Options.rfc822Name,
						rfc822Name = Mailbox
					};
				}
			}
			else if (TryParseIPv4(AlternativeName, out byte[] Address))
			{
				return new GeneralName()
				{
					_choice = GeneralName._Options.iPAddress,
					iPAddress = Address
				};
			}
			else if (TryGetDomainName(AlternativeName, true, out string DomainName))
			{
				return new GeneralName()
				{
					_choice = GeneralName._Options.dNSName,
					dNSName = DomainName
				};
			}

			throw new ArgumentException("Invalid subject alternative name: " + AlternativeName,
				nameof(SubjectAlternativeNames));
		}

		/// <summary>
		/// Checks if a name is an absolute URI, with a scheme and a scheme-specific part
		/// (RFC 5280, §4.2.1.6). Internationalized resource identifiers (IRI) must be
		/// mapped to URIs before being used (RFC 5280, §7.4).
		/// </summary>
		private static bool IsUri(string Name)
		{
			foreach (char ch in Name)
			{
				if (ch <= ' ' || ch > '~')
					return false;
			}

			return Uri.TryCreate(Name, UriKind.Absolute, out Uri ParsedUri) &&
				ParsedUri.Scheme.Length + 1 < Name.Length;
		}

		/// <summary>
		/// Parses an IPv4 address in dotted-decimal form.
		/// </summary>
		private static bool TryParseIPv4(string Name, out byte[] Address)
		{
			string[] Parts = Name.Split('.');
			int i = 0;

			Address = null;

			if (Parts.Length != 4)
				return false;

			byte[] Result = new byte[4];

			foreach (string Part in Parts)
			{
				int Value = 0;

				if (Part.Length == 0 || Part.Length > 3 || (Part.Length > 1 && Part[0] == '0'))
					return false;

				foreach (char ch in Part)
				{
					if (ch < '0' || ch > '9')
						return false;

					Value = Value * 10 + (ch - '0');
				}

				if (Value > 255)
					return false;

				Result[i++] = (byte)Value;
			}

			Address = Result;
			return true;
		}

		/// <summary>
		/// Checks if a name is a domain name in the preferred name syntax (RFC 1034, §3.5,
		/// as modified by RFC 1123, §2.1), and converts internationalized domain names to
		/// their ASCII form (RFC 5280, §7.2).
		/// </summary>
		private static bool TryGetDomainName(string Name, bool AllowWildcard, out string DomainName)
		{
			string Prefix = string.Empty;

			DomainName = null;

			if (AllowWildcard && Name.StartsWith("*.", StringComparison.Ordinal))
			{
				Prefix = "*.";
				Name = Name.Substring(2);
			}

			if (Name.EndsWith(".", StringComparison.Ordinal))    // Root label of absolute domain name.
				Name = Name.Substring(0, Name.Length - 1);

			try
			{
				IdnMapping Mapping = new IdnMapping()
				{
					AllowUnassigned = false,
					UseStd3AsciiRules = true
				};

				Name = Mapping.GetAscii(Name);
			}
			catch (ArgumentException)
			{
				return false;
			}

			// A valid host name can never have the dotted-decimal form #.#.#.#, since at
			// least the highest-level component label will be alphabetic (RFC 1123, §2.1).

			int i = Name.LastIndexOf('.') + 1;
			bool Numeric = true;

			while (i < Name.Length)
			{
				char ch = Name[i++];

				if (ch < '0' || ch > '9')
				{
					Numeric = false;
					break;
				}
			}

			if (Numeric)
				return false;

			Name = Prefix + Name;

			if (Name.Length > 253)
				return false;

			DomainName = Name;
			return true;
		}

		/// <summary>
		/// Checks if a name is an e-mail address (mailbox), and converts internationalized
		/// domain names to their ASCII form (RFC 5280, §7.5). Mailboxes are IA5Strings, so
		/// local parts must consist of ASCII characters.
		/// </summary>
		private static bool TryGetMailbox(string Name, out string Mailbox)
		{
			int i = Name.LastIndexOf('@');

			Mailbox = null;

			if (i <= 0)
				return false;

			string LocalPart = Name.Substring(0, i);

			foreach (char ch in LocalPart)
			{
				if (ch <= ' ' || ch > '~')
					return false;
			}

			if (!TryGetDomainName(Name.Substring(i + 1), false, out string Domain))
				return false;

			Mailbox = LocalPart + "@" + Domain;
			return true;
		}

		#endregion

	}
}
