using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKIXAlgs_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\PKIX1-PSS-OAEP-Algorithms-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId pkcs_1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1);
		public static readonly Asn1.ObjectId sha224WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 14);
		public static readonly Asn1.ObjectId sha256WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 11);
		public static readonly Asn1.ObjectId sha384WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 12);
		public static readonly Asn1.ObjectId sha512WithRSAEncryption = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 13);
		public static readonly Asn1.ObjectId id_RSAES_OAEP = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 7);
		public static readonly Asn1.ObjectId id_mgf1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 8);
		public static readonly Asn1.ObjectId id_pSpecified = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 9);
		public static readonly Asn1.ObjectId id_RSASSA_PSS = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pkcs_1, 10);
		public static readonly Asn1.ObjectId id_sha224 = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithms */, 2 /* hashalgs */, 4);
		public static readonly Asn1.ObjectId id_sha256 = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithms */, 2 /* hashalgs */, 1);
		public static readonly Asn1.ObjectId id_sha384 = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithms */, 2 /* hashalgs */, 2);
		public static readonly Asn1.ObjectId id_sha512 = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithms */, 2 /* hashalgs */, 3);
		public static readonly Asn1.Construct.ISet nullOctetStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly byte[] nullOctetString = new byte[] {  };
		public static readonly object nullParameters = null;
		public static readonly HashAlgorithm sha1Identifier = new HashAlgorithm() { algorithm = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_sha1, _rawparameters = Asn1.Construct.EncodeAny(System.DBNull.Value) };
		public static readonly MaskGenAlgorithm mgf1SHA1 = new MaskGenAlgorithm() { algorithm = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_mgf1, parameters = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha1Identifier };
		public static readonly PSourceAlgorithm pSpecifiedEmpty = new PSourceAlgorithm() { algorithm = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_pSpecified, _rawparameters = Asn1.Construct.EncodeAny(Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.nullOctetString) };
		public static PUBLIC_KEY[] PublicKeys = new PUBLIC_KEY[]
		{
			new pk_rsaSSA_PSS(),
			new pk_rsaES_OAEP()
		};
		public static SIGNATURE_ALGORITHM[] SignatureAlgs = new SIGNATURE_ALGORITHM[]
		{
			new sa_rsaSSA_PSS()
		};
		public static KEY_TRANSPORT[] KeyTransportAlgs = new KEY_TRANSPORT[]
		{
			new kta_rsaES_OAEP()
		};
		public static DIGEST_ALGORITHM[] HashAlgs = new DIGEST_ALGORITHM[]
		{
			new mda_sha224(),
			new mda_sha256(),
			new mda_sha384(),
			new mda_sha512()
		};
		public static SMIME_CAPS[] SMimeCaps = new SMIME_CAPS[]
		{
			new unnamed1(),
			new unnamed2()
		};
		public static DIGEST_ALGORITHM[] HashAlgorithms = new DIGEST_ALGORITHM[]
		{
			new unnamed9(),
			new unnamed10(),
			new unnamed11(),
			new unnamed12(),
			new unnamed13()
		};
		public static Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM[] PKCS1MGFAlgorithms = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM[]
		{
			new unnamed14()
		};
		public static readonly Asn1.Construct.ISet ParamsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM[] PSS_SourceAlgorithms = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM[]
		{
			new unnamed15()
		};
	}

	public partial class unnamed1 : SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSASSA_PSS;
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
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params();
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSAES_OAEP;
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

	public partial class pk_rsaSSA_PSS : PUBLIC_KEY
	{
		public pk_rsaSSA_PSS()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSASSA_PSS;
			this.KeyValue = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey();
			this.Params = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.optional;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
		}

		public new static pk_rsaSSA_PSS Create(Asn1F.AsnReader Reader)
		{
			pk_rsaSSA_PSS _Result = new pk_rsaSSA_PSS();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_rsaSSA_PSS _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_rsaSSA_PSS();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sa_rsaSSA_PSS : SIGNATURE_ALGORITHM
	{
		public sa_rsaSSA_PSS()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSASSA_PSS;
			this.Params = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha1(), new mda_sha224(), new mda_sha256(), new mda_sha384(), new mda_sha512() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa(), new pk_rsaSSA_PSS() };
			this.smimeCaps = new unnamed3();
		}

		public new static sa_rsaSSA_PSS Create(Asn1F.AsnReader Reader)
		{
			sa_rsaSSA_PSS _Result = new sa_rsaSSA_PSS();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsaSSA_PSS _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsaSSA_PSS();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed3 : SMIME_CAPS
	{
		public unnamed3()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSASSA_PSS;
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

	public partial class sa_sha224WithRSAEncryption : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.14":   // sa-sha224WithRSAEncryption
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

		public sa_sha224WithRSAEncryption()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha224WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha224() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed4();
		}

		public new static sa_sha224WithRSAEncryption Create(Asn1F.AsnReader Reader)
		{
			sa_sha224WithRSAEncryption _Result = new sa_sha224WithRSAEncryption();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_sha224WithRSAEncryption _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_sha224WithRSAEncryption();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed4 : SMIME_CAPS
	{
		public unnamed4()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha224WithRSAEncryption;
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

	public partial class sa_sha256WithRSAEncryption : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.11":   // sa-sha256WithRSAEncryption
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

		public sa_sha256WithRSAEncryption()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha256WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha256() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed5();
		}

		public new static sa_sha256WithRSAEncryption Create(Asn1F.AsnReader Reader)
		{
			sa_sha256WithRSAEncryption _Result = new sa_sha256WithRSAEncryption();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_sha256WithRSAEncryption _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_sha256WithRSAEncryption();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed5 : SMIME_CAPS
	{
		public unnamed5()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha256WithRSAEncryption;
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

	public partial class sa_sha384WithRSAEncryption : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.12":   // sa-sha384WithRSAEncryption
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

		public sa_sha384WithRSAEncryption()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha384WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha384() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed6();
		}

		public new static sa_sha384WithRSAEncryption Create(Asn1F.AsnReader Reader)
		{
			sa_sha384WithRSAEncryption _Result = new sa_sha384WithRSAEncryption();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_sha384WithRSAEncryption _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_sha384WithRSAEncryption();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed6 : SMIME_CAPS
	{
		public unnamed6()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha384WithRSAEncryption;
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

	public partial class sa_sha512WithRSAEncryption : SIGNATURE_ALGORITHM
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
					case "1.2.840.113549.1.1.13":   // sa-sha512WithRSAEncryption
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

		public sa_sha512WithRSAEncryption()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha512WithRSAEncryption;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_sha512() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa() };
			this.smimeCaps = new unnamed7();
		}

		public new static sa_sha512WithRSAEncryption Create(Asn1F.AsnReader Reader)
		{
			sa_sha512WithRSAEncryption _Result = new sa_sha512WithRSAEncryption();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_sha512WithRSAEncryption _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_sha512WithRSAEncryption();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed7 : SMIME_CAPS
	{
		public unnamed7()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha512WithRSAEncryption;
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

	public partial class pk_rsaES_OAEP : PUBLIC_KEY
	{
		public pk_rsaES_OAEP()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSAES_OAEP;
			this.KeyValue = new Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey();
			this.Params = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.optional;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyEncipherment | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.dataEncipherment;
		}

		public new static pk_rsaES_OAEP Create(Asn1F.AsnReader Reader)
		{
			pk_rsaES_OAEP _Result = new pk_rsaES_OAEP();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_rsaES_OAEP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_rsaES_OAEP();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class kta_rsaES_OAEP : KEY_TRANSPORT
	{
		public kta_rsaES_OAEP()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSAES_OAEP;
			this.Params = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa(), new pk_rsaES_OAEP() };
			this.smimeCaps = new unnamed8();
		}

		public new static kta_rsaES_OAEP Create(Asn1F.AsnReader Reader)
		{
			kta_rsaES_OAEP _Result = new kta_rsaES_OAEP();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kta_rsaES_OAEP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kta_rsaES_OAEP();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed8 : SMIME_CAPS
	{
		public unnamed8()
		{
			this.Type = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params();
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_RSAES_OAEP;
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

	public partial class mda_sha224 : DIGEST_ALGORITHM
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
					case "2.16.840.1.101.3.4.2.4":   // mda-sha224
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

		public mda_sha224()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha224;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_sha224 Create(Asn1F.AsnReader Reader)
		{
			mda_sha224 _Result = new mda_sha224();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha224 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha224();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha256 : DIGEST_ALGORITHM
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
					case "2.16.840.1.101.3.4.2.1":   // mda-sha256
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

		public mda_sha256()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha256;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_sha256 Create(Asn1F.AsnReader Reader)
		{
			mda_sha256 _Result = new mda_sha256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha384 : DIGEST_ALGORITHM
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
					case "2.16.840.1.101.3.4.2.2":   // mda-sha384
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

		public mda_sha384()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha384;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_sha384 Create(Asn1F.AsnReader Reader)
		{
			mda_sha384 _Result = new mda_sha384();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha384 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha384();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_sha512 : DIGEST_ALGORITHM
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
					case "2.16.840.1.101.3.4.2.3":   // mda-sha512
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

		public mda_sha512()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha512;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredAbsent;
		}

		public new static mda_sha512 Create(Asn1F.AsnReader Reader)
		{
			mda_sha512 _Result = new mda_sha512();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_sha512 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_sha512();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class EncodingParametersValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM_Params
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

	public partial class HashAlgorithm : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM_Params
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

	public partial class unnamed9 : DIGEST_ALGORITHM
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

		public unnamed9()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIXAlgs_2009._DefinedValues.id_sha1;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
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

	public partial class unnamed10 : DIGEST_ALGORITHM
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

		public unnamed10()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha224;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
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

	public partial class unnamed11 : DIGEST_ALGORITHM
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

		public unnamed11()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha256;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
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

	public partial class unnamed12 : DIGEST_ALGORITHM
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

		public unnamed12()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha384;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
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

	public partial class unnamed13 : DIGEST_ALGORITHM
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

		public unnamed13()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_sha512;
			this.Params = default(object);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.preferredPresent;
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

	public partial class MaskGenAlgorithm : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static MaskGenAlgorithm Create(Asn1F.AsnReader Reader)
		{
			MaskGenAlgorithm _Result = new MaskGenAlgorithm();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MaskGenAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MaskGenAlgorithm();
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
			if (!(Object is MaskGenAlgorithm _Typed)) return false;
			if (this.GetType() == typeof(MaskGenAlgorithm) && Object.GetType() != typeof(MaskGenAlgorithm)) return Object.Equals(this);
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

	public partial class unnamed14 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM
	{
		public unnamed14()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_mgf1;
			this.Params = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.HashAlgorithm();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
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

	public partial class PSourceAlgorithm : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IALGORITHM_Params parameters;
		public byte[] _rawparameters;

		public static PSourceAlgorithm Create(Asn1F.AsnReader Reader)
		{
			PSourceAlgorithm _Result = new PSourceAlgorithm();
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

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IALGORITHM_Params>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PSourceAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PSourceAlgorithm();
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
			if (!(Object is PSourceAlgorithm _Typed)) return false;
			if (this.GetType() == typeof(PSourceAlgorithm) && Object.GetType() != typeof(PSourceAlgorithm)) return Object.Equals(this);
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

	public partial class unnamed15 : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM
	{
		public unnamed15()
		{
			this.id = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.id_pSpecified;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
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

	public partial class RSASSA_PSS_params : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SIGNATURE_ALGORITHM_Params, Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IPUBLIC_KEY_Params
	{
		public HashAlgorithm hashAlgorithm = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha1Identifier;
		public MaskGenAlgorithm maskGenAlgorithm = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.mgf1SHA1;
		public System.Numerics.BigInteger? saltLength = 20;
		public System.Numerics.BigInteger? trailerField = 1;

		public static Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params _Result = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params();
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
			TryReadConstructExplicit<HashAlgorithm>(Reader, 0, this.hashAlgorithm, out this.hashAlgorithm);
			TryReadConstructExplicit<MaskGenAlgorithm>(Reader, 1, this.maskGenAlgorithm, out this.maskGenAlgorithm);
			TryReadIntegerExplicit(Reader, 2, this.saltLength, out this.saltLength);
			TryReadIntegerExplicit(Reader, 3, this.trailerField, out this.trailerField);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSASSA_PSS_params();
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
				if (!(this.hashAlgorithm is null) && !AreEqual(this.hashAlgorithm, Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha1Identifier))
					WriteConstructExplicit(Writer, 0, this.hashAlgorithm);
				if (!(this.maskGenAlgorithm is null) && !AreEqual(this.maskGenAlgorithm, Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.mgf1SHA1))
					WriteConstructExplicit(Writer, 1, this.maskGenAlgorithm);
				if (this.saltLength.HasValue && !this.saltLength.Value.Equals(20))
					WriteIntegerExplicit(Writer, 2, this.saltLength.Value);
				if (this.trailerField.HasValue && !this.trailerField.Value.Equals(1))
					WriteIntegerExplicit(Writer, 3, this.trailerField.Value);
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
				case "1.2.840.113549.1.1.10":   // sa-rsaSSA-PSS, pk-rsaSSA-PSS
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

	public partial class RSAES_OAEP_params : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.PUBLIC_KEY_Params, Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IKEY_TRANSPORT_Params, Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISMIME_CAPS_Type
	{
		public HashAlgorithm hashFunc = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha1Identifier;
		public MaskGenAlgorithm maskGenFunc = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.mgf1SHA1;
		public PSourceAlgorithm pSourceFunc = Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pSpecifiedEmpty;

		public static Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params _Result = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params();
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
			TryReadConstructExplicit<HashAlgorithm>(Reader, 0, this.hashFunc, out this.hashFunc);
			TryReadConstructExplicit<MaskGenAlgorithm>(Reader, 1, this.maskGenFunc, out this.maskGenFunc);
			TryReadConstructExplicit<PSourceAlgorithm>(Reader, 2, this.pSourceFunc, out this.pSourceFunc);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009.RSAES_OAEP_params();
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
				if (!(this.hashFunc is null) && !AreEqual(this.hashFunc, Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.sha1Identifier))
					WriteConstructExplicit(Writer, 0, this.hashFunc);
				if (!(this.maskGenFunc is null) && !AreEqual(this.maskGenFunc, Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.mgf1SHA1))
					WriteConstructExplicit(Writer, 1, this.maskGenFunc);
				if (!(this.pSourceFunc is null) && !AreEqual(this.pSourceFunc, Waher.Security.PKCS.Certificates.PKIX1_PSS_OAEP_Algorithms_2009._DefinedValues.pSpecifiedEmpty))
					WriteConstructExplicit(Writer, 2, this.pSourceFunc);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RSAES_OAEP_params _Typed)) return false;
			if (this.GetType() == typeof(RSAES_OAEP_params) && Object.GetType() != typeof(RSAES_OAEP_params)) return Object.Equals(this);
			if (!AreEqual(this.hashFunc, _Typed.hashFunc)) return false;
			if (!AreEqual(this.maskGenFunc, _Typed.maskGenFunc)) return false;
			if (!AreEqual(this.pSourceFunc, _Typed.pSourceFunc)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hashFunc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maskGenFunc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pSourceFunc);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.1.7":   // pk-rsaES-OAEP, kta-rsaES-OAEP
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
