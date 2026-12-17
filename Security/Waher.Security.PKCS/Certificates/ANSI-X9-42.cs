using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\ANSI-X9-42.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.ANSI_X9_42
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId dhpublicnumber = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10046 /* ansi_x942 */, 2 /* number_type */, 1);
	}

	public partial class DomainParameters : Asn1.Construct
	{
		public System.Numerics.BigInteger p;
		public System.Numerics.BigInteger g;
		public System.Numerics.BigInteger q;
		public System.Numerics.BigInteger? j;
		public Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms validationParms;

		public static Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters _Result = new Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters();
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
			Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms.TryCreate(Reader, out this.validationParms);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.ANSI_X9_42.DomainParameters();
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
				if (!(this.validationParms is null))
					this.validationParms.Write(Writer);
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
			if (!AreEqual(this.validationParms, _Typed.validationParms)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.p);
			_Result ^= _Result << 5 ^ CalcHashCode(this.g);
			_Result ^= _Result << 5 ^ CalcHashCode(this.q);
			_Result ^= _Result << 5 ^ CalcHashCode(this.j);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validationParms);
			return _Result;
		}
	}

	public partial class ValidationParms : Asn1.Construct
	{
		public byte[] seed;
		public System.Numerics.BigInteger pgenCounter;

		public static Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms _Result = new Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.ANSI_X9_42.ValidationParms();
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
			if (!(Object is ValidationParms _Typed)) return false;
			if (this.GetType() == typeof(ValidationParms) && Object.GetType() != typeof(ValidationParms)) return Object.Equals(this);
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
