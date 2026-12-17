using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.ServiceAdministration;
using Waher.Security.PKCS.Certificates.EnhancedSecurity;
using Waher.Security.PKCS.Certificates.DistributedOperations;
using Waher.Security.PKCS.Certificates.CommonProtocolSpecification;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;
using Waher.Security.PKCS.Certificates.PasswordPolicy;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions;
using Waher.Security.PKCS.Certificates.DirectoryShadowAbstractService;
using Waher.Security.PKCS.Certificates.SpkmGssTokens;
using Waher.Security.PKCS.Certificates.Lightweight_Directory_Access_Protocol_V3;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\DirectoryAbstractService.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.DirectoryAbstractService
{
	public static partial class _DefinedValues
	{
		public static readonly System.Numerics.BigInteger ub_saslMechanism = 20;
		public static readonly Asn1.ObjectId id_at_family_information = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 64);
		public static readonly Asn1.Construct.ISet selectedContextsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet exclusionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet familySelectSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet @selectSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet informationSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet rdnSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet family_infoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet matchingRuleSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet sortKeysSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet timeLeftInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet graceRemainingInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet notificationSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet unexploredSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet unknownErrorsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet joinContextSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet joinAttributesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet joinArgumentsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize8 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize10 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize11 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet newRDNSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize12 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize13 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize14 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapMessagesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize15 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize16 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize17 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize18 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize19 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize20 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize21 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize22 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet attributeInfoSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet notificationSize23 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class CommonArguments : Asn1.Construct
	{
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static CommonArguments Create(Asn1F.AsnReader Reader)
		{
			CommonArguments _Result = new CommonArguments();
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
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 190:
					return 0;

				case 189:
					return 1;

				case 188:
					return 2;

				case 187:
					return 3;

				case 186:
					return 4;

				case 185:
					return 5;

				case 184:
					return 6;

				case 183:
					return 7;

				case 182:
					return 8;

				case 181:
					return 9;

				case 180:
					return 10;

				case 179:
					return 11;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonArguments _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonArguments();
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
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonArguments _Typed)) return false;
			if (this.GetType() == typeof(CommonArguments) && Object.GetType() != typeof(CommonArguments)) return Object.Equals(this);
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class CommonArgumentsSeq : Asn1.Construct
	{
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static CommonArgumentsSeq Create(Asn1F.AsnReader Reader)
		{
			CommonArgumentsSeq _Result = new CommonArgumentsSeq();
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
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonArgumentsSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonArgumentsSeq();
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
				if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
					WriteConstructExplicit(Writer, 30, this.serviceControls);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 29, this.securityParameters);
				if (!(this.requestor is null))
					WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
					WriteConstructExplicit(Writer, 27, this.operationProgress);
				if (this.aliasedRDNs.HasValue)
					WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
				if (!(this.criticalExtensions is null))
					WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
				if (this.referenceType.HasValue)
					WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
				if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
					WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
				if (!(this.exclusions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
						throw new Asn1F.AsnContentException("exclusions out of bounds.");
				}
				if (!(this.exclusions is null))
					WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
				if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
					WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
				if (!(this.operationContexts is null))
					WriteConstructExplicit(Writer, 20, this.operationContexts);
				if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
					WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CommonArgumentsSeq _Typed)) return false;
			if (this.GetType() == typeof(CommonArgumentsSeq) && Object.GetType() != typeof(CommonArgumentsSeq)) return Object.Equals(this);
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum FamilyGrouping
	{
		entryOnly = 1,
		compoundEntry = 2,
		strands = 3,
		multiStrand = 4
	}

	public partial class CommonResults : Asn1.Construct
	{
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static CommonResults Create(Asn1F.AsnReader Reader)
		{
			CommonResults _Result = new CommonResults();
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
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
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
				case 190:
					return 0;

				case 189:
					return 1;

				case 188:
					return 2;

				case 187:
					return 3;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonResults _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonResults();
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
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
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
			if (!(Object is CommonResults _Typed)) return false;
			if (this.GetType() == typeof(CommonResults) && Object.GetType() != typeof(CommonResults)) return Object.Equals(this);
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class CommonResultsSeq : Asn1.Construct
	{
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static CommonResultsSeq Create(Asn1F.AsnReader Reader)
		{
			CommonResultsSeq _Result = new CommonResultsSeq();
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
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize2)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CommonResultsSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CommonResultsSeq();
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
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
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
			if (!(Object is CommonResultsSeq _Typed)) return false;
			if (this.GetType() == typeof(CommonResultsSeq) && Object.GetType() != typeof(CommonResultsSeq)) return Object.Equals(this);
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class ServiceControls : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum priorityEnum : long
		{
			low = 0,
			medium = 1,
			high = 2
		}

		[Asn1.Extensible]
		public enum scopeOfReferralEnum : long
		{
			dmd = 0,
			country = 1
		}

		public partial class manageDSAITPlaneRefSeq : Asn1.Construct
		{
			public Name dsaName;
			public Waher.Security.PKCS.Certificates.OperationalBindingManagement.OperationalBindingID agreementID;

			public static manageDSAITPlaneRefSeq Create(Asn1F.AsnReader Reader)
			{
				manageDSAITPlaneRefSeq _Result = new manageDSAITPlaneRefSeq();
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
				this.dsaName = Name.Create(Reader);
				this.agreementID = Waher.Security.PKCS.Certificates.OperationalBindingManagement.OperationalBindingID.Create(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out manageDSAITPlaneRefSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new manageDSAITPlaneRefSeq();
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
					this.dsaName.Write(Writer);
					this.agreementID.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is manageDSAITPlaneRefSeq _Typed)) return false;
				if (this.GetType() == typeof(manageDSAITPlaneRefSeq) && Object.GetType() != typeof(manageDSAITPlaneRefSeq)) return Object.Equals(this);
				if (!AreEqual(this.dsaName, _Typed.dsaName)) return false;
				if (!AreEqual(this.agreementID, _Typed.agreementID)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.dsaName);
				_Result ^= _Result << 5 ^ CalcHashCode(this.agreementID);
				return _Result;
			}
		}

		public ServiceControlOptions? options = (ServiceControlOptions)0;
		public priorityEnum? priority = ServiceControls.priorityEnum.medium;
		public System.Numerics.BigInteger? timeLimit;
		public System.Numerics.BigInteger? sizeLimit;
		public scopeOfReferralEnum? scopeOfReferral;
		public System.Numerics.BigInteger? attributeSizeLimit;
		public manageDSAITPlaneRefSeq manageDSAITPlaneRef;
		public Asn1.ObjectId serviceType;
		public System.Numerics.BigInteger? userClass;

		public static ServiceControls Create(Asn1F.AsnReader Reader)
		{
			ServiceControls _Result = new ServiceControls();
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
			TryReadEnumerationExplicit<ServiceControlOptions>(Reader, 0, this.options, out this.options);
			TryReadEnumerationExplicit<priorityEnum>(Reader, 1, this.priority, out this.priority);
			TryReadIntegerExplicit(Reader, 2, this.timeLimit, out this.timeLimit);
			TryReadIntegerExplicit(Reader, 3, this.sizeLimit, out this.sizeLimit);
			TryReadEnumerationExplicit<scopeOfReferralEnum>(Reader, 4, this.scopeOfReferral, out this.scopeOfReferral);
			TryReadIntegerExplicit(Reader, 5, this.attributeSizeLimit, out this.attributeSizeLimit);
			TryReadConstructExplicit<manageDSAITPlaneRefSeq>(Reader, 6, this.manageDSAITPlaneRef, out this.manageDSAITPlaneRef);
			TryReadObjectIdExplicit(Reader, 7, this.serviceType, out this.serviceType);
			TryReadIntegerExplicit(Reader, 8, this.userClass, out this.userClass);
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

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ServiceControls _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ServiceControls();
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
			if (this.options.HasValue && !this.options.Value.Equals((ServiceControlOptions)0))
				WriteBitStringExplicit(Writer, 0, this.options.Value);
			if (this.priority.HasValue && !this.priority.Value.Equals(ServiceControls.priorityEnum.medium))
				WriteIntegerExplicit(Writer, 1, (long)this.priority.Value);
			if (this.timeLimit.HasValue)
				WriteIntegerExplicit(Writer, 2, this.timeLimit.Value);
			if (this.sizeLimit.HasValue)
				WriteIntegerExplicit(Writer, 3, this.sizeLimit.Value);
			if (this.scopeOfReferral.HasValue)
				WriteIntegerExplicit(Writer, 4, (long)this.scopeOfReferral.Value);
			if (this.attributeSizeLimit.HasValue)
				WriteIntegerExplicit(Writer, 5, this.attributeSizeLimit.Value);
			if (!(this.manageDSAITPlaneRef is null))
				WriteConstructExplicit(Writer, 6, this.manageDSAITPlaneRef);
			if (!(this.serviceType is null))
				WriteObjectIdExplicit(Writer, 7, this.serviceType);
			if (this.userClass.HasValue)
				WriteIntegerExplicit(Writer, 8, this.userClass.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ServiceControls _Typed)) return false;
			if (this.GetType() == typeof(ServiceControls) && Object.GetType() != typeof(ServiceControls)) return Object.Equals(this);
			if (!AreEqual(this.options, _Typed.options)) return false;
			if (!AreEqual(this.priority, _Typed.priority)) return false;
			if (!AreEqual(this.timeLimit, _Typed.timeLimit)) return false;
			if (!AreEqual(this.sizeLimit, _Typed.sizeLimit)) return false;
			if (!AreEqual(this.scopeOfReferral, _Typed.scopeOfReferral)) return false;
			if (!AreEqual(this.attributeSizeLimit, _Typed.attributeSizeLimit)) return false;
			if (!AreEqual(this.manageDSAITPlaneRef, _Typed.manageDSAITPlaneRef)) return false;
			if (!AreEqual(this.serviceType, _Typed.serviceType)) return false;
			if (!AreEqual(this.userClass, _Typed.userClass)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.options);
			_Result ^= _Result << 5 ^ CalcHashCode(this.priority);
			_Result ^= _Result << 5 ^ CalcHashCode(this.timeLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sizeLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.scopeOfReferral);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeSizeLimit);
			_Result ^= _Result << 5 ^ CalcHashCode(this.manageDSAITPlaneRef);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.userClass);
			return _Result;
		}
	}

	[System.Flags]
	public enum ServiceControlOptions
	{
		preferChaining = 1,
		chainingProhibited = 2,
		localScope = 4,
		dontUseCopy = 8,
		dontDereferenceAliases = 16,
		subentries = 32,
		copyShallDo = 64,
		partialNameResolution = 128,
		manageDSAIT = 256,
		noSubtypeMatch = 512,
		noSubtypeSelection = 1024,
		countFamily = 2048,
		dontSelectFriends = 4096,
		dontMatchFriends = 8192,
		allowWriteableCopy = 16384
	}

	public partial class ServiceControlOptionsValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public ServiceControlOptions Value;

		public static ServiceControlOptionsValue Create(Asn1F.AsnReader Reader)
		{
			ServiceControlOptionsValue _Result = new ServiceControlOptionsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<ServiceControlOptions>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ServiceControlOptionsValue _Typed)) return false;
			if (this.GetType() == typeof(ServiceControlOptionsValue) && Object.GetType() != typeof(ServiceControlOptionsValue)) return Object.Equals(this);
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
				case "2.5.35.12":   // serviceControlOptionsList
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

	public partial class EntryInformationSelection : Asn1.Construct
	{
		public partial class attributesChoice : Asn1.Construct
		{
			public enum _Options
			{
				allUserAttributes,
				@select
			}

			public _Options _choice;
			public object allUserAttributes;
			public Asn1.ObjectId[] @select;

			public static attributesChoice Create(Asn1F.AsnReader Reader)
			{
				attributesChoice _Result = new attributesChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.allUserAttributes = ReadNullExplicit(Reader, 0);
						this._choice = _Options.allUserAttributes;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.@select = ReadArrayExplicit<Asn1.ObjectId>(Reader, 1, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
						this._choice = _Options.@select;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out attributesChoice _Result)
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

				_Result = new attributesChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.allUserAttributes:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.@select:
						if (!(this.@select is null))
							WriteSetOfExplicit(Writer, 1, this.@select, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is attributesChoice _Typed)) return false;
				if (this.GetType() == typeof(attributesChoice) && Object.GetType() != typeof(attributesChoice)) return Object.Equals(this);
				if (!AreEqual(this.allUserAttributes, _Typed.allUserAttributes)) return false;
				if (!AreEqual(this.@select, _Typed.@select)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.allUserAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.@select);
				return _Result;
			}
		}

		[Asn1.Extensible]
		public enum infoTypesEnum : long
		{
			attributeTypesOnly = 0,
			attributeTypesAndValues = 1
		}

		public partial class extraAttributesChoice : Asn1.Construct
		{
			public enum _Options
			{
				allOperationalAttributes,
				@select
			}

			public _Options _choice;
			public object allOperationalAttributes;
			public Asn1.ObjectId[] @select;

			public static extraAttributesChoice Create(Asn1F.AsnReader Reader)
			{
				extraAttributesChoice _Result = new extraAttributesChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 163: // CONTEXT SPECIFIC [3], constructed
						this.allOperationalAttributes = ReadNullExplicit(Reader, 3);
						this._choice = _Options.allOperationalAttributes;
						break;

					case 164: // CONTEXT SPECIFIC [4], constructed
						this.@select = ReadArrayExplicit<Asn1.ObjectId>(Reader, 4, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.@select, _DefinedValues.@selectSize)))
							throw new Asn1F.AsnContentException("@select out of bounds.");
						this._choice = _Options.@select;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out extraAttributesChoice _Result)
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
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new extraAttributesChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.allOperationalAttributes:
						WriteNullExplicit(Writer, 3);
						break;

					case _Options.@select:
						if (!(Asn1.Construct.CheckSize(this.@select, _DefinedValues.@selectSize)))
							throw new Asn1F.AsnContentException("@select out of bounds.");
						if (!(this.@select is null))
							WriteSetOfExplicit(Writer, 4, this.@select, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is extraAttributesChoice _Typed)) return false;
				if (this.GetType() == typeof(extraAttributesChoice) && Object.GetType() != typeof(extraAttributesChoice)) return Object.Equals(this);
				if (!AreEqual(this.allOperationalAttributes, _Typed.allOperationalAttributes)) return false;
				if (!AreEqual(this.@select, _Typed.@select)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.allOperationalAttributes);
				_Result ^= _Result << 5 ^ CalcHashCode(this.@select);
				return _Result;
			}
		}

		public attributesChoice attributes = new EntryInformationSelection.attributesChoice() { _choice = EntryInformationSelection.attributesChoice._Options.allUserAttributes, allUserAttributes = null };
		public infoTypesEnum? infoTypes = EntryInformationSelection.infoTypesEnum.attributeTypesAndValues;
		public extraAttributesChoice extraAttributes;
		public ContextSelection contextSelection;
		public bool? returnContexts = false;
		public FamilyReturn familyReturn = new FamilyReturn() { memberSelect = FamilyReturn.memberSelectEnum.contributingEntriesOnly };

		public static EntryInformationSelection Create(Asn1F.AsnReader Reader)
		{
			EntryInformationSelection _Result = new EntryInformationSelection();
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
			attributesChoice.TryCreate(Reader, out this.attributes);
			TryReadEnumerationExplicit<infoTypesEnum>(Reader, 2, this.infoTypes, out this.infoTypes);
			extraAttributesChoice.TryCreate(Reader, out this.extraAttributes);
			ContextSelection.TryCreate(Reader, out this.contextSelection);
			TryReadBoolean(Reader, this.returnContexts, out this.returnContexts);
			FamilyReturn.TryCreate(Reader, out this.familyReturn);

			Reader.ThrowIfNotEmpty();
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
				case 161:
					return 0;

				case 162:
					return 1;

				case 163:
				case 164:
					return 2;

				case 5:
				case 49:
					return 3;

				case 1:
					return 4;

				case 48:
					return 5;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EntryInformationSelection _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new EntryInformationSelection();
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
			if (!(this.attributes is null) && !AreEqual(this.attributes, new EntryInformationSelection.attributesChoice() { _choice = EntryInformationSelection.attributesChoice._Options.allUserAttributes, allUserAttributes = null }))
				this.attributes.Write(Writer);
			if (this.infoTypes.HasValue && !this.infoTypes.Value.Equals(EntryInformationSelection.infoTypesEnum.attributeTypesAndValues))
				WriteIntegerExplicit(Writer, 2, (long)this.infoTypes.Value);
			if (!(this.extraAttributes is null))
				this.extraAttributes.Write(Writer);
			if (!(this.contextSelection is null))
				this.contextSelection.Write(Writer);
			if (this.returnContexts.HasValue && !this.returnContexts.Value.Equals(false))
				WriteBoolean(Writer, this.returnContexts.Value);
			if (!(this.familyReturn is null) && !AreEqual(this.familyReturn, new FamilyReturn() { memberSelect = FamilyReturn.memberSelectEnum.contributingEntriesOnly }))
				this.familyReturn.Write(Writer);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EntryInformationSelection _Typed)) return false;
			if (this.GetType() == typeof(EntryInformationSelection) && Object.GetType() != typeof(EntryInformationSelection)) return Object.Equals(this);
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			if (!AreEqual(this.infoTypes, _Typed.infoTypes)) return false;
			if (!AreEqual(this.extraAttributes, _Typed.extraAttributes)) return false;
			if (!AreEqual(this.contextSelection, _Typed.contextSelection)) return false;
			if (!AreEqual(this.returnContexts, _Typed.returnContexts)) return false;
			if (!AreEqual(this.familyReturn, _Typed.familyReturn)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.infoTypes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extraAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextSelection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.returnContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyReturn);
			return _Result;
		}
	}

	public partial class ContextSelection : Asn1.Construct
	{
		public enum _Options
		{
			allContexts,
			selectedContexts
		}

		public _Options _choice;
		public object allContexts;
		public TypeAndContextAssertion[] selectedContexts;

		public static ContextSelection Create(Asn1F.AsnReader Reader)
		{
			ContextSelection _Result = new ContextSelection();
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
					this.selectedContexts = ReadSetOf<TypeAndContextAssertion>(Reader, (Asn1F.AsnReader _Reader1, out TypeAndContextAssertion _Item1) => TypeAndContextAssertion.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.selectedContexts, _DefinedValues.selectedContextsSize)))
						throw new Asn1F.AsnContentException("selectedContexts out of bounds.");
					this._choice = _Options.selectedContexts;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ContextSelection _Result)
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

			_Result = new ContextSelection();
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
						WriteSetOf(Writer, this.selectedContexts, (Asn1F.AsnWriter _Writer1, TypeAndContextAssertion _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ContextSelection _Typed)) return false;
			if (this.GetType() == typeof(ContextSelection) && Object.GetType() != typeof(ContextSelection)) return Object.Equals(this);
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

	public partial class TypeAndContextAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public partial class contextAssertionsChoice : Asn1.Construct
		{
			public enum _Options
			{
				preference,
				all
			}

			public _Options _choice;
			public ContextAssertion[] preference;
			public ContextAssertion[] all;

			public static contextAssertionsChoice Create(Asn1F.AsnReader Reader)
			{
				contextAssertionsChoice _Result = new contextAssertionsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
						this.preference = ReadSequenceOf<ContextAssertion>(Reader, (Asn1F.AsnReader _Reader1, out ContextAssertion _Item1) => ContextAssertion.TryCreate(_Reader1, out _Item1));
						this._choice = _Options.preference;
						break;

					case 49: // Set, constructed
						this.all = ReadSetOf<ContextAssertion>(Reader, (Asn1F.AsnReader _Reader1, out ContextAssertion _Item1) => ContextAssertion.TryCreate(_Reader1, out _Item1));
						this._choice = _Options.all;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out contextAssertionsChoice _Result)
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

				_Result = new contextAssertionsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.preference:
						if (!(this.preference is null))
							WriteArray(Writer, this.preference, (Asn1F.AsnWriter _Writer1, ContextAssertion _Item1) => _Item1.Write(_Writer1));
						break;

					case _Options.all:
						if (!(this.all is null))
							WriteSetOf(Writer, this.all, (Asn1F.AsnWriter _Writer1, ContextAssertion _Item1) => _Item1.Write(_Writer1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is contextAssertionsChoice _Typed)) return false;
				if (this.GetType() == typeof(contextAssertionsChoice) && Object.GetType() != typeof(contextAssertionsChoice)) return Object.Equals(this);
				if (!AreEqual(this.preference, _Typed.preference)) return false;
				if (!AreEqual(this.all, _Typed.all)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.preference);
				_Result ^= _Result << 5 ^ CalcHashCode(this.all);
				return _Result;
			}
		}

		public Asn1.ObjectId type;
		public contextAssertionsChoice contextAssertions;

		public static TypeAndContextAssertion Create(Asn1F.AsnReader Reader)
		{
			TypeAndContextAssertion _Result = new TypeAndContextAssertion();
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
			this.contextAssertions = contextAssertionsChoice.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TypeAndContextAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TypeAndContextAssertion();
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
				this.contextAssertions.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TypeAndContextAssertion _Typed)) return false;
			if (this.GetType() == typeof(TypeAndContextAssertion) && Object.GetType() != typeof(TypeAndContextAssertion)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.contextAssertions, _Typed.contextAssertions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextAssertions);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.18.14":   // contextAssertionDefaults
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

	public partial class FamilyReturn : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum memberSelectEnum
		{
			contributingEntriesOnly = 1,
			participatingEntriesOnly = 2,
			compoundEntry = 3
		}

		public memberSelectEnum memberSelect;
		public Asn1.ObjectId[] familySelect;

		public static FamilyReturn Create(Asn1F.AsnReader Reader)
		{
			FamilyReturn _Result = new FamilyReturn();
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
			this.memberSelect = ReadEnumeration<memberSelectEnum>(Reader);
			TryReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.familySelect, out this.familySelect);
			if (!(this.familySelect is null))
			{
				if (!(Asn1.Construct.CheckSize(this.familySelect, _DefinedValues.familySelectSize)))
					throw new Asn1F.AsnContentException("familySelect out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FamilyReturn _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FamilyReturn();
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
				WriteEnumeration(Writer, this.memberSelect);
				if (!(this.familySelect is null))
				{
					if (!(Asn1.Construct.CheckSize(this.familySelect, _DefinedValues.familySelectSize)))
						throw new Asn1F.AsnContentException("familySelect out of bounds.");
				}
				if (!(this.familySelect is null))
					WriteArray(Writer, this.familySelect, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FamilyReturn _Typed)) return false;
			if (this.GetType() == typeof(FamilyReturn) && Object.GetType() != typeof(FamilyReturn)) return Object.Equals(this);
			if (!AreEqual(this.memberSelect, _Typed.memberSelect)) return false;
			if (!AreEqual(this.familySelect, _Typed.familySelect)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.memberSelect);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familySelect);
			return _Result;
		}
	}

	public partial class EntryInformation : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public enum _Options
			{
				attributeType,
				attribute
			}

			public _Options _choice;
			public Asn1.ObjectId attributeType;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute attribute;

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
					case 6: // ObjectIdentifier
						this.attributeType = ReadObjectId(Reader);
						this._choice = _Options.attributeType;
						break;

					case 48: // SequenceOf, constructed
						this.attribute = Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.Create(Reader);
						this._choice = _Options.attribute;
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
					case 6:
					case 48:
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
					case _Options.attributeType:
						if (!(this.attributeType is null))
							WriteObjectId(Writer, this.attributeType);
						break;

					case _Options.attribute:
						if (!(this.attribute is null))
							this.attribute.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is informationChoice _Typed)) return false;
				if (this.GetType() == typeof(informationChoice) && Object.GetType() != typeof(informationChoice)) return Object.Equals(this);
				if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
				if (!AreEqual(this.attribute, _Typed.attribute)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
				_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
				return _Result;
			}
		}

		public Name name;
		public bool? fromEntry = true;
		public informationChoice[] information;
		public bool? incompleteEntry = false;
		public bool? partialName = false;
		public bool? derivedEntry = false;

		public static EntryInformation Create(Asn1F.AsnReader Reader)
		{
			EntryInformation _Result = new EntryInformation();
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
			this.name = Name.Create(Reader);
			TryReadBoolean(Reader, this.fromEntry, out this.fromEntry);
			TryReadSetOf<informationChoice>(Reader, (Asn1F.AsnReader _Reader1, out informationChoice _Item1) => informationChoice.TryCreate(_Reader1, out _Item1), this.information, out this.information);
			if (!(this.information is null))
			{
				if (!(Asn1.Construct.CheckSize(this.information, _DefinedValues.informationSize)))
					throw new Asn1F.AsnContentException("information out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 3, this.incompleteEntry, out this.incompleteEntry);
			TryReadBooleanExplicit(Reader, 4, this.partialName, out this.partialName);
			TryReadBooleanExplicit(Reader, 5, this.derivedEntry, out this.derivedEntry);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EntryInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EntryInformation();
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
				this.name.Write(Writer);
				if (this.fromEntry.HasValue && !this.fromEntry.Value.Equals(true))
					WriteBoolean(Writer, this.fromEntry.Value);
				if (!(this.information is null))
				{
					if (!(Asn1.Construct.CheckSize(this.information, _DefinedValues.informationSize)))
						throw new Asn1F.AsnContentException("information out of bounds.");
				}
				if (!(this.information is null))
					WriteSetOf(Writer, this.information, (Asn1F.AsnWriter _Writer1, informationChoice _Item1) => _Item1.Write(_Writer1));
				if (this.incompleteEntry.HasValue && !this.incompleteEntry.Value.Equals(false))
					WriteBooleanExplicit(Writer, 3, this.incompleteEntry.Value);
				if (this.partialName.HasValue && !this.partialName.Value.Equals(false))
					WriteBooleanExplicit(Writer, 4, this.partialName.Value);
				if (this.derivedEntry.HasValue && !this.derivedEntry.Value.Equals(false))
					WriteBooleanExplicit(Writer, 5, this.derivedEntry.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EntryInformation _Typed)) return false;
			if (this.GetType() == typeof(EntryInformation) && Object.GetType() != typeof(EntryInformation)) return Object.Equals(this);
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.fromEntry, _Typed.fromEntry)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			if (!AreEqual(this.incompleteEntry, _Typed.incompleteEntry)) return false;
			if (!AreEqual(this.partialName, _Typed.partialName)) return false;
			if (!AreEqual(this.derivedEntry, _Typed.derivedEntry)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fromEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			_Result ^= _Result << 5 ^ CalcHashCode(this.incompleteEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.partialName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.derivedEntry);
			return _Result;
		}
	}

	public partial class family_information : ATTRIBUTE
	{
		public family_information()
		{
			this.Type = new FamilyEntries();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.DirectoryAbstractService._DefinedValues.id_at_family_information;
		}

		public new static family_information Create(Asn1F.AsnReader Reader)
		{
			family_information _Result = new family_information();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out family_information _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new family_information();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class FamilyEntries : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId family_class;
		public FamilyEntry[] familyEntries;

		public static FamilyEntries Create(Asn1F.AsnReader Reader)
		{
			FamilyEntries _Result = new FamilyEntries();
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
			this.family_class = ReadObjectId(Reader);
			this.familyEntries = ReadSequenceOf<FamilyEntry>(Reader, (Asn1F.AsnReader _Reader1, out FamilyEntry _Item1) => FamilyEntry.TryCreate(_Reader1, out _Item1));
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FamilyEntries _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FamilyEntries();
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
				WriteObjectId(Writer, this.family_class);
				WriteArray(Writer, this.familyEntries, (Asn1F.AsnWriter _Writer1, FamilyEntry _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FamilyEntries _Typed)) return false;
			if (this.GetType() == typeof(FamilyEntries) && Object.GetType() != typeof(FamilyEntries)) return Object.Equals(this);
			if (!AreEqual(this.family_class, _Typed.family_class)) return false;
			if (!AreEqual(this.familyEntries, _Typed.familyEntries)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.family_class);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyEntries);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.64":   // family-information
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

	public partial class FamilyEntry : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public enum _Options
			{
				attributeType,
				attribute
			}

			public _Options _choice;
			public Asn1.ObjectId attributeType;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute attribute;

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
					case 6: // ObjectIdentifier
						this.attributeType = ReadObjectId(Reader);
						this._choice = _Options.attributeType;
						break;

					case 48: // SequenceOf, constructed
						this.attribute = Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.Create(Reader);
						this._choice = _Options.attribute;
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
					case 6:
					case 48:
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
					case _Options.attributeType:
						if (!(this.attributeType is null))
							WriteObjectId(Writer, this.attributeType);
						break;

					case _Options.attribute:
						if (!(this.attribute is null))
							this.attribute.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is informationChoice _Typed)) return false;
				if (this.GetType() == typeof(informationChoice) && Object.GetType() != typeof(informationChoice)) return Object.Equals(this);
				if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
				if (!AreEqual(this.attribute, _Typed.attribute)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
				_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
				return _Result;
			}
		}

		public AttributeTypeAndValue[] rdn;
		public informationChoice[] information;
		public FamilyEntries[] family_info;

		public static FamilyEntry Create(Asn1F.AsnReader Reader)
		{
			FamilyEntry _Result = new FamilyEntry();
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
			this.rdn = ReadSetOf<AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue _Item1) => AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
				throw new Asn1F.AsnContentException("rdn out of bounds.");
			this.information = ReadSequenceOf<informationChoice>(Reader, (Asn1F.AsnReader _Reader1, out informationChoice _Item1) => informationChoice.TryCreate(_Reader1, out _Item1));
			TryReadSequenceOf<FamilyEntries>(Reader, (Asn1F.AsnReader _Reader1, out FamilyEntries _Item1) => FamilyEntries.TryCreate(_Reader1, out _Item1), this.family_info, out this.family_info);
			if (!(this.family_info is null))
			{
				if (!(Asn1.Construct.CheckSize(this.family_info, _DefinedValues.family_infoSize)))
					throw new Asn1F.AsnContentException("family_info out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FamilyEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FamilyEntry();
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
				WriteSetOf(Writer, this.rdn, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				WriteArray(Writer, this.information, (Asn1F.AsnWriter _Writer1, informationChoice _Item1) => _Item1.Write(_Writer1));
				if (!(this.family_info is null))
				{
					if (!(Asn1.Construct.CheckSize(this.family_info, _DefinedValues.family_infoSize)))
						throw new Asn1F.AsnContentException("family_info out of bounds.");
				}
				if (!(this.family_info is null))
					WriteArray(Writer, this.family_info, (Asn1F.AsnWriter _Writer1, FamilyEntries _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FamilyEntry _Typed)) return false;
			if (this.GetType() == typeof(FamilyEntry) && Object.GetType() != typeof(FamilyEntry)) return Object.Equals(this);
			if (!AreEqual(this.rdn, _Typed.rdn)) return false;
			if (!AreEqual(this.information, _Typed.information)) return false;
			if (!AreEqual(this.family_info, _Typed.family_info)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdn);
			_Result ^= _Result << 5 ^ CalcHashCode(this.information);
			_Result ^= _Result << 5 ^ CalcHashCode(this.family_info);
			return _Result;
		}
	}

	public partial class Filter : Asn1.Construct
	{
		public enum _Options
		{
			item,
			and,
			or,
			not
		}

		public _Options _choice;
		public FilterItem item;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter[] and;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter[] or;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter not;

		public static Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter _Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.item = ReadConstructExplicit<FilterItem>(Reader, 0);
					this._choice = _Options.item;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.and = ReadArrayExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter _Item1) => Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.and;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.or = ReadArrayExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 2, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter _Item1) => Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.or;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.not = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 3);
					this._choice = _Options.not;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.item:
					if (!(this.item is null))
						WriteConstructExplicit(Writer, 0, this.item);
					break;

				case _Options.and:
					if (!(this.and is null))
						WriteSetOfExplicit(Writer, 1, this.and, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter _Item1) => _Item1.Write(_Writer1));
					break;

				case _Options.or:
					if (!(this.or is null))
						WriteSetOfExplicit(Writer, 2, this.or, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter _Item1) => _Item1.Write(_Writer1));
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
			if (!(Object is Filter _Typed)) return false;
			if (this.GetType() == typeof(Filter) && Object.GetType() != typeof(Filter)) return Object.Equals(this);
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

	public partial class FilterItem : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public partial class substringsSeq : Asn1.Construct
		{
			public partial class stringsChoice : Asn1.Construct
			{
				public enum _Options
				{
					initial,
					any,
					final,
					control
				}

				public _Options _choice;
				public object initial;
				public object any;
				public object final;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute control;

				public static stringsChoice Create(Asn1F.AsnReader Reader)
				{
					stringsChoice _Result = new stringsChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 160: // CONTEXT SPECIFIC [0], constructed
							this.initial = ReadAnyExplicit(Reader, 0);
							this._choice = _Options.initial;
							break;

						case 161: // CONTEXT SPECIFIC [1], constructed
							this.any = ReadAnyExplicit(Reader, 1);
							this._choice = _Options.any;
							break;

						case 162: // CONTEXT SPECIFIC [2], constructed
							this.final = ReadAnyExplicit(Reader, 2);
							this._choice = _Options.final;
							break;

						case 48: // SequenceOf, constructed
							this.control = Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.Create(Reader);
							this._choice = _Options.control;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out stringsChoice _Result)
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
						case 161:
						case 162:
							break;

						default:
							_Result = null;
							return false;
					}

					_Result = new stringsChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.initial:
							if (!(this.initial is null))
								WriteAnyExplicit(Writer, 0, this.initial);
							break;

						case _Options.any:
							if (!(this.any is null))
								WriteAnyExplicit(Writer, 1, this.any);
							break;

						case _Options.final:
							if (!(this.final is null))
								WriteAnyExplicit(Writer, 2, this.final);
							break;

						case _Options.control:
							if (!(this.control is null))
								this.control.Write(Writer);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is stringsChoice _Typed)) return false;
					if (this.GetType() == typeof(stringsChoice) && Object.GetType() != typeof(stringsChoice)) return Object.Equals(this);
					if (!AreEqual(this.initial, _Typed.initial)) return false;
					if (!AreEqual(this.any, _Typed.any)) return false;
					if (!AreEqual(this.final, _Typed.final)) return false;
					if (!AreEqual(this.control, _Typed.control)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.initial);
					_Result ^= _Result << 5 ^ CalcHashCode(this.any);
					_Result ^= _Result << 5 ^ CalcHashCode(this.final);
					_Result ^= _Result << 5 ^ CalcHashCode(this.control);
					return _Result;
				}
			}

			public Asn1.ObjectId type;
			public stringsChoice[] strings;

			public static substringsSeq Create(Asn1F.AsnReader Reader)
			{
				substringsSeq _Result = new substringsSeq();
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
				this.strings = ReadSequenceOf<stringsChoice>(Reader, (Asn1F.AsnReader _Reader1, out stringsChoice _Item1) => stringsChoice.TryCreate(_Reader1, out _Item1));
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out substringsSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new substringsSeq();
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
					WriteArray(Writer, this.strings, (Asn1F.AsnWriter _Writer1, stringsChoice _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is substringsSeq _Typed)) return false;
				if (this.GetType() == typeof(substringsSeq) && Object.GetType() != typeof(substringsSeq)) return Object.Equals(this);
				if (!AreEqual(this.type, _Typed.type)) return false;
				if (!AreEqual(this.strings, _Typed.strings)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.type);
				_Result ^= _Result << 5 ^ CalcHashCode(this.strings);
				return _Result;
			}
		}

		public enum _Options
		{
			equality,
			substrings,
			greaterOrEqual,
			lessOrEqual,
			present,
			approximateMatch,
			extensibleMatch,
			contextPresent
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion equality;
		public substringsSeq substrings;
		public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion greaterOrEqual;
		public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion lessOrEqual;
		public Asn1.ObjectId present;
		public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion approximateMatch;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion extensibleMatch;
		public AttributeTypeAssertion contextPresent;

		public static FilterItem Create(Asn1F.AsnReader Reader)
		{
			FilterItem _Result = new FilterItem();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.equality = ReadConstructExplicit<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, 0);
					this._choice = _Options.equality;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.substrings = ReadConstructExplicit<substringsSeq>(Reader, 1);
					this._choice = _Options.substrings;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.greaterOrEqual = ReadConstructExplicit<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, 2);
					this._choice = _Options.greaterOrEqual;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.lessOrEqual = ReadConstructExplicit<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, 3);
					this._choice = _Options.lessOrEqual;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.present = ReadObjectIdExplicit(Reader, 4);
					this._choice = _Options.present;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.approximateMatch = ReadConstructExplicit<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, 5);
					this._choice = _Options.approximateMatch;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.extensibleMatch = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion>(Reader, 6);
					this._choice = _Options.extensibleMatch;
					break;

				case 167: // CONTEXT SPECIFIC [7], constructed
					this.contextPresent = ReadConstructExplicit<AttributeTypeAssertion>(Reader, 7);
					this._choice = _Options.contextPresent;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FilterItem _Result)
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
				case 165:
				case 166:
				case 167:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new FilterItem();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.equality:
					if (!(this.equality is null))
						WriteConstructExplicit(Writer, 0, this.equality);
					break;

				case _Options.substrings:
					if (!(this.substrings is null))
						WriteConstructExplicit(Writer, 1, this.substrings);
					break;

				case _Options.greaterOrEqual:
					if (!(this.greaterOrEqual is null))
						WriteConstructExplicit(Writer, 2, this.greaterOrEqual);
					break;

				case _Options.lessOrEqual:
					if (!(this.lessOrEqual is null))
						WriteConstructExplicit(Writer, 3, this.lessOrEqual);
					break;

				case _Options.present:
					if (!(this.present is null))
						WriteObjectIdExplicit(Writer, 4, this.present);
					break;

				case _Options.approximateMatch:
					if (!(this.approximateMatch is null))
						WriteConstructExplicit(Writer, 5, this.approximateMatch);
					break;

				case _Options.extensibleMatch:
					if (!(this.extensibleMatch is null))
						WriteConstructExplicit(Writer, 6, this.extensibleMatch);
					break;

				case _Options.contextPresent:
					if (!(this.contextPresent is null))
						WriteConstructExplicit(Writer, 7, this.contextPresent);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FilterItem _Typed)) return false;
			if (this.GetType() == typeof(FilterItem) && Object.GetType() != typeof(FilterItem)) return Object.Equals(this);
			if (!AreEqual(this.equality, _Typed.equality)) return false;
			if (!AreEqual(this.substrings, _Typed.substrings)) return false;
			if (!AreEqual(this.greaterOrEqual, _Typed.greaterOrEqual)) return false;
			if (!AreEqual(this.lessOrEqual, _Typed.lessOrEqual)) return false;
			if (!AreEqual(this.present, _Typed.present)) return false;
			if (!AreEqual(this.approximateMatch, _Typed.approximateMatch)) return false;
			if (!AreEqual(this.extensibleMatch, _Typed.extensibleMatch)) return false;
			if (!AreEqual(this.contextPresent, _Typed.contextPresent)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.equality);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substrings);
			_Result ^= _Result << 5 ^ CalcHashCode(this.greaterOrEqual);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lessOrEqual);
			_Result ^= _Result << 5 ^ CalcHashCode(this.present);
			_Result ^= _Result << 5 ^ CalcHashCode(this.approximateMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensibleMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextPresent);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.35.5":   // filterItem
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

	public partial class MatchingRuleAssertion : Asn1.Construct
	{
		public Asn1.ObjectId[] matchingRule;
		public Asn1.ObjectId type;
		public object matchValue;
		public bool? dnAttributes = false;

		public static Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion _Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion();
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
			this.matchingRule = ReadArrayExplicit<Asn1.ObjectId>(Reader, 1, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.matchingRule, _DefinedValues.matchingRuleSize)))
				throw new Asn1F.AsnContentException("matchingRule out of bounds.");
			TryReadObjectIdExplicit(Reader, 2, this.type, out this.type);
			this.matchValue = ReadAnyExplicit(Reader, 3);
			TryReadBooleanExplicit(Reader, 4, this.dnAttributes, out this.dnAttributes);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.MatchingRuleAssertion();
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
				if (!(Asn1.Construct.CheckSize(this.matchingRule, _DefinedValues.matchingRuleSize)))
					throw new Asn1F.AsnContentException("matchingRule out of bounds.");
				WriteSetOfExplicit(Writer, 1, this.matchingRule, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
				if (!(this.type is null))
					WriteObjectIdExplicit(Writer, 2, this.type);
				WriteAnyExplicit(Writer, 3, this.matchValue);
				if (this.dnAttributes.HasValue && !this.dnAttributes.Value.Equals(false))
					WriteBooleanExplicit(Writer, 4, this.dnAttributes.Value);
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

	public partial class PagedResultsRequest : Asn1.Construct
	{
		public partial class newRequestSeq : Asn1.Construct
		{
			public System.Numerics.BigInteger pageSize;
			public SortKey[] sortKeys;
			public bool? reverse = false;
			public bool? unmerged = false;
			public System.Numerics.BigInteger? pageNumber;

			public static newRequestSeq Create(Asn1F.AsnReader Reader)
			{
				newRequestSeq _Result = new newRequestSeq();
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
				this.pageSize = ReadInteger(Reader);
				TryReadSequenceOf<SortKey>(Reader, (Asn1F.AsnReader _Reader1, out SortKey _Item1) => SortKey.TryCreate(_Reader1, out _Item1), this.sortKeys, out this.sortKeys);
				if (!(this.sortKeys is null))
				{
					if (!(Asn1.Construct.CheckSize(this.sortKeys, _DefinedValues.sortKeysSize)))
						throw new Asn1F.AsnContentException("sortKeys out of bounds.");
				}
				TryReadBooleanExplicit(Reader, 1, this.reverse, out this.reverse);
				TryReadBooleanExplicit(Reader, 2, this.unmerged, out this.unmerged);
				TryReadIntegerExplicit(Reader, 3, this.pageNumber, out this.pageNumber);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out newRequestSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new newRequestSeq();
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
					WriteInteger(Writer, this.pageSize);
					if (!(this.sortKeys is null))
					{
						if (!(Asn1.Construct.CheckSize(this.sortKeys, _DefinedValues.sortKeysSize)))
							throw new Asn1F.AsnContentException("sortKeys out of bounds.");
					}
					if (!(this.sortKeys is null))
						WriteArray(Writer, this.sortKeys, (Asn1F.AsnWriter _Writer1, SortKey _Item1) => _Item1.Write(_Writer1));
					if (this.reverse.HasValue && !this.reverse.Value.Equals(false))
						WriteBooleanExplicit(Writer, 1, this.reverse.Value);
					if (this.unmerged.HasValue && !this.unmerged.Value.Equals(false))
						WriteBooleanExplicit(Writer, 2, this.unmerged.Value);
					if (this.pageNumber.HasValue)
						WriteIntegerExplicit(Writer, 3, this.pageNumber.Value);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is newRequestSeq _Typed)) return false;
				if (this.GetType() == typeof(newRequestSeq) && Object.GetType() != typeof(newRequestSeq)) return Object.Equals(this);
				if (!AreEqual(this.pageSize, _Typed.pageSize)) return false;
				if (!AreEqual(this.sortKeys, _Typed.sortKeys)) return false;
				if (!AreEqual(this.reverse, _Typed.reverse)) return false;
				if (!AreEqual(this.unmerged, _Typed.unmerged)) return false;
				if (!AreEqual(this.pageNumber, _Typed.pageNumber)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.pageSize);
				_Result ^= _Result << 5 ^ CalcHashCode(this.sortKeys);
				_Result ^= _Result << 5 ^ CalcHashCode(this.reverse);
				_Result ^= _Result << 5 ^ CalcHashCode(this.unmerged);
				_Result ^= _Result << 5 ^ CalcHashCode(this.pageNumber);
				return _Result;
			}
		}

		public enum _Options
		{
			newRequest,
			queryReference,
			abandonQuery
		}

		public _Options _choice;
		public newRequestSeq newRequest;
		public byte[] queryReference;
		public byte[] abandonQuery;

		public static PagedResultsRequest Create(Asn1F.AsnReader Reader)
		{
			PagedResultsRequest _Result = new PagedResultsRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.newRequest = newRequestSeq.Create(Reader);
					this._choice = _Options.newRequest;
					break;

				case 4: // OctetString
				case 36: // OctetString, constructed
					this.queryReference = ReadOctetString(Reader);
					this._choice = _Options.queryReference;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.abandonQuery = ReadOctetStringExplicit(Reader, 0);
					this._choice = _Options.abandonQuery;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PagedResultsRequest _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 4:
				case 36:
				case 48:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PagedResultsRequest();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.newRequest:
					if (!(this.newRequest is null))
						this.newRequest.Write(Writer);
					break;

				case _Options.queryReference:
					if (!(this.queryReference is null))
						WriteOctetString(Writer, this.queryReference);
					break;

				case _Options.abandonQuery:
					if (!(this.abandonQuery is null))
						WriteOctetStringExplicit(Writer, 0, this.abandonQuery);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PagedResultsRequest _Typed)) return false;
			if (this.GetType() == typeof(PagedResultsRequest) && Object.GetType() != typeof(PagedResultsRequest)) return Object.Equals(this);
			if (!AreEqual(this.newRequest, _Typed.newRequest)) return false;
			if (!AreEqual(this.queryReference, _Typed.queryReference)) return false;
			if (!AreEqual(this.abandonQuery, _Typed.abandonQuery)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.newRequest);
			_Result ^= _Result << 5 ^ CalcHashCode(this.queryReference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.abandonQuery);
			return _Result;
		}
	}

	public partial class SortKey : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public Asn1.ObjectId orderingRule;

		public static SortKey Create(Asn1F.AsnReader Reader)
		{
			SortKey _Result = new SortKey();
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
			TryReadObjectId(Reader, this.orderingRule, out this.orderingRule);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SortKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SortKey();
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
				if (!(this.orderingRule is null))
					WriteObjectId(Writer, this.orderingRule);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SortKey _Typed)) return false;
			if (this.GetType() == typeof(SortKey) && Object.GetType() != typeof(SortKey)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqual(this.orderingRule, _Typed.orderingRule)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.orderingRule);
			return _Result;
		}
	}

	public partial class SecurityParameters : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath certification_path;
		public AttributeTypeAndValue[][] name;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time time;
		public byte[] random;
		public ProtectionRequest? target;
		public Code operationCode;
		public ErrorProtectionRequest? errorProtection;
		public Code errorCode;

		public static SecurityParameters Create(Asn1F.AsnReader Reader)
		{
			SecurityParameters _Result = new SecurityParameters();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath>(Reader, 0, this.certification_path, out this.certification_path);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.name, out this.name);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time>(Reader, 2, this.time, out this.time);
			TryReadBitStringExplicit(Reader, 3, this.random, out this.random);
			TryReadEnumerationExplicit<ProtectionRequest>(Reader, 4, this.target, out this.target);
			TryReadConstructExplicit<Code>(Reader, 6, this.operationCode, out this.operationCode);
			TryReadEnumerationExplicit<ErrorProtectionRequest>(Reader, 8, this.errorProtection, out this.errorProtection);
			TryReadConstructExplicit<Code>(Reader, 9, this.errorCode, out this.errorCode);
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

				case 166:
					return 5;

				case 168:
					return 6;

				case 169:
					return 7;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecurityParameters _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SecurityParameters();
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
			if (!(this.certification_path is null))
				WriteConstructExplicit(Writer, 0, this.certification_path);
			if (!(this.name is null))
				WriteArrayExplicit(Writer, 1, this.name, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.time is null))
				WriteConstructExplicit(Writer, 2, this.time);
			if (!(this.random is null))
				WriteBitStringExplicit(Writer, 3, this.random);
			if (this.target.HasValue)
				WriteIntegerExplicit(Writer, 4, (long)this.target.Value);
			if (!(this.operationCode is null))
				WriteConstructExplicit(Writer, 6, this.operationCode);
			if (this.errorProtection.HasValue)
				WriteIntegerExplicit(Writer, 8, (long)this.errorProtection.Value);
			if (!(this.errorCode is null))
				WriteConstructExplicit(Writer, 9, this.errorCode);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecurityParameters _Typed)) return false;
			if (this.GetType() == typeof(SecurityParameters) && Object.GetType() != typeof(SecurityParameters)) return Object.Equals(this);
			if (!AreEqual(this.certification_path, _Typed.certification_path)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.time, _Typed.time)) return false;
			if (!AreEqual(this.random, _Typed.random)) return false;
			if (!AreEqual(this.target, _Typed.target)) return false;
			if (!AreEqual(this.operationCode, _Typed.operationCode)) return false;
			if (!AreEqual(this.errorProtection, _Typed.errorProtection)) return false;
			if (!AreEqual(this.errorCode, _Typed.errorCode)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certification_path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.time);
			_Result ^= _Result << 5 ^ CalcHashCode(this.random);
			_Result ^= _Result << 5 ^ CalcHashCode(this.target);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationCode);
			_Result ^= _Result << 5 ^ CalcHashCode(this.errorProtection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.errorCode);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ProtectionRequest : long
	{
		none = 0,
		signed = 1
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

		public static Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time _Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time();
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

	[Asn1.Extensible]
	public enum ErrorProtectionRequest : long
	{
		none = 0,
		signed = 1
	}

	public partial class directoryBind : OPERATION
	{
		public directoryBind()
		{
			this.ArgumentType = new DirectoryBindArgument();
			this.ResultType = new DirectoryBindResult();
			this.Errors = new ERROR[] { new directoryBindError() };
		}

		public new static directoryBind Create(Asn1F.AsnReader Reader)
		{
			directoryBind _Result = new directoryBind();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directoryBind _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directoryBind();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DirectoryBindArgument : Asn1.Construct
	{
		public Credentials credentials;
		public Versions? versions = Versions.v1;

		public static DirectoryBindArgument Create(Asn1F.AsnReader Reader)
		{
			DirectoryBindArgument _Result = new DirectoryBindArgument();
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
			TryReadConstructExplicit<Credentials>(Reader, 0, this.credentials, out this.credentials);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out DirectoryBindArgument _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new DirectoryBindArgument();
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
			if (!(Object is DirectoryBindArgument _Typed)) return false;
			if (this.GetType() == typeof(DirectoryBindArgument) && Object.GetType() != typeof(DirectoryBindArgument)) return Object.Equals(this);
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

	public partial class Credentials : Asn1.Construct
	{
		public enum _Options
		{
			simple,
			strong,
			externalProcedure,
			spkm,
			sasl
		}

		public _Options _choice;
		public SimpleCredentials simple;
		public StrongCredentials strong;
		public EXTERNAL externalProcedure;
		public SpkmCredentials spkm;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials sasl;

		public static Credentials Create(Asn1F.AsnReader Reader)
		{
			Credentials _Result = new Credentials();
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

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.sasl = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials>(Reader, 4);
					this._choice = _Options.sasl;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Credentials _Result)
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

			_Result = new Credentials();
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

				case _Options.sasl:
					if (!(this.sasl is null))
						WriteConstructExplicit(Writer, 4, this.sasl);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Credentials _Typed)) return false;
			if (this.GetType() == typeof(Credentials) && Object.GetType() != typeof(Credentials)) return Object.Equals(this);
			if (!AreEqual(this.simple, _Typed.simple)) return false;
			if (!AreEqual(this.strong, _Typed.strong)) return false;
			if (!AreEqual(this.externalProcedure, _Typed.externalProcedure)) return false;
			if (!AreEqual(this.spkm, _Typed.spkm)) return false;
			if (!AreEqual(this.sasl, _Typed.sasl)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.simple);
			_Result ^= _Result << 5 ^ CalcHashCode(this.strong);
			_Result ^= _Result << 5 ^ CalcHashCode(this.externalProcedure);
			_Result ^= _Result << 5 ^ CalcHashCode(this.spkm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sasl);
			return _Result;
		}
	}

	public partial class SimpleCredentials : Asn1.Construct
	{
		public partial class validitySet : Asn1.Construct
		{
			public partial class time1Choice : Asn1.Construct
			{
				public enum _Options
				{
					utc,
					gt
				}

				public _Options _choice;
				public System.DateTimeOffset? utc;
				public System.DateTimeOffset? gt;

				public static time1Choice Create(Asn1F.AsnReader Reader)
				{
					time1Choice _Result = new time1Choice();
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
							this.utc = ReadUtcTime(Reader);
							this._choice = _Options.utc;
							break;

						case 24: // GeneralizedTime
						case 56: // GeneralizedTime, constructed
							this.gt = ReadGeneralizedTime(Reader);
							this._choice = _Options.gt;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out time1Choice _Result)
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

					_Result = new time1Choice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.utc:
							if (this.utc.HasValue)
								WriteUtcTime(Writer, this.utc.Value);
							break;

						case _Options.gt:
							if (this.gt.HasValue)
								WriteGeneralizedTime(Writer, this.gt.Value);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is time1Choice _Typed)) return false;
					if (this.GetType() == typeof(time1Choice) && Object.GetType() != typeof(time1Choice)) return Object.Equals(this);
					if (!AreEqual(this.utc, _Typed.utc)) return false;
					if (!AreEqual(this.gt, _Typed.gt)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.utc);
					_Result ^= _Result << 5 ^ CalcHashCode(this.gt);
					return _Result;
				}
			}

			public partial class time2Choice : Asn1.Construct
			{
				public enum _Options
				{
					utc,
					gt
				}

				public _Options _choice;
				public System.DateTimeOffset? utc;
				public System.DateTimeOffset? gt;

				public static time2Choice Create(Asn1F.AsnReader Reader)
				{
					time2Choice _Result = new time2Choice();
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
							this.utc = ReadUtcTime(Reader);
							this._choice = _Options.utc;
							break;

						case 24: // GeneralizedTime
						case 56: // GeneralizedTime, constructed
							this.gt = ReadGeneralizedTime(Reader);
							this._choice = _Options.gt;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out time2Choice _Result)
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

					_Result = new time2Choice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.utc:
							if (this.utc.HasValue)
								WriteUtcTime(Writer, this.utc.Value);
							break;

						case _Options.gt:
							if (this.gt.HasValue)
								WriteGeneralizedTime(Writer, this.gt.Value);
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is time2Choice _Typed)) return false;
					if (this.GetType() == typeof(time2Choice) && Object.GetType() != typeof(time2Choice)) return Object.Equals(this);
					if (!AreEqual(this.utc, _Typed.utc)) return false;
					if (!AreEqual(this.gt, _Typed.gt)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.utc);
					_Result ^= _Result << 5 ^ CalcHashCode(this.gt);
					return _Result;
				}
			}

			public time1Choice time1;
			public time2Choice time2;
			public byte[] random1;
			public byte[] random2;

			public static validitySet Create(Asn1F.AsnReader Reader)
			{
				validitySet _Result = new validitySet();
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
				TryReadConstructExplicit<time1Choice>(Reader, 0, this.time1, out this.time1);
				TryReadConstructExplicit<time2Choice>(Reader, 1, this.time2, out this.time2);
				TryReadBitStringExplicit(Reader, 2, this.random1, out this.random1);
				TryReadBitStringExplicit(Reader, 3, this.random2, out this.random2);

				Reader.ThrowIfNotEmpty();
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

			public static bool TryCreate(Asn1F.AsnReader Reader, out validitySet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new validitySet();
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
				if (!(this.time1 is null))
					WriteConstructExplicit(Writer, 0, this.time1);
				if (!(this.time2 is null))
					WriteConstructExplicit(Writer, 1, this.time2);
				if (!(this.random1 is null))
					WriteBitStringExplicit(Writer, 2, this.random1);
				if (!(this.random2 is null))
					WriteBitStringExplicit(Writer, 3, this.random2);

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is validitySet _Typed)) return false;
				if (this.GetType() == typeof(validitySet) && Object.GetType() != typeof(validitySet)) return Object.Equals(this);
				if (!AreEqual(this.time1, _Typed.time1)) return false;
				if (!AreEqual(this.time2, _Typed.time2)) return false;
				if (!AreEqual(this.random1, _Typed.random1)) return false;
				if (!AreEqual(this.random2, _Typed.random2)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.time1);
				_Result ^= _Result << 5 ^ CalcHashCode(this.time2);
				_Result ^= _Result << 5 ^ CalcHashCode(this.random1);
				_Result ^= _Result << 5 ^ CalcHashCode(this.random2);
				return _Result;
			}
		}

		public partial class passwordChoice : Asn1.Construct
		{
			public enum _Options
			{
				unprotected,
				@protected,
				userPwd
			}

			public _Options _choice;
			public byte[] unprotected;
			public HASH @protected;
			public UserPwd userPwd;

			public static passwordChoice Create(Asn1F.AsnReader Reader)
			{
				passwordChoice _Result = new passwordChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 4: // OctetString
					case 36: // OctetString, constructed
						this.unprotected = ReadOctetString(Reader);
						this._choice = _Options.unprotected;
						break;

					case 48: // SequenceOf, constructed
						this.@protected = HASH.Create(Reader);
						this._choice = _Options.@protected;
						break;

					case 160: // CONTEXT SPECIFIC [0], constructed
						this.userPwd = ReadConstructExplicit<UserPwd>(Reader, 0);
						this._choice = _Options.userPwd;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out passwordChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 4:
					case 36:
					case 48:
					case 160:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new passwordChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.unprotected:
						if (!(this.unprotected is null))
							WriteOctetString(Writer, this.unprotected);
						break;

					case _Options.@protected:
						if (!(this.@protected is null))
							this.@protected.Write(Writer);
						break;

					case _Options.userPwd:
						if (!(this.userPwd is null))
							WriteConstructExplicit(Writer, 0, this.userPwd);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is passwordChoice _Typed)) return false;
				if (this.GetType() == typeof(passwordChoice) && Object.GetType() != typeof(passwordChoice)) return Object.Equals(this);
				if (!AreEqual(this.unprotected, _Typed.unprotected)) return false;
				if (!AreEqual(this.@protected, _Typed.@protected)) return false;
				if (!AreEqual(this.userPwd, _Typed.userPwd)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.unprotected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.@protected);
				_Result ^= _Result << 5 ^ CalcHashCode(this.userPwd);
				return _Result;
			}
		}

		public AttributeTypeAndValue[][] name;
		public validitySet validity;
		public passwordChoice password;

		public static SimpleCredentials Create(Asn1F.AsnReader Reader)
		{
			SimpleCredentials _Result = new SimpleCredentials();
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
			this.name = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			TryReadConstructExplicit<validitySet>(Reader, 1, this.validity, out this.validity);
			TryReadConstructExplicit<passwordChoice>(Reader, 2, this.password, out this.password);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SimpleCredentials _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SimpleCredentials();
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
				WriteArrayExplicit(Writer, 0, this.name, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (!(this.validity is null))
					WriteConstructExplicit(Writer, 1, this.validity);
				if (!(this.password is null))
					WriteConstructExplicit(Writer, 2, this.password);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SimpleCredentials _Typed)) return false;
			if (this.GetType() == typeof(SimpleCredentials) && Object.GetType() != typeof(SimpleCredentials)) return Object.Equals(this);
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.validity, _Typed.validity)) return false;
			if (!AreEqual(this.password, _Typed.password)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.password);
			return _Result;
		}
	}

	public partial class StrongCredentials : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath certification_path;
		public Token bind_token;
		public AttributeTypeAndValue[][] name;
		public AttributeCertificationPath attributeCertificationPath;

		public static StrongCredentials Create(Asn1F.AsnReader Reader)
		{
			StrongCredentials _Result = new StrongCredentials();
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
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath>(Reader, 0, this.certification_path, out this.certification_path);
			this.bind_token = ReadConstructExplicit<Token>(Reader, 1);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 2, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.name, out this.name);
			TryReadConstructExplicit<AttributeCertificationPath>(Reader, 3, this.attributeCertificationPath, out this.attributeCertificationPath);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out StrongCredentials _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new StrongCredentials();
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
			if (!(this.certification_path is null))
				WriteConstructExplicit(Writer, 0, this.certification_path);
			WriteConstructExplicit(Writer, 1, this.bind_token);
			if (!(this.name is null))
				WriteArrayExplicit(Writer, 2, this.name, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.attributeCertificationPath is null))
				WriteConstructExplicit(Writer, 3, this.attributeCertificationPath);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is StrongCredentials _Typed)) return false;
			if (this.GetType() == typeof(StrongCredentials) && Object.GetType() != typeof(StrongCredentials)) return Object.Equals(this);
			if (!AreEqual(this.certification_path, _Typed.certification_path)) return false;
			if (!AreEqual(this.bind_token, _Typed.bind_token)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.attributeCertificationPath, _Typed.attributeCertificationPath)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certification_path);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bind_token);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeCertificationPath);
			return _Result;
		}
	}

	public partial class SpkmCredentials : Asn1.Construct
	{
		public enum _Options
		{
			req,
			rep
		}

		public _Options _choice;
		public SPKM_REQ req;
		public SPKM_REP_TI rep;

		public static SpkmCredentials Create(Asn1F.AsnReader Reader)
		{
			SpkmCredentials _Result = new SpkmCredentials();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.req = ReadConstructExplicit<SPKM_REQ>(Reader, 0);
					this._choice = _Options.req;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.rep = ReadConstructExplicit<SPKM_REP_TI>(Reader, 1);
					this._choice = _Options.rep;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SpkmCredentials _Result)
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

			_Result = new SpkmCredentials();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.req:
					if (!(this.req is null))
						WriteConstructExplicit(Writer, 0, this.req);
					break;

				case _Options.rep:
					if (!(this.rep is null))
						WriteConstructExplicit(Writer, 1, this.rep);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SpkmCredentials _Typed)) return false;
			if (this.GetType() == typeof(SpkmCredentials) && Object.GetType() != typeof(SpkmCredentials)) return Object.Equals(this);
			if (!AreEqual(this.req, _Typed.req)) return false;
			if (!AreEqual(this.rep, _Typed.rep)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.req);
			_Result ^= _Result << 5 ^ CalcHashCode(this.rep);
			return _Result;
		}
	}

	public partial class SaslCredentials : Asn1.Construct
	{
		public partial class mechanismChoice : Asn1.Construct
		{
			public enum _Options
			{
				teletexString,
				printableString,
				bmpString,
				universalString,
				uTF8String
			}

			public _Options _choice;
			public string teletexString;
			public string printableString;
			public string bmpString;
			public string universalString;
			public string uTF8String;

			public static mechanismChoice Create(Asn1F.AsnReader Reader)
			{
				mechanismChoice _Result = new mechanismChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 20: // TeletexString
					case 52: // TeletexString, constructed
						this.teletexString = ReadString(Reader, Asn1F.UniversalTagNumber.TeletexString);
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out mechanismChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 12:
					case 19:
					case 20:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new mechanismChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						if (!(this.uTF8String is null))
							WriteString(Writer, this.uTF8String, Asn1F.UniversalTagNumber.UTF8String);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is mechanismChoice _Typed)) return false;
				if (this.GetType() == typeof(mechanismChoice) && Object.GetType() != typeof(mechanismChoice)) return Object.Equals(this);
				if (!AreEqual(this.teletexString, _Typed.teletexString)) return false;
				if (!AreEqual(this.printableString, _Typed.printableString)) return false;
				if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
				if (!AreEqual(this.universalString, _Typed.universalString)) return false;
				if (!AreEqual(this.uTF8String, _Typed.uTF8String)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.teletexString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.printableString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.universalString);
				_Result ^= _Result << 5 ^ CalcHashCode(this.uTF8String);
				return _Result;
			}
		}

		public mechanismChoice mechanism;
		public byte[] credentials;
		public bool? saslAbort = false;

		public static Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials _Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials();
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
			this.mechanism = ReadConstructExplicit<mechanismChoice>(Reader, 0);
			TryReadOctetStringExplicit(Reader, 1, this.credentials, out this.credentials);
			TryReadBooleanExplicit(Reader, 2, this.saslAbort, out this.saslAbort);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.SaslCredentials();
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
				WriteConstructExplicit(Writer, 0, this.mechanism);
				if (!(this.credentials is null))
					WriteOctetStringExplicit(Writer, 1, this.credentials);
				if (this.saslAbort.HasValue && !this.saslAbort.Value.Equals(false))
					WriteBooleanExplicit(Writer, 2, this.saslAbort.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SaslCredentials _Typed)) return false;
			if (this.GetType() == typeof(SaslCredentials) && Object.GetType() != typeof(SaslCredentials)) return Object.Equals(this);
			if (!AreEqual(this.mechanism, _Typed.mechanism)) return false;
			if (!AreEqual(this.credentials, _Typed.credentials)) return false;
			if (!AreEqual(this.saslAbort, _Typed.saslAbort)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.mechanism);
			_Result ^= _Result << 5 ^ CalcHashCode(this.credentials);
			_Result ^= _Result << 5 ^ CalcHashCode(this.saslAbort);
			return _Result;
		}
	}

	public partial class Token : Asn1.Construct
	{
		public TokenContent toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static Token Create(Asn1F.AsnReader Reader)
		{
			Token _Result = new Token();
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
			this.toBeSigned = TokenContent.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Token _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Token();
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
			if (!(Object is Token _Typed)) return false;
			if (this.GetType() == typeof(Token) && Object.GetType() != typeof(Token)) return Object.Equals(this);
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

	public partial class TokenContent : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithm;
		public AttributeTypeAndValue[][] name;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time time;
		public byte[] random;
		public byte[] response;

		public static TokenContent Create(Asn1F.AsnReader Reader)
		{
			TokenContent _Result = new TokenContent();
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
			this.algorithm = ReadConstructExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0);
			this.name = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.time = ReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Time>(Reader, 2);
			this.random = ReadBitStringExplicit(Reader, 3);
			TryReadBitStringExplicit(Reader, 4, this.response, out this.response);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TokenContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TokenContent();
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
				WriteConstructExplicit(Writer, 0, this.algorithm);
				WriteArrayExplicit(Writer, 1, this.name, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				WriteConstructExplicit(Writer, 2, this.time);
				WriteBitStringExplicit(Writer, 3, this.random);
				if (!(this.response is null))
					WriteBitStringExplicit(Writer, 4, this.response);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TokenContent _Typed)) return false;
			if (this.GetType() == typeof(TokenContent) && Object.GetType() != typeof(TokenContent)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.time, _Typed.time)) return false;
			if (!AreEqual(this.random, _Typed.random)) return false;
			if (!AreEqual(this.response, _Typed.response)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.time);
			_Result ^= _Result << 5 ^ CalcHashCode(this.random);
			_Result ^= _Result << 5 ^ CalcHashCode(this.response);
			return _Result;
		}
	}

	[System.Flags]
	public enum Versions
	{
		v1 = 1,
		v2 = 2
	}

	public partial class DirectoryBindResult : Asn1.Construct
	{
		public Credentials credentials;
		public Versions? versions = Versions.v1;
		public PwdResponseValue pwdResponseValue;

		public static DirectoryBindResult Create(Asn1F.AsnReader Reader)
		{
			DirectoryBindResult _Result = new DirectoryBindResult();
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
			TryReadConstructExplicit<Credentials>(Reader, 0, this.credentials, out this.credentials);
			TryReadEnumerationExplicit<Versions>(Reader, 1, this.versions, out this.versions);
			TryReadConstructExplicit<PwdResponseValue>(Reader, 2, this.pwdResponseValue, out this.pwdResponseValue);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out DirectoryBindResult _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new DirectoryBindResult();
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
			if (!(this.pwdResponseValue is null))
				WriteConstructExplicit(Writer, 2, this.pwdResponseValue);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DirectoryBindResult _Typed)) return false;
			if (this.GetType() == typeof(DirectoryBindResult) && Object.GetType() != typeof(DirectoryBindResult)) return Object.Equals(this);
			if (!AreEqual(this.credentials, _Typed.credentials)) return false;
			if (!AreEqual(this.versions, _Typed.versions)) return false;
			if (!AreEqual(this.pwdResponseValue, _Typed.pwdResponseValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.credentials);
			_Result ^= _Result << 5 ^ CalcHashCode(this.versions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pwdResponseValue);
			return _Result;
		}
	}

	public partial class PwdResponseValue : Asn1.Construct
	{
		public partial class warningChoice : Asn1.Construct
		{
			public enum _Options
			{
				timeLeft,
				graceRemaining
			}

			public _Options _choice;
			public System.Numerics.BigInteger? timeLeft;
			public System.Numerics.BigInteger? graceRemaining;

			public static warningChoice Create(Asn1F.AsnReader Reader)
			{
				warningChoice _Result = new warningChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.timeLeft = ReadIntegerExplicit(Reader, 0);
						if (!(Asn1.Construct.CheckInSet(this.timeLeft, _DefinedValues.timeLeftInSet)))
							throw new Asn1F.AsnContentException("timeLeft out of bounds.");
						this._choice = _Options.timeLeft;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.graceRemaining = ReadIntegerExplicit(Reader, 1);
						if (!(Asn1.Construct.CheckInSet(this.graceRemaining, _DefinedValues.graceRemainingInSet)))
							throw new Asn1F.AsnContentException("graceRemaining out of bounds.");
						this._choice = _Options.graceRemaining;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out warningChoice _Result)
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

				_Result = new warningChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.timeLeft:
						if (!(Asn1.Construct.CheckInSet(this.timeLeft, _DefinedValues.timeLeftInSet)))
							throw new Asn1F.AsnContentException("timeLeft out of bounds.");
						if (this.timeLeft.HasValue)
							WriteIntegerExplicit(Writer, 0, this.timeLeft.Value);
						break;

					case _Options.graceRemaining:
						if (!(Asn1.Construct.CheckInSet(this.graceRemaining, _DefinedValues.graceRemainingInSet)))
							throw new Asn1F.AsnContentException("graceRemaining out of bounds.");
						if (this.graceRemaining.HasValue)
							WriteIntegerExplicit(Writer, 1, this.graceRemaining.Value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is warningChoice _Typed)) return false;
				if (this.GetType() == typeof(warningChoice) && Object.GetType() != typeof(warningChoice)) return Object.Equals(this);
				if (!AreEqual(this.timeLeft, _Typed.timeLeft)) return false;
				if (!AreEqual(this.graceRemaining, _Typed.graceRemaining)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.timeLeft);
				_Result ^= _Result << 5 ^ CalcHashCode(this.graceRemaining);
				return _Result;
			}
		}

		[Asn1.Extensible]
		public enum errorEnum
		{
			passwordExpired = 0,
			changeAfterReset = 1
		}

		public warningChoice warning;
		public errorEnum? error;

		public static PwdResponseValue Create(Asn1F.AsnReader Reader)
		{
			PwdResponseValue _Result = new PwdResponseValue();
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
			warningChoice.TryCreate(Reader, out this.warning);
			TryReadEnumeration<errorEnum>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.error, out this.error);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PwdResponseValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PwdResponseValue();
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
				if (!(this.warning is null))
					this.warning.Write(Writer);
				if (this.error.HasValue)
					WriteEnumeration(Writer, this.error.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PwdResponseValue _Typed)) return false;
			if (this.GetType() == typeof(PwdResponseValue) && Object.GetType() != typeof(PwdResponseValue)) return Object.Equals(this);
			if (!AreEqual(this.warning, _Typed.warning)) return false;
			if (!AreEqual(this.error, _Typed.error)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.warning);
			_Result ^= _Result << 5 ^ CalcHashCode(this.error);
			return _Result;
		}
	}

	public partial class directoryBindError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class unsignedSet : Asn1.Construct
			{
				public partial class errorChoice : Asn1.Construct
				{
					public enum _Options
					{
						serviceError,
						securityError
					}

					public _Options _choice;
					public ServiceProblem? serviceError;
					public SecurityProblem? securityError;

					public static errorChoice Create(Asn1F.AsnReader Reader)
					{
						errorChoice _Result = new errorChoice();
						_Result.Read(Reader);
						return _Result;
					}

					public override void Read(Asn1F.AsnReader Reader)
					{
						Asn1F.Asn1Tag Tag = Reader.PeekTag();

						switch (ToInt32(Tag))
						{
							case 161: // CONTEXT SPECIFIC [1], constructed
								this.serviceError = ReadEnumerationExplicit<ServiceProblem>(Reader, 1);
								this._choice = _Options.serviceError;
								break;

							case 162: // CONTEXT SPECIFIC [2], constructed
								this.securityError = ReadEnumerationExplicit<SecurityProblem>(Reader, 2);
								this._choice = _Options.securityError;
								break;

							default:
								throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
						}
					}

					public static bool TryCreate(Asn1F.AsnReader Reader, out errorChoice _Result)
					{
						if (!Reader.HasData)
						{
							_Result = null;
							return false;
						}

						switch (ToInt32(Reader.PeekTag()))
						{
							case 161:
							case 162:
								break;

							default:
								_Result = null;
								return false;
						}

						_Result = new errorChoice();
						_Result.Read(Reader);
						return true;
					}

					public override void Write(Asn1F.AsnWriter Writer)
					{
						switch (this._choice)
						{
							case _Options.serviceError:
								if (this.serviceError.HasValue)
									WriteIntegerExplicit(Writer, 1, (long)this.serviceError.Value);
								break;

							case _Options.securityError:
								if (this.securityError.HasValue)
									WriteIntegerExplicit(Writer, 2, (long)this.securityError.Value);
								break;

							default:
								throw new Asn1F.AsnContentException("No option selected.");
						}
					}

					public override bool Equals(object Object)
					{
						if (!(Object is errorChoice _Typed)) return false;
						if (this.GetType() == typeof(errorChoice) && Object.GetType() != typeof(errorChoice)) return Object.Equals(this);
						if (!AreEqual(this.serviceError, _Typed.serviceError)) return false;
						if (!AreEqual(this.securityError, _Typed.securityError)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.serviceError);
						_Result ^= _Result << 5 ^ CalcHashCode(this.securityError);
						return _Result;
					}
				}

				public Versions? versions = Versions.v1;
				public errorChoice error;
				public SecurityParameters securityParameters;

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
					TryReadEnumerationExplicit<Versions>(Reader, 0, this.versions, out this.versions);
					this.error = errorChoice.Create(Reader);
					TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);

					Reader.ThrowIfNotEmpty();
				}

				private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
				{
					switch (ToInt32(Tag))
					{
						case 160:
							return 0;

						case 161:
						case 162:
							return 1;

						case 190:
							return 2;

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
					if (this.versions.HasValue && !this.versions.Value.Equals(Versions.v1))
						WriteBitStringExplicit(Writer, 0, this.versions.Value);
					this.error.Write(Writer);
					if (!(this.securityParameters is null))
						WriteConstructExplicit(Writer, 30, this.securityParameters);

					WriteSet(Writer0, Tag, Writer);
				}

				public override bool Equals(object Object)
				{
					if (!(Object is unsignedSet _Typed)) return false;
					if (this.GetType() == typeof(unsignedSet) && Object.GetType() != typeof(unsignedSet)) return Object.Equals(this);
					if (!AreEqual(this.versions, _Typed.versions)) return false;
					if (!AreEqual(this.error, _Typed.error)) return false;
					if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.versions);
					_Result ^= _Result << 5 ^ CalcHashCode(this.error);
					_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
					return _Result;
				}
			}

			public partial class signedSeq : Asn1.Construct
			{
				public partial class toBeSignedSet : Asn1.Construct
				{
					public partial class errorChoice : Asn1.Construct
					{
						public enum _Options
						{
							serviceError,
							securityError
						}

						public _Options _choice;
						public ServiceProblem? serviceError;
						public SecurityProblem? securityError;

						public static errorChoice Create(Asn1F.AsnReader Reader)
						{
							errorChoice _Result = new errorChoice();
							_Result.Read(Reader);
							return _Result;
						}

						public override void Read(Asn1F.AsnReader Reader)
						{
							Asn1F.Asn1Tag Tag = Reader.PeekTag();

							switch (ToInt32(Tag))
							{
								case 161: // CONTEXT SPECIFIC [1], constructed
									this.serviceError = ReadEnumerationExplicit<ServiceProblem>(Reader, 1);
									this._choice = _Options.serviceError;
									break;

								case 162: // CONTEXT SPECIFIC [2], constructed
									this.securityError = ReadEnumerationExplicit<SecurityProblem>(Reader, 2);
									this._choice = _Options.securityError;
									break;

								default:
									throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
							}
						}

						public static bool TryCreate(Asn1F.AsnReader Reader, out errorChoice _Result)
						{
							if (!Reader.HasData)
							{
								_Result = null;
								return false;
							}

							switch (ToInt32(Reader.PeekTag()))
							{
								case 161:
								case 162:
									break;

								default:
									_Result = null;
									return false;
							}

							_Result = new errorChoice();
							_Result.Read(Reader);
							return true;
						}

						public override void Write(Asn1F.AsnWriter Writer)
						{
							switch (this._choice)
							{
								case _Options.serviceError:
									if (this.serviceError.HasValue)
										WriteIntegerExplicit(Writer, 1, (long)this.serviceError.Value);
									break;

								case _Options.securityError:
									if (this.securityError.HasValue)
										WriteIntegerExplicit(Writer, 2, (long)this.securityError.Value);
									break;

								default:
									throw new Asn1F.AsnContentException("No option selected.");
							}
						}

						public override bool Equals(object Object)
						{
							if (!(Object is errorChoice _Typed)) return false;
							if (this.GetType() == typeof(errorChoice) && Object.GetType() != typeof(errorChoice)) return Object.Equals(this);
							if (!AreEqual(this.serviceError, _Typed.serviceError)) return false;
							if (!AreEqual(this.securityError, _Typed.securityError)) return false;
							return true;
						}

						public override int GetHashCode()
						{
							int _Result = 0;
							_Result ^= _Result << 5 ^ CalcHashCode(this.serviceError);
							_Result ^= _Result << 5 ^ CalcHashCode(this.securityError);
							return _Result;
						}
					}

					public Versions? versions = Versions.v1;
					public errorChoice error;
					public SecurityParameters securityParameters;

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
						TryReadEnumerationExplicit<Versions>(Reader, 0, this.versions, out this.versions);
						this.error = errorChoice.Create(Reader);
						TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);

						Reader.ThrowIfNotEmpty();
					}

					private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
					{
						switch (ToInt32(Tag))
						{
							case 160:
								return 0;

							case 161:
							case 162:
								return 1;

							case 190:
								return 2;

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
						if (this.versions.HasValue && !this.versions.Value.Equals(Versions.v1))
							WriteBitStringExplicit(Writer, 0, this.versions.Value);
						this.error.Write(Writer);
						if (!(this.securityParameters is null))
							WriteConstructExplicit(Writer, 30, this.securityParameters);

						WriteSet(Writer0, Tag, Writer);
					}

					public override bool Equals(object Object)
					{
						if (!(Object is toBeSignedSet _Typed)) return false;
						if (this.GetType() == typeof(toBeSignedSet) && Object.GetType() != typeof(toBeSignedSet)) return Object.Equals(this);
						if (!AreEqual(this.versions, _Typed.versions)) return false;
						if (!AreEqual(this.error, _Typed.error)) return false;
						if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
						return true;
					}

					public override int GetHashCode()
					{
						int _Result = 0;
						_Result ^= _Result << 5 ^ CalcHashCode(this.versions);
						_Result ^= _Result << 5 ^ CalcHashCode(this.error);
						_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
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

		public directoryBindError()
		{
			this.ParameterType = new ParameterTypeChoice();
		}

		public new static directoryBindError Create(Asn1F.AsnReader Reader)
		{
			directoryBindError _Result = new directoryBindError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directoryBindError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directoryBindError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class read : OPERATION
	{
		public read()
		{
			this.ArgumentType = new ReadArgument();
			this.ResultType = new ReadResult();
			this.Errors = new ERROR[] { new attributeError(), new nameError(), new serviceError(), new referral(), new abandoned(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_read;
		}

		public new static read Create(Asn1F.AsnReader Reader)
		{
			read _Result = new read();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out read _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new read();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ReadArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ReadArgumentData toBeSigned;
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
				this.toBeSigned = ReadArgumentData.Create(Reader);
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
		public ReadArgumentData unsigned;
		public signedSeq signed;

		public static ReadArgument Create(Asn1F.AsnReader Reader)
		{
			ReadArgument _Result = new ReadArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = ReadArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReadArgument _Result)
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

			_Result = new ReadArgument();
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
			if (!(Object is ReadArgument _Typed)) return false;
			if (this.GetType() == typeof(ReadArgument) && Object.GetType() != typeof(ReadArgument)) return Object.Equals(this);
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

	public partial class ReadArgumentData : Asn1.Construct
	{
		public Name @object;
		public EntryInformationSelection selection = new EntryInformationSelection() { };
		public bool? modifyRightsRequest = false;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static ReadArgumentData Create(Asn1F.AsnReader Reader)
		{
			ReadArgumentData _Result = new ReadArgumentData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			TryReadConstructExplicit<EntryInformationSelection>(Reader, 1, this.selection, out this.selection);
			TryReadBooleanExplicit(Reader, 2, this.modifyRightsRequest, out this.modifyRightsRequest);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 190:
					return 3;

				case 189:
					return 4;

				case 188:
					return 5;

				case 187:
					return 6;

				case 186:
					return 7;

				case 185:
					return 8;

				case 184:
					return 9;

				case 183:
					return 10;

				case 182:
					return 11;

				case 181:
					return 12;

				case 180:
					return 13;

				case 179:
					return 14;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReadArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ReadArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			if (!(this.selection is null) && !AreEqual(this.selection, new EntryInformationSelection() { }))
				WriteConstructExplicit(Writer, 1, this.selection);
			if (this.modifyRightsRequest.HasValue && !this.modifyRightsRequest.Value.Equals(false))
				WriteBooleanExplicit(Writer, 2, this.modifyRightsRequest.Value);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ReadArgumentData _Typed)) return false;
			if (this.GetType() == typeof(ReadArgumentData) && Object.GetType() != typeof(ReadArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.selection, _Typed.selection)) return false;
			if (!AreEqual(this.modifyRightsRequest, _Typed.modifyRightsRequest)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.selection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modifyRightsRequest);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class ReadResult : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ReadResultData toBeSigned;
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
				this.toBeSigned = ReadResultData.Create(Reader);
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
		public ReadResultData unsigned;
		public signedSeq signed;

		public static ReadResult Create(Asn1F.AsnReader Reader)
		{
			ReadResult _Result = new ReadResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = ReadResultData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReadResult _Result)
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

			_Result = new ReadResult();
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
			if (!(Object is ReadResult _Typed)) return false;
			if (this.GetType() == typeof(ReadResult) && Object.GetType() != typeof(ReadResult)) return Object.Equals(this);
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

	public partial class ReadResultData : Asn1.Construct
	{
		public EntryInformation entry;
		public ModifyRightsSeq[] modifyRights;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ReadResultData Create(Asn1F.AsnReader Reader)
		{
			ReadResultData _Result = new ReadResultData();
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
			this.entry = ReadConstructExplicit<EntryInformation>(Reader, 0);
			TryReadArrayExplicit<ModifyRightsSeq>(Reader, 1, (Asn1F.AsnReader _Reader1, out ModifyRightsSeq _Item1) => ModifyRightsSeq.TryCreate(_Reader1, out _Item1), this.modifyRights, out this.modifyRights);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize3)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReadResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ReadResultData();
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
			WriteConstructExplicit(Writer, 0, this.entry);
			if (!(this.modifyRights is null))
				WriteSetOfExplicit(Writer, 1, this.modifyRights, (Asn1F.AsnWriter _Writer1, ModifyRightsSeq _Item1) => _Item1.Write(_Writer1));
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize3)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ReadResultData _Typed)) return false;
			if (this.GetType() == typeof(ReadResultData) && Object.GetType() != typeof(ReadResultData)) return Object.Equals(this);
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.modifyRights, _Typed.modifyRights)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.modifyRights);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class ModifyRightsSeq : Asn1.Construct
	{
		public partial class itemChoice : Asn1.Construct
		{
			public enum _Options
			{
				entry,
				attribute,
				@value
			}

			public _Options _choice;
			public object entry;
			public Asn1.ObjectId attribute;
			public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion @value;

			public static itemChoice Create(Asn1F.AsnReader Reader)
			{
				itemChoice _Result = new itemChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.entry = ReadNullExplicit(Reader, 0);
						this._choice = _Options.entry;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.attribute = ReadObjectIdExplicit(Reader, 1);
						this._choice = _Options.attribute;
						break;

					case 162: // CONTEXT SPECIFIC [2], constructed
						this.@value = ReadConstructExplicit<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, 2);
						this._choice = _Options.@value;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out itemChoice _Result)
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

				_Result = new itemChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.entry:
						WriteNullExplicit(Writer, 0);
						break;

					case _Options.attribute:
						if (!(this.attribute is null))
							WriteObjectIdExplicit(Writer, 1, this.attribute);
						break;

					case _Options.@value:
						if (!(this.@value is null))
							WriteConstructExplicit(Writer, 2, this.@value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is itemChoice _Typed)) return false;
				if (this.GetType() == typeof(itemChoice) && Object.GetType() != typeof(itemChoice)) return Object.Equals(this);
				if (!AreEqual(this.entry, _Typed.entry)) return false;
				if (!AreEqual(this.attribute, _Typed.attribute)) return false;
				if (!AreEqual(this.@value, _Typed.@value)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
				_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
				_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
				return _Result;
			}
		}

		[System.Flags]
		public enum permissionEnum
		{
			@add = 1,
			@remove = 2,
			rename = 4,
			move = 8
		}

		public itemChoice item;
		public permissionEnum permission;

		public static ModifyRightsSeq Create(Asn1F.AsnReader Reader)
		{
			ModifyRightsSeq _Result = new ModifyRightsSeq();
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
			this.item = itemChoice.Create(Reader);
			this.permission = ReadEnumerationExplicit<permissionEnum>(Reader, 3);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyRightsSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyRightsSeq();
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
				this.item.Write(Writer);
				WriteBitStringExplicit(Writer, 3, this.permission);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyRightsSeq _Typed)) return false;
			if (this.GetType() == typeof(ModifyRightsSeq) && Object.GetType() != typeof(ModifyRightsSeq)) return Object.Equals(this);
			if (!AreEqual(this.item, _Typed.item)) return false;
			if (!AreEqual(this.permission, _Typed.permission)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.item);
			_Result ^= _Result << 5 ^ CalcHashCode(this.permission);
			return _Result;
		}
	}

	public partial class compare : OPERATION
	{
		public compare()
		{
			this.ArgumentType = new CompareArgument();
			this.ResultType = new CompareResult();
			this.Errors = new ERROR[] { new attributeError(), new nameError(), new serviceError(), new referral(), new abandoned(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_compare;
		}

		public new static compare Create(Asn1F.AsnReader Reader)
		{
			compare _Result = new compare();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out compare _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new compare();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CompareArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public CompareArgumentData toBeSigned;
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
				this.toBeSigned = CompareArgumentData.Create(Reader);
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
		public CompareArgumentData unsigned;
		public signedSeq signed;

		public static CompareArgument Create(Asn1F.AsnReader Reader)
		{
			CompareArgument _Result = new CompareArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = CompareArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out CompareArgument _Result)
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

			_Result = new CompareArgument();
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
			if (!(Object is CompareArgument _Typed)) return false;
			if (this.GetType() == typeof(CompareArgument) && Object.GetType() != typeof(CompareArgument)) return Object.Equals(this);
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

	public partial class CompareArgumentData : Asn1.Construct
	{
		public Name @object;
		public Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion purported;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static CompareArgumentData Create(Asn1F.AsnReader Reader)
		{
			CompareArgumentData _Result = new CompareArgumentData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			this.purported = ReadConstructExplicit<Waher.Security.PKCS.Certificates.InformationFramework.AttributeValueAssertion>(Reader, 1);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 186:
					return 6;

				case 185:
					return 7;

				case 184:
					return 8;

				case 183:
					return 9;

				case 182:
					return 10;

				case 181:
					return 11;

				case 180:
					return 12;

				case 179:
					return 13;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CompareArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new CompareArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			WriteConstructExplicit(Writer, 1, this.purported);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CompareArgumentData _Typed)) return false;
			if (this.GetType() == typeof(CompareArgumentData) && Object.GetType() != typeof(CompareArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.purported, _Typed.purported)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.purported);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class CompareResult : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public CompareResultData toBeSigned;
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
				this.toBeSigned = CompareResultData.Create(Reader);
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
		public CompareResultData unsigned;
		public signedSeq signed;

		public static CompareResult Create(Asn1F.AsnReader Reader)
		{
			CompareResult _Result = new CompareResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = CompareResultData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out CompareResult _Result)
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

			_Result = new CompareResult();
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
			if (!(Object is CompareResult _Typed)) return false;
			if (this.GetType() == typeof(CompareResult) && Object.GetType() != typeof(CompareResult)) return Object.Equals(this);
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

	public partial class CompareResultData : Asn1.Construct
	{
		public Name name;
		public bool matched;
		public bool? fromEntry = true;
		public Asn1.ObjectId matchedSubtype;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static CompareResultData Create(Asn1F.AsnReader Reader)
		{
			CompareResultData _Result = new CompareResultData();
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
			Name.TryCreate(Reader, out this.name);
			this.matched = ReadBooleanExplicit(Reader, 0);
			TryReadBooleanExplicit(Reader, 1, this.fromEntry, out this.fromEntry);
			TryReadObjectIdExplicit(Reader, 2, this.matchedSubtype, out this.matchedSubtype);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize4)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 6:
				case 12:
				case 44:
				case 48:
					return 0;

				case 160:
					return 1;

				case 161:
					return 2;

				case 162:
					return 3;

				case 190:
					return 4;

				case 189:
					return 5;

				case 188:
					return 6;

				case 187:
					return 7;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CompareResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new CompareResultData();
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
			if (!(this.name is null))
				this.name.Write(Writer);
			WriteBooleanExplicit(Writer, 0, this.matched);
			if (this.fromEntry.HasValue && !this.fromEntry.Value.Equals(true))
				WriteBooleanExplicit(Writer, 1, this.fromEntry.Value);
			if (!(this.matchedSubtype is null))
				WriteObjectIdExplicit(Writer, 2, this.matchedSubtype);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize4)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CompareResultData _Typed)) return false;
			if (this.GetType() == typeof(CompareResultData) && Object.GetType() != typeof(CompareResultData)) return Object.Equals(this);
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.matched, _Typed.matched)) return false;
			if (!AreEqual(this.fromEntry, _Typed.fromEntry)) return false;
			if (!AreEqual(this.matchedSubtype, _Typed.matchedSubtype)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matched);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fromEntry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchedSubtype);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class abandon : OPERATION
	{
		public abandon()
		{
			this.ArgumentType = new AbandonArgument();
			this.ResultType = new AbandonResult();
			this.Errors = new ERROR[] { new abandonFailed() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_abandon;
		}

		public new static abandon Create(Asn1F.AsnReader Reader)
		{
			abandon _Result = new abandon();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out abandon _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new abandon();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AbandonArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public AbandonArgumentData toBeSigned;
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
				this.toBeSigned = AbandonArgumentData.Create(Reader);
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
		public AbandonArgumentData unsigned;
		public signedSeq signed;

		public static AbandonArgument Create(Asn1F.AsnReader Reader)
		{
			AbandonArgument _Result = new AbandonArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = AbandonArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AbandonArgument _Result)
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

			_Result = new AbandonArgument();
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
			if (!(Object is AbandonArgument _Typed)) return false;
			if (this.GetType() == typeof(AbandonArgument) && Object.GetType() != typeof(AbandonArgument)) return Object.Equals(this);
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

	public partial class AbandonArgumentData : Asn1.Construct
	{
		public InvokeId invokeID;

		public static AbandonArgumentData Create(Asn1F.AsnReader Reader)
		{
			AbandonArgumentData _Result = new AbandonArgumentData();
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
			this.invokeID = ReadConstructExplicit<InvokeId>(Reader, 0);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AbandonArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AbandonArgumentData();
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
				WriteConstructExplicit(Writer, 0, this.invokeID);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AbandonArgumentData _Typed)) return false;
			if (this.GetType() == typeof(AbandonArgumentData) && Object.GetType() != typeof(AbandonArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.invokeID, _Typed.invokeID)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.invokeID);
			return _Result;
		}
	}

	public partial class AbandonResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public AbandonResultData toBeSigned;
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
					this.toBeSigned = AbandonResultData.Create(Reader);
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
			public AbandonResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = AbandonResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static AbandonResult Create(Asn1F.AsnReader Reader)
		{
			AbandonResult _Result = new AbandonResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AbandonResult _Result)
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

			_Result = new AbandonResult();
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
			if (!(Object is AbandonResult _Typed)) return false;
			if (this.GetType() == typeof(AbandonResult) && Object.GetType() != typeof(AbandonResult)) return Object.Equals(this);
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

	public partial class AbandonResultData : Asn1.Construct
	{
		public InvokeId invokeID;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static AbandonResultData Create(Asn1F.AsnReader Reader)
		{
			AbandonResultData _Result = new AbandonResultData();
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
			this.invokeID = InvokeId.Create(Reader);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize5)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AbandonResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AbandonResultData();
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
				this.invokeID.Write(Writer);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize5)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AbandonResultData _Typed)) return false;
			if (this.GetType() == typeof(AbandonResultData) && Object.GetType() != typeof(AbandonResultData)) return Object.Equals(this);
			if (!AreEqual(this.invokeID, _Typed.invokeID)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.invokeID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class list : OPERATION
	{
		public list()
		{
			this.ArgumentType = new ListArgument();
			this.ResultType = new ListResult();
			this.Errors = new ERROR[] { new nameError(), new serviceError(), new referral(), new abandoned(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_list;
		}

		public new static list Create(Asn1F.AsnReader Reader)
		{
			list _Result = new list();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out list _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new list();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ListArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ListArgumentData toBeSigned;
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
				this.toBeSigned = ListArgumentData.Create(Reader);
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
		public ListArgumentData unsigned;
		public signedSeq signed;

		public static ListArgument Create(Asn1F.AsnReader Reader)
		{
			ListArgument _Result = new ListArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = ListArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ListArgument _Result)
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

			_Result = new ListArgument();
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
			if (!(Object is ListArgument _Typed)) return false;
			if (this.GetType() == typeof(ListArgument) && Object.GetType() != typeof(ListArgument)) return Object.Equals(this);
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

	public partial class ListArgumentData : Asn1.Construct
	{
		public Name @object;
		public PagedResultsRequest pagedResults;
		public bool? listFamily = false;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static ListArgumentData Create(Asn1F.AsnReader Reader)
		{
			ListArgumentData _Result = new ListArgumentData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			TryReadConstructExplicit<PagedResultsRequest>(Reader, 1, this.pagedResults, out this.pagedResults);
			TryReadBooleanExplicit(Reader, 2, this.listFamily, out this.listFamily);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 190:
					return 3;

				case 189:
					return 4;

				case 188:
					return 5;

				case 187:
					return 6;

				case 186:
					return 7;

				case 185:
					return 8;

				case 184:
					return 9;

				case 183:
					return 10;

				case 182:
					return 11;

				case 181:
					return 12;

				case 180:
					return 13;

				case 179:
					return 14;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ListArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ListArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			if (!(this.pagedResults is null))
				WriteConstructExplicit(Writer, 1, this.pagedResults);
			if (this.listFamily.HasValue && !this.listFamily.Value.Equals(false))
				WriteBooleanExplicit(Writer, 2, this.listFamily.Value);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ListArgumentData _Typed)) return false;
			if (this.GetType() == typeof(ListArgumentData) && Object.GetType() != typeof(ListArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.pagedResults, _Typed.pagedResults)) return false;
			if (!AreEqual(this.listFamily, _Typed.listFamily)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pagedResults);
			_Result ^= _Result << 5 ^ CalcHashCode(this.listFamily);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class ListResult : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ListResultData toBeSigned;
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
				this.toBeSigned = ListResultData.Create(Reader);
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
		public ListResultData unsigned;
		public signedSeq signed;

		public static ListResult Create(Asn1F.AsnReader Reader)
		{
			ListResult _Result = new ListResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.unsigned = ListResultData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ListResult _Result)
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
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ListResult();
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
			if (!(Object is ListResult _Typed)) return false;
			if (this.GetType() == typeof(ListResult) && Object.GetType() != typeof(ListResult)) return Object.Equals(this);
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

	public partial class ListResultData : Asn1.Construct
	{
		public partial class listInfoSet : Asn1.Construct
		{
			public partial class subordinatesSeq : Asn1.Construct
			{
				public AttributeTypeAndValue[] rdn;
				public bool? aliasEntry = false;
				public bool? fromEntry = true;

				public static subordinatesSeq Create(Asn1F.AsnReader Reader)
				{
					subordinatesSeq _Result = new subordinatesSeq();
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
					this.rdn = ReadSetOf<AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue _Item1) => AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
					if (!(Asn1.Construct.CheckSize(this.rdn, _DefinedValues.rdnSize)))
						throw new Asn1F.AsnContentException("rdn out of bounds.");
					TryReadBooleanExplicit(Reader, 0, this.aliasEntry, out this.aliasEntry);
					TryReadBooleanExplicit(Reader, 1, this.fromEntry, out this.fromEntry);
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out subordinatesSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new subordinatesSeq();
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
						WriteSetOf(Writer, this.rdn, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
						if (this.aliasEntry.HasValue && !this.aliasEntry.Value.Equals(false))
							WriteBooleanExplicit(Writer, 0, this.aliasEntry.Value);
						if (this.fromEntry.HasValue && !this.fromEntry.Value.Equals(true))
							WriteBooleanExplicit(Writer, 1, this.fromEntry.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is subordinatesSeq _Typed)) return false;
					if (this.GetType() == typeof(subordinatesSeq) && Object.GetType() != typeof(subordinatesSeq)) return Object.Equals(this);
					if (!AreEqual(this.rdn, _Typed.rdn)) return false;
					if (!AreEqual(this.aliasEntry, _Typed.aliasEntry)) return false;
					if (!AreEqual(this.fromEntry, _Typed.fromEntry)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.rdn);
					_Result ^= _Result << 5 ^ CalcHashCode(this.aliasEntry);
					_Result ^= _Result << 5 ^ CalcHashCode(this.fromEntry);
					return _Result;
				}
			}

			public Name name;
			public subordinatesSeq[] subordinates;
			public PartialOutcomeQualifier partialOutcomeQualifier;
			public SecurityParameters securityParameters;
			public AttributeTypeAndValue[][] performer;
			public bool? aliasDereferenced = false;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

			public static listInfoSet Create(Asn1F.AsnReader Reader)
			{
				listInfoSet _Result = new listInfoSet();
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
				Name.TryCreate(Reader, out this.name);
				this.subordinates = ReadArrayExplicit<subordinatesSeq>(Reader, 1, (Asn1F.AsnReader _Reader1, out subordinatesSeq _Item1) => subordinatesSeq.TryCreate(_Reader1, out _Item1));
				TryReadConstructExplicit<PartialOutcomeQualifier>(Reader, 2, this.partialOutcomeQualifier, out this.partialOutcomeQualifier);
				TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
				TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
				TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
				TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize7)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 6:
					case 12:
					case 44:
					case 48:
						return 0;

					case 161:
						return 1;

					case 162:
						return 2;

					case 190:
						return 3;

					case 189:
						return 4;

					case 188:
						return 5;

					case 187:
						return 6;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out listInfoSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new listInfoSet();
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
				if (!(this.name is null))
					this.name.Write(Writer);
				WriteSetOfExplicit(Writer, 1, this.subordinates, (Asn1F.AsnWriter _Writer1, subordinatesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.partialOutcomeQualifier is null))
					WriteConstructExplicit(Writer, 2, this.partialOutcomeQualifier);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize7)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is listInfoSet _Typed)) return false;
				if (this.GetType() == typeof(listInfoSet) && Object.GetType() != typeof(listInfoSet)) return Object.Equals(this);
				if (!AreEqual(this.name, _Typed.name)) return false;
				if (!AreEqual(this.subordinates, _Typed.subordinates)) return false;
				if (!AreEqual(this.partialOutcomeQualifier, _Typed.partialOutcomeQualifier)) return false;
				if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
				if (!AreEqual(this.performer, _Typed.performer)) return false;
				if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
				if (!AreEqual(this.notification, _Typed.notification)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.name);
				_Result ^= _Result << 5 ^ CalcHashCode(this.subordinates);
				_Result ^= _Result << 5 ^ CalcHashCode(this.partialOutcomeQualifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
				_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
				_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
				_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
				return _Result;
			}
		}

		public enum _Options
		{
			listInfo,
			uncorrelatedListInfo
		}

		public _Options _choice;
		public listInfoSet listInfo;
		public ListResult[] uncorrelatedListInfo;

		public static ListResultData Create(Asn1F.AsnReader Reader)
		{
			ListResultData _Result = new ListResultData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.listInfo = listInfoSet.Create(Reader);
					this._choice = _Options.listInfo;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.uncorrelatedListInfo = ReadArrayExplicit<ListResult>(Reader, 0, (Asn1F.AsnReader _Reader1, out ListResult _Item1) => ListResult.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.uncorrelatedListInfo;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ListResultData _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 49:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new ListResultData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.listInfo:
					if (!(this.listInfo is null))
						this.listInfo.Write(Writer);
					break;

				case _Options.uncorrelatedListInfo:
					if (!(this.uncorrelatedListInfo is null))
						WriteSetOfExplicit(Writer, 0, this.uncorrelatedListInfo, (Asn1F.AsnWriter _Writer1, ListResult _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ListResultData _Typed)) return false;
			if (this.GetType() == typeof(ListResultData) && Object.GetType() != typeof(ListResultData)) return Object.Equals(this);
			if (!AreEqual(this.listInfo, _Typed.listInfo)) return false;
			if (!AreEqual(this.uncorrelatedListInfo, _Typed.uncorrelatedListInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.listInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uncorrelatedListInfo);
			return _Result;
		}
	}

	public partial class PartialOutcomeQualifier : Asn1.Construct
	{
		public partial class entryCountChoice : Asn1.Construct
		{
			public enum _Options
			{
				bestEstimate,
				lowEstimate,
				exact
			}

			public _Options _choice;
			public System.Numerics.BigInteger? bestEstimate;
			public System.Numerics.BigInteger? lowEstimate;
			public System.Numerics.BigInteger? exact;

			public static entryCountChoice Create(Asn1F.AsnReader Reader)
			{
				entryCountChoice _Result = new entryCountChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 167: // CONTEXT SPECIFIC [7], constructed
						this.bestEstimate = ReadIntegerExplicit(Reader, 7);
						this._choice = _Options.bestEstimate;
						break;

					case 168: // CONTEXT SPECIFIC [8], constructed
						this.lowEstimate = ReadIntegerExplicit(Reader, 8);
						this._choice = _Options.lowEstimate;
						break;

					case 169: // CONTEXT SPECIFIC [9], constructed
						this.exact = ReadIntegerExplicit(Reader, 9);
						this._choice = _Options.exact;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out entryCountChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 167:
					case 168:
					case 169:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new entryCountChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.bestEstimate:
						if (this.bestEstimate.HasValue)
							WriteIntegerExplicit(Writer, 7, this.bestEstimate.Value);
						break;

					case _Options.lowEstimate:
						if (this.lowEstimate.HasValue)
							WriteIntegerExplicit(Writer, 8, this.lowEstimate.Value);
						break;

					case _Options.exact:
						if (this.exact.HasValue)
							WriteIntegerExplicit(Writer, 9, this.exact.Value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is entryCountChoice _Typed)) return false;
				if (this.GetType() == typeof(entryCountChoice) && Object.GetType() != typeof(entryCountChoice)) return Object.Equals(this);
				if (!AreEqual(this.bestEstimate, _Typed.bestEstimate)) return false;
				if (!AreEqual(this.lowEstimate, _Typed.lowEstimate)) return false;
				if (!AreEqual(this.exact, _Typed.exact)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.bestEstimate);
				_Result ^= _Result << 5 ^ CalcHashCode(this.lowEstimate);
				_Result ^= _Result << 5 ^ CalcHashCode(this.exact);
				return _Result;
			}
		}

		public LimitProblem? limitProblem;
		public ContinuationReference[] unexplored;
		public bool? unavailableCriticalExtensions = false;
		public object[] unknownErrors;
		public byte[] queryReference;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter overspecFilter;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;
		public entryCountChoice entryCount;

		public static PartialOutcomeQualifier Create(Asn1F.AsnReader Reader)
		{
			PartialOutcomeQualifier _Result = new PartialOutcomeQualifier();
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
			TryReadEnumerationExplicit<LimitProblem>(Reader, 0, this.limitProblem, out this.limitProblem);
			TryReadArrayExplicit<ContinuationReference>(Reader, 1, (Asn1F.AsnReader _Reader1, out ContinuationReference _Item1) => ContinuationReference.TryCreate(_Reader1, out _Item1), this.unexplored, out this.unexplored);
			if (!(this.unexplored is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unexplored, _DefinedValues.unexploredSize)))
					throw new Asn1F.AsnContentException("unexplored out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 2, this.unavailableCriticalExtensions, out this.unavailableCriticalExtensions);
			TryReadArrayExplicit<object>(Reader, 3, (Asn1F.AsnReader _Reader1, out object _Item1) => TryReadAny(_Reader1, default, out _Item1), this.unknownErrors, out this.unknownErrors);
			if (!(this.unknownErrors is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unknownErrors, _DefinedValues.unknownErrorsSize)))
					throw new Asn1F.AsnContentException("unknownErrors out of bounds.");
			}
			TryReadOctetStringExplicit(Reader, 4, this.queryReference, out this.queryReference);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 5, this.overspecFilter, out this.overspecFilter);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 6, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize6)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			entryCountChoice.TryCreate(Reader, out this.entryCount);

			Reader.ThrowIfNotEmpty();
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
				case 168:
				case 169:
					return 7;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PartialOutcomeQualifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new PartialOutcomeQualifier();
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
			if (this.limitProblem.HasValue)
				WriteIntegerExplicit(Writer, 0, (long)this.limitProblem.Value);
			if (!(this.unexplored is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unexplored, _DefinedValues.unexploredSize)))
					throw new Asn1F.AsnContentException("unexplored out of bounds.");
			}
			if (!(this.unexplored is null))
				WriteSetOfExplicit(Writer, 1, this.unexplored, (Asn1F.AsnWriter _Writer1, ContinuationReference _Item1) => _Item1.Write(_Writer1));
			if (this.unavailableCriticalExtensions.HasValue && !this.unavailableCriticalExtensions.Value.Equals(false))
				WriteBooleanExplicit(Writer, 2, this.unavailableCriticalExtensions.Value);
			if (!(this.unknownErrors is null))
			{
				if (!(Asn1.Construct.CheckSize(this.unknownErrors, _DefinedValues.unknownErrorsSize)))
					throw new Asn1F.AsnContentException("unknownErrors out of bounds.");
			}
			if (!(this.unknownErrors is null))
				WriteSetOfExplicit(Writer, 3, this.unknownErrors, (Asn1F.AsnWriter _Writer1, object _Item1) => WriteAny(_Writer1, _Item1));
			if (!(this.queryReference is null))
				WriteOctetStringExplicit(Writer, 4, this.queryReference);
			if (!(this.overspecFilter is null))
				WriteConstructExplicit(Writer, 5, this.overspecFilter);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize6)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 6, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			if (!(this.entryCount is null))
				this.entryCount.Write(Writer);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PartialOutcomeQualifier _Typed)) return false;
			if (this.GetType() == typeof(PartialOutcomeQualifier) && Object.GetType() != typeof(PartialOutcomeQualifier)) return Object.Equals(this);
			if (!AreEqual(this.limitProblem, _Typed.limitProblem)) return false;
			if (!AreEqual(this.unexplored, _Typed.unexplored)) return false;
			if (!AreEqual(this.unavailableCriticalExtensions, _Typed.unavailableCriticalExtensions)) return false;
			if (!AreEqual(this.unknownErrors, _Typed.unknownErrors)) return false;
			if (!AreEqual(this.queryReference, _Typed.queryReference)) return false;
			if (!AreEqual(this.overspecFilter, _Typed.overspecFilter)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			if (!AreEqual(this.entryCount, _Typed.entryCount)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.limitProblem);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unexplored);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unavailableCriticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.unknownErrors);
			_Result ^= _Result << 5 ^ CalcHashCode(this.queryReference);
			_Result ^= _Result << 5 ^ CalcHashCode(this.overspecFilter);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryCount);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum LimitProblem : long
	{
		timeLimitExceeded = 0,
		sizeLimitExceeded = 1,
		administrativeLimitExceeded = 2
	}

	public partial class search : OPERATION
	{
		public search()
		{
			this.ArgumentType = new SearchArgument();
			this.ResultType = new SearchResult();
			this.Errors = new ERROR[] { new attributeError(), new nameError(), new serviceError(), new referral(), new abandoned(), new securityError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_search;
		}

		public new static search Create(Asn1F.AsnReader Reader)
		{
			search _Result = new search();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out search _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new search();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SearchArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public SearchArgumentData toBeSigned;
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
				this.toBeSigned = SearchArgumentData.Create(Reader);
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
		public SearchArgumentData unsigned;
		public signedSeq signed;

		public static SearchArgument Create(Asn1F.AsnReader Reader)
		{
			SearchArgument _Result = new SearchArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = SearchArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchArgument _Result)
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

			_Result = new SearchArgument();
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
			if (!(Object is SearchArgument _Typed)) return false;
			if (this.GetType() == typeof(SearchArgument) && Object.GetType() != typeof(SearchArgument)) return Object.Equals(this);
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

	public partial class SearchArgumentData : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum subsetEnum : long
		{
			baseObject = 0,
			oneLevel = 1,
			wholeSubtree = 2
		}

		public enum joinTypeEnum
		{
			innerJoin = 0,
			leftOuterJoin = 1,
			fullOuterJoin = 2
		}

		public Name baseObject;
		public subsetEnum? subset = SearchArgumentData.subsetEnum.baseObject;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter filter = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter() { _choice = Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter._Options.and, and = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter[] { } };
		public bool? searchAliases = true;
		public EntryInformationSelection selection = new EntryInformationSelection() { };
		public PagedResultsRequest pagedResults;
		public bool? matchedValuesOnly = false;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter extendedFilter;
		public bool? checkOverspecified = false;
		public RelaxationPolicy relaxation;
		public System.Numerics.BigInteger? extendedArea;
		public HierarchySelections? hierarchySelections = HierarchySelections.self;
		public SearchControlOptions? searchControlOptions = SearchControlOptions.searchAliases;
		public JoinArgument[] joinArguments;
		public joinTypeEnum? joinType = SearchArgumentData.joinTypeEnum.leftOuterJoin;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static SearchArgumentData Create(Asn1F.AsnReader Reader)
		{
			SearchArgumentData _Result = new SearchArgumentData();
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
			this.baseObject = ReadConstructExplicit<Name>(Reader, 0);
			TryReadEnumerationExplicit<subsetEnum>(Reader, 1, this.subset, out this.subset);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 2, this.filter, out this.filter);
			TryReadBooleanExplicit(Reader, 3, this.searchAliases, out this.searchAliases);
			TryReadConstructExplicit<EntryInformationSelection>(Reader, 4, this.selection, out this.selection);
			TryReadConstructExplicit<PagedResultsRequest>(Reader, 5, this.pagedResults, out this.pagedResults);
			TryReadBooleanExplicit(Reader, 6, this.matchedValuesOnly, out this.matchedValuesOnly);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 7, this.extendedFilter, out this.extendedFilter);
			TryReadBooleanExplicit(Reader, 8, this.checkOverspecified, out this.checkOverspecified);
			TryReadConstructExplicit<RelaxationPolicy>(Reader, 9, this.relaxation, out this.relaxation);
			TryReadIntegerExplicit(Reader, 10, this.extendedArea, out this.extendedArea);
			TryReadEnumerationExplicit<HierarchySelections>(Reader, 11, this.hierarchySelections, out this.hierarchySelections);
			TryReadEnumerationExplicit<SearchControlOptions>(Reader, 12, this.searchControlOptions, out this.searchControlOptions);
			TryReadArrayExplicit<JoinArgument>(Reader, 13, (Asn1F.AsnReader _Reader1, out JoinArgument _Item1) => JoinArgument.TryCreate(_Reader1, out _Item1), this.joinArguments, out this.joinArguments);
			if (!(this.joinArguments is null))
			{
				if (!(Asn1.Construct.CheckSize(this.joinArguments, _DefinedValues.joinArgumentsSize)))
					throw new Asn1F.AsnContentException("joinArguments out of bounds.");
			}
			TryReadEnumerationExplicit<joinTypeEnum>(Reader, 14, this.joinType, out this.joinType);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 190:
					return 15;

				case 189:
					return 16;

				case 188:
					return 17;

				case 187:
					return 18;

				case 186:
					return 19;

				case 185:
					return 20;

				case 184:
					return 21;

				case 183:
					return 22;

				case 182:
					return 23;

				case 181:
					return 24;

				case 180:
					return 25;

				case 179:
					return 26;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SearchArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.baseObject);
			if (this.subset.HasValue && !this.subset.Value.Equals(SearchArgumentData.subsetEnum.baseObject))
				WriteIntegerExplicit(Writer, 1, (long)this.subset.Value);
			if (!(this.filter is null) && !AreEqual(this.filter, new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter() { _choice = Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter._Options.and, and = new Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter[] { } }))
				WriteConstructExplicit(Writer, 2, this.filter);
			if (this.searchAliases.HasValue && !this.searchAliases.Value.Equals(true))
				WriteBooleanExplicit(Writer, 3, this.searchAliases.Value);
			if (!(this.selection is null) && !AreEqual(this.selection, new EntryInformationSelection() { }))
				WriteConstructExplicit(Writer, 4, this.selection);
			if (!(this.pagedResults is null))
				WriteConstructExplicit(Writer, 5, this.pagedResults);
			if (this.matchedValuesOnly.HasValue && !this.matchedValuesOnly.Value.Equals(false))
				WriteBooleanExplicit(Writer, 6, this.matchedValuesOnly.Value);
			if (!(this.extendedFilter is null))
				WriteConstructExplicit(Writer, 7, this.extendedFilter);
			if (this.checkOverspecified.HasValue && !this.checkOverspecified.Value.Equals(false))
				WriteBooleanExplicit(Writer, 8, this.checkOverspecified.Value);
			if (!(this.relaxation is null))
				WriteConstructExplicit(Writer, 9, this.relaxation);
			if (this.extendedArea.HasValue)
				WriteIntegerExplicit(Writer, 10, this.extendedArea.Value);
			if (this.hierarchySelections.HasValue && !this.hierarchySelections.Value.Equals(HierarchySelections.self))
				WriteBitStringExplicit(Writer, 11, this.hierarchySelections.Value);
			if (this.searchControlOptions.HasValue && !this.searchControlOptions.Value.Equals(SearchControlOptions.searchAliases))
				WriteBitStringExplicit(Writer, 12, this.searchControlOptions.Value);
			if (!(this.joinArguments is null))
			{
				if (!(Asn1.Construct.CheckSize(this.joinArguments, _DefinedValues.joinArgumentsSize)))
					throw new Asn1F.AsnContentException("joinArguments out of bounds.");
			}
			if (!(this.joinArguments is null))
				WriteArrayExplicit(Writer, 13, this.joinArguments, (Asn1F.AsnWriter _Writer1, JoinArgument _Item1) => _Item1.Write(_Writer1));
			if (this.joinType.HasValue && !this.joinType.Value.Equals(SearchArgumentData.joinTypeEnum.leftOuterJoin))
				WriteEnumerationExplicit(Writer, 14, this.joinType.Value);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchArgumentData _Typed)) return false;
			if (this.GetType() == typeof(SearchArgumentData) && Object.GetType() != typeof(SearchArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.baseObject, _Typed.baseObject)) return false;
			if (!AreEqual(this.subset, _Typed.subset)) return false;
			if (!AreEqual(this.filter, _Typed.filter)) return false;
			if (!AreEqual(this.searchAliases, _Typed.searchAliases)) return false;
			if (!AreEqual(this.selection, _Typed.selection)) return false;
			if (!AreEqual(this.pagedResults, _Typed.pagedResults)) return false;
			if (!AreEqual(this.matchedValuesOnly, _Typed.matchedValuesOnly)) return false;
			if (!AreEqual(this.extendedFilter, _Typed.extendedFilter)) return false;
			if (!AreEqual(this.checkOverspecified, _Typed.checkOverspecified)) return false;
			if (!AreEqual(this.relaxation, _Typed.relaxation)) return false;
			if (!AreEqual(this.extendedArea, _Typed.extendedArea)) return false;
			if (!AreEqual(this.hierarchySelections, _Typed.hierarchySelections)) return false;
			if (!AreEqual(this.searchControlOptions, _Typed.searchControlOptions)) return false;
			if (!AreEqual(this.joinArguments, _Typed.joinArguments)) return false;
			if (!AreEqual(this.joinType, _Typed.joinType)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.filter);
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchAliases);
			_Result ^= _Result << 5 ^ CalcHashCode(this.selection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pagedResults);
			_Result ^= _Result << 5 ^ CalcHashCode(this.matchedValuesOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extendedFilter);
			_Result ^= _Result << 5 ^ CalcHashCode(this.checkOverspecified);
			_Result ^= _Result << 5 ^ CalcHashCode(this.relaxation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extendedArea);
			_Result ^= _Result << 5 ^ CalcHashCode(this.hierarchySelections);
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchControlOptions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinArguments);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	[System.Flags]
	public enum HierarchySelections
	{
		self = 1,
		children = 2,
		parent = 4,
		hierarchy = 8,
		top = 16,
		subtree = 32,
		siblings = 64,
		siblingChildren = 128,
		siblingSubtree = 256,
		all = 512
	}

	public partial class HierarchySelectionsValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public HierarchySelections Value;

		public static HierarchySelectionsValue Create(Asn1F.AsnReader Reader)
		{
			HierarchySelectionsValue _Result = new HierarchySelectionsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<HierarchySelections>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HierarchySelectionsValue _Typed)) return false;
			if (this.GetType() == typeof(HierarchySelectionsValue) && Object.GetType() != typeof(HierarchySelectionsValue)) return Object.Equals(this);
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
				case "2.5.35.10":   // hierarchySelectList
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

	[System.Flags]
	public enum SearchControlOptions
	{
		searchAliases = 1,
		matchedValuesOnly = 2,
		checkOverspecified = 4,
		performExactly = 8,
		includeAllAreas = 16,
		noSystemRelaxation = 32,
		dnAttribute = 64,
		matchOnResidualName = 128,
		entryCount = 256,
		useSubset = 512,
		separateFamilyMembers = 1024,
		searchFamily = 2048
	}

	public partial class SearchControlOptionsValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public SearchControlOptions Value;

		public static SearchControlOptionsValue Create(Asn1F.AsnReader Reader)
		{
			SearchControlOptionsValue _Result = new SearchControlOptionsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<SearchControlOptions>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchControlOptionsValue _Typed)) return false;
			if (this.GetType() == typeof(SearchControlOptionsValue) && Object.GetType() != typeof(SearchControlOptionsValue)) return Object.Equals(this);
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
				case "2.5.35.11":   // searchControlOptionsList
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

	public partial class JoinArgument : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum joinSubsetEnum
		{
			baseObject = 0,
			oneLevel = 1,
			wholeSubtree = 2
		}

		public Name joinBaseObject;
		public UnboundedDirectoryString domainLocalID;
		public joinSubsetEnum? joinSubset = JoinArgument.joinSubsetEnum.baseObject;
		public Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter joinFilter;
		public JoinAttPair[] joinAttributes;
		public EntryInformationSelection joinSelection;

		public static JoinArgument Create(Asn1F.AsnReader Reader)
		{
			JoinArgument _Result = new JoinArgument();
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
			this.joinBaseObject = ReadConstructExplicit<Name>(Reader, 0);
			TryReadConstructExplicit<UnboundedDirectoryString>(Reader, 1, this.domainLocalID, out this.domainLocalID);
			TryReadEnumerationExplicit<joinSubsetEnum>(Reader, 2, this.joinSubset, out this.joinSubset);
			TryReadConstructExplicit<Waher.Security.PKCS.Certificates.DirectoryAbstractService.Filter>(Reader, 3, this.joinFilter, out this.joinFilter);
			TryReadArrayExplicit<JoinAttPair>(Reader, 4, (Asn1F.AsnReader _Reader1, out JoinAttPair _Item1) => JoinAttPair.TryCreate(_Reader1, out _Item1), this.joinAttributes, out this.joinAttributes);
			if (!(this.joinAttributes is null))
			{
				if (!(Asn1.Construct.CheckSize(this.joinAttributes, _DefinedValues.joinAttributesSize)))
					throw new Asn1F.AsnContentException("joinAttributes out of bounds.");
			}
			this.joinSelection = ReadConstructExplicit<EntryInformationSelection>(Reader, 5);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out JoinArgument _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new JoinArgument();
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
				WriteConstructExplicit(Writer, 0, this.joinBaseObject);
				if (!(this.domainLocalID is null))
					WriteConstructExplicit(Writer, 1, this.domainLocalID);
				if (this.joinSubset.HasValue && !this.joinSubset.Value.Equals(JoinArgument.joinSubsetEnum.baseObject))
					WriteEnumerationExplicit(Writer, 2, this.joinSubset.Value);
				if (!(this.joinFilter is null))
					WriteConstructExplicit(Writer, 3, this.joinFilter);
				if (!(this.joinAttributes is null))
				{
					if (!(Asn1.Construct.CheckSize(this.joinAttributes, _DefinedValues.joinAttributesSize)))
						throw new Asn1F.AsnContentException("joinAttributes out of bounds.");
				}
				if (!(this.joinAttributes is null))
					WriteArrayExplicit(Writer, 4, this.joinAttributes, (Asn1F.AsnWriter _Writer1, JoinAttPair _Item1) => _Item1.Write(_Writer1));
				WriteConstructExplicit(Writer, 5, this.joinSelection);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is JoinArgument _Typed)) return false;
			if (this.GetType() == typeof(JoinArgument) && Object.GetType() != typeof(JoinArgument)) return Object.Equals(this);
			if (!AreEqual(this.joinBaseObject, _Typed.joinBaseObject)) return false;
			if (!AreEqual(this.domainLocalID, _Typed.domainLocalID)) return false;
			if (!AreEqual(this.joinSubset, _Typed.joinSubset)) return false;
			if (!AreEqual(this.joinFilter, _Typed.joinFilter)) return false;
			if (!AreEqual(this.joinAttributes, _Typed.joinAttributes)) return false;
			if (!AreEqual(this.joinSelection, _Typed.joinSelection)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinBaseObject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.domainLocalID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinSubset);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinFilter);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinSelection);
			return _Result;
		}
	}

	public partial class JoinAttPair : Asn1.Construct
	{
		public Asn1.ObjectId baseAtt;
		public Asn1.ObjectId joinAtt;
		public Asn1.ObjectId[] joinContext;

		public static JoinAttPair Create(Asn1F.AsnReader Reader)
		{
			JoinAttPair _Result = new JoinAttPair();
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
			this.baseAtt = ReadObjectId(Reader);
			this.joinAtt = ReadObjectId(Reader);
			TryReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.joinContext, out this.joinContext);
			if (!(this.joinContext is null))
			{
				if (!(Asn1.Construct.CheckSize(this.joinContext, _DefinedValues.joinContextSize)))
					throw new Asn1F.AsnContentException("joinContext out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out JoinAttPair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new JoinAttPair();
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
				WriteObjectId(Writer, this.baseAtt);
				WriteObjectId(Writer, this.joinAtt);
				if (!(this.joinContext is null))
				{
					if (!(Asn1.Construct.CheckSize(this.joinContext, _DefinedValues.joinContextSize)))
						throw new Asn1F.AsnContentException("joinContext out of bounds.");
				}
				if (!(this.joinContext is null))
					WriteArray(Writer, this.joinContext, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is JoinAttPair _Typed)) return false;
			if (this.GetType() == typeof(JoinAttPair) && Object.GetType() != typeof(JoinAttPair)) return Object.Equals(this);
			if (!AreEqual(this.baseAtt, _Typed.baseAtt)) return false;
			if (!AreEqual(this.joinAtt, _Typed.joinAtt)) return false;
			if (!AreEqual(this.joinContext, _Typed.joinContext)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseAtt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinAtt);
			_Result ^= _Result << 5 ^ CalcHashCode(this.joinContext);
			return _Result;
		}
	}

	public partial class SearchResult : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public SearchResultData toBeSigned;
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
				this.toBeSigned = SearchResultData.Create(Reader);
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
		public SearchResultData unsigned;
		public signedSeq signed;

		public static SearchResult Create(Asn1F.AsnReader Reader)
		{
			SearchResult _Result = new SearchResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.unsigned = SearchResultData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchResult _Result)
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
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SearchResult();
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
			if (!(Object is SearchResult _Typed)) return false;
			if (this.GetType() == typeof(SearchResult) && Object.GetType() != typeof(SearchResult)) return Object.Equals(this);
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

	public partial class SearchResultData : Asn1.Construct
	{
		public partial class searchInfoSet : Asn1.Construct
		{
			public Name name;
			public EntryInformation[] entries;
			public PartialOutcomeQualifier partialOutcomeQualifier;
			public bool? altMatching = false;
			public SecurityParameters securityParameters;
			public AttributeTypeAndValue[][] performer;
			public bool? aliasDereferenced = false;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

			public static searchInfoSet Create(Asn1F.AsnReader Reader)
			{
				searchInfoSet _Result = new searchInfoSet();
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
				Name.TryCreate(Reader, out this.name);
				this.entries = ReadArrayExplicit<EntryInformation>(Reader, 0, (Asn1F.AsnReader _Reader1, out EntryInformation _Item1) => EntryInformation.TryCreate(_Reader1, out _Item1));
				TryReadConstructExplicit<PartialOutcomeQualifier>(Reader, 2, this.partialOutcomeQualifier, out this.partialOutcomeQualifier);
				TryReadBooleanExplicit(Reader, 3, this.altMatching, out this.altMatching);
				TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
				TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
				TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
				TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize8)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
			}

			private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
			{
				switch (ToInt32(Tag))
				{
					case 6:
					case 12:
					case 44:
					case 48:
						return 0;

					case 160:
						return 1;

					case 162:
						return 2;

					case 163:
						return 3;

					case 190:
						return 4;

					case 189:
						return 5;

					case 188:
						return 6;

					case 187:
						return 7;

					default:
						return -1;
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out searchInfoSet _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
				{
					_Result = null;
					return false;
				}

				_Result = new searchInfoSet();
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
				if (!(this.name is null))
					this.name.Write(Writer);
				WriteSetOfExplicit(Writer, 0, this.entries, (Asn1F.AsnWriter _Writer1, EntryInformation _Item1) => _Item1.Write(_Writer1));
				if (!(this.partialOutcomeQualifier is null))
					WriteConstructExplicit(Writer, 2, this.partialOutcomeQualifier);
				if (this.altMatching.HasValue && !this.altMatching.Value.Equals(false))
					WriteBooleanExplicit(Writer, 3, this.altMatching.Value);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize8)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

				WriteSet(Writer0, Tag, Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is searchInfoSet _Typed)) return false;
				if (this.GetType() == typeof(searchInfoSet) && Object.GetType() != typeof(searchInfoSet)) return Object.Equals(this);
				if (!AreEqual(this.name, _Typed.name)) return false;
				if (!AreEqual(this.entries, _Typed.entries)) return false;
				if (!AreEqual(this.partialOutcomeQualifier, _Typed.partialOutcomeQualifier)) return false;
				if (!AreEqual(this.altMatching, _Typed.altMatching)) return false;
				if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
				if (!AreEqual(this.performer, _Typed.performer)) return false;
				if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
				if (!AreEqual(this.notification, _Typed.notification)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.name);
				_Result ^= _Result << 5 ^ CalcHashCode(this.entries);
				_Result ^= _Result << 5 ^ CalcHashCode(this.partialOutcomeQualifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.altMatching);
				_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
				_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
				_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
				_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
				return _Result;
			}
		}

		public enum _Options
		{
			searchInfo,
			uncorrelatedSearchInfo
		}

		public _Options _choice;
		public searchInfoSet searchInfo;
		public SearchResult[] uncorrelatedSearchInfo;

		public static SearchResultData Create(Asn1F.AsnReader Reader)
		{
			SearchResultData _Result = new SearchResultData();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.searchInfo = searchInfoSet.Create(Reader);
					this._choice = _Options.searchInfo;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.uncorrelatedSearchInfo = ReadArrayExplicit<SearchResult>(Reader, 0, (Asn1F.AsnReader _Reader1, out SearchResult _Item1) => SearchResult.TryCreate(_Reader1, out _Item1));
					this._choice = _Options.uncorrelatedSearchInfo;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SearchResultData _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 49:
				case 160:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new SearchResultData();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.searchInfo:
					if (!(this.searchInfo is null))
						this.searchInfo.Write(Writer);
					break;

				case _Options.uncorrelatedSearchInfo:
					if (!(this.uncorrelatedSearchInfo is null))
						WriteSetOfExplicit(Writer, 0, this.uncorrelatedSearchInfo, (Asn1F.AsnWriter _Writer1, SearchResult _Item1) => _Item1.Write(_Writer1));
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SearchResultData _Typed)) return false;
			if (this.GetType() == typeof(SearchResultData) && Object.GetType() != typeof(SearchResultData)) return Object.Equals(this);
			if (!AreEqual(this.searchInfo, _Typed.searchInfo)) return false;
			if (!AreEqual(this.uncorrelatedSearchInfo, _Typed.uncorrelatedSearchInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.searchInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uncorrelatedSearchInfo);
			return _Result;
		}
	}

	public partial class addEntry : OPERATION
	{
		public addEntry()
		{
			this.ArgumentType = new AddEntryArgument();
			this.ResultType = new AddEntryResult();
			this.Errors = new ERROR[] { new attributeError(), new nameError(), new serviceError(), new referral(), new securityError(), new updateError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_addEntry;
		}

		public new static addEntry Create(Asn1F.AsnReader Reader)
		{
			addEntry _Result = new addEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out addEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new addEntry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AddEntryArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public AddEntryArgumentData toBeSigned;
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
				this.toBeSigned = AddEntryArgumentData.Create(Reader);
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
		public AddEntryArgumentData unsigned;
		public signedSeq signed;

		public static AddEntryArgument Create(Asn1F.AsnReader Reader)
		{
			AddEntryArgument _Result = new AddEntryArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = AddEntryArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AddEntryArgument _Result)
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

			_Result = new AddEntryArgument();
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
			if (!(Object is AddEntryArgument _Typed)) return false;
			if (this.GetType() == typeof(AddEntryArgument) && Object.GetType() != typeof(AddEntryArgument)) return Object.Equals(this);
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

	public partial class AddEntryArgumentData : Asn1.Construct
	{
		public Name @object;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] entry;
		public AccessPoint targetSystem;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static AddEntryArgumentData Create(Asn1F.AsnReader Reader)
		{
			AddEntryArgumentData _Result = new AddEntryArgumentData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			this.entry = ReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
			TryReadConstructExplicit<AccessPoint>(Reader, 2, this.targetSystem, out this.targetSystem);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 190:
					return 3;

				case 189:
					return 4;

				case 188:
					return 5;

				case 187:
					return 6;

				case 186:
					return 7;

				case 185:
					return 8;

				case 184:
					return 9;

				case 183:
					return 10;

				case 182:
					return 11;

				case 181:
					return 12;

				case 180:
					return 13;

				case 179:
					return 14;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AddEntryArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new AddEntryArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			WriteSetOfExplicit(Writer, 1, this.entry, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			if (!(this.targetSystem is null))
				WriteConstructExplicit(Writer, 2, this.targetSystem);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AddEntryArgumentData _Typed)) return false;
			if (this.GetType() == typeof(AddEntryArgumentData) && Object.GetType() != typeof(AddEntryArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.targetSystem, _Typed.targetSystem)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetSystem);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class AddEntryResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public AddEntryResultData toBeSigned;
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
					this.toBeSigned = AddEntryResultData.Create(Reader);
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
			public AddEntryResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = AddEntryResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static AddEntryResult Create(Asn1F.AsnReader Reader)
		{
			AddEntryResult _Result = new AddEntryResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AddEntryResult _Result)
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

			_Result = new AddEntryResult();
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
			if (!(Object is AddEntryResult _Typed)) return false;
			if (this.GetType() == typeof(AddEntryResult) && Object.GetType() != typeof(AddEntryResult)) return Object.Equals(this);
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

	public partial class AddEntryResultData : Asn1.Construct
	{
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static AddEntryResultData Create(Asn1F.AsnReader Reader)
		{
			AddEntryResultData _Result = new AddEntryResultData();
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
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize9)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AddEntryResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AddEntryResultData();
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
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize9)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AddEntryResultData _Typed)) return false;
			if (this.GetType() == typeof(AddEntryResultData) && Object.GetType() != typeof(AddEntryResultData)) return Object.Equals(this);
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class removeEntry : OPERATION
	{
		public removeEntry()
		{
			this.ArgumentType = new RemoveEntryArgument();
			this.ResultType = new RemoveEntryResult();
			this.Errors = new ERROR[] { new nameError(), new serviceError(), new referral(), new securityError(), new updateError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_removeEntry;
		}

		public new static removeEntry Create(Asn1F.AsnReader Reader)
		{
			removeEntry _Result = new removeEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out removeEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new removeEntry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RemoveEntryArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public RemoveEntryArgumentData toBeSigned;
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
				this.toBeSigned = RemoveEntryArgumentData.Create(Reader);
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
		public RemoveEntryArgumentData unsigned;
		public signedSeq signed;

		public static RemoveEntryArgument Create(Asn1F.AsnReader Reader)
		{
			RemoveEntryArgument _Result = new RemoveEntryArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = RemoveEntryArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out RemoveEntryArgument _Result)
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

			_Result = new RemoveEntryArgument();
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
			if (!(Object is RemoveEntryArgument _Typed)) return false;
			if (this.GetType() == typeof(RemoveEntryArgument) && Object.GetType() != typeof(RemoveEntryArgument)) return Object.Equals(this);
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

	public partial class RemoveEntryArgumentData : Asn1.Construct
	{
		public Name @object;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static RemoveEntryArgumentData Create(Asn1F.AsnReader Reader)
		{
			RemoveEntryArgumentData _Result = new RemoveEntryArgumentData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 190:
					return 1;

				case 189:
					return 2;

				case 188:
					return 3;

				case 187:
					return 4;

				case 186:
					return 5;

				case 185:
					return 6;

				case 184:
					return 7;

				case 183:
					return 8;

				case 182:
					return 9;

				case 181:
					return 10;

				case 180:
					return 11;

				case 179:
					return 12;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RemoveEntryArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new RemoveEntryArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RemoveEntryArgumentData _Typed)) return false;
			if (this.GetType() == typeof(RemoveEntryArgumentData) && Object.GetType() != typeof(RemoveEntryArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class RemoveEntryResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public RemoveEntryResultData toBeSigned;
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
					this.toBeSigned = RemoveEntryResultData.Create(Reader);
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
			public RemoveEntryResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = RemoveEntryResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static RemoveEntryResult Create(Asn1F.AsnReader Reader)
		{
			RemoveEntryResult _Result = new RemoveEntryResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out RemoveEntryResult _Result)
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

			_Result = new RemoveEntryResult();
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
			if (!(Object is RemoveEntryResult _Typed)) return false;
			if (this.GetType() == typeof(RemoveEntryResult) && Object.GetType() != typeof(RemoveEntryResult)) return Object.Equals(this);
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

	public partial class RemoveEntryResultData : Asn1.Construct
	{
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static RemoveEntryResultData Create(Asn1F.AsnReader Reader)
		{
			RemoveEntryResultData _Result = new RemoveEntryResultData();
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
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize10)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RemoveEntryResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RemoveEntryResultData();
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
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize10)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RemoveEntryResultData _Typed)) return false;
			if (this.GetType() == typeof(RemoveEntryResultData) && Object.GetType() != typeof(RemoveEntryResultData)) return Object.Equals(this);
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class modifyEntry : OPERATION
	{
		public modifyEntry()
		{
			this.ArgumentType = new ModifyEntryArgument();
			this.ResultType = new ModifyEntryResult();
			this.Errors = new ERROR[] { new attributeError(), new nameError(), new serviceError(), new referral(), new securityError(), new updateError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_modifyEntry;
		}

		public new static modifyEntry Create(Asn1F.AsnReader Reader)
		{
			modifyEntry _Result = new modifyEntry();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out modifyEntry _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new modifyEntry();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ModifyEntryArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ModifyEntryArgumentData toBeSigned;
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
				this.toBeSigned = ModifyEntryArgumentData.Create(Reader);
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
		public ModifyEntryArgumentData unsigned;
		public signedSeq signed;

		public static ModifyEntryArgument Create(Asn1F.AsnReader Reader)
		{
			ModifyEntryArgument _Result = new ModifyEntryArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = ModifyEntryArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyEntryArgument _Result)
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

			_Result = new ModifyEntryArgument();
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
			if (!(Object is ModifyEntryArgument _Typed)) return false;
			if (this.GetType() == typeof(ModifyEntryArgument) && Object.GetType() != typeof(ModifyEntryArgument)) return Object.Equals(this);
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

	public partial class ModifyEntryArgumentData : Asn1.Construct
	{
		public Name @object;
		public EntryModification[] changes;
		public EntryInformationSelection selection;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static ModifyEntryArgumentData Create(Asn1F.AsnReader Reader)
		{
			ModifyEntryArgumentData _Result = new ModifyEntryArgumentData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			this.changes = ReadArrayExplicit<EntryModification>(Reader, 1, (Asn1F.AsnReader _Reader1, out EntryModification _Item1) => EntryModification.TryCreate(_Reader1, out _Item1));
			TryReadConstructExplicit<EntryInformationSelection>(Reader, 2, this.selection, out this.selection);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 190:
					return 3;

				case 189:
					return 4;

				case 188:
					return 5;

				case 187:
					return 6;

				case 186:
					return 7;

				case 185:
					return 8;

				case 184:
					return 9;

				case 183:
					return 10;

				case 182:
					return 11;

				case 181:
					return 12;

				case 180:
					return 13;

				case 179:
					return 14;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyEntryArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyEntryArgumentData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			WriteArrayExplicit(Writer, 1, this.changes, (Asn1F.AsnWriter _Writer1, EntryModification _Item1) => _Item1.Write(_Writer1));
			if (!(this.selection is null))
				WriteConstructExplicit(Writer, 2, this.selection);
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyEntryArgumentData _Typed)) return false;
			if (this.GetType() == typeof(ModifyEntryArgumentData) && Object.GetType() != typeof(ModifyEntryArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.changes, _Typed.changes)) return false;
			if (!AreEqual(this.selection, _Typed.selection)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.changes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.selection);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class ModifyEntryResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ModifyEntryResultData toBeSigned;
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
					this.toBeSigned = ModifyEntryResultData.Create(Reader);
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
			public ModifyEntryResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = ModifyEntryResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static ModifyEntryResult Create(Asn1F.AsnReader Reader)
		{
			ModifyEntryResult _Result = new ModifyEntryResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyEntryResult _Result)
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

			_Result = new ModifyEntryResult();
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
			if (!(Object is ModifyEntryResult _Typed)) return false;
			if (this.GetType() == typeof(ModifyEntryResult) && Object.GetType() != typeof(ModifyEntryResult)) return Object.Equals(this);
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

	public partial class ModifyEntryResultData : Asn1.Construct
	{
		public EntryInformation entry;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ModifyEntryResultData Create(Asn1F.AsnReader Reader)
		{
			ModifyEntryResultData _Result = new ModifyEntryResultData();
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
			TryReadConstructExplicit<EntryInformation>(Reader, 0, this.entry, out this.entry);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize11)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyEntryResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyEntryResultData();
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
				if (!(this.entry is null))
					WriteConstructExplicit(Writer, 0, this.entry);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize11)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyEntryResultData _Typed)) return false;
			if (this.GetType() == typeof(ModifyEntryResultData) && Object.GetType() != typeof(ModifyEntryResultData)) return Object.Equals(this);
			if (!AreEqual(this.entry, _Typed.entry)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.entry);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class EntryModification : Asn1.Construct
	{
		public enum _Options
		{
			addAttribute,
			removeAttribute,
			addValues,
			removeValues,
			alterValues,
			resetValue,
			replaceValues
		}

		public _Options _choice;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute addAttribute;
		public Asn1.ObjectId removeAttribute;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute addValues;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute removeValues;
		public AttributeTypeAndValue alterValues;
		public Asn1.ObjectId resetValue;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute replaceValues;

		public static EntryModification Create(Asn1F.AsnReader Reader)
		{
			EntryModification _Result = new EntryModification();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.addAttribute = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 0);
					this._choice = _Options.addAttribute;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.removeAttribute = ReadObjectIdExplicit(Reader, 1);
					this._choice = _Options.removeAttribute;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.addValues = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 2);
					this._choice = _Options.addValues;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.removeValues = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 3);
					this._choice = _Options.removeValues;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.alterValues = ReadConstructExplicit<AttributeTypeAndValue>(Reader, 4);
					this._choice = _Options.alterValues;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.resetValue = ReadObjectIdExplicit(Reader, 5);
					this._choice = _Options.resetValue;
					break;

				case 166: // CONTEXT SPECIFIC [6], constructed
					this.replaceValues = ReadConstructExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 6);
					this._choice = _Options.replaceValues;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EntryModification _Result)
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
				case 165:
				case 166:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new EntryModification();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.addAttribute:
					if (!(this.addAttribute is null))
						WriteConstructExplicit(Writer, 0, this.addAttribute);
					break;

				case _Options.removeAttribute:
					if (!(this.removeAttribute is null))
						WriteObjectIdExplicit(Writer, 1, this.removeAttribute);
					break;

				case _Options.addValues:
					if (!(this.addValues is null))
						WriteConstructExplicit(Writer, 2, this.addValues);
					break;

				case _Options.removeValues:
					if (!(this.removeValues is null))
						WriteConstructExplicit(Writer, 3, this.removeValues);
					break;

				case _Options.alterValues:
					if (!(this.alterValues is null))
						WriteConstructExplicit(Writer, 4, this.alterValues);
					break;

				case _Options.resetValue:
					if (!(this.resetValue is null))
						WriteObjectIdExplicit(Writer, 5, this.resetValue);
					break;

				case _Options.replaceValues:
					if (!(this.replaceValues is null))
						WriteConstructExplicit(Writer, 6, this.replaceValues);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EntryModification _Typed)) return false;
			if (this.GetType() == typeof(EntryModification) && Object.GetType() != typeof(EntryModification)) return Object.Equals(this);
			if (!AreEqual(this.addAttribute, _Typed.addAttribute)) return false;
			if (!AreEqual(this.removeAttribute, _Typed.removeAttribute)) return false;
			if (!AreEqual(this.addValues, _Typed.addValues)) return false;
			if (!AreEqual(this.removeValues, _Typed.removeValues)) return false;
			if (!AreEqual(this.alterValues, _Typed.alterValues)) return false;
			if (!AreEqual(this.resetValue, _Typed.resetValue)) return false;
			if (!AreEqual(this.replaceValues, _Typed.replaceValues)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.addAttribute);
			_Result ^= _Result << 5 ^ CalcHashCode(this.removeAttribute);
			_Result ^= _Result << 5 ^ CalcHashCode(this.addValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.removeValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.alterValues);
			_Result ^= _Result << 5 ^ CalcHashCode(this.resetValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.replaceValues);
			return _Result;
		}
	}

	public partial class modifyDN : OPERATION
	{
		public modifyDN()
		{
			this.ArgumentType = new ModifyDNArgument();
			this.ResultType = new ModifyDNResult();
			this.Errors = new ERROR[] { new nameError(), new serviceError(), new referral(), new securityError(), new updateError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_modifyDN;
		}

		public new static modifyDN Create(Asn1F.AsnReader Reader)
		{
			modifyDN _Result = new modifyDN();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out modifyDN _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new modifyDN();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ModifyDNArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ModifyDNArgumentData toBeSigned;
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
				this.toBeSigned = ModifyDNArgumentData.Create(Reader);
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
		public ModifyDNArgumentData unsigned;
		public signedSeq signed;

		public static ModifyDNArgument Create(Asn1F.AsnReader Reader)
		{
			ModifyDNArgument _Result = new ModifyDNArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 49: // Set, constructed
					this.unsigned = ModifyDNArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyDNArgument _Result)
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

			_Result = new ModifyDNArgument();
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
			if (!(Object is ModifyDNArgument _Typed)) return false;
			if (this.GetType() == typeof(ModifyDNArgument) && Object.GetType() != typeof(ModifyDNArgument)) return Object.Equals(this);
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

	public partial class ModifyDNArgumentData : Asn1.Construct
	{
		public AttributeTypeAndValue[][] @object;
		public AttributeTypeAndValue[] newRDN;
		public bool? deleteOldRDN = false;
		public AttributeTypeAndValue[][] newSuperior;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static ModifyDNArgumentData Create(Asn1F.AsnReader Reader)
		{
			ModifyDNArgumentData _Result = new ModifyDNArgumentData();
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
			this.@object = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.newRDN = ReadArrayExplicit<AttributeTypeAndValue>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue _Item1) => AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.newRDN, _DefinedValues.newRDNSize)))
				throw new Asn1F.AsnContentException("newRDN out of bounds.");
			TryReadBooleanExplicit(Reader, 2, this.deleteOldRDN, out this.deleteOldRDN);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 3, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.newSuperior, out this.newSuperior);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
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

				case 190:
					return 4;

				case 189:
					return 5;

				case 188:
					return 6;

				case 187:
					return 7;

				case 186:
					return 8;

				case 185:
					return 9;

				case 184:
					return 10;

				case 183:
					return 11;

				case 182:
					return 12;

				case 181:
					return 13;

				case 180:
					return 14;

				case 179:
					return 15;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyDNArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyDNArgumentData();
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
			WriteArrayExplicit(Writer, 0, this.@object, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(Asn1.Construct.CheckSize(this.newRDN, _DefinedValues.newRDNSize)))
				throw new Asn1F.AsnContentException("newRDN out of bounds.");
			WriteSetOfExplicit(Writer, 1, this.newRDN, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
			if (this.deleteOldRDN.HasValue && !this.deleteOldRDN.Value.Equals(false))
				WriteBooleanExplicit(Writer, 2, this.deleteOldRDN.Value);
			if (!(this.newSuperior is null))
				WriteArrayExplicit(Writer, 3, this.newSuperior, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
				WriteConstructExplicit(Writer, 30, this.serviceControls);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 29, this.securityParameters);
			if (!(this.requestor is null))
				WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
				WriteConstructExplicit(Writer, 27, this.operationProgress);
			if (this.aliasedRDNs.HasValue)
				WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
			if (!(this.criticalExtensions is null))
				WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
			if (this.referenceType.HasValue)
				WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
			if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
				WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			if (!(this.exclusions is null))
				WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
			if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
				WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
			if (!(this.operationContexts is null))
				WriteConstructExplicit(Writer, 20, this.operationContexts);
			if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
				WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyDNArgumentData _Typed)) return false;
			if (this.GetType() == typeof(ModifyDNArgumentData) && Object.GetType() != typeof(ModifyDNArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.newRDN, _Typed.newRDN)) return false;
			if (!AreEqual(this.deleteOldRDN, _Typed.deleteOldRDN)) return false;
			if (!AreEqual(this.newSuperior, _Typed.newSuperior)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newRDN);
			_Result ^= _Result << 5 ^ CalcHashCode(this.deleteOldRDN);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newSuperior);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class ModifyDNResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ModifyDNResultData toBeSigned;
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
					this.toBeSigned = ModifyDNResultData.Create(Reader);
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
			public ModifyDNResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = ModifyDNResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static ModifyDNResult Create(Asn1F.AsnReader Reader)
		{
			ModifyDNResult _Result = new ModifyDNResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyDNResult _Result)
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

			_Result = new ModifyDNResult();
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
			if (!(Object is ModifyDNResult _Typed)) return false;
			if (this.GetType() == typeof(ModifyDNResult) && Object.GetType() != typeof(ModifyDNResult)) return Object.Equals(this);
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

	public partial class ModifyDNResultData : Asn1.Construct
	{
		public AttributeTypeAndValue[] newRDN;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ModifyDNResultData Create(Asn1F.AsnReader Reader)
		{
			ModifyDNResultData _Result = new ModifyDNResultData();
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
			this.newRDN = ReadSetOf<AttributeTypeAndValue>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue _Item1) => AttributeTypeAndValue.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.newRDN, _DefinedValues.newRDNSize)))
				throw new Asn1F.AsnContentException("newRDN out of bounds.");
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize12)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ModifyDNResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ModifyDNResultData();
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
				if (!(Asn1.Construct.CheckSize(this.newRDN, _DefinedValues.newRDNSize)))
					throw new Asn1F.AsnContentException("newRDN out of bounds.");
				WriteSetOf(Writer, this.newRDN, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize12)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ModifyDNResultData _Typed)) return false;
			if (this.GetType() == typeof(ModifyDNResultData) && Object.GetType() != typeof(ModifyDNResultData)) return Object.Equals(this);
			if (!AreEqual(this.newRDN, _Typed.newRDN)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.newRDN);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class changePassword : OPERATION
	{
		public changePassword()
		{
			this.ArgumentType = new ChangePasswordArgument();
			this.ResultType = new ChangePasswordResult();
			this.Errors = new ERROR[] { new securityError(), new updateError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_changePassword;
		}

		public new static changePassword Create(Asn1F.AsnReader Reader)
		{
			changePassword _Result = new changePassword();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out changePassword _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new changePassword();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ChangePasswordArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public ChangePasswordArgumentData toBeSigned;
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
				this.toBeSigned = ChangePasswordArgumentData.Create(Reader);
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
		public ChangePasswordArgumentData unsigned;
		public signedSeq signed;

		public static ChangePasswordArgument Create(Asn1F.AsnReader Reader)
		{
			ChangePasswordArgument _Result = new ChangePasswordArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = ChangePasswordArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChangePasswordArgument _Result)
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

			_Result = new ChangePasswordArgument();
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
			if (!(Object is ChangePasswordArgument _Typed)) return false;
			if (this.GetType() == typeof(ChangePasswordArgument) && Object.GetType() != typeof(ChangePasswordArgument)) return Object.Equals(this);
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

	public partial class ChangePasswordArgumentData : Asn1.Construct
	{
		public AttributeTypeAndValue[][] @object;
		public UserPwd oldPwd;
		public UserPwd newPwd;

		public static ChangePasswordArgumentData Create(Asn1F.AsnReader Reader)
		{
			ChangePasswordArgumentData _Result = new ChangePasswordArgumentData();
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
			this.@object = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.oldPwd = ReadConstructExplicit<UserPwd>(Reader, 1);
			this.newPwd = ReadConstructExplicit<UserPwd>(Reader, 2);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChangePasswordArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ChangePasswordArgumentData();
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
				WriteArrayExplicit(Writer, 0, this.@object, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				WriteConstructExplicit(Writer, 1, this.oldPwd);
				WriteConstructExplicit(Writer, 2, this.newPwd);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ChangePasswordArgumentData _Typed)) return false;
			if (this.GetType() == typeof(ChangePasswordArgumentData) && Object.GetType() != typeof(ChangePasswordArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.oldPwd, _Typed.oldPwd)) return false;
			if (!AreEqual(this.newPwd, _Typed.newPwd)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.oldPwd);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newPwd);
			return _Result;
		}
	}

	public partial class ChangePasswordResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ChangePasswordResultData toBeSigned;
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
					this.toBeSigned = ChangePasswordResultData.Create(Reader);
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
			public ChangePasswordResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = ChangePasswordResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static ChangePasswordResult Create(Asn1F.AsnReader Reader)
		{
			ChangePasswordResult _Result = new ChangePasswordResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChangePasswordResult _Result)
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

			_Result = new ChangePasswordResult();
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
			if (!(Object is ChangePasswordResult _Typed)) return false;
			if (this.GetType() == typeof(ChangePasswordResult) && Object.GetType() != typeof(ChangePasswordResult)) return Object.Equals(this);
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

	public partial class ChangePasswordResultData : Asn1.Construct
	{
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ChangePasswordResultData Create(Asn1F.AsnReader Reader)
		{
			ChangePasswordResultData _Result = new ChangePasswordResultData();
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
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize13)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ChangePasswordResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ChangePasswordResultData();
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
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize13)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ChangePasswordResultData _Typed)) return false;
			if (this.GetType() == typeof(ChangePasswordResultData) && Object.GetType() != typeof(ChangePasswordResultData)) return Object.Equals(this);
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class administerPassword : OPERATION
	{
		public administerPassword()
		{
			this.ArgumentType = new AdministerPasswordArgument();
			this.ResultType = new AdministerPasswordResult();
			this.Errors = new ERROR[] { new securityError(), new updateError() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_administerPassword;
		}

		public new static administerPassword Create(Asn1F.AsnReader Reader)
		{
			administerPassword _Result = new administerPassword();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out administerPassword _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new administerPassword();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AdministerPasswordArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public AdministerPasswordArgumentData toBeSigned;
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
				this.toBeSigned = AdministerPasswordArgumentData.Create(Reader);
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
		public AdministerPasswordArgumentData unsigned;
		public signedSeq signed;

		public static AdministerPasswordArgument Create(Asn1F.AsnReader Reader)
		{
			AdministerPasswordArgument _Result = new AdministerPasswordArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = AdministerPasswordArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AdministerPasswordArgument _Result)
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

			_Result = new AdministerPasswordArgument();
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
			if (!(Object is AdministerPasswordArgument _Typed)) return false;
			if (this.GetType() == typeof(AdministerPasswordArgument) && Object.GetType() != typeof(AdministerPasswordArgument)) return Object.Equals(this);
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

	public partial class AdministerPasswordArgumentData : Asn1.Construct
	{
		public AttributeTypeAndValue[][] @object;
		public UserPwd newPwd;

		public static AdministerPasswordArgumentData Create(Asn1F.AsnReader Reader)
		{
			AdministerPasswordArgumentData _Result = new AdministerPasswordArgumentData();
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
			this.@object = ReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 0, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.newPwd = ReadConstructExplicit<UserPwd>(Reader, 1);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AdministerPasswordArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AdministerPasswordArgumentData();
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
				WriteArrayExplicit(Writer, 0, this.@object, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				WriteConstructExplicit(Writer, 1, this.newPwd);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AdministerPasswordArgumentData _Typed)) return false;
			if (this.GetType() == typeof(AdministerPasswordArgumentData) && Object.GetType() != typeof(AdministerPasswordArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.newPwd, _Typed.newPwd)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.newPwd);
			return _Result;
		}
	}

	public partial class AdministerPasswordResult : Asn1.Construct
	{
		public partial class informationChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public AdministerPasswordResultData toBeSigned;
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
					this.toBeSigned = AdministerPasswordResultData.Create(Reader);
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
			public AdministerPasswordResultData unsigned;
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
					case 48: // SequenceOf, constructed
						this.unsigned = AdministerPasswordResultData.Create(Reader);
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
							WriteConstructImplicit(Writer, 0, this.signed);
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

		public static AdministerPasswordResult Create(Asn1F.AsnReader Reader)
		{
			AdministerPasswordResult _Result = new AdministerPasswordResult();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AdministerPasswordResult _Result)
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

			_Result = new AdministerPasswordResult();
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
			if (!(Object is AdministerPasswordResult _Typed)) return false;
			if (this.GetType() == typeof(AdministerPasswordResult) && Object.GetType() != typeof(AdministerPasswordResult)) return Object.Equals(this);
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

	public partial class AdministerPasswordResultData : Asn1.Construct
	{
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static AdministerPasswordResultData Create(Asn1F.AsnReader Reader)
		{
			AdministerPasswordResultData _Result = new AdministerPasswordResultData();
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
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize14)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AdministerPasswordResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AdministerPasswordResultData();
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
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize14)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AdministerPasswordResultData _Typed)) return false;
			if (this.GetType() == typeof(AdministerPasswordResultData) && Object.GetType() != typeof(AdministerPasswordResultData)) return Object.Equals(this);
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class ldapTransport : OPERATION
	{
		public ldapTransport()
		{
			this.ArgumentType = new LdapArgument();
			this.ResultType = default(LDAPMessage[]);
			this.Errors = new ERROR[] { new abandonFailed(), new abandoned() };
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_ldapTransport;
		}

		public new static ldapTransport Create(Asn1F.AsnReader Reader)
		{
			ldapTransport _Result = new ldapTransport();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapTransport _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapTransport();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class LdapArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public LdapArgumentData toBeSigned;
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
				this.toBeSigned = LdapArgumentData.Create(Reader);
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
		public LdapArgumentData unsigned;
		public signedSeq signed;

		public static LdapArgument Create(Asn1F.AsnReader Reader)
		{
			LdapArgument _Result = new LdapArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = LdapArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out LdapArgument _Result)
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

			_Result = new LdapArgument();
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
			if (!(Object is LdapArgument _Typed)) return false;
			if (this.GetType() == typeof(LdapArgument) && Object.GetType() != typeof(LdapArgument)) return Object.Equals(this);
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

	public partial class LdapArgumentData : Asn1.Construct
	{
		public AttributeTypeAndValue[][] @object;
		public LDAPMessage ldapMessage;
		public System.Numerics.BigInteger? linkId;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static LdapArgumentData Create(Asn1F.AsnReader Reader)
		{
			LdapArgumentData _Result = new LdapArgumentData();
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
			this.@object = ReadSequenceOf<AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.ldapMessage = LDAPMessage.Create(Reader);
			TryReadInteger(Reader, this.linkId, out this.linkId);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LdapArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new LdapArgumentData();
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
				WriteArray(Writer, this.@object, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				this.ldapMessage.Write(Writer);
				if (this.linkId.HasValue)
					WriteInteger(Writer, this.linkId.Value);
				if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
					WriteConstructExplicit(Writer, 30, this.serviceControls);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 29, this.securityParameters);
				if (!(this.requestor is null))
					WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
					WriteConstructExplicit(Writer, 27, this.operationProgress);
				if (this.aliasedRDNs.HasValue)
					WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
				if (!(this.criticalExtensions is null))
					WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
				if (this.referenceType.HasValue)
					WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
				if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
					WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
				if (!(this.exclusions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
						throw new Asn1F.AsnContentException("exclusions out of bounds.");
				}
				if (!(this.exclusions is null))
					WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
				if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
					WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
				if (!(this.operationContexts is null))
					WriteConstructExplicit(Writer, 20, this.operationContexts);
				if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
					WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LdapArgumentData _Typed)) return false;
			if (this.GetType() == typeof(LdapArgumentData) && Object.GetType() != typeof(LdapArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.ldapMessage, _Typed.ldapMessage)) return false;
			if (!AreEqual(this.linkId, _Typed.linkId)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.linkId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class LdapResult : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public LdapResultData toBeSigned;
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
				this.toBeSigned = LdapResultData.Create(Reader);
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
		public LdapResultData unsigned;
		public signedSeq signed;

		public static LdapResult Create(Asn1F.AsnReader Reader)
		{
			LdapResult _Result = new LdapResult();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = LdapResultData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out LdapResult _Result)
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

			_Result = new LdapResult();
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
			if (!(Object is LdapResult _Typed)) return false;
			if (this.GetType() == typeof(LdapResult) && Object.GetType() != typeof(LdapResult)) return Object.Equals(this);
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

	public partial class LdapResultData : Asn1.Construct
	{
		public LDAPMessage[] ldapMessages;
		public bool? returnToClient = false;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static LdapResultData Create(Asn1F.AsnReader Reader)
		{
			LdapResultData _Result = new LdapResultData();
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
			TryReadSequenceOf<LDAPMessage>(Reader, (Asn1F.AsnReader _Reader1, out LDAPMessage _Item1) => LDAPMessage.TryCreate(_Reader1, out _Item1), this.ldapMessages, out this.ldapMessages);
			if (!(this.ldapMessages is null))
			{
				if (!(Asn1.Construct.CheckSize(this.ldapMessages, _DefinedValues.ldapMessagesSize)))
					throw new Asn1F.AsnContentException("ldapMessages out of bounds.");
			}
			TryReadBoolean(Reader, this.returnToClient, out this.returnToClient);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize15)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LdapResultData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new LdapResultData();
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
				if (!(this.ldapMessages is null))
				{
					if (!(Asn1.Construct.CheckSize(this.ldapMessages, _DefinedValues.ldapMessagesSize)))
						throw new Asn1F.AsnContentException("ldapMessages out of bounds.");
				}
				if (!(this.ldapMessages is null))
					WriteArray(Writer, this.ldapMessages, (Asn1F.AsnWriter _Writer1, LDAPMessage _Item1) => _Item1.Write(_Writer1));
				if (this.returnToClient.HasValue && !this.returnToClient.Value.Equals(false))
					WriteBoolean(Writer, this.returnToClient.Value);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 30, this.securityParameters);
				if (!(this.performer is null))
					WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
					WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
				if (!(this.notification is null))
				{
					if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize15)))
						throw new Asn1F.AsnContentException("notification out of bounds.");
				}
				if (!(this.notification is null))
					WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LdapResultData _Typed)) return false;
			if (this.GetType() == typeof(LdapResultData) && Object.GetType() != typeof(LdapResultData)) return Object.Equals(this);
			if (!AreEqual(this.ldapMessages, _Typed.ldapMessages)) return false;
			if (!AreEqual(this.returnToClient, _Typed.returnToClient)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapMessages);
			_Result ^= _Result << 5 ^ CalcHashCode(this.returnToClient);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class linkedLDAP : OPERATION
	{
		public linkedLDAP()
		{
			this.ArgumentType = new LinkedArgument();
			this.ResultType = default(object);
			this.operationCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_opcode_linkedLDAP;
		}

		public new static linkedLDAP Create(Asn1F.AsnReader Reader)
		{
			linkedLDAP _Result = new linkedLDAP();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out linkedLDAP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new linkedLDAP();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class LinkedArgument : Asn1.Construct
	{
		public partial class signedSeq : Asn1.Construct
		{
			public LinkedArgumentData toBeSigned;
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
				this.toBeSigned = LinkedArgumentData.Create(Reader);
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
		public LinkedArgumentData unsigned;
		public signedSeq signed;

		public static LinkedArgument Create(Asn1F.AsnReader Reader)
		{
			LinkedArgument _Result = new LinkedArgument();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.unsigned = LinkedArgumentData.Create(Reader);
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out LinkedArgument _Result)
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

			_Result = new LinkedArgument();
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
			if (!(Object is LinkedArgument _Typed)) return false;
			if (this.GetType() == typeof(LinkedArgument) && Object.GetType() != typeof(LinkedArgument)) return Object.Equals(this);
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

	public partial class LinkedArgumentData : Asn1.Construct
	{
		public AttributeTypeAndValue[][] @object;
		public LDAPMessage ldapMessage;
		public System.Numerics.BigInteger linkId;
		public bool? returnToClient = false;
		public ServiceControls serviceControls = new ServiceControls() { };
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] requestor;
		public OperationProgress operationProgress = new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted };
		public System.Numerics.BigInteger? aliasedRDNs;
		public byte[] criticalExtensions;
		public ReferenceType? referenceType;
		public bool? entryOnly = true;
		public AttributeTypeAndValue[][][] exclusions;
		public bool? nameResolveOnMaster = false;
		public ContextSelection operationContexts;
		public FamilyGrouping? familyGrouping = FamilyGrouping.entryOnly;

		public static LinkedArgumentData Create(Asn1F.AsnReader Reader)
		{
			LinkedArgumentData _Result = new LinkedArgumentData();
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
			this.@object = ReadSequenceOf<AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
			this.ldapMessage = LDAPMessage.Create(Reader);
			this.linkId = ReadInteger(Reader);
			TryReadBoolean(Reader, this.returnToClient, out this.returnToClient);
			TryReadConstructExplicit<ServiceControls>(Reader, 30, this.serviceControls, out this.serviceControls);
			TryReadConstructExplicit<SecurityParameters>(Reader, 29, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 28, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.requestor, out this.requestor);
			TryReadConstructExplicit<OperationProgress>(Reader, 27, this.operationProgress, out this.operationProgress);
			TryReadIntegerExplicit(Reader, 26, this.aliasedRDNs, out this.aliasedRDNs);
			TryReadBitStringExplicit(Reader, 25, this.criticalExtensions, out this.criticalExtensions);
			TryReadEnumerationExplicit<ReferenceType>(Reader, 24, this.referenceType, out this.referenceType);
			TryReadBooleanExplicit(Reader, 23, this.entryOnly, out this.entryOnly);
			TryReadArrayExplicit<AttributeTypeAndValue[][]>(Reader, 22, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[][] _Item1) => TryReadSequenceOf<AttributeTypeAndValue[]>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue[] _Item2) => TryReadSetOf<AttributeTypeAndValue>(_Reader2, (Asn1F.AsnReader _Reader3, out AttributeTypeAndValue _Item3) => AttributeTypeAndValue.TryCreate(_Reader3, out _Item3), default, out _Item2), default, out _Item1), this.exclusions, out this.exclusions);
			if (!(this.exclusions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
					throw new Asn1F.AsnContentException("exclusions out of bounds.");
			}
			TryReadBooleanExplicit(Reader, 21, this.nameResolveOnMaster, out this.nameResolveOnMaster);
			TryReadConstructExplicit<ContextSelection>(Reader, 20, this.operationContexts, out this.operationContexts);
			TryReadEnumerationExplicit<FamilyGrouping>(Reader, 19, this.familyGrouping, out this.familyGrouping);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LinkedArgumentData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new LinkedArgumentData();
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
				WriteArray(Writer, this.@object, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				this.ldapMessage.Write(Writer);
				WriteInteger(Writer, this.linkId);
				if (this.returnToClient.HasValue && !this.returnToClient.Value.Equals(false))
					WriteBoolean(Writer, this.returnToClient.Value);
				if (!(this.serviceControls is null) && !AreEqual(this.serviceControls, new ServiceControls() { }))
					WriteConstructExplicit(Writer, 30, this.serviceControls);
				if (!(this.securityParameters is null))
					WriteConstructExplicit(Writer, 29, this.securityParameters);
				if (!(this.requestor is null))
					WriteArrayExplicit(Writer, 28, this.requestor, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
				if (!(this.operationProgress is null) && !AreEqual(this.operationProgress, new OperationProgress() { nameResolutionPhase = OperationProgress.nameResolutionPhaseEnum.notStarted }))
					WriteConstructExplicit(Writer, 27, this.operationProgress);
				if (this.aliasedRDNs.HasValue)
					WriteIntegerExplicit(Writer, 26, this.aliasedRDNs.Value);
				if (!(this.criticalExtensions is null))
					WriteBitStringExplicit(Writer, 25, this.criticalExtensions);
				if (this.referenceType.HasValue)
					WriteEnumerationExplicit(Writer, 24, this.referenceType.Value);
				if (this.entryOnly.HasValue && !this.entryOnly.Value.Equals(true))
					WriteBooleanExplicit(Writer, 23, this.entryOnly.Value);
				if (!(this.exclusions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.exclusions, _DefinedValues.exclusionsSize)))
						throw new Asn1F.AsnContentException("exclusions out of bounds.");
				}
				if (!(this.exclusions is null))
					WriteSetOfExplicit(Writer, 22, this.exclusions, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[][] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue[] _Item2) => WriteSetOf(_Writer2, _Item2, (Asn1F.AsnWriter _Writer3, AttributeTypeAndValue _Item3) => _Item3.Write(_Writer3))));
				if (this.nameResolveOnMaster.HasValue && !this.nameResolveOnMaster.Value.Equals(false))
					WriteBooleanExplicit(Writer, 21, this.nameResolveOnMaster.Value);
				if (!(this.operationContexts is null))
					WriteConstructExplicit(Writer, 20, this.operationContexts);
				if (this.familyGrouping.HasValue && !this.familyGrouping.Value.Equals(FamilyGrouping.entryOnly))
					WriteEnumerationExplicit(Writer, 19, this.familyGrouping.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LinkedArgumentData _Typed)) return false;
			if (this.GetType() == typeof(LinkedArgumentData) && Object.GetType() != typeof(LinkedArgumentData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.ldapMessage, _Typed.ldapMessage)) return false;
			if (!AreEqual(this.linkId, _Typed.linkId)) return false;
			if (!AreEqual(this.returnToClient, _Typed.returnToClient)) return false;
			if (!AreEqual(this.serviceControls, _Typed.serviceControls)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.requestor, _Typed.requestor)) return false;
			if (!AreEqual(this.operationProgress, _Typed.operationProgress)) return false;
			if (!AreEqual(this.aliasedRDNs, _Typed.aliasedRDNs)) return false;
			if (!AreEqual(this.criticalExtensions, _Typed.criticalExtensions)) return false;
			if (!AreEqual(this.referenceType, _Typed.referenceType)) return false;
			if (!AreEqual(this.entryOnly, _Typed.entryOnly)) return false;
			if (!AreEqual(this.exclusions, _Typed.exclusions)) return false;
			if (!AreEqual(this.nameResolveOnMaster, _Typed.nameResolveOnMaster)) return false;
			if (!AreEqual(this.operationContexts, _Typed.operationContexts)) return false;
			if (!AreEqual(this.familyGrouping, _Typed.familyGrouping)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapMessage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.linkId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.returnToClient);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serviceControls);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.requestor);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationProgress);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasedRDNs);
			_Result ^= _Result << 5 ^ CalcHashCode(this.criticalExtensions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.referenceType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entryOnly);
			_Result ^= _Result << 5 ^ CalcHashCode(this.exclusions);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nameResolveOnMaster);
			_Result ^= _Result << 5 ^ CalcHashCode(this.operationContexts);
			_Result ^= _Result << 5 ^ CalcHashCode(this.familyGrouping);
			return _Result;
		}
	}

	public partial class abandoned : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public AbandonedData toBeSigned;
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
					this.toBeSigned = AbandonedData.Create(Reader);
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
			public AbandonedData unsigned;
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
						this.unsigned = AbandonedData.Create(Reader);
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

		public abandoned()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_abandoned;
		}

		public new static abandoned Create(Asn1F.AsnReader Reader)
		{
			abandoned _Result = new abandoned();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out abandoned _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new abandoned();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AbandonedData : Asn1.Construct
	{
		public AbandonedProblem? problem;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static AbandonedData Create(Asn1F.AsnReader Reader)
		{
			AbandonedData _Result = new AbandonedData();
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
			TryReadEnumeration<AbandonedProblem>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.problem, out this.problem);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize16)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 10:
					return 0;

				case 190:
					return 1;

				case 189:
					return 2;

				case 188:
					return 3;

				case 187:
					return 4;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AbandonedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new AbandonedData();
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
			if (this.problem.HasValue)
				WriteEnumeration(Writer, this.problem.Value);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize16)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AbandonedData _Typed)) return false;
			if (this.GetType() == typeof(AbandonedData) && Object.GetType() != typeof(AbandonedData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public enum AbandonedProblem
	{
		pagingAbandoned = 0
	}

	public partial class abandonFailed : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public AbandonFailedData toBeSigned;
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
					this.toBeSigned = AbandonFailedData.Create(Reader);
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
			public AbandonFailedData unsigned;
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
						this.unsigned = AbandonFailedData.Create(Reader);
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

		public abandonFailed()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_abandonFailed;
		}

		public new static abandonFailed Create(Asn1F.AsnReader Reader)
		{
			abandonFailed _Result = new abandonFailed();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out abandonFailed _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new abandonFailed();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AbandonFailedData : Asn1.Construct
	{
		public AbandonProblem problem;
		public InvokeId operation;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static AbandonFailedData Create(Asn1F.AsnReader Reader)
		{
			AbandonFailedData _Result = new AbandonFailedData();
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
			this.problem = ReadEnumerationExplicit<AbandonProblem>(Reader, 0);
			this.operation = ReadConstructExplicit<InvokeId>(Reader, 1);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize17)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AbandonFailedData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new AbandonFailedData();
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
			WriteIntegerExplicit(Writer, 0, (long)this.problem);
			WriteConstructExplicit(Writer, 1, this.operation);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize17)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AbandonFailedData _Typed)) return false;
			if (this.GetType() == typeof(AbandonFailedData) && Object.GetType() != typeof(AbandonFailedData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			if (!AreEqual(this.operation, _Typed.operation)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.operation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum AbandonProblem : long
	{
		noSuchOperation = 1,
		tooLate = 2,
		cannotAbandon = 3
	}

	public partial class attributeError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public AttributeErrorData toBeSigned;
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
					this.toBeSigned = AttributeErrorData.Create(Reader);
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
			public AttributeErrorData unsigned;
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
						this.unsigned = AttributeErrorData.Create(Reader);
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

		public attributeError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_attributeError;
		}

		public new static attributeError Create(Asn1F.AsnReader Reader)
		{
			attributeError _Result = new attributeError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeErrorData : Asn1.Construct
	{
		public partial class problemsSeq : Asn1.Construct
		{
			public AttributeProblem problem;
			public Asn1.ObjectId type;
			public object @value;

			public static problemsSeq Create(Asn1F.AsnReader Reader)
			{
				problemsSeq _Result = new problemsSeq();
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
				this.problem = ReadEnumerationExplicit<AttributeProblem>(Reader, 0);
				this.type = ReadObjectIdExplicit(Reader, 1);
				TryReadAnyExplicit(Reader, 2, this.@value, out this.@value);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out problemsSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new problemsSeq();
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
					WriteIntegerExplicit(Writer, 0, (long)this.problem);
					WriteObjectIdExplicit(Writer, 1, this.type);
					if (!(this.@value is null))
						WriteAnyExplicit(Writer, 2, this.@value);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is problemsSeq _Typed)) return false;
				if (this.GetType() == typeof(problemsSeq) && Object.GetType() != typeof(problemsSeq)) return Object.Equals(this);
				if (!AreEqual(this.problem, _Typed.problem)) return false;
				if (!AreEqual(this.type, _Typed.type)) return false;
				if (!AreEqual(this.@value, _Typed.@value)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.problem);
				_Result ^= _Result << 5 ^ CalcHashCode(this.type);
				_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
				return _Result;
			}
		}

		public Name @object;
		public problemsSeq[] problems;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static AttributeErrorData Create(Asn1F.AsnReader Reader)
		{
			AttributeErrorData _Result = new AttributeErrorData();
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
			this.@object = ReadConstructExplicit<Name>(Reader, 0);
			this.problems = ReadArrayExplicit<problemsSeq>(Reader, 1, (Asn1F.AsnReader _Reader1, out problemsSeq _Item1) => problemsSeq.TryCreate(_Reader1, out _Item1));
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize18)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeErrorData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeErrorData();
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
			WriteConstructExplicit(Writer, 0, this.@object);
			WriteSetOfExplicit(Writer, 1, this.problems, (Asn1F.AsnWriter _Writer1, problemsSeq _Item1) => _Item1.Write(_Writer1));
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize18)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeErrorData _Typed)) return false;
			if (this.GetType() == typeof(AttributeErrorData) && Object.GetType() != typeof(AttributeErrorData)) return Object.Equals(this);
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			if (!AreEqual(this.problems, _Typed.problems)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			_Result ^= _Result << 5 ^ CalcHashCode(this.problems);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum AttributeProblem : long
	{
		noSuchAttributeOrValue = 1,
		invalidAttributeSyntax = 2,
		undefinedAttributeType = 3,
		inappropriateMatching = 4,
		constraintViolation = 5,
		attributeOrValueAlreadyExists = 6,
		contextViolation = 7
	}

	public partial class nameError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public NameErrorData toBeSigned;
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
					this.toBeSigned = NameErrorData.Create(Reader);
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
			public NameErrorData unsigned;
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
						this.unsigned = NameErrorData.Create(Reader);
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

		public nameError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_nameError;
		}

		public new static nameError Create(Asn1F.AsnReader Reader)
		{
			nameError _Result = new nameError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out nameError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new nameError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class NameErrorData : Asn1.Construct
	{
		public NameProblem problem;
		public Name matched;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static NameErrorData Create(Asn1F.AsnReader Reader)
		{
			NameErrorData _Result = new NameErrorData();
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
			this.problem = ReadEnumerationExplicit<NameProblem>(Reader, 0);
			this.matched = ReadConstructExplicit<Name>(Reader, 1);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize19)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out NameErrorData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new NameErrorData();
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
			WriteIntegerExplicit(Writer, 0, (long)this.problem);
			WriteConstructExplicit(Writer, 1, this.matched);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize19)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NameErrorData _Typed)) return false;
			if (this.GetType() == typeof(NameErrorData) && Object.GetType() != typeof(NameErrorData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			if (!AreEqual(this.matched, _Typed.matched)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.matched);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum NameProblem : long
	{
		noSuchObject = 1,
		aliasProblem = 2,
		invalidAttributeSyntax = 3,
		aliasDereferencingProblem = 4
	}

	public partial class referral : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ReferralData toBeSigned;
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
					this.toBeSigned = ReferralData.Create(Reader);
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
			public ReferralData unsigned;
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
						this.unsigned = ReferralData.Create(Reader);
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

		public referral()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_referral;
		}

		public new static referral Create(Asn1F.AsnReader Reader)
		{
			referral _Result = new referral();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out referral _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new referral();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ReferralData : Asn1.Construct
	{
		public ContinuationReference candidate;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ReferralData Create(Asn1F.AsnReader Reader)
		{
			ReferralData _Result = new ReferralData();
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
			this.candidate = ReadConstructExplicit<ContinuationReference>(Reader, 0);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize20)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 190:
					return 1;

				case 189:
					return 2;

				case 188:
					return 3;

				case 187:
					return 4;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ReferralData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ReferralData();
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
			WriteConstructExplicit(Writer, 0, this.candidate);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize20)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ReferralData _Typed)) return false;
			if (this.GetType() == typeof(ReferralData) && Object.GetType() != typeof(ReferralData)) return Object.Equals(this);
			if (!AreEqual(this.candidate, _Typed.candidate)) return false;
			if (!AreEqual(this.securityParameters, _Typed.securityParameters)) return false;
			if (!AreEqual(this.performer, _Typed.performer)) return false;
			if (!AreEqual(this.aliasDereferenced, _Typed.aliasDereferenced)) return false;
			if (!AreEqual(this.notification, _Typed.notification)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.candidate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	public partial class securityError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public SecurityErrorData toBeSigned;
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
					this.toBeSigned = SecurityErrorData.Create(Reader);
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
			public SecurityErrorData unsigned;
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
						this.unsigned = SecurityErrorData.Create(Reader);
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

		public securityError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_securityError;
		}

		public new static securityError Create(Asn1F.AsnReader Reader)
		{
			securityError _Result = new securityError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out securityError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new securityError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SecurityErrorData : Asn1.Construct
	{
		public SecurityProblem problem;
		public SPKM_ERROR spkmInfo;
		public EncPwdInfo encPwdInfo;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static SecurityErrorData Create(Asn1F.AsnReader Reader)
		{
			SecurityErrorData _Result = new SecurityErrorData();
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
			this.problem = ReadEnumerationExplicit<SecurityProblem>(Reader, 0);
			TryReadConstructExplicit<SPKM_ERROR>(Reader, 1, this.spkmInfo, out this.spkmInfo);
			TryReadConstructExplicit<EncPwdInfo>(Reader, 2, this.encPwdInfo, out this.encPwdInfo);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize21)))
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

				case 162:
					return 2;

				case 190:
					return 3;

				case 189:
					return 4;

				case 188:
					return 5;

				case 187:
					return 6;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SecurityErrorData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new SecurityErrorData();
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
			WriteIntegerExplicit(Writer, 0, (long)this.problem);
			if (!(this.spkmInfo is null))
				WriteConstructExplicit(Writer, 1, this.spkmInfo);
			if (!(this.encPwdInfo is null))
				WriteConstructExplicit(Writer, 2, this.encPwdInfo);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize21)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SecurityErrorData _Typed)) return false;
			if (this.GetType() == typeof(SecurityErrorData) && Object.GetType() != typeof(SecurityErrorData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			if (!AreEqual(this.spkmInfo, _Typed.spkmInfo)) return false;
			if (!AreEqual(this.encPwdInfo, _Typed.encPwdInfo)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.spkmInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encPwdInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum SecurityProblem : long
	{
		inappropriateAuthentication = 1,
		invalidCredentials = 2,
		insufficientAccessRights = 3,
		invalidSignature = 4,
		protectionRequired = 5,
		noInformation = 6,
		blockedCredentials = 7,
		spkmError = 9,
		unsupportedAuthenticationMethod = 10,
		passwordExpired = 11,
		inappropriateAlgorithms = 12
	}

	public partial class EncPwdInfo : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier[] algorithms;
		public AttributeTypeAndValue[] pwdQualityRule;

		public static EncPwdInfo Create(Asn1F.AsnReader Reader)
		{
			EncPwdInfo _Result = new EncPwdInfo();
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
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.TryCreate(_Reader1, out _Item1), this.algorithms, out this.algorithms);
			TryReadArrayExplicit<AttributeTypeAndValue>(Reader, 1, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue _Item1) => AttributeTypeAndValue.TryCreate(_Reader1, out _Item1), this.pwdQualityRule, out this.pwdQualityRule);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EncPwdInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EncPwdInfo();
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
				if (!(this.algorithms is null))
					WriteArrayExplicit(Writer, 0, this.algorithms, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Item1) => _Item1.Write(_Writer1));
				if (!(this.pwdQualityRule is null))
					WriteArrayExplicit(Writer, 1, this.pwdQualityRule, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EncPwdInfo _Typed)) return false;
			if (this.GetType() == typeof(EncPwdInfo) && Object.GetType() != typeof(EncPwdInfo)) return Object.Equals(this);
			if (!AreEqual(this.algorithms, _Typed.algorithms)) return false;
			if (!AreEqual(this.pwdQualityRule, _Typed.pwdQualityRule)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithms);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pwdQualityRule);
			return _Result;
		}
	}

	public partial class serviceError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public ServiceErrorData toBeSigned;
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
					this.toBeSigned = ServiceErrorData.Create(Reader);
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
			public ServiceErrorData unsigned;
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
						this.unsigned = ServiceErrorData.Create(Reader);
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

		public serviceError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_serviceError;
		}

		public new static serviceError Create(Asn1F.AsnReader Reader)
		{
			serviceError _Result = new serviceError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out serviceError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new serviceError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ServiceErrorData : Asn1.Construct
	{
		public ServiceProblem problem;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static ServiceErrorData Create(Asn1F.AsnReader Reader)
		{
			ServiceErrorData _Result = new ServiceErrorData();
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
			this.problem = ReadEnumerationExplicit<ServiceProblem>(Reader, 0);
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize22)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
		}

		private static int _ComponentIndex(Asn1F.Asn1Tag Tag)
		{
			switch (ToInt32(Tag))
			{
				case 160:
					return 0;

				case 190:
					return 1;

				case 189:
					return 2;

				case 188:
					return 3;

				case 187:
					return 4;

				default:
					return -1;
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ServiceErrorData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new ServiceErrorData();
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
			WriteIntegerExplicit(Writer, 0, (long)this.problem);
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize22)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ServiceErrorData _Typed)) return false;
			if (this.GetType() == typeof(ServiceErrorData) && Object.GetType() != typeof(ServiceErrorData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum ServiceProblem : long
	{
		busy = 1,
		unavailable = 2,
		unwillingToPerform = 3,
		chainingRequired = 4,
		unableToProceed = 5,
		invalidReference = 6,
		timeLimitExceeded = 7,
		administrativeLimitExceeded = 8,
		loopDetected = 9,
		unavailableCriticalExtension = 10,
		outOfScope = 11,
		ditError = 12,
		invalidQueryReference = 13,
		requestedServiceNotAvailable = 14,
		unsupportedMatchingUse = 15,
		ambiguousKeyAttributes = 16,
		saslBindInProgress = 17,
		notSupportedByLDAP = 18
	}

	public partial class updateError : ERROR
	{
		public partial class ParameterTypeChoice : Asn1.Construct
		{
			public partial class signedSeq : Asn1.Construct
			{
				public UpdateErrorData toBeSigned;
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
					this.toBeSigned = UpdateErrorData.Create(Reader);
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
			public UpdateErrorData unsigned;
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
						this.unsigned = UpdateErrorData.Create(Reader);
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

		public updateError()
		{
			this.ParameterType = new ParameterTypeChoice();
			this.errorCode = Waher.Security.PKCS.Certificates.CommonProtocolSpecification._DefinedValues.id_errcode_updateError;
		}

		public new static updateError Create(Asn1F.AsnReader Reader)
		{
			updateError _Result = new updateError();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out updateError _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new updateError();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UpdateErrorData : Asn1.Construct
	{
		public partial class attributeInfoChoice : Asn1.Construct
		{
			public enum _Options
			{
				attributeType,
				attribute
			}

			public _Options _choice;
			public Asn1.ObjectId attributeType;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute attribute;

			public static attributeInfoChoice Create(Asn1F.AsnReader Reader)
			{
				attributeInfoChoice _Result = new attributeInfoChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 6: // ObjectIdentifier
						this.attributeType = ReadObjectId(Reader);
						this._choice = _Options.attributeType;
						break;

					case 48: // SequenceOf, constructed
						this.attribute = Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.Create(Reader);
						this._choice = _Options.attribute;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out attributeInfoChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 6:
					case 48:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new attributeInfoChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.attributeType:
						if (!(this.attributeType is null))
							WriteObjectId(Writer, this.attributeType);
						break;

					case _Options.attribute:
						if (!(this.attribute is null))
							this.attribute.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is attributeInfoChoice _Typed)) return false;
				if (this.GetType() == typeof(attributeInfoChoice) && Object.GetType() != typeof(attributeInfoChoice)) return Object.Equals(this);
				if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
				if (!AreEqual(this.attribute, _Typed.attribute)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
				_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
				return _Result;
			}
		}

		public UpdateProblem problem;
		public attributeInfoChoice[] attributeInfo;
		public SecurityParameters securityParameters;
		public AttributeTypeAndValue[][] performer;
		public bool? aliasDereferenced = false;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] notification;

		public static UpdateErrorData Create(Asn1F.AsnReader Reader)
		{
			UpdateErrorData _Result = new UpdateErrorData();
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
			this.problem = ReadEnumerationExplicit<UpdateProblem>(Reader, 0);
			TryReadArrayExplicit<attributeInfoChoice>(Reader, 1, (Asn1F.AsnReader _Reader1, out attributeInfoChoice _Item1) => attributeInfoChoice.TryCreate(_Reader1, out _Item1), this.attributeInfo, out this.attributeInfo);
			if (!(this.attributeInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.attributeInfo, _DefinedValues.attributeInfoSize)))
					throw new Asn1F.AsnContentException("attributeInfo out of bounds.");
			}
			TryReadConstructExplicit<SecurityParameters>(Reader, 30, this.securityParameters, out this.securityParameters);
			TryReadArrayExplicit<AttributeTypeAndValue[]>(Reader, 29, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1), this.performer, out this.performer);
			TryReadBooleanExplicit(Reader, 28, this.aliasDereferenced, out this.aliasDereferenced);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 27, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1), this.notification, out this.notification);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize23)))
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out UpdateErrorData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.SetOf))
			{
				_Result = null;
				return false;
			}

			_Result = new UpdateErrorData();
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
			WriteIntegerExplicit(Writer, 0, (long)this.problem);
			if (!(this.attributeInfo is null))
			{
				if (!(Asn1.Construct.CheckSize(this.attributeInfo, _DefinedValues.attributeInfoSize)))
					throw new Asn1F.AsnContentException("attributeInfo out of bounds.");
			}
			if (!(this.attributeInfo is null))
				WriteSetOfExplicit(Writer, 1, this.attributeInfo, (Asn1F.AsnWriter _Writer1, attributeInfoChoice _Item1) => _Item1.Write(_Writer1));
			if (!(this.securityParameters is null))
				WriteConstructExplicit(Writer, 30, this.securityParameters);
			if (!(this.performer is null))
				WriteArrayExplicit(Writer, 29, this.performer, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
			if (this.aliasDereferenced.HasValue && !this.aliasDereferenced.Value.Equals(false))
				WriteBooleanExplicit(Writer, 28, this.aliasDereferenced.Value);
			if (!(this.notification is null))
			{
				if (!(Asn1.Construct.CheckSize(this.notification, _DefinedValues.notificationSize23)))
					throw new Asn1F.AsnContentException("notification out of bounds.");
			}
			if (!(this.notification is null))
				WriteArrayExplicit(Writer, 27, this.notification, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));

			WriteSet(Writer0, Tag, Writer);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UpdateErrorData _Typed)) return false;
			if (this.GetType() == typeof(UpdateErrorData) && Object.GetType() != typeof(UpdateErrorData)) return Object.Equals(this);
			if (!AreEqual(this.problem, _Typed.problem)) return false;
			if (!AreEqual(this.attributeInfo, _Typed.attributeInfo)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.securityParameters);
			_Result ^= _Result << 5 ^ CalcHashCode(this.performer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.aliasDereferenced);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notification);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum UpdateProblem : long
	{
		namingViolation = 1,
		objectClassViolation = 2,
		notAllowedOnNonLeaf = 3,
		notAllowedOnRDN = 4,
		entryAlreadyExists = 5,
		affectsMultipleDSAs = 6,
		objectClassModificationProhibited = 7,
		noSuchSuperior = 8,
		notAncestor = 9,
		parentNotAncestor = 10,
		hierarchyRuleViolation = 11,
		familyRuleViolation = 12,
		insufficientPasswordQuality = 13,
		passwordInHistory = 14,
		noPasswordSlot = 15
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
