using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.CertificateExtensions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\EnhancedSecurity.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.EnhancedSecurity
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_oc_integrityInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 40);
		public static readonly Asn1.ObjectId id_at_clearance = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 55);
		public static readonly Asn1.ObjectId id_at_attributeIntegrityInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 57);
		public static readonly Asn1.ObjectId id_avc_attributeValueSecurityLabelContext = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_avc, 3);
		public static readonly Asn1.ObjectId id_avc_attributeValueIntegrityInfoContext = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_avc, 4);
		public static TYPE_IDENTIFIER[] SecurityCategoriesTable = new TYPE_IDENTIFIER[]
		{
		};
		public static readonly Asn1.Construct.ISet privacy_markSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet security_categoriesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet securityLabelInSet = new Asn1.Construct.Complement(new Asn1.Construct.AllValues(), new Asn1.Construct.SingleValue<SecurityLabel>(new SecurityLabel() { }));
		public static readonly Asn1.Construct.ISet securityCategoriesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet selectedTypesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet contextListSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class attributeValueSecurityLabelContext : CONTEXT
	{
		public attributeValueSecurityLabelContext()
		{
			this.Type = new SignedSecurityLabel();
			this.id = Waher.Security.PKCS.Certificates.EnhancedSecurity._DefinedValues.id_avc_attributeValueSecurityLabelContext;
		}

		public new static attributeValueSecurityLabelContext Create(Asn1F.AsnReader Reader)
		{
			attributeValueSecurityLabelContext _Result = new attributeValueSecurityLabelContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeValueSecurityLabelContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeValueSecurityLabelContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SignedSecurityLabel : Waher.Security.PKCS.Certificates.UsefulDefinitions.CONTEXT_Type
	{
		public SignedSecurityLabelContent toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static SignedSecurityLabel Create(Asn1F.AsnReader Reader)
		{
			SignedSecurityLabel _Result = new SignedSecurityLabel();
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
			this.toBeSigned = SignedSecurityLabelContent.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SignedSecurityLabel _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SignedSecurityLabel();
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
				this.toBeSigned.Write(Writer);
				this.algorithmIdentifier.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignedSecurityLabel _Typed)) return false;
			if (this.GetType() == typeof(SignedSecurityLabel) && Object.GetType() != typeof(SignedSecurityLabel)) return Object.Equals(this);
			if (!AreEqual(this.toBeSigned, _Typed.toBeSigned)) return false;
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.toBeSigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.31.3":   // attributeValueSecurityLabelContext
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

	public partial class SignedSecurityLabelContent : Asn1.Construct
	{
		public HASH attHash;
		public Name issuer;
		public byte[] keyIdentifier;
		public SecurityLabel securityLabel;

		public static SignedSecurityLabelContent Create(Asn1F.AsnReader Reader)
		{
			SignedSecurityLabelContent _Result = new SignedSecurityLabelContent();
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
			this.attHash = HASH.Create(Reader);
			Name.TryCreate(Reader, out this.issuer);
			TryReadOctetString(Reader, this.keyIdentifier, out this.keyIdentifier);
			this.securityLabel = SecurityLabel.Create(Reader);
			if (!(Asn1.Construct.CheckInSet(this.securityLabel, _DefinedValues.securityLabelInSet)))
				throw new Asn1F.AsnContentException("securityLabel out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SignedSecurityLabelContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SignedSecurityLabelContent();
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
				this.attHash.Write(Writer);
				if (!(this.issuer is null))
					this.issuer.Write(Writer);
				if (!(this.keyIdentifier is null))
					WriteOctetString(Writer, this.keyIdentifier);
				if (!(Asn1.Construct.CheckInSet(this.securityLabel, _DefinedValues.securityLabelInSet)))
					throw new Asn1F.AsnContentException("securityLabel out of bounds.");
				this.securityLabel.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SignedSecurityLabelContent _Typed)) return false;
			if (this.GetType() == typeof(SignedSecurityLabelContent) && Object.GetType() != typeof(SignedSecurityLabelContent)) return Object.Equals(this);
			if (!AreEqual(this.attHash, _Typed.attHash)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.keyIdentifier, _Typed.keyIdentifier)) return false;
			if (!AreEqual(this.securityLabel, _Typed.securityLabel)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attHash);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityLabel);
			return _Result;
		}
	}

	public partial class SecurityLabel : Asn1.Construct
	{
		public Asn1.ObjectId security_policy_identifier;
		public SecurityClassification? security_classification;
		public string privacy_mark;
		public SecurityCategory[] security_categories;

		public static SecurityLabel Create(Asn1F.AsnReader Reader)
		{
			SecurityLabel _Result = new SecurityLabel();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, null);
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = OrderSetComponents(Reader0.ReadSetOf(true, Tag), _ComponentIndex);
			TryReadObjectId(Reader, this.security_policy_identifier, out this.security_policy_identifier);
			TryReadEnumeration<SecurityClassification>(Reader, Asn1F.UniversalTagNumber.Integer, this.security_classification, out this.security_classification);
			TryReadString(Reader, Asn1F.UniversalTagNumber.PrintableString, this.privacy_mark, out this.privacy_mark);
			if (!(this.privacy_mark is null))
			{
				if (!(Asn1.Construct.CheckSize(this.privacy_mark, _DefinedValues.privacy_markSize)))
					throw new Asn1F.AsnContentException("privacy_mark out of bounds.");
			}
			TryReadSetOf<SecurityCategory>(Reader, (Asn1F.AsnReader _Reader1, out SecurityCategory _Item1) => SecurityCategory.TryCreate(_Reader1, out _Item1), this.security_categories, out this.security_categories);
			if (!(this.security_categories is null))
			{
				if (!(Asn1.Construct.CheckSize(this.security_categories, _DefinedValues.security_categoriesSize)))
					throw new Asn1F.AsnContentException("security_categories out of bounds.");
			}
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 6:
					return 0;

				case 2:
					return 1;

				case 19:
				case 51:
					return 2;

				case 49:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecurityLabel _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SecurityLabel();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, null);
		}

		public override void Write(Asn1F.AsnWriter Writer0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnWriter Writer = new Asn1F.AsnWriter(Writer0.RuleSet);
			if (!(this.security_policy_identifier is null))
				WriteObjectId(Writer, this.security_policy_identifier);
			if (this.security_classification.HasValue)
				WriteInteger(Writer, (long)this.security_classification.Value);
			if (!(this.privacy_mark is null))
			{
				if (!(Asn1.Construct.CheckSize(this.privacy_mark, _DefinedValues.privacy_markSize)))
					throw new Asn1F.AsnContentException("privacy_mark out of bounds.");
			}
			if (!(this.privacy_mark is null))
				WriteString(Writer, this.privacy_mark, Asn1F.UniversalTagNumber.PrintableString);
			if (!(this.security_categories is null))
			{
				if (!(Asn1.Construct.CheckSize(this.security_categories, _DefinedValues.security_categoriesSize)))
					throw new Asn1F.AsnContentException("security_categories out of bounds.");
			}
			if (!(this.security_categories is null))
				WriteSetOf(Writer, this.security_categories, (Asn1F.AsnWriter _Writer1, SecurityCategory _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecurityLabel _Typed)) return false;
			if (this.GetType() == typeof(SecurityLabel) && Object.GetType() != typeof(SecurityLabel)) return Object.Equals(this);
			if (!AreEqual(this.security_policy_identifier, _Typed.security_policy_identifier)) return false;
			if (!AreEqual(this.security_classification, _Typed.security_classification)) return false;
			if (!AreEqual(this.privacy_mark, _Typed.privacy_mark)) return false;
			if (!AreEqual(this.security_categories, _Typed.security_categories)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.security_policy_identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.security_classification);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privacy_mark);
			_Result ^= _Result << 5 ^ CalcHashCode(this.security_categories);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum SecurityClassification : long
	{
		unmarked = 0,
		unclassified = 1,
		restricted = 2,
		confidential = 3,
		secret = 4,
		top_secret = 5
	}

	public partial class clearance : ATTRIBUTE
	{
		public clearance()
		{
			this.Type = new Clearance();
			this.id = Waher.Security.PKCS.Certificates.EnhancedSecurity._DefinedValues.id_at_clearance;
		}

		public new static clearance Create(Asn1F.AsnReader Reader)
		{
			clearance _Result = new clearance();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out clearance _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new clearance();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class Clearance : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId policyId;
		public ClassList? classList = ClassList.unclassified;
		public SecurityCategory[] securityCategories;

		public static Clearance Create(Asn1F.AsnReader Reader)
		{
			Clearance _Result = new Clearance();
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
			this.policyId = ReadObjectId(Reader);
			TryReadEnumeration<ClassList>(Reader, Asn1F.UniversalTagNumber.BitString, this.classList, out this.classList);
			TryReadSetOf<SecurityCategory>(Reader, (Asn1F.AsnReader _Reader1, out SecurityCategory _Item1) => SecurityCategory.TryCreate(_Reader1, out _Item1), this.securityCategories, out this.securityCategories);
			if (!(this.securityCategories is null))
			{
				if (!(Asn1.Construct.CheckSize(this.securityCategories, _DefinedValues.securityCategoriesSize)))
					throw new Asn1F.AsnContentException("securityCategories out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Clearance _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Clearance();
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
				WriteObjectId(Writer, this.policyId);
				if (this.classList.HasValue && !this.classList.Value.Equals(ClassList.unclassified))
					WriteBitString(Writer, this.classList.Value);
				if (!(this.securityCategories is null))
				{
					if (!(Asn1.Construct.CheckSize(this.securityCategories, _DefinedValues.securityCategoriesSize)))
						throw new Asn1F.AsnContentException("securityCategories out of bounds.");
				}
				if (!(this.securityCategories is null))
					WriteSetOf(Writer, this.securityCategories, (Asn1F.AsnWriter _Writer1, SecurityCategory _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Clearance _Typed)) return false;
			if (this.GetType() == typeof(Clearance) && Object.GetType() != typeof(Clearance)) return Object.Equals(this);
			if (!AreEqual(this.policyId, _Typed.policyId)) return false;
			if (!AreEqual(this.classList, _Typed.classList)) return false;
			if (!AreEqual(this.securityCategories, _Typed.securityCategories)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.policyId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.classList);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityCategories);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.55":   // clearance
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

	[System.Flags]
	public enum ClassList
	{
		unmarked = 1,
		unclassified = 2,
		restricted = 4,
		confidential = 8,
		secret = 16,
		topSecret = 32
	}

	public partial class SecurityCategory : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public ISECURITY_CATEGORY_Type @value;
		public byte[] _rawvalue;

		public static SecurityCategory Create(Asn1F.AsnReader Reader)
		{
			SecurityCategory _Result = new SecurityCategory();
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
			this.type = ReadObjectIdImplicit(Reader, 0);
			this._rawvalue = ReadEncodedExplicit(Reader, 1);

			this.@value = DecodeIdentifiable<ISECURITY_CATEGORY_Type>(this.type, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecurityCategory _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SecurityCategory();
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
				WriteObjectIdImplicit(Writer, 0, this.type);
				WriteEncodedExplicit(Writer, 1, EncodeIdentifiable(this.@value, this._rawvalue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecurityCategory _Typed)) return false;
			if (this.GetType() == typeof(SecurityCategory) && Object.GetType() != typeof(SecurityCategory)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiable(this.@value, this._rawvalue, _Typed.@value, _Typed._rawvalue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			return _Result;
		}
	}

	public interface ISECURITY_CATEGORY_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class SECURITY_CATEGORY_Type : TYPE_IDENTIFIER_Type, ISECURITY_CATEGORY_Type
	{
	}

	public partial class attributeIntegrityInfo : ATTRIBUTE
	{
		public attributeIntegrityInfo()
		{
			this.Type = new AttributeIntegrityInfo();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.EnhancedSecurity._DefinedValues.id_at_attributeIntegrityInfo;
		}

		public new static attributeIntegrityInfo Create(Asn1F.AsnReader Reader)
		{
			attributeIntegrityInfo _Result = new attributeIntegrityInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeIntegrityInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeIntegrityInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeIntegrityInfo : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public AttributeIntegrityInfoContent toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static AttributeIntegrityInfo Create(Asn1F.AsnReader Reader)
		{
			AttributeIntegrityInfo _Result = new AttributeIntegrityInfo();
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
			this.toBeSigned = AttributeIntegrityInfoContent.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeIntegrityInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeIntegrityInfo();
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
				this.toBeSigned.Write(Writer);
				this.algorithmIdentifier.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeIntegrityInfo _Typed)) return false;
			if (this.GetType() == typeof(AttributeIntegrityInfo) && Object.GetType() != typeof(AttributeIntegrityInfo)) return Object.Equals(this);
			if (!AreEqual(this.toBeSigned, _Typed.toBeSigned)) return false;
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.toBeSigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.57":   // attributeIntegrityInfo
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

	public partial class AttributeIntegrityInfoContent : Asn1.Construct
	{
		public Scope scope;
		public Signer signer;
		public HASH attribsHash;

		public static AttributeIntegrityInfoContent Create(Asn1F.AsnReader Reader)
		{
			AttributeIntegrityInfoContent _Result = new AttributeIntegrityInfoContent();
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
			this.scope = Scope.Create(Reader);
			Signer.TryCreate(Reader, out this.signer);
			this.attribsHash = HASH.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeIntegrityInfoContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeIntegrityInfoContent();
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
				this.scope.Write(Writer);
				if (!(this.signer is null))
					this.signer.Write(Writer);
				this.attribsHash.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeIntegrityInfoContent _Typed)) return false;
			if (this.GetType() == typeof(AttributeIntegrityInfoContent) && Object.GetType() != typeof(AttributeIntegrityInfoContent)) return Object.Equals(this);
			if (!AreEqual(this.scope, _Typed.scope)) return false;
			if (!AreEqual(this.signer, _Typed.signer)) return false;
			if (!AreEqual(this.attribsHash, _Typed.attribsHash)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.scope);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attribsHash);
			return _Result;
		}
	}

	public partial class Signer : Asn1.Construct
	{
		public enum _Options
		{
			thisEntry,
			thirdParty
		}

		public _Options _choice;
		public ThisEntry thisEntry;
		public SpecificallyIdentified thirdParty;

		public static Signer Create(Asn1F.AsnReader Reader)
		{
			Signer _Result = new Signer();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.thisEntry = ReadConstructExplicit<ThisEntry>(Reader, 0);
					this._choice = _Options.thisEntry;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.thirdParty = ReadConstructImplicit<SpecificallyIdentified>(Reader, 1);
					if (!((!(this.thirdParty.issuer is null) && !(this.thirdParty.serial is null)) || (this.thirdParty.issuer is null && this.thirdParty.serial is null)))
						throw new Asn1F.AsnContentException("thirdParty out of bounds.");
					this._choice = _Options.thirdParty;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Signer _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 160:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Signer();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.thisEntry:
					if (!(this.thisEntry is null))
						WriteConstructExplicit(Writer, 0, this.thisEntry);
					break;

				case _Options.thirdParty:
					if (!((!(this.thirdParty.issuer is null) && !(this.thirdParty.serial is null)) || (this.thirdParty.issuer is null && this.thirdParty.serial is null)))
						throw new Asn1F.AsnContentException("thirdParty out of bounds.");
					if (!(this.thirdParty is null))
						WriteConstructImplicit(Writer, 1, this.thirdParty);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Signer _Typed)) return false;
			if (this.GetType() == typeof(Signer) && Object.GetType() != typeof(Signer)) return Object.Equals(this);
			if (!AreEqual(this.thisEntry, _Typed.thisEntry)) return false;
			if (!AreEqual(this.thirdParty, _Typed.thirdParty)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.thirdParty);
			return _Result;
		}
	}

	public partial class ThisEntry : Asn1.Construct
	{
		public enum _Options
		{
			onlyOne,
			specific
		}

		public _Options _choice;
		public object onlyOne;
		public Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber specific;

		public static ThisEntry Create(Asn1F.AsnReader Reader)
		{
			ThisEntry _Result = new ThisEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.onlyOne = ReadNull(Reader);
					this._choice = _Options.onlyOne;
					break;

				case 48: // SequenceOf, constructed
					this.specific = Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber.Create(Reader);
					this._choice = _Options.specific;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ThisEntry _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ThisEntry();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.onlyOne:
					WriteNull(Writer);
					break;

				case _Options.specific:
					if (!(this.specific is null))
						this.specific.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ThisEntry _Typed)) return false;
			if (this.GetType() == typeof(ThisEntry) && Object.GetType() != typeof(ThisEntry)) return Object.Equals(this);
			if (!AreEqual(this.onlyOne, _Typed.onlyOne)) return false;
			if (!AreEqual(this.specific, _Typed.specific)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.onlyOne);
			_Result ^= _Result << 5 ^ CalcHashCode(this.specific);
			return _Result;
		}
	}

	public partial class IssuerAndSerialNumber : Asn1.Construct
	{
		public Name issuer;
		public System.Numerics.BigInteger serial;

		public static Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber _Result = new Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber();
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
			this.serial = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.EnhancedSecurity.IssuerAndSerialNumber();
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
				WriteInteger(Writer, this.serial);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IssuerAndSerialNumber _Typed)) return false;
			if (this.GetType() == typeof(IssuerAndSerialNumber) && Object.GetType() != typeof(IssuerAndSerialNumber)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serial, _Typed.serial)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serial);
			return _Result;
		}
	}

	public partial class SpecificallyIdentified : Asn1.Construct
	{
		public GeneralName name;
		public GeneralName issuer;
		public System.Numerics.BigInteger? serial;

		public static SpecificallyIdentified Create(Asn1F.AsnReader Reader)
		{
			SpecificallyIdentified _Result = new SpecificallyIdentified();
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
			this.name = GeneralName.Create(Reader);
			GeneralName.TryCreate(Reader, out this.issuer);
			TryReadInteger(Reader, this.serial, out this.serial);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SpecificallyIdentified _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SpecificallyIdentified();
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
				this.name.Write(Writer);
				if (!(this.issuer is null))
					this.issuer.Write(Writer);
				if (this.serial.HasValue)
					WriteInteger(Writer, this.serial.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SpecificallyIdentified _Typed)) return false;
			if (this.GetType() == typeof(SpecificallyIdentified) && Object.GetType() != typeof(SpecificallyIdentified)) return Object.Equals(this);
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serial, _Typed.serial)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serial);
			return _Result;
		}
	}

	public partial class Scope : Asn1.Construct
	{
		public enum _Options
		{
			wholeEntry,
			selectedTypes
		}

		public _Options _choice;
		public object wholeEntry;
		public Asn1.ObjectId[] selectedTypes;

		public static Scope Create(Asn1F.AsnReader Reader)
		{
			Scope _Result = new Scope();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 128: // CONTEXT SPECIFIC [0]
					this.wholeEntry = ReadNullImplicit(Reader, 0);
					this._choice = _Options.wholeEntry;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.selectedTypes = ReadArrayImplicit<Asn1.ObjectId>(Reader, 1, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.selectedTypes, _DefinedValues.selectedTypesSize)))
						throw new Asn1F.AsnContentException("selectedTypes out of bounds.");
					this._choice = _Options.selectedTypes;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Scope _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 128:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Scope();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.wholeEntry:
					WriteNullImplicit(Writer, 0);
					break;

				case _Options.selectedTypes:
					if (!(Asn1.Construct.CheckSize(this.selectedTypes, _DefinedValues.selectedTypesSize)))
						throw new Asn1F.AsnContentException("selectedTypes out of bounds.");
					if (!(this.selectedTypes is null))
						WriteArrayImplicit(Writer, 1, this.selectedTypes, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Scope _Typed)) return false;
			if (this.GetType() == typeof(Scope) && Object.GetType() != typeof(Scope)) return Object.Equals(this);
			if (!AreEqual(this.wholeEntry, _Typed.wholeEntry)) return false;
			if (!AreEqual(this.selectedTypes, _Typed.selectedTypes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.wholeEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.selectedTypes);
			return _Result;
		}
	}

	public partial class integrityInfo : OBJECT_CLASS
	{
		public integrityInfo()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.MandatoryAttributes = new ATTRIBUTE[] { new attributeIntegrityInfo() };
			this.id = Waher.Security.PKCS.Certificates.EnhancedSecurity._DefinedValues.id_oc_integrityInfo;
		}

		public new static integrityInfo Create(Asn1F.AsnReader Reader)
		{
			integrityInfo _Result = new integrityInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out integrityInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new integrityInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeValueIntegrityInfoContext : CONTEXT
	{
		public attributeValueIntegrityInfoContext()
		{
			this.Type = new AttributeValueIntegrityInfo();
			this.id = Waher.Security.PKCS.Certificates.EnhancedSecurity._DefinedValues.id_avc_attributeValueIntegrityInfoContext;
		}

		public new static attributeValueIntegrityInfoContext Create(Asn1F.AsnReader Reader)
		{
			attributeValueIntegrityInfoContext _Result = new attributeValueIntegrityInfoContext();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeValueIntegrityInfoContext _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeValueIntegrityInfoContext();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeValueIntegrityInfo : Waher.Security.PKCS.Certificates.UsefulDefinitions.CONTEXT_Type
	{
		public AttributeValueIntegrityInfoContent toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static AttributeValueIntegrityInfo Create(Asn1F.AsnReader Reader)
		{
			AttributeValueIntegrityInfo _Result = new AttributeValueIntegrityInfo();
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
			this.toBeSigned = AttributeValueIntegrityInfoContent.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeValueIntegrityInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeValueIntegrityInfo();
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
				this.toBeSigned.Write(Writer);
				this.algorithmIdentifier.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeValueIntegrityInfo _Typed)) return false;
			if (this.GetType() == typeof(AttributeValueIntegrityInfo) && Object.GetType() != typeof(AttributeValueIntegrityInfo)) return Object.Equals(this);
			if (!AreEqual(this.toBeSigned, _Typed.toBeSigned)) return false;
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.toBeSigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.31.4":   // attributeValueIntegrityInfoContext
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

	public partial class AttributeValueIntegrityInfoContent : Asn1.Construct
	{
		public Signer signer;
		public HASH aVIHash;

		public static AttributeValueIntegrityInfoContent Create(Asn1F.AsnReader Reader)
		{
			AttributeValueIntegrityInfoContent _Result = new AttributeValueIntegrityInfoContent();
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
			Signer.TryCreate(Reader, out this.signer);
			this.aVIHash = HASH.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeValueIntegrityInfoContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeValueIntegrityInfoContent();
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
				if (!(this.signer is null))
					this.signer.Write(Writer);
				this.aVIHash.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeValueIntegrityInfoContent _Typed)) return false;
			if (this.GetType() == typeof(AttributeValueIntegrityInfoContent) && Object.GetType() != typeof(AttributeValueIntegrityInfoContent)) return Object.Equals(this);
			if (!AreEqual(this.signer, _Typed.signer)) return false;
			if (!AreEqual(this.aVIHash, _Typed.aVIHash)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.signer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aVIHash);
			return _Result;
		}
	}

	public partial class AttributeTypeValueContexts : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type @value;
		public byte[] _rawvalue;
		public Context[] contextList;

		public static AttributeTypeValueContexts Create(Asn1F.AsnReader Reader)
		{
			AttributeTypeValueContexts _Result = new AttributeTypeValueContexts();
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
			this.type = ReadObjectId(Reader);
			this._rawvalue = ReadEncoded(Reader);
			TryReadSetOf<Context>(Reader, (Asn1F.AsnReader _Reader1, out Context _Item1) => Context.TryCreate(_Reader1, out _Item1), this.contextList, out this.contextList);
			if (!(this.contextList is null))
			{
				if (!(Asn1.Construct.CheckSize(this.contextList, _DefinedValues.contextListSize)))
					throw new Asn1F.AsnContentException("contextList out of bounds.");
			}

			this.@value = DecodeIdentifiable<Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type>(this.type, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeTypeValueContexts _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeTypeValueContexts();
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
				WriteObjectId(Writer, this.type);
				WriteEncoded(Writer, EncodeIdentifiable(this.@value, this._rawvalue, Writer.RuleSet));
				if (!(this.contextList is null))
				{
					if (!(Asn1.Construct.CheckSize(this.contextList, _DefinedValues.contextListSize)))
						throw new Asn1F.AsnContentException("contextList out of bounds.");
				}
				if (!(this.contextList is null))
					WriteSetOf(Writer, this.contextList, (Asn1F.AsnWriter _Writer1, Context _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeValueContexts _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeValueContexts) && Object.GetType() != typeof(AttributeTypeValueContexts)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiable(this.@value, this._rawvalue, _Typed.@value, _Typed._rawvalue)) return false;
			if (!AreEqual(this.contextList, _Typed.contextList)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextList);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
