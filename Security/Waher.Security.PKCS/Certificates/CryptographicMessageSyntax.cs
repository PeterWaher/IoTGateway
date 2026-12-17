using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\CryptographicMessageSyntax.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.CryptographicMessageSyntax
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId sha_1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 14 /* oiw */, 3 /* secsig */, 2 /* algorithm */, 26);
		public static readonly Asn1.ObjectId md5 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 2 /* digestAlgorithm */, 5);
		public static readonly Asn1.ObjectId id_dsa_with_sha1 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10040 /* x9_57 */, 4 /* x9cm */, 3);
		public static readonly Asn1.ObjectId rsaEncryption = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 1 /* pkcs_1 */, 1);
		public static readonly Asn1.ObjectId dh_public_number = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10046 /* ansi_x942 */, 2 /* number_type */, 1);
		public static readonly Asn1.ObjectId id_alg_ESDH = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs_9 */, 16 /* smime */, 3 /* alg */, 5);
		public static readonly Asn1.ObjectId id_alg_CMS3DESwrap = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs_9 */, 16 /* smime */, 3 /* alg */, 6);
		public static readonly Asn1.ObjectId id_alg_CMSRC2wrap = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs_9 */, 16 /* smime */, 3 /* alg */, 7);
		public static readonly Asn1.ObjectId des_ede3_cbc = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 3 /* encryptionAlgorithm */, 7);
		public static readonly Asn1.ObjectId rc2_cbc = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 3 /* encryptionAlgorithm */, 2);
		public static readonly Asn1.ObjectId hMAC_SHA1 = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* internet */, 5 /* security */, 5 /* mechanisms */, 8, 1, 2);
		public static readonly Asn1.ObjectId id_ct_contentInfo = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs_9 */, 16 /* smime */, 1 /* ct */, 6);
		public static readonly Asn1.ObjectId id_data = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 7 /* pkcs7 */, 1);
		public static readonly Asn1.ObjectId id_signedData = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 7 /* pkcs7 */, 2);
		public static readonly Asn1.ObjectId id_envelopedData = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 7 /* pkcs7 */, 3);
		public static readonly Asn1.ObjectId id_digestedData = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 7 /* pkcs7 */, 5);
		public static readonly Asn1.ObjectId id_encryptedData = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 7 /* pkcs7 */, 6);
		public static readonly Asn1.ObjectId id_ct_authData = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs_9 */, 16 /* smime */, 1 /* ct */, 2);
		public static readonly Asn1.ObjectId id_contentType = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs9 */, 3);
		public static readonly Asn1.ObjectId id_messageDigest = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs9 */, 4);
		public static readonly Asn1.ObjectId id_signingTime = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs9 */, 5);
		public static readonly Asn1.ObjectId id_countersignature = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9 /* pkcs9 */, 6);
		public static readonly Asn1.Construct.ISet attributesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet signedAttrsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet unsignedAttrsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet unprotectedAttrsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet authenticatedAttributesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet unauthenticatedAttributesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class ContentInfo : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId contentType;
		public Asn1.IIdentifiableType content;
		public byte[] _rawcontent;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ContentInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ContentInfo _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ContentInfo();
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
			this._rawcontent = ReadEncodedExplicit(Reader, 0);

			Reader.ThrowIfNotEmpty();

			this.content = DecodeIdentifiable<Asn1.IIdentifiableType>(this.contentType, this._rawcontent, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ContentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ContentInfo();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.9.25.5":   // pKCS7PDU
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

	public partial class SignedData : Asn1.Construct
	{
		public CMSVersion version;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] digestAlgorithms;
		public EncapsulatedContentInfo encapContentInfo;
		public CertificateChoices[] certificates;
		public CertificateList[] crls;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo[] signerInfos;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignedData Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignedData _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignedData();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.digestAlgorithms = ReadSetOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1));
			this.encapContentInfo = EncapsulatedContentInfo.Create(Reader);
			TryReadArrayImplicit<CertificateChoices>(Reader, 0, (Asn1F.AsnReader _Reader1, out CertificateChoices _Item1) => CertificateChoices.TryCreate(_Reader1, out _Item1), this.certificates, out this.certificates);
			TryReadArrayImplicit<CertificateList>(Reader, 1, (Asn1F.AsnReader _Reader1, out CertificateList _Item1) => CertificateList.TryCreate(_Reader1, out _Item1), this.crls, out this.crls);
			this.signerInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignedData();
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
				WriteSetOf(Writer, this.digestAlgorithms, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
				this.encapContentInfo.Write(Writer);
				if (!(this.certificates is null))
					WriteSetOfImplicit(Writer, 0, this.certificates, (Asn1F.AsnWriter _Writer1, CertificateChoices _Item1) => _Item1.Write(_Writer1));
				if (!(this.crls is null))
					WriteSetOfImplicit(Writer, 1, this.crls, (Asn1F.AsnWriter _Writer1, CertificateList _Item1) => _Item1.Write(_Writer1));
				WriteSetOf(Writer, this.signerInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignedData _Typed)) return false;
			if (this.GetType() == typeof(SignedData) && Object.GetType() != typeof(SignedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.digestAlgorithms, _Typed.digestAlgorithms)) return false;
			if (!AreEqual(this.encapContentInfo, _Typed.encapContentInfo)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.encapContentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signerInfos);
			return _Result;
		}
	}

	public partial class EncapsulatedContentInfo : Asn1.Construct
	{
		public Asn1.ObjectId eContentType;
		public byte[] eContent;

		public static EncapsulatedContentInfo Create(Asn1F.AsnReader Reader)
		{
			EncapsulatedContentInfo _Result = new EncapsulatedContentInfo();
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
			this.eContentType = ReadObjectId(Reader);
			TryReadOctetStringExplicit(Reader, 0, this.eContent, out this.eContent);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EncapsulatedContentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EncapsulatedContentInfo();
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
				WriteObjectId(Writer, this.eContentType);
				if (!(this.eContent is null))
					WriteOctetStringExplicit(Writer, 0, this.eContent);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncapsulatedContentInfo _Typed)) return false;
			if (this.GetType() == typeof(EncapsulatedContentInfo) && Object.GetType() != typeof(EncapsulatedContentInfo)) return Object.Equals(this);
			if (!AreEqual(this.eContentType, _Typed.eContentType)) return false;
			if (!AreEqual(this.eContent, _Typed.eContent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.eContentType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.eContent);
			return _Result;
		}
	}

	public partial class SignerInfo : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public CMSVersion version;
		public SignerIdentifier sid;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] signedAttrs;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signatureAlgorithm;
		public byte[] signature;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] unsignedAttrs;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.sid = SignerIdentifier.Create(Reader);
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1), this.signedAttrs, out this.signedAttrs);
			if (!(this.signedAttrs is null))
			{
				if (!(Asn1.Construct.CheckSize(this.signedAttrs, _DefinedValues.signedAttrsSize)))
					throw new Asn1F.AsnContentException("signedAttrs out of bounds.");
			}
			this.signatureAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadOctetString(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1), this.unsignedAttrs, out this.unsignedAttrs);
			if (!(this.unsignedAttrs is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unsignedAttrs, _DefinedValues.unsignedAttrsSize)))
					throw new Asn1F.AsnContentException("unsignedAttrs out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo();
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
				this.sid.Write(Writer);
				this.digestAlgorithm.Write(Writer);
				if (!(this.signedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.signedAttrs, _DefinedValues.signedAttrsSize)))
						throw new Asn1F.AsnContentException("signedAttrs out of bounds.");
				}
				if (!(this.signedAttrs is null))
					WriteSetOfImplicit(Writer, 0, this.signedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
				this.signatureAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.signature);
				if (!(this.unsignedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unsignedAttrs, _DefinedValues.unsignedAttrsSize)))
						throw new Asn1F.AsnContentException("unsignedAttrs out of bounds.");
				}
				if (!(this.unsignedAttrs is null))
					WriteSetOfImplicit(Writer, 1, this.unsignedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignerInfo _Typed)) return false;
			if (this.GetType() == typeof(SignerInfo) && Object.GetType() != typeof(SignerInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.sid, _Typed.sid)) return false;
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.signedAttrs, _Typed.signedAttrs)) return false;
			if (!AreEqual(this.signatureAlgorithm, _Typed.signatureAlgorithm)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.unsignedAttrs, _Typed.unsignedAttrs)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signedAttrs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signatureAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unsignedAttrs);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.9.6":   // counterSignature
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

	public partial class SignerIdentifier : Asn1.Construct
	{
		public enum _Options
		{
			issuerAndSerialNumber,
			subjectKeyIdentifier
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber issuerAndSerialNumber;
		public byte[] subjectKeyIdentifier;

		public static SignerIdentifier Create(Asn1F.AsnReader Reader)
		{
			SignerIdentifier _Result = new SignerIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.issuerAndSerialNumber = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber.Create(Reader);
					this._choice = _Options.issuerAndSerialNumber;
					break;

				case 128: // CONTEXT SPECIFIC [0]
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.subjectKeyIdentifier = ReadOctetStringImplicit(Reader, 0);
					this._choice = _Options.subjectKeyIdentifier;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SignerIdentifier _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 128:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SignerIdentifier();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.issuerAndSerialNumber:
					if (!(this.issuerAndSerialNumber is null))
						this.issuerAndSerialNumber.Write(Writer);
					break;

				case _Options.subjectKeyIdentifier:
					if (!(this.subjectKeyIdentifier is null))
						WriteOctetStringImplicit(Writer, 0, this.subjectKeyIdentifier);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignerIdentifier _Typed)) return false;
			if (this.GetType() == typeof(SignerIdentifier) && Object.GetType() != typeof(SignerIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.issuerAndSerialNumber, _Typed.issuerAndSerialNumber)) return false;
			if (!AreEqual(this.subjectKeyIdentifier, _Typed.subjectKeyIdentifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerAndSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdentifier);
			return _Result;
		}
	}

	public partial class Attribute : Asn1.Construct
	{
		public Asn1.ObjectId attrType;
		public object[] attrValues;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute();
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
			this.attrType = ReadObjectId(Reader);
			this.attrValues = ReadSetOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute();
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
				WriteObjectId(Writer, this.attrType);
				WriteSetOf(Writer, this.attrValues, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Attribute _Typed)) return false;
			if (this.GetType() == typeof(Attribute) && Object.GetType() != typeof(Attribute)) return Object.Equals(this);
			if (!AreEqual(this.attrType, _Typed.attrType)) return false;
			if (!AreEqual(this.attrValues, _Typed.attrValues)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attrType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attrValues);
			return _Result;
		}
	}

	public partial class EnvelopedData : Asn1.Construct
	{
		public CMSVersion version;
		public OriginatorInfo originatorInfo;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo encryptedContentInfo;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] unprotectedAttrs;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
			this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
			this.encryptedContentInfo = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo.Create(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
			if (!(this.unprotectedAttrs is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize)))
					throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EnvelopedData();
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
				if (!(this.originatorInfo is null))
					WriteConstructImplicit(Writer, 0, this.originatorInfo);
				WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
				this.encryptedContentInfo.Write(Writer);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}
				if (!(this.unprotectedAttrs is null))
					WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EnvelopedData _Typed)) return false;
			if (this.GetType() == typeof(EnvelopedData) && Object.GetType() != typeof(EnvelopedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
			if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
			if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
			if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
			return _Result;
		}
	}

	public partial class OriginatorInfo : Asn1.Construct
	{
		public CertificateChoices[] certs;
		public CertificateList[] crls;

		public static OriginatorInfo Create(Asn1F.AsnReader Reader)
		{
			OriginatorInfo _Result = new OriginatorInfo();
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
			TryReadArrayImplicit<CertificateChoices>(Reader, 0, (Asn1F.AsnReader _Reader1, out CertificateChoices _Item1) => CertificateChoices.TryCreate(_Reader1, out _Item1), this.certs, out this.certs);
			TryReadArrayImplicit<CertificateList>(Reader, 1, (Asn1F.AsnReader _Reader1, out CertificateList _Item1) => CertificateList.TryCreate(_Reader1, out _Item1), this.crls, out this.crls);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OriginatorInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OriginatorInfo();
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
				if (!(this.certs is null))
					WriteSetOfImplicit(Writer, 0, this.certs, (Asn1F.AsnWriter _Writer1, CertificateChoices _Item1) => _Item1.Write(_Writer1));
				if (!(this.crls is null))
					WriteSetOfImplicit(Writer, 1, this.crls, (Asn1F.AsnWriter _Writer1, CertificateList _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OriginatorInfo _Typed)) return false;
			if (this.GetType() == typeof(OriginatorInfo) && Object.GetType() != typeof(OriginatorInfo)) return Object.Equals(this);
			if (!AreEqual(this.certs, _Typed.certs)) return false;
			if (!AreEqual(this.crls, _Typed.crls)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crls);
			return _Result;
		}
	}

	public partial class EncryptedContentInfo : Asn1.Construct
	{
		public Asn1.ObjectId contentType;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier contentEncryptionAlgorithm;
		public byte[] encryptedContent;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo();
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
		public enum _Options
		{
			ktri,
			kari,
			kekri
		}

		public _Options _choice;
		public KeyTransRecipientInfo ktri;
		public KeyAgreeRecipientInfo kari;
		public KEKRecipientInfo kekri;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.ktri = KeyTransRecipientInfo.Create(Reader);
					this._choice = _Options.ktri;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.kari = ReadConstructImplicit<KeyAgreeRecipientInfo>(Reader, 1);
					this._choice = _Options.kari;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.kekri = ReadConstructImplicit<KEKRecipientInfo>(Reader, 2);
					this._choice = _Options.kekri;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 161:
				case 162:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.ktri:
					if (!(this.ktri is null))
						this.ktri.Write(Writer);
					break;

				case _Options.kari:
					if (!(this.kari is null))
						WriteConstructImplicit(Writer, 1, this.kari);
					break;

				case _Options.kekri:
					if (!(this.kekri is null))
						WriteConstructImplicit(Writer, 2, this.kekri);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RecipientInfo _Typed)) return false;
			if (this.GetType() == typeof(RecipientInfo) && Object.GetType() != typeof(RecipientInfo)) return Object.Equals(this);
			if (!AreEqual(this.ktri, _Typed.ktri)) return false;
			if (!AreEqual(this.kari, _Typed.kari)) return false;
			if (!AreEqual(this.kekri, _Typed.kekri)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ktri);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kari);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kekri);
			return _Result;
		}
	}

	public partial class KeyTransRecipientInfo : Asn1.Construct
	{
		public CMSVersion version;
		public RecipientIdentifier rid;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier keyEncryptionAlgorithm;
		public byte[] encryptedKey;

		public static KeyTransRecipientInfo Create(Asn1F.AsnReader Reader)
		{
			KeyTransRecipientInfo _Result = new KeyTransRecipientInfo();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.rid = RecipientIdentifier.Create(Reader);
			this.keyEncryptionAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.encryptedKey = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KeyTransRecipientInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KeyTransRecipientInfo();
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
				this.rid.Write(Writer);
				this.keyEncryptionAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.encryptedKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KeyTransRecipientInfo _Typed)) return false;
			if (this.GetType() == typeof(KeyTransRecipientInfo) && Object.GetType() != typeof(KeyTransRecipientInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.rid, _Typed.rid)) return false;
			if (!AreEqual(this.keyEncryptionAlgorithm, _Typed.keyEncryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedKey, _Typed.encryptedKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedKey);
			return _Result;
		}
	}

	public partial class RecipientIdentifier : Asn1.Construct
	{
		public enum _Options
		{
			issuerAndSerialNumber,
			subjectKeyIdentifier
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber issuerAndSerialNumber;
		public byte[] subjectKeyIdentifier;

		public static RecipientIdentifier Create(Asn1F.AsnReader Reader)
		{
			RecipientIdentifier _Result = new RecipientIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.issuerAndSerialNumber = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber.Create(Reader);
					this._choice = _Options.issuerAndSerialNumber;
					break;

				case 128: // CONTEXT SPECIFIC [0]
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.subjectKeyIdentifier = ReadOctetStringImplicit(Reader, 0);
					this._choice = _Options.subjectKeyIdentifier;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RecipientIdentifier _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 128:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new RecipientIdentifier();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.issuerAndSerialNumber:
					if (!(this.issuerAndSerialNumber is null))
						this.issuerAndSerialNumber.Write(Writer);
					break;

				case _Options.subjectKeyIdentifier:
					if (!(this.subjectKeyIdentifier is null))
						WriteOctetStringImplicit(Writer, 0, this.subjectKeyIdentifier);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RecipientIdentifier _Typed)) return false;
			if (this.GetType() == typeof(RecipientIdentifier) && Object.GetType() != typeof(RecipientIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.issuerAndSerialNumber, _Typed.issuerAndSerialNumber)) return false;
			if (!AreEqual(this.subjectKeyIdentifier, _Typed.subjectKeyIdentifier)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerAndSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdentifier);
			return _Result;
		}
	}

	public partial class KeyAgreeRecipientInfo : Asn1.Construct
	{
		public CMSVersion version;
		public OriginatorIdentifierOrKey originator;
		public byte[] ukm;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier keyEncryptionAlgorithm;
		public RecipientEncryptedKey[] recipientEncryptedKeys;

		public static KeyAgreeRecipientInfo Create(Asn1F.AsnReader Reader)
		{
			KeyAgreeRecipientInfo _Result = new KeyAgreeRecipientInfo();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.originator = ReadConstructExplicit<OriginatorIdentifierOrKey>(Reader, 0);
			TryReadOctetStringExplicit(Reader, 1, this.ukm, out this.ukm);
			this.keyEncryptionAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.recipientEncryptedKeys = ReadSequenceOf<RecipientEncryptedKey>(Reader, (Asn1F.AsnReader _Reader1, out RecipientEncryptedKey _Item1) => RecipientEncryptedKey.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KeyAgreeRecipientInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KeyAgreeRecipientInfo();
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
				WriteConstructExplicit(Writer, 0, this.originator);
				if (!(this.ukm is null))
					WriteOctetStringExplicit(Writer, 1, this.ukm);
				this.keyEncryptionAlgorithm.Write(Writer);
				WriteArray(Writer, this.recipientEncryptedKeys, (Asn1F.AsnWriter _Writer1, RecipientEncryptedKey _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KeyAgreeRecipientInfo _Typed)) return false;
			if (this.GetType() == typeof(KeyAgreeRecipientInfo) && Object.GetType() != typeof(KeyAgreeRecipientInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.originator, _Typed.originator)) return false;
			if (!AreEqual(this.ukm, _Typed.ukm)) return false;
			if (!AreEqual(this.keyEncryptionAlgorithm, _Typed.keyEncryptionAlgorithm)) return false;
			if (!AreEqual(this.recipientEncryptedKeys, _Typed.recipientEncryptedKeys)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.originator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ukm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipientEncryptedKeys);
			return _Result;
		}
	}

	public partial class OriginatorIdentifierOrKey : Asn1.Construct
	{
		public enum _Options
		{
			issuerAndSerialNumber,
			subjectKeyIdentifier,
			originatorKey
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber issuerAndSerialNumber;
		public byte[] subjectKeyIdentifier;
		public OriginatorPublicKey originatorKey;

		public static OriginatorIdentifierOrKey Create(Asn1F.AsnReader Reader)
		{
			OriginatorIdentifierOrKey _Result = new OriginatorIdentifierOrKey();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.issuerAndSerialNumber = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber.Create(Reader);
					this._choice = _Options.issuerAndSerialNumber;
					break;

				case 128: // CONTEXT SPECIFIC [0]
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.subjectKeyIdentifier = ReadOctetStringImplicit(Reader, 0);
					this._choice = _Options.subjectKeyIdentifier;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.originatorKey = ReadConstructImplicit<OriginatorPublicKey>(Reader, 1);
					this._choice = _Options.originatorKey;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OriginatorIdentifierOrKey _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 48:
				case 128:
				case 160:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new OriginatorIdentifierOrKey();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.issuerAndSerialNumber:
					if (!(this.issuerAndSerialNumber is null))
						this.issuerAndSerialNumber.Write(Writer);
					break;

				case _Options.subjectKeyIdentifier:
					if (!(this.subjectKeyIdentifier is null))
						WriteOctetStringImplicit(Writer, 0, this.subjectKeyIdentifier);
					break;

				case _Options.originatorKey:
					if (!(this.originatorKey is null))
						WriteConstructImplicit(Writer, 1, this.originatorKey);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OriginatorIdentifierOrKey _Typed)) return false;
			if (this.GetType() == typeof(OriginatorIdentifierOrKey) && Object.GetType() != typeof(OriginatorIdentifierOrKey)) return Object.Equals(this);
			if (!AreEqual(this.issuerAndSerialNumber, _Typed.issuerAndSerialNumber)) return false;
			if (!AreEqual(this.subjectKeyIdentifier, _Typed.subjectKeyIdentifier)) return false;
			if (!AreEqual(this.originatorKey, _Typed.originatorKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerAndSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.originatorKey);
			return _Result;
		}
	}

	public partial class OriginatorPublicKey : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithm;
		public byte[] publicKey;

		public static OriginatorPublicKey Create(Asn1F.AsnReader Reader)
		{
			OriginatorPublicKey _Result = new OriginatorPublicKey();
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
			this.algorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.publicKey = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OriginatorPublicKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OriginatorPublicKey();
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
				this.algorithm.Write(Writer);
				WriteBitString(Writer, this.publicKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OriginatorPublicKey _Typed)) return false;
			if (this.GetType() == typeof(OriginatorPublicKey) && Object.GetType() != typeof(OriginatorPublicKey)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqual(this.publicKey, _Typed.publicKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.publicKey);
			return _Result;
		}
	}

	public partial class RecipientEncryptedKey : Asn1.Construct
	{
		public KeyAgreeRecipientIdentifier rid;
		public byte[] encryptedKey;

		public static RecipientEncryptedKey Create(Asn1F.AsnReader Reader)
		{
			RecipientEncryptedKey _Result = new RecipientEncryptedKey();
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
			this.rid = KeyAgreeRecipientIdentifier.Create(Reader);
			this.encryptedKey = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RecipientEncryptedKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RecipientEncryptedKey();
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
				this.rid.Write(Writer);
				WriteOctetString(Writer, this.encryptedKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RecipientEncryptedKey _Typed)) return false;
			if (this.GetType() == typeof(RecipientEncryptedKey) && Object.GetType() != typeof(RecipientEncryptedKey)) return Object.Equals(this);
			if (!AreEqual(this.rid, _Typed.rid)) return false;
			if (!AreEqual(this.encryptedKey, _Typed.encryptedKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedKey);
			return _Result;
		}
	}

	public partial class KeyAgreeRecipientIdentifier : Asn1.Construct
	{
		public enum _Options
		{
			issuerAndSerialNumber,
			rKeyId
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber issuerAndSerialNumber;
		public RecipientKeyIdentifier rKeyId;

		public static KeyAgreeRecipientIdentifier Create(Asn1F.AsnReader Reader)
		{
			KeyAgreeRecipientIdentifier _Result = new KeyAgreeRecipientIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.issuerAndSerialNumber = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber.Create(Reader);
					this._choice = _Options.issuerAndSerialNumber;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.rKeyId = ReadConstructImplicit<RecipientKeyIdentifier>(Reader, 0);
					this._choice = _Options.rKeyId;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KeyAgreeRecipientIdentifier _Result)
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

			_Result = new KeyAgreeRecipientIdentifier();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.issuerAndSerialNumber:
					if (!(this.issuerAndSerialNumber is null))
						this.issuerAndSerialNumber.Write(Writer);
					break;

				case _Options.rKeyId:
					if (!(this.rKeyId is null))
						WriteConstructImplicit(Writer, 0, this.rKeyId);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KeyAgreeRecipientIdentifier _Typed)) return false;
			if (this.GetType() == typeof(KeyAgreeRecipientIdentifier) && Object.GetType() != typeof(KeyAgreeRecipientIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.issuerAndSerialNumber, _Typed.issuerAndSerialNumber)) return false;
			if (!AreEqual(this.rKeyId, _Typed.rKeyId)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerAndSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rKeyId);
			return _Result;
		}
	}

	public partial class RecipientKeyIdentifier : Asn1.Construct
	{
		public byte[] subjectKeyIdentifier;
		public System.DateTimeOffset? date;
		public OtherKeyAttribute other;

		public static RecipientKeyIdentifier Create(Asn1F.AsnReader Reader)
		{
			RecipientKeyIdentifier _Result = new RecipientKeyIdentifier();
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
			this.subjectKeyIdentifier = ReadOctetString(Reader);
			TryReadGeneralizedTime(Reader, this.date, out this.date);
			OtherKeyAttribute.TryCreate(Reader, out this.other);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RecipientKeyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RecipientKeyIdentifier();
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
				WriteOctetString(Writer, this.subjectKeyIdentifier);
				if (this.date.HasValue)
					WriteGeneralizedTime(Writer, this.date.Value);
				if (!(this.other is null))
					this.other.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RecipientKeyIdentifier _Typed)) return false;
			if (this.GetType() == typeof(RecipientKeyIdentifier) && Object.GetType() != typeof(RecipientKeyIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.subjectKeyIdentifier, _Typed.subjectKeyIdentifier)) return false;
			if (!AreEqual(this.date, _Typed.date)) return false;
			if (!AreEqual(this.other, _Typed.other)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectKeyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.date);
			_Result ^= _Result << 5 ^ CalcHashCode(this.other);
			return _Result;
		}
	}

	public partial class KEKRecipientInfo : Asn1.Construct
	{
		public CMSVersion version;
		public KEKIdentifier kekid;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier keyEncryptionAlgorithm;
		public byte[] encryptedKey;

		public static KEKRecipientInfo Create(Asn1F.AsnReader Reader)
		{
			KEKRecipientInfo _Result = new KEKRecipientInfo();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.kekid = KEKIdentifier.Create(Reader);
			this.keyEncryptionAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.encryptedKey = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEKRecipientInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEKRecipientInfo();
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
				this.kekid.Write(Writer);
				this.keyEncryptionAlgorithm.Write(Writer);
				WriteOctetString(Writer, this.encryptedKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEKRecipientInfo _Typed)) return false;
			if (this.GetType() == typeof(KEKRecipientInfo) && Object.GetType() != typeof(KEKRecipientInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.kekid, _Typed.kekid)) return false;
			if (!AreEqual(this.keyEncryptionAlgorithm, _Typed.keyEncryptionAlgorithm)) return false;
			if (!AreEqual(this.encryptedKey, _Typed.encryptedKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kekid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyEncryptionAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedKey);
			return _Result;
		}
	}

	public partial class KEKIdentifier : Asn1.Construct
	{
		public byte[] keyIdentifier;
		public System.DateTimeOffset? date;
		public OtherKeyAttribute other;

		public static KEKIdentifier Create(Asn1F.AsnReader Reader)
		{
			KEKIdentifier _Result = new KEKIdentifier();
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
			this.keyIdentifier = ReadOctetString(Reader);
			TryReadGeneralizedTime(Reader, this.date, out this.date);
			OtherKeyAttribute.TryCreate(Reader, out this.other);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEKIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEKIdentifier();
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
				WriteOctetString(Writer, this.keyIdentifier);
				if (this.date.HasValue)
					WriteGeneralizedTime(Writer, this.date.Value);
				if (!(this.other is null))
					this.other.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEKIdentifier _Typed)) return false;
			if (this.GetType() == typeof(KEKIdentifier) && Object.GetType() != typeof(KEKIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.keyIdentifier, _Typed.keyIdentifier)) return false;
			if (!AreEqual(this.date, _Typed.date)) return false;
			if (!AreEqual(this.other, _Typed.other)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.date);
			_Result ^= _Result << 5 ^ CalcHashCode(this.other);
			return _Result;
		}
	}

	public partial class DigestedData : Asn1.Construct
	{
		public CMSVersion version;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public EncapsulatedContentInfo encapContentInfo;
		public byte[] digest;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.DigestedData Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.DigestedData _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.DigestedData();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.encapContentInfo = EncapsulatedContentInfo.Create(Reader);
			this.digest = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.DigestedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.DigestedData();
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
				this.digestAlgorithm.Write(Writer);
				this.encapContentInfo.Write(Writer);
				WriteOctetString(Writer, this.digest);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DigestedData _Typed)) return false;
			if (this.GetType() == typeof(DigestedData) && Object.GetType() != typeof(DigestedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.encapContentInfo, _Typed.encapContentInfo)) return false;
			if (!AreEqual(this.digest, _Typed.digest)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encapContentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digest);
			return _Result;
		}
	}

	public partial class EncryptedData : Asn1.Construct
	{
		public CMSVersion version;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo encryptedContentInfo;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] unprotectedAttrs;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedData Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedData _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedData();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.encryptedContentInfo = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedContentInfo.Create(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1), this.unprotectedAttrs, out this.unprotectedAttrs);
			if (!(this.unprotectedAttrs is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize)))
					throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.EncryptedData();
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
				this.encryptedContentInfo.Write(Writer);
				if (!(this.unprotectedAttrs is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unprotectedAttrs, _DefinedValues.unprotectedAttrsSize)))
						throw new Asn1F.AsnContentException("unprotectedAttrs out of bounds.");
				}
				if (!(this.unprotectedAttrs is null))
					WriteSetOfImplicit(Writer, 1, this.unprotectedAttrs, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncryptedData _Typed)) return false;
			if (this.GetType() == typeof(EncryptedData) && Object.GetType() != typeof(EncryptedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.encryptedContentInfo, _Typed.encryptedContentInfo)) return false;
			if (!AreEqual(this.unprotectedAttrs, _Typed.unprotectedAttrs)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedContentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unprotectedAttrs);
			return _Result;
		}
	}

	public partial class AuthenticatedData : Asn1.Construct
	{
		public CMSVersion version;
		public OriginatorInfo originatorInfo;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo[] recipientInfos;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier macAlgorithm;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public EncapsulatedContentInfo encapContentInfo;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] authenticatedAttributes;
		public byte[] mac;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] unauthenticatedAttributes;

		public static AuthenticatedData Create(Asn1F.AsnReader Reader)
		{
			AuthenticatedData _Result = new AuthenticatedData();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			TryReadConstructImplicit<OriginatorInfo>(Reader, 0, this.originatorInfo, out this.originatorInfo);
			this.recipientInfos = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo.TryCreate(_Reader1, out _Item1));
			this.macAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			TryReadConstructImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 1, this.digestAlgorithm, out this.digestAlgorithm);
			this.encapContentInfo = EncapsulatedContentInfo.Create(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1), this.authenticatedAttributes, out this.authenticatedAttributes);
			if (!(this.authenticatedAttributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.authenticatedAttributes, _DefinedValues.authenticatedAttributesSize)))
					throw new Asn1F.AsnContentException("authenticatedAttributes out of bounds.");
			}
			this.mac = ReadOctetString(Reader);
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1), this.unauthenticatedAttributes, out this.unauthenticatedAttributes);
			if (!(this.unauthenticatedAttributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unauthenticatedAttributes, _DefinedValues.unauthenticatedAttributesSize)))
					throw new Asn1F.AsnContentException("unauthenticatedAttributes out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthenticatedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AuthenticatedData();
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
				if (!(this.originatorInfo is null))
					WriteConstructImplicit(Writer, 0, this.originatorInfo);
				WriteSetOf(Writer, this.recipientInfos, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.RecipientInfo _Item1) => _Item1.Write(_Writer1));
				this.macAlgorithm.Write(Writer);
				if (!(this.digestAlgorithm is null))
					WriteConstructImplicit(Writer, 1, this.digestAlgorithm);
				this.encapContentInfo.Write(Writer);
				if (!(this.authenticatedAttributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.authenticatedAttributes, _DefinedValues.authenticatedAttributesSize)))
						throw new Asn1F.AsnContentException("authenticatedAttributes out of bounds.");
				}
				if (!(this.authenticatedAttributes is null))
					WriteSetOfImplicit(Writer, 2, this.authenticatedAttributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
				WriteOctetString(Writer, this.mac);
				if (!(this.unauthenticatedAttributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.unauthenticatedAttributes, _DefinedValues.unauthenticatedAttributesSize)))
						throw new Asn1F.AsnContentException("unauthenticatedAttributes out of bounds.");
				}
				if (!(this.unauthenticatedAttributes is null))
					WriteSetOfImplicit(Writer, 3, this.unauthenticatedAttributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthenticatedData _Typed)) return false;
			if (this.GetType() == typeof(AuthenticatedData) && Object.GetType() != typeof(AuthenticatedData)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.originatorInfo, _Typed.originatorInfo)) return false;
			if (!AreEqual(this.recipientInfos, _Typed.recipientInfos)) return false;
			if (!AreEqual(this.macAlgorithm, _Typed.macAlgorithm)) return false;
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.encapContentInfo, _Typed.encapContentInfo)) return false;
			if (!AreEqual(this.authenticatedAttributes, _Typed.authenticatedAttributes)) return false;
			if (!AreEqual(this.mac, _Typed.mac)) return false;
			if (!AreEqual(this.unauthenticatedAttributes, _Typed.unauthenticatedAttributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.originatorInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.recipientInfos);
			_Result ^= _Result << 5 ^ CalcHashCode(this.macAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encapContentInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authenticatedAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mac);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unauthenticatedAttributes);
			return _Result;
		}
	}

	public partial class CertificateChoices : Asn1.Construct
	{
		public enum _Options
		{
			certificate,
			extendedCertificate,
			attrCert
		}

		public _Options _choice;
		public Certificate certificate;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate extendedCertificate;
		public AttributeCertificate attrCert;

		public static CertificateChoices Create(Asn1F.AsnReader Reader)
		{
			CertificateChoices _Result = new CertificateChoices();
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
					this.extendedCertificate = ReadConstructImplicit<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate>(Reader, 0);
					this._choice = _Options.extendedCertificate;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.attrCert = ReadConstructImplicit<AttributeCertificate>(Reader, 1);
					this._choice = _Options.attrCert;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateChoices _Result)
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
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new CertificateChoices();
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

				case _Options.attrCert:
					if (!(this.attrCert is null))
						WriteConstructImplicit(Writer, 1, this.attrCert);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateChoices _Typed)) return false;
			if (this.GetType() == typeof(CertificateChoices) && Object.GetType() != typeof(CertificateChoices)) return Object.Equals(this);
			if (!AreEqual(this.certificate, _Typed.certificate)) return false;
			if (!AreEqual(this.extendedCertificate, _Typed.extendedCertificate)) return false;
			if (!AreEqual(this.attrCert, _Typed.attrCert)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extendedCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attrCert);
			return _Result;
		}
	}

	public partial class IssuerAndSerialNumber : Asn1.Construct
	{
		public Name issuer;
		public System.Numerics.BigInteger serialNumber;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.IssuerAndSerialNumber();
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

	[Asn1.Extensible]
	public enum CMSVersion : long
	{
		v0 = 0,
		v1 = 1,
		v2 = 2,
		v3 = 3,
		v4 = 4
	}

	public partial class OtherKeyAttribute : Asn1.Construct
	{
		public Asn1.ObjectId keyAttrId;
		public Asn1.IIdentifiableType keyAttr;
		public byte[] _rawkeyAttr;

		public static OtherKeyAttribute Create(Asn1F.AsnReader Reader)
		{
			OtherKeyAttribute _Result = new OtherKeyAttribute();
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
			this.keyAttrId = ReadObjectId(Reader);
			TryReadEncoded(Reader, this._rawkeyAttr, out this._rawkeyAttr);

			Reader.ThrowIfNotEmpty();

			this.keyAttr = DecodeIdentifiable<Asn1.IIdentifiableType>(this.keyAttrId, this._rawkeyAttr, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OtherKeyAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OtherKeyAttribute();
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
				WriteObjectId(Writer, this.keyAttrId);
				if (!(this.keyAttr is null) || !(this._rawkeyAttr is null))
					WriteEncoded(Writer, EncodeIdentifiable(this.keyAttr, this._rawkeyAttr, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OtherKeyAttribute _Typed)) return false;
			if (this.GetType() == typeof(OtherKeyAttribute) && Object.GetType() != typeof(OtherKeyAttribute)) return Object.Equals(this);
			if (!AreEqual(this.keyAttrId, _Typed.keyAttrId)) return false;
			if (!AreEqualIdentifiable(this.keyAttr, this._rawkeyAttr, _Typed.keyAttr, _Typed._rawkeyAttr)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyAttrId);
			return _Result;
		}
	}

	public partial class Time : Asn1.Construct
	{
		public enum _Options
		{
			utcTime,
			generalTime
		}

		public _Options _choice;
		public System.DateTimeOffset? utcTime;
		public System.DateTimeOffset? generalTime;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Time _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Time();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 23: // UtcTime
				case 55: // UtcTime, constructed
					this.utcTime = ReadUtcTime(Reader);
					this._choice = _Options.utcTime;
					break;

				case 24: // GeneralizedTime
				case 56: // GeneralizedTime, constructed
					this.generalTime = ReadGeneralizedTime(Reader);
					this._choice = _Options.generalTime;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Time _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 23:
				case 24:
				case 55:
				case 56:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Time();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.utcTime:
					if (this.utcTime.HasValue)
						WriteUtcTime(Writer, this.utcTime.Value);
					break;

				case _Options.generalTime:
					if (this.generalTime.HasValue)
						WriteGeneralizedTime(Writer, this.generalTime.Value);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Time _Typed)) return false;
			if (this.GetType() == typeof(Time) && Object.GetType() != typeof(Time)) return Object.Equals(this);
			if (!AreEqual(this.utcTime, _Typed.utcTime)) return false;
			if (!AreEqual(this.generalTime, _Typed.generalTime)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.utcTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generalTime);
			return _Result;
		}
	}

	public partial class RC2CBCParameter : Asn1.Construct
	{
		public System.Numerics.BigInteger rc2ParameterVersion;
		public byte[] iv;

		public static RC2CBCParameter Create(Asn1F.AsnReader Reader)
		{
			RC2CBCParameter _Result = new RC2CBCParameter();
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
			this.rc2ParameterVersion = ReadInteger(Reader);
			this.iv = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RC2CBCParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RC2CBCParameter();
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
				WriteInteger(Writer, this.rc2ParameterVersion);
				WriteOctetString(Writer, this.iv);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RC2CBCParameter _Typed)) return false;
			if (this.GetType() == typeof(RC2CBCParameter) && Object.GetType() != typeof(RC2CBCParameter)) return Object.Equals(this);
			if (!AreEqual(this.rc2ParameterVersion, _Typed.rc2ParameterVersion)) return false;
			if (!AreEqual(this.iv, _Typed.iv)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rc2ParameterVersion);
			_Result ^= _Result << 5 ^ CalcHashCode(this.iv);
			return _Result;
		}
	}

	public partial class ExtendedCertificate : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo extendedCertificateInfo;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signatureAlgorithm;
		public byte[] signature;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate();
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
			this.extendedCertificateInfo = Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo.Create(Reader);
			this.signatureAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificate();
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
		public CMSVersion version;
		public Certificate certificate;
		public Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute[] attributes;

		public static Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo _Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo();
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
			this.version = ReadEnumeration<CMSVersion>(Reader);
			this.certificate = Certificate.Create(Reader);
			this.attributes = ReadSetOf<Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.attributes, _DefinedValues.attributesSize)))
				throw new Asn1F.AsnContentException("attributes out of bounds.");

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ExtendedCertificateInfo();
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
				this.certificate.Write(Writer);
				if (!(Asn1.Construct.CheckSize(this.attributes, _DefinedValues.attributesSize)))
					throw new Asn1F.AsnContentException("attributes out of bounds.");
				WriteSetOf(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.Attribute _Item1) => _Item1.Write(_Writer1));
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
