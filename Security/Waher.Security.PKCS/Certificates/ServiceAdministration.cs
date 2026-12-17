using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\ServiceAdministration.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.ServiceAdministration
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet contextValueSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static MATCHING_RESTRICTION[] SupportedMatchingRestrictions = new MATCHING_RESTRICTION[]
		{
		};
		public static readonly Asn1.Construct.ISet selectedValuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet defaultValuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet contextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet matchingUseSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet contextsSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mappingSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet substitutionSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet tighteningsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet relaxationsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet inputAttributeTypesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet outputAttributeTypesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet additionalControlSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class SearchRule : Asn1.Construct
	{
		public System.Numerics.BigInteger id;
		public Asn1.ObjectId dmdId;
		public Asn1.ObjectId serviceType;
		public System.Numerics.BigInteger? userClass;
		public RequestAttribute[] inputAttributeTypes;
		public AttributeCombination attributeCombination = new AttributeCombination() { _choice = AttributeCombination._Options.and, and = new AttributeCombination[] { } };
		public ResultAttribute[] outputAttributeTypes;
		public ControlOptions defaultControls;
		public ControlOptions mandatoryControls;
		public ControlOptions searchRuleControls;
		public FamilyGrouping? familyGrouping;
		public FamilyReturn familyReturn;
		public RelaxationPolicy relaxation;
		public Asn1.ObjectId[] additionalControl;
		public AllowedSubset? allowedSubset = (AllowedSubset)7;
		public ImposedSubset? imposedSubset;
		public EntryLimit entryLimit;

		public static SearchRule Create(Asn1F.AsnReader Reader)
		{
			SearchRule _Result = new SearchRule();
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
			this.id = ReadInteger(Reader);
			this.dmdId = ReadObjectIdExplicit(Reader, 0);
			TryReadObjectIdExplicit(Reader, 1, this.serviceType, out this.serviceType);
			TryReadIntegerExplicit(Reader, 2, this.userClass, out this.userClass);
			TryReadArrayExplicit<RequestAttribute>(Reader, 3, (Asn1F.AsnReader _Reader1, out RequestAttribute _Item1) => RequestAttribute.TryCreate(_Reader1, out _Item1), this.inputAttributeTypes, out this.inputAttributeTypes);
			if (!(this.inputAttributeTypes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.inputAttributeTypes, _DefinedValues.inputAttributeTypesSize)))
					throw new Asn1F.AsnContentException("inputAttributeTypes out of bounds.");
			}
			TryReadConstructExplicit<AttributeCombination>(Reader, 4, this.attributeCombination, out this.attributeCombination);
			TryReadArrayExplicit<ResultAttribute>(Reader, 5, (Asn1F.AsnReader _Reader1, out ResultAttribute _Item1) => ResultAttribute.TryCreate(_Reader1, out _Item1), this.outputAttributeTypes, out this.outputAttributeTypes);
			if (!(this.outputAttributeTypes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.outputAttributeTypes, _DefinedValues.outputAttributeTypesSize)))
					throw new Asn1F.AsnContentException("outputAttributeTypes out of bounds.");
			}
			TryReadConstructExplicit<ControlOptions>(Reader, 6, this.defaultControls, out this.defaultControls);
			TryReadConstructExplicit<ControlOptions>(Reader, 7, this.mandatoryControls, out this.mandatoryControls);
			TryReadConstructExplicit<ControlOptions>(Reader, 8, this.searchRuleControls, out this.searchRuleControls);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 9, this.familyGrouping, out this.familyGrouping);
			TryReadConstructExplicit<FamilyReturn>(Reader, 10, this.familyReturn, out this.familyReturn);
			TryReadConstructExplicit<RelaxationPolicy>(Reader, 11, this.relaxation, out this.relaxation);
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 12, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.additionalControl, out this.additionalControl);
			if (!(this.additionalControl is null))
			{
				if (!(Asn1.Construct.CheckSize(this.additionalControl, _DefinedValues.additionalControlSize)))
					throw new Asn1F.AsnContentException("additionalControl out of bounds.");
			}
			TryReadEnumerationExplicit<AllowedSubset>(Reader, 13, this.allowedSubset, out this.allowedSubset);
			TryReadEnumerationExplicit<ImposedSubset>(Reader, 14, this.imposedSubset, out this.imposedSubset);
			TryReadConstructExplicit<EntryLimit>(Reader, 15, this.entryLimit, out this.entryLimit);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchRule _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SearchRule();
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
				WriteInteger(Writer, this.id);
				WriteObjectIdExplicit(Writer, 0, this.dmdId);
				if (!(this.serviceType is null))
					WriteObjectIdExplicit(Writer, 1, this.serviceType);
				if (this.userClass.HasValue)
					WriteIntegerExplicit(Writer, 2, this.userClass.Value);
				if (!(this.inputAttributeTypes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.inputAttributeTypes, _DefinedValues.inputAttributeTypesSize)))
						throw new Asn1F.AsnContentException("inputAttributeTypes out of bounds.");
				}
				if (!(this.inputAttributeTypes is null))
					WriteArrayExplicit(Writer, 3, this.inputAttributeTypes, (Asn1F.AsnWriter _Writer1, RequestAttribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.attributeCombination is null) && !AreEqual(this.attributeCombination, new AttributeCombination() { _choice = AttributeCombination._Options.and, and = new AttributeCombination[] { } }))
					WriteConstructExplicit(Writer, 4, this.attributeCombination);
				if (!(this.outputAttributeTypes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.outputAttributeTypes, _DefinedValues.outputAttributeTypesSize)))
						throw new Asn1F.AsnContentException("outputAttributeTypes out of bounds.");
				}
				if (!(this.outputAttributeTypes is null))
					WriteArrayExplicit(Writer, 5, this.outputAttributeTypes, (Asn1F.AsnWriter _Writer1, ResultAttribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.defaultControls is null))
					WriteConstructExplicit(Writer, 6, this.defaultControls);
				if (!(this.mandatoryControls is null))
					WriteConstructExplicit(Writer, 7, this.mandatoryControls);
				if (!(this.searchRuleControls is null))
					WriteConstructExplicit(Writer, 8, this.searchRuleControls);
				if (this.familyGrouping.HasValue)
					WriteEnumerationExplicit(Writer, 9, this.familyGrouping.Value);
				if (!(this.familyReturn is null))
					WriteConstructExplicit(Writer, 10, this.familyReturn);
				if (!(this.relaxation is null))
					WriteConstructExplicit(Writer, 11, this.relaxation);
				if (!(this.additionalControl is null))
				{
					if (!(Asn1.Construct.CheckSize(this.additionalControl, _DefinedValues.additionalControlSize)))
						throw new Asn1F.AsnContentException("additionalControl out of bounds.");
				}
				if (!(this.additionalControl is null))
					WriteArrayExplicit(Writer, 12, this.additionalControl, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (this.allowedSubset.HasValue && !this.allowedSubset.Value.Equals((AllowedSubset)7))
					WriteBitStringExplicit(Writer, 13, this.allowedSubset.Value);
				if (this.imposedSubset.HasValue)
					WriteEnumerationExplicit(Writer, 14, this.imposedSubset.Value);
				if (!(this.entryLimit is null))
					WriteConstructExplicit(Writer, 15, this.entryLimit);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchRule _Typed)) return false;
			if (this.GetType() == typeof(SearchRule) && Object.GetType() != typeof(SearchRule)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.dmdId, _Typed.dmdId)) return false;
			if (!AreEqual(this.serviceType, _Typed.serviceType)) return false;
			if (!AreEqual(this.userClass, _Typed.userClass)) return false;
			if (!AreEqual(this.inputAttributeTypes, _Typed.inputAttributeTypes)) return false;
			if (!AreEqual(this.attributeCombination, _Typed.attributeCombination)) return false;
			if (!AreEqual(this.outputAttributeTypes, _Typed.outputAttributeTypes)) return false;
			if (!AreEqual(this.defaultControls, _Typed.defaultControls)) return false;
			if (!AreEqual(this.mandatoryControls, _Typed.mandatoryControls)) return false;
			if (!AreEqual(this.searchRuleControls, _Typed.searchRuleControls)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			if (!AreEqual(this.familyReturn, _Typed.familyReturn)) return false;
			if (!AreEqual(this.relaxation, _Typed.relaxation)) return false;
			if (!AreEqual(this.additionalControl, _Typed.additionalControl)) return false;
			if (!AreEqual(this.allowedSubset, _Typed.allowedSubset)) return false;
			if (!AreEqual(this.imposedSubset, _Typed.imposedSubset)) return false;
			if (!AreEqual(this.entryLimit, _Typed.entryLimit)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dmdId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.inputAttributeTypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeCombination);
			_Result ^= _Result << 5 ^ CalcHashCode(this.outputAttributeTypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.defaultControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mandatoryControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchRuleControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyReturn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.relaxation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.additionalControl);
			_Result ^= _Result << 5 ^ CalcHashCode(this.allowedSubset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.imposedSubset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryLimit);
			return _Result;
		}
	}

	public partial class SearchRuleId : Asn1.Construct
	{
		public System.Numerics.BigInteger id;
		public Asn1.ObjectId dmdId;

		public static SearchRuleId Create(Asn1F.AsnReader Reader)
		{
			SearchRuleId _Result = new SearchRuleId();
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
			this.id = ReadInteger(Reader);
			this.dmdId = ReadObjectIdExplicit(Reader, 0);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchRuleId _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SearchRuleId();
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
				WriteInteger(Writer, this.id);
				WriteObjectIdExplicit(Writer, 0, this.dmdId);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchRuleId _Typed)) return false;
			if (this.GetType() == typeof(SearchRuleId) && Object.GetType() != typeof(SearchRuleId)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.dmdId, _Typed.dmdId)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dmdId);
			return _Result;
		}
	}

	[System.Flags]
	public enum AllowedSubset
	{
		baseObject = 1,
		oneLevel = 2,
		wholeSubtree = 4
	}

	[Asn1.Extensible]
	public enum ImposedSubset
	{
		baseObject = 0,
		oneLevel = 1,
		wholeSubtree = 2
	}

	public partial class RequestAttribute : Asn1.Construct
	{
		public partial class defaultValuesSeq : Asn1.Construct
		{
			public Asn1.ObjectId entryType;
			public object[] values;

			public static defaultValuesSeq Create(Asn1F.AsnReader Reader)
			{
				defaultValuesSeq _Result = new defaultValuesSeq();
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
				TryReadObjectId(Reader, this.entryType, out this.entryType);
				this.values = ReadSequenceOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1));
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out defaultValuesSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new defaultValuesSeq();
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
					if (!(this.entryType is null))
						WriteObjectId(Writer, this.entryType);
					WriteArray(Writer, this.values, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is defaultValuesSeq _Typed)) return false;
				if (this.GetType() == typeof(defaultValuesSeq) && Object.GetType() != typeof(defaultValuesSeq)) return Object.Equals(this);
				if (!AreEqual(this.entryType, _Typed.entryType)) return false;
				if (!AreEqual(this.values, _Typed.values)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.entryType);
				_Result ^= _Result << 5 ^ CalcHashCode(this.values);
				return _Result;
			}
		}

		public Asn1.ObjectId attributeType;
		public bool? includeSubtypes = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type[] selectedValues;
		public byte[][] _rawselectedValues;
		public defaultValuesSeq[] defaultValues;
		public ContextProfile[] contexts;
		public ContextCombination contextCombination = new ContextCombination() { _choice = ContextCombination._Options.and, and = new ContextCombination[] { } };
		public MatchingUse[] matchingUse;

		public static RequestAttribute Create(Asn1F.AsnReader Reader)
		{
			RequestAttribute _Result = new RequestAttribute();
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
			this.attributeType = ReadObjectId(Reader);
			TryReadBooleanExplicit(Reader, 0, this.includeSubtypes, out this.includeSubtypes);
			TryReadArrayExplicit<byte[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1), this._rawselectedValues, out this._rawselectedValues);
			if (!(this._rawselectedValues is null))
			{
				if (!(Asn1.Construct.CheckSize(this._rawselectedValues, _DefinedValues.selectedValuesSize)))
					throw new Asn1F.AsnContentException("selectedValues out of bounds.");
			}
			TryReadArrayExplicit<defaultValuesSeq>(Reader, 2, (Asn1F.AsnReader _Reader1, out defaultValuesSeq _Item1) => defaultValuesSeq.TryCreate(_Reader1, out _Item1), this.defaultValues, out this.defaultValues);
			if (!(this.defaultValues is null))
			{
				if (!(Asn1.Construct.CheckSize(this.defaultValues, _DefinedValues.defaultValuesSize)))
					throw new Asn1F.AsnContentException("defaultValues out of bounds.");
			}
			TryReadArrayExplicit<ContextProfile>(Reader, 3, (Asn1F.AsnReader _Reader1, out ContextProfile _Item1) => ContextProfile.TryCreate(_Reader1, out _Item1), this.contexts, out this.contexts);
			if (!(this.contexts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.contexts, _DefinedValues.contextsSize)))
					throw new Asn1F.AsnContentException("contexts out of bounds.");
			}
			TryReadConstructExplicit<ContextCombination>(Reader, 4, this.contextCombination, out this.contextCombination);
			TryReadArrayExplicit<MatchingUse>(Reader, 5, (Asn1F.AsnReader _Reader1, out MatchingUse _Item1) => MatchingUse.TryCreate(_Reader1, out _Item1), this.matchingUse, out this.matchingUse);
			if (!(this.matchingUse is null))
			{
				if (!(Asn1.Construct.CheckSize(this.matchingUse, _DefinedValues.matchingUseSize)))
					throw new Asn1F.AsnContentException("matchingUse out of bounds.");
			}

			this.selectedValues = DecodeIdentifiables<Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type>(this.attributeType, this._rawselectedValues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RequestAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RequestAttribute();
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
				WriteObjectId(Writer, this.attributeType);
				if (this.includeSubtypes.HasValue && !this.includeSubtypes.Value.Equals(false))
					WriteBooleanExplicit(Writer, 0, this.includeSubtypes.Value);
				if (!(this._rawselectedValues is null))
				{
					if (!(Asn1.Construct.CheckSize(this._rawselectedValues, _DefinedValues.selectedValuesSize)))
						throw new Asn1F.AsnContentException("selectedValues out of bounds.");
				}
				if (!(this.selectedValues is null) || !(this._rawselectedValues is null))
					WriteArrayExplicit(Writer, 1, EncodeIdentifiables(this.selectedValues, this._rawselectedValues, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
				if (!(this.defaultValues is null))
				{
					if (!(Asn1.Construct.CheckSize(this.defaultValues, _DefinedValues.defaultValuesSize)))
						throw new Asn1F.AsnContentException("defaultValues out of bounds.");
				}
				if (!(this.defaultValues is null))
					WriteArrayExplicit(Writer, 2, this.defaultValues, (Asn1F.AsnWriter _Writer1, defaultValuesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.contexts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.contexts, _DefinedValues.contextsSize)))
						throw new Asn1F.AsnContentException("contexts out of bounds.");
				}
				if (!(this.contexts is null))
					WriteArrayExplicit(Writer, 3, this.contexts, (Asn1F.AsnWriter _Writer1, ContextProfile _Item1) => _Item1.Write(_Writer1));
				if (!(this.contextCombination is null) && !AreEqual(this.contextCombination, new ContextCombination() { _choice = ContextCombination._Options.and, and = new ContextCombination[] { } }))
					WriteConstructExplicit(Writer, 4, this.contextCombination);
				if (!(this.matchingUse is null))
				{
					if (!(Asn1.Construct.CheckSize(this.matchingUse, _DefinedValues.matchingUseSize)))
						throw new Asn1F.AsnContentException("matchingUse out of bounds.");
				}
				if (!(this.matchingUse is null))
					WriteArrayExplicit(Writer, 5, this.matchingUse, (Asn1F.AsnWriter _Writer1, MatchingUse _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RequestAttribute _Typed)) return false;
			if (this.GetType() == typeof(RequestAttribute) && Object.GetType() != typeof(RequestAttribute)) return Object.Equals(this);
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.includeSubtypes, _Typed.includeSubtypes)) return false;
			if (!AreEqualIdentifiables(this.selectedValues, this._rawselectedValues, _Typed.selectedValues, _Typed._rawselectedValues)) return false;
			if (!AreEqual(this.defaultValues, _Typed.defaultValues)) return false;
			if (!AreEqual(this.contexts, _Typed.contexts)) return false;
			if (!AreEqual(this.contextCombination, _Typed.contextCombination)) return false;
			if (!AreEqual(this.matchingUse, _Typed.matchingUse)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.includeSubtypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.defaultValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextCombination);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchingUse);
			return _Result;
		}
	}

	public partial class ContextProfile : Asn1.Construct
	{
		public Asn1.ObjectId contextType;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.ICONTEXT_Assertion[] contextValue;
		public byte[][] _rawcontextValue;

		public static ContextProfile Create(Asn1F.AsnReader Reader)
		{
			ContextProfile _Result = new ContextProfile();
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
			this.contextType = ReadObjectId(Reader);
			TryReadSequenceOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1), this._rawcontextValue, out this._rawcontextValue);
			if (!(this._rawcontextValue is null))
			{
				if (!(Asn1.Construct.CheckSize(this._rawcontextValue, _DefinedValues.contextValueSize)))
					throw new Asn1F.AsnContentException("contextValue out of bounds.");
			}

			this.contextValue = DecodeIdentifiables<Waher.Security.PKCS.Certificates.UsefulDefinitions.ICONTEXT_Assertion>(this.contextType, this._rawcontextValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContextProfile _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ContextProfile();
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
				WriteObjectId(Writer, this.contextType);
				if (!(this._rawcontextValue is null))
				{
					if (!(Asn1.Construct.CheckSize(this._rawcontextValue, _DefinedValues.contextValueSize)))
						throw new Asn1F.AsnContentException("contextValue out of bounds.");
				}
				if (!(this.contextValue is null) || !(this._rawcontextValue is null))
					WriteArray(Writer, EncodeIdentifiables(this.contextValue, this._rawcontextValue, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContextProfile _Typed)) return false;
			if (this.GetType() == typeof(ContextProfile) && Object.GetType() != typeof(ContextProfile)) return Object.Equals(this);
			if (!AreEqual(this.contextType, _Typed.contextType)) return false;
			if (!AreEqualIdentifiables(this.contextValue, this._rawcontextValue, _Typed.contextValue, _Typed._rawcontextValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextType);
			return _Result;
		}
	}

	public partial class ContextCombination : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public enum _Options
		{
			context,
			and,
			or,
			not
		}

		public _Options _choice;
		public Asn1.ObjectId context;
		public ContextCombination[] and;
		public ContextCombination[] or;
		public ContextCombination not;

		public static ContextCombination Create(Asn1F.AsnReader Reader)
		{
			ContextCombination _Result = new ContextCombination();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.context = ReadObjectIdExplicit(Reader, 0);
					this._choice = _Options.context;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayExplicit<ContextCombination>(Reader, 1, (Asn1F.AsnReader _Reader1, out ContextCombination _Item1) => ContextCombination.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayExplicit<ContextCombination>(Reader, 2, (Asn1F.AsnReader _Reader1, out ContextCombination _Item1) => ContextCombination.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.or;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.not = ReadConstructExplicit<ContextCombination>(Reader, 3);
					this._choice = _Options.not;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContextCombination _Result)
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
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ContextCombination();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.context:
					if (!(this.context is null))
						WriteObjectIdExplicit(Writer, 0, this.context);
					break;

				case _Options.and:
					if (!(this.and is null))
						WriteArrayExplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, ContextCombination _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(this.or is null))
						WriteArrayExplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, ContextCombination _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.not:
					if (!(this.not is null))
						WriteConstructExplicit(Writer, 3, this.not);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContextCombination _Typed)) return false;
			if (this.GetType() == typeof(ContextCombination) && Object.GetType() != typeof(ContextCombination)) return Object.Equals(this);
			if (!AreEqual(this.context, _Typed.context)) return false;
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.context);
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.35.9":   // contextCombinations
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

	public partial class MatchingUse : Asn1.Construct
	{
		public Asn1.ObjectId restrictionType;
		public IMATCHING_RESTRICTION_Restriction restrictionValue;
		public byte[] _rawrestrictionValue;

		public static MatchingUse Create(Asn1F.AsnReader Reader)
		{
			MatchingUse _Result = new MatchingUse();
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
			this.restrictionType = ReadObjectId(Reader);
			this._rawrestrictionValue = ReadEncoded(Reader);

			this.restrictionValue = DecodeIdentifiable<IMATCHING_RESTRICTION_Restriction>(this.restrictionType, this._rawrestrictionValue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MatchingUse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MatchingUse();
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
				WriteObjectId(Writer, this.restrictionType);
				WriteEncoded(Writer, EncodeIdentifiable(this.restrictionValue, this._rawrestrictionValue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MatchingUse _Typed)) return false;
			if (this.GetType() == typeof(MatchingUse) && Object.GetType() != typeof(MatchingUse)) return Object.Equals(this);
			if (!AreEqual(this.restrictionType, _Typed.restrictionType)) return false;
			if (!AreEqualIdentifiable(this.restrictionValue, this._rawrestrictionValue, _Typed.restrictionValue, _Typed._rawrestrictionValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.restrictionType);
			return _Result;
		}
	}

	public partial class AttributeCombination : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public enum _Options
		{
			attribute,
			and,
			or,
			not
		}

		public _Options _choice;
		public Asn1.ObjectId attribute;
		public AttributeCombination[] and;
		public AttributeCombination[] or;
		public AttributeCombination not;

		public static AttributeCombination Create(Asn1F.AsnReader Reader)
		{
			AttributeCombination _Result = new AttributeCombination();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.attribute = ReadObjectIdExplicit(Reader, 0);
					this._choice = _Options.attribute;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayExplicit<AttributeCombination>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeCombination _Item1) => AttributeCombination.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayExplicit<AttributeCombination>(Reader, 2, (Asn1F.AsnReader _Reader1, out AttributeCombination _Item1) => AttributeCombination.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.or;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.not = ReadConstructExplicit<AttributeCombination>(Reader, 3);
					this._choice = _Options.not;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeCombination _Result)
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
				case 162:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new AttributeCombination();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.attribute:
					if (!(this.attribute is null))
						WriteObjectIdExplicit(Writer, 0, this.attribute);
					break;

				case _Options.and:
					if (!(this.and is null))
						WriteArrayExplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, AttributeCombination _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(this.or is null))
						WriteArrayExplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, AttributeCombination _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.not:
					if (!(this.not is null))
						WriteConstructExplicit(Writer, 3, this.not);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeCombination _Typed)) return false;
			if (this.GetType() == typeof(AttributeCombination) && Object.GetType() != typeof(AttributeCombination)) return Object.Equals(this);
			if (!AreEqual(this.attribute, _Typed.attribute)) return false;
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.35.6":   // attributeCombinations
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

	public partial class ResultAttribute : Asn1.Construct
	{
		public partial class outputValuesChoice : Asn1.Construct
		{
			public enum _Options
			{
				selectedValues,
				matchedValuesOnly
			}

			public _Options _choice;
			public object[] selectedValues;
			public object matchedValuesOnly;

			public static outputValuesChoice Create(Asn1F.AsnReader Reader)
			{
				outputValuesChoice _Result = new outputValuesChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
						this.selectedValues = ReadSequenceOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1));
						this._choice = _Options.selectedValues;
						break;

					case 5: // Null
						this.matchedValuesOnly = ReadNull(Reader);
						this._choice = _Options.matchedValuesOnly;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out outputValuesChoice _Result)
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

				_Result = new outputValuesChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.selectedValues:
						if (!(this.selectedValues is null))
							WriteArray(Writer, this.selectedValues, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
						break;

					case _Options.matchedValuesOnly:
						WriteNull(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is outputValuesChoice _Typed)) return false;
				if (this.GetType() == typeof(outputValuesChoice) && Object.GetType() != typeof(outputValuesChoice)) return Object.Equals(this);
				if (!AreEqual(this.selectedValues, _Typed.selectedValues)) return false;
				if (!AreEqual(this.matchedValuesOnly, _Typed.matchedValuesOnly)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.selectedValues);
				_Result ^= _Result << 5 ^ CalcHashCode(this.matchedValuesOnly);
				return _Result;
			}
		}

		public Asn1.ObjectId attributeType;
		public outputValuesChoice outputValues;
		public ContextProfile[] contexts;

		public static ResultAttribute Create(Asn1F.AsnReader Reader)
		{
			ResultAttribute _Result = new ResultAttribute();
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
			this.attributeType = ReadObjectId(Reader);
			outputValuesChoice.TryCreate(Reader, out this.outputValues);
			TryReadArrayExplicit<ContextProfile>(Reader, 0, (Asn1F.AsnReader _Reader1, out ContextProfile _Item1) => ContextProfile.TryCreate(_Reader1, out _Item1), this.contexts, out this.contexts);
			if (!(this.contexts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.contexts, _DefinedValues.contextsSize2)))
					throw new Asn1F.AsnContentException("contexts out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ResultAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ResultAttribute();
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
				WriteObjectId(Writer, this.attributeType);
				if (!(this.outputValues is null))
					this.outputValues.Write(Writer);
				if (!(this.contexts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.contexts, _DefinedValues.contextsSize2)))
						throw new Asn1F.AsnContentException("contexts out of bounds.");
				}
				if (!(this.contexts is null))
					WriteArrayExplicit(Writer, 0, this.contexts, (Asn1F.AsnWriter _Writer1, ContextProfile _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ResultAttribute _Typed)) return false;
			if (this.GetType() == typeof(ResultAttribute) && Object.GetType() != typeof(ResultAttribute)) return Object.Equals(this);
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.outputValues, _Typed.outputValues)) return false;
			if (!AreEqual(this.contexts, _Typed.contexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.outputValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contexts);
			return _Result;
		}
	}

	public partial class ControlOptions : Asn1.Construct
	{
		public ServiceControlOptions? serviceControls = (ServiceControlOptions)0;
		public SearchControlOptions? searchOptions = SearchControlOptions.searchAliases;
		public HierarchySelections? hierarchyOptions;

		public static ControlOptions Create(Asn1F.AsnReader Reader)
		{
			ControlOptions _Result = new ControlOptions();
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
			TryReadEnumerationExplicit<ServiceControlOptions>(Reader, 0, this.serviceControls, out this.serviceControls);
			TryReadEnumerationExplicit<SearchControlOptions>(Reader, 1, this.searchOptions, out this.searchOptions);
			TryReadEnumerationExplicit<HierarchySelections>(Reader, 2, this.hierarchyOptions, out this.hierarchyOptions);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ControlOptions _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ControlOptions();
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
				if (this.serviceControls.HasValue && !this.serviceControls.Value.Equals((ServiceControlOptions)0))
					WriteBitStringExplicit(Writer, 0, this.serviceControls.Value);
				if (this.searchOptions.HasValue && !this.searchOptions.Value.Equals(SearchControlOptions.searchAliases))
					WriteBitStringExplicit(Writer, 1, this.searchOptions.Value);
				if (this.hierarchyOptions.HasValue)
					WriteBitStringExplicit(Writer, 2, this.hierarchyOptions.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ControlOptions _Typed)) return false;
			if (this.GetType() == typeof(ControlOptions) && Object.GetType() != typeof(ControlOptions)) return Object.Equals(this);
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.searchOptions, _Typed.searchOptions)) return false;
			if (!AreEqual(this.hierarchyOptions, _Typed.hierarchyOptions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchOptions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.hierarchyOptions);
			return _Result;
		}
	}

	public partial class EntryLimit : Asn1.Construct
	{
		public System.Numerics.BigInteger @default;
		public System.Numerics.BigInteger max;

		public static EntryLimit Create(Asn1F.AsnReader Reader)
		{
			EntryLimit _Result = new EntryLimit();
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
			this.@default = ReadInteger(Reader);
			this.max = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EntryLimit _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EntryLimit();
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
				WriteInteger(Writer, this.@default);
				WriteInteger(Writer, this.max);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EntryLimit _Typed)) return false;
			if (this.GetType() == typeof(EntryLimit) && Object.GetType() != typeof(EntryLimit)) return Object.Equals(this);
			if (!AreEqual(this.@default, _Typed.@default)) return false;
			if (!AreEqual(this.max, _Typed.max)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@default);
			_Result ^= _Result << 5 ^ CalcHashCode(this.max);
			return _Result;
		}
	}

	public partial class RelaxationPolicy : Asn1.Construct
	{
		public MRMapping basic = new MRMapping() { };
		public MRMapping[] tightenings;
		public MRMapping[] relaxations;
		public System.Numerics.BigInteger? maximum;
		public System.Numerics.BigInteger? minimum = 1;

		public static RelaxationPolicy Create(Asn1F.AsnReader Reader)
		{
			RelaxationPolicy _Result = new RelaxationPolicy();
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
			TryReadConstructExplicit<MRMapping>(Reader, 0, this.basic, out this.basic);
			TryReadArrayExplicit<MRMapping>(Reader, 1, (Asn1F.AsnReader _Reader1, out MRMapping _Item1) => MRMapping.TryCreate(_Reader1, out _Item1), this.tightenings, out this.tightenings);
			if (!(this.tightenings is null))
			{
				if (!(Asn1.Construct.CheckSize(this.tightenings, _DefinedValues.tighteningsSize)))
					throw new Asn1F.AsnContentException("tightenings out of bounds.");
			}
			TryReadArrayExplicit<MRMapping>(Reader, 2, (Asn1F.AsnReader _Reader1, out MRMapping _Item1) => MRMapping.TryCreate(_Reader1, out _Item1), this.relaxations, out this.relaxations);
			if (!(this.relaxations is null))
			{
				if (!(Asn1.Construct.CheckSize(this.relaxations, _DefinedValues.relaxationsSize)))
					throw new Asn1F.AsnContentException("relaxations out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 3, this.maximum, out this.maximum);
			TryReadIntegerExplicit(Reader, 4, this.minimum, out this.minimum);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RelaxationPolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RelaxationPolicy();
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
				if (!(this.basic is null) && !AreEqual(this.basic, new MRMapping() { }))
					WriteConstructExplicit(Writer, 0, this.basic);
				if (!(this.tightenings is null))
				{
					if (!(Asn1.Construct.CheckSize(this.tightenings, _DefinedValues.tighteningsSize)))
						throw new Asn1F.AsnContentException("tightenings out of bounds.");
				}
				if (!(this.tightenings is null))
					WriteArrayExplicit(Writer, 1, this.tightenings, (Asn1F.AsnWriter _Writer1, MRMapping _Item1) => _Item1.Write(_Writer1));
				if (!(this.relaxations is null))
				{
					if (!(Asn1.Construct.CheckSize(this.relaxations, _DefinedValues.relaxationsSize)))
						throw new Asn1F.AsnContentException("relaxations out of bounds.");
				}
				if (!(this.relaxations is null))
					WriteArrayExplicit(Writer, 2, this.relaxations, (Asn1F.AsnWriter _Writer1, MRMapping _Item1) => _Item1.Write(_Writer1));
				if (this.maximum.HasValue)
					WriteIntegerExplicit(Writer, 3, this.maximum.Value);
				if (this.minimum.HasValue && !this.minimum.Value.Equals(1))
					WriteIntegerExplicit(Writer, 4, this.minimum.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RelaxationPolicy _Typed)) return false;
			if (this.GetType() == typeof(RelaxationPolicy) && Object.GetType() != typeof(RelaxationPolicy)) return Object.Equals(this);
			if (!AreEqual(this.basic, _Typed.basic)) return false;
			if (!AreEqual(this.tightenings, _Typed.tightenings)) return false;
			if (!AreEqual(this.relaxations, _Typed.relaxations)) return false;
			if (!AreEqual(this.maximum, _Typed.maximum)) return false;
			if (!AreEqual(this.minimum, _Typed.minimum)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.basic);
			_Result ^= _Result << 5 ^ CalcHashCode(this.tightenings);
			_Result ^= _Result << 5 ^ CalcHashCode(this.relaxations);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maximum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minimum);
			return _Result;
		}
	}

	public partial class MRMapping : Asn1.Construct
	{
		public Mapping[] mapping;
		public MRSubstitution[] substitution;

		public static MRMapping Create(Asn1F.AsnReader Reader)
		{
			MRMapping _Result = new MRMapping();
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
			TryReadArrayExplicit<Mapping>(Reader, 0, (Asn1F.AsnReader _Reader1, out Mapping _Item1) => Mapping.TryCreate(_Reader1, out _Item1), this.mapping, out this.mapping);
			if (!(this.mapping is null))
			{
				if (!(Asn1.Construct.CheckSize(this.mapping, _DefinedValues.mappingSize)))
					throw new Asn1F.AsnContentException("mapping out of bounds.");
			}
			TryReadArrayExplicit<MRSubstitution>(Reader, 1, (Asn1F.AsnReader _Reader1, out MRSubstitution _Item1) => MRSubstitution.TryCreate(_Reader1, out _Item1), this.substitution, out this.substitution);
			if (!(this.substitution is null))
			{
				if (!(Asn1.Construct.CheckSize(this.substitution, _DefinedValues.substitutionSize)))
					throw new Asn1F.AsnContentException("substitution out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MRMapping _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MRMapping();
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
				if (!(this.mapping is null))
				{
					if (!(Asn1.Construct.CheckSize(this.mapping, _DefinedValues.mappingSize)))
						throw new Asn1F.AsnContentException("mapping out of bounds.");
				}
				if (!(this.mapping is null))
					WriteArrayExplicit(Writer, 0, this.mapping, (Asn1F.AsnWriter _Writer1, Mapping _Item1) => _Item1.Write(_Writer1));
				if (!(this.substitution is null))
				{
					if (!(Asn1.Construct.CheckSize(this.substitution, _DefinedValues.substitutionSize)))
						throw new Asn1F.AsnContentException("substitution out of bounds.");
				}
				if (!(this.substitution is null))
					WriteArrayExplicit(Writer, 1, this.substitution, (Asn1F.AsnWriter _Writer1, MRSubstitution _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MRMapping _Typed)) return false;
			if (this.GetType() == typeof(MRMapping) && Object.GetType() != typeof(MRMapping)) return Object.Equals(this);
			if (!AreEqual(this.mapping, _Typed.mapping)) return false;
			if (!AreEqual(this.substitution, _Typed.substitution)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mapping);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substitution);
			return _Result;
		}
	}

	public partial class Mapping : Asn1.Construct
	{
		public Asn1.ObjectId mappingFunction;
		public System.Numerics.BigInteger? level = 0;

		public static Mapping Create(Asn1F.AsnReader Reader)
		{
			Mapping _Result = new Mapping();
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
			this.mappingFunction = ReadObjectId(Reader);
			TryReadInteger(Reader, this.level, out this.level);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Mapping _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Mapping();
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
				WriteObjectId(Writer, this.mappingFunction);
				if (this.level.HasValue && !this.level.Value.Equals(0))
					WriteInteger(Writer, this.level.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Mapping _Typed)) return false;
			if (this.GetType() == typeof(Mapping) && Object.GetType() != typeof(Mapping)) return Object.Equals(this);
			if (!AreEqual(this.mappingFunction, _Typed.mappingFunction)) return false;
			if (!AreEqual(this.level, _Typed.level)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mappingFunction);
			_Result ^= _Result << 5 ^ CalcHashCode(this.level);
			return _Result;
		}
	}

	public partial class MRSubstitution : Asn1.Construct
	{
		public Asn1.ObjectId attribute;
		public Asn1.ObjectId oldMatchingRule;
		public Asn1.ObjectId newMatchingRule;

		public static MRSubstitution Create(Asn1F.AsnReader Reader)
		{
			MRSubstitution _Result = new MRSubstitution();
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
			this.attribute = ReadObjectId(Reader);
			TryReadObjectIdExplicit(Reader, 0, this.oldMatchingRule, out this.oldMatchingRule);
			TryReadObjectIdExplicit(Reader, 1, this.newMatchingRule, out this.newMatchingRule);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MRSubstitution _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MRSubstitution();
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
				WriteObjectId(Writer, this.attribute);
				if (!(this.oldMatchingRule is null))
					WriteObjectIdExplicit(Writer, 0, this.oldMatchingRule);
				if (!(this.newMatchingRule is null))
					WriteObjectIdExplicit(Writer, 1, this.newMatchingRule);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MRSubstitution _Typed)) return false;
			if (this.GetType() == typeof(MRSubstitution) && Object.GetType() != typeof(MRSubstitution)) return Object.Equals(this);
			if (!AreEqual(this.attribute, _Typed.attribute)) return false;
			if (!AreEqual(this.oldMatchingRule, _Typed.oldMatchingRule)) return false;
			if (!AreEqual(this.newMatchingRule, _Typed.newMatchingRule)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
			_Result ^= _Result << 5 ^ CalcHashCode(this.oldMatchingRule);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newMatchingRule);
			return _Result;
		}
	}

	public partial class SEARCH_RULE : Asn1.Construct
	{
		public Asn1.ObjectId dmdId;
		public Asn1.ObjectId serviceType;
		public System.Numerics.BigInteger? userClass;
		public REQUEST_ATTRIBUTE[] InputAttributeTypes;
		public AttributeCombination combination;
		public RESULT_ATTRIBUTE[] OutputAttributeTypes;
		public ControlOptions defaultControls;
		public ControlOptions mandatoryControls;
		public ControlOptions searchRuleControls;
		public FamilyGrouping? familyGrouping;
		public FamilyReturn familyReturn;
		public Asn1.ObjectId additionalControl;
		public RelaxationPolicy relaxation;
		public AllowedSubset? allowedSubset = (AllowedSubset)7;
		public ImposedSubset? imposedSubset;
		public EntryLimit entryLimit;
		public System.Numerics.BigInteger id;

		public SEARCH_RULE()
		{
		}

		public static SEARCH_RULE Create(Asn1F.AsnReader Reader)
		{
			SEARCH_RULE _Result = new SEARCH_RULE();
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
			this.dmdId = ReadObjectId(Reader);
			TryReadObjectId(Reader, this.serviceType, out this.serviceType);
			TryReadInteger(Reader, this.userClass, out this.userClass);
			TryReadSequenceOf<REQUEST_ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out REQUEST_ATTRIBUTE _Item1) => REQUEST_ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.InputAttributeTypes, out this.InputAttributeTypes);
			AttributeCombination.TryCreate(Reader, out this.combination);
			TryReadSequenceOf<RESULT_ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out RESULT_ATTRIBUTE _Item1) => RESULT_ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.OutputAttributeTypes, out this.OutputAttributeTypes);
			ControlOptions.TryCreate(Reader, out this.defaultControls);
			ControlOptions.TryCreate(Reader, out this.mandatoryControls);
			ControlOptions.TryCreate(Reader, out this.searchRuleControls);
			TryReadEnumeration<FamilyGrouping>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.familyGrouping, out this.familyGrouping);
			FamilyReturn.TryCreate(Reader, out this.familyReturn);
			TryReadObjectId(Reader, this.additionalControl, out this.additionalControl);
			RelaxationPolicy.TryCreate(Reader, out this.relaxation);
			TryReadEnumeration<AllowedSubset>(Reader, Asn1F.UniversalTagNumber.BitString, this.allowedSubset, out this.allowedSubset);
			TryReadEnumeration<ImposedSubset>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.imposedSubset, out this.imposedSubset);
			EntryLimit.TryCreate(Reader, out this.entryLimit);
			this.id = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SEARCH_RULE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SEARCH_RULE();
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
				WriteObjectId(Writer, this.dmdId);
				if (!(this.serviceType is null))
					WriteObjectId(Writer, this.serviceType);
				if (this.userClass.HasValue)
					WriteInteger(Writer, this.userClass.Value);
				if (!(this.InputAttributeTypes is null))
					WriteArray(Writer, this.InputAttributeTypes, (Asn1F.AsnWriter _Writer1, REQUEST_ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.combination is null))
					this.combination.Write(Writer);
				if (!(this.OutputAttributeTypes is null))
					WriteArray(Writer, this.OutputAttributeTypes, (Asn1F.AsnWriter _Writer1, RESULT_ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.defaultControls is null))
					this.defaultControls.Write(Writer);
				if (!(this.mandatoryControls is null))
					this.mandatoryControls.Write(Writer);
				if (!(this.searchRuleControls is null))
					this.searchRuleControls.Write(Writer);
				if (this.familyGrouping.HasValue)
					WriteEnumeration(Writer, this.familyGrouping.Value);
				if (!(this.familyReturn is null))
					this.familyReturn.Write(Writer);
				if (!(this.additionalControl is null))
					WriteObjectId(Writer, this.additionalControl);
				if (!(this.relaxation is null))
					this.relaxation.Write(Writer);
				if (this.allowedSubset.HasValue && !this.allowedSubset.Value.Equals((AllowedSubset)7))
					WriteBitString(Writer, this.allowedSubset.Value);
				if (this.imposedSubset.HasValue)
					WriteEnumeration(Writer, this.imposedSubset.Value);
				if (!(this.entryLimit is null))
					this.entryLimit.Write(Writer);
				WriteInteger(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SEARCH_RULE _Typed)) return false;
			if (this.GetType() == typeof(SEARCH_RULE) && Object.GetType() != typeof(SEARCH_RULE)) return Object.Equals(this);
			if (!AreEqual(this.dmdId, _Typed.dmdId)) return false;
			if (!AreEqual(this.serviceType, _Typed.serviceType)) return false;
			if (!AreEqual(this.userClass, _Typed.userClass)) return false;
			if (!AreEqual(this.InputAttributeTypes, _Typed.InputAttributeTypes)) return false;
			if (!AreEqual(this.combination, _Typed.combination)) return false;
			if (!AreEqual(this.OutputAttributeTypes, _Typed.OutputAttributeTypes)) return false;
			if (!AreEqual(this.defaultControls, _Typed.defaultControls)) return false;
			if (!AreEqual(this.mandatoryControls, _Typed.mandatoryControls)) return false;
			if (!AreEqual(this.searchRuleControls, _Typed.searchRuleControls)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			if (!AreEqual(this.familyReturn, _Typed.familyReturn)) return false;
			if (!AreEqual(this.additionalControl, _Typed.additionalControl)) return false;
			if (!AreEqual(this.relaxation, _Typed.relaxation)) return false;
			if (!AreEqual(this.allowedSubset, _Typed.allowedSubset)) return false;
			if (!AreEqual(this.imposedSubset, _Typed.imposedSubset)) return false;
			if (!AreEqual(this.entryLimit, _Typed.entryLimit)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.dmdId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.InputAttributeTypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.combination);
			_Result ^= _Result << 5 ^ CalcHashCode(this.OutputAttributeTypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.defaultControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mandatoryControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchRuleControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyReturn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.additionalControl);
			_Result ^= _Result << 5 ^ CalcHashCode(this.relaxation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.allowedSubset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.imposedSubset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public partial class DefaultValuesSeq : Asn1.Construct
	{
		public Asn1.ObjectId entryType;
		public object[] values;

		public static DefaultValuesSeq Create(Asn1F.AsnReader Reader)
		{
			DefaultValuesSeq _Result = new DefaultValuesSeq();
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
			TryReadObjectId(Reader, this.entryType, out this.entryType);
			this.values = ReadSequenceOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DefaultValuesSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DefaultValuesSeq();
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
				if (!(this.entryType is null))
					WriteObjectId(Writer, this.entryType);
				WriteArray(Writer, this.values, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DefaultValuesSeq _Typed)) return false;
			if (this.GetType() == typeof(DefaultValuesSeq) && Object.GetType() != typeof(DefaultValuesSeq)) return Object.Equals(this);
			if (!AreEqual(this.entryType, _Typed.entryType)) return false;
			if (!AreEqual(this.values, _Typed.values)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.values);
			return _Result;
		}
	}

	public partial class REQUEST_ATTRIBUTE : Asn1.Construct
	{
		public Asn1.ObjectId attributeType;
		public object[] SelectedValues;
		public DefaultValuesSeq[] DefaultValues;
		public ContextProfile[] contexts;
		public ContextCombination contextCombination;
		public MatchingUse[] MatchingUse;
		public bool? includeSubtypes = false;

		public REQUEST_ATTRIBUTE()
		{
		}

		public static REQUEST_ATTRIBUTE Create(Asn1F.AsnReader Reader)
		{
			REQUEST_ATTRIBUTE _Result = new REQUEST_ATTRIBUTE();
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
			this.attributeType = ReadObjectId(Reader);
			TryReadSequenceOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1), this.SelectedValues, out this.SelectedValues);
			TryReadSequenceOf<DefaultValuesSeq>(Reader, (Asn1F.AsnReader _Reader1, out DefaultValuesSeq _Item1) => DefaultValuesSeq.TryCreate(_Reader1, out _Item1), this.DefaultValues, out this.DefaultValues);
			TryReadSequenceOf<ContextProfile>(Reader, (Asn1F.AsnReader _Reader1, out ContextProfile _Item1) => ContextProfile.TryCreate(_Reader1, out _Item1), this.contexts, out this.contexts);
			ContextCombination.TryCreate(Reader, out this.contextCombination);
			TryReadSequenceOf<MatchingUse>(Reader, (Asn1F.AsnReader _Reader1, out MatchingUse _Item1) => Waher.Security.PKCS.Certificates.ServiceAdministration.MatchingUse.TryCreate(_Reader1, out _Item1), this.MatchingUse, out this.MatchingUse);
			TryReadBoolean(Reader, this.includeSubtypes, out this.includeSubtypes);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out REQUEST_ATTRIBUTE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new REQUEST_ATTRIBUTE();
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
				WriteObjectId(Writer, this.attributeType);
				if (!(this.SelectedValues is null))
					WriteArray(Writer, this.SelectedValues, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
				if (!(this.DefaultValues is null))
					WriteArray(Writer, this.DefaultValues, (Asn1F.AsnWriter _Writer1, DefaultValuesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.contexts is null))
					WriteArray(Writer, this.contexts, (Asn1F.AsnWriter _Writer1, ContextProfile _Item1) => _Item1.Write(_Writer1));
				if (!(this.contextCombination is null))
					this.contextCombination.Write(Writer);
				if (!(this.MatchingUse is null))
					WriteArray(Writer, this.MatchingUse, (Asn1F.AsnWriter _Writer1, MatchingUse _Item1) => _Item1.Write(_Writer1));
				if (this.includeSubtypes.HasValue && !this.includeSubtypes.Value.Equals(false))
					WriteBoolean(Writer, this.includeSubtypes.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is REQUEST_ATTRIBUTE _Typed)) return false;
			if (this.GetType() == typeof(REQUEST_ATTRIBUTE) && Object.GetType() != typeof(REQUEST_ATTRIBUTE)) return Object.Equals(this);
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.SelectedValues, _Typed.SelectedValues)) return false;
			if (!AreEqual(this.DefaultValues, _Typed.DefaultValues)) return false;
			if (!AreEqual(this.contexts, _Typed.contexts)) return false;
			if (!AreEqual(this.contextCombination, _Typed.contextCombination)) return false;
			if (!AreEqual(this.MatchingUse, _Typed.MatchingUse)) return false;
			if (!AreEqual(this.includeSubtypes, _Typed.includeSubtypes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.SelectedValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.DefaultValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextCombination);
			_Result ^= _Result << 5 ^ CalcHashCode(this.MatchingUse);
			_Result ^= _Result << 5 ^ CalcHashCode(this.includeSubtypes);
			return _Result;
		}
	}

	public partial class outputValuesChoice : Asn1.Construct
	{
		public enum _Options
		{
			selectedValues,
			matchedValuesOnly
		}

		public _Options _choice;
		public object[] selectedValues;
		public object matchedValuesOnly;

		public static outputValuesChoice Create(Asn1F.AsnReader Reader)
		{
			outputValuesChoice _Result = new outputValuesChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.selectedValues = ReadSequenceOf<object>(Reader, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1));
					this._choice = _Options.selectedValues;
					break;

				case 5: // Null
					this.matchedValuesOnly = ReadNull(Reader);
					this._choice = _Options.matchedValuesOnly;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out outputValuesChoice _Result)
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

			_Result = new outputValuesChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.selectedValues:
					if (!(this.selectedValues is null))
						WriteArray(Writer, this.selectedValues, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
					break;

				case _Options.matchedValuesOnly:
					WriteNull(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is outputValuesChoice _Typed)) return false;
			if (this.GetType() == typeof(outputValuesChoice) && Object.GetType() != typeof(outputValuesChoice)) return Object.Equals(this);
			if (!AreEqual(this.selectedValues, _Typed.selectedValues)) return false;
			if (!AreEqual(this.matchedValuesOnly, _Typed.matchedValuesOnly)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.selectedValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchedValuesOnly);
			return _Result;
		}
	}

	public partial class RESULT_ATTRIBUTE : Asn1.Construct
	{
		public Asn1.ObjectId attributeType;
		public outputValuesChoice outputValues;
		public ContextProfile contexts;

		public RESULT_ATTRIBUTE()
		{
		}

		public static RESULT_ATTRIBUTE Create(Asn1F.AsnReader Reader)
		{
			RESULT_ATTRIBUTE _Result = new RESULT_ATTRIBUTE();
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
			this.attributeType = ReadObjectId(Reader);
			outputValuesChoice.TryCreate(Reader, out this.outputValues);
			ContextProfile.TryCreate(Reader, out this.contexts);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RESULT_ATTRIBUTE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RESULT_ATTRIBUTE();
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
				WriteObjectId(Writer, this.attributeType);
				if (!(this.outputValues is null))
					this.outputValues.Write(Writer);
				if (!(this.contexts is null))
					this.contexts.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RESULT_ATTRIBUTE _Typed)) return false;
			if (this.GetType() == typeof(RESULT_ATTRIBUTE) && Object.GetType() != typeof(RESULT_ATTRIBUTE)) return Object.Equals(this);
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.outputValues, _Typed.outputValues)) return false;
			if (!AreEqual(this.contexts, _Typed.contexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.outputValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contexts);
			return _Result;
		}
	}

	public partial class MATCHING_RESTRICTION : Asn1.Construct
	{
		public object Restriction;
		public Asn1.ObjectId[] Rules;
		public Asn1.ObjectId id;

		public MATCHING_RESTRICTION()
		{
		}

		public static MATCHING_RESTRICTION Create(Asn1F.AsnReader Reader)
		{
			MATCHING_RESTRICTION _Result = new MATCHING_RESTRICTION();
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
			this.Restriction = ReadAny(Reader);
			this.Rules = ReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MATCHING_RESTRICTION _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MATCHING_RESTRICTION();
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
				WriteAny(Writer, this.Restriction);
				WriteArray(Writer, this.Rules, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MATCHING_RESTRICTION _Typed)) return false;
			if (this.GetType() == typeof(MATCHING_RESTRICTION) && Object.GetType() != typeof(MATCHING_RESTRICTION)) return Object.Equals(this);
			if (!AreEqual(this.Restriction, _Typed.Restriction)) return false;
			if (!AreEqual(this.Rules, _Typed.Rules)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Restriction);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Rules);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface IMATCHING_RESTRICTION_Restriction : Asn1.IIdentifiableType
	{
	}

	public abstract partial class MATCHING_RESTRICTION_Restriction : Asn1.IdentifiableType, IMATCHING_RESTRICTION_Restriction
	{
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
