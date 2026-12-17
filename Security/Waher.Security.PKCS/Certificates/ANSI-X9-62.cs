using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\ANSI-X9-62.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.ANSI_X9_62
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId ansi_X9_62 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045);
		public static readonly Asn1.ObjectId id_ecSigType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.ansi_X9_62, 4 /* signatures */);
		public static readonly Asn1.ObjectId ecdsa_with_SHA1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_ecSigType, 1);
		public static readonly Asn1.ObjectId id_fieldType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.ansi_X9_62, 1 /* fieldType */);
		public static readonly Asn1.ObjectId prime_field = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_fieldType, 1);
		public static readonly Asn1.ObjectId characteristic_two_field = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_fieldType, 2);
		public static readonly Asn1.ObjectId id_characteristic_two_basis = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.characteristic_two_field, 3 /* basisType */);
		public static readonly Asn1.ObjectId gnBasis = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_characteristic_two_basis, 1);
		public static readonly Asn1.ObjectId tpBasis = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_characteristic_two_basis, 2);
		public static readonly Asn1.ObjectId ppBasis = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_characteristic_two_basis, 3);
		public static readonly Asn1.ObjectId id_publicKeyType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.ansi_X9_62, 2 /* keyType */);
		public static readonly Asn1.ObjectId id_ecPublicKey = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.id_publicKeyType, 1);
		public static readonly Asn1.ObjectId ellipticCurve = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.ansi_X9_62, 3 /* curves */);
		public static readonly Asn1.ObjectId c_TwoCurve = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.ellipticCurve, 0 /* characteristicTwo */);
		public static readonly Asn1.ObjectId c2pnb163v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 1);
		public static readonly Asn1.ObjectId c2pnb163v2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 2);
		public static readonly Asn1.ObjectId c2pnb163v3 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 3);
		public static readonly Asn1.ObjectId c2pnb176w1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 4);
		public static readonly Asn1.ObjectId c2tnb191v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 5);
		public static readonly Asn1.ObjectId c2tnb191v2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 6);
		public static readonly Asn1.ObjectId c2tnb191v3 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 7);
		public static readonly Asn1.ObjectId c2onb191v4 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 8);
		public static readonly Asn1.ObjectId c2onb191v5 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 9);
		public static readonly Asn1.ObjectId c2pnb208w1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 10);
		public static readonly Asn1.ObjectId c2tnb239v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 11);
		public static readonly Asn1.ObjectId c2tnb239v2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 12);
		public static readonly Asn1.ObjectId c2tnb239v3 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 13);
		public static readonly Asn1.ObjectId c2onb239v4 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 14);
		public static readonly Asn1.ObjectId c2onb239v5 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 15);
		public static readonly Asn1.ObjectId c2pnb272w1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 16);
		public static readonly Asn1.ObjectId c2pnb304w1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 17);
		public static readonly Asn1.ObjectId c2tnb359v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 18);
		public static readonly Asn1.ObjectId c2pnb368w1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 19);
		public static readonly Asn1.ObjectId c2tnb431r1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.c_TwoCurve, 20);
		public static readonly Asn1.ObjectId primeCurve = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.ellipticCurve, 1 /* prime */);
		public static readonly Asn1.ObjectId prime192v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 1);
		public static readonly Asn1.ObjectId prime192v2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 2);
		public static readonly Asn1.ObjectId prime192v3 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 3);
		public static readonly Asn1.ObjectId prime239v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 4);
		public static readonly Asn1.ObjectId prime239v2 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 5);
		public static readonly Asn1.ObjectId prime239v3 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 6);
		public static readonly Asn1.ObjectId prime256v1 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.ANSI_X9_62._DefinedValues.primeCurve, 7);
	}

	public partial class FieldID : Asn1.Construct
	{
		public Asn1.ObjectId fieldType;
		public Asn1.IIdentifiableType parameters;
		public byte[] _rawparameters;

		public static FieldID Create(Asn1F.AsnReader Reader)
		{
			FieldID _Result = new FieldID();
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
			this.fieldType = ReadObjectId(Reader);
			this._rawparameters = ReadEncoded(Reader);

			Reader.ThrowIfNotEmpty();

			this.parameters = DecodeIdentifiable<Asn1.IIdentifiableType>(this.fieldType, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FieldID _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FieldID();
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
				WriteObjectId(Writer, this.fieldType);
				WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FieldID _Typed)) return false;
			if (this.GetType() == typeof(FieldID) && Object.GetType() != typeof(FieldID)) return Object.Equals(this);
			if (!AreEqual(this.fieldType, _Typed.fieldType)) return false;
			if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.fieldType);
			return _Result;
		}
	}

	public partial class ECDSA_Sig_Value : Asn1.Construct
	{
		public System.Numerics.BigInteger r;
		public System.Numerics.BigInteger s;

		public static ECDSA_Sig_Value Create(Asn1F.AsnReader Reader)
		{
			ECDSA_Sig_Value _Result = new ECDSA_Sig_Value();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ECDSA_Sig_Value _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ECDSA_Sig_Value();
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
	}

	public partial class Characteristic_two : Asn1.Construct
	{
		public System.Numerics.BigInteger m;
		public Asn1.ObjectId basis;
		public Asn1.IIdentifiableType parameters;
		public byte[] _rawparameters;

		public static Characteristic_two Create(Asn1F.AsnReader Reader)
		{
			Characteristic_two _Result = new Characteristic_two();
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
			this.m = ReadInteger(Reader);
			this.basis = ReadObjectId(Reader);
			this._rawparameters = ReadEncoded(Reader);

			Reader.ThrowIfNotEmpty();

			this.parameters = DecodeIdentifiable<Asn1.IIdentifiableType>(this.basis, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Characteristic_two _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Characteristic_two();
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
				WriteInteger(Writer, this.m);
				WriteObjectId(Writer, this.basis);
				WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Characteristic_two _Typed)) return false;
			if (this.GetType() == typeof(Characteristic_two) && Object.GetType() != typeof(Characteristic_two)) return Object.Equals(this);
			if (!AreEqual(this.m, _Typed.m)) return false;
			if (!AreEqual(this.basis, _Typed.basis)) return false;
			if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.m);
			_Result ^= _Result << 5 ^ CalcHashCode(this.basis);
			return _Result;
		}
	}

	public partial class Pentanomial : Asn1.Construct
	{
		public System.Numerics.BigInteger k1;
		public System.Numerics.BigInteger k2;
		public System.Numerics.BigInteger k3;

		public static Pentanomial Create(Asn1F.AsnReader Reader)
		{
			Pentanomial _Result = new Pentanomial();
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
			this.k1 = ReadInteger(Reader);
			this.k2 = ReadInteger(Reader);
			this.k3 = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Pentanomial _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Pentanomial();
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
				WriteInteger(Writer, this.k1);
				WriteInteger(Writer, this.k2);
				WriteInteger(Writer, this.k3);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Pentanomial _Typed)) return false;
			if (this.GetType() == typeof(Pentanomial) && Object.GetType() != typeof(Pentanomial)) return Object.Equals(this);
			if (!AreEqual(this.k1, _Typed.k1)) return false;
			if (!AreEqual(this.k2, _Typed.k2)) return false;
			if (!AreEqual(this.k3, _Typed.k3)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.k1);
			_Result ^= _Result << 5 ^ CalcHashCode(this.k2);
			_Result ^= _Result << 5 ^ CalcHashCode(this.k3);
			return _Result;
		}
	}

	public partial class Parameters : Asn1.Construct
	{
		public enum _Options
		{
			ecParameters,
			namedCurve,
			implicitlyCA
		}

		public _Options _choice;
		public ECParameters ecParameters;
		public Asn1.ObjectId namedCurve;
		public object implicitlyCA;

		public static Parameters Create(Asn1F.AsnReader Reader)
		{
			Parameters _Result = new Parameters();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.ecParameters = ECParameters.Create(Reader);
					this._choice = _Options.ecParameters;
					break;

				case 6: // ObjectIdentifier
					this.namedCurve = ReadObjectId(Reader);
					this._choice = _Options.namedCurve;
					break;

				case 5: // Null
					this.implicitlyCA = ReadNull(Reader);
					this._choice = _Options.implicitlyCA;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Parameters _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 6:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Parameters();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.ecParameters:
					if (!(this.ecParameters is null))
						this.ecParameters.Write(Writer);
					break;

				case _Options.namedCurve:
					if (!(this.namedCurve is null))
						WriteObjectId(Writer, this.namedCurve);
					break;

				case _Options.implicitlyCA:
					WriteNull(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Parameters _Typed)) return false;
			if (this.GetType() == typeof(Parameters) && Object.GetType() != typeof(Parameters)) return Object.Equals(this);
			if (!AreEqual(this.ecParameters, _Typed.ecParameters)) return false;
			if (!AreEqual(this.namedCurve, _Typed.namedCurve)) return false;
			if (!AreEqual(this.implicitlyCA, _Typed.implicitlyCA)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ecParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.namedCurve);
			_Result ^= _Result << 5 ^ CalcHashCode(this.implicitlyCA);
			return _Result;
		}
	}

	public partial class ECParameters : Asn1.Construct
	{
		public ECPVer version;
		public FieldID fieldID;
		public Curve curve;
		public byte[] @base;
		public System.Numerics.BigInteger order;
		public System.Numerics.BigInteger? cofactor;

		public static ECParameters Create(Asn1F.AsnReader Reader)
		{
			ECParameters _Result = new ECParameters();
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
			this.version = ReadEnumeration<ECPVer>(Reader);
			this.fieldID = FieldID.Create(Reader);
			this.curve = Curve.Create(Reader);
			this.@base = ReadOctetString(Reader);
			this.order = ReadInteger(Reader);
			TryReadInteger(Reader, this.cofactor, out this.cofactor);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ECParameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ECParameters();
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
				this.fieldID.Write(Writer);
				this.curve.Write(Writer);
				WriteOctetString(Writer, this.@base);
				WriteInteger(Writer, this.order);
				if (this.cofactor.HasValue)
					WriteInteger(Writer, this.cofactor.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ECParameters _Typed)) return false;
			if (this.GetType() == typeof(ECParameters) && Object.GetType() != typeof(ECParameters)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.fieldID, _Typed.fieldID)) return false;
			if (!AreEqual(this.curve, _Typed.curve)) return false;
			if (!AreEqual(this.@base, _Typed.@base)) return false;
			if (!AreEqual(this.order, _Typed.order)) return false;
			if (!AreEqual(this.cofactor, _Typed.cofactor)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fieldID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.curve);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@base);
			_Result ^= _Result << 5 ^ CalcHashCode(this.order);
			_Result ^= _Result << 5 ^ CalcHashCode(this.cofactor);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ECPVer : long
	{
		ecpVer1 = 1
	}

	public partial class Curve : Asn1.Construct
	{
		public byte[] a;
		public byte[] b;
		public byte[] seed;

		public static Curve Create(Asn1F.AsnReader Reader)
		{
			Curve _Result = new Curve();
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
			this.a = ReadOctetString(Reader);
			this.b = ReadOctetString(Reader);
			TryReadBitString(Reader, this.seed, out this.seed);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Curve _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Curve();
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
				WriteOctetString(Writer, this.a);
				WriteOctetString(Writer, this.b);
				if (!(this.seed is null))
					WriteBitString(Writer, this.seed);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Curve _Typed)) return false;
			if (this.GetType() == typeof(Curve) && Object.GetType() != typeof(Curve)) return Object.Equals(this);
			if (!AreEqual(this.a, _Typed.a)) return false;
			if (!AreEqual(this.b, _Typed.b)) return false;
			if (!AreEqual(this.seed, _Typed.seed)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.a);
			_Result ^= _Result << 5 ^ CalcHashCode(this.b);
			_Result ^= _Result << 5 ^ CalcHashCode(this.seed);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
