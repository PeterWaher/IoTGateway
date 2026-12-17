using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\PKIX-CommonTypes-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet valuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class ATTRIBUTE : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Type;
		public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE equality_match;
		public System.Numerics.BigInteger? minCount = 1;
		public System.Numerics.BigInteger? maxCount;

		public ATTRIBUTE()
		{
		}

		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE _Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Type, out this.Type);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE>(Reader, 2, this.equality_match, out this.equality_match);
			TryReadIntegerExplicit(Reader, 3, this.minCount, out this.minCount);
			TryReadIntegerExplicit(Reader, 4, this.maxCount, out this.maxCount);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Type is null))
					WriteAnyExplicit(Writer, 1, this.Type);
				if (!(this.equality_match is null))
					WriteConstructExplicit(Writer, 2, this.equality_match);
				if (this.minCount.HasValue && !this.minCount.Value.Equals(1))
					WriteIntegerExplicit(Writer, 3, this.minCount.Value);
				if (this.maxCount.HasValue)
					WriteIntegerExplicit(Writer, 4, this.maxCount.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ATTRIBUTE _Typed)) return false;
			if (this.GetType() == typeof(ATTRIBUTE) && Object.GetType() != typeof(ATTRIBUTE)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			if (!AreEqual(this.equality_match, _Typed.equality_match)) return false;
			if (!AreEqual(this.minCount, _Typed.minCount)) return false;
			if (!AreEqual(this.maxCount, _Typed.maxCount)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.equality_match);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minCount);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maxCount);
			return _Result;
		}
	}

	public interface IATTRIBUTE_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ATTRIBUTE_Type : Asn1.IdentifiableType, IATTRIBUTE_Type
	{
	}

	public partial class MATCHING_RULE : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE[] ParentMatchingRules;
		public object AssertionType;
		public Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE uniqueMatchIndicator;
		public Asn1.ObjectId id;

		public MATCHING_RULE()
		{
		}

		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE _Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE _Item1) => Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE.TryCreate(_Reader1, out _Item1), this.ParentMatchingRules, out this.ParentMatchingRules);
			TryReadAnyExplicit(Reader, 1, this.AssertionType, out this.AssertionType);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.ATTRIBUTE>(Reader, 2, this.uniqueMatchIndicator, out this.uniqueMatchIndicator);
			this.id = ReadObjectIdExplicit(Reader, 3);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE();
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
				if (!(this.ParentMatchingRules is null))
					WriteArrayExplicit(Writer, 0, this.ParentMatchingRules, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.MATCHING_RULE _Item1) => _Item1.Write(_Writer1));
				if (!(this.AssertionType is null))
					WriteAnyExplicit(Writer, 1, this.AssertionType);
				if (!(this.uniqueMatchIndicator is null))
					WriteConstructExplicit(Writer, 2, this.uniqueMatchIndicator);
				WriteObjectIdExplicit(Writer, 3, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MATCHING_RULE _Typed)) return false;
			if (this.GetType() == typeof(MATCHING_RULE) && Object.GetType() != typeof(MATCHING_RULE)) return Object.Equals(this);
			if (!AreEqual(this.ParentMatchingRules, _Typed.ParentMatchingRules)) return false;
			if (!AreEqual(this.AssertionType, _Typed.AssertionType)) return false;
			if (!AreEqual(this.uniqueMatchIndicator, _Typed.uniqueMatchIndicator)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ParentMatchingRules);
			_Result ^= _Result << 5 ^ CalcHashCode(this.AssertionType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uniqueMatchIndicator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface IMATCHING_RULE_AssertionType : Asn1.IIdentifiableType
	{
	}

	public abstract partial class MATCHING_RULE_AssertionType : Asn1.IdentifiableType, IMATCHING_RULE_AssertionType
	{
	}

	public partial class AttributeSet : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public IATTRIBUTE_Type[] values;
		public byte[][] _rawvalues;

		public static AttributeSet Create(Asn1F.AsnReader Reader)
		{
			AttributeSet _Result = new AttributeSet();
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
			this._rawvalues = ReadSetOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1));
			if (!(this._rawvalues is null))
			{
				if (!(Asn1.Construct.CheckSize(this._rawvalues, _DefinedValues.valuesSize)))
					throw new Asn1F.AsnContentException("values out of bounds.");
			}

			Reader.ThrowIfNotEmpty();

			this.values = DecodeIdentifiables<IATTRIBUTE_Type>(this.type, this._rawvalues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeSet _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeSet();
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
				if (!(this._rawvalues is null))
				{
					if (!(Asn1.Construct.CheckSize(this._rawvalues, _DefinedValues.valuesSize)))
						throw new Asn1F.AsnContentException("values out of bounds.");
				}
				WriteSetOf(Writer, EncodeIdentifiables(this.values, this._rawvalues, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeSet _Typed)) return false;
			if (this.GetType() == typeof(AttributeSet) && Object.GetType() != typeof(AttributeSet)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiables(this.values, this._rawvalues, _Typed.values, _Typed._rawvalues)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			return _Result;
		}
	}

	public partial class SingleAttribute : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public IATTRIBUTE_Type @value;
		public byte[] _rawvalue;

		public static SingleAttribute Create(Asn1F.AsnReader Reader)
		{
			SingleAttribute _Result = new SingleAttribute();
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

			Reader.ThrowIfNotEmpty();

			this.@value = DecodeIdentifiable<IATTRIBUTE_Type>(this.type, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SingleAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SingleAttribute();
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
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SingleAttribute _Typed)) return false;
			if (this.GetType() == typeof(SingleAttribute) && Object.GetType() != typeof(SingleAttribute)) return Object.Equals(this);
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

	public partial class EXTENSION : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object ExtnType;
		public bool[] Critical = new bool[] { true, false };

		public EXTENSION()
		{
		}

		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION _Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			this.ExtnType = ReadAnyExplicit(Reader, 1);
			TryReadArrayExplicit<bool>(Reader, 2, (Asn1F.AsnReader _Reader1, out bool? _Item1) => TryReadBoolean(_Reader1, default, out _Item1), this.Critical, out this.Critical);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.EXTENSION();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				WriteAnyExplicit(Writer, 1, this.ExtnType);
				if (!(this.Critical is null) && !AreEqual(this.Critical, new bool[] { true, false }))
					WriteArrayExplicit(Writer, 2, this.Critical, (Asn1F.AsnWriter _Writer1, bool _Item1) => WriteBoolean(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EXTENSION _Typed)) return false;
			if (this.GetType() == typeof(EXTENSION) && Object.GetType() != typeof(EXTENSION)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.ExtnType, _Typed.ExtnType)) return false;
			if (!AreEqual(this.Critical, _Typed.Critical)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ExtnType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Critical);
			return _Result;
		}
	}

	public interface IEXTENSION_ExtnType : Asn1.IIdentifiableType
	{
	}

	public abstract partial class EXTENSION_ExtnType : Asn1.IdentifiableType, IEXTENSION_ExtnType
	{
	}

	public partial class Extension : Asn1.Construct
	{
		public Asn1.ObjectId extnID;
		public bool? critical = false;
		public IEXTENSION_ExtnType extnValue;
		public byte[] _rawextnValue;

		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension();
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
			this.extnID = ReadObjectId(Reader);
			TryReadBoolean(Reader, this.critical, out this.critical);
			this._rawextnValue = ReadOctetString(Reader);

			Reader.ThrowIfNotEmpty();

			this.extnValue = DecodeIdentifiable<IEXTENSION_ExtnType>(this.extnID, this._rawextnValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.Extension();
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
				WriteObjectId(Writer, this.extnID);
				if (this.critical.HasValue && !this.critical.Value.Equals(false))
					WriteBoolean(Writer, this.critical.Value);
				WriteOctetString(Writer, EncodeIdentifiable(this.extnValue, this._rawextnValue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Extension _Typed)) return false;
			if (this.GetType() == typeof(Extension) && Object.GetType() != typeof(Extension)) return Object.Equals(this);
			if (!AreEqual(this.extnID, _Typed.extnID)) return false;
			if (!AreEqual(this.critical, _Typed.critical)) return false;
			if (!AreEqualIdentifiable(this.extnValue, this._rawextnValue, _Typed.extnValue, _Typed._rawextnValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.extnID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.critical);
			return _Result;
		}
	}

	public interface ISECURITY_CATEGORY_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class SECURITY_CATEGORY_Type : TYPE_IDENTIFIER_Type, ISECURITY_CATEGORY_Type
	{
	}

	public partial class SecurityCategory : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public ISECURITY_CATEGORY_Type @value;
		public byte[] _rawvalue;

		public static Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SecurityCategory Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SecurityCategory _Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SecurityCategory();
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

			Reader.ThrowIfNotEmpty();

			this.@value = DecodeIdentifiable<ISECURITY_CATEGORY_Type>(this.type, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SecurityCategory _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKIX_CommonTypes_2009.SecurityCategory();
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
