using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.OperationalBindingManagement;
using Waher.Security.PKCS.Certificates.DistributedOperations;
using Waher.Security.PKCS.Certificates.DirectoryOSIProtocols;
using Waher.Security.PKCS.Certificates.DDirectoryOperationalBindingTypes;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\HierarchicalOperationalBindings.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.HierarchicalOperationalBindings
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet rdnSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet admPointInfoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subentriesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet accessPointsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet entryInfoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet immediateSuperiorInfoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet entryInfoSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subentriesSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet subentriesSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class HierarchicalAgreement : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OPERATIONAL_BINDING_Agreement
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] rdn;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] immediateSuperior;

		public static HierarchicalAgreement Create(Asn1F.AsnReader Reader)
		{
			HierarchicalAgreement _Result = new HierarchicalAgreement();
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
			this.rdn = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
				throw new Asn1F.AsnContentException("rdn out of bounds.");
			this.immediateSuperior = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out HierarchicalAgreement _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new HierarchicalAgreement();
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
				WriteSetOfExplicit(Writer, 0, this.rdn, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				WriteArrayExplicit(Writer, 1, this.immediateSuperior, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HierarchicalAgreement _Typed)) return false;
			if (this.GetType() == typeof(HierarchicalAgreement) && Object.GetType() != typeof(HierarchicalAgreement)) return Object.Equals(this);
			if (!AreEqual(this.rdn, _Typed.rdn)) return false;
			if (!AreEqual(this.immediateSuperior, _Typed.immediateSuperior)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.immediateSuperior);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.19.2":   // hierarchicalOperationalBinding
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

	public partial class SuperiorToSubordinate : Asn1.Construct
	{
		public Vertex[] contextPrefixInfo;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] entryInfo;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] immediateSuperiorInfo;

		public static SuperiorToSubordinate Create(Asn1F.AsnReader Reader)
		{
			SuperiorToSubordinate _Result = new SuperiorToSubordinate();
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
			this.contextPrefixInfo = ReadArrayExplicit<Vertex>(Reader, 0, (Asn1F.AsnReader _Reader1, out Vertex _Item1) => Vertex.TryCreate(_Reader1, out _Item1));
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.entryInfo, out this.entryInfo);
			if (!(this.entryInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.entryInfo, _DefinedValues.entryInfoSize)))
					throw new Asn1F.AsnContentException("entryInfo out of bounds.");
			}
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.immediateSuperiorInfo, out this.immediateSuperiorInfo);
			if (!(this.immediateSuperiorInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.immediateSuperiorInfo, _DefinedValues.immediateSuperiorInfoSize)))
					throw new Asn1F.AsnContentException("immediateSuperiorInfo out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SuperiorToSubordinate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SuperiorToSubordinate();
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
				WriteArrayExplicit(Writer, 0, this.contextPrefixInfo, (Asn1F.AsnWriter _Writer1, Vertex _Item1) => _Item1.Write(_Writer1));
				if (!(this.entryInfo is null))
				{
					if (!(Asn1.Construct.CheckSize(this.entryInfo, _DefinedValues.entryInfoSize)))
						throw new Asn1F.AsnContentException("entryInfo out of bounds.");
				}
				if (!(this.entryInfo is null))
					WriteSetOfExplicit(Writer, 1, this.entryInfo, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.immediateSuperiorInfo is null))
				{
					if (!(Asn1.Construct.CheckSize(this.immediateSuperiorInfo, _DefinedValues.immediateSuperiorInfoSize)))
						throw new Asn1F.AsnContentException("immediateSuperiorInfo out of bounds.");
				}
				if (!(this.immediateSuperiorInfo is null))
					WriteSetOfExplicit(Writer, 2, this.immediateSuperiorInfo, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SuperiorToSubordinate _Typed)) return false;
			if (this.GetType() == typeof(SuperiorToSubordinate) && Object.GetType() != typeof(SuperiorToSubordinate)) return Object.Equals(this);
			if (!AreEqual(this.contextPrefixInfo, _Typed.contextPrefixInfo)) return false;
			if (!AreEqual(this.entryInfo, _Typed.entryInfo)) return false;
			if (!AreEqual(this.immediateSuperiorInfo, _Typed.immediateSuperiorInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextPrefixInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.immediateSuperiorInfo);
			return _Result;
		}
	}

	public partial class Vertex : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] rdn;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] admPointInfo;
		public SubentryInfo[] subentries;
		public Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint[] accessPoints;

		public static Vertex Create(Asn1F.AsnReader Reader)
		{
			Vertex _Result = new Vertex();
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
			this.rdn = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
				throw new Asn1F.AsnContentException("rdn out of bounds.");
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.admPointInfo, out this.admPointInfo);
			if (!(this.admPointInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.admPointInfo, _DefinedValues.admPointInfoSize)))
					throw new Asn1F.AsnContentException("admPointInfo out of bounds.");
			}
			TryReadArrayExplicit<SubentryInfo>(Reader, 2, (Asn1F.AsnReader _Reader1, out SubentryInfo _Item1) => SubentryInfo.TryCreate(_Reader1, out _Item1), this.subentries, out this.subentries);
			if (!(this.subentries is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subentries, _DefinedValues.subentriesSize)))
					throw new Asn1F.AsnContentException("subentries out of bounds.");
			}
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint _Item1) => Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint.TryCreate(_Reader1, out _Item1), this.accessPoints, out this.accessPoints);
			if (!(this.accessPoints is null))
			{
				if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
					throw new Asn1F.AsnContentException("accessPoints out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Vertex _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Vertex();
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
				WriteSetOfExplicit(Writer, 0, this.rdn, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (!(this.admPointInfo is null))
				{
					if (!(Asn1.Construct.CheckSize(this.admPointInfo, _DefinedValues.admPointInfoSize)))
						throw new Asn1F.AsnContentException("admPointInfo out of bounds.");
				}
				if (!(this.admPointInfo is null))
					WriteSetOfExplicit(Writer, 1, this.admPointInfo, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.subentries is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subentries, _DefinedValues.subentriesSize)))
						throw new Asn1F.AsnContentException("subentries out of bounds.");
				}
				if (!(this.subentries is null))
					WriteSetOfExplicit(Writer, 2, this.subentries, (Asn1F.AsnWriter _Writer1, SubentryInfo _Item1) => _Item1.Write(_Writer1));
				if (!(this.accessPoints is null))
				{
					if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
						throw new Asn1F.AsnContentException("accessPoints out of bounds.");
				}
				if (!(this.accessPoints is null))
					WriteSetOfExplicit(Writer, 3, this.accessPoints, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Vertex _Typed)) return false;
			if (this.GetType() == typeof(Vertex) && Object.GetType() != typeof(Vertex)) return Object.Equals(this);
			if (!AreEqual(this.rdn, _Typed.rdn)) return false;
			if (!AreEqual(this.admPointInfo, _Typed.admPointInfo)) return false;
			if (!AreEqual(this.subentries, _Typed.subentries)) return false;
			if (!AreEqual(this.accessPoints, _Typed.accessPoints)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.admPointInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subentries);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoints);
			return _Result;
		}
	}

	public partial class SubentryInfo : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] rdn;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] info;

		public static SubentryInfo Create(Asn1F.AsnReader Reader)
		{
			SubentryInfo _Result = new SubentryInfo();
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
			this.rdn = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
				throw new Asn1F.AsnContentException("rdn out of bounds.");
			this.info = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubentryInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubentryInfo();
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
				WriteSetOfExplicit(Writer, 0, this.rdn, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				WriteSetOfExplicit(Writer, 1, this.info, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubentryInfo _Typed)) return false;
			if (this.GetType() == typeof(SubentryInfo) && Object.GetType() != typeof(SubentryInfo)) return Object.Equals(this);
			if (!AreEqual(this.rdn, _Typed.rdn)) return false;
			if (!AreEqual(this.info, _Typed.info)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.info);
			return _Result;
		}
	}

	public partial class SubordinateToSuperior : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint[] accessPoints;
		public bool? @alias = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] entryInfo;
		public SubentryInfo[] subentries;

		public static SubordinateToSuperior Create(Asn1F.AsnReader Reader)
		{
			SubordinateToSuperior _Result = new SubordinateToSuperior();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint _Item1) => Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint.TryCreate(_Reader1, out _Item1), this.accessPoints, out this.accessPoints);
			if (!(this.accessPoints is null))
			{
				if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
					throw new Asn1F.AsnContentException("accessPoints out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 1, this.@alias, out this.@alias);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.entryInfo, out this.entryInfo);
			if (!(this.entryInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.entryInfo, _DefinedValues.entryInfoSize2)))
					throw new Asn1F.AsnContentException("entryInfo out of bounds.");
			}
			TryReadArrayExplicit<SubentryInfo>(Reader, 3, (Asn1F.AsnReader _Reader1, out SubentryInfo _Item1) => SubentryInfo.TryCreate(_Reader1, out _Item1), this.subentries, out this.subentries);
			if (!(this.subentries is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subentries, _DefinedValues.subentriesSize2)))
					throw new Asn1F.AsnContentException("subentries out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubordinateToSuperior _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubordinateToSuperior();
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
				if (!(this.accessPoints is null))
				{
					if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
						throw new Asn1F.AsnContentException("accessPoints out of bounds.");
				}
				if (!(this.accessPoints is null))
					WriteSetOfExplicit(Writer, 0, this.accessPoints, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint _Item1) => _Item1.Write(_Writer1));
				if (this.@alias.HasValue && !this.@alias.Value.Equals(false))
					WriteBooleanExplicit(Writer, 1, this.@alias.Value);
				if (!(this.entryInfo is null))
				{
					if (!(Asn1.Construct.CheckSize(this.entryInfo, _DefinedValues.entryInfoSize2)))
						throw new Asn1F.AsnContentException("entryInfo out of bounds.");
				}
				if (!(this.entryInfo is null))
					WriteSetOfExplicit(Writer, 2, this.entryInfo, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.subentries is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subentries, _DefinedValues.subentriesSize2)))
						throw new Asn1F.AsnContentException("subentries out of bounds.");
				}
				if (!(this.subentries is null))
					WriteSetOfExplicit(Writer, 3, this.subentries, (Asn1F.AsnWriter _Writer1, SubentryInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubordinateToSuperior _Typed)) return false;
			if (this.GetType() == typeof(SubordinateToSuperior) && Object.GetType() != typeof(SubordinateToSuperior)) return Object.Equals(this);
			if (!AreEqual(this.accessPoints, _Typed.accessPoints)) return false;
			if (!AreEqual(this.@alias, _Typed.@alias)) return false;
			if (!AreEqual(this.entryInfo, _Typed.entryInfo)) return false;
			if (!AreEqual(this.subentries, _Typed.subentries)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoints);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@alias);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subentries);
			return _Result;
		}
	}

	public partial class NonSpecificHierarchicalAgreement : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OPERATIONAL_BINDING_Agreement
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] immediateSuperior;

		public static NonSpecificHierarchicalAgreement Create(Asn1F.AsnReader Reader)
		{
			NonSpecificHierarchicalAgreement _Result = new NonSpecificHierarchicalAgreement();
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
			this.immediateSuperior = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NonSpecificHierarchicalAgreement _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NonSpecificHierarchicalAgreement();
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
				WriteArrayExplicit(Writer, 1, this.immediateSuperior, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NonSpecificHierarchicalAgreement _Typed)) return false;
			if (this.GetType() == typeof(NonSpecificHierarchicalAgreement) && Object.GetType() != typeof(NonSpecificHierarchicalAgreement)) return Object.Equals(this);
			if (!AreEqual(this.immediateSuperior, _Typed.immediateSuperior)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.immediateSuperior);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.19.3":   // nonSpecificHierarchicalOperationalBinding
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

	public partial class NHOBSubordinateToSuperior : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint[] accessPoints;
		public SubentryInfo[] subentries;

		public static NHOBSubordinateToSuperior Create(Asn1F.AsnReader Reader)
		{
			NHOBSubordinateToSuperior _Result = new NHOBSubordinateToSuperior();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint _Item1) => Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint.TryCreate(_Reader1, out _Item1), this.accessPoints, out this.accessPoints);
			if (!(this.accessPoints is null))
			{
				if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
					throw new Asn1F.AsnContentException("accessPoints out of bounds.");
			}
			TryReadArrayExplicit<SubentryInfo>(Reader, 3, (Asn1F.AsnReader _Reader1, out SubentryInfo _Item1) => SubentryInfo.TryCreate(_Reader1, out _Item1), this.subentries, out this.subentries);
			if (!(this.subentries is null))
			{
				if (!(Asn1.Construct.CheckSize(this.subentries, _DefinedValues.subentriesSize3)))
					throw new Asn1F.AsnContentException("subentries out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NHOBSubordinateToSuperior _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NHOBSubordinateToSuperior();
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
				if (!(this.accessPoints is null))
				{
					if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
						throw new Asn1F.AsnContentException("accessPoints out of bounds.");
				}
				if (!(this.accessPoints is null))
					WriteSetOfExplicit(Writer, 0, this.accessPoints, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.DistributedOperations.MasterOrShadowAccessPoint _Item1) => _Item1.Write(_Writer1));
				if (!(this.subentries is null))
				{
					if (!(Asn1.Construct.CheckSize(this.subentries, _DefinedValues.subentriesSize3)))
						throw new Asn1F.AsnContentException("subentries out of bounds.");
				}
				if (!(this.subentries is null))
					WriteSetOfExplicit(Writer, 3, this.subentries, (Asn1F.AsnWriter _Writer1, SubentryInfo _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NHOBSubordinateToSuperior _Typed)) return false;
			if (this.GetType() == typeof(NHOBSubordinateToSuperior) && Object.GetType() != typeof(NHOBSubordinateToSuperior)) return Object.Equals(this);
			if (!AreEqual(this.accessPoints, _Typed.accessPoints)) return false;
			if (!AreEqual(this.subentries, _Typed.subentries)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoints);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subentries);
			return _Result;
		}
	}

	public partial class hierarchicalOperationalBinding : OPERATIONAL_BINDING
	{
		public hierarchicalOperationalBinding()
		{
			this.Agreement = new HierarchicalAgreement();
			this.Cooperation = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP[] { new unnamed1() };
			this.roleA = new unnamed2();
			this.roleB = new unnamed3();
			this.id = Waher.Security.PKCS.Certificates.DDirectoryOperationalBindingTypes._DefinedValues.id_op_binding_hierarchical;
		}

		public new static hierarchicalOperationalBinding Create(Asn1F.AsnReader Reader)
		{
			hierarchicalOperationalBinding _Result = new hierarchicalOperationalBinding();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out hierarchicalOperationalBinding _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new hierarchicalOperationalBinding();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed1 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP
	{
		public unnamed1()
		{
			this.applContext = new directorySystemAC();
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

	public partial class unnamed2 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BIND_ROLE
	{
		public unnamed2()
		{
			this.establish = true;
			this.EstablishParam = new SuperiorToSubordinate();
			this.modify = true;
			this.ModifyParam = new SuperiorToSubordinate();
			this.terminate = true;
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
			this.EstablishParam = new SubordinateToSuperior();
			this.modify = true;
			this.ModifyParam = new SubordinateToSuperior();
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

	public partial class nonSpecificHierarchicalOperationalBinding : OPERATIONAL_BINDING
	{
		public nonSpecificHierarchicalOperationalBinding()
		{
			this.Agreement = new NonSpecificHierarchicalAgreement();
			this.Cooperation = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP[] { new unnamed4() };
			this.roleA = new unnamed5();
			this.roleB = new unnamed6();
			this.id = Waher.Security.PKCS.Certificates.DDirectoryOperationalBindingTypes._DefinedValues.id_op_binding_non_specific_hierarchical;
		}

		public new static nonSpecificHierarchicalOperationalBinding Create(Asn1F.AsnReader Reader)
		{
			nonSpecificHierarchicalOperationalBinding _Result = new nonSpecificHierarchicalOperationalBinding();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nonSpecificHierarchicalOperationalBinding _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nonSpecificHierarchicalOperationalBinding();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed4 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BINDING_COOP
	{
		public unnamed4()
		{
			this.applContext = new directorySystemAC();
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

	public partial class unnamed5 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BIND_ROLE
	{
		public unnamed5()
		{
			this.EstablishParam = new SuperiorToSubordinate();
			this.modify = true;
			this.ModifyParam = new SuperiorToSubordinate();
			this.terminate = true;
		}

		public new static unnamed5 Create(Asn1F.AsnReader Reader)
		{
			unnamed5 _Result = new unnamed5();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed5 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed5();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unnamed6 : Waher.Security.PKCS.Certificates.OperationalBindingManagement.OP_BIND_ROLE
	{
		public unnamed6()
		{
			this.establish = true;
			this.EstablishParam = new NHOBSubordinateToSuperior();
			this.modify = true;
			this.ModifyParam = new NHOBSubordinateToSuperior();
			this.terminate = true;
		}

		public new static unnamed6 Create(Asn1F.AsnReader Reader)
		{
			unnamed6 _Result = new unnamed6();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unnamed6 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unnamed6();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
