using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.PKCS_7;
using Waher.Security.PKCS.Certificates.PKCS_8;
using Waher.Security.PKCS.Certificates.PKCS_9;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\RFC7292.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_12
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId rsadsi = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.rsadsi */);
		public static readonly Asn1.ObjectId pkcs = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.rsadsi, 1 /* Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs */);
		public static readonly Asn1.ObjectId pkcs_12 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs, 12);
		public static readonly Asn1.ObjectId pkcs_12PbeIds = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12, 1);
		public static readonly Asn1.ObjectId pbeWithSHAAnd128BitRC4 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12PbeIds, 1);
		public static readonly Asn1.ObjectId pbeWithSHAAnd40BitRC4 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12PbeIds, 2);
		public static readonly Asn1.ObjectId pbeWithSHAAnd3_KeyTripleDES_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12PbeIds, 3);
		public static readonly Asn1.ObjectId pbeWithSHAAnd2_KeyTripleDES_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12PbeIds, 4);
		public static readonly Asn1.ObjectId pbeWithSHAAnd128BitRC2_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12PbeIds, 5);
		public static readonly Asn1.ObjectId pbewithSHAAnd40BitRC2_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12PbeIds, 6);
		public static readonly Asn1.ObjectId bagtypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.pkcs_12, 10, 1);
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.AllValues();
		public static TYPE_IDENTIFIER[] PKCS12BagSet = new TYPE_IDENTIFIER[]
		{
			new keyBag(),
			new pkcs8ShroudedKeyBag(),
			new certBag(),
			new crlBag(),
			new secretBag(),
			new safeContentsBag()
		};
		public static ATTRIBUTE[] PKCS12AttrSet = new ATTRIBUTE[]
		{
			new friendlyName(),
			new localKeyId()
		};
		public static TYPE_IDENTIFIER[] CertTypes = new TYPE_IDENTIFIER[]
		{
			new Waher.Security.PKCS.Certificates.PKCS_12.x509Certificate(),
			new sdsiCertificate()
		};
		public static TYPE_IDENTIFIER[] CRLTypes = new TYPE_IDENTIFIER[]
		{
			new x509CRL()
		};
		public static TYPE_IDENTIFIER[] SecretTypes = new TYPE_IDENTIFIER[]
		{
		};
	}

	public partial class PFX : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			v3 = 3
		}

		public versionEnum version;
		public Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo authSafe;
		public MacData macData;

		public static PFX Create(Asn1F.AsnReader Reader)
		{
			PFX _Result = new PFX();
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
			this.version = ReadEnumeration<versionEnum>(Reader);
			if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
				throw new Asn1F.AsnContentException("version out of bounds.");
			this.authSafe = Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo.Create(Reader);
			MacData.TryCreate(Reader, out this.macData);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PFX _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PFX();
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
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				WriteInteger(Writer, (long)this.version);
				this.authSafe.Write(Writer);
				if (!(this.macData is null))
					this.macData.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PFX _Typed)) return false;
			if (this.GetType() == typeof(PFX) && Object.GetType() != typeof(PFX)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.authSafe, _Typed.authSafe)) return false;
			if (!AreEqual(this.macData, _Typed.macData)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authSafe);
			_Result ^= _Result << 5 ^ CalcHashCode(this.macData);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.113730.3.1.216":   // userPKCS12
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

	public partial class MacData : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKCS_7.DigestInfo mac;
		public byte[] macSalt;
		public System.Numerics.BigInteger? iterations = 1;

		public static MacData Create(Asn1F.AsnReader Reader)
		{
			MacData _Result = new MacData();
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
			this.mac = Waher.Security.PKCS.Certificates.PKCS_7.DigestInfo.Create(Reader);
			this.macSalt = ReadOctetString(Reader);
			TryReadInteger(Reader, this.iterations, out this.iterations);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MacData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MacData();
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
				this.mac.Write(Writer);
				WriteOctetString(Writer, this.macSalt);
				if (this.iterations.HasValue && !this.iterations.Value.Equals(1))
					WriteInteger(Writer, this.iterations.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MacData _Typed)) return false;
			if (this.GetType() == typeof(MacData) && Object.GetType() != typeof(MacData)) return Object.Equals(this);
			if (!AreEqual(this.mac, _Typed.mac)) return false;
			if (!AreEqual(this.macSalt, _Typed.macSalt)) return false;
			if (!AreEqual(this.iterations, _Typed.iterations)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mac);
			_Result ^= _Result << 5 ^ CalcHashCode(this.macSalt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iterations);
			return _Result;
		}
	}

	public partial class SafeContentsValue : BAG_TYPE_Type
	{
		public SafeBag[] Value;

		public static SafeContentsValue Create(Asn1F.AsnReader Reader)
		{
			SafeContentsValue _Result = new SafeContentsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<SafeBag>(Reader, (Asn1F.AsnReader _Reader1, out SafeBag _Item1) => SafeBag.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, SafeBag _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SafeContentsValue _Typed)) return false;
			if (this.GetType() == typeof(SafeContentsValue) && Object.GetType() != typeof(SafeContentsValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.12.10.1.6":   // safeContentsBag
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

	public partial class SafeBag : Asn1.Construct
	{
		public Asn1.ObjectId bagId;
		public IBAG_TYPE_Type bagValue;
		public byte[] _rawbagValue;
		public PKCS12Attribute[] bagAttributes;

		public static SafeBag Create(Asn1F.AsnReader Reader)
		{
			SafeBag _Result = new SafeBag();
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
			this.bagId = ReadObjectId(Reader);
			this._rawbagValue = ReadEncodedExplicit(Reader, 0);
			TryReadSetOf<PKCS12Attribute>(Reader, (Asn1F.AsnReader _Reader1, out PKCS12Attribute _Item1) => PKCS12Attribute.TryCreate(_Reader1, out _Item1), this.bagAttributes, out this.bagAttributes);

			Reader.ThrowIfNotEmpty();

			this.bagValue = DecodeIdentifiable<IBAG_TYPE_Type>(this.bagId, this._rawbagValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SafeBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SafeBag();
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
				WriteObjectId(Writer, this.bagId);
				WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.bagValue, this._rawbagValue, Writer.RuleSet));
				if (!(this.bagAttributes is null))
					WriteSetOf(Writer, this.bagAttributes, (Asn1F.AsnWriter _Writer1, PKCS12Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SafeBag _Typed)) return false;
			if (this.GetType() == typeof(SafeBag) && Object.GetType() != typeof(SafeBag)) return Object.Equals(this);
			if (!AreEqual(this.bagId, _Typed.bagId)) return false;
			if (!AreEqualIdentifiable(this.bagValue, this._rawbagValue, _Typed.bagValue, _Typed._rawbagValue)) return false;
			if (!AreEqual(this.bagAttributes, _Typed.bagAttributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bagId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bagAttributes);
			return _Result;
		}
	}

	public partial class keyBag : TYPE_IDENTIFIER
	{
		public keyBag()
		{
			this.Type = new PrivateKeyInfo();
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.bagtypes, 1);
		}

		public new static keyBag Create(Asn1F.AsnReader Reader)
		{
			keyBag _Result = new keyBag();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out keyBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new keyBag();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pkcs8ShroudedKeyBag : TYPE_IDENTIFIER
	{
		public pkcs8ShroudedKeyBag()
		{
			this.Type = new EncryptedPrivateKeyInfo();
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.bagtypes, 2);
		}

		public new static pkcs8ShroudedKeyBag Create(Asn1F.AsnReader Reader)
		{
			pkcs8ShroudedKeyBag _Result = new pkcs8ShroudedKeyBag();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkcs8ShroudedKeyBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkcs8ShroudedKeyBag();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class certBag : TYPE_IDENTIFIER
	{
		public certBag()
		{
			this.Type = new CertBag();
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.bagtypes, 3);
		}

		public new static certBag Create(Asn1F.AsnReader Reader)
		{
			certBag _Result = new certBag();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certBag();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class crlBag : TYPE_IDENTIFIER
	{
		public crlBag()
		{
			this.Type = new CRLBag();
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.bagtypes, 4);
		}

		public new static crlBag Create(Asn1F.AsnReader Reader)
		{
			crlBag _Result = new crlBag();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out crlBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new crlBag();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class secretBag : TYPE_IDENTIFIER
	{
		public secretBag()
		{
			this.Type = new SecretBag();
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.bagtypes, 5);
		}

		public new static secretBag Create(Asn1F.AsnReader Reader)
		{
			secretBag _Result = new secretBag();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out secretBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new secretBag();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class safeContentsBag : TYPE_IDENTIFIER
	{
		public safeContentsBag()
		{
			this.Type = default(SafeBag[]);
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_12._DefinedValues.bagtypes, 6);
		}

		public new static safeContentsBag Create(Asn1F.AsnReader Reader)
		{
			safeContentsBag _Result = new safeContentsBag();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out safeContentsBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new safeContentsBag();
			_Result.Read(Reader);
			return true;
		}
	}

	public interface IBAG_TYPE_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class BAG_TYPE_Type : TYPE_IDENTIFIER_Type, IBAG_TYPE_Type
	{
	}

	public partial class CertBag : BAG_TYPE_Type
	{
		public Asn1.ObjectId certId;
		public IBAG_TYPE_Type certValue;
		public byte[] _rawcertValue;

		public static CertBag Create(Asn1F.AsnReader Reader)
		{
			CertBag _Result = new CertBag();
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
			this.certId = ReadObjectId(Reader);
			this._rawcertValue = ReadEncodedExplicit(Reader, 0);

			Reader.ThrowIfNotEmpty();

			this.certValue = DecodeIdentifiable<IBAG_TYPE_Type>(this.certId, this._rawcertValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertBag();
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
				WriteObjectId(Writer, this.certId);
				WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.certValue, this._rawcertValue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertBag _Typed)) return false;
			if (this.GetType() == typeof(CertBag) && Object.GetType() != typeof(CertBag)) return Object.Equals(this);
			if (!AreEqual(this.certId, _Typed.certId)) return false;
			if (!AreEqualIdentifiable(this.certValue, this._rawcertValue, _Typed.certValue, _Typed._rawcertValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certId);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.12.10.1.3":   // certBag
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

	public partial class x509Certificate : TYPE_IDENTIFIER
	{
		public partial class TypeValue : BAG_TYPE_Type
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
					case "1.2.840.113549.1.9.22.1":   // x509Certificate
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

		public x509Certificate()
		{
			this.Type = default(byte[]);
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.certTypes, 1);
		}

		public new static Waher.Security.PKCS.Certificates.PKCS_12.x509Certificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_12.x509Certificate _Result = new Waher.Security.PKCS.Certificates.PKCS_12.x509Certificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_12.x509Certificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_12.x509Certificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sdsiCertificate : TYPE_IDENTIFIER
	{
		public partial class TypeValue : BAG_TYPE_Type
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
					case "1.2.840.113549.1.9.22.2":   // sdsiCertificate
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

		public sdsiCertificate()
		{
			this.Type = default(string);
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.certTypes, 2);
		}

		public new static sdsiCertificate Create(Asn1F.AsnReader Reader)
		{
			sdsiCertificate _Result = new sdsiCertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sdsiCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sdsiCertificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CRLBag : BAG_TYPE_Type
	{
		public Asn1.ObjectId crlId;
		public IBAG_TYPE_Type crltValue;
		public byte[] _rawcrltValue;

		public static CRLBag Create(Asn1F.AsnReader Reader)
		{
			CRLBag _Result = new CRLBag();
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
			this.crlId = ReadObjectId(Reader);
			this._rawcrltValue = ReadEncodedExplicit(Reader, 0);

			Reader.ThrowIfNotEmpty();

			this.crltValue = DecodeIdentifiable<IBAG_TYPE_Type>(this.crlId, this._rawcrltValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CRLBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CRLBag();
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
				WriteObjectId(Writer, this.crlId);
				WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.crltValue, this._rawcrltValue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CRLBag _Typed)) return false;
			if (this.GetType() == typeof(CRLBag) && Object.GetType() != typeof(CRLBag)) return Object.Equals(this);
			if (!AreEqual(this.crlId, _Typed.crlId)) return false;
			if (!AreEqualIdentifiable(this.crltValue, this._rawcrltValue, _Typed.crltValue, _Typed._rawcrltValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.crlId);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.12.10.1.4":   // crlBag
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

	public partial class x509CRL : TYPE_IDENTIFIER
	{
		public partial class TypeValue : BAG_TYPE_Type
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
					case "1.2.840.113549.1.9.23.1":   // x509CRL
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

		public x509CRL()
		{
			this.Type = default(byte[]);
			this.id = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.crlTypes, 1);
		}

		public new static x509CRL Create(Asn1F.AsnReader Reader)
		{
			x509CRL _Result = new x509CRL();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x509CRL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x509CRL();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SecretBag : BAG_TYPE_Type
	{
		public Asn1.ObjectId secretTypeId;
		public IBAG_TYPE_Type secretValue;
		public byte[] _rawsecretValue;

		public static SecretBag Create(Asn1F.AsnReader Reader)
		{
			SecretBag _Result = new SecretBag();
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
			this.secretTypeId = ReadObjectId(Reader);
			this._rawsecretValue = ReadEncodedExplicit(Reader, 0);

			Reader.ThrowIfNotEmpty();

			this.secretValue = DecodeIdentifiable<IBAG_TYPE_Type>(this.secretTypeId, this._rawsecretValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecretBag _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SecretBag();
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
				WriteObjectId(Writer, this.secretTypeId);
				WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.secretValue, this._rawsecretValue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecretBag _Typed)) return false;
			if (this.GetType() == typeof(SecretBag) && Object.GetType() != typeof(SecretBag)) return Object.Equals(this);
			if (!AreEqual(this.secretTypeId, _Typed.secretTypeId)) return false;
			if (!AreEqualIdentifiable(this.secretValue, this._rawsecretValue, _Typed.secretValue, _Typed._rawsecretValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.secretTypeId);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.12.10.1.5":   // secretBag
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

	public partial class PKCS12Attribute : Asn1.Construct
	{
		public Asn1.ObjectId attrId;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type[] attrValues;
		public byte[][] _rawattrValues;

		public static PKCS12Attribute Create(Asn1F.AsnReader Reader)
		{
			PKCS12Attribute _Result = new PKCS12Attribute();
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
			this.attrId = ReadObjectId(Reader);
			this._rawattrValues = ReadSetOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();

			this.attrValues = DecodeIdentifiables<Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type>(this.attrId, this._rawattrValues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKCS12Attribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PKCS12Attribute();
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
				WriteObjectId(Writer, this.attrId);
				WriteSetOf(Writer, EncodeIdentifiables(this.attrValues, this._rawattrValues, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKCS12Attribute _Typed)) return false;
			if (this.GetType() == typeof(PKCS12Attribute) && Object.GetType() != typeof(PKCS12Attribute)) return Object.Equals(this);
			if (!AreEqual(this.attrId, _Typed.attrId)) return false;
			if (!AreEqualIdentifiables(this.attrValues, this._rawattrValues, _Typed.attrValues, _Typed._rawattrValues)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attrId);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
