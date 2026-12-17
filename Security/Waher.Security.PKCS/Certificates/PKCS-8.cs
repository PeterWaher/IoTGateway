using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.PKCS5v2_1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-8.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_8
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.AllValues();
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] PrivateKeyAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
		};
		public static Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[] KeyEncryptionAlgorithms = new Waher.Security.PKCS.Certificates.TYPE_IDENTIFIER[]
		{
		};
	}

	public partial class PrivateKeyInfo : Waher.Security.PKCS.Certificates.PKCS_12.BAG_TYPE_Type
	{
		public Waher.Security.PKCS.Certificates.PKCS_8.Version version;
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier privateKeyAlgorithm;
		public byte[] privateKey;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] attributes;

		public static PrivateKeyInfo Create(Asn1F.AsnReader Reader)
		{
			PrivateKeyInfo _Result = new PrivateKeyInfo();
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
			this.version = ReadEnumeration<Waher.Security.PKCS.Certificates.PKCS_8.Version>(Reader);
			if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
				throw new Asn1F.AsnContentException("version out of bounds.");
			this.privateKeyAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
			this.privateKey = ReadOctetString(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.attributes, out this.attributes);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivateKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivateKeyInfo();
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
				this.privateKeyAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.privateKey);
				if (!(this.attributes is null))
					WriteSetOfImplicit(Writer, 0, this.attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivateKeyInfo _Typed)) return false;
			if (this.GetType() == typeof(PrivateKeyInfo) && Object.GetType() != typeof(PrivateKeyInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.privateKeyAlgorithm, _Typed.privateKeyAlgorithm)) return false;
			if (!AreEqual(this.privateKey, _Typed.privateKey)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKeyAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privateKey);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.12.10.1.1":   // keyBag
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
	public enum Version : long
	{
		v1 = 0
	}

	public partial class EncryptedPrivateKeyInfo : Waher.Security.PKCS.Certificates.PKCS_12.BAG_TYPE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier encryptionAlgorithm;
		public byte[] encryptedData;

		public static EncryptedPrivateKeyInfo Create(Asn1F.AsnReader Reader)
		{
			EncryptedPrivateKeyInfo _Result = new EncryptedPrivateKeyInfo();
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
			this.encryptionAlgorithm = Waher.Security.PKCS.Certificates.PKCS5v2_1.AlgorithmIdentifier.Create(Reader);
			this.encryptedData = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EncryptedPrivateKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EncryptedPrivateKeyInfo();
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
				this.encryptionAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.encryptedData);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedPrivateKeyInfo _Typed)) return false;
			if (this.GetType() == typeof(EncryptedPrivateKeyInfo) && Object.GetType() != typeof(EncryptedPrivateKeyInfo)) return Object.Equals(this);
			if (!AreEqual(this.encryptionAlgorithm, _Typed.encryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedData, _Typed.encryptedData)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedData);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.12.10.1.2":   // pkcs8ShroudedKeyBag
				case "1.2.840.113549.1.9.25.2":   // encryptedPrivateKeyInfo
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
