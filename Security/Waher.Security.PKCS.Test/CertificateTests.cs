using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Formats.Asn1;
using System.Net;
using System.Numerics;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Waher.Content.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.CertificateExtensions;
using Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;

namespace Waher.Security.PKCS.Test
{
	[TestClass]
	public class CertificateTests
	{
		private static readonly DateTimeOffset notBefore = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
		private static readonly DateTimeOffset notAfter = new(2050, 1, 1, 0, 0, 0, TimeSpan.Zero);

		[TestMethod]
		public void Test_01_Decode()
		{
			// Self-signed certificate created by .NET.

			using RSA RSA = RSA.Create(2048);
			System.Security.Cryptography.X509Certificates.CertificateRequest Request = new(
				"CN=Unit Test, O=Example, C=SE", RSA, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			X509SubjectKeyIdentifierExtension SubjectKeyIdentifier = new(Request.PublicKey, false);
			SubjectAlternativeNameBuilder AltNamesBuilder = new();

			AltNamesBuilder.AddDnsName("example.org");
			AltNamesBuilder.AddEmailAddress("test@example.org");
			AltNamesBuilder.AddUri(new Uri("https://example.org/"));
			AltNamesBuilder.AddIpAddress(IPAddress.Parse("192.0.2.1"));

			Request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, true, 2, true));
			Request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign |
				X509KeyUsageFlags.CrlSign | X509KeyUsageFlags.DigitalSignature, true));
			Request.CertificateExtensions.Add(SubjectKeyIdentifier);
			Request.CertificateExtensions.Add(X509AuthorityKeyIdentifierExtension.CreateFromSubjectKeyIdentifier(
				SubjectKeyIdentifier));
			Request.CertificateExtensions.Add(AltNamesBuilder.Build());
			Request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(
				[new Oid("1.3.6.1.5.5.7.3.1")], false));

			using X509Certificate2 DotNetCertificate = Request.Create(Request.SubjectName,
				X509SignatureGenerator.CreateForRSA(RSA, RSASignaturePadding.Pkcs1),
				notBefore, notAfter, [0x01, 0x02, 0x03, 0x04]);

			byte[] Encoded = DotNetCertificate.RawData;
			Certificate Certificate = Decode(Encoded);
			TBSCertificate Tbs = Certificate.toBeSigned;

			Assert.AreEqual(Certificates.AuthenticationFramework.Version.v3, Tbs.version);
			Assert.AreEqual(new BigInteger(0x01020304), Tbs.serialNumber);

			// Names

			Assert.AreEqual("Unit Test", CertificateRequestTests.GetString(Tbs.issuer, "2.5.4.3"));
			Assert.AreEqual("Example", CertificateRequestTests.GetString(Tbs.issuer, "2.5.4.10"));
			Assert.AreEqual("SE", CertificateRequestTests.GetString(Tbs.issuer, "2.5.4.6"));
			Assert.AreEqual(Tbs.issuer, Tbs.subject);

			// Validity (UTCTime is used for dates before 2050, GeneralizedTime from 2050).

			Assert.AreEqual(Time._Options.utcTime, Tbs.validity.notBefore._choice);
			Assert.AreEqual(notBefore, Tbs.validity.notBefore.utcTime);
			Assert.AreEqual(Time._Options.generalizedTime, Tbs.validity.notAfter._choice);
			Assert.AreEqual(notAfter, Tbs.validity.notAfter.generalizedTime);

			// Public key

			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsaEncryption,
				Tbs.subjectPublicKeyInfo.algorithm.algorithm);
			Assert.IsInstanceOfType(Tbs.subjectPublicKeyInfo.algorithm.parameters,
				typeof(rsaEncryptionAlgorithm.TypeValue));

			Certificates.PKCS_1.RSAPublicKey PublicKey = Certificates.PKCS_1.RSAPublicKey.Create(new AsnReader(
				Tbs.subjectPublicKeyInfo.subjectPublicKey, AsnEncodingRules.DER));

			Assert.AreEqual(new BigInteger(RSA.ExportParameters(false).Modulus, true, true), PublicKey.modulus);

			// Extensions

			Assert.AreEqual(6, Tbs.extensions.Length);

			Extension Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_basicConstraints);

			BasicConstraintsSyntax BasicConstraints = Extension.extnValue as BasicConstraintsSyntax;
			Assert.IsNotNull(BasicConstraints);
			Assert.AreEqual(true, Extension.critical);
			Assert.AreEqual(true, BasicConstraints.cA);
			Assert.AreEqual(new BigInteger(2), BasicConstraints.pathLenConstraint);

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_keyUsage);

			KeyUsageValue KeyUsage = Extension.extnValue as KeyUsageValue;
			Assert.IsNotNull(KeyUsage);
			Assert.AreEqual(Certificates.CertificateExtensions.KeyUsage.digitalSignature |
				Certificates.CertificateExtensions.KeyUsage.keyCertSign |
				Certificates.CertificateExtensions.KeyUsage.cRLSign, KeyUsage.Value);

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_subjectKeyIdentifier);

			SubjectKeyIdentifierValue KeyIdentifier = Extension.extnValue as SubjectKeyIdentifierValue;
			Assert.IsNotNull(KeyIdentifier);
			Assert.AreEqual(SubjectKeyIdentifier.SubjectKeyIdentifier, Convert.ToHexString(KeyIdentifier.Value));

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_authorityKeyIdentifier);

			AuthorityKeyIdentifier AuthorityKeyIdentifier = Extension.extnValue as AuthorityKeyIdentifier;
			Assert.IsNotNull(AuthorityKeyIdentifier);
			Assert.AreEqual(SubjectKeyIdentifier.SubjectKeyIdentifier,
				Convert.ToHexString(AuthorityKeyIdentifier.keyIdentifier));
			Assert.IsNull(AuthorityKeyIdentifier.authorityCertIssuer);
			Assert.IsNull(AuthorityKeyIdentifier.authorityCertSerialNumber);

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltName);

			GeneralNamesValue AltNames = Extension.extnValue as GeneralNamesValue;
			Assert.IsNotNull(AltNames);
			Assert.AreEqual(4, AltNames.Value.Length);
			Assert.AreEqual("example.org", AltNames.Value[0].dNSName);
			Assert.AreEqual("test@example.org", AltNames.Value[1].rfc822Name);
			Assert.AreEqual("https://example.org/", AltNames.Value[2].uniformResourceIdentifier);
			Assert.AreEqual("C0000201", Convert.ToHexString(AltNames.Value[3].iPAddress));

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_extKeyUsage);

			extKeyUsage.ExtnTypeValue ExtendedKeyUsage = Extension.extnValue as extKeyUsage.ExtnTypeValue;
			Assert.IsNotNull(ExtendedKeyUsage);
			Assert.AreEqual(1, ExtendedKeyUsage.Value.Length);
			Assert.AreEqual("1.3.6.1.5.5.7.3.1", ExtendedKeyUsage.Value[0].Oid);

			// Signature

			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption,
				Certificate.algorithmIdentifier.algorithm);
			Assert.AreEqual(Certificate.algorithmIdentifier, Tbs.signature);
			Assert.IsTrue(RSA.VerifyData(CertificateRequestTests.Encode(Tbs), Certificate.signature,
				HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));

			// Encoding the decoded objects results in the original encoding.

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(CertificateRequestTests.Encode(Certificate)));
		}

		[TestMethod]
		public void Test_02_Decode_Issued()
		{
			// Certificate with an Elliptic Curve key, issued by a Certificate Authority
			// with an RSA key, both created by .NET.

			using RSA CaKey = RSA.Create(2048);
			System.Security.Cryptography.X509Certificates.CertificateRequest CaRequest = new(
				"CN=Unit Test CA", CaKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

			CaRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
			CaRequest.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(CaRequest.PublicKey, false));

			using X509Certificate2 Ca = CaRequest.CreateSelfSigned(notBefore, notAfter);

			using ECDsa Key = ECDsa.Create(ECCurve.NamedCurves.nistP256);
			System.Security.Cryptography.X509Certificates.CertificateRequest Request = new(
				"CN=example.org", Key, HashAlgorithmName.SHA256);
			SubjectAlternativeNameBuilder AltNamesBuilder = new();

			AltNamesBuilder.AddDnsName("example.org");

			Request.CertificateExtensions.Add(AltNamesBuilder.Build());
			Request.CertificateExtensions.Add(X509AuthorityKeyIdentifierExtension.CreateFromCertificate(
				Ca, true, true));
			Request.CertificateExtensions.Add(CertificateRevocationListBuilder.BuildCrlDistributionPointExtension(
				["http://example.org/ca.crl"], false));
			Request.CertificateExtensions.Add(new X509AuthorityInformationAccessExtension(
				["http://ocsp.example.org/"], ["http://example.org/ca.cer"], false));

			using X509Certificate2 DotNetCertificate = Request.Create(Ca.SubjectName,
				X509SignatureGenerator.CreateForRSA(CaKey, RSASignaturePadding.Pkcs1),
				notBefore, notAfter, [0x05, 0x06]);

			byte[] Encoded = DotNetCertificate.RawData;
			Certificate CaCertificate = Decode(Ca.RawData);
			Certificate Certificate = Decode(Encoded);
			TBSCertificate Tbs = Certificate.toBeSigned;

			Assert.AreEqual("Unit Test CA", CertificateRequestTests.GetString(Tbs.issuer, "2.5.4.3"));
			Assert.AreEqual("example.org", CertificateRequestTests.GetString(Tbs.subject, "2.5.4.3"));
			Assert.AreEqual(CaCertificate.toBeSigned.subject, Tbs.issuer);

			// The parameter of the public key algorithm is the named curve.

			Assert.AreEqual("1.2.840.10045.2.1", Tbs.subjectPublicKeyInfo.algorithm.algorithm.Oid);   // id-ecPublicKey
			Assert.AreEqual("1.2.840.10045.3.1.7",
				CertificateRequestTests.GetNamedCurve(Tbs.subjectPublicKeyInfo.algorithm.parameters).Oid);  // secp256r1

			// Authority Key Identifier, referencing the issuer.

			Extension Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_authorityKeyIdentifier);

			AuthorityKeyIdentifier AuthorityKeyIdentifier = Extension.extnValue as AuthorityKeyIdentifier;
			Assert.IsNotNull(AuthorityKeyIdentifier);

			Extension = CertificateRequestTests.GetExtension(CaCertificate.toBeSigned.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_subjectKeyIdentifier);

			SubjectKeyIdentifierValue CaKeyIdentifier = Extension.extnValue as SubjectKeyIdentifierValue;
			Assert.IsNotNull(CaKeyIdentifier);
			Assert.AreEqual(Convert.ToHexString(CaKeyIdentifier.Value),
				Convert.ToHexString(AuthorityKeyIdentifier.keyIdentifier));

			Assert.AreEqual(1, AuthorityKeyIdentifier.authorityCertIssuer.Length);
			Assert.AreEqual(GeneralName._Options.directoryName, AuthorityKeyIdentifier.authorityCertIssuer[0]._choice);
			Assert.AreEqual(CaCertificate.toBeSigned.issuer, AuthorityKeyIdentifier.authorityCertIssuer[0].directoryName);
			Assert.AreEqual(CaCertificate.toBeSigned.serialNumber, AuthorityKeyIdentifier.authorityCertSerialNumber);

			// CRL Distribution Points

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_cRLDistributionPoints);

			CRLDistPointsSyntaxValue DistributionPoints = Extension.extnValue as CRLDistPointsSyntaxValue;
			Assert.IsNotNull(DistributionPoints);
			Assert.AreEqual(1, DistributionPoints.Value.Length);

			DistributionPointName DistributionPoint = DistributionPoints.Value[0].distributionPoint;
			Assert.AreEqual(DistributionPointName._Options.fullName, DistributionPoint._choice);
			Assert.AreEqual(1, DistributionPoint.fullName.Length);
			Assert.AreEqual("http://example.org/ca.crl", DistributionPoint.fullName[0].uniformResourceIdentifier);

			// Authority Information Access

			Extension = CertificateRequestTests.GetExtension(Tbs.extensions,
				Certificates.PkiPmiExternalDataTypes._DefinedValues.id_pe_authorityInfoAccess);

			AuthorityInfoAccessSyntaxValue AuthorityInformationAccess = Extension.extnValue as AuthorityInfoAccessSyntaxValue;
			Assert.IsNotNull(AuthorityInformationAccess);
			Assert.AreEqual(2, AuthorityInformationAccess.Value.Length);
			Assert.AreEqual("1.3.6.1.5.5.7.48.1", AuthorityInformationAccess.Value[0].accessMethod.Oid);     // id-ad-ocsp
			Assert.AreEqual("http://ocsp.example.org/", AuthorityInformationAccess.Value[0].accessLocation.uniformResourceIdentifier);
			Assert.AreEqual("1.3.6.1.5.5.7.48.2", AuthorityInformationAccess.Value[1].accessMethod.Oid);     // id-ad-caIssuers
			Assert.AreEqual("http://example.org/ca.cer", AuthorityInformationAccess.Value[1].accessLocation.uniformResourceIdentifier);

			// The signature is verified using the public key of the issuer.

			Certificates.PKCS_1.RSAPublicKey IssuerKey = Certificates.PKCS_1.RSAPublicKey.Create(new AsnReader(
				CaCertificate.toBeSigned.subjectPublicKeyInfo.subjectPublicKey, AsnEncodingRules.DER));

			using RSA IssuerRsa = RSA.Create(new RSAParameters()
			{
				Modulus = IssuerKey.modulus.ToByteArray(true, true),
				Exponent = IssuerKey.publicExponent.ToByteArray(true, true)
			});

			Assert.AreEqual(Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption,
				Certificate.algorithmIdentifier.algorithm);
			Assert.IsTrue(IssuerRsa.VerifyData(CertificateRequestTests.Encode(Tbs), Certificate.signature,
				HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(CertificateRequestTests.Encode(Certificate)));
		}

		[TestMethod]
		public void Test_03_Decode_RFC5280()
		{
			// The ASN.1 modules of RFC 5280 (1988 syntax) do not identify the types of
			// extension values, or of attribute values. Algorithm parameters (ANY DEFINED
			// BY) are decoded using any identifiable type supporting the Object
			// Identifier of the algorithm.

			using RSA RSA = RSA.Create(2048);
			System.Security.Cryptography.X509Certificates.CertificateRequest Request = new(
				"CN=Unit Test", RSA, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

			Request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, true, 2, true));

			using X509Certificate2 DotNetCertificate = Request.CreateSelfSigned(notBefore, notAfter);

			byte[] Encoded = DotNetCertificate.RawData;
			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			Certificates.PKIX1Explicit88.Certificate Certificate = Certificates.PKIX1Explicit88.Certificate.Create(Reader);
			Reader.ThrowIfNotEmpty();

			Certificates.PKIX1Explicit88.TBSCertificate Tbs = Certificate.tbsCertificate;

			Assert.AreEqual(Certificates.PKIX1Explicit88.Version.v3, Tbs.version);
			Assert.IsInstanceOfType(Tbs.subjectPublicKeyInfo.algorithm.parameters, typeof(rsaEncryptionAlgorithm.TypeValue));
			Assert.IsInstanceOfType(Certificate.signatureAlgorithm.parameters, typeof(sha256RSA.TypeValue));
			Assert.AreEqual(1, Tbs.extensions.Length);

			Certificates.PKIX1Explicit88.Extension Extension = Tbs.extensions[0];
			Assert.AreEqual(Certificates.PKIX1Implicit88._DefinedValues.id_ce_basicConstraints, Extension.extnID);

			Certificates.PKIX1Implicit88.BasicConstraints BasicConstraints =
				Certificates.PKIX1Implicit88.BasicConstraints.Create(new AsnReader(Extension.extnValue,
				AsnEncodingRules.DER));

			Assert.AreEqual(true, BasicConstraints.cA);
			Assert.AreEqual(new BigInteger(2), BasicConstraints.pathLenConstraint);

			Assert.AreEqual(Convert.ToHexString(Encoded), Convert.ToHexString(CertificateRequestTests.Encode(Certificate)));
		}

		[TestMethod]
		public void Test_04_Encode()
		{
			// Certificate created using the classes generated from the ASN.1 definitions,
			// issued by a Certificate Authority created by .NET.

			using RSA CaKey = RSA.Create(2048);
			System.Security.Cryptography.X509Certificates.CertificateRequest CaRequest = new(
				"CN=Unit Test CA", CaKey, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

			CaRequest.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, false, 0, true));
			CaRequest.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign, true));
			CaRequest.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(CaRequest.PublicKey, false));

			using X509Certificate2 Ca = CaRequest.CreateSelfSigned(notBefore, notAfter);

			Certificate CaCertificate = Decode(Ca.RawData);
			Extension CaKeyIdentifier = CertificateRequestTests.GetExtension(CaCertificate.toBeSigned.extensions,
				Certificates.CertificateExtensions._DefinedValues.id_ce_subjectKeyIdentifier);

			using RSA Key = RSA.Create(2048);
			RSAParameters Parameters = Key.ExportParameters(false);
			byte[] PublicKey = CertificateRequestTests.Encode(new Certificates.PKCS_1.RSAPublicKey()
			{
				modulus = new BigInteger(Parameters.Modulus, true, true),
				publicExponent = new BigInteger(Parameters.Exponent, true, true)
			});

			TBSCertificate Tbs = new()
			{
				version = Certificates.AuthenticationFramework.Version.v3,
				serialNumber = 0x01020304,
				signature = Sha256WithRsaEncryption(),
				issuer = CaCertificate.toBeSigned.subject,
				validity = new Validity()
				{
					notBefore = new Time() { _choice = Time._Options.utcTime, utcTime = notBefore },
					notAfter = new Time() { _choice = Time._Options.generalizedTime, generalizedTime = notAfter }
				},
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
								@value = CertificateRequestTests.DirectoryString("Example")
							}
						],
						[
							new AttributeTypeAndValue()
							{
								type = Certificates.UsefulDefinitions._DefinedValues.id_at_commonName,
								@value = CertificateRequestTests.DirectoryString("example.org")
							}
						]
					]
				},
				subjectPublicKeyInfo = new SubjectPublicKeyInfo()
				{
					algorithm = new AlgorithmIdentifier()
					{
						algorithm = Certificates.AlgorithmObjectIdentifiers._DefinedValues.rsaEncryption,
						parameters = new rsaEncryptionAlgorithm.TypeValue()
					},
					subjectPublicKey = PublicKey
				},
				extensions =
				[
					new Extension()
					{
						extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_keyUsage,
						critical = true,
						extnValue = new KeyUsageValue()
						{
							Value = Certificates.CertificateExtensions.KeyUsage.digitalSignature |
								Certificates.CertificateExtensions.KeyUsage.keyEncipherment
						}
					},
					new Extension()
					{
						extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_extKeyUsage,
						extnValue = new extKeyUsage.ExtnTypeValue()
						{
							Value = [new ObjectId("1.3.6.1.5.5.7.3.1")]     // id-kp-serverAuth
						}
					},
					new Extension()
					{
						extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_subjectKeyIdentifier,
						extnValue = new SubjectKeyIdentifierValue() { Value = SHA1.HashData(PublicKey) }
					},
					new Extension()
					{
						extnId = Certificates.CertificateExtensions._DefinedValues.id_ce_authorityKeyIdentifier,
						extnValue = new AuthorityKeyIdentifier()
						{
							keyIdentifier = ((SubjectKeyIdentifierValue)CaKeyIdentifier.extnValue).Value
						}
					},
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
					}
				]
			};

			Certificate Certificate = new()
			{
				toBeSigned = Tbs,
				algorithmIdentifier = Sha256WithRsaEncryption(),
				signature = CaKey.SignData(CertificateRequestTests.Encode(Tbs), HashAlgorithmName.SHA256,
					RSASignaturePadding.Pkcs1)
			};

			byte[] Encoded = CertificateRequestTests.Encode(Certificate);

			// The certificate is loaded by .NET.

			using X509Certificate2 DotNetCertificate = new(Encoded);

			Assert.AreEqual("CN=example.org, O=Example, C=SE", DotNetCertificate.Subject);
			Assert.AreEqual("CN=Unit Test CA", DotNetCertificate.Issuer);
			Assert.AreEqual("01020304", DotNetCertificate.SerialNumber);
			Assert.AreEqual(3, DotNetCertificate.Version);
			Assert.AreEqual(notBefore.UtcDateTime, DotNetCertificate.NotBefore.ToUniversalTime());
			Assert.AreEqual(notAfter.UtcDateTime, DotNetCertificate.NotAfter.ToUniversalTime());

			using (RSA DotNetPublicKey = DotNetCertificate.GetRSAPublicKey())
			{
				Assert.AreEqual(Convert.ToHexString(Parameters.Modulus),
					Convert.ToHexString(DotNetPublicKey.ExportParameters(false).Modulus));
			}

			X509Extension DotNetExtension = DotNetCertificate.Extensions["2.5.29.15"];
			X509KeyUsageExtension KeyUsage = new(DotNetExtension, DotNetExtension.Critical);

			Assert.IsTrue(KeyUsage.Critical);
			Assert.AreEqual(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.KeyEncipherment,
				KeyUsage.KeyUsages);

			DotNetExtension = DotNetCertificate.Extensions["2.5.29.37"];
			X509EnhancedKeyUsageExtension ExtendedKeyUsage = new(DotNetExtension, DotNetExtension.Critical);

			Assert.AreEqual(1, ExtendedKeyUsage.EnhancedKeyUsages.Count);
			Assert.AreEqual("1.3.6.1.5.5.7.3.1", ExtendedKeyUsage.EnhancedKeyUsages[0].Value);

			DotNetExtension = DotNetCertificate.Extensions["2.5.29.14"];
			X509SubjectKeyIdentifierExtension SubjectKeyIdentifier = new(DotNetExtension, DotNetExtension.Critical);

			Assert.AreEqual(Convert.ToHexString(SHA1.HashData(PublicKey)), SubjectKeyIdentifier.SubjectKeyIdentifier);

			X509SubjectAlternativeNameExtension AltNames = new(DotNetCertificate.Extensions["2.5.29.17"].RawData);

			Assert.AreEqual("example.org, www.example.org", string.Join(", ", AltNames.EnumerateDnsNames()));

			// .NET validates the signature of the certificate, when building a certificate
			// chain to the Certificate Authority.

			using X509Chain Chain = new();

			Chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
			Chain.ChainPolicy.CustomTrustStore.Add(Ca);
			Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
			Chain.ChainPolicy.VerificationTime = notBefore.AddDays(1).UtcDateTime;

			Assert.IsTrue(Chain.Build(DotNetCertificate), GetChainStatus(Chain));

			// Decoding the encoded certificate results in an equal object.

			Assert.AreEqual(Certificate, Decode(Encoded));
		}

		private static Certificate Decode(byte[] Encoded)
		{
			AsnReader Reader = new(Encoded, AsnEncodingRules.DER);
			Certificate Result = Certificate.Create(Reader);
			Reader.ThrowIfNotEmpty();

			return Result;
		}

		private static AlgorithmIdentifier Sha256WithRsaEncryption()
		{
			return new AlgorithmIdentifier()
			{
				algorithm = Certificates.AlgorithmObjectIdentifiers._DefinedValues.sha256WithRSAEncryption,
				parameters = new sha256RSA.TypeValue()
			};
		}

		private static string GetChainStatus(X509Chain Chain)
		{
			string[] Status = new string[Chain.ChainStatus.Length];
			int i = 0;

			foreach (X509ChainStatus Item in Chain.ChainStatus)
				Status[i++] = Item.StatusInformation;

			return string.Join(" ", Status);
		}
	}
}
