using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.ServiceAdministration;
using Waher.Security.PKCS.Certificates.BasicAccessControl;
using Waher.Security.PKCS.Certificates.EnhancedSecurity;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.CommonProtocolSpecification;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\DistributedOperations.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.DistributedOperations
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet protocolInformationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet protocolInformationSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet additionalPointsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet exclusionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crossReferencesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet alreadySearchedSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet protocolInformationSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet accessPointsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class dsaReferral : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public DsaReferralData toBeSigned;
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
					this.toBeSigned = DsaReferralData.Create(Reader);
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
			public DsaReferralData unsigned;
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
					case 49: // Set, constructed
						this.unsigned = DsaReferralData.Create(Reader);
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
					case 49:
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
							this.signed.Write(Writer);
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

		public dsaReferral()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_dsaReferral;
		}

		public new static dsaReferral Create(Asn1F.AsnReader Reader)
		{
			dsaReferral _Result = new dsaReferral();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dsaReferral _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dsaReferral();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DsaReferralData : Asn1.Construct
	{
		public ContinuationReference reference;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] contextPrefix;
		public SecurityParameters securityParameters;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static DsaReferralData Create(Asn1F.AsnReader Reader)
		{
			DsaReferralData _Result = new DsaReferralData();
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
			this.reference = ReadConstructExplicit<ContinuationReference>(Reader, 0);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.contextPrefix, out this.contextPrefix);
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

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				case 190:
					return 2;

				case 189:
					return 3;

				case 188:
					return 4;

				case 187:
					return 5;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DsaReferralData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new DsaReferralData();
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
			WriteConstructExplicit(Writer, 0, this.reference);
			if (!(this.contextPrefix is null))
				WriteArrayExplicit(Writer, 1, this.contextPrefix, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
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

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DsaReferralData _Typed)) return false;
			if (this.GetType() == typeof(DsaReferralData) && Object.GetType() != typeof(DsaReferralData)) return Object.Equals(this);
			if (!AreEqual(this.reference, _Typed.reference)) return false;
			if (!AreEqual(this.contextPrefix, _Typed.contextPrefix)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.reference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextPrefix);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class ChainingArguments : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] originator;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] targetObject;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public TraceItem[] traceInformation;
		public bool? aliasDereferenced = false;
		public System.Numerics.BigInteger? aliasedRDNs;
		public bool? returnCrossRefs = false;
		public ReferenceType? referenceType = ReferenceType.superior;
		public object info;
		public Waher.Security.PKCS.Certificates.DistributedOperations.Time timeLimit;
		public SecurityParameters securityParameters = new SecurityParameters() { };
		public bool? entryOnly = false;
		public byte[] uniqueIdentifier;
		public AuthenticationLevel authenticationLevel;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][][] exclusions;
		public bool? excludeShadows = false;
		public bool? nameResolveOnMaster = false;
		public System.Numerics.BigInteger? operationIdentifier;
		public SearchRuleId searchRuleId;
		public MRMapping chainedRelaxation;
		public System.Numerics.BigInteger? relatedEntry;
		public bool? dspPaging = false;
		public bool? excludeWriteableCopies = false;

		public static ChainingArguments Create(Asn1F.AsnReader Reader)
		{
			ChainingArguments _Result = new ChainingArguments();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.originator, out this.originator);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.targetObject, out this.targetObject);
			TryReadConstructExplicit<OperationProgress>(Reader, 2, this.operationProgress, out this.operationProgress);
			this.traceInformation = ReadArrayExplicit<TraceItem>(Reader, 3, (Asn1F.AsnReader _Reader1, out TraceItem _Item1) => TraceItem.TryCreate(_Reader1, out _Item1));
			TryReadBooleanExplicit(Reader, 4, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadIntegerExplicit(Reader, 5, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBooleanExplicit(Reader, 6, this.returnCrossRefs, out this.returnCrossRefs);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 7, this.referenceType, out this.referenceType);
			TryReadAnyExplicit(Reader, 8, this.info, out this.info);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DistributedOperations.Time>(Reader, 9, this.timeLimit, out this.timeLimit);
			TryReadConstructExplicit<SecurityParameters>(Reader, 10, this.securityParameters, out this.securityParameters);
			TryReadBooleanExplicit(Reader, 11, this.entryOnly, out this.entryOnly);
			TryReadBitStringExplicit(Reader, 12, this.uniqueIdentifier, out this.uniqueIdentifier);
			TryReadConstructExplicit<AuthenticationLevel>(Reader, 13, this.authenticationLevel, out this.authenticationLevel);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][]>(Reader, 14, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item2) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item3) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 15, this.excludeShadows, out this.excludeShadows);
			TryReadBooleanExplicit(Reader, 16, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadIntegerExplicit(Reader, 17, this.operationIdentifier, out this.operationIdentifier);
			TryReadConstructExplicit<SearchRuleId>(Reader, 18, this.searchRuleId, out this.searchRuleId);
			TryReadConstructExplicit<MRMapping>(Reader, 19, this.chainedRelaxation, out this.chainedRelaxation);
			TryReadIntegerExplicit(Reader, 20, this.relatedEntry, out this.relatedEntry);
			TryReadBooleanExplicit(Reader, 21, this.dspPaging, out this.dspPaging);
			TryReadBooleanExplicit(Reader, 24, this.excludeWriteableCopies, out this.excludeWriteableCopies);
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

				case 166:
					return 6;

				case 167:
					return 7;

				case 168:
					return 8;

				case 169:
					return 9;

				case 170:
					return 10;

				case 171:
					return 11;

				case 172:
					return 12;

				case 173:
					return 13;

				case 174:
					return 14;

				case 175:
					return 15;

				case 176:
					return 16;

				case 177:
					return 17;

				case 178:
					return 18;

				case 179:
					return 19;

				case 180:
					return 20;

				case 181:
					return 21;

				case 184:
					return 22;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChainingArguments _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ChainingArguments();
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
			if (!(this.originator is null))
				WriteArrayExplicit(Writer, 0, this.originator, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.targetObject is null))
				WriteArrayExplicit(Writer, 1, this.targetObject, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 2, this.operationProgress);
			WriteArrayExplicit(Writer, 3, this.traceInformation, (Asn1F.AsnWriter _Writer1, TraceItem _Item1) => _Item1.Write(_Writer1));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 4, this.aliasDereferenced.Value);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 5, this.aliasedRDNs.Value);
			if (this.returnCrossRefs.HasValue && !this.returnCrossRefs.Value.Equals(false))
				WriteBooleanExplicit(Writer, 6, this.returnCrossRefs.Value);
			if (this.referenceType.HasValue && !this.referenceType.Value.Equals(ReferenceType.superior))
				WriteEnumerationExplicit(Writer, 7, this.referenceType.Value);
			if (!(this.info is null))
				WriteAnyExplicit(Writer, 8, this.info);
			if (!(this.timeLimit is null))
				WriteConstructExplicit(Writer, 9, this.timeLimit);
			if (!(this.securityParameters is null) && !AreEqual(this.securityParameters, new SecurityParameters() { }))
				WriteConstructExplicit(Writer, 10, this.securityParameters);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(false))
				WriteBooleanExplicit(Writer, 11, this.entryOnly.Value);
			if (!(this.uniqueIdentifier is null))
				WriteBitStringExplicit(Writer, 12, this.uniqueIdentifier);
			if (!(this.authenticationLevel is null))
				WriteConstructExplicit(Writer, 13, this.authenticationLevel);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 14, this.exclusions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.excludeShadows.HasValue && !this.excludeShadows.Value.Equals(false))
				WriteBooleanExplicit(Writer, 15, this.excludeShadows.Value);
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 16, this.nameResolveOnMaster.Value);
			if (this.operationIdentifier.HasValue)
				WriteIntegerExplicit(Writer, 17, this.operationIdentifier.Value);
			if (!(this.searchRuleId is null))
				WriteConstructExplicit(Writer, 18, this.searchRuleId);
			if (!(this.chainedRelaxation is null))
				WriteConstructExplicit(Writer, 19, this.chainedRelaxation);
			if (this.relatedEntry.HasValue)
				WriteIntegerExplicit(Writer, 20, this.relatedEntry.Value);
			if (this.dspPaging.HasValue && !this.dspPaging.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.dspPaging.Value);
			if (this.excludeWriteableCopies.HasValue && !this.excludeWriteableCopies.Value.Equals(false))
				WriteBooleanExplicit(Writer, 24, this.excludeWriteableCopies.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ChainingArguments _Typed)) return false;
			if (this.GetType() == typeof(ChainingArguments) && Object.GetType() != typeof(ChainingArguments)) return Object.Equals(this);
			if (!AreEqual(this.originator, _Typed.originator)) return false;
			if (!AreEqual(this.targetObject, _Typed.targetObject)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.traceInformation, _Typed.traceInformation)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.returnCrossRefs, _Typed.returnCrossRefs)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.info, _Typed.info)) return false;
			if (!AreEqual(this.timeLimit, _Typed.timeLimit)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.uniqueIdentifier, _Typed.uniqueIdentifier)) return false;
			if (!AreEqual(this.authenticationLevel, _Typed.authenticationLevel)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.excludeShadows, _Typed.excludeShadows)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationIdentifier, _Typed.operationIdentifier)) return false;
			if (!AreEqual(this.searchRuleId, _Typed.searchRuleId)) return false;
			if (!AreEqual(this.chainedRelaxation, _Typed.chainedRelaxation)) return false;
			if (!AreEqual(this.relatedEntry, _Typed.relatedEntry)) return false;
			if (!AreEqual(this.dspPaging, _Typed.dspPaging)) return false;
			if (!AreEqual(this.excludeWriteableCopies, _Typed.excludeWriteableCopies)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.originator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.traceInformation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.returnCrossRefs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.info);
			_Result ^= _Result << 5 ^ CalcHashCode(this.timeLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uniqueIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.authenticationLevel);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.excludeShadows);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchRuleId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.chainedRelaxation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.relatedEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dspPaging);
			_Result ^= _Result << 5 ^ CalcHashCode(this.excludeWriteableCopies);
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

		public static Waher.Security.PKCS.Certificates.DistributedOperations.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.DistributedOperations.Time _Result = new Waher.Security.PKCS.Certificates.DistributedOperations.Time();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.DistributedOperations.Time _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.DistributedOperations.Time();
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

	public partial class ChainingResults : Asn1.Construct
	{
		public object info;
		public CrossReference[] crossReferences;
		public SecurityParameters securityParameters = new SecurityParameters() { };
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][][] alreadySearched;

		public static ChainingResults Create(Asn1F.AsnReader Reader)
		{
			ChainingResults _Result = new ChainingResults();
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
			TryReadAnyExplicit(Reader, 0, this.info, out this.info);
			TryReadArrayExplicit<CrossReference>(Reader, 1, (Asn1F.AsnReader _Reader1, out CrossReference _Item1) => CrossReference.TryCreate(_Reader1, out _Item1), this.crossReferences, out this.crossReferences);
			if (!(this.crossReferences is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crossReferences, _DefinedValues.crossReferencesSize)))
					throw new Asn1F.AsnContentException("crossReferences out of bounds.");
			}
			TryReadConstructExplicit<SecurityParameters>(Reader, 2, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][]>(Reader, 3, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item2) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item3) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.alreadySearched, out this.alreadySearched);
			if (!(this.alreadySearched is null))
			{
				if (!(Asn1.Construct.CheckSize(this.alreadySearched, _DefinedValues.alreadySearchedSize)))
					throw new Asn1F.AsnContentException("alreadySearched out of bounds.");
			}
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChainingResults _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ChainingResults();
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
			if (!(this.info is null))
				WriteAnyExplicit(Writer, 0, this.info);
			if (!(this.crossReferences is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crossReferences, _DefinedValues.crossReferencesSize)))
					throw new Asn1F.AsnContentException("crossReferences out of bounds.");
			}
			if (!(this.crossReferences is null))
				WriteArrayExplicit(Writer, 1, this.crossReferences, (Asn1F.AsnWriter _Writer1, CrossReference _Item1) => _Item1.Write(_Writer1));
			if (!(this.securityParameters is null) && !AreEqual(this.securityParameters, new SecurityParameters() { }))
				WriteConstructExplicit(Writer, 2, this.securityParameters);
			if (!(this.alreadySearched is null))
			{
				if (!(Asn1.Construct.CheckSize(this.alreadySearched, _DefinedValues.alreadySearchedSize)))
					throw new Asn1F.AsnContentException("alreadySearched out of bounds.");
			}
			if (!(this.alreadySearched is null))
				WriteSetOfExplicit(Writer, 3, this.alreadySearched, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ChainingResults _Typed)) return false;
			if (this.GetType() == typeof(ChainingResults) && Object.GetType() != typeof(ChainingResults)) return Object.Equals(this);
			if (!AreEqual(this.info, _Typed.info)) return false;
			if (!AreEqual(this.crossReferences, _Typed.crossReferences)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.alreadySearched, _Typed.alreadySearched)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.info);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crossReferences);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.alreadySearched);
			return _Result;
		}
	}

	public partial class CrossReference : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] contextPrefix;
		public AccessPointInformation accessPoint;

		public static CrossReference Create(Asn1F.AsnReader Reader)
		{
			CrossReference _Result = new CrossReference();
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
			this.contextPrefix = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.accessPoint = ReadConstructExplicit<AccessPointInformation>(Reader, 1);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CrossReference _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new CrossReference();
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
			WriteArrayExplicit(Writer, 0, this.contextPrefix, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			WriteConstructExplicit(Writer, 1, this.accessPoint);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CrossReference _Typed)) return false;
			if (this.GetType() == typeof(CrossReference) && Object.GetType() != typeof(CrossReference)) return Object.Equals(this);
			if (!AreEqual(this.contextPrefix, _Typed.contextPrefix)) return false;
			if (!AreEqual(this.accessPoint, _Typed.accessPoint)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextPrefix);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoint);
			return _Result;
		}
	}

	public partial class OperationProgress : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum nameResolutionPhaseEnum
		{
			notStarted = 1,
			proceeding = 2,
			completed = 3
		}

		public nameResolutionPhaseEnum nameResolutionPhase;
		public System.Numerics.BigInteger? nextRDNToBeResolved;

		public static OperationProgress Create(Asn1F.AsnReader Reader)
		{
			OperationProgress _Result = new OperationProgress();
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
			this.nameResolutionPhase = ReadEnumerationExplicit<nameResolutionPhaseEnum>(Reader, 0);
			TryReadIntegerExplicit(Reader, 1, this.nextRDNToBeResolved, out this.nextRDNToBeResolved);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OperationProgress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new OperationProgress();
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
			WriteEnumerationExplicit(Writer, 0, this.nameResolutionPhase);
			if (this.nextRDNToBeResolved.HasValue)
				WriteIntegerExplicit(Writer, 1, this.nextRDNToBeResolved.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OperationProgress _Typed)) return false;
			if (this.GetType() == typeof(OperationProgress) && Object.GetType() != typeof(OperationProgress)) return Object.Equals(this);
			if (!AreEqual(this.nameResolutionPhase, _Typed.nameResolutionPhase)) return false;
			if (!AreEqual(this.nextRDNToBeResolved, _Typed.nextRDNToBeResolved)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolutionPhase);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nextRDNToBeResolved);
			return _Result;
		}
	}

	public partial class TraceItem : Asn1.Construct
	{
		public Name dsa;
		public Name targetObject;
		public OperationProgress operationProgress;

		public static TraceItem Create(Asn1F.AsnReader Reader)
		{
			TraceItem _Result = new TraceItem();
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
			this.dsa = ReadConstructExplicit<Name>(Reader, 0);
			TryReadConstructExplicit<Name>(Reader, 1, this.targetObject, out this.targetObject);
			this.operationProgress = ReadConstructExplicit<OperationProgress>(Reader, 2);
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

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TraceItem _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new TraceItem();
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
			WriteConstructExplicit(Writer, 0, this.dsa);
			if (!(this.targetObject is null))
				WriteConstructExplicit(Writer, 1, this.targetObject);
			WriteConstructExplicit(Writer, 2, this.operationProgress);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TraceItem _Typed)) return false;
			if (this.GetType() == typeof(TraceItem) && Object.GetType() != typeof(TraceItem)) return Object.Equals(this);
			if (!AreEqual(this.dsa, _Typed.dsa)) return false;
			if (!AreEqual(this.targetObject, _Typed.targetObject)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.dsa);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ReferenceType
	{
		superior = 1,
		subordinate = 2,
		cross = 3,
		nonSpecificSubordinate = 4,
		supplier = 5,
		master = 6,
		immediateSuperior = 7,
		self = 8,
		ditBridge = 9
	}

	public partial class AccessPoint : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Name ae_title;
		public PresentationAddress address;
		public ProtocolInformation[] protocolInformation;

		public static AccessPoint Create(Asn1F.AsnReader Reader)
		{
			AccessPoint _Result = new AccessPoint();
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
			this.address = ReadConstructExplicit<PresentationAddress>(Reader, 1);
			TryReadArrayExplicit<ProtocolInformation>(Reader, 2, (Asn1F.AsnReader _Reader1, out ProtocolInformation _Item1) => ProtocolInformation.TryCreate(_Reader1, out _Item1), this.protocolInformation, out this.protocolInformation);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize3)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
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

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AccessPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new AccessPoint();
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
				WriteSetOfExplicit(Writer, 2, this.protocolInformation, (Asn1F.AsnWriter _Writer1, ProtocolInformation _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AccessPoint _Typed)) return false;
			if (this.GetType() == typeof(AccessPoint) && Object.GetType() != typeof(AccessPoint)) return Object.Equals(this);
			if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
			if (!AreEqual(this.address, _Typed.address)) return false;
			if (!AreEqual(this.protocolInformation, _Typed.protocolInformation)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolInformation);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.12.1":   // myAccessPoint
				case "2.5.12.2":   // superiorKnowledge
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

	public partial class MasterOrShadowAccessPoint : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum categoryEnum
		{
			master = 0,
			shadow = 1,
			writeableCopy = 2
		}

		public Name ae_title;
		public PresentationAddress address;
		public ProtocolInformation[] protocolInformation;
		public categoryEnum? category = MasterOrShadowAccessPoint.categoryEnum.master;
		public bool? chainingRequired = false;

		public static MasterOrShadowAccessPoint Create(Asn1F.AsnReader Reader)
		{
			MasterOrShadowAccessPoint _Result = new MasterOrShadowAccessPoint();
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
			this.address = ReadConstructExplicit<PresentationAddress>(Reader, 1);
			TryReadArrayExplicit<ProtocolInformation>(Reader, 2, (Asn1F.AsnReader _Reader1, out ProtocolInformation _Item1) => ProtocolInformation.TryCreate(_Reader1, out _Item1), this.protocolInformation, out this.protocolInformation);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			TryReadEnumerationExplicit<categoryEnum>(Reader, 3, this.category, out this.category);
			TryReadBooleanExplicit(Reader, 5, this.chainingRequired, out this.chainingRequired);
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

				case 165:
					return 4;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MasterOrShadowAccessPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new MasterOrShadowAccessPoint();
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
				WriteSetOfExplicit(Writer, 2, this.protocolInformation, (Asn1F.AsnWriter _Writer1, ProtocolInformation _Item1) => _Item1.Write(_Writer1));
			if (this.category.HasValue && !this.category.Value.Equals(MasterOrShadowAccessPoint.categoryEnum.master))
				WriteEnumerationExplicit(Writer, 3, this.category.Value);
			if (this.chainingRequired.HasValue && !this.chainingRequired.Value.Equals(false))
				WriteBooleanExplicit(Writer, 5, this.chainingRequired.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MasterOrShadowAccessPoint _Typed)) return false;
			if (this.GetType() == typeof(MasterOrShadowAccessPoint) && Object.GetType() != typeof(MasterOrShadowAccessPoint)) return Object.Equals(this);
			if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
			if (!AreEqual(this.address, _Typed.address)) return false;
			if (!AreEqual(this.protocolInformation, _Typed.protocolInformation)) return false;
			if (!AreEqual(this.category, _Typed.category)) return false;
			if (!AreEqual(this.chainingRequired, _Typed.chainingRequired)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolInformation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.category);
			_Result ^= _Result << 5 ^ CalcHashCode(this.chainingRequired);
			return _Result;
		}
	}

	public partial class MasterAndShadowAccessPointsValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public MasterOrShadowAccessPoint[] Value;

		public static MasterAndShadowAccessPointsValue Create(Asn1F.AsnReader Reader)
		{
			MasterAndShadowAccessPointsValue _Result = new MasterAndShadowAccessPointsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSetOf<MasterOrShadowAccessPoint>(Reader, (Asn1F.AsnReader _Reader1, out MasterOrShadowAccessPoint _Item1) => MasterOrShadowAccessPoint.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteSetOf(Writer, this.Value, (Asn1F.AsnWriter _Writer1, MasterOrShadowAccessPoint _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MasterAndShadowAccessPointsValue _Typed)) return false;
			if (this.GetType() == typeof(MasterAndShadowAccessPointsValue) && Object.GetType() != typeof(MasterAndShadowAccessPointsValue)) return Object.Equals(this);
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
				case "2.5.12.3":   // specificKnowledge
				case "2.5.12.4":   // nonSpecificKnowledge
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

	public partial class AccessPointInformation : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum categoryEnum
		{
			master = 0,
			shadow = 1,
			writeableCopy = 2
		}

		public Name ae_title;
		public PresentationAddress address;
		public ProtocolInformation[] protocolInformation;
		public categoryEnum? category = AccessPointInformation.categoryEnum.master;
		public bool? chainingRequired = false;
		public MasterOrShadowAccessPoint[] additionalPoints;

		public static AccessPointInformation Create(Asn1F.AsnReader Reader)
		{
			AccessPointInformation _Result = new AccessPointInformation();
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
			this.address = ReadConstructExplicit<PresentationAddress>(Reader, 1);
			TryReadArrayExplicit<ProtocolInformation>(Reader, 2, (Asn1F.AsnReader _Reader1, out ProtocolInformation _Item1) => ProtocolInformation.TryCreate(_Reader1, out _Item1), this.protocolInformation, out this.protocolInformation);
			if (!(this.protocolInformation is null))
			{
				if (!(Asn1.Construct.CheckSize(this.protocolInformation, _DefinedValues.protocolInformationSize2)))
					throw new Asn1F.AsnContentException("protocolInformation out of bounds.");
			}
			TryReadEnumerationExplicit<categoryEnum>(Reader, 3, this.category, out this.category);
			TryReadBooleanExplicit(Reader, 5, this.chainingRequired, out this.chainingRequired);
			TryReadArrayExplicit<MasterOrShadowAccessPoint>(Reader, 4, (Asn1F.AsnReader _Reader1, out MasterOrShadowAccessPoint _Item1) => MasterOrShadowAccessPoint.TryCreate(_Reader1, out _Item1), this.additionalPoints, out this.additionalPoints);
			if (!(this.additionalPoints is null))
			{
				if (!(Asn1.Construct.CheckSize(this.additionalPoints, _DefinedValues.additionalPointsSize)))
					throw new Asn1F.AsnContentException("additionalPoints out of bounds.");
			}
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

				case 165:
					return 4;

				case 164:
					return 5;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AccessPointInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new AccessPointInformation();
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
				WriteSetOfExplicit(Writer, 2, this.protocolInformation, (Asn1F.AsnWriter _Writer1, ProtocolInformation _Item1) => _Item1.Write(_Writer1));
			if (this.category.HasValue && !this.category.Value.Equals(AccessPointInformation.categoryEnum.master))
				WriteEnumerationExplicit(Writer, 3, this.category.Value);
			if (this.chainingRequired.HasValue && !this.chainingRequired.Value.Equals(false))
				WriteBooleanExplicit(Writer, 5, this.chainingRequired.Value);
			if (!(this.additionalPoints is null))
			{
				if (!(Asn1.Construct.CheckSize(this.additionalPoints, _DefinedValues.additionalPointsSize)))
					throw new Asn1F.AsnContentException("additionalPoints out of bounds.");
			}
			if (!(this.additionalPoints is null))
				WriteSetOfExplicit(Writer, 4, this.additionalPoints, (Asn1F.AsnWriter _Writer1, MasterOrShadowAccessPoint _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AccessPointInformation _Typed)) return false;
			if (this.GetType() == typeof(AccessPointInformation) && Object.GetType() != typeof(AccessPointInformation)) return Object.Equals(this);
			if (!AreEqual(this.ae_title, _Typed.ae_title)) return false;
			if (!AreEqual(this.address, _Typed.address)) return false;
			if (!AreEqual(this.protocolInformation, _Typed.protocolInformation)) return false;
			if (!AreEqual(this.category, _Typed.category)) return false;
			if (!AreEqual(this.chainingRequired, _Typed.chainingRequired)) return false;
			if (!AreEqual(this.additionalPoints, _Typed.additionalPoints)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ae_title);
			_Result ^= _Result << 5 ^ CalcHashCode(this.address);
			_Result ^= _Result << 5 ^ CalcHashCode(this.protocolInformation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.category);
			_Result ^= _Result << 5 ^ CalcHashCode(this.chainingRequired);
			_Result ^= _Result << 5 ^ CalcHashCode(this.additionalPoints);
			return _Result;
		}
	}

	public partial class DitBridgeKnowledge : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public UnboundedDirectoryString domainLocalID;
		public MasterOrShadowAccessPoint[] accessPoints;

		public static DitBridgeKnowledge Create(Asn1F.AsnReader Reader)
		{
			DitBridgeKnowledge _Result = new DitBridgeKnowledge();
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
			UnboundedDirectoryString.TryCreate(Reader, out this.domainLocalID);
			this.accessPoints = ReadSetOf<MasterOrShadowAccessPoint>(Reader, (Asn1F.AsnReader _Reader1, out MasterOrShadowAccessPoint _Item1) => MasterOrShadowAccessPoint.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
				throw new Asn1F.AsnContentException("accessPoints out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DitBridgeKnowledge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DitBridgeKnowledge();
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
				if (!(this.domainLocalID is null))
					this.domainLocalID.Write(Writer);
				if (!(Asn1.Construct.CheckSize(this.accessPoints, _DefinedValues.accessPointsSize)))
					throw new Asn1F.AsnContentException("accessPoints out of bounds.");
				WriteSetOf(Writer, this.accessPoints, (Asn1F.AsnWriter _Writer1, MasterOrShadowAccessPoint _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DitBridgeKnowledge _Typed)) return false;
			if (this.GetType() == typeof(DitBridgeKnowledge) && Object.GetType() != typeof(DitBridgeKnowledge)) return Object.Equals(this);
			if (!AreEqual(this.domainLocalID, _Typed.domainLocalID)) return false;
			if (!AreEqual(this.accessPoints, _Typed.accessPoints)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.domainLocalID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoints);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.12.8":   // ditBridgeKnowledge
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

	public partial class ContinuationReference : Asn1.Construct
	{
		public Name targetObject;
		public System.Numerics.BigInteger? aliasedRDNs;
		public OperationProgress operationProgress;
		public System.Numerics.BigInteger? rdnsResolved;
		public ReferenceType referenceType;
		public AccessPointInformation[] accessPoints;
		public bool? entryOnly = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][][] exclusions;
		public bool? returnToDUA = false;
		public bool? nameResolveOnMaster = false;

		public static ContinuationReference Create(Asn1F.AsnReader Reader)
		{
			ContinuationReference _Result = new ContinuationReference();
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
			this.targetObject = ReadConstructExplicit<Name>(Reader, 0);
			TryReadIntegerExplicit(Reader, 1, this.aliasedRDNs, out this.aliasedRDNs);
			this.operationProgress = ReadConstructExplicit<OperationProgress>(Reader, 2);
			TryReadIntegerExplicit(Reader, 3, this.rdnsResolved, out this.rdnsResolved);
			this.referenceType = ReadEnumerationExplicit<ReferenceType>(Reader, 4);
			this.accessPoints = ReadArrayExplicit<AccessPointInformation>(Reader, 5, (Asn1F.AsnReader _Reader1, out AccessPointInformation _Item1) => AccessPointInformation.TryCreate(_Reader1, out _Item1));
			TryReadBooleanExplicit(Reader, 6, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][]>(Reader, 7, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item2) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item3) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 8, this.returnToDUA, out this.returnToDUA);
			TryReadBooleanExplicit(Reader, 9, this.nameResolveOnMaster, out this.nameResolveOnMaster);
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

				case 166:
					return 6;

				case 167:
					return 7;

				case 168:
					return 8;

				case 169:
					return 9;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContinuationReference _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ContinuationReference();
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
			WriteConstructExplicit(Writer, 0, this.targetObject);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 1, this.aliasedRDNs.Value);
			WriteConstructExplicit(Writer, 2, this.operationProgress);
			if (this.rdnsResolved.HasValue)
				WriteIntegerExplicit(Writer, 3, this.rdnsResolved.Value);
			WriteEnumerationExplicit(Writer, 4, this.referenceType);
			WriteSetOfExplicit(Writer, 5, this.accessPoints, (Asn1F.AsnWriter _Writer1, AccessPointInformation _Item1) => _Item1.Write(_Writer1));
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(false))
				WriteBooleanExplicit(Writer, 6, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 7, this.exclusions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.returnToDUA.HasValue && !this.returnToDUA.Value.Equals(false))
				WriteBooleanExplicit(Writer, 8, this.returnToDUA.Value);
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 9, this.nameResolveOnMaster.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContinuationReference _Typed)) return false;
			if (this.GetType() == typeof(ContinuationReference) && Object.GetType() != typeof(ContinuationReference)) return Object.Equals(this);
			if (!AreEqual(this.targetObject, _Typed.targetObject)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.rdnsResolved, _Typed.rdnsResolved)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.accessPoints, _Typed.accessPoints)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.returnToDUA, _Typed.returnToDUA)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdnsResolved);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.accessPoints);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.returnToDUA);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			return _Result;
		}
	}

	public partial class dSABind : OPERATION
	{
		public dSABind()
		{
			this.ArgumentType = new DSABindArgument();
			this.ResultType = new DSABindArgument();
			this.Errors = new ERROR[] { new directoryBindError() };
		}

		public new static dSABind Create(Asn1F.AsnReader Reader)
		{
			dSABind _Result = new dSABind();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dSABind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dSABind();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DSABindArgument : Asn1.Construct
	{
		public DSACredentials credentials;
		public Versions? versions = Versions.v1;

		public static DSABindArgument Create(Asn1F.AsnReader Reader)
		{
			DSABindArgument _Result = new DSABindArgument();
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
			TryReadConstructExplicit<DSACredentials>(Reader, 0, this.credentials, out this.credentials);
			TryReadEnumerationExplicit<Versions>(Reader, 1, this.versions, out this.versions);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 161:
					return 1;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DSABindArgument _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new DSABindArgument();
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
			if (!(this.credentials is null))
				WriteConstructExplicit(Writer, 0, this.credentials);
			if (this.versions.HasValue && !this.versions.Value.Equals(Versions.v1))
				WriteBitStringExplicit(Writer, 1, this.versions.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSABindArgument _Typed)) return false;
			if (this.GetType() == typeof(DSABindArgument) && Object.GetType() != typeof(DSABindArgument)) return Object.Equals(this);
			if (!AreEqual(this.credentials, _Typed.credentials)) return false;
			if (!AreEqual(this.versions, _Typed.versions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.credentials);
			_Result ^= _Result << 5 ^ CalcHashCode(this.versions);
			return _Result;
		}
	}

	public partial class DSACredentials : Asn1.Construct
	{
		public enum _Options
		{
			simple,
			strong,
			externalProcedure,
			spkm
		}

		public _Options _choice;
		public SimpleCredentials simple;
		public StrongCredentials strong;
		public EXTERNAL externalProcedure;
		public SpkmCredentials spkm;

		public static DSACredentials Create(Asn1F.AsnReader Reader)
		{
			DSACredentials _Result = new DSACredentials();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.simple = ReadConstructExplicit<SimpleCredentials>(Reader, 0);
					this._choice = _Options.simple;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.strong = ReadConstructExplicit<StrongCredentials>(Reader, 1);
					this._choice = _Options.strong;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.externalProcedure = ReadConstructExplicit<EXTERNAL>(Reader, 2);
					this._choice = _Options.externalProcedure;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.spkm = ReadConstructExplicit<SpkmCredentials>(Reader, 3);
					this._choice = _Options.spkm;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DSACredentials _Result)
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

			_Result = new DSACredentials();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.simple:
					if (!(this.simple is null))
						WriteConstructExplicit(Writer, 0, this.simple);
					break;

				case _Options.strong:
					if (!(this.strong is null))
						WriteConstructExplicit(Writer, 1, this.strong);
					break;

				case _Options.externalProcedure:
					if (!(this.externalProcedure is null))
						WriteConstructExplicit(Writer, 2, this.externalProcedure);
					break;

				case _Options.spkm:
					if (!(this.spkm is null))
						WriteConstructExplicit(Writer, 3, this.spkm);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DSACredentials _Typed)) return false;
			if (this.GetType() == typeof(DSACredentials) && Object.GetType() != typeof(DSACredentials)) return Object.Equals(this);
			if (!AreEqual(this.simple, _Typed.simple)) return false;
			if (!AreEqual(this.strong, _Typed.strong)) return false;
			if (!AreEqual(this.externalProcedure, _Typed.externalProcedure)) return false;
			if (!AreEqual(this.spkm, _Typed.spkm)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.simple);
			_Result ^= _Result << 5 ^ CalcHashCode(this.strong);
			_Result ^= _Result << 5 ^ CalcHashCode(this.externalProcedure);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spkm);
			return _Result;
		}
	}

	public partial class chainedRead : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public ReadArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<ReadArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public ReadArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<ReadArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public ReadResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<ReadResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public ReadResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<ReadResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedRead()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.attributeError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandoned(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new dsaReferral() };
			this.operationCode = new read().operationCode;
		}

		public new static chainedRead Create(Asn1F.AsnReader Reader)
		{
			chainedRead _Result = new chainedRead();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedRead _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedRead();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedCompare : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public CompareArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<CompareArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public CompareArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<CompareArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public CompareResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<CompareResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public CompareResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<CompareResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedCompare()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.attributeError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandoned(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new dsaReferral() };
			this.operationCode = new compare().operationCode;
		}

		public new static chainedCompare Create(Asn1F.AsnReader Reader)
		{
			chainedCompare _Result = new chainedCompare();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedCompare _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedCompare();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedAbandon : OPERATION
	{
		public chainedAbandon()
		{
			this.ArgumentType = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.AbandonArgument();
			this.ResultType = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.AbandonResult();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandonFailed() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_abandon;
		}

		public new static chainedAbandon Create(Asn1F.AsnReader Reader)
		{
			chainedAbandon _Result = new chainedAbandon();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedAbandon _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedAbandon();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedList : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public ListArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<ListArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public ListArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<ListArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public ListResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<ListResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public ListResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<ListResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedList()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandoned(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new dsaReferral() };
			this.operationCode = new list().operationCode;
		}

		public new static chainedList Create(Asn1F.AsnReader Reader)
		{
			chainedList _Result = new chainedList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedSearch : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public SearchArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<SearchArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public SearchArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<SearchArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public SearchResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<SearchResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public SearchResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<SearchResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedSearch()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.attributeError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandoned(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new dsaReferral() };
			this.operationCode = new search().operationCode;
		}

		public new static chainedSearch Create(Asn1F.AsnReader Reader)
		{
			chainedSearch _Result = new chainedSearch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedSearch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedSearch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedAddEntry : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public AddEntryArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<AddEntryArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public AddEntryArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<AddEntryArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.DirectoryAbstractService.AddEntryResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.AddEntryResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.DirectoryAbstractService.AddEntryResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.AddEntryResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedAddEntry()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.attributeError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.updateError(), new dsaReferral() };
			this.operationCode = new addEntry().operationCode;
		}

		public new static chainedAddEntry Create(Asn1F.AsnReader Reader)
		{
			chainedAddEntry _Result = new chainedAddEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedAddEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedAddEntry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedRemoveEntry : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public RemoveEntryArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<RemoveEntryArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public RemoveEntryArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<RemoveEntryArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.DirectoryAbstractService.RemoveEntryResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.RemoveEntryResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.DirectoryAbstractService.RemoveEntryResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.RemoveEntryResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedRemoveEntry()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.updateError(), new dsaReferral() };
			this.operationCode = new removeEntry().operationCode;
		}

		public new static chainedRemoveEntry Create(Asn1F.AsnReader Reader)
		{
			chainedRemoveEntry _Result = new chainedRemoveEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedRemoveEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedRemoveEntry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedModifyEntry : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public ModifyEntryArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<ModifyEntryArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public ModifyEntryArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<ModifyEntryArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyEntryResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyEntryResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyEntryResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyEntryResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedModifyEntry()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.attributeError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.updateError(), new dsaReferral() };
			this.operationCode = new modifyEntry().operationCode;
		}

		public new static chainedModifyEntry Create(Asn1F.AsnReader Reader)
		{
			chainedModifyEntry _Result = new chainedModifyEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedModifyEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedModifyEntry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedModifyDN : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public ModifyDNArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<ModifyDNArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public ModifyDNArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<ModifyDNArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyDNResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyDNResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyDNResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.ModifyDNResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedModifyDN()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.nameError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.serviceError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.updateError(), new dsaReferral() };
			this.operationCode = new modifyDN().operationCode;
		}

		public new static chainedModifyDN Create(Asn1F.AsnReader Reader)
		{
			chainedModifyDN _Result = new chainedModifyDN();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedModifyDN _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedModifyDN();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedChangePassword : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public ChangePasswordArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<ChangePasswordArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public ChangePasswordArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<ChangePasswordArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.DirectoryAbstractService.ChangePasswordResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.ChangePasswordResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.DirectoryAbstractService.ChangePasswordResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.ChangePasswordResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedChangePassword()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.updateError(), new dsaReferral() };
			this.operationCode = new changePassword().operationCode;
		}

		public new static chainedChangePassword Create(Asn1F.AsnReader Reader)
		{
			chainedChangePassword _Result = new chainedChangePassword();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedChangePassword _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedChangePassword();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedAdministerPassword : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public AdministerPasswordArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<AdministerPasswordArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public AdministerPasswordArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<AdministerPasswordArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.DirectoryAbstractService.AdministerPasswordResult result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.AdministerPasswordResult>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.result);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.DirectoryAbstractService.AdministerPasswordResult result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.AdministerPasswordResult>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.result);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedAdministerPassword()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.securityError(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.updateError(), new dsaReferral() };
			this.operationCode = new administerPassword().operationCode;
		}

		public new static chainedAdministerPassword Create(Asn1F.AsnReader Reader)
		{
			chainedAdministerPassword _Result = new chainedAdministerPassword();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedAdministerPassword _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedAdministerPassword();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedLdapTransport : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public LdapArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<LdapArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public LdapArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<LdapArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage[] result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadArrayExplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage _Item1) => Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage.TryCreate(_Reader1, out _Item1));

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteArrayExplicit(Writer, 0, this.result, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage _Item1) => _Item1.Write(_Writer1));

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage[] result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadArrayExplicit<Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage _Item1) => Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage.TryCreate(_Reader1, out _Item1));

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteArrayExplicit(Writer, 0, this.result, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3.LDAPMessage _Item1) => _Item1.Write(_Writer1));

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedLdapTransport()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandonFailed(), new Waher.Security.PKCS.Certificates.DirectoryAbstractService.abandoned(), new dsaReferral() };
			this.operationCode = new ldapTransport().operationCode;
		}

		public new static chainedLdapTransport Create(Asn1F.AsnReader Reader)
		{
			chainedLdapTransport _Result = new chainedLdapTransport();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedLdapTransport _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedLdapTransport();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class chainedLinkedLDAP : OPERATION
	{
		public partial class ArgumentTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingArguments chainedArgument;
				public LinkedArgument argument;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedArgument = ChainingArguments.Create(Reader);
					this.argument = ReadConstructExplicit<LinkedArgument>(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedArgument.Write(Writer);
					WriteConstructExplicit(Writer, 0, this.argument);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
					if (!AreEqual(this.argument, _Typed.argument)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
					_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingArguments chainedArgument;
					public LinkedArgument argument;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedArgument = ChainingArguments.Create(Reader);
						this.argument = ReadConstructExplicit<LinkedArgument>(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedArgument.Write(Writer);
						WriteConstructExplicit(Writer, 0, this.argument);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedArgument, _Typed.chainedArgument)) return false;
						if (!AreEqual(this.argument, _Typed.argument)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedArgument);
						_Result ^= _Result << 5 ^ CalcHashCode(this.argument);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ArgumentTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ArgumentTypeChoice _Result = new ArgumentTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ArgumentTypeChoice _Result)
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

				_Result = new ArgumentTypeChoice();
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
				if (!(Object is ArgumentTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ArgumentTypeChoice) && Object.GetType() != typeof(ArgumentTypeChoice)) return Object.Equals(this);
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

		public partial class ResultTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public ChainingResults chainedResult;
				public object result;

				public static unsignedSet Create(Asn1F.AsnReader Reader)
				{
					unsignedSet _Result = new unsignedSet();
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
					this.chainedResult = ChainingResults.Create(Reader);
					this.result = ReadNullExplicit(Reader, 0);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 49:
							return 0;

						case 160:
							return 1;

						default:
							return -1;
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out unsignedSet _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
					{
						_Result = null;
						return false;
					}

					_Result = new unsignedSet();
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
					this.chainedResult.Write(Writer);
					WriteNullExplicit(Writer, 0);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
					if (!AreEqual(this.result, _Typed.result)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
					_Result ^= _Result << 5 ^ CalcHashCode(this.result);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public ChainingResults chainedResult;
					public object result;

					public static toBeSignedSet Create(Asn1F.AsnReader Reader)
					{
						toBeSignedSet _Result = new toBeSignedSet();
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
						this.chainedResult = ChainingResults.Create(Reader);
						this.result = ReadNullExplicit(Reader, 0);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 49:
								return 0;

							case 160:
								return 1;

							default:
								return -1;
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out toBeSignedSet _Result)
					{
						if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
						{
							_Result = null;
							return false;
						}

						_Result = new toBeSignedSet();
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
						this.chainedResult.Write(Writer);
						WriteNullExplicit(Writer, 0);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.chainedResult, _Typed.chainedResult)) return false;
						if (!AreEqual(this.result, _Typed.result)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.chainedResult);
						_Result ^= _Result << 5 ^ CalcHashCode(this.result);
						return _Result;
					}
				}

				public toBeSignedSet toBeSigned;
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
					this.toBeSigned = toBeSignedSet.Create(Reader);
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
			public unsignedSet unsigned;
			public signedSeq signed;

			public static ResultTypeChoice Create(Asn1F.AsnReader Reader)
			{
				ResultTypeChoice _Result = new ResultTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.unsigned = unsignedSet.Create(Reader);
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out ResultTypeChoice _Result)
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

				_Result = new ResultTypeChoice();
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
				if (!(Object is ResultTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(ResultTypeChoice) && Object.GetType() != typeof(ResultTypeChoice)) return Object.Equals(this);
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

		public chainedLinkedLDAP()
		{
			this.ArgumentType = new ArgumentTypeChoice();
			this.ResultType = new ResultTypeChoice();
			this.Errors = new ERROR[] { new dsaReferral() };
			this.operationCode = new linkedLDAP().operationCode;
		}

		public new static chainedLinkedLDAP Create(Asn1F.AsnReader Reader)
		{
			chainedLinkedLDAP _Result = new chainedLinkedLDAP();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out chainedLinkedLDAP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new chainedLinkedLDAP();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
