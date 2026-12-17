using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\BasicAccessControl.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.BasicAccessControl
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_aca_accessControlScheme = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_aca, 1);
		public static readonly Asn1.ObjectId id_aca_prescriptiveACI = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_aca, 4);
		public static readonly Asn1.ObjectId id_aca_entryACI = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_aca, 5);
		public static readonly Asn1.ObjectId id_aca_subentryACI = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_aca, 6);
		public static readonly Asn1.ObjectId basicAccessControlScheme = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_acScheme, 1);
		public static readonly Asn1.ObjectId simplifiedAccessControlScheme = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_acScheme, 2);
		public static readonly Asn1.ObjectId rule_based_access_control = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_acScheme, 3);
		public static readonly Asn1.ObjectId rule_and_basic_access_control = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_acScheme, 4);
		public static readonly Asn1.ObjectId rule_and_simple_access_control = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_acScheme, 5);
		public static readonly Asn1.Construct.ISet attributeTypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet allAttributeValuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet attributeValueSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet selfValueSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet maxValueCountSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet restrictedBySize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet contextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet userGroupSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subtreeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet precedenceInSet = new Asn1.Construct.AllValues();
	}

	public partial class accessControlScheme : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadObjectId(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteObjectId(Writer, this.Value);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeValue _Typed)) return false;
				if (this.GetType() == typeof(TypeValue) && Object.GetType() != typeof(TypeValue)) return Object.Equals(this);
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
					case "2.5.24.1":   // accessControlScheme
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

		public accessControlScheme()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.BasicAccessControl._DefinedValues.id_aca_accessControlScheme;
		}

		public new static accessControlScheme Create(Asn1F.AsnReader Reader)
		{
			accessControlScheme _Result = new accessControlScheme();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out accessControlScheme _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new accessControlScheme();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ACIItem : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public partial class itemOrUserFirstChoice : Asn1.Construct
		{
			public partial class itemFirstSeq : Asn1.Construct
			{
				public ProtectedItems protectedItems;
				public ItemPermission[] itemPermissions;

				public static itemFirstSeq Create(Asn1F.AsnReader Reader)
				{
					itemFirstSeq _Result = new itemFirstSeq();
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
					this.protectedItems = ProtectedItems.Create(Reader);
					this.itemPermissions = ReadSetOf<ItemPermission>(Reader, (Asn1F.AsnReader _Reader1, out ItemPermission _Item1) => ItemPermission.TryCreate(_Reader1, out _Item1));
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out itemFirstSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new itemFirstSeq();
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
						this.protectedItems.Write(Writer);
						WriteSetOf(Writer, this.itemPermissions, (Asn1F.AsnWriter _Writer1, ItemPermission _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is itemFirstSeq _Typed)) return false;
					if (this.GetType() == typeof(itemFirstSeq) && Object.GetType() != typeof(itemFirstSeq)) return Object.Equals(this);
					if (!AreEqual(this.protectedItems, _Typed.protectedItems)) return false;
					if (!AreEqual(this.itemPermissions, _Typed.itemPermissions)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.protectedItems);
					_Result ^= _Result << 5 ^ CalcHashCode(this.itemPermissions);
					return _Result;
				}
			}

			public partial class userFirstSeq : Asn1.Construct
			{
				public UserClasses userClasses;
				public UserPermission[] userPermissions;

				public static userFirstSeq Create(Asn1F.AsnReader Reader)
				{
					userFirstSeq _Result = new userFirstSeq();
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
					this.userClasses = UserClasses.Create(Reader);
					this.userPermissions = ReadSetOf<UserPermission>(Reader, (Asn1F.AsnReader _Reader1, out UserPermission _Item1) => UserPermission.TryCreate(_Reader1, out _Item1));
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out userFirstSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new userFirstSeq();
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
						this.userClasses.Write(Writer);
						WriteSetOf(Writer, this.userPermissions, (Asn1F.AsnWriter _Writer1, UserPermission _Item1) => _Item1.Write(_Writer1));
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is userFirstSeq _Typed)) return false;
					if (this.GetType() == typeof(userFirstSeq) && Object.GetType() != typeof(userFirstSeq)) return Object.Equals(this);
					if (!AreEqual(this.userClasses, _Typed.userClasses)) return false;
					if (!AreEqual(this.userPermissions, _Typed.userPermissions)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.userClasses);
					_Result ^= _Result << 5 ^ CalcHashCode(this.userPermissions);
					return _Result;
				}
			}

			public enum _Options
			{
				itemFirst,
				userFirst
			}

			public _Options _choice;
			public itemFirstSeq itemFirst;
			public userFirstSeq userFirst;

			public static itemOrUserFirstChoice Create(Asn1F.AsnReader Reader)
			{
				itemOrUserFirstChoice _Result = new itemOrUserFirstChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.itemFirst = ReadConstructExplicit<itemFirstSeq>(Reader, 0);
						this._choice = _Options.itemFirst;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.userFirst = ReadConstructExplicit<userFirstSeq>(Reader, 1);
						this._choice = _Options.userFirst;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out itemOrUserFirstChoice _Result)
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

				_Result = new itemOrUserFirstChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.itemFirst:
						if (!(this.itemFirst is null))
							WriteConstructExplicit(Writer, 0, this.itemFirst);
						break;

					case _Options.userFirst:
						if (!(this.userFirst is null))
							WriteConstructExplicit(Writer, 1, this.userFirst);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is itemOrUserFirstChoice _Typed)) return false;
				if (this.GetType() == typeof(itemOrUserFirstChoice) && Object.GetType() != typeof(itemOrUserFirstChoice)) return Object.Equals(this);
				if (!AreEqual(this.itemFirst, _Typed.itemFirst)) return false;
				if (!AreEqual(this.userFirst, _Typed.userFirst)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.itemFirst);
				_Result ^= _Result << 5 ^ CalcHashCode(this.userFirst);
				return _Result;
			}
		}

		public UnboundedDirectoryString identificationTag;
		public System.Numerics.BigInteger precedence;
		public AuthenticationLevel authenticationLevel;
		public itemOrUserFirstChoice itemOrUserFirst;

		public static ACIItem Create(Asn1F.AsnReader Reader)
		{
			ACIItem _Result = new ACIItem();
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
			this.identificationTag = UnboundedDirectoryString.Create(Reader);
			this.precedence = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.precedence, _DefinedValues.precedenceInSet)))
				throw new Asn1F.AsnContentException("precedence out of bounds.");
			this.authenticationLevel = AuthenticationLevel.Create(Reader);
			this.itemOrUserFirst = itemOrUserFirstChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ACIItem _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ACIItem();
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
				this.identificationTag.Write(Writer);
				if (!(Asn1.Construct.CheckInSet(this.precedence, _DefinedValues.precedenceInSet)))
					throw new Asn1F.AsnContentException("precedence out of bounds.");
				WriteInteger(Writer, this.precedence);
				this.authenticationLevel.Write(Writer);
				this.itemOrUserFirst.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ACIItem _Typed)) return false;
			if (this.GetType() == typeof(ACIItem) && Object.GetType() != typeof(ACIItem)) return Object.Equals(this);
			if (!AreEqual(this.identificationTag, _Typed.identificationTag)) return false;
			if (!AreEqual(this.precedence, _Typed.precedence)) return false;
			if (!AreEqual(this.authenticationLevel, _Typed.authenticationLevel)) return false;
			if (!AreEqual(this.itemOrUserFirst, _Typed.itemOrUserFirst)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identificationTag);
			_Result ^= _Result << 5 ^ CalcHashCode(this.precedence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authenticationLevel);
			_Result ^= _Result << 5 ^ CalcHashCode(this.itemOrUserFirst);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.24.4":   // prescriptiveACI
				case "2.5.24.5":   // entryACI
				case "2.5.24.6":   // subentryACI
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

	public partial class ProtectedItems : Asn1.Construct
	{
		public object entry;
		public object allUserAttributeTypes;
		public Asn1.ObjectId[] attributeType;
		public Asn1.ObjectId[] allAttributeValues;
		public object allUserAttributeTypesAndValues;
		public AttributeTypeAndValue[] attributeValue;
		public Asn1.ObjectId[] selfValue;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter rangeOfValues;
		public MaxValueCount[] maxValueCount;
		public System.Numerics.BigInteger? maxImmSub;
		public RestrictedValue[] restrictedBy;
		public ContextAssertion[] contexts;
		public Refinement classes;

		public static ProtectedItems Create(Asn1F.AsnReader Reader)
		{
			ProtectedItems _Result = new ProtectedItems();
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
			TryReadNullExplicit(Reader, 0, out this.entry);
			TryReadNullExplicit(Reader, 1, out this.allUserAttributeTypes);
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 2, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.attributeType, out this.attributeType);
			if (!(this.attributeType is null))
			{
				if (!(Asn1.Construct.CheckSize(this.attributeType, _DefinedValues.attributeTypeSize)))
					throw new Asn1F.AsnContentException("attributeType out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 3, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.allAttributeValues, out this.allAttributeValues);
			if (!(this.allAttributeValues is null))
			{
				if (!(Asn1.Construct.CheckSize(this.allAttributeValues, _DefinedValues.allAttributeValuesSize)))
					throw new Asn1F.AsnContentException("allAttributeValues out of bounds.");
			}
			TryReadNullExplicit(Reader, 4, out this.allUserAttributeTypesAndValues);
			TryReadArrayExplicit<AttributeTypeAndValue>(Reader, 5, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue _Item1) => AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.attributeValue, out this.attributeValue);
			if (!(this.attributeValue is null))
			{
				if (!(Asn1.Construct.CheckSize(this.attributeValue, _DefinedValues.attributeValueSize)))
					throw new Asn1F.AsnContentException("attributeValue out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 6, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.selfValue, out this.selfValue);
			if (!(this.selfValue is null))
			{
				if (!(Asn1.Construct.CheckSize(this.selfValue, _DefinedValues.selfValueSize)))
					throw new Asn1F.AsnContentException("selfValue out of bounds.");
			}
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 7, this.rangeOfValues, out this.rangeOfValues);
			TryReadArrayExplicit<MaxValueCount>(Reader, 8, (Asn1F.AsnReader _Reader1, out MaxValueCount _Item1) => MaxValueCount.TryCreate(_Reader1, out _Item1), this.maxValueCount, out this.maxValueCount);
			if (!(this.maxValueCount is null))
			{
				if (!(Asn1.Construct.CheckSize(this.maxValueCount, _DefinedValues.maxValueCountSize)))
					throw new Asn1F.AsnContentException("maxValueCount out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 9, this.maxImmSub, out this.maxImmSub);
			TryReadArrayExplicit<RestrictedValue>(Reader, 10, (Asn1F.AsnReader _Reader1, out RestrictedValue _Item1) => RestrictedValue.TryCreate(_Reader1, out _Item1), this.restrictedBy, out this.restrictedBy);
			if (!(this.restrictedBy is null))
			{
				if (!(Asn1.Construct.CheckSize(this.restrictedBy, _DefinedValues.restrictedBySize)))
					throw new Asn1F.AsnContentException("restrictedBy out of bounds.");
			}
			TryReadArrayExplicit<ContextAssertion>(Reader, 11, (Asn1F.AsnReader _Reader1, out ContextAssertion _Item1) => ContextAssertion.TryCreate(_Reader1, out _Item1), this.contexts, out this.contexts);
			if (!(this.contexts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.contexts, _DefinedValues.contextsSize)))
					throw new Asn1F.AsnContentException("contexts out of bounds.");
			}
			TryReadConstructExplicit<Refinement>(Reader, 12, this.classes, out this.classes);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ProtectedItems _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ProtectedItems();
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
				if (!(this.entry is null))
					WriteNullExplicit(Writer, 0);
				if (!(this.allUserAttributeTypes is null))
					WriteNullExplicit(Writer, 1);
				if (!(this.attributeType is null))
				{
					if (!(Asn1.Construct.CheckSize(this.attributeType, _DefinedValues.attributeTypeSize)))
						throw new Asn1F.AsnContentException("attributeType out of bounds.");
				}
				if (!(this.attributeType is null))
					WriteSetOfExplicit(Writer, 2, this.attributeType, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.allAttributeValues is null))
				{
					if (!(Asn1.Construct.CheckSize(this.allAttributeValues, _DefinedValues.allAttributeValuesSize)))
						throw new Asn1F.AsnContentException("allAttributeValues out of bounds.");
				}
				if (!(this.allAttributeValues is null))
					WriteSetOfExplicit(Writer, 3, this.allAttributeValues, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.allUserAttributeTypesAndValues is null))
					WriteNullExplicit(Writer, 4);
				if (!(this.attributeValue is null))
				{
					if (!(Asn1.Construct.CheckSize(this.attributeValue, _DefinedValues.attributeValueSize)))
						throw new Asn1F.AsnContentException("attributeValue out of bounds.");
				}
				if (!(this.attributeValue is null))
					WriteSetOfExplicit(Writer, 5, this.attributeValue, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (!(this.selfValue is null))
				{
					if (!(Asn1.Construct.CheckSize(this.selfValue, _DefinedValues.selfValueSize)))
						throw new Asn1F.AsnContentException("selfValue out of bounds.");
				}
				if (!(this.selfValue is null))
					WriteSetOfExplicit(Writer, 6, this.selfValue, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.rangeOfValues is null))
					WriteConstructExplicit(Writer, 7, this.rangeOfValues);
				if (!(this.maxValueCount is null))
				{
					if (!(Asn1.Construct.CheckSize(this.maxValueCount, _DefinedValues.maxValueCountSize)))
						throw new Asn1F.AsnContentException("maxValueCount out of bounds.");
				}
				if (!(this.maxValueCount is null))
					WriteSetOfExplicit(Writer, 8, this.maxValueCount, (Asn1F.AsnWriter _Writer1, MaxValueCount _Item1) => _Item1.Write(_Writer1));
				if (this.maxImmSub.HasValue)
					WriteIntegerExplicit(Writer, 9, this.maxImmSub.Value);
				if (!(this.restrictedBy is null))
				{
					if (!(Asn1.Construct.CheckSize(this.restrictedBy, _DefinedValues.restrictedBySize)))
						throw new Asn1F.AsnContentException("restrictedBy out of bounds.");
				}
				if (!(this.restrictedBy is null))
					WriteSetOfExplicit(Writer, 10, this.restrictedBy, (Asn1F.AsnWriter _Writer1, RestrictedValue _Item1) => _Item1.Write(_Writer1));
				if (!(this.contexts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.contexts, _DefinedValues.contextsSize)))
						throw new Asn1F.AsnContentException("contexts out of bounds.");
				}
				if (!(this.contexts is null))
					WriteSetOfExplicit(Writer, 11, this.contexts, (Asn1F.AsnWriter _Writer1, ContextAssertion _Item1) => _Item1.Write(_Writer1));
				if (!(this.classes is null))
					WriteConstructExplicit(Writer, 12, this.classes);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ProtectedItems _Typed)) return false;
			if (this.GetType() == typeof(ProtectedItems) && Object.GetType() != typeof(ProtectedItems)) return Object.Equals(this);
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.allUserAttributeTypes, _Typed.allUserAttributeTypes)) return false;
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.allAttributeValues, _Typed.allAttributeValues)) return false;
			if (!AreEqual(this.allUserAttributeTypesAndValues, _Typed.allUserAttributeTypesAndValues)) return false;
			if (!AreEqual(this.attributeValue, _Typed.attributeValue)) return false;
			if (!AreEqual(this.selfValue, _Typed.selfValue)) return false;
			if (!AreEqual(this.rangeOfValues, _Typed.rangeOfValues)) return false;
			if (!AreEqual(this.maxValueCount, _Typed.maxValueCount)) return false;
			if (!AreEqual(this.maxImmSub, _Typed.maxImmSub)) return false;
			if (!AreEqual(this.restrictedBy, _Typed.restrictedBy)) return false;
			if (!AreEqual(this.contexts, _Typed.contexts)) return false;
			if (!AreEqual(this.classes, _Typed.classes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.allUserAttributeTypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.allAttributeValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.allUserAttributeTypesAndValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.selfValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rangeOfValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maxValueCount);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maxImmSub);
			_Result ^= _Result << 5 ^ CalcHashCode(this.restrictedBy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.classes);
			return _Result;
		}
	}

	public partial class MaxValueCount : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public System.Numerics.BigInteger maxCount;

		public static MaxValueCount Create(Asn1F.AsnReader Reader)
		{
			MaxValueCount _Result = new MaxValueCount();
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
			this.maxCount = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MaxValueCount _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MaxValueCount();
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
				WriteInteger(Writer, this.maxCount);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MaxValueCount _Typed)) return false;
			if (this.GetType() == typeof(MaxValueCount) && Object.GetType() != typeof(MaxValueCount)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.maxCount, _Typed.maxCount)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maxCount);
			return _Result;
		}
	}

	public partial class RestrictedValue : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public Asn1.ObjectId valuesIn;

		public static RestrictedValue Create(Asn1F.AsnReader Reader)
		{
			RestrictedValue _Result = new RestrictedValue();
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
			this.valuesIn = ReadObjectId(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RestrictedValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RestrictedValue();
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
				WriteObjectId(Writer, this.valuesIn);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RestrictedValue _Typed)) return false;
			if (this.GetType() == typeof(RestrictedValue) && Object.GetType() != typeof(RestrictedValue)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.valuesIn, _Typed.valuesIn)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.valuesIn);
			return _Result;
		}
	}

	public partial class UserClasses : Asn1.Construct
	{
		public object allUsers;
		public object thisEntry;
		public NameAndOptionalUID[] name;
		public NameAndOptionalUID[] userGroup;
		public SubtreeSpecification[] subtree;

		public static UserClasses Create(Asn1F.AsnReader Reader)
		{
			UserClasses _Result = new UserClasses();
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
			TryReadNullExplicit(Reader, 0, out this.allUsers);
			TryReadNullExplicit(Reader, 1, out this.thisEntry);
			TryReadArrayExplicit<NameAndOptionalUID>(Reader, 2, (Asn1F.AsnReader _Reader1, out NameAndOptionalUID _Item1) => NameAndOptionalUID.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			TryReadArrayExplicit<NameAndOptionalUID>(Reader, 3, (Asn1F.AsnReader _Reader1, out NameAndOptionalUID _Item1) => NameAndOptionalUID.TryCreate(_Reader1, out _Item1), this.userGroup, out this.userGroup);
			if (!(this.userGroup is null))
			{
				if (!(Asn1.Construct.CheckSize(this.userGroup, _DefinedValues.userGroupSize)))
					throw new Asn1F.AsnContentException("userGroup out of bounds.");
			}
			TryReadArrayExplicit<SubtreeSpecification>(Reader, 4, (Asn1F.AsnReader _Reader1, out SubtreeSpecification _Item1) => SubtreeSpecification.TryCreate(_Reader1, out _Item1), this.subtree, out this.subtree);
			if (!(this.subtree is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subtree, _DefinedValues.subtreeSize)))
					throw new Asn1F.AsnContentException("subtree out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UserClasses _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UserClasses();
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
				if (!(this.allUsers is null))
					WriteNullExplicit(Writer, 0);
				if (!(this.thisEntry is null))
					WriteNullExplicit(Writer, 1);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOfExplicit(Writer, 2, this.name, (Asn1F.AsnWriter _Writer1, NameAndOptionalUID _Item1) => _Item1.Write(_Writer1));
				if (!(this.userGroup is null))
				{
					if (!(Asn1.Construct.CheckSize(this.userGroup, _DefinedValues.userGroupSize)))
						throw new Asn1F.AsnContentException("userGroup out of bounds.");
				}
				if (!(this.userGroup is null))
					WriteSetOfExplicit(Writer, 3, this.userGroup, (Asn1F.AsnWriter _Writer1, NameAndOptionalUID _Item1) => _Item1.Write(_Writer1));
				if (!(this.subtree is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subtree, _DefinedValues.subtreeSize)))
						throw new Asn1F.AsnContentException("subtree out of bounds.");
				}
				if (!(this.subtree is null))
					WriteSetOfExplicit(Writer, 4, this.subtree, (Asn1F.AsnWriter _Writer1, SubtreeSpecification _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UserClasses _Typed)) return false;
			if (this.GetType() == typeof(UserClasses) && Object.GetType() != typeof(UserClasses)) return Object.Equals(this);
			if (!AreEqual(this.allUsers, _Typed.allUsers)) return false;
			if (!AreEqual(this.thisEntry, _Typed.thisEntry)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.userGroup, _Typed.userGroup)) return false;
			if (!AreEqual(this.subtree, _Typed.subtree)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.allUsers);
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userGroup);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subtree);
			return _Result;
		}
	}

	public partial class ItemPermission : Asn1.Construct
	{
		public System.Numerics.BigInteger? precedence;
		public UserClasses userClasses;
		public GrantsAndDenials grantsAndDenials;

		public static ItemPermission Create(Asn1F.AsnReader Reader)
		{
			ItemPermission _Result = new ItemPermission();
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
			TryReadInteger(Reader, this.precedence, out this.precedence);
			if (!(this.precedence is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.precedence, _DefinedValues.precedenceInSet)))
					throw new Asn1F.AsnContentException("precedence out of bounds.");
			}
			this.userClasses = UserClasses.Create(Reader);
			this.grantsAndDenials = ReadEnumeration<GrantsAndDenials>(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ItemPermission _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ItemPermission();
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
				if (!(this.precedence is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.precedence, _DefinedValues.precedenceInSet)))
						throw new Asn1F.AsnContentException("precedence out of bounds.");
				}
				if (this.precedence.HasValue)
					WriteInteger(Writer, this.precedence.Value);
				this.userClasses.Write(Writer);
				WriteBitString(Writer, this.grantsAndDenials);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ItemPermission _Typed)) return false;
			if (this.GetType() == typeof(ItemPermission) && Object.GetType() != typeof(ItemPermission)) return Object.Equals(this);
			if (!AreEqual(this.precedence, _Typed.precedence)) return false;
			if (!AreEqual(this.userClasses, _Typed.userClasses)) return false;
			if (!AreEqual(this.grantsAndDenials, _Typed.grantsAndDenials)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.precedence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userClasses);
			_Result ^= _Result << 5 ^ CalcHashCode(this.grantsAndDenials);
			return _Result;
		}
	}

	public partial class UserPermission : Asn1.Construct
	{
		public System.Numerics.BigInteger? precedence;
		public ProtectedItems protectedItems;
		public GrantsAndDenials grantsAndDenials;

		public static UserPermission Create(Asn1F.AsnReader Reader)
		{
			UserPermission _Result = new UserPermission();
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
			TryReadInteger(Reader, this.precedence, out this.precedence);
			if (!(this.precedence is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.precedence, _DefinedValues.precedenceInSet)))
					throw new Asn1F.AsnContentException("precedence out of bounds.");
			}
			this.protectedItems = ProtectedItems.Create(Reader);
			this.grantsAndDenials = ReadEnumeration<GrantsAndDenials>(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UserPermission _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UserPermission();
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
				if (!(this.precedence is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.precedence, _DefinedValues.precedenceInSet)))
						throw new Asn1F.AsnContentException("precedence out of bounds.");
				}
				if (this.precedence.HasValue)
					WriteInteger(Writer, this.precedence.Value);
				this.protectedItems.Write(Writer);
				WriteBitString(Writer, this.grantsAndDenials);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UserPermission _Typed)) return false;
			if (this.GetType() == typeof(UserPermission) && Object.GetType() != typeof(UserPermission)) return Object.Equals(this);
			if (!AreEqual(this.precedence, _Typed.precedence)) return false;
			if (!AreEqual(this.protectedItems, _Typed.protectedItems)) return false;
			if (!AreEqual(this.grantsAndDenials, _Typed.grantsAndDenials)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.precedence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protectedItems);
			_Result ^= _Result << 5 ^ CalcHashCode(this.grantsAndDenials);
			return _Result;
		}
	}

	public partial class AuthenticationLevel : Asn1.Construct
	{
		public partial class basicLevelsSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum levelEnum
			{
				none = 0,
				simple = 1,
				strong = 2
			}

			public levelEnum level;
			public System.Numerics.BigInteger? localQualifier;
			public bool? signed = false;

			public static basicLevelsSeq Create(Asn1F.AsnReader Reader)
			{
				basicLevelsSeq _Result = new basicLevelsSeq();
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
				this.level = ReadEnumeration<levelEnum>(Reader);
				TryReadInteger(Reader, this.localQualifier, out this.localQualifier);
				TryReadBoolean(Reader, this.signed, out this.signed);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out basicLevelsSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new basicLevelsSeq();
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
					WriteEnumeration(Writer, this.level);
					if (this.localQualifier.HasValue)
						WriteInteger(Writer, this.localQualifier.Value);
					if (this.signed.HasValue && !this.signed.Value.Equals(false))
						WriteBoolean(Writer, this.signed.Value);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is basicLevelsSeq _Typed)) return false;
				if (this.GetType() == typeof(basicLevelsSeq) && Object.GetType() != typeof(basicLevelsSeq)) return Object.Equals(this);
				if (!AreEqual(this.level, _Typed.level)) return false;
				if (!AreEqual(this.localQualifier, _Typed.localQualifier)) return false;
				if (!AreEqual(this.signed, _Typed.signed)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.level);
				_Result ^= _Result << 5 ^ CalcHashCode(this.localQualifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
				return _Result;
			}
		}

		public enum _Options
		{
			basicLevels,
			other
		}

		public _Options _choice;
		public basicLevelsSeq basicLevels;
		public EXTERNAL other;

		public static AuthenticationLevel Create(Asn1F.AsnReader Reader)
		{
			AuthenticationLevel _Result = new AuthenticationLevel();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.basicLevels = basicLevelsSeq.Create(Reader);
					this._choice = _Options.basicLevels;
					break;

				case 40: // InstanceOf, constructed
					this.other = EXTERNAL.Create(Reader);
					this._choice = _Options.other;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthenticationLevel _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 40:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new AuthenticationLevel();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.basicLevels:
					if (!(this.basicLevels is null))
						this.basicLevels.Write(Writer);
					break;

				case _Options.other:
					if (!(this.other is null))
						this.other.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthenticationLevel _Typed)) return false;
			if (this.GetType() == typeof(AuthenticationLevel) && Object.GetType() != typeof(AuthenticationLevel)) return Object.Equals(this);
			if (!AreEqual(this.basicLevels, _Typed.basicLevels)) return false;
			if (!AreEqual(this.other, _Typed.other)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.basicLevels);
			_Result ^= _Result << 5 ^ CalcHashCode(this.other);
			return _Result;
		}
	}

	[System.Flags]
	public enum GrantsAndDenials
	{
		grantAdd = 1,
		denyAdd = 2,
		grantDiscloseOnError = 4,
		denyDiscloseOnError = 8,
		grantRead = 16,
		denyRead = 32,
		grantRemove = 64,
		denyRemove = 128,
		grantBrowse = 256,
		denyBrowse = 512,
		grantExport = 1024,
		denyExport = 2048,
		grantImport = 4096,
		denyImport = 8192,
		grantModify = 16384,
		denyModify = 32768,
		grantRename = 65536,
		denyRename = 131072,
		grantReturnDN = 262144,
		denyReturnDN = 524288,
		grantCompare = 1048576,
		denyCompare = 2097152,
		grantFilterMatch = 4194304,
		denyFilterMatch = 8388608,
		grantInvoke = 16777216,
		denyInvoke = 33554432
	}

	public partial class prescriptiveACI : ATTRIBUTE
	{
		public prescriptiveACI()
		{
			this.Type = new ACIItem();
			this.equality_match = new directoryStringFirstComponentMatch();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.BasicAccessControl._DefinedValues.id_aca_prescriptiveACI;
		}

		public new static prescriptiveACI Create(Asn1F.AsnReader Reader)
		{
			prescriptiveACI _Result = new prescriptiveACI();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out prescriptiveACI _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new prescriptiveACI();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class entryACI : ATTRIBUTE
	{
		public entryACI()
		{
			this.Type = new ACIItem();
			this.equality_match = new directoryStringFirstComponentMatch();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.BasicAccessControl._DefinedValues.id_aca_entryACI;
		}

		public new static entryACI Create(Asn1F.AsnReader Reader)
		{
			entryACI _Result = new entryACI();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out entryACI _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new entryACI();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subentryACI : ATTRIBUTE
	{
		public subentryACI()
		{
			this.Type = new ACIItem();
			this.equality_match = new directoryStringFirstComponentMatch();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.BasicAccessControl._DefinedValues.id_aca_subentryACI;
		}

		public new static subentryACI Create(Asn1F.AsnReader Reader)
		{
			subentryACI _Result = new subentryACI();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subentryACI _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subentryACI();
			_Result.Read(Reader);
			return true;
		}
	}

}

namespace Waher.Security.PKCS.Certificates
{
	public partial class EXTERNAL : Asn1.Construct
	{
		public partial class encodingChoice : Asn1.Construct
		{
			public enum _Options
			{
				single_ASN1_type,
				octet_aligned,
				arbitrary
			}

			public _Options _choice;
			public object single_ASN1_type;
			public byte[] octet_aligned;
			public byte[] arbitrary;

			public static encodingChoice Create(Asn1F.AsnReader Reader)
			{
				encodingChoice _Result = new encodingChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.single_ASN1_type = ReadAnyExplicit(Reader, 0);
						this._choice = _Options.single_ASN1_type;
						break;

					case 129: // CONTEXT SPECIFIC [1]
					case 161: // CONTEXT SPECIFIC [1], constructed
						this.octet_aligned = ReadOctetStringImplicit(Reader, 1);
						this._choice = _Options.octet_aligned;
						break;

					case 130: // CONTEXT SPECIFIC [2]
					case 162: // CONTEXT SPECIFIC [2], constructed
						this.arbitrary = ReadBitStringImplicit(Reader, 2);
						this._choice = _Options.arbitrary;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out encodingChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 129:
					case 130:
					case 160:
					case 161:
					case 162:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new encodingChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.single_ASN1_type:
						if (!(this.single_ASN1_type is null))
							WriteAnyExplicit(Writer, 0, this.single_ASN1_type);
						break;

					case _Options.octet_aligned:
						if (!(this.octet_aligned is null))
							WriteOctetStringImplicit(Writer, 1, this.octet_aligned);
						break;

					case _Options.arbitrary:
						if (!(this.arbitrary is null))
							WriteBitStringImplicit(Writer, 2, this.arbitrary);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is encodingChoice _Typed)) return false;
				if (this.GetType() == typeof(encodingChoice) && Object.GetType() != typeof(encodingChoice)) return Object.Equals(this);
				if (!AreEqual(this.single_ASN1_type, _Typed.single_ASN1_type)) return false;
				if (!AreEqual(this.octet_aligned, _Typed.octet_aligned)) return false;
				if (!AreEqual(this.arbitrary, _Typed.arbitrary)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.single_ASN1_type);
				_Result ^= _Result << 5 ^ CalcHashCode(this.octet_aligned);
				_Result ^= _Result << 5 ^ CalcHashCode(this.arbitrary);
				return _Result;
			}
		}

		public Asn1.ObjectId direct_reference;
		public System.Numerics.BigInteger? indirect_reference;
		public string data_value_descriptor;
		public encodingChoice encoding;

		public static EXTERNAL Create(Asn1F.AsnReader Reader)
		{
			EXTERNAL _Result = new EXTERNAL();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Universal, 8, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadObjectId(Reader, this.direct_reference, out this.direct_reference);
			TryReadInteger(Reader, this.indirect_reference, out this.indirect_reference);
			TryReadStringImplicit(Reader, UniversalTag(7), Asn1F.UniversalTagNumber.GraphicString, this.data_value_descriptor, out this.data_value_descriptor);
			this.encoding = encodingChoice.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EXTERNAL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Universal, 8)))
			{
				_Result = null;
				return false;
			}

			_Result = new EXTERNAL();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Universal, 8, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (!(this.direct_reference is null))
					WriteObjectId(Writer, this.direct_reference);
				if (this.indirect_reference.HasValue)
					WriteInteger(Writer, this.indirect_reference.Value);
				if (!(this.data_value_descriptor is null))
					WriteStringImplicit(Writer, UniversalTag(7), this.data_value_descriptor, Asn1F.UniversalTagNumber.GraphicString);
				this.encoding.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EXTERNAL _Typed)) return false;
			if (this.GetType() == typeof(EXTERNAL) && Object.GetType() != typeof(EXTERNAL)) return Object.Equals(this);
			if (!AreEqual(this.direct_reference, _Typed.direct_reference)) return false;
			if (!AreEqual(this.indirect_reference, _Typed.indirect_reference)) return false;
			if (!AreEqual(this.data_value_descriptor, _Typed.data_value_descriptor)) return false;
			if (!AreEqual(this.encoding, _Typed.encoding)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.direct_reference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.indirect_reference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.data_value_descriptor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encoding);
			return _Result;
		}
	}

}

namespace Waher.Security.PKCS.Certificates
{
}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
