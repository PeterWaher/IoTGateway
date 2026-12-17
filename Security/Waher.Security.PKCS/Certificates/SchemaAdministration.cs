using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.LdapSystemSchema;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\SchemaAdministration.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.SchemaAdministration
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_soc_subschema = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soc, 1);
		public static readonly Asn1.ObjectId id_soa_dITStructureRule = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 1);
		public static readonly Asn1.ObjectId id_soa_dITContentRules = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 2);
		public static readonly Asn1.ObjectId id_soa_matchingRules = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 4);
		public static readonly Asn1.ObjectId id_soa_attributeTypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 5);
		public static readonly Asn1.ObjectId id_soa_objectClasses = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 6);
		public static readonly Asn1.ObjectId id_soa_nameForms = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 7);
		public static readonly Asn1.ObjectId id_soa_matchingRuleUse = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 8);
		public static readonly Asn1.ObjectId id_soa_structuralObjectClass = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 9);
		public static readonly Asn1.ObjectId id_soa_governingStructureRule = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 10);
		public static readonly Asn1.ObjectId id_soa_contextTypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 11);
		public static readonly Asn1.ObjectId id_soa_dITContextUse = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 12);
		public static readonly Asn1.ObjectId id_soa_friends = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_soa, 13);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet superiorStructureRulesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet auxiliariesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mandatorySize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet optionalSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet precludedSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subclassOfSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mandatoriesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet optionalsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet namingOptionalsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize8 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet mandatoryContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet optionalContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize10 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet friendsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class subschema : OBJECT_CLASS
	{
		public subschema()
		{
			this.kind = ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new dITStructureRules(), new nameForms(), new dITContentRules(), new objectClasses(), new attributeTypes(), new friends(), new contextTypes(), new dITContextUse(), new matchingRules(), new matchingRuleUse(), new ldapSyntaxes() };
			this.ldapName = new string[] { "subschema" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soc_subschema;
		}

		public new static subschema Create(Asn1F.AsnReader Reader)
		{
			subschema _Result = new subschema();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out subschema _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new subschema();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dITStructureRules : ATTRIBUTE
	{
		public dITStructureRules()
		{
			this.Type = new DITStructureRuleDescription();
			this.equality_match = new integerFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new dITStructureRuleDescription().id;
			this.ldapName = new string[] { "dITStructureRules" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_dITStructureRule;
		}

		public new static dITStructureRules Create(Asn1F.AsnReader Reader)
		{
			dITStructureRules _Result = new dITStructureRules();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dITStructureRules _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dITStructureRules();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DITStructureRuleDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public System.Numerics.BigInteger ruleIdentifier;
		public Asn1.ObjectId nameForm;
		public System.Numerics.BigInteger[] superiorStructureRules;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;

		public static DITStructureRuleDescription Create(Asn1F.AsnReader Reader)
		{
			DITStructureRuleDescription _Result = new DITStructureRuleDescription();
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
			TryReadArrayExplicit<UnboundedDirectoryString>(Reader, 1, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITStructureRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITStructureRuleDescription();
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
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOfExplicit(Writer, 1, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DITStructureRuleDescription _Typed)) return false;
			if (this.GetType() == typeof(DITStructureRuleDescription) && Object.GetType() != typeof(DITStructureRuleDescription)) return Object.Equals(this);
			if (!AreEqual(this.ruleIdentifier, _Typed.ruleIdentifier)) return false;
			if (!AreEqual(this.nameForm, _Typed.nameForm)) return false;
			if (!AreEqual(this.superiorStructureRules, _Typed.superiorStructureRules)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ruleIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameForm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.superiorStructureRules);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.17":   // dITStructureRuleDescription
				case "2.5.21.1":   // dITStructureRules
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

	public partial class dITContentRules : ATTRIBUTE
	{
		public dITContentRules()
		{
			this.Type = new DITContentRuleDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new dITContentRuleDescription().id;
			this.ldapName = new string[] { "dITContentRules" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_dITContentRules;
		}

		public new static dITContentRules Create(Asn1F.AsnReader Reader)
		{
			dITContentRules _Result = new dITContentRules();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dITContentRules _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dITContentRules();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DITContentRuleDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId structuralObjectClass;
		public Asn1.ObjectId[] auxiliaries;
		public Asn1.ObjectId[] mandatory;
		public Asn1.ObjectId[] optional;
		public Asn1.ObjectId[] precluded;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;

		public static DITContentRuleDescription Create(Asn1F.AsnReader Reader)
		{
			DITContentRuleDescription _Result = new DITContentRuleDescription();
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
			TryReadArrayExplicit<UnboundedDirectoryString>(Reader, 4, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize2)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITContentRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITContentRuleDescription();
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
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize2)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOfExplicit(Writer, 4, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DITContentRuleDescription _Typed)) return false;
			if (this.GetType() == typeof(DITContentRuleDescription) && Object.GetType() != typeof(DITContentRuleDescription)) return Object.Equals(this);
			if (!AreEqual(this.structuralObjectClass, _Typed.structuralObjectClass)) return false;
			if (!AreEqual(this.auxiliaries, _Typed.auxiliaries)) return false;
			if (!AreEqual(this.mandatory, _Typed.mandatory)) return false;
			if (!AreEqual(this.optional, _Typed.optional)) return false;
			if (!AreEqual(this.precluded, _Typed.precluded)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.16":   // dITContentRuleDescription
				case "2.5.21.2":   // dITContentRules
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

	public partial class matchingRules : ATTRIBUTE
	{
		public matchingRules()
		{
			this.Type = new MatchingRuleDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new matchingRuleDescription().id;
			this.ldapName = new string[] { "matchingRules" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_matchingRules;
		}

		public new static matchingRules Create(Asn1F.AsnReader Reader)
		{
			matchingRules _Result = new matchingRules();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out matchingRules _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new matchingRules();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class MatchingRuleDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public UnboundedDirectoryString information;

		public static MatchingRuleDescription Create(Asn1F.AsnReader Reader)
		{
			MatchingRuleDescription _Result = new MatchingRuleDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize3)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			TryReadConstructExplicit<UnboundedDirectoryString>(Reader, 0, this.information, out this.information);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MatchingRuleDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MatchingRuleDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize3)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				if (!(this.information is null))
					WriteConstructExplicit(Writer, 0, this.information);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MatchingRuleDescription _Typed)) return false;
			if (this.GetType() == typeof(MatchingRuleDescription) && Object.GetType() != typeof(MatchingRuleDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.30":   // matchingRuleDescription
				case "2.5.21.4":   // matchingRules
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

	public partial class attributeTypes : ATTRIBUTE
	{
		public attributeTypes()
		{
			this.Type = new AttributeTypeDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new attributeTypeDescription().id;
			this.ldapName = new string[] { "attributeTypes" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_attributeTypes;
		}

		public new static attributeTypes Create(Asn1F.AsnReader Reader)
		{
			attributeTypes _Result = new attributeTypes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeTypes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeTypes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeTypeDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public AttributeTypeInformation information;

		public static AttributeTypeDescription Create(Asn1F.AsnReader Reader)
		{
			AttributeTypeDescription _Result = new AttributeTypeDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize4)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.information = ReadConstructExplicit<AttributeTypeInformation>(Reader, 0);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeTypeDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeTypeDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize4)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteConstructExplicit(Writer, 0, this.information);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeDescription _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeDescription) && Object.GetType() != typeof(AttributeTypeDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.3":   // attributeTypeDescription
				case "2.5.21.5":   // attributeTypes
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

	public partial class AttributeTypeInformation : Asn1.Construct
	{
		public Asn1.ObjectId derivation;
		public Asn1.ObjectId equalityMatch;
		public Asn1.ObjectId orderingMatch;
		public Asn1.ObjectId substringsMatch;
		public UnboundedDirectoryString attributeSyntax;
		public bool? multi_valued = true;
		public bool? collective = false;
		public bool? userModifiable = true;
		public AttributeUsage? application = AttributeUsage.userApplications;

		public static AttributeTypeInformation Create(Asn1F.AsnReader Reader)
		{
			AttributeTypeInformation _Result = new AttributeTypeInformation();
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
			TryReadObjectIdExplicit(Reader, 0, this.derivation, out this.derivation);
			TryReadObjectIdExplicit(Reader, 1, this.equalityMatch, out this.equalityMatch);
			TryReadObjectIdExplicit(Reader, 2, this.orderingMatch, out this.orderingMatch);
			TryReadObjectIdExplicit(Reader, 3, this.substringsMatch, out this.substringsMatch);
			TryReadConstructExplicit<UnboundedDirectoryString>(Reader, 4, this.attributeSyntax, out this.attributeSyntax);
			TryReadBooleanExplicit(Reader, 5, this.multi_valued, out this.multi_valued);
			TryReadBooleanExplicit(Reader, 6, this.collective, out this.collective);
			TryReadBooleanExplicit(Reader, 7, this.userModifiable, out this.userModifiable);
			TryReadEnumeration<AttributeUsage>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.application, out this.application);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeTypeInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeTypeInformation();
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
				if (!(this.derivation is null))
					WriteObjectIdExplicit(Writer, 0, this.derivation);
				if (!(this.equalityMatch is null))
					WriteObjectIdExplicit(Writer, 1, this.equalityMatch);
				if (!(this.orderingMatch is null))
					WriteObjectIdExplicit(Writer, 2, this.orderingMatch);
				if (!(this.substringsMatch is null))
					WriteObjectIdExplicit(Writer, 3, this.substringsMatch);
				if (!(this.attributeSyntax is null))
					WriteConstructExplicit(Writer, 4, this.attributeSyntax);
				if (this.multi_valued.HasValue && !this.multi_valued.Value.Equals(true))
					WriteBooleanExplicit(Writer, 5, this.multi_valued.Value);
				if (this.collective.HasValue && !this.collective.Value.Equals(false))
					WriteBooleanExplicit(Writer, 6, this.collective.Value);
				if (this.userModifiable.HasValue && !this.userModifiable.Value.Equals(true))
					WriteBooleanExplicit(Writer, 7, this.userModifiable.Value);
				if (this.application.HasValue && !this.application.Value.Equals(AttributeUsage.userApplications))
					WriteEnumeration(Writer, this.application.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeInformation _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeInformation) && Object.GetType() != typeof(AttributeTypeInformation)) return Object.Equals(this);
			if (!AreEqual(this.derivation, _Typed.derivation)) return false;
			if (!AreEqual(this.equalityMatch, _Typed.equalityMatch)) return false;
			if (!AreEqual(this.orderingMatch, _Typed.orderingMatch)) return false;
			if (!AreEqual(this.substringsMatch, _Typed.substringsMatch)) return false;
			if (!AreEqual(this.attributeSyntax, _Typed.attributeSyntax)) return false;
			if (!AreEqual(this.multi_valued, _Typed.multi_valued)) return false;
			if (!AreEqual(this.collective, _Typed.collective)) return false;
			if (!AreEqual(this.userModifiable, _Typed.userModifiable)) return false;
			if (!AreEqual(this.application, _Typed.application)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.derivation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.equalityMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.orderingMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substringsMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeSyntax);
			_Result ^= _Result << 5 ^ CalcHashCode(this.multi_valued);
			_Result ^= _Result << 5 ^ CalcHashCode(this.collective);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userModifiable);
			_Result ^= _Result << 5 ^ CalcHashCode(this.application);
			return _Result;
		}
	}

	public partial class objectClasses : ATTRIBUTE
	{
		public objectClasses()
		{
			this.Type = new ObjectClassDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new objectClassDescription().id;
			this.ldapName = new string[] { "objectClasses" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_objectClasses;
		}

		public new static objectClasses Create(Asn1F.AsnReader Reader)
		{
			objectClasses _Result = new objectClasses();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out objectClasses _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new objectClasses();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ObjectClassDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public ObjectClassInformation information;

		public static ObjectClassDescription Create(Asn1F.AsnReader Reader)
		{
			ObjectClassDescription _Result = new ObjectClassDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize5)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.information = ReadConstructExplicit<ObjectClassInformation>(Reader, 0);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ObjectClassDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ObjectClassDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize5)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteConstructExplicit(Writer, 0, this.information);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ObjectClassDescription _Typed)) return false;
			if (this.GetType() == typeof(ObjectClassDescription) && Object.GetType() != typeof(ObjectClassDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.37":   // objectClassDescription
				case "2.5.21.6":   // objectClasses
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

	public partial class ObjectClassInformation : Asn1.Construct
	{
		public Asn1.ObjectId[] subclassOf;
		public ObjectClassKind? kind = ObjectClassKind.structural;
		public Asn1.ObjectId[] mandatories;
		public Asn1.ObjectId[] optionals;

		public static ObjectClassInformation Create(Asn1F.AsnReader Reader)
		{
			ObjectClassInformation _Result = new ObjectClassInformation();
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
			TryReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.subclassOf, out this.subclassOf);
			if (!(this.subclassOf is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subclassOf, _DefinedValues.subclassOfSize)))
					throw new Asn1F.AsnContentException("subclassOf out of bounds.");
			}
			TryReadEnumeration<ObjectClassKind>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.kind, out this.kind);
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 3, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.mandatories, out this.mandatories);
			if (!(this.mandatories is null))
			{
				if (!(Asn1.Construct.CheckSize(this.mandatories, _DefinedValues.mandatoriesSize)))
					throw new Asn1F.AsnContentException("mandatories out of bounds.");
			}
			TryReadArrayExplicit<Asn1.ObjectId>(Reader, 4, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.optionals, out this.optionals);
			if (!(this.optionals is null))
			{
				if (!(Asn1.Construct.CheckSize(this.optionals, _DefinedValues.optionalsSize)))
					throw new Asn1F.AsnContentException("optionals out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ObjectClassInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ObjectClassInformation();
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
				if (!(this.subclassOf is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subclassOf, _DefinedValues.subclassOfSize)))
						throw new Asn1F.AsnContentException("subclassOf out of bounds.");
				}
				if (!(this.subclassOf is null))
					WriteSetOf(Writer, this.subclassOf, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (this.kind.HasValue && !this.kind.Value.Equals(ObjectClassKind.structural))
					WriteEnumeration(Writer, this.kind.Value);
				if (!(this.mandatories is null))
				{
					if (!(Asn1.Construct.CheckSize(this.mandatories, _DefinedValues.mandatoriesSize)))
						throw new Asn1F.AsnContentException("mandatories out of bounds.");
				}
				if (!(this.mandatories is null))
					WriteSetOfExplicit(Writer, 3, this.mandatories, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.optionals is null))
				{
					if (!(Asn1.Construct.CheckSize(this.optionals, _DefinedValues.optionalsSize)))
						throw new Asn1F.AsnContentException("optionals out of bounds.");
				}
				if (!(this.optionals is null))
					WriteSetOfExplicit(Writer, 4, this.optionals, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ObjectClassInformation _Typed)) return false;
			if (this.GetType() == typeof(ObjectClassInformation) && Object.GetType() != typeof(ObjectClassInformation)) return Object.Equals(this);
			if (!AreEqual(this.subclassOf, _Typed.subclassOf)) return false;
			if (!AreEqual(this.kind, _Typed.kind)) return false;
			if (!AreEqual(this.mandatories, _Typed.mandatories)) return false;
			if (!AreEqual(this.optionals, _Typed.optionals)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.subclassOf);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kind);
			_Result ^= _Result << 5 ^ CalcHashCode(this.mandatories);
			_Result ^= _Result << 5 ^ CalcHashCode(this.optionals);
			return _Result;
		}
	}

	public partial class nameForms : ATTRIBUTE
	{
		public nameForms()
		{
			this.Type = new NameFormDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new nameFormDescription().id;
			this.ldapName = new string[] { "nameForms" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_nameForms;
		}

		public new static nameForms Create(Asn1F.AsnReader Reader)
		{
			nameForms _Result = new nameForms();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nameForms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nameForms();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class NameFormDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public NameFormInformation information;

		public static NameFormDescription Create(Asn1F.AsnReader Reader)
		{
			NameFormDescription _Result = new NameFormDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize6)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.information = ReadConstructExplicit<NameFormInformation>(Reader, 0);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NameFormDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NameFormDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize6)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteConstructExplicit(Writer, 0, this.information);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NameFormDescription _Typed)) return false;
			if (this.GetType() == typeof(NameFormDescription) && Object.GetType() != typeof(NameFormDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.35":   // nameFormDescription
				case "2.5.21.7":   // nameForms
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

	public partial class NameFormInformation : Asn1.Construct
	{
		public Asn1.ObjectId subordinate;
		public Asn1.ObjectId[] namingMandatories;
		public Asn1.ObjectId[] namingOptionals;

		public static NameFormInformation Create(Asn1F.AsnReader Reader)
		{
			NameFormInformation _Result = new NameFormInformation();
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
			this.subordinate = ReadObjectId(Reader);
			this.namingMandatories = ReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
			TryReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.namingOptionals, out this.namingOptionals);
			if (!(this.namingOptionals is null))
			{
				if (!(Asn1.Construct.CheckSize(this.namingOptionals, _DefinedValues.namingOptionalsSize)))
					throw new Asn1F.AsnContentException("namingOptionals out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NameFormInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NameFormInformation();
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
				WriteObjectId(Writer, this.subordinate);
				WriteSetOf(Writer, this.namingMandatories, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.namingOptionals is null))
				{
					if (!(Asn1.Construct.CheckSize(this.namingOptionals, _DefinedValues.namingOptionalsSize)))
						throw new Asn1F.AsnContentException("namingOptionals out of bounds.");
				}
				if (!(this.namingOptionals is null))
					WriteSetOf(Writer, this.namingOptionals, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NameFormInformation _Typed)) return false;
			if (this.GetType() == typeof(NameFormInformation) && Object.GetType() != typeof(NameFormInformation)) return Object.Equals(this);
			if (!AreEqual(this.subordinate, _Typed.subordinate)) return false;
			if (!AreEqual(this.namingMandatories, _Typed.namingMandatories)) return false;
			if (!AreEqual(this.namingOptionals, _Typed.namingOptionals)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.subordinate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.namingMandatories);
			_Result ^= _Result << 5 ^ CalcHashCode(this.namingOptionals);
			return _Result;
		}
	}

	public partial class matchingRuleUse : ATTRIBUTE
	{
		public matchingRuleUse()
		{
			this.Type = new MatchingRuleUseDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new matchingRuleUseDescription().id;
			this.ldapName = new string[] { "matchingRuleUse" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_matchingRuleUse;
		}

		public new static matchingRuleUse Create(Asn1F.AsnReader Reader)
		{
			matchingRuleUse _Result = new matchingRuleUse();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out matchingRuleUse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new matchingRuleUse();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class MatchingRuleUseDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.SYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public Asn1.ObjectId[] information;

		public static MatchingRuleUseDescription Create(Asn1F.AsnReader Reader)
		{
			MatchingRuleUseDescription _Result = new MatchingRuleUseDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize7)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.information = ReadArrayExplicit<Asn1.ObjectId>(Reader, 0, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MatchingRuleUseDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MatchingRuleUseDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize7)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteSetOfExplicit(Writer, 0, this.information, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MatchingRuleUseDescription _Typed)) return false;
			if (this.GetType() == typeof(MatchingRuleUseDescription) && Object.GetType() != typeof(MatchingRuleUseDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.115.121.1.31":   // matchingRuleUseDescription
				case "2.5.21.8":   // matchingRuleUse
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

	public partial class structuralObjectClass : ATTRIBUTE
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
					case "2.5.21.9":   // structuralObjectClass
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

		public structuralObjectClass()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "structuralObjectClass" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_structuralObjectClass;
		}

		public new static structuralObjectClass Create(Asn1F.AsnReader Reader)
		{
			structuralObjectClass _Result = new structuralObjectClass();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out structuralObjectClass _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new structuralObjectClass();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class governingStructureRule : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public System.Numerics.BigInteger Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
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
					case "2.5.21.10":   // governingStructureRule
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

		public governingStructureRule()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "governingStructureRule" };
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_governingStructureRule;
		}

		public new static governingStructureRule Create(Asn1F.AsnReader Reader)
		{
			governingStructureRule _Result = new governingStructureRule();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out governingStructureRule _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new governingStructureRule();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contextTypes : ATTRIBUTE
	{
		public contextTypes()
		{
			this.Type = new ContextDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_contextTypes;
		}

		public new static contextTypes Create(Asn1F.AsnReader Reader)
		{
			contextTypes _Result = new contextTypes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contextTypes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contextTypes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ContextDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public ContextInformation information;

		public static ContextDescription Create(Asn1F.AsnReader Reader)
		{
			ContextDescription _Result = new ContextDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize8)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.information = ReadConstructExplicit<ContextInformation>(Reader, 0);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContextDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ContextDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize8)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteConstructExplicit(Writer, 0, this.information);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContextDescription _Typed)) return false;
			if (this.GetType() == typeof(ContextDescription) && Object.GetType() != typeof(ContextDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.21.11":   // contextTypes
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

	public partial class ContextInformation : Asn1.Construct
	{
		public UnboundedDirectoryString syntax;
		public UnboundedDirectoryString assertionSyntax;

		public static ContextInformation Create(Asn1F.AsnReader Reader)
		{
			ContextInformation _Result = new ContextInformation();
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
			this.syntax = UnboundedDirectoryString.Create(Reader);
			UnboundedDirectoryString.TryCreate(Reader, out this.assertionSyntax);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContextInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ContextInformation();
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
				this.syntax.Write(Writer);
				if (!(this.assertionSyntax is null))
					this.assertionSyntax.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContextInformation _Typed)) return false;
			if (this.GetType() == typeof(ContextInformation) && Object.GetType() != typeof(ContextInformation)) return Object.Equals(this);
			if (!AreEqual(this.syntax, _Typed.syntax)) return false;
			if (!AreEqual(this.assertionSyntax, _Typed.assertionSyntax)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.syntax);
			_Result ^= _Result << 5 ^ CalcHashCode(this.assertionSyntax);
			return _Result;
		}
	}

	public partial class dITContextUse : ATTRIBUTE
	{
		public dITContextUse()
		{
			this.Type = new DITContextUseDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_dITContextUse;
		}

		public new static dITContextUse Create(Asn1F.AsnReader Reader)
		{
			dITContextUse _Result = new dITContextUse();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dITContextUse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dITContextUse();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DITContextUseDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public DITContextUseInformation information;

		public static DITContextUseDescription Create(Asn1F.AsnReader Reader)
		{
			DITContextUseDescription _Result = new DITContextUseDescription();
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
			this.identifier = ReadObjectId(Reader);
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize9)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.information = ReadConstructExplicit<DITContextUseInformation>(Reader, 0);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITContextUseDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITContextUseDescription();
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
				WriteObjectId(Writer, this.identifier);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize9)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteConstructExplicit(Writer, 0, this.information);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DITContextUseDescription _Typed)) return false;
			if (this.GetType() == typeof(DITContextUseDescription) && Object.GetType() != typeof(DITContextUseDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.21.12":   // dITContextUse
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

	public partial class DITContextUseInformation : Asn1.Construct
	{
		public Asn1.ObjectId[] mandatoryContexts;
		public Asn1.ObjectId[] optionalContexts;

		public static DITContextUseInformation Create(Asn1F.AsnReader Reader)
		{
			DITContextUseInformation _Result = new DITContextUseInformation();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out DITContextUseInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DITContextUseInformation();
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
			if (!(Object is DITContextUseInformation _Typed)) return false;
			if (this.GetType() == typeof(DITContextUseInformation) && Object.GetType() != typeof(DITContextUseInformation)) return Object.Equals(this);
			if (!AreEqual(this.mandatoryContexts, _Typed.mandatoryContexts)) return false;
			if (!AreEqual(this.optionalContexts, _Typed.optionalContexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mandatoryContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.optionalContexts);
			return _Result;
		}
	}

	public partial class friends : ATTRIBUTE
	{
		public friends()
		{
			this.Type = new FriendsDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.SchemaAdministration._DefinedValues.id_soa_friends;
		}

		public new static friends Create(Asn1F.AsnReader Reader)
		{
			friends _Result = new friends();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out friends _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new friends();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class FriendsDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId anchor;
		public UnboundedDirectoryString[] name;
		public UnboundedDirectoryString description;
		public bool? obsolete = false;
		public Asn1.ObjectId[] friends;

		public static FriendsDescription Create(Asn1F.AsnReader Reader)
		{
			FriendsDescription _Result = new FriendsDescription();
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
			TryReadSetOf<UnboundedDirectoryString>(Reader, (Asn1F.AsnReader _Reader1, out UnboundedDirectoryString _Item1) => UnboundedDirectoryString.TryCreate(_Reader1, out _Item1), this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize10)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.friends = ReadArrayExplicit<Asn1.ObjectId>(Reader, 0, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.friends, _DefinedValues.friendsSize)))
				throw new Asn1F.AsnContentException("friends out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FriendsDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FriendsDescription();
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
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize10)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteSetOf(Writer, this.name, (Asn1F.AsnWriter _Writer1, UnboundedDirectoryString _Item1) => _Item1.Write(_Writer1));
				if (!(this.description is null))
					this.description.Write(Writer);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				if (!(Asn1.Construct.CheckSize(this.friends, _DefinedValues.friendsSize)))
					throw new Asn1F.AsnContentException("friends out of bounds.");
				WriteSetOfExplicit(Writer, 0, this.friends, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FriendsDescription _Typed)) return false;
			if (this.GetType() == typeof(FriendsDescription) && Object.GetType() != typeof(FriendsDescription)) return Object.Equals(this);
			if (!AreEqual(this.anchor, _Typed.anchor)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.friends, _Typed.friends)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.anchor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.friends);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.21.13":   // friends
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
