using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009;
using Waher.Security.PKCS.Certificates.PKIX1Explicit_2009;
using Waher.Security.PKCS.Certificates.PKIX_X400Address_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\PKIX1Implicit-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX1Implicit_2009
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_ce = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 5 /* ds */, 29);
		public static readonly Asn1.ObjectId id_ce_authorityKeyIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 35);
		public static readonly Asn1.ObjectId id_ce_subjectKeyIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 14);
		public static readonly Asn1.ObjectId id_ce_keyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 15);
		public static readonly Asn1.ObjectId id_ce_privateKeyUsagePeriod = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 16);
		public static readonly Asn1.ObjectId id_ce_certificatePolicies = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 32);
		public static readonly Asn1.ObjectId id_ce_policyMappings = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 33);
		public static readonly Asn1.ObjectId id_ce_subjectAltName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 17);
		public static readonly Asn1.ObjectId id_ce_issuerAltName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 18);
		public static readonly Asn1.ObjectId id_ce_subjectDirectoryAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 9);
		public static readonly Asn1.ObjectId id_ce_basicConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 19);
		public static readonly Asn1.ObjectId id_ce_nameConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 30);
		public static readonly Asn1.ObjectId id_ce_policyConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 36);
		public static readonly Asn1.ObjectId id_ce_cRLDistributionPoints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 31);
		public static readonly Asn1.ObjectId id_ce_extKeyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 37);
		public static readonly Asn1.ObjectId anyExtendedKeyUsage = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_extKeyUsage, 0);
		public static readonly Asn1.ObjectId id_kp_serverAuth = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_kp, 1);
		public static readonly Asn1.ObjectId id_kp_clientAuth = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_kp, 2);
		public static readonly Asn1.ObjectId id_kp_codeSigning = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_kp, 3);
		public static readonly Asn1.ObjectId id_kp_emailProtection = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_kp, 4);
		public static readonly Asn1.ObjectId id_kp_timeStamping = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_kp, 8);
		public static readonly Asn1.ObjectId id_kp_OCSPSigning = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_kp, 9);
		public static readonly Asn1.ObjectId id_ce_inhibitAnyPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 54);
		public static readonly Asn1.ObjectId id_ce_freshestCRL = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 46);
		public static readonly Asn1.ObjectId id_pe_authorityInfoAccess = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_pe, 1);
		public static readonly Asn1.ObjectId id_pe_subjectInfoAccess = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_pe, 11);
		public static readonly Asn1.ObjectId id_ce_cRLNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 20);
		public static readonly Asn1.ObjectId id_ce_issuingDistributionPoint = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 28);
		public static readonly Asn1.ObjectId id_ce_deltaCRLIndicator = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 27);
		public static readonly Asn1.ObjectId id_ce_cRLReasons = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 21);
		public static readonly Asn1.ObjectId id_ce_certificateIssuer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 29);
		public static readonly Asn1.ObjectId id_ce_holdInstructionCode = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 23);
		public static readonly Asn1.ObjectId holdInstruction = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 2 /* member_body */, 840 /* us */, 10040 /* x9cm */, 2);
		public static readonly Asn1.ObjectId id_holdinstruction_none = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.holdInstruction, 1);
		public static readonly Asn1.ObjectId id_holdinstruction_callissuer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.holdInstruction, 2);
		public static readonly Asn1.ObjectId id_holdinstruction_reject = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.holdInstruction, 3);
		public static readonly Asn1.ObjectId id_ce_invalidityDate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce, 24);
		public static readonly System.Numerics.BigInteger ubMax = 32768;
		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION[] CertExtensions = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION[]
		{
			new ext_AuthorityKeyIdentifier(),
			new ext_SubjectKeyIdentifier(),
			new ext_KeyUsage(),
			new ext_PrivateKeyUsagePeriod(),
			new ext_CertificatePolicies(),
			new ext_PolicyMappings(),
			new ext_SubjectAltName(),
			new ext_IssuerAltName(),
			new ext_SubjectDirectoryAttributes(),
			new ext_BasicConstraints(),
			new ext_NameConstraints(),
			new ext_PolicyConstraints(),
			new ext_ExtKeyUsage(),
			new ext_CRLDistributionPoints(),
			new ext_InhibitAnyPolicy(),
			new ext_FreshestCRL(),
			new ext_AuthorityInfoAccess(),
			new ext_SubjectInfoAccessSyntax()
		};
		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION[] CrlExtensions = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION[]
		{
			new ext_AuthorityKeyIdentifier(),
			new ext_IssuerAltName(),
			new ext_CRLNumber(),
			new ext_DeltaCRLIndicator(),
			new ext_IssuingDistributionPoint(),
			new ext_FreshestCRL()
		};
		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION[] CrlEntryExtensions = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION[]
		{
			new ext_CRLReason(),
			new ext_CertificateIssuer(),
			new ext_HoldInstructionCode(),
			new ext_InvalidityDate()
		};
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet uTF8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet teletexStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet printableStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet bmpStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet universalStringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet uTF8StringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.ubMax);
		public static readonly Asn1.Construct.ISet authorityCertIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static TYPE_IDENTIFIER[] PolicyQualifierId = new TYPE_IDENTIFIER[]
		{
			new pqid_cps(),
			new pqid_unotice()
		};
		public static readonly Asn1.Construct.ISet policyQualifiersSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ia5StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet visibleStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet bmpStringSize3 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet utf8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet ExtnTypeSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet pathLenConstraintInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet minimumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet maximumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet permittedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet excludedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet requireExplicitPolicyInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet inhibitPolicyMappingInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet fullNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameRelativeToCRLIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet cRLIssuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeSize7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize8 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeInSet2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeInSet3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
	}

	public partial class ext_AuthorityKeyIdentifier : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_AuthorityKeyIdentifier()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AuthorityKeyIdentifier();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_authorityKeyIdentifier;
		}

		public new static ext_AuthorityKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			ext_AuthorityKeyIdentifier _Result = new ext_AuthorityKeyIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_AuthorityKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_AuthorityKeyIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AuthorityKeyIdentifier : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public byte[] keyIdentifier;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[] authorityCertIssuer;
		public System.Numerics.BigInteger? authorityCertSerialNumber;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AuthorityKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AuthorityKeyIdentifier _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AuthorityKeyIdentifier();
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
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName.TryCreate(_Reader1, out _Item1), this.authorityCertIssuer, out this.authorityCertIssuer);
			if (!(this.authorityCertIssuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.authorityCertIssuer, _DefinedValues.authorityCertIssuerSize)))
					throw new Asn1F.AsnContentException("authorityCertIssuer out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 2, this.authorityCertSerialNumber, out this.authorityCertSerialNumber);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AuthorityKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AuthorityKeyIdentifier();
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
					WriteArrayImplicit(Writer, 1, this.authorityCertIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => _Item1.Write(_Writer1));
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
				case "2.5.29.35":   // ext-AuthorityKeyIdentifier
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

	public partial class KeyIdentifierValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public byte[] Value;

		public static KeyIdentifierValue Create(Asn1F.AsnReader Reader)
		{
			KeyIdentifierValue _Result = new KeyIdentifierValue();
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
			if (!(Object is KeyIdentifierValue _Typed)) return false;
			if (this.GetType() == typeof(KeyIdentifierValue) && Object.GetType() != typeof(KeyIdentifierValue)) return Object.Equals(this);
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
				case "2.5.29.14":   // ext-SubjectKeyIdentifier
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

	public partial class ext_SubjectKeyIdentifier : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_SubjectKeyIdentifier()
		{
			this.ExtnType = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_subjectKeyIdentifier;
		}

		public new static ext_SubjectKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			ext_SubjectKeyIdentifier _Result = new ext_SubjectKeyIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_SubjectKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_SubjectKeyIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_KeyUsage : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_KeyUsage()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_keyUsage;
		}

		public new static ext_KeyUsage Create(Asn1F.AsnReader Reader)
		{
			ext_KeyUsage _Result = new ext_KeyUsage();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_KeyUsage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_KeyUsage();
			_Result.Read(Reader);
			return true;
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

	public partial class KeyUsageValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage Value;

		public static KeyUsageValue Create(Asn1F.AsnReader Reader)
		{
			KeyUsageValue _Result = new KeyUsageValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage>(Reader);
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
				case "2.5.29.15":   // ext-KeyUsage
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

	public partial class ext_PrivateKeyUsagePeriod : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_PrivateKeyUsagePeriod()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PrivateKeyUsagePeriod();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_privateKeyUsagePeriod;
		}

		public new static ext_PrivateKeyUsagePeriod Create(Asn1F.AsnReader Reader)
		{
			ext_PrivateKeyUsagePeriod _Result = new ext_PrivateKeyUsagePeriod();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_PrivateKeyUsagePeriod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_PrivateKeyUsagePeriod();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PrivateKeyUsagePeriod : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public System.DateTimeOffset? notBefore;
		public System.DateTimeOffset? notAfter;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PrivateKeyUsagePeriod Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PrivateKeyUsagePeriod _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PrivateKeyUsagePeriod();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PrivateKeyUsagePeriod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PrivateKeyUsagePeriod();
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
				case "2.5.29.16":   // ext-PrivateKeyUsagePeriod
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

	public partial class ext_CertificatePolicies : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_CertificatePolicies()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_certificatePolicies;
		}

		public new static ext_CertificatePolicies Create(Asn1F.AsnReader Reader)
		{
			ext_CertificatePolicies _Result = new ext_CertificatePolicies();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_CertificatePolicies _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_CertificatePolicies();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificatePoliciesValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation[] Value;

		public static CertificatePoliciesValue Create(Asn1F.AsnReader Reader)
		{
			CertificatePoliciesValue _Result = new CertificatePoliciesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificatePoliciesValue _Typed)) return false;
			if (this.GetType() == typeof(CertificatePoliciesValue) && Object.GetType() != typeof(CertificatePoliciesValue)) return Object.Equals(this);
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
				case "2.5.29.32":   // ext-CertificatePolicies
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo[] policyQualifiers;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation();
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
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo.TryCreate(_Reader1, out _Item1), this.policyQualifiers, out this.policyQualifiers);
			if (!(this.policyQualifiers is null))
			{
				if (!(Asn1.Construct.CheckSize(this.policyQualifiers, _DefinedValues.policyQualifiersSize)))
					throw new Asn1F.AsnContentException("policyQualifiers out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyInformation();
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
					WriteArray(Writer, this.policyQualifiers, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo _Item1) => _Item1.Write(_Writer1));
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

	public interface ICERT_POLICY_QUALIFIER_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class CERT_POLICY_QUALIFIER_Type : TYPE_IDENTIFIER_Type, ICERT_POLICY_QUALIFIER_Type
	{
	}

	public partial class PolicyQualifierInfo : Asn1.Construct
	{
		public Asn1.ObjectId policyQualifierId;
		public ICERT_POLICY_QUALIFIER_Type qualifier;
		public byte[] _rawqualifier;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo();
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
			this._rawqualifier = ReadEncoded(Reader);

			Reader.ThrowIfNotEmpty();

			this.qualifier = DecodeIdentifiable<ICERT_POLICY_QUALIFIER_Type>(this.policyQualifierId, this._rawqualifier, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyQualifierInfo();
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

	public partial class pqid_cps : TYPE_IDENTIFIER
	{
		public pqid_cps()
		{
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_qt_cps;
		}

		public new static pqid_cps Create(Asn1F.AsnReader Reader)
		{
			pqid_cps _Result = new pqid_cps();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pqid_cps _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pqid_cps();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pqid_unotice : TYPE_IDENTIFIER
	{
		public pqid_unotice()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.UserNotice();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Explicit_2009._DefinedValues.id_qt_unotice;
		}

		public new static pqid_unotice Create(Asn1F.AsnReader Reader)
		{
			pqid_unotice _Result = new pqid_unotice();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pqid_unotice _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pqid_unotice();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CPSuriValue : CERT_POLICY_QUALIFIER_Type
	{
		public string Value;

		public static CPSuriValue Create(Asn1F.AsnReader Reader)
		{
			CPSuriValue _Result = new CPSuriValue();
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
			if (!(Object is CPSuriValue _Typed)) return false;
			if (this.GetType() == typeof(CPSuriValue) && Object.GetType() != typeof(CPSuriValue)) return Object.Equals(this);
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
				case "1.3.6.1.5.5.7.2.1":   // pqid-cps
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

	public partial class UserNotice : CERT_POLICY_QUALIFIER_Type
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference noticeRef;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText explicitText;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.UserNotice Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.UserNotice _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.UserNotice();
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
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference.TryCreate(Reader, out this.noticeRef);
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText.TryCreate(Reader, out this.explicitText);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.UserNotice _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.UserNotice();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.5.5.7.2.2":   // pqid-unotice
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

	public partial class NoticeReference : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText organization;
		public System.Numerics.BigInteger[] noticeNumbers;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference();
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
			this.organization = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText.Create(Reader);
			this.noticeNumbers = ReadSequenceOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NoticeReference();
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

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText();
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
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DisplayText();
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
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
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

	public partial class ext_PolicyMappings : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_PolicyMappings()
		{
			this.ExtnType = default(PolicyMappingsSeq[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_policyMappings;
		}

		public new static ext_PolicyMappings Create(Asn1F.AsnReader Reader)
		{
			ext_PolicyMappings _Result = new ext_PolicyMappings();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_PolicyMappings _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_PolicyMappings();
			_Result.Read(Reader);
			return true;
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

	public partial class PolicyMappingsValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public PolicyMappingsSeq[] Value;

		public static PolicyMappingsValue Create(Asn1F.AsnReader Reader)
		{
			PolicyMappingsValue _Result = new PolicyMappingsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<PolicyMappingsSeq>(Reader, (Asn1F.AsnReader _Reader1, out PolicyMappingsSeq _Item1) => PolicyMappingsSeq.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, PolicyMappingsSeq _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicyMappingsValue _Typed)) return false;
			if (this.GetType() == typeof(PolicyMappingsValue) && Object.GetType() != typeof(PolicyMappingsValue)) return Object.Equals(this);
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
				case "2.5.29.33":   // ext-PolicyMappings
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

	public partial class ext_SubjectAltName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_SubjectAltName()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_subjectAltName;
		}

		public new static ext_SubjectAltName Create(Asn1F.AsnReader Reader)
		{
			ext_SubjectAltName _Result = new ext_SubjectAltName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_SubjectAltName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_SubjectAltName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class GeneralNamesValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[] Value;

		public static GeneralNamesValue Create(Asn1F.AsnReader Reader)
		{
			GeneralNamesValue _Result = new GeneralNamesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => _Item1.Write(_Writer1));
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
				case "2.5.29.17":   // ext-SubjectAltName
				case "2.5.29.18":   // ext-IssuerAltName
				case "2.5.29.29":   // ext-CertificateIssuer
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

	public partial class GeneralName : Asn1.Construct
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
		public Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress x400Address;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name directoryName;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName ediPartyName;
		public string uniformResourceIdentifier;
		public byte[] iPAddress;
		public Asn1.ObjectId registeredID;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName();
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
					this.x400Address = ReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX_X400Address_2009.ORAddress>(Reader, 3);
					this._choice = _Options.x400Address;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.directoryName = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit_2009.Name>(Reader, 4);
					this._choice = _Options.directoryName;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.ediPartyName = ReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName>(Reader, 5);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName();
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

	public interface IOTHER_NAME_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class OTHER_NAME_Type : TYPE_IDENTIFIER_Type, IOTHER_NAME_Type
	{
	}

	public partial class EDIPartyName : Asn1.Construct
	{
		public partial class nameAssignerChoice : Asn1.Construct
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

			public static nameAssignerChoice Create(Asn1F.AsnReader Reader)
			{
				nameAssignerChoice _Result = new nameAssignerChoice();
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out nameAssignerChoice _Result)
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

				_Result = new nameAssignerChoice();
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
				if (!(Object is nameAssignerChoice _Typed)) return false;
				if (this.GetType() == typeof(nameAssignerChoice) && Object.GetType() != typeof(nameAssignerChoice)) return Object.Equals(this);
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

		public partial class partyNameChoice : Asn1.Construct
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

			public static partyNameChoice Create(Asn1F.AsnReader Reader)
			{
				partyNameChoice _Result = new partyNameChoice();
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out partyNameChoice _Result)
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

				_Result = new partyNameChoice();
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
				if (!(Object is partyNameChoice _Typed)) return false;
				if (this.GetType() == typeof(partyNameChoice) && Object.GetType() != typeof(partyNameChoice)) return Object.Equals(this);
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

		public nameAssignerChoice nameAssigner;
		public partyNameChoice partyName;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName();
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
			TryReadConstructExplicit<nameAssignerChoice>(Reader, 0, this.nameAssigner, out this.nameAssigner);
			this.partyName = ReadConstructExplicit<partyNameChoice>(Reader, 1);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.EDIPartyName();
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

	public partial class ext_IssuerAltName : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_IssuerAltName()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_issuerAltName;
		}

		public new static ext_IssuerAltName Create(Asn1F.AsnReader Reader)
		{
			ext_IssuerAltName _Result = new ext_IssuerAltName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_IssuerAltName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_IssuerAltName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_SubjectDirectoryAttributes : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_SubjectDirectoryAttributes()
		{
			this.ExtnType = default(AttributeSet[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_subjectDirectoryAttributes;
		}

		public new static ext_SubjectDirectoryAttributes Create(Asn1F.AsnReader Reader)
		{
			ext_SubjectDirectoryAttributes _Result = new ext_SubjectDirectoryAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_SubjectDirectoryAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_SubjectDirectoryAttributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SubjectDirectoryAttributesValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public AttributeSet[] Value;

		public static SubjectDirectoryAttributesValue Create(Asn1F.AsnReader Reader)
		{
			SubjectDirectoryAttributesValue _Result = new SubjectDirectoryAttributesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<AttributeSet>(Reader, (Asn1F.AsnReader _Reader1, out AttributeSet _Item1) => AttributeSet.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AttributeSet _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubjectDirectoryAttributesValue _Typed)) return false;
			if (this.GetType() == typeof(SubjectDirectoryAttributesValue) && Object.GetType() != typeof(SubjectDirectoryAttributesValue)) return Object.Equals(this);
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
				case "2.5.29.9":   // ext-SubjectDirectoryAttributes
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

	public partial class ext_BasicConstraints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_BasicConstraints()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.BasicConstraints();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_basicConstraints;
		}

		public new static ext_BasicConstraints Create(Asn1F.AsnReader Reader)
		{
			ext_BasicConstraints _Result = new ext_BasicConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_BasicConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_BasicConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class BasicConstraints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public bool? cA = false;
		public System.Numerics.BigInteger? pathLenConstraint;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.BasicConstraints Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.BasicConstraints _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.BasicConstraints();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.BasicConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.BasicConstraints();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.19":   // ext-BasicConstraints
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

	public partial class ext_NameConstraints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_NameConstraints()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NameConstraints();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_nameConstraints;
		}

		public new static ext_NameConstraints Create(Asn1F.AsnReader Reader)
		{
			ext_NameConstraints _Result = new ext_NameConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_NameConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_NameConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class NameConstraints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree[] permittedSubtrees;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree[] excludedSubtrees;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NameConstraints Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NameConstraints _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NameConstraints();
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
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.permittedSubtrees, out this.permittedSubtrees);
			if (!(this.permittedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.permittedSubtrees, _DefinedValues.permittedSubtreesSize)))
					throw new Asn1F.AsnContentException("permittedSubtrees out of bounds.");
			}
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.excludedSubtrees, out this.excludedSubtrees);
			if (!(this.excludedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
					throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NameConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.NameConstraints();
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
					WriteArrayImplicit(Writer, 0, this.permittedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
				if (!(this.excludedSubtrees is null))
				{
					if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
						throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
				}
				if (!(this.excludedSubtrees is null))
					WriteArrayImplicit(Writer, 1, this.excludedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.30":   // ext-NameConstraints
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName @base;
		public System.Numerics.BigInteger? minimum = 0;
		public System.Numerics.BigInteger? maximum;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree();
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
			this.@base = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralSubtree();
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

	public partial class ext_PolicyConstraints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_PolicyConstraints()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyConstraints();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_policyConstraints;
		}

		public new static ext_PolicyConstraints Create(Asn1F.AsnReader Reader)
		{
			ext_PolicyConstraints _Result = new ext_PolicyConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_PolicyConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_PolicyConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PolicyConstraints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public System.Numerics.BigInteger? requireExplicitPolicy;
		public System.Numerics.BigInteger? inhibitPolicyMapping;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyConstraints Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyConstraints _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyConstraints();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.PolicyConstraints();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.36":   // ext-PolicyConstraints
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

	public partial class SkipCertsValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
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
				case "2.5.29.54":   // ext-InhibitAnyPolicy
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

	public partial class ext_CRLDistributionPoints : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_CRLDistributionPoints()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_cRLDistributionPoints;
		}

		public new static ext_CRLDistributionPoints Create(Asn1F.AsnReader Reader)
		{
			ext_CRLDistributionPoints _Result = new ext_CRLDistributionPoints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_CRLDistributionPoints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_CRLDistributionPoints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLDistributionPointsValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint[] Value;

		public static CRLDistributionPointsValue Create(Asn1F.AsnReader Reader)
		{
			CRLDistributionPointsValue _Result = new CRLDistributionPointsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CRLDistributionPointsValue _Typed)) return false;
			if (this.GetType() == typeof(CRLDistributionPointsValue) && Object.GetType() != typeof(CRLDistributionPointsValue)) return Object.Equals(this);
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
				case "2.5.29.31":   // ext-CRLDistributionPoints
				case "2.5.29.46":   // ext-FreshestCRL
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName distributionPoint;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.ReasonFlags? reasons;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[] cRLIssuer;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadEnumerationImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.ReasonFlags>(Reader, 1, this.reasons, out this.reasons);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName.TryCreate(_Reader1, out _Item1), this.cRLIssuer, out this.cRLIssuer);
			if (!(this.cRLIssuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.cRLIssuer, _DefinedValues.cRLIssuerSize)))
					throw new Asn1F.AsnContentException("cRLIssuer out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint();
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
					WriteArrayImplicit(Writer, 2, this.cRLIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => _Item1.Write(_Writer1));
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[] fullName;
		public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SingleAttribute[] nameRelativeToCRLIssuer;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.fullName = ReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.fullName, _DefinedValues.fullNameSize)))
						throw new Asn1F.AsnContentException("fullName out of bounds.");
					this._choice = _Options.fullName;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.nameRelativeToCRLIssuer = ReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SingleAttribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SingleAttribute _Item1) => Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SingleAttribute.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.nameRelativeToCRLIssuer, _DefinedValues.nameRelativeToCRLIssuerSize)))
						throw new Asn1F.AsnContentException("nameRelativeToCRLIssuer out of bounds.");
					this._choice = _Options.nameRelativeToCRLIssuer;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName();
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
						WriteArrayImplicit(Writer, 0, this.fullName, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.nameRelativeToCRLIssuer:
					if (!(Asn1.Construct.CheckSize(this.nameRelativeToCRLIssuer, _DefinedValues.nameRelativeToCRLIssuerSize)))
						throw new Asn1F.AsnContentException("nameRelativeToCRLIssuer out of bounds.");
					if (!(this.nameRelativeToCRLIssuer is null))
						WriteSetOfImplicit(Writer, 1, this.nameRelativeToCRLIssuer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SingleAttribute _Item1) => _Item1.Write(_Writer1));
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

	public partial class ext_ExtKeyUsage : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_ExtKeyUsage()
		{
			this.ExtnType = default(Asn1.ObjectId[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_extKeyUsage;
		}

		public new static ext_ExtKeyUsage Create(Asn1F.AsnReader Reader)
		{
			ext_ExtKeyUsage _Result = new ext_ExtKeyUsage();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_ExtKeyUsage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_ExtKeyUsage();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ExtKeyUsageSyntaxValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Asn1.ObjectId[] Value;

		public static ExtKeyUsageSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			ExtKeyUsageSyntaxValue _Result = new ExtKeyUsageSyntaxValue();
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
			if (!(Object is ExtKeyUsageSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(ExtKeyUsageSyntaxValue) && Object.GetType() != typeof(ExtKeyUsageSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.37":   // ext-ExtKeyUsage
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

	public partial class ext_InhibitAnyPolicy : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_InhibitAnyPolicy()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_inhibitAnyPolicy;
		}

		public new static ext_InhibitAnyPolicy Create(Asn1F.AsnReader Reader)
		{
			ext_InhibitAnyPolicy _Result = new ext_InhibitAnyPolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_InhibitAnyPolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_InhibitAnyPolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_FreshestCRL : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_FreshestCRL()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPoint[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_freshestCRL;
		}

		public new static ext_FreshestCRL Create(Asn1F.AsnReader Reader)
		{
			ext_FreshestCRL _Result = new ext_FreshestCRL();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_FreshestCRL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_FreshestCRL();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_AuthorityInfoAccess : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_AuthorityInfoAccess()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_pe_authorityInfoAccess;
		}

		public new static ext_AuthorityInfoAccess Create(Asn1F.AsnReader Reader)
		{
			ext_AuthorityInfoAccess _Result = new ext_AuthorityInfoAccess();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_AuthorityInfoAccess _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_AuthorityInfoAccess();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AuthorityInfoAccessSyntaxValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription[] Value;

		public static AuthorityInfoAccessSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			AuthorityInfoAccessSyntaxValue _Result = new AuthorityInfoAccessSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription _Item1) => _Item1.Write(_Writer1));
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
				case "1.3.6.1.5.5.7.1.1":   // ext-AuthorityInfoAccess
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
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName accessLocation;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription();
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
			this.accessLocation = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription();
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

	public partial class ext_SubjectInfoAccessSyntax : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_SubjectInfoAccessSyntax()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_pe_subjectInfoAccess;
		}

		public new static ext_SubjectInfoAccessSyntax Create(Asn1F.AsnReader Reader)
		{
			ext_SubjectInfoAccessSyntax _Result = new ext_SubjectInfoAccessSyntax();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_SubjectInfoAccessSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_SubjectInfoAccessSyntax();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SubjectInfoAccessSyntaxValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription[] Value;

		public static SubjectInfoAccessSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			SubjectInfoAccessSyntaxValue _Result = new SubjectInfoAccessSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription _Item1) => Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.AccessDescription _Item1) => _Item1.Write(_Writer1));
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
				case "1.3.6.1.5.5.7.1.11":   // ext-SubjectInfoAccessSyntax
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

	public partial class ext_CRLNumber : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
		{
			public System.Numerics.BigInteger Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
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
					case "2.5.29.20":   // ext-CRLNumber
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

		public ext_CRLNumber()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_cRLNumber;
		}

		public new static ext_CRLNumber Create(Asn1F.AsnReader Reader)
		{
			ext_CRLNumber _Result = new ext_CRLNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_CRLNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_CRLNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLNumberValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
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
				case "2.5.29.27":   // ext-DeltaCRLIndicator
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

	public partial class ext_IssuingDistributionPoint : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_IssuingDistributionPoint()
		{
			this.ExtnType = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.IssuingDistributionPoint();
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_issuingDistributionPoint;
		}

		public new static ext_IssuingDistributionPoint Create(Asn1F.AsnReader Reader)
		{
			ext_IssuingDistributionPoint _Result = new ext_IssuingDistributionPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_IssuingDistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_IssuingDistributionPoint();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class IssuingDistributionPoint : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName distributionPoint;
		public bool? onlyContainsUserCerts = false;
		public bool? onlyContainsCACerts = false;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.ReasonFlags? onlySomeReasons;
		public bool? indirectCRL = false;
		public bool? onlyContainsAttributeCerts = false;

		public static Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.IssuingDistributionPoint Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.IssuingDistributionPoint _Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.IssuingDistributionPoint();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.DistributionPointName>(Reader, 0, this.distributionPoint, out this.distributionPoint);
			TryReadBooleanImplicit(Reader, 1, this.onlyContainsUserCerts, out this.onlyContainsUserCerts);
			TryReadBooleanImplicit(Reader, 2, this.onlyContainsCACerts, out this.onlyContainsCACerts);
			TryReadEnumerationImplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.ReasonFlags>(Reader, 3, this.onlySomeReasons, out this.onlySomeReasons);
			TryReadBooleanImplicit(Reader, 4, this.indirectCRL, out this.indirectCRL);
			TryReadBooleanImplicit(Reader, 5, this.onlyContainsAttributeCerts, out this.onlyContainsAttributeCerts);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.IssuingDistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.IssuingDistributionPoint();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.28":   // ext-IssuingDistributionPoint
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

	public partial class ext_DeltaCRLIndicator : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_DeltaCRLIndicator()
		{
			this.ExtnType = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_deltaCRLIndicator;
		}

		public new static ext_DeltaCRLIndicator Create(Asn1F.AsnReader Reader)
		{
			ext_DeltaCRLIndicator _Result = new ext_DeltaCRLIndicator();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_DeltaCRLIndicator _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_DeltaCRLIndicator();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_CRLReason : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_CRLReason()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.CRLReason);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_cRLReasons;
		}

		public new static ext_CRLReason Create(Asn1F.AsnReader Reader)
		{
			ext_CRLReason _Result = new ext_CRLReason();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_CRLReason _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_CRLReason();
			_Result.Read(Reader);
			return true;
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

	public partial class CRLReasonValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.CRLReason Value;

		public static CRLReasonValue Create(Asn1F.AsnReader Reader)
		{
			CRLReasonValue _Result = new CRLReasonValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.CRLReason>(Reader);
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
				case "2.5.29.21":   // ext-CRLReason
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

	public partial class ext_CertificateIssuer : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public ext_CertificateIssuer()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.GeneralName[]);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_certificateIssuer;
		}

		public new static ext_CertificateIssuer Create(Asn1F.AsnReader Reader)
		{
			ext_CertificateIssuer _Result = new ext_CertificateIssuer();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_CertificateIssuer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_CertificateIssuer();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_HoldInstructionCode : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
		{
			public Asn1.ObjectId Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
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
					case "2.5.29.23":   // ext-HoldInstructionCode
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

		public ext_HoldInstructionCode()
		{
			this.ExtnType = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_holdInstructionCode;
		}

		public new static ext_HoldInstructionCode Create(Asn1F.AsnReader Reader)
		{
			ext_HoldInstructionCode _Result = new ext_HoldInstructionCode();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_HoldInstructionCode _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_HoldInstructionCode();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ext_InvalidityDate : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION_ExtnType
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
					case "2.5.29.24":   // ext-InvalidityDate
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

		public ext_InvalidityDate()
		{
			this.ExtnType = default(System.DateTimeOffset);
			this.id = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009._DefinedValues.id_ce_invalidityDate;
		}

		public new static ext_InvalidityDate Create(Asn1F.AsnReader Reader)
		{
			ext_InvalidityDate _Result = new ext_InvalidityDate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ext_InvalidityDate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ext_InvalidityDate();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
