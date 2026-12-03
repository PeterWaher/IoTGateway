using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Formats.Asn1;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.CertificateExtensions;
using Waher.Security.PKCS.Certificates.PKCS_1;
using Waher.Security.PKCS.Certificates.PKCS_10;
using Waher.Security.PKCS.Certificates.PKCS_9;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;

namespace Waher.Security.PKCS.Test
{
	[TestClass]
	public class CertificateRequestTests
	{
		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			// Types identified by Object Identifiers are found using the inventory of
			// types, when decoding values identified by Object Identifiers.

			Types.Initialize(
				typeof(Construct).Assembly,
				typeof(CertificateRequest).Assembly);
		}

		[TestInitialize]
		public void TestInitialize()
		{
		}

		[TestMethod]
		public void Test_01_EncodeDecode()
		{
			using RSACryptoServiceProvider RSA = new(4096);
			CertificateRequest Csr = new(new RsaSha256(RSA))
			{
				CommonName = "Unit Test",
				Surname = "Test",
				SerialNumber = "1234",
				Country = "XX",
				StateOrProvince = "XXX",
				Locality = "XXXX",
				StreetAddress = "Street 1",
				Organization = "Org",
				OrganizationalUnit = "R&D",
				Title = "Bit",
				Description = "Request made for test purposes",
				PostalAddress = "Somewhere",
				PostalCode = "12345",
				PostOfficeBox = "P.O. Box 123",
				PhysicalDeliveryOfficeName = "Of. 1",
				TelephoneNumber = "+12345678",
				RegisteredAddress = "Street 2",
				PresentationAddress = "Street 3",
				Name = "Unit Test",
				GivenName = "Unit",
				Initials = "U.T.",
				DistinguishedName = "UNIT",
				HouseIdentifier = "Bld A",
				SubjectAlternativeNames = ["Test_01_EncodeDecode"],
				EMailAddress = "unit.test@example.org"
			};

			byte[] Encoded = Csr.BuildCSR();

			CertificationRequest Request = Decode(Encoded);
			CertificationRequestInfo Info = Request.certificationRequestInfo;

			Assert.AreEqual(CertificationRequestInfo.versionEnum.v1, Info.version);

			// Attribute values are decoded using the types identified by the attribute
			// types.

			Name Subject = Info.subject;

			Assert.AreEqual("Unit Test", GetString(Subject, "2.5.4.3"));
			Assert.AreEqual("Test", GetString(Subject, "2.5.4.4"));
			Assert.AreEqual("XXX", GetString(Subject, "2.5.4.8"));
			Assert.AreEqual("XXXX", GetString(Subject, "2.5.4.7"));
			Assert.AreEqual("Street 1", GetString(Subject, "2.5.4.9"));
			Assert.AreEqual("Org", GetString(Subject, "2.5.4.10"));
			Assert.AreEqual("Bit", GetString(Subject, "2.5.4.12"));
			Assert.AreEqual("Request made for test purposes", GetString(Subject, "2.5.4.13"));
			Assert.AreEqual("12345", GetString(Subject, "2.5.4.17"));
			Assert.AreEqual("P.O. Box 123", GetString(Subject, "2.5.4.18"));
			Assert.AreEqual("Of. 1", GetString(Subject, "2.5.4.19"));
			Assert.AreEqual("Unit Test", GetString(Subject, "2.5.4.41"));
			Assert.AreEqual("Unit", GetString(Subject, "2.5.4.42"));
			Assert.AreEqual("U.T.", GetString(Subject, "2.5.4.43"));
			Assert.AreEqual("Bld A", GetString(Subject, "2.5.4.51"));
			Assert.AreEqual("1234", GetString(Subject, "2.5.4.5"));
			Assert.AreEqual("XX", GetString(Subject, "2.5.4.6"));
			Assert.AreEqual("+12345678", GetString(Subject, "2.5.4.20"));
			Assert.AreEqual("unit.test@example.org", GetString(Subject, "1.2.840.113549.1.9.1"));

			// Values not conforming to the types identified by the attribute types are
			// available in encoded form: IA5String is not a valid directory string, and
			// postal addresses, presentation addresses and distinguished names are not
			// strings.

			AssertEncoded(Subject, "2.5.4.11", "1603522644");
			AssertEncoded(Subject, "2.5.4.16", "1309536F6D657768657265");
			AssertEncoded(Subject, "2.5.4.26", "13085374726565742032");
			AssertEncoded(Subject, "2.5.4.29", "13085374726565742033");
			AssertEncoded(Subject, "2.5.4.49", "1304554E4954");

			// Public key

			AssertPublicKey(RSA, Info.subjectPKInfo);

			// Subject alternative names, in an extension request.

			Assert.AreEqual(1, Info.attributes.Length);
			Assert.AreEqual(Certificates.PKCS_9._DefinedValues.pkcs_9_at_extensionRequest, Info.attributes[0].type);
			Assert.AreEqual(1, Info.attributes[0].values.Length);

			ExtensionRequestValue ExtensionRequest = Info.attributes[0].values[0] as ExtensionRequestValue;
			Assert.IsNotNull(ExtensionRequest);
			Assert.AreEqual(1, ExtensionRequest.Value.Length);

			Extension Extension = ExtensionRequest.Value[0];
			Assert.AreEqual(Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltName, Extension.extnId);
			Assert.AreEqual(false, Extension.critical);

			GeneralNamesValue AltNames = Extension.extnValue as GeneralNamesValue;
			Assert.IsNotNull(AltNames);
			Assert.AreEqual(1, AltNames.Value.Length);
			Assert.AreEqual(GeneralName._Options.dNSName, AltNames.Value[0]._choice);
			Assert.AreEqual("Test_01_EncodeDecode", AltNames.Value[0].dNSName);

			// Signature

			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption,
				Request.signatureAlgorithm.algorithm);
			Assert.IsInstanceOfType(Request.signatureAlgorithm.parameters, typeof(sha256RSA.TypeValue));
			Assert.IsTrue(RSA.VerifyData(Encode(Info), Request.signature, HashAlgorithmName.SHA256,
				RSASignaturePadding.Pkcs1));

			// Encoding the decoded objects results in the original encoding.

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(Encode(Request)));
		}

		[TestMethod]
		public void Test_02_Decode()
		{
			// Certificate request created by .NET.

			using RSA RSA = RSA.Create(2048);
			System.Security.Cryptography.X509Certificates.CertificateRequest DotNetRequest = new(
				"CN=Unit Test, O=Example, C=SE", RSA, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			SubjectAlternativeNameBuilder AltNamesBuilder = new();

			AltNamesBuilder.AddDnsName("example.org");
			AltNamesBuilder.AddEmailAddress("test@example.org");

			DotNetRequest.CertificateExtensions.Add(AltNamesBuilder.Build());
			DotNetRequest.CertificateExtensions.Add(new X509KeyUsageExtension(
				X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment, true));
			DotNetRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
			DotNetRequest.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(
				[new Oid("1.3.6.1.5.5.7.3.1"), new Oid("1.3.6.1.5.5.7.3.2")], false));
			DotNetRequest.OtherRequestAttributes.Add(new AsnEncodedData("1.2.840.113549.1.9.7",
				Convert.FromHexString("0C06736563726574")));     // challengePassword: UTF8String "secret"

			byte[] Encoded = DotNetRequest.CreateSigningRequest();

			CertificationRequest Request = Decode(Encoded);
			CertificationRequestInfo Info = Request.certificationRequestInfo;

			// Subject

			Assert.AreEqual(3, Info.subject.rdnSequence.Length);
			Assert.AreEqual("SE", GetString(Info.subject, "2.5.4.6"));
			Assert.AreEqual("Example", GetString(Info.subject, "2.5.4.10"));
			Assert.AreEqual("Unit Test", GetString(Info.subject, "2.5.4.3"));

			// Public key

			AssertPublicKey(RSA, Info.subjectPKInfo);

			// Attributes

			Assert.AreEqual(2, Info.attributes.Length);

			Certificates.PKCS_10.Attribute Attribute = GetAttribute(Info.attributes,
				Certificates.PKCS_9._DefinedValues.pkcs_9_at_challengePassword);

			challengePassword.TypeChoice Password = Attribute.values[0] as challengePassword.TypeChoice;
			Assert.IsNotNull(Password);
			Assert.AreEqual(challengePassword.TypeChoice._Options.uTF8String, Password._choice);
			Assert.AreEqual("secret", Password.uTF8String);

			Attribute = GetAttribute(Info.attributes,
				Certificates.PKCS_9._DefinedValues.pkcs_9_at_extensionRequest);

			ExtensionRequestValue ExtensionRequest = Attribute.values[0] as ExtensionRequestValue;
			Assert.IsNotNull(ExtensionRequest);
			Assert.AreEqual(4, ExtensionRequest.Value.Length);

			// Extensions

			Extension Extension = GetExtension(ExtensionRequest.Value,
				Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltName);

			GeneralNamesValue AltNames = Extension.extnValue as GeneralNamesValue;
			Assert.IsNotNull(AltNames);
			Assert.AreEqual(2, AltNames.Value.Length);
			Assert.AreEqual(GeneralName._Options.dNSName, AltNames.Value[0]._choice);
			Assert.AreEqual("example.org", AltNames.Value[0].dNSName);
			Assert.AreEqual(GeneralName._Options.rfc822Name, AltNames.Value[1]._choice);
			Assert.AreEqual("test@example.org", AltNames.Value[1].rfc822Name);

			Extension = GetExtension(ExtensionRequest.Value,
				Certificates.CertificateExtensions._DefinedValues.id_ce_keyUsage);

			KeyUsageValue KeyUsage = Extension.extnValue as KeyUsageValue;
			Assert.IsNotNull(KeyUsage);
			Assert.AreEqual(true, Extension.critical);
			Assert.AreEqual(Certificates.CertificateExtensions.KeyUsage.digitalSignature |
				Certificates.CertificateExtensions.KeyUsage.keyEncipherment, KeyUsage.Value);

			Extension = GetExtension(ExtensionRequest.Value,
				Certificates.CertificateExtensions._DefinedValues.id_ce_basicConstraints);

			BasicConstraintsSyntax BasicConstraints = Extension.extnValue as BasicConstraintsSyntax;
			Assert.IsNotNull(BasicConstraints);
			Assert.AreEqual(true, Extension.critical);
			Assert.AreEqual(false, BasicConstraints.cA);
			Assert.IsNull(BasicConstraints.pathLenConstraint);

			Extension = GetExtension(ExtensionRequest.Value,
				Certificates.CertificateExtensions._DefinedValues.id_ce_extKeyUsage);

			extKeyUsage.ExtnTypeValue ExtendedKeyUsage = Extension.extnValue as extKeyUsage.ExtnTypeValue;
			Assert.IsNotNull(ExtendedKeyUsage);
			Assert.AreEqual(2, ExtendedKeyUsage.Value.Length);
			Assert.AreEqual("1.3.6.1.5.5.7.3.1", ExtendedKeyUsage.Value[0].Oid);
			Assert.AreEqual("1.3.6.1.5.5.7.3.2", ExtendedKeyUsage.Value[1].Oid);

			// Signature

			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption,
				Request.signatureAlgorithm.algorithm);
			Assert.IsTrue(RSA.VerifyData(Encode(Info), Request.signature, HashAlgorithmName.SHA256,
				RSASignaturePadding.Pkcs1));

			// Encoding the decoded objects results in the original encoding.

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(Encode(Request)));
		}

		[TestMethod]
		public void Test_03_Decode_ECDSA()
		{
			// Certificate request created by .NET, using an Elliptic Curve key.

			using ECDsa Key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
			System.Security.Cryptography.X509Certificates.CertificateRequest DotNetRequest = new(
				"CN=Unit Test", Key, HashAlgorithmName.SHA256);

			byte[] Encoded = DotNetRequest.CreateSigningRequest();

			CertificationRequest Request = Decode(Encoded);
			CertificationRequestInfo Info = Request.certificationRequestInfo;

			Assert.AreEqual("Unit Test", GetString(Info.subject, "2.5.4.3"));
			Assert.AreEqual(0, Info.attributes.Length);

			// The parameter of the public key algorithm is the named curve.

			Certificates.PKCS_10.AlgorithmIdentifier Algorithm = Info.subjectPKInfo.algorithm;

			Assert.AreEqual("1.2.840.10045.2.1", Algorithm.algorithm.Oid);    // id-ecPublicKey
			Assert.AreEqual("1.2.840.10045.3.1.7", GetNamedCurve(Algorithm.parameters).Oid);  // secp256r1

			ECParameters Parameters = Key.ExportParameters(false);

			byte[] Point = [0x04, .. Parameters.Q.X, .. Parameters.Q.Y];   // Uncompressed point.

			Assert.AreEqual(Convert.ToHexString(Point),
				Convert.ToHexString(Info.subjectPKInfo.subjectPublicKey));

			// ECDSA signature algorithms have no parameters.

			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.ecdsa_with_SHA256,
				Request.signatureAlgorithm.algorithm);
			Assert.IsNull(Request.signatureAlgorithm.parameters);
			Assert.IsNull(Request.signatureAlgorithm._rawparameters);
			Assert.IsTrue(Key.VerifyData(Encode(Info), Request.signature, HashAlgorithmName.SHA256,
				DSASignatureFormat.Rfc3279DerSequence));

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(Encode(Request)));
		}

		[TestMethod]
		public void Test_04_Encode()
		{
			// Certificate request created using the classes generated from the ASN.1
			// definitions.

			using RSA RSA = RSA.Create(2048);
			RSAParameters Parameters = RSA.ExportParameters(false);

			CertificationRequestInfo Info = new()
			{
				version = CertificationRequestInfo.versionEnum.v1,
				subject = new Name()
				{
					_choice = Name._Options.rdnSequence,
					rdnSequence =
					[
						[
							new AttributeTypeAndValue()
							{
								type = Certificates.SelectedAttributeTypes._DefinedValues.id_at_countryName,
								@value = new CountryNameValue() { Value = "SE" }
							}
						],
						[
							new AttributeTypeAndValue()
							{
								type = Certificates.SelectedAttributeTypes._DefinedValues.id_at_organizationName,
								@value = DirectoryString("Example")
							}
						],
						[
							new AttributeTypeAndValue()
							{
								type = Certificates.UsefulDefinitions._DefinedValues.id_at_commonName,
								@value = DirectoryString("Unit Test")
							}
						]
					]
				},
				subjectPKInfo = new Certificates.PKCS_10.SubjectPublicKeyInfo()
				{
					algorithm = new Certificates.PKCS_10.AlgorithmIdentifier()
					{
						algorithm = Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsaEncryption,
						parameters = new rsaEncryptionAlgorithm.TypeValue()
					},
					subjectPublicKey = Encode(new RSAPublicKey()
					{
						modulus = new BigInteger(Parameters.Modulus, true, true),
						publicExponent = new BigInteger(Parameters.Exponent, true, true)
					})
				},
				attributes =
				[
					new Certificates.PKCS_10.Attribute()
					{
						type = Certificates.PKCS_9._DefinedValues.pkcs_9_at_extensionRequest,
						values =
						[
							new ExtensionRequestValue()
							{
								Value =
								[
									new Extension()
									{
										extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltName,
										extnValue = new GeneralNamesValue()
										{
											Value =
											[
												new GeneralName()
												{
													_choice = GeneralName._Options.dNSName,
													dNSName = "example.org"
												},
												new GeneralName()
												{
													_choice = GeneralName._Options.dNSName,
													dNSName = "www.example.org"
												}
											]
										}
									},
									new Extension()
									{
										extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_keyUsage,
										critical = true,
										extnValue = new KeyUsageValue()
										{
											Value = Certificates.CertificateExtensions.KeyUsage.digitalSignature |
												Certificates.CertificateExtensions.KeyUsage.keyEncipherment
										}
									}
								]
							}
						]
					}
				]
			};

			CertificationRequest Request = new()
			{
				certificationRequestInfo = Info,
				signatureAlgorithm = new Certificates.PKCS_10.AlgorithmIdentifier()
				{
					algorithm = Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption,
					parameters = new sha256RSA.TypeValue()
				},
				signature = RSA.SignData(Encode(Info), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
			};

			byte[] Encoded = Encode(Request);

			// .NET validates the signature of the request when loading it. (Extensions
			// in requests are only loaded if explicitly requested.)

			System.Security.Cryptography.X509Certificates.CertificateRequest DotNetRequest =
				System.Security.Cryptography.X509Certificates.CertificateRequest.LoadSigningRequest(
				Encoded, HashAlgorithmName.SHA256,
				CertificateRequestLoadOptions.UnsafeLoadCertificateExtensions,
				RSASignaturePadding.Pkcs1);

			Assert.AreEqual("CN=Unit Test, O=Example, C=SE", DotNetRequest.SubjectName.Name);

			using (RSA PublicKey = DotNetRequest.PublicKey.GetRSAPublicKey())
			{
				Assert.AreEqual(Convert.ToHexString(Parameters.Modulus),
					Convert.ToHexString(PublicKey.ExportParameters(false).Modulus));
			}

			Assert.AreEqual(2, DotNetRequest.CertificateExtensions.Count);

			X509SubjectAlternativeNameExtension AltNames = new(
				DotNetRequest.CertificateExtensions[0].RawData);

			Assert.AreEqual("example.org, www.example.org",
				string.Join(", ", AltNames.EnumerateDnsNames()));

			X509KeyUsageExtension KeyUsage = new(DotNetRequest.CertificateExtensions[1],
				DotNetRequest.CertificateExtensions[1].Critical);

			Assert.IsTrue(KeyUsage.Critical);
			Assert.AreEqual(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment,
				KeyUsage.KeyUsages);

			// Decoding the encoded request results in an equal object.

			Assert.AreEqual(Request, Decode(Encoded));
		}

		private static CertificationRequest Decode(byte[] Encoded)
		{
			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			CertificationRequest Result = CertificationRequest.Create(Reader);
			Reader.ThrowIfNotEmpty();

			return Result;
		}

		internal static byte[] Encode(Construct Object)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Object.Write(Writer);

			return Writer.Encode();
		}

		internal static UnboundedDirectoryString DirectoryString(string Value)
		{
			return new UnboundedDirectoryString()
			{
				_choice = UnboundedDirectoryString._Options.uTF8String,
				uTF8String = Value
			};
		}

		internal static AttributeTypeAndValue GetAttribute(Name Name, string Oid)
		{
			foreach (AttributeTypeAndValue[] RelativeName in Name.rdnSequence)
			{
				foreach (AttributeTypeAndValue Attribute in RelativeName)
				{
					if (Attribute.type.Oid == Oid)
						return Attribute;
				}
			}

			Assert.Fail("Attribute not found: " + Oid);
			return null;
		}

		private static Certificates.PKCS_10.Attribute GetAttribute(
			Certificates.PKCS_10.Attribute[] Attributes, ObjectId Type)
		{
			foreach (Certificates.PKCS_10.Attribute Attribute in Attributes)
			{
				if (Attribute.type.Equals(Type))
					return Attribute;
			}

			Assert.Fail("Attribute not found: " + Type.Oid);
			return null;
		}

		internal static Extension GetExtension(Extension[] Extensions, ObjectId Id)
		{
			foreach (Extension Extension in Extensions)
			{
				if (Extension.extnId.Equals(Id))
					return Extension;
			}

			Assert.Fail("Extension not found: " + Id.Oid);
			return null;
		}

		internal static string GetString(Name Name, string Oid)
		{
			AttributeTypeAndValue Attribute = GetAttribute(Name, Oid);

			return Attribute.@value switch
			{
				UnboundedDirectoryString s => s._choice switch
				{
					UnboundedDirectoryString._Options.teletexString => s.teletexString,
					UnboundedDirectoryString._Options.printableString => s.printableString,
					UnboundedDirectoryString._Options.bmpString => s.bmpString,
					UnboundedDirectoryString._Options.universalString => s.universalString,
					UnboundedDirectoryString._Options.uTF8String => s.uTF8String,
					_ => null
				},
				CountryNameValue s => s.Value,
				serialNumber.TypeValue s => s.Value,
				TelephoneNumberValue s => s.Value,
				emailAddress.TypeValue s => s.Value,
				null => throw new AssertFailedException("Value of " + Oid + " not decoded."),
				_ => throw new AssertFailedException("Unexpected type of " + Oid + ": " +
					Attribute.@value.GetType().FullName)
			};
		}

		private static void AssertEncoded(Name Name, string Oid, string Encoded)
		{
			AttributeTypeAndValue Attribute = GetAttribute(Name, Oid);

			Assert.IsNull(Attribute.@value);
			Assert.AreEqual(Encoded, Convert.ToHexString(Attribute._rawvalue));
		}

		private static void AssertPublicKey(RSA RSA, Certificates.PKCS_10.SubjectPublicKeyInfo PublicKey)
		{
			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsaEncryption,
				PublicKey.algorithm.algorithm);
			Assert.IsInstanceOfType(PublicKey.algorithm.parameters, typeof(rsaEncryptionAlgorithm.TypeValue));

			RSAParameters Parameters = RSA.ExportParameters(false);
			RSAPublicKey Key = RSAPublicKey.Create(new AsnReader(PublicKey.subjectPublicKey,
				AsnEncodingRules.DER));

			Assert.AreEqual(new BigInteger(Parameters.Modulus, true, true), Key.modulus);
			Assert.AreEqual(new BigInteger(Parameters.Exponent, true, true), Key.publicExponent);
		}

		internal static ObjectId GetNamedCurve(Certificates.AuthenticationFramework.IALGORITHM_Type Parameters)
		{
			// Both the AlgorithmObjectIdentifiers and AuthenticationFramework modules
			// (ITU-T X.509) define the id-ecPublicKey algorithm, with a named curve as
			// parameter.

			return Parameters switch
			{
				X509CurvesValue Curve => Curve.Value,
				SupportedCurvesValue Curve => Curve.Value,
				_ => throw new AssertFailedException("Named curve expected.")
			};
		}
	}
}
