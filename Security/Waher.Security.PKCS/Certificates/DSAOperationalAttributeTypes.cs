using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.OperationalBindingManagement;
using Waher.Security.PKCS.Certificates.DistributedOperations;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\DSAOperationalAttributeTypes.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_doa_dseType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 0);
		public static readonly Asn1.ObjectId id_doa_myAccessPoint = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 1);
		public static readonly Asn1.ObjectId id_doa_superiorKnowledge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 2);
		public static readonly Asn1.ObjectId id_doa_specificKnowledge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 3);
		public static readonly Asn1.ObjectId id_doa_nonSpecificKnowledge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 4);
		public static readonly Asn1.ObjectId id_doa_supplierKnowledge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 5);
		public static readonly Asn1.ObjectId id_doa_consumerKnowledge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 6);
		public static readonly Asn1.ObjectId id_doa_secondaryShadows = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 7);
		public static readonly Asn1.ObjectId id_doa_ditBridgeKnowledge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_doa, 8);
		public static readonly Asn1.ObjectId id_kmr_accessPointMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_kmr, 0);
		public static readonly Asn1.ObjectId id_kmr_masterShadowMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_kmr, 1);
		public static readonly Asn1.ObjectId id_kmr_supplierConsumerMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_kmr, 2);
		public static readonly Asn1.ObjectId id_kmr_supplierConsumersMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_kmr, 3);
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet protocolInformationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet protocolInformationSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet protocolInformationSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class dseType : ATTRIBUTE
	{
		public dseType()
		{
			this.Type = default(DSEType);
			this.equality_match = new bitStringMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_dseType;
		}

		public new static dseType Create(Asn1F.AsnReader Reader)
		{
			dseType _Result = new dseType();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dseType _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dseType();
			_Result.Read(Reader);
			return true;
		}
	}

	[System.Flags]
	public enum DSEType
	{
		root = 1,
		glue = 2,
		cp = 4,
		entry = 8,
		@alias = 16,
		subr = 32,
		nssr = 64,
		supr = 128,
		xr = 256,
		admPoint = 512,
		subentry = 1024,
		shadow = 2048,
		immSupr = 8192,
		rhob = 16384,
		sa = 32768,
		dsSubentry = 65536,
		familyMember = 131072,
		ditBridge = 262144
	}

	public partial class DSETypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public DSEType Value;

		public static DSETypeValue Create(Asn1F.AsnReader Reader)
		{
			DSETypeValue _Result = new DSETypeValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<DSEType>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSETypeValue _Typed)) return false;
			if (this.GetType() == typeof(DSETypeValue) && Object.GetType() != typeof(DSETypeValue)) return Object.Equals(this);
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
				case "2.5.12.0":   // dseType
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

	public partial class myAccessPoint : ATTRIBUTE
	{
		public myAccessPoint()
		{
			this.Type = new AccessPoint();
			this.equality_match = new accessPointMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_myAccessPoint;
		}

		public new static myAccessPoint Create(Asn1F.AsnReader Reader)
		{
			myAccessPoint _Result = new myAccessPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out myAccessPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new myAccessPoint();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class superiorKnowledge : ATTRIBUTE
	{
		public superiorKnowledge()
		{
			this.Type = new AccessPoint();
			this.equality_match = new accessPointMatch();
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_superiorKnowledge;
		}

		public new static superiorKnowledge Create(Asn1F.AsnReader Reader)
		{
			superiorKnowledge _Result = new superiorKnowledge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out superiorKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new superiorKnowledge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class specificKnowledge : ATTRIBUTE
	{
		public specificKnowledge()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint[]);
			this.equality_match = new masterAndShadowAccessPointsMatch();
			this.single_valued = true;
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.distributedOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_specificKnowledge;
		}

		public new static specificKnowledge Create(Asn1F.AsnReader Reader)
		{
			specificKnowledge _Result = new specificKnowledge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out specificKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new specificKnowledge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class nonSpecificKnowledge : ATTRIBUTE
	{
		public nonSpecificKnowledge()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint[]);
			this.equality_match = new masterAndShadowAccessPointsMatch();
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.distributedOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_nonSpecificKnowledge;
		}

		public new static nonSpecificKnowledge Create(Asn1F.AsnReader Reader)
		{
			nonSpecificKnowledge _Result = new nonSpecificKnowledge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nonSpecificKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nonSpecificKnowledge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SupplierOrConsumer : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Name ae_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.PresentationAddress address;
		public Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation[] protocolInformation;
		public OperationalBindingID agreementID;

		public static SupplierOrConsumer Create(Asn1F.AsnReader Reader)
		{
			SupplierOrConsumer _Result = new SupplierOrConsumer();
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
			this.ae_title = ReadConstructExplicit<Name>(Reader, 0);
			this.address = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.PresentationAddress>(Reader, 1);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation _Item1) => Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation.TryCreate(_Reader1, out _Item1), this.protocolInformation, out this.protocolInformation);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			this.agreementID = ReadConstructExplicit<OperationalBindingID>(Reader, 3);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				case 162:
					return 2;

				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SupplierOrConsumer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SupplierOrConsumer();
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
			WriteConstructExplicit(Writer, 0, this.ae_title);
			WriteConstructExplicit(Writer, 1, this.address);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			if (!(this.protocolInformation is null))
				WriteSetOfExplicit(Writer, 2, this.protocolInformation, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation _Item1) => _Item1.Write(_Writer1));
			WriteConstructExplicit(Writer, 3, this.agreementID);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SupplierOrConsumer _Typed)) return false;
			if (this.GetType() == typeof(SupplierOrConsumer) && Object.GetType() != typeof(SupplierOrConsumer)) return Object.Equals(this);
			if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
			if (!AreEqual(this.address, _Typed.address)) return false;
			if (!AreEqual(this.protocolInformation, _Typed.protocolInformation)) return false;
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolInformation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.12.6":   // consumerKnowledge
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

	public partial class SupplierInformation : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Name ae_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.PresentationAddress address;
		public Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation[] protocolInformation;
		public OperationalBindingID agreementID;
		public bool? supplier_is_master = true;
		public AccessPoint non_supplying_master;

		public static SupplierInformation Create(Asn1F.AsnReader Reader)
		{
			SupplierInformation _Result = new SupplierInformation();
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
			this.ae_title = ReadConstructExplicit<Name>(Reader, 0);
			this.address = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.PresentationAddress>(Reader, 1);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation _Item1) => Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation.TryCreate(_Reader1, out _Item1), this.protocolInformation, out this.protocolInformation);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize2)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			this.agreementID = ReadConstructExplicit<OperationalBindingID>(Reader, 3);
			TryReadBooleanExplicit(Reader, 4, this.supplier_is_master, out this.supplier_is_master);
			TryReadConstructExplicit<AccessPoint>(Reader, 5, this.non_supplying_master, out this.non_supplying_master);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				case 162:
					return 2;

				case 163:
					return 3;

				case 164:
					return 4;

				case 165:
					return 5;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SupplierInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SupplierInformation();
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
			WriteConstructExplicit(Writer, 0, this.ae_title);
			WriteConstructExplicit(Writer, 1, this.address);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize2)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			if (!(this.protocolInformation is null))
				WriteSetOfExplicit(Writer, 2, this.protocolInformation, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation _Item1) => _Item1.Write(_Writer1));
			WriteConstructExplicit(Writer, 3, this.agreementID);
			if (this.supplier_is_master.HasValue && !this.supplier_is_master.Value.Equals(true))
				WriteBooleanExplicit(Writer, 4, this.supplier_is_master.Value);
			if (!(this.non_supplying_master is null))
				WriteConstructExplicit(Writer, 5, this.non_supplying_master);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SupplierInformation _Typed)) return false;
			if (this.GetType() == typeof(SupplierInformation) && Object.GetType() != typeof(SupplierInformation)) return Object.Equals(this);
			if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
			if (!AreEqual(this.address, _Typed.address)) return false;
			if (!AreEqual(this.protocolInformation, _Typed.protocolInformation)) return false;
			if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
			if (!AreEqual(this.supplier_is_master, _Typed.supplier_is_master)) return false;
			if (!AreEqual(this.non_supplying_master, _Typed.non_supplying_master)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolInformation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.supplier_is_master);
			_Result ^= _Result << 5 ^ CalcHashCode(this.non_supplying_master);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.12.5":   // supplierKnowledge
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

	public partial class supplierKnowledge : ATTRIBUTE
	{
		public supplierKnowledge()
		{
			this.Type = new SupplierInformation();
			this.equality_match = new supplierOrConsumerInformationMatch();
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_supplierKnowledge;
		}

		public new static supplierKnowledge Create(Asn1F.AsnReader Reader)
		{
			supplierKnowledge _Result = new supplierKnowledge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supplierKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supplierKnowledge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class consumerKnowledge : ATTRIBUTE
	{
		public consumerKnowledge()
		{
			this.Type = new SupplierOrConsumer();
			this.equality_match = new supplierOrConsumerInformationMatch();
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_consumerKnowledge;
		}

		public new static consumerKnowledge Create(Asn1F.AsnReader Reader)
		{
			consumerKnowledge _Result = new consumerKnowledge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out consumerKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new consumerKnowledge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SupplierAndConsumers : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Name ae_title;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.PresentationAddress address;
		public Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation[] protocolInformation;
		public AccessPoint[] consumers;

		public static SupplierAndConsumers Create(Asn1F.AsnReader Reader)
		{
			SupplierAndConsumers _Result = new SupplierAndConsumers();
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
			this.ae_title = ReadConstructExplicit<Name>(Reader, 0);
			this.address = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.PresentationAddress>(Reader, 1);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation _Item1) => Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation.TryCreate(_Reader1, out _Item1), this.protocolInformation, out this.protocolInformation);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize3)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			this.consumers = ReadArrayExplicit<AccessPoint>(Reader, 3, (Asn1F.AsnReader _Reader1, out AccessPoint _Item1) => AccessPoint.TryCreate(_Reader1, out _Item1));
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				case 162:
					return 2;

				case 163:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SupplierAndConsumers _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SupplierAndConsumers();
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
			WriteConstructExplicit(Writer, 0, this.ae_title);
			WriteConstructExplicit(Writer, 1, this.address);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize3)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			if (!(this.protocolInformation is null))
				WriteSetOfExplicit(Writer, 2, this.protocolInformation, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.SelectedAttributeTypes.ProtocolInformation _Item1) => _Item1.Write(_Writer1));
			WriteSetOfExplicit(Writer, 3, this.consumers, (Asn1F.AsnWriter _Writer1, AccessPoint _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SupplierAndConsumers _Typed)) return false;
			if (this.GetType() == typeof(SupplierAndConsumers) && Object.GetType() != typeof(SupplierAndConsumers)) return Object.Equals(this);
			if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
			if (!AreEqual(this.address, _Typed.address)) return false;
			if (!AreEqual(this.protocolInformation, _Typed.protocolInformation)) return false;
			if (!AreEqual(this.consumers, _Typed.consumers)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolInformation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.consumers);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.12.7":   // secondaryShadows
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

	public partial class secondaryShadows : ATTRIBUTE
	{
		public secondaryShadows()
		{
			this.Type = new SupplierAndConsumers();
			this.equality_match = new supplierAndConsumersMatch();
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_secondaryShadows;
		}

		public new static secondaryShadows Create(Asn1F.AsnReader Reader)
		{
			secondaryShadows _Result = new secondaryShadows();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out secondaryShadows _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new secondaryShadows();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ditBridgeKnowledge : ATTRIBUTE
	{
		public ditBridgeKnowledge()
		{
			this.Type = new DitBridgeKnowledge();
			this.equality_match = new directoryStringFirstComponentMatch();
			this.no_user_modification = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_doa_ditBridgeKnowledge;
		}

		public new static ditBridgeKnowledge Create(Asn1F.AsnReader Reader)
		{
			ditBridgeKnowledge _Result = new ditBridgeKnowledge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ditBridgeKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ditBridgeKnowledge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class accessPointMatch : MATCHING_RULE
	{
		public accessPointMatch()
		{
			this.AssertionType = new Name();
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_kmr_accessPointMatch;
		}

		public new static accessPointMatch Create(Asn1F.AsnReader Reader)
		{
			accessPointMatch _Result = new accessPointMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out accessPointMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new accessPointMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class masterAndShadowAccessPointsMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public Name[] Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadSetOf<Name>(Reader, (Asn1F.AsnReader _Reader1, out Name _Item1) => Name.TryCreate(_Reader1, out _Item1));
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteSetOf(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Name _Item1) => _Item1.Write(_Writer1));
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeValue _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeValue) && Object.GetType() != typeof(AssertionTypeValue)) return Object.Equals(this);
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
					case "2.5.14.1":   // masterAndShadowAccessPointsMatch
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

		public masterAndShadowAccessPointsMatch()
		{
			this.AssertionType = default(Name[]);
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_kmr_masterShadowMatch;
		}

		public new static masterAndShadowAccessPointsMatch Create(Asn1F.AsnReader Reader)
		{
			masterAndShadowAccessPointsMatch _Result = new masterAndShadowAccessPointsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out masterAndShadowAccessPointsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new masterAndShadowAccessPointsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supplierOrConsumerInformationMatch : MATCHING_RULE
	{
		public partial class AssertionTypeSet : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public Name ae_title;
			public System.Numerics.BigInteger agreement_identifier;

			public static AssertionTypeSet Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeSet _Result = new AssertionTypeSet();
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
				this.ae_title = ReadConstructExplicit<Name>(Reader, 0);
				this.agreement_identifier = ReadIntegerExplicit(Reader, 2);

				Reader.ThrowIfNotEmpty();
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 160:
						return 0;

					case 162:
						return 1;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out AssertionTypeSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new AssertionTypeSet();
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
				WriteConstructExplicit(Writer, 0, this.ae_title);
				WriteIntegerExplicit(Writer, 2, this.agreement_identifier);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeSet _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeSet) && Object.GetType() != typeof(AssertionTypeSet)) return Object.Equals(this);
				if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
				if (!AreEqual(this.agreement_identifier, _Typed.agreement_identifier)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
				_Result ^= _Result << 5 ^ CalcHashCode(this.agreement_identifier);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.14.2":   // supplierOrConsumerInformationMatch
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

		public supplierOrConsumerInformationMatch()
		{
			this.AssertionType = new AssertionTypeSet();
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_kmr_supplierConsumerMatch;
		}

		public new static supplierOrConsumerInformationMatch Create(Asn1F.AsnReader Reader)
		{
			supplierOrConsumerInformationMatch _Result = new supplierOrConsumerInformationMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supplierOrConsumerInformationMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supplierOrConsumerInformationMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supplierAndConsumersMatch : MATCHING_RULE
	{
		public supplierAndConsumersMatch()
		{
			this.AssertionType = new Name();
			this.id = Waher.Security.PKCS.Certificates.DSAOperationalAttributeTypes._DefinedValues.id_kmr_supplierConsumersMatch;
		}

		public new static supplierAndConsumersMatch Create(Asn1F.AsnReader Reader)
		{
			supplierAndConsumersMatch _Result = new supplierAndConsumersMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supplierAndConsumersMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supplierAndConsumersMatch();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
