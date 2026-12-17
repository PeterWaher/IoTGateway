using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.PkiPmiExternalDataTypes;
using Waher.Security.PKCS.Certificates.SupportedInformationObjects;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\CertificateExtensions.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.CertificateExtensions
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_ce_certificatePolicies = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 32);
		public static readonly Asn1.ObjectId anyPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_certificatePolicies, 0);
		public static readonly Asn1.ObjectId id_ce_subjectDirectoryAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 9);
		public static readonly Asn1.ObjectId id_ce_subjectKeyIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 14);
		public static readonly Asn1.ObjectId id_ce_keyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 15);
		public static readonly Asn1.ObjectId id_ce_privateKeyUsagePeriod = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 16);
		public static readonly Asn1.ObjectId id_ce_subjectAltName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 17);
		public static readonly Asn1.ObjectId id_ce_issuerAltName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 18);
		public static readonly Asn1.ObjectId id_ce_basicConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 19);
		public static readonly Asn1.ObjectId id_ce_cRLNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 20);
		public static readonly Asn1.ObjectId id_ce_reasonCode = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 21);
		public static readonly Asn1.ObjectId id_ce_holdInstructionCode = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 23);
		public static readonly Asn1.ObjectId id_ce_invalidityDate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 24);
		public static readonly Asn1.ObjectId id_ce_deltaCRLIndicator = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 27);
		public static readonly Asn1.ObjectId id_ce_issuingDistributionPoint = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 28);
		public static readonly Asn1.ObjectId id_ce_certificateIssuer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 29);
		public static readonly Asn1.ObjectId id_ce_nameConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 30);
		public static readonly Asn1.ObjectId id_ce_cRLDistributionPoints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 31);
		public static readonly Asn1.ObjectId id_ce_policyMappings = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 33);
		public static readonly Asn1.ObjectId id_ce_authorityKeyIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 35);
		public static readonly Asn1.ObjectId id_ce_policyConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 36);
		public static readonly Asn1.ObjectId id_ce_extKeyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 37);
		public static readonly Asn1.ObjectId id_ce_cRLStreamIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 40);
		public static readonly Asn1.ObjectId id_ce_cRLScope = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 44);
		public static readonly Asn1.ObjectId id_ce_statusReferrals = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 45);
		public static readonly Asn1.ObjectId id_ce_freshestCRL = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 46);
		public static readonly Asn1.ObjectId id_ce_orderedList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 47);
		public static readonly Asn1.ObjectId id_ce_baseUpdateTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 51);
		public static readonly Asn1.ObjectId id_ce_deltaInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 53);
		public static readonly Asn1.ObjectId id_ce_inhibitAnyPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 54);
		public static readonly Asn1.ObjectId id_ce_toBeRevoked = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 58);
		public static readonly Asn1.ObjectId id_ce_revokedGroups = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 59);
		public static readonly Asn1.ObjectId id_ce_expiredCertsOnCRL = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 60);
		public static readonly Asn1.ObjectId id_ce_aAissuingDistributionPoint = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 63);
		public static readonly Asn1.ObjectId id_ce_authorizationValidation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 70);
		public static readonly Asn1.ObjectId id_ce_protRestrict = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 71);
		public static readonly Asn1.ObjectId id_ce_subjectAltPublicKeyInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 72);
		public static readonly Asn1.ObjectId id_ce_altSignatureAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 73);
		public static readonly Asn1.ObjectId id_ce_altSignatureValue = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 74);
		public static readonly Asn1.ObjectId id_ce_associatedInformation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 75);
		public static readonly Asn1.ObjectId id_mr_certificateExactMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 34);
		public static readonly Asn1.ObjectId id_mr_certificateMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 35);
		public static readonly Asn1.ObjectId id_mr_certificatePairExactMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 36);
		public static readonly Asn1.ObjectId id_mr_certificatePairMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 37);
		public static readonly Asn1.ObjectId id_mr_certificateListExactMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 38);
		public static readonly Asn1.ObjectId id_mr_certificateListMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 39);
		public static readonly Asn1.ObjectId id_mr_algorithmIdentifierMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 40);
		public static readonly Asn1.ObjectId id_mr_policyMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 60);
		public static readonly Asn1.ObjectId id_mr_pkiPathMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 62);
		public static readonly Asn1.ObjectId id_mr_enhancedCertificateMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 65);
		public static readonly Asn1.ObjectId id_ldx_certExactAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 1);
		public static readonly Asn1.ObjectId id_ldx_certAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 2);
		public static readonly Asn1.ObjectId id_ldx_certPairExactAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 3);
		public static readonly Asn1.ObjectId id_ldx_certPairAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 4);
		public static readonly Asn1.ObjectId id_ldx_certListExactAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 5);
		public static readonly Asn1.ObjectId id_ldx_certListAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 6);
		public static readonly Asn1.ObjectId id_ldx_algorithmIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ldx, 7);
		public static readonly Asn1.Construct.ISet authorityCertIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static CERT_POLICY_QUALIFIER[] SupportedPolicyQualifiers = new CERT_POLICY_QUALIFIER[]
		{
		};
		public static readonly Asn1.Construct.ISet policyQualifiersSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet serialNumberInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet pathLenConstraintInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet minimumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet maximumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet permittedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet excludedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet requireExplicitPolicyInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet inhibitPolicyMappingInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeInSet2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fullNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameRelativeToCRLIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet cRLStreamIdentifierInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet cRLNumberInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet nameSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet cRLScopeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeInSet3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeSize8 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet serialNumbersSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize10 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet cRLIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize11 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet policySize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet minCRLNumberInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet maxCRLNumberInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet AssertionTypeInSet = new Asn1.Construct.Complement(new Asn1.Construct.AllValues(), new Asn1.Construct.SingleValue<EnhancedCertificateAssertion>(new EnhancedCertificateAssertion() { }));
		public static readonly Asn1.Construct.ISet pathToNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class authorityKeyIdentifier : EXTENSION
	{
		public authorityKeyIdentifier()
		{
			this.ExtnType = new AuthorityKeyIdentifier();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_authorityKeyIdentifier;
		}

		public new static authorityKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			authorityKeyIdentifier _Result = new authorityKeyIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out authorityKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new authorityKeyIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AuthorityKeyIdentifier : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public byte[] keyIdentifier;
		public GeneralName[] authorityCertIssuer;
		public System.Numerics.BigInteger? authorityCertSerialNumber;

		public static AuthorityKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			AuthorityKeyIdentifier _Result = new AuthorityKeyIdentifier();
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
			TryReadOctetStringImplicit(Reader, 0, this.keyIdentifier, out this.keyIdentifier);
			TryReadArrayImplicit<GeneralName>(Reader, 1, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.authorityCertIssuer, out this.authorityCertIssuer);
			if (!(this.authorityCertIssuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.authorityCertIssuer, _DefinedValues.authorityCertIssuerSize)))
					throw new Asn1F.AsnContentException("authorityCertIssuer out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 2, this.authorityCertSerialNumber, out this.authorityCertSerialNumber);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthorityKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AuthorityKeyIdentifier();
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
				if (!(this.keyIdentifier is null))
					WriteOctetStringImplicit(Writer, 0, this.keyIdentifier);
				if (!(this.authorityCertIssuer is null))
				{
					if (!(Asn1.Construct.CheckSize(this.authorityCertIssuer, _DefinedValues.authorityCertIssuerSize)))
						throw new Asn1F.AsnContentException("authorityCertIssuer out of bounds.");
				}
				if (!(this.authorityCertIssuer is null))
					WriteArrayImplicit(Writer, 1, this.authorityCertIssuer, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				if (this.authorityCertSerialNumber.HasValue)
					WriteIntegerImplicit(Writer, 2, this.authorityCertSerialNumber.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthorityKeyIdentifier _Typed)) return false;
			if (this.GetType() == typeof(AuthorityKeyIdentifier) && Object.GetType() != typeof(AuthorityKeyIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.keyIdentifier, _Typed.keyIdentifier)) return false;
			if (!AreEqual(this.authorityCertIssuer, _Typed.authorityCertIssuer)) return false;
			if (!AreEqual(this.authorityCertSerialNumber, _Typed.authorityCertSerialNumber)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authorityCertIssuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authorityCertSerialNumber);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.35":   // authorityKeyIdentifier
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

	public partial class subjectKeyIdentifier : EXTENSION
	{
		public subjectKeyIdentifier()
		{
			this.ExtnType = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_subjectKeyIdentifier;
		}

		public new static subjectKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			subjectKeyIdentifier _Result = new subjectKeyIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectKeyIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SubjectKeyIdentifierValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public byte[] Value;

		public static SubjectKeyIdentifierValue Create(Asn1F.AsnReader Reader)
		{
			SubjectKeyIdentifierValue _Result = new SubjectKeyIdentifierValue();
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
			if (!(Object is SubjectKeyIdentifierValue _Typed)) return false;
			if (this.GetType() == typeof(SubjectKeyIdentifierValue) && Object.GetType() != typeof(SubjectKeyIdentifierValue)) return Object.Equals(this);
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
				case "2.5.29.14":   // subjectKeyIdentifier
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

	public partial class keyUsage : EXTENSION
	{
		public keyUsage()
		{
			this.ExtnType = default(KeyUsage);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_keyUsage;
		}

		public new static keyUsage Create(Asn1F.AsnReader Reader)
		{
			keyUsage _Result = new keyUsage();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out keyUsage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new keyUsage();
			_Result.Read(Reader);
			return true;
		}
	}

	[System.Flags]
	public enum KeyUsage
	{
		digitalSignature = 1,
		contentCommitment = 2,
		keyEncipherment = 4,
		dataEncipherment = 8,
		keyAgreement = 16,
		keyCertSign = 32,
		cRLSign = 64,
		encipherOnly = 128,
		decipherOnly = 256
	}

	public partial class KeyUsageValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public KeyUsage Value;

		public static KeyUsageValue Create(Asn1F.AsnReader Reader)
		{
			KeyUsageValue _Result = new KeyUsageValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<KeyUsage>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KeyUsageValue _Typed)) return false;
			if (this.GetType() == typeof(KeyUsageValue) && Object.GetType() != typeof(KeyUsageValue)) return Object.Equals(this);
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
				case "2.5.29.15":   // keyUsage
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

	public partial class extKeyUsage : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public Asn1.ObjectId[] Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue _Typed)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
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
					case "2.5.29.37":   // extKeyUsage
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

		public extKeyUsage()
		{
			this.ExtnType = default(Asn1.ObjectId[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_extKeyUsage;
		}

		public new static extKeyUsage Create(Asn1F.AsnReader Reader)
		{
			extKeyUsage _Result = new extKeyUsage();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extKeyUsage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extKeyUsage();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class privateKeyUsagePeriod : EXTENSION
	{
		public privateKeyUsagePeriod()
		{
			this.ExtnType = new PrivateKeyUsagePeriod();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_privateKeyUsagePeriod;
		}

		public new static privateKeyUsagePeriod Create(Asn1F.AsnReader Reader)
		{
			privateKeyUsagePeriod _Result = new privateKeyUsagePeriod();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out privateKeyUsagePeriod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new privateKeyUsagePeriod();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PrivateKeyUsagePeriod : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.DateTimeOffset? notBefore;
		public System.DateTimeOffset? notAfter;

		public static PrivateKeyUsagePeriod Create(Asn1F.AsnReader Reader)
		{
			PrivateKeyUsagePeriod _Result = new PrivateKeyUsagePeriod();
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
			TryReadGeneralizedTimeImplicit(Reader, 0, this.notBefore, out this.notBefore);
			TryReadGeneralizedTimeImplicit(Reader, 1, this.notAfter, out this.notAfter);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateKeyUsagePeriod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateKeyUsagePeriod();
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
				if (this.notBefore.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 0, this.notBefore.Value);
				if (this.notAfter.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 1, this.notAfter.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateKeyUsagePeriod _Typed)) return false;
			if (this.GetType() == typeof(PrivateKeyUsagePeriod) && Object.GetType() != typeof(PrivateKeyUsagePeriod)) return Object.Equals(this);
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.16":   // privateKeyUsagePeriod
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

	public partial class certificatePolicies : EXTENSION
	{
		public certificatePolicies()
		{
			this.ExtnType = default(PolicyInformation[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_certificatePolicies;
		}

		public new static certificatePolicies Create(Asn1F.AsnReader Reader)
		{
			certificatePolicies _Result = new certificatePolicies();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificatePolicies _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificatePolicies();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificatePoliciesSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public PolicyInformation[] Value;

		public static CertificatePoliciesSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			CertificatePoliciesSyntaxValue _Result = new CertificatePoliciesSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<PolicyInformation>(Reader, (Asn1F.AsnReader _Reader1, out PolicyInformation _Item1) => PolicyInformation.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, PolicyInformation _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificatePoliciesSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(CertificatePoliciesSyntaxValue) && Object.GetType() != typeof(CertificatePoliciesSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.32":   // certificatePolicies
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

	public partial class PolicyInformation : Asn1.Construct
	{
		public Asn1.ObjectId policyIdentifier;
		public PolicyQualifierInfo[] policyQualifiers;

		public static PolicyInformation Create(Asn1F.AsnReader Reader)
		{
			PolicyInformation _Result = new PolicyInformation();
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
			this.policyIdentifier = ReadObjectId(Reader);
			TryReadSequenceOf<PolicyQualifierInfo>(Reader, (Asn1F.AsnReader _Reader1, out PolicyQualifierInfo _Item1) => PolicyQualifierInfo.TryCreate(_Reader1, out _Item1), this.policyQualifiers, out this.policyQualifiers);
			if (!(this.policyQualifiers is null))
			{
				if (!(Asn1.Construct.CheckSize(this.policyQualifiers, _DefinedValues.policyQualifiersSize)))
					throw new Asn1F.AsnContentException("policyQualifiers out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicyInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicyInformation();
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
				WriteObjectId(Writer, this.policyIdentifier);
				if (!(this.policyQualifiers is null))
				{
					if (!(Asn1.Construct.CheckSize(this.policyQualifiers, _DefinedValues.policyQualifiersSize)))
						throw new Asn1F.AsnContentException("policyQualifiers out of bounds.");
				}
				if (!(this.policyQualifiers is null))
					WriteArray(Writer, this.policyQualifiers, (Asn1F.AsnWriter _Writer1, PolicyQualifierInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicyInformation _Typed)) return false;
			if (this.GetType() == typeof(PolicyInformation) && Object.GetType() != typeof(PolicyInformation)) return Object.Equals(this);
			if (!AreEqual(this.policyIdentifier, _Typed.policyIdentifier)) return false;
			if (!AreEqual(this.policyQualifiers, _Typed.policyQualifiers)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.policyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.policyQualifiers);
			return _Result;
		}
	}

	public partial class PolicyQualifierInfo : Asn1.Construct
	{
		public Asn1.ObjectId policyQualifierId;
		public ICERT_POLICY_QUALIFIER_Qualifier qualifier;
		public byte[] _rawqualifier;

		public static PolicyQualifierInfo Create(Asn1F.AsnReader Reader)
		{
			PolicyQualifierInfo _Result = new PolicyQualifierInfo();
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
			this.policyQualifierId = ReadObjectId(Reader);
			TryReadEncoded(Reader, this._rawqualifier, out this._rawqualifier);

			this.qualifier = DecodeIdentifiable<ICERT_POLICY_QUALIFIER_Qualifier>(this.policyQualifierId, this._rawqualifier, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicyQualifierInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicyQualifierInfo();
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
				WriteObjectId(Writer, this.policyQualifierId);
				if (!(this.qualifier is null) || !(this._rawqualifier is null))
					WriteEncoded(Writer, EncodeIdentifiable(this.qualifier, this._rawqualifier, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicyQualifierInfo _Typed)) return false;
			if (this.GetType() == typeof(PolicyQualifierInfo) && Object.GetType() != typeof(PolicyQualifierInfo)) return Object.Equals(this);
			if (!AreEqual(this.policyQualifierId, _Typed.policyQualifierId)) return false;
			if (!AreEqualIdentifiable(this.qualifier, this._rawqualifier, _Typed.qualifier, _Typed._rawqualifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.policyQualifierId);
			return _Result;
		}
	}

	public partial class CERT_POLICY_QUALIFIER : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Qualifier;

		public CERT_POLICY_QUALIFIER()
		{
		}

		public static CERT_POLICY_QUALIFIER Create(Asn1F.AsnReader Reader)
		{
			CERT_POLICY_QUALIFIER _Result = new CERT_POLICY_QUALIFIER();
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
			this.id = ReadObjectIdImplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Qualifier, out this.Qualifier);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CERT_POLICY_QUALIFIER _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CERT_POLICY_QUALIFIER();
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
				WriteObjectIdImplicit(Writer, 0, this.id);
				if (!(this.Qualifier is null))
					WriteAnyExplicit(Writer, 1, this.Qualifier);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CERT_POLICY_QUALIFIER _Typed)) return false;
			if (this.GetType() == typeof(CERT_POLICY_QUALIFIER) && Object.GetType() != typeof(CERT_POLICY_QUALIFIER)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Qualifier, _Typed.Qualifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Qualifier);
			return _Result;
		}
	}

	public interface ICERT_POLICY_QUALIFIER_Qualifier : Asn1.IIdentifiableType
	{
	}

	public abstract partial class CERT_POLICY_QUALIFIER_Qualifier : Asn1.IdentifiableType, ICERT_POLICY_QUALIFIER_Qualifier
	{
	}

	public partial class policyMappings : EXTENSION
	{
		public policyMappings()
		{
			this.ExtnType = default(PolicyMappingsSyntaxSeq[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_policyMappings;
		}

		public new static policyMappings Create(Asn1F.AsnReader Reader)
		{
			policyMappings _Result = new policyMappings();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out policyMappings _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new policyMappings();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PolicyMappingsSyntaxSeq : Asn1.Construct
	{
		public Asn1.ObjectId issuerDomainPolicy;
		public Asn1.ObjectId subjectDomainPolicy;

		public static PolicyMappingsSyntaxSeq Create(Asn1F.AsnReader Reader)
		{
			PolicyMappingsSyntaxSeq _Result = new PolicyMappingsSyntaxSeq();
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
			this.issuerDomainPolicy = ReadObjectId(Reader);
			this.subjectDomainPolicy = ReadObjectId(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicyMappingsSyntaxSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicyMappingsSyntaxSeq();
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
				WriteObjectId(Writer, this.issuerDomainPolicy);
				WriteObjectId(Writer, this.subjectDomainPolicy);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicyMappingsSyntaxSeq _Typed)) return false;
			if (this.GetType() == typeof(PolicyMappingsSyntaxSeq) && Object.GetType() != typeof(PolicyMappingsSyntaxSeq)) return Object.Equals(this);
			if (!AreEqual(this.issuerDomainPolicy, _Typed.issuerDomainPolicy)) return false;
			if (!AreEqual(this.subjectDomainPolicy, _Typed.subjectDomainPolicy)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerDomainPolicy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectDomainPolicy);
			return _Result;
		}
	}

	public partial class PolicyMappingsSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public PolicyMappingsSyntaxSeq[] Value;

		public static PolicyMappingsSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			PolicyMappingsSyntaxValue _Result = new PolicyMappingsSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<PolicyMappingsSyntaxSeq>(Reader, (Asn1F.AsnReader _Reader1, out PolicyMappingsSyntaxSeq _Item1) => PolicyMappingsSyntaxSeq.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, PolicyMappingsSyntaxSeq _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicyMappingsSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(PolicyMappingsSyntaxValue) && Object.GetType() != typeof(PolicyMappingsSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.33":   // policyMappings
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

	public partial class authorizationValidation : EXTENSION
	{
		public authorizationValidation()
		{
			this.ExtnType = new AvlId();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_authorizationValidation;
		}

		public new static authorizationValidation Create(Asn1F.AsnReader Reader)
		{
			authorizationValidation _Result = new authorizationValidation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out authorizationValidation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new authorizationValidation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AvlId : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Name issuer;
		public System.Numerics.BigInteger? serialNumber;

		public static AvlId Create(Asn1F.AsnReader Reader)
		{
			AvlId _Result = new AvlId();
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
			this.issuer = Name.Create(Reader);
			TryReadInteger(Reader, this.serialNumber, out this.serialNumber);
			if (!(this.serialNumber is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.serialNumber, _DefinedValues.serialNumberInSet)))
					throw new Asn1F.AsnContentException("serialNumber out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AvlId _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AvlId();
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
				this.issuer.Write(Writer);
				if (!(this.serialNumber is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.serialNumber, _DefinedValues.serialNumberInSet)))
						throw new Asn1F.AsnContentException("serialNumber out of bounds.");
				}
				if (this.serialNumber.HasValue)
					WriteInteger(Writer, this.serialNumber.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AvlId _Typed)) return false;
			if (this.GetType() == typeof(AvlId) && Object.GetType() != typeof(AvlId)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.70":   // authorizationValidation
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

	public partial class subjectAltName : EXTENSION
	{
		public subjectAltName()
		{
			this.ExtnType = default(GeneralName[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltName;
		}

		public new static subjectAltName Create(Asn1F.AsnReader Reader)
		{
			subjectAltName _Result = new subjectAltName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectAltName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectAltName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class GeneralNamesValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public GeneralName[] Value;

		public static GeneralNamesValue Create(Asn1F.AsnReader Reader)
		{
			GeneralNamesValue _Result = new GeneralNamesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<GeneralName>(Reader, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is GeneralNamesValue _Typed)) return false;
			if (this.GetType() == typeof(GeneralNamesValue) && Object.GetType() != typeof(GeneralNamesValue)) return Object.Equals(this);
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
				case "2.5.29.17":   // subjectAltName
				case "2.5.29.18":   // issuerAltName
				case "2.5.29.29":   // certificateIssuer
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

	public partial class GeneralName : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public partial class otherNameSeq : Asn1.Construct
		{
			public Asn1.ObjectId type_id;
			public IOTHER_NAME_Type @value;
			public byte[] _rawvalue;

			public static otherNameSeq Create(Asn1F.AsnReader Reader)
			{
				otherNameSeq _Result = new otherNameSeq();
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
				this.type_id = ReadObjectId(Reader);
				this._rawvalue = ReadEncodedExplicit(Reader, 0);

				Reader.ThrowIfNotEmpty();

				this.@value = DecodeIdentifiable<IOTHER_NAME_Type>(this.type_id, this._rawvalue, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out otherNameSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new otherNameSeq();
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
					WriteObjectId(Writer, this.type_id);
					WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.@value, this._rawvalue, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is otherNameSeq _Typed)) return false;
				if (this.GetType() == typeof(otherNameSeq) && Object.GetType() != typeof(otherNameSeq)) return Object.Equals(this);
				if (!AreEqual(this.type_id, _Typed.type_id)) return false;
				if (!AreEqualIdentifiable(this.@value, this._rawvalue, _Typed.@value, _Typed._rawvalue)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.type_id);
				return _Result;
			}
		}

		public enum _Options
		{
			otherName,
			rfc822Name,
			dNSName,
			x400Address,
			directoryName,
			ediPartyName,
			uniformResourceIdentifier,
			iPAddress,
			registeredID
		}

		public _Options _choice;
		public otherNameSeq otherName;
		public string rfc822Name;
		public string dNSName;
		public ORAddress x400Address;
		public Name directoryName;
		public EDIPartyName ediPartyName;
		public string uniformResourceIdentifier;
		public byte[] iPAddress;
		public Asn1.ObjectId registeredID;

		public static GeneralName Create(Asn1F.AsnReader Reader)
		{
			GeneralName _Result = new GeneralName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.otherName = ReadConstructImplicit<otherNameSeq>(Reader, 0);
					this._choice = _Options.otherName;
					break;

				case 129: // CONTEXT SPECIFIC [1]
				case 161: // CONTEXT SPECIFIC [1], constructed
					this.rfc822Name = ReadStringImplicit(Reader, 1, Asn1F.UniversalTagNumber.IA5String);
					this._choice = _Options.rfc822Name;
					break;

				case 130: // CONTEXT SPECIFIC [2]
				case 162: // CONTEXT SPECIFIC [2], constructed
					this.dNSName = ReadStringImplicit(Reader, 2, Asn1F.UniversalTagNumber.IA5String);
					this._choice = _Options.dNSName;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.x400Address = ReadConstructImplicit<ORAddress>(Reader, 3);
					this._choice = _Options.x400Address;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.directoryName = ReadConstructExplicit<Name>(Reader, 4);
					this._choice = _Options.directoryName;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.ediPartyName = ReadConstructImplicit<EDIPartyName>(Reader, 5);
					this._choice = _Options.ediPartyName;
					break;

				case 134: // CONTEXT SPECIFIC [6]
				case 166: // CONTEXT SPECIFIC [6], constructed
					this.uniformResourceIdentifier = ReadStringImplicit(Reader, 6, Asn1F.UniversalTagNumber.IA5String);
					this._choice = _Options.uniformResourceIdentifier;
					break;

				case 135: // CONTEXT SPECIFIC [7]
				case 167: // CONTEXT SPECIFIC [7], constructed
					this.iPAddress = ReadOctetStringImplicit(Reader, 7);
					this._choice = _Options.iPAddress;
					break;

				case 136: // CONTEXT SPECIFIC [8]
					this.registeredID = ReadObjectIdImplicit(Reader, 8);
					this._choice = _Options.registeredID;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out GeneralName _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 129:
				case 130:
				case 134:
				case 135:
				case 136:
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new GeneralName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.otherName:
					if (!(this.otherName is null))
						WriteConstructImplicit(Writer, 0, this.otherName);
					break;

				case _Options.rfc822Name:
					if (!(this.rfc822Name is null))
						WriteStringImplicit(Writer, 1, this.rfc822Name, Asn1F.UniversalTagNumber.IA5String);
					break;

				case _Options.dNSName:
					if (!(this.dNSName is null))
						WriteStringImplicit(Writer, 2, this.dNSName, Asn1F.UniversalTagNumber.IA5String);
					break;

				case _Options.x400Address:
					if (!(this.x400Address is null))
						WriteConstructImplicit(Writer, 3, this.x400Address);
					break;

				case _Options.directoryName:
					if (!(this.directoryName is null))
						WriteConstructExplicit(Writer, 4, this.directoryName);
					break;

				case _Options.ediPartyName:
					if (!(this.ediPartyName is null))
						WriteConstructImplicit(Writer, 5, this.ediPartyName);
					break;

				case _Options.uniformResourceIdentifier:
					if (!(this.uniformResourceIdentifier is null))
						WriteStringImplicit(Writer, 6, this.uniformResourceIdentifier, Asn1F.UniversalTagNumber.IA5String);
					break;

				case _Options.iPAddress:
					if (!(this.iPAddress is null))
						WriteOctetStringImplicit(Writer, 7, this.iPAddress);
					break;

				case _Options.registeredID:
					if (!(this.registeredID is null))
						WriteObjectIdImplicit(Writer, 8, this.registeredID);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is GeneralName _Typed)) return false;
			if (this.GetType() == typeof(GeneralName) && Object.GetType() != typeof(GeneralName)) return Object.Equals(this);
			if (!AreEqual(this.otherName, _Typed.otherName)) return false;
			if (!AreEqual(this.rfc822Name, _Typed.rfc822Name)) return false;
			if (!AreEqual(this.dNSName, _Typed.dNSName)) return false;
			if (!AreEqual(this.x400Address, _Typed.x400Address)) return false;
			if (!AreEqual(this.directoryName, _Typed.directoryName)) return false;
			if (!AreEqual(this.ediPartyName, _Typed.ediPartyName)) return false;
			if (!AreEqual(this.uniformResourceIdentifier, _Typed.uniformResourceIdentifier)) return false;
			if (!AreEqual(this.iPAddress, _Typed.iPAddress)) return false;
			if (!AreEqual(this.registeredID, _Typed.registeredID)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rfc822Name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dNSName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.x400Address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.directoryName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ediPartyName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uniformResourceIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iPAddress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.registeredID);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.64":   // issuedOnBehalfOf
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

	public interface IOTHER_NAME_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class OTHER_NAME_Type : TYPE_IDENTIFIER_Type, IOTHER_NAME_Type
	{
	}

	public partial class EDIPartyName : Asn1.Construct
	{
		public UnboundedDirectoryString nameAssigner;
		public UnboundedDirectoryString partyName;

		public static EDIPartyName Create(Asn1F.AsnReader Reader)
		{
			EDIPartyName _Result = new EDIPartyName();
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
			TryReadConstructExplicit<UnboundedDirectoryString>(Reader, 0, this.nameAssigner, out this.nameAssigner);
			this.partyName = ReadConstructExplicit<UnboundedDirectoryString>(Reader, 1);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EDIPartyName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EDIPartyName();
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
				if (!(this.nameAssigner is null))
					WriteConstructExplicit(Writer, 0, this.nameAssigner);
				WriteConstructExplicit(Writer, 1, this.partyName);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EDIPartyName _Typed)) return false;
			if (this.GetType() == typeof(EDIPartyName) && Object.GetType() != typeof(EDIPartyName)) return Object.Equals(this);
			if (!AreEqual(this.nameAssigner, _Typed.nameAssigner)) return false;
			if (!AreEqual(this.partyName, _Typed.partyName)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameAssigner);
			_Result ^= _Result << 5 ^ CalcHashCode(this.partyName);
			return _Result;
		}
	}

	public partial class issuerAltName : EXTENSION
	{
		public issuerAltName()
		{
			this.ExtnType = default(GeneralName[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_issuerAltName;
		}

		public new static issuerAltName Create(Asn1F.AsnReader Reader)
		{
			issuerAltName _Result = new issuerAltName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuerAltName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuerAltName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subjectDirectoryAttributes : EXTENSION
	{
		public subjectDirectoryAttributes()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_subjectDirectoryAttributes;
		}

		public new static subjectDirectoryAttributes Create(Asn1F.AsnReader Reader)
		{
			subjectDirectoryAttributes _Result = new subjectDirectoryAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectDirectoryAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectDirectoryAttributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributesSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] Value;

		public static AttributesSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			AttributesSyntaxValue _Result = new AttributesSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributesSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(AttributesSyntaxValue) && Object.GetType() != typeof(AttributesSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.9":   // subjectDirectoryAttributes
				case "2.5.29.75":   // associatedInformation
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

	public partial class associatedInformation : EXTENSION
	{
		public associatedInformation()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_associatedInformation;
		}

		public new static associatedInformation Create(Asn1F.AsnReader Reader)
		{
			associatedInformation _Result = new associatedInformation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out associatedInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new associatedInformation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class basicConstraints : EXTENSION
	{
		public basicConstraints()
		{
			this.ExtnType = new BasicConstraintsSyntax();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_basicConstraints;
		}

		public new static basicConstraints Create(Asn1F.AsnReader Reader)
		{
			basicConstraints _Result = new basicConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out basicConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new basicConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class BasicConstraintsSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public bool? cA = false;
		public System.Numerics.BigInteger? pathLenConstraint;

		public static BasicConstraintsSyntax Create(Asn1F.AsnReader Reader)
		{
			BasicConstraintsSyntax _Result = new BasicConstraintsSyntax();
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
			TryReadBoolean(Reader, this.cA, out this.cA);
			TryReadInteger(Reader, this.pathLenConstraint, out this.pathLenConstraint);
			if (!(this.pathLenConstraint is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.pathLenConstraint, _DefinedValues.pathLenConstraintInSet)))
					throw new Asn1F.AsnContentException("pathLenConstraint out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BasicConstraintsSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BasicConstraintsSyntax();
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
				if (this.cA.HasValue && !this.cA.Value.Equals(false))
					WriteBoolean(Writer, this.cA.Value);
				if (!(this.pathLenConstraint is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.pathLenConstraint, _DefinedValues.pathLenConstraintInSet)))
						throw new Asn1F.AsnContentException("pathLenConstraint out of bounds.");
				}
				if (this.pathLenConstraint.HasValue)
					WriteInteger(Writer, this.pathLenConstraint.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BasicConstraintsSyntax _Typed)) return false;
			if (this.GetType() == typeof(BasicConstraintsSyntax) && Object.GetType() != typeof(BasicConstraintsSyntax)) return Object.Equals(this);
			if (!AreEqual(this.cA, _Typed.cA)) return false;
			if (!AreEqual(this.pathLenConstraint, _Typed.pathLenConstraint)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.cA);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pathLenConstraint);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.19":   // basicConstraints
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

	public partial class nameConstraints : EXTENSION
	{
		public nameConstraints()
		{
			this.ExtnType = new NameConstraintsSyntax();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_nameConstraints;
		}

		public new static nameConstraints Create(Asn1F.AsnReader Reader)
		{
			nameConstraints _Result = new nameConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nameConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nameConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class NameConstraintsSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree[] permittedSubtrees;
		public Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree[] excludedSubtrees;

		public static NameConstraintsSyntax Create(Asn1F.AsnReader Reader)
		{
			NameConstraintsSyntax _Result = new NameConstraintsSyntax();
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
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.permittedSubtrees, out this.permittedSubtrees);
			if (!(this.permittedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.permittedSubtrees, _DefinedValues.permittedSubtreesSize)))
					throw new Asn1F.AsnContentException("permittedSubtrees out of bounds.");
			}
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.excludedSubtrees, out this.excludedSubtrees);
			if (!(this.excludedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
					throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NameConstraintsSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NameConstraintsSyntax();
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
				if (!(this.permittedSubtrees is null))
				{
					if (!(Asn1.Construct.CheckSize(this.permittedSubtrees, _DefinedValues.permittedSubtreesSize)))
						throw new Asn1F.AsnContentException("permittedSubtrees out of bounds.");
				}
				if (!(this.permittedSubtrees is null))
					WriteArrayImplicit(Writer, 0, this.permittedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
				if (!(this.excludedSubtrees is null))
				{
					if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
						throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
				}
				if (!(this.excludedSubtrees is null))
					WriteArrayImplicit(Writer, 1, this.excludedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NameConstraintsSyntax _Typed)) return false;
			if (this.GetType() == typeof(NameConstraintsSyntax) && Object.GetType() != typeof(NameConstraintsSyntax)) return Object.Equals(this);
			if (!AreEqual(this.permittedSubtrees, _Typed.permittedSubtrees)) return false;
			if (!AreEqual(this.excludedSubtrees, _Typed.excludedSubtrees)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.permittedSubtrees);
			_Result ^= _Result << 5 ^ CalcHashCode(this.excludedSubtrees);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.30":   // nameConstraints
				case "2.5.29.42":   // delegatedNameConstraints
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

	public partial class GeneralSubtree : Asn1.Construct
	{
		public GeneralName @base;
		public System.Numerics.BigInteger? minimum = 0;
		public System.Numerics.BigInteger? maximum;

		public static Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree _Result = new Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree();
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
			this.@base = GeneralName.Create(Reader);
			TryReadIntegerImplicit(Reader, 0, this.minimum, out this.minimum);
			if (!(this.minimum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
					throw new Asn1F.AsnContentException("minimum out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 1, this.maximum, out this.maximum);
			if (!(this.maximum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
					throw new Asn1F.AsnContentException("maximum out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralSubtree();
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
				this.@base.Write(Writer);
				if (!(this.minimum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
						throw new Asn1F.AsnContentException("minimum out of bounds.");
				}
				if (this.minimum.HasValue && !this.minimum.Value.Equals(0))
					WriteIntegerImplicit(Writer, 0, this.minimum.Value);
				if (!(this.maximum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
						throw new Asn1F.AsnContentException("maximum out of bounds.");
				}
				if (this.maximum.HasValue)
					WriteIntegerImplicit(Writer, 1, this.maximum.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is GeneralSubtree _Typed)) return false;
			if (this.GetType() == typeof(GeneralSubtree) && Object.GetType() != typeof(GeneralSubtree)) return Object.Equals(this);
			if (!AreEqual(this.@base, _Typed.@base)) return false;
			if (!AreEqual(this.minimum, _Typed.minimum)) return false;
			if (!AreEqual(this.maximum, _Typed.maximum)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@base);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minimum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maximum);
			return _Result;
		}
	}

	public partial class policyConstraints : EXTENSION
	{
		public policyConstraints()
		{
			this.ExtnType = new PolicyConstraintsSyntax();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_policyConstraints;
		}

		public new static policyConstraints Create(Asn1F.AsnReader Reader)
		{
			policyConstraints _Result = new policyConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out policyConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new policyConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PolicyConstraintsSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.Numerics.BigInteger? requireExplicitPolicy;
		public System.Numerics.BigInteger? inhibitPolicyMapping;

		public static PolicyConstraintsSyntax Create(Asn1F.AsnReader Reader)
		{
			PolicyConstraintsSyntax _Result = new PolicyConstraintsSyntax();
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
			TryReadIntegerImplicit(Reader, 0, this.requireExplicitPolicy, out this.requireExplicitPolicy);
			if (!(this.requireExplicitPolicy is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.requireExplicitPolicy, _DefinedValues.requireExplicitPolicyInSet)))
					throw new Asn1F.AsnContentException("requireExplicitPolicy out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 1, this.inhibitPolicyMapping, out this.inhibitPolicyMapping);
			if (!(this.inhibitPolicyMapping is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.inhibitPolicyMapping, _DefinedValues.inhibitPolicyMappingInSet)))
					throw new Asn1F.AsnContentException("inhibitPolicyMapping out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicyConstraintsSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicyConstraintsSyntax();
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
				if (!(this.requireExplicitPolicy is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.requireExplicitPolicy, _DefinedValues.requireExplicitPolicyInSet)))
						throw new Asn1F.AsnContentException("requireExplicitPolicy out of bounds.");
				}
				if (this.requireExplicitPolicy.HasValue)
					WriteIntegerImplicit(Writer, 0, this.requireExplicitPolicy.Value);
				if (!(this.inhibitPolicyMapping is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.inhibitPolicyMapping, _DefinedValues.inhibitPolicyMappingInSet)))
						throw new Asn1F.AsnContentException("inhibitPolicyMapping out of bounds.");
				}
				if (this.inhibitPolicyMapping.HasValue)
					WriteIntegerImplicit(Writer, 1, this.inhibitPolicyMapping.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicyConstraintsSyntax _Typed)) return false;
			if (this.GetType() == typeof(PolicyConstraintsSyntax) && Object.GetType() != typeof(PolicyConstraintsSyntax)) return Object.Equals(this);
			if (!AreEqual(this.requireExplicitPolicy, _Typed.requireExplicitPolicy)) return false;
			if (!AreEqual(this.inhibitPolicyMapping, _Typed.inhibitPolicyMapping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.requireExplicitPolicy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.inhibitPolicyMapping);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.36":   // policyConstraints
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

	public partial class SkipCertsValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.Numerics.BigInteger Value;

		public static SkipCertsValue Create(Asn1F.AsnReader Reader)
		{
			SkipCertsValue _Result = new SkipCertsValue();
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
			if (!(Object is SkipCertsValue _Typed)) return false;
			if (this.GetType() == typeof(SkipCertsValue) && Object.GetType() != typeof(SkipCertsValue)) return Object.Equals(this);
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
				case "2.5.29.54":   // inhibitAnyPolicy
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

	public partial class inhibitAnyPolicy : EXTENSION
	{
		public inhibitAnyPolicy()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_inhibitAnyPolicy;
		}

		public new static inhibitAnyPolicy Create(Asn1F.AsnReader Reader)
		{
			inhibitAnyPolicy _Result = new inhibitAnyPolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out inhibitAnyPolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new inhibitAnyPolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class cRLNumber : EXTENSION
	{
		public cRLNumber()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_cRLNumber;
		}

		public new static cRLNumber Create(Asn1F.AsnReader Reader)
		{
			cRLNumber _Result = new cRLNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cRLNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cRLNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLNumberValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.Numerics.BigInteger Value;

		public static CRLNumberValue Create(Asn1F.AsnReader Reader)
		{
			CRLNumberValue _Result = new CRLNumberValue();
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
			if (!(Object is CRLNumberValue _Typed)) return false;
			if (this.GetType() == typeof(CRLNumberValue) && Object.GetType() != typeof(CRLNumberValue)) return Object.Equals(this);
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
				case "2.5.29.20":   // cRLNumber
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

	public partial class crlScope : EXTENSION
	{
		public crlScope()
		{
			this.ExtnType = default(PerAuthorityScope[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_cRLScope;
		}

		public new static crlScope Create(Asn1F.AsnReader Reader)
		{
			crlScope _Result = new crlScope();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out crlScope _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new crlScope();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLScopeSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public PerAuthorityScope[] Value;

		public static CRLScopeSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			CRLScopeSyntaxValue _Result = new CRLScopeSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<PerAuthorityScope>(Reader, (Asn1F.AsnReader _Reader1, out PerAuthorityScope _Item1) => PerAuthorityScope.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, PerAuthorityScope _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CRLScopeSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(CRLScopeSyntaxValue) && Object.GetType() != typeof(CRLScopeSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.44":   // crlScope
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

	public partial class PerAuthorityScope : Asn1.Construct
	{
		public GeneralName authorityName;
		public DistributionPointName distributionPoint;
		public OnlyCertificateTypes? onlyContains;
		public ReasonFlags? onlySomeReasons;
		public NumberRange serialNumberRange;
		public NumberRange subjectKeyIdRange;
		public GeneralName[] nameSubtrees;
		public BaseRevocationInfo baseRevocationInfo;

		public static PerAuthorityScope Create(Asn1F.AsnReader Reader)
		{
			PerAuthorityScope _Result = new PerAuthorityScope();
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
			TryReadConstructExplicit<GeneralName>(Reader, 0, this.authorityName, out this.authorityName);
			TryReadConstructExplicit<DistributionPointName>(Reader, 1, this.distributionPoint, out this.distributionPoint);
			TryReadEnumerationImplicit<OnlyCertificateTypes>(Reader, 2, this.onlyContains, out this.onlyContains);
			TryReadEnumerationImplicit<ReasonFlags>(Reader, 4, this.onlySomeReasons, out this.onlySomeReasons);
			TryReadConstructImplicit<NumberRange>(Reader, 5, this.serialNumberRange, out this.serialNumberRange);
			TryReadConstructImplicit<NumberRange>(Reader, 6, this.subjectKeyIdRange, out this.subjectKeyIdRange);
			TryReadArrayImplicit<GeneralName>(Reader, 7, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.nameSubtrees, out this.nameSubtrees);
			if (!(this.nameSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.nameSubtrees, _DefinedValues.nameSubtreesSize)))
					throw new Asn1F.AsnContentException("nameSubtrees out of bounds.");
			}
			TryReadConstructImplicit<BaseRevocationInfo>(Reader, 9, this.baseRevocationInfo, out this.baseRevocationInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PerAuthorityScope _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PerAuthorityScope();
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
				if (!(this.authorityName is null))
					WriteConstructExplicit(Writer, 0, this.authorityName);
				if (!(this.distributionPoint is null))
					WriteConstructExplicit(Writer, 1, this.distributionPoint);
				if (this.onlyContains.HasValue)
					WriteBitStringImplicit(Writer, 2, this.onlyContains.Value);
				if (this.onlySomeReasons.HasValue)
					WriteBitStringImplicit(Writer, 4, this.onlySomeReasons.Value);
				if (!(this.serialNumberRange is null))
					WriteConstructImplicit(Writer, 5, this.serialNumberRange);
				if (!(this.subjectKeyIdRange is null))
					WriteConstructImplicit(Writer, 6, this.subjectKeyIdRange);
				if (!(this.nameSubtrees is null))
				{
					if (!(Asn1.Construct.CheckSize(this.nameSubtrees, _DefinedValues.nameSubtreesSize)))
						throw new Asn1F.AsnContentException("nameSubtrees out of bounds.");
				}
				if (!(this.nameSubtrees is null))
					WriteArrayImplicit(Writer, 7, this.nameSubtrees, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				if (!(this.baseRevocationInfo is null))
					WriteConstructImplicit(Writer, 9, this.baseRevocationInfo);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PerAuthorityScope _Typed)) return false;
			if (this.GetType() == typeof(PerAuthorityScope) && Object.GetType() != typeof(PerAuthorityScope)) return Object.Equals(this);
			if (!AreEqual(this.authorityName, _Typed.authorityName)) return false;
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			if (!AreEqual(this.onlyContains, _Typed.onlyContains)) return false;
			if (!AreEqual(this.onlySomeReasons, _Typed.onlySomeReasons)) return false;
			if (!AreEqual(this.serialNumberRange, _Typed.serialNumberRange)) return false;
			if (!AreEqual(this.subjectKeyIdRange, _Typed.subjectKeyIdRange)) return false;
			if (!AreEqual(this.nameSubtrees, _Typed.nameSubtrees)) return false;
			if (!AreEqual(this.baseRevocationInfo, _Typed.baseRevocationInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.authorityName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.distributionPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContains);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlySomeReasons);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumberRange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdRange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameSubtrees);
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseRevocationInfo);
			return _Result;
		}
	}

	[System.Flags]
	public enum OnlyCertificateTypes
	{
		user = 1,
		authority = 2,
		attribute = 4
	}

	public partial class NumberRange : Asn1.Construct
	{
		public System.Numerics.BigInteger? startingNumber;
		public System.Numerics.BigInteger? endingNumber;
		public System.Numerics.BigInteger? modulus;

		public static NumberRange Create(Asn1F.AsnReader Reader)
		{
			NumberRange _Result = new NumberRange();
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
			TryReadIntegerImplicit(Reader, 0, this.startingNumber, out this.startingNumber);
			TryReadIntegerImplicit(Reader, 1, this.endingNumber, out this.endingNumber);
			TryReadInteger(Reader, this.modulus, out this.modulus);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NumberRange _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NumberRange();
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
				if (this.startingNumber.HasValue)
					WriteIntegerImplicit(Writer, 0, this.startingNumber.Value);
				if (this.endingNumber.HasValue)
					WriteIntegerImplicit(Writer, 1, this.endingNumber.Value);
				if (this.modulus.HasValue)
					WriteInteger(Writer, this.modulus.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NumberRange _Typed)) return false;
			if (this.GetType() == typeof(NumberRange) && Object.GetType() != typeof(NumberRange)) return Object.Equals(this);
			if (!AreEqual(this.startingNumber, _Typed.startingNumber)) return false;
			if (!AreEqual(this.endingNumber, _Typed.endingNumber)) return false;
			if (!AreEqual(this.modulus, _Typed.modulus)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.startingNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.endingNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modulus);
			return _Result;
		}
	}

	public partial class BaseRevocationInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger? cRLStreamIdentifier;
		public System.Numerics.BigInteger cRLNumber;
		public System.DateTimeOffset baseThisUpdate;

		public static BaseRevocationInfo Create(Asn1F.AsnReader Reader)
		{
			BaseRevocationInfo _Result = new BaseRevocationInfo();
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
			TryReadIntegerImplicit(Reader, 0, this.cRLStreamIdentifier, out this.cRLStreamIdentifier);
			if (!(this.cRLStreamIdentifier is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.cRLStreamIdentifier, _DefinedValues.cRLStreamIdentifierInSet)))
					throw new Asn1F.AsnContentException("cRLStreamIdentifier out of bounds.");
			}
			this.cRLNumber = ReadIntegerImplicit(Reader, 1);
			if (!(Asn1.Construct.CheckInSet(this.cRLNumber, _DefinedValues.cRLNumberInSet)))
				throw new Asn1F.AsnContentException("cRLNumber out of bounds.");
			this.baseThisUpdate = ReadGeneralizedTimeImplicit(Reader, 2);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BaseRevocationInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BaseRevocationInfo();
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
				if (!(this.cRLStreamIdentifier is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.cRLStreamIdentifier, _DefinedValues.cRLStreamIdentifierInSet)))
						throw new Asn1F.AsnContentException("cRLStreamIdentifier out of bounds.");
				}
				if (this.cRLStreamIdentifier.HasValue)
					WriteIntegerImplicit(Writer, 0, this.cRLStreamIdentifier.Value);
				if (!(Asn1.Construct.CheckInSet(this.cRLNumber, _DefinedValues.cRLNumberInSet)))
					throw new Asn1F.AsnContentException("cRLNumber out of bounds.");
				WriteIntegerImplicit(Writer, 1, this.cRLNumber);
				WriteGeneralizedTimeImplicit(Writer, 2, this.baseThisUpdate);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BaseRevocationInfo _Typed)) return false;
			if (this.GetType() == typeof(BaseRevocationInfo) && Object.GetType() != typeof(BaseRevocationInfo)) return Object.Equals(this);
			if (!AreEqual(this.cRLStreamIdentifier, _Typed.cRLStreamIdentifier)) return false;
			if (!AreEqual(this.cRLNumber, _Typed.cRLNumber)) return false;
			if (!AreEqual(this.baseThisUpdate, _Typed.baseThisUpdate)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.cRLStreamIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cRLNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseThisUpdate);
			return _Result;
		}
	}

	public partial class statusReferrals : EXTENSION
	{
		public statusReferrals()
		{
			this.ExtnType = default(StatusReferral[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_statusReferrals;
		}

		public new static statusReferrals Create(Asn1F.AsnReader Reader)
		{
			statusReferrals _Result = new statusReferrals();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out statusReferrals _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new statusReferrals();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class StatusReferralsValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public StatusReferral[] Value;

		public static StatusReferralsValue Create(Asn1F.AsnReader Reader)
		{
			StatusReferralsValue _Result = new StatusReferralsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<StatusReferral>(Reader, (Asn1F.AsnReader _Reader1, out StatusReferral _Item1) => StatusReferral.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, StatusReferral _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is StatusReferralsValue _Typed)) return false;
			if (this.GetType() == typeof(StatusReferralsValue) && Object.GetType() != typeof(StatusReferralsValue)) return Object.Equals(this);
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
				case "2.5.29.45":   // statusReferrals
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

	public partial class StatusReferral : Asn1.Construct
	{
		public partial class otherReferralSeq : Asn1.Construct
		{
			public Asn1.ObjectId type_id;
			public IOTHER_REFERRAL_Type @value;
			public byte[] _rawvalue;

			public static otherReferralSeq Create(Asn1F.AsnReader Reader)
			{
				otherReferralSeq _Result = new otherReferralSeq();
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
				this.type_id = ReadObjectId(Reader);
				this._rawvalue = ReadEncodedExplicit(Reader, 0);

				Reader.ThrowIfNotEmpty();

				this.@value = DecodeIdentifiable<IOTHER_REFERRAL_Type>(this.type_id, this._rawvalue, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out otherReferralSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new otherReferralSeq();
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
					WriteObjectId(Writer, this.type_id);
					WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.@value, this._rawvalue, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is otherReferralSeq _Typed)) return false;
				if (this.GetType() == typeof(otherReferralSeq) && Object.GetType() != typeof(otherReferralSeq)) return Object.Equals(this);
				if (!AreEqual(this.type_id, _Typed.type_id)) return false;
				if (!AreEqualIdentifiable(this.@value, this._rawvalue, _Typed.@value, _Typed._rawvalue)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.type_id);
				return _Result;
			}
		}

		public enum _Options
		{
			cRLReferral,
			otherReferral
		}

		public _Options _choice;
		public CRLReferral cRLReferral;
		public otherReferralSeq otherReferral;

		public static StatusReferral Create(Asn1F.AsnReader Reader)
		{
			StatusReferral _Result = new StatusReferral();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.cRLReferral = ReadConstructImplicit<CRLReferral>(Reader, 0);
					this._choice = _Options.cRLReferral;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.otherReferral = ReadConstructImplicit<otherReferralSeq>(Reader, 1);
					this._choice = _Options.otherReferral;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out StatusReferral _Result)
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

			_Result = new StatusReferral();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.cRLReferral:
					if (!(this.cRLReferral is null))
						WriteConstructImplicit(Writer, 0, this.cRLReferral);
					break;

				case _Options.otherReferral:
					if (!(this.otherReferral is null))
						WriteConstructImplicit(Writer, 1, this.otherReferral);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is StatusReferral _Typed)) return false;
			if (this.GetType() == typeof(StatusReferral) && Object.GetType() != typeof(StatusReferral)) return Object.Equals(this);
			if (!AreEqual(this.cRLReferral, _Typed.cRLReferral)) return false;
			if (!AreEqual(this.otherReferral, _Typed.otherReferral)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.cRLReferral);
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherReferral);
			return _Result;
		}
	}

	public partial class CRLReferral : Asn1.Construct
	{
		public GeneralName issuer;
		public GeneralName location;
		public DeltaRefInfo deltaRefInfo;
		public PerAuthorityScope[] cRLScope;
		public System.DateTimeOffset? lastUpdate;
		public System.DateTimeOffset? lastChangedCRL;

		public static CRLReferral Create(Asn1F.AsnReader Reader)
		{
			CRLReferral _Result = new CRLReferral();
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
			TryReadConstructExplicit<GeneralName>(Reader, 0, this.issuer, out this.issuer);
			TryReadConstructExplicit<GeneralName>(Reader, 1, this.location, out this.location);
			TryReadConstructImplicit<DeltaRefInfo>(Reader, 2, this.deltaRefInfo, out this.deltaRefInfo);
			this.cRLScope = ReadSequenceOf<PerAuthorityScope>(Reader, (Asn1F.AsnReader _Reader1, out PerAuthorityScope _Item1) => PerAuthorityScope.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.cRLScope, _DefinedValues.cRLScopeSize)))
				throw new Asn1F.AsnContentException("cRLScope out of bounds.");
			TryReadGeneralizedTimeImplicit(Reader, 3, this.lastUpdate, out this.lastUpdate);
			TryReadGeneralizedTimeImplicit(Reader, 4, this.lastChangedCRL, out this.lastChangedCRL);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CRLReferral _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CRLReferral();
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
				if (!(this.issuer is null))
					WriteConstructExplicit(Writer, 0, this.issuer);
				if (!(this.location is null))
					WriteConstructExplicit(Writer, 1, this.location);
				if (!(this.deltaRefInfo is null))
					WriteConstructImplicit(Writer, 2, this.deltaRefInfo);
				if (!(Asn1.Construct.CheckSize(this.cRLScope, _DefinedValues.cRLScopeSize)))
					throw new Asn1F.AsnContentException("cRLScope out of bounds.");
				WriteArray(Writer, this.cRLScope, (Asn1F.AsnWriter _Writer1, PerAuthorityScope _Item1) => _Item1.Write(_Writer1));
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 3, this.lastUpdate.Value);
				if (this.lastChangedCRL.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 4, this.lastChangedCRL.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CRLReferral _Typed)) return false;
			if (this.GetType() == typeof(CRLReferral) && Object.GetType() != typeof(CRLReferral)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.location, _Typed.location)) return false;
			if (!AreEqual(this.deltaRefInfo, _Typed.deltaRefInfo)) return false;
			if (!AreEqual(this.cRLScope, _Typed.cRLScope)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.lastChangedCRL, _Typed.lastChangedCRL)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.location);
			_Result ^= _Result << 5 ^ CalcHashCode(this.deltaRefInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cRLScope);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastChangedCRL);
			return _Result;
		}
	}

	public partial class DeltaRefInfo : Asn1.Construct
	{
		public GeneralName deltaLocation;
		public System.DateTimeOffset? lastDelta;

		public static DeltaRefInfo Create(Asn1F.AsnReader Reader)
		{
			DeltaRefInfo _Result = new DeltaRefInfo();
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
			this.deltaLocation = GeneralName.Create(Reader);
			TryReadGeneralizedTime(Reader, this.lastDelta, out this.lastDelta);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DeltaRefInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DeltaRefInfo();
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
				this.deltaLocation.Write(Writer);
				if (this.lastDelta.HasValue)
					WriteGeneralizedTime(Writer, this.lastDelta.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DeltaRefInfo _Typed)) return false;
			if (this.GetType() == typeof(DeltaRefInfo) && Object.GetType() != typeof(DeltaRefInfo)) return Object.Equals(this);
			if (!AreEqual(this.deltaLocation, _Typed.deltaLocation)) return false;
			if (!AreEqual(this.lastDelta, _Typed.lastDelta)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.deltaLocation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastDelta);
			return _Result;
		}
	}

	public interface IOTHER_REFERRAL_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class OTHER_REFERRAL_Type : TYPE_IDENTIFIER_Type, IOTHER_REFERRAL_Type
	{
	}

	public partial class cRLStreamIdentifier : EXTENSION
	{
		public cRLStreamIdentifier()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_cRLStreamIdentifier;
		}

		public new static cRLStreamIdentifier Create(Asn1F.AsnReader Reader)
		{
			cRLStreamIdentifier _Result = new cRLStreamIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cRLStreamIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cRLStreamIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLStreamIdentifierValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.Numerics.BigInteger Value;

		public static CRLStreamIdentifierValue Create(Asn1F.AsnReader Reader)
		{
			CRLStreamIdentifierValue _Result = new CRLStreamIdentifierValue();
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
			if (!(Object is CRLStreamIdentifierValue _Typed)) return false;
			if (this.GetType() == typeof(CRLStreamIdentifierValue) && Object.GetType() != typeof(CRLStreamIdentifierValue)) return Object.Equals(this);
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
				case "2.5.29.40":   // cRLStreamIdentifier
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

	public partial class orderedList : EXTENSION
	{
		public orderedList()
		{
			this.ExtnType = default(OrderedListSyntax);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_orderedList;
		}

		public new static orderedList Create(Asn1F.AsnReader Reader)
		{
			orderedList _Result = new orderedList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out orderedList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new orderedList();
			_Result.Read(Reader);
			return true;
		}
	}

	[Asn1.Extensible]
	public enum OrderedListSyntax
	{
		ascSerialNum = 0,
		ascRevDate = 1
	}

	public partial class OrderedListSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public OrderedListSyntax Value;

		public static OrderedListSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			OrderedListSyntaxValue _Result = new OrderedListSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<OrderedListSyntax>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteEnumeration(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OrderedListSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(OrderedListSyntaxValue) && Object.GetType() != typeof(OrderedListSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.47":   // orderedList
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

	public partial class deltaInfo : EXTENSION
	{
		public deltaInfo()
		{
			this.ExtnType = new DeltaInformation();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_deltaInfo;
		}

		public new static deltaInfo Create(Asn1F.AsnReader Reader)
		{
			deltaInfo _Result = new deltaInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out deltaInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new deltaInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DeltaInformation : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public GeneralName deltaLocation;
		public System.DateTimeOffset? nextDelta;

		public static DeltaInformation Create(Asn1F.AsnReader Reader)
		{
			DeltaInformation _Result = new DeltaInformation();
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
			this.deltaLocation = GeneralName.Create(Reader);
			TryReadGeneralizedTime(Reader, this.nextDelta, out this.nextDelta);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DeltaInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DeltaInformation();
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
				this.deltaLocation.Write(Writer);
				if (this.nextDelta.HasValue)
					WriteGeneralizedTime(Writer, this.nextDelta.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DeltaInformation _Typed)) return false;
			if (this.GetType() == typeof(DeltaInformation) && Object.GetType() != typeof(DeltaInformation)) return Object.Equals(this);
			if (!AreEqual(this.deltaLocation, _Typed.deltaLocation)) return false;
			if (!AreEqual(this.nextDelta, _Typed.nextDelta)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.deltaLocation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nextDelta);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.53":   // deltaInfo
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

	public partial class toBeRevoked : EXTENSION
	{
		public toBeRevoked()
		{
			this.ExtnType = default(ToBeRevokedGroup[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_toBeRevoked;
		}

		public new static toBeRevoked Create(Asn1F.AsnReader Reader)
		{
			toBeRevoked _Result = new toBeRevoked();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out toBeRevoked _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new toBeRevoked();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ToBeRevokedSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public ToBeRevokedGroup[] Value;

		public static ToBeRevokedSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			ToBeRevokedSyntaxValue _Result = new ToBeRevokedSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<ToBeRevokedGroup>(Reader, (Asn1F.AsnReader _Reader1, out ToBeRevokedGroup _Item1) => ToBeRevokedGroup.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, ToBeRevokedGroup _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ToBeRevokedSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(ToBeRevokedSyntaxValue) && Object.GetType() != typeof(ToBeRevokedSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.58":   // toBeRevoked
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

	public partial class ToBeRevokedGroup : Asn1.Construct
	{
		public GeneralName certificateIssuer;
		public ReasonInfo reasonInfo;
		public System.DateTimeOffset revocationTime;
		public CertificateGroup certificateGroup;

		public static ToBeRevokedGroup Create(Asn1F.AsnReader Reader)
		{
			ToBeRevokedGroup _Result = new ToBeRevokedGroup();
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
			TryReadConstructExplicit<GeneralName>(Reader, 0, this.certificateIssuer, out this.certificateIssuer);
			TryReadConstructImplicit<ReasonInfo>(Reader, 1, this.reasonInfo, out this.reasonInfo);
			this.revocationTime = ReadGeneralizedTime(Reader);
			this.certificateGroup = CertificateGroup.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ToBeRevokedGroup _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ToBeRevokedGroup();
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
				if (!(this.certificateIssuer is null))
					WriteConstructExplicit(Writer, 0, this.certificateIssuer);
				if (!(this.reasonInfo is null))
					WriteConstructImplicit(Writer, 1, this.reasonInfo);
				WriteGeneralizedTime(Writer, this.revocationTime);
				this.certificateGroup.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ToBeRevokedGroup _Typed)) return false;
			if (this.GetType() == typeof(ToBeRevokedGroup) && Object.GetType() != typeof(ToBeRevokedGroup)) return Object.Equals(this);
			if (!AreEqual(this.certificateIssuer, _Typed.certificateIssuer)) return false;
			if (!AreEqual(this.reasonInfo, _Typed.reasonInfo)) return false;
			if (!AreEqual(this.revocationTime, _Typed.revocationTime)) return false;
			if (!AreEqual(this.certificateGroup, _Typed.certificateGroup)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificateIssuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.reasonInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.revocationTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificateGroup);
			return _Result;
		}
	}

	public partial class ReasonInfo : Asn1.Construct
	{
		public CRLReason reasonCode;
		public Asn1.ObjectId holdInstructionCode;

		public static ReasonInfo Create(Asn1F.AsnReader Reader)
		{
			ReasonInfo _Result = new ReasonInfo();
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
			this.reasonCode = ReadEnumeration<CRLReason>(Reader);
			TryReadObjectId(Reader, this.holdInstructionCode, out this.holdInstructionCode);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReasonInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ReasonInfo();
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
				WriteEnumeration(Writer, this.reasonCode);
				if (!(this.holdInstructionCode is null))
					WriteObjectId(Writer, this.holdInstructionCode);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ReasonInfo _Typed)) return false;
			if (this.GetType() == typeof(ReasonInfo) && Object.GetType() != typeof(ReasonInfo)) return Object.Equals(this);
			if (!AreEqual(this.reasonCode, _Typed.reasonCode)) return false;
			if (!AreEqual(this.holdInstructionCode, _Typed.holdInstructionCode)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.reasonCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.holdInstructionCode);
			return _Result;
		}
	}

	public partial class CertificateGroup : Asn1.Construct
	{
		public enum _Options
		{
			serialNumbers,
			serialNumberRange,
			nameSubtree
		}

		public _Options _choice;
		public System.Numerics.BigInteger[] serialNumbers;
		public CertificateGroupNumberRange serialNumberRange;
		public GeneralName nameSubtree;

		public static CertificateGroup Create(Asn1F.AsnReader Reader)
		{
			CertificateGroup _Result = new CertificateGroup();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.serialNumbers = ReadArrayImplicit<System.Numerics.BigInteger>(Reader, 0, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.serialNumbers, _DefinedValues.serialNumbersSize)))
						throw new Asn1F.AsnContentException("serialNumbers out of bounds.");
					this._choice = _Options.serialNumbers;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.serialNumberRange = ReadConstructImplicit<CertificateGroupNumberRange>(Reader, 1);
					this._choice = _Options.serialNumberRange;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.nameSubtree = ReadConstructExplicit<GeneralName>(Reader, 2);
					this._choice = _Options.nameSubtree;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateGroup _Result)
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

			_Result = new CertificateGroup();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.serialNumbers:
					if (!(Asn1.Construct.CheckSize(this.serialNumbers, _DefinedValues.serialNumbersSize)))
						throw new Asn1F.AsnContentException("serialNumbers out of bounds.");
					if (!(this.serialNumbers is null))
						WriteArrayImplicit(Writer, 0, this.serialNumbers, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
					break;

				case _Options.serialNumberRange:
					if (!(this.serialNumberRange is null))
						WriteConstructImplicit(Writer, 1, this.serialNumberRange);
					break;

				case _Options.nameSubtree:
					if (!(this.nameSubtree is null))
						WriteConstructExplicit(Writer, 2, this.nameSubtree);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateGroup _Typed)) return false;
			if (this.GetType() == typeof(CertificateGroup) && Object.GetType() != typeof(CertificateGroup)) return Object.Equals(this);
			if (!AreEqual(this.serialNumbers, _Typed.serialNumbers)) return false;
			if (!AreEqual(this.serialNumberRange, _Typed.serialNumberRange)) return false;
			if (!AreEqual(this.nameSubtree, _Typed.nameSubtree)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumbers);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumberRange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameSubtree);
			return _Result;
		}
	}

	public partial class CertificateGroupNumberRange : Asn1.Construct
	{
		public System.Numerics.BigInteger startingNumber;
		public System.Numerics.BigInteger endingNumber;

		public static CertificateGroupNumberRange Create(Asn1F.AsnReader Reader)
		{
			CertificateGroupNumberRange _Result = new CertificateGroupNumberRange();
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
			this.startingNumber = ReadIntegerImplicit(Reader, 0);
			this.endingNumber = ReadIntegerImplicit(Reader, 1);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateGroupNumberRange _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateGroupNumberRange();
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
				WriteIntegerImplicit(Writer, 0, this.startingNumber);
				WriteIntegerImplicit(Writer, 1, this.endingNumber);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateGroupNumberRange _Typed)) return false;
			if (this.GetType() == typeof(CertificateGroupNumberRange) && Object.GetType() != typeof(CertificateGroupNumberRange)) return Object.Equals(this);
			if (!AreEqual(this.startingNumber, _Typed.startingNumber)) return false;
			if (!AreEqual(this.endingNumber, _Typed.endingNumber)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.startingNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.endingNumber);
			return _Result;
		}
	}

	public partial class revokedGroups : EXTENSION
	{
		public revokedGroups()
		{
			this.ExtnType = default(RevokedGroup[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_revokedGroups;
		}

		public new static revokedGroups Create(Asn1F.AsnReader Reader)
		{
			revokedGroups _Result = new revokedGroups();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out revokedGroups _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new revokedGroups();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RevokedGroupsSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public RevokedGroup[] Value;

		public static RevokedGroupsSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			RevokedGroupsSyntaxValue _Result = new RevokedGroupsSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<RevokedGroup>(Reader, (Asn1F.AsnReader _Reader1, out RevokedGroup _Item1) => RevokedGroup.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, RevokedGroup _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RevokedGroupsSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(RevokedGroupsSyntaxValue) && Object.GetType() != typeof(RevokedGroupsSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.59":   // revokedGroups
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

	public partial class RevokedGroup : Asn1.Construct
	{
		public GeneralName certificateIssuer;
		public ReasonInfo reasonInfo;
		public System.DateTimeOffset? invalidityDate;
		public RevokedCertificateGroup revokedcertificateGroup;

		public static RevokedGroup Create(Asn1F.AsnReader Reader)
		{
			RevokedGroup _Result = new RevokedGroup();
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
			TryReadConstructExplicit<GeneralName>(Reader, 0, this.certificateIssuer, out this.certificateIssuer);
			TryReadConstructImplicit<ReasonInfo>(Reader, 1, this.reasonInfo, out this.reasonInfo);
			TryReadGeneralizedTimeImplicit(Reader, 2, this.invalidityDate, out this.invalidityDate);
			this.revokedcertificateGroup = ReadConstructExplicit<RevokedCertificateGroup>(Reader, 3);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RevokedGroup _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RevokedGroup();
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
				if (!(this.certificateIssuer is null))
					WriteConstructExplicit(Writer, 0, this.certificateIssuer);
				if (!(this.reasonInfo is null))
					WriteConstructImplicit(Writer, 1, this.reasonInfo);
				if (this.invalidityDate.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 2, this.invalidityDate.Value);
				WriteConstructExplicit(Writer, 3, this.revokedcertificateGroup);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RevokedGroup _Typed)) return false;
			if (this.GetType() == typeof(RevokedGroup) && Object.GetType() != typeof(RevokedGroup)) return Object.Equals(this);
			if (!AreEqual(this.certificateIssuer, _Typed.certificateIssuer)) return false;
			if (!AreEqual(this.reasonInfo, _Typed.reasonInfo)) return false;
			if (!AreEqual(this.invalidityDate, _Typed.invalidityDate)) return false;
			if (!AreEqual(this.revokedcertificateGroup, _Typed.revokedcertificateGroup)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificateIssuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.reasonInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.invalidityDate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.revokedcertificateGroup);
			return _Result;
		}
	}

	public partial class RevokedCertificateGroup : Asn1.Construct
	{
		public enum _Options
		{
			serialNumberRange,
			nameSubtree
		}

		public _Options _choice;
		public NumberRange serialNumberRange;
		public GeneralName nameSubtree;

		public static RevokedCertificateGroup Create(Asn1F.AsnReader Reader)
		{
			RevokedCertificateGroup _Result = new RevokedCertificateGroup();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.serialNumberRange = NumberRange.Create(Reader);
					this._choice = _Options.serialNumberRange;
					break;

				case 129: // CONTEXT SPECIFIC [1]
				case 130: // CONTEXT SPECIFIC [2]
				case 134: // CONTEXT SPECIFIC [6]
				case 135: // CONTEXT SPECIFIC [7]
				case 136: // CONTEXT SPECIFIC [8]
				case 160: // CONTEXT SPECIFIC [0], constructed
				case 161: // CONTEXT SPECIFIC [1], constructed
				case 162: // CONTEXT SPECIFIC [2], constructed
				case 163: // CONTEXT SPECIFIC [3], constructed
				case 164: // CONTEXT SPECIFIC [4], constructed
				case 165: // CONTEXT SPECIFIC [5], constructed
				case 166: // CONTEXT SPECIFIC [6], constructed
				case 167: // CONTEXT SPECIFIC [7], constructed
					this.nameSubtree = GeneralName.Create(Reader);
					this._choice = _Options.nameSubtree;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RevokedCertificateGroup _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 129:
				case 130:
				case 134:
				case 135:
				case 136:
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new RevokedCertificateGroup();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.serialNumberRange:
					if (!(this.serialNumberRange is null))
						this.serialNumberRange.Write(Writer);
					break;

				case _Options.nameSubtree:
					if (!(this.nameSubtree is null))
						this.nameSubtree.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RevokedCertificateGroup _Typed)) return false;
			if (this.GetType() == typeof(RevokedCertificateGroup) && Object.GetType() != typeof(RevokedCertificateGroup)) return Object.Equals(this);
			if (!AreEqual(this.serialNumberRange, _Typed.serialNumberRange)) return false;
			if (!AreEqual(this.nameSubtree, _Typed.nameSubtree)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumberRange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameSubtree);
			return _Result;
		}
	}

	public partial class expiredCertsOnCRL : EXTENSION
	{
		public expiredCertsOnCRL()
		{
			this.ExtnType = default(System.DateTimeOffset);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_expiredCertsOnCRL;
		}

		public new static expiredCertsOnCRL Create(Asn1F.AsnReader Reader)
		{
			expiredCertsOnCRL _Result = new expiredCertsOnCRL();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out expiredCertsOnCRL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new expiredCertsOnCRL();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ExpiredCertsOnCRLValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.DateTimeOffset Value;

		public static ExpiredCertsOnCRLValue Create(Asn1F.AsnReader Reader)
		{
			ExpiredCertsOnCRLValue _Result = new ExpiredCertsOnCRLValue();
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
			if (!(Object is ExpiredCertsOnCRLValue _Typed)) return false;
			if (this.GetType() == typeof(ExpiredCertsOnCRLValue) && Object.GetType() != typeof(ExpiredCertsOnCRLValue)) return Object.Equals(this);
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
				case "2.5.29.60":   // expiredCertsOnCRL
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

	public partial class reasonCode : EXTENSION
	{
		public reasonCode()
		{
			this.ExtnType = default(CRLReason);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_reasonCode;
		}

		public new static reasonCode Create(Asn1F.AsnReader Reader)
		{
			reasonCode _Result = new reasonCode();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out reasonCode _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new reasonCode();
			_Result.Read(Reader);
			return true;
		}
	}

	[Asn1.Extensible]
	public enum CRLReason
	{
		unspecified = 0,
		keyCompromise = 1,
		cACompromise = 2,
		affiliationChanged = 3,
		superseded = 4,
		cessationOfOperation = 5,
		certificateHold = 6,
		removeFromCRL = 8,
		privilegeWithdrawn = 9,
		aACompromise = 10,
		weakAlgorithmOrKey = 11
	}

	public partial class CRLReasonValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public CRLReason Value;

		public static CRLReasonValue Create(Asn1F.AsnReader Reader)
		{
			CRLReasonValue _Result = new CRLReasonValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<CRLReason>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteEnumeration(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CRLReasonValue _Typed)) return false;
			if (this.GetType() == typeof(CRLReasonValue) && Object.GetType() != typeof(CRLReasonValue)) return Object.Equals(this);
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
				case "2.5.29.21":   // reasonCode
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

	public partial class holdInstructionCode : EXTENSION
	{
		public holdInstructionCode()
		{
			this.ExtnType = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_holdInstructionCode;
		}

		public new static holdInstructionCode Create(Asn1F.AsnReader Reader)
		{
			holdInstructionCode _Result = new holdInstructionCode();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out holdInstructionCode _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new holdInstructionCode();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class HoldInstructionValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Asn1.ObjectId Value;

		public static HoldInstructionValue Create(Asn1F.AsnReader Reader)
		{
			HoldInstructionValue _Result = new HoldInstructionValue();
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
			if (!(Object is HoldInstructionValue _Typed)) return false;
			if (this.GetType() == typeof(HoldInstructionValue) && Object.GetType() != typeof(HoldInstructionValue)) return Object.Equals(this);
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
				case "2.5.29.23":   // holdInstructionCode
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

	public partial class invalidityDate : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public System.DateTimeOffset Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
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
				if (!(Object is ExtnTypeValue _Typed)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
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
					case "2.5.29.24":   // invalidityDate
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

		public invalidityDate()
		{
			this.ExtnType = default(System.DateTimeOffset);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_invalidityDate;
		}

		public new static invalidityDate Create(Asn1F.AsnReader Reader)
		{
			invalidityDate _Result = new invalidityDate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out invalidityDate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new invalidityDate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class cRLDistributionPoints : EXTENSION
	{
		public cRLDistributionPoints()
		{
			this.ExtnType = default(DistributionPoint[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_cRLDistributionPoints;
		}

		public new static cRLDistributionPoints Create(Asn1F.AsnReader Reader)
		{
			cRLDistributionPoints _Result = new cRLDistributionPoints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cRLDistributionPoints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cRLDistributionPoints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLDistPointsSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public DistributionPoint[] Value;

		public static CRLDistPointsSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			CRLDistPointsSyntaxValue _Result = new CRLDistPointsSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<DistributionPoint>(Reader, (Asn1F.AsnReader _Reader1, out DistributionPoint _Item1) => DistributionPoint.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, DistributionPoint _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CRLDistPointsSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(CRLDistPointsSyntaxValue) && Object.GetType() != typeof(CRLDistPointsSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.31":   // cRLDistributionPoints
				case "2.5.29.46":   // freshestCRL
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

	public partial class DistributionPoint : Asn1.Construct
	{
		public DistributionPointName distributionPoint;
		public ReasonFlags? reasons;
		public GeneralName[] cRLIssuer;

		public static DistributionPoint Create(Asn1F.AsnReader Reader)
		{
			DistributionPoint _Result = new DistributionPoint();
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
			TryReadConstructExplicit<DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadEnumerationImplicit<ReasonFlags>(Reader, 1, this.reasons, out this.reasons);
			TryReadArrayImplicit<GeneralName>(Reader, 2, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.cRLIssuer, out this.cRLIssuer);
			if (!(this.cRLIssuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.cRLIssuer, _DefinedValues.cRLIssuerSize)))
					throw new Asn1F.AsnContentException("cRLIssuer out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DistributionPoint();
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
				if (!(this.distributionPoint is null))
					WriteConstructExplicit(Writer, 0, this.distributionPoint);
				if (this.reasons.HasValue)
					WriteBitStringImplicit(Writer, 1, this.reasons.Value);
				if (!(this.cRLIssuer is null))
				{
					if (!(Asn1.Construct.CheckSize(this.cRLIssuer, _DefinedValues.cRLIssuerSize)))
						throw new Asn1F.AsnContentException("cRLIssuer out of bounds.");
				}
				if (!(this.cRLIssuer is null))
					WriteArrayImplicit(Writer, 2, this.cRLIssuer, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DistributionPoint _Typed)) return false;
			if (this.GetType() == typeof(DistributionPoint) && Object.GetType() != typeof(DistributionPoint)) return Object.Equals(this);
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			if (!AreEqual(this.reasons, _Typed.reasons)) return false;
			if (!AreEqual(this.cRLIssuer, _Typed.cRLIssuer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.distributionPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.reasons);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cRLIssuer);
			return _Result;
		}
	}

	public partial class DistributionPointName : Asn1.Construct
	{
		public enum _Options
		{
			fullName,
			nameRelativeToCRLIssuer
		}

		public _Options _choice;
		public GeneralName[] fullName;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] nameRelativeToCRLIssuer;

		public static DistributionPointName Create(Asn1F.AsnReader Reader)
		{
			DistributionPointName _Result = new DistributionPointName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.fullName = ReadArrayImplicit<GeneralName>(Reader, 0, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.fullName, _DefinedValues.fullNameSize)))
						throw new Asn1F.AsnContentException("fullName out of bounds.");
					this._choice = _Options.fullName;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.nameRelativeToCRLIssuer = ReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.nameRelativeToCRLIssuer, _DefinedValues.nameRelativeToCRLIssuerSize)))
						throw new Asn1F.AsnContentException("nameRelativeToCRLIssuer out of bounds.");
					this._choice = _Options.nameRelativeToCRLIssuer;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DistributionPointName _Result)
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

			_Result = new DistributionPointName();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.fullName:
					if (!(Asn1.Construct.CheckSize(this.fullName, _DefinedValues.fullNameSize)))
						throw new Asn1F.AsnContentException("fullName out of bounds.");
					if (!(this.fullName is null))
						WriteArrayImplicit(Writer, 0, this.fullName, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.nameRelativeToCRLIssuer:
					if (!(Asn1.Construct.CheckSize(this.nameRelativeToCRLIssuer, _DefinedValues.nameRelativeToCRLIssuerSize)))
						throw new Asn1F.AsnContentException("nameRelativeToCRLIssuer out of bounds.");
					if (!(this.nameRelativeToCRLIssuer is null))
						WriteSetOfImplicit(Writer, 1, this.nameRelativeToCRLIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DistributionPointName _Typed)) return false;
			if (this.GetType() == typeof(DistributionPointName) && Object.GetType() != typeof(DistributionPointName)) return Object.Equals(this);
			if (!AreEqual(this.fullName, _Typed.fullName)) return false;
			if (!AreEqual(this.nameRelativeToCRLIssuer, _Typed.nameRelativeToCRLIssuer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fullName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameRelativeToCRLIssuer);
			return _Result;
		}
	}

	[System.Flags]
	public enum ReasonFlags
	{
		unused = 1,
		keyCompromise = 2,
		cACompromise = 4,
		affiliationChanged = 8,
		superseded = 16,
		cessationOfOperation = 32,
		certificateHold = 64,
		privilegeWithdrawn = 128,
		aACompromise = 256,
		weakAlgorithmOrKey = 512
	}

	public partial class issuingDistributionPoint : EXTENSION
	{
		public issuingDistributionPoint()
		{
			this.ExtnType = new IssuingDistPointSyntax();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_issuingDistributionPoint;
		}

		public new static issuingDistributionPoint Create(Asn1F.AsnReader Reader)
		{
			issuingDistributionPoint _Result = new issuingDistributionPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuingDistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuingDistributionPoint();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class IssuingDistPointSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public DistributionPointName distributionPoint;
		public bool? onlyContainsUserPublicKeyCerts = false;
		public bool? onlyContainsCACerts = false;
		public ReasonFlags? onlySomeReasons;
		public bool? indirectCRL = false;
		public bool? onlyContainsAttributeCerts;

		public static IssuingDistPointSyntax Create(Asn1F.AsnReader Reader)
		{
			IssuingDistPointSyntax _Result = new IssuingDistPointSyntax();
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
			TryReadConstructExplicit<DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadBooleanImplicit(Reader, 1, this.onlyContainsUserPublicKeyCerts, out this.onlyContainsUserPublicKeyCerts);
			TryReadBooleanImplicit(Reader, 2, this.onlyContainsCACerts, out this.onlyContainsCACerts);
			TryReadEnumerationImplicit<ReasonFlags>(Reader, 3, this.onlySomeReasons, out this.onlySomeReasons);
			TryReadBooleanImplicit(Reader, 4, this.indirectCRL, out this.indirectCRL);
			TryReadBooleanImplicit(Reader, 5, this.onlyContainsAttributeCerts, out this.onlyContainsAttributeCerts);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IssuingDistPointSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new IssuingDistPointSyntax();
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
				if (!(this.distributionPoint is null))
					WriteConstructExplicit(Writer, 0, this.distributionPoint);
				if (this.onlyContainsUserPublicKeyCerts.HasValue && !this.onlyContainsUserPublicKeyCerts.Value.Equals(false))
					WriteBooleanImplicit(Writer, 1, this.onlyContainsUserPublicKeyCerts.Value);
				if (this.onlyContainsCACerts.HasValue && !this.onlyContainsCACerts.Value.Equals(false))
					WriteBooleanImplicit(Writer, 2, this.onlyContainsCACerts.Value);
				if (this.onlySomeReasons.HasValue)
					WriteBitStringImplicit(Writer, 3, this.onlySomeReasons.Value);
				if (this.indirectCRL.HasValue && !this.indirectCRL.Value.Equals(false))
					WriteBooleanImplicit(Writer, 4, this.indirectCRL.Value);
				if (this.onlyContainsAttributeCerts.HasValue)
					WriteBooleanImplicit(Writer, 5, this.onlyContainsAttributeCerts.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IssuingDistPointSyntax _Typed)) return false;
			if (this.GetType() == typeof(IssuingDistPointSyntax) && Object.GetType() != typeof(IssuingDistPointSyntax)) return Object.Equals(this);
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			if (!AreEqual(this.onlyContainsUserPublicKeyCerts, _Typed.onlyContainsUserPublicKeyCerts)) return false;
			if (!AreEqual(this.onlyContainsCACerts, _Typed.onlyContainsCACerts)) return false;
			if (!AreEqual(this.onlySomeReasons, _Typed.onlySomeReasons)) return false;
			if (!AreEqual(this.indirectCRL, _Typed.indirectCRL)) return false;
			if (!AreEqual(this.onlyContainsAttributeCerts, _Typed.onlyContainsAttributeCerts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.distributionPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContainsUserPublicKeyCerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContainsCACerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlySomeReasons);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirectCRL);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContainsAttributeCerts);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.28":   // issuingDistributionPoint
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

	public partial class certificateIssuer : EXTENSION
	{
		public certificateIssuer()
		{
			this.ExtnType = default(GeneralName[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_certificateIssuer;
		}

		public new static certificateIssuer Create(Asn1F.AsnReader Reader)
		{
			certificateIssuer _Result = new certificateIssuer();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificateIssuer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificateIssuer();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class deltaCRLIndicator : EXTENSION
	{
		public deltaCRLIndicator()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_deltaCRLIndicator;
		}

		public new static deltaCRLIndicator Create(Asn1F.AsnReader Reader)
		{
			deltaCRLIndicator _Result = new deltaCRLIndicator();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out deltaCRLIndicator _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new deltaCRLIndicator();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class BaseCRLNumberValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public System.Numerics.BigInteger Value;

		public static BaseCRLNumberValue Create(Asn1F.AsnReader Reader)
		{
			BaseCRLNumberValue _Result = new BaseCRLNumberValue();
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
			if (!(Object is BaseCRLNumberValue _Typed)) return false;
			if (this.GetType() == typeof(BaseCRLNumberValue) && Object.GetType() != typeof(BaseCRLNumberValue)) return Object.Equals(this);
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
				case "2.5.29.27":   // deltaCRLIndicator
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

	public partial class baseUpdateTime : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public System.DateTimeOffset Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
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
				if (!(Object is ExtnTypeValue _Typed)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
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
					case "2.5.29.51":   // baseUpdateTime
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

		public baseUpdateTime()
		{
			this.ExtnType = default(System.DateTimeOffset);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_baseUpdateTime;
		}

		public new static baseUpdateTime Create(Asn1F.AsnReader Reader)
		{
			baseUpdateTime _Result = new baseUpdateTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out baseUpdateTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new baseUpdateTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class freshestCRL : EXTENSION
	{
		public freshestCRL()
		{
			this.ExtnType = default(DistributionPoint[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_freshestCRL;
		}

		public new static freshestCRL Create(Asn1F.AsnReader Reader)
		{
			freshestCRL _Result = new freshestCRL();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out freshestCRL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new freshestCRL();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class protRestrict : EXTENSION
	{
		public protRestrict()
		{
			this.ExtnType = default(Asn1.ObjectId[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_protRestrict;
		}

		public new static protRestrict Create(Asn1F.AsnReader Reader)
		{
			protRestrict _Result = new protRestrict();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out protRestrict _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new protRestrict();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ProtRestrictionValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Asn1.ObjectId[] Value;

		public static ProtRestrictionValue Create(Asn1F.AsnReader Reader)
		{
			ProtRestrictionValue _Result = new ProtRestrictionValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ProtRestrictionValue _Typed)) return false;
			if (this.GetType() == typeof(ProtRestrictionValue) && Object.GetType() != typeof(ProtRestrictionValue)) return Object.Equals(this);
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
				case "2.5.29.71":   // protRestrict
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

	public partial class subjectAltPublicKeyInfo : EXTENSION
	{
		public subjectAltPublicKeyInfo()
		{
			this.ExtnType = new SubjectAltPublicKeyInfo();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_subjectAltPublicKeyInfo;
		}

		public new static subjectAltPublicKeyInfo Create(Asn1F.AsnReader Reader)
		{
			subjectAltPublicKeyInfo _Result = new subjectAltPublicKeyInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subjectAltPublicKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subjectAltPublicKeyInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SubjectAltPublicKeyInfo : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithm;
		public byte[] subjectAltPublicKey;

		public static SubjectAltPublicKeyInfo Create(Asn1F.AsnReader Reader)
		{
			SubjectAltPublicKeyInfo _Result = new SubjectAltPublicKeyInfo();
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
			this.algorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.subjectAltPublicKey = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubjectAltPublicKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubjectAltPublicKeyInfo();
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
				WriteBitString(Writer, this.subjectAltPublicKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubjectAltPublicKeyInfo _Typed)) return false;
			if (this.GetType() == typeof(SubjectAltPublicKeyInfo) && Object.GetType() != typeof(SubjectAltPublicKeyInfo)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqual(this.subjectAltPublicKey, _Typed.subjectAltPublicKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectAltPublicKey);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.72":   // subjectAltPublicKeyInfo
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

	public partial class altSignatureAlgorithm : EXTENSION
	{
		public altSignatureAlgorithm()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_altSignatureAlgorithm;
		}

		public new static altSignatureAlgorithm Create(Asn1F.AsnReader Reader)
		{
			altSignatureAlgorithm _Result = new altSignatureAlgorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out altSignatureAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new altSignatureAlgorithm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class altSignatureValue : EXTENSION
	{
		public altSignatureValue()
		{
			this.ExtnType = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_altSignatureValue;
		}

		public new static altSignatureValue Create(Asn1F.AsnReader Reader)
		{
			altSignatureValue _Result = new altSignatureValue();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out altSignatureValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new altSignatureValue();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AltSignatureValueValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public byte[] Value;

		public static AltSignatureValueValue Create(Asn1F.AsnReader Reader)
		{
			AltSignatureValueValue _Result = new AltSignatureValueValue();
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
			if (!(Object is AltSignatureValueValue _Typed)) return false;
			if (this.GetType() == typeof(AltSignatureValueValue) && Object.GetType() != typeof(AltSignatureValueValue)) return Object.Equals(this);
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
				case "2.5.29.74":   // altSignatureValue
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

	public partial class aAissuingDistributionPoint : EXTENSION
	{
		public aAissuingDistributionPoint()
		{
			this.ExtnType = new AAIssuingDistPointSyntax();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ce_aAissuingDistributionPoint;
		}

		public new static aAissuingDistributionPoint Create(Asn1F.AsnReader Reader)
		{
			aAissuingDistributionPoint _Result = new aAissuingDistributionPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out aAissuingDistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new aAissuingDistributionPoint();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AAIssuingDistPointSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public DistributionPointName distributionPoint;
		public ReasonFlags? onlySomeReasons;
		public bool? indirectCRL = false;
		public bool? containsUserAttributeCerts = true;
		public bool? containsAACerts = true;
		public bool? containsSOAPublicKeyCerts = true;

		public static AAIssuingDistPointSyntax Create(Asn1F.AsnReader Reader)
		{
			AAIssuingDistPointSyntax _Result = new AAIssuingDistPointSyntax();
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
			TryReadConstructExplicit<DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadEnumerationImplicit<ReasonFlags>(Reader, 1, this.onlySomeReasons, out this.onlySomeReasons);
			TryReadBooleanImplicit(Reader, 2, this.indirectCRL, out this.indirectCRL);
			TryReadBooleanImplicit(Reader, 3, this.containsUserAttributeCerts, out this.containsUserAttributeCerts);
			TryReadBooleanImplicit(Reader, 4, this.containsAACerts, out this.containsAACerts);
			TryReadBooleanImplicit(Reader, 5, this.containsSOAPublicKeyCerts, out this.containsSOAPublicKeyCerts);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AAIssuingDistPointSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AAIssuingDistPointSyntax();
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
				if (!(this.distributionPoint is null))
					WriteConstructExplicit(Writer, 0, this.distributionPoint);
				if (this.onlySomeReasons.HasValue)
					WriteBitStringImplicit(Writer, 1, this.onlySomeReasons.Value);
				if (this.indirectCRL.HasValue && !this.indirectCRL.Value.Equals(false))
					WriteBooleanImplicit(Writer, 2, this.indirectCRL.Value);
				if (this.containsUserAttributeCerts.HasValue && !this.containsUserAttributeCerts.Value.Equals(true))
					WriteBooleanImplicit(Writer, 3, this.containsUserAttributeCerts.Value);
				if (this.containsAACerts.HasValue && !this.containsAACerts.Value.Equals(true))
					WriteBooleanImplicit(Writer, 4, this.containsAACerts.Value);
				if (this.containsSOAPublicKeyCerts.HasValue && !this.containsSOAPublicKeyCerts.Value.Equals(true))
					WriteBooleanImplicit(Writer, 5, this.containsSOAPublicKeyCerts.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AAIssuingDistPointSyntax _Typed)) return false;
			if (this.GetType() == typeof(AAIssuingDistPointSyntax) && Object.GetType() != typeof(AAIssuingDistPointSyntax)) return Object.Equals(this);
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			if (!AreEqual(this.onlySomeReasons, _Typed.onlySomeReasons)) return false;
			if (!AreEqual(this.indirectCRL, _Typed.indirectCRL)) return false;
			if (!AreEqual(this.containsUserAttributeCerts, _Typed.containsUserAttributeCerts)) return false;
			if (!AreEqual(this.containsAACerts, _Typed.containsAACerts)) return false;
			if (!AreEqual(this.containsSOAPublicKeyCerts, _Typed.containsSOAPublicKeyCerts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.distributionPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlySomeReasons);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirectCRL);
			_Result ^= _Result << 5 ^ CalcHashCode(this.containsUserAttributeCerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.containsAACerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.containsSOAPublicKeyCerts);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.63":   // aAissuingDistributionPoint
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

	public partial class certificateExactMatch : MATCHING_RULE
	{
		public certificateExactMatch()
		{
			this.AssertionType = new CertificateExactAssertion();
			this.ldapSyntax = new certExactAssertion().id;
			this.ldapName = new string[] { "certificateExactMatch" };
			this.ldapDesc = "X.509 Certificate Exact Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_certificateExactMatch;
		}

		public new static certificateExactMatch Create(Asn1F.AsnReader Reader)
		{
			certificateExactMatch _Result = new certificateExactMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificateExactMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificateExactMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificateExactAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public System.Numerics.BigInteger serialNumber;
		public Name issuer;

		public static CertificateExactAssertion Create(Asn1F.AsnReader Reader)
		{
			CertificateExactAssertion _Result = new CertificateExactAssertion();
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
			this.serialNumber = ReadInteger(Reader);
			this.issuer = Name.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateExactAssertion();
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
				WriteInteger(Writer, this.serialNumber);
				this.issuer.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateExactAssertion _Typed)) return false;
			if (this.GetType() == typeof(CertificateExactAssertion) && Object.GetType() != typeof(CertificateExactAssertion)) return Object.Equals(this);
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.34":   // certificateExactMatch
				case "1.3.6.1.1.15.1":   // certExactAssertion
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

	public partial class certificateMatch : MATCHING_RULE
	{
		public certificateMatch()
		{
			this.AssertionType = new CertificateAssertion();
			this.ldapSyntax = new certAssertion().id;
			this.ldapName = new string[] { "certificateMatch" };
			this.ldapDesc = "X.509 Certificate Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_certificateMatch;
		}

		public new static certificateMatch Create(Asn1F.AsnReader Reader)
		{
			certificateMatch _Result = new certificateMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificateMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificateMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificateAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public System.Numerics.BigInteger? serialNumber;
		public Name issuer;
		public byte[] subjectKeyIdentifier;
		public AuthorityKeyIdentifier authorityKeyIdentifier;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time certificateValid;
		public System.DateTimeOffset? privateKeyValid;
		public Asn1.ObjectId subjectPublicKeyAlgID;
		public KeyUsage? keyUsage;
		public AltNameType subjectAltName;
		public Asn1.ObjectId[] policy;
		public Name pathToName;
		public Name subject;
		public NameConstraintsSyntax nameConstraints;

		public static CertificateAssertion Create(Asn1F.AsnReader Reader)
		{
			CertificateAssertion _Result = new CertificateAssertion();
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
			TryReadIntegerImplicit(Reader, 0, this.serialNumber, out this.serialNumber);
			TryReadConstructExplicit<Name>(Reader, 1, this.issuer, out this.issuer);
			TryReadOctetStringImplicit(Reader, 2, this.subjectKeyIdentifier, out this.subjectKeyIdentifier);
			TryReadConstructImplicit<AuthorityKeyIdentifier>(Reader, 3, this.authorityKeyIdentifier, out this.authorityKeyIdentifier);
			if (!(this.authorityKeyIdentifier is null))
			{
				if (!((!(this.authorityKeyIdentifier.authorityCertIssuer is null) && !(this.authorityKeyIdentifier.authorityCertSerialNumber is null)) || (this.authorityKeyIdentifier.authorityCertIssuer is null && this.authorityKeyIdentifier.authorityCertSerialNumber is null)))
					throw new Asn1F.AsnContentException("authorityKeyIdentifier out of bounds.");
			}
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Time>(Reader, 4, this.certificateValid, out this.certificateValid);
			TryReadGeneralizedTimeImplicit(Reader, 5, this.privateKeyValid, out this.privateKeyValid);
			TryReadObjectIdImplicit(Reader, 6, this.subjectPublicKeyAlgID, out this.subjectPublicKeyAlgID);
			TryReadEnumerationImplicit<KeyUsage>(Reader, 7, this.keyUsage, out this.keyUsage);
			TryReadConstructExplicit<AltNameType>(Reader, 8, this.subjectAltName, out this.subjectAltName);
			TryReadArrayImplicit<Asn1.ObjectId>(Reader, 9, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.policy, out this.policy);
			if (!(this.policy is null))
			{
				if (!(Asn1.Construct.CheckSize(this.policy, _DefinedValues.policySize)))
					throw new Asn1F.AsnContentException("policy out of bounds.");
			}
			TryReadConstructExplicit<Name>(Reader, 10, this.pathToName, out this.pathToName);
			TryReadConstructExplicit<Name>(Reader, 11, this.subject, out this.subject);
			TryReadConstructImplicit<NameConstraintsSyntax>(Reader, 12, this.nameConstraints, out this.nameConstraints);
			if (!(this.nameConstraints is null))
			{
				if (!((!(this.nameConstraints.permittedSubtrees is null)) || (!(this.nameConstraints.excludedSubtrees is null))))
					throw new Asn1F.AsnContentException("nameConstraints out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateAssertion();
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
				if (this.serialNumber.HasValue)
					WriteIntegerImplicit(Writer, 0, this.serialNumber.Value);
				if (!(this.issuer is null))
					WriteConstructExplicit(Writer, 1, this.issuer);
				if (!(this.subjectKeyIdentifier is null))
					WriteOctetStringImplicit(Writer, 2, this.subjectKeyIdentifier);
				if (!(this.authorityKeyIdentifier is null))
				{
					if (!((!(this.authorityKeyIdentifier.authorityCertIssuer is null) && !(this.authorityKeyIdentifier.authorityCertSerialNumber is null)) || (this.authorityKeyIdentifier.authorityCertIssuer is null && this.authorityKeyIdentifier.authorityCertSerialNumber is null)))
						throw new Asn1F.AsnContentException("authorityKeyIdentifier out of bounds.");
				}
				if (!(this.authorityKeyIdentifier is null))
					WriteConstructImplicit(Writer, 3, this.authorityKeyIdentifier);
				if (!(this.certificateValid is null))
					WriteConstructExplicit(Writer, 4, this.certificateValid);
				if (this.privateKeyValid.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 5, this.privateKeyValid.Value);
				if (!(this.subjectPublicKeyAlgID is null))
					WriteObjectIdImplicit(Writer, 6, this.subjectPublicKeyAlgID);
				if (this.keyUsage.HasValue)
					WriteBitStringImplicit(Writer, 7, this.keyUsage.Value);
				if (!(this.subjectAltName is null))
					WriteConstructExplicit(Writer, 8, this.subjectAltName);
				if (!(this.policy is null))
				{
					if (!(Asn1.Construct.CheckSize(this.policy, _DefinedValues.policySize)))
						throw new Asn1F.AsnContentException("policy out of bounds.");
				}
				if (!(this.policy is null))
					WriteArrayImplicit(Writer, 9, this.policy, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.pathToName is null))
					WriteConstructExplicit(Writer, 10, this.pathToName);
				if (!(this.subject is null))
					WriteConstructExplicit(Writer, 11, this.subject);
				if (!(this.nameConstraints is null))
				{
					if (!((!(this.nameConstraints.permittedSubtrees is null)) || (!(this.nameConstraints.excludedSubtrees is null))))
						throw new Asn1F.AsnContentException("nameConstraints out of bounds.");
				}
				if (!(this.nameConstraints is null))
					WriteConstructImplicit(Writer, 12, this.nameConstraints);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateAssertion _Typed)) return false;
			if (this.GetType() == typeof(CertificateAssertion) && Object.GetType() != typeof(CertificateAssertion)) return Object.Equals(this);
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.subjectKeyIdentifier, _Typed.subjectKeyIdentifier)) return false;
			if (!AreEqual(this.authorityKeyIdentifier, _Typed.authorityKeyIdentifier)) return false;
			if (!AreEqual(this.certificateValid, _Typed.certificateValid)) return false;
			if (!AreEqual(this.privateKeyValid, _Typed.privateKeyValid)) return false;
			if (!AreEqual(this.subjectPublicKeyAlgID, _Typed.subjectPublicKeyAlgID)) return false;
			if (!AreEqual(this.keyUsage, _Typed.keyUsage)) return false;
			if (!AreEqual(this.subjectAltName, _Typed.subjectAltName)) return false;
			if (!AreEqual(this.policy, _Typed.policy)) return false;
			if (!AreEqual(this.pathToName, _Typed.pathToName)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.nameConstraints, _Typed.nameConstraints)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authorityKeyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificateValid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKeyValid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPublicKeyAlgID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyUsage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectAltName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.policy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pathToName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameConstraints);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.35":   // certificateMatch
				case "1.3.6.1.1.15.2":   // certAssertion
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

	public partial class AltNameType : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum builtinNameFormEnum
		{
			rfc822Name = 1,
			dNSName = 2,
			x400Address = 3,
			directoryName = 4,
			ediPartyName = 5,
			uniformResourceIdentifier = 6,
			iPAddress = 7,
			registeredId = 8
		}

		public enum _Options
		{
			builtinNameForm,
			otherNameForm
		}

		public _Options _choice;
		public builtinNameFormEnum? builtinNameForm;
		public Asn1.ObjectId otherNameForm;

		public static AltNameType Create(Asn1F.AsnReader Reader)
		{
			AltNameType _Result = new AltNameType();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 10: // Enumerated
					this.builtinNameForm = ReadEnumeration<builtinNameFormEnum>(Reader);
					this._choice = _Options.builtinNameForm;
					break;

				case 6: // ObjectIdentifier
					this.otherNameForm = ReadObjectId(Reader);
					this._choice = _Options.otherNameForm;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AltNameType _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 6:
				case 10:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new AltNameType();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.builtinNameForm:
					if (this.builtinNameForm.HasValue)
						WriteEnumeration(Writer, this.builtinNameForm.Value);
					break;

				case _Options.otherNameForm:
					if (!(this.otherNameForm is null))
						WriteObjectId(Writer, this.otherNameForm);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AltNameType _Typed)) return false;
			if (this.GetType() == typeof(AltNameType) && Object.GetType() != typeof(AltNameType)) return Object.Equals(this);
			if (!AreEqual(this.builtinNameForm, _Typed.builtinNameForm)) return false;
			if (!AreEqual(this.otherNameForm, _Typed.otherNameForm)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.builtinNameForm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherNameForm);
			return _Result;
		}
	}

	public partial class certificatePairExactMatch : MATCHING_RULE
	{
		public certificatePairExactMatch()
		{
			this.AssertionType = new CertificatePairExactAssertion();
			this.ldapSyntax = new certPairExactAssertion().id;
			this.ldapName = new string[] { "certificatePairExactMatch" };
			this.ldapDesc = "X.509 Certificate Pair Exact Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_certificatePairExactMatch;
		}

		public new static certificatePairExactMatch Create(Asn1F.AsnReader Reader)
		{
			certificatePairExactMatch _Result = new certificatePairExactMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificatePairExactMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificatePairExactMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificatePairExactAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public CertificateExactAssertion issuedToThisCAAssertion;
		public CertificateExactAssertion issuedByThisCAAssertion;

		public static CertificatePairExactAssertion Create(Asn1F.AsnReader Reader)
		{
			CertificatePairExactAssertion _Result = new CertificatePairExactAssertion();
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
			TryReadConstructImplicit<CertificateExactAssertion>(Reader, 0, this.issuedToThisCAAssertion, out this.issuedToThisCAAssertion);
			TryReadConstructImplicit<CertificateExactAssertion>(Reader, 1, this.issuedByThisCAAssertion, out this.issuedByThisCAAssertion);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificatePairExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificatePairExactAssertion();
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
				if (!(this.issuedToThisCAAssertion is null))
					WriteConstructImplicit(Writer, 0, this.issuedToThisCAAssertion);
				if (!(this.issuedByThisCAAssertion is null))
					WriteConstructImplicit(Writer, 1, this.issuedByThisCAAssertion);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificatePairExactAssertion _Typed)) return false;
			if (this.GetType() == typeof(CertificatePairExactAssertion) && Object.GetType() != typeof(CertificatePairExactAssertion)) return Object.Equals(this);
			if (!AreEqual(this.issuedToThisCAAssertion, _Typed.issuedToThisCAAssertion)) return false;
			if (!AreEqual(this.issuedByThisCAAssertion, _Typed.issuedByThisCAAssertion)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuedToThisCAAssertion);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuedByThisCAAssertion);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.36":   // certificatePairExactMatch
				case "1.3.6.1.1.15.3":   // certPairExactAssertion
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

	public partial class certificatePairMatch : MATCHING_RULE
	{
		public certificatePairMatch()
		{
			this.AssertionType = new CertificatePairAssertion();
			this.ldapSyntax = new certPairAssertion().id;
			this.ldapName = new string[] { "certificatePairMatch" };
			this.ldapDesc = "X.509 Certificate Pair Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_certificatePairMatch;
		}

		public new static certificatePairMatch Create(Asn1F.AsnReader Reader)
		{
			certificatePairMatch _Result = new certificatePairMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificatePairMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificatePairMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificatePairAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public CertificateAssertion issuedToThisCAAssertion;
		public CertificateAssertion issuedByThisCAAssertion;

		public static CertificatePairAssertion Create(Asn1F.AsnReader Reader)
		{
			CertificatePairAssertion _Result = new CertificatePairAssertion();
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
			TryReadConstructImplicit<CertificateAssertion>(Reader, 0, this.issuedToThisCAAssertion, out this.issuedToThisCAAssertion);
			TryReadConstructImplicit<CertificateAssertion>(Reader, 1, this.issuedByThisCAAssertion, out this.issuedByThisCAAssertion);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificatePairAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificatePairAssertion();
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
				if (!(this.issuedToThisCAAssertion is null))
					WriteConstructImplicit(Writer, 0, this.issuedToThisCAAssertion);
				if (!(this.issuedByThisCAAssertion is null))
					WriteConstructImplicit(Writer, 1, this.issuedByThisCAAssertion);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificatePairAssertion _Typed)) return false;
			if (this.GetType() == typeof(CertificatePairAssertion) && Object.GetType() != typeof(CertificatePairAssertion)) return Object.Equals(this);
			if (!AreEqual(this.issuedToThisCAAssertion, _Typed.issuedToThisCAAssertion)) return false;
			if (!AreEqual(this.issuedByThisCAAssertion, _Typed.issuedByThisCAAssertion)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuedToThisCAAssertion);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuedByThisCAAssertion);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.37":   // certificatePairMatch
				case "1.3.6.1.1.15.4":   // certPairAssertion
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

	public partial class certificateListExactMatch : MATCHING_RULE
	{
		public certificateListExactMatch()
		{
			this.AssertionType = new CertificateListExactAssertion();
			this.ldapSyntax = new certListExactAssertion().id;
			this.ldapName = new string[] { "certificateListExactMatch" };
			this.ldapDesc = "X.509 Certificate List Exact Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_certificateListExactMatch;
		}

		public new static certificateListExactMatch Create(Asn1F.AsnReader Reader)
		{
			certificateListExactMatch _Result = new certificateListExactMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificateListExactMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificateListExactMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificateListExactAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Name issuer;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time thisUpdate;
		public DistributionPointName distributionPoint;

		public static CertificateListExactAssertion Create(Asn1F.AsnReader Reader)
		{
			CertificateListExactAssertion _Result = new CertificateListExactAssertion();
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
			this.issuer = Name.Create(Reader);
			this.thisUpdate = Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.Create(Reader);
			DistributionPointName.TryCreate(Reader, out this.distributionPoint);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateListExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateListExactAssertion();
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
				this.issuer.Write(Writer);
				this.thisUpdate.Write(Writer);
				if (!(this.distributionPoint is null))
					this.distributionPoint.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateListExactAssertion _Typed)) return false;
			if (this.GetType() == typeof(CertificateListExactAssertion) && Object.GetType() != typeof(CertificateListExactAssertion)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.thisUpdate, _Typed.thisUpdate)) return false;
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.distributionPoint);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.38":   // certificateListExactMatch
				case "1.3.6.1.1.15.5":   // certListExactAssertion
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

	public partial class certificateListMatch : MATCHING_RULE
	{
		public certificateListMatch()
		{
			this.AssertionType = new CertificateListAssertion();
			this.ldapSyntax = new certListAssertion().id;
			this.ldapName = new string[] { "certificateListMatch" };
			this.ldapDesc = "X.509 Certificate List Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_certificateListMatch;
		}

		public new static certificateListMatch Create(Asn1F.AsnReader Reader)
		{
			certificateListMatch _Result = new certificateListMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificateListMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificateListMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificateListAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Name issuer;
		public System.Numerics.BigInteger? minCRLNumber;
		public System.Numerics.BigInteger? maxCRLNumber;
		public ReasonFlags? reasonFlags;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time dateAndTime;
		public DistributionPointName distributionPoint;
		public AuthorityKeyIdentifier authorityKeyIdentifier;

		public static CertificateListAssertion Create(Asn1F.AsnReader Reader)
		{
			CertificateListAssertion _Result = new CertificateListAssertion();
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
			Name.TryCreate(Reader, out this.issuer);
			TryReadIntegerImplicit(Reader, 0, this.minCRLNumber, out this.minCRLNumber);
			if (!(this.minCRLNumber is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.minCRLNumber, _DefinedValues.minCRLNumberInSet)))
					throw new Asn1F.AsnContentException("minCRLNumber out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 1, this.maxCRLNumber, out this.maxCRLNumber);
			if (!(this.maxCRLNumber is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.maxCRLNumber, _DefinedValues.maxCRLNumberInSet)))
					throw new Asn1F.AsnContentException("maxCRLNumber out of bounds.");
			}
			TryReadEnumeration<ReasonFlags>(Reader, Asn1F.UniversalTagNumber.BitString, this.reasonFlags, out this.reasonFlags);
			Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.TryCreate(Reader, out this.dateAndTime);
			TryReadConstructExplicit<DistributionPointName>(Reader, 2, this.distributionPoint, out this.distributionPoint);
			TryReadConstructImplicit<AuthorityKeyIdentifier>(Reader, 3, this.authorityKeyIdentifier, out this.authorityKeyIdentifier);
			if (!(this.authorityKeyIdentifier is null))
			{
				if (!((!(this.authorityKeyIdentifier.authorityCertIssuer is null) && !(this.authorityKeyIdentifier.authorityCertSerialNumber is null)) || (this.authorityKeyIdentifier.authorityCertIssuer is null && this.authorityKeyIdentifier.authorityCertSerialNumber is null)))
					throw new Asn1F.AsnContentException("authorityKeyIdentifier out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateListAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateListAssertion();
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
				if (!(this.issuer is null))
					this.issuer.Write(Writer);
				if (!(this.minCRLNumber is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.minCRLNumber, _DefinedValues.minCRLNumberInSet)))
						throw new Asn1F.AsnContentException("minCRLNumber out of bounds.");
				}
				if (this.minCRLNumber.HasValue)
					WriteIntegerImplicit(Writer, 0, this.minCRLNumber.Value);
				if (!(this.maxCRLNumber is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.maxCRLNumber, _DefinedValues.maxCRLNumberInSet)))
						throw new Asn1F.AsnContentException("maxCRLNumber out of bounds.");
				}
				if (this.maxCRLNumber.HasValue)
					WriteIntegerImplicit(Writer, 1, this.maxCRLNumber.Value);
				if (this.reasonFlags.HasValue)
					WriteBitString(Writer, this.reasonFlags.Value);
				if (!(this.dateAndTime is null))
					this.dateAndTime.Write(Writer);
				if (!(this.distributionPoint is null))
					WriteConstructExplicit(Writer, 2, this.distributionPoint);
				if (!(this.authorityKeyIdentifier is null))
				{
					if (!((!(this.authorityKeyIdentifier.authorityCertIssuer is null) && !(this.authorityKeyIdentifier.authorityCertSerialNumber is null)) || (this.authorityKeyIdentifier.authorityCertIssuer is null && this.authorityKeyIdentifier.authorityCertSerialNumber is null)))
						throw new Asn1F.AsnContentException("authorityKeyIdentifier out of bounds.");
				}
				if (!(this.authorityKeyIdentifier is null))
					WriteConstructImplicit(Writer, 3, this.authorityKeyIdentifier);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateListAssertion _Typed)) return false;
			if (this.GetType() == typeof(CertificateListAssertion) && Object.GetType() != typeof(CertificateListAssertion)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.minCRLNumber, _Typed.minCRLNumber)) return false;
			if (!AreEqual(this.maxCRLNumber, _Typed.maxCRLNumber)) return false;
			if (!AreEqual(this.reasonFlags, _Typed.reasonFlags)) return false;
			if (!AreEqual(this.dateAndTime, _Typed.dateAndTime)) return false;
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			if (!AreEqual(this.authorityKeyIdentifier, _Typed.authorityKeyIdentifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minCRLNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maxCRLNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.reasonFlags);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dateAndTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.distributionPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authorityKeyIdentifier);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.39":   // certificateListMatch
				case "1.3.6.1.1.15.6":   // certListAssertion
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

	public partial class algorithmIdentifierMatch : MATCHING_RULE
	{
		public algorithmIdentifierMatch()
		{
			this.AssertionType = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
			this.ldapSyntax = new algorithmIdentifier().id;
			this.ldapName = new string[] { "algorithmIdentifierMatch" };
			this.ldapDesc = "X.509 Algorithm Identifier Match";
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_algorithmIdentifierMatch;
		}

		public new static algorithmIdentifierMatch Create(Asn1F.AsnReader Reader)
		{
			algorithmIdentifierMatch _Result = new algorithmIdentifierMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out algorithmIdentifierMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new algorithmIdentifierMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class policyMatch : MATCHING_RULE
	{
		public policyMatch()
		{
			this.AssertionType = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_policyMatch;
		}

		public new static policyMatch Create(Asn1F.AsnReader Reader)
		{
			policyMatch _Result = new policyMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out policyMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new policyMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pkiPathMatch : MATCHING_RULE
	{
		public pkiPathMatch()
		{
			this.AssertionType = new PkiPathMatchSyntax();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_pkiPathMatch;
		}

		public new static pkiPathMatch Create(Asn1F.AsnReader Reader)
		{
			pkiPathMatch _Result = new pkiPathMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkiPathMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkiPathMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PkiPathMatchSyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
	{
		public Name firstIssuer;
		public Name lastSubject;

		public static PkiPathMatchSyntax Create(Asn1F.AsnReader Reader)
		{
			PkiPathMatchSyntax _Result = new PkiPathMatchSyntax();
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
			this.firstIssuer = Name.Create(Reader);
			this.lastSubject = Name.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PkiPathMatchSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PkiPathMatchSyntax();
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
				this.firstIssuer.Write(Writer);
				this.lastSubject.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PkiPathMatchSyntax _Typed)) return false;
			if (this.GetType() == typeof(PkiPathMatchSyntax) && Object.GetType() != typeof(PkiPathMatchSyntax)) return Object.Equals(this);
			if (!AreEqual(this.firstIssuer, _Typed.firstIssuer)) return false;
			if (!AreEqual(this.lastSubject, _Typed.lastSubject)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.firstIssuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastSubject);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.62":   // pkiPathMatch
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

	public partial class enhancedCertificateMatch : MATCHING_RULE
	{
		public enhancedCertificateMatch()
		{
			this.AssertionType = new EnhancedCertificateAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_mr_enhancedCertificateMatch;
		}

		public new static enhancedCertificateMatch Create(Asn1F.AsnReader Reader)
		{
			enhancedCertificateMatch _Result = new enhancedCertificateMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out enhancedCertificateMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new enhancedCertificateMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class EnhancedCertificateAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
	{
		public System.Numerics.BigInteger? serialNumber;
		public Name issuer;
		public byte[] subjectKeyIdentifier;
		public AuthorityKeyIdentifier authorityKeyIdentifier;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time certificateValid;
		public System.DateTimeOffset? privateKeyValid;
		public Asn1.ObjectId subjectPublicKeyAlgID;
		public KeyUsage? keyUsage;
		public AltName subjectAltName;
		public Asn1.ObjectId[] policy;
		public GeneralName[] pathToName;
		public Name subject;
		public NameConstraintsSyntax nameConstraints;

		public static EnhancedCertificateAssertion Create(Asn1F.AsnReader Reader)
		{
			EnhancedCertificateAssertion _Result = new EnhancedCertificateAssertion();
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
			TryReadIntegerImplicit(Reader, 0, this.serialNumber, out this.serialNumber);
			TryReadConstructExplicit<Name>(Reader, 1, this.issuer, out this.issuer);
			TryReadOctetStringImplicit(Reader, 2, this.subjectKeyIdentifier, out this.subjectKeyIdentifier);
			TryReadConstructImplicit<AuthorityKeyIdentifier>(Reader, 3, this.authorityKeyIdentifier, out this.authorityKeyIdentifier);
			if (!(this.authorityKeyIdentifier is null))
			{
				if (!((!(this.authorityKeyIdentifier.authorityCertIssuer is null) && !(this.authorityKeyIdentifier.authorityCertSerialNumber is null)) || (this.authorityKeyIdentifier.authorityCertIssuer is null && this.authorityKeyIdentifier.authorityCertSerialNumber is null)))
					throw new Asn1F.AsnContentException("authorityKeyIdentifier out of bounds.");
			}
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Time>(Reader, 4, this.certificateValid, out this.certificateValid);
			TryReadGeneralizedTimeImplicit(Reader, 5, this.privateKeyValid, out this.privateKeyValid);
			TryReadObjectIdImplicit(Reader, 6, this.subjectPublicKeyAlgID, out this.subjectPublicKeyAlgID);
			TryReadEnumerationImplicit<KeyUsage>(Reader, 7, this.keyUsage, out this.keyUsage);
			TryReadConstructImplicit<AltName>(Reader, 8, this.subjectAltName, out this.subjectAltName);
			TryReadArrayImplicit<Asn1.ObjectId>(Reader, 9, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.policy, out this.policy);
			if (!(this.policy is null))
			{
				if (!(Asn1.Construct.CheckSize(this.policy, _DefinedValues.policySize)))
					throw new Asn1F.AsnContentException("policy out of bounds.");
			}
			TryReadArrayImplicit<GeneralName>(Reader, 10, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.pathToName, out this.pathToName);
			if (!(this.pathToName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.pathToName, _DefinedValues.pathToNameSize)))
					throw new Asn1F.AsnContentException("pathToName out of bounds.");
			}
			TryReadConstructExplicit<Name>(Reader, 11, this.subject, out this.subject);
			TryReadConstructImplicit<NameConstraintsSyntax>(Reader, 12, this.nameConstraints, out this.nameConstraints);
			if (!(this.nameConstraints is null))
			{
				if (!((!(this.nameConstraints.permittedSubtrees is null)) || (!(this.nameConstraints.excludedSubtrees is null))))
					throw new Asn1F.AsnContentException("nameConstraints out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EnhancedCertificateAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EnhancedCertificateAssertion();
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
				if (this.serialNumber.HasValue)
					WriteIntegerImplicit(Writer, 0, this.serialNumber.Value);
				if (!(this.issuer is null))
					WriteConstructExplicit(Writer, 1, this.issuer);
				if (!(this.subjectKeyIdentifier is null))
					WriteOctetStringImplicit(Writer, 2, this.subjectKeyIdentifier);
				if (!(this.authorityKeyIdentifier is null))
				{
					if (!((!(this.authorityKeyIdentifier.authorityCertIssuer is null) && !(this.authorityKeyIdentifier.authorityCertSerialNumber is null)) || (this.authorityKeyIdentifier.authorityCertIssuer is null && this.authorityKeyIdentifier.authorityCertSerialNumber is null)))
						throw new Asn1F.AsnContentException("authorityKeyIdentifier out of bounds.");
				}
				if (!(this.authorityKeyIdentifier is null))
					WriteConstructImplicit(Writer, 3, this.authorityKeyIdentifier);
				if (!(this.certificateValid is null))
					WriteConstructExplicit(Writer, 4, this.certificateValid);
				if (this.privateKeyValid.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 5, this.privateKeyValid.Value);
				if (!(this.subjectPublicKeyAlgID is null))
					WriteObjectIdImplicit(Writer, 6, this.subjectPublicKeyAlgID);
				if (this.keyUsage.HasValue)
					WriteBitStringImplicit(Writer, 7, this.keyUsage.Value);
				if (!(this.subjectAltName is null))
					WriteConstructImplicit(Writer, 8, this.subjectAltName);
				if (!(this.policy is null))
				{
					if (!(Asn1.Construct.CheckSize(this.policy, _DefinedValues.policySize)))
						throw new Asn1F.AsnContentException("policy out of bounds.");
				}
				if (!(this.policy is null))
					WriteArrayImplicit(Writer, 9, this.policy, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.pathToName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.pathToName, _DefinedValues.pathToNameSize)))
						throw new Asn1F.AsnContentException("pathToName out of bounds.");
				}
				if (!(this.pathToName is null))
					WriteArrayImplicit(Writer, 10, this.pathToName, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				if (!(this.subject is null))
					WriteConstructExplicit(Writer, 11, this.subject);
				if (!(this.nameConstraints is null))
				{
					if (!((!(this.nameConstraints.permittedSubtrees is null)) || (!(this.nameConstraints.excludedSubtrees is null))))
						throw new Asn1F.AsnContentException("nameConstraints out of bounds.");
				}
				if (!(this.nameConstraints is null))
					WriteConstructImplicit(Writer, 12, this.nameConstraints);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EnhancedCertificateAssertion _Typed)) return false;
			if (this.GetType() == typeof(EnhancedCertificateAssertion) && Object.GetType() != typeof(EnhancedCertificateAssertion)) return Object.Equals(this);
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.subjectKeyIdentifier, _Typed.subjectKeyIdentifier)) return false;
			if (!AreEqual(this.authorityKeyIdentifier, _Typed.authorityKeyIdentifier)) return false;
			if (!AreEqual(this.certificateValid, _Typed.certificateValid)) return false;
			if (!AreEqual(this.privateKeyValid, _Typed.privateKeyValid)) return false;
			if (!AreEqual(this.subjectPublicKeyAlgID, _Typed.subjectPublicKeyAlgID)) return false;
			if (!AreEqual(this.keyUsage, _Typed.keyUsage)) return false;
			if (!AreEqual(this.subjectAltName, _Typed.subjectAltName)) return false;
			if (!AreEqual(this.policy, _Typed.policy)) return false;
			if (!AreEqual(this.pathToName, _Typed.pathToName)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.nameConstraints, _Typed.nameConstraints)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authorityKeyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificateValid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKeyValid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPublicKeyAlgID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyUsage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectAltName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.policy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pathToName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameConstraints);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.65":   // enhancedCertificateMatch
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

	public partial class AltName : Asn1.Construct
	{
		public AltNameType altnameType;
		public GeneralName altNameValue;

		public static AltName Create(Asn1F.AsnReader Reader)
		{
			AltName _Result = new AltName();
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
			this.altnameType = AltNameType.Create(Reader);
			GeneralName.TryCreate(Reader, out this.altNameValue);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AltName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AltName();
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
				this.altnameType.Write(Writer);
				if (!(this.altNameValue is null))
					this.altNameValue.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AltName _Typed)) return false;
			if (this.GetType() == typeof(AltName) && Object.GetType() != typeof(AltName)) return Object.Equals(this);
			if (!AreEqual(this.altnameType, _Typed.altnameType)) return false;
			if (!AreEqual(this.altNameValue, _Typed.altNameValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.altnameType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.altNameValue);
			return _Result;
		}
	}

	public partial class certExactAssertion : SYNTAX_NAME
	{
		public certExactAssertion()
		{
			this.ldapDesc = "X.509 Certificate Exact Assertion";
			this.Type = new CertificateExactAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_certExactAssertion;
		}

		public new static certExactAssertion Create(Asn1F.AsnReader Reader)
		{
			certExactAssertion _Result = new certExactAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certExactAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class certAssertion : SYNTAX_NAME
	{
		public certAssertion()
		{
			this.ldapDesc = "X.509 Certificate Assertion";
			this.Type = new CertificateAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_certAssertion;
		}

		public new static certAssertion Create(Asn1F.AsnReader Reader)
		{
			certAssertion _Result = new certAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class certPairExactAssertion : SYNTAX_NAME
	{
		public certPairExactAssertion()
		{
			this.ldapDesc = "X.509 Certificate Pair Exact Assertion";
			this.Type = new CertificatePairExactAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_certPairExactAssertion;
		}

		public new static certPairExactAssertion Create(Asn1F.AsnReader Reader)
		{
			certPairExactAssertion _Result = new certPairExactAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certPairExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certPairExactAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class certPairAssertion : SYNTAX_NAME
	{
		public certPairAssertion()
		{
			this.ldapDesc = "X.509 Certificate Pair Assertion";
			this.Type = new CertificatePairAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_certPairAssertion;
		}

		public new static certPairAssertion Create(Asn1F.AsnReader Reader)
		{
			certPairAssertion _Result = new certPairAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certPairAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certPairAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class certListExactAssertion : SYNTAX_NAME
	{
		public certListExactAssertion()
		{
			this.ldapDesc = "X.509 Certificate List Exact Assertion";
			this.Type = new CertificateListExactAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_certListExactAssertion;
		}

		public new static certListExactAssertion Create(Asn1F.AsnReader Reader)
		{
			certListExactAssertion _Result = new certListExactAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certListExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certListExactAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class certListAssertion : SYNTAX_NAME
	{
		public certListAssertion()
		{
			this.ldapDesc = "X.509 Certificate List Assertion";
			this.Type = new CertificateListAssertion();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_certListAssertion;
		}

		public new static certListAssertion Create(Asn1F.AsnReader Reader)
		{
			certListAssertion _Result = new certListAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certListAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certListAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class algorithmIdentifier : SYNTAX_NAME
	{
		public algorithmIdentifier()
		{
			this.ldapDesc = "X.509 Algorithm Identifier";
			this.Type = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
			this.id = Waher.Security.PKCS.Certificates.CertificateExtensions._DefinedValues.id_ldx_algorithmIdentifier;
		}

		public new static algorithmIdentifier Create(Asn1F.AsnReader Reader)
		{
			algorithmIdentifier _Result = new algorithmIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out algorithmIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new algorithmIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

}

namespace Waher.Security.PKCS.Certificates
{
	public partial class TYPE_IDENTIFIER : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Type;

		public TYPE_IDENTIFIER()
		{
		}

		public static TYPE_IDENTIFIER Create(Asn1F.AsnReader Reader)
		{
			TYPE_IDENTIFIER _Result = new TYPE_IDENTIFIER();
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
			this.Type = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TYPE_IDENTIFIER _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TYPE_IDENTIFIER();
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
				WriteAny(Writer, this.Type);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TYPE_IDENTIFIER _Typed)) return false;
			if (this.GetType() == typeof(TYPE_IDENTIFIER) && Object.GetType() != typeof(TYPE_IDENTIFIER)) return Object.Equals(this);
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

	public interface ITYPE_IDENTIFIER_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class TYPE_IDENTIFIER_Type : Asn1.IdentifiableType, ITYPE_IDENTIFIER_Type
	{
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
