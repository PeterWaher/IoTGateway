using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIX1Explicit88;
using Waher.Security.PKCS.Certificates.PKIX1Implicit88;
using Waher.Security.PKCS.Certificates.CryptographicMessageSyntax;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKIXCRMF.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.CRMF
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_pkix = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7);
		public static readonly Asn1.ObjectId id_pkip = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_pkix, 5);
		public static readonly Asn1.ObjectId id_regCtrl = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_pkip, 1);
		public static readonly Asn1.ObjectId id_regCtrl_regToken = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regCtrl, 1);
		public static readonly Asn1.ObjectId id_regCtrl_authenticator = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regCtrl, 2);
		public static readonly Asn1.ObjectId id_regCtrl_pkiPublicationInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regCtrl, 3);
		public static readonly Asn1.ObjectId id_regCtrl_pkiArchiveOptions = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regCtrl, 4);
		public static readonly Asn1.ObjectId id_regCtrl_oldCertID = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regCtrl, 5);
		public static readonly Asn1.ObjectId id_regCtrl_protocolEncrKey = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regCtrl, 6);
		public static readonly Asn1.ObjectId id_regInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_pkip, 2);
		public static readonly Asn1.ObjectId id_regInfo_utf8Pairs = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regInfo, 1);
		public static readonly Asn1.ObjectId id_regInfo_certReq = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CRMF._DefinedValues.id_regInfo, 2);
		public static readonly Asn1.Construct.ISet extensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet controlsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet regInfoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet pubInfosSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class CertReqMsg : Asn1.Construct
	{
		public CertRequest certReq;
		public ProofOfPossession pop;
		public Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue[] regInfo;

		public static CertReqMsg Create(Asn1F.AsnReader Reader)
		{
			CertReqMsg _Result = new CertReqMsg();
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
			this.certReq = CertRequest.Create(Reader);
			ProofOfPossession.TryCreate(Reader, out this.pop);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.regInfo, out this.regInfo);
			if (!(this.regInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.regInfo, _DefinedValues.regInfoSize)))
					throw new Asn1F.AsnContentException("regInfo out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertReqMsg _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertReqMsg();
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
				this.certReq.Write(Writer);
				if (!(this.pop is null))
					this.pop.Write(Writer);
				if (!(this.regInfo is null))
				{
					if (!(Asn1.Construct.CheckSize(this.regInfo, _DefinedValues.regInfoSize)))
						throw new Asn1F.AsnContentException("regInfo out of bounds.");
				}
				if (!(this.regInfo is null))
					WriteArray(Writer, this.regInfo, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertReqMsg _Typed)) return false;
			if (this.GetType() == typeof(CertReqMsg) && Object.GetType() != typeof(CertReqMsg)) return Object.Equals(this);
			if (!AreEqual(this.certReq, _Typed.certReq)) return false;
			if (!AreEqual(this.pop, _Typed.pop)) return false;
			if (!AreEqual(this.regInfo, _Typed.regInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certReq);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pop);
			_Result ^= _Result << 5 ^ CalcHashCode(this.regInfo);
			return _Result;
		}
	}

	public partial class CertRequest : Asn1.Construct
	{
		public System.Numerics.BigInteger certReqId;
		public CertTemplate certTemplate;
		public Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue[] controls;

		public static CertRequest Create(Asn1F.AsnReader Reader)
		{
			CertRequest _Result = new CertRequest();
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
			this.certReqId = ReadInteger(Reader);
			this.certTemplate = CertTemplate.Create(Reader);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.controls, out this.controls);
			if (!(this.controls is null))
			{
				if (!(Asn1.Construct.CheckSize(this.controls, _DefinedValues.controlsSize)))
					throw new Asn1F.AsnContentException("controls out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertRequest();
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
				WriteInteger(Writer, this.certReqId);
				this.certTemplate.Write(Writer);
				if (!(this.controls is null))
				{
					if (!(Asn1.Construct.CheckSize(this.controls, _DefinedValues.controlsSize)))
						throw new Asn1F.AsnContentException("controls out of bounds.");
				}
				if (!(this.controls is null))
					WriteArray(Writer, this.controls, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertRequest _Typed)) return false;
			if (this.GetType() == typeof(CertRequest) && Object.GetType() != typeof(CertRequest)) return Object.Equals(this);
			if (!AreEqual(this.certReqId, _Typed.certReqId)) return false;
			if (!AreEqual(this.certTemplate, _Typed.certTemplate)) return false;
			if (!AreEqual(this.controls, _Typed.controls)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certReqId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certTemplate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.controls);
			return _Result;
		}
	}

	public partial class CertTemplate : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version? version;
		public System.Numerics.BigInteger? serialNumber;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier signingAlg;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name issuer;
		public OptionalValidity validity;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name subject;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo publicKey;
		public byte[] issuerUID;
		public byte[] subjectUID;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension[] extensions;

		public static CertTemplate Create(Asn1F.AsnReader Reader)
		{
			CertTemplate _Result = new CertTemplate();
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
			TryReadEnumerationImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Version>(Reader, 0, this.version, out this.version);
			TryReadIntegerImplicit(Reader, 1, this.serialNumber, out this.serialNumber);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier>(Reader, 2, this.signingAlg, out this.signingAlg);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name>(Reader, 3, this.issuer, out this.issuer);
			TryReadConstructImplicit<OptionalValidity>(Reader, 4, this.validity, out this.validity);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Name>(Reader, 5, this.subject, out this.subject);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo>(Reader, 6, this.publicKey, out this.publicKey);
			TryReadBitStringImplicit(Reader, 7, this.issuerUID, out this.issuerUID);
			TryReadBitStringImplicit(Reader, 8, this.subjectUID, out this.subjectUID);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension>(Reader, 9, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension.TryCreate(_Reader1, out _Item1), this.extensions, out this.extensions);
			if (!(this.extensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
					throw new Asn1F.AsnContentException("extensions out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertTemplate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertTemplate();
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
					WriteIntegerImplicit(Writer, 0, (long)this.version.Value);
				if (this.serialNumber.HasValue)
					WriteIntegerImplicit(Writer, 1, this.serialNumber.Value);
				if (!(this.signingAlg is null))
					WriteConstructImplicit(Writer, 2, this.signingAlg);
				if (!(this.issuer is null))
					WriteConstructExplicit(Writer, 3, this.issuer);
				if (!(this.validity is null))
					WriteConstructImplicit(Writer, 4, this.validity);
				if (!(this.subject is null))
					WriteConstructExplicit(Writer, 5, this.subject);
				if (!(this.publicKey is null))
					WriteConstructImplicit(Writer, 6, this.publicKey);
				if (!(this.issuerUID is null))
					WriteBitStringImplicit(Writer, 7, this.issuerUID);
				if (!(this.subjectUID is null))
					WriteBitStringImplicit(Writer, 8, this.subjectUID);
				if (!(this.extensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
						throw new Asn1F.AsnContentException("extensions out of bounds.");
				}
				if (!(this.extensions is null))
					WriteArrayImplicit(Writer, 9, this.extensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertTemplate _Typed)) return false;
			if (this.GetType() == typeof(CertTemplate) && Object.GetType() != typeof(CertTemplate)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.signingAlg, _Typed.signingAlg)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.validity, _Typed.validity)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.publicKey, _Typed.publicKey)) return false;
			if (!AreEqual(this.issuerUID, _Typed.issuerUID)) return false;
			if (!AreEqual(this.subjectUID, _Typed.subjectUID)) return false;
			if (!AreEqual(this.extensions, _Typed.extensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signingAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerUID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectUID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensions);
			return _Result;
		}
	}

	public partial class OptionalValidity : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time notBefore;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time notAfter;

		public static OptionalValidity Create(Asn1F.AsnReader Reader)
		{
			OptionalValidity _Result = new OptionalValidity();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time>(Reader, 0, this.notBefore, out this.notBefore);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Time>(Reader, 1, this.notAfter, out this.notAfter);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OptionalValidity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OptionalValidity();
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
				if (!(this.notBefore is null))
					WriteConstructExplicit(Writer, 0, this.notBefore);
				if (!(this.notAfter is null))
					WriteConstructExplicit(Writer, 1, this.notAfter);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OptionalValidity _Typed)) return false;
			if (this.GetType() == typeof(OptionalValidity) && Object.GetType() != typeof(OptionalValidity)) return Object.Equals(this);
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

	public partial class AttributeTypeAndValue : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public Asn1.IIdentifiableType @value;
		public byte[] _rawvalue;

		public static Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue _Result = new Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue();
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
			this._rawvalue = ReadEncoded(Reader);

			Reader.ThrowIfNotEmpty();

			this.@value = DecodeIdentifiable<Asn1.IIdentifiableType>(this.type, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CRMF.AttributeTypeAndValue();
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
				WriteEncoded(Writer, EncodeIdentifiable(this.@value, this._rawvalue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeAndValue _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeAndValue) && Object.GetType() != typeof(AttributeTypeAndValue)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiable(this.@value, this._rawvalue, _Typed.@value, _Typed._rawvalue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			return _Result;
		}
	}

	public partial class ProofOfPossession : Asn1.Construct
	{
		public enum _Options
		{
			raVerified,
			signature,
			keyEncipherment,
			keyAgreement
		}

		public _Options _choice;
		public object raVerified;
		public POPOSigningKey signature;
		public POPOPrivKey keyEncipherment;
		public POPOPrivKey keyAgreement;

		public static ProofOfPossession Create(Asn1F.AsnReader Reader)
		{
			ProofOfPossession _Result = new ProofOfPossession();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 128: // CONTEXT SPECIFIC [0]
					this.raVerified = ReadNullImplicit(Reader, 0);
					this._choice = _Options.raVerified;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.signature = ReadConstructImplicit<POPOSigningKey>(Reader, 1);
					this._choice = _Options.signature;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.keyEncipherment = ReadConstructExplicit<POPOPrivKey>(Reader, 2);
					this._choice = _Options.keyEncipherment;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.keyAgreement = ReadConstructExplicit<POPOPrivKey>(Reader, 3);
					this._choice = _Options.keyAgreement;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ProofOfPossession _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 128:
				case 161:
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ProofOfPossession();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.raVerified:
					WriteNullImplicit(Writer, 0);
					break;

				case _Options.signature:
					if (!(this.signature is null))
						WriteConstructImplicit(Writer, 1, this.signature);
					break;

				case _Options.keyEncipherment:
					if (!(this.keyEncipherment is null))
						WriteConstructExplicit(Writer, 2, this.keyEncipherment);
					break;

				case _Options.keyAgreement:
					if (!(this.keyAgreement is null))
						WriteConstructExplicit(Writer, 3, this.keyAgreement);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ProofOfPossession _Typed)) return false;
			if (this.GetType() == typeof(ProofOfPossession) && Object.GetType() != typeof(ProofOfPossession)) return Object.Equals(this);
			if (!AreEqual(this.raVerified, _Typed.raVerified)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.keyEncipherment, _Typed.keyEncipherment)) return false;
			if (!AreEqual(this.keyAgreement, _Typed.keyAgreement)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.raVerified);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyEncipherment);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyAgreement);
			return _Result;
		}
	}

	public partial class POPOSigningKey : Asn1.Construct
	{
		public POPOSigningKeyInput poposkInput;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static POPOSigningKey Create(Asn1F.AsnReader Reader)
		{
			POPOSigningKey _Result = new POPOSigningKey();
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
			TryReadConstructImplicit<POPOSigningKeyInput>(Reader, 0, this.poposkInput, out this.poposkInput);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out POPOSigningKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new POPOSigningKey();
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
				if (!(this.poposkInput is null))
					WriteConstructImplicit(Writer, 0, this.poposkInput);
				this.algorithmIdentifier.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is POPOSigningKey _Typed)) return false;
			if (this.GetType() == typeof(POPOSigningKey) && Object.GetType() != typeof(POPOSigningKey)) return Object.Equals(this);
			if (!AreEqual(this.poposkInput, _Typed.poposkInput)) return false;
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.poposkInput);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}
	}

	public partial class POPOSigningKeyInput : Asn1.Construct
	{
		public partial class authInfoChoice : Asn1.Construct
		{
			public enum _Options
			{
				sender,
				publicKeyMAC
			}

			public _Options _choice;
			public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName sender;
			public PKMACValue publicKeyMAC;

			public static authInfoChoice Create(Asn1F.AsnReader Reader)
			{
				authInfoChoice _Result = new authInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.sender = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName>(Reader, 0);
						this._choice = _Options.sender;
						break;

					case 48: // SequenceOf, constructed
						this.publicKeyMAC = PKMACValue.Create(Reader);
						this._choice = _Options.publicKeyMAC;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out authInfoChoice _Result)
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

				_Result = new authInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.sender:
						if (!(this.sender is null))
							WriteConstructExplicit(Writer, 0, this.sender);
						break;

					case _Options.publicKeyMAC:
						if (!(this.publicKeyMAC is null))
							this.publicKeyMAC.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is authInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(authInfoChoice) && Object.GetType() != typeof(authInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.sender, _Typed.sender)) return false;
				if (!AreEqual(this.publicKeyMAC, _Typed.publicKeyMAC)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.sender);
				_Result ^= _Result << 5 ^ CalcHashCode(this.publicKeyMAC);
				return _Result;
			}
		}

		public authInfoChoice authInfo;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo publicKey;

		public static POPOSigningKeyInput Create(Asn1F.AsnReader Reader)
		{
			POPOSigningKeyInput _Result = new POPOSigningKeyInput();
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
			this.authInfo = authInfoChoice.Create(Reader);
			this.publicKey = Waher.Security.PKCS.Certificates.PKIX1Explicit88.SubjectPublicKeyInfo.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out POPOSigningKeyInput _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new POPOSigningKeyInput();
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
				this.authInfo.Write(Writer);
				this.publicKey.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is POPOSigningKeyInput _Typed)) return false;
			if (this.GetType() == typeof(POPOSigningKeyInput) && Object.GetType() != typeof(POPOSigningKeyInput)) return Object.Equals(this);
			if (!AreEqual(this.authInfo, _Typed.authInfo)) return false;
			if (!AreEqual(this.publicKey, _Typed.publicKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.authInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicKey);
			return _Result;
		}
	}

	public partial class PKMACValue : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier algId;
		public byte[] @value;

		public static PKMACValue Create(Asn1F.AsnReader Reader)
		{
			PKMACValue _Result = new PKMACValue();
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
			this.algId = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.@value = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKMACValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKMACValue();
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
				this.algId.Write(Writer);
				WriteBitString(Writer, this.@value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKMACValue _Typed)) return false;
			if (this.GetType() == typeof(PKMACValue) && Object.GetType() != typeof(PKMACValue)) return Object.Equals(this);
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

	public partial class PBMParameter : Asn1.Construct
	{
		public byte[] salt;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier owf;
		public System.Numerics.BigInteger iterationCount;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier mac;

		public static Waher.Security.PKCS.Certificates.CRMF.PBMParameter Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CRMF.PBMParameter _Result = new Waher.Security.PKCS.Certificates.CRMF.PBMParameter();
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
			this.salt = ReadOctetString(Reader);
			this.owf = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.iterationCount = ReadInteger(Reader);
			this.mac = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CRMF.PBMParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CRMF.PBMParameter();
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
				WriteOctetString(Writer, this.salt);
				this.owf.Write(Writer);
				WriteInteger(Writer, this.iterationCount);
				this.mac.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PBMParameter _Typed)) return false;
			if (this.GetType() == typeof(PBMParameter) && Object.GetType() != typeof(PBMParameter)) return Object.Equals(this);
			if (!AreEqual(this.salt, _Typed.salt)) return false;
			if (!AreEqual(this.owf, _Typed.owf)) return false;
			if (!AreEqual(this.iterationCount, _Typed.iterationCount)) return false;
			if (!AreEqual(this.mac, _Typed.mac)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.salt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.owf);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iterationCount);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mac);
			return _Result;
		}
	}

	public partial class POPOPrivKey : Asn1.Construct
	{
		public enum _Options
		{
			thisMessage,
			subsequentMessage,
			dhMAC
		}

		public _Options _choice;
		public byte[] thisMessage;
		public SubsequentMessage? subsequentMessage;
		public byte[] dhMAC;

		public static POPOPrivKey Create(Asn1F.AsnReader Reader)
		{
			POPOPrivKey _Result = new POPOPrivKey();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 128: // CONTEXT SPECIFIC [0]
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.thisMessage = ReadBitStringImplicit(Reader, 0);
					this._choice = _Options.thisMessage;
					break;

				case 129: // CONTEXT SPECIFIC [1]
					this.subsequentMessage = ReadEnumerationImplicit<SubsequentMessage>(Reader, 1);
					this._choice = _Options.subsequentMessage;
					break;

				case 130: // CONTEXT SPECIFIC [2]
				case 162: // CONTEXT SPECIFIC [2], constructed
					this.dhMAC = ReadBitStringImplicit(Reader, 2);
					this._choice = _Options.dhMAC;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out POPOPrivKey _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 128:
				case 129:
				case 130:
				case 160:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new POPOPrivKey();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.thisMessage:
					if (!(this.thisMessage is null))
						WriteBitStringImplicit(Writer, 0, this.thisMessage);
					break;

				case _Options.subsequentMessage:
					if (this.subsequentMessage.HasValue)
						WriteIntegerImplicit(Writer, 1, (long)this.subsequentMessage.Value);
					break;

				case _Options.dhMAC:
					if (!(this.dhMAC is null))
						WriteBitStringImplicit(Writer, 2, this.dhMAC);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is POPOPrivKey _Typed)) return false;
			if (this.GetType() == typeof(POPOPrivKey) && Object.GetType() != typeof(POPOPrivKey)) return Object.Equals(this);
			if (!AreEqual(this.thisMessage, _Typed.thisMessage)) return false;
			if (!AreEqual(this.subsequentMessage, _Typed.subsequentMessage)) return false;
			if (!AreEqual(this.dhMAC, _Typed.dhMAC)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subsequentMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dhMAC);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum SubsequentMessage : long
	{
		encrCert = 0,
		challengeResp = 1
	}

	public partial class PKIPublicationInfo : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum actionEnum : long
		{
			dontPublish = 0,
			pleasePublish = 1
		}

		public actionEnum action;
		public SinglePubInfo[] pubInfos;

		public static PKIPublicationInfo Create(Asn1F.AsnReader Reader)
		{
			PKIPublicationInfo _Result = new PKIPublicationInfo();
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
			this.action = ReadEnumeration<actionEnum>(Reader);
			TryReadSequenceOf<SinglePubInfo>(Reader, (Asn1F.AsnReader _Reader1, out SinglePubInfo _Item1) => SinglePubInfo.TryCreate(_Reader1, out _Item1), this.pubInfos, out this.pubInfos);
			if (!(this.pubInfos is null))
			{
				if (!(Asn1.Construct.CheckSize(this.pubInfos, _DefinedValues.pubInfosSize)))
					throw new Asn1F.AsnContentException("pubInfos out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKIPublicationInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKIPublicationInfo();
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
				WriteInteger(Writer, (long)this.action);
				if (!(this.pubInfos is null))
				{
					if (!(Asn1.Construct.CheckSize(this.pubInfos, _DefinedValues.pubInfosSize)))
						throw new Asn1F.AsnContentException("pubInfos out of bounds.");
				}
				if (!(this.pubInfos is null))
					WriteArray(Writer, this.pubInfos, (Asn1F.AsnWriter _Writer1, SinglePubInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKIPublicationInfo _Typed)) return false;
			if (this.GetType() == typeof(PKIPublicationInfo) && Object.GetType() != typeof(PKIPublicationInfo)) return Object.Equals(this);
			if (!AreEqual(this.action, _Typed.action)) return false;
			if (!AreEqual(this.pubInfos, _Typed.pubInfos)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.action);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pubInfos);
			return _Result;
		}
	}

	public partial class SinglePubInfo : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum pubMethodEnum : long
		{
			dontCare = 0,
			x500 = 1,
			web = 2,
			ldap = 3
		}

		public pubMethodEnum pubMethod;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName pubLocation;

		public static SinglePubInfo Create(Asn1F.AsnReader Reader)
		{
			SinglePubInfo _Result = new SinglePubInfo();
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
			this.pubMethod = ReadEnumeration<pubMethodEnum>(Reader);
			Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.TryCreate(Reader, out this.pubLocation);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SinglePubInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SinglePubInfo();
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
				WriteInteger(Writer, (long)this.pubMethod);
				if (!(this.pubLocation is null))
					this.pubLocation.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SinglePubInfo _Typed)) return false;
			if (this.GetType() == typeof(SinglePubInfo) && Object.GetType() != typeof(SinglePubInfo)) return Object.Equals(this);
			if (!AreEqual(this.pubMethod, _Typed.pubMethod)) return false;
			if (!AreEqual(this.pubLocation, _Typed.pubLocation)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pubMethod);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pubLocation);
			return _Result;
		}
	}

	public partial class PKIArchiveOptions : Asn1.Construct
	{
		public enum _Options
		{
			encryptedPrivKey,
			keyGenParameters,
			archiveRemGenPrivKey
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.CRMF.EncryptedKey encryptedPrivKey;
		public byte[] keyGenParameters;
		public bool? archiveRemGenPrivKey;

		public static PKIArchiveOptions Create(Asn1F.AsnReader Reader)
		{
			PKIArchiveOptions _Result = new PKIArchiveOptions();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.encryptedPrivKey = ReadConstructExplicit<Waher.Security.PKCS.Certificates.CRMF.EncryptedKey>(Reader, 0);
					this._choice = _Options.encryptedPrivKey;
					break;

				case 129: // CONTEXT SPECIFIC [1]
				case 161: // CONTEXT SPECIFIC [1], constructed
					this.keyGenParameters = ReadOctetStringImplicit(Reader, 1);
					this._choice = _Options.keyGenParameters;
					break;

				case 130: // CONTEXT SPECIFIC [2]
					this.archiveRemGenPrivKey = ReadBooleanImplicit(Reader, 2);
					this._choice = _Options.archiveRemGenPrivKey;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKIArchiveOptions _Result)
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
				case 160:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PKIArchiveOptions();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.encryptedPrivKey:
					if (!(this.encryptedPrivKey is null))
						WriteConstructExplicit(Writer, 0, this.encryptedPrivKey);
					break;

				case _Options.keyGenParameters:
					if (!(this.keyGenParameters is null))
						WriteOctetStringImplicit(Writer, 1, this.keyGenParameters);
					break;

				case _Options.archiveRemGenPrivKey:
					if (this.archiveRemGenPrivKey.HasValue)
						WriteBooleanImplicit(Writer, 2, this.archiveRemGenPrivKey.Value);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKIArchiveOptions _Typed)) return false;
			if (this.GetType() == typeof(PKIArchiveOptions) && Object.GetType() != typeof(PKIArchiveOptions)) return Object.Equals(this);
			if (!AreEqual(this.encryptedPrivKey, _Typed.encryptedPrivKey)) return false;
			if (!AreEqual(this.keyGenParameters, _Typed.keyGenParameters)) return false;
			if (!AreEqual(this.archiveRemGenPrivKey, _Typed.archiveRemGenPrivKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedPrivKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyGenParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.archiveRemGenPrivKey);
			return _Result;
		}
	}

	public partial class EncryptedKey : Asn1.Construct
	{
		public enum _Options
		{
			encryptedValue,
			envelopedData
		}

		public _Options _choice;
		public EncryptedValue encryptedValue;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData envelopedData;

		public static Waher.Security.PKCS.Certificates.CRMF.EncryptedKey Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CRMF.EncryptedKey _Result = new Waher.Security.PKCS.Certificates.CRMF.EncryptedKey();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.encryptedValue = EncryptedValue.Create(Reader);
					this._choice = _Options.encryptedValue;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.envelopedData = ReadConstructImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData>(Reader, 0);
					this._choice = _Options.envelopedData;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CRMF.EncryptedKey _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.CRMF.EncryptedKey();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.encryptedValue:
					if (!(this.encryptedValue is null))
						this.encryptedValue.Write(Writer);
					break;

				case _Options.envelopedData:
					if (!(this.envelopedData is null))
						WriteConstructImplicit(Writer, 0, this.envelopedData);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedKey _Typed)) return false;
			if (this.GetType() == typeof(EncryptedKey) && Object.GetType() != typeof(EncryptedKey)) return Object.Equals(this);
			if (!AreEqual(this.encryptedValue, _Typed.encryptedValue)) return false;
			if (!AreEqual(this.envelopedData, _Typed.envelopedData)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.envelopedData);
			return _Result;
		}
	}

	public partial class EncryptedValue : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier intendedAlg;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier symmAlg;
		public byte[] encSymmKey;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier keyAlg;
		public byte[] valueHint;
		public byte[] encValue;

		public static EncryptedValue Create(Asn1F.AsnReader Reader)
		{
			EncryptedValue _Result = new EncryptedValue();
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
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier>(Reader, 0, this.intendedAlg, out this.intendedAlg);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier>(Reader, 1, this.symmAlg, out this.symmAlg);
			TryReadBitStringImplicit(Reader, 2, this.encSymmKey, out this.encSymmKey);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier>(Reader, 3, this.keyAlg, out this.keyAlg);
			TryReadOctetStringImplicit(Reader, 4, this.valueHint, out this.valueHint);
			this.encValue = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EncryptedValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EncryptedValue();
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
				if (!(this.intendedAlg is null))
					WriteConstructImplicit(Writer, 0, this.intendedAlg);
				if (!(this.symmAlg is null))
					WriteConstructImplicit(Writer, 1, this.symmAlg);
				if (!(this.encSymmKey is null))
					WriteBitStringImplicit(Writer, 2, this.encSymmKey);
				if (!(this.keyAlg is null))
					WriteConstructImplicit(Writer, 3, this.keyAlg);
				if (!(this.valueHint is null))
					WriteOctetStringImplicit(Writer, 4, this.valueHint);
				WriteBitString(Writer, this.encValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedValue _Typed)) return false;
			if (this.GetType() == typeof(EncryptedValue) && Object.GetType() != typeof(EncryptedValue)) return Object.Equals(this);
			if (!AreEqual(this.intendedAlg, _Typed.intendedAlg)) return false;
			if (!AreEqual(this.symmAlg, _Typed.symmAlg)) return false;
			if (!AreEqual(this.encSymmKey, _Typed.encSymmKey)) return false;
			if (!AreEqual(this.keyAlg, _Typed.keyAlg)) return false;
			if (!AreEqual(this.valueHint, _Typed.valueHint)) return false;
			if (!AreEqual(this.encValue, _Typed.encValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.intendedAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.symmAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encSymmKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.valueHint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encValue);
			return _Result;
		}
	}

	public partial class CertId : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName issuer;
		public System.Numerics.BigInteger serialNumber;

		public static CertId Create(Asn1F.AsnReader Reader)
		{
			CertId _Result = new CertId();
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
			this.issuer = Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.Create(Reader);
			this.serialNumber = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertId _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertId();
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
				WriteInteger(Writer, this.serialNumber);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertId _Typed)) return false;
			if (this.GetType() == typeof(CertId) && Object.GetType() != typeof(CertId)) return Object.Equals(this);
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
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
