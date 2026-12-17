using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.KEMAlgorithmInformation_2023;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PQC\Definitions\Asn1\X509-ML-KEM-2025.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PQC.Definitions.X509_ML_KEM_2025
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId nistAlgorithms = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithm */);
		public static readonly Asn1.ObjectId kems = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.nistAlgorithms, 4);
		public static readonly Asn1.ObjectId id_alg_ml_kem_512 = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.kems, 1);
		public static readonly Asn1.ObjectId id_alg_ml_kem_768 = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.kems, 2);
		public static readonly Asn1.ObjectId id_alg_ml_kem_1024 = new Asn1.ObjectId(Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.kems, 3);
		public static PUBLIC_KEY[] PublicKeys = new PUBLIC_KEY[]
		{
			new pk_ml_kem_512(),
			new pk_ml_kem_768(),
			new pk_ml_kem_1024()
		};
		public static readonly Asn1.Construct.ISet seedSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64);
		public static readonly Asn1.Construct.ISet expandedKeySize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1632);
		public static readonly Asn1.Construct.ISet seedSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64);
		public static readonly Asn1.Construct.ISet expandedKeySize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1632);
		public static readonly Asn1.Construct.ISet seedSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64);
		public static readonly Asn1.Construct.ISet expandedKeySize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2400);
		public static readonly Asn1.Construct.ISet seedSize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64);
		public static readonly Asn1.Construct.ISet expandedKeySize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2400);
		public static readonly Asn1.Construct.ISet seedSize5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64);
		public static readonly Asn1.Construct.ISet expandedKeySize5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(3168);
		public static readonly Asn1.Construct.ISet seedSize6 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64);
		public static readonly Asn1.Construct.ISet expandedKeySize6 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(3168);
	}

	public partial class pk_ml_kem_512 : PUBLIC_KEY
	{
		public pk_ml_kem_512()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.id_alg_ml_kem_512;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyEncipherment;
			this.PrivateKey = new ML_KEM_512_PrivateKey();
		}

		public new static pk_ml_kem_512 Create(Asn1F.AsnReader Reader)
		{
			pk_ml_kem_512 _Result = new pk_ml_kem_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ml_kem_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ml_kem_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ML_KEM_512_PrivateKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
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

		public static ML_KEM_512_PrivateKey Create(Asn1F.AsnReader Reader)
		{
			ML_KEM_512_PrivateKey _Result = new ML_KEM_512_PrivateKey();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ML_KEM_512_PrivateKey _Result)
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

			_Result = new ML_KEM_512_PrivateKey();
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
			if (!(Object is ML_KEM_512_PrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ML_KEM_512_PrivateKey) && Object.GetType() != typeof(ML_KEM_512_PrivateKey)) return Object.Equals(this);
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
				case "2.16.840.1.101.3.4.4.1":   // pk-ml-kem-512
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

	public partial class pk_ml_kem_768 : PUBLIC_KEY
	{
		public pk_ml_kem_768()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.id_alg_ml_kem_768;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyEncipherment;
			this.PrivateKey = new ML_KEM_768_PrivateKey();
		}

		public new static pk_ml_kem_768 Create(Asn1F.AsnReader Reader)
		{
			pk_ml_kem_768 _Result = new pk_ml_kem_768();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ml_kem_768 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ml_kem_768();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ML_KEM_768_PrivateKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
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

		public static ML_KEM_768_PrivateKey Create(Asn1F.AsnReader Reader)
		{
			ML_KEM_768_PrivateKey _Result = new ML_KEM_768_PrivateKey();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ML_KEM_768_PrivateKey _Result)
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

			_Result = new ML_KEM_768_PrivateKey();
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
			if (!(Object is ML_KEM_768_PrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ML_KEM_768_PrivateKey) && Object.GetType() != typeof(ML_KEM_768_PrivateKey)) return Object.Equals(this);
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
				case "2.16.840.1.101.3.4.4.2":   // pk-ml-kem-768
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

	public partial class pk_ml_kem_1024 : PUBLIC_KEY
	{
		public pk_ml_kem_1024()
		{
			this.id = Waher.Security.PQC.Definitions.X509_ML_KEM_2025._DefinedValues.id_alg_ml_kem_1024;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyEncipherment;
			this.PrivateKey = new ML_KEM_1024_PrivateKey();
		}

		public new static pk_ml_kem_1024 Create(Asn1F.AsnReader Reader)
		{
			pk_ml_kem_1024 _Result = new pk_ml_kem_1024();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ml_kem_1024 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ml_kem_1024();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ML_KEM_1024_PrivateKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_PrivateKey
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

		public static ML_KEM_1024_PrivateKey Create(Asn1F.AsnReader Reader)
		{
			ML_KEM_1024_PrivateKey _Result = new ML_KEM_1024_PrivateKey();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ML_KEM_1024_PrivateKey _Result)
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

			_Result = new ML_KEM_1024_PrivateKey();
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
			if (!(Object is ML_KEM_1024_PrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ML_KEM_1024_PrivateKey) && Object.GetType() != typeof(ML_KEM_1024_PrivateKey)) return Object.Equals(this);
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
				case "2.16.840.1.101.3.4.4.3":   // pk-ml-kem-1024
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
