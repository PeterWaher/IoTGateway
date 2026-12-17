using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\SpkmGssTokens.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.SpkmGssTokens
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId md5_DES_CBC = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 3 /* integrity */, 1 /* Waher.Security.PKCS.Certificates.SpkmGssTokens._DefinedValues.md5_DES_CBC */);
		public static readonly Asn1.ObjectId sum64_DES_CBC = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 3 /* integrity */, 2 /* Waher.Security.PKCS.Certificates.SpkmGssTokens._DefinedValues.sum64_DES_CBC */);
		public static readonly Asn1.ObjectId spkm_1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 1 /* spkm */, 1 /* Waher.Security.PKCS.Certificates.SpkmGssTokens._DefinedValues.spkm_1 */);
		public static readonly Asn1.ObjectId spkm_2 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 1 /* spkm */, 2 /* Waher.Security.PKCS.Certificates.SpkmGssTokens._DefinedValues.spkm_2 */);
		public static readonly Asn1.Construct.ISet tok_idInSet = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(256);
		public static readonly Asn1.Construct.ISet tok_idInSet2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(512);
		public static readonly Asn1.Construct.ISet tok_idInSet3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(768);
		public static readonly Asn1.Construct.ISet tok_idInSet4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1024);
		public static readonly Asn1.Construct.ISet tok_idInSet5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(257);
		public static readonly Asn1.Construct.ISet tok_idInSet6 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(513);
		public static readonly Asn1.Construct.ISet tok_idInSet7 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(769);
	}

	public partial class SPKM_REQ : Asn1.Construct
	{
		public REQ_TOKEN requestToken;
		public CertificationData certif_data;
		public AuthorizationDataSeq[] auth_data;

		public static SPKM_REQ Create(Asn1F.AsnReader Reader)
		{
			SPKM_REQ _Result = new SPKM_REQ();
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
			this.requestToken = REQ_TOKEN.Create(Reader);
			TryReadConstructImplicit<CertificationData>(Reader, 0, this.certif_data, out this.certif_data);
			TryReadArrayImplicit<AuthorizationDataSeq>(Reader, 1, (Asn1F.AsnReader _Reader1, out AuthorizationDataSeq _Item1) => AuthorizationDataSeq.TryCreate(_Reader1, out _Item1), this.auth_data, out this.auth_data);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_REQ _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_REQ();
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
				this.requestToken.Write(Writer);
				if (!(this.certif_data is null))
					WriteConstructImplicit(Writer, 0, this.certif_data);
				if (!(this.auth_data is null))
					WriteArrayImplicit(Writer, 1, this.auth_data, (Asn1F.AsnWriter _Writer1, AuthorizationDataSeq _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_REQ _Typed)) return false;
			if (this.GetType() == typeof(SPKM_REQ) && Object.GetType() != typeof(SPKM_REQ)) return Object.Equals(this);
			if (!AreEqual(this.requestToken, _Typed.requestToken)) return false;
			if (!AreEqual(this.certif_data, _Typed.certif_data)) return false;
			if (!AreEqual(this.auth_data, _Typed.auth_data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestToken);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certif_data);
			_Result ^= _Result << 5 ^ CalcHashCode(this.auth_data);
			return _Result;
		}
	}

	public partial class CertificationData : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath certificationPath;
		public CertificateList certificateRevocationList;

		public static CertificationData Create(Asn1F.AsnReader Reader)
		{
			CertificationData _Result = new CertificationData();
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
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath>(Reader, 0, this.certificationPath, out this.certificationPath);
			TryReadConstructImplicit<CertificateList>(Reader, 1, this.certificateRevocationList, out this.certificateRevocationList);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificationData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificationData();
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
				if (!(this.certificationPath is null))
					WriteConstructImplicit(Writer, 0, this.certificationPath);
				if (!(this.certificateRevocationList is null))
					WriteConstructImplicit(Writer, 1, this.certificateRevocationList);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificationData _Typed)) return false;
			if (this.GetType() == typeof(CertificationData) && Object.GetType() != typeof(CertificationData)) return Object.Equals(this);
			if (!AreEqual(this.certificationPath, _Typed.certificationPath)) return false;
			if (!AreEqual(this.certificateRevocationList, _Typed.certificateRevocationList)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificationPath);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificateRevocationList);
			return _Result;
		}
	}

	public partial class CertificationPath : Asn1.Construct
	{
		public byte[] userKeyId;
		public Certificate userCertif;
		public byte[] verifKeyId;
		public Certificate userVerifCertif;
		public CertificatePair[] theCACertificates;

		public static Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath _Result = new Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath();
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
			TryReadOctetStringImplicit(Reader, 0, this.userKeyId, out this.userKeyId);
			TryReadConstructImplicit<Certificate>(Reader, 1, this.userCertif, out this.userCertif);
			TryReadOctetStringImplicit(Reader, 2, this.verifKeyId, out this.verifKeyId);
			TryReadConstructImplicit<Certificate>(Reader, 3, this.userVerifCertif, out this.userVerifCertif);
			TryReadArrayImplicit<CertificatePair>(Reader, 4, (Asn1F.AsnReader _Reader1, out CertificatePair _Item1) => CertificatePair.TryCreate(_Reader1, out _Item1), this.theCACertificates, out this.theCACertificates);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.SpkmGssTokens.CertificationPath();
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
				if (!(this.userKeyId is null))
					WriteOctetStringImplicit(Writer, 0, this.userKeyId);
				if (!(this.userCertif is null))
					WriteConstructImplicit(Writer, 1, this.userCertif);
				if (!(this.verifKeyId is null))
					WriteOctetStringImplicit(Writer, 2, this.verifKeyId);
				if (!(this.userVerifCertif is null))
					WriteConstructImplicit(Writer, 3, this.userVerifCertif);
				if (!(this.theCACertificates is null))
					WriteArrayImplicit(Writer, 4, this.theCACertificates, (Asn1F.AsnWriter _Writer1, CertificatePair _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificationPath _Typed)) return false;
			if (this.GetType() == typeof(CertificationPath) && Object.GetType() != typeof(CertificationPath)) return Object.Equals(this);
			if (!AreEqual(this.userKeyId, _Typed.userKeyId)) return false;
			if (!AreEqual(this.userCertif, _Typed.userCertif)) return false;
			if (!AreEqual(this.verifKeyId, _Typed.verifKeyId)) return false;
			if (!AreEqual(this.userVerifCertif, _Typed.userVerifCertif)) return false;
			if (!AreEqual(this.theCACertificates, _Typed.theCACertificates)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.userKeyId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userCertif);
			_Result ^= _Result << 5 ^ CalcHashCode(this.verifKeyId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userVerifCertif);
			_Result ^= _Result << 5 ^ CalcHashCode(this.theCACertificates);
			return _Result;
		}
	}

	public partial class REQ_TOKEN : Asn1.Construct
	{
		public Req_contents req_contents;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algId;
		public byte[] req_integrity;

		public static REQ_TOKEN Create(Asn1F.AsnReader Reader)
		{
			REQ_TOKEN _Result = new REQ_TOKEN();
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
			this.req_contents = Req_contents.Create(Reader);
			this.algId = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.req_integrity = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out REQ_TOKEN _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new REQ_TOKEN();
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
				this.req_contents.Write(Writer);
				this.algId.Write(Writer);
				WriteBitString(Writer, this.req_integrity);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is REQ_TOKEN _Typed)) return false;
			if (this.GetType() == typeof(REQ_TOKEN) && Object.GetType() != typeof(REQ_TOKEN)) return Object.Equals(this);
			if (!AreEqual(this.req_contents, _Typed.req_contents)) return false;
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.req_integrity, _Typed.req_integrity)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.req_contents);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.req_integrity);
			return _Result;
		}
	}

	public partial class Req_contents : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;
		public byte[] pvno;
		public System.DateTimeOffset? timestamp;
		public byte[] randSrc;
		public Name targ_name;
		public Name src_name;
		public Context_Data req_data;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Validity validity;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] key_estb_set;
		public byte[] key_estb_req;
		public byte[] key_src_bind;

		public static Req_contents Create(Asn1F.AsnReader Reader)
		{
			Req_contents _Result = new Req_contents();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);
			this.pvno = ReadBitString(Reader);
			TryReadUtcTime(Reader, this.timestamp, out this.timestamp);
			this.randSrc = ReadBitString(Reader);
			this.targ_name = Name.Create(Reader);
			TryReadConstructExplicit<Name>(Reader, 0, this.src_name, out this.src_name);
			this.req_data = Context_Data.Create(Reader);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Validity>(Reader, 1, this.validity, out this.validity);
			this.key_estb_set = ReadSequenceOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));
			TryReadBitString(Reader, this.key_estb_req, out this.key_estb_req);
			TryReadOctetString(Reader, this.key_src_bind, out this.key_src_bind);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Req_contents _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Req_contents();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
				WriteBitString(Writer, this.pvno);
				if (this.timestamp.HasValue)
					WriteUtcTime(Writer, this.timestamp.Value);
				WriteBitString(Writer, this.randSrc);
				this.targ_name.Write(Writer);
				if (!(this.src_name is null))
					WriteConstructExplicit(Writer, 0, this.src_name);
				this.req_data.Write(Writer);
				if (!(this.validity is null))
					WriteConstructImplicit(Writer, 1, this.validity);
				WriteArray(Writer, this.key_estb_set, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
				if (!(this.key_estb_req is null))
					WriteBitString(Writer, this.key_estb_req);
				if (!(this.key_src_bind is null))
					WriteOctetString(Writer, this.key_src_bind);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Req_contents _Typed)) return false;
			if (this.GetType() == typeof(Req_contents) && Object.GetType() != typeof(Req_contents)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			if (!AreEqual(this.pvno, _Typed.pvno)) return false;
			if (!AreEqual(this.timestamp, _Typed.timestamp)) return false;
			if (!AreEqual(this.randSrc, _Typed.randSrc)) return false;
			if (!AreEqual(this.targ_name, _Typed.targ_name)) return false;
			if (!AreEqual(this.src_name, _Typed.src_name)) return false;
			if (!AreEqual(this.req_data, _Typed.req_data)) return false;
			if (!AreEqual(this.validity, _Typed.validity)) return false;
			if (!AreEqual(this.key_estb_set, _Typed.key_estb_set)) return false;
			if (!AreEqual(this.key_estb_req, _Typed.key_estb_req)) return false;
			if (!AreEqual(this.key_src_bind, _Typed.key_src_bind)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pvno);
			_Result ^= _Result << 5 ^ CalcHashCode(this.timestamp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.randSrc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targ_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.src_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.req_data);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.key_estb_set);
			_Result ^= _Result << 5 ^ CalcHashCode(this.key_estb_req);
			_Result ^= _Result << 5 ^ CalcHashCode(this.key_src_bind);
			return _Result;
		}
	}

	public partial class Context_Data : Asn1.Construct
	{
		public byte[] channelId;
		public System.Numerics.BigInteger? seq_number;
		public Options options;
		public Conf_Algs conf_alg;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] intg_alg;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] owf_alg;

		public static Context_Data Create(Asn1F.AsnReader Reader)
		{
			Context_Data _Result = new Context_Data();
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
			TryReadOctetString(Reader, this.channelId, out this.channelId);
			TryReadInteger(Reader, this.seq_number, out this.seq_number);
			this.options = ReadEnumeration<Options>(Reader);
			this.conf_alg = Conf_Algs.Create(Reader);
			this.intg_alg = ReadSequenceOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));
			this.owf_alg = ReadSequenceOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Context_Data _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Context_Data();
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
				if (!(this.channelId is null))
					WriteOctetString(Writer, this.channelId);
				if (this.seq_number.HasValue)
					WriteInteger(Writer, this.seq_number.Value);
				WriteBitString(Writer, this.options);
				this.conf_alg.Write(Writer);
				WriteArray(Writer, this.intg_alg, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
				WriteArray(Writer, this.owf_alg, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Context_Data _Typed)) return false;
			if (this.GetType() == typeof(Context_Data) && Object.GetType() != typeof(Context_Data)) return Object.Equals(this);
			if (!AreEqual(this.channelId, _Typed.channelId)) return false;
			if (!AreEqual(this.seq_number, _Typed.seq_number)) return false;
			if (!AreEqual(this.options, _Typed.options)) return false;
			if (!AreEqual(this.conf_alg, _Typed.conf_alg)) return false;
			if (!AreEqual(this.intg_alg, _Typed.intg_alg)) return false;
			if (!AreEqual(this.owf_alg, _Typed.owf_alg)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.channelId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.seq_number);
			_Result ^= _Result << 5 ^ CalcHashCode(this.options);
			_Result ^= _Result << 5 ^ CalcHashCode(this.conf_alg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.intg_alg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.owf_alg);
			return _Result;
		}
	}

	[System.Flags]
	public enum Options
	{
		delegation_state = 1,
		mutual_state = 2,
		replay_det_state = 4,
		sequence_state = 8,
		conf_avail = 16,
		integ_avail = 32,
		target_certif_data_required = 64
	}

	public partial class Conf_Algs : Asn1.Construct
	{
		public enum _Options
		{
			algs,
			@null
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] algs;
		public object @null;

		public static Conf_Algs Create(Asn1F.AsnReader Reader)
		{
			Conf_Algs _Result = new Conf_Algs();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.algs = ReadArrayImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.algs;
					break;

				case 129: // CONTEXT SPECIFIC [1]
					this.@null = ReadNullImplicit(Reader, 1);
					this._choice = _Options.@null;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Conf_Algs _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 129:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Conf_Algs();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.algs:
					if (!(this.algs is null))
						WriteArrayImplicit(Writer, 0, this.algs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.@null:
					WriteNullImplicit(Writer, 1);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Conf_Algs _Typed)) return false;
			if (this.GetType() == typeof(Conf_Algs) && Object.GetType() != typeof(Conf_Algs)) return Object.Equals(this);
			if (!AreEqual(this.algs, _Typed.algs)) return false;
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			return _Result;
		}
	}

	public partial class SPKM_REP_TI : Asn1.Construct
	{
		public REP_TI_TOKEN responseToken;
		public CertificationData certif_data;

		public static SPKM_REP_TI Create(Asn1F.AsnReader Reader)
		{
			SPKM_REP_TI _Result = new SPKM_REP_TI();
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
			this.responseToken = REP_TI_TOKEN.Create(Reader);
			CertificationData.TryCreate(Reader, out this.certif_data);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_REP_TI _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_REP_TI();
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
				this.responseToken.Write(Writer);
				if (!(this.certif_data is null))
					this.certif_data.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_REP_TI _Typed)) return false;
			if (this.GetType() == typeof(SPKM_REP_TI) && Object.GetType() != typeof(SPKM_REP_TI)) return Object.Equals(this);
			if (!AreEqual(this.responseToken, _Typed.responseToken)) return false;
			if (!AreEqual(this.certif_data, _Typed.certif_data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.responseToken);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certif_data);
			return _Result;
		}
	}

	public partial class REP_TI_TOKEN : Asn1.Construct
	{
		public Rep_ti_contents rep_ti_contents;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algId;
		public byte[] rep_ti_integ;

		public static REP_TI_TOKEN Create(Asn1F.AsnReader Reader)
		{
			REP_TI_TOKEN _Result = new REP_TI_TOKEN();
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
			this.rep_ti_contents = Rep_ti_contents.Create(Reader);
			this.algId = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.rep_ti_integ = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out REP_TI_TOKEN _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new REP_TI_TOKEN();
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
				this.rep_ti_contents.Write(Writer);
				this.algId.Write(Writer);
				WriteBitString(Writer, this.rep_ti_integ);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is REP_TI_TOKEN _Typed)) return false;
			if (this.GetType() == typeof(REP_TI_TOKEN) && Object.GetType() != typeof(REP_TI_TOKEN)) return Object.Equals(this);
			if (!AreEqual(this.rep_ti_contents, _Typed.rep_ti_contents)) return false;
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.rep_ti_integ, _Typed.rep_ti_integ)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep_ti_contents);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep_ti_integ);
			return _Result;
		}
	}

	public partial class Rep_ti_contents : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;
		public byte[] pvno;
		public System.DateTimeOffset? timestamp;
		public byte[] randTarg;
		public Name src_name;
		public Name targ_name;
		public byte[] randSrc;
		public Context_Data rep_data;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Validity validity;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier key_estb_id;
		public byte[] key_estb_str;

		public static Rep_ti_contents Create(Asn1F.AsnReader Reader)
		{
			Rep_ti_contents _Result = new Rep_ti_contents();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet2)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);
			TryReadBitStringImplicit(Reader, 0, this.pvno, out this.pvno);
			TryReadUtcTime(Reader, this.timestamp, out this.timestamp);
			this.randTarg = ReadBitString(Reader);
			TryReadConstructExplicit<Name>(Reader, 1, this.src_name, out this.src_name);
			this.targ_name = Name.Create(Reader);
			this.randSrc = ReadBitString(Reader);
			this.rep_data = Context_Data.Create(Reader);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Validity>(Reader, 2, this.validity, out this.validity);
			Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(Reader, out this.key_estb_id);
			TryReadBitString(Reader, this.key_estb_str, out this.key_estb_str);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Rep_ti_contents _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Rep_ti_contents();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet2)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
				if (!(this.pvno is null))
					WriteBitStringImplicit(Writer, 0, this.pvno);
				if (this.timestamp.HasValue)
					WriteUtcTime(Writer, this.timestamp.Value);
				WriteBitString(Writer, this.randTarg);
				if (!(this.src_name is null))
					WriteConstructExplicit(Writer, 1, this.src_name);
				this.targ_name.Write(Writer);
				WriteBitString(Writer, this.randSrc);
				this.rep_data.Write(Writer);
				if (!(this.validity is null))
					WriteConstructImplicit(Writer, 2, this.validity);
				if (!(this.key_estb_id is null))
					this.key_estb_id.Write(Writer);
				if (!(this.key_estb_str is null))
					WriteBitString(Writer, this.key_estb_str);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Rep_ti_contents _Typed)) return false;
			if (this.GetType() == typeof(Rep_ti_contents) && Object.GetType() != typeof(Rep_ti_contents)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			if (!AreEqual(this.pvno, _Typed.pvno)) return false;
			if (!AreEqual(this.timestamp, _Typed.timestamp)) return false;
			if (!AreEqual(this.randTarg, _Typed.randTarg)) return false;
			if (!AreEqual(this.src_name, _Typed.src_name)) return false;
			if (!AreEqual(this.targ_name, _Typed.targ_name)) return false;
			if (!AreEqual(this.randSrc, _Typed.randSrc)) return false;
			if (!AreEqual(this.rep_data, _Typed.rep_data)) return false;
			if (!AreEqual(this.validity, _Typed.validity)) return false;
			if (!AreEqual(this.key_estb_id, _Typed.key_estb_id)) return false;
			if (!AreEqual(this.key_estb_str, _Typed.key_estb_str)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pvno);
			_Result ^= _Result << 5 ^ CalcHashCode(this.timestamp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.randTarg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.src_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targ_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.randSrc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep_data);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.key_estb_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.key_estb_str);
			return _Result;
		}
	}

	public partial class SPKM_REP_IT : Asn1.Construct
	{
		public REP_IT_TOKEN responseToken;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algId;
		public byte[] rep_it_integ;

		public static SPKM_REP_IT Create(Asn1F.AsnReader Reader)
		{
			SPKM_REP_IT _Result = new SPKM_REP_IT();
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
			this.responseToken = REP_IT_TOKEN.Create(Reader);
			this.algId = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.rep_it_integ = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_REP_IT _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_REP_IT();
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
				this.responseToken.Write(Writer);
				this.algId.Write(Writer);
				WriteBitString(Writer, this.rep_it_integ);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_REP_IT _Typed)) return false;
			if (this.GetType() == typeof(SPKM_REP_IT) && Object.GetType() != typeof(SPKM_REP_IT)) return Object.Equals(this);
			if (!AreEqual(this.responseToken, _Typed.responseToken)) return false;
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.rep_it_integ, _Typed.rep_it_integ)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.responseToken);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep_it_integ);
			return _Result;
		}
	}

	public partial class REP_IT_TOKEN : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;
		public byte[] randSrc;
		public byte[] randTarg;
		public Name targ_name;
		public Name src_name;
		public byte[] key_estb_rep;

		public static REP_IT_TOKEN Create(Asn1F.AsnReader Reader)
		{
			REP_IT_TOKEN _Result = new REP_IT_TOKEN();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet3)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);
			this.randSrc = ReadBitString(Reader);
			this.randTarg = ReadBitString(Reader);
			this.targ_name = Name.Create(Reader);
			Name.TryCreate(Reader, out this.src_name);
			TryReadBitString(Reader, this.key_estb_rep, out this.key_estb_rep);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out REP_IT_TOKEN _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new REP_IT_TOKEN();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet3)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
				WriteBitString(Writer, this.randSrc);
				WriteBitString(Writer, this.randTarg);
				this.targ_name.Write(Writer);
				if (!(this.src_name is null))
					this.src_name.Write(Writer);
				if (!(this.key_estb_rep is null))
					WriteBitString(Writer, this.key_estb_rep);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is REP_IT_TOKEN _Typed)) return false;
			if (this.GetType() == typeof(REP_IT_TOKEN) && Object.GetType() != typeof(REP_IT_TOKEN)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			if (!AreEqual(this.randSrc, _Typed.randSrc)) return false;
			if (!AreEqual(this.randTarg, _Typed.randTarg)) return false;
			if (!AreEqual(this.targ_name, _Typed.targ_name)) return false;
			if (!AreEqual(this.src_name, _Typed.src_name)) return false;
			if (!AreEqual(this.key_estb_rep, _Typed.key_estb_rep)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.randSrc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.randTarg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targ_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.src_name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.key_estb_rep);
			return _Result;
		}
	}

	public partial class SPKM_ERROR : Asn1.Construct
	{
		public ERROR_TOKEN errorToken;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algId;
		public byte[] integrity;

		public static SPKM_ERROR Create(Asn1F.AsnReader Reader)
		{
			SPKM_ERROR _Result = new SPKM_ERROR();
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
			this.errorToken = ERROR_TOKEN.Create(Reader);
			this.algId = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.integrity = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_ERROR _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_ERROR();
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
				this.errorToken.Write(Writer);
				this.algId.Write(Writer);
				WriteBitString(Writer, this.integrity);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_ERROR _Typed)) return false;
			if (this.GetType() == typeof(SPKM_ERROR) && Object.GetType() != typeof(SPKM_ERROR)) return Object.Equals(this);
			if (!AreEqual(this.errorToken, _Typed.errorToken)) return false;
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.integrity, _Typed.integrity)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.errorToken);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.integrity);
			return _Result;
		}
	}

	public partial class ERROR_TOKEN : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;

		public static ERROR_TOKEN Create(Asn1F.AsnReader Reader)
		{
			ERROR_TOKEN _Result = new ERROR_TOKEN();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet4)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ERROR_TOKEN _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ERROR_TOKEN();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet4)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ERROR_TOKEN _Typed)) return false;
			if (this.GetType() == typeof(ERROR_TOKEN) && Object.GetType() != typeof(ERROR_TOKEN)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			return _Result;
		}
	}

	public partial class SPKM_MIC : Asn1.Construct
	{
		public Mic_Header mic_header;
		public byte[] int_cksum;

		public static SPKM_MIC Create(Asn1F.AsnReader Reader)
		{
			SPKM_MIC _Result = new SPKM_MIC();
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
			this.mic_header = Mic_Header.Create(Reader);
			this.int_cksum = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_MIC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_MIC();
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
				this.mic_header.Write(Writer);
				WriteBitString(Writer, this.int_cksum);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_MIC _Typed)) return false;
			if (this.GetType() == typeof(SPKM_MIC) && Object.GetType() != typeof(SPKM_MIC)) return Object.Equals(this);
			if (!AreEqual(this.mic_header, _Typed.mic_header)) return false;
			if (!AreEqual(this.int_cksum, _Typed.int_cksum)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mic_header);
			_Result ^= _Result << 5 ^ CalcHashCode(this.int_cksum);
			return _Result;
		}
	}

	public partial class Mic_Header : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier int_alg;
		public SeqNum snd_seq;

		public static Mic_Header Create(Asn1F.AsnReader Reader)
		{
			Mic_Header _Result = new Mic_Header();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet5)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0, this.int_alg, out this.int_alg);
			TryReadConstructImplicit<SeqNum>(Reader, 1, this.snd_seq, out this.snd_seq);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Mic_Header _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Mic_Header();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet5)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
				if (!(this.int_alg is null))
					WriteConstructImplicit(Writer, 0, this.int_alg);
				if (!(this.snd_seq is null))
					WriteConstructImplicit(Writer, 1, this.snd_seq);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Mic_Header _Typed)) return false;
			if (this.GetType() == typeof(Mic_Header) && Object.GetType() != typeof(Mic_Header)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			if (!AreEqual(this.int_alg, _Typed.int_alg)) return false;
			if (!AreEqual(this.snd_seq, _Typed.snd_seq)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.int_alg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.snd_seq);
			return _Result;
		}
	}

	public partial class SeqNum : Asn1.Construct
	{
		public System.Numerics.BigInteger num;
		public bool dir_ind;

		public static SeqNum Create(Asn1F.AsnReader Reader)
		{
			SeqNum _Result = new SeqNum();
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
			this.num = ReadInteger(Reader);
			this.dir_ind = ReadBoolean(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SeqNum _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SeqNum();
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
				WriteInteger(Writer, this.num);
				WriteBoolean(Writer, this.dir_ind);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SeqNum _Typed)) return false;
			if (this.GetType() == typeof(SeqNum) && Object.GetType() != typeof(SeqNum)) return Object.Equals(this);
			if (!AreEqual(this.num, _Typed.num)) return false;
			if (!AreEqual(this.dir_ind, _Typed.dir_ind)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.num);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dir_ind);
			return _Result;
		}
	}

	public partial class SPKM_WRAP : Asn1.Construct
	{
		public Wrap_Header wrap_header;
		public Wrap_Body wrap_body;

		public static SPKM_WRAP Create(Asn1F.AsnReader Reader)
		{
			SPKM_WRAP _Result = new SPKM_WRAP();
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
			this.wrap_header = Wrap_Header.Create(Reader);
			this.wrap_body = Wrap_Body.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_WRAP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_WRAP();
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
				this.wrap_header.Write(Writer);
				this.wrap_body.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_WRAP _Typed)) return false;
			if (this.GetType() == typeof(SPKM_WRAP) && Object.GetType() != typeof(SPKM_WRAP)) return Object.Equals(this);
			if (!AreEqual(this.wrap_header, _Typed.wrap_header)) return false;
			if (!AreEqual(this.wrap_body, _Typed.wrap_body)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.wrap_header);
			_Result ^= _Result << 5 ^ CalcHashCode(this.wrap_body);
			return _Result;
		}
	}

	public partial class Wrap_Header : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier int_alg;
		public Conf_Alg conf_alg;
		public SeqNum snd_seq;

		public static Wrap_Header Create(Asn1F.AsnReader Reader)
		{
			Wrap_Header _Result = new Wrap_Header();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet6)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0, this.int_alg, out this.int_alg);
			TryReadConstructExplicit<Conf_Alg>(Reader, 1, this.conf_alg, out this.conf_alg);
			TryReadConstructImplicit<SeqNum>(Reader, 2, this.snd_seq, out this.snd_seq);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Wrap_Header _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Wrap_Header();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet6)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
				if (!(this.int_alg is null))
					WriteConstructImplicit(Writer, 0, this.int_alg);
				if (!(this.conf_alg is null))
					WriteConstructExplicit(Writer, 1, this.conf_alg);
				if (!(this.snd_seq is null))
					WriteConstructImplicit(Writer, 2, this.snd_seq);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Wrap_Header _Typed)) return false;
			if (this.GetType() == typeof(Wrap_Header) && Object.GetType() != typeof(Wrap_Header)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			if (!AreEqual(this.int_alg, _Typed.int_alg)) return false;
			if (!AreEqual(this.conf_alg, _Typed.conf_alg)) return false;
			if (!AreEqual(this.snd_seq, _Typed.snd_seq)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.int_alg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.conf_alg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.snd_seq);
			return _Result;
		}
	}

	public partial class Wrap_Body : Asn1.Construct
	{
		public byte[] int_cksum;
		public byte[] data;

		public static Wrap_Body Create(Asn1F.AsnReader Reader)
		{
			Wrap_Body _Result = new Wrap_Body();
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
			this.int_cksum = ReadBitString(Reader);
			this.data = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Wrap_Body _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Wrap_Body();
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
				WriteBitString(Writer, this.int_cksum);
				WriteBitString(Writer, this.data);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Wrap_Body _Typed)) return false;
			if (this.GetType() == typeof(Wrap_Body) && Object.GetType() != typeof(Wrap_Body)) return Object.Equals(this);
			if (!AreEqual(this.int_cksum, _Typed.int_cksum)) return false;
			if (!AreEqual(this.data, _Typed.data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.int_cksum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.data);
			return _Result;
		}
	}

	public partial class Conf_Alg : Asn1.Construct
	{
		public enum _Options
		{
			algId,
			@null
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algId;
		public object @null;

		public static Conf_Alg Create(Asn1F.AsnReader Reader)
		{
			Conf_Alg _Result = new Conf_Alg();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.algId = ReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0);
					this._choice = _Options.algId;
					break;

				case 129: // CONTEXT SPECIFIC [1]
					this.@null = ReadNullImplicit(Reader, 1);
					this._choice = _Options.@null;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Conf_Alg _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 129:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Conf_Alg();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.algId:
					if (!(this.algId is null))
						WriteConstructImplicit(Writer, 0, this.algId);
					break;

				case _Options.@null:
					WriteNullImplicit(Writer, 1);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Conf_Alg _Typed)) return false;
			if (this.GetType() == typeof(Conf_Alg) && Object.GetType() != typeof(Conf_Alg)) return Object.Equals(this);
			if (!AreEqual(this.algId, _Typed.algId)) return false;
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			return _Result;
		}
	}

	public partial class SPKM_DEL : Asn1.Construct
	{
		public Del_Header del_header;
		public byte[] int_cksum;

		public static SPKM_DEL Create(Asn1F.AsnReader Reader)
		{
			SPKM_DEL _Result = new SPKM_DEL();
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
			this.del_header = Del_Header.Create(Reader);
			this.int_cksum = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKM_DEL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SPKM_DEL();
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
				this.del_header.Write(Writer);
				WriteBitString(Writer, this.int_cksum);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKM_DEL _Typed)) return false;
			if (this.GetType() == typeof(SPKM_DEL) && Object.GetType() != typeof(SPKM_DEL)) return Object.Equals(this);
			if (!AreEqual(this.del_header, _Typed.del_header)) return false;
			if (!AreEqual(this.int_cksum, _Typed.int_cksum)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.del_header);
			_Result ^= _Result << 5 ^ CalcHashCode(this.int_cksum);
			return _Result;
		}
	}

	public partial class Del_Header : Asn1.Construct
	{
		public System.Numerics.BigInteger tok_id;
		public byte[] context_id;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier int_alg;
		public SeqNum snd_seq;

		public static Del_Header Create(Asn1F.AsnReader Reader)
		{
			Del_Header _Result = new Del_Header();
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
			this.tok_id = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet7)))
				throw new Asn1F.AsnContentException("tok_id out of bounds.");
			this.context_id = ReadBitString(Reader);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0, this.int_alg, out this.int_alg);
			TryReadConstructImplicit<SeqNum>(Reader, 1, this.snd_seq, out this.snd_seq);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Del_Header _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Del_Header();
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
				if (!(Asn1.Construct.CheckInSet(this.tok_id, _DefinedValues.tok_idInSet7)))
					throw new Asn1F.AsnContentException("tok_id out of bounds.");
				WriteInteger(Writer, this.tok_id);
				WriteBitString(Writer, this.context_id);
				if (!(this.int_alg is null))
					WriteConstructImplicit(Writer, 0, this.int_alg);
				if (!(this.snd_seq is null))
					WriteConstructImplicit(Writer, 1, this.snd_seq);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Del_Header _Typed)) return false;
			if (this.GetType() == typeof(Del_Header) && Object.GetType() != typeof(Del_Header)) return Object.Equals(this);
			if (!AreEqual(this.tok_id, _Typed.tok_id)) return false;
			if (!AreEqual(this.context_id, _Typed.context_id)) return false;
			if (!AreEqual(this.int_alg, _Typed.int_alg)) return false;
			if (!AreEqual(this.snd_seq, _Typed.snd_seq)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.tok_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.context_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.int_alg);
			_Result ^= _Result << 5 ^ CalcHashCode(this.snd_seq);
			return _Result;
		}
	}

	public partial class InitialContextToken : Asn1.Construct
	{
		public Asn1.ObjectId thisMech;
		public SPKMInnerContextToken innerContextToken;

		public static InitialContextToken Create(Asn1F.AsnReader Reader)
		{
			InitialContextToken _Result = new InitialContextToken();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.thisMech = ReadObjectId(Reader);
			this.innerContextToken = SPKMInnerContextToken.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out InitialContextToken _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new InitialContextToken();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteObjectId(Writer, this.thisMech);
				this.innerContextToken.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is InitialContextToken _Typed)) return false;
			if (this.GetType() == typeof(InitialContextToken) && Object.GetType() != typeof(InitialContextToken)) return Object.Equals(this);
			if (!AreEqual(this.thisMech, _Typed.thisMech)) return false;
			if (!AreEqual(this.innerContextToken, _Typed.innerContextToken)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisMech);
			_Result ^= _Result << 5 ^ CalcHashCode(this.innerContextToken);
			return _Result;
		}
	}

	public partial class SPKMInnerContextToken : Asn1.Construct
	{
		public enum _Options
		{
			req,
			rep_ti,
			rep_it,
			error,
			mic,
			wrap,
			del
		}

		public _Options _choice;
		public SPKM_REQ req;
		public SPKM_REP_TI rep_ti;
		public SPKM_REP_IT rep_it;
		public SPKM_ERROR error;
		public SPKM_MIC mic;
		public SPKM_WRAP wrap;
		public SPKM_DEL del;

		public static SPKMInnerContextToken Create(Asn1F.AsnReader Reader)
		{
			SPKMInnerContextToken _Result = new SPKMInnerContextToken();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.req = ReadConstructImplicit<SPKM_REQ>(Reader, 0);
					this._choice = _Options.req;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.rep_ti = ReadConstructImplicit<SPKM_REP_TI>(Reader, 1);
					this._choice = _Options.rep_ti;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.rep_it = ReadConstructImplicit<SPKM_REP_IT>(Reader, 2);
					this._choice = _Options.rep_it;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.error = ReadConstructImplicit<SPKM_ERROR>(Reader, 3);
					this._choice = _Options.error;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.mic = ReadConstructImplicit<SPKM_MIC>(Reader, 4);
					this._choice = _Options.mic;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.wrap = ReadConstructImplicit<SPKM_WRAP>(Reader, 5);
					this._choice = _Options.wrap;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.del = ReadConstructImplicit<SPKM_DEL>(Reader, 6);
					this._choice = _Options.del;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SPKMInnerContextToken _Result)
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
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SPKMInnerContextToken();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.req:
					if (!(this.req is null))
						WriteConstructImplicit(Writer, 0, this.req);
					break;

				case _Options.rep_ti:
					if (!(this.rep_ti is null))
						WriteConstructImplicit(Writer, 1, this.rep_ti);
					break;

				case _Options.rep_it:
					if (!(this.rep_it is null))
						WriteConstructImplicit(Writer, 2, this.rep_it);
					break;

				case _Options.error:
					if (!(this.error is null))
						WriteConstructImplicit(Writer, 3, this.error);
					break;

				case _Options.mic:
					if (!(this.mic is null))
						WriteConstructImplicit(Writer, 4, this.mic);
					break;

				case _Options.wrap:
					if (!(this.wrap is null))
						WriteConstructImplicit(Writer, 5, this.wrap);
					break;

				case _Options.del:
					if (!(this.del is null))
						WriteConstructImplicit(Writer, 6, this.del);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SPKMInnerContextToken _Typed)) return false;
			if (this.GetType() == typeof(SPKMInnerContextToken) && Object.GetType() != typeof(SPKMInnerContextToken)) return Object.Equals(this);
			if (!AreEqual(this.req, _Typed.req)) return false;
			if (!AreEqual(this.rep_ti, _Typed.rep_ti)) return false;
			if (!AreEqual(this.rep_it, _Typed.rep_it)) return false;
			if (!AreEqual(this.error, _Typed.error)) return false;
			if (!AreEqual(this.mic, _Typed.mic)) return false;
			if (!AreEqual(this.wrap, _Typed.wrap)) return false;
			if (!AreEqual(this.del, _Typed.del)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.req);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep_ti);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep_it);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mic);
			_Result ^= _Result << 5 ^ CalcHashCode(this.wrap);
			_Result ^= _Result << 5 ^ CalcHashCode(this.del);
			return _Result;
		}
	}

	public partial class AuthorizationDataSeq : Asn1.Construct
	{
		public System.Numerics.BigInteger ad_type;
		public byte[] ad_data;

		public static AuthorizationDataSeq Create(Asn1F.AsnReader Reader)
		{
			AuthorizationDataSeq _Result = new AuthorizationDataSeq();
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
			this.ad_type = ReadInteger(Reader);
			this.ad_data = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthorizationDataSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AuthorizationDataSeq();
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
				WriteInteger(Writer, this.ad_type);
				WriteOctetString(Writer, this.ad_data);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthorizationDataSeq _Typed)) return false;
			if (this.GetType() == typeof(AuthorizationDataSeq) && Object.GetType() != typeof(AuthorizationDataSeq)) return Object.Equals(this);
			if (!AreEqual(this.ad_type, _Typed.ad_type)) return false;
			if (!AreEqual(this.ad_data, _Typed.ad_data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ad_type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ad_data);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
