using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.EnhancedSecurity;
using Waher.Security.PKCS.Certificates.HierarchicalOperationalBindings;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.DistributedOperations;
using Waher.Security.PKCS.Certificates.CommonProtocolSpecification;
using Waher.Security.PKCS.Certificates.DirectoryOSIProtocols;
using Waher.Security.PKCS.Certificates.DirectoryShadowAbstractService;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\OperationalBindingManagement.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.OperationalBindingManagement
{
	public static partial class _DefinedValues
	{
		public static OPERATIONAL_BINDING[] OpBindingSet = new OPERATIONAL_BINDING[]
		{
			new shadowOperationalBinding(),
			new hierarchicalOperationalBinding(),
			new nonSpecificHierarchicalOperationalBinding()
		};
		public static readonly Asn1.Construct.ISet notificationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class dSAOperationalBindingManagementBind : OPERATION
	{
		public dSAOperationalBindingManagementBind()
		{
			this.ArgumentType = new Waher.Security.PKCS.Certificates.DistributedOperations.DSABindArgument();
			this.ResultType = new Waher.Security.PKCS.Certificates.DistributedOperations.DSABindArgument();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.directoryBindError() };
		}

		public new static dSAOperationalBindingManagementBind Create(Asn1F.AsnReader Reader)
		{
			dSAOperationalBindingManagementBind _Result = new dSAOperationalBindingManagementBind();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dSAOperationalBindingManagementBind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dSAOperationalBindingManagementBind();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class OPERATIONAL_BINDING : Asn1.Construct
	{
		public object Agreement;
		public OP_BINDING_COOP[] Cooperation;
		public OP_BIND_ROLE both;
		public OP_BIND_ROLE roleA;
		public OP_BIND_ROLE roleB;
		public Asn1.ObjectId id;

		public OPERATIONAL_BINDING()
		{
		}

		public static OPERATIONAL_BINDING Create(Asn1F.AsnReader Reader)
		{
			OPERATIONAL_BINDING _Result = new OPERATIONAL_BINDING();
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
			this.Agreement = ReadAny(Reader);
			this.Cooperation = ReadSequenceOf<OP_BINDING_COOP>(Reader, (Asn1F.AsnReader _Reader1, out OP_BINDING_COOP _Item1) => OP_BINDING_COOP.TryCreate(_Reader1, out _Item1));
			OP_BIND_ROLE.TryCreate(Reader, out this.both);
			OP_BIND_ROLE.TryCreate(Reader, out this.roleA);
			OP_BIND_ROLE.TryCreate(Reader, out this.roleB);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OPERATIONAL_BINDING _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OPERATIONAL_BINDING();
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
				WriteAny(Writer, this.Agreement);
				WriteArray(Writer, this.Cooperation, (Asn1F.AsnWriter _Writer1, OP_BINDING_COOP _Item1) => _Item1.Write(_Writer1));
				if (!(this.both is null))
					this.both.Write(Writer);
				if (!(this.roleA is null))
					this.roleA.Write(Writer);
				if (!(this.roleB is null))
					this.roleB.Write(Writer);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OPERATIONAL_BINDING _Typed)) return false;
			if (this.GetType() == typeof(OPERATIONAL_BINDING) && Object.GetType() != typeof(OPERATIONAL_BINDING)) return Object.Equals(this);
			if (!AreEqual(this.Agreement, _Typed.Agreement)) return false;
			if (!AreEqual(this.Cooperation, _Typed.Cooperation)) return false;
			if (!AreEqual(this.both, _Typed.both)) return false;
			if (!AreEqual(this.roleA, _Typed.roleA)) return false;
			if (!AreEqual(this.roleB, _Typed.roleB)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Agreement);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Cooperation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.both);
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleA);
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleB);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface IOPERATIONAL_BINDING_Agreement : Asn1.IIdentifiableType
	{
	}

	public abstract partial class OPERATIONAL_BINDING_Agreement : Asn1.IdentifiableType, IOPERATIONAL_BINDING_Agreement
	{
	}

	public partial class OP_BINDING_COOP : Asn1.Construct
	{
		public APPLICATION_CONTEXT applContext;
		public OPERATION[] Operations;

		public OP_BINDING_COOP()
		{
		}

		public static OP_BINDING_COOP Create(Asn1F.AsnReader Reader)
		{
			OP_BINDING_COOP _Result = new OP_BINDING_COOP();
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
			this.applContext = APPLICATION_CONTEXT.Create(Reader);
			TryReadSequenceOf<OPERATION>(Reader, (Asn1F.AsnReader _Reader1, out OPERATION _Item1) => OPERATION.TryCreate(_Reader1, out _Item1), this.Operations, out this.Operations);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OP_BINDING_COOP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OP_BINDING_COOP();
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
				this.applContext.Write(Writer);
				if (!(this.Operations is null))
					WriteArray(Writer, this.Operations, (Asn1F.AsnWriter _Writer1, OPERATION _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OP_BINDING_COOP _Typed)) return false;
			if (this.GetType() == typeof(OP_BINDING_COOP) && Object.GetType() != typeof(OP_BINDING_COOP)) return Object.Equals(this);
			if (!AreEqual(this.applContext, _Typed.applContext)) return false;
			if (!AreEqual(this.Operations, _Typed.Operations)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.applContext);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Operations);
			return _Result;
		}
	}

	public partial class OP_BIND_ROLE : Asn1.Construct
	{
		public bool? establish = false;
		public object EstablishParam;
		public bool? modify = false;
		public object ModifyParam;
		public bool? terminate = false;
		public object TerminateParam;

		public OP_BIND_ROLE()
		{
		}

		public static OP_BIND_ROLE Create(Asn1F.AsnReader Reader)
		{
			OP_BIND_ROLE _Result = new OP_BIND_ROLE();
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
			TryReadBoolean(Reader, this.establish, out this.establish);
			this.EstablishParam = ReadAny(Reader);
			TryReadBoolean(Reader, this.modify, out this.modify);
			TryReadAny(Reader, this.ModifyParam, out this.ModifyParam);
			TryReadBoolean(Reader, this.terminate, out this.terminate);
			TryReadAny(Reader, this.TerminateParam, out this.TerminateParam);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OP_BIND_ROLE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OP_BIND_ROLE();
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
				if (this.establish.HasValue && !this.establish.Value.Equals(false))
					WriteBoolean(Writer, this.establish.Value);
				WriteAny(Writer, this.EstablishParam);
				if (this.modify.HasValue && !this.modify.Value.Equals(false))
					WriteBoolean(Writer, this.modify.Value);
				if (!(this.ModifyParam is null))
					WriteAny(Writer, this.ModifyParam);
				if (this.terminate.HasValue && !this.terminate.Value.Equals(false))
					WriteBoolean(Writer, this.terminate.Value);
				if (!(this.TerminateParam is null))
					WriteAny(Writer, this.TerminateParam);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OP_BIND_ROLE _Typed)) return false;
			if (this.GetType() == typeof(OP_BIND_ROLE) && Object.GetType() != typeof(OP_BIND_ROLE)) return Object.Equals(this);
			if (!AreEqual(this.establish, _Typed.establish)) return false;
			if (!AreEqual(this.EstablishParam, _Typed.EstablishParam)) return false;
			if (!AreEqual(this.modify, _Typed.modify)) return false;
			if (!AreEqual(this.ModifyParam, _Typed.ModifyParam)) return false;
			if (!AreEqual(this.terminate, _Typed.terminate)) return false;
			if (!AreEqual(this.TerminateParam, _Typed.TerminateParam)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.establish);
			_Result ^= _Result << 5 ^ CalcHashCode(this.EstablishParam);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modify);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ModifyParam);
			_Result ^= _Result << 5 ^ CalcHashCode(this.terminate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.TerminateParam);
			return _Result;
		}
	}

	public partial class establishOperationalBinding : OPERATION
	{
		public establishOperationalBinding()
		{
			this.ArgumentType = new EstablishOperationalBindingArgument();
			this.ResultType = new EstablishOperationalBindingResult();
			this.Errors = new ERROR[] { new operationalBindingError(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_op_establishOperationalBinding;
		}

		public new static establishOperationalBinding Create(Asn1F.AsnReader Reader)
		{
			establishOperationalBinding _Result = new establishOperationalBinding();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out establishOperationalBinding _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new establishOperationalBinding();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class EstablishOperationalBindingArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public EstablishOperationalBindingArgumentData toBeSigned;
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
				this.toBeSigned = EstablishOperationalBindingArgumentData.Create(Reader);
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
		public EstablishOperationalBindingArgumentData unsigned;
		public signedSeq signed;

		public static EstablishOperationalBindingArgument Create(Asn1F.AsnReader Reader)
		{
			EstablishOperationalBindingArgument _Result = new EstablishOperationalBindingArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = EstablishOperationalBindingArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out EstablishOperationalBindingArgument _Result)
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

			_Result = new EstablishOperationalBindingArgument();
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
			if (!(Object is EstablishOperationalBindingArgument _Typed)) return false;
			if (this.GetType() == typeof(EstablishOperationalBindingArgument) && Object.GetType() != typeof(EstablishOperationalBindingArgument)) return Object.Equals(this);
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

	public partial class EstablishOperationalBindingArgumentData : Asn1.Construct
	{
		public partial class initiatorChoice : Asn1.Construct
		{
			public enum _Options
			{
				symmetric,
				roleA_initiates,
				roleB_initiates
			}

			public _Options _choice;
			public object symmetric;
			public object roleA_initiates;
			public object roleB_initiates;

			public static initiatorChoice Create(Asn1F.AsnReader Reader)
			{
				initiatorChoice _Result = new initiatorChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.symmetric = ReadAnyExplicit(Reader, 3);
						this._choice = _Options.symmetric;
						break;

					case 164: // CONTEXT SPECIFIC [4], constructed
						this.roleA_initiates = ReadAnyExplicit(Reader, 4);
						this._choice = _Options.roleA_initiates;
						break;

					case 165: // CONTEXT SPECIFIC [5], constructed
						this.roleB_initiates = ReadAnyExplicit(Reader, 5);
						this._choice = _Options.roleB_initiates;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out initiatorChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 163:
					case 164:
					case 165:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new initiatorChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.symmetric:
						if (!(this.symmetric is null))
							WriteAnyExplicit(Writer, 3, this.symmetric);
						break;

					case _Options.roleA_initiates:
						if (!(this.roleA_initiates is null))
							WriteAnyExplicit(Writer, 4, this.roleA_initiates);
						break;

					case _Options.roleB_initiates:
						if (!(this.roleB_initiates is null))
							WriteAnyExplicit(Writer, 5, this.roleB_initiates);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is initiatorChoice _Typed)) return false;
				if (this.GetType() == typeof(initiatorChoice) && Object.GetType() != typeof(initiatorChoice)) return Object.Equals(this);
				if (!AreEqual(this.symmetric, _Typed.symmetric)) return false;
				if (!AreEqual(this.roleA_initiates, _Typed.roleA_initiates)) return false;
				if (!AreEqual(this.roleB_initiates, _Typed.roleB_initiates)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.symmetric);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleA_initiates);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleB_initiates);
				return _Result;
			}
		}

		public Asn1.ObjectId bindingType;
		public OperationalBindingID bindingID;
		public AccessPoint accessPoint;
		public initiatorChoice initiator;
		public IOPERATIONAL_BINDING_Agreement agreement;
		public byte[] _rawagreement;
		public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity valid = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity() { };
		public SecurityParameters securityParameters;

		public static EstablishOperationalBindingArgumentData Create(Asn1F.AsnReader Reader)
		{
			EstablishOperationalBindingArgumentData _Result = new EstablishOperationalBindingArgumentData();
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
			this.bindingType = ReadObjectIdExplicit(Reader, 0);
			TryReadConstructExplicit<OperationalBindingID>(Reader, 1, this.bindingID, out this.bindingID);
			this.accessPoint = ReadConstructExplicit<AccessPoint>(Reader, 2);
			this.initiator = initiatorChoice.Create(Reader);
			this._rawagreement = ReadEncodedExplicit(Reader, 6);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity>(Reader, 7, this.valid, out this.valid);
			TryReadConstructExplicit<SecurityParameters>(Reader, 8, this.securityParameters, out this.securityParameters);

			this.agreement = DecodeIdentifiable<IOPERATIONAL_BINDING_Agreement>(this.bindingType, this._rawagreement, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EstablishOperationalBindingArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EstablishOperationalBindingArgumentData();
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
				WriteObjectIdExplicit(Writer, 0, this.bindingType);
				if (!(this.bindingID is null))
					WriteConstructExplicit(Writer, 1, this.bindingID);
				WriteConstructExplicit(Writer, 2, this.accessPoint);
				this.initiator.Write(Writer);
				WriteEncodedExplicit(Writer, 6, EncodeIdentifiable(this.agreement, this._rawagreement, Writer.RuleSet));
				if (!(this.valid is null) && !AreEqual(this.valid, new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity() { }))
					WriteConstructExplicit(Writer, 7, this.valid);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 8, this.securityParameters);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EstablishOperationalBindingArgumentData _Typed)) return false;
			if (this.GetType() == typeof(EstablishOperationalBindingArgumentData) && Object.GetType() != typeof(EstablishOperationalBindingArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqual(this.bindingID, _Typed.bindingID)) return false;
			if (!AreEqual(this.accessPoint, _Typed.accessPoint)) return false;
			if (!AreEqual(this.initiator, _Typed.initiator)) return false;
			if (!AreEqualIdentifiable(this.agreement, this._rawagreement, _Typed.agreement, _Typed._rawagreement)) return false;
			if (!AreEqual(this.valid, _Typed.valid)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.initiator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.valid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			return _Result;
		}
	}

	public partial class OperationalBindingID : Asn1.Construct
	{
		public System.Numerics.BigInteger identifier;
		public System.Numerics.BigInteger version;

		public static OperationalBindingID Create(Asn1F.AsnReader Reader)
		{
			OperationalBindingID _Result = new OperationalBindingID();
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
			this.identifier = ReadInteger(Reader);
			this.version = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OperationalBindingID _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OperationalBindingID();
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
				WriteInteger(Writer, this.identifier);
				WriteInteger(Writer, this.version);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OperationalBindingID _Typed)) return false;
			if (this.GetType() == typeof(OperationalBindingID) && Object.GetType() != typeof(OperationalBindingID)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.version, _Typed.version)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			return _Result;
		}
	}

	public partial class Validity : Asn1.Construct
	{
		public partial class validFromChoice : Asn1.Construct
		{
			public enum _Options
			{
				now,
				time
			}

			public _Options _choice;
			public object now;
			public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time time;

			public static validFromChoice Create(Asn1F.AsnReader Reader)
			{
				validFromChoice _Result = new validFromChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.now = ReadNullExplicit(Reader, 0);
						this._choice = _Options.now;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.time = ReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time>(Reader, 1);
						this._choice = _Options.time;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out validFromChoice _Result)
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

				_Result = new validFromChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.now:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.time:
						if (!(this.time is null))
							WriteConstructExplicit(Writer, 1, this.time);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is validFromChoice _Typed)) return false;
				if (this.GetType() == typeof(validFromChoice) && Object.GetType() != typeof(validFromChoice)) return Object.Equals(this);
				if (!AreEqual(this.now, _Typed.now)) return false;
				if (!AreEqual(this.time, _Typed.time)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.now);
				_Result ^= _Result << 5 ^ CalcHashCode(this.time);
				return _Result;
			}
		}

		public partial class validUntilChoice : Asn1.Construct
		{
			public enum _Options
			{
				explicitTermination,
				time
			}

			public _Options _choice;
			public object explicitTermination;
			public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time time;

			public static validUntilChoice Create(Asn1F.AsnReader Reader)
			{
				validUntilChoice _Result = new validUntilChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.explicitTermination = ReadNullExplicit(Reader, 0);
						this._choice = _Options.explicitTermination;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.time = ReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time>(Reader, 1);
						this._choice = _Options.time;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out validUntilChoice _Result)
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

				_Result = new validUntilChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.explicitTermination:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.time:
						if (!(this.time is null))
							WriteConstructExplicit(Writer, 1, this.time);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is validUntilChoice _Typed)) return false;
				if (this.GetType() == typeof(validUntilChoice) && Object.GetType() != typeof(validUntilChoice)) return Object.Equals(this);
				if (!AreEqual(this.explicitTermination, _Typed.explicitTermination)) return false;
				if (!AreEqual(this.time, _Typed.time)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.explicitTermination);
				_Result ^= _Result << 5 ^ CalcHashCode(this.time);
				return _Result;
			}
		}

		public validFromChoice validFrom = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validFromChoice() { _choice = Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validFromChoice._Options.now, now = null };
		public validUntilChoice validUntil = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validUntilChoice() { _choice = Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validUntilChoice._Options.explicitTermination, explicitTermination = null };

		public static Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity _Result = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity();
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
			TryReadConstructExplicit<validFromChoice>(Reader, 0, this.validFrom, out this.validFrom);
			TryReadConstructExplicit<validUntilChoice>(Reader, 1, this.validUntil, out this.validUntil);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity();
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
				if (!(this.validFrom is null) && !AreEqual(this.validFrom, new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validFromChoice() { _choice = Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validFromChoice._Options.now, now = null }))
					WriteConstructExplicit(Writer, 0, this.validFrom);
				if (!(this.validUntil is null) && !AreEqual(this.validUntil, new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validUntilChoice() { _choice = Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.validUntilChoice._Options.explicitTermination, explicitTermination = null }))
					WriteConstructExplicit(Writer, 1, this.validUntil);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Validity _Typed)) return false;
			if (this.GetType() == typeof(Validity) && Object.GetType() != typeof(Validity)) return Object.Equals(this);
			if (!AreEqual(this.validFrom, _Typed.validFrom)) return false;
			if (!AreEqual(this.validUntil, _Typed.validUntil)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.validFrom);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validUntil);
			return _Result;
		}
	}

	public partial class Time : Asn1.Construct
	{
		public enum _Options
		{
			utcTime,
			generalizedTime
		}

		public _Options _choice;
		public System.DateTimeOffset? utcTime;
		public System.DateTimeOffset? generalizedTime;

		public static Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time _Result = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time();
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
					this.generalizedTime = ReadGeneralizedTime(Reader);
					this._choice = _Options.generalizedTime;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time();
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

				case _Options.generalizedTime:
					if (this.generalizedTime.HasValue)
						WriteGeneralizedTime(Writer, this.generalizedTime.Value);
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
			if (!AreEqual(this.generalizedTime, _Typed.generalizedTime)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.utcTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generalizedTime);
			return _Result;
		}
	}

	public partial class EstablishOperationalBindingResult : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public EstablishOperationalBindingResultData toBeSigned;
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
				this.toBeSigned = EstablishOperationalBindingResultData.Create(Reader);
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
		public EstablishOperationalBindingResultData unsigned;
		public signedSeq signed;

		public static EstablishOperationalBindingResult Create(Asn1F.AsnReader Reader)
		{
			EstablishOperationalBindingResult _Result = new EstablishOperationalBindingResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = EstablishOperationalBindingResultData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out EstablishOperationalBindingResult _Result)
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

			_Result = new EstablishOperationalBindingResult();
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
			if (!(Object is EstablishOperationalBindingResult _Typed)) return false;
			if (this.GetType() == typeof(EstablishOperationalBindingResult) && Object.GetType() != typeof(EstablishOperationalBindingResult)) return Object.Equals(this);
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

	public partial class EstablishOperationalBindingResultData : Asn1.Construct
	{
		public partial class initiatorChoice : Asn1.Construct
		{
			public enum _Options
			{
				symmetric,
				roleA_replies,
				roleB_replies
			}

			public _Options _choice;
			public object symmetric;
			public object roleA_replies;
			public object roleB_replies;

			public static initiatorChoice Create(Asn1F.AsnReader Reader)
			{
				initiatorChoice _Result = new initiatorChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.symmetric = ReadAnyExplicit(Reader, 3);
						this._choice = _Options.symmetric;
						break;

					case 164: // CONTEXT SPECIFIC [4], constructed
						this.roleA_replies = ReadAnyExplicit(Reader, 4);
						this._choice = _Options.roleA_replies;
						break;

					case 165: // CONTEXT SPECIFIC [5], constructed
						this.roleB_replies = ReadAnyExplicit(Reader, 5);
						this._choice = _Options.roleB_replies;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out initiatorChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 163:
					case 164:
					case 165:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new initiatorChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.symmetric:
						if (!(this.symmetric is null))
							WriteAnyExplicit(Writer, 3, this.symmetric);
						break;

					case _Options.roleA_replies:
						if (!(this.roleA_replies is null))
							WriteAnyExplicit(Writer, 4, this.roleA_replies);
						break;

					case _Options.roleB_replies:
						if (!(this.roleB_replies is null))
							WriteAnyExplicit(Writer, 5, this.roleB_replies);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is initiatorChoice _Typed)) return false;
				if (this.GetType() == typeof(initiatorChoice) && Object.GetType() != typeof(initiatorChoice)) return Object.Equals(this);
				if (!AreEqual(this.symmetric, _Typed.symmetric)) return false;
				if (!AreEqual(this.roleA_replies, _Typed.roleA_replies)) return false;
				if (!AreEqual(this.roleB_replies, _Typed.roleB_replies)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.symmetric);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleA_replies);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleB_replies);
				return _Result;
			}
		}

		public Asn1.ObjectId bindingType;
		public OperationalBindingID bindingID;
		public AccessPoint accessPoint;
		public initiatorChoice initiator;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static EstablishOperationalBindingResultData Create(Asn1F.AsnReader Reader)
		{
			EstablishOperationalBindingResultData _Result = new EstablishOperationalBindingResultData();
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
			this.bindingType = ReadObjectIdExplicit(Reader, 0);
			TryReadConstructExplicit<OperationalBindingID>(Reader, 1, this.bindingID, out this.bindingID);
			this.accessPoint = ReadConstructExplicit<AccessPoint>(Reader, 2);
			this.initiator = initiatorChoice.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out EstablishOperationalBindingResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EstablishOperationalBindingResultData();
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
				WriteObjectIdExplicit(Writer, 0, this.bindingType);
				if (!(this.bindingID is null))
					WriteConstructExplicit(Writer, 1, this.bindingID);
				WriteConstructExplicit(Writer, 2, this.accessPoint);
				this.initiator.Write(Writer);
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
			if (!(Object is EstablishOperationalBindingResultData _Typed)) return false;
			if (this.GetType() == typeof(EstablishOperationalBindingResultData) && Object.GetType() != typeof(EstablishOperationalBindingResultData)) return Object.Equals(this);
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqual(this.bindingID, _Typed.bindingID)) return false;
			if (!AreEqual(this.accessPoint, _Typed.accessPoint)) return false;
			if (!AreEqual(this.initiator, _Typed.initiator)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.initiator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class modifyOperationalBinding : OPERATION
	{
		public modifyOperationalBinding()
		{
			this.ArgumentType = new ModifyOperationalBindingArgument();
			this.ResultType = new ModifyOperationalBindingResult();
			this.Errors = new ERROR[] { new operationalBindingError(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_op_modifyOperationalBinding;
		}

		public new static modifyOperationalBinding Create(Asn1F.AsnReader Reader)
		{
			modifyOperationalBinding _Result = new modifyOperationalBinding();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out modifyOperationalBinding _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new modifyOperationalBinding();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ModifyOperationalBindingArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ModifyOperationalBindingArgumentData toBeSigned;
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
				this.toBeSigned = ModifyOperationalBindingArgumentData.Create(Reader);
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
		public ModifyOperationalBindingArgumentData unsigned;
		public signedSeq signed;

		public static ModifyOperationalBindingArgument Create(Asn1F.AsnReader Reader)
		{
			ModifyOperationalBindingArgument _Result = new ModifyOperationalBindingArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = ModifyOperationalBindingArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyOperationalBindingArgument _Result)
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

			_Result = new ModifyOperationalBindingArgument();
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
			if (!(Object is ModifyOperationalBindingArgument _Typed)) return false;
			if (this.GetType() == typeof(ModifyOperationalBindingArgument) && Object.GetType() != typeof(ModifyOperationalBindingArgument)) return Object.Equals(this);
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

	public partial class ModifyOperationalBindingArgumentData : Asn1.Construct
	{
		public partial class initiatorChoice : Asn1.Construct
		{
			public enum _Options
			{
				symmetric,
				roleA_initiates,
				roleB_initiates
			}

			public _Options _choice;
			public object symmetric;
			public object roleA_initiates;
			public object roleB_initiates;

			public static initiatorChoice Create(Asn1F.AsnReader Reader)
			{
				initiatorChoice _Result = new initiatorChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.symmetric = ReadAnyExplicit(Reader, 3);
						this._choice = _Options.symmetric;
						break;

					case 164: // CONTEXT SPECIFIC [4], constructed
						this.roleA_initiates = ReadAnyExplicit(Reader, 4);
						this._choice = _Options.roleA_initiates;
						break;

					case 165: // CONTEXT SPECIFIC [5], constructed
						this.roleB_initiates = ReadAnyExplicit(Reader, 5);
						this._choice = _Options.roleB_initiates;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out initiatorChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 163:
					case 164:
					case 165:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new initiatorChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.symmetric:
						if (!(this.symmetric is null))
							WriteAnyExplicit(Writer, 3, this.symmetric);
						break;

					case _Options.roleA_initiates:
						if (!(this.roleA_initiates is null))
							WriteAnyExplicit(Writer, 4, this.roleA_initiates);
						break;

					case _Options.roleB_initiates:
						if (!(this.roleB_initiates is null))
							WriteAnyExplicit(Writer, 5, this.roleB_initiates);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is initiatorChoice _Typed)) return false;
				if (this.GetType() == typeof(initiatorChoice) && Object.GetType() != typeof(initiatorChoice)) return Object.Equals(this);
				if (!AreEqual(this.symmetric, _Typed.symmetric)) return false;
				if (!AreEqual(this.roleA_initiates, _Typed.roleA_initiates)) return false;
				if (!AreEqual(this.roleB_initiates, _Typed.roleB_initiates)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.symmetric);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleA_initiates);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleB_initiates);
				return _Result;
			}
		}

		public Asn1.ObjectId bindingType;
		public OperationalBindingID bindingID;
		public AccessPoint accessPoint;
		public initiatorChoice initiator;
		public OperationalBindingID newBindingID;
		public IOPERATIONAL_BINDING_Agreement newAgreement;
		public byte[] _rawnewAgreement;
		public ModifiedValidity valid;
		public SecurityParameters securityParameters;

		public static ModifyOperationalBindingArgumentData Create(Asn1F.AsnReader Reader)
		{
			ModifyOperationalBindingArgumentData _Result = new ModifyOperationalBindingArgumentData();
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
			this.bindingType = ReadObjectIdExplicit(Reader, 0);
			this.bindingID = ReadConstructExplicit<OperationalBindingID>(Reader, 1);
			TryReadConstructExplicit<AccessPoint>(Reader, 2, this.accessPoint, out this.accessPoint);
			initiatorChoice.TryCreate(Reader, out this.initiator);
			this.newBindingID = ReadConstructExplicit<OperationalBindingID>(Reader, 6);
			TryReadEncodedExplicit(Reader, 7, this._rawnewAgreement, out this._rawnewAgreement);
			TryReadConstructExplicit<ModifiedValidity>(Reader, 8, this.valid, out this.valid);
			TryReadConstructExplicit<SecurityParameters>(Reader, 9, this.securityParameters, out this.securityParameters);

			this.newAgreement = DecodeIdentifiable<IOPERATIONAL_BINDING_Agreement>(this.bindingType, this._rawnewAgreement, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyOperationalBindingArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyOperationalBindingArgumentData();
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
				WriteObjectIdExplicit(Writer, 0, this.bindingType);
				WriteConstructExplicit(Writer, 1, this.bindingID);
				if (!(this.accessPoint is null))
					WriteConstructExplicit(Writer, 2, this.accessPoint);
				if (!(this.initiator is null))
					this.initiator.Write(Writer);
				WriteConstructExplicit(Writer, 6, this.newBindingID);
				if (!(this.newAgreement is null) || !(this._rawnewAgreement is null))
					WriteEncodedExplicit(Writer, 7, EncodeIdentifiable(this.newAgreement, this._rawnewAgreement, Writer.RuleSet));
				if (!(this.valid is null))
					WriteConstructExplicit(Writer, 8, this.valid);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 9, this.securityParameters);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyOperationalBindingArgumentData _Typed)) return false;
			if (this.GetType() == typeof(ModifyOperationalBindingArgumentData) && Object.GetType() != typeof(ModifyOperationalBindingArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqual(this.bindingID, _Typed.bindingID)) return false;
			if (!AreEqual(this.accessPoint, _Typed.accessPoint)) return false;
			if (!AreEqual(this.initiator, _Typed.initiator)) return false;
			if (!AreEqual(this.newBindingID, _Typed.newBindingID)) return false;
			if (!AreEqualIdentifiable(this.newAgreement, this._rawnewAgreement, _Typed.newAgreement, _Typed._rawnewAgreement)) return false;
			if (!AreEqual(this.valid, _Typed.valid)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoint);
			_Result ^= _Result << 5 ^ CalcHashCode(this.initiator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newBindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.valid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			return _Result;
		}
	}

	public partial class ModifiedValidity : Asn1.Construct
	{
		public partial class validFromChoice : Asn1.Construct
		{
			public enum _Options
			{
				now,
				time
			}

			public _Options _choice;
			public object now;
			public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time time;

			public static validFromChoice Create(Asn1F.AsnReader Reader)
			{
				validFromChoice _Result = new validFromChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.now = ReadNullExplicit(Reader, 0);
						this._choice = _Options.now;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.time = ReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time>(Reader, 1);
						this._choice = _Options.time;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out validFromChoice _Result)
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

				_Result = new validFromChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.now:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.time:
						if (!(this.time is null))
							WriteConstructExplicit(Writer, 1, this.time);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is validFromChoice _Typed)) return false;
				if (this.GetType() == typeof(validFromChoice) && Object.GetType() != typeof(validFromChoice)) return Object.Equals(this);
				if (!AreEqual(this.now, _Typed.now)) return false;
				if (!AreEqual(this.time, _Typed.time)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.now);
				_Result ^= _Result << 5 ^ CalcHashCode(this.time);
				return _Result;
			}
		}

		public partial class validUntilChoice : Asn1.Construct
		{
			public enum _Options
			{
				explicitTermination,
				time,
				unchanged
			}

			public _Options _choice;
			public object explicitTermination;
			public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time time;
			public object unchanged;

			public static validUntilChoice Create(Asn1F.AsnReader Reader)
			{
				validUntilChoice _Result = new validUntilChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.explicitTermination = ReadNullExplicit(Reader, 0);
						this._choice = _Options.explicitTermination;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.time = ReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time>(Reader, 1);
						this._choice = _Options.time;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.unchanged = ReadNullExplicit(Reader, 2);
						this._choice = _Options.unchanged;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out validUntilChoice _Result)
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
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new validUntilChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.explicitTermination:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.time:
						if (!(this.time is null))
							WriteConstructExplicit(Writer, 1, this.time);
						break;

					case _Options.unchanged:
						WriteNullExplicit(Writer, 2);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is validUntilChoice _Typed)) return false;
				if (this.GetType() == typeof(validUntilChoice) && Object.GetType() != typeof(validUntilChoice)) return Object.Equals(this);
				if (!AreEqual(this.explicitTermination, _Typed.explicitTermination)) return false;
				if (!AreEqual(this.time, _Typed.time)) return false;
				if (!AreEqual(this.unchanged, _Typed.unchanged)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.explicitTermination);
				_Result ^= _Result << 5 ^ CalcHashCode(this.time);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unchanged);
				return _Result;
			}
		}

		public validFromChoice validFrom = new ModifiedValidity.validFromChoice() { _choice = ModifiedValidity.validFromChoice._Options.now, now = null };
		public validUntilChoice validUntil = new ModifiedValidity.validUntilChoice() { _choice = ModifiedValidity.validUntilChoice._Options.unchanged, unchanged = null };

		public static ModifiedValidity Create(Asn1F.AsnReader Reader)
		{
			ModifiedValidity _Result = new ModifiedValidity();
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
			TryReadConstructExplicit<validFromChoice>(Reader, 0, this.validFrom, out this.validFrom);
			TryReadConstructExplicit<validUntilChoice>(Reader, 1, this.validUntil, out this.validUntil);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifiedValidity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifiedValidity();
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
				if (!(this.validFrom is null) && !AreEqual(this.validFrom, new ModifiedValidity.validFromChoice() { _choice = ModifiedValidity.validFromChoice._Options.now, now = null }))
					WriteConstructExplicit(Writer, 0, this.validFrom);
				if (!(this.validUntil is null) && !AreEqual(this.validUntil, new ModifiedValidity.validUntilChoice() { _choice = ModifiedValidity.validUntilChoice._Options.unchanged, unchanged = null }))
					WriteConstructExplicit(Writer, 1, this.validUntil);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifiedValidity _Typed)) return false;
			if (this.GetType() == typeof(ModifiedValidity) && Object.GetType() != typeof(ModifiedValidity)) return Object.Equals(this);
			if (!AreEqual(this.validFrom, _Typed.validFrom)) return false;
			if (!AreEqual(this.validUntil, _Typed.validUntil)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.validFrom);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validUntil);
			return _Result;
		}
	}

	public partial class ModifyOperationalBindingResult : Asn1.Construct
	{
		public partial class @protectedChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ModifyOperationalBindingResultData toBeSigned;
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
					this.toBeSigned = ModifyOperationalBindingResultData.Create(Reader);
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
			public ModifyOperationalBindingResultData unsigned;
			public signedSeq signed;

			public static @protectedChoice Create(Asn1F.AsnReader Reader)
			{
				@protectedChoice _Result = new @protectedChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
						this.unsigned = ModifyOperationalBindingResultData.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out @protectedChoice _Result)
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

				_Result = new @protectedChoice();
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
				if (!(Object is @protectedChoice _Typed)) return false;
				if (this.GetType() == typeof(@protectedChoice) && Object.GetType() != typeof(@protectedChoice)) return Object.Equals(this);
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
			@protected
		}

		public _Options _choice;
		public object @null;
		public @protectedChoice @protected;

		public static ModifyOperationalBindingResult Create(Asn1F.AsnReader Reader)
		{
			ModifyOperationalBindingResult _Result = new ModifyOperationalBindingResult();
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

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.@protected = ReadConstructExplicit<@protectedChoice>(Reader, 1);
					this._choice = _Options.@protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyOperationalBindingResult _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ModifyOperationalBindingResult();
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

				case _Options.@protected:
					if (!(this.@protected is null))
						WriteConstructExplicit(Writer, 1, this.@protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyOperationalBindingResult _Typed)) return false;
			if (this.GetType() == typeof(ModifyOperationalBindingResult) && Object.GetType() != typeof(ModifyOperationalBindingResult)) return Object.Equals(this);
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			if (!AreEqual(this.@protected, _Typed.@protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@protected);
			return _Result;
		}
	}

	public partial class ModifyOperationalBindingResultData : Asn1.Construct
	{
		public OperationalBindingID newBindingID;
		public Asn1.ObjectId bindingType;
		public IOPERATIONAL_BINDING_Agreement newAgreement;
		public byte[] _rawnewAgreement;
		public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity valid;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ModifyOperationalBindingResultData Create(Asn1F.AsnReader Reader)
		{
			ModifyOperationalBindingResultData _Result = new ModifyOperationalBindingResultData();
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
			this.newBindingID = OperationalBindingID.Create(Reader);
			this.bindingType = ReadObjectId(Reader);
			this._rawnewAgreement = ReadEncoded(Reader);
			Waher.Security.PKCS.Certificates.OperationalBindingManagement.Validity.TryCreate(Reader, out this.valid);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize2)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}

			this.newAgreement = DecodeIdentifiable<IOPERATIONAL_BINDING_Agreement>(this.bindingType, this._rawnewAgreement, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyOperationalBindingResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyOperationalBindingResultData();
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
				this.newBindingID.Write(Writer);
				WriteObjectId(Writer, this.bindingType);
				WriteEncoded(Writer, EncodeIdentifiable(this.newAgreement, this._rawnewAgreement, Writer.RuleSet));
				if (!(this.valid is null))
					this.valid.Write(Writer);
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
			if (!(Object is ModifyOperationalBindingResultData _Typed)) return false;
			if (this.GetType() == typeof(ModifyOperationalBindingResultData) && Object.GetType() != typeof(ModifyOperationalBindingResultData)) return Object.Equals(this);
			if (!AreEqual(this.newBindingID, _Typed.newBindingID)) return false;
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqualIdentifiable(this.newAgreement, this._rawnewAgreement, _Typed.newAgreement, _Typed._rawnewAgreement)) return false;
			if (!AreEqual(this.valid, _Typed.valid)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.newBindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.valid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class terminateOperationalBinding : OPERATION
	{
		public terminateOperationalBinding()
		{
			this.ArgumentType = new TerminateOperationalBindingArgument();
			this.ResultType = new TerminateOperationalBindingResult();
			this.Errors = new ERROR[] { new operationalBindingError(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_op_terminateOperationalBinding;
		}

		public new static terminateOperationalBinding Create(Asn1F.AsnReader Reader)
		{
			terminateOperationalBinding _Result = new terminateOperationalBinding();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out terminateOperationalBinding _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new terminateOperationalBinding();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TerminateOperationalBindingArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public TerminateOperationalBindingArgumentData toBeSigned;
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
				this.toBeSigned = TerminateOperationalBindingArgumentData.Create(Reader);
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
		public TerminateOperationalBindingArgumentData unsigned;
		public signedSeq signed;

		public static TerminateOperationalBindingArgument Create(Asn1F.AsnReader Reader)
		{
			TerminateOperationalBindingArgument _Result = new TerminateOperationalBindingArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = TerminateOperationalBindingArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out TerminateOperationalBindingArgument _Result)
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

			_Result = new TerminateOperationalBindingArgument();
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
			if (!(Object is TerminateOperationalBindingArgument _Typed)) return false;
			if (this.GetType() == typeof(TerminateOperationalBindingArgument) && Object.GetType() != typeof(TerminateOperationalBindingArgument)) return Object.Equals(this);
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

	public partial class TerminateOperationalBindingArgumentData : Asn1.Construct
	{
		public partial class initiatorChoice : Asn1.Construct
		{
			public enum _Options
			{
				symmetric,
				roleA_initiates,
				roleB_initiates
			}

			public _Options _choice;
			public object symmetric;
			public object roleA_initiates;
			public object roleB_initiates;

			public static initiatorChoice Create(Asn1F.AsnReader Reader)
			{
				initiatorChoice _Result = new initiatorChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 162: // CONTEXT SPECIFIC [2], constructed
						this.symmetric = ReadAnyExplicit(Reader, 2);
						this._choice = _Options.symmetric;
						break;

					case 163: // CONTEXT SPECIFIC [3], constructed
						this.roleA_initiates = ReadAnyExplicit(Reader, 3);
						this._choice = _Options.roleA_initiates;
						break;

					case 164: // CONTEXT SPECIFIC [4], constructed
						this.roleB_initiates = ReadAnyExplicit(Reader, 4);
						this._choice = _Options.roleB_initiates;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out initiatorChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 162:
					case 163:
					case 164:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new initiatorChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.symmetric:
						if (!(this.symmetric is null))
							WriteAnyExplicit(Writer, 2, this.symmetric);
						break;

					case _Options.roleA_initiates:
						if (!(this.roleA_initiates is null))
							WriteAnyExplicit(Writer, 3, this.roleA_initiates);
						break;

					case _Options.roleB_initiates:
						if (!(this.roleB_initiates is null))
							WriteAnyExplicit(Writer, 4, this.roleB_initiates);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is initiatorChoice _Typed)) return false;
				if (this.GetType() == typeof(initiatorChoice) && Object.GetType() != typeof(initiatorChoice)) return Object.Equals(this);
				if (!AreEqual(this.symmetric, _Typed.symmetric)) return false;
				if (!AreEqual(this.roleA_initiates, _Typed.roleA_initiates)) return false;
				if (!AreEqual(this.roleB_initiates, _Typed.roleB_initiates)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.symmetric);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleA_initiates);
				_Result ^= _Result << 5 ^ CalcHashCode(this.roleB_initiates);
				return _Result;
			}
		}

		public Asn1.ObjectId bindingType;
		public OperationalBindingID bindingID;
		public initiatorChoice initiator;
		public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time terminateAt;
		public SecurityParameters securityParameters;

		public static TerminateOperationalBindingArgumentData Create(Asn1F.AsnReader Reader)
		{
			TerminateOperationalBindingArgumentData _Result = new TerminateOperationalBindingArgumentData();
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
			this.bindingType = ReadObjectIdExplicit(Reader, 0);
			this.bindingID = ReadConstructExplicit<OperationalBindingID>(Reader, 1);
			initiatorChoice.TryCreate(Reader, out this.initiator);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time>(Reader, 5, this.terminateAt, out this.terminateAt);
			TryReadConstructExplicit<SecurityParameters>(Reader, 6, this.securityParameters, out this.securityParameters);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TerminateOperationalBindingArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TerminateOperationalBindingArgumentData();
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
				WriteObjectIdExplicit(Writer, 0, this.bindingType);
				WriteConstructExplicit(Writer, 1, this.bindingID);
				if (!(this.initiator is null))
					this.initiator.Write(Writer);
				if (!(this.terminateAt is null))
					WriteConstructExplicit(Writer, 5, this.terminateAt);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 6, this.securityParameters);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TerminateOperationalBindingArgumentData _Typed)) return false;
			if (this.GetType() == typeof(TerminateOperationalBindingArgumentData) && Object.GetType() != typeof(TerminateOperationalBindingArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqual(this.bindingID, _Typed.bindingID)) return false;
			if (!AreEqual(this.initiator, _Typed.initiator)) return false;
			if (!AreEqual(this.terminateAt, _Typed.terminateAt)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.initiator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.terminateAt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			return _Result;
		}
	}

	public partial class TerminateOperationalBindingResult : Asn1.Construct
	{
		public partial class @protectedChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public TerminateOperationalBindingResultData toBeSigned;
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
					this.toBeSigned = TerminateOperationalBindingResultData.Create(Reader);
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
			public TerminateOperationalBindingResultData unsigned;
			public signedSeq signed;

			public static @protectedChoice Create(Asn1F.AsnReader Reader)
			{
				@protectedChoice _Result = new @protectedChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
						this.unsigned = TerminateOperationalBindingResultData.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out @protectedChoice _Result)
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

				_Result = new @protectedChoice();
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
				if (!(Object is @protectedChoice _Typed)) return false;
				if (this.GetType() == typeof(@protectedChoice) && Object.GetType() != typeof(@protectedChoice)) return Object.Equals(this);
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
			@protected
		}

		public _Options _choice;
		public object @null;
		public @protectedChoice @protected;

		public static TerminateOperationalBindingResult Create(Asn1F.AsnReader Reader)
		{
			TerminateOperationalBindingResult _Result = new TerminateOperationalBindingResult();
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

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.@protected = ReadConstructExplicit<@protectedChoice>(Reader, 1);
					this._choice = _Options.@protected;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TerminateOperationalBindingResult _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 5:
				case 161:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new TerminateOperationalBindingResult();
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

				case _Options.@protected:
					if (!(this.@protected is null))
						WriteConstructExplicit(Writer, 1, this.@protected);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TerminateOperationalBindingResult _Typed)) return false;
			if (this.GetType() == typeof(TerminateOperationalBindingResult) && Object.GetType() != typeof(TerminateOperationalBindingResult)) return Object.Equals(this);
			if (!AreEqual(this.@null, _Typed.@null)) return false;
			if (!AreEqual(this.@protected, _Typed.@protected)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@null);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@protected);
			return _Result;
		}
	}

	public partial class TerminateOperationalBindingResultData : Asn1.Construct
	{
		public OperationalBindingID bindingID;
		public Asn1.ObjectId bindingType;
		public System.DateTimeOffset? terminateAt;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static TerminateOperationalBindingResultData Create(Asn1F.AsnReader Reader)
		{
			TerminateOperationalBindingResultData _Result = new TerminateOperationalBindingResultData();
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
			this.bindingID = OperationalBindingID.Create(Reader);
			this.bindingType = ReadObjectId(Reader);
			TryReadGeneralizedTime(Reader, this.terminateAt, out this.terminateAt);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out TerminateOperationalBindingResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TerminateOperationalBindingResultData();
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
				this.bindingID.Write(Writer);
				WriteObjectId(Writer, this.bindingType);
				if (this.terminateAt.HasValue)
					WriteGeneralizedTime(Writer, this.terminateAt.Value);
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
			if (!(Object is TerminateOperationalBindingResultData _Typed)) return false;
			if (this.GetType() == typeof(TerminateOperationalBindingResultData) && Object.GetType() != typeof(TerminateOperationalBindingResultData)) return Object.Equals(this);
			if (!AreEqual(this.bindingID, _Typed.bindingID)) return false;
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqual(this.terminateAt, _Typed.terminateAt)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.terminateAt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class operationalBindingError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public OpBindingErrorParam toBeSigned;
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
					this.toBeSigned = OpBindingErrorParam.Create(Reader);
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
			public OpBindingErrorParam unsigned;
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
						this.unsigned = OpBindingErrorParam.Create(Reader);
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

		public operationalBindingError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_err_operationalBindingError;
		}

		public new static operationalBindingError Create(Asn1F.AsnReader Reader)
		{
			operationalBindingError _Result = new operationalBindingError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out operationalBindingError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new operationalBindingError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class OpBindingErrorParam : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum problemEnum
		{
			invalidID = 0,
			duplicateID = 1,
			unsupportedBindingType = 2,
			notAllowedForRole = 3,
			parametersMissing = 4,
			roleAssignment = 5,
			invalidStartTime = 6,
			invalidEndTime = 7,
			invalidAgreement = 8,
			currentlyNotDecidable = 9,
			modificationNotAllowed = 10,
			invalidBindingType = 11,
			invalidNewID = 12
		}

		public problemEnum problem;
		public Asn1.ObjectId bindingType;
		public IOPERATIONAL_BINDING_Agreement agreementProposal;
		public byte[] _rawagreementProposal;
		public Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time retryAt;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static OpBindingErrorParam Create(Asn1F.AsnReader Reader)
		{
			OpBindingErrorParam _Result = new OpBindingErrorParam();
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
			this.problem = ReadEnumerationExplicit<problemEnum>(Reader, 0);
			TryReadObjectIdExplicit(Reader, 1, this.bindingType, out this.bindingType);
			TryReadEncodedExplicit(Reader, 2, this._rawagreementProposal, out this._rawagreementProposal);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.OperationalBindingManagement.Time>(Reader, 3, this.retryAt, out this.retryAt);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize4)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}

			this.agreementProposal = DecodeIdentifiable<IOPERATIONAL_BINDING_Agreement>(this.bindingType, this._rawagreementProposal, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OpBindingErrorParam _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OpBindingErrorParam();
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
				WriteEnumerationExplicit(Writer, 0, this.problem);
				if (!(this.bindingType is null))
					WriteObjectIdExplicit(Writer, 1, this.bindingType);
				if (!(this.agreementProposal is null) || !(this._rawagreementProposal is null))
					WriteEncodedExplicit(Writer, 2, EncodeIdentifiable(this.agreementProposal, this._rawagreementProposal, Writer.RuleSet));
				if (!(this.retryAt is null))
					WriteConstructExplicit(Writer, 3, this.retryAt);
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
			if (!(Object is OpBindingErrorParam _Typed)) return false;
			if (this.GetType() == typeof(OpBindingErrorParam) && Object.GetType() != typeof(OpBindingErrorParam)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			if (!AreEqual(this.bindingType, _Typed.bindingType)) return false;
			if (!AreEqualIdentifiable(this.agreementProposal, this._rawagreementProposal, _Typed.agreementProposal, _Typed._rawagreementProposal)) return false;
			if (!AreEqual(this.retryAt, _Typed.retryAt)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.bindingType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.retryAt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
