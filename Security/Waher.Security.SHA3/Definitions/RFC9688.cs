using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKIXAlgs_2009;
using Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.SHA3\Definitions\Asn1\RFC9688.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.SHA3.Definitions.SHA3_OIDs_2023
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId nistAlgorithm = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4);
		public static readonly Asn1.ObjectId hashAlgs = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.nistAlgorithm, 2);
		public static readonly Asn1.ObjectId sigAlgs = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.nistAlgorithm, 3);
		public static readonly Asn1.ObjectId x9_44 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 133 /* tc68 */, 16 /* country */, 840 /* x9 */, 9 /* x9Standards */, 44 /* Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.x9_44 */);
		public static readonly Asn1.ObjectId x9_44_components = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.x9_44, 1 /* components */);
		public static readonly Asn1.ObjectId id_alg = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs_9 */, 16 /* smime */, 3);
		public static readonly Asn1.ObjectId id_sha3_224 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 7);
		public static readonly Asn1.ObjectId id_sha3_256 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 8);
		public static readonly Asn1.ObjectId id_sha3_384 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 9);
		public static readonly Asn1.ObjectId id_sha3_512 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 10);
		public static readonly Asn1.ObjectId id_rsassa_pkcs1_v1_5_with_sha3_224 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 13);
		public static readonly Asn1.ObjectId id_rsassa_pkcs1_v1_5_with_sha3_256 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 14);
		public static readonly Asn1.ObjectId id_rsassa_pkcs1_v1_5_with_sha3_384 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 15);
		public static readonly Asn1.ObjectId id_rsassa_pkcs1_v1_5_with_sha3_512 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 16);
		public static readonly Asn1.ObjectId id_ecdsa_with_sha3_224 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 9);
		public static readonly Asn1.ObjectId id_ecdsa_with_sha3_256 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 10);
		public static readonly Asn1.ObjectId id_ecdsa_with_sha3_384 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 11);
		public static readonly Asn1.ObjectId id_ecdsa_with_sha3_512 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.sigAlgs, 12);
		public static readonly Asn1.ObjectId id_hmacWithSHA3_224 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 13);
		public static readonly Asn1.ObjectId id_hmacWithSHA3_256 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 14);
		public static readonly Asn1.ObjectId id_hmacWithSHA3_384 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 15);
		public static readonly Asn1.ObjectId id_hmacWithSHA3_512 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 16);
		public static readonly Asn1.ObjectId id_alg_hkdf_with_sha3_224 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg, 32);
		public static readonly Asn1.ObjectId id_alg_hkdf_with_sha3_256 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg, 33);
		public static readonly Asn1.ObjectId id_alg_hkdf_with_sha3_384 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg, 34);
		public static readonly Asn1.ObjectId id_alg_hkdf_with_sha3_512 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg, 35);
		public static readonly Asn1.ObjectId id_kmac128 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 21);
		public static readonly Asn1.ObjectId id_kmac256 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.hashAlgs, 22);
		public static readonly Asn1.ObjectId id_kdf_kdf2 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.x9_44_components, 1 /* kdf2 */);
		public static readonly Asn1.ObjectId id_kdf_kdf3 = new Asn1.ObjectId(Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.x9_44_components, 2 /* kdf3 */);
		public static DIGEST_ALGORITHM[] HashAlgorithms = new DIGEST_ALGORITHM[]
		{
			new mda_sha3_224(),
			new mda_sha3_256(),
			new mda_sha3_384(),
			new mda_sha3_512()
		};
		public static SIGNATURE_ALGORITHM[] SignatureAlgs = new SIGNATURE_ALGORITHM[]
		{
			new sa_rsaWithSHA3_224(),
			new sa_rsaWithSHA3_256(),
			new sa_rsaWithSHA3_384(),
			new sa_rsaWithSHA3_512(),
			new sa_ecdsaWithSHA3_224(),
			new sa_ecdsaWithSHA3_256(),
			new sa_ecdsaWithSHA3_384(),
			new sa_ecdsaWithSHA3_512()
		};
		public static MAC_ALGORITHM[] MACAlgorithms = new MAC_ALGORITHM[]
		{
			new maca_hmacWithSHA3_224(),
			new maca_hmacWithSHA3_256(),
			new maca_hmacWithSHA3_384(),
			new maca_hmacWithSHA3_512()
		};
		public static DIGEST_ALGORITHM[] KDF2_HashFunctions = new DIGEST_ALGORITHM[]
		{
			new mda_sha1(),
			new mda_sha224(),
			new mda_sha256(),
			new mda_sha384(),
			new mda_sha512(),
			new mda_sha3_224(),
			new mda_sha3_256(),
			new mda_sha3_384(),
			new mda_sha3_512()
		};
		public static DIGEST_ALGORITHM[] KDF3_HashFunctions = new DIGEST_ALGORITHM[]
		{
			new mda_sha1(),
			new mda_sha224(),
			new mda_sha256(),
			new mda_sha384(),
			new mda_sha512(),
			new mda_sha3_224(),
			new mda_sha3_256(),
			new mda_sha3_384(),
			new mda_sha3_512()
		};
		public static DIGEST_ALGORITHM[] X9_HashFunctions = new DIGEST_ALGORITHM[]
		{
			new mda_sha1(),
			new mda_sha224(),
			new mda_sha256(),
			new mda_sha384(),
			new mda_sha512(),
			new mda_sha3_224(),
			new mda_sha3_256(),
			new mda_sha3_384(),
			new mda_sha3_512()
		};
		public static KEY_DERIVATION[] KeyDevAlgs = new KEY_DERIVATION[]
		{
			new kda_hkdf_with_sha3_224(),
			new kda_hkdf_with_sha3_256(),
			new kda_hkdf_with_sha3_384(),
			new kda_hkdf_with_sha3_512(),
			new kda_kmac128(),
			new kda_kmac256(),
			new kda_kdf2(),
			new kda_kdf3()
		};
	}

	public partial class mda_sha3_224 : DIGEST_ALGORITHM
	{
		public mda_sha3_224()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_sha3_224;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static mda_sha3_224 Create(Asn1F.AsnReader Reader)
		{
			mda_sha3_224 _Result = new mda_sha3_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha3_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha3_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha3_256 : DIGEST_ALGORITHM
	{
		public mda_sha3_256()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_sha3_256;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static mda_sha3_256 Create(Asn1F.AsnReader Reader)
		{
			mda_sha3_256 _Result = new mda_sha3_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha3_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha3_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha3_384 : DIGEST_ALGORITHM
	{
		public mda_sha3_384()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_sha3_384;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static mda_sha3_384 Create(Asn1F.AsnReader Reader)
		{
			mda_sha3_384 _Result = new mda_sha3_384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha3_384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha3_384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha3_512 : DIGEST_ALGORITHM
	{
		public mda_sha3_512()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_sha3_512;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static mda_sha3_512 Create(Asn1F.AsnReader Reader)
		{
			mda_sha3_512 _Result = new mda_sha3_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha3_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha3_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class HashAlgorithm : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IDIGEST_ALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static HashAlgorithm Create(Asn1F.AsnReader Reader)
		{
			HashAlgorithm _Result = new HashAlgorithm();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IDIGEST_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out HashAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new HashAlgorithm();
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
			if (!(Object is HashAlgorithm _Typed)) return false;
			if (this.GetType() == typeof(HashAlgorithm) && Object.GetType() != typeof(HashAlgorithm)) return Object.Equals(this);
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

	public partial class sa_rsaWithSHA3_224 : SIGNATURE_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Params
		{
			public object Value;

			public static ParamsValue Create(Asn1F.AsnReader Reader)
			{
				ParamsValue _Result = new ParamsValue();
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
				if (!(Object is ParamsValue)) return false;
				if (this.GetType() == typeof(ParamsValue) && Object.GetType() != typeof(ParamsValue)) return Object.Equals(this);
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
					case "2.16.840.1.101.3.4.3.13":   // sa-rsaWithSHA3-224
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

		public sa_rsaWithSHA3_224()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_224;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_224() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed1();
		}

		public new static sa_rsaWithSHA3_224 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithSHA3_224 _Result = new sa_rsaWithSHA3_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithSHA3_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithSHA3_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_224;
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

	public partial class sa_rsaWithSHA3_256 : SIGNATURE_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Params
		{
			public object Value;

			public static ParamsValue Create(Asn1F.AsnReader Reader)
			{
				ParamsValue _Result = new ParamsValue();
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
				if (!(Object is ParamsValue)) return false;
				if (this.GetType() == typeof(ParamsValue) && Object.GetType() != typeof(ParamsValue)) return Object.Equals(this);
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
					case "2.16.840.1.101.3.4.3.14":   // sa-rsaWithSHA3-256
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

		public sa_rsaWithSHA3_256()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_256;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_256() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed2();
		}

		public new static sa_rsaWithSHA3_256 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithSHA3_256 _Result = new sa_rsaWithSHA3_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithSHA3_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithSHA3_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed2()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_256;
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

	public partial class sa_rsaWithSHA3_384 : SIGNATURE_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Params
		{
			public object Value;

			public static ParamsValue Create(Asn1F.AsnReader Reader)
			{
				ParamsValue _Result = new ParamsValue();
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
				if (!(Object is ParamsValue)) return false;
				if (this.GetType() == typeof(ParamsValue) && Object.GetType() != typeof(ParamsValue)) return Object.Equals(this);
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
					case "2.16.840.1.101.3.4.3.15":   // sa-rsaWithSHA3-384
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

		public sa_rsaWithSHA3_384()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_384;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_384() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed3();
		}

		public new static sa_rsaWithSHA3_384 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithSHA3_384 _Result = new sa_rsaWithSHA3_384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithSHA3_384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithSHA3_384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed3 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed3()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_384;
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

	public partial class sa_rsaWithSHA3_512 : SIGNATURE_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Params
		{
			public object Value;

			public static ParamsValue Create(Asn1F.AsnReader Reader)
			{
				ParamsValue _Result = new ParamsValue();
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
				if (!(Object is ParamsValue)) return false;
				if (this.GetType() == typeof(ParamsValue) && Object.GetType() != typeof(ParamsValue)) return Object.Equals(this);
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
					case "2.16.840.1.101.3.4.3.16":   // sa-rsaWithSHA3-512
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

		public sa_rsaWithSHA3_512()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_512;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_512() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed4();
		}

		public new static sa_rsaWithSHA3_512 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithSHA3_512 _Result = new sa_rsaWithSHA3_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithSHA3_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithSHA3_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed4 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed4()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_rsassa_pkcs1_v1_5_with_sha3_512;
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

	public partial class sa_ecdsaWithSHA3_224 : SIGNATURE_ALGORITHM
	{
		public sa_ecdsaWithSHA3_224()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_224;
			this.Value = new ECDSA_Sig_Value();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_224() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed5();
		}

		public new static sa_ecdsaWithSHA3_224 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA3_224 _Result = new sa_ecdsaWithSHA3_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA3_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA3_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed5 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed5()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_224;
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

	public partial class sa_ecdsaWithSHA3_256 : SIGNATURE_ALGORITHM
	{
		public sa_ecdsaWithSHA3_256()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_256;
			this.Value = new ECDSA_Sig_Value();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_256() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed6();
		}

		public new static sa_ecdsaWithSHA3_256 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA3_256 _Result = new sa_ecdsaWithSHA3_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA3_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA3_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed6 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed6()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_256;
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

	public partial class sa_ecdsaWithSHA3_384 : SIGNATURE_ALGORITHM
	{
		public sa_ecdsaWithSHA3_384()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_384;
			this.Value = new ECDSA_Sig_Value();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_384() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed7();
		}

		public new static sa_ecdsaWithSHA3_384 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA3_384 _Result = new sa_ecdsaWithSHA3_384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA3_384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA3_384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed7 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed7()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_384;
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

	public partial class sa_ecdsaWithSHA3_512 : SIGNATURE_ALGORITHM
	{
		public sa_ecdsaWithSHA3_512()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_512;
			this.Value = new ECDSA_Sig_Value();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha3_512() };
			this.PublicKeySet = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed8();
		}

		public new static sa_ecdsaWithSHA3_512 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA3_512 _Result = new sa_ecdsaWithSHA3_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA3_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA3_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed8 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed8()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_ecdsa_with_sha3_512;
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

	public partial class SignatureAlg : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static SignatureAlg Create(Asn1F.AsnReader Reader)
		{
			SignatureAlg _Result = new SignatureAlg();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SignatureAlg _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SignatureAlg();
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
			if (!(Object is SignatureAlg _Typed)) return false;
			if (this.GetType() == typeof(SignatureAlg) && Object.GetType() != typeof(SignatureAlg)) return Object.Equals(this);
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

	public partial class maca_hmacWithSHA3_224 : MAC_ALGORITHM
	{
		public maca_hmacWithSHA3_224()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_224;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyed = true;
			this.smimeCaps = new unnamed9();
		}

		public new static maca_hmacWithSHA3_224 Create(Asn1F.AsnReader Reader)
		{
			maca_hmacWithSHA3_224 _Result = new maca_hmacWithSHA3_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out maca_hmacWithSHA3_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new maca_hmacWithSHA3_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed9 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed9()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_224;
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

	public partial class maca_hmacWithSHA3_256 : MAC_ALGORITHM
	{
		public maca_hmacWithSHA3_256()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_256;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyed = true;
			this.smimeCaps = new unnamed10();
		}

		public new static maca_hmacWithSHA3_256 Create(Asn1F.AsnReader Reader)
		{
			maca_hmacWithSHA3_256 _Result = new maca_hmacWithSHA3_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out maca_hmacWithSHA3_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new maca_hmacWithSHA3_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed10 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed10()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_256;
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

	public partial class maca_hmacWithSHA3_384 : MAC_ALGORITHM
	{
		public maca_hmacWithSHA3_384()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_384;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyed = true;
			this.smimeCaps = new unnamed11();
		}

		public new static maca_hmacWithSHA3_384 Create(Asn1F.AsnReader Reader)
		{
			maca_hmacWithSHA3_384 _Result = new maca_hmacWithSHA3_384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out maca_hmacWithSHA3_384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new maca_hmacWithSHA3_384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed11 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed11()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_384;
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

	public partial class maca_hmacWithSHA3_512 : MAC_ALGORITHM
	{
		public maca_hmacWithSHA3_512()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_512;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyed = true;
			this.smimeCaps = new unnamed12();
		}

		public new static maca_hmacWithSHA3_512 Create(Asn1F.AsnReader Reader)
		{
			maca_hmacWithSHA3_512 _Result = new maca_hmacWithSHA3_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out maca_hmacWithSHA3_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new maca_hmacWithSHA3_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed12 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIME_CAPS
	{
		public unnamed12()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_hmacWithSHA3_512;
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

	public partial class MACAlgorithm : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IMAC_ALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static MACAlgorithm Create(Asn1F.AsnReader Reader)
		{
			MACAlgorithm _Result = new MACAlgorithm();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IMAC_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MACAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MACAlgorithm();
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
			if (!(Object is MACAlgorithm _Typed)) return false;
			if (this.GetType() == typeof(MACAlgorithm) && Object.GetType() != typeof(MACAlgorithm)) return Object.Equals(this);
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

	public partial class kda_hkdf_with_sha3_224 : KEY_DERIVATION
	{
		public kda_hkdf_with_sha3_224()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg_hkdf_with_sha3_224;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static kda_hkdf_with_sha3_224 Create(Asn1F.AsnReader Reader)
		{
			kda_hkdf_with_sha3_224 _Result = new kda_hkdf_with_sha3_224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_hkdf_with_sha3_224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_hkdf_with_sha3_224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_hkdf_with_sha3_256 : KEY_DERIVATION
	{
		public kda_hkdf_with_sha3_256()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg_hkdf_with_sha3_256;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static kda_hkdf_with_sha3_256 Create(Asn1F.AsnReader Reader)
		{
			kda_hkdf_with_sha3_256 _Result = new kda_hkdf_with_sha3_256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_hkdf_with_sha3_256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_hkdf_with_sha3_256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_hkdf_with_sha3_384 : KEY_DERIVATION
	{
		public kda_hkdf_with_sha3_384()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg_hkdf_with_sha3_384;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static kda_hkdf_with_sha3_384 Create(Asn1F.AsnReader Reader)
		{
			kda_hkdf_with_sha3_384 _Result = new kda_hkdf_with_sha3_384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_hkdf_with_sha3_384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_hkdf_with_sha3_384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_hkdf_with_sha3_512 : KEY_DERIVATION
	{
		public kda_hkdf_with_sha3_512()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_alg_hkdf_with_sha3_512;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
		}

		public new static kda_hkdf_with_sha3_512 Create(Asn1F.AsnReader Reader)
		{
			kda_hkdf_with_sha3_512 _Result = new kda_hkdf_with_sha3_512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_hkdf_with_sha3_512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_hkdf_with_sha3_512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_kmac128 : KEY_DERIVATION
	{
		public kda_kmac128()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_kmac128;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.optional;
		}

		public new static kda_kmac128 Create(Asn1F.AsnReader Reader)
		{
			kda_kmac128 _Result = new kda_kmac128();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_kmac128 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_kmac128();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_kmac256 : KEY_DERIVATION
	{
		public kda_kmac256()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_kmac256;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.optional;
		}

		public new static kda_kmac256 Create(Asn1F.AsnReader Reader)
		{
			kda_kmac256 _Result = new kda_kmac256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_kmac256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_kmac256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_kdf2 : KEY_DERIVATION
	{
		public kda_kdf2()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_kdf_kdf2;
			this.Params = new KDF2_HashFunction();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
		}

		public new static kda_kdf2 Create(Asn1F.AsnReader Reader)
		{
			kda_kdf2 _Result = new kda_kdf2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_kdf2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_kdf2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kda_kdf3 : KEY_DERIVATION
	{
		public kda_kdf3()
		{
			this.id = Waher.Security.SHA3.Definitions.SHA3_OIDs_2023._DefinedValues.id_kdf_kdf3;
			this.Params = new KDF3_HashFunction();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
		}

		public new static kda_kdf3 Create(Asn1F.AsnReader Reader)
		{
			kda_kdf3 _Result = new kda_kdf3();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kda_kdf3 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kda_kdf3();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CustomizationValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.KEY_DERIVATION_Params
	{
		public byte[] Value;

		public static CustomizationValue Create(Asn1F.AsnReader Reader)
		{
			CustomizationValue _Result = new CustomizationValue();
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
			if (!(Object is CustomizationValue _Typed)) return false;
			if (this.GetType() == typeof(CustomizationValue) && Object.GetType() != typeof(CustomizationValue)) return Object.Equals(this);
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
				case "2.16.840.1.101.3.4.2.21":   // kda-kmac128
				case "2.16.840.1.101.3.4.2.22":   // kda-kmac256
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

	public partial class KDF2_HashFunction : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.KEY_DERIVATION_Params
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IDIGEST_ALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static KDF2_HashFunction Create(Asn1F.AsnReader Reader)
		{
			KDF2_HashFunction _Result = new KDF2_HashFunction();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IDIGEST_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KDF2_HashFunction _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KDF2_HashFunction();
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
			if (!(Object is KDF2_HashFunction _Typed)) return false;
			if (this.GetType() == typeof(KDF2_HashFunction) && Object.GetType() != typeof(KDF2_HashFunction)) return Object.Equals(this);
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
				case "1.3.133.16.840.9.44.1.1":   // kda-kdf2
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

	public partial class KDF3_HashFunction : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.KEY_DERIVATION_Params
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IDIGEST_ALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static KDF3_HashFunction Create(Asn1F.AsnReader Reader)
		{
			KDF3_HashFunction _Result = new KDF3_HashFunction();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IDIGEST_ALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KDF3_HashFunction _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KDF3_HashFunction();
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
			if (!(Object is KDF3_HashFunction _Typed)) return false;
			if (this.GetType() == typeof(KDF3_HashFunction) && Object.GetType() != typeof(KDF3_HashFunction)) return Object.Equals(this);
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
				case "1.3.133.16.840.9.44.1.2":   // kda-kdf3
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

	public partial class KeyDerivationFunction : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_DERIVATION_Params parameters;
		public byte[] _rawparameters;

		public static KeyDerivationFunction Create(Asn1F.AsnReader Reader)
		{
			KeyDerivationFunction _Result = new KeyDerivationFunction();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_DERIVATION_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KeyDerivationFunction _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KeyDerivationFunction();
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
			if (!(Object is KeyDerivationFunction _Typed)) return false;
			if (this.GetType() == typeof(KeyDerivationFunction) && Object.GetType() != typeof(KeyDerivationFunction)) return Object.Equals(this);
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

	public partial class ECDSA_Sig_ValueIdentified : Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value, Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value
	{

		Waher.Runtime.Inventory.Grade Waher.Runtime.Inventory.IProcessingSupport<Asn1.ObjectId>.Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.16.840.1.101.3.4.3.9":   // sa-ecdsaWithSHA3-224
				case "2.16.840.1.101.3.4.3.10":   // sa-ecdsaWithSHA3-256
				case "2.16.840.1.101.3.4.3.11":   // sa-ecdsaWithSHA3-384
				case "2.16.840.1.101.3.4.3.12":   // sa-ecdsaWithSHA3-512
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		Asn1.IIdentifiableType Asn1.IIdentifiableType.CreateInstance(Asn1F.AsnReader Reader)
		{
			ECDSA_Sig_ValueIdentified _Result = new ECDSA_Sig_ValueIdentified();
			_Result.Read(Reader);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
