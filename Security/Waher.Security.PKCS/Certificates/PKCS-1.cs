using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-1.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_1
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId pkcs_1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1);
		public static readonly Asn1.ObjectId rsaEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 1);
		public static readonly Asn1.ObjectId id_RSAES_OAEP = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 7);
		public static readonly Asn1.ObjectId id_pSpecified = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 9);
		public static readonly Asn1.ObjectId id_RSASSA_PSS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 10);
		public static readonly Asn1.ObjectId md2WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 2);
		public static readonly Asn1.ObjectId md5WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 4);
		public static readonly Asn1.ObjectId sha1WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 5);
		public static readonly Asn1.ObjectId sha224WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 14);
		public static readonly Asn1.ObjectId sha256WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 11);
		public static readonly Asn1.ObjectId sha384WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 12);
		public static readonly Asn1.ObjectId sha512WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 13);
		public static readonly Asn1.ObjectId sha512_224WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 15);
		public static readonly Asn1.ObjectId sha512_256WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 16);
		public static readonly Asn1.ObjectId id_sha1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 14 /* oiw */, 3 /* secsig */, 2 /* algorithms */, 26);
		public static readonly Asn1.ObjectId id_md2 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 2 /* digestAlgorithm */, 2);
		public static readonly Asn1.ObjectId id_md5 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 2 /* digestAlgorithm */, 5);
		public static readonly Asn1.ObjectId id_mgf1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pkcs_1, 8);
		public static readonly Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier sha1 = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_sha1, _rawparameters = Asn1.Construct.EncodeAny(System.DBNull.Value) };
		public static readonly Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier mgf1SHA1 = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_mgf1, parameters = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1 };
		public static readonly Asn1.Construct.ISet emptyStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly byte[] emptyString = new byte[] {  };
		public static readonly Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier pSpecifiedEmpty = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_pSpecified, _rawparameters = Asn1.Construct.EncodeAny(Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.emptyString) };
		public static readonly Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier rSAES_OAEP_Default_Identifier = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_RSAES_OAEP, parameters = new RSAES_OAEP_params() { hashAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1, maskGenAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.mgf1SHA1, pSourceAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pSpecifiedEmpty } };
		public static readonly Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier rSASSA_PSS_Default_Identifier = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier() { algorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_RSASSA_PSS, parameters = new RSASSA_PSS_params() { hashAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1, maskGenAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.mgf1SHA1, saltLength = 20, trailerField = TrailerField.trailerFieldBC } };
		public static Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[] OAEP_PSSDigestAlgorithms = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[]
		{
			new unnamed1(),
			new unnamed2(),
			new unnamed3(),
			new unnamed4(),
			new unnamed5(),
			new unnamed6(),
			new unnamed7()
		};
		public static Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[] PKCS1_v1_5DigestAlgorithms = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[]
		{
			new unnamed8(),
			new unnamed9(),
			new unnamed10(),
			new unnamed11(),
			new unnamed12(),
			new unnamed13(),
			new unnamed14(),
			new unnamed15(),
			new unnamed16()
		};
		public static Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[] PKCS1MGFAlgorithms = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[]
		{
			new unnamed17()
		};
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[] PKCS1PSourceAlgorithms = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[]
		{
			new unnamed18()
		};
		public static Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[] PKCS1Algorithms = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER[]
		{
			new unnamed19(),
			new unnamed20(),
			new unnamed21(),
			new unnamed22(),
			new unnamed23(),
			new unnamed24(),
			new unnamed25(),
			new unnamed26(),
			new unnamed27(),
			new unnamed28(),
			new unnamed29(),
			new unnamed18(),
			new unnamed30()
		};
		public static readonly Asn1.Construct.ISet otherPrimeInfosSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class ALGORITHM_IDENTIFIER : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Type;

		public ALGORITHM_IDENTIFIER()
		{
		}

		public static Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER _Result = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Type, out this.Type);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Type is null))
					WriteAnyExplicit(Writer, 1, this.Type);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ALGORITHM_IDENTIFIER _Typed)) return false;
			if (this.GetType() == typeof(ALGORITHM_IDENTIFIER) && Object.GetType() != typeof(ALGORITHM_IDENTIFIER)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			return _Result;
		}
	}

	public interface IALGORITHM_IDENTIFIER_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ALGORITHM_IDENTIFIER_Type : Asn1.IdentifiableType, IALGORITHM_IDENTIFIER_Type
	{
	}

	public partial class AlgorithmIdentifier : ALGORITHM_IDENTIFIER_Type
	{
		public Asn1.ObjectId algorithm;
		public IALGORITHM_IDENTIFIER_Type parameters;
		public byte[] _rawparameters;

		public static Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier _Result = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.1.8":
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

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.3.14.3.2.26":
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

		public unnamed1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_sha1;
			this.Type = default(object);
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

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.4":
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
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha224;
			this.Type = default(object);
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

	public partial class unnamed3 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.1":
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
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha256;
			this.Type = default(object);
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

	public partial class unnamed4 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.2":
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
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha384;
			this.Type = default(object);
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

	public partial class unnamed5 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.3":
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
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512;
			this.Type = default(object);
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

	public partial class unnamed6 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.5":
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
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512_224;
			this.Type = default(object);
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

	public partial class unnamed7 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.6":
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
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512_256;
			this.Type = default(object);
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

	public partial class unnamed8 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.2.2":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_md2;
			this.Type = default(object);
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

	public partial class unnamed9 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.2.5":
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

		public unnamed9()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_md5;
			this.Type = default(object);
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

	public partial class unnamed10 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.3.14.3.2.26":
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

		public unnamed10()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_sha1;
			this.Type = default(object);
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

	public partial class unnamed11 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.4":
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

		public unnamed11()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha224;
			this.Type = default(object);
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

	public partial class unnamed12 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.1":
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

		public unnamed12()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha256;
			this.Type = default(object);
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

	public partial class unnamed13 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.2":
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

		public unnamed13()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha384;
			this.Type = default(object);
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

	public partial class unnamed14 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.3":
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

		public unnamed14()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512;
			this.Type = default(object);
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

	public partial class unnamed15 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.5":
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

		public unnamed15()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512_224;
			this.Type = default(object);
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

	public partial class unnamed16 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "2.16.840.1.101.3.4.2.6":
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

		public unnamed16()
		{
			this.id = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha512_256;
			this.Type = default(object);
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

	public partial class unnamed17 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
	{
		public unnamed17()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_mgf1;
			this.Type = new Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier();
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

	public partial class unnamed18 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
	{
		public unnamed18()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_pSpecified;
			this.Type = default(byte[]);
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

	public partial class EncodingParametersValue : ALGORITHM_IDENTIFIER_Type
	{
		public byte[] Value;

		public static EncodingParametersValue Create(Asn1F.AsnReader Reader)
		{
			EncodingParametersValue _Result = new EncodingParametersValue();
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
			if (!(Object is EncodingParametersValue _Typed)) return false;
			if (this.GetType() == typeof(EncodingParametersValue) && Object.GetType() != typeof(EncodingParametersValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.1.9":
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

	public partial class unnamed19 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.1":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.rsaEncryption;
			this.Type = default(object);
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

	public partial class unnamed20 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.2":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.md2WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed21 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.4":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.md5WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed22 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.5":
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

		public unnamed22()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed23 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.14":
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

		public unnamed23()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha224WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed24 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.11":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha256WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed25 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.12":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha384WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed26 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.13":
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
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha512WithRSAEncryption;
			this.Type = default(object);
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

	public partial class unnamed27 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.15":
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

		public unnamed27()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha512_224WithRSAEncryption;
			this.Type = default(object);
		}

		public new static unnamed27 Create(Asn1F.AsnReader Reader)
		{
			unnamed27 _Result = new unnamed27();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed27 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed27();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed28 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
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
					case "1.2.840.113549.1.1.16":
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

		public unnamed28()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha512_256WithRSAEncryption;
			this.Type = default(object);
		}

		public new static unnamed28 Create(Asn1F.AsnReader Reader)
		{
			unnamed28 _Result = new unnamed28();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed28 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed28();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed29 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
	{
		public unnamed29()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_RSAES_OAEP;
			this.Type = new RSAES_OAEP_params();
		}

		public new static unnamed29 Create(Asn1F.AsnReader Reader)
		{
			unnamed29 _Result = new unnamed29();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed29 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed29();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed30 : Waher.Security.PKCS.Certificates.PKCS_1.ALGORITHM_IDENTIFIER
	{
		public unnamed30()
		{
			this.id = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.id_RSASSA_PSS;
			this.Type = new RSASSA_PSS_params();
		}

		public new static unnamed30 Create(Asn1F.AsnReader Reader)
		{
			unnamed30 _Result = new unnamed30();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed30 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed30();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RSAPublicKey : Asn1.Construct
	{
		public System.Numerics.BigInteger modulus;
		public System.Numerics.BigInteger publicExponent;

		public static RSAPublicKey Create(Asn1F.AsnReader Reader)
		{
			RSAPublicKey _Result = new RSAPublicKey();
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
			this.modulus = ReadInteger(Reader);
			this.publicExponent = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RSAPublicKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RSAPublicKey();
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
				WriteInteger(Writer, this.modulus);
				WriteInteger(Writer, this.publicExponent);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSAPublicKey _Typed)) return false;
			if (this.GetType() == typeof(RSAPublicKey) && Object.GetType() != typeof(RSAPublicKey)) return Object.Equals(this);
			if (!AreEqual(this.modulus, _Typed.modulus)) return false;
			if (!AreEqual(this.publicExponent, _Typed.publicExponent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.modulus);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicExponent);
			return _Result;
		}
	}

	public partial class RSAPrivateKey : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKCS_1.Version version;
		public System.Numerics.BigInteger modulus;
		public System.Numerics.BigInteger publicExponent;
		public System.Numerics.BigInteger privateExponent;
		public System.Numerics.BigInteger prime1;
		public System.Numerics.BigInteger prime2;
		public System.Numerics.BigInteger exponent1;
		public System.Numerics.BigInteger exponent2;
		public System.Numerics.BigInteger coefficient;
		public OtherPrimeInfo[] otherPrimeInfos;

		public static RSAPrivateKey Create(Asn1F.AsnReader Reader)
		{
			RSAPrivateKey _Result = new RSAPrivateKey();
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
			this.version = ReadEnumeration<Waher.Security.PKCS.Certificates.PKCS_1.Version>(Reader);
			this.modulus = ReadInteger(Reader);
			this.publicExponent = ReadInteger(Reader);
			this.privateExponent = ReadInteger(Reader);
			this.prime1 = ReadInteger(Reader);
			this.prime2 = ReadInteger(Reader);
			this.exponent1 = ReadInteger(Reader);
			this.exponent2 = ReadInteger(Reader);
			this.coefficient = ReadInteger(Reader);
			TryReadSequenceOf<OtherPrimeInfo>(Reader, (Asn1F.AsnReader _Reader1, out OtherPrimeInfo _Item1) => OtherPrimeInfo.TryCreate(_Reader1, out _Item1), this.otherPrimeInfos, out this.otherPrimeInfos);
			if (!(this.otherPrimeInfos is null))
			{
				if (!(Asn1.Construct.CheckSize(this.otherPrimeInfos, _DefinedValues.otherPrimeInfosSize)))
					throw new Asn1F.AsnContentException("otherPrimeInfos out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RSAPrivateKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RSAPrivateKey();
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
				WriteInteger(Writer, (long)this.version);
				WriteInteger(Writer, this.modulus);
				WriteInteger(Writer, this.publicExponent);
				WriteInteger(Writer, this.privateExponent);
				WriteInteger(Writer, this.prime1);
				WriteInteger(Writer, this.prime2);
				WriteInteger(Writer, this.exponent1);
				WriteInteger(Writer, this.exponent2);
				WriteInteger(Writer, this.coefficient);
				if (!(this.otherPrimeInfos is null))
				{
					if (!(Asn1.Construct.CheckSize(this.otherPrimeInfos, _DefinedValues.otherPrimeInfosSize)))
						throw new Asn1F.AsnContentException("otherPrimeInfos out of bounds.");
				}
				if (!(this.otherPrimeInfos is null))
					WriteArray(Writer, this.otherPrimeInfos, (Asn1F.AsnWriter _Writer1, OtherPrimeInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSAPrivateKey _Typed)) return false;
			if (this.GetType() == typeof(RSAPrivateKey) && Object.GetType() != typeof(RSAPrivateKey)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.modulus, _Typed.modulus)) return false;
			if (!AreEqual(this.publicExponent, _Typed.publicExponent)) return false;
			if (!AreEqual(this.privateExponent, _Typed.privateExponent)) return false;
			if (!AreEqual(this.prime1, _Typed.prime1)) return false;
			if (!AreEqual(this.prime2, _Typed.prime2)) return false;
			if (!AreEqual(this.exponent1, _Typed.exponent1)) return false;
			if (!AreEqual(this.exponent2, _Typed.exponent2)) return false;
			if (!AreEqual(this.coefficient, _Typed.coefficient)) return false;
			if (!AreEqual(this.otherPrimeInfos, _Typed.otherPrimeInfos)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modulus);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicExponent);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateExponent);
			_Result ^= _Result << 5 ^ CalcHashCode(this.prime1);
			_Result ^= _Result << 5 ^ CalcHashCode(this.prime2);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exponent1);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exponent2);
			_Result ^= _Result << 5 ^ CalcHashCode(this.coefficient);
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherPrimeInfos);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Version : long
	{
		two_prime = 0,
		multi = 1
	}

	public partial class OtherPrimeInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger prime;
		public System.Numerics.BigInteger exponent;
		public System.Numerics.BigInteger coefficient;

		public static OtherPrimeInfo Create(Asn1F.AsnReader Reader)
		{
			OtherPrimeInfo _Result = new OtherPrimeInfo();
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
			this.prime = ReadInteger(Reader);
			this.exponent = ReadInteger(Reader);
			this.coefficient = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OtherPrimeInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OtherPrimeInfo();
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
				WriteInteger(Writer, this.prime);
				WriteInteger(Writer, this.exponent);
				WriteInteger(Writer, this.coefficient);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OtherPrimeInfo _Typed)) return false;
			if (this.GetType() == typeof(OtherPrimeInfo) && Object.GetType() != typeof(OtherPrimeInfo)) return Object.Equals(this);
			if (!AreEqual(this.prime, _Typed.prime)) return false;
			if (!AreEqual(this.exponent, _Typed.exponent)) return false;
			if (!AreEqual(this.coefficient, _Typed.coefficient)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.prime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exponent);
			_Result ^= _Result << 5 ^ CalcHashCode(this.coefficient);
			return _Result;
		}
	}

	public partial class RSAES_OAEP_params : ALGORITHM_IDENTIFIER_Type
	{
		public Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier hashAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1;
		public Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier maskGenAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.mgf1SHA1;
		public Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier pSourceAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pSpecifiedEmpty;

		public static RSAES_OAEP_params Create(Asn1F.AsnReader Reader)
		{
			RSAES_OAEP_params _Result = new RSAES_OAEP_params();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier>(Reader, 0, this.hashAlgorithm, out this.hashAlgorithm);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier>(Reader, 1, this.maskGenAlgorithm, out this.maskGenAlgorithm);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier>(Reader, 2, this.pSourceAlgorithm, out this.pSourceAlgorithm);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RSAES_OAEP_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RSAES_OAEP_params();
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
				if (!(this.hashAlgorithm is null) && !AreEqual(this.hashAlgorithm, Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1))
					WriteConstructExplicit(Writer, 0, this.hashAlgorithm);
				if (!(this.maskGenAlgorithm is null) && !AreEqual(this.maskGenAlgorithm, Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.mgf1SHA1))
					WriteConstructExplicit(Writer, 1, this.maskGenAlgorithm);
				if (!(this.pSourceAlgorithm is null) && !AreEqual(this.pSourceAlgorithm, Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.pSpecifiedEmpty))
					WriteConstructExplicit(Writer, 2, this.pSourceAlgorithm);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSAES_OAEP_params _Typed)) return false;
			if (this.GetType() == typeof(RSAES_OAEP_params) && Object.GetType() != typeof(RSAES_OAEP_params)) return Object.Equals(this);
			if (!AreEqual(this.hashAlgorithm, _Typed.hashAlgorithm)) return false;
			if (!AreEqual(this.maskGenAlgorithm, _Typed.maskGenAlgorithm)) return false;
			if (!AreEqual(this.pSourceAlgorithm, _Typed.pSourceAlgorithm)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hashAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maskGenAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pSourceAlgorithm);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.1.7":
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

	public partial class RSASSA_PSS_params : ALGORITHM_IDENTIFIER_Type
	{
		public Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier hashAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1;
		public Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier maskGenAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.mgf1SHA1;
		public System.Numerics.BigInteger? saltLength = 20;
		public TrailerField? trailerField = TrailerField.trailerFieldBC;

		public static RSASSA_PSS_params Create(Asn1F.AsnReader Reader)
		{
			RSASSA_PSS_params _Result = new RSASSA_PSS_params();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier>(Reader, 0, this.hashAlgorithm, out this.hashAlgorithm);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier>(Reader, 1, this.maskGenAlgorithm, out this.maskGenAlgorithm);
			TryReadIntegerExplicit(Reader, 2, this.saltLength, out this.saltLength);
			TryReadEnumerationExplicit<TrailerField>(Reader, 3, this.trailerField, out this.trailerField);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RSASSA_PSS_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RSASSA_PSS_params();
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
				if (!(this.hashAlgorithm is null) && !AreEqual(this.hashAlgorithm, Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.sha1))
					WriteConstructExplicit(Writer, 0, this.hashAlgorithm);
				if (!(this.maskGenAlgorithm is null) && !AreEqual(this.maskGenAlgorithm, Waher.Security.PKCS.Certificates.PKCS_1._DefinedValues.mgf1SHA1))
					WriteConstructExplicit(Writer, 1, this.maskGenAlgorithm);
				if (this.saltLength.HasValue && !this.saltLength.Value.Equals(20))
					WriteIntegerExplicit(Writer, 2, this.saltLength.Value);
				if (this.trailerField.HasValue && !this.trailerField.Value.Equals(TrailerField.trailerFieldBC))
					WriteIntegerExplicit(Writer, 3, (long)this.trailerField.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSASSA_PSS_params _Typed)) return false;
			if (this.GetType() == typeof(RSASSA_PSS_params) && Object.GetType() != typeof(RSASSA_PSS_params)) return Object.Equals(this);
			if (!AreEqual(this.hashAlgorithm, _Typed.hashAlgorithm)) return false;
			if (!AreEqual(this.maskGenAlgorithm, _Typed.maskGenAlgorithm)) return false;
			if (!AreEqual(this.saltLength, _Typed.saltLength)) return false;
			if (!AreEqual(this.trailerField, _Typed.trailerField)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hashAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maskGenAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.saltLength);
			_Result ^= _Result << 5 ^ CalcHashCode(this.trailerField);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.1.10":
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

	[Asn1.Extensible]
	public enum TrailerField : long
	{
		trailerFieldBC = 1
	}

	public partial class DigestInfo : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier digestAlgorithm;
		public byte[] digest;

		public static Waher.Security.PKCS.Certificates.PKCS_1.DigestInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_1.DigestInfo _Result = new Waher.Security.PKCS.Certificates.PKCS_1.DigestInfo();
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
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.PKCS_1.AlgorithmIdentifier.Create(Reader);
			this.digest = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_1.DigestInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_1.DigestInfo();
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
				this.digestAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.digest);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DigestInfo _Typed)) return false;
			if (this.GetType() == typeof(DigestInfo) && Object.GetType() != typeof(DigestInfo)) return Object.Equals(this);
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.digest, _Typed.digest)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digest);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
