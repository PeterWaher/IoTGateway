using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.OperationalBindingManagement;
using Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes;
using Waher.Security.PKCS.Certificates.EnhancedSecurity;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.DistributedOperations;
using Waher.Security.PKCS.Certificates.DDirectoryOperationalBindingTypes;
using Waher.Security.PKCS.Certificates.DirectoryOSIProtocols;
using Waher.Security.PKCS.Certificates.CommonProtocolSpecification;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\DirectoryShadowAbstractService.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.DirectoryShadowAbstractService
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet selectedContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static OPERATION[] All_operations_consumer_initiated = new OPERATION[]
		{
			new requestShadowUpdate(),
			new updateShadow()
		};
		public static OPERATION[] All_operations_supplier_initiated = new OPERATION[]
		{
			new coordinateShadowUpdate(),
			new updateShadow()
		};
		public static readonly Asn1.Construct.ISet notificationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet rdnSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subtreeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subtreeSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet newRDNSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet replaceSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet changesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subordinateSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subordinateUpdatesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class dSAShadowBind : OPERATION
	{
		public dSAShadowBind()
		{
			this.ArgumentType = new Waher.Security.PKCS.Certificates.DistributedOperations.DSABindArgument();
			this.ResultType = new Waher.Security.PKCS.Certificates.DistributedOperations.DSABindArgument();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.directoryBindError() };
		}

		public new static dSAShadowBind Create(Asn1F.AsnReader Reader)
		{
			dSAShadowBind _Result = new dSAShadowBind();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dSAShadowBind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dSAShadowBind();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class shadowOperationalBinding : OPERATIONAL_BINDING
	{
		public shadowOperationalBinding()
		{
			this.Agreement = new ShadowingAgreementInfo();
			this.Cooperation = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP[] { new unnamed1(), new unnamed2() };
			this.roleA = new unnamed3();
			this.roleB = new unnamed4();
			this.id = Waher.Security.PKCS.Certificates.DDirectoryOperationalBindingTypes._DefinedValues.id_op_binding_shadow;
		}

		public new static shadowOperationalBinding Create(Asn1F.AsnReader Reader)
		{
			shadowOperationalBinding _Result = new shadowOperationalBinding();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shadowOperationalBinding _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shadowOperationalBinding();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP
	{
		public unnamed1()
		{
			this.applContext = new shadowSupplierInitiatedAC();
			this.Operations = new OPERATION[] { new coordinateShadowUpdate(), new updateShadow() };
		}

		public new static unnamed1 Create(Asn1F.AsnReader Reader)
		{
			unnamed1 _Result = new unnamed1();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed1 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed1();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP
	{
		public unnamed2()
		{
			this.applContext = new shadowConsumerInitiatedAC();
			this.Operations = new OPERATION[] { new requestShadowUpdate(), new updateShadow() };
		}

		public new static unnamed2 Create(Asn1F.AsnReader Reader)
		{
			unnamed2 _Result = new unnamed2();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed2 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed2();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed3 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BIND_ROLE
	{
		public unnamed3()
		{
			this.establish = true;
			this.EstablishParam = default(object);
			this.modify = true;
			this.terminate = true;
		}

		public new static unnamed3 Create(Asn1F.AsnReader Reader)
		{
			unnamed3 _Result = new unnamed3();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed3 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed3();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed4 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BIND_ROLE
	{
		public unnamed4()
		{
			this.establish = true;
			this.EstablishParam = default(object);
			this.modify = true;
			this.ModifyParam = new ModificationParameter();
			this.terminate = true;
		}

		public new static unnamed4 Create(Asn1F.AsnReader Reader)
		{
			unnamed4 _Result = new unnamed4();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed4 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed4();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ModificationParameter : Asn1.Construct
	{
		public SupplierAndConsumers[] secondaryShadows;

		public static ModificationParameter Create(Asn1F.AsnReader Reader)
		{
			ModificationParameter _Result = new ModificationParameter();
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
			this.secondaryShadows = ReadSetOf<SupplierAndConsumers>(Reader, (Asn1F.AsnReader _Reader1, out SupplierAndConsumers _Item1) => SupplierAndConsumers.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModificationParameter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModificationParameter();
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
				WriteSetOf(Writer, this.secondaryShadows, (Asn1F.AsnWriter _Writer1, SupplierAndConsumers _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModificationParameter _Typed)) return false;
			if (this.GetType() == typeof(ModificationParameter) && Object.GetType() != typeof(ModificationParameter)) return Object.Equals(this);
			if (!AreEqual(this.secondaryShadows, _Typed.secondaryShadows)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.secondaryShadows);
			return _Result;
		}
	}

	public partial class ShadowingAgreementInfo : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OPERATIONAL_BINDING_Agreement
	{
		public UnitOfReplication shadowSubject;
		public UpdateMode updateMode = new UpdateMode() { _choice = UpdateMode._Options.supplierInitiated, supplierInitiated = new SupplierUpdateMode() { _choice = SupplierUpdateMode._Options.onChange, onChange = true } };
		public AccessPoint master;
		public bool? secondaryShadows = false;

		public static ShadowingAgreementInfo Create(Asn1F.AsnReader Reader)
		{
			ShadowingAgreementInfo _Result = new ShadowingAgreementInfo();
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
			this.shadowSubject = UnitOfReplication.Create(Reader);
			UpdateMode.TryCreate(Reader, out this.updateMode);
			AccessPoint.TryCreate(Reader, out this.master);
			TryReadBooleanImplicit(Reader, 2, this.secondaryShadows, out this.secondaryShadows);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ShadowingAgreementInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ShadowingAgreementInfo();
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
				this.shadowSubject.Write(Writer);
				if (!(this.updateMode is null) && !AreEqual(this.updateMode, new UpdateMode() { _choice = UpdateMode._Options.supplierInitiated, supplierInitiated = new SupplierUpdateMode() { _choice = SupplierUpdateMode._Options.onChange, onChange = true } }))
					this.updateMode.Write(Writer);
				if (!(this.master is null))
					this.master.Write(Writer);
				if (this.secondaryShadows.HasValue && !this.secondaryShadows.Value.Equals(false))
					WriteBooleanImplicit(Writer, 2, this.secondaryShadows.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ShadowingAgreementInfo _Typed)) return false;
			if (this.GetType() == typeof(ShadowingAgreementInfo) && Object.GetType() != typeof(ShadowingAgreementInfo)) return Object.Equals(this);
			if (!AreEqual(this.shadowSubject, _Typed.shadowSubject)) return false;
			if (!AreEqual(this.updateMode, _Typed.updateMode)) return false;
			if (!AreEqual(this.master, _Typed.master)) return false;
			if (!AreEqual(this.secondaryShadows, _Typed.secondaryShadows)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.shadowSubject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updateMode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.master);
			_Result ^= _Result << 5 ^ CalcHashCode(this.secondaryShadows);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.19.1":   // shadowOperationalBinding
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

	public partial class UnitOfReplication : Asn1.Construct
	{
		public partial class supplyContextsChoice : Asn1.Construct
		{
			public enum _Options
			{
				allContexts,
				selectedContexts
			}

			public _Options _choice;
			public object allContexts;
			public Asn1.ObjectId[] selectedContexts;

			public static supplyContextsChoice Create(Asn1F.AsnReader Reader)
			{
				supplyContextsChoice _Result = new supplyContextsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 5: // Null
						this.allContexts = ReadNull(Reader);
						this._choice = _Options.allContexts;
						break;

					case 49: // Set, constructed
						this.selectedContexts = ReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.selectedContexts, _DefinedValues.selectedContextsSize)))
							throw new Asn1F.AsnContentException("selectedContexts out of bounds.");
						this._choice = _Options.selectedContexts;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out supplyContextsChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 5:
					case 49:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new supplyContextsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.allContexts:
						WriteNull(Writer);
						break;

					case _Options.selectedContexts:
						if (!(Asn1.Construct.CheckSize(this.selectedContexts, _DefinedValues.selectedContextsSize)))
							throw new Asn1F.AsnContentException("selectedContexts out of bounds.");
						if (!(this.selectedContexts is null))
							WriteSetOf(Writer, this.selectedContexts, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is supplyContextsChoice _Typed)) return false;
				if (this.GetType() == typeof(supplyContextsChoice) && Object.GetType() != typeof(supplyContextsChoice)) return Object.Equals(this);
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

		public AreaSpecification area;
		public ClassAttributeSelection[] attributes;
		public Knowledge knowledge;
		public bool? subordinates = false;
		public ContextSelection contextSelection;
		public supplyContextsChoice supplyContexts;

		public static UnitOfReplication Create(Asn1F.AsnReader Reader)
		{
			UnitOfReplication _Result = new UnitOfReplication();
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
			this.area = AreaSpecification.Create(Reader);
			this.attributes = ReadSetOf<ClassAttributeSelection>(Reader, (Asn1F.AsnReader _Reader1, out ClassAttributeSelection _Item1) => ClassAttributeSelection.TryCreate(_Reader1, out _Item1));
			Knowledge.TryCreate(Reader, out this.knowledge);
			TryReadBoolean(Reader, this.subordinates, out this.subordinates);
			ContextSelection.TryCreate(Reader, out this.contextSelection);
			TryReadConstructExplicit<supplyContextsChoice>(Reader, 0, this.supplyContexts, out this.supplyContexts);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UnitOfReplication _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UnitOfReplication();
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
				this.area.Write(Writer);
				WriteSetOf(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, ClassAttributeSelection _Item1) => _Item1.Write(_Writer1));
				if (!(this.knowledge is null))
					this.knowledge.Write(Writer);
				if (this.subordinates.HasValue && !this.subordinates.Value.Equals(false))
					WriteBoolean(Writer, this.subordinates.Value);
				if (!(this.contextSelection is null))
					this.contextSelection.Write(Writer);
				if (!(this.supplyContexts is null))
					WriteConstructExplicit(Writer, 0, this.supplyContexts);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UnitOfReplication _Typed)) return false;
			if (this.GetType() == typeof(UnitOfReplication) && Object.GetType() != typeof(UnitOfReplication)) return Object.Equals(this);
			if (!AreEqual(this.area, _Typed.area)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			if (!AreEqual(this.knowledge, _Typed.knowledge)) return false;
			if (!AreEqual(this.subordinates, _Typed.subordinates)) return false;
			if (!AreEqual(this.contextSelection, _Typed.contextSelection)) return false;
			if (!AreEqual(this.supplyContexts, _Typed.supplyContexts)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.area);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.knowledge);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subordinates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextSelection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.supplyContexts);
			return _Result;
		}
	}

	public partial class AreaSpecification : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] contextPrefix;
		public SubtreeSpecification replicationArea;

		public static AreaSpecification Create(Asn1F.AsnReader Reader)
		{
			AreaSpecification _Result = new AreaSpecification();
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
			this.contextPrefix = ReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.replicationArea = SubtreeSpecification.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AreaSpecification _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AreaSpecification();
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
				WriteArray(Writer, this.contextPrefix, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				this.replicationArea.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AreaSpecification _Typed)) return false;
			if (this.GetType() == typeof(AreaSpecification) && Object.GetType() != typeof(AreaSpecification)) return Object.Equals(this);
			if (!AreEqual(this.contextPrefix, _Typed.contextPrefix)) return false;
			if (!AreEqual(this.replicationArea, _Typed.replicationArea)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextPrefix);
			_Result ^= _Result << 5 ^ CalcHashCode(this.replicationArea);
			return _Result;
		}
	}

	public partial class Knowledge : Asn1.Construct
	{
		public enum knowledgeTypeEnum
		{
			master = 0,
			shadow = 1,
			both = 2
		}

		public knowledgeTypeEnum knowledgeType;
		public bool? extendedKnowledge = false;

		public static Knowledge Create(Asn1F.AsnReader Reader)
		{
			Knowledge _Result = new Knowledge();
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
			this.knowledgeType = ReadEnumeration<knowledgeTypeEnum>(Reader);
			TryReadBoolean(Reader, this.extendedKnowledge, out this.extendedKnowledge);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Knowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Knowledge();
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
				WriteEnumeration(Writer, this.knowledgeType);
				if (this.extendedKnowledge.HasValue && !this.extendedKnowledge.Value.Equals(false))
					WriteBoolean(Writer, this.extendedKnowledge.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Knowledge _Typed)) return false;
			if (this.GetType() == typeof(Knowledge) && Object.GetType() != typeof(Knowledge)) return Object.Equals(this);
			if (!AreEqual(this.knowledgeType, _Typed.knowledgeType)) return false;
			if (!AreEqual(this.extendedKnowledge, _Typed.extendedKnowledge)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.knowledgeType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extendedKnowledge);
			return _Result;
		}
	}

	public partial class ClassAttributeSelection : Asn1.Construct
	{
		public Asn1.ObjectId @class;
		public ClassAttributes classAttributes = new ClassAttributes() { _choice = ClassAttributes._Options.allAttributes, allAttributes = null };

		public static ClassAttributeSelection Create(Asn1F.AsnReader Reader)
		{
			ClassAttributeSelection _Result = new ClassAttributeSelection();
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
			TryReadObjectId(Reader, this.@class, out this.@class);
			ClassAttributes.TryCreate(Reader, out this.classAttributes);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ClassAttributeSelection _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ClassAttributeSelection();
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
				if (!(this.@class is null))
					WriteObjectId(Writer, this.@class);
				if (!(this.classAttributes is null) && !AreEqual(this.classAttributes, new ClassAttributes() { _choice = ClassAttributes._Options.allAttributes, allAttributes = null }))
					this.classAttributes.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ClassAttributeSelection _Typed)) return false;
			if (this.GetType() == typeof(ClassAttributeSelection) && Object.GetType() != typeof(ClassAttributeSelection)) return Object.Equals(this);
			if (!AreEqual(this.@class, _Typed.@class)) return false;
			if (!AreEqual(this.classAttributes, _Typed.classAttributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@class);
			_Result ^= _Result << 5 ^ CalcHashCode(this.classAttributes);
			return _Result;
		}
	}

	public partial class ClassAttributes : Asn1.Construct
	{
		public enum _Options
		{
			allAttributes,
			include,
			exclude
		}

		public _Options _choice;
		public object allAttributes;
		public Asn1.ObjectId[] include;
		public Asn1.ObjectId[] exclude;

		public static ClassAttributes Create(Asn1F.AsnReader Reader)
		{
			ClassAttributes _Result = new ClassAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.allAttributes = ReadNull(Reader);
					this._choice = _Options.allAttributes;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.include = ReadArrayImplicit<Asn1.ObjectId>(Reader, 0, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
					this._choice = _Options.include;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.exclude = ReadArrayImplicit<Asn1.ObjectId>(Reader, 1, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
					this._choice = _Options.exclude;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ClassAttributes _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 160:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ClassAttributes();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.allAttributes:
					WriteNull(Writer);
					break;

				case _Options.include:
					if (!(this.include is null))
						WriteSetOfImplicit(Writer, 0, this.include, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
					break;

				case _Options.exclude:
					if (!(this.exclude is null))
						WriteSetOfImplicit(Writer, 1, this.exclude, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ClassAttributes _Typed)) return false;
			if (this.GetType() == typeof(ClassAttributes) && Object.GetType() != typeof(ClassAttributes)) return Object.Equals(this);
			if (!AreEqual(this.allAttributes, _Typed.allAttributes)) return false;
			if (!AreEqual(this.include, _Typed.include)) return false;
			if (!AreEqual(this.exclude, _Typed.exclude)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.allAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.include);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclude);
			return _Result;
		}
	}

	public partial class UpdateMode : Asn1.Construct
	{
		public enum _Options
		{
			supplierInitiated,
			consumerInitiated
		}

		public _Options _choice;
		public SupplierUpdateMode supplierInitiated;
		public SchedulingParameters consumerInitiated;

		public static UpdateMode Create(Asn1F.AsnReader Reader)
		{
			UpdateMode _Result = new UpdateMode();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.supplierInitiated = ReadConstructExplicit<SupplierUpdateMode>(Reader, 0);
					this._choice = _Options.supplierInitiated;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.consumerInitiated = ReadConstructImplicit<SchedulingParameters>(Reader, 1);
					this._choice = _Options.consumerInitiated;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateMode _Result)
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

			_Result = new UpdateMode();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.supplierInitiated:
					if (!(this.supplierInitiated is null))
						WriteConstructExplicit(Writer, 0, this.supplierInitiated);
					break;

				case _Options.consumerInitiated:
					if (!(this.consumerInitiated is null))
						WriteConstructImplicit(Writer, 1, this.consumerInitiated);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateMode _Typed)) return false;
			if (this.GetType() == typeof(UpdateMode) && Object.GetType() != typeof(UpdateMode)) return Object.Equals(this);
			if (!AreEqual(this.supplierInitiated, _Typed.supplierInitiated)) return false;
			if (!AreEqual(this.consumerInitiated, _Typed.consumerInitiated)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.supplierInitiated);
			_Result ^= _Result << 5 ^ CalcHashCode(this.consumerInitiated);
			return _Result;
		}
	}

	public partial class SupplierUpdateMode : Asn1.Construct
	{
		public enum _Options
		{
			onChange,
			scheduled
		}

		public _Options _choice;
		public bool? onChange;
		public SchedulingParameters scheduled;

		public static SupplierUpdateMode Create(Asn1F.AsnReader Reader)
		{
			SupplierUpdateMode _Result = new SupplierUpdateMode();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 1: // Boolean
					this.onChange = ReadBoolean(Reader);
					this._choice = _Options.onChange;
					break;

				case 48: // SequenceOf, constructed
					this.scheduled = SchedulingParameters.Create(Reader);
					this._choice = _Options.scheduled;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SupplierUpdateMode _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 1:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SupplierUpdateMode();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.onChange:
					if (this.onChange.HasValue)
						WriteBoolean(Writer, this.onChange.Value);
					break;

				case _Options.scheduled:
					if (!(this.scheduled is null))
						this.scheduled.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SupplierUpdateMode _Typed)) return false;
			if (this.GetType() == typeof(SupplierUpdateMode) && Object.GetType() != typeof(SupplierUpdateMode)) return Object.Equals(this);
			if (!AreEqual(this.onChange, _Typed.onChange)) return false;
			if (!AreEqual(this.scheduled, _Typed.scheduled)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.onChange);
			_Result ^= _Result << 5 ^ CalcHashCode(this.scheduled);
			return _Result;
		}
	}

	public partial class SchedulingParameters : Asn1.Construct
	{
		public PeriodicStrategy periodic;
		public bool? othertimes = false;

		public static SchedulingParameters Create(Asn1F.AsnReader Reader)
		{
			SchedulingParameters _Result = new SchedulingParameters();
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
			PeriodicStrategy.TryCreate(Reader, out this.periodic);
			TryReadBoolean(Reader, this.othertimes, out this.othertimes);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SchedulingParameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SchedulingParameters();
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
				if (!(this.periodic is null))
					this.periodic.Write(Writer);
				if (this.othertimes.HasValue && !this.othertimes.Value.Equals(false))
					WriteBoolean(Writer, this.othertimes.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SchedulingParameters _Typed)) return false;
			if (this.GetType() == typeof(SchedulingParameters) && Object.GetType() != typeof(SchedulingParameters)) return Object.Equals(this);
			if (!AreEqual(this.periodic, _Typed.periodic)) return false;
			if (!AreEqual(this.othertimes, _Typed.othertimes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.periodic);
			_Result ^= _Result << 5 ^ CalcHashCode(this.othertimes);
			return _Result;
		}
	}

	public partial class PeriodicStrategy : Asn1.Construct
	{
		public System.DateTimeOffset? beginTime;
		public System.Numerics.BigInteger windowSize;
		public System.Numerics.BigInteger updateInterval;

		public static PeriodicStrategy Create(Asn1F.AsnReader Reader)
		{
			PeriodicStrategy _Result = new PeriodicStrategy();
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
			TryReadGeneralizedTime(Reader, this.beginTime, out this.beginTime);
			this.windowSize = ReadInteger(Reader);
			this.updateInterval = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PeriodicStrategy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PeriodicStrategy();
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
				if (this.beginTime.HasValue)
					WriteGeneralizedTime(Writer, this.beginTime.Value);
				WriteInteger(Writer, this.windowSize);
				WriteInteger(Writer, this.updateInterval);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PeriodicStrategy _Typed)) return false;
			if (this.GetType() == typeof(PeriodicStrategy) && Object.GetType() != typeof(PeriodicStrategy)) return Object.Equals(this);
			if (!AreEqual(this.beginTime, _Typed.beginTime)) return false;
			if (!AreEqual(this.windowSize, _Typed.windowSize)) return false;
			if (!AreEqual(this.updateInterval, _Typed.updateInterval)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.beginTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.windowSize);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updateInterval);
			return _Result;
		}
	}

	public partial class coordinateShadowUpdate : OPERATION
	{
		public coordinateShadowUpdate()
		{
			this.ArgumentType = new CoordinateShadowUpdateArgument();
			this.ResultType = new CoordinateShadowUpdateResult();
			this.Errors = new ERROR[] { new shadowError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_coordinateShadowUpdate;
		}

		public new static coordinateShadowUpdate Create(Asn1F.AsnReader Reader)
		{
			coordinateShadowUpdate _Result = new coordinateShadowUpdate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out coordinateShadowUpdate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new coordinateShadowUpdate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CoordinateShadowUpdateArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public CoordinateShadowUpdateArgumentData toBeSigned;
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
			public byte[] signature;

			public static signedSeq Create(Asn1F.AsnReader Reader)
			{
				signedSeq _Result = new signedSeq();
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
				this.toBeSigned = CoordinateShadowUpdateArgumentData.Create(Reader);
				this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
				this.signature = ReadBitString(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new signedSeq();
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
				if (!(Object is signedSeq _Typed)) return false;
				if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
		}

		public enum _Options
		{
			unsigned,
			signed
		}

		public _Options _choice;
		public CoordinateShadowUpdateArgumentData unsigned;
		public signedSeq signed;

		public static CoordinateShadowUpdateArgument Create(Asn1F.AsnReader Reader)
		{
			CoordinateShadowUpdateArgument _Result = new CoordinateShadowUpdateArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.unsigned = CoordinateShadowUpdateArgumentData.Create(Reader);
					this._choice = _Options.unsigned;
					break;

				case 48: // SequenceOf, constructed
					this.signed = signedSeq.Create(Reader);
					this._choice = _Options.signed;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CoordinateShadowUpdateArgument _Result)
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

			_Result = new CoordinateShadowUpdateArgument();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.unsigned:
					if (!(this.unsigned is null))
						this.unsigned.Write(Writer);
					break;

				case _Options.signed:
					if (!(this.signed is null))
						this.signed.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CoordinateShadowUpdateArgument _Typed)) return false;
			if (this.GetType() == typeof(CoordinateShadowUpdateArgument) && Object.GetType() != typeof(CoordinateShadowUpdateArgument)) return Object.Equals(this);
			if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
			if (!AreEqual(this.signed, _Typed.signed)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
			return _Result;
		}
	}

	public partial class CoordinateShadowUpdateArgumentData : Asn1.Construct
	{
		public partial class updateStrategyChoice : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum standardEnum
			{
				noChanges = 0,
				incremental = 1,
				total = 2
			}

			public enum _Options
			{
				standard,
				other
			}

			public _Options _choice;
			public standardEnum? standard;
			public EXTERNAL other;

			public static updateStrategyChoice Create(Asn1F.AsnReader Reader)
			{
				updateStrategyChoice _Result = new updateStrategyChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 10: // Enumerated
						this.standard = ReadEnumeration<standardEnum>(Reader);
						this._choice = _Options.standard;
						break;

					case 40: // InstanceOf, constructed
						this.other = EXTERNAL.Create(Reader);
						this._choice = _Options.other;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out updateStrategyChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 10:
					case 40:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new updateStrategyChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.standard:
						if (this.standard.HasValue)
							WriteEnumeration(Writer, this.standard.Value);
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
				if (!(Object is updateStrategyChoice _Typed)) return false;
				if (this.GetType() == typeof(updateStrategyChoice) && Object.GetType() != typeof(updateStrategyChoice)) return Object.Equals(this);
				if (!AreEqual(this.standard, _Typed.standard)) return false;
				if (!AreEqual(this.other, _Typed.other)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.standard);
				_Result ^= _Result << 5 ^ CalcHashCode(this.other);
				return _Result;
			}
		}

		public OperationalBindingID agreementID;
		public System.DateTimeOffset? lastUpdate;
		public updateStrategyChoice updateStrategy;
		public SecurityParameters securityParameters;

		public static CoordinateShadowUpdateArgumentData Create(Asn1F.AsnReader Reader)
		{
			CoordinateShadowUpdateArgumentData _Result = new CoordinateShadowUpdateArgumentData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.agreementID = OperationalBindingID.Create(Reader);
			TryReadGeneralizedTime(Reader, this.lastUpdate, out this.lastUpdate);
			this.updateStrategy = updateStrategyChoice.Create(Reader);
			SecurityParameters.TryCreate(Reader, out this.securityParameters);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CoordinateShadowUpdateArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new CoordinateShadowUpdateArgumentData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.agreementID.Write(Writer);
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTime(Writer, this.lastUpdate.Value);
				this.updateStrategy.Write(Writer);
				if (!(this.securityParameters is null))
					this.securityParameters.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CoordinateShadowUpdateArgumentData _Typed)) return false;
			if (this.GetType() == typeof(CoordinateShadowUpdateArgumentData) && Object.GetType() != typeof(CoordinateShadowUpdateArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.updateStrategy, _Typed.updateStrategy)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updateStrategy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			return _Result;
		}
	}

	public partial class CoordinateShadowUpdateResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public CoordinateShadowUpdateResultData toBeSigned;
				public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
				public byte[] signature;

				public static signedSeq Create(Asn1F.AsnReader Reader)
				{
					signedSeq _Result = new signedSeq();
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
					this.toBeSigned = CoordinateShadowUpdateResultData.Create(Reader);
					this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
					this.signature = ReadBitString(Reader);
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new signedSeq();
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
					if (!(Object is signedSeq _Typed)) return false;
					if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
			}

			public enum _Options
			{
				unsigned,
				signed
			}

			public _Options _choice;
			public CoordinateShadowUpdateResultData unsigned;
			public signedSeq signed;

			public static informationChoice Create(Asn1F.AsnReader Reader)
			{
				informationChoice _Result = new informationChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.unsigned = CoordinateShadowUpdateResultData.Create(Reader);
						this._choice = _Options.unsigned;
						break;

					case 48: // SequenceOf, constructed
						this.signed = signedSeq.Create(Reader);
						this._choice = _Options.signed;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out informationChoice _Result)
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

				_Result = new informationChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.unsigned:
						if (!(this.unsigned is null))
							this.unsigned.Write(Writer);
						break;

					case _Options.signed:
						if (!(this.signed is null))
							this.signed.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is informationChoice _Typed)) return false;
				if (this.GetType() == typeof(informationChoice) && Object.GetType() != typeof(informationChoice)) return Object.Equals(this);
				if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
				if (!AreEqual(this.signed, _Typed.signed)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
				_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
				return _Result;
			}
		}

		public enum _Options
		{
			@null,
			information
		}

		public _Options _choice;
		public object @null;
		public informationChoice information;

		public static CoordinateShadowUpdateResult Create(Asn1F.AsnReader Reader)
		{
			CoordinateShadowUpdateResult _Result = new CoordinateShadowUpdateResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.@null = ReadNull(Reader);
					this._choice = _Options.@null;
					break;

				case 48: // SequenceOf, constructed
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.information = informationChoice.Create(Reader);
					this._choice = _Options.information;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CoordinateShadowUpdateResult _Result)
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
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new CoordinateShadowUpdateResult();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.@null:
					WriteNull(Writer);
					break;

				case _Options.information:
					if (!(this.information is null))
						this.information.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CoordinateShadowUpdateResult _Typed)) return false;
			if (this.GetType() == typeof(CoordinateShadowUpdateResult) && Object.GetType() != typeof(CoordinateShadowUpdateResult)) return Object.Equals(this);
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}
	}

	public partial class CoordinateShadowUpdateResultData : Asn1.Construct
	{
		public OperationalBindingID agreementID;
		public System.DateTimeOffset? lastUpdate;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static CoordinateShadowUpdateResultData Create(Asn1F.AsnReader Reader)
		{
			CoordinateShadowUpdateResultData _Result = new CoordinateShadowUpdateResultData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.agreementID = OperationalBindingID.Create(Reader);
			TryReadGeneralizedTime(Reader, this.lastUpdate, out this.lastUpdate);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CoordinateShadowUpdateResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new CoordinateShadowUpdateResultData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.agreementID.Write(Writer);
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTime(Writer, this.lastUpdate.Value);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CoordinateShadowUpdateResultData _Typed)) return false;
			if (this.GetType() == typeof(CoordinateShadowUpdateResultData) && Object.GetType() != typeof(CoordinateShadowUpdateResultData)) return Object.Equals(this);
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class requestShadowUpdate : OPERATION
	{
		public requestShadowUpdate()
		{
			this.ArgumentType = new RequestShadowUpdateArgument();
			this.ResultType = new RequestShadowUpdateResult();
			this.Errors = new ERROR[] { new shadowError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_requestShadowUpdate;
		}

		public new static requestShadowUpdate Create(Asn1F.AsnReader Reader)
		{
			requestShadowUpdate _Result = new requestShadowUpdate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out requestShadowUpdate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new requestShadowUpdate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RequestShadowUpdateArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public RequestShadowUpdateArgumentData toBeSigned;
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
			public byte[] signature;

			public static signedSeq Create(Asn1F.AsnReader Reader)
			{
				signedSeq _Result = new signedSeq();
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
				this.toBeSigned = RequestShadowUpdateArgumentData.Create(Reader);
				this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
				this.signature = ReadBitString(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new signedSeq();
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
				if (!(Object is signedSeq _Typed)) return false;
				if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
		}

		public enum _Options
		{
			unsigned,
			signed
		}

		public _Options _choice;
		public RequestShadowUpdateArgumentData unsigned;
		public signedSeq signed;

		public static RequestShadowUpdateArgument Create(Asn1F.AsnReader Reader)
		{
			RequestShadowUpdateArgument _Result = new RequestShadowUpdateArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.unsigned = RequestShadowUpdateArgumentData.Create(Reader);
					this._choice = _Options.unsigned;
					break;

				case 48: // SequenceOf, constructed
					this.signed = signedSeq.Create(Reader);
					this._choice = _Options.signed;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RequestShadowUpdateArgument _Result)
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

			_Result = new RequestShadowUpdateArgument();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.unsigned:
					if (!(this.unsigned is null))
						this.unsigned.Write(Writer);
					break;

				case _Options.signed:
					if (!(this.signed is null))
						this.signed.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RequestShadowUpdateArgument _Typed)) return false;
			if (this.GetType() == typeof(RequestShadowUpdateArgument) && Object.GetType() != typeof(RequestShadowUpdateArgument)) return Object.Equals(this);
			if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
			if (!AreEqual(this.signed, _Typed.signed)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
			return _Result;
		}
	}

	public partial class RequestShadowUpdateArgumentData : Asn1.Construct
	{
		public partial class requestedStrategyChoice : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum standardEnum
			{
				incremental = 1,
				total = 2
			}

			public enum _Options
			{
				standard,
				other
			}

			public _Options _choice;
			public standardEnum? standard;
			public EXTERNAL other;

			public static requestedStrategyChoice Create(Asn1F.AsnReader Reader)
			{
				requestedStrategyChoice _Result = new requestedStrategyChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 10: // Enumerated
						this.standard = ReadEnumeration<standardEnum>(Reader);
						this._choice = _Options.standard;
						break;

					case 40: // InstanceOf, constructed
						this.other = EXTERNAL.Create(Reader);
						this._choice = _Options.other;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out requestedStrategyChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 10:
					case 40:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new requestedStrategyChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.standard:
						if (this.standard.HasValue)
							WriteEnumeration(Writer, this.standard.Value);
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
				if (!(Object is requestedStrategyChoice _Typed)) return false;
				if (this.GetType() == typeof(requestedStrategyChoice) && Object.GetType() != typeof(requestedStrategyChoice)) return Object.Equals(this);
				if (!AreEqual(this.standard, _Typed.standard)) return false;
				if (!AreEqual(this.other, _Typed.other)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.standard);
				_Result ^= _Result << 5 ^ CalcHashCode(this.other);
				return _Result;
			}
		}

		public OperationalBindingID agreementID;
		public System.DateTimeOffset? lastUpdate;
		public requestedStrategyChoice requestedStrategy;
		public SecurityParameters securityParameters;

		public static RequestShadowUpdateArgumentData Create(Asn1F.AsnReader Reader)
		{
			RequestShadowUpdateArgumentData _Result = new RequestShadowUpdateArgumentData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.agreementID = OperationalBindingID.Create(Reader);
			TryReadGeneralizedTime(Reader, this.lastUpdate, out this.lastUpdate);
			this.requestedStrategy = requestedStrategyChoice.Create(Reader);
			SecurityParameters.TryCreate(Reader, out this.securityParameters);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RequestShadowUpdateArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new RequestShadowUpdateArgumentData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.agreementID.Write(Writer);
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTime(Writer, this.lastUpdate.Value);
				this.requestedStrategy.Write(Writer);
				if (!(this.securityParameters is null))
					this.securityParameters.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RequestShadowUpdateArgumentData _Typed)) return false;
			if (this.GetType() == typeof(RequestShadowUpdateArgumentData) && Object.GetType() != typeof(RequestShadowUpdateArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.requestedStrategy, _Typed.requestedStrategy)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestedStrategy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			return _Result;
		}
	}

	public partial class RequestShadowUpdateResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public RequestShadowUpdateResultData toBeSigned;
				public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
				public byte[] signature;

				public static signedSeq Create(Asn1F.AsnReader Reader)
				{
					signedSeq _Result = new signedSeq();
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
					this.toBeSigned = RequestShadowUpdateResultData.Create(Reader);
					this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
					this.signature = ReadBitString(Reader);
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new signedSeq();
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
					if (!(Object is signedSeq _Typed)) return false;
					if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
			}

			public enum _Options
			{
				unsigned,
				signed
			}

			public _Options _choice;
			public RequestShadowUpdateResultData unsigned;
			public signedSeq signed;

			public static informationChoice Create(Asn1F.AsnReader Reader)
			{
				informationChoice _Result = new informationChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.unsigned = RequestShadowUpdateResultData.Create(Reader);
						this._choice = _Options.unsigned;
						break;

					case 48: // SequenceOf, constructed
						this.signed = signedSeq.Create(Reader);
						this._choice = _Options.signed;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out informationChoice _Result)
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

				_Result = new informationChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.unsigned:
						if (!(this.unsigned is null))
							this.unsigned.Write(Writer);
						break;

					case _Options.signed:
						if (!(this.signed is null))
							this.signed.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is informationChoice _Typed)) return false;
				if (this.GetType() == typeof(informationChoice) && Object.GetType() != typeof(informationChoice)) return Object.Equals(this);
				if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
				if (!AreEqual(this.signed, _Typed.signed)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
				_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
				return _Result;
			}
		}

		public enum _Options
		{
			@null,
			information
		}

		public _Options _choice;
		public object @null;
		public informationChoice information;

		public static RequestShadowUpdateResult Create(Asn1F.AsnReader Reader)
		{
			RequestShadowUpdateResult _Result = new RequestShadowUpdateResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.@null = ReadNull(Reader);
					this._choice = _Options.@null;
					break;

				case 48: // SequenceOf, constructed
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.information = informationChoice.Create(Reader);
					this._choice = _Options.information;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RequestShadowUpdateResult _Result)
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
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new RequestShadowUpdateResult();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.@null:
					WriteNull(Writer);
					break;

				case _Options.information:
					if (!(this.information is null))
						this.information.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RequestShadowUpdateResult _Typed)) return false;
			if (this.GetType() == typeof(RequestShadowUpdateResult) && Object.GetType() != typeof(RequestShadowUpdateResult)) return Object.Equals(this);
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}
	}

	public partial class RequestShadowUpdateResultData : Asn1.Construct
	{
		public OperationalBindingID agreementID;
		public System.DateTimeOffset? lastUpdate;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static RequestShadowUpdateResultData Create(Asn1F.AsnReader Reader)
		{
			RequestShadowUpdateResultData _Result = new RequestShadowUpdateResultData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.agreementID = OperationalBindingID.Create(Reader);
			TryReadGeneralizedTime(Reader, this.lastUpdate, out this.lastUpdate);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize2)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RequestShadowUpdateResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new RequestShadowUpdateResultData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.agreementID.Write(Writer);
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTime(Writer, this.lastUpdate.Value);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize2)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RequestShadowUpdateResultData _Typed)) return false;
			if (this.GetType() == typeof(RequestShadowUpdateResultData) && Object.GetType() != typeof(RequestShadowUpdateResultData)) return Object.Equals(this);
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class updateShadow : OPERATION
	{
		public updateShadow()
		{
			this.ArgumentType = new UpdateShadowArgument();
			this.ResultType = new UpdateShadowResult();
			this.Errors = new ERROR[] { new shadowError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_updateShadow;
		}

		public new static updateShadow Create(Asn1F.AsnReader Reader)
		{
			updateShadow _Result = new updateShadow();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out updateShadow _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new updateShadow();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UpdateShadowArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public UpdateShadowArgumentData toBeSigned;
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
			public byte[] signature;

			public static signedSeq Create(Asn1F.AsnReader Reader)
			{
				signedSeq _Result = new signedSeq();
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
				this.toBeSigned = UpdateShadowArgumentData.Create(Reader);
				this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
				this.signature = ReadBitString(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new signedSeq();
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
				if (!(Object is signedSeq _Typed)) return false;
				if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
		}

		public enum _Options
		{
			unsigned,
			signed
		}

		public _Options _choice;
		public UpdateShadowArgumentData unsigned;
		public signedSeq signed;

		public static UpdateShadowArgument Create(Asn1F.AsnReader Reader)
		{
			UpdateShadowArgument _Result = new UpdateShadowArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.unsigned = UpdateShadowArgumentData.Create(Reader);
					this._choice = _Options.unsigned;
					break;

				case 48: // SequenceOf, constructed
					this.signed = signedSeq.Create(Reader);
					this._choice = _Options.signed;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateShadowArgument _Result)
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

			_Result = new UpdateShadowArgument();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.unsigned:
					if (!(this.unsigned is null))
						this.unsigned.Write(Writer);
					break;

				case _Options.signed:
					if (!(this.signed is null))
						this.signed.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateShadowArgument _Typed)) return false;
			if (this.GetType() == typeof(UpdateShadowArgument) && Object.GetType() != typeof(UpdateShadowArgument)) return Object.Equals(this);
			if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
			if (!AreEqual(this.signed, _Typed.signed)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
			return _Result;
		}
	}

	public partial class UpdateShadowArgumentData : Asn1.Construct
	{
		public OperationalBindingID agreementID;
		public System.DateTimeOffset updateTime;
		public UpdateWindow updateWindow;
		public RefreshInformation updatedInfo;
		public SecurityParameters securityParameters;

		public static UpdateShadowArgumentData Create(Asn1F.AsnReader Reader)
		{
			UpdateShadowArgumentData _Result = new UpdateShadowArgumentData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.agreementID = OperationalBindingID.Create(Reader);
			this.updateTime = ReadGeneralizedTime(Reader);
			UpdateWindow.TryCreate(Reader, out this.updateWindow);
			this.updatedInfo = RefreshInformation.Create(Reader);
			SecurityParameters.TryCreate(Reader, out this.securityParameters);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateShadowArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new UpdateShadowArgumentData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.agreementID.Write(Writer);
				WriteGeneralizedTime(Writer, this.updateTime);
				if (!(this.updateWindow is null))
					this.updateWindow.Write(Writer);
				this.updatedInfo.Write(Writer);
				if (!(this.securityParameters is null))
					this.securityParameters.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateShadowArgumentData _Typed)) return false;
			if (this.GetType() == typeof(UpdateShadowArgumentData) && Object.GetType() != typeof(UpdateShadowArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.updateTime, _Typed.updateTime)) return false;
			if (!AreEqual(this.updateWindow, _Typed.updateWindow)) return false;
			if (!AreEqual(this.updatedInfo, _Typed.updatedInfo)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updateTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updateWindow);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updatedInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			return _Result;
		}
	}

	public partial class UpdateShadowResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public UpdateShadowResultData toBeSigned;
				public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
				public byte[] signature;

				public static signedSeq Create(Asn1F.AsnReader Reader)
				{
					signedSeq _Result = new signedSeq();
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
					this.toBeSigned = UpdateShadowResultData.Create(Reader);
					this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
					this.signature = ReadBitString(Reader);
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new signedSeq();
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
					if (!(Object is signedSeq _Typed)) return false;
					if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
			}

			public enum _Options
			{
				unsigned,
				signed
			}

			public _Options _choice;
			public UpdateShadowResultData unsigned;
			public signedSeq signed;

			public static informationChoice Create(Asn1F.AsnReader Reader)
			{
				informationChoice _Result = new informationChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.unsigned = UpdateShadowResultData.Create(Reader);
						this._choice = _Options.unsigned;
						break;

					case 48: // SequenceOf, constructed
						this.signed = signedSeq.Create(Reader);
						this._choice = _Options.signed;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out informationChoice _Result)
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

				_Result = new informationChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.unsigned:
						if (!(this.unsigned is null))
							this.unsigned.Write(Writer);
						break;

					case _Options.signed:
						if (!(this.signed is null))
							this.signed.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is informationChoice _Typed)) return false;
				if (this.GetType() == typeof(informationChoice) && Object.GetType() != typeof(informationChoice)) return Object.Equals(this);
				if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
				if (!AreEqual(this.signed, _Typed.signed)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
				_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
				return _Result;
			}
		}

		public enum _Options
		{
			@null,
			information
		}

		public _Options _choice;
		public object @null;
		public informationChoice information;

		public static UpdateShadowResult Create(Asn1F.AsnReader Reader)
		{
			UpdateShadowResult _Result = new UpdateShadowResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.@null = ReadNull(Reader);
					this._choice = _Options.@null;
					break;

				case 48: // SequenceOf, constructed
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.information = informationChoice.Create(Reader);
					this._choice = _Options.information;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateShadowResult _Result)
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
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new UpdateShadowResult();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.@null:
					WriteNull(Writer);
					break;

				case _Options.information:
					if (!(this.information is null))
						this.information.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateShadowResult _Typed)) return false;
			if (this.GetType() == typeof(UpdateShadowResult) && Object.GetType() != typeof(UpdateShadowResult)) return Object.Equals(this);
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			return _Result;
		}
	}

	public partial class UpdateShadowResultData : Asn1.Construct
	{
		public OperationalBindingID agreementID;
		public System.DateTimeOffset? lastUpdate;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static UpdateShadowResultData Create(Asn1F.AsnReader Reader)
		{
			UpdateShadowResultData _Result = new UpdateShadowResultData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.agreementID = OperationalBindingID.Create(Reader);
			TryReadGeneralizedTime(Reader, this.lastUpdate, out this.lastUpdate);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize3)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateShadowResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new UpdateShadowResultData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				this.agreementID.Write(Writer);
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTime(Writer, this.lastUpdate.Value);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize3)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateShadowResultData _Typed)) return false;
			if (this.GetType() == typeof(UpdateShadowResultData) && Object.GetType() != typeof(UpdateShadowResultData)) return Object.Equals(this);
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class UpdateWindow : Asn1.Construct
	{
		public System.DateTimeOffset start;
		public System.DateTimeOffset stop;

		public static UpdateWindow Create(Asn1F.AsnReader Reader)
		{
			UpdateWindow _Result = new UpdateWindow();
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
			this.start = ReadGeneralizedTime(Reader);
			this.stop = ReadGeneralizedTime(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateWindow _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new UpdateWindow();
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
				WriteGeneralizedTime(Writer, this.start);
				WriteGeneralizedTime(Writer, this.stop);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateWindow _Typed)) return false;
			if (this.GetType() == typeof(UpdateWindow) && Object.GetType() != typeof(UpdateWindow)) return Object.Equals(this);
			if (!AreEqual(this.start, _Typed.start)) return false;
			if (!AreEqual(this.stop, _Typed.stop)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.start);
			_Result ^= _Result << 5 ^ CalcHashCode(this.stop);
			return _Result;
		}
	}

	public partial class RefreshInformation : Asn1.Construct
	{
		public enum _Options
		{
			noRefresh,
			total,
			incremental,
			otherStrategy
		}

		public _Options _choice;
		public object noRefresh;
		public TotalRefresh total;
		public IncrementalStepRefresh[] incremental;
		public EXTERNAL otherStrategy;

		public static RefreshInformation Create(Asn1F.AsnReader Reader)
		{
			RefreshInformation _Result = new RefreshInformation();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 5: // Null
					this.noRefresh = ReadNull(Reader);
					this._choice = _Options.noRefresh;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.total = ReadConstructImplicit<TotalRefresh>(Reader, 0);
					this._choice = _Options.total;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.incremental = ReadArrayImplicit<IncrementalStepRefresh>(Reader, 1, (Asn1F.AsnReader _Reader1, out IncrementalStepRefresh _Item1) => IncrementalStepRefresh.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.incremental;
					break;

				case 40: // InstanceOf, constructed
					this.otherStrategy = EXTERNAL.Create(Reader);
					this._choice = _Options.otherStrategy;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RefreshInformation _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 40:
				case 160:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new RefreshInformation();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.noRefresh:
					WriteNull(Writer);
					break;

				case _Options.total:
					if (!(this.total is null))
						WriteConstructImplicit(Writer, 0, this.total);
					break;

				case _Options.incremental:
					if (!(this.incremental is null))
						WriteArrayImplicit(Writer, 1, this.incremental, (Asn1F.AsnWriter _Writer1, IncrementalStepRefresh _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.otherStrategy:
					if (!(this.otherStrategy is null))
						this.otherStrategy.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RefreshInformation _Typed)) return false;
			if (this.GetType() == typeof(RefreshInformation) && Object.GetType() != typeof(RefreshInformation)) return Object.Equals(this);
			if (!AreEqual(this.noRefresh, _Typed.noRefresh)) return false;
			if (!AreEqual(this.total, _Typed.total)) return false;
			if (!AreEqual(this.incremental, _Typed.incremental)) return false;
			if (!AreEqual(this.otherStrategy, _Typed.otherStrategy)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.noRefresh);
			_Result ^= _Result << 5 ^ CalcHashCode(this.total);
			_Result ^= _Result << 5 ^ CalcHashCode(this.incremental);
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherStrategy);
			return _Result;
		}
	}

	public partial class TotalRefresh : Asn1.Construct
	{
		public SDSEContent sDSE;
		public Subtree[] subtree;

		public static TotalRefresh Create(Asn1F.AsnReader Reader)
		{
			TotalRefresh _Result = new TotalRefresh();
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
			SDSEContent.TryCreate(Reader, out this.sDSE);
			TryReadSetOf<Subtree>(Reader, (Asn1F.AsnReader _Reader1, out Subtree _Item1) => Subtree.TryCreate(_Reader1, out _Item1), this.subtree, out this.subtree);
			if (!(this.subtree is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subtree, _DefinedValues.subtreeSize2)))
					throw new Asn1F.AsnContentException("subtree out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TotalRefresh _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TotalRefresh();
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
				if (!(this.sDSE is null))
					this.sDSE.Write(Writer);
				if (!(this.subtree is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subtree, _DefinedValues.subtreeSize2)))
						throw new Asn1F.AsnContentException("subtree out of bounds.");
				}
				if (!(this.subtree is null))
					WriteSetOf(Writer, this.subtree, (Asn1F.AsnWriter _Writer1, Subtree _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TotalRefresh _Typed)) return false;
			if (this.GetType() == typeof(TotalRefresh) && Object.GetType() != typeof(TotalRefresh)) return Object.Equals(this);
			if (!AreEqual(this.sDSE, _Typed.sDSE)) return false;
			if (!AreEqual(this.subtree, _Typed.subtree)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.sDSE);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subtree);
			return _Result;
		}
	}

	public partial class SDSEContent : Asn1.Construct
	{
		public DSEType sDSEType;
		public bool? subComplete = false;
		public bool? attComplete;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] attributes;
		public Asn1.ObjectId[] attValIncomplete = new Asn1.ObjectId[] { };

		public static SDSEContent Create(Asn1F.AsnReader Reader)
		{
			SDSEContent _Result = new SDSEContent();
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
			this.sDSEType = ReadEnumeration<DSEType>(Reader);
			TryReadBooleanImplicit(Reader, 0, this.subComplete, out this.subComplete);
			TryReadBooleanImplicit(Reader, 1, this.attComplete, out this.attComplete);
			this.attributes = ReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
			TryReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.attValIncomplete, out this.attValIncomplete);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SDSEContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SDSEContent();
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
				WriteBitString(Writer, this.sDSEType);
				if (this.subComplete.HasValue && !this.subComplete.Value.Equals(false))
					WriteBooleanImplicit(Writer, 0, this.subComplete.Value);
				if (this.attComplete.HasValue)
					WriteBooleanImplicit(Writer, 1, this.attComplete.Value);
				WriteSetOf(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.attValIncomplete is null) && !AreEqual(this.attValIncomplete, new Asn1.ObjectId[] { }))
					WriteSetOf(Writer, this.attValIncomplete, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SDSEContent _Typed)) return false;
			if (this.GetType() == typeof(SDSEContent) && Object.GetType() != typeof(SDSEContent)) return Object.Equals(this);
			if (!AreEqual(this.sDSEType, _Typed.sDSEType)) return false;
			if (!AreEqual(this.subComplete, _Typed.subComplete)) return false;
			if (!AreEqual(this.attComplete, _Typed.attComplete)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			if (!AreEqual(this.attValIncomplete, _Typed.attValIncomplete)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.sDSEType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subComplete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attComplete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attValIncomplete);
			return _Result;
		}
	}

	public partial class Subtree : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] rdn;
		public SDSEContent sDSE;
		public Subtree[] subtree;

		public static Subtree Create(Asn1F.AsnReader Reader)
		{
			Subtree _Result = new Subtree();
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
			this.rdn = ReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
				throw new Asn1F.AsnContentException("rdn out of bounds.");
			SDSEContent.TryCreate(Reader, out this.sDSE);
			TryReadSetOf<Subtree>(Reader, (Asn1F.AsnReader _Reader1, out Subtree _Item1) => Subtree.TryCreate(_Reader1, out _Item1), this.subtree, out this.subtree);
			if (!(this.subtree is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subtree, _DefinedValues.subtreeSize)))
					throw new Asn1F.AsnContentException("subtree out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Subtree _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Subtree();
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
				if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
					throw new Asn1F.AsnContentException("rdn out of bounds.");
				WriteSetOf(Writer, this.rdn, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (!(this.sDSE is null))
					this.sDSE.Write(Writer);
				if (!(this.subtree is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subtree, _DefinedValues.subtreeSize)))
						throw new Asn1F.AsnContentException("subtree out of bounds.");
				}
				if (!(this.subtree is null))
					WriteSetOf(Writer, this.subtree, (Asn1F.AsnWriter _Writer1, Subtree _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Subtree _Typed)) return false;
			if (this.GetType() == typeof(Subtree) && Object.GetType() != typeof(Subtree)) return Object.Equals(this);
			if (!AreEqual(this.rdn, _Typed.rdn)) return false;
			if (!AreEqual(this.sDSE, _Typed.sDSE)) return false;
			if (!AreEqual(this.subtree, _Typed.subtree)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sDSE);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subtree);
			return _Result;
		}
	}

	public partial class IncrementalStepRefresh : Asn1.Construct
	{
		public partial class sDSEChangesChoice : Asn1.Construct
		{
			public enum _Options
			{
				@add,
				@remove,
				modify
			}

			public _Options _choice;
			public SDSEContent @add;
			public object @remove;
			public ContentChange modify;

			public static sDSEChangesChoice Create(Asn1F.AsnReader Reader)
			{
				sDSEChangesChoice _Result = new sDSEChangesChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.@add = ReadConstructImplicit<SDSEContent>(Reader, 0);
						this._choice = _Options.@add;
						break;

					case 5: // Null
						this.@remove = ReadNull(Reader);
						this._choice = _Options.@remove;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.modify = ReadConstructImplicit<ContentChange>(Reader, 1);
						this._choice = _Options.modify;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out sDSEChangesChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 5:
					case 160:
					case 161:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new sDSEChangesChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.@add:
						if (!(this.@add is null))
							WriteConstructImplicit(Writer, 0, this.@add);
						break;

					case _Options.@remove:
						WriteNull(Writer);
						break;

					case _Options.modify:
						if (!(this.modify is null))
							WriteConstructImplicit(Writer, 1, this.modify);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is sDSEChangesChoice _Typed)) return false;
				if (this.GetType() == typeof(sDSEChangesChoice) && Object.GetType() != typeof(sDSEChangesChoice)) return Object.Equals(this);
				if (!AreEqual(this.@add, _Typed.@add)) return false;
				if (!AreEqual(this.@remove, _Typed.@remove)) return false;
				if (!AreEqual(this.modify, _Typed.modify)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.@add);
				_Result ^= _Result << 5 ^ CalcHashCode(this.@remove);
				_Result ^= _Result << 5 ^ CalcHashCode(this.modify);
				return _Result;
			}
		}

		public sDSEChangesChoice sDSEChanges;
		public SubordinateChanges[] subordinateUpdates;

		public static IncrementalStepRefresh Create(Asn1F.AsnReader Reader)
		{
			IncrementalStepRefresh _Result = new IncrementalStepRefresh();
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
			sDSEChangesChoice.TryCreate(Reader, out this.sDSEChanges);
			TryReadSequenceOf<SubordinateChanges>(Reader, (Asn1F.AsnReader _Reader1, out SubordinateChanges _Item1) => SubordinateChanges.TryCreate(_Reader1, out _Item1), this.subordinateUpdates, out this.subordinateUpdates);
			if (!(this.subordinateUpdates is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subordinateUpdates, _DefinedValues.subordinateUpdatesSize)))
					throw new Asn1F.AsnContentException("subordinateUpdates out of bounds.");
			}

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IncrementalStepRefresh _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new IncrementalStepRefresh();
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
				if (!(this.sDSEChanges is null))
					this.sDSEChanges.Write(Writer);
				if (!(this.subordinateUpdates is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subordinateUpdates, _DefinedValues.subordinateUpdatesSize)))
						throw new Asn1F.AsnContentException("subordinateUpdates out of bounds.");
				}
				if (!(this.subordinateUpdates is null))
					WriteArray(Writer, this.subordinateUpdates, (Asn1F.AsnWriter _Writer1, SubordinateChanges _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IncrementalStepRefresh _Typed)) return false;
			if (this.GetType() == typeof(IncrementalStepRefresh) && Object.GetType() != typeof(IncrementalStepRefresh)) return Object.Equals(this);
			if (!AreEqual(this.sDSEChanges, _Typed.sDSEChanges)) return false;
			if (!AreEqual(this.subordinateUpdates, _Typed.subordinateUpdates)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.sDSEChanges);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subordinateUpdates);
			return _Result;
		}
	}

	public partial class ContentChange : Asn1.Construct
	{
		public partial class renameChoice : Asn1.Construct
		{
			public enum _Options
			{
				newRDN,
				newDN
			}

			public _Options _choice;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] newRDN;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] newDN;

			public static renameChoice Create(Asn1F.AsnReader Reader)
			{
				renameChoice _Result = new renameChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.newRDN = ReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.newRDN, _DefinedValues.newRDNSize)))
							throw new Asn1F.AsnContentException("newRDN out of bounds.");
						this._choice = _Options.newRDN;
						break;

					case 48: // SequenceOf, constructed
						this.newDN = ReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
						this._choice = _Options.newDN;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out renameChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 48:
					case 49:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new renameChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.newRDN:
						if (!(Asn1.Construct.CheckSize(this.newRDN, _DefinedValues.newRDNSize)))
							throw new Asn1F.AsnContentException("newRDN out of bounds.");
						if (!(this.newRDN is null))
							WriteSetOf(Writer, this.newRDN, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
						break;

					case _Options.newDN:
						if (!(this.newDN is null))
							WriteArray(Writer, this.newDN, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is renameChoice _Typed)) return false;
				if (this.GetType() == typeof(renameChoice) && Object.GetType() != typeof(renameChoice)) return Object.Equals(this);
				if (!AreEqual(this.newRDN, _Typed.newRDN)) return false;
				if (!AreEqual(this.newDN, _Typed.newDN)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.newRDN);
				_Result ^= _Result << 5 ^ CalcHashCode(this.newDN);
				return _Result;
			}
		}

		public partial class attributeChangesChoice : Asn1.Construct
		{
			public enum _Options
			{
				replace,
				changes
			}

			public _Options _choice;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] replace;
			public EntryModification[] changes;

			public static attributeChangesChoice Create(Asn1F.AsnReader Reader)
			{
				attributeChangesChoice _Result = new attributeChangesChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.replace = ReadArrayImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.replace, _DefinedValues.replaceSize)))
							throw new Asn1F.AsnContentException("replace out of bounds.");
						this._choice = _Options.replace;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.changes = ReadArrayImplicit<EntryModification>(Reader, 1, (Asn1F.AsnReader _Reader1, out EntryModification _Item1) => EntryModification.TryCreate(_Reader1, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.changes, _DefinedValues.changesSize)))
							throw new Asn1F.AsnContentException("changes out of bounds.");
						this._choice = _Options.changes;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out attributeChangesChoice _Result)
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

				_Result = new attributeChangesChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.replace:
						if (!(Asn1.Construct.CheckSize(this.replace, _DefinedValues.replaceSize)))
							throw new Asn1F.AsnContentException("replace out of bounds.");
						if (!(this.replace is null))
							WriteSetOfImplicit(Writer, 0, this.replace, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
						break;

					case _Options.changes:
						if (!(Asn1.Construct.CheckSize(this.changes, _DefinedValues.changesSize)))
							throw new Asn1F.AsnContentException("changes out of bounds.");
						if (!(this.changes is null))
							WriteArrayImplicit(Writer, 1, this.changes, (Asn1F.AsnWriter _Writer1, EntryModification _Item1) => _Item1.Write(_Writer1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is attributeChangesChoice _Typed)) return false;
				if (this.GetType() == typeof(attributeChangesChoice) && Object.GetType() != typeof(attributeChangesChoice)) return Object.Equals(this);
				if (!AreEqual(this.replace, _Typed.replace)) return false;
				if (!AreEqual(this.changes, _Typed.changes)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.replace);
				_Result ^= _Result << 5 ^ CalcHashCode(this.changes);
				return _Result;
			}
		}

		public renameChoice rename;
		public attributeChangesChoice attributeChanges;
		public DSEType sDSEType;
		public bool? subComplete = false;
		public bool? attComplete;
		public Asn1.ObjectId[] attValIncomplete = new Asn1.ObjectId[] { };

		public static ContentChange Create(Asn1F.AsnReader Reader)
		{
			ContentChange _Result = new ContentChange();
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
			renameChoice.TryCreate(Reader, out this.rename);
			attributeChangesChoice.TryCreate(Reader, out this.attributeChanges);
			this.sDSEType = ReadEnumeration<DSEType>(Reader);
			TryReadBooleanImplicit(Reader, 2, this.subComplete, out this.subComplete);
			TryReadBooleanImplicit(Reader, 3, this.attComplete, out this.attComplete);
			TryReadSetOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.attValIncomplete, out this.attValIncomplete);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContentChange _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ContentChange();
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
				if (!(this.rename is null))
					this.rename.Write(Writer);
				if (!(this.attributeChanges is null))
					this.attributeChanges.Write(Writer);
				WriteBitString(Writer, this.sDSEType);
				if (this.subComplete.HasValue && !this.subComplete.Value.Equals(false))
					WriteBooleanImplicit(Writer, 2, this.subComplete.Value);
				if (this.attComplete.HasValue)
					WriteBooleanImplicit(Writer, 3, this.attComplete.Value);
				if (!(this.attValIncomplete is null) && !AreEqual(this.attValIncomplete, new Asn1.ObjectId[] { }))
					WriteSetOf(Writer, this.attValIncomplete, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContentChange _Typed)) return false;
			if (this.GetType() == typeof(ContentChange) && Object.GetType() != typeof(ContentChange)) return Object.Equals(this);
			if (!AreEqual(this.rename, _Typed.rename)) return false;
			if (!AreEqual(this.attributeChanges, _Typed.attributeChanges)) return false;
			if (!AreEqual(this.sDSEType, _Typed.sDSEType)) return false;
			if (!AreEqual(this.subComplete, _Typed.subComplete)) return false;
			if (!AreEqual(this.attComplete, _Typed.attComplete)) return false;
			if (!AreEqual(this.attValIncomplete, _Typed.attValIncomplete)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rename);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeChanges);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sDSEType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subComplete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attComplete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attValIncomplete);
			return _Result;
		}
	}

	public partial class SubordinateChanges : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] subordinate;
		public IncrementalStepRefresh changes;

		public static SubordinateChanges Create(Asn1F.AsnReader Reader)
		{
			SubordinateChanges _Result = new SubordinateChanges();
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
			this.subordinate = ReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.subordinate, _DefinedValues.subordinateSize)))
				throw new Asn1F.AsnContentException("subordinate out of bounds.");
			this.changes = IncrementalStepRefresh.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubordinateChanges _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubordinateChanges();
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
				if (!(Asn1.Construct.CheckSize(this.subordinate, _DefinedValues.subordinateSize)))
					throw new Asn1F.AsnContentException("subordinate out of bounds.");
				WriteSetOf(Writer, this.subordinate, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				this.changes.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubordinateChanges _Typed)) return false;
			if (this.GetType() == typeof(SubordinateChanges) && Object.GetType() != typeof(SubordinateChanges)) return Object.Equals(this);
			if (!AreEqual(this.subordinate, _Typed.subordinate)) return false;
			if (!AreEqual(this.changes, _Typed.changes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.subordinate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.changes);
			return _Result;
		}
	}

	public partial class shadowError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ShadowErrorData toBeSigned;
				public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
				public byte[] signature;

				public static signedSeq Create(Asn1F.AsnReader Reader)
				{
					signedSeq _Result = new signedSeq();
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
					this.toBeSigned = ShadowErrorData.Create(Reader);
					this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
					this.signature = ReadBitString(Reader);
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out signedSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new signedSeq();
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
					if (!(Object is signedSeq _Typed)) return false;
					if (this.GetType() == typeof(signedSeq) && Object.GetType() != typeof(signedSeq)) return Object.Equals(this);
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
			}

			public enum _Options
			{
				unsigned,
				signed
			}

			public _Options _choice;
			public ShadowErrorData unsigned;
			public signedSeq signed;

			public static ParameterTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ParameterTypeChoice _Result = new ParameterTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
						this.unsigned = ShadowErrorData.Create(Reader);
						this._choice = _Options.unsigned;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.signed = ReadConstructImplicit<signedSeq>(Reader, 0);
						this._choice = _Options.signed;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out ParameterTypeChoice _Result)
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

				_Result = new ParameterTypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.unsigned:
						if (!(this.unsigned is null))
							this.unsigned.Write(Writer);
						break;

					case _Options.signed:
						if (!(this.signed is null))
							WriteConstructImplicit(Writer, 0, this.signed);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ParameterTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ParameterTypeChoice) && Object.GetType() != typeof(ParameterTypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.unsigned, _Typed.unsigned)) return false;
				if (!AreEqual(this.signed, _Typed.signed)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.unsigned);
				_Result ^= _Result << 5 ^ CalcHashCode(this.signed);
				return _Result;
			}
		}

		public shadowError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_shadowError;
		}

		public new static shadowError Create(Asn1F.AsnReader Reader)
		{
			shadowError _Result = new shadowError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out shadowError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new shadowError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ShadowErrorData : Asn1.Construct
	{
		public ShadowProblem problem;
		public System.DateTimeOffset? lastUpdate;
		public UpdateWindow updateWindow;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ShadowErrorData Create(Asn1F.AsnReader Reader)
		{
			ShadowErrorData _Result = new ShadowErrorData();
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
			this.problem = ReadEnumeration<ShadowProblem>(Reader);
			TryReadGeneralizedTime(Reader, this.lastUpdate, out this.lastUpdate);
			UpdateWindow.TryCreate(Reader, out this.updateWindow);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize4)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ShadowErrorData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ShadowErrorData();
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
				WriteInteger(Writer, (long)this.problem);
				if (this.lastUpdate.HasValue)
					WriteGeneralizedTime(Writer, this.lastUpdate.Value);
				if (!(this.updateWindow is null))
					this.updateWindow.Write(Writer);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize4)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ShadowErrorData _Typed)) return false;
			if (this.GetType() == typeof(ShadowErrorData) && Object.GetType() != typeof(ShadowErrorData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			if (!AreEqual(this.lastUpdate, _Typed.lastUpdate)) return false;
			if (!AreEqual(this.updateWindow, _Typed.updateWindow)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.problem);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.updateWindow);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ShadowProblem : long
	{
		invalidAgreementID = 1,
		inactiveAgreement = 2,
		invalidInformationReceived = 3,
		unsupportedStrategy = 4,
		missedPrevious = 5,
		fullUpdateRequired = 6,
		unwillingToPerform = 7,
		unsuitableTiming = 8,
		updateAlreadyReceived = 9,
		invalidSequencing = 10,
		insufficientResources = 11
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
