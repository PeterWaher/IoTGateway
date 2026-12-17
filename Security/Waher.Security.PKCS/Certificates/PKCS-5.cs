using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-5.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS5v2_1
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId nistAlgorithms = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4);
		public static readonly Asn1.ObjectId oiw = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 14);
		public static readonly Asn1.ObjectId rsadsi = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549);
		public static readonly Asn1.ObjectId pkcs = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.rsadsi, 1);
		public static readonly Asn1.ObjectId pkcs_5 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs, 5);
		public static readonly Asn1.ObjectId id_PBKDF2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 12);
		public static readonly Asn1.ObjectId digestAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.rsadsi, 2);
		public static readonly Asn1.ObjectId id_hmacWithSHA1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 7);
		public static readonly Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier algid_hmacWithSHA1 = new Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA1, _rawparameters = Asn1.Construct.EncodeAny(System.DBNull.Value) };
		public static readonly Asn1.ObjectId pbeWithMD2AndDES_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 1);
		public static readonly Asn1.ObjectId pbeWithMD2AndRC2_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 4);
		public static readonly Asn1.ObjectId pbeWithMD5AndDES_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 3);
		public static readonly Asn1.ObjectId pbeWithMD5AndRC2_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 6);
		public static readonly Asn1.ObjectId pbeWithSHA1AndDES_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 10);
		public static readonly Asn1.ObjectId pbeWithSHA1AndRC2_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 11);
		public static readonly Asn1.ObjectId id_PBES2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 13);
		public static readonly Asn1.ObjectId id_PBMAC1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pkcs_5, 14);
		public static readonly Asn1.ObjectId encryptionAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.rsadsi, 3);
		public static readonly Asn1.ObjectId id_hmacWithSHA224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 8);
		public static readonly Asn1.ObjectId id_hmacWithSHA256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 9);
		public static readonly Asn1.ObjectId id_hmacWithSHA384 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 10);
		public static readonly Asn1.ObjectId id_hmacWithSHA512 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 11);
		public static readonly Asn1.ObjectId id_hmacWithSHA512_224 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 12);
		public static readonly Asn1.ObjectId id_hmacWithSHA512_256 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.digestAlgorithm, 13);
		public static readonly Asn1.ObjectId desCBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.oiw, 3 /* secsig */, 2 /* algorithms */, 7);
		public static readonly Asn1.ObjectId des_EDE3_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.encryptionAlgorithm, 7);
		public static readonly Asn1.ObjectId rc2CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.encryptionAlgorithm, 2);
		public static readonly Asn1.ObjectId rc5_CBC_PAD = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.encryptionAlgorithm, 9);
		public static readonly Asn1.ObjectId aes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.nistAlgorithms, 1);
		public static readonly Asn1.ObjectId aes128_CBC_PAD = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.aes, 2);
		public static readonly Asn1.ObjectId aes192_CBC_PAD = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.aes, 22);
		public static readonly Asn1.ObjectId aes256_CBC_PAD = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.aes, 42);
		public static TYPE_IDENTIFIER[] PBKDF2Algorithms = new TYPE_IDENTIFIER[]
		{
			new unnamed1()
		};
		public static readonly Asn1.Construct.ISet iterationCountInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet keyLengthInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static TYPE_IDENTIFIER[] PBKDF2_SaltSources = new TYPE_IDENTIFIER[]
		{
		};
		public static TYPE_IDENTIFIER[] PBKDF2_PRFs = new TYPE_IDENTIFIER[]
		{
			new unnamed2(),
			new unnamed3(),
			new unnamed4(),
			new unnamed5(),
			new unnamed6(),
			new unnamed7(),
			new unnamed8()
		};
		public static TYPE_IDENTIFIER[] PBES1Algorithms = new TYPE_IDENTIFIER[]
		{
			new unnamed9(),
			new unnamed10(),
			new unnamed11(),
			new unnamed12(),
			new unnamed13(),
			new unnamed14()
		};
		public static readonly Asn1.Construct.ISet saltSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(8);
		public static TYPE_IDENTIFIER[] PBES2Algorithms = new TYPE_IDENTIFIER[]
		{
			new unnamed15()
		};
		public static TYPE_IDENTIFIER[] PBES2_KDFs = new TYPE_IDENTIFIER[]
		{
			new unnamed16()
		};
		public static TYPE_IDENTIFIER[] PBES2_Encs = new TYPE_IDENTIFIER[]
		{
		};
		public static TYPE_IDENTIFIER[] PBMAC1Algorithms = new TYPE_IDENTIFIER[]
		{
			new unnamed17()
		};
		public static TYPE_IDENTIFIER[] PBMAC1_KDFs = new TYPE_IDENTIFIER[]
		{
			new unnamed18()
		};
		public static TYPE_IDENTIFIER[] PBMAC1_MACs = new TYPE_IDENTIFIER[]
		{
		};
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(8);
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(8);
		public static readonly Asn1.Construct.ISet TypeSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
		public static readonly Asn1.Construct.ISet TypeSize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
		public static readonly Asn1.Construct.ISet TypeSize5 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
		public static TYPE_IDENTIFIER[] SupportingAlgorithms = new TYPE_IDENTIFIER[]
		{
			new unnamed19(),
			new unnamed20(),
			new unnamed21(),
			new unnamed22(),
			new unnamed23(),
			new unnamed24(),
			new unnamed25(),
			new unnamed26()
		};
		public static readonly Asn1.Construct.ISet ivSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(8);
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.SingleValue<RC5_CBC_Parameters.versionEnum>(RC5_CBC_Parameters.versionEnum.v1_0);
		public static readonly Asn1.Construct.ISet roundsInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(8, 127);
		public static readonly Asn1.Construct.ISet blockSizeInBitsInSet = new Asn1.Construct.Union(new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(64), new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(128));
	}

	public partial class AlgorithmIdentifier : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public IALGORITHM_IDENTIFIER_Type parameters;
		public byte[] _rawparameters;

		public static Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier _Result = new Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier();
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

			this.parameters = DecodeIdentifiable<IALGORITHM_IDENTIFIER_Type>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier();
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
			if (!(Object is AlgorithmIdentifier _Typed)) return false;
			if (this.GetType() == typeof(AlgorithmIdentifier) && Object.GetType() != typeof(AlgorithmIdentifier)) return Object.Equals(this);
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
	}

	public interface IALGORITHM_IDENTIFIER_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class ALGORITHM_IDENTIFIER_Type : TYPE_IDENTIFIER_Type, IALGORITHM_IDENTIFIER_Type
	{
	}

	public partial class unnamed1 : TYPE_IDENTIFIER
	{
		public unnamed1()
		{
			this.Type = new PBKDF2_params();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_PBKDF2;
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

	public partial class PBKDF2_params : ALGORITHM_IDENTIFIER_Type
	{
		public partial class saltChoice : Asn1.Construct
		{
			public enum _Options
			{
				specified,
				otherSource
			}

			public _Options _choice;
			public byte[] specified;
			public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier otherSource;

			public static saltChoice Create(Asn1F.AsnReader Reader)
			{
				saltChoice _Result = new saltChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 4: // OctetString
					case 36: // OctetString, constructed
						this.specified = ReadOctetString(Reader);
						this._choice = _Options.specified;
						break;

					case 48: // SequenceOf, constructed
						this.otherSource = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
						this._choice = _Options.otherSource;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out saltChoice _Result)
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
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new saltChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.specified:
						if (!(this.specified is null))
							WriteOctetString(Writer, this.specified);
						break;

					case _Options.otherSource:
						if (!(this.otherSource is null))
							this.otherSource.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is saltChoice _Typed)) return false;
				if (this.GetType() == typeof(saltChoice) && Object.GetType() != typeof(saltChoice)) return Object.Equals(this);
				if (!AreEqual(this.specified, _Typed.specified)) return false;
				if (!AreEqual(this.otherSource, _Typed.otherSource)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.specified);
				_Result ^= _Result << 5 ^ CalcHashCode(this.otherSource);
				return _Result;
			}
		}

		public saltChoice salt;
		public System.Numerics.BigInteger iterationCount;
		public System.Numerics.BigInteger? keyLength;
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier prf = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.algid_hmacWithSHA1;

		public static PBKDF2_params Create(Asn1F.AsnReader Reader)
		{
			PBKDF2_params _Result = new PBKDF2_params();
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
			this.salt = saltChoice.Create(Reader);
			this.iterationCount = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.iterationCount, _DefinedValues.iterationCountInSet)))
				throw new Asn1F.AsnContentException("iterationCount out of bounds.");
			TryReadInteger(Reader, this.keyLength, out this.keyLength);
			if (!(this.keyLength is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.keyLength, _DefinedValues.keyLengthInSet)))
					throw new Asn1F.AsnContentException("keyLength out of bounds.");
			}
			Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.TryCreate(Reader, out this.prf);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PBKDF2_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PBKDF2_params();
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
				this.salt.Write(Writer);
				if (!(Asn1.Construct.CheckInSet(this.iterationCount, _DefinedValues.iterationCountInSet)))
					throw new Asn1F.AsnContentException("iterationCount out of bounds.");
				WriteInteger(Writer, this.iterationCount);
				if (!(this.keyLength is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.keyLength, _DefinedValues.keyLengthInSet)))
						throw new Asn1F.AsnContentException("keyLength out of bounds.");
				}
				if (this.keyLength.HasValue)
					WriteInteger(Writer, this.keyLength.Value);
				if (!(this.prf is null) && !AreEqual(this.prf, Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.algid_hmacWithSHA1))
					this.prf.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PBKDF2_params _Typed)) return false;
			if (this.GetType() == typeof(PBKDF2_params) && Object.GetType() != typeof(PBKDF2_params)) return Object.Equals(this);
			if (!AreEqual(this.salt, _Typed.salt)) return false;
			if (!AreEqual(this.iterationCount, _Typed.iterationCount)) return false;
			if (!AreEqual(this.keyLength, _Typed.keyLength)) return false;
			if (!AreEqual(this.prf, _Typed.prf)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.salt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iterationCount);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.prf);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.5.12":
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

	public partial class unnamed2 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.7":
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

		public unnamed2()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA1;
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

	public partial class unnamed3 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.8":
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
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA224;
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

	public partial class unnamed4 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.9":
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
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256;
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

	public partial class unnamed5 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.10":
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

		public unnamed5()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA384;
		}

		public new static unnamed5 Create(Asn1F.AsnReader Reader)
		{
			unnamed5 _Result = new unnamed5();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed5 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed5();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed6 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.11":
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

		public unnamed6()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA512;
		}

		public new static unnamed6 Create(Asn1F.AsnReader Reader)
		{
			unnamed6 _Result = new unnamed6();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed6 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed6();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed7 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.12":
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

		public unnamed7()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA512_224;
		}

		public new static unnamed7 Create(Asn1F.AsnReader Reader)
		{
			unnamed7 _Result = new unnamed7();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed7 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed7();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed8 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.13":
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

		public unnamed8()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA512_256;
		}

		public new static unnamed8 Create(Asn1F.AsnReader Reader)
		{
			unnamed8 _Result = new unnamed8();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed8 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed8();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed9 : TYPE_IDENTIFIER
	{
		public unnamed9()
		{
			this.Type = new PBEParameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pbeWithMD2AndDES_CBC;
		}

		public new static unnamed9 Create(Asn1F.AsnReader Reader)
		{
			unnamed9 _Result = new unnamed9();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed9 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed9();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed10 : TYPE_IDENTIFIER
	{
		public unnamed10()
		{
			this.Type = new PBEParameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pbeWithMD2AndRC2_CBC;
		}

		public new static unnamed10 Create(Asn1F.AsnReader Reader)
		{
			unnamed10 _Result = new unnamed10();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed10 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed10();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed11 : TYPE_IDENTIFIER
	{
		public unnamed11()
		{
			this.Type = new PBEParameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pbeWithMD5AndDES_CBC;
		}

		public new static unnamed11 Create(Asn1F.AsnReader Reader)
		{
			unnamed11 _Result = new unnamed11();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed11 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed11();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed12 : TYPE_IDENTIFIER
	{
		public unnamed12()
		{
			this.Type = new PBEParameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pbeWithMD5AndRC2_CBC;
		}

		public new static unnamed12 Create(Asn1F.AsnReader Reader)
		{
			unnamed12 _Result = new unnamed12();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed12 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed12();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed13 : TYPE_IDENTIFIER
	{
		public unnamed13()
		{
			this.Type = new PBEParameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pbeWithSHA1AndDES_CBC;
		}

		public new static unnamed13 Create(Asn1F.AsnReader Reader)
		{
			unnamed13 _Result = new unnamed13();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed13 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed13();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed14 : TYPE_IDENTIFIER
	{
		public unnamed14()
		{
			this.Type = new PBEParameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.pbeWithSHA1AndRC2_CBC;
		}

		public new static unnamed14 Create(Asn1F.AsnReader Reader)
		{
			unnamed14 _Result = new unnamed14();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed14 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed14();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PBEParameter : ALGORITHM_IDENTIFIER_Type
	{
		public byte[] salt;
		public System.Numerics.BigInteger iterationCount;

		public static PBEParameter Create(Asn1F.AsnReader Reader)
		{
			PBEParameter _Result = new PBEParameter();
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
			if (!(Asn1.Construct.CheckSize(this.salt, _DefinedValues.saltSize)))
				throw new Asn1F.AsnContentException("salt out of bounds.");
			this.iterationCount = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PBEParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PBEParameter();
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
				if (!(Asn1.Construct.CheckSize(this.salt, _DefinedValues.saltSize)))
					throw new Asn1F.AsnContentException("salt out of bounds.");
				WriteOctetString(Writer, this.salt);
				WriteInteger(Writer, this.iterationCount);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PBEParameter _Typed)) return false;
			if (this.GetType() == typeof(PBEParameter) && Object.GetType() != typeof(PBEParameter)) return Object.Equals(this);
			if (!AreEqual(this.salt, _Typed.salt)) return false;
			if (!AreEqual(this.iterationCount, _Typed.iterationCount)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.salt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iterationCount);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.5.1":
				case "1.2.840.113549.1.5.4":
				case "1.2.840.113549.1.5.3":
				case "1.2.840.113549.1.5.6":
				case "1.2.840.113549.1.5.10":
				case "1.2.840.113549.1.5.11":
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

	public partial class unnamed15 : TYPE_IDENTIFIER
	{
		public unnamed15()
		{
			this.Type = new PBES2_params();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_PBES2;
		}

		public new static unnamed15 Create(Asn1F.AsnReader Reader)
		{
			unnamed15 _Result = new unnamed15();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed15 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed15();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PBES2_params : ALGORITHM_IDENTIFIER_Type
	{
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier keyDerivationFunc;
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier encryptionScheme;

		public static PBES2_params Create(Asn1F.AsnReader Reader)
		{
			PBES2_params _Result = new PBES2_params();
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
			this.keyDerivationFunc = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
			this.encryptionScheme = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PBES2_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PBES2_params();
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
				this.keyDerivationFunc.Write(Writer);
				this.encryptionScheme.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PBES2_params _Typed)) return false;
			if (this.GetType() == typeof(PBES2_params) && Object.GetType() != typeof(PBES2_params)) return Object.Equals(this);
			if (!AreEqual(this.keyDerivationFunc, _Typed.keyDerivationFunc)) return false;
			if (!AreEqual(this.encryptionScheme, _Typed.encryptionScheme)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyDerivationFunc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptionScheme);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.5.13":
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

	public partial class unnamed16 : TYPE_IDENTIFIER
	{
		public unnamed16()
		{
			this.Type = new PBKDF2_params();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_PBKDF2;
		}

		public new static unnamed16 Create(Asn1F.AsnReader Reader)
		{
			unnamed16 _Result = new unnamed16();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed16 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed16();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed17 : TYPE_IDENTIFIER
	{
		public unnamed17()
		{
			this.Type = new PBMAC1_params();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_PBMAC1;
		}

		public new static unnamed17 Create(Asn1F.AsnReader Reader)
		{
			unnamed17 _Result = new unnamed17();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed17 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed17();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PBMAC1_params : ALGORITHM_IDENTIFIER_Type
	{
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier keyDerivationFunc;
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier messageAuthScheme;

		public static PBMAC1_params Create(Asn1F.AsnReader Reader)
		{
			PBMAC1_params _Result = new PBMAC1_params();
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
			this.keyDerivationFunc = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
			this.messageAuthScheme = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PBMAC1_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PBMAC1_params();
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
				this.keyDerivationFunc.Write(Writer);
				this.messageAuthScheme.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PBMAC1_params _Typed)) return false;
			if (this.GetType() == typeof(PBMAC1_params) && Object.GetType() != typeof(PBMAC1_params)) return Object.Equals(this);
			if (!AreEqual(this.keyDerivationFunc, _Typed.keyDerivationFunc)) return false;
			if (!AreEqual(this.messageAuthScheme, _Typed.messageAuthScheme)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyDerivationFunc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.messageAuthScheme);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.5.14":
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

	public partial class unnamed18 : TYPE_IDENTIFIER
	{
		public unnamed18()
		{
			this.Type = new PBKDF2_params();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_PBKDF2;
		}

		public new static unnamed18 Create(Asn1F.AsnReader Reader)
		{
			unnamed18 _Result = new unnamed18();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed18 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed18();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed19 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
		{
			public object Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.2.7":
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

		public unnamed19()
		{
			this.Type = default(object);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA1;
		}

		public new static unnamed19 Create(Asn1F.AsnReader Reader)
		{
			unnamed19 _Result = new unnamed19();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed19 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed19();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed20 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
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
					case "1.3.14.3.2.7":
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

		public unnamed20()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.desCBC;
		}

		public new static unnamed20 Create(Asn1F.AsnReader Reader)
		{
			unnamed20 _Result = new unnamed20();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed20 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed20();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed21 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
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
					case "1.2.840.113549.3.7":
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

		public unnamed21()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.des_EDE3_CBC;
		}

		public new static unnamed21 Create(Asn1F.AsnReader Reader)
		{
			unnamed21 _Result = new unnamed21();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed21 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed21();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed22 : TYPE_IDENTIFIER
	{
		public unnamed22()
		{
			this.Type = new RC2_CBC_Parameter();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.rc2CBC;
		}

		public new static unnamed22 Create(Asn1F.AsnReader Reader)
		{
			unnamed22 _Result = new unnamed22();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed22 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed22();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed23 : TYPE_IDENTIFIER
	{
		public unnamed23()
		{
			this.Type = new RC5_CBC_Parameters();
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.rc5_CBC_PAD;
		}

		public new static unnamed23 Create(Asn1F.AsnReader Reader)
		{
			unnamed23 _Result = new unnamed23();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed23 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed23();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed24 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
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
					case "2.16.840.1.101.3.4.1.2":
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

		public unnamed24()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.aes128_CBC_PAD;
		}

		public new static unnamed24 Create(Asn1F.AsnReader Reader)
		{
			unnamed24 _Result = new unnamed24();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed24 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed24();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed25 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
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
					case "2.16.840.1.101.3.4.1.22":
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

		public unnamed25()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.aes192_CBC_PAD;
		}

		public new static unnamed25 Create(Asn1F.AsnReader Reader)
		{
			unnamed25 _Result = new unnamed25();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed25 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed25();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed26 : TYPE_IDENTIFIER
	{
		public partial class TypeValue : ALGORITHM_IDENTIFIER_Type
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
					case "2.16.840.1.101.3.4.1.42":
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

		public unnamed26()
		{
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.PKCS5v2_1._DefinedValues.aes256_CBC_PAD;
		}

		public new static unnamed26 Create(Asn1F.AsnReader Reader)
		{
			unnamed26 _Result = new unnamed26();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed26 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed26();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RC2_CBC_Parameter : ALGORITHM_IDENTIFIER_Type
	{
		public System.Numerics.BigInteger? rc2ParameterVersion;
		public byte[] iv;

		public static RC2_CBC_Parameter Create(Asn1F.AsnReader Reader)
		{
			RC2_CBC_Parameter _Result = new RC2_CBC_Parameter();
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
			TryReadInteger(Reader, this.rc2ParameterVersion, out this.rc2ParameterVersion);
			this.iv = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.iv, _DefinedValues.ivSize)))
				throw new Asn1F.AsnContentException("iv out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RC2_CBC_Parameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RC2_CBC_Parameter();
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
				if (this.rc2ParameterVersion.HasValue)
					WriteInteger(Writer, this.rc2ParameterVersion.Value);
				if (!(Asn1.Construct.CheckSize(this.iv, _DefinedValues.ivSize)))
					throw new Asn1F.AsnContentException("iv out of bounds.");
				WriteOctetString(Writer, this.iv);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RC2_CBC_Parameter _Typed)) return false;
			if (this.GetType() == typeof(RC2_CBC_Parameter) && Object.GetType() != typeof(RC2_CBC_Parameter)) return Object.Equals(this);
			if (!AreEqual(this.rc2ParameterVersion, _Typed.rc2ParameterVersion)) return false;
			if (!AreEqual(this.iv, _Typed.iv)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rc2ParameterVersion);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iv);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.3.2":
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

	public partial class RC5_CBC_Parameters : ALGORITHM_IDENTIFIER_Type
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			v1_0 = 16
		}

		public versionEnum version;
		public System.Numerics.BigInteger rounds;
		public System.Numerics.BigInteger blockSizeInBits;
		public byte[] iv;

		public static RC5_CBC_Parameters Create(Asn1F.AsnReader Reader)
		{
			RC5_CBC_Parameters _Result = new RC5_CBC_Parameters();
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
			this.rounds = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.rounds, _DefinedValues.roundsInSet)))
				throw new Asn1F.AsnContentException("rounds out of bounds.");
			this.blockSizeInBits = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.blockSizeInBits, _DefinedValues.blockSizeInBitsInSet)))
				throw new Asn1F.AsnContentException("blockSizeInBits out of bounds.");
			TryReadOctetString(Reader, this.iv, out this.iv);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RC5_CBC_Parameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RC5_CBC_Parameters();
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
				if (!(Asn1.Construct.CheckInSet(this.rounds, _DefinedValues.roundsInSet)))
					throw new Asn1F.AsnContentException("rounds out of bounds.");
				WriteInteger(Writer, this.rounds);
				if (!(Asn1.Construct.CheckInSet(this.blockSizeInBits, _DefinedValues.blockSizeInBitsInSet)))
					throw new Asn1F.AsnContentException("blockSizeInBits out of bounds.");
				WriteInteger(Writer, this.blockSizeInBits);
				if (!(this.iv is null))
					WriteOctetString(Writer, this.iv);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RC5_CBC_Parameters _Typed)) return false;
			if (this.GetType() == typeof(RC5_CBC_Parameters) && Object.GetType() != typeof(RC5_CBC_Parameters)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.rounds, _Typed.rounds)) return false;
			if (!AreEqual(this.blockSizeInBits, _Typed.blockSizeInBits)) return false;
			if (!AreEqual(this.iv, _Typed.iv)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rounds);
			_Result ^= _Result << 5 ^ CalcHashCode(this.blockSizeInBits);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iv);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.3.9":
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
