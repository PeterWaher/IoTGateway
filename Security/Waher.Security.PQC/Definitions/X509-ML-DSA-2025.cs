using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PQC\Definitions\Asn1\X509-ML-DSA-2025.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PQC.Definitions.X509_ML_DSA_2025
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId nistAlgorithms = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithm */);
		public static readonly Asn1.ObjectId sigAlgs = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.nistAlgorithms, 3);
		public static readonly Asn1.ObjectId id_ml_dsa_44 = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.sigAlgs, 17);
		public static readonly Asn1.ObjectId id_ml_dsa_65 = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.sigAlgs, 18);
		public static readonly Asn1.ObjectId id_ml_dsa_87 = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.sigAlgs, 19);
		public static PUBLIC_KEY[] PublicKeys = new PUBLIC_KEY[]
		{
			new pk_ml_dsa_44(),
			new pk_ml_dsa_65(),
			new pk_ml_dsa_87()
		};
		public static readonly Asn1.Construct.ISet seedSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(32);
		public static readonly Asn1.Construct.ISet expandedKeySize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2560);
		public static readonly Asn1.Construct.ISet seedSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(32);
		public static readonly Asn1.Construct.ISet expandedKeySize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2560);
		public static readonly Asn1.Construct.ISet seedSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(32);
		public static readonly Asn1.Construct.ISet expandedKeySize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(4032);
		public static readonly Asn1.Construct.ISet seedSize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(32);
		public static readonly Asn1.Construct.ISet expandedKeySize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(4032);
		public static readonly Asn1.Construct.ISet seedSize5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(32);
		public static readonly Asn1.Construct.ISet expandedKeySize5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(4896);
		public static readonly Asn1.Construct.ISet seedSize6 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(32);
		public static readonly Asn1.Construct.ISet expandedKeySize6 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(4896);
		public static SIGNATURE_ALGORITHM[] SignatureAlgorithms = new SIGNATURE_ALGORITHM[]
		{
			new sa_ml_dsa_44(),
			new sa_ml_dsa_65(),
			new sa_ml_dsa_87()
		};
	}

	public partial class pk_ml_dsa_44 : PUBLIC_KEY
	{
		public pk_ml_dsa_44()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_44;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
			this.PrivateKey = new ML_DSA_44_PrivateKey();
		}

		public new static pk_ml_dsa_44 Create(Asn1F.AsnReader Reader)
		{
			pk_ml_dsa_44 _Result = new pk_ml_dsa_44();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ml_dsa_44 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ml_dsa_44();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ML_DSA_44_PrivateKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
	{
		public partial class bothSeq : Asn1.Construct
		{
			public byte[] seed;
			public byte[] expandedKey;

			public static bothSeq Create(Asn1F.AsnReader Reader)
			{
				bothSeq _Result = new bothSeq();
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
				this.seed = ReadOctetString(Reader);
				if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize2)))
					throw new Asn1F.AsnContentException("seed out of bounds.");
				this.expandedKey = ReadOctetString(Reader);
				if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize2)))
					throw new Asn1F.AsnContentException("expandedKey out of bounds.");

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out bothSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new bothSeq();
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
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize2)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					WriteOctetString(Writer, this.seed);
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize2)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					WriteOctetString(Writer, this.expandedKey);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is bothSeq _Typed)) return false;
				if (this.GetType() == typeof(bothSeq) && Object.GetType() != typeof(bothSeq)) return Object.Equals(this);
				if (!AreEqual(this.seed, _Typed.seed)) return false;
				if (!AreEqual(this.expandedKey, _Typed.expandedKey)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
				_Result ^= _Result << 5 ^ CalcHashCode(this.expandedKey);
				return _Result;
			}
		}

		public enum _Options
		{
			seed,
			expandedKey,
			both
		}

		public _Options _choice;
		public byte[] seed;
		public byte[] expandedKey;
		public bothSeq both;

		public static ML_DSA_44_PrivateKey Create(Asn1F.AsnReader Reader)
		{
			ML_DSA_44_PrivateKey _Result = new ML_DSA_44_PrivateKey();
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
					this.seed = ReadOctetStringImplicit(Reader, 0);
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					this._choice = _Options.seed;
					break;

				case 4: // OctetString
				case 36: // OctetString, constructed
					this.expandedKey = ReadOctetString(Reader);
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					this._choice = _Options.expandedKey;
					break;

				case 48: // SequenceOf, constructed
					this.both = bothSeq.Create(Reader);
					this._choice = _Options.both;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ML_DSA_44_PrivateKey _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 4:
				case 36:
				case 48:
				case 128:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ML_DSA_44_PrivateKey();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.seed:
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					if (!(this.seed is null))
						WriteOctetStringImplicit(Writer, 0, this.seed);
					break;

				case _Options.expandedKey:
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					if (!(this.expandedKey is null))
						WriteOctetString(Writer, this.expandedKey);
					break;

				case _Options.both:
					if (!(this.both is null))
						this.both.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ML_DSA_44_PrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ML_DSA_44_PrivateKey) && Object.GetType() != typeof(ML_DSA_44_PrivateKey)) return Object.Equals(this);
			if (!AreEqual(this.seed, _Typed.seed)) return false;
			if (!AreEqual(this.expandedKey, _Typed.expandedKey)) return false;
			if (!AreEqual(this.both, _Typed.both)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.expandedKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.both);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.3.4.3.17":   // pk-ml-dsa-44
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

	public partial class pk_ml_dsa_65 : PUBLIC_KEY
	{
		public pk_ml_dsa_65()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_65;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
			this.PrivateKey = new ML_DSA_65_PrivateKey();
		}

		public new static pk_ml_dsa_65 Create(Asn1F.AsnReader Reader)
		{
			pk_ml_dsa_65 _Result = new pk_ml_dsa_65();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ml_dsa_65 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ml_dsa_65();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ML_DSA_65_PrivateKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
	{
		public partial class bothSeq : Asn1.Construct
		{
			public byte[] seed;
			public byte[] expandedKey;

			public static bothSeq Create(Asn1F.AsnReader Reader)
			{
				bothSeq _Result = new bothSeq();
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
				this.seed = ReadOctetString(Reader);
				if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize4)))
					throw new Asn1F.AsnContentException("seed out of bounds.");
				this.expandedKey = ReadOctetString(Reader);
				if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize4)))
					throw new Asn1F.AsnContentException("expandedKey out of bounds.");

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out bothSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new bothSeq();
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
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize4)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					WriteOctetString(Writer, this.seed);
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize4)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					WriteOctetString(Writer, this.expandedKey);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is bothSeq _Typed)) return false;
				if (this.GetType() == typeof(bothSeq) && Object.GetType() != typeof(bothSeq)) return Object.Equals(this);
				if (!AreEqual(this.seed, _Typed.seed)) return false;
				if (!AreEqual(this.expandedKey, _Typed.expandedKey)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
				_Result ^= _Result << 5 ^ CalcHashCode(this.expandedKey);
				return _Result;
			}
		}

		public enum _Options
		{
			seed,
			expandedKey,
			both
		}

		public _Options _choice;
		public byte[] seed;
		public byte[] expandedKey;
		public bothSeq both;

		public static ML_DSA_65_PrivateKey Create(Asn1F.AsnReader Reader)
		{
			ML_DSA_65_PrivateKey _Result = new ML_DSA_65_PrivateKey();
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
					this.seed = ReadOctetStringImplicit(Reader, 0);
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize3)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					this._choice = _Options.seed;
					break;

				case 4: // OctetString
				case 36: // OctetString, constructed
					this.expandedKey = ReadOctetString(Reader);
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize3)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					this._choice = _Options.expandedKey;
					break;

				case 48: // SequenceOf, constructed
					this.both = bothSeq.Create(Reader);
					this._choice = _Options.both;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ML_DSA_65_PrivateKey _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 4:
				case 36:
				case 48:
				case 128:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ML_DSA_65_PrivateKey();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.seed:
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize3)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					if (!(this.seed is null))
						WriteOctetStringImplicit(Writer, 0, this.seed);
					break;

				case _Options.expandedKey:
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize3)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					if (!(this.expandedKey is null))
						WriteOctetString(Writer, this.expandedKey);
					break;

				case _Options.both:
					if (!(this.both is null))
						this.both.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ML_DSA_65_PrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ML_DSA_65_PrivateKey) && Object.GetType() != typeof(ML_DSA_65_PrivateKey)) return Object.Equals(this);
			if (!AreEqual(this.seed, _Typed.seed)) return false;
			if (!AreEqual(this.expandedKey, _Typed.expandedKey)) return false;
			if (!AreEqual(this.both, _Typed.both)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.expandedKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.both);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.3.4.3.18":   // pk-ml-dsa-65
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

	public partial class pk_ml_dsa_87 : PUBLIC_KEY
	{
		public pk_ml_dsa_87()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_87;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
			this.PrivateKey = new ML_DSA_87_PrivateKey();
		}

		public new static pk_ml_dsa_87 Create(Asn1F.AsnReader Reader)
		{
			pk_ml_dsa_87 _Result = new pk_ml_dsa_87();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ml_dsa_87 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ml_dsa_87();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ML_DSA_87_PrivateKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
	{
		public partial class bothSeq : Asn1.Construct
		{
			public byte[] seed;
			public byte[] expandedKey;

			public static bothSeq Create(Asn1F.AsnReader Reader)
			{
				bothSeq _Result = new bothSeq();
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
				this.seed = ReadOctetString(Reader);
				if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize6)))
					throw new Asn1F.AsnContentException("seed out of bounds.");
				this.expandedKey = ReadOctetString(Reader);
				if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize6)))
					throw new Asn1F.AsnContentException("expandedKey out of bounds.");

				Reader.ThrowIfNotEmpty();
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out bothSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new bothSeq();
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
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize6)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					WriteOctetString(Writer, this.seed);
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize6)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					WriteOctetString(Writer, this.expandedKey);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is bothSeq _Typed)) return false;
				if (this.GetType() == typeof(bothSeq) && Object.GetType() != typeof(bothSeq)) return Object.Equals(this);
				if (!AreEqual(this.seed, _Typed.seed)) return false;
				if (!AreEqual(this.expandedKey, _Typed.expandedKey)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
				_Result ^= _Result << 5 ^ CalcHashCode(this.expandedKey);
				return _Result;
			}
		}

		public enum _Options
		{
			seed,
			expandedKey,
			both
		}

		public _Options _choice;
		public byte[] seed;
		public byte[] expandedKey;
		public bothSeq both;

		public static ML_DSA_87_PrivateKey Create(Asn1F.AsnReader Reader)
		{
			ML_DSA_87_PrivateKey _Result = new ML_DSA_87_PrivateKey();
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
					this.seed = ReadOctetStringImplicit(Reader, 0);
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize5)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					this._choice = _Options.seed;
					break;

				case 4: // OctetString
				case 36: // OctetString, constructed
					this.expandedKey = ReadOctetString(Reader);
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize5)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					this._choice = _Options.expandedKey;
					break;

				case 48: // SequenceOf, constructed
					this.both = bothSeq.Create(Reader);
					this._choice = _Options.both;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ML_DSA_87_PrivateKey _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 4:
				case 36:
				case 48:
				case 128:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ML_DSA_87_PrivateKey();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.seed:
					if (!(Asn1.Construct.CheckSize(this.seed, _DefinedValues.seedSize5)))
						throw new Asn1F.AsnContentException("seed out of bounds.");
					if (!(this.seed is null))
						WriteOctetStringImplicit(Writer, 0, this.seed);
					break;

				case _Options.expandedKey:
					if (!(Asn1.Construct.CheckSize(this.expandedKey, _DefinedValues.expandedKeySize5)))
						throw new Asn1F.AsnContentException("expandedKey out of bounds.");
					if (!(this.expandedKey is null))
						WriteOctetString(Writer, this.expandedKey);
					break;

				case _Options.both:
					if (!(this.both is null))
						this.both.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ML_DSA_87_PrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ML_DSA_87_PrivateKey) && Object.GetType() != typeof(ML_DSA_87_PrivateKey)) return Object.Equals(this);
			if (!AreEqual(this.seed, _Typed.seed)) return false;
			if (!AreEqual(this.expandedKey, _Typed.expandedKey)) return false;
			if (!AreEqual(this.both, _Typed.both)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.expandedKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.both);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.3.4.3.19":   // pk-ml-dsa-87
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

	public partial class sa_ml_dsa_44 : SIGNATURE_ALGORITHM
	{
		public sa_ml_dsa_44()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_44;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ml_dsa_44() };
			this.smimeCaps = new unnamed1();
		}

		public new static sa_ml_dsa_44 Create(Asn1F.AsnReader Reader)
		{
			sa_ml_dsa_44 _Result = new sa_ml_dsa_44();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ml_dsa_44 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ml_dsa_44();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_44;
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

	public partial class sa_ml_dsa_65 : SIGNATURE_ALGORITHM
	{
		public sa_ml_dsa_65()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_65;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ml_dsa_65() };
			this.smimeCaps = new unnamed2();
		}

		public new static sa_ml_dsa_65 Create(Asn1F.AsnReader Reader)
		{
			sa_ml_dsa_65 _Result = new sa_ml_dsa_65();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ml_dsa_65 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ml_dsa_65();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed2()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_65;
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

	public partial class sa_ml_dsa_87 : SIGNATURE_ALGORITHM
	{
		public sa_ml_dsa_87()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_87;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ml_dsa_87() };
			this.smimeCaps = new unnamed3();
		}

		public new static sa_ml_dsa_87 Create(Asn1F.AsnReader Reader)
		{
			sa_ml_dsa_87 _Result = new sa_ml_dsa_87();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ml_dsa_87 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ml_dsa_87();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed3 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed3()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_DSA_2025._DefinedValues.id_ml_dsa_87;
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
