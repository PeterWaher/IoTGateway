using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\Lightweight-Directory-Access-Protocol-V3.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3
{
	public static partial class _DefinedValues
	{
		public static readonly System.Numerics.BigInteger maxInt = 2147483647;
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 127);
		public static readonly Asn1.Construct.ISet referralSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet substringsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet andSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet orSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet sizeLimitInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3._DefinedValues.maxInt);
		public static readonly Asn1.Construct.ISet timeLimitInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3._DefinedValues.maxInt);
		public static readonly Asn1.Construct.ISet messageIDInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3._DefinedValues.maxInt);
		public static readonly Asn1.Construct.ISet searchResRefSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet abandonRequestInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3._DefinedValues.maxInt);
	}

	public partial class LDAPMessage : Asn1.Construct
	{
		public partial class protocolOpChoice : Asn1.Construct
		{
			public enum _Options
			{
				bindRequest,
				bindResponse,
				unbindRequest,
				searchRequest,
				searchResEntry,
				searchResDone,
				searchResRef,
				modifyRequest,
				modifyResponse,
				addRequest,
				addResponse,
				delRequest,
				delResponse,
				modDNRequest,
				modDNResponse,
				compareRequest,
				compareResponse,
				abandonRequest,
				extendedReq,
				extendedResp,
				intermediateResponse
			}

			public _Options _choice;
			public BindRequest bindRequest;
			public BindResponse bindResponse;
			public object unbindRequest;
			public SearchRequest searchRequest;
			public SearchResultEntry searchResEntry;
			public LDAPResult searchResDone;
			public byte[][] searchResRef;
			public ModifyRequest modifyRequest;
			public LDAPResult modifyResponse;
			public AddRequest addRequest;
			public LDAPResult addResponse;
			public byte[] delRequest;
			public LDAPResult delResponse;
			public ModifyDNRequest modDNRequest;
			public LDAPResult modDNResponse;
			public CompareRequest compareRequest;
			public LDAPResult compareResponse;
			public System.Numerics.BigInteger? abandonRequest;
			public ExtendedRequest extendedReq;
			public ExtendedResponse extendedResp;
			public IntermediateResponse intermediateResponse;

			public static protocolOpChoice Create(Asn1F.AsnReader Reader)
			{
				protocolOpChoice _Result = new protocolOpChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 96: // APPLICATION [0], constructed
						this.bindRequest = BindRequest.Create(Reader);
						this._choice = _Options.bindRequest;
						break;

					case 97: // APPLICATION [1], constructed
						this.bindResponse = BindResponse.Create(Reader);
						this._choice = _Options.bindResponse;
						break;

					case 66: // APPLICATION [2]
						this.unbindRequest = ReadNullImplicit(Reader, ApplicationTag(2));
						this._choice = _Options.unbindRequest;
						break;

					case 99: // APPLICATION [3], constructed
						this.searchRequest = SearchRequest.Create(Reader);
						this._choice = _Options.searchRequest;
						break;

					case 100: // APPLICATION [4], constructed
						this.searchResEntry = SearchResultEntry.Create(Reader);
						this._choice = _Options.searchResEntry;
						break;

					case 101: // APPLICATION [5], constructed
						this.searchResDone = ReadConstructImplicit<LDAPResult>(Reader, ApplicationTag(5));
						this._choice = _Options.searchResDone;
						break;

					case 115: // APPLICATION [19], constructed
						this.searchResRef = ReadArrayImplicit<byte[]>(Reader, ApplicationTag(19), (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.searchResRef, _DefinedValues.searchResRefSize)))
							throw new Asn1F.AsnContentException("searchResRef out of bounds.");
						this._choice = _Options.searchResRef;
						break;

					case 102: // APPLICATION [6], constructed
						this.modifyRequest = ModifyRequest.Create(Reader);
						this._choice = _Options.modifyRequest;
						break;

					case 103: // APPLICATION [7], constructed
						this.modifyResponse = ReadConstructImplicit<LDAPResult>(Reader, ApplicationTag(7));
						this._choice = _Options.modifyResponse;
						break;

					case 104: // APPLICATION [8], constructed
						this.addRequest = AddRequest.Create(Reader);
						this._choice = _Options.addRequest;
						break;

					case 105: // APPLICATION [9], constructed
						this.addResponse = ReadConstructImplicit<LDAPResult>(Reader, ApplicationTag(9));
						this._choice = _Options.addResponse;
						break;

					case 74: // APPLICATION [10]
					case 106: // APPLICATION [10], constructed
						this.delRequest = ReadOctetStringImplicit(Reader, ApplicationTag(10));
						this._choice = _Options.delRequest;
						break;

					case 107: // APPLICATION [11], constructed
						this.delResponse = ReadConstructImplicit<LDAPResult>(Reader, ApplicationTag(11));
						this._choice = _Options.delResponse;
						break;

					case 108: // APPLICATION [12], constructed
						this.modDNRequest = ModifyDNRequest.Create(Reader);
						this._choice = _Options.modDNRequest;
						break;

					case 109: // APPLICATION [13], constructed
						this.modDNResponse = ReadConstructImplicit<LDAPResult>(Reader, ApplicationTag(13));
						this._choice = _Options.modDNResponse;
						break;

					case 110: // APPLICATION [14], constructed
						this.compareRequest = CompareRequest.Create(Reader);
						this._choice = _Options.compareRequest;
						break;

					case 111: // APPLICATION [15], constructed
						this.compareResponse = ReadConstructImplicit<LDAPResult>(Reader, ApplicationTag(15));
						this._choice = _Options.compareResponse;
						break;

					case 80: // APPLICATION [16]
						this.abandonRequest = ReadIntegerImplicit(Reader, ApplicationTag(16));
						if (!(Asn1.Construct.CheckInSet(this.abandonRequest, _DefinedValues.abandonRequestInSet)))
							throw new Asn1F.AsnContentException("abandonRequest out of bounds.");
						this._choice = _Options.abandonRequest;
						break;

					case 119: // APPLICATION [23], constructed
						this.extendedReq = ExtendedRequest.Create(Reader);
						this._choice = _Options.extendedReq;
						break;

					case 120: // APPLICATION [24], constructed
						this.extendedResp = ExtendedResponse.Create(Reader);
						this._choice = _Options.extendedResp;
						break;

					case 121: // APPLICATION [25], constructed
						this.intermediateResponse = IntermediateResponse.Create(Reader);
						this._choice = _Options.intermediateResponse;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out protocolOpChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 66:
					case 74:
					case 80:
					case 96:
					case 97:
					case 99:
					case 100:
					case 101:
					case 102:
					case 103:
					case 104:
					case 105:
					case 106:
					case 107:
					case 108:
					case 109:
					case 110:
					case 111:
					case 115:
					case 119:
					case 120:
					case 121:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new protocolOpChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.bindRequest:
						if (!(this.bindRequest is null))
							this.bindRequest.Write(Writer);
						break;

					case _Options.bindResponse:
						if (!(this.bindResponse is null))
							this.bindResponse.Write(Writer);
						break;

					case _Options.unbindRequest:
						WriteNullImplicit(Writer, ApplicationTag(2));
						break;

					case _Options.searchRequest:
						if (!(this.searchRequest is null))
							this.searchRequest.Write(Writer);
						break;

					case _Options.searchResEntry:
						if (!(this.searchResEntry is null))
							this.searchResEntry.Write(Writer);
						break;

					case _Options.searchResDone:
						if (!(this.searchResDone is null))
							WriteConstructImplicit(Writer, ApplicationTag(5), this.searchResDone);
						break;

					case _Options.searchResRef:
						if (!(Asn1.Construct.CheckSize(this.searchResRef, _DefinedValues.searchResRefSize)))
							throw new Asn1F.AsnContentException("searchResRef out of bounds.");
						if (!(this.searchResRef is null))
							WriteArrayImplicit(Writer, ApplicationTag(19), this.searchResRef, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
						break;

					case _Options.modifyRequest:
						if (!(this.modifyRequest is null))
							this.modifyRequest.Write(Writer);
						break;

					case _Options.modifyResponse:
						if (!(this.modifyResponse is null))
							WriteConstructImplicit(Writer, ApplicationTag(7), this.modifyResponse);
						break;

					case _Options.addRequest:
						if (!(this.addRequest is null))
							this.addRequest.Write(Writer);
						break;

					case _Options.addResponse:
						if (!(this.addResponse is null))
							WriteConstructImplicit(Writer, ApplicationTag(9), this.addResponse);
						break;

					case _Options.delRequest:
						if (!(this.delRequest is null))
							WriteOctetStringImplicit(Writer, ApplicationTag(10), this.delRequest);
						break;

					case _Options.delResponse:
						if (!(this.delResponse is null))
							WriteConstructImplicit(Writer, ApplicationTag(11), this.delResponse);
						break;

					case _Options.modDNRequest:
						if (!(this.modDNRequest is null))
							this.modDNRequest.Write(Writer);
						break;

					case _Options.modDNResponse:
						if (!(this.modDNResponse is null))
							WriteConstructImplicit(Writer, ApplicationTag(13), this.modDNResponse);
						break;

					case _Options.compareRequest:
						if (!(this.compareRequest is null))
							this.compareRequest.Write(Writer);
						break;

					case _Options.compareResponse:
						if (!(this.compareResponse is null))
							WriteConstructImplicit(Writer, ApplicationTag(15), this.compareResponse);
						break;

					case _Options.abandonRequest:
						if (!(Asn1.Construct.CheckInSet(this.abandonRequest, _DefinedValues.abandonRequestInSet)))
							throw new Asn1F.AsnContentException("abandonRequest out of bounds.");
						if (this.abandonRequest.HasValue)
							WriteIntegerImplicit(Writer, ApplicationTag(16), this.abandonRequest.Value);
						break;

					case _Options.extendedReq:
						if (!(this.extendedReq is null))
							this.extendedReq.Write(Writer);
						break;

					case _Options.extendedResp:
						if (!(this.extendedResp is null))
							this.extendedResp.Write(Writer);
						break;

					case _Options.intermediateResponse:
						if (!(this.intermediateResponse is null))
							this.intermediateResponse.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is protocolOpChoice _Typed)) return false;
				if (this.GetType() == typeof(protocolOpChoice) && Object.GetType() != typeof(protocolOpChoice)) return Object.Equals(this);
				if (!AreEqual(this.bindRequest, _Typed.bindRequest)) return false;
				if (!AreEqual(this.bindResponse, _Typed.bindResponse)) return false;
				if (!AreEqual(this.unbindRequest, _Typed.unbindRequest)) return false;
				if (!AreEqual(this.searchRequest, _Typed.searchRequest)) return false;
				if (!AreEqual(this.searchResEntry, _Typed.searchResEntry)) return false;
				if (!AreEqual(this.searchResDone, _Typed.searchResDone)) return false;
				if (!AreEqual(this.searchResRef, _Typed.searchResRef)) return false;
				if (!AreEqual(this.modifyRequest, _Typed.modifyRequest)) return false;
				if (!AreEqual(this.modifyResponse, _Typed.modifyResponse)) return false;
				if (!AreEqual(this.addRequest, _Typed.addRequest)) return false;
				if (!AreEqual(this.addResponse, _Typed.addResponse)) return false;
				if (!AreEqual(this.delRequest, _Typed.delRequest)) return false;
				if (!AreEqual(this.delResponse, _Typed.delResponse)) return false;
				if (!AreEqual(this.modDNRequest, _Typed.modDNRequest)) return false;
				if (!AreEqual(this.modDNResponse, _Typed.modDNResponse)) return false;
				if (!AreEqual(this.compareRequest, _Typed.compareRequest)) return false;
				if (!AreEqual(this.compareResponse, _Typed.compareResponse)) return false;
				if (!AreEqual(this.abandonRequest, _Typed.abandonRequest)) return false;
				if (!AreEqual(this.extendedReq, _Typed.extendedReq)) return false;
				if (!AreEqual(this.extendedResp, _Typed.extendedResp)) return false;
				if (!AreEqual(this.intermediateResponse, _Typed.intermediateResponse)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.bindRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bindResponse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unbindRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.searchRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.searchResEntry);
				_Result ^= _Result << 5 ^ CalcHashCode(this.searchResDone);
				_Result ^= _Result << 5 ^ CalcHashCode(this.searchResRef);
				_Result ^= _Result << 5 ^ CalcHashCode(this.modifyRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.modifyResponse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.addRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.addResponse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.delRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.delResponse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.modDNRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.modDNResponse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.compareRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.compareResponse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.abandonRequest);
				_Result ^= _Result << 5 ^ CalcHashCode(this.extendedReq);
				_Result ^= _Result << 5 ^ CalcHashCode(this.extendedResp);
				_Result ^= _Result << 5 ^ CalcHashCode(this.intermediateResponse);
				return _Result;
			}
		}

		public System.Numerics.BigInteger messageID;
		public protocolOpChoice protocolOp;
		public Control[] controls;

		public static LDAPMessage Create(Asn1F.AsnReader Reader)
		{
			LDAPMessage _Result = new LDAPMessage();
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
			this.messageID = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.messageID, _DefinedValues.messageIDInSet)))
				throw new Asn1F.AsnContentException("messageID out of bounds.");
			this.protocolOp = protocolOpChoice.Create(Reader);
			TryReadArrayImplicit<Control>(Reader, 0, (Asn1F.AsnReader _Reader1, out Control _Item1) => Control.TryCreate(_Reader1, out _Item1), this.controls, out this.controls);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LDAPMessage _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new LDAPMessage();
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
				if (!(Asn1.Construct.CheckInSet(this.messageID, _DefinedValues.messageIDInSet)))
					throw new Asn1F.AsnContentException("messageID out of bounds.");
				WriteInteger(Writer, this.messageID);
				this.protocolOp.Write(Writer);
				if (!(this.controls is null))
					WriteArrayImplicit(Writer, 0, this.controls, (Asn1F.AsnWriter _Writer1, Control _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LDAPMessage _Typed)) return false;
			if (this.GetType() == typeof(LDAPMessage) && Object.GetType() != typeof(LDAPMessage)) return Object.Equals(this);
			if (!AreEqual(this.messageID, _Typed.messageID)) return false;
			if (!AreEqual(this.protocolOp, _Typed.protocolOp)) return false;
			if (!AreEqual(this.controls, _Typed.controls)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.messageID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolOp);
			_Result ^= _Result << 5 ^ CalcHashCode(this.controls);
			return _Result;
		}
	}

	public partial class AttributeValueAssertion : Asn1.Construct
	{
		public byte[] attributeDesc;
		public byte[] assertionValue;

		public static Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion _Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion();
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
			this.attributeDesc = ReadOctetString(Reader);
			this.assertionValue = ReadOctetString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion();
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
				WriteOctetString(Writer, this.attributeDesc);
				WriteOctetString(Writer, this.assertionValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeValueAssertion _Typed)) return false;
			if (this.GetType() == typeof(AttributeValueAssertion) && Object.GetType() != typeof(AttributeValueAssertion)) return Object.Equals(this);
			if (!AreEqual(this.attributeDesc, _Typed.attributeDesc)) return false;
			if (!AreEqual(this.assertionValue, _Typed.assertionValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeDesc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.assertionValue);
			return _Result;
		}
	}

	public partial class PartialAttribute : Asn1.Construct
	{
		public byte[] type;
		public byte[][] vals;

		public static PartialAttribute Create(Asn1F.AsnReader Reader)
		{
			PartialAttribute _Result = new PartialAttribute();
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
			this.type = ReadOctetString(Reader);
			this.vals = ReadSetOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PartialAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PartialAttribute();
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
				WriteOctetString(Writer, this.type);
				WriteSetOf(Writer, this.vals, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PartialAttribute _Typed)) return false;
			if (this.GetType() == typeof(PartialAttribute) && Object.GetType() != typeof(PartialAttribute)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.vals, _Typed.vals)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.vals);
			return _Result;
		}
	}

	public partial class LDAPResult : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum resultCodeEnum
		{
			success = 0,
			operationsError = 1,
			protocolError = 2,
			timeLimitExceeded = 3,
			sizeLimitExceeded = 4,
			compareFalse = 5,
			compareTrue = 6,
			authMethodNotSupported = 7,
			strongerAuthRequired = 8,
			referral = 10,
			adminLimitExceeded = 11,
			unavailableCriticalExtension = 12,
			confidentialityRequired = 13,
			saslBindInProgress = 14,
			noSuchAttribute = 16,
			undefinedAttributeType = 17,
			inappropriateMatching = 18,
			constraintViolation = 19,
			attributeOrValueExists = 20,
			invalidAttributeSyntax = 21,
			noSuchObject = 32,
			aliasProblem = 33,
			invalidDNSyntax = 34,
			aliasDereferencingProblem = 36,
			inappropriateAuthentication = 48,
			invalidCredentials = 49,
			insufficientAccessRights = 50,
			busy = 51,
			unavailable = 52,
			unwillingToPerform = 53,
			loopDetect = 54,
			namingViolation = 64,
			objectClassViolation = 65,
			notAllowedOnNonLeaf = 66,
			notAllowedOnRDN = 67,
			entryAlreadyExists = 68,
			objectClassModsProhibited = 69,
			affectsMultipleDSAs = 71,
			other = 80
		}

		public resultCodeEnum resultCode;
		public byte[] matchedDN;
		public byte[] diagnosticMessage;
		public byte[][] referral;

		public static LDAPResult Create(Asn1F.AsnReader Reader)
		{
			LDAPResult _Result = new LDAPResult();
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
			this.resultCode = ReadEnumeration<resultCodeEnum>(Reader);
			this.matchedDN = ReadOctetString(Reader);
			this.diagnosticMessage = ReadOctetString(Reader);
			TryReadArrayImplicit<byte[]>(Reader, 3, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1), this.referral, out this.referral);
			if (!(this.referral is null))
			{
				if (!(Asn1.Construct.CheckSize(this.referral, _DefinedValues.referralSize)))
					throw new Asn1F.AsnContentException("referral out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LDAPResult _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new LDAPResult();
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
				WriteEnumeration(Writer, this.resultCode);
				WriteOctetString(Writer, this.matchedDN);
				WriteOctetString(Writer, this.diagnosticMessage);
				if (!(this.referral is null))
				{
					if (!(Asn1.Construct.CheckSize(this.referral, _DefinedValues.referralSize)))
						throw new Asn1F.AsnContentException("referral out of bounds.");
				}
				if (!(this.referral is null))
					WriteArrayImplicit(Writer, 3, this.referral, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LDAPResult _Typed)) return false;
			if (this.GetType() == typeof(LDAPResult) && Object.GetType() != typeof(LDAPResult)) return Object.Equals(this);
			if (!AreEqual(this.resultCode, _Typed.resultCode)) return false;
			if (!AreEqual(this.matchedDN, _Typed.matchedDN)) return false;
			if (!AreEqual(this.diagnosticMessage, _Typed.diagnosticMessage)) return false;
			if (!AreEqual(this.referral, _Typed.referral)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.resultCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchedDN);
			_Result ^= _Result << 5 ^ CalcHashCode(this.diagnosticMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referral);
			return _Result;
		}
	}

	public partial class Control : Asn1.Construct
	{
		public byte[] controlType;
		public bool? criticality = false;
		public byte[] controlValue;

		public static Control Create(Asn1F.AsnReader Reader)
		{
			Control _Result = new Control();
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
			this.controlType = ReadOctetString(Reader);
			TryReadBoolean(Reader, this.criticality, out this.criticality);
			TryReadOctetString(Reader, this.controlValue, out this.controlValue);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Control _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Control();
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
				WriteOctetString(Writer, this.controlType);
				if (this.criticality.HasValue && !this.criticality.Value.Equals(false))
					WriteBoolean(Writer, this.criticality.Value);
				if (!(this.controlValue is null))
					WriteOctetString(Writer, this.controlValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Control _Typed)) return false;
			if (this.GetType() == typeof(Control) && Object.GetType() != typeof(Control)) return Object.Equals(this);
			if (!AreEqual(this.controlType, _Typed.controlType)) return false;
			if (!AreEqual(this.criticality, _Typed.criticality)) return false;
			if (!AreEqual(this.controlValue, _Typed.controlValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.controlType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticality);
			_Result ^= _Result << 5 ^ CalcHashCode(this.controlValue);
			return _Result;
		}
	}

	public partial class BindRequest : Asn1.Construct
	{
		public System.Numerics.BigInteger version;
		public byte[] name;
		public AuthenticationChoice authentication;

		public static BindRequest Create(Asn1F.AsnReader Reader)
		{
			BindRequest _Result = new BindRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.version = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
				throw new Asn1F.AsnContentException("version out of bounds.");
			this.name = ReadOctetString(Reader);
			this.authentication = AuthenticationChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BindRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new BindRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 0, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				WriteInteger(Writer, this.version);
				WriteOctetString(Writer, this.name);
				this.authentication.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BindRequest _Typed)) return false;
			if (this.GetType() == typeof(BindRequest) && Object.GetType() != typeof(BindRequest)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.authentication, _Typed.authentication)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authentication);
			return _Result;
		}
	}

	public partial class AuthenticationChoice : Asn1.Construct
	{
		public enum _Options
		{
			simple,
			sasl
		}

		public _Options _choice;
		public byte[] simple;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials sasl;

		public static AuthenticationChoice Create(Asn1F.AsnReader Reader)
		{
			AuthenticationChoice _Result = new AuthenticationChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 128: // CONTEXT SPECIFIC [0]
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.simple = ReadOctetStringImplicit(Reader, 0);
					this._choice = _Options.simple;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.sasl = ReadConstructImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials>(Reader, 3);
					this._choice = _Options.sasl;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AuthenticationChoice _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 128:
				case 160:
				case 163:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new AuthenticationChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.simple:
					if (!(this.simple is null))
						WriteOctetStringImplicit(Writer, 0, this.simple);
					break;

				case _Options.sasl:
					if (!(this.sasl is null))
						WriteConstructImplicit(Writer, 3, this.sasl);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthenticationChoice _Typed)) return false;
			if (this.GetType() == typeof(AuthenticationChoice) && Object.GetType() != typeof(AuthenticationChoice)) return Object.Equals(this);
			if (!AreEqual(this.simple, _Typed.simple)) return false;
			if (!AreEqual(this.sasl, _Typed.sasl)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.simple);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sasl);
			return _Result;
		}
	}

	public partial class SaslCredentials : Asn1.Construct
	{
		public byte[] mechanism;
		public byte[] credentials;

		public static Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials _Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials();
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
			this.mechanism = ReadOctetString(Reader);
			TryReadOctetString(Reader, this.credentials, out this.credentials);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.SaslCredentials();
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
				WriteOctetString(Writer, this.mechanism);
				if (!(this.credentials is null))
					WriteOctetString(Writer, this.credentials);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SaslCredentials _Typed)) return false;
			if (this.GetType() == typeof(SaslCredentials) && Object.GetType() != typeof(SaslCredentials)) return Object.Equals(this);
			if (!AreEqual(this.mechanism, _Typed.mechanism)) return false;
			if (!AreEqual(this.credentials, _Typed.credentials)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mechanism);
			_Result ^= _Result << 5 ^ CalcHashCode(this.credentials);
			return _Result;
		}
	}

	public partial class BindResponse : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum resultCodeEnum
		{
			success = 0,
			operationsError = 1,
			protocolError = 2,
			timeLimitExceeded = 3,
			sizeLimitExceeded = 4,
			compareFalse = 5,
			compareTrue = 6,
			authMethodNotSupported = 7,
			strongerAuthRequired = 8,
			referral = 10,
			adminLimitExceeded = 11,
			unavailableCriticalExtension = 12,
			confidentialityRequired = 13,
			saslBindInProgress = 14,
			noSuchAttribute = 16,
			undefinedAttributeType = 17,
			inappropriateMatching = 18,
			constraintViolation = 19,
			attributeOrValueExists = 20,
			invalidAttributeSyntax = 21,
			noSuchObject = 32,
			aliasProblem = 33,
			invalidDNSyntax = 34,
			aliasDereferencingProblem = 36,
			inappropriateAuthentication = 48,
			invalidCredentials = 49,
			insufficientAccessRights = 50,
			busy = 51,
			unavailable = 52,
			unwillingToPerform = 53,
			loopDetect = 54,
			namingViolation = 64,
			objectClassViolation = 65,
			notAllowedOnNonLeaf = 66,
			notAllowedOnRDN = 67,
			entryAlreadyExists = 68,
			objectClassModsProhibited = 69,
			affectsMultipleDSAs = 71,
			other = 80
		}

		public resultCodeEnum resultCode;
		public byte[] matchedDN;
		public byte[] diagnosticMessage;
		public byte[][] referral;
		public byte[] serverSaslCreds;

		public static BindResponse Create(Asn1F.AsnReader Reader)
		{
			BindResponse _Result = new BindResponse();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.resultCode = ReadEnumeration<resultCodeEnum>(Reader);
			this.matchedDN = ReadOctetString(Reader);
			this.diagnosticMessage = ReadOctetString(Reader);
			TryReadArrayImplicit<byte[]>(Reader, 3, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1), this.referral, out this.referral);
			if (!(this.referral is null))
			{
				if (!(Asn1.Construct.CheckSize(this.referral, _DefinedValues.referralSize)))
					throw new Asn1F.AsnContentException("referral out of bounds.");
			}
			TryReadOctetStringImplicit(Reader, 7, this.serverSaslCreds, out this.serverSaslCreds);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BindResponse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1)))
			{
				_Result = null;
				return false;
			}

			_Result = new BindResponse();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 1, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteEnumeration(Writer, this.resultCode);
				WriteOctetString(Writer, this.matchedDN);
				WriteOctetString(Writer, this.diagnosticMessage);
				if (!(this.referral is null))
				{
					if (!(Asn1.Construct.CheckSize(this.referral, _DefinedValues.referralSize)))
						throw new Asn1F.AsnContentException("referral out of bounds.");
				}
				if (!(this.referral is null))
					WriteArrayImplicit(Writer, 3, this.referral, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
				if (!(this.serverSaslCreds is null))
					WriteOctetStringImplicit(Writer, 7, this.serverSaslCreds);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BindResponse _Typed)) return false;
			if (this.GetType() == typeof(BindResponse) && Object.GetType() != typeof(BindResponse)) return Object.Equals(this);
			if (!AreEqual(this.resultCode, _Typed.resultCode)) return false;
			if (!AreEqual(this.matchedDN, _Typed.matchedDN)) return false;
			if (!AreEqual(this.diagnosticMessage, _Typed.diagnosticMessage)) return false;
			if (!AreEqual(this.referral, _Typed.referral)) return false;
			if (!AreEqual(this.serverSaslCreds, _Typed.serverSaslCreds)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.resultCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchedDN);
			_Result ^= _Result << 5 ^ CalcHashCode(this.diagnosticMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referral);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serverSaslCreds);
			return _Result;
		}
	}

	public partial class SearchRequest : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum scopeEnum
		{
			baseObject = 0,
			singleLevel = 1,
			wholeSubtree = 2
		}

		[Asn1.Extensible]
		public enum derefAliasesEnum
		{
			neverDerefAliases = 0,
			derefInSearching = 1,
			derefFindingBaseObj = 2,
			derefAlways = 3
		}

		public byte[] baseObject;
		public scopeEnum scope;
		public derefAliasesEnum derefAliases;
		public System.Numerics.BigInteger sizeLimit;
		public System.Numerics.BigInteger timeLimit;
		public bool typesOnly;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter filter;
		public byte[][] attributes;

		public static SearchRequest Create(Asn1F.AsnReader Reader)
		{
			SearchRequest _Result = new SearchRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 3, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.baseObject = ReadOctetString(Reader);
			this.scope = ReadEnumeration<scopeEnum>(Reader);
			this.derefAliases = ReadEnumeration<derefAliasesEnum>(Reader);
			this.sizeLimit = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.sizeLimit, _DefinedValues.sizeLimitInSet)))
				throw new Asn1F.AsnContentException("sizeLimit out of bounds.");
			this.timeLimit = ReadInteger(Reader);
			if (!(Asn1.Construct.CheckInSet(this.timeLimit, _DefinedValues.timeLimitInSet)))
				throw new Asn1F.AsnContentException("timeLimit out of bounds.");
			this.typesOnly = ReadBoolean(Reader);
			this.filter = Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter.Create(Reader);
			this.attributes = ReadSequenceOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 3)))
			{
				_Result = null;
				return false;
			}

			_Result = new SearchRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 3, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetString(Writer, this.baseObject);
				WriteEnumeration(Writer, this.scope);
				WriteEnumeration(Writer, this.derefAliases);
				if (!(Asn1.Construct.CheckInSet(this.sizeLimit, _DefinedValues.sizeLimitInSet)))
					throw new Asn1F.AsnContentException("sizeLimit out of bounds.");
				WriteInteger(Writer, this.sizeLimit);
				if (!(Asn1.Construct.CheckInSet(this.timeLimit, _DefinedValues.timeLimitInSet)))
					throw new Asn1F.AsnContentException("timeLimit out of bounds.");
				WriteInteger(Writer, this.timeLimit);
				WriteBoolean(Writer, this.typesOnly);
				this.filter.Write(Writer);
				WriteArray(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchRequest _Typed)) return false;
			if (this.GetType() == typeof(SearchRequest) && Object.GetType() != typeof(SearchRequest)) return Object.Equals(this);
			if (!AreEqual(this.baseObject, _Typed.baseObject)) return false;
			if (!AreEqual(this.scope, _Typed.scope)) return false;
			if (!AreEqual(this.derefAliases, _Typed.derefAliases)) return false;
			if (!AreEqual(this.sizeLimit, _Typed.sizeLimit)) return false;
			if (!AreEqual(this.timeLimit, _Typed.timeLimit)) return false;
			if (!AreEqual(this.typesOnly, _Typed.typesOnly)) return false;
			if (!AreEqual(this.filter, _Typed.filter)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.scope);
			_Result ^= _Result << 5 ^ CalcHashCode(this.derefAliases);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sizeLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.timeLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.typesOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.filter);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			return _Result;
		}
	}

	public partial class Filter : Asn1.Construct
	{
		public enum _Options
		{
			and,
			or,
			not,
			equalityMatch,
			substrings,
			greaterOrEqual,
			lessOrEqual,
			present,
			approxMatch,
			extensibleMatch
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter[] and;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter[] or;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter not;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion equalityMatch;
		public SubstringFilter substrings;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion greaterOrEqual;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion lessOrEqual;
		public byte[] present;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion approxMatch;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion extensibleMatch;

		public static Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter _Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.and = ReadArrayImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter _Item1) => Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.and, _DefinedValues.andSize)))
						throw new Asn1F.AsnContentException("and out of bounds.");
					this._choice = _Options.and;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.or = ReadArrayImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter _Item1) => Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.or, _DefinedValues.orSize)))
						throw new Asn1F.AsnContentException("or out of bounds.");
					this._choice = _Options.or;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.not = ReadConstructExplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter>(Reader, 2);
					this._choice = _Options.not;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.equalityMatch = ReadConstructImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion>(Reader, 3);
					this._choice = _Options.equalityMatch;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.substrings = ReadConstructImplicit<SubstringFilter>(Reader, 4);
					this._choice = _Options.substrings;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.greaterOrEqual = ReadConstructImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion>(Reader, 5);
					this._choice = _Options.greaterOrEqual;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.lessOrEqual = ReadConstructImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion>(Reader, 6);
					this._choice = _Options.lessOrEqual;
					break;

				case 135: // CONTEXT SPECIFIC [7]
				case 167: // CONTEXT SPECIFIC [7], constructed
					this.present = ReadOctetStringImplicit(Reader, 7);
					this._choice = _Options.present;
					break;

				case 168: // CONTEXT SPECIFIC [8], constructed
					this.approxMatch = ReadConstructImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion>(Reader, 8);
					this._choice = _Options.approxMatch;
					break;

				case 169: // CONTEXT SPECIFIC [9], constructed
					this.extensibleMatch = ReadConstructImplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion>(Reader, 9);
					this._choice = _Options.extensibleMatch;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 135:
				case 160:
				case 161:
				case 162:
				case 163:
				case 164:
				case 165:
				case 166:
				case 167:
				case 168:
				case 169:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.and:
					if (!(Asn1.Construct.CheckSize(this.and, _DefinedValues.andSize)))
						throw new Asn1F.AsnContentException("and out of bounds.");
					if (!(this.and is null))
						WriteSetOfImplicit(Writer, 0, this.and, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(Asn1.Construct.CheckSize(this.or, _DefinedValues.orSize)))
						throw new Asn1F.AsnContentException("or out of bounds.");
					if (!(this.or is null))
						WriteSetOfImplicit(Writer, 1, this.or, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.Filter _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.not:
					if (!(this.not is null))
						WriteConstructExplicit(Writer, 2, this.not);
					break;

				case _Options.equalityMatch:
					if (!(this.equalityMatch is null))
						WriteConstructImplicit(Writer, 3, this.equalityMatch);
					break;

				case _Options.substrings:
					if (!(this.substrings is null))
						WriteConstructImplicit(Writer, 4, this.substrings);
					break;

				case _Options.greaterOrEqual:
					if (!(this.greaterOrEqual is null))
						WriteConstructImplicit(Writer, 5, this.greaterOrEqual);
					break;

				case _Options.lessOrEqual:
					if (!(this.lessOrEqual is null))
						WriteConstructImplicit(Writer, 6, this.lessOrEqual);
					break;

				case _Options.present:
					if (!(this.present is null))
						WriteOctetStringImplicit(Writer, 7, this.present);
					break;

				case _Options.approxMatch:
					if (!(this.approxMatch is null))
						WriteConstructImplicit(Writer, 8, this.approxMatch);
					break;

				case _Options.extensibleMatch:
					if (!(this.extensibleMatch is null))
						WriteConstructImplicit(Writer, 9, this.extensibleMatch);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Filter _Typed)) return false;
			if (this.GetType() == typeof(Filter) && Object.GetType() != typeof(Filter)) return Object.Equals(this);
			if (!AreEqual(this.and, _Typed.and)) return false;
			if (!AreEqual(this.or, _Typed.or)) return false;
			if (!AreEqual(this.not, _Typed.not)) return false;
			if (!AreEqual(this.equalityMatch, _Typed.equalityMatch)) return false;
			if (!AreEqual(this.substrings, _Typed.substrings)) return false;
			if (!AreEqual(this.greaterOrEqual, _Typed.greaterOrEqual)) return false;
			if (!AreEqual(this.lessOrEqual, _Typed.lessOrEqual)) return false;
			if (!AreEqual(this.present, _Typed.present)) return false;
			if (!AreEqual(this.approxMatch, _Typed.approxMatch)) return false;
			if (!AreEqual(this.extensibleMatch, _Typed.extensibleMatch)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.and);
			_Result ^= _Result << 5 ^ CalcHashCode(this.or);
			_Result ^= _Result << 5 ^ CalcHashCode(this.not);
			_Result ^= _Result << 5 ^ CalcHashCode(this.equalityMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substrings);
			_Result ^= _Result << 5 ^ CalcHashCode(this.greaterOrEqual);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lessOrEqual);
			_Result ^= _Result << 5 ^ CalcHashCode(this.present);
			_Result ^= _Result << 5 ^ CalcHashCode(this.approxMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensibleMatch);
			return _Result;
		}
	}

	public partial class SubstringFilter : Asn1.Construct
	{
		public partial class substringsChoice : Asn1.Construct
		{
			public enum _Options
			{
				initial,
				any,
				final
			}

			public _Options _choice;
			public byte[] initial;
			public byte[] any;
			public byte[] final;

			public static substringsChoice Create(Asn1F.AsnReader Reader)
			{
				substringsChoice _Result = new substringsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 128: // CONTEXT SPECIFIC [0]
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.initial = ReadOctetStringImplicit(Reader, 0);
						this._choice = _Options.initial;
						break;

					case 129: // CONTEXT SPECIFIC [1]
					case 161: // CONTEXT SPECIFIC [1], constructed
						this.any = ReadOctetStringImplicit(Reader, 1);
						this._choice = _Options.any;
						break;

					case 130: // CONTEXT SPECIFIC [2]
					case 162: // CONTEXT SPECIFIC [2], constructed
						this.final = ReadOctetStringImplicit(Reader, 2);
						this._choice = _Options.final;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out substringsChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 128:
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

				_Result = new substringsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.initial:
						if (!(this.initial is null))
							WriteOctetStringImplicit(Writer, 0, this.initial);
						break;

					case _Options.any:
						if (!(this.any is null))
							WriteOctetStringImplicit(Writer, 1, this.any);
						break;

					case _Options.final:
						if (!(this.final is null))
							WriteOctetStringImplicit(Writer, 2, this.final);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is substringsChoice _Typed)) return false;
				if (this.GetType() == typeof(substringsChoice) && Object.GetType() != typeof(substringsChoice)) return Object.Equals(this);
				if (!AreEqual(this.initial, _Typed.initial)) return false;
				if (!AreEqual(this.any, _Typed.any)) return false;
				if (!AreEqual(this.final, _Typed.final)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.initial);
				_Result ^= _Result << 5 ^ CalcHashCode(this.any);
				_Result ^= _Result << 5 ^ CalcHashCode(this.final);
				return _Result;
			}
		}

		public byte[] type;
		public substringsChoice[] substrings;

		public static SubstringFilter Create(Asn1F.AsnReader Reader)
		{
			SubstringFilter _Result = new SubstringFilter();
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
			this.type = ReadOctetString(Reader);
			this.substrings = ReadSequenceOf<substringsChoice>(Reader, (Asn1F.AsnReader _Reader1, out substringsChoice _Item1) => substringsChoice.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.substrings, _DefinedValues.substringsSize)))
				throw new Asn1F.AsnContentException("substrings out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubstringFilter _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubstringFilter();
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
				WriteOctetString(Writer, this.type);
				if (!(Asn1.Construct.CheckSize(this.substrings, _DefinedValues.substringsSize)))
					throw new Asn1F.AsnContentException("substrings out of bounds.");
				WriteArray(Writer, this.substrings, (Asn1F.AsnWriter _Writer1, substringsChoice _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubstringFilter _Typed)) return false;
			if (this.GetType() == typeof(SubstringFilter) && Object.GetType() != typeof(SubstringFilter)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.substrings, _Typed.substrings)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substrings);
			return _Result;
		}
	}

	public partial class MatchingRuleAssertion : Asn1.Construct
	{
		public byte[] matchingRule;
		public byte[] type;
		public byte[] matchValue;
		public bool? dnAttributes = false;

		public static Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion _Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion();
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
			TryReadOctetStringImplicit(Reader, 1, this.matchingRule, out this.matchingRule);
			TryReadOctetStringImplicit(Reader, 2, this.type, out this.type);
			this.matchValue = ReadOctetStringImplicit(Reader, 3);
			TryReadBooleanImplicit(Reader, 4, this.dnAttributes, out this.dnAttributes);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.MatchingRuleAssertion();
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
				if (!(this.matchingRule is null))
					WriteOctetStringImplicit(Writer, 1, this.matchingRule);
				if (!(this.type is null))
					WriteOctetStringImplicit(Writer, 2, this.type);
				WriteOctetStringImplicit(Writer, 3, this.matchValue);
				if (this.dnAttributes.HasValue && !this.dnAttributes.Value.Equals(false))
					WriteBooleanImplicit(Writer, 4, this.dnAttributes.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MatchingRuleAssertion _Typed)) return false;
			if (this.GetType() == typeof(MatchingRuleAssertion) && Object.GetType() != typeof(MatchingRuleAssertion)) return Object.Equals(this);
			if (!AreEqual(this.matchingRule, _Typed.matchingRule)) return false;
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.matchValue, _Typed.matchValue)) return false;
			if (!AreEqual(this.dnAttributes, _Typed.dnAttributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchingRule);
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dnAttributes);
			return _Result;
		}
	}

	public partial class SearchResultEntry : Asn1.Construct
	{
		public byte[] objectName;
		public PartialAttribute[] attributes;

		public static SearchResultEntry Create(Asn1F.AsnReader Reader)
		{
			SearchResultEntry _Result = new SearchResultEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 4, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.objectName = ReadOctetString(Reader);
			this.attributes = ReadSequenceOf<PartialAttribute>(Reader, (Asn1F.AsnReader _Reader1, out PartialAttribute _Item1) => PartialAttribute.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchResultEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 4)))
			{
				_Result = null;
				return false;
			}

			_Result = new SearchResultEntry();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 4, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetString(Writer, this.objectName);
				WriteArray(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, PartialAttribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchResultEntry _Typed)) return false;
			if (this.GetType() == typeof(SearchResultEntry) && Object.GetType() != typeof(SearchResultEntry)) return Object.Equals(this);
			if (!AreEqual(this.objectName, _Typed.objectName)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			return _Result;
		}
	}

	public partial class ModifyRequest : Asn1.Construct
	{
		public partial class changesSeq : Asn1.Construct
		{
			[Asn1.Extensible]
			public enum operationEnum
			{
				@add = 0,
				delete = 1,
				replace = 2
			}

			public operationEnum operation;
			public PartialAttribute modification;

			public static changesSeq Create(Asn1F.AsnReader Reader)
			{
				changesSeq _Result = new changesSeq();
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
				this.operation = ReadEnumeration<operationEnum>(Reader);
				this.modification = PartialAttribute.Create(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out changesSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new changesSeq();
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
					WriteEnumeration(Writer, this.operation);
					this.modification.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is changesSeq _Typed)) return false;
				if (this.GetType() == typeof(changesSeq) && Object.GetType() != typeof(changesSeq)) return Object.Equals(this);
				if (!AreEqual(this.operation, _Typed.operation)) return false;
				if (!AreEqual(this.modification, _Typed.modification)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.operation);
				_Result ^= _Result << 5 ^ CalcHashCode(this.modification);
				return _Result;
			}
		}

		public byte[] @object;
		public changesSeq[] changes;

		public static ModifyRequest Create(Asn1F.AsnReader Reader)
		{
			ModifyRequest _Result = new ModifyRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 6, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.@object = ReadOctetString(Reader);
			this.changes = ReadSequenceOf<changesSeq>(Reader, (Asn1F.AsnReader _Reader1, out changesSeq _Item1) => changesSeq.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 6)))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 6, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetString(Writer, this.@object);
				WriteArray(Writer, this.changes, (Asn1F.AsnWriter _Writer1, changesSeq _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyRequest _Typed)) return false;
			if (this.GetType() == typeof(ModifyRequest) && Object.GetType() != typeof(ModifyRequest)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.changes, _Typed.changes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.changes);
			return _Result;
		}
	}

	public partial class AddRequest : Asn1.Construct
	{
		public byte[] entry;
		public PartialAttribute[] attributes;

		public static AddRequest Create(Asn1F.AsnReader Reader)
		{
			AddRequest _Result = new AddRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 8, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.entry = ReadOctetString(Reader);
			this.attributes = ReadSequenceOf<PartialAttribute>(Reader, (Asn1F.AsnReader _Reader1, out PartialAttribute _Item1) => PartialAttribute.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AddRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 8)))
			{
				_Result = null;
				return false;
			}

			_Result = new AddRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 8, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetString(Writer, this.entry);
				WriteArray(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, PartialAttribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AddRequest _Typed)) return false;
			if (this.GetType() == typeof(AddRequest) && Object.GetType() != typeof(AddRequest)) return Object.Equals(this);
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			return _Result;
		}
	}

	public partial class ModifyDNRequest : Asn1.Construct
	{
		public byte[] entry;
		public byte[] newrdn;
		public bool deleteoldrdn;
		public byte[] newSuperior;

		public static ModifyDNRequest Create(Asn1F.AsnReader Reader)
		{
			ModifyDNRequest _Result = new ModifyDNRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 12, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.entry = ReadOctetString(Reader);
			this.newrdn = ReadOctetString(Reader);
			this.deleteoldrdn = ReadBoolean(Reader);
			TryReadOctetStringImplicit(Reader, 0, this.newSuperior, out this.newSuperior);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyDNRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 12)))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyDNRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 12, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetString(Writer, this.entry);
				WriteOctetString(Writer, this.newrdn);
				WriteBoolean(Writer, this.deleteoldrdn);
				if (!(this.newSuperior is null))
					WriteOctetStringImplicit(Writer, 0, this.newSuperior);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyDNRequest _Typed)) return false;
			if (this.GetType() == typeof(ModifyDNRequest) && Object.GetType() != typeof(ModifyDNRequest)) return Object.Equals(this);
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.newrdn, _Typed.newrdn)) return false;
			if (!AreEqual(this.deleteoldrdn, _Typed.deleteoldrdn)) return false;
			if (!AreEqual(this.newSuperior, _Typed.newSuperior)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newrdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.deleteoldrdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newSuperior);
			return _Result;
		}
	}

	public partial class CompareRequest : Asn1.Construct
	{
		public byte[] entry;
		public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion ava;

		public static CompareRequest Create(Asn1F.AsnReader Reader)
		{
			CompareRequest _Result = new CompareRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 14, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.entry = ReadOctetString(Reader);
			this.ava = Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.AttributeValueAssertion.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CompareRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 14)))
			{
				_Result = null;
				return false;
			}

			_Result = new CompareRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 14, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetString(Writer, this.entry);
				this.ava.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CompareRequest _Typed)) return false;
			if (this.GetType() == typeof(CompareRequest) && Object.GetType() != typeof(CompareRequest)) return Object.Equals(this);
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.ava, _Typed.ava)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ava);
			return _Result;
		}
	}

	public partial class ExtendedRequest : Asn1.Construct
	{
		public byte[] requestName;
		public byte[] requestValue;

		public static ExtendedRequest Create(Asn1F.AsnReader Reader)
		{
			ExtendedRequest _Result = new ExtendedRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 23, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.requestName = ReadOctetStringImplicit(Reader, 0);
			TryReadOctetStringImplicit(Reader, 1, this.requestValue, out this.requestValue);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtendedRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 23)))
			{
				_Result = null;
				return false;
			}

			_Result = new ExtendedRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 23, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteOctetStringImplicit(Writer, 0, this.requestName);
				if (!(this.requestValue is null))
					WriteOctetStringImplicit(Writer, 1, this.requestValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtendedRequest _Typed)) return false;
			if (this.GetType() == typeof(ExtendedRequest) && Object.GetType() != typeof(ExtendedRequest)) return Object.Equals(this);
			if (!AreEqual(this.requestName, _Typed.requestName)) return false;
			if (!AreEqual(this.requestValue, _Typed.requestValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestValue);
			return _Result;
		}
	}

	public partial class ExtendedResponse : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum resultCodeEnum
		{
			success = 0,
			operationsError = 1,
			protocolError = 2,
			timeLimitExceeded = 3,
			sizeLimitExceeded = 4,
			compareFalse = 5,
			compareTrue = 6,
			authMethodNotSupported = 7,
			strongerAuthRequired = 8,
			referral = 10,
			adminLimitExceeded = 11,
			unavailableCriticalExtension = 12,
			confidentialityRequired = 13,
			saslBindInProgress = 14,
			noSuchAttribute = 16,
			undefinedAttributeType = 17,
			inappropriateMatching = 18,
			constraintViolation = 19,
			attributeOrValueExists = 20,
			invalidAttributeSyntax = 21,
			noSuchObject = 32,
			aliasProblem = 33,
			invalidDNSyntax = 34,
			aliasDereferencingProblem = 36,
			inappropriateAuthentication = 48,
			invalidCredentials = 49,
			insufficientAccessRights = 50,
			busy = 51,
			unavailable = 52,
			unwillingToPerform = 53,
			loopDetect = 54,
			namingViolation = 64,
			objectClassViolation = 65,
			notAllowedOnNonLeaf = 66,
			notAllowedOnRDN = 67,
			entryAlreadyExists = 68,
			objectClassModsProhibited = 69,
			affectsMultipleDSAs = 71,
			other = 80
		}

		public resultCodeEnum resultCode;
		public byte[] matchedDN;
		public byte[] diagnosticMessage;
		public byte[][] referral;
		public byte[] responseName;
		public byte[] responseValue;

		public static ExtendedResponse Create(Asn1F.AsnReader Reader)
		{
			ExtendedResponse _Result = new ExtendedResponse();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 24, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			this.resultCode = ReadEnumeration<resultCodeEnum>(Reader);
			this.matchedDN = ReadOctetString(Reader);
			this.diagnosticMessage = ReadOctetString(Reader);
			TryReadArrayImplicit<byte[]>(Reader, 3, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1), this.referral, out this.referral);
			if (!(this.referral is null))
			{
				if (!(Asn1.Construct.CheckSize(this.referral, _DefinedValues.referralSize)))
					throw new Asn1F.AsnContentException("referral out of bounds.");
			}
			TryReadOctetStringImplicit(Reader, 10, this.responseName, out this.responseName);
			TryReadOctetStringImplicit(Reader, 11, this.responseValue, out this.responseValue);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ExtendedResponse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 24)))
			{
				_Result = null;
				return false;
			}

			_Result = new ExtendedResponse();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 24, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				WriteEnumeration(Writer, this.resultCode);
				WriteOctetString(Writer, this.matchedDN);
				WriteOctetString(Writer, this.diagnosticMessage);
				if (!(this.referral is null))
				{
					if (!(Asn1.Construct.CheckSize(this.referral, _DefinedValues.referralSize)))
						throw new Asn1F.AsnContentException("referral out of bounds.");
				}
				if (!(this.referral is null))
					WriteArrayImplicit(Writer, 3, this.referral, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
				if (!(this.responseName is null))
					WriteOctetStringImplicit(Writer, 10, this.responseName);
				if (!(this.responseValue is null))
					WriteOctetStringImplicit(Writer, 11, this.responseValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtendedResponse _Typed)) return false;
			if (this.GetType() == typeof(ExtendedResponse) && Object.GetType() != typeof(ExtendedResponse)) return Object.Equals(this);
			if (!AreEqual(this.resultCode, _Typed.resultCode)) return false;
			if (!AreEqual(this.matchedDN, _Typed.matchedDN)) return false;
			if (!AreEqual(this.diagnosticMessage, _Typed.diagnosticMessage)) return false;
			if (!AreEqual(this.referral, _Typed.referral)) return false;
			if (!AreEqual(this.responseName, _Typed.responseName)) return false;
			if (!AreEqual(this.responseValue, _Typed.responseValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.resultCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchedDN);
			_Result ^= _Result << 5 ^ CalcHashCode(this.diagnosticMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referral);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responseName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responseValue);
			return _Result;
		}
	}

	public partial class IntermediateResponse : Asn1.Construct
	{
		public byte[] responseName;
		public byte[] responseValue;

		public static IntermediateResponse Create(Asn1F.AsnReader Reader)
		{
			IntermediateResponse _Result = new IntermediateResponse();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader0)
		{
			this.Read(Reader0, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 25, true));
		}

		public override void Read(Asn1F.AsnReader Reader0, Asn1F.Asn1Tag? Tag)
		{
			Asn1F.AsnReader Reader = Reader0.ReadSequence(Tag);
			TryReadOctetStringImplicit(Reader, 0, this.responseName, out this.responseName);
			TryReadOctetStringImplicit(Reader, 1, this.responseValue, out this.responseValue);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IntermediateResponse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 25)))
			{
				_Result = null;
				return false;
			}

			_Result = new IntermediateResponse();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			this.Write(Writer, new Asn1F.Asn1Tag(Asn1F.TagClass.Application, 25, true));
		}

		public override void Write(Asn1F.AsnWriter Writer, Asn1F.Asn1Tag? Tag)
		{
			using (Writer.PushSequence(Tag))
			{
				if (!(this.responseName is null))
					WriteOctetStringImplicit(Writer, 0, this.responseName);
				if (!(this.responseValue is null))
					WriteOctetStringImplicit(Writer, 1, this.responseValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IntermediateResponse _Typed)) return false;
			if (this.GetType() == typeof(IntermediateResponse) && Object.GetType() != typeof(IntermediateResponse)) return Object.Equals(this);
			if (!AreEqual(this.responseName, _Typed.responseName)) return false;
			if (!AreEqual(this.responseValue, _Typed.responseValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.responseName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.responseValue);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
