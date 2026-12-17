using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-7.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_7
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId pkcs_7 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 7);
		public static readonly Asn1.ObjectId data = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_7._DefinedValues.pkcs_7, 1);
		public static readonly Asn1.ObjectId signedData = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_7._DefinedValues.pkcs_7, 2);
		public static readonly Asn1.ObjectId envelopedData = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_7._DefinedValues.pkcs_7, 3);
		public static readonly Asn1.ObjectId signedAndEnvelopedData = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_7._DefinedValues.pkcs_7, 4);
		public static readonly Asn1.ObjectId digestedData = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_7._DefinedValues.pkcs_7, 5);
		public static readonly Asn1.ObjectId encryptedData = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_7._DefinedValues.pkcs_7, 6);
	}

	public partial class ExtendedCertificateOrCertificate : Asn1.Construct
	{
		public enum _Options
		{
			certificate,
			extendedCertificate
		}

		public _Options _choice;
		public Certificate certificate;
		public ExtendedCertificate extendedCertificate;

		public static ExtendedCertificateOrCertificate Create(Asn1F.AsnReader Reader)
		{
			ExtendedCertificateOrCertificate _Result = new ExtendedCertificateOrCertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.certificate = Certificate.Create(Reader);
					this._choice = _Options.certificate;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.extendedCertificate = ReadConstructImplicit<ExtendedCertificate>(Reader, 0);
					this._choice = _Options.extendedCertificate;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtendedCertificateOrCertificate _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ExtendedCertificateOrCertificate();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.certificate:
					if (!(this.certificate is null))
						this.certificate.Write(Writer);
					break;

				case _Options.extendedCertificate:
					if (!(this.extendedCertificate is null))
						WriteConstructImplicit(Writer, 0, this.extendedCertificate);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtendedCertificateOrCertificate _Typed)) return false;
			if (this.GetType() == typeof(ExtendedCertificateOrCertificate) && Object.GetType() != typeof(ExtendedCertificateOrCertificate)) return Object.Equals(this);
			if (!AreEqual(this.certificate, _Typed.certificate)) return false;
			if (!AreEqual(this.extendedCertificate, _Typed.extendedCertificate)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extendedCertificate);
			return _Result;
		}
	}

	public partial class IssuerAndSerialNumber : Asn1.Construct
	{
		public Name issuer;
		public System.Numerics.BigInteger serialNumber;

		public static Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber _Result = new Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber();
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
			this.issuer = Name.Create(Reader);
			this.serialNumber = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber();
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
				this.issuer.Write(Writer);
				WriteInteger(Writer, this.serialNumber);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IssuerAndSerialNumber _Typed)) return false;
			if (this.GetType() == typeof(IssuerAndSerialNumber) && Object.GetType() != typeof(IssuerAndSerialNumber)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			return _Result;
		}
	}

	public partial class ContentInfo : Asn1.Construct
	{
		public Asn1.ObjectId contentType;
		public Asn1.IIdentifiableType content;
		public byte[] _rawcontent;

		public static Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo _Result = new Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo();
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
			this.contentType = ReadObjectId(Reader);
			TryReadEncodedExplicit(Reader, 0, this._rawcontent, out this._rawcontent);

			Reader.ThrowIfNotEmpty();

			this.content = DecodeIdentifiable<Asn1.IIdentifiableType>(this.contentType, this._rawcontent, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo();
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
				WriteObjectId(Writer, this.contentType);
				if (!(this.content is null) || !(this._rawcontent is null))
					WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.content, this._rawcontent, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContentInfo _Typed)) return false;
			if (this.GetType() == typeof(ContentInfo) && Object.GetType() != typeof(ContentInfo)) return Object.Equals(this);
			if (!AreEqual(this.contentType, _Typed.contentType)) return false;
			if (!AreEqualIdentifiable(this.content, this._rawcontent, _Typed.content, _Typed._rawcontent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
			return _Result;
		}
	}

	public partial class SignedData : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] digestAlgorithms;
		public Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo contentInfo;
		public ExtendedCertificateOrCertificate[] certificates;
		public CertificateList[] crls;
		public Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo[] signerInfos;

		public static SignedData Create(Asn1F.AsnReader Reader)
		{
			SignedData _Result = new SignedData();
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
			this.version = ReadInteger(Reader);
			this.digestAlgorithms = ReadSetOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));
			this.contentInfo = Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo.Create(Reader);
			TryReadArrayImplicit<ExtendedCertificateOrCertificate>(Reader, 0, (Asn1F.AsnReader _Reader1, out ExtendedCertificateOrCertificate _Item1) => ExtendedCertificateOrCertificate.TryCreate(_Reader1, out _Item1), this.certificates, out this.certificates);
			TryReadArrayImplicit<CertificateList>(Reader, 1, (Asn1F.AsnReader _Reader1, out CertificateList _Item1) => CertificateList.TryCreate(_Reader1, out _Item1), this.crls, out this.crls);
			this.signerInfos = ReadSetOf<Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo _Item1) => Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SignedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SignedData();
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
				WriteInteger(Writer, this.version);
				WriteSetOf(Writer, this.digestAlgorithms, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
				this.contentInfo.Write(Writer);
				if (!(this.certificates is null))
					WriteSetOfImplicit(Writer, 0, this.certificates, (Asn1F.AsnWriter _Writer1, ExtendedCertificateOrCertificate _Item1) => _Item1.Write(_Writer1));
				if (!(this.crls is null))
					WriteSetOfImplicit(Writer, 1, this.crls, (Asn1F.AsnWriter _Writer1, CertificateList _Item1) => _Item1.Write(_Writer1));
				WriteSetOf(Writer, this.signerInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignedData _Typed)) return false;
			if (this.GetType() == typeof(SignedData) && Object.GetType() != typeof(SignedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.digestAlgorithms, _Typed.digestAlgorithms)) return false;
			if (!AreEqual(this.contentInfo, _Typed.contentInfo)) return false;
			if (!AreEqual(this.certificates, _Typed.certificates)) return false;
			if (!AreEqual(this.crls, _Typed.crls)) return false;
			if (!AreEqual(this.signerInfos, _Typed.signerInfos)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithms);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signerInfos);
			return _Result;
		}
	}

	public partial class SignerInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber issuerAndSerialNumber;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] authenticatedAttributes;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestEncryptionAlgorithm;
		public byte[] encryptedDigest;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] unauthenticatedAttributes;

		public static Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo _Result = new Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo();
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
			this.version = ReadInteger(Reader);
			this.issuerAndSerialNumber = Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber.Create(Reader);
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.authenticatedAttributes, out this.authenticatedAttributes);
			this.digestEncryptionAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.encryptedDigest = ReadOctetString(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.unauthenticatedAttributes, out this.unauthenticatedAttributes);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo();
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
				WriteInteger(Writer, this.version);
				this.issuerAndSerialNumber.Write(Writer);
				this.digestAlgorithm.Write(Writer);
				if (!(this.authenticatedAttributes is null))
					WriteSetOfImplicit(Writer, 0, this.authenticatedAttributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				this.digestEncryptionAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.encryptedDigest);
				if (!(this.unauthenticatedAttributes is null))
					WriteSetOfImplicit(Writer, 1, this.unauthenticatedAttributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignerInfo _Typed)) return false;
			if (this.GetType() == typeof(SignerInfo) && Object.GetType() != typeof(SignerInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.issuerAndSerialNumber, _Typed.issuerAndSerialNumber)) return false;
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.authenticatedAttributes, _Typed.authenticatedAttributes)) return false;
			if (!AreEqual(this.digestEncryptionAlgorithm, _Typed.digestEncryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedDigest, _Typed.encryptedDigest)) return false;
			if (!AreEqual(this.unauthenticatedAttributes, _Typed.unauthenticatedAttributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerAndSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authenticatedAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedDigest);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unauthenticatedAttributes);
			return _Result;
		}
	}

	public partial class DigestInfo : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public byte[] digest;

		public static DigestInfo Create(Asn1F.AsnReader Reader)
		{
			DigestInfo _Result = new DigestInfo();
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
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.digest = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DigestInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DigestInfo();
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

	public partial class EnvelopedData : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public RecipientInfo[] recipientInfos;
		public EncryptedContentInfo encryptedContentInfo;

		public static EnvelopedData Create(Asn1F.AsnReader Reader)
		{
			EnvelopedData _Result = new EnvelopedData();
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
			this.version = ReadInteger(Reader);
			this.recipientInfos = ReadSetOf<RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out RecipientInfo _Item1) => RecipientInfo.TryCreate(_Reader1, out _Item1));
			this.encryptedContentInfo = EncryptedContentInfo.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EnvelopedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EnvelopedData();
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
				WriteInteger(Writer, this.version);
				WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, RecipientInfo _Item1) => _Item1.Write(_Writer1));
				this.encryptedContentInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EnvelopedData _Typed)) return false;
			if (this.GetType() == typeof(EnvelopedData) && Object.GetType() != typeof(EnvelopedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
			if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
			return _Result;
		}
	}

	public partial class EncryptedContentInfo : Asn1.Construct
	{
		public Asn1.ObjectId contentType;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier contentEncryptionAlgorithm;
		public byte[] encryptedContent;

		public static EncryptedContentInfo Create(Asn1F.AsnReader Reader)
		{
			EncryptedContentInfo _Result = new EncryptedContentInfo();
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
			this.contentType = ReadObjectId(Reader);
			this.contentEncryptionAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			TryReadOctetStringImplicit(Reader, 0, this.encryptedContent, out this.encryptedContent);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EncryptedContentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EncryptedContentInfo();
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
				WriteObjectId(Writer, this.contentType);
				this.contentEncryptionAlgorithm.Write(Writer);
				if (!(this.encryptedContent is null))
					WriteOctetStringImplicit(Writer, 0, this.encryptedContent);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedContentInfo _Typed)) return false;
			if (this.GetType() == typeof(EncryptedContentInfo) && Object.GetType() != typeof(EncryptedContentInfo)) return Object.Equals(this);
			if (!AreEqual(this.contentType, _Typed.contentType)) return false;
			if (!AreEqual(this.contentEncryptionAlgorithm, _Typed.contentEncryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedContent, _Typed.encryptedContent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContent);
			return _Result;
		}
	}

	public partial class RecipientInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber issuerAndSerialNumber;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier keyEncryptionAlgorithm;
		public byte[] encryptedKey;

		public static RecipientInfo Create(Asn1F.AsnReader Reader)
		{
			RecipientInfo _Result = new RecipientInfo();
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
			this.version = ReadInteger(Reader);
			this.issuerAndSerialNumber = Waher.Security.PKCS.Certificates.PKCS_7.IssuerAndSerialNumber.Create(Reader);
			this.keyEncryptionAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.encryptedKey = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RecipientInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RecipientInfo();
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
				WriteInteger(Writer, this.version);
				this.issuerAndSerialNumber.Write(Writer);
				this.keyEncryptionAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.encryptedKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RecipientInfo _Typed)) return false;
			if (this.GetType() == typeof(RecipientInfo) && Object.GetType() != typeof(RecipientInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.issuerAndSerialNumber, _Typed.issuerAndSerialNumber)) return false;
			if (!AreEqual(this.keyEncryptionAlgorithm, _Typed.keyEncryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedKey, _Typed.encryptedKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerAndSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedKey);
			return _Result;
		}
	}

	public partial class SignedAndEnvelopedData : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public RecipientInfo[] recipientInfos;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] digestAlgorithms;
		public EncryptedContentInfo encryptedContentInfo;
		public ExtendedCertificateOrCertificate[] certificates;
		public CertificateList[] crls;
		public Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo[] signerInfos;

		public static SignedAndEnvelopedData Create(Asn1F.AsnReader Reader)
		{
			SignedAndEnvelopedData _Result = new SignedAndEnvelopedData();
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
			this.version = ReadInteger(Reader);
			this.recipientInfos = ReadSetOf<RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out RecipientInfo _Item1) => RecipientInfo.TryCreate(_Reader1, out _Item1));
			this.digestAlgorithms = ReadSetOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));
			this.encryptedContentInfo = EncryptedContentInfo.Create(Reader);
			TryReadArrayImplicit<ExtendedCertificateOrCertificate>(Reader, 0, (Asn1F.AsnReader _Reader1, out ExtendedCertificateOrCertificate _Item1) => ExtendedCertificateOrCertificate.TryCreate(_Reader1, out _Item1), this.certificates, out this.certificates);
			TryReadArrayImplicit<CertificateList>(Reader, 1, (Asn1F.AsnReader _Reader1, out CertificateList _Item1) => CertificateList.TryCreate(_Reader1, out _Item1), this.crls, out this.crls);
			this.signerInfos = ReadSetOf<Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo _Item1) => Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SignedAndEnvelopedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SignedAndEnvelopedData();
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
				WriteInteger(Writer, this.version);
				WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, RecipientInfo _Item1) => _Item1.Write(_Writer1));
				WriteSetOf(Writer, this.digestAlgorithms, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
				this.encryptedContentInfo.Write(Writer);
				if (!(this.certificates is null))
					WriteSetOfImplicit(Writer, 0, this.certificates, (Asn1F.AsnWriter _Writer1, ExtendedCertificateOrCertificate _Item1) => _Item1.Write(_Writer1));
				if (!(this.crls is null))
					WriteSetOfImplicit(Writer, 1, this.crls, (Asn1F.AsnWriter _Writer1, CertificateList _Item1) => _Item1.Write(_Writer1));
				WriteSetOf(Writer, this.signerInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKCS_7.SignerInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignedAndEnvelopedData _Typed)) return false;
			if (this.GetType() == typeof(SignedAndEnvelopedData) && Object.GetType() != typeof(SignedAndEnvelopedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
			if (!AreEqual(this.digestAlgorithms, _Typed.digestAlgorithms)) return false;
			if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
			if (!AreEqual(this.certificates, _Typed.certificates)) return false;
			if (!AreEqual(this.crls, _Typed.crls)) return false;
			if (!AreEqual(this.signerInfos, _Typed.signerInfos)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithms);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signerInfos);
			return _Result;
		}
	}

	public partial class DigestedData : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo contentInfo;
		public byte[] digest;

		public static DigestedData Create(Asn1F.AsnReader Reader)
		{
			DigestedData _Result = new DigestedData();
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
			this.version = ReadInteger(Reader);
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.contentInfo = Waher.Security.PKCS.Certificates.PKCS_7.ContentInfo.Create(Reader);
			this.digest = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DigestedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DigestedData();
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
				WriteInteger(Writer, this.version);
				this.digestAlgorithm.Write(Writer);
				this.contentInfo.Write(Writer);
				WriteOctetString(Writer, this.digest);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DigestedData _Typed)) return false;
			if (this.GetType() == typeof(DigestedData) && Object.GetType() != typeof(DigestedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.contentInfo, _Typed.contentInfo)) return false;
			if (!AreEqual(this.digest, _Typed.digest)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digest);
			return _Result;
		}
	}

	public partial class EncryptedData : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public EncryptedContentInfo encryptedContentInfo;

		public static Waher.Security.PKCS.Certificates.PKCS_7.EncryptedData Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_7.EncryptedData _Result = new Waher.Security.PKCS.Certificates.PKCS_7.EncryptedData();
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
			this.version = ReadInteger(Reader);
			this.encryptedContentInfo = EncryptedContentInfo.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_7.EncryptedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_7.EncryptedData();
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
				WriteInteger(Writer, this.version);
				this.encryptedContentInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedData _Typed)) return false;
			if (this.GetType() == typeof(EncryptedData) && Object.GetType() != typeof(EncryptedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
			return _Result;
		}
	}

	public partial class ExtendedCertificate : Asn1.Construct
	{
		public ExtendedCertificateInfo extendedCertificateInfo;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signatureAlgorithm;
		public byte[] signature;

		public static ExtendedCertificate Create(Asn1F.AsnReader Reader)
		{
			ExtendedCertificate _Result = new ExtendedCertificate();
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
			this.extendedCertificateInfo = ExtendedCertificateInfo.Create(Reader);
			this.signatureAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtendedCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ExtendedCertificate();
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
				this.extendedCertificateInfo.Write(Writer);
				this.signatureAlgorithm.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtendedCertificate _Typed)) return false;
			if (this.GetType() == typeof(ExtendedCertificate) && Object.GetType() != typeof(ExtendedCertificate)) return Object.Equals(this);
			if (!AreEqual(this.extendedCertificateInfo, _Typed.extendedCertificateInfo)) return false;
			if (!AreEqual(this.signatureAlgorithm, _Typed.signatureAlgorithm)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.extendedCertificateInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signatureAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}
	}

	public partial class ExtendedCertificateInfo : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public Certificate certificate;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] attributes;

		public static ExtendedCertificateInfo Create(Asn1F.AsnReader Reader)
		{
			ExtendedCertificateInfo _Result = new ExtendedCertificateInfo();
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
			this.version = ReadInteger(Reader);
			this.certificate = Certificate.Create(Reader);
			this.attributes = ReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtendedCertificateInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ExtendedCertificateInfo();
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
				WriteInteger(Writer, this.version);
				this.certificate.Write(Writer);
				WriteSetOf(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtendedCertificateInfo _Typed)) return false;
			if (this.GetType() == typeof(ExtendedCertificateInfo) && Object.GetType() != typeof(ExtendedCertificateInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.certificate, _Typed.certificate)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
