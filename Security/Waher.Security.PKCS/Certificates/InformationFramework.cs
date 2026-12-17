using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.ServiceAdministration;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\InformationFramework.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.InformationFramework
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_oc_alias = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 1);
		public static readonly Asn1.ObjectId id_oc_parent = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 28);
		public static readonly Asn1.ObjectId id_oc_child = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 29);
		public static readonly Asn1.ObjectId id_at_aliasedEntryName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 1);
		public static readonly Asn1.ObjectId id_at_pwdAttribute = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 84);
		public static readonly Asn1.ObjectId id_mr_distinguishedNameMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 1);
		public static readonly Asn1.ObjectId id_oa_excludeAllCollectiveAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 0);
		public static readonly Asn1.ObjectId id_oa_createTimestamp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 1);
		public static readonly Asn1.ObjectId id_oa_modifyTimestamp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 2);
		public static readonly Asn1.ObjectId id_oa_creatorsName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 3);
		public static readonly Asn1.ObjectId id_oa_modifiersName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 4);
		public static readonly Asn1.ObjectId id_oa_administrativeRole = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 5);
		public static readonly Asn1.ObjectId id_oa_subtreeSpecification = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 6);
		public static readonly Asn1.ObjectId id_oa_collectiveExclusions = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 7);
		public static readonly Asn1.ObjectId id_oa_subschemaTimestamp = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 8);
		public static readonly Asn1.ObjectId id_oa_hasSubordinates = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 9);
		public static readonly Asn1.ObjectId id_oa_subschemaSubentryList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 10);
		public static readonly Asn1.ObjectId id_oa_accessControlSubentryList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 11);
		public static readonly Asn1.ObjectId id_oa_collectiveAttributeSubentryList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 12);
		public static readonly Asn1.ObjectId id_oa_contextDefaultSubentryList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 13);
		public static readonly Asn1.ObjectId id_oa_contextAssertionDefault = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 14);
		public static readonly Asn1.ObjectId id_oa_serviceAdminSubentryList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 15);
		public static readonly Asn1.ObjectId id_oa_searchRules = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 16);
		public static readonly Asn1.ObjectId id_oa_hierarchyLevel = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 17);
		public static readonly Asn1.ObjectId id_oa_hierarchyBelow = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 18);
		public static readonly Asn1.ObjectId id_oa_hierarchyParent = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 19);
		public static readonly Asn1.ObjectId id_oa_hierarchyTop = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 20);
		public static readonly Asn1.ObjectId id_oa_pwdAdminSubentryList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 21);
		public static readonly Asn1.ObjectId id_oa_allAttributeTypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 48);
		public static readonly Asn1.ObjectId id_sc_subentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_sc, 0);
		public static readonly Asn1.ObjectId id_sc_accessControlSubentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_sc, 1);
		public static readonly Asn1.ObjectId id_sc_collectiveAttributeSubentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_sc, 2);
		public static readonly Asn1.ObjectId id_sc_contextAssertionSubentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_sc, 3);
		public static readonly Asn1.ObjectId id_sc_serviceAdminSubentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_sc, 4);
		public static readonly Asn1.ObjectId id_sc_pwdAdminSubentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_sc, 5);
		public static readonly Asn1.ObjectId id_nf_subentryNameForm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_nf, 16);
		public static readonly Asn1.ObjectId id_ar_autonomousArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 1);
		public static readonly Asn1.ObjectId id_ar_accessControlSpecificArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 2);
		public static readonly Asn1.ObjectId id_ar_accessControlInnerArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 3);
		public static readonly Asn1.ObjectId id_ar_subschemaAdminSpecificArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 4);
		public static readonly Asn1.ObjectId id_ar_collectiveAttributeSpecificArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 5);
		public static readonly Asn1.ObjectId id_ar_collectiveAttributeInnerArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 6);
		public static readonly Asn1.ObjectId id_ar_contextDefaultSpecificArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 7);
		public static readonly Asn1.ObjectId id_ar_serviceSpecificArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 8);
		public static readonly Asn1.ObjectId id_ar_pwdAdminSpecificArea = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ar, 9);
		public static readonly Asn1.Construct.ISet contextValuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet selectedContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet assertedContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet andSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet orSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet specificExclusionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet minimumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet maximumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet specificExclusionsSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static MATCHING_RULE[] SupportedMatchingRules = new MATCHING_RULE[]
		{
		};
		public static readonly Asn1.Construct.ISet superiorStructureRulesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet auxiliariesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mandatorySize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet optionalSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet precludedSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mandatoryContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet optionalContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet inputAttributeTypesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet outputAttributeTypesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet additionalControlSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class AttributeValueAssertion : Asn1.Construct
	{
		public partial class assertedContextsChoice : Asn1.Construct
		{
			public enum _Options
			{
				allContexts,
				selectedContexts
			}

			public _Options _choice;
			public object allContexts;
			public ContextAssertion[] selectedContexts;

			public static assertedContextsChoice Create(Asn1F.AsnReader Reader)
			{
				assertedContextsChoice _Result = new assertedContextsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.allContexts = ReadNullExplicit(Reader, 0);
						this._choice = _Options.allContexts;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.selectedContexts = ReadArrayExplicit<ContextAssertion>(Reader, 1, (Asn1F.AsnReader _Reader1, out ContextAssertion _Item1) => ContextAssertion.TryCreate(_Reader1, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.selectedContexts, _DefinedValues.selectedContextsSize)))
							throw new Asn1F.AsnContentException("selectedContexts out of bounds.");
						this._choice = _Options.selectedContexts;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out assertedContextsChoice _Result)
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

				_Result = new assertedContextsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.allContexts:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.selectedContexts:
						if (!(Asn1.Construct.CheckSize(this.selectedContexts, _DefinedValues.selectedContextsSize)))
							throw new Asn1F.AsnContentException("selectedContexts out of bounds.");
						if (!(this.selectedContexts is null))
							WriteSetOfExplicit(Writer, 1, this.selectedContexts, (Asn1F.AsnWriter _Writer1, ContextAssertion _Item1) => _Item1.Write(_Writer1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is assertedContextsChoice _Typed)) return false;
				if (this.GetType() == typeof(assertedContextsChoice) && Object.GetType() != typeof(assertedContextsChoice)) return Object.Equals(this);
				if (!AreEqual(this.allContexts, _Typed.allContexts)) return false;
				if (!AreEqual(this.selectedContexts, _Typed.selectedContexts)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.allContexts);
				_Result ^= _Result << 5 ^ CalcHashCode(this.selectedContexts);
				return _Result;
			}
		}

		public Asn1.ObjectId type;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType assertion;
		public byte[] _rawassertion;
		public assertedContextsChoice assertedContexts;

		public static Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion _Result = new Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion();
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
			this._rawassertion = ReadEncoded(Reader);
			assertedContextsChoice.TryCreate(Reader, out this.assertedContexts);

			this.assertion = DecodeIdentifiable<Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType>(this.type, this._rawassertion, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion();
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
				WriteEncoded(Writer, EncodeIdentifiable(this.assertion, this._rawassertion, Writer.RuleSet));
				if (!(this.assertedContexts is null))
					this.assertedContexts.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeValueAssertion _Typed)) return false;
			if (this.GetType() == typeof(AttributeValueAssertion) && Object.GetType() != typeof(AttributeValueAssertion)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiable(this.assertion, this._rawassertion, _Typed.assertion, _Typed._rawassertion)) return false;
			if (!AreEqual(this.assertedContexts, _Typed.assertedContexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.assertedContexts);
			return _Result;
		}
	}

	public partial class ContextAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId contextType;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.ICONTEXT_Assertion[] contextValues;
		public byte[][] _rawcontextValues;

		public static ContextAssertion Create(Asn1F.AsnReader Reader)
		{
			ContextAssertion _Result = new ContextAssertion();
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
			this._rawcontextValues = ReadSetOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1));
			if (!(this._rawcontextValues is null))
			{
				if (!(Asn1.Construct.CheckSize(this._rawcontextValues, _DefinedValues.contextValuesSize)))
					throw new Asn1F.AsnContentException("contextValues out of bounds.");
			}

			this.contextValues = DecodeIdentifiables<Waher.Security.PKCS.Certificates.UsefulDefinitions.ICONTEXT_Assertion>(this.contextType, this._rawcontextValues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContextAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ContextAssertion();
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
				if (!(this._rawcontextValues is null))
				{
					if (!(Asn1.Construct.CheckSize(this._rawcontextValues, _DefinedValues.contextValuesSize)))
						throw new Asn1F.AsnContentException("contextValues out of bounds.");
				}
				WriteSetOf(Writer, EncodeIdentifiables(this.contextValues, this._rawcontextValues, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContextAssertion _Typed)) return false;
			if (this.GetType() == typeof(ContextAssertion) && Object.GetType() != typeof(ContextAssertion)) return Object.Equals(this);
			if (!AreEqual(this.contextType, _Typed.contextType)) return false;
			if (!AreEqualIdentifiables(this.contextValues, this._rawcontextValues, _Typed.contextValues, _Typed._rawcontextValues)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextType);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.35.8":   // contextList
				case "2.5.37.4":   // selectedContexts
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

	public partial class AttributeTypeAssertion : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public ContextAssertion[] assertedContexts;

		public static AttributeTypeAssertion Create(Asn1F.AsnReader Reader)
		{
			AttributeTypeAssertion _Result = new AttributeTypeAssertion();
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
			TryReadSequenceOf<ContextAssertion>(Reader, (Asn1F.AsnReader _Reader1, out ContextAssertion _Item1) => ContextAssertion.TryCreate(_Reader1, out _Item1), this.assertedContexts, out this.assertedContexts);
			if (!(this.assertedContexts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.assertedContexts, _DefinedValues.assertedContextsSize)))
					throw new Asn1F.AsnContentException("assertedContexts out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeTypeAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeTypeAssertion();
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
				if (!(this.assertedContexts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.assertedContexts, _DefinedValues.assertedContextsSize)))
						throw new Asn1F.AsnContentException("assertedContexts out of bounds.");
				}
				if (!(this.assertedContexts is null))
					WriteArray(Writer, this.assertedContexts, (Asn1F.AsnWriter _Writer1, ContextAssertion _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeAssertion _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeAssertion) && Object.GetType() != typeof(AttributeTypeAssertion)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.assertedContexts, _Typed.assertedContexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.assertedContexts);
			return _Result;
		}
	}

	public partial class SubtreeSpecification : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public partial class specificExclusionsChoice : Asn1.Construct
		{
			public enum _Options
			{
				chopBefore,
				chopAfter
			}

			public _Options _choice;
			public AttributeTypeAndValue[][] chopBefore;
			public AttributeTypeAndValue[][] chopAfter;

			public static specificExclusionsChoice Create(Asn1F.AsnReader Reader)
			{
				specificExclusionsChoice _Result = new specificExclusionsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.chopBefore = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
						this._choice = _Options.chopBefore;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.chopAfter = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
						this._choice = _Options.chopAfter;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out specificExclusionsChoice _Result)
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

				_Result = new specificExclusionsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.chopBefore:
						if (!(this.chopBefore is null))
							WriteArrayExplicit(Writer, 0, this.chopBefore, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
						break;

					case _Options.chopAfter:
						if (!(this.chopAfter is null))
							WriteArrayExplicit(Writer, 1, this.chopAfter, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is specificExclusionsChoice _Typed)) return false;
				if (this.GetType() == typeof(specificExclusionsChoice) && Object.GetType() != typeof(specificExclusionsChoice)) return Object.Equals(this);
				if (!AreEqual(this.chopBefore, _Typed.chopBefore)) return false;
				if (!AreEqual(this.chopAfter, _Typed.chopAfter)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.chopBefore);
				_Result ^= _Result << 5 ^ CalcHashCode(this.chopAfter);
				return _Result;
			}
		}

		public AttributeTypeAndValue[][] @base = new AttributeTypeAndValue[][] { };
		public specificExclusionsChoice[] specificExclusions;
		public System.Numerics.BigInteger? minimum = 0;
		public System.Numerics.BigInteger? maximum;
		public Refinement specificationFilter;

		public static SubtreeSpecification Create(Asn1F.AsnReader Reader)
		{
			SubtreeSpecification _Result = new SubtreeSpecification();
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
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.@base, out this.@base);
			TryReadArrayExplicit<specificExclusionsChoice>(Reader, 1, (Asn1F.AsnReader _Reader1, out specificExclusionsChoice _Item1) => specificExclusionsChoice.TryCreate(_Reader1, out _Item1), this.specificExclusions, out this.specificExclusions);
			if (!(this.specificExclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.specificExclusions, _DefinedValues.specificExclusionsSize)))
					throw new Asn1F.AsnContentException("specificExclusions out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 2, this.minimum, out this.minimum);
			if (!(this.minimum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
					throw new Asn1F.AsnContentException("minimum out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 3, this.maximum, out this.maximum);
			if (!(this.maximum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
					throw new Asn1F.AsnContentException("maximum out of bounds.");
			}
			TryReadConstructExplicit<Refinement>(Reader, 4, this.specificationFilter, out this.specificationFilter);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubtreeSpecification _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubtreeSpecification();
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
				if (!(this.@base is null) && !AreEqual(this.@base, new AttributeTypeAndValue[][] { }))
					WriteArrayExplicit(Writer, 0, this.@base, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (!(this.specificExclusions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.specificExclusions, _DefinedValues.specificExclusionsSize)))
						throw new Asn1F.AsnContentException("specificExclusions out of bounds.");
				}
				if (!(this.specificExclusions is null))
					WriteSetOfExplicit(Writer, 1, this.specificExclusions, (Asn1F.AsnWriter _Writer1, specificExclusionsChoice _Item1) => _Item1.Write(_Writer1));
				if (!(this.minimum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
						throw new Asn1F.AsnContentException("minimum out of bounds.");
				}
				if (this.minimum.HasValue && !this.minimum.Value.Equals(0))
					WriteIntegerExplicit(Writer, 2, this.minimum.Value);
				if (!(this.maximum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
						throw new Asn1F.AsnContentException("maximum out of bounds.");
				}
				if (this.maximum.HasValue)
					WriteIntegerExplicit(Writer, 3, this.maximum.Value);
				if (!(this.specificationFilter is null))
					WriteConstructExplicit(Writer, 4, this.specificationFilter);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubtreeSpecification _Typed)) return false;
			if (this.GetType() == typeof(SubtreeSpecification) && Object.GetType() != typeof(SubtreeSpecification)) return Object.Equals(this);
			if (!AreEqual(this.@base, _Typed.@base)) return false;
			if (!AreEqual(this.specificExclusions, _Typed.specificExclusions)) return false;
			if (!AreEqual(this.minimum, _Typed.minimum)) return false;
			if (!AreEqual(this.maximum, _Typed.maximum)) return false;
			if (!AreEqual(this.specificationFilter, _Typed.specificationFilter)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@base);
			_Result ^= _Result << 5 ^ CalcHashCode(this.specificExclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minimum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maximum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.specificationFilter);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.18.6":   // subtreeSpecification
				case "1.3.6.1.4.1.1466.115.121.1.45":   // subtreeSpec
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

	public partial class ChopSpecification : Asn1.Construct
	{
		public partial class specificExclusionsChoice : Asn1.Construct
		{
			public enum _Options
			{
				chopBefore,
				chopAfter
			}

			public _Options _choice;
			public AttributeTypeAndValue[][] chopBefore;
			public AttributeTypeAndValue[][] chopAfter;

			public static specificExclusionsChoice Create(Asn1F.AsnReader Reader)
			{
				specificExclusionsChoice _Result = new specificExclusionsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.chopBefore = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
						this._choice = _Options.chopBefore;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.chopAfter = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
						this._choice = _Options.chopAfter;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out specificExclusionsChoice _Result)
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

				_Result = new specificExclusionsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.chopBefore:
						if (!(this.chopBefore is null))
							WriteArrayExplicit(Writer, 0, this.chopBefore, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
						break;

					case _Options.chopAfter:
						if (!(this.chopAfter is null))
							WriteArrayExplicit(Writer, 1, this.chopAfter, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is specificExclusionsChoice _Typed)) return false;
				if (this.GetType() == typeof(specificExclusionsChoice) && Object.GetType() != typeof(specificExclusionsChoice)) return Object.Equals(this);
				if (!AreEqual(this.chopBefore, _Typed.chopBefore)) return false;
				if (!AreEqual(this.chopAfter, _Typed.chopAfter)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.chopBefore);
				_Result ^= _Result << 5 ^ CalcHashCode(this.chopAfter);
				return _Result;
			}
		}

		public specificExclusionsChoice[] specificExclusions;
		public System.Numerics.BigInteger? minimum = 0;
		public System.Numerics.BigInteger? maximum;

		public static ChopSpecification Create(Asn1F.AsnReader Reader)
		{
			ChopSpecification _Result = new ChopSpecification();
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
			TryReadArrayExplicit<specificExclusionsChoice>(Reader, 1, (Asn1F.AsnReader _Reader1, out specificExclusionsChoice _Item1) => specificExclusionsChoice.TryCreate(_Reader1, out _Item1), this.specificExclusions, out this.specificExclusions);
			if (!(this.specificExclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.specificExclusions, _DefinedValues.specificExclusionsSize2)))
					throw new Asn1F.AsnContentException("specificExclusions out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 2, this.minimum, out this.minimum);
			if (!(this.minimum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
					throw new Asn1F.AsnContentException("minimum out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 3, this.maximum, out this.maximum);
			if (!(this.maximum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
					throw new Asn1F.AsnContentException("maximum out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChopSpecification _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ChopSpecification();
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
				if (!(this.specificExclusions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.specificExclusions, _DefinedValues.specificExclusionsSize2)))
						throw new Asn1F.AsnContentException("specificExclusions out of bounds.");
				}
				if (!(this.specificExclusions is null))
					WriteSetOfExplicit(Writer, 1, this.specificExclusions, (Asn1F.AsnWriter _Writer1, specificExclusionsChoice _Item1) => _Item1.Write(_Writer1));
				if (!(this.minimum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
						throw new Asn1F.AsnContentException("minimum out of bounds.");
				}
				if (this.minimum.HasValue && !this.minimum.Value.Equals(0))
					WriteIntegerExplicit(Writer, 2, this.minimum.Value);
				if (!(this.maximum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
						throw new Asn1F.AsnContentException("maximum out of bounds.");
				}
				if (this.maximum.HasValue)
					WriteIntegerExplicit(Writer, 3, this.maximum.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ChopSpecification _Typed)) return false;
			if (this.GetType() == typeof(ChopSpecification) && Object.GetType() != typeof(ChopSpecification)) return Object.Equals(this);
			if (!AreEqual(this.specificExclusions, _Typed.specificExclusions)) return false;
			if (!AreEqual(this.minimum, _Typed.minimum)) return false;
			if (!AreEqual(this.maximum, _Typed.maximum)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.specificExclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minimum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maximum);
			return _Result;
		}
	}

	public partial class Refinement : Asn1.Construct
	{
		public enum _Options
		{
			item,
			and,
			or,
			not
		}

		public _Options _choice;
		public Asn1.ObjectId item;
		public Refinement[] and;
		public Refinement[] or;
		public Refinement not;

		public static Refinement Create(Asn1F.AsnReader Reader)
		{
			Refinement _Result = new Refinement();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.item = ReadObjectIdExplicit(Reader, 0);
					this._choice = _Options.item;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayExplicit<Refinement>(Reader, 1, (Asn1F.AsnReader _Reader1, out Refinement _Item1) => Refinement.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.and, _DefinedValues.andSize)))
						throw new Asn1F.AsnContentException("and out of bounds.");
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayExplicit<Refinement>(Reader, 2, (Asn1F.AsnReader _Reader1, out Refinement _Item1) => Refinement.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.or, _DefinedValues.orSize)))
						throw new Asn1F.AsnContentException("or out of bounds.");
					this._choice = _Options.or;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.not = ReadConstructExplicit<Refinement>(Reader, 3);
					this._choice = _Options.not;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Refinement _Result)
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

			_Result = new Refinement();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.item:
					if (!(this.item is null))
						WriteObjectIdExplicit(Writer, 0, this.item);
					break;

				case _Options.and:
					if (!(Asn1.Construct.CheckSize(this.and, _DefinedValues.andSize)))
						throw new Asn1F.AsnContentException("and out of bounds.");
					if (!(this.and is null))
						WriteSetOfExplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, Refinement _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(Asn1.Construct.CheckSize(this.or, _DefinedValues.orSize)))
						throw new Asn1F.AsnContentException("or out of bounds.");
					if (!(this.or is null))
						WriteSetOfExplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, Refinement _Item1) => _Item1.Write(_Writer1));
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
			if (!(Object is Refinement _Typed)) return false;
			if (this.GetType() == typeof(Refinement) && Object.GetType() != typeof(Refinement)) return Object.Equals(this);
			if (!AreEqual(this.item, _Typed.item)) return false;
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.item);
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			return _Result;
		}
	}

	public partial class @alias : OBJECT_CLASS
	{
		public @alias()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.MandatoryAttributes = new ATTRIBUTE[] { new aliasedEntryName() };
			this.ldapName = new string[] { "alias" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oc_alias;
		}

		public new static @alias Create(Asn1F.AsnReader Reader)
		{
			@alias _Result = new @alias();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out @alias _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new @alias();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class parent : OBJECT_CLASS
	{
		public parent()
		{
			this.kind = ObjectClassKind.@abstract;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oc_parent;
		}

		public new static parent Create(Asn1F.AsnReader Reader)
		{
			parent _Result = new parent();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out parent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new parent();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class child : OBJECT_CLASS
	{
		public child()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oc_child;
		}

		public new static child Create(Asn1F.AsnReader Reader)
		{
			child _Result = new child();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out child _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new child();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class aliasedEntryName : ATTRIBUTE
	{
		public aliasedEntryName()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "aliasedObjectName" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_at_aliasedEntryName;
		}

		public new static aliasedEntryName Create(Asn1F.AsnReader Reader)
		{
			aliasedEntryName _Result = new aliasedEntryName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out aliasedEntryName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new aliasedEntryName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class distinguishedNameMatch : MATCHING_RULE
	{
		public distinguishedNameMatch()
		{
			this.AssertionType = default(AttributeTypeAndValue[][]);
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "distinguishedNameMatch" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_mr_distinguishedNameMatch;
		}

		public new static distinguishedNameMatch Create(Asn1F.AsnReader Reader)
		{
			distinguishedNameMatch _Result = new distinguishedNameMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out distinguishedNameMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new distinguishedNameMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DITStructureRule : Asn1.Construct
	{
		public System.Numerics.BigInteger ruleIdentifier;
		public Asn1.ObjectId nameForm;
		public System.Numerics.BigInteger[] superiorStructureRules;

		public static DITStructureRule Create(Asn1F.AsnReader Reader)
		{
			DITStructureRule _Result = new DITStructureRule();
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
			this.ruleIdentifier = ReadInteger(Reader);
			this.nameForm = ReadObjectId(Reader);
			TryReadSetOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1), this.superiorStructureRules, out this.superiorStructureRules);
			if (!(this.superiorStructureRules is null))
			{
				if (!(Asn1.Construct.CheckSize(this.superiorStructureRules, _DefinedValues.superiorStructureRulesSize)))
					throw new Asn1F.AsnContentException("superiorStructureRules out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITStructureRule _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITStructureRule();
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
				WriteInteger(Writer, this.ruleIdentifier);
				WriteObjectId(Writer, this.nameForm);
				if (!(this.superiorStructureRules is null))
				{
					if (!(Asn1.Construct.CheckSize(this.superiorStructureRules, _DefinedValues.superiorStructureRulesSize)))
						throw new Asn1F.AsnContentException("superiorStructureRules out of bounds.");
				}
				if (!(this.superiorStructureRules is null))
					WriteSetOf(Writer, this.superiorStructureRules, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DITStructureRule _Typed)) return false;
			if (this.GetType() == typeof(DITStructureRule) && Object.GetType() != typeof(DITStructureRule)) return Object.Equals(this);
			if (!AreEqual(this.ruleIdentifier, _Typed.ruleIdentifier)) return false;
			if (!AreEqual(this.nameForm, _Typed.nameForm)) return false;
			if (!AreEqual(this.superiorStructureRules, _Typed.superiorStructureRules)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ruleIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameForm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.superiorStructureRules);
			return _Result;
		}
	}

	public partial class STRUCTURE_RULE : Asn1.Construct
	{
		public NAME_FORM nameForm;
		public System.Numerics.BigInteger[] SuperiorStructureRules;
		public System.Numerics.BigInteger id;

		public STRUCTURE_RULE()
		{
		}

		public static STRUCTURE_RULE Create(Asn1F.AsnReader Reader)
		{
			STRUCTURE_RULE _Result = new STRUCTURE_RULE();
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
			this.nameForm = NAME_FORM.Create(Reader);
			TryReadSequenceOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1), this.SuperiorStructureRules, out this.SuperiorStructureRules);
			this.id = ReadInteger(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out STRUCTURE_RULE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new STRUCTURE_RULE();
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
				this.nameForm.Write(Writer);
				if (!(this.SuperiorStructureRules is null))
					WriteArray(Writer, this.SuperiorStructureRules, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
				WriteInteger(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is STRUCTURE_RULE _Typed)) return false;
			if (this.GetType() == typeof(STRUCTURE_RULE) && Object.GetType() != typeof(STRUCTURE_RULE)) return Object.Equals(this);
			if (!AreEqual(this.nameForm, _Typed.nameForm)) return false;
			if (!AreEqual(this.SuperiorStructureRules, _Typed.SuperiorStructureRules)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameForm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.SuperiorStructureRules);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public partial class DITContentRule : Asn1.Construct
	{
		public Asn1.ObjectId structuralObjectClass;
		public Asn1.ObjectId[] auxiliaries;
		public Asn1.ObjectId[] mandatory;
		public Asn1.ObjectId[] optional;
		public Asn1.ObjectId[] precluded;

		public static DITContentRule Create(Asn1F.AsnReader Reader)
		{
			DITContentRule _Result = new DITContentRule();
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
			this.structuralObjectClass = ReadObjectId(Reader);
			TryReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.auxiliaries, out this.auxiliaries);
			if (!(this.auxiliaries is null))
			{
				if (!(Asn1.Construct.CheckSize(this.auxiliaries, _DefinedValues.auxiliariesSize)))
					throw new Asn1F.AsnContentException("auxiliaries out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 1, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.mandatory, out this.mandatory);
			if (!(this.mandatory is null))
			{
				if (!(Asn1.Construct.CheckSize(this.mandatory, _DefinedValues.mandatorySize)))
					throw new Asn1F.AsnContentException("mandatory out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 2, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.optional, out this.optional);
			if (!(this.optional is null))
			{
				if (!(Asn1.Construct.CheckSize(this.optional, _DefinedValues.optionalSize)))
					throw new Asn1F.AsnContentException("optional out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 3, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.precluded, out this.precluded);
			if (!(this.precluded is null))
			{
				if (!(Asn1.Construct.CheckSize(this.precluded, _DefinedValues.precludedSize)))
					throw new Asn1F.AsnContentException("precluded out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITContentRule _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITContentRule();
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
				WriteObjectId(Writer, this.structuralObjectClass);
				if (!(this.auxiliaries is null))
				{
					if (!(Asn1.Construct.CheckSize(this.auxiliaries, _DefinedValues.auxiliariesSize)))
						throw new Asn1F.AsnContentException("auxiliaries out of bounds.");
				}
				if (!(this.auxiliaries is null))
					WriteSetOf(Writer, this.auxiliaries, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.mandatory is null))
				{
					if (!(Asn1.Construct.CheckSize(this.mandatory, _DefinedValues.mandatorySize)))
						throw new Asn1F.AsnContentException("mandatory out of bounds.");
				}
				if (!(this.mandatory is null))
					WriteSetOfExplicit(Writer, 1, this.mandatory, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.optional is null))
				{
					if (!(Asn1.Construct.CheckSize(this.optional, _DefinedValues.optionalSize)))
						throw new Asn1F.AsnContentException("optional out of bounds.");
				}
				if (!(this.optional is null))
					WriteSetOfExplicit(Writer, 2, this.optional, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.precluded is null))
				{
					if (!(Asn1.Construct.CheckSize(this.precluded, _DefinedValues.precludedSize)))
						throw new Asn1F.AsnContentException("precluded out of bounds.");
				}
				if (!(this.precluded is null))
					WriteSetOfExplicit(Writer, 3, this.precluded, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DITContentRule _Typed)) return false;
			if (this.GetType() == typeof(DITContentRule) && Object.GetType() != typeof(DITContentRule)) return Object.Equals(this);
			if (!AreEqual(this.structuralObjectClass, _Typed.structuralObjectClass)) return false;
			if (!AreEqual(this.auxiliaries, _Typed.auxiliaries)) return false;
			if (!AreEqual(this.mandatory, _Typed.mandatory)) return false;
			if (!AreEqual(this.optional, _Typed.optional)) return false;
			if (!AreEqual(this.precluded, _Typed.precluded)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.structuralObjectClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.auxiliaries);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mandatory);
			_Result ^= _Result << 5 ^ CalcHashCode(this.optional);
			_Result ^= _Result << 5 ^ CalcHashCode(this.precluded);
			return _Result;
		}
	}

	public partial class CONTENT_RULE : Asn1.Construct
	{
		public Asn1.ObjectId structuralClass;
		public OBJECT_CLASS[] Auxiliaries;
		public ATTRIBUTE[] Mandatory;
		public ATTRIBUTE[] Optional;
		public ATTRIBUTE[] Precluded;

		public CONTENT_RULE()
		{
		}

		public static CONTENT_RULE Create(Asn1F.AsnReader Reader)
		{
			CONTENT_RULE _Result = new CONTENT_RULE();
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
			this.structuralClass = ReadObjectId(Reader);
			TryReadSequenceOf<OBJECT_CLASS>(Reader, (Asn1F.AsnReader _Reader1, out OBJECT_CLASS _Item1) => OBJECT_CLASS.TryCreate(_Reader1, out _Item1), this.Auxiliaries, out this.Auxiliaries);
			TryReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.Mandatory, out this.Mandatory);
			TryReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.Optional, out this.Optional);
			TryReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.Precluded, out this.Precluded);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CONTENT_RULE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CONTENT_RULE();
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
				WriteObjectId(Writer, this.structuralClass);
				if (!(this.Auxiliaries is null))
					WriteArray(Writer, this.Auxiliaries, (Asn1F.AsnWriter _Writer1, OBJECT_CLASS _Item1) => _Item1.Write(_Writer1));
				if (!(this.Mandatory is null))
					WriteArray(Writer, this.Mandatory, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.Optional is null))
					WriteArray(Writer, this.Optional, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.Precluded is null))
					WriteArray(Writer, this.Precluded, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CONTENT_RULE _Typed)) return false;
			if (this.GetType() == typeof(CONTENT_RULE) && Object.GetType() != typeof(CONTENT_RULE)) return Object.Equals(this);
			if (!AreEqual(this.structuralClass, _Typed.structuralClass)) return false;
			if (!AreEqual(this.Auxiliaries, _Typed.Auxiliaries)) return false;
			if (!AreEqual(this.Mandatory, _Typed.Mandatory)) return false;
			if (!AreEqual(this.Optional, _Typed.Optional)) return false;
			if (!AreEqual(this.Precluded, _Typed.Precluded)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.structuralClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Auxiliaries);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Mandatory);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Optional);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Precluded);
			return _Result;
		}
	}

	public partial class DITContextUse : Asn1.Construct
	{
		public Asn1.ObjectId attributeType;
		public Asn1.ObjectId[] mandatoryContexts;
		public Asn1.ObjectId[] optionalContexts;

		public static DITContextUse Create(Asn1F.AsnReader Reader)
		{
			DITContextUse _Result = new DITContextUse();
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
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 1, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.mandatoryContexts, out this.mandatoryContexts);
			if (!(this.mandatoryContexts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.mandatoryContexts, _DefinedValues.mandatoryContextsSize)))
					throw new Asn1F.AsnContentException("mandatoryContexts out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 2, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.optionalContexts, out this.optionalContexts);
			if (!(this.optionalContexts is null))
			{
				if (!(Asn1.Construct.CheckSize(this.optionalContexts, _DefinedValues.optionalContextsSize)))
					throw new Asn1F.AsnContentException("optionalContexts out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITContextUse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITContextUse();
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
				if (!(this.mandatoryContexts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.mandatoryContexts, _DefinedValues.mandatoryContextsSize)))
						throw new Asn1F.AsnContentException("mandatoryContexts out of bounds.");
				}
				if (!(this.mandatoryContexts is null))
					WriteSetOfExplicit(Writer, 1, this.mandatoryContexts, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.optionalContexts is null))
				{
					if (!(Asn1.Construct.CheckSize(this.optionalContexts, _DefinedValues.optionalContextsSize)))
						throw new Asn1F.AsnContentException("optionalContexts out of bounds.");
				}
				if (!(this.optionalContexts is null))
					WriteSetOfExplicit(Writer, 2, this.optionalContexts, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DITContextUse _Typed)) return false;
			if (this.GetType() == typeof(DITContextUse) && Object.GetType() != typeof(DITContextUse)) return Object.Equals(this);
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.mandatoryContexts, _Typed.mandatoryContexts)) return false;
			if (!AreEqual(this.optionalContexts, _Typed.optionalContexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mandatoryContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.optionalContexts);
			return _Result;
		}
	}

	public partial class DIT_CONTEXT_USE_RULE : Asn1.Construct
	{
		public Asn1.ObjectId attributeType;
		public CONTEXT[] Mandatory;
		public CONTEXT[] Optional;

		public DIT_CONTEXT_USE_RULE()
		{
		}

		public static DIT_CONTEXT_USE_RULE Create(Asn1F.AsnReader Reader)
		{
			DIT_CONTEXT_USE_RULE _Result = new DIT_CONTEXT_USE_RULE();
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
			TryReadSequenceOf<CONTEXT>(Reader, (Asn1F.AsnReader _Reader1, out CONTEXT _Item1) => CONTEXT.TryCreate(_Reader1, out _Item1), this.Mandatory, out this.Mandatory);
			TryReadSequenceOf<CONTEXT>(Reader, (Asn1F.AsnReader _Reader1, out CONTEXT _Item1) => CONTEXT.TryCreate(_Reader1, out _Item1), this.Optional, out this.Optional);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DIT_CONTEXT_USE_RULE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DIT_CONTEXT_USE_RULE();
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
				if (!(this.Mandatory is null))
					WriteArray(Writer, this.Mandatory, (Asn1F.AsnWriter _Writer1, CONTEXT _Item1) => _Item1.Write(_Writer1));
				if (!(this.Optional is null))
					WriteArray(Writer, this.Optional, (Asn1F.AsnWriter _Writer1, CONTEXT _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DIT_CONTEXT_USE_RULE _Typed)) return false;
			if (this.GetType() == typeof(DIT_CONTEXT_USE_RULE) && Object.GetType() != typeof(DIT_CONTEXT_USE_RULE)) return Object.Equals(this);
			if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
			if (!AreEqual(this.Mandatory, _Typed.Mandatory)) return false;
			if (!AreEqual(this.Optional, _Typed.Optional)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Mandatory);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Optional);
			return _Result;
		}
	}

	public partial class FRIENDS : Asn1.Construct
	{
		public Asn1.ObjectId anchor;
		public ATTRIBUTE[] Friends;

		public FRIENDS()
		{
		}

		public static FRIENDS Create(Asn1F.AsnReader Reader)
		{
			FRIENDS _Result = new FRIENDS();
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
			this.anchor = ReadObjectId(Reader);
			this.Friends = ReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FRIENDS _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FRIENDS();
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
				WriteObjectId(Writer, this.anchor);
				WriteArray(Writer, this.Friends, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FRIENDS _Typed)) return false;
			if (this.GetType() == typeof(FRIENDS) && Object.GetType() != typeof(FRIENDS)) return Object.Equals(this);
			if (!AreEqual(this.anchor, _Typed.anchor)) return false;
			if (!AreEqual(this.Friends, _Typed.Friends)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.anchor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Friends);
			return _Result;
		}
	}

	public partial class subentry : OBJECT_CLASS
	{
		public subentry()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = ObjectClassKind.structural;
			this.MandatoryAttributes = new ATTRIBUTE[] { new commonName(), new subtreeSpecification() };
			this.ldapName = new string[] { "subentry" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_sc_subentry;
		}

		public new static Waher.Security.PKCS.Certificates.InformationFramework.subentry Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.InformationFramework.subentry _Result = new Waher.Security.PKCS.Certificates.InformationFramework.subentry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.InformationFramework.subentry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.InformationFramework.subentry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subentryNameForm : NAME_FORM
	{
		public subentryNameForm()
		{
			this.namedObjectClass = new Waher.Security.PKCS.Certificates.InformationFramework.subentry();
			this.MandatoryAttributes = new ATTRIBUTE[] { new commonName() };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_nf_subentryNameForm;
		}

		public new static subentryNameForm Create(Asn1F.AsnReader Reader)
		{
			subentryNameForm _Result = new subentryNameForm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subentryNameForm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subentryNameForm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subtreeSpecification : ATTRIBUTE
	{
		public subtreeSpecification()
		{
			this.Type = new SubtreeSpecification();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new subtreeSpec().id;
			this.ldapName = new string[] { "subtreeSpecification" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_subtreeSpecification;
		}

		public new static subtreeSpecification Create(Asn1F.AsnReader Reader)
		{
			subtreeSpecification _Result = new subtreeSpecification();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subtreeSpecification _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subtreeSpecification();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class administrativeRole : ATTRIBUTE
	{
		public administrativeRole()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "administrativeRole" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_administrativeRole;
		}

		public new static administrativeRole Create(Asn1F.AsnReader Reader)
		{
			administrativeRole _Result = new administrativeRole();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out administrativeRole _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new administrativeRole();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class createTimestamp : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public System.DateTimeOffset Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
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
					case "2.5.18.1":   // createTimestamp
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

		public createTimestamp()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "createTimestamp" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_createTimestamp;
		}

		public new static createTimestamp Create(Asn1F.AsnReader Reader)
		{
			createTimestamp _Result = new createTimestamp();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out createTimestamp _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new createTimestamp();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class modifyTimestamp : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public System.DateTimeOffset Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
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
					case "2.5.18.2":   // modifyTimestamp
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

		public modifyTimestamp()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "modifyTimestamp" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_modifyTimestamp;
		}

		public new static modifyTimestamp Create(Asn1F.AsnReader Reader)
		{
			modifyTimestamp _Result = new modifyTimestamp();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out modifyTimestamp _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new modifyTimestamp();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subschemaTimestamp : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public System.DateTimeOffset Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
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
					case "2.5.18.8":   // subschemaTimestamp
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

		public subschemaTimestamp()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_subschemaTimestamp;
		}

		public new static subschemaTimestamp Create(Asn1F.AsnReader Reader)
		{
			subschemaTimestamp _Result = new subschemaTimestamp();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subschemaTimestamp _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subschemaTimestamp();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class creatorsName : ATTRIBUTE
	{
		public creatorsName()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "creatorsName" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_creatorsName;
		}

		public new static creatorsName Create(Asn1F.AsnReader Reader)
		{
			creatorsName _Result = new creatorsName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out creatorsName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new creatorsName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class modifiersName : ATTRIBUTE
	{
		public modifiersName()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "modifiersName" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_modifiersName;
		}

		public new static modifiersName Create(Asn1F.AsnReader Reader)
		{
			modifiersName _Result = new modifiersName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out modifiersName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new modifiersName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class subschemaSubentryList : ATTRIBUTE
	{
		public subschemaSubentryList()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "subschemaSubentry" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_subschemaSubentryList;
		}

		public new static subschemaSubentryList Create(Asn1F.AsnReader Reader)
		{
			subschemaSubentryList _Result = new subschemaSubentryList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subschemaSubentryList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subschemaSubentryList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class accessControlSubentryList : ATTRIBUTE
	{
		public accessControlSubentryList()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_accessControlSubentryList;
		}

		public new static accessControlSubentryList Create(Asn1F.AsnReader Reader)
		{
			accessControlSubentryList _Result = new accessControlSubentryList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out accessControlSubentryList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new accessControlSubentryList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveAttributeSubentryList : ATTRIBUTE
	{
		public collectiveAttributeSubentryList()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_collectiveAttributeSubentryList;
		}

		public new static collectiveAttributeSubentryList Create(Asn1F.AsnReader Reader)
		{
			collectiveAttributeSubentryList _Result = new collectiveAttributeSubentryList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveAttributeSubentryList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveAttributeSubentryList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextDefaultSubentryList : ATTRIBUTE
	{
		public contextDefaultSubentryList()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_contextDefaultSubentryList;
		}

		public new static contextDefaultSubentryList Create(Asn1F.AsnReader Reader)
		{
			contextDefaultSubentryList _Result = new contextDefaultSubentryList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextDefaultSubentryList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextDefaultSubentryList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class serviceAdminSubentryList : ATTRIBUTE
	{
		public serviceAdminSubentryList()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_serviceAdminSubentryList;
		}

		public new static serviceAdminSubentryList Create(Asn1F.AsnReader Reader)
		{
			serviceAdminSubentryList _Result = new serviceAdminSubentryList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out serviceAdminSubentryList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new serviceAdminSubentryList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdAdminSubentryList : ATTRIBUTE
	{
		public pwdAdminSubentryList()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "pwdAdminSubentryList" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_pwdAdminSubentryList;
		}

		public new static pwdAdminSubentryList Create(Asn1F.AsnReader Reader)
		{
			pwdAdminSubentryList _Result = new pwdAdminSubentryList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdAdminSubentryList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdAdminSubentryList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hasSubordinates : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public bool Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBoolean(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBoolean(Writer, this.Value);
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
					case "2.5.18.9":   // hasSubordinates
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

		public hasSubordinates()
		{
			this.Type = default(bool);
			this.equality_match = new booleanMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_hasSubordinates;
		}

		public new static hasSubordinates Create(Asn1F.AsnReader Reader)
		{
			hasSubordinates _Result = new hasSubordinates();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hasSubordinates _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hasSubordinates();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class accessControlSubentry : OBJECT_CLASS
	{
		public accessControlSubentry()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_sc_accessControlSubentry;
		}

		public new static accessControlSubentry Create(Asn1F.AsnReader Reader)
		{
			accessControlSubentry _Result = new accessControlSubentry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out accessControlSubentry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new accessControlSubentry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveAttributeSubentry : OBJECT_CLASS
	{
		public collectiveAttributeSubentry()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_sc_collectiveAttributeSubentry;
		}

		public new static collectiveAttributeSubentry Create(Asn1F.AsnReader Reader)
		{
			collectiveAttributeSubentry _Result = new collectiveAttributeSubentry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveAttributeSubentry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveAttributeSubentry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class collectiveExclusions : ATTRIBUTE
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
					case "2.5.18.7":   // collectiveExclusions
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

		public collectiveExclusions()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_collectiveExclusions;
		}

		public new static collectiveExclusions Create(Asn1F.AsnReader Reader)
		{
			collectiveExclusions _Result = new collectiveExclusions();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out collectiveExclusions _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new collectiveExclusions();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextAssertionSubentry : OBJECT_CLASS
	{
		public contextAssertionSubentry()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.MandatoryAttributes = new ATTRIBUTE[] { new contextAssertionDefaults() };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_sc_contextAssertionSubentry;
		}

		public new static contextAssertionSubentry Create(Asn1F.AsnReader Reader)
		{
			contextAssertionSubentry _Result = new contextAssertionSubentry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextAssertionSubentry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextAssertionSubentry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextAssertionDefaults : ATTRIBUTE
	{
		public contextAssertionDefaults()
		{
			this.Type = new TypeAndContextAssertion();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_contextAssertionDefault;
		}

		public new static contextAssertionDefaults Create(Asn1F.AsnReader Reader)
		{
			contextAssertionDefaults _Result = new contextAssertionDefaults();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextAssertionDefaults _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextAssertionDefaults();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class serviceAdminSubentry : OBJECT_CLASS
	{
		public serviceAdminSubentry()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.MandatoryAttributes = new ATTRIBUTE[] { new searchRules() };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_sc_serviceAdminSubentry;
		}

		public new static serviceAdminSubentry Create(Asn1F.AsnReader Reader)
		{
			serviceAdminSubentry _Result = new serviceAdminSubentry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out serviceAdminSubentry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new serviceAdminSubentry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class searchRules : ATTRIBUTE
	{
		public searchRules()
		{
			this.Type = new SearchRuleDescription();
			this.equality_match = new integerFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_searchRules;
		}

		public new static searchRules Create(Asn1F.AsnReader Reader)
		{
			searchRules _Result = new searchRules();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out searchRules _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new searchRules();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SearchRuleDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public System.Numerics.BigInteger id;
		public Asn1.ObjectId dmdId;
		public Asn1.ObjectId serviceType;
		public System.Numerics.BigInteger? userClass;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.RequestAttribute[] inputAttributeTypes;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination attributeCombination = new Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination() { _choice = Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination._Options.and, and = new Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination[] { } };
		public Waher.Security.PKCS.Certificates.ServiceAdministration.ResultAttribute[] outputAttributeTypes;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.ControlOptions defaultControls;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.ControlOptions mandatoryControls;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.ControlOptions searchRuleControls;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.FamilyGrouping? familyGrouping;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.FamilyReturn familyReturn;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.RelaxationPolicy relaxation;
		public Asn1.ObjectId[] additionalControl;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.AllowedSubset? allowedSubset = (Waher.Security.PKCS.Certificates.ServiceAdministration.AllowedSubset)7;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.ImposedSubset? imposedSubset;
		public Waher.Security.PKCS.Certificates.ServiceAdministration.EntryLimit entryLimit;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;

		public static SearchRuleDescription Create(Asn1F.AsnReader Reader)
		{
			SearchRuleDescription _Result = new SearchRuleDescription();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.RequestAttribute>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.ServiceAdministration.RequestAttribute _Item1) => Waher.Security.PKCS.Certificates.ServiceAdministration.RequestAttribute.TryCreate(_Reader1, out _Item1), this.inputAttributeTypes, out this.inputAttributeTypes);
			if (!(this.inputAttributeTypes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.inputAttributeTypes, _DefinedValues.inputAttributeTypesSize)))
					throw new Asn1F.AsnContentException("inputAttributeTypes out of bounds.");
			}
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination>(Reader, 4, this.attributeCombination, out this.attributeCombination);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.ResultAttribute>(Reader, 5, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.ServiceAdministration.ResultAttribute _Item1) => Waher.Security.PKCS.Certificates.ServiceAdministration.ResultAttribute.TryCreate(_Reader1, out _Item1), this.outputAttributeTypes, out this.outputAttributeTypes);
			if (!(this.outputAttributeTypes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.outputAttributeTypes, _DefinedValues.outputAttributeTypesSize)))
					throw new Asn1F.AsnContentException("outputAttributeTypes out of bounds.");
			}
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.ControlOptions>(Reader, 6, this.defaultControls, out this.defaultControls);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.ControlOptions>(Reader, 7, this.mandatoryControls, out this.mandatoryControls);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.ControlOptions>(Reader, 8, this.searchRuleControls, out this.searchRuleControls);
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.FamilyGrouping>(Reader, 9, this.familyGrouping, out this.familyGrouping);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.FamilyReturn>(Reader, 10, this.familyReturn, out this.familyReturn);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.RelaxationPolicy>(Reader, 11, this.relaxation, out this.relaxation);
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 12, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.additionalControl, out this.additionalControl);
			if (!(this.additionalControl is null))
			{
				if (!(Asn1.Construct.CheckSize(this.additionalControl, _DefinedValues.additionalControlSize)))
					throw new Asn1F.AsnContentException("additionalControl out of bounds.");
			}
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.AllowedSubset>(Reader, 13, this.allowedSubset, out this.allowedSubset);
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.ImposedSubset>(Reader, 14, this.imposedSubset, out this.imposedSubset);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.ServiceAdministration.EntryLimit>(Reader, 15, this.entryLimit, out this.entryLimit);
			TryReadArrayExplicit<UnboundedDirectoryString>(Reader, 28, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			TryReadConstructExplicit<UnboundedDirectoryString>(Reader, 29, this.description, out this.description);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SearchRuleDescription();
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
					WriteArrayExplicit(Writer, 3, this.inputAttributeTypes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.ServiceAdministration.RequestAttribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.attributeCombination is null) && !AreEqual(this.attributeCombination, new Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination() { _choice = Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination._Options.and, and = new Waher.Security.PKCS.Certificates.ServiceAdministration.AttributeCombination[] { } }))
					WriteConstructExplicit(Writer, 4, this.attributeCombination);
				if (!(this.outputAttributeTypes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.outputAttributeTypes, _DefinedValues.outputAttributeTypesSize)))
						throw new Asn1F.AsnContentException("outputAttributeTypes out of bounds.");
				}
				if (!(this.outputAttributeTypes is null))
					WriteArrayExplicit(Writer, 5, this.outputAttributeTypes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.ServiceAdministration.ResultAttribute _Item1) => _Item1.Write(_Writer1));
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
				if (this.allowedSubset.HasValue && !this.allowedSubset.Value.Equals((Waher.Security.PKCS.Certificates.ServiceAdministration.AllowedSubset)7))
					WriteBitStringExplicit(Writer, 13, this.allowedSubset.Value);
				if (this.imposedSubset.HasValue)
					WriteEnumerationExplicit(Writer, 14, this.imposedSubset.Value);
				if (!(this.entryLimit is null))
					WriteConstructExplicit(Writer, 15, this.entryLimit);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOfExplicit(Writer, 28, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					WriteConstructExplicit(Writer, 29, this.description);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchRuleDescription _Typed)) return false;
			if (this.GetType() == typeof(SearchRuleDescription) && Object.GetType() != typeof(SearchRuleDescription)) return Object.Equals(this);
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
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.18.16":   // searchRules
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

	public partial class pwdAdminSubentry : OBJECT_CLASS
	{
		public pwdAdminSubentry()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.MandatoryAttributes = new ATTRIBUTE[] { new pwdAttribute() };
			this.ldapName = new string[] { "pwdAdminSubentry" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_sc_pwdAdminSubentry;
		}

		public new static pwdAdminSubentry Create(Asn1F.AsnReader Reader)
		{
			pwdAdminSubentry _Result = new pwdAdminSubentry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdAdminSubentry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdAdminSubentry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdAttribute : ATTRIBUTE
	{
		public pwdAttribute()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "pwdAttribute" };
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_at_pwdAttribute;
		}

		public new static pwdAttribute Create(Asn1F.AsnReader Reader)
		{
			pwdAttribute _Result = new pwdAttribute();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdAttribute();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hierarchyLevel : ATTRIBUTE
	{
		public hierarchyLevel()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_hierarchyLevel;
		}

		public new static hierarchyLevel Create(Asn1F.AsnReader Reader)
		{
			hierarchyLevel _Result = new hierarchyLevel();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hierarchyLevel _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hierarchyLevel();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class HierarchyLevelValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public System.Numerics.BigInteger Value;

		public static HierarchyLevelValue Create(Asn1F.AsnReader Reader)
		{
			HierarchyLevelValue _Result = new HierarchyLevelValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadInteger(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteInteger(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HierarchyLevelValue _Typed)) return false;
			if (this.GetType() == typeof(HierarchyLevelValue) && Object.GetType() != typeof(HierarchyLevelValue)) return Object.Equals(this);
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
				case "2.5.18.17":   // hierarchyLevel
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

	public partial class hierarchyBelow : ATTRIBUTE
	{
		public hierarchyBelow()
		{
			this.Type = default(bool);
			this.equality_match = new booleanMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_hierarchyBelow;
		}

		public new static hierarchyBelow Create(Asn1F.AsnReader Reader)
		{
			hierarchyBelow _Result = new hierarchyBelow();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hierarchyBelow _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hierarchyBelow();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class HierarchyBelowValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public bool Value;

		public static HierarchyBelowValue Create(Asn1F.AsnReader Reader)
		{
			HierarchyBelowValue _Result = new HierarchyBelowValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadBoolean(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBoolean(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HierarchyBelowValue _Typed)) return false;
			if (this.GetType() == typeof(HierarchyBelowValue) && Object.GetType() != typeof(HierarchyBelowValue)) return Object.Equals(this);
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
				case "2.5.18.18":   // hierarchyBelow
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

	public partial class hierarchyParent : ATTRIBUTE
	{
		public hierarchyParent()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_hierarchyParent;
		}

		public new static hierarchyParent Create(Asn1F.AsnReader Reader)
		{
			hierarchyParent _Result = new hierarchyParent();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hierarchyParent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hierarchyParent();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class hierarchyTop : ATTRIBUTE
	{
		public hierarchyTop()
		{
			this.Type = default(AttributeTypeAndValue[][]);
			this.equality_match = new distinguishedNameMatch();
			this.single_valued = true;
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.InformationFramework._DefinedValues.id_oa_hierarchyTop;
		}

		public new static hierarchyTop Create(Asn1F.AsnReader Reader)
		{
			hierarchyTop _Result = new hierarchyTop();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hierarchyTop _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hierarchyTop();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
