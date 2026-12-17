using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.OperationalBindingManagement;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\CommonProtocolSpecification.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.CommonProtocolSpecification
{
	public static partial class _DefinedValues
	{
		public static readonly Code id_opcode_read = new Code() { _choice = Code._Options.local, local = 1 };
		public static readonly Code id_opcode_compare = new Code() { _choice = Code._Options.local, local = 2 };
		public static readonly Code id_opcode_abandon = new Code() { _choice = Code._Options.local, local = 3 };
		public static readonly Code id_opcode_list = new Code() { _choice = Code._Options.local, local = 4 };
		public static readonly Code id_opcode_search = new Code() { _choice = Code._Options.local, local = 5 };
		public static readonly Code id_opcode_addEntry = new Code() { _choice = Code._Options.local, local = 6 };
		public static readonly Code id_opcode_removeEntry = new Code() { _choice = Code._Options.local, local = 7 };
		public static readonly Code id_opcode_modifyEntry = new Code() { _choice = Code._Options.local, local = 8 };
		public static readonly Code id_opcode_modifyDN = new Code() { _choice = Code._Options.local, local = 9 };
		public static readonly Code id_opcode_changePassword = new Code() { _choice = Code._Options.local, local = 10 };
		public static readonly Code id_opcode_administerPassword = new Code() { _choice = Code._Options.local, local = 11 };
		public static readonly Code id_opcode_ldapTransport = new Code() { _choice = Code._Options.local, local = 12 };
		public static readonly Code id_opcode_linkedLDAP = new Code() { _choice = Code._Options.local, local = 13 };
		public static readonly Code id_opcode_requestShadowUpdate = new Code() { _choice = Code._Options.local, local = 1 };
		public static readonly Code id_opcode_updateShadow = new Code() { _choice = Code._Options.local, local = 2 };
		public static readonly Code id_opcode_coordinateShadowUpdate = new Code() { _choice = Code._Options.local, local = 3 };
		public static readonly Code id_op_establishOperationalBinding = new Code() { _choice = Code._Options.local, local = 100 };
		public static readonly Code id_op_modifyOperationalBinding = new Code() { _choice = Code._Options.local, local = 102 };
		public static readonly Code id_op_terminateOperationalBinding = new Code() { _choice = Code._Options.local, local = 101 };
		public static readonly Code id_errcode_attributeError = new Code() { _choice = Code._Options.local, local = 1 };
		public static readonly Code id_errcode_nameError = new Code() { _choice = Code._Options.local, local = 2 };
		public static readonly Code id_errcode_serviceError = new Code() { _choice = Code._Options.local, local = 3 };
		public static readonly Code id_errcode_referral = new Code() { _choice = Code._Options.local, local = 4 };
		public static readonly Code id_errcode_abandoned = new Code() { _choice = Code._Options.local, local = 5 };
		public static readonly Code id_errcode_securityError = new Code() { _choice = Code._Options.local, local = 6 };
		public static readonly Code id_errcode_abandonFailed = new Code() { _choice = Code._Options.local, local = 7 };
		public static readonly Code id_errcode_updateError = new Code() { _choice = Code._Options.local, local = 8 };
		public static readonly Code id_errcode_dsaReferral = new Code() { _choice = Code._Options.local, local = 9 };
		public static readonly Code id_errcode_shadowError = new Code() { _choice = Code._Options.local, local = 1 };
		public static readonly Code id_err_operationalBindingError = new Code() { _choice = Code._Options.local, local = 100 };
		public static OPERATION[] DOP_Invokable = new OPERATION[]
		{
			new establishOperationalBinding(),
			new modifyOperationalBinding(),
			new terminateOperationalBinding()
		};
		public static OPERATION[] DOP_Returnable = new OPERATION[]
		{
			new establishOperationalBinding(),
			new modifyOperationalBinding(),
			new terminateOperationalBinding()
		};
	}

	public partial class OPERATION : Asn1.Construct
	{
		public object ArgumentType;
		public object ResultType;
		public ERROR[] Errors;
		public Code operationCode;

		public OPERATION()
		{
		}

		public static OPERATION Create(Asn1F.AsnReader Reader)
		{
			OPERATION _Result = new OPERATION();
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
			TryReadAny(Reader, this.ArgumentType, out this.ArgumentType);
			TryReadAny(Reader, this.ResultType, out this.ResultType);
			TryReadSequenceOf<ERROR>(Reader, (Asn1F.AsnReader _Reader1, out ERROR _Item1) => ERROR.TryCreate(_Reader1, out _Item1), this.Errors, out this.Errors);
			Code.TryCreate(Reader, out this.operationCode);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OPERATION _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OPERATION();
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
				if (!(this.ArgumentType is null))
					WriteAny(Writer, this.ArgumentType);
				if (!(this.ResultType is null))
					WriteAny(Writer, this.ResultType);
				if (!(this.Errors is null))
					WriteArray(Writer, this.Errors, (Asn1F.AsnWriter _Writer1, ERROR _Item1) => _Item1.Write(_Writer1));
				if (!(this.operationCode is null))
					this.operationCode.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OPERATION _Typed)) return false;
			if (this.GetType() == typeof(OPERATION) && Object.GetType() != typeof(OPERATION)) return Object.Equals(this);
			if (!AreEqual(this.ArgumentType, _Typed.ArgumentType)) return false;
			if (!AreEqual(this.ResultType, _Typed.ResultType)) return false;
			if (!AreEqual(this.Errors, _Typed.Errors)) return false;
			if (!AreEqual(this.operationCode, _Typed.operationCode)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ArgumentType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ResultType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Errors);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationCode);
			return _Result;
		}
	}

	public partial class ERROR : Asn1.Construct
	{
		public object ParameterType;
		public Code errorCode;

		public ERROR()
		{
		}

		public static ERROR Create(Asn1F.AsnReader Reader)
		{
			ERROR _Result = new ERROR();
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
			this.ParameterType = ReadAny(Reader);
			Code.TryCreate(Reader, out this.errorCode);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ERROR _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ERROR();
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
				WriteAny(Writer, this.ParameterType);
				if (!(this.errorCode is null))
					this.errorCode.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ERROR _Typed)) return false;
			if (this.GetType() == typeof(ERROR) && Object.GetType() != typeof(ERROR)) return Object.Equals(this);
			if (!AreEqual(this.ParameterType, _Typed.ParameterType)) return false;
			if (!AreEqual(this.errorCode, _Typed.errorCode)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ParameterType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.errorCode);
			return _Result;
		}
	}

	public partial class Code : Asn1.Construct
	{
		public enum _Options
		{
			local,
			@global
		}

		public _Options _choice;
		public System.Numerics.BigInteger? local;
		public Asn1.ObjectId @global;

		public static Code Create(Asn1F.AsnReader Reader)
		{
			Code _Result = new Code();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 2: // Integer
					this.local = ReadInteger(Reader);
					this._choice = _Options.local;
					break;

				case 6: // ObjectIdentifier
					this.@global = ReadObjectId(Reader);
					this._choice = _Options.@global;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Code _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 2:
				case 6:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Code();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.local:
					if (this.local.HasValue)
						WriteInteger(Writer, this.local.Value);
					break;

				case _Options.@global:
					if (!(this.@global is null))
						WriteObjectId(Writer, this.@global);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Code _Typed)) return false;
			if (this.GetType() == typeof(Code) && Object.GetType() != typeof(Code)) return Object.Equals(this);
			if (!AreEqual(this.local, _Typed.local)) return false;
			if (!AreEqual(this.@global, _Typed.@global)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.local);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@global);
			return _Result;
		}
	}

	public partial class InvokeId : Asn1.Construct
	{
		public enum _Options
		{
			present,
			absent
		}

		public _Options _choice;
		public System.Numerics.BigInteger? present;
		public object absent;

		public static InvokeId Create(Asn1F.AsnReader Reader)
		{
			InvokeId _Result = new InvokeId();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 2: // Integer
					this.present = ReadInteger(Reader);
					this._choice = _Options.present;
					break;

				case 5: // Null
					this.absent = ReadNull(Reader);
					this._choice = _Options.absent;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out InvokeId _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 2:
				case 5:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new InvokeId();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.present:
					if (this.present.HasValue)
						WriteInteger(Writer, this.present.Value);
					break;

				case _Options.absent:
					WriteNull(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is InvokeId _Typed)) return false;
			if (this.GetType() == typeof(InvokeId) && Object.GetType() != typeof(InvokeId)) return Object.Equals(this);
			if (!AreEqual(this.present, _Typed.present)) return false;
			if (!AreEqual(this.absent, _Typed.absent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.present);
			_Result ^= _Result << 5 ^ CalcHashCode(this.absent);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
