using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIXAlgs_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.EllipticCurves\Definitions\Asn1\ECPrivateKey.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.EllipticCurves.Definitions.ECPrivateKey
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.SingleValue<ECPrivateKey.versionEnum>(ECPrivateKey.versionEnum.ecPrivkeyVer1);
	}

	public partial class ECPrivateKey : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			ecPrivkeyVer1 = 1
		}

		public versionEnum version;
		public byte[] privateKey;
		public ECParameters parameters;
		public byte[] publicKey;

		public static ECPrivateKey Create(Asn1F.AsnReader Reader)
		{
			ECPrivateKey _Result = new ECPrivateKey();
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
			this.privateKey = ReadOctetString(Reader);
			TryReadConstructExplicit<ECParameters>(Reader, 0, this.parameters, out this.parameters);
			TryReadBitStringExplicit(Reader, 1, this.publicKey, out this.publicKey);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ECPrivateKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ECPrivateKey();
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
				WriteOctetString(Writer, this.privateKey);
				if (!(this.parameters is null))
					WriteConstructExplicit(Writer, 0, this.parameters);
				if (!(this.publicKey is null))
					WriteBitStringExplicit(Writer, 1, this.publicKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ECPrivateKey _Typed)) return false;
			if (this.GetType() == typeof(ECPrivateKey) && Object.GetType() != typeof(ECPrivateKey)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.privateKey, _Typed.privateKey)) return false;
			if (!AreEqual(this.parameters, _Typed.parameters)) return false;
			if (!AreEqual(this.publicKey, _Typed.publicKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.parameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicKey);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
