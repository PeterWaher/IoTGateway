using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIX1Explicit88;
using Waher.Security.PKCS.Certificates.PKIX1Implicit88;
using Waher.Security.PKCS.Certificates.CRMF;
using Waher.Security.PKCS.Certificates.PKCS_10;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKIXCMP.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIXCMP
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet freeTextSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet generalInfoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet statusStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet caPubsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet caCertsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet keyPairHistSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlEntryDetailsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet statusSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet revCertsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlDetailsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet errorDetailsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet irSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet kurSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet krrSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ccrSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet extraCertsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class PKIMessage : Asn1.Construct
	{
		public PKIHeader header;
		public PKIBody body;
		public byte[] protection;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate[] extraCerts;

		public static PKIMessage Create(Asn1F.AsnReader Reader)
		{
			PKIMessage _Result = new PKIMessage();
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
			this.header = PKIHeader.Create(Reader);
			this.body = PKIBody.Create(Reader);
			TryReadBitStringExplicit(Reader, 0, this.protection, out this.protection);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate.TryCreate(_Reader1, out _Item1), this.extraCerts, out this.extraCerts);
			if (!(this.extraCerts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extraCerts, _DefinedValues.extraCertsSize)))
					throw new Asn1F.AsnContentException("extraCerts out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKIMessage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKIMessage();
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
				this.header.Write(Writer);
				this.body.Write(Writer);
				if (!(this.protection is null))
					WriteBitStringExplicit(Writer, 0, this.protection);
				if (!(this.extraCerts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extraCerts, _DefinedValues.extraCertsSize)))
						throw new Asn1F.AsnContentException("extraCerts out of bounds.");
				}
				if (!(this.extraCerts is null))
					WriteArrayExplicit(Writer, 1, this.extraCerts, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKIMessage _Typed)) return false;
			if (this.GetType() == typeof(PKIMessage) && Object.GetType() != typeof(PKIMessage)) return Object.Equals(this);
			if (!AreEqual(this.header, _Typed.header)) return false;
			if (!AreEqual(this.body, _Typed.body)) return false;
			if (!AreEqual(this.protection, _Typed.protection)) return false;
			if (!AreEqual(this.extraCerts, _Typed.extraCerts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.header);
			_Result ^= _Result << 5 ^ CalcHashCode(this.body);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extraCerts);
			return _Result;
		}
	}

	public partial class PKIHeader : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum pvnoEnum : long
		{
			ietf_version2 = 1
		}

		public pvnoEnum pvno;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName sender;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName recipient;
		public System.DateTimeOffset? messageTime;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier protectionAlg;
		public byte[] senderKID;
		public byte[] recipKID;
		public byte[] transactionID;
		public byte[] senderNonce;
		public byte[] recipNonce;
		public string[] freeText;
		public InfoTypeAndValue[] generalInfo;

		public static PKIHeader Create(Asn1F.AsnReader Reader)
		{
			PKIHeader _Result = new PKIHeader();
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
			this.pvno = ReadEnumeration<pvnoEnum>(Reader);
			this.sender = Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.Create(Reader);
			this.recipient = Waher.Security.PKCS.Certificates.PKIX1Implicit88.GeneralName.Create(Reader);
			TryReadGeneralizedTimeExplicit(Reader, 0, this.messageTime, out this.messageTime);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier>(Reader, 1, this.protectionAlg, out this.protectionAlg);
			TryReadOctetStringExplicit(Reader, 2, this.senderKID, out this.senderKID);
			TryReadOctetStringExplicit(Reader, 3, this.recipKID, out this.recipKID);
			TryReadOctetStringExplicit(Reader, 4, this.transactionID, out this.transactionID);
			TryReadOctetStringExplicit(Reader, 5, this.senderNonce, out this.senderNonce);
			TryReadOctetStringExplicit(Reader, 6, this.recipNonce, out this.recipNonce);
			TryReadArrayExplicit<string>(Reader, 7, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.freeText, out this.freeText);
			if (!(this.freeText is null))
			{
				if (!(Asn1.Construct.CheckSize(this.freeText, _DefinedValues.freeTextSize)))
					throw new Asn1F.AsnContentException("freeText out of bounds.");
			}
			TryReadArrayExplicit<InfoTypeAndValue>(Reader, 8, (Asn1F.AsnReader _Reader1, out InfoTypeAndValue _Item1) => InfoTypeAndValue.TryCreate(_Reader1, out _Item1), this.generalInfo, out this.generalInfo);
			if (!(this.generalInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.generalInfo, _DefinedValues.generalInfoSize)))
					throw new Asn1F.AsnContentException("generalInfo out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKIHeader _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKIHeader();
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
				WriteInteger(Writer, (long)this.pvno);
				this.sender.Write(Writer);
				this.recipient.Write(Writer);
				if (this.messageTime.HasValue)
					WriteGeneralizedTimeExplicit(Writer, 0, this.messageTime.Value);
				if (!(this.protectionAlg is null))
					WriteConstructExplicit(Writer, 1, this.protectionAlg);
				if (!(this.senderKID is null))
					WriteOctetStringExplicit(Writer, 2, this.senderKID);
				if (!(this.recipKID is null))
					WriteOctetStringExplicit(Writer, 3, this.recipKID);
				if (!(this.transactionID is null))
					WriteOctetStringExplicit(Writer, 4, this.transactionID);
				if (!(this.senderNonce is null))
					WriteOctetStringExplicit(Writer, 5, this.senderNonce);
				if (!(this.recipNonce is null))
					WriteOctetStringExplicit(Writer, 6, this.recipNonce);
				if (!(this.freeText is null))
				{
					if (!(Asn1.Construct.CheckSize(this.freeText, _DefinedValues.freeTextSize)))
						throw new Asn1F.AsnContentException("freeText out of bounds.");
				}
				if (!(this.freeText is null))
					WriteArrayExplicit(Writer, 7, this.freeText, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
				if (!(this.generalInfo is null))
				{
					if (!(Asn1.Construct.CheckSize(this.generalInfo, _DefinedValues.generalInfoSize)))
						throw new Asn1F.AsnContentException("generalInfo out of bounds.");
				}
				if (!(this.generalInfo is null))
					WriteArrayExplicit(Writer, 8, this.generalInfo, (Asn1F.AsnWriter _Writer1, InfoTypeAndValue _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKIHeader _Typed)) return false;
			if (this.GetType() == typeof(PKIHeader) && Object.GetType() != typeof(PKIHeader)) return Object.Equals(this);
			if (!AreEqual(this.pvno, _Typed.pvno)) return false;
			if (!AreEqual(this.sender, _Typed.sender)) return false;
			if (!AreEqual(this.recipient, _Typed.recipient)) return false;
			if (!AreEqual(this.messageTime, _Typed.messageTime)) return false;
			if (!AreEqual(this.protectionAlg, _Typed.protectionAlg)) return false;
			if (!AreEqual(this.senderKID, _Typed.senderKID)) return false;
			if (!AreEqual(this.recipKID, _Typed.recipKID)) return false;
			if (!AreEqual(this.transactionID, _Typed.transactionID)) return false;
			if (!AreEqual(this.senderNonce, _Typed.senderNonce)) return false;
			if (!AreEqual(this.recipNonce, _Typed.recipNonce)) return false;
			if (!AreEqual(this.freeText, _Typed.freeText)) return false;
			if (!AreEqual(this.generalInfo, _Typed.generalInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pvno);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sender);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipient);
			_Result ^= _Result << 5 ^ CalcHashCode(this.messageTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protectionAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.senderKID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipKID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.transactionID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.senderNonce);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipNonce);
			_Result ^= _Result << 5 ^ CalcHashCode(this.freeText);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generalInfo);
			return _Result;
		}
	}

	public partial class PKIBody : Asn1.Construct
	{
		public enum _Options
		{
			ir,
			ip,
			cr,
			cp,
			p10cr,
			popdecc,
			popdecr,
			kur,
			kup,
			krr,
			krp,
			rr,
			rp,
			ccr,
			ccp,
			ckuann,
			cann,
			rann,
			crlann,
			conf,
			nested,
			genm,
			genp,
			error
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.CRMF.CertReqMsg[] ir;
		public CertRepMessage ip;
		public Waher.Security.PKCS.Certificates.CRMF.CertReqMsg[] cr;
		public CertRepMessage cp;
		public CertificationRequest p10cr;
		public Challenge[] popdecc;
		public System.Numerics.BigInteger[] popdecr;
		public Waher.Security.PKCS.Certificates.CRMF.CertReqMsg[] kur;
		public CertRepMessage kup;
		public Waher.Security.PKCS.Certificates.CRMF.CertReqMsg[] krr;
		public KeyRecRepContent krp;
		public RevDetails[] rr;
		public RevRepContent rp;
		public Waher.Security.PKCS.Certificates.CRMF.CertReqMsg[] ccr;
		public CertRepMessage ccp;
		public CAKeyUpdAnnContent ckuann;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate cann;
		public RevAnnContent rann;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList[] crlann;
		public object conf;
		public PKIMessage nested;
		public InfoTypeAndValue[] genm;
		public InfoTypeAndValue[] genp;
		public ErrorMsgContent error;

		public static PKIBody Create(Asn1F.AsnReader Reader)
		{
			PKIBody _Result = new PKIBody();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.ir = ReadArrayExplicit<Waher.Security.PKCS.Certificates.CRMF.CertReqMsg>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => Waher.Security.PKCS.Certificates.CRMF.CertReqMsg.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.ir, _DefinedValues.irSize)))
						throw new Asn1F.AsnContentException("ir out of bounds.");
					this._choice = _Options.ir;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.ip = ReadConstructExplicit<CertRepMessage>(Reader, 1);
					this._choice = _Options.ip;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.cr = ReadArrayExplicit<Waher.Security.PKCS.Certificates.CRMF.CertReqMsg>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => Waher.Security.PKCS.Certificates.CRMF.CertReqMsg.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.cr, _DefinedValues.crSize)))
						throw new Asn1F.AsnContentException("cr out of bounds.");
					this._choice = _Options.cr;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.cp = ReadConstructExplicit<CertRepMessage>(Reader, 3);
					this._choice = _Options.cp;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.p10cr = ReadConstructExplicit<CertificationRequest>(Reader, 4);
					this._choice = _Options.p10cr;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.popdecc = ReadArrayExplicit<Challenge>(Reader, 5, (Asn1F.AsnReader _Reader1, out Challenge _Item1) => Challenge.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.popdecc;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.popdecr = ReadArrayExplicit<System.Numerics.BigInteger>(Reader, 6, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));
					this._choice = _Options.popdecr;
					break;

				case 167: // CONTEXT SPECIFIC [7], constructed
					this.kur = ReadArrayExplicit<Waher.Security.PKCS.Certificates.CRMF.CertReqMsg>(Reader, 7, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => Waher.Security.PKCS.Certificates.CRMF.CertReqMsg.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.kur, _DefinedValues.kurSize)))
						throw new Asn1F.AsnContentException("kur out of bounds.");
					this._choice = _Options.kur;
					break;

				case 168: // CONTEXT SPECIFIC [8], constructed
					this.kup = ReadConstructExplicit<CertRepMessage>(Reader, 8);
					this._choice = _Options.kup;
					break;

				case 169: // CONTEXT SPECIFIC [9], constructed
					this.krr = ReadArrayExplicit<Waher.Security.PKCS.Certificates.CRMF.CertReqMsg>(Reader, 9, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => Waher.Security.PKCS.Certificates.CRMF.CertReqMsg.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.krr, _DefinedValues.krrSize)))
						throw new Asn1F.AsnContentException("krr out of bounds.");
					this._choice = _Options.krr;
					break;

				case 170: // CONTEXT SPECIFIC [10], constructed
					this.krp = ReadConstructExplicit<KeyRecRepContent>(Reader, 10);
					this._choice = _Options.krp;
					break;

				case 171: // CONTEXT SPECIFIC [11], constructed
					this.rr = ReadArrayExplicit<RevDetails>(Reader, 11, (Asn1F.AsnReader _Reader1, out RevDetails _Item1) => RevDetails.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.rr;
					break;

				case 172: // CONTEXT SPECIFIC [12], constructed
					this.rp = ReadConstructExplicit<RevRepContent>(Reader, 12);
					this._choice = _Options.rp;
					break;

				case 173: // CONTEXT SPECIFIC [13], constructed
					this.ccr = ReadArrayExplicit<Waher.Security.PKCS.Certificates.CRMF.CertReqMsg>(Reader, 13, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => Waher.Security.PKCS.Certificates.CRMF.CertReqMsg.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.ccr, _DefinedValues.ccrSize)))
						throw new Asn1F.AsnContentException("ccr out of bounds.");
					this._choice = _Options.ccr;
					break;

				case 174: // CONTEXT SPECIFIC [14], constructed
					this.ccp = ReadConstructExplicit<CertRepMessage>(Reader, 14);
					this._choice = _Options.ccp;
					break;

				case 175: // CONTEXT SPECIFIC [15], constructed
					this.ckuann = ReadConstructExplicit<CAKeyUpdAnnContent>(Reader, 15);
					this._choice = _Options.ckuann;
					break;

				case 176: // CONTEXT SPECIFIC [16], constructed
					this.cann = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate>(Reader, 16);
					this._choice = _Options.cann;
					break;

				case 177: // CONTEXT SPECIFIC [17], constructed
					this.rann = ReadConstructExplicit<RevAnnContent>(Reader, 17);
					this._choice = _Options.rann;
					break;

				case 178: // CONTEXT SPECIFIC [18], constructed
					this.crlann = ReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList>(Reader, 18, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.crlann;
					break;

				case 179: // CONTEXT SPECIFIC [19], constructed
					this.conf = ReadNullExplicit(Reader, 19);
					this._choice = _Options.conf;
					break;

				case 180: // CONTEXT SPECIFIC [20], constructed
					this.nested = ReadConstructExplicit<PKIMessage>(Reader, 20);
					this._choice = _Options.nested;
					break;

				case 181: // CONTEXT SPECIFIC [21], constructed
					this.genm = ReadArrayExplicit<InfoTypeAndValue>(Reader, 21, (Asn1F.AsnReader _Reader1, out InfoTypeAndValue _Item1) => InfoTypeAndValue.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.genm;
					break;

				case 182: // CONTEXT SPECIFIC [22], constructed
					this.genp = ReadArrayExplicit<InfoTypeAndValue>(Reader, 22, (Asn1F.AsnReader _Reader1, out InfoTypeAndValue _Item1) => InfoTypeAndValue.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.genp;
					break;

				case 183: // CONTEXT SPECIFIC [23], constructed
					this.error = ReadConstructExplicit<ErrorMsgContent>(Reader, 23);
					this._choice = _Options.error;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKIBody _Result)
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
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
				case 170:
				case 171:
				case 172:
				case 173:
				case 174:
				case 175:
				case 176:
				case 177:
				case 178:
				case 179:
				case 180:
				case 181:
				case 182:
				case 183:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PKIBody();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.ir:
					if (!(Asn1.Construct.CheckSize(this.ir, _DefinedValues.irSize)))
						throw new Asn1F.AsnContentException("ir out of bounds.");
					if (!(this.ir is null))
						WriteArrayExplicit(Writer, 0, this.ir, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.ip:
					if (!(this.ip is null))
						WriteConstructExplicit(Writer, 1, this.ip);
					break;

				case _Options.cr:
					if (!(Asn1.Construct.CheckSize(this.cr, _DefinedValues.crSize)))
						throw new Asn1F.AsnContentException("cr out of bounds.");
					if (!(this.cr is null))
						WriteArrayExplicit(Writer, 2, this.cr, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.cp:
					if (!(this.cp is null))
						WriteConstructExplicit(Writer, 3, this.cp);
					break;

				case _Options.p10cr:
					if (!(this.p10cr is null))
						WriteConstructExplicit(Writer, 4, this.p10cr);
					break;

				case _Options.popdecc:
					if (!(this.popdecc is null))
						WriteArrayExplicit(Writer, 5, this.popdecc, (Asn1F.AsnWriter _Writer1, Challenge _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.popdecr:
					if (!(this.popdecr is null))
						WriteArrayExplicit(Writer, 6, this.popdecr, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
					break;

				case _Options.kur:
					if (!(Asn1.Construct.CheckSize(this.kur, _DefinedValues.kurSize)))
						throw new Asn1F.AsnContentException("kur out of bounds.");
					if (!(this.kur is null))
						WriteArrayExplicit(Writer, 7, this.kur, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.kup:
					if (!(this.kup is null))
						WriteConstructExplicit(Writer, 8, this.kup);
					break;

				case _Options.krr:
					if (!(Asn1.Construct.CheckSize(this.krr, _DefinedValues.krrSize)))
						throw new Asn1F.AsnContentException("krr out of bounds.");
					if (!(this.krr is null))
						WriteArrayExplicit(Writer, 9, this.krr, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.krp:
					if (!(this.krp is null))
						WriteConstructExplicit(Writer, 10, this.krp);
					break;

				case _Options.rr:
					if (!(this.rr is null))
						WriteArrayExplicit(Writer, 11, this.rr, (Asn1F.AsnWriter _Writer1, RevDetails _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.rp:
					if (!(this.rp is null))
						WriteConstructExplicit(Writer, 12, this.rp);
					break;

				case _Options.ccr:
					if (!(Asn1.Construct.CheckSize(this.ccr, _DefinedValues.ccrSize)))
						throw new Asn1F.AsnContentException("ccr out of bounds.");
					if (!(this.ccr is null))
						WriteArrayExplicit(Writer, 13, this.ccr, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CRMF.CertReqMsg _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.ccp:
					if (!(this.ccp is null))
						WriteConstructExplicit(Writer, 14, this.ccp);
					break;

				case _Options.ckuann:
					if (!(this.ckuann is null))
						WriteConstructExplicit(Writer, 15, this.ckuann);
					break;

				case _Options.cann:
					if (!(this.cann is null))
						WriteConstructExplicit(Writer, 16, this.cann);
					break;

				case _Options.rann:
					if (!(this.rann is null))
						WriteConstructExplicit(Writer, 17, this.rann);
					break;

				case _Options.crlann:
					if (!(this.crlann is null))
						WriteArrayExplicit(Writer, 18, this.crlann, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.conf:
					WriteNullExplicit(Writer, 19);
					break;

				case _Options.nested:
					if (!(this.nested is null))
						WriteConstructExplicit(Writer, 20, this.nested);
					break;

				case _Options.genm:
					if (!(this.genm is null))
						WriteArrayExplicit(Writer, 21, this.genm, (Asn1F.AsnWriter _Writer1, InfoTypeAndValue _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.genp:
					if (!(this.genp is null))
						WriteArrayExplicit(Writer, 22, this.genp, (Asn1F.AsnWriter _Writer1, InfoTypeAndValue _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.error:
					if (!(this.error is null))
						WriteConstructExplicit(Writer, 23, this.error);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKIBody _Typed)) return false;
			if (this.GetType() == typeof(PKIBody) && Object.GetType() != typeof(PKIBody)) return Object.Equals(this);
			if (!AreEqual(this.ir, _Typed.ir)) return false;
			if (!AreEqual(this.ip, _Typed.ip)) return false;
			if (!AreEqual(this.cr, _Typed.cr)) return false;
			if (!AreEqual(this.cp, _Typed.cp)) return false;
			if (!AreEqual(this.p10cr, _Typed.p10cr)) return false;
			if (!AreEqual(this.popdecc, _Typed.popdecc)) return false;
			if (!AreEqual(this.popdecr, _Typed.popdecr)) return false;
			if (!AreEqual(this.kur, _Typed.kur)) return false;
			if (!AreEqual(this.kup, _Typed.kup)) return false;
			if (!AreEqual(this.krr, _Typed.krr)) return false;
			if (!AreEqual(this.krp, _Typed.krp)) return false;
			if (!AreEqual(this.rr, _Typed.rr)) return false;
			if (!AreEqual(this.rp, _Typed.rp)) return false;
			if (!AreEqual(this.ccr, _Typed.ccr)) return false;
			if (!AreEqual(this.ccp, _Typed.ccp)) return false;
			if (!AreEqual(this.ckuann, _Typed.ckuann)) return false;
			if (!AreEqual(this.cann, _Typed.cann)) return false;
			if (!AreEqual(this.rann, _Typed.rann)) return false;
			if (!AreEqual(this.crlann, _Typed.crlann)) return false;
			if (!AreEqual(this.conf, _Typed.conf)) return false;
			if (!AreEqual(this.nested, _Typed.nested)) return false;
			if (!AreEqual(this.genm, _Typed.genm)) return false;
			if (!AreEqual(this.genp, _Typed.genp)) return false;
			if (!AreEqual(this.error, _Typed.error)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ir);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ip);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.p10cr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.popdecc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.popdecr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kur);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kup);
			_Result ^= _Result << 5 ^ CalcHashCode(this.krr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.krp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ccr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ccp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ckuann);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cann);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rann);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crlann);
			_Result ^= _Result << 5 ^ CalcHashCode(this.conf);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nested);
			_Result ^= _Result << 5 ^ CalcHashCode(this.genm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.genp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error);
			return _Result;
		}
	}

	public partial class ProtectedPart : Asn1.Construct
	{
		public PKIHeader header;
		public PKIBody body;

		public static ProtectedPart Create(Asn1F.AsnReader Reader)
		{
			ProtectedPart _Result = new ProtectedPart();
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
			this.header = PKIHeader.Create(Reader);
			this.body = PKIBody.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ProtectedPart _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ProtectedPart();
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
				this.header.Write(Writer);
				this.body.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ProtectedPart _Typed)) return false;
			if (this.GetType() == typeof(ProtectedPart) && Object.GetType() != typeof(ProtectedPart)) return Object.Equals(this);
			if (!AreEqual(this.header, _Typed.header)) return false;
			if (!AreEqual(this.body, _Typed.body)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.header);
			_Result ^= _Result << 5 ^ CalcHashCode(this.body);
			return _Result;
		}
	}

	public partial class PBMParameter : Asn1.Construct
	{
		public byte[] salt;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier owf;
		public System.Numerics.BigInteger iterationCount;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier mac;

		public static Waher.Security.PKCS.Certificates.PKIXCMP.PBMParameter Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIXCMP.PBMParameter _Result = new Waher.Security.PKCS.Certificates.PKIXCMP.PBMParameter();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIXCMP.PBMParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIXCMP.PBMParameter();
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

	public partial class DHBMParameter : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier owf;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier mac;

		public static DHBMParameter Create(Asn1F.AsnReader Reader)
		{
			DHBMParameter _Result = new DHBMParameter();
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
			this.owf = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);
			this.mac = Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DHBMParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DHBMParameter();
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
				this.owf.Write(Writer);
				this.mac.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DHBMParameter _Typed)) return false;
			if (this.GetType() == typeof(DHBMParameter) && Object.GetType() != typeof(DHBMParameter)) return Object.Equals(this);
			if (!AreEqual(this.owf, _Typed.owf)) return false;
			if (!AreEqual(this.mac, _Typed.mac)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.owf);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mac);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum PKIStatus : long
	{
		granted = 0,
		grantedWithMods = 1,
		rejection = 2,
		waiting = 3,
		revocationWarning = 4,
		revocationNotification = 5,
		keyUpdateWarning = 6
	}

	[System.Flags]
	public enum PKIFailureInfo
	{
		badAlg = 1,
		badMessageCheck = 2,
		badRequest = 4,
		badTime = 8,
		badCertId = 16,
		badDataFormat = 32,
		wrongAuthority = 64,
		incorrectData = 128,
		missingTimeStamp = 256,
		badPOP = 512
	}

	public partial class PKIStatusInfo : Asn1.Construct
	{
		public PKIStatus status;
		public string[] statusString;
		public PKIFailureInfo? failInfo;

		public static PKIStatusInfo Create(Asn1F.AsnReader Reader)
		{
			PKIStatusInfo _Result = new PKIStatusInfo();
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
			this.status = ReadEnumeration<PKIStatus>(Reader);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.statusString, out this.statusString);
			if (!(this.statusString is null))
			{
				if (!(Asn1.Construct.CheckSize(this.statusString, _DefinedValues.statusStringSize)))
					throw new Asn1F.AsnContentException("statusString out of bounds.");
			}
			TryReadEnumeration<PKIFailureInfo>(Reader, Asn1F.UniversalTagNumber.BitString, this.failInfo, out this.failInfo);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKIStatusInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKIStatusInfo();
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
				WriteInteger(Writer, (long)this.status);
				if (!(this.statusString is null))
				{
					if (!(Asn1.Construct.CheckSize(this.statusString, _DefinedValues.statusStringSize)))
						throw new Asn1F.AsnContentException("statusString out of bounds.");
				}
				if (!(this.statusString is null))
					WriteArray(Writer, this.statusString, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
				if (this.failInfo.HasValue)
					WriteBitString(Writer, this.failInfo.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKIStatusInfo _Typed)) return false;
			if (this.GetType() == typeof(PKIStatusInfo) && Object.GetType() != typeof(PKIStatusInfo)) return Object.Equals(this);
			if (!AreEqual(this.status, _Typed.status)) return false;
			if (!AreEqual(this.statusString, _Typed.statusString)) return false;
			if (!AreEqual(this.failInfo, _Typed.failInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.status);
			_Result ^= _Result << 5 ^ CalcHashCode(this.statusString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.failInfo);
			return _Result;
		}
	}

	public partial class OOBCertHash : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier hashAlg;
		public CertId certId;
		public byte[] hashVal;

		public static OOBCertHash Create(Asn1F.AsnReader Reader)
		{
			OOBCertHash _Result = new OOBCertHash();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier>(Reader, 0, this.hashAlg, out this.hashAlg);
			TryReadConstructExplicit<CertId>(Reader, 1, this.certId, out this.certId);
			this.hashVal = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OOBCertHash _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OOBCertHash();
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
				if (!(this.hashAlg is null))
					WriteConstructExplicit(Writer, 0, this.hashAlg);
				if (!(this.certId is null))
					WriteConstructExplicit(Writer, 1, this.certId);
				WriteBitString(Writer, this.hashVal);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OOBCertHash _Typed)) return false;
			if (this.GetType() == typeof(OOBCertHash) && Object.GetType() != typeof(OOBCertHash)) return Object.Equals(this);
			if (!AreEqual(this.hashAlg, _Typed.hashAlg)) return false;
			if (!AreEqual(this.certId, _Typed.certId)) return false;
			if (!AreEqual(this.hashVal, _Typed.hashVal)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hashAlg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.hashVal);
			return _Result;
		}
	}

	public partial class Challenge : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier owf;
		public byte[] witness;
		public byte[] challenge;

		public static Challenge Create(Asn1F.AsnReader Reader)
		{
			Challenge _Result = new Challenge();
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
			Waher.Security.PKCS.Certificates.PKIX1Explicit88.AlgorithmIdentifier.TryCreate(Reader, out this.owf);
			this.witness = ReadOctetString(Reader);
			this.challenge = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Challenge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Challenge();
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
				if (!(this.owf is null))
					this.owf.Write(Writer);
				WriteOctetString(Writer, this.witness);
				WriteOctetString(Writer, this.challenge);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Challenge _Typed)) return false;
			if (this.GetType() == typeof(Challenge) && Object.GetType() != typeof(Challenge)) return Object.Equals(this);
			if (!AreEqual(this.owf, _Typed.owf)) return false;
			if (!AreEqual(this.witness, _Typed.witness)) return false;
			if (!AreEqual(this.challenge, _Typed.challenge)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.owf);
			_Result ^= _Result << 5 ^ CalcHashCode(this.witness);
			_Result ^= _Result << 5 ^ CalcHashCode(this.challenge);
			return _Result;
		}
	}

	public partial class CertRepMessage : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate[] caPubs;
		public CertResponse[] response;

		public static CertRepMessage Create(Asn1F.AsnReader Reader)
		{
			CertRepMessage _Result = new CertRepMessage();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate.TryCreate(_Reader1, out _Item1), this.caPubs, out this.caPubs);
			if (!(this.caPubs is null))
			{
				if (!(Asn1.Construct.CheckSize(this.caPubs, _DefinedValues.caPubsSize)))
					throw new Asn1F.AsnContentException("caPubs out of bounds.");
			}
			this.response = ReadSequenceOf<CertResponse>(Reader, (Asn1F.AsnReader _Reader1, out CertResponse _Item1) => CertResponse.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertRepMessage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertRepMessage();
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
				if (!(this.caPubs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.caPubs, _DefinedValues.caPubsSize)))
						throw new Asn1F.AsnContentException("caPubs out of bounds.");
				}
				if (!(this.caPubs is null))
					WriteArrayExplicit(Writer, 1, this.caPubs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Item1) => _Item1.Write(_Writer1));
				WriteArray(Writer, this.response, (Asn1F.AsnWriter _Writer1, CertResponse _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertRepMessage _Typed)) return false;
			if (this.GetType() == typeof(CertRepMessage) && Object.GetType() != typeof(CertRepMessage)) return Object.Equals(this);
			if (!AreEqual(this.caPubs, _Typed.caPubs)) return false;
			if (!AreEqual(this.response, _Typed.response)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.caPubs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.response);
			return _Result;
		}
	}

	public partial class CertResponse : Asn1.Construct
	{
		public System.Numerics.BigInteger certReqId;
		public PKIStatusInfo status;
		public CertifiedKeyPair certifiedKeyPair;
		public byte[] rspInfo;

		public static CertResponse Create(Asn1F.AsnReader Reader)
		{
			CertResponse _Result = new CertResponse();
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
			this.status = PKIStatusInfo.Create(Reader);
			CertifiedKeyPair.TryCreate(Reader, out this.certifiedKeyPair);
			TryReadOctetString(Reader, this.rspInfo, out this.rspInfo);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertResponse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertResponse();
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
				this.status.Write(Writer);
				if (!(this.certifiedKeyPair is null))
					this.certifiedKeyPair.Write(Writer);
				if (!(this.rspInfo is null))
					WriteOctetString(Writer, this.rspInfo);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertResponse _Typed)) return false;
			if (this.GetType() == typeof(CertResponse) && Object.GetType() != typeof(CertResponse)) return Object.Equals(this);
			if (!AreEqual(this.certReqId, _Typed.certReqId)) return false;
			if (!AreEqual(this.status, _Typed.status)) return false;
			if (!AreEqual(this.certifiedKeyPair, _Typed.certifiedKeyPair)) return false;
			if (!AreEqual(this.rspInfo, _Typed.rspInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certReqId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.status);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certifiedKeyPair);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rspInfo);
			return _Result;
		}
	}

	public partial class CertifiedKeyPair : Asn1.Construct
	{
		public CertOrEncCert certOrEncCert;
		public EncryptedValue privateKey;
		public PKIPublicationInfo publicationInfo;

		public static CertifiedKeyPair Create(Asn1F.AsnReader Reader)
		{
			CertifiedKeyPair _Result = new CertifiedKeyPair();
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
			this.certOrEncCert = CertOrEncCert.Create(Reader);
			TryReadConstructExplicit<EncryptedValue>(Reader, 0, this.privateKey, out this.privateKey);
			TryReadConstructExplicit<PKIPublicationInfo>(Reader, 1, this.publicationInfo, out this.publicationInfo);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertifiedKeyPair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertifiedKeyPair();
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
				this.certOrEncCert.Write(Writer);
				if (!(this.privateKey is null))
					WriteConstructExplicit(Writer, 0, this.privateKey);
				if (!(this.publicationInfo is null))
					WriteConstructExplicit(Writer, 1, this.publicationInfo);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertifiedKeyPair _Typed)) return false;
			if (this.GetType() == typeof(CertifiedKeyPair) && Object.GetType() != typeof(CertifiedKeyPair)) return Object.Equals(this);
			if (!AreEqual(this.certOrEncCert, _Typed.certOrEncCert)) return false;
			if (!AreEqual(this.privateKey, _Typed.privateKey)) return false;
			if (!AreEqual(this.publicationInfo, _Typed.publicationInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certOrEncCert);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicationInfo);
			return _Result;
		}
	}

	public partial class CertOrEncCert : Asn1.Construct
	{
		public enum _Options
		{
			certificate,
			encryptedCert
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate certificate;
		public EncryptedValue encryptedCert;

		public static CertOrEncCert Create(Asn1F.AsnReader Reader)
		{
			CertOrEncCert _Result = new CertOrEncCert();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.certificate = ReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate>(Reader, 0);
					this._choice = _Options.certificate;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.encryptedCert = ReadConstructExplicit<EncryptedValue>(Reader, 1);
					this._choice = _Options.encryptedCert;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertOrEncCert _Result)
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

			_Result = new CertOrEncCert();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.certificate:
					if (!(this.certificate is null))
						WriteConstructExplicit(Writer, 0, this.certificate);
					break;

				case _Options.encryptedCert:
					if (!(this.encryptedCert is null))
						WriteConstructExplicit(Writer, 1, this.encryptedCert);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertOrEncCert _Typed)) return false;
			if (this.GetType() == typeof(CertOrEncCert) && Object.GetType() != typeof(CertOrEncCert)) return Object.Equals(this);
			if (!AreEqual(this.certificate, _Typed.certificate)) return false;
			if (!AreEqual(this.encryptedCert, _Typed.encryptedCert)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedCert);
			return _Result;
		}
	}

	public partial class KeyRecRepContent : Asn1.Construct
	{
		public PKIStatusInfo status;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate newSigCert;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate[] caCerts;
		public CertifiedKeyPair[] keyPairHist;

		public static KeyRecRepContent Create(Asn1F.AsnReader Reader)
		{
			KeyRecRepContent _Result = new KeyRecRepContent();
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
			this.status = PKIStatusInfo.Create(Reader);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate>(Reader, 0, this.newSigCert, out this.newSigCert);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate.TryCreate(_Reader1, out _Item1), this.caCerts, out this.caCerts);
			if (!(this.caCerts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.caCerts, _DefinedValues.caCertsSize)))
					throw new Asn1F.AsnContentException("caCerts out of bounds.");
			}
			TryReadArrayExplicit<CertifiedKeyPair>(Reader, 2, (Asn1F.AsnReader _Reader1, out CertifiedKeyPair _Item1) => CertifiedKeyPair.TryCreate(_Reader1, out _Item1), this.keyPairHist, out this.keyPairHist);
			if (!(this.keyPairHist is null))
			{
				if (!(Asn1.Construct.CheckSize(this.keyPairHist, _DefinedValues.keyPairHistSize)))
					throw new Asn1F.AsnContentException("keyPairHist out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KeyRecRepContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KeyRecRepContent();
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
				this.status.Write(Writer);
				if (!(this.newSigCert is null))
					WriteConstructExplicit(Writer, 0, this.newSigCert);
				if (!(this.caCerts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.caCerts, _DefinedValues.caCertsSize)))
						throw new Asn1F.AsnContentException("caCerts out of bounds.");
				}
				if (!(this.caCerts is null))
					WriteArrayExplicit(Writer, 1, this.caCerts, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate _Item1) => _Item1.Write(_Writer1));
				if (!(this.keyPairHist is null))
				{
					if (!(Asn1.Construct.CheckSize(this.keyPairHist, _DefinedValues.keyPairHistSize)))
						throw new Asn1F.AsnContentException("keyPairHist out of bounds.");
				}
				if (!(this.keyPairHist is null))
					WriteArrayExplicit(Writer, 2, this.keyPairHist, (Asn1F.AsnWriter _Writer1, CertifiedKeyPair _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KeyRecRepContent _Typed)) return false;
			if (this.GetType() == typeof(KeyRecRepContent) && Object.GetType() != typeof(KeyRecRepContent)) return Object.Equals(this);
			if (!AreEqual(this.status, _Typed.status)) return false;
			if (!AreEqual(this.newSigCert, _Typed.newSigCert)) return false;
			if (!AreEqual(this.caCerts, _Typed.caCerts)) return false;
			if (!AreEqual(this.keyPairHist, _Typed.keyPairHist)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.status);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newSigCert);
			_Result ^= _Result << 5 ^ CalcHashCode(this.caCerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyPairHist);
			return _Result;
		}
	}

	public partial class RevDetails : Asn1.Construct
	{
		public CertTemplate certDetails;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit88.ReasonFlags? revocationReason;
		public System.DateTimeOffset? badSinceDate;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension[] crlEntryDetails;

		public static RevDetails Create(Asn1F.AsnReader Reader)
		{
			RevDetails _Result = new RevDetails();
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
			this.certDetails = CertTemplate.Create(Reader);
			TryReadEnumeration<Waher.Security.PKCS.Certificates.PKIX1Implicit88.ReasonFlags>(Reader, Asn1F.UniversalTagNumber.BitString, this.revocationReason, out this.revocationReason);
			TryReadGeneralizedTime(Reader, this.badSinceDate, out this.badSinceDate);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension.TryCreate(_Reader1, out _Item1), this.crlEntryDetails, out this.crlEntryDetails);
			if (!(this.crlEntryDetails is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crlEntryDetails, _DefinedValues.crlEntryDetailsSize)))
					throw new Asn1F.AsnContentException("crlEntryDetails out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RevDetails _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RevDetails();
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
				this.certDetails.Write(Writer);
				if (this.revocationReason.HasValue)
					WriteBitString(Writer, this.revocationReason.Value);
				if (this.badSinceDate.HasValue)
					WriteGeneralizedTime(Writer, this.badSinceDate.Value);
				if (!(this.crlEntryDetails is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlEntryDetails, _DefinedValues.crlEntryDetailsSize)))
						throw new Asn1F.AsnContentException("crlEntryDetails out of bounds.");
				}
				if (!(this.crlEntryDetails is null))
					WriteArray(Writer, this.crlEntryDetails, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RevDetails _Typed)) return false;
			if (this.GetType() == typeof(RevDetails) && Object.GetType() != typeof(RevDetails)) return Object.Equals(this);
			if (!AreEqual(this.certDetails, _Typed.certDetails)) return false;
			if (!AreEqual(this.revocationReason, _Typed.revocationReason)) return false;
			if (!AreEqual(this.badSinceDate, _Typed.badSinceDate)) return false;
			if (!AreEqual(this.crlEntryDetails, _Typed.crlEntryDetails)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certDetails);
			_Result ^= _Result << 5 ^ CalcHashCode(this.revocationReason);
			_Result ^= _Result << 5 ^ CalcHashCode(this.badSinceDate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crlEntryDetails);
			return _Result;
		}
	}

	public partial class RevRepContent : Asn1.Construct
	{
		public PKIStatusInfo[] status;
		public CertId[] revCerts;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList[] crls;

		public static RevRepContent Create(Asn1F.AsnReader Reader)
		{
			RevRepContent _Result = new RevRepContent();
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
			this.status = ReadSequenceOf<PKIStatusInfo>(Reader, (Asn1F.AsnReader _Reader1, out PKIStatusInfo _Item1) => PKIStatusInfo.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.status, _DefinedValues.statusSize)))
				throw new Asn1F.AsnContentException("status out of bounds.");
			TryReadArrayExplicit<CertId>(Reader, 0, (Asn1F.AsnReader _Reader1, out CertId _Item1) => CertId.TryCreate(_Reader1, out _Item1), this.revCerts, out this.revCerts);
			if (!(this.revCerts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.revCerts, _DefinedValues.revCertsSize)))
					throw new Asn1F.AsnContentException("revCerts out of bounds.");
			}
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList.TryCreate(_Reader1, out _Item1), this.crls, out this.crls);
			if (!(this.crls is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crls, _DefinedValues.crlsSize)))
					throw new Asn1F.AsnContentException("crls out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RevRepContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RevRepContent();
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
				if (!(Asn1.Construct.CheckSize(this.status, _DefinedValues.statusSize)))
					throw new Asn1F.AsnContentException("status out of bounds.");
				WriteArray(Writer, this.status, (Asn1F.AsnWriter _Writer1, PKIStatusInfo _Item1) => _Item1.Write(_Writer1));
				if (!(this.revCerts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.revCerts, _DefinedValues.revCertsSize)))
						throw new Asn1F.AsnContentException("revCerts out of bounds.");
				}
				if (!(this.revCerts is null))
					WriteArrayExplicit(Writer, 0, this.revCerts, (Asn1F.AsnWriter _Writer1, CertId _Item1) => _Item1.Write(_Writer1));
				if (!(this.crls is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crls, _DefinedValues.crlsSize)))
						throw new Asn1F.AsnContentException("crls out of bounds.");
				}
				if (!(this.crls is null))
					WriteArrayExplicit(Writer, 1, this.crls, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.CertificateList _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RevRepContent _Typed)) return false;
			if (this.GetType() == typeof(RevRepContent) && Object.GetType() != typeof(RevRepContent)) return Object.Equals(this);
			if (!AreEqual(this.status, _Typed.status)) return false;
			if (!AreEqual(this.revCerts, _Typed.revCerts)) return false;
			if (!AreEqual(this.crls, _Typed.crls)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.status);
			_Result ^= _Result << 5 ^ CalcHashCode(this.revCerts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crls);
			return _Result;
		}
	}

	public partial class CAKeyUpdAnnContent : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate oldWithNew;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate newWithOld;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate newWithNew;

		public static CAKeyUpdAnnContent Create(Asn1F.AsnReader Reader)
		{
			CAKeyUpdAnnContent _Result = new CAKeyUpdAnnContent();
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
			this.oldWithNew = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate.Create(Reader);
			this.newWithOld = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate.Create(Reader);
			this.newWithNew = Waher.Security.PKCS.Certificates.PKIX1Explicit88.Certificate.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CAKeyUpdAnnContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CAKeyUpdAnnContent();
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
				this.oldWithNew.Write(Writer);
				this.newWithOld.Write(Writer);
				this.newWithNew.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CAKeyUpdAnnContent _Typed)) return false;
			if (this.GetType() == typeof(CAKeyUpdAnnContent) && Object.GetType() != typeof(CAKeyUpdAnnContent)) return Object.Equals(this);
			if (!AreEqual(this.oldWithNew, _Typed.oldWithNew)) return false;
			if (!AreEqual(this.newWithOld, _Typed.newWithOld)) return false;
			if (!AreEqual(this.newWithNew, _Typed.newWithNew)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.oldWithNew);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newWithOld);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newWithNew);
			return _Result;
		}
	}

	public partial class RevAnnContent : Asn1.Construct
	{
		public PKIStatus status;
		public CertId certId;
		public System.DateTimeOffset willBeRevokedAt;
		public System.DateTimeOffset badSinceDate;
		public Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension[] crlDetails;

		public static RevAnnContent Create(Asn1F.AsnReader Reader)
		{
			RevAnnContent _Result = new RevAnnContent();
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
			this.status = ReadEnumeration<PKIStatus>(Reader);
			this.certId = CertId.Create(Reader);
			this.willBeRevokedAt = ReadGeneralizedTime(Reader);
			this.badSinceDate = ReadGeneralizedTime(Reader);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension.TryCreate(_Reader1, out _Item1), this.crlDetails, out this.crlDetails);
			if (!(this.crlDetails is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crlDetails, _DefinedValues.crlDetailsSize)))
					throw new Asn1F.AsnContentException("crlDetails out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RevAnnContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RevAnnContent();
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
				WriteInteger(Writer, (long)this.status);
				this.certId.Write(Writer);
				WriteGeneralizedTime(Writer, this.willBeRevokedAt);
				WriteGeneralizedTime(Writer, this.badSinceDate);
				if (!(this.crlDetails is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlDetails, _DefinedValues.crlDetailsSize)))
						throw new Asn1F.AsnContentException("crlDetails out of bounds.");
				}
				if (!(this.crlDetails is null))
					WriteArray(Writer, this.crlDetails, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX1Explicit88.Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RevAnnContent _Typed)) return false;
			if (this.GetType() == typeof(RevAnnContent) && Object.GetType() != typeof(RevAnnContent)) return Object.Equals(this);
			if (!AreEqual(this.status, _Typed.status)) return false;
			if (!AreEqual(this.certId, _Typed.certId)) return false;
			if (!AreEqual(this.willBeRevokedAt, _Typed.willBeRevokedAt)) return false;
			if (!AreEqual(this.badSinceDate, _Typed.badSinceDate)) return false;
			if (!AreEqual(this.crlDetails, _Typed.crlDetails)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.status);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.willBeRevokedAt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.badSinceDate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crlDetails);
			return _Result;
		}
	}

	public partial class InfoTypeAndValue : Asn1.Construct
	{
		public Asn1.ObjectId infoType;
		public Asn1.IIdentifiableType infoValue;
		public byte[] _rawinfoValue;

		public static InfoTypeAndValue Create(Asn1F.AsnReader Reader)
		{
			InfoTypeAndValue _Result = new InfoTypeAndValue();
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
			this.infoType = ReadObjectId(Reader);
			TryReadEncoded(Reader, this._rawinfoValue, out this._rawinfoValue);

			Reader.ThrowIfNotEmpty();

			this.infoValue = DecodeIdentifiable<Asn1.IIdentifiableType>(this.infoType, this._rawinfoValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out InfoTypeAndValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new InfoTypeAndValue();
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
				WriteObjectId(Writer, this.infoType);
				if (!(this.infoValue is null) || !(this._rawinfoValue is null))
					WriteEncoded(Writer, EncodeIdentifiable(this.infoValue, this._rawinfoValue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is InfoTypeAndValue _Typed)) return false;
			if (this.GetType() == typeof(InfoTypeAndValue) && Object.GetType() != typeof(InfoTypeAndValue)) return Object.Equals(this);
			if (!AreEqual(this.infoType, _Typed.infoType)) return false;
			if (!AreEqualIdentifiable(this.infoValue, this._rawinfoValue, _Typed.infoValue, _Typed._rawinfoValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.infoType);
			return _Result;
		}
	}

	public partial class ErrorMsgContent : Asn1.Construct
	{
		public PKIStatusInfo pKIStatusInfo;
		public System.Numerics.BigInteger? errorCode;
		public string[] errorDetails;

		public static ErrorMsgContent Create(Asn1F.AsnReader Reader)
		{
			ErrorMsgContent _Result = new ErrorMsgContent();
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
			this.pKIStatusInfo = PKIStatusInfo.Create(Reader);
			TryReadInteger(Reader, this.errorCode, out this.errorCode);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.errorDetails, out this.errorDetails);
			if (!(this.errorDetails is null))
			{
				if (!(Asn1.Construct.CheckSize(this.errorDetails, _DefinedValues.errorDetailsSize)))
					throw new Asn1F.AsnContentException("errorDetails out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ErrorMsgContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ErrorMsgContent();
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
				this.pKIStatusInfo.Write(Writer);
				if (this.errorCode.HasValue)
					WriteInteger(Writer, this.errorCode.Value);
				if (!(this.errorDetails is null))
				{
					if (!(Asn1.Construct.CheckSize(this.errorDetails, _DefinedValues.errorDetailsSize)))
						throw new Asn1F.AsnContentException("errorDetails out of bounds.");
				}
				if (!(this.errorDetails is null))
					WriteArray(Writer, this.errorDetails, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ErrorMsgContent _Typed)) return false;
			if (this.GetType() == typeof(ErrorMsgContent) && Object.GetType() != typeof(ErrorMsgContent)) return Object.Equals(this);
			if (!AreEqual(this.pKIStatusInfo, _Typed.pKIStatusInfo)) return false;
			if (!AreEqual(this.errorCode, _Typed.errorCode)) return false;
			if (!AreEqual(this.errorDetails, _Typed.errorDetails)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pKIStatusInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.errorCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.errorDetails);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
