using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009;
using Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009;
using Waher.Security.PKCS.Certificates.PKIX1Implicit_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.EllipticCurves\Definitions\Asn1\Safecurves-pkix-18.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_edwards_curve_algs = new Asn1.ObjectId(1, 3, 101);
		public static readonly Asn1.ObjectId id_X25519 = new Asn1.ObjectId(Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_edwards_curve_algs, 110);
		public static readonly Asn1.ObjectId id_X448 = new Asn1.ObjectId(Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_edwards_curve_algs, 111);
		public static readonly Asn1.ObjectId id_Ed25519 = new Asn1.ObjectId(Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_edwards_curve_algs, 112);
		public static readonly Asn1.ObjectId id_Ed448 = new Asn1.ObjectId(Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_edwards_curve_algs, 113);
		public static KEY_WRAP[] KeyWrapAlgorithms = new KEY_WRAP[]
		{
			new kwa_aes128_wrap(),
			new kwa_aes256_wrap()
		};
	}

	public partial class sa_Ed25519 : SIGNATURE_ALGORITHM
	{
		public sa_Ed25519()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_Ed25519;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_Ed25519() };
			this.smimeCaps = new unnamed1();
		}

		public new static sa_Ed25519 Create(Asn1F.AsnReader Reader)
		{
			sa_Ed25519 _Result = new sa_Ed25519();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_Ed25519 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_Ed25519();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_Ed25519;
		}

		public new static unnamed1 Create(Asn1F.AsnReader Reader)
		{
			unnamed1 _Result = new unnamed1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_Ed25519 : PUBLIC_KEY
	{
		public pk_Ed25519()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_Ed25519;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = KeyUsage.digitalSignature | KeyUsage.nonRepudiation | KeyUsage.keyCertSign | KeyUsage.cRLSign;
			this.PrivateKey = default(byte[]);
		}

		public new static pk_Ed25519 Create(Asn1F.AsnReader Reader)
		{
			pk_Ed25519 _Result = new pk_Ed25519();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_Ed25519 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_Ed25519();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_Ed448 : SIGNATURE_ALGORITHM
	{
		public sa_Ed448()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_Ed448;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_Ed448() };
			this.smimeCaps = new unnamed2();
		}

		public new static sa_Ed448 Create(Asn1F.AsnReader Reader)
		{
			sa_Ed448 _Result = new sa_Ed448();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_Ed448 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_Ed448();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed2()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_Ed448;
		}

		public new static unnamed2 Create(Asn1F.AsnReader Reader)
		{
			unnamed2 _Result = new unnamed2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_Ed448 : PUBLIC_KEY
	{
		public pk_Ed448()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_Ed448;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = KeyUsage.digitalSignature | KeyUsage.nonRepudiation | KeyUsage.keyCertSign | KeyUsage.cRLSign;
			this.PrivateKey = default(byte[]);
		}

		public new static pk_Ed448 Create(Asn1F.AsnReader Reader)
		{
			pk_Ed448 _Result = new pk_Ed448();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_Ed448 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_Ed448();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kaa_X25519 : KEY_AGREE
	{
		public kaa_X25519()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_X25519;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_X25519() };
			this.ukmPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
			this.smimeCaps = new unnamed3();
		}

		public new static kaa_X25519 Create(Asn1F.AsnReader Reader)
		{
			kaa_X25519 _Result = new kaa_X25519();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kaa_X25519 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kaa_X25519();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed3 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public partial class TypeSeq : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS_Type
		{
			public Asn1.ObjectId algorithm;
			public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_WRAP_Params parameters;
			public byte[] _rawparameters;

			public static TypeSeq Create(Asn1F.AsnReader Reader)
			{
				TypeSeq _Result = new TypeSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

				Reader.ThrowIfNotEmpty();

				this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_WRAP_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new TypeSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null) || !(this._rawparameters is null))
						WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeSeq _Typed)) return false;
				if (this.GetType() == typeof(TypeSeq) && Object.GetType() != typeof(TypeSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.3.101.110":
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

		public unnamed3()
		{
			this.Type = new TypeSeq();
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_X25519;
		}

		public new static unnamed3 Create(Asn1F.AsnReader Reader)
		{
			unnamed3 _Result = new unnamed3();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed3 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed3();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_X25519 : PUBLIC_KEY
	{
		public pk_X25519()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_X25519;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = KeyUsage.keyAgreement;
			this.PrivateKey = default(byte[]);
		}

		public new static pk_X25519 Create(Asn1F.AsnReader Reader)
		{
			pk_X25519 _Result = new pk_X25519();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_X25519 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_X25519();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kaa_X448 : KEY_AGREE
	{
		public kaa_X448()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_X448;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_X448() };
			this.ukmPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
			this.smimeCaps = new unnamed4();
		}

		public new static kaa_X448 Create(Asn1F.AsnReader Reader)
		{
			kaa_X448 _Result = new kaa_X448();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kaa_X448 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kaa_X448();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed4 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public partial class TypeSeq : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS_Type
		{
			public Asn1.ObjectId algorithm;
			public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_WRAP_Params parameters;
			public byte[] _rawparameters;

			public static TypeSeq Create(Asn1F.AsnReader Reader)
			{
				TypeSeq _Result = new TypeSeq();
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
				this.algorithm = ReadObjectId(Reader);
				TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

				Reader.ThrowIfNotEmpty();

				this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_WRAP_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new TypeSeq();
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
					WriteObjectId(Writer, this.algorithm);
					if (!(this.parameters is null) || !(this._rawparameters is null))
						WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeSeq _Typed)) return false;
				if (this.GetType() == typeof(TypeSeq) && Object.GetType() != typeof(TypeSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
				if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.3.101.111":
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

		public unnamed4()
		{
			this.Type = new TypeSeq();
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_X448;
		}

		public new static unnamed4 Create(Asn1F.AsnReader Reader)
		{
			unnamed4 _Result = new unnamed4();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed4 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed4();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_X448 : PUBLIC_KEY
	{
		public pk_X448()
		{
			this.id = Waher.Security.EllipticCurves.Definitions.Safecurves_pkix_18._DefinedValues.id_X448;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = KeyUsage.keyAgreement;
			this.PrivateKey = default(byte[]);
		}

		public new static pk_X448 Create(Asn1F.AsnReader Reader)
		{
			pk_X448 _Result = new pk_X448();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_X448 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_X448();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CurvePrivateKeyValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
	{
		public byte[] Value;

		public static CurvePrivateKeyValue Create(Asn1F.AsnReader Reader)
		{
			CurvePrivateKeyValue _Result = new CurvePrivateKeyValue();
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
			if (!(Object is CurvePrivateKeyValue _Typed)) return false;
			if (this.GetType() == typeof(CurvePrivateKeyValue) && Object.GetType() != typeof(CurvePrivateKeyValue)) return Object.Equals(this);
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
				case "1.3.101.112":   // pk-Ed25519
				case "1.3.101.113":   // pk-Ed448
				case "1.3.101.110":   // pk-X25519
				case "1.3.101.111":   // pk-X448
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
