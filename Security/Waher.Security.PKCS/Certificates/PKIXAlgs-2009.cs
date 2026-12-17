using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\PKIXAlgs-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIXAlgs_2009
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId rsaEncryption = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1 /* pkcs_1 */, 1);
		public static readonly Asn1.ObjectId id_dsa = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10040 /* x9_57 */, 4 /* x9algorithm */, 1);
		public static readonly Asn1.ObjectId dhpublicnumber = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10046 /* ansi_x942 */, 2 /* number_type */, 1);
		public static readonly Asn1.ObjectId id_keyExchangeAlgorithm = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 2 /* dod */, 1 /* infosec */, 1 /* algorithms */, 22);
		public static readonly Asn1.ObjectId id_ecPublicKey = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 2 /* keyType */, 1);
		public static readonly Asn1.ObjectId id_ecDH = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 1 /* schemes */, 12 /* ecdh */);
		public static readonly Asn1.ObjectId id_ecMQV = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 1 /* schemes */, 13 /* ecmqv */);
		public static readonly Asn1.ObjectId secp192r1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 3 /* curves */, 1 /* prime */, 1);
		public static readonly Asn1.ObjectId sect163k1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 1);
		public static readonly Asn1.ObjectId sect163r2 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 15);
		public static readonly Asn1.ObjectId secp224r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 33);
		public static readonly Asn1.ObjectId sect233k1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 26);
		public static readonly Asn1.ObjectId sect233r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 27);
		public static readonly Asn1.ObjectId secp256r1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 3 /* curves */, 1 /* prime */, 7);
		public static readonly Asn1.ObjectId sect283k1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 16);
		public static readonly Asn1.ObjectId sect283r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 17);
		public static readonly Asn1.ObjectId secp384r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 34);
		public static readonly Asn1.ObjectId sect409k1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 36);
		public static readonly Asn1.ObjectId sect409r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 37);
		public static readonly Asn1.ObjectId secp521r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 35);
		public static readonly Asn1.ObjectId sect571k1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 38);
		public static readonly Asn1.ObjectId sect571r1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 132 /* certicom */, 0 /* curve */, 39);
		public static readonly Asn1.ObjectId md2WithRSAEncryption = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1 /* pkcs_1 */, 2);
		public static readonly Asn1.ObjectId md5WithRSAEncryption = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1 /* pkcs_1 */, 4);
		public static readonly Asn1.ObjectId sha1WithRSAEncryption = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1 /* pkcs_1 */, 5);
		public static readonly Asn1.ObjectId dsa_with_sha1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10040 /* x9_57 */, 4 /* x9algorithm */, 3);
		public static readonly Asn1.ObjectId dsa_with_sha224 = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* algorithms */, 3 /* id_dsa_with_sha2 */, 1);
		public static readonly Asn1.ObjectId dsa_with_sha256 = new Asn1.ObjectId(2 /* joint_iso_ccitt */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* algorithms */, 3 /* id_dsa_with_sha2 */, 2);
		public static readonly Asn1.ObjectId ecdsa_with_SHA1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 4 /* signatures */, 1);
		public static readonly Asn1.ObjectId ecdsa_with_SHA224 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 1);
		public static readonly Asn1.ObjectId ecdsa_with_SHA256 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 2);
		public static readonly Asn1.ObjectId ecdsa_with_SHA384 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 3);
		public static readonly Asn1.ObjectId ecdsa_with_SHA512 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 4 /* signatures */, 3 /* ecdsa_with_SHA2 */, 4);
		public static readonly Asn1.ObjectId id_md2 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 2 /* digestAlgorithm */, 2);
		public static readonly Asn1.ObjectId id_md5 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 2 /* digestAlgorithm */, 5);
		public static readonly Asn1.ObjectId id_sha1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 14 /* oiw */, 3 /* secsig */, 2 /* algorithm */, 26);
		public static PUBLIC_KEY[] PublicKeys = new PUBLIC_KEY[]
		{
			new pk_rsa(),
			new pk_dsa(),
			new pk_dh(),
			new pk_kea(),
			new pk_ec(),
			new pk_ecDH(),
			new pk_ecMQV()
		};
		public static SIGNATURE_ALGORITHM[] SignatureAlgs = new SIGNATURE_ALGORITHM[]
		{
			new sa_rsaWithMD2(),
			new sa_rsaWithMD5(),
			new sa_rsaWithSHA1(),
			new sa_dsaWithSHA1(),
			new sa_ecdsaWithSHA1(),
			new sa_dsaWithSHA224(),
			new sa_dsaWithSHA256(),
			new sa_ecdsaWithSHA224(),
			new sa_ecdsaWithSHA256(),
			new sa_ecdsaWithSHA384(),
			new sa_ecdsaWithSHA512()
		};
		public static SMIME_CAPS[] SMimeCaps = new SMIME_CAPS[]
		{
			new unnamed1(),
			new unnamed2(),
			new unnamed3(),
			new unnamed4(),
			new unnamed5(),
			new unnamed6(),
			new unnamed7(),
			new unnamed8(),
			new unnamed9(),
			new unnamed10(),
			new unnamed11()
		};
		public static CURVE[] NamedCurve = new CURVE[]
		{
			new unnamed12(),
			new unnamed13(),
			new unnamed14(),
			new unnamed15(),
			new unnamed16(),
			new unnamed17(),
			new unnamed18(),
			new unnamed19(),
			new unnamed20(),
			new unnamed21(),
			new unnamed22(),
			new unnamed23(),
			new unnamed24(),
			new unnamed25(),
			new unnamed26()
		};
		public static DIGEST_ALGORITHM[] HashAlgs = new DIGEST_ALGORITHM[]
		{
			new mda_md2(),
			new mda_md5(),
			new mda_sha1()
		};
	}

	public partial class unnamed1 : SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.md2WithRSAEncryption;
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

	public partial class unnamed2 : SMIME_CAPS
	{
		public unnamed2()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.md5WithRSAEncryption;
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

	public partial class unnamed3 : SMIME_CAPS
	{
		public unnamed3()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sha1WithRSAEncryption;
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

	public partial class unnamed4 : SMIME_CAPS
	{
		public unnamed4()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha1;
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

	public partial class unnamed5 : SMIME_CAPS
	{
		public unnamed5()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha224;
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

	public partial class unnamed6 : SMIME_CAPS
	{
		public unnamed6()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha256;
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

	public partial class unnamed7 : SMIME_CAPS
	{
		public unnamed7()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA1;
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

	public partial class unnamed8 : SMIME_CAPS
	{
		public unnamed8()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA224;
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

	public partial class unnamed9 : SMIME_CAPS
	{
		public unnamed9()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA256;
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

	public partial class unnamed10 : SMIME_CAPS
	{
		public unnamed10()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA384;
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

	public partial class unnamed11 : SMIME_CAPS
	{
		public unnamed11()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA512;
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

	public partial class pk_rsa : PUBLIC_KEY
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_Params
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
					case "1.2.840.113549.1.1.1":   // pk-rsa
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

		public pk_rsa()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.rsaEncryption;
			this.KeyValue = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyEncipherment | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.dataEncipherment | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
		}

		public new static pk_rsa Create(Asn1F.AsnReader Reader)
		{
			pk_rsa _Result = new pk_rsa();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_rsa _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_rsa();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RSAPublicKey : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_KeyValue
	{
		public System.Numerics.BigInteger modulus;
		public System.Numerics.BigInteger publicExponent;

		public static Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey _Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.1.1":   // pk-rsa
				case "1.2.840.113549.1.1.10":   // pk-rsaSSA-PSS
				case "1.2.840.113549.1.1.7":   // pk-rsaES-OAEP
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

	public partial class pk_dsa : PUBLIC_KEY
	{
		public pk_dsa()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_dsa;
			this.KeyValue = default(System.Numerics.BigInteger);
			this.Params = new DSA_Params();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.inheritable;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
		}

		public new static pk_dsa Create(Asn1F.AsnReader Reader)
		{
			pk_dsa _Result = new pk_dsa();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_dsa _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_dsa();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DSA_Params : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_Params
	{
		public System.Numerics.BigInteger p;
		public System.Numerics.BigInteger q;
		public System.Numerics.BigInteger g;

		public static DSA_Params Create(Asn1F.AsnReader Reader)
		{
			DSA_Params _Result = new DSA_Params();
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
			this.p = ReadInteger(Reader);
			this.q = ReadInteger(Reader);
			this.g = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DSA_Params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DSA_Params();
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
				WriteInteger(Writer, this.p);
				WriteInteger(Writer, this.q);
				WriteInteger(Writer, this.g);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSA_Params _Typed)) return false;
			if (this.GetType() == typeof(DSA_Params) && Object.GetType() != typeof(DSA_Params)) return Object.Equals(this);
			if (!AreEqual(this.p, _Typed.p)) return false;
			if (!AreEqual(this.q, _Typed.q)) return false;
			if (!AreEqual(this.g, _Typed.g)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.p);
			_Result ^= _Result << 5 ^ CalcHashCode(this.q);
			_Result ^= _Result << 5 ^ CalcHashCode(this.g);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10040.4.1":   // pk-dsa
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

	public partial class DSAPublicKeyValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_KeyValue
	{
		public System.Numerics.BigInteger Value;

		public static DSAPublicKeyValue Create(Asn1F.AsnReader Reader)
		{
			DSAPublicKeyValue _Result = new DSAPublicKeyValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadInteger(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteInteger(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSAPublicKeyValue _Typed)) return false;
			if (this.GetType() == typeof(DSAPublicKeyValue) && Object.GetType() != typeof(DSAPublicKeyValue)) return Object.Equals(this);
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
				case "1.2.840.10040.4.1":   // pk-dsa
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

	public partial class pk_dh : PUBLIC_KEY
	{
		public pk_dh()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dhpublicnumber;
			this.KeyValue = default(System.Numerics.BigInteger);
			this.Params = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.DomainParameters();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.inheritable;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyAgreement | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.encipherOnly | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.decipherOnly;
		}

		public new static pk_dh Create(Asn1F.AsnReader Reader)
		{
			pk_dh _Result = new pk_dh();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_dh _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_dh();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DomainParameters : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_Params
	{
		public System.Numerics.BigInteger p;
		public System.Numerics.BigInteger g;
		public System.Numerics.BigInteger q;
		public System.Numerics.BigInteger? j;
		public ValidationParams validationParams;

		public static Waher.Security.PKCS.Certificates.PKIXAlgs_2009.DomainParameters Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIXAlgs_2009.DomainParameters _Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.DomainParameters();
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
			this.p = ReadInteger(Reader);
			this.g = ReadInteger(Reader);
			this.q = ReadInteger(Reader);
			TryReadInteger(Reader, this.j, out this.j);
			ValidationParams.TryCreate(Reader, out this.validationParams);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIXAlgs_2009.DomainParameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.DomainParameters();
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
				WriteInteger(Writer, this.p);
				WriteInteger(Writer, this.g);
				WriteInteger(Writer, this.q);
				if (this.j.HasValue)
					WriteInteger(Writer, this.j.Value);
				if (!(this.validationParams is null))
					this.validationParams.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DomainParameters _Typed)) return false;
			if (this.GetType() == typeof(DomainParameters) && Object.GetType() != typeof(DomainParameters)) return Object.Equals(this);
			if (!AreEqual(this.p, _Typed.p)) return false;
			if (!AreEqual(this.g, _Typed.g)) return false;
			if (!AreEqual(this.q, _Typed.q)) return false;
			if (!AreEqual(this.j, _Typed.j)) return false;
			if (!AreEqual(this.validationParams, _Typed.validationParams)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.p);
			_Result ^= _Result << 5 ^ CalcHashCode(this.g);
			_Result ^= _Result << 5 ^ CalcHashCode(this.q);
			_Result ^= _Result << 5 ^ CalcHashCode(this.j);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validationParams);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10046.2.1":   // pk-dh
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

	public partial class ValidationParams : Asn1.Construct
	{
		public byte[] seed;
		public System.Numerics.BigInteger pgenCounter;

		public static ValidationParams Create(Asn1F.AsnReader Reader)
		{
			ValidationParams _Result = new ValidationParams();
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
			this.seed = ReadBitString(Reader);
			this.pgenCounter = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ValidationParams _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ValidationParams();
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
				WriteBitString(Writer, this.seed);
				WriteInteger(Writer, this.pgenCounter);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ValidationParams _Typed)) return false;
			if (this.GetType() == typeof(ValidationParams) && Object.GetType() != typeof(ValidationParams)) return Object.Equals(this);
			if (!AreEqual(this.seed, _Typed.seed)) return false;
			if (!AreEqual(this.pgenCounter, _Typed.pgenCounter)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pgenCounter);
			return _Result;
		}
	}

	public partial class DHPublicKeyValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_KeyValue
	{
		public System.Numerics.BigInteger Value;

		public static DHPublicKeyValue Create(Asn1F.AsnReader Reader)
		{
			DHPublicKeyValue _Result = new DHPublicKeyValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadInteger(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteInteger(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DHPublicKeyValue _Typed)) return false;
			if (this.GetType() == typeof(DHPublicKeyValue) && Object.GetType() != typeof(DHPublicKeyValue)) return Object.Equals(this);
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
				case "1.2.840.10046.2.1":   // pk-dh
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

	public partial class pk_kea : PUBLIC_KEY
	{
		public pk_kea()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_keyExchangeAlgorithm;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyAgreement | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.encipherOnly | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.decipherOnly;
		}

		public new static pk_kea Create(Asn1F.AsnReader Reader)
		{
			pk_kea _Result = new pk_kea();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_kea _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_kea();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class KEA_Params_IdValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_Params
	{
		public byte[] Value;

		public static KEA_Params_IdValue Create(Asn1F.AsnReader Reader)
		{
			KEA_Params_IdValue _Result = new KEA_Params_IdValue();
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
			if (!(Object is KEA_Params_IdValue _Typed)) return false;
			if (this.GetType() == typeof(KEA_Params_IdValue) && Object.GetType() != typeof(KEA_Params_IdValue)) return Object.Equals(this);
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
				case "2.16.840.1.101.2.1.1.22":   // pk-kea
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

	public partial class pk_ec : PUBLIC_KEY
	{
		public pk_ec()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_ecPublicKey;
			this.KeyValue = default(byte[]);
			this.Params = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyAgreement | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
		}

		public new static pk_ec Create(Asn1F.AsnReader Reader)
		{
			pk_ec _Result = new pk_ec();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ec _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ec();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ECPointValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_KeyValue
	{
		public byte[] Value;

		public static ECPointValue Create(Asn1F.AsnReader Reader)
		{
			ECPointValue _Result = new ECPointValue();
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
			if (!(Object is ECPointValue _Typed)) return false;
			if (this.GetType() == typeof(ECPointValue) && Object.GetType() != typeof(ECPointValue)) return Object.Equals(this);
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
				case "1.2.840.10045.2.1":   // pk-ec
				case "1.3.132.1.12":   // pk-ecDH
				case "1.3.132.1.13":   // pk-ecMQV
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

	public partial class pk_ecDH : PUBLIC_KEY
	{
		public pk_ecDH()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_ecDH;
			this.KeyValue = default(byte[]);
			this.Params = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyAgreement | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.encipherOnly | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.decipherOnly;
		}

		public new static pk_ecDH Create(Asn1F.AsnReader Reader)
		{
			pk_ecDH _Result = new pk_ecDH();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ecDH _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ecDH();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_ecMQV : PUBLIC_KEY
	{
		public pk_ecMQV()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_ecMQV;
			this.KeyValue = default(byte[]);
			this.Params = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyAgreement | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.encipherOnly | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.decipherOnly;
		}

		public new static pk_ecMQV Create(Asn1F.AsnReader Reader)
		{
			pk_ecMQV _Result = new pk_ecMQV();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_ecMQV _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_ecMQV();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ECParameters : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_Params
	{
		public enum _Options
		{
			namedCurve
		}

		public _Options _choice;
		public Asn1.ObjectId namedCurve;

		public static Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters _Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 6: // ObjectIdentifier
					this.namedCurve = ReadObjectId(Reader);
					this._choice = _Options.namedCurve;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 6:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECParameters();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.namedCurve:
					if (!(this.namedCurve is null))
						WriteObjectId(Writer, this.namedCurve);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ECParameters _Typed)) return false;
			if (this.GetType() == typeof(ECParameters) && Object.GetType() != typeof(ECParameters)) return Object.Equals(this);
			if (!AreEqual(this.namedCurve, _Typed.namedCurve)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.namedCurve);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10045.2.1":   // pk-ec
				case "1.3.132.1.12":   // pk-ecDH
				case "1.3.132.1.13":   // pk-ecMQV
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

	public partial class CURVE : Asn1.Construct
	{
		public Asn1.ObjectId id;

		public CURVE()
		{
		}

		public static CURVE Create(Asn1F.AsnReader Reader)
		{
			CURVE _Result = new CURVE();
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

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CURVE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CURVE();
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
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CURVE _Typed)) return false;
			if (this.GetType() == typeof(CURVE) && Object.GetType() != typeof(CURVE)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public partial class unnamed12 : CURVE
	{
		public unnamed12()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.secp192r1;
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

	public partial class unnamed13 : CURVE
	{
		public unnamed13()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect163k1;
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

	public partial class unnamed14 : CURVE
	{
		public unnamed14()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect163r2;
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

	public partial class unnamed15 : CURVE
	{
		public unnamed15()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.secp224r1;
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

	public partial class unnamed16 : CURVE
	{
		public unnamed16()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect233k1;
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

	public partial class unnamed17 : CURVE
	{
		public unnamed17()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect233r1;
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

	public partial class unnamed18 : CURVE
	{
		public unnamed18()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.secp256r1;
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

	public partial class unnamed19 : CURVE
	{
		public unnamed19()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect283k1;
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

	public partial class unnamed20 : CURVE
	{
		public unnamed20()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect283r1;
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

	public partial class unnamed21 : CURVE
	{
		public unnamed21()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.secp384r1;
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

	public partial class unnamed22 : CURVE
	{
		public unnamed22()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect409k1;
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

	public partial class unnamed23 : CURVE
	{
		public unnamed23()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect409r1;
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

	public partial class unnamed24 : CURVE
	{
		public unnamed24()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.secp521r1;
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

	public partial class unnamed25 : CURVE
	{
		public unnamed25()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect571k1;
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

	public partial class unnamed26 : CURVE
	{
		public unnamed26()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sect571r1;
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

	public partial class sa_rsaWithMD2 : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.2":   // sa-rsaWithMD2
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

		public sa_rsaWithMD2()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.md2WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_md2() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed27();
		}

		public new static sa_rsaWithMD2 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithMD2 _Result = new sa_rsaWithMD2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithMD2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithMD2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed27 : SMIME_CAPS
	{
		public unnamed27()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.md2WithRSAEncryption;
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

	public partial class sa_rsaWithMD5 : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.4":   // sa-rsaWithMD5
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

		public sa_rsaWithMD5()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.md5WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_md5() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed28();
		}

		public new static sa_rsaWithMD5 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithMD5 _Result = new sa_rsaWithMD5();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithMD5 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithMD5();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed28 : SMIME_CAPS
	{
		public unnamed28()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.md5WithRSAEncryption;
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

	public partial class sa_rsaWithSHA1 : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.5":   // sa-rsaWithSHA1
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

		public sa_rsaWithSHA1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sha1WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha1() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed29();
		}

		public new static sa_rsaWithSHA1 Create(Asn1F.AsnReader Reader)
		{
			sa_rsaWithSHA1 _Result = new sa_rsaWithSHA1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaWithSHA1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaWithSHA1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed29 : SMIME_CAPS
	{
		public unnamed29()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.sha1WithRSAEncryption;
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

	public partial class sa_dsaWithSHA1 : SIGNATURE_ALGORITHM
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
					case "1.2.840.10040.4.3":   // sa-dsaWithSHA1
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

		public sa_dsaWithSHA1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha1;
			this.Value = new DSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha1() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_dsa() };
			this.smimeCaps = new unnamed30();
		}

		public new static sa_dsaWithSHA1 Create(Asn1F.AsnReader Reader)
		{
			sa_dsaWithSHA1 _Result = new sa_dsaWithSHA1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_dsaWithSHA1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_dsaWithSHA1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed30 : SMIME_CAPS
	{
		public unnamed30()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha1;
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

	public partial class sa_dsaWithSHA224 : SIGNATURE_ALGORITHM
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
					case "2.16.840.1.101.3.4.3.1":   // sa-dsaWithSHA224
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

		public sa_dsaWithSHA224()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha224;
			this.Value = new DSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha224() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_dsa() };
			this.smimeCaps = new unnamed31();
		}

		public new static sa_dsaWithSHA224 Create(Asn1F.AsnReader Reader)
		{
			sa_dsaWithSHA224 _Result = new sa_dsaWithSHA224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_dsaWithSHA224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_dsaWithSHA224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed31 : SMIME_CAPS
	{
		public unnamed31()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha224;
		}

		public new static unnamed31 Create(Asn1F.AsnReader Reader)
		{
			unnamed31 _Result = new unnamed31();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed31 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed31();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_dsaWithSHA256 : SIGNATURE_ALGORITHM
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
					case "2.16.840.1.101.3.4.3.2":   // sa-dsaWithSHA256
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

		public sa_dsaWithSHA256()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha256;
			this.Value = new DSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha256() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_dsa() };
			this.smimeCaps = new unnamed32();
		}

		public new static sa_dsaWithSHA256 Create(Asn1F.AsnReader Reader)
		{
			sa_dsaWithSHA256 _Result = new sa_dsaWithSHA256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_dsaWithSHA256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_dsaWithSHA256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed32 : SMIME_CAPS
	{
		public unnamed32()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.dsa_with_sha256;
		}

		public new static unnamed32 Create(Asn1F.AsnReader Reader)
		{
			unnamed32 _Result = new unnamed32();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed32 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed32();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_ecdsaWithSHA1 : SIGNATURE_ALGORITHM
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
					case "1.2.840.10045.4.1":   // sa-ecdsaWithSHA1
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

		public sa_ecdsaWithSHA1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA1;
			this.Value = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha1() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed33();
		}

		public new static sa_ecdsaWithSHA1 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA1 _Result = new sa_ecdsaWithSHA1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed33 : SMIME_CAPS
	{
		public unnamed33()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA1;
		}

		public new static unnamed33 Create(Asn1F.AsnReader Reader)
		{
			unnamed33 _Result = new unnamed33();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed33 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed33();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_ecdsaWithSHA224 : SIGNATURE_ALGORITHM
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
					case "1.2.840.10045.4.3.1":   // sa-ecdsaWithSHA224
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

		public sa_ecdsaWithSHA224()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA224;
			this.Value = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha224() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed34();
		}

		public new static sa_ecdsaWithSHA224 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA224 _Result = new sa_ecdsaWithSHA224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed34 : SMIME_CAPS
	{
		public unnamed34()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA224;
		}

		public new static unnamed34 Create(Asn1F.AsnReader Reader)
		{
			unnamed34 _Result = new unnamed34();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed34 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed34();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_ecdsaWithSHA256 : SIGNATURE_ALGORITHM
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
					case "1.2.840.10045.4.3.2":   // sa-ecdsaWithSHA256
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

		public sa_ecdsaWithSHA256()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA256;
			this.Value = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha256() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed35();
		}

		public new static sa_ecdsaWithSHA256 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA256 _Result = new sa_ecdsaWithSHA256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed35 : SMIME_CAPS
	{
		public unnamed35()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA256;
		}

		public new static unnamed35 Create(Asn1F.AsnReader Reader)
		{
			unnamed35 _Result = new unnamed35();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed35 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed35();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_ecdsaWithSHA384 : SIGNATURE_ALGORITHM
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
					case "1.2.840.10045.4.3.3":   // sa-ecdsaWithSHA384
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

		public sa_ecdsaWithSHA384()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA384;
			this.Value = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha384() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed36();
		}

		public new static sa_ecdsaWithSHA384 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA384 _Result = new sa_ecdsaWithSHA384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed36 : SMIME_CAPS
	{
		public unnamed36()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA384;
		}

		public new static unnamed36 Create(Asn1F.AsnReader Reader)
		{
			unnamed36 _Result = new unnamed36();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed36 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed36();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_ecdsaWithSHA512 : SIGNATURE_ALGORITHM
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
					case "1.2.840.10045.4.3.4":   // sa-ecdsaWithSHA512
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

		public sa_ecdsaWithSHA512()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA512;
			this.Value = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha512() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed37();
		}

		public new static sa_ecdsaWithSHA512 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHA512 _Result = new sa_ecdsaWithSHA512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHA512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHA512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed37 : SMIME_CAPS
	{
		public unnamed37()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.ecdsa_with_SHA512;
		}

		public new static unnamed37 Create(Asn1F.AsnReader Reader)
		{
			unnamed37 _Result = new unnamed37();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed37 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed37();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DSA_Sig_Value : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Value
	{
		public System.Numerics.BigInteger r;
		public System.Numerics.BigInteger s;

		public static DSA_Sig_Value Create(Asn1F.AsnReader Reader)
		{
			DSA_Sig_Value _Result = new DSA_Sig_Value();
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
			this.r = ReadInteger(Reader);
			this.s = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DSA_Sig_Value _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DSA_Sig_Value();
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
				WriteInteger(Writer, this.r);
				WriteInteger(Writer, this.s);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSA_Sig_Value _Typed)) return false;
			if (this.GetType() == typeof(DSA_Sig_Value) && Object.GetType() != typeof(DSA_Sig_Value)) return Object.Equals(this);
			if (!AreEqual(this.r, _Typed.r)) return false;
			if (!AreEqual(this.s, _Typed.s)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.r);
			_Result ^= _Result << 5 ^ CalcHashCode(this.s);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10040.4.3":   // sa-dsaWithSHA1
				case "2.16.840.1.101.3.4.3.1":   // sa-dsaWithSHA224
				case "2.16.840.1.101.3.4.3.2":   // sa-dsaWithSHA256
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

	public partial class ECDSA_Sig_Value : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Value
	{
		public System.Numerics.BigInteger r;
		public System.Numerics.BigInteger s;

		public static Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value _Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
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
			this.r = ReadInteger(Reader);
			this.s = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value();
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
				WriteInteger(Writer, this.r);
				WriteInteger(Writer, this.s);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ECDSA_Sig_Value _Typed)) return false;
			if (this.GetType() == typeof(ECDSA_Sig_Value) && Object.GetType() != typeof(ECDSA_Sig_Value)) return Object.Equals(this);
			if (!AreEqual(this.r, _Typed.r)) return false;
			if (!AreEqual(this.s, _Typed.s)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.r);
			_Result ^= _Result << 5 ^ CalcHashCode(this.s);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.10045.4.1":   // sa-ecdsaWithSHA1
				case "1.2.840.10045.4.3.1":   // sa-ecdsaWithSHA224
				case "1.2.840.10045.4.3.2":   // sa-ecdsaWithSHA256
				case "1.2.840.10045.4.3.3":   // sa-ecdsaWithSHA384
				case "1.2.840.10045.4.3.4":   // sa-ecdsaWithSHA512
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

	public partial class mda_md2 : DIGEST_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.DIGEST_ALGORITHM_Params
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
					case "1.2.840.113549.2.2":   // mda-md2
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

		public mda_md2()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_md2;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_md2 Create(Asn1F.AsnReader Reader)
		{
			mda_md2 _Result = new mda_md2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_md2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_md2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_md5 : DIGEST_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.DIGEST_ALGORITHM_Params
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
					case "1.2.840.113549.2.5":   // mda-md5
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

		public mda_md5()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_md5;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_md5 Create(Asn1F.AsnReader Reader)
		{
			mda_md5 _Result = new mda_md5();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_md5 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_md5();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha1 : DIGEST_ALGORITHM
	{
		public partial class ParamsValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.DIGEST_ALGORITHM_Params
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
					case "1.3.14.3.2.26":   // mda-sha1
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

		public mda_sha1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_sha1;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_sha1 Create(Asn1F.AsnReader Reader)
		{
			mda_sha1 _Result = new mda_sha1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha1();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
