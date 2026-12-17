using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Things.Snmp.Snmp1.RFC1155_SMI;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Things\Waher.Things.Snmp\Snmp1\Asn1\RFC1157-SNMP.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Things.Snmp.Snmp1.RFC1157_SNMP
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet time_stampInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, 4294967295);
	}

	public partial class Message : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			version_1 = 0
		}

		public versionEnum version;
		public byte[] community;
		public object data;

		public static Message Create(Asn1F.AsnReader Reader)
		{
			Message _Result = new Message();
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
			this.version = ReadEnumeration<versionEnum>(Reader);
			this.community = ReadOctetString(Reader);
			this.data = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Message _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Message();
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
				WriteInteger(Writer, (long)this.version);
				WriteOctetString(Writer, this.community);
				WriteAny(Writer, this.data);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Message _Typed)) return false;
			if (this.GetType() == typeof(Message) && Object.GetType() != typeof(Message)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.community, _Typed.community)) return false;
			if (!AreEqual(this.data, _Typed.data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.community);
			_Result ^= _Result << 5 ^ CalcHashCode(this.data);
			return _Result;
		}
	}

	public partial class PDUs : Asn1.Construct
	{
		public enum _Options
		{
			get_request,
			get_next_request,
			get_response,
			set_request,
			trap
		}

		public _Options _choice;
		public PDU get_request;
		public PDU get_next_request;
		public PDU get_response;
		public PDU set_request;
		public Trap_PDU trap;

		public static PDUs Create(Asn1F.AsnReader Reader)
		{
			PDUs _Result = new PDUs();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.get_request = ReadConstructImplicit<PDU>(Reader, 0);
					this._choice = _Options.get_request;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.get_next_request = ReadConstructImplicit<PDU>(Reader, 1);
					this._choice = _Options.get_next_request;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.get_response = ReadConstructImplicit<PDU>(Reader, 2);
					this._choice = _Options.get_response;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.set_request = ReadConstructImplicit<PDU>(Reader, 3);
					this._choice = _Options.set_request;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.trap = Trap_PDU.Create(Reader);
					this._choice = _Options.trap;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PDUs _Result)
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
				case 164:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PDUs();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.get_request:
					if (!(this.get_request is null))
						WriteConstructImplicit(Writer, 0, this.get_request);
					break;

				case _Options.get_next_request:
					if (!(this.get_next_request is null))
						WriteConstructImplicit(Writer, 1, this.get_next_request);
					break;

				case _Options.get_response:
					if (!(this.get_response is null))
						WriteConstructImplicit(Writer, 2, this.get_response);
					break;

				case _Options.set_request:
					if (!(this.set_request is null))
						WriteConstructImplicit(Writer, 3, this.set_request);
					break;

				case _Options.trap:
					if (!(this.trap is null))
						this.trap.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PDUs _Typed)) return false;
			if (this.GetType() == typeof(PDUs) && Object.GetType() != typeof(PDUs)) return Object.Equals(this);
			if (!AreEqual(this.get_request, _Typed.get_request)) return false;
			if (!AreEqual(this.get_next_request, _Typed.get_next_request)) return false;
			if (!AreEqual(this.get_response, _Typed.get_response)) return false;
			if (!AreEqual(this.set_request, _Typed.set_request)) return false;
			if (!AreEqual(this.trap, _Typed.trap)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.get_request);
			_Result ^= _Result << 5 ^ CalcHashCode(this.get_next_request);
			_Result ^= _Result << 5 ^ CalcHashCode(this.get_response);
			_Result ^= _Result << 5 ^ CalcHashCode(this.set_request);
			_Result ^= _Result << 5 ^ CalcHashCode(this.trap);
			return _Result;
		}
	}

	public partial class PDU : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum error_statusEnum : long
		{
			noError = 0,
			tooBig = 1,
			noSuchName = 2,
			badValue = 3,
			readOnly = 4,
			genErr = 5
		}

		public System.Numerics.BigInteger request_id;
		public error_statusEnum error_status;
		public System.Numerics.BigInteger error_index;
		public VarBind[] variable_bindings;

		public static PDU Create(Asn1F.AsnReader Reader)
		{
			PDU _Result = new PDU();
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
			this.request_id = ReadInteger(Reader);
			this.error_status = ReadEnumeration<error_statusEnum>(Reader);
			this.error_index = ReadInteger(Reader);
			this.variable_bindings = ReadSequenceOf<VarBind>(Reader, (Asn1F.AsnReader _Reader1, out VarBind _Item1) => VarBind.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PDU _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PDU();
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
				WriteInteger(Writer, this.request_id);
				WriteInteger(Writer, (long)this.error_status);
				WriteInteger(Writer, this.error_index);
				WriteArray(Writer, this.variable_bindings, (Asn1F.AsnWriter _Writer1, VarBind _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PDU _Typed)) return false;
			if (this.GetType() == typeof(PDU) && Object.GetType() != typeof(PDU)) return Object.Equals(this);
			if (!AreEqual(this.request_id, _Typed.request_id)) return false;
			if (!AreEqual(this.error_status, _Typed.error_status)) return false;
			if (!AreEqual(this.error_index, _Typed.error_index)) return false;
			if (!AreEqual(this.variable_bindings, _Typed.variable_bindings)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.request_id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error_status);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error_index);
			_Result ^= _Result << 5 ^ CalcHashCode(this.variable_bindings);
			return _Result;
		}
	}

	public partial class Trap_PDU : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum generic_trapEnum : long
		{
			coldStart = 0,
			warmStart = 1,
			linkDown = 2,
			linkUp = 3,
			authenticationFailure = 4,
			egpNeighborLoss = 5,
			enterpriseSpecific = 6
		}

		public Asn1.ObjectId enterprise;
		public NetworkAddress agent_addr;
		public generic_trapEnum generic_trap;
		public System.Numerics.BigInteger specific_trap;
		public System.Numerics.BigInteger time_stamp;
		public VarBind[] variable_bindings;

		public static Trap_PDU Create(Asn1F.AsnReader Reader)
		{
			Trap_PDU _Result = new Trap_PDU();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 4, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.enterprise = ReadObjectId(Reader);
			this.agent_addr = NetworkAddress.Create(Reader);
			this.generic_trap = ReadEnumeration<generic_trapEnum>(Reader);
			this.specific_trap = ReadInteger(Reader);
			this.time_stamp = ReadIntegerImplicit(Reader, ApplicationTag(3));
			if (!(Asn1.Construct.CheckInSet(this.time_stamp, _DefinedValues.time_stampInSet)))
				throw new Asn1F.AsnContentException("time_stamp out of bounds.");
			this.variable_bindings = ReadSequenceOf<VarBind>(Reader, (Asn1F.AsnReader _Reader1, out VarBind _Item1) => VarBind.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Trap_PDU _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 4)))
			{
				_Result = null;
				return false;
			}

			_Result = new Trap_PDU();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 4, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteObjectId(Writer, this.enterprise);
				this.agent_addr.Write(Writer);
				WriteInteger(Writer, (long)this.generic_trap);
				WriteInteger(Writer, this.specific_trap);
				if (!(Asn1.Construct.CheckInSet(this.time_stamp, _DefinedValues.time_stampInSet)))
					throw new Asn1F.AsnContentException("time_stamp out of bounds.");
				WriteIntegerImplicit(Writer, ApplicationTag(3), this.time_stamp);
				WriteArray(Writer, this.variable_bindings, (Asn1F.AsnWriter _Writer1, VarBind _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Trap_PDU _Typed)) return false;
			if (this.GetType() == typeof(Trap_PDU) && Object.GetType() != typeof(Trap_PDU)) return Object.Equals(this);
			if (!AreEqual(this.enterprise, _Typed.enterprise)) return false;
			if (!AreEqual(this.agent_addr, _Typed.agent_addr)) return false;
			if (!AreEqual(this.generic_trap, _Typed.generic_trap)) return false;
			if (!AreEqual(this.specific_trap, _Typed.specific_trap)) return false;
			if (!AreEqual(this.time_stamp, _Typed.time_stamp)) return false;
			if (!AreEqual(this.variable_bindings, _Typed.variable_bindings)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.enterprise);
			_Result ^= _Result << 5 ^ CalcHashCode(this.agent_addr);
			_Result ^= _Result << 5 ^ CalcHashCode(this.generic_trap);
			_Result ^= _Result << 5 ^ CalcHashCode(this.specific_trap);
			_Result ^= _Result << 5 ^ CalcHashCode(this.time_stamp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.variable_bindings);
			return _Result;
		}
	}

	public partial class VarBind : Asn1.Construct
	{
		public Asn1.ObjectId name;
		public ObjectSyntax @value;

		public static VarBind Create(Asn1F.AsnReader Reader)
		{
			VarBind _Result = new VarBind();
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
			this.name = ReadObjectId(Reader);
			this.@value = ObjectSyntax.Create(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out VarBind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new VarBind();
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
				WriteObjectId(Writer, this.name);
				this.@value.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is VarBind _Typed)) return false;
			if (this.GetType() == typeof(VarBind) && Object.GetType() != typeof(VarBind)) return Object.Equals(this);
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.@value, _Typed.@value)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
