using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5911\CMSAesRsaesOaep-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId aes = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 16 /* country */, 840 /* us */, 1 /* organization */, 101 /* gov */, 3 /* csor */, 4 /* nistAlgorithms */, 1);
		public static readonly Asn1.ObjectId id_aes128_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.aes, 2);
		public static readonly Asn1.ObjectId id_aes192_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.aes, 22);
		public static readonly Asn1.ObjectId id_aes256_CBC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.aes, 42);
		public static readonly Asn1.ObjectId id_aes128_wrap = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.aes, 5);
		public static readonly Asn1.ObjectId id_aes192_wrap = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.aes, 25);
		public static readonly Asn1.ObjectId id_aes256_wrap = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.aes, 45);
		public static CONTENT_ENCRYPTION[] AES_ContentEncryption = new CONTENT_ENCRYPTION[]
		{
			new cea_aes128_cbc(),
			new cea_aes192_cbc(),
			new cea_aes256_cbc()
		};
		public static KEY_WRAP[] AES_KeyWrap = new KEY_WRAP[]
		{
			new kwa_aes128_wrap(),
			new kwa_aes192_wrap(),
			new kwa_aes256_wrap()
		};
		public static SMIME_CAPS[] SMimeCaps = new SMIME_CAPS[]
		{
			new unnamed1(),
			new unnamed2(),
			new unnamed3(),
			new unnamed4(),
			new unnamed5(),
			new unnamed6()
		};
		public static readonly Asn1.Construct.ISet ParamsSize = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(16);
	}

	public partial class unnamed1 : SMIME_CAPS
	{
		public unnamed1()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes128_CBC;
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
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes192_CBC;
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
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes256_CBC;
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
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes128_wrap;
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
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes192_wrap;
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
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes256_wrap;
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

	public partial class cea_aes128_cbc : CONTENT_ENCRYPTION
	{
		public cea_aes128_cbc()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes128_CBC;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.smimeCaps = new unnamed7();
		}

		public new static cea_aes128_cbc Create(Asn1F.AsnReader Reader)
		{
			cea_aes128_cbc _Result = new cea_aes128_cbc();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cea_aes128_cbc _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cea_aes128_cbc();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed7 : SMIME_CAPS
	{
		public unnamed7()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes128_CBC;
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

	public partial class cea_aes192_cbc : CONTENT_ENCRYPTION
	{
		public cea_aes192_cbc()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes192_CBC;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.smimeCaps = new unnamed8();
		}

		public new static cea_aes192_cbc Create(Asn1F.AsnReader Reader)
		{
			cea_aes192_cbc _Result = new cea_aes192_cbc();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cea_aes192_cbc _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cea_aes192_cbc();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed8 : SMIME_CAPS
	{
		public unnamed8()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes192_CBC;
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

	public partial class cea_aes256_cbc : CONTENT_ENCRYPTION
	{
		public cea_aes256_cbc()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes256_CBC;
			this.Params = default(byte[]);
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.required;
			this.smimeCaps = new unnamed9();
		}

		public new static cea_aes256_cbc Create(Asn1F.AsnReader Reader)
		{
			cea_aes256_cbc _Result = new cea_aes256_cbc();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cea_aes256_cbc _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cea_aes256_cbc();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed9 : SMIME_CAPS
	{
		public unnamed9()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes256_CBC;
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

	public partial class AES_IVValue : Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.CONTENT_ENCRYPTION_Params
	{
		public byte[] Value;

		public static AES_IVValue Create(Asn1F.AsnReader Reader)
		{
			AES_IVValue _Result = new AES_IVValue();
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
			if (!(Object is AES_IVValue _Typed)) return false;
			if (this.GetType() == typeof(AES_IVValue) && Object.GetType() != typeof(AES_IVValue)) return Object.Equals(this);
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
				case "2.16.840.1.101.3.4.1.2":   // cea-aes128-cbc
				case "2.16.840.1.101.3.4.1.22":   // cea-aes192-cbc
				case "2.16.840.1.101.3.4.1.42":   // cea-aes256-cbc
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

	public partial class kwa_aes128_wrap : KEY_WRAP
	{
		public kwa_aes128_wrap()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes128_wrap;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.smimeCaps = new unnamed10();
		}

		public new static kwa_aes128_wrap Create(Asn1F.AsnReader Reader)
		{
			kwa_aes128_wrap _Result = new kwa_aes128_wrap();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kwa_aes128_wrap _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kwa_aes128_wrap();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed10 : SMIME_CAPS
	{
		public unnamed10()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes128_wrap;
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

	public partial class kwa_aes192_wrap : KEY_WRAP
	{
		public kwa_aes192_wrap()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes192_wrap;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.smimeCaps = new unnamed11();
		}

		public new static kwa_aes192_wrap Create(Asn1F.AsnReader Reader)
		{
			kwa_aes192_wrap _Result = new kwa_aes192_wrap();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kwa_aes192_wrap _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kwa_aes192_wrap();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed11 : SMIME_CAPS
	{
		public unnamed11()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes192_wrap;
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

	public partial class kwa_aes256_wrap : KEY_WRAP
	{
		public kwa_aes256_wrap()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes256_wrap;
			this.paramPresence = Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ParamOptions.absent;
			this.smimeCaps = new unnamed12();
		}

		public new static kwa_aes256_wrap Create(Asn1F.AsnReader Reader)
		{
			kwa_aes256_wrap _Result = new kwa_aes256_wrap();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out kwa_aes256_wrap _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new kwa_aes256_wrap();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed12 : SMIME_CAPS
	{
		public unnamed12()
		{
			this.id = Waher.Security.PKCS.Certificates.CMSAesRsaesOaep_2009._DefinedValues.id_aes256_wrap;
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
