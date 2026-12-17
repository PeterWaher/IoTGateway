using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIX1Explicit88;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKIX1Implicit88.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX1Implicit88
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_ce = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 5 /* ds */, 29);
		public static readonly Asn1.ObjectId id_ce_authorityKeyIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 35);
		public static readonly Asn1.ObjectId id_ce_subjectKeyIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 14);
		public static readonly Asn1.ObjectId id_ce_keyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 15);
		public static readonly Asn1.ObjectId id_ce_privateKeyUsagePeriod = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 16);
		public static readonly Asn1.ObjectId id_ce_certificatePolicies = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 32);
		public static readonly Asn1.ObjectId anyPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce_certificatePolicies, 0);
		public static readonly Asn1.ObjectId id_ce_policyMappings = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 33);
		public static readonly Asn1.ObjectId id_ce_subjectAltName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 17);
		public static readonly Asn1.ObjectId id_ce_issuerAltName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 18);
		public static readonly Asn1.ObjectId id_ce_subjectDirectoryAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 9);
		public static readonly Asn1.ObjectId id_ce_basicConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 19);
		public static readonly Asn1.ObjectId id_ce_nameConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 30);
		public static readonly Asn1.ObjectId id_ce_policyConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 36);
		public static readonly Asn1.ObjectId id_ce_cRLDistributionPoints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 31);
		public static readonly Asn1.ObjectId id_ce_extKeyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 37);
		public static readonly Asn1.ObjectId anyExtendedKeyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce_extKeyUsage, 0);
		public static readonly Asn1.ObjectId id_kp_serverAuth = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_kp, 1);
		public static readonly Asn1.ObjectId id_kp_clientAuth = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_kp, 2);
		public static readonly Asn1.ObjectId id_kp_codeSigning = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_kp, 3);
		public static readonly Asn1.ObjectId id_kp_emailProtection = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_kp, 4);
		public static readonly Asn1.ObjectId id_kp_timeStamping = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_kp, 8);
		public static readonly Asn1.ObjectId id_kp_OCSPSigning = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_kp, 9);
		public static readonly Asn1.ObjectId id_ce_inhibitAnyPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 54);
		public static readonly Asn1.ObjectId id_ce_freshestCRL = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 46);
		public static readonly Asn1.ObjectId id_pe_authorityInfoAccess = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_pe, 1);
		public static readonly Asn1.ObjectId id_pe_subjectInfoAccess = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_pe, 11);
		public static readonly Asn1.ObjectId id_ce_cRLNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 20);
		public static readonly Asn1.ObjectId id_ce_issuingDistributionPoint = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 28);
		public static readonly Asn1.ObjectId id_ce_deltaCRLIndicator = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 27);
		public static readonly Asn1.ObjectId id_ce_cRLReasons = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 21);
		public static readonly Asn1.ObjectId id_ce_certificateIssuer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 29);
		public static readonly Asn1.ObjectId id_ce_holdInstructionCode = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 23);
		public static readonly Asn1.ObjectId holdInstruction = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 2 /* member_body */, 840 /* us */, 10040 /* x9cm */, 2);
		public static readonly Asn1.ObjectId id_holdinstruction_none = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.holdInstruction, 1);
		public static readonly Asn1.ObjectId id_holdinstruction_callissuer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.holdInstruction, 2);
		public static readonly Asn1.ObjectId id_holdinstruction_reject = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.holdInstruction, 3);
		public static readonly Asn1.ObjectId id_ce_invalidityDate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit88._DefinedValues.id_ce, 24);
		public static readonly Asn1.Construct.ISet authorityCertIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet policyQualifierIdInSet = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_qt_cps), new Asn1.Construct.SingleValue<Asn1.ObjectId>(Waher.Security.PKCS.Certificates.PKIX1Explicit88._DefinedValues.id_qt_unotice));
		public static readonly Asn1.Construct.ISet policyQualifiersSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ia5StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet visibleStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet utf8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet pathLenConstraintInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet minimumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet maximumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet permittedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet excludedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet requireExplicitPolicyInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet inhibitPolicyMappingInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet fullNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameRelativeToCRLIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet cRLIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class AuthorityKeyIdentifier : Asn1.Construct
	{
		public byte[] keyIdentifier;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName[] authorityCertIssuer;
		public System.Numerics.BigInteger? authorityCertSerialNumber;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.AuthorityKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.AuthorityKeyIdentifier _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.AuthorityKeyIdentifier();
			_Result.Read(Reader);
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
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.TryCreate(_Reader1, out _Item1), this.authorityCertIssuer, out this.authorityCertIssuer);
			if (!(this.authorityCertIssuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.authorityCertIssuer, _DefinedValues.authorityCertIssuerSize)))
					throw new Asn1F.AsnContentException("authorityCertIssuer out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 2, this.authorityCertSerialNumber, out this.authorityCertSerialNumber);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.AuthorityKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.AuthorityKeyIdentifier();
			_Result.Read(Reader);
			return true;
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
					WriteArrayImplicit(Writer, 1, this.authorityCertIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Item1) => _Item1.Write(_Writer1));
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
	}

	[System.Flags]
	public enum KeyUsage
	{
		digitalSignature = 1,
		nonRepudiation = 2,
		keyEncipherment = 4,
		dataEncipherment = 8,
		keyAgreement = 16,
		keyCertSign = 32,
		cRLSign = 64,
		encipherOnly = 128,
		decipherOnly = 256
	}

	public partial class PrivateKeyUsagePeriod : Asn1.Construct
	{
		public System.DateTimeOffset? notBefore;
		public System.DateTimeOffset? notAfter;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.PrivateKeyUsagePeriod Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.PrivateKeyUsagePeriod _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.PrivateKeyUsagePeriod();
			_Result.Read(Reader);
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

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.PrivateKeyUsagePeriod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.PrivateKeyUsagePeriod();
			_Result.Read(Reader);
			return true;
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
	}

	public partial class PolicyInformation : Asn1.Construct
	{
		public Asn1.ObjectId policyIdentifier;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo[] policyQualifiers;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyInformation Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyInformation _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyInformation();
			_Result.Read(Reader);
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
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo.TryCreate(_Reader1, out _Item1), this.policyQualifiers, out this.policyQualifiers);
			if (!(this.policyQualifiers is null))
			{
				if (!(Asn1.Construct.CheckSize(this.policyQualifiers, _DefinedValues.policyQualifiersSize)))
					throw new Asn1F.AsnContentException("policyQualifiers out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyInformation();
			_Result.Read(Reader);
			return true;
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
					WriteArray(Writer, this.policyQualifiers, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo _Item1) => _Item1.Write(_Writer1));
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
		public Asn1.IIdentifiableType qualifier;
		public byte[] _rawqualifier;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo();
			_Result.Read(Reader);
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
			if (!(Asn1.Construct.CheckInSet(this.policyQualifierId, _DefinedValues.policyQualifierIdInSet)))
				throw new Asn1F.AsnContentException("policyQualifierId out of bounds.");
			this._rawqualifier = ReadEncoded(Reader);

			Reader.ThrowIfNotEmpty();

			this.qualifier = DecodeIdentifiable<Asn1.IIdentifiableType>(this.policyQualifierId, this._rawqualifier, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.PolicyQualifierInfo();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (!(Asn1.Construct.CheckInSet(this.policyQualifierId, _DefinedValues.policyQualifierIdInSet)))
					throw new Asn1F.AsnContentException("policyQualifierId out of bounds.");
				WriteObjectId(Writer, this.policyQualifierId);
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

	public partial class UserNotice : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference noticeRef;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText explicitText;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.UserNotice Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.UserNotice _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.UserNotice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference.TryCreate(Reader, out this.noticeRef);
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText.TryCreate(Reader, out this.explicitText);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.UserNotice _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.UserNotice();
			_Result.Read(Reader);
			return true;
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText organization;
		public System.Numerics.BigInteger[] noticeNumbers;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.organization = Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText.Create(Reader);
			this.noticeNumbers = ReadSequenceOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.NoticeReference();
			_Result.Read(Reader);
			return true;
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
			ia5String,
			visibleString,
			bmpString,
			utf8String
		}

		public _Options _choice;
		public string ia5String;
		public string visibleString;
		public string bmpString;
		public string utf8String;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 22: // IA5String
				case 54: // IA5String, constructed
					this.ia5String = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
					if (!(Asn1.Construct.CheckSize(this.ia5String, _DefinedValues.ia5StringSize)))
						throw new Asn1F.AsnContentException("ia5String out of bounds.");
					this._choice = _Options.ia5String;
					break;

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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 22:
				case 26:
				case 30:
				case 44:
				case 54:
				case 58:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.DisplayText();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.ia5String:
					if (!(Asn1.Construct.CheckSize(this.ia5String, _DefinedValues.ia5StringSize)))
						throw new Asn1F.AsnContentException("ia5String out of bounds.");
					if (!(this.ia5String is null))
						WriteString(Writer, this.ia5String, Asn1F.UniversalTagNumber.IA5String);
					break;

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
			if (!AreEqual(this.ia5String, _Typed.ia5String)) return false;
			if (!AreEqual(this.visibleString, _Typed.visibleString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ia5String);
			_Result ^= _Result << 5 ^ CalcHashCode(this.visibleString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			return _Result;
		}
	}

	public partial class PolicyMappingsSeq : Asn1.Construct
	{
		public Asn1.ObjectId issuerDomainPolicy;
		public Asn1.ObjectId subjectDomainPolicy;

		public static PolicyMappingsSeq Create(Asn1F.AsnReader Reader)
		{
			PolicyMappingsSeq _Result = new PolicyMappingsSeq();
			_Result.Read(Reader);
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

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicyMappingsSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicyMappingsSeq();
			_Result.Read(Reader);
			return true;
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
			if (!(Object is PolicyMappingsSeq _Typed)) return false;
			if (this.GetType() == typeof(PolicyMappingsSeq) && Object.GetType() != typeof(PolicyMappingsSeq)) return Object.Equals(this);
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

	public partial class GeneralName : Asn1.Construct
	{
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
		public AnotherName otherName;
		public string rfc822Name;
		public string dNSName;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress x400Address;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name directoryName;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName ediPartyName;
		public string uniformResourceIdentifier;
		public byte[] iPAddress;
		public Asn1.ObjectId registeredID;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.otherName = ReadConstructImplicit<AnotherName>(Reader, 0);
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
					this.x400Address = ReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.ORAddress>(Reader, 3);
					this._choice = _Options.x400Address;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.directoryName = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name>(Reader, 4);
					this._choice = _Options.directoryName;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.ediPartyName = ReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName>(Reader, 5);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName();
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
	}

	public partial class AnotherName : Asn1.Construct
	{
		public Asn1.ObjectId type_id;
		public Asn1.IIdentifiableType @value;
		public byte[] _rawvalue;

		public static AnotherName Create(Asn1F.AsnReader Reader)
		{
			AnotherName _Result = new AnotherName();
			_Result.Read(Reader);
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

			this.@value = DecodeIdentifiable<Asn1.IIdentifiableType>(this.type_id, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AnotherName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AnotherName();
			_Result.Read(Reader);
			return true;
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
			if (!(Object is AnotherName _Typed)) return false;
			if (this.GetType() == typeof(AnotherName) && Object.GetType() != typeof(AnotherName)) return Object.Equals(this);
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

	public partial class EDIPartyName : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString nameAssigner;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString partyName;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString>(Reader, 0, this.nameAssigner, out this.nameAssigner);
			this.partyName = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.DirectoryString>(Reader, 1);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.EDIPartyName();
			_Result.Read(Reader);
			return true;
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

	public partial class BasicConstraints : Asn1.Construct
	{
		public bool? cA = false;
		public System.Numerics.BigInteger? pathLenConstraint;

		public static BasicConstraints Create(Asn1F.AsnReader Reader)
		{
			BasicConstraints _Result = new BasicConstraints();
			_Result.Read(Reader);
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

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BasicConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BasicConstraints();
			_Result.Read(Reader);
			return true;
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
			if (!(Object is BasicConstraints _Typed)) return false;
			if (this.GetType() == typeof(BasicConstraints) && Object.GetType() != typeof(BasicConstraints)) return Object.Equals(this);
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
	}

	public partial class NameConstraints : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree[] permittedSubtrees;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree[] excludedSubtrees;

		public static NameConstraints Create(Asn1F.AsnReader Reader)
		{
			NameConstraints _Result = new NameConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.permittedSubtrees, out this.permittedSubtrees);
			if (!(this.permittedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.permittedSubtrees, _DefinedValues.permittedSubtreesSize)))
					throw new Asn1F.AsnContentException("permittedSubtrees out of bounds.");
			}
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.excludedSubtrees, out this.excludedSubtrees);
			if (!(this.excludedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
					throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NameConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NameConstraints();
			_Result.Read(Reader);
			return true;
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
					WriteArrayImplicit(Writer, 0, this.permittedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
				if (!(this.excludedSubtrees is null))
				{
					if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
						throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
				}
				if (!(this.excludedSubtrees is null))
					WriteArrayImplicit(Writer, 1, this.excludedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NameConstraints _Typed)) return false;
			if (this.GetType() == typeof(NameConstraints) && Object.GetType() != typeof(NameConstraints)) return Object.Equals(this);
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
	}

	public partial class GeneralSubtree : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName @base;
		public System.Numerics.BigInteger? minimum = 0;
		public System.Numerics.BigInteger? maximum;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.@base = Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.Create(Reader);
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

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralSubtree();
			_Result.Read(Reader);
			return true;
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

	public partial class PolicyConstraints : Asn1.Construct
	{
		public System.Numerics.BigInteger? requireExplicitPolicy;
		public System.Numerics.BigInteger? inhibitPolicyMapping;

		public static PolicyConstraints Create(Asn1F.AsnReader Reader)
		{
			PolicyConstraints _Result = new PolicyConstraints();
			_Result.Read(Reader);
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

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicyConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicyConstraints();
			_Result.Read(Reader);
			return true;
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
			if (!(Object is PolicyConstraints _Typed)) return false;
			if (this.GetType() == typeof(PolicyConstraints) && Object.GetType() != typeof(PolicyConstraints)) return Object.Equals(this);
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
	}

	public partial class DistributionPoint : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName distributionPoint;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.ReasonFlags? reasons;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName[] cRLIssuer;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPoint Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPoint _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadEnumerationImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.ReasonFlags>(Reader, 1, this.reasons, out this.reasons);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.TryCreate(_Reader1, out _Item1), this.cRLIssuer, out this.cRLIssuer);
			if (!(this.cRLIssuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.cRLIssuer, _DefinedValues.cRLIssuerSize)))
					throw new Asn1F.AsnContentException("cRLIssuer out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPoint();
			_Result.Read(Reader);
			return true;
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
					WriteArrayImplicit(Writer, 2, this.cRLIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Item1) => _Item1.Write(_Writer1));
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName[] fullName;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue[] nameRelativeToCRLIssuer;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.fullName = ReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.fullName, _DefinedValues.fullNameSize)))
						throw new Asn1F.AsnContentException("fullName out of bounds.");
					this._choice = _Options.fullName;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.nameRelativeToCRLIssuer = ReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.nameRelativeToCRLIssuer, _DefinedValues.nameRelativeToCRLIssuerSize)))
						throw new Asn1F.AsnContentException("nameRelativeToCRLIssuer out of bounds.");
					this._choice = _Options.nameRelativeToCRLIssuer;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName();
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
						WriteArrayImplicit(Writer, 0, this.fullName, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.nameRelativeToCRLIssuer:
					if (!(Asn1.Construct.CheckSize(this.nameRelativeToCRLIssuer, _DefinedValues.nameRelativeToCRLIssuerSize)))
						throw new Asn1F.AsnContentException("nameRelativeToCRLIssuer out of bounds.");
					if (!(this.nameRelativeToCRLIssuer is null))
						WriteSetOfImplicit(Writer, 1, this.nameRelativeToCRLIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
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
		aACompromise = 256
	}

	public partial class AccessDescription : Asn1.Construct
	{
		public Asn1.ObjectId accessMethod;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName accessLocation;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit88.AccessDescription Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.AccessDescription _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.AccessDescription();
			_Result.Read(Reader);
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
			this.accessLocation = Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit88.AccessDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit88.AccessDescription();
			_Result.Read(Reader);
			return true;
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

	public partial class IssuingDistributionPoint : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName distributionPoint;
		public bool? onlyContainsUserCerts = false;
		public bool? onlyContainsCACerts = false;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.ReasonFlags? onlySomeReasons;
		public bool? indirectCRL = false;
		public bool? onlyContainsAttributeCerts = false;

		public static IssuingDistributionPoint Create(Asn1F.AsnReader Reader)
		{
			IssuingDistributionPoint _Result = new IssuingDistributionPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadBooleanImplicit(Reader, 1, this.onlyContainsUserCerts, out this.onlyContainsUserCerts);
			TryReadBooleanImplicit(Reader, 2, this.onlyContainsCACerts, out this.onlyContainsCACerts);
			TryReadEnumerationImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.ReasonFlags>(Reader, 3, this.onlySomeReasons, out this.onlySomeReasons);
			TryReadBooleanImplicit(Reader, 4, this.indirectCRL, out this.indirectCRL);
			TryReadBooleanImplicit(Reader, 5, this.onlyContainsAttributeCerts, out this.onlyContainsAttributeCerts);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IssuingDistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new IssuingDistributionPoint();
			_Result.Read(Reader);
			return true;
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
				if (this.onlyContainsUserCerts.HasValue && !this.onlyContainsUserCerts.Value.Equals(false))
					WriteBooleanImplicit(Writer, 1, this.onlyContainsUserCerts.Value);
				if (this.onlyContainsCACerts.HasValue && !this.onlyContainsCACerts.Value.Equals(false))
					WriteBooleanImplicit(Writer, 2, this.onlyContainsCACerts.Value);
				if (this.onlySomeReasons.HasValue)
					WriteBitStringImplicit(Writer, 3, this.onlySomeReasons.Value);
				if (this.indirectCRL.HasValue && !this.indirectCRL.Value.Equals(false))
					WriteBooleanImplicit(Writer, 4, this.indirectCRL.Value);
				if (this.onlyContainsAttributeCerts.HasValue && !this.onlyContainsAttributeCerts.Value.Equals(false))
					WriteBooleanImplicit(Writer, 5, this.onlyContainsAttributeCerts.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IssuingDistributionPoint _Typed)) return false;
			if (this.GetType() == typeof(IssuingDistributionPoint) && Object.GetType() != typeof(IssuingDistributionPoint)) return Object.Equals(this);
			if (!AreEqual(this.distributionPoint, _Typed.distributionPoint)) return false;
			if (!AreEqual(this.onlyContainsUserCerts, _Typed.onlyContainsUserCerts)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContainsUserCerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContainsCACerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlySomeReasons);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirectCRL);
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyContainsAttributeCerts);
			return _Result;
		}
	}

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
		aACompromise = 10
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
