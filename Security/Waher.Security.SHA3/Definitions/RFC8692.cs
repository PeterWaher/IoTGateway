using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.Certificates.PKIXAlgs_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.SHA3\Definitions\Asn1\RFC8692.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_shake128 = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithm */, 2 /* hashAlgs */, 11);
		public static readonly Asn1.ObjectId id_shake256 = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithm */, 2 /* hashAlgs */, 12);
		public static readonly Asn1.ObjectId id_RSASSA_PSS_SHAKE128 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7 /* pkix */, 6 /* algorithms */, 30);
		public static readonly Asn1.ObjectId id_RSASSA_PSS_SHAKE256 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7 /* pkix */, 6 /* algorithms */, 31);
		public static readonly Asn1.ObjectId id_ecdsa_with_shake128 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7 /* pkix */, 6 /* algorithms */, 32);
		public static readonly Asn1.ObjectId id_ecdsa_with_shake256 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 7 /* pkix */, 6 /* algorithms */, 33);
		public static DIGEST_ALGORITHM[] DigestAlgorithms = new DIGEST_ALGORITHM[]
		{
			new mda_shake128(),
			new mda_shake256()
		};
		public static PUBLIC_KEY[] PublicKeys = new PUBLIC_KEY[]
		{
			new pk_rsaSSA_PSS_SHAKE128(),
			new pk_rsaSSA_PSS_SHAKE256()
		};
		public static SIGNATURE_ALGORITHM[] SignatureAlgs = new SIGNATURE_ALGORITHM[]
		{
			new sa_rsassapssWithSHAKE128(),
			new sa_rsassapssWithSHAKE256(),
			new sa_ecdsaWithSHAKE128(),
			new sa_ecdsaWithSHAKE256()
		};
		public static SMIME_CAPS[] SMimeCaps = new SMIME_CAPS[]
		{
			new unnamed1(),
			new unnamed2(),
			new unnamed3(),
			new unnamed4()
		};
	}

	public partial class mda_shake128 : DIGEST_ALGORITHM
	{
		public mda_shake128()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_shake128;
		}

		public new static mda_shake128 Create(Asn1F.AsnReader Reader)
		{
			mda_shake128 _Result = new mda_shake128();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_shake128 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_shake128();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class mda_shake256 : DIGEST_ALGORITHM
	{
		public mda_shake256()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_shake256;
		}

		public new static mda_shake256 Create(Asn1F.AsnReader Reader)
		{
			mda_shake256 _Result = new mda_shake256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out mda_shake256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new mda_shake256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_rsaSSA_PSS_SHAKE128 : PUBLIC_KEY
	{
		public pk_rsaSSA_PSS_SHAKE128()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE128;
			this.KeyValue = new RSAPublicKey();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
		}

		public new static pk_rsaSSA_PSS_SHAKE128 Create(Asn1F.AsnReader Reader)
		{
			pk_rsaSSA_PSS_SHAKE128 _Result = new pk_rsaSSA_PSS_SHAKE128();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_rsaSSA_PSS_SHAKE128 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_rsaSSA_PSS_SHAKE128();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pk_rsaSSA_PSS_SHAKE256 : PUBLIC_KEY
	{
		public pk_rsaSSA_PSS_SHAKE256()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE256;
			this.KeyValue = new RSAPublicKey();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.keyUsage = Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.nonRepudiation | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.digitalSignature | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.keyCertSign | Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage.cRLSign;
		}

		public new static pk_rsaSSA_PSS_SHAKE256 Create(Asn1F.AsnReader Reader)
		{
			pk_rsaSSA_PSS_SHAKE256 _Result = new pk_rsaSSA_PSS_SHAKE256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pk_rsaSSA_PSS_SHAKE256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pk_rsaSSA_PSS_SHAKE256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed1 : SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE128;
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
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE256;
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
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_ecdsa_with_shake128;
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
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_ecdsa_with_shake256;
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

	public partial class sa_rsassapssWithSHAKE128 : SIGNATURE_ALGORITHM
	{
		public sa_rsassapssWithSHAKE128()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE128;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_shake128() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa(), new pk_rsaSSA_PSS_SHAKE128() };
			this.smimeCaps = new unnamed5();
		}

		public new static sa_rsassapssWithSHAKE128 Create(Asn1F.AsnReader Reader)
		{
			sa_rsassapssWithSHAKE128 _Result = new sa_rsassapssWithSHAKE128();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsassapssWithSHAKE128 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsassapssWithSHAKE128();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed5 : SMIME_CAPS
	{
		public unnamed5()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE128;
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

	public partial class sa_rsassapssWithSHAKE256 : SIGNATURE_ALGORITHM
	{
		public sa_rsassapssWithSHAKE256()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE256;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_shake256() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_rsa(), new pk_rsaSSA_PSS_SHAKE256() };
			this.smimeCaps = new unnamed6();
		}

		public new static sa_rsassapssWithSHAKE256 Create(Asn1F.AsnReader Reader)
		{
			sa_rsassapssWithSHAKE256 _Result = new sa_rsassapssWithSHAKE256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_rsassapssWithSHAKE256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_rsassapssWithSHAKE256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed6 : SMIME_CAPS
	{
		public unnamed6()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_RSASSA_PSS_SHAKE256;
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

	public partial class sa_ecdsaWithSHAKE128 : SIGNATURE_ALGORITHM
	{
		public sa_ecdsaWithSHAKE128()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_ecdsa_with_shake128;
			this.Value = new ECDSA_Sig_Value();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_shake128() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed7();
		}

		public new static sa_ecdsaWithSHAKE128 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHAKE128 _Result = new sa_ecdsaWithSHAKE128();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHAKE128 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHAKE128();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed7 : SMIME_CAPS
	{
		public unnamed7()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_ecdsa_with_shake128;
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

	public partial class sa_ecdsaWithSHAKE256 : SIGNATURE_ALGORITHM
	{
		public sa_ecdsaWithSHAKE256()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_ecdsa_with_shake256;
			this.Value = new ECDSA_Sig_Value();
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.HashSet = new DIGEST_ALGORITHM[] { new mda_shake256() };
			this.PublicKeySet = new PUBLIC_KEY[] { new pk_ec() };
			this.smimeCaps = new unnamed8();
		}

		public new static sa_ecdsaWithSHAKE256 Create(Asn1F.AsnReader Reader)
		{
			sa_ecdsaWithSHAKE256 _Result = new sa_ecdsaWithSHAKE256();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sa_ecdsaWithSHAKE256 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sa_ecdsaWithSHAKE256();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed8 : SMIME_CAPS
	{
		public unnamed8()
		{
			this.id = Waher.Security.SHA3.Definitions.PKIXAlgsForSHAKE_2019._DefinedValues.id_ecdsa_with_shake256;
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

	public partial class ECDSA_Sig_ValueIdentified : Waher.Security.PKCS.Certificates.PKIXAlgs_2009.ECDSA_Sig_Value, Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ISIGNATURE_ALGORITHM_Value
	{

		Waher.Runtime.Inventory.Grade Waher.Runtime.Inventory.IProcessingSupport<Asn1.ObjectId>.Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.5.5.7.6.32":   // sa-ecdsaWithSHAKE128
				case "1.3.6.1.5.5.7.6.33":   // sa-ecdsaWithSHAKE256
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

	public partial class RSAPublicKeyIdentified : Waher.Security.PKCS.Certificates.PKIXAlgs_2009.RSAPublicKey, Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.IPUBLIC_KEY_KeyValue
	{

		Waher.Runtime.Inventory.Grade Waher.Runtime.Inventory.IProcessingSupport<Asn1.ObjectId>.Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.5.5.7.6.30":   // pk-rsaSSA-PSS-SHAKE128
				case "1.3.6.1.5.5.7.6.31":   // pk-rsaSSA-PSS-SHAKE256
					return Waher.Runtime.Inventory.Grade.Ok;

				default:
					return Waher.Runtime.Inventory.Grade.NotAtAll;
			}
		}

		Asn1.IIdentifiableType Asn1.IIdentifiableType.CreateInstance(Asn1F.AsnReader Reader)
		{
			RSAPublicKeyIdentified _Result = new RSAPublicKeyIdentified();
			_Result.Read(Reader);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
