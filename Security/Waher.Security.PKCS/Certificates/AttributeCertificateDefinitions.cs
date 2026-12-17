using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.CertificateExtensions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\AttributeCertificateDefinitions.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_oc_pmiUser = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 24);
		public static readonly Asn1.ObjectId id_oc_pmiAA = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 25);
		public static readonly Asn1.ObjectId id_oc_pmiSOA = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 26);
		public static readonly Asn1.ObjectId id_oc_attCertCRLDistributionPts = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 27);
		public static readonly Asn1.ObjectId id_oc_privilegePolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 32);
		public static readonly Asn1.ObjectId id_oc_pmiDelegationPath = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 33);
		public static readonly Asn1.ObjectId id_oc_protectedPrivilegePolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 34);
		public static readonly Asn1.ObjectId id_at_attributeCertificate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 58);
		public static readonly Asn1.ObjectId id_at_attributeCertificateRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 59);
		public static readonly Asn1.ObjectId id_at_aACertificate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 61);
		public static readonly Asn1.ObjectId id_at_attributeDescriptorCertificate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 62);
		public static readonly Asn1.ObjectId id_at_attributeAuthorityRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 63);
		public static readonly Asn1.ObjectId id_at_privPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 71);
		public static readonly Asn1.ObjectId id_at_role = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 72);
		public static readonly Asn1.ObjectId id_at_delegationPath = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 73);
		public static readonly Asn1.ObjectId id_at_protPrivPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 74);
		public static readonly Asn1.ObjectId id_at_xMLPrivilegeInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 75);
		public static readonly Asn1.ObjectId id_at_xmlPrivPolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 76);
		public static readonly Asn1.ObjectId id_at_permission = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 82);
		public static readonly Asn1.ObjectId id_at_eeAttrCertificateRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 102);
		public static readonly Asn1.ObjectId id_ce_authorityAttributeIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 38);
		public static readonly Asn1.ObjectId id_ce_roleSpecCertIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 39);
		public static readonly Asn1.ObjectId id_ce_basicAttConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 41);
		public static readonly Asn1.ObjectId id_ce_delegatedNameConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 42);
		public static readonly Asn1.ObjectId id_ce_timeSpecification = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 43);
		public static readonly Asn1.ObjectId id_ce_attributeDescriptor = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 48);
		public static readonly Asn1.ObjectId id_ce_userNotice = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 49);
		public static readonly Asn1.ObjectId id_ce_sOAIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 50);
		public static readonly Asn1.ObjectId id_ce_acceptableCertPolicies = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 52);
		public static readonly Asn1.ObjectId id_ce_targetingInformation = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 55);
		public static readonly Asn1.ObjectId id_ce_noRevAvail = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 56);
		public static readonly Asn1.ObjectId id_ce_acceptablePrivilegePolicies = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 57);
		public static readonly Asn1.ObjectId id_ce_indirectIssuer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 61);
		public static readonly Asn1.ObjectId id_ce_noAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 62);
		public static readonly Asn1.ObjectId id_ce_issuedOnBehalfOf = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 64);
		public static readonly Asn1.ObjectId id_ce_singleUse = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 65);
		public static readonly Asn1.ObjectId id_ce_groupAC = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 66);
		public static readonly Asn1.ObjectId id_ce_allowedAttributeAssignments = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 67);
		public static readonly Asn1.ObjectId id_ce_attributeMappings = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 68);
		public static readonly Asn1.ObjectId id_ce_holderNameConstraints = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_ce, 69);
		public static readonly Asn1.ObjectId id_mr_attributeCertificateMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 42);
		public static readonly Asn1.ObjectId id_mr_attributeCertificateExactMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 45);
		public static readonly Asn1.ObjectId id_mr_holderIssuerMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 46);
		public static readonly Asn1.ObjectId id_mr_delegationPathMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 61);
		public static readonly Asn1.ObjectId id_mr_extensionPresenceMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 67);
		public static readonly Asn1.ObjectId id_mr_dualStringMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 69);
		public static readonly Asn1.ObjectId id_asx_x509RoleSyntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 13);
		public static readonly Asn1.ObjectId id_asx_x509DualStringSyntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 14);
		public static readonly Asn1.ObjectId id_asx_x509AttributeCertificateSyntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 15);
		public static readonly Asn1.ObjectId id_asx_x509AttCertPath = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 16);
		public static readonly Asn1.ObjectId id_asx_x509PolicySyntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 17);
		public static readonly Asn1.ObjectId id_asx_attCertExactAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 18);
		public static readonly Asn1.ObjectId id_asx_attCertAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 19);
		public static readonly Asn1.Construct.ISet issuerSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet entityNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet issuerNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet extensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet roleAuthoritySize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet visibleStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet utf8StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, 200);
		public static readonly Asn1.Construct.ISet ExtnTypeSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static ATTRIBUTE[] AttributeIDs = new ATTRIBUTE[]
		{
		};
		public static readonly Asn1.Construct.ISet attributeSyntaxSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet descriptionSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet roleCertLocatorSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet pathLenConstraintInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ExtnTypeSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ExtnTypeSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet minimumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet maximumInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet permittedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet excludedSubtreesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet holderNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class AttributeCertificate : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public TBSAttributeCertificate toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static AttributeCertificate Create(Asn1F.AsnReader Reader)
		{
			AttributeCertificate _Result = new AttributeCertificate();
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
			this.toBeSigned = TBSAttributeCertificate.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeCertificate();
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
			if (!(Object is AttributeCertificate _Typed)) return false;
			if (this.GetType() == typeof(AttributeCertificate) && Object.GetType() != typeof(AttributeCertificate)) return Object.Equals(this);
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.58":   // attributeCertificateAttribute
				case "2.5.4.61":   // aACertificate
				case "2.5.4.62":   // attributeDescriptorCertificate
				case "2.5.4.74":   // protPrivPolicy
				case "2.5.40.15":   // x509AttributeCertificate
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

	public partial class TBSAttributeCertificate : Asn1.Construct
	{
		public AttCertVersion version;
		public Holder holder;
		public AttCertIssuer issuer;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signature;
		public System.Numerics.BigInteger serialNumber;
		public AttCertValidityPeriod attrCertValidityPeriod;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] attributes;
		public byte[] issuerUniqueID;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension[] extensions;

		public static TBSAttributeCertificate Create(Asn1F.AsnReader Reader)
		{
			TBSAttributeCertificate _Result = new TBSAttributeCertificate();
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
			this.version = ReadEnumeration<AttCertVersion>(Reader);
			this.holder = Holder.Create(Reader);
			if (!(((!(this.holder.baseCertificateID is null)) || (!(this.holder.entityName is null))) || (!(this.holder.objectDigestInfo is null))))
				throw new Asn1F.AsnContentException("holder out of bounds.");
			this.issuer = AttCertIssuer.Create(Reader);
			if (!(((!(this.issuer.issuerName is null)) || (!(this.issuer.baseCertificateID is null))) || (!(this.issuer.objectDigestInfo is null))))
				throw new Asn1F.AsnContentException("issuer out of bounds.");
			this.signature = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.serialNumber = ReadInteger(Reader);
			this.attrCertValidityPeriod = AttCertValidityPeriod.Create(Reader);
			this.attributes = ReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
			TryReadBitString(Reader, this.issuerUniqueID, out this.issuerUniqueID);
			TryReadSequenceOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension.TryCreate(_Reader1, out _Item1), this.extensions, out this.extensions);
			if (!(this.extensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
					throw new Asn1F.AsnContentException("extensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TBSAttributeCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TBSAttributeCertificate();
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
				if (!(((!(this.holder.baseCertificateID is null)) || (!(this.holder.entityName is null))) || (!(this.holder.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("holder out of bounds.");
				this.holder.Write(Writer);
				if (!(((!(this.issuer.issuerName is null)) || (!(this.issuer.baseCertificateID is null))) || (!(this.issuer.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("issuer out of bounds.");
				this.issuer.Write(Writer);
				this.signature.Write(Writer);
				WriteInteger(Writer, this.serialNumber);
				this.attrCertValidityPeriod.Write(Writer);
				WriteArray(Writer, this.attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
				if (!(this.issuerUniqueID is null))
					WriteBitString(Writer, this.issuerUniqueID);
				if (!(this.extensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
						throw new Asn1F.AsnContentException("extensions out of bounds.");
				}
				if (!(this.extensions is null))
					WriteArray(Writer, this.extensions, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TBSAttributeCertificate _Typed)) return false;
			if (this.GetType() == typeof(TBSAttributeCertificate) && Object.GetType() != typeof(TBSAttributeCertificate)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.holder, _Typed.holder)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.attrCertValidityPeriod, _Typed.attrCertValidityPeriod)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			if (!AreEqual(this.issuerUniqueID, _Typed.issuerUniqueID)) return false;
			if (!AreEqual(this.extensions, _Typed.extensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.holder);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attrCertValidityPeriod);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerUniqueID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensions);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum AttCertVersion : long
	{
		v2 = 1
	}

	public partial class Holder : Asn1.Construct
	{
		public IssuerSerial baseCertificateID;
		public GeneralName[] entityName;
		public ObjectDigestInfo objectDigestInfo;

		public static Holder Create(Asn1F.AsnReader Reader)
		{
			Holder _Result = new Holder();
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
			TryReadConstructImplicit<IssuerSerial>(Reader, 0, this.baseCertificateID, out this.baseCertificateID);
			TryReadArrayImplicit<GeneralName>(Reader, 1, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.entityName, out this.entityName);
			if (!(this.entityName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.entityName, _DefinedValues.entityNameSize)))
					throw new Asn1F.AsnContentException("entityName out of bounds.");
			}
			TryReadConstructImplicit<ObjectDigestInfo>(Reader, 2, this.objectDigestInfo, out this.objectDigestInfo);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Holder _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Holder();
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
				if (!(this.baseCertificateID is null))
					WriteConstructImplicit(Writer, 0, this.baseCertificateID);
				if (!(this.entityName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.entityName, _DefinedValues.entityNameSize)))
						throw new Asn1F.AsnContentException("entityName out of bounds.");
				}
				if (!(this.entityName is null))
					WriteArrayImplicit(Writer, 1, this.entityName, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				if (!(this.objectDigestInfo is null))
					WriteConstructImplicit(Writer, 2, this.objectDigestInfo);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Holder _Typed)) return false;
			if (this.GetType() == typeof(Holder) && Object.GetType() != typeof(Holder)) return Object.Equals(this);
			if (!AreEqual(this.baseCertificateID, _Typed.baseCertificateID)) return false;
			if (!AreEqual(this.entityName, _Typed.entityName)) return false;
			if (!AreEqual(this.objectDigestInfo, _Typed.objectDigestInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseCertificateID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entityName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectDigestInfo);
			return _Result;
		}
	}

	public partial class IssuerSerial : Asn1.Construct
	{
		public GeneralName[] issuer;
		public System.Numerics.BigInteger serial;
		public byte[] issuerUID;

		public static IssuerSerial Create(Asn1F.AsnReader Reader)
		{
			IssuerSerial _Result = new IssuerSerial();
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
			this.issuer = ReadSequenceOf<GeneralName>(Reader, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.issuer, _DefinedValues.issuerSize)))
				throw new Asn1F.AsnContentException("issuer out of bounds.");
			this.serial = ReadInteger(Reader);
			TryReadBitString(Reader, this.issuerUID, out this.issuerUID);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IssuerSerial _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new IssuerSerial();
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
				if (!(Asn1.Construct.CheckSize(this.issuer, _DefinedValues.issuerSize)))
					throw new Asn1F.AsnContentException("issuer out of bounds.");
				WriteArray(Writer, this.issuer, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				WriteInteger(Writer, this.serial);
				if (!(this.issuerUID is null))
					WriteBitString(Writer, this.issuerUID);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IssuerSerial _Typed)) return false;
			if (this.GetType() == typeof(IssuerSerial) && Object.GetType() != typeof(IssuerSerial)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serial, _Typed.serial)) return false;
			if (!AreEqual(this.issuerUID, _Typed.issuerUID)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serial);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerUID);
			return _Result;
		}
	}

	public partial class ObjectDigestInfo : Asn1.Construct
	{
		public enum digestedObjectTypeEnum
		{
			publicKey = 0,
			publicKeyCert = 1,
			otherObjectTypes = 2
		}

		public digestedObjectTypeEnum digestedObjectType;
		public Asn1.ObjectId otherObjectTypeID;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier digestAlgorithm;
		public byte[] objectDigest;

		public static ObjectDigestInfo Create(Asn1F.AsnReader Reader)
		{
			ObjectDigestInfo _Result = new ObjectDigestInfo();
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
			this.digestedObjectType = ReadEnumeration<digestedObjectTypeEnum>(Reader);
			TryReadObjectId(Reader, this.otherObjectTypeID, out this.otherObjectTypeID);
			this.digestAlgorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.objectDigest = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ObjectDigestInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ObjectDigestInfo();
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
				WriteEnumeration(Writer, this.digestedObjectType);
				if (!(this.otherObjectTypeID is null))
					WriteObjectId(Writer, this.otherObjectTypeID);
				this.digestAlgorithm.Write(Writer);
				WriteBitString(Writer, this.objectDigest);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ObjectDigestInfo _Typed)) return false;
			if (this.GetType() == typeof(ObjectDigestInfo) && Object.GetType() != typeof(ObjectDigestInfo)) return Object.Equals(this);
			if (!AreEqual(this.digestedObjectType, _Typed.digestedObjectType)) return false;
			if (!AreEqual(this.otherObjectTypeID, _Typed.otherObjectTypeID)) return false;
			if (!AreEqual(this.digestAlgorithm, _Typed.digestAlgorithm)) return false;
			if (!AreEqual(this.objectDigest, _Typed.objectDigest)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestedObjectType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.otherObjectTypeID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.digestAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectDigest);
			return _Result;
		}
	}

	public partial class AttCertIssuer : Asn1.Construct
	{
		public GeneralName[] issuerName;
		public IssuerSerial baseCertificateID;
		public ObjectDigestInfo objectDigestInfo;

		public static AttCertIssuer Create(Asn1F.AsnReader Reader)
		{
			AttCertIssuer _Result = new AttCertIssuer();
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
			TryReadSequenceOf<GeneralName>(Reader, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.issuerName, out this.issuerName);
			if (!(this.issuerName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.issuerName, _DefinedValues.issuerNameSize)))
					throw new Asn1F.AsnContentException("issuerName out of bounds.");
			}
			TryReadConstructImplicit<IssuerSerial>(Reader, 0, this.baseCertificateID, out this.baseCertificateID);
			TryReadConstructImplicit<ObjectDigestInfo>(Reader, 1, this.objectDigestInfo, out this.objectDigestInfo);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttCertIssuer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(new Asn1F.Asn1Tag(Asn1F.TagClass.ContextSpecific, 0)))
			{
				_Result = null;
				return false;
			}

			_Result = new AttCertIssuer();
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
				if (!(this.issuerName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.issuerName, _DefinedValues.issuerNameSize)))
						throw new Asn1F.AsnContentException("issuerName out of bounds.");
				}
				if (!(this.issuerName is null))
					WriteArray(Writer, this.issuerName, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				if (!(this.baseCertificateID is null))
					WriteConstructImplicit(Writer, 0, this.baseCertificateID);
				if (!(this.objectDigestInfo is null))
					WriteConstructImplicit(Writer, 1, this.objectDigestInfo);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttCertIssuer _Typed)) return false;
			if (this.GetType() == typeof(AttCertIssuer) && Object.GetType() != typeof(AttCertIssuer)) return Object.Equals(this);
			if (!AreEqual(this.issuerName, _Typed.issuerName)) return false;
			if (!AreEqual(this.baseCertificateID, _Typed.baseCertificateID)) return false;
			if (!AreEqual(this.objectDigestInfo, _Typed.objectDigestInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.baseCertificateID);
			_Result ^= _Result << 5 ^ CalcHashCode(this.objectDigestInfo);
			return _Result;
		}
	}

	public partial class AttCertValidityPeriod : Asn1.Construct
	{
		public System.DateTimeOffset notBeforeTime;
		public System.DateTimeOffset notAfterTime;

		public static AttCertValidityPeriod Create(Asn1F.AsnReader Reader)
		{
			AttCertValidityPeriod _Result = new AttCertValidityPeriod();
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
			this.notBeforeTime = ReadGeneralizedTime(Reader);
			this.notAfterTime = ReadGeneralizedTime(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttCertValidityPeriod _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttCertValidityPeriod();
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
				WriteGeneralizedTime(Writer, this.notBeforeTime);
				WriteGeneralizedTime(Writer, this.notAfterTime);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttCertValidityPeriod _Typed)) return false;
			if (this.GetType() == typeof(AttCertValidityPeriod) && Object.GetType() != typeof(AttCertValidityPeriod)) return Object.Equals(this);
			if (!AreEqual(this.notBeforeTime, _Typed.notBeforeTime)) return false;
			if (!AreEqual(this.notAfterTime, _Typed.notAfterTime)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.notBeforeTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notAfterTime);
			return _Result;
		}
	}

	public partial class AttributeCertificationPath : Asn1.Construct
	{
		public AttributeCertificate attributeCertificate;
		public ACPathData[] acPath;

		public static AttributeCertificationPath Create(Asn1F.AsnReader Reader)
		{
			AttributeCertificationPath _Result = new AttributeCertificationPath();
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
			this.attributeCertificate = AttributeCertificate.Create(Reader);
			TryReadSequenceOf<ACPathData>(Reader, (Asn1F.AsnReader _Reader1, out ACPathData _Item1) => ACPathData.TryCreate(_Reader1, out _Item1), this.acPath, out this.acPath);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeCertificationPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeCertificationPath();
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
				this.attributeCertificate.Write(Writer);
				if (!(this.acPath is null))
					WriteArray(Writer, this.acPath, (Asn1F.AsnWriter _Writer1, ACPathData _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeCertificationPath _Typed)) return false;
			if (this.GetType() == typeof(AttributeCertificationPath) && Object.GetType() != typeof(AttributeCertificationPath)) return Object.Equals(this);
			if (!AreEqual(this.attributeCertificate, _Typed.attributeCertificate)) return false;
			if (!AreEqual(this.acPath, _Typed.acPath)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.acPath);
			return _Result;
		}
	}

	public partial class ACPathData : Asn1.Construct
	{
		public Certificate certificate;
		public AttributeCertificate attributeCertificate;

		public static ACPathData Create(Asn1F.AsnReader Reader)
		{
			ACPathData _Result = new ACPathData();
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
			TryReadConstructImplicit<Certificate>(Reader, 0, this.certificate, out this.certificate);
			TryReadConstructImplicit<AttributeCertificate>(Reader, 1, this.attributeCertificate, out this.attributeCertificate);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ACPathData _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ACPathData();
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
				if (!(this.certificate is null))
					WriteConstructImplicit(Writer, 0, this.certificate);
				if (!(this.attributeCertificate is null))
					WriteConstructImplicit(Writer, 1, this.attributeCertificate);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ACPathData _Typed)) return false;
			if (this.GetType() == typeof(ACPathData) && Object.GetType() != typeof(ACPathData)) return Object.Equals(this);
			if (!AreEqual(this.certificate, _Typed.certificate)) return false;
			if (!AreEqual(this.attributeCertificate, _Typed.attributeCertificate)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeCertificate);
			return _Result;
		}
	}

	public partial class role : ATTRIBUTE
	{
		public role()
		{
			this.Type = new RoleSyntax();
			this.ldapSyntax = new ldapRoleSyntax().id;
			this.ldapName = new string[] { "role" };
			this.ldapDesc = "LDAP role";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_role;
		}

		public new static role Create(Asn1F.AsnReader Reader)
		{
			role _Result = new role();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out role _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new role();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RoleSyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public GeneralName[] roleAuthority;
		public GeneralName roleName;

		public static RoleSyntax Create(Asn1F.AsnReader Reader)
		{
			RoleSyntax _Result = new RoleSyntax();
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
			TryReadArrayImplicit<GeneralName>(Reader, 0, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.roleAuthority, out this.roleAuthority);
			if (!(this.roleAuthority is null))
			{
				if (!(Asn1.Construct.CheckSize(this.roleAuthority, _DefinedValues.roleAuthoritySize)))
					throw new Asn1F.AsnContentException("roleAuthority out of bounds.");
			}
			this.roleName = ReadConstructExplicit<GeneralName>(Reader, 1);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RoleSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RoleSyntax();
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
				if (!(this.roleAuthority is null))
				{
					if (!(Asn1.Construct.CheckSize(this.roleAuthority, _DefinedValues.roleAuthoritySize)))
						throw new Asn1F.AsnContentException("roleAuthority out of bounds.");
				}
				if (!(this.roleAuthority is null))
					WriteArrayImplicit(Writer, 0, this.roleAuthority, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				WriteConstructExplicit(Writer, 1, this.roleName);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RoleSyntax _Typed)) return false;
			if (this.GetType() == typeof(RoleSyntax) && Object.GetType() != typeof(RoleSyntax)) return Object.Equals(this);
			if (!AreEqual(this.roleAuthority, _Typed.roleAuthority)) return false;
			if (!AreEqual(this.roleName, _Typed.roleName)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleAuthority);
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleName);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.72":   // role
				case "2.5.40.13":   // ldapRoleSyntax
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

	public partial class xmlPrivilegeInfo : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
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
					case "2.5.4.75":   // xmlPrivilegeInfo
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

		public xmlPrivilegeInfo()
		{
			this.Type = default(string);
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "xmlPrivInfo" };
			this.ldapDesc = "XML Privilege Info";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_xMLPrivilegeInfo;
		}

		public new static xmlPrivilegeInfo Create(Asn1F.AsnReader Reader)
		{
			xmlPrivilegeInfo _Result = new xmlPrivilegeInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out xmlPrivilegeInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new xmlPrivilegeInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class permission : ATTRIBUTE
	{
		public permission()
		{
			this.Type = new DualStringSyntax();
			this.equality_match = new dualStringMatch();
			this.ldapSyntax = new ldapDualStringSyntax().id;
			this.ldapName = new string[] { "permission" };
			this.ldapDesc = "LDAP permission";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_permission;
		}

		public new static permission Create(Asn1F.AsnReader Reader)
		{
			permission _Result = new permission();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out permission _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new permission();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DualStringSyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public UnboundedDirectoryString operation;
		public UnboundedDirectoryString @object;

		public static DualStringSyntax Create(Asn1F.AsnReader Reader)
		{
			DualStringSyntax _Result = new DualStringSyntax();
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
			this.operation = ReadConstructExplicit<UnboundedDirectoryString>(Reader, 0);
			this.@object = ReadConstructExplicit<UnboundedDirectoryString>(Reader, 1);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DualStringSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DualStringSyntax();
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
				WriteConstructExplicit(Writer, 0, this.operation);
				WriteConstructExplicit(Writer, 1, this.@object);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DualStringSyntax _Typed)) return false;
			if (this.GetType() == typeof(DualStringSyntax) && Object.GetType() != typeof(DualStringSyntax)) return Object.Equals(this);
			if (!AreEqual(this.operation, _Typed.operation)) return false;
			if (!AreEqual(this.@object, _Typed.@object)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.operation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.@object);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.82":   // permission
				case "2.5.13.69":   // dualStringMatch
				case "2.5.40.14":   // ldapDualStringSyntax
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

	public partial class dualStringMatch : MATCHING_RULE
	{
		public dualStringMatch()
		{
			this.AssertionType = new DualStringSyntax();
			this.ldapSyntax = new ldapDualStringSyntax().id;
			this.ldapName = new string[] { "permission" };
			this.ldapDesc = "LDAP permission match";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_mr_dualStringMatch;
		}

		public new static dualStringMatch Create(Asn1F.AsnReader Reader)
		{
			dualStringMatch _Result = new dualStringMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dualStringMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dualStringMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class timeSpecification : EXTENSION
	{
		public timeSpecification()
		{
			this.ExtnType = new TimeSpecification();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_timeSpecification;
		}

		public new static timeSpecification Create(Asn1F.AsnReader Reader)
		{
			timeSpecification _Result = new timeSpecification();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out timeSpecification _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new timeSpecification();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class targetingInformation : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public Target[][] Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadSequenceOf<Target[]>(Reader, (Asn1F.AsnReader _Reader1, out Target[] _Item1) => TryReadSequenceOf<Target>(_Reader1, (Asn1F.AsnReader _Reader2, out Target _Item2) => Target.TryCreate(_Reader2, out _Item2), default, out _Item1));
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Target[] _Item1) => WriteArray(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Target _Item2) => _Item2.Write(_Writer2)));
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue _Typed)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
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
					case "2.5.29.55":   // targetingInformation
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

		public targetingInformation()
		{
			this.ExtnType = default(Target[][]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_targetingInformation;
		}

		public new static targetingInformation Create(Asn1F.AsnReader Reader)
		{
			targetingInformation _Result = new targetingInformation();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out targetingInformation _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new targetingInformation();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class Target : Asn1.Construct
	{
		public enum _Options
		{
			targetName,
			targetGroup,
			targetCert
		}

		public _Options _choice;
		public GeneralName targetName;
		public GeneralName targetGroup;
		public TargetCert targetCert;

		public static Target Create(Asn1F.AsnReader Reader)
		{
			Target _Result = new Target();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.targetName = ReadConstructExplicit<GeneralName>(Reader, 0);
					this._choice = _Options.targetName;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.targetGroup = ReadConstructExplicit<GeneralName>(Reader, 1);
					this._choice = _Options.targetGroup;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.targetCert = ReadConstructImplicit<TargetCert>(Reader, 2);
					this._choice = _Options.targetCert;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Target _Result)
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

			_Result = new Target();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.targetName:
					if (!(this.targetName is null))
						WriteConstructExplicit(Writer, 0, this.targetName);
					break;

				case _Options.targetGroup:
					if (!(this.targetGroup is null))
						WriteConstructExplicit(Writer, 1, this.targetGroup);
					break;

				case _Options.targetCert:
					if (!(this.targetCert is null))
						WriteConstructImplicit(Writer, 2, this.targetCert);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Target _Typed)) return false;
			if (this.GetType() == typeof(Target) && Object.GetType() != typeof(Target)) return Object.Equals(this);
			if (!AreEqual(this.targetName, _Typed.targetName)) return false;
			if (!AreEqual(this.targetGroup, _Typed.targetGroup)) return false;
			if (!AreEqual(this.targetCert, _Typed.targetCert)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetGroup);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetCert);
			return _Result;
		}
	}

	public partial class TargetCert : Asn1.Construct
	{
		public IssuerSerial targetCertificate;
		public GeneralName targetName;
		public ObjectDigestInfo certDigestInfo;

		public static TargetCert Create(Asn1F.AsnReader Reader)
		{
			TargetCert _Result = new TargetCert();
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
			this.targetCertificate = IssuerSerial.Create(Reader);
			GeneralName.TryCreate(Reader, out this.targetName);
			ObjectDigestInfo.TryCreate(Reader, out this.certDigestInfo);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TargetCert _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TargetCert();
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
				this.targetCertificate.Write(Writer);
				if (!(this.targetName is null))
					this.targetName.Write(Writer);
				if (!(this.certDigestInfo is null))
					this.certDigestInfo.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TargetCert _Typed)) return false;
			if (this.GetType() == typeof(TargetCert) && Object.GetType() != typeof(TargetCert)) return Object.Equals(this);
			if (!AreEqual(this.targetCertificate, _Typed.targetCertificate)) return false;
			if (!AreEqual(this.targetName, _Typed.targetName)) return false;
			if (!AreEqual(this.certDigestInfo, _Typed.certDigestInfo)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.targetName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certDigestInfo);
			return _Result;
		}
	}

	public partial class userNotice : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice[] Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice _Item1) => Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice.TryCreate(_Reader1, out _Item1));
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice _Item1) => _Item1.Write(_Writer1));
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue _Typed)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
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
					case "2.5.29.49":   // userNotice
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

		public userNotice()
		{
			this.ExtnType = default(Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_userNotice;
		}

		public new static userNotice Create(Asn1F.AsnReader Reader)
		{
			userNotice _Result = new userNotice();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userNotice _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userNotice();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UserNotice : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference noticeRef;
		public Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText explicitText;

		public static Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice _Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice();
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
			Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference.TryCreate(Reader, out this.noticeRef);
			Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText.TryCreate(Reader, out this.explicitText);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.UserNotice();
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
				if (!(this.noticeRef is null))
					this.noticeRef.Write(Writer);
				if (!(this.explicitText is null))
					this.explicitText.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UserNotice _Typed)) return false;
			if (this.GetType() == typeof(UserNotice) && Object.GetType() != typeof(UserNotice)) return Object.Equals(this);
			if (!AreEqual(this.noticeRef, _Typed.noticeRef)) return false;
			if (!AreEqual(this.explicitText, _Typed.explicitText)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.noticeRef);
			_Result ^= _Result << 5 ^ CalcHashCode(this.explicitText);
			return _Result;
		}
	}

	public partial class NoticeReference : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText organization;
		public System.Numerics.BigInteger[] noticeNumbers;

		public static Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference _Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference();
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
			this.organization = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText.Create(Reader);
			this.noticeNumbers = ReadSequenceOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.NoticeReference();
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
				this.organization.Write(Writer);
				WriteArray(Writer, this.noticeNumbers, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NoticeReference _Typed)) return false;
			if (this.GetType() == typeof(NoticeReference) && Object.GetType() != typeof(NoticeReference)) return Object.Equals(this);
			if (!AreEqual(this.organization, _Typed.organization)) return false;
			if (!AreEqual(this.noticeNumbers, _Typed.noticeNumbers)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.organization);
			_Result ^= _Result << 5 ^ CalcHashCode(this.noticeNumbers);
			return _Result;
		}
	}

	public partial class DisplayText : Asn1.Construct
	{
		public enum _Options
		{
			visibleString,
			bmpString,
			utf8String
		}

		public _Options _choice;
		public string visibleString;
		public string bmpString;
		public string utf8String;

		public static Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText _Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 26: // ISO646String
				case 58: // ISO646String, constructed
					this.visibleString = ReadString(Reader, Asn1F.UniversalTagNumber.ISO646String);
					if (!(Asn1.Construct.CheckSize(this.visibleString, _DefinedValues.visibleStringSize)))
						throw new Asn1F.AsnContentException("visibleString out of bounds.");
					this._choice = _Options.visibleString;
					break;

				case 30: // BMPString
				case 62: // BMPString, constructed
					this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					this._choice = _Options.bmpString;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.utf8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					this._choice = _Options.utf8String;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 26:
				case 30:
				case 44:
				case 58:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.DisplayText();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.visibleString:
					if (!(Asn1.Construct.CheckSize(this.visibleString, _DefinedValues.visibleStringSize)))
						throw new Asn1F.AsnContentException("visibleString out of bounds.");
					if (!(this.visibleString is null))
						WriteString(Writer, this.visibleString, Asn1F.UniversalTagNumber.ISO646String);
					break;

				case _Options.bmpString:
					if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize)))
						throw new Asn1F.AsnContentException("bmpString out of bounds.");
					if (!(this.bmpString is null))
						WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
					break;

				case _Options.utf8String:
					if (!(Asn1.Construct.CheckSize(this.utf8String, _DefinedValues.utf8StringSize)))
						throw new Asn1F.AsnContentException("utf8String out of bounds.");
					if (!(this.utf8String is null))
						WriteString(Writer, this.utf8String, Asn1F.UniversalTagNumber.UTF8String);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DisplayText _Typed)) return false;
			if (this.GetType() == typeof(DisplayText) && Object.GetType() != typeof(DisplayText)) return Object.Equals(this);
			if (!AreEqual(this.visibleString, _Typed.visibleString)) return false;
			if (!AreEqual(this.bmpString, _Typed.bmpString)) return false;
			if (!AreEqual(this.utf8String, _Typed.utf8String)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.visibleString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bmpString);
			_Result ^= _Result << 5 ^ CalcHashCode(this.utf8String);
			return _Result;
		}
	}

	public partial class acceptablePrivilegePolicies : EXTENSION
	{
		public acceptablePrivilegePolicies()
		{
			this.ExtnType = default(Asn1.ObjectId[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_acceptablePrivilegePolicies;
		}

		public new static acceptablePrivilegePolicies Create(Asn1F.AsnReader Reader)
		{
			acceptablePrivilegePolicies _Result = new acceptablePrivilegePolicies();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out acceptablePrivilegePolicies _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new acceptablePrivilegePolicies();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AcceptablePrivilegePoliciesSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Asn1.ObjectId[] Value;

		public static AcceptablePrivilegePoliciesSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			AcceptablePrivilegePoliciesSyntaxValue _Result = new AcceptablePrivilegePoliciesSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AcceptablePrivilegePoliciesSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(AcceptablePrivilegePoliciesSyntaxValue) && Object.GetType() != typeof(AcceptablePrivilegePoliciesSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.57":   // acceptablePrivilegePolicies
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

	public partial class singleUse : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public object Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.29.65":   // singleUse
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

		public singleUse()
		{
			this.ExtnType = default(object);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_singleUse;
		}

		public new static singleUse Create(Asn1F.AsnReader Reader)
		{
			singleUse _Result = new singleUse();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out singleUse _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new singleUse();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class groupAC : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public object Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.29.66":   // groupAC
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

		public groupAC()
		{
			this.ExtnType = default(object);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_groupAC;
		}

		public new static groupAC Create(Asn1F.AsnReader Reader)
		{
			groupAC _Result = new groupAC();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out groupAC _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new groupAC();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class noRevAvail : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public object Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.29.56":   // noRevAvail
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

		public noRevAvail()
		{
			this.ExtnType = default(object);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_noRevAvail;
		}

		public new static noRevAvail Create(Asn1F.AsnReader Reader)
		{
			noRevAvail _Result = new noRevAvail();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out noRevAvail _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new noRevAvail();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class sOAIdentifier : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public object Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.29.50":   // sOAIdentifier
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

		public sOAIdentifier()
		{
			this.ExtnType = default(object);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_sOAIdentifier;
		}

		public new static sOAIdentifier Create(Asn1F.AsnReader Reader)
		{
			sOAIdentifier _Result = new sOAIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sOAIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sOAIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeDescriptor : EXTENSION
	{
		public attributeDescriptor()
		{
			this.ExtnType = new AttributeDescriptorSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_attributeDescriptor;
		}

		public new static attributeDescriptor Create(Asn1F.AsnReader Reader)
		{
			attributeDescriptor _Result = new attributeDescriptor();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeDescriptor _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeDescriptor();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeDescriptorSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Asn1.ObjectId identifier;
		public byte[] attributeSyntax;
		public string name;
		public string description;
		public PrivilegePolicyIdentifier dominationRule;

		public static AttributeDescriptorSyntax Create(Asn1F.AsnReader Reader)
		{
			AttributeDescriptorSyntax _Result = new AttributeDescriptorSyntax();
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
			this.attributeSyntax = ReadOctetString(Reader);
			if (!(Asn1.Construct.CheckSize(this.attributeSyntax, _DefinedValues.attributeSyntaxSize)))
				throw new Asn1F.AsnContentException("attributeSyntax out of bounds.");
			TryReadStringImplicit(Reader, 0, Asn1F.UniversalTagNumber.UTF8String, this.name, out this.name);
			if (!(this.name is null))
			{
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
					throw new Asn1F.AsnContentException("name out of bounds.");
			}
			TryReadStringImplicit(Reader, 1, Asn1F.UniversalTagNumber.UTF8String, this.description, out this.description);
			if (!(this.description is null))
			{
				if (!(Asn1.Construct.CheckSize(this.description, _DefinedValues.descriptionSize)))
					throw new Asn1F.AsnContentException("description out of bounds.");
			}
			this.dominationRule = PrivilegePolicyIdentifier.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeDescriptorSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeDescriptorSyntax();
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
				if (!(Asn1.Construct.CheckSize(this.attributeSyntax, _DefinedValues.attributeSyntaxSize)))
					throw new Asn1F.AsnContentException("attributeSyntax out of bounds.");
				WriteOctetString(Writer, this.attributeSyntax);
				if (!(this.name is null))
				{
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
						throw new Asn1F.AsnContentException("name out of bounds.");
				}
				if (!(this.name is null))
					WriteStringImplicit(Writer, 0, this.name, Asn1F.UniversalTagNumber.UTF8String);
				if (!(this.description is null))
				{
					if (!(Asn1.Construct.CheckSize(this.description, _DefinedValues.descriptionSize)))
						throw new Asn1F.AsnContentException("description out of bounds.");
				}
				if (!(this.description is null))
					WriteStringImplicit(Writer, 1, this.description, Asn1F.UniversalTagNumber.UTF8String);
				this.dominationRule.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeDescriptorSyntax _Typed)) return false;
			if (this.GetType() == typeof(AttributeDescriptorSyntax) && Object.GetType() != typeof(AttributeDescriptorSyntax)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.attributeSyntax, _Typed.attributeSyntax)) return false;
			if (!AreEqual(this.name, _Typed.name)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			if (!AreEqual(this.dominationRule, _Typed.dominationRule)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributeSyntax);
			_Result ^= _Result << 5 ^ CalcHashCode(this.name);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dominationRule);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.48":   // attributeDescriptor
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

	public partial class PrivilegePolicyIdentifier : Asn1.Construct
	{
		public Asn1.ObjectId privilegePolicy;
		public InfoSyntax privPolSyntax;

		public static PrivilegePolicyIdentifier Create(Asn1F.AsnReader Reader)
		{
			PrivilegePolicyIdentifier _Result = new PrivilegePolicyIdentifier();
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
			this.privilegePolicy = ReadObjectId(Reader);
			this.privPolSyntax = InfoSyntax.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PrivilegePolicyIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PrivilegePolicyIdentifier();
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
				WriteObjectId(Writer, this.privilegePolicy);
				this.privPolSyntax.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PrivilegePolicyIdentifier _Typed)) return false;
			if (this.GetType() == typeof(PrivilegePolicyIdentifier) && Object.GetType() != typeof(PrivilegePolicyIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.privilegePolicy, _Typed.privilegePolicy)) return false;
			if (!AreEqual(this.privPolSyntax, _Typed.privPolSyntax)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.privilegePolicy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.privPolSyntax);
			return _Result;
		}
	}

	public partial class roleSpecCertIdentifier : EXTENSION
	{
		public roleSpecCertIdentifier()
		{
			this.ExtnType = default(RoleSpecCertIdentifier[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_roleSpecCertIdentifier;
		}

		public new static roleSpecCertIdentifier Create(Asn1F.AsnReader Reader)
		{
			roleSpecCertIdentifier _Result = new roleSpecCertIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out roleSpecCertIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new roleSpecCertIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RoleSpecCertIdentifierSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public RoleSpecCertIdentifier[] Value;

		public static RoleSpecCertIdentifierSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			RoleSpecCertIdentifierSyntaxValue _Result = new RoleSpecCertIdentifierSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<RoleSpecCertIdentifier>(Reader, (Asn1F.AsnReader _Reader1, out RoleSpecCertIdentifier _Item1) => RoleSpecCertIdentifier.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, RoleSpecCertIdentifier _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RoleSpecCertIdentifierSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(RoleSpecCertIdentifierSyntaxValue) && Object.GetType() != typeof(RoleSpecCertIdentifierSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.39":   // roleSpecCertIdentifier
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

	public partial class RoleSpecCertIdentifier : Asn1.Construct
	{
		public GeneralName roleName;
		public GeneralName roleCertIssuer;
		public System.Numerics.BigInteger? roleCertSerialNumber;
		public GeneralName[] roleCertLocator;

		public static RoleSpecCertIdentifier Create(Asn1F.AsnReader Reader)
		{
			RoleSpecCertIdentifier _Result = new RoleSpecCertIdentifier();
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
			this.roleName = ReadConstructExplicit<GeneralName>(Reader, 0);
			this.roleCertIssuer = ReadConstructExplicit<GeneralName>(Reader, 1);
			TryReadIntegerImplicit(Reader, 2, this.roleCertSerialNumber, out this.roleCertSerialNumber);
			TryReadArrayImplicit<GeneralName>(Reader, 3, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.roleCertLocator, out this.roleCertLocator);
			if (!(this.roleCertLocator is null))
			{
				if (!(Asn1.Construct.CheckSize(this.roleCertLocator, _DefinedValues.roleCertLocatorSize)))
					throw new Asn1F.AsnContentException("roleCertLocator out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out RoleSpecCertIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new RoleSpecCertIdentifier();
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
				WriteConstructExplicit(Writer, 0, this.roleName);
				WriteConstructExplicit(Writer, 1, this.roleCertIssuer);
				if (this.roleCertSerialNumber.HasValue)
					WriteIntegerImplicit(Writer, 2, this.roleCertSerialNumber.Value);
				if (!(this.roleCertLocator is null))
				{
					if (!(Asn1.Construct.CheckSize(this.roleCertLocator, _DefinedValues.roleCertLocatorSize)))
						throw new Asn1F.AsnContentException("roleCertLocator out of bounds.");
				}
				if (!(this.roleCertLocator is null))
					WriteArrayImplicit(Writer, 3, this.roleCertLocator, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is RoleSpecCertIdentifier _Typed)) return false;
			if (this.GetType() == typeof(RoleSpecCertIdentifier) && Object.GetType() != typeof(RoleSpecCertIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.roleName, _Typed.roleName)) return false;
			if (!AreEqual(this.roleCertIssuer, _Typed.roleCertIssuer)) return false;
			if (!AreEqual(this.roleCertSerialNumber, _Typed.roleCertSerialNumber)) return false;
			if (!AreEqual(this.roleCertLocator, _Typed.roleCertLocator)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleCertIssuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleCertSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.roleCertLocator);
			return _Result;
		}
	}

	public partial class basicAttConstraints : EXTENSION
	{
		public basicAttConstraints()
		{
			this.ExtnType = new BasicAttConstraintsSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_basicAttConstraints;
		}

		public new static basicAttConstraints Create(Asn1F.AsnReader Reader)
		{
			basicAttConstraints _Result = new basicAttConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out basicAttConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new basicAttConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class BasicAttConstraintsSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public bool? authority = false;
		public System.Numerics.BigInteger? pathLenConstraint;

		public static BasicAttConstraintsSyntax Create(Asn1F.AsnReader Reader)
		{
			BasicAttConstraintsSyntax _Result = new BasicAttConstraintsSyntax();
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
			TryReadBoolean(Reader, this.authority, out this.authority);
			TryReadInteger(Reader, this.pathLenConstraint, out this.pathLenConstraint);
			if (!(this.pathLenConstraint is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.pathLenConstraint, _DefinedValues.pathLenConstraintInSet)))
					throw new Asn1F.AsnContentException("pathLenConstraint out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out BasicAttConstraintsSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new BasicAttConstraintsSyntax();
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
				if (this.authority.HasValue && !this.authority.Value.Equals(false))
					WriteBoolean(Writer, this.authority.Value);
				if (!(this.pathLenConstraint is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.pathLenConstraint, _DefinedValues.pathLenConstraintInSet)))
						throw new Asn1F.AsnContentException("pathLenConstraint out of bounds.");
				}
				if (this.pathLenConstraint.HasValue)
					WriteInteger(Writer, this.pathLenConstraint.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is BasicAttConstraintsSyntax _Typed)) return false;
			if (this.GetType() == typeof(BasicAttConstraintsSyntax) && Object.GetType() != typeof(BasicAttConstraintsSyntax)) return Object.Equals(this);
			if (!AreEqual(this.authority, _Typed.authority)) return false;
			if (!AreEqual(this.pathLenConstraint, _Typed.pathLenConstraint)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.authority);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pathLenConstraint);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.41":   // basicAttConstraints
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

	public partial class delegatedNameConstraints : EXTENSION
	{
		public delegatedNameConstraints()
		{
			this.ExtnType = new NameConstraintsSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_delegatedNameConstraints;
		}

		public new static delegatedNameConstraints Create(Asn1F.AsnReader Reader)
		{
			delegatedNameConstraints _Result = new delegatedNameConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out delegatedNameConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new delegatedNameConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class acceptableCertPolicies : EXTENSION
	{
		public acceptableCertPolicies()
		{
			this.ExtnType = default(Asn1.ObjectId[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_acceptableCertPolicies;
		}

		public new static acceptableCertPolicies Create(Asn1F.AsnReader Reader)
		{
			acceptableCertPolicies _Result = new acceptableCertPolicies();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out acceptableCertPolicies _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new acceptableCertPolicies();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AcceptableCertPoliciesSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Asn1.ObjectId[] Value;

		public static AcceptableCertPoliciesSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			AcceptableCertPoliciesSyntaxValue _Result = new AcceptableCertPoliciesSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Asn1.ObjectId>(Reader, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AcceptableCertPoliciesSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(AcceptableCertPoliciesSyntaxValue) && Object.GetType() != typeof(AcceptableCertPoliciesSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.52":   // acceptableCertPolicies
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

	public partial class authorityAttributeIdentifier : EXTENSION
	{
		public authorityAttributeIdentifier()
		{
			this.ExtnType = default(IssuerSerial[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_authorityAttributeIdentifier;
		}

		public new static authorityAttributeIdentifier Create(Asn1F.AsnReader Reader)
		{
			authorityAttributeIdentifier _Result = new authorityAttributeIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out authorityAttributeIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new authorityAttributeIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AuthorityAttributeIdentifierSyntaxValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public IssuerSerial[] Value;

		public static AuthorityAttributeIdentifierSyntaxValue Create(Asn1F.AsnReader Reader)
		{
			AuthorityAttributeIdentifierSyntaxValue _Result = new AuthorityAttributeIdentifierSyntaxValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<IssuerSerial>(Reader, (Asn1F.AsnReader _Reader1, out IssuerSerial _Item1) => IssuerSerial.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, IssuerSerial _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AuthorityAttributeIdentifierSyntaxValue _Typed)) return false;
			if (this.GetType() == typeof(AuthorityAttributeIdentifierSyntaxValue) && Object.GetType() != typeof(AuthorityAttributeIdentifierSyntaxValue)) return Object.Equals(this);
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
				case "2.5.29.38":   // authorityAttributeIdentifier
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

	public partial class indirectIssuer : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public object Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.29.61":   // indirectIssuer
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

		public indirectIssuer()
		{
			this.ExtnType = default(object);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_indirectIssuer;
		}

		public new static indirectIssuer Create(Asn1F.AsnReader Reader)
		{
			indirectIssuer _Result = new indirectIssuer();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out indirectIssuer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new indirectIssuer();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class issuedOnBehalfOf : EXTENSION
	{
		public issuedOnBehalfOf()
		{
			this.ExtnType = new GeneralName();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_issuedOnBehalfOf;
		}

		public new static issuedOnBehalfOf Create(Asn1F.AsnReader Reader)
		{
			issuedOnBehalfOf _Result = new issuedOnBehalfOf();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out issuedOnBehalfOf _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new issuedOnBehalfOf();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class noAssertion : EXTENSION
	{
		public partial class ExtnTypeValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
		{
			public object Value;

			public static ExtnTypeValue Create(Asn1F.AsnReader Reader)
			{
				ExtnTypeValue _Result = new ExtnTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadNull(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteNull(Writer);
			}

			public override bool Equals(object Object)
			{
				if (!(Object is ExtnTypeValue)) return false;
				if (this.GetType() == typeof(ExtnTypeValue) && Object.GetType() != typeof(ExtnTypeValue)) return Object.Equals(this);
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.29.62":   // noAssertion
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

		public noAssertion()
		{
			this.ExtnType = default(object);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_noAssertion;
		}

		public new static noAssertion Create(Asn1F.AsnReader Reader)
		{
			noAssertion _Result = new noAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out noAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new noAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class allowedAttributeAssignments : EXTENSION
	{
		public allowedAttributeAssignments()
		{
			this.ExtnType = default(AllowedAttributeAssignmentsSeq[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_allowedAttributeAssignments;
		}

		public new static allowedAttributeAssignments Create(Asn1F.AsnReader Reader)
		{
			allowedAttributeAssignments _Result = new allowedAttributeAssignments();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out allowedAttributeAssignments _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new allowedAttributeAssignments();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AllowedAttributeAssignmentsSeq : Asn1.Construct
	{
		public partial class attributesChoice : Asn1.Construct
		{
			public enum _Options
			{
				attributeType,
				attributeTypeandValues
			}

			public _Options _choice;
			public Asn1.ObjectId attributeType;
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute attributeTypeandValues;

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
					case 128: // CONTEXT SPECIFIC [0]
						this.attributeType = ReadObjectIdImplicit(Reader, 0);
						this._choice = _Options.attributeType;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.attributeTypeandValues = ReadConstructImplicit<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, 1);
						this._choice = _Options.attributeTypeandValues;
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
					case 128:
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
					case _Options.attributeType:
						if (!(this.attributeType is null))
							WriteObjectIdImplicit(Writer, 0, this.attributeType);
						break;

					case _Options.attributeTypeandValues:
						if (!(this.attributeTypeandValues is null))
							WriteConstructImplicit(Writer, 1, this.attributeTypeandValues);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is attributesChoice _Typed)) return false;
				if (this.GetType() == typeof(attributesChoice) && Object.GetType() != typeof(attributesChoice)) return Object.Equals(this);
				if (!AreEqual(this.attributeType, _Typed.attributeType)) return false;
				if (!AreEqual(this.attributeTypeandValues, _Typed.attributeTypeandValues)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.attributeType);
				_Result ^= _Result << 5 ^ CalcHashCode(this.attributeTypeandValues);
				return _Result;
			}
		}

		public attributesChoice[] attributes;
		public GeneralName holderDomain;

		public static AllowedAttributeAssignmentsSeq Create(Asn1F.AsnReader Reader)
		{
			AllowedAttributeAssignmentsSeq _Result = new AllowedAttributeAssignmentsSeq();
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
			this.attributes = ReadArrayImplicit<attributesChoice>(Reader, 0, (Asn1F.AsnReader _Reader1, out attributesChoice _Item1) => attributesChoice.TryCreate(_Reader1, out _Item1));
			this.holderDomain = ReadConstructExplicit<GeneralName>(Reader, 1);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AllowedAttributeAssignmentsSeq _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AllowedAttributeAssignmentsSeq();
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
				WriteSetOfImplicit(Writer, 0, this.attributes, (Asn1F.AsnWriter _Writer1, attributesChoice _Item1) => _Item1.Write(_Writer1));
				WriteConstructExplicit(Writer, 1, this.holderDomain);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AllowedAttributeAssignmentsSeq _Typed)) return false;
			if (this.GetType() == typeof(AllowedAttributeAssignmentsSeq) && Object.GetType() != typeof(AllowedAttributeAssignmentsSeq)) return Object.Equals(this);
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			if (!AreEqual(this.holderDomain, _Typed.holderDomain)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.holderDomain);
			return _Result;
		}
	}

	public partial class AllowedAttributeAssignmentsValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public AllowedAttributeAssignmentsSeq[] Value;

		public static AllowedAttributeAssignmentsValue Create(Asn1F.AsnReader Reader)
		{
			AllowedAttributeAssignmentsValue _Result = new AllowedAttributeAssignmentsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSetOf<AllowedAttributeAssignmentsSeq>(Reader, (Asn1F.AsnReader _Reader1, out AllowedAttributeAssignmentsSeq _Item1) => AllowedAttributeAssignmentsSeq.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteSetOf(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AllowedAttributeAssignmentsSeq _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AllowedAttributeAssignmentsValue _Typed)) return false;
			if (this.GetType() == typeof(AllowedAttributeAssignmentsValue) && Object.GetType() != typeof(AllowedAttributeAssignmentsValue)) return Object.Equals(this);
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
				case "2.5.29.67":   // allowedAttributeAssignments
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

	public partial class attributeMappings : EXTENSION
	{
		public attributeMappings()
		{
			this.ExtnType = default(AttributeMappingsChoice[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_attributeMappings;
		}

		public new static attributeMappings Create(Asn1F.AsnReader Reader)
		{
			attributeMappings _Result = new attributeMappings();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeMappings _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeMappings();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeMappingsChoice : Asn1.Construct
	{
		public partial class typeMappingsSeq : Asn1.Construct
		{
			public Asn1.ObjectId local;
			public Asn1.ObjectId remote;

			public static typeMappingsSeq Create(Asn1F.AsnReader Reader)
			{
				typeMappingsSeq _Result = new typeMappingsSeq();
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
				this.local = ReadObjectIdImplicit(Reader, 0);
				this.remote = ReadObjectIdImplicit(Reader, 1);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out typeMappingsSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new typeMappingsSeq();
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
					WriteObjectIdImplicit(Writer, 0, this.local);
					WriteObjectIdImplicit(Writer, 1, this.remote);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is typeMappingsSeq _Typed)) return false;
				if (this.GetType() == typeof(typeMappingsSeq) && Object.GetType() != typeof(typeMappingsSeq)) return Object.Equals(this);
				if (!AreEqual(this.local, _Typed.local)) return false;
				if (!AreEqual(this.remote, _Typed.remote)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.local);
				_Result ^= _Result << 5 ^ CalcHashCode(this.remote);
				return _Result;
			}
		}

		public partial class typeValueMappingsSeq : Asn1.Construct
		{
			public AttributeTypeAndValue local;
			public AttributeTypeAndValue remote;

			public static typeValueMappingsSeq Create(Asn1F.AsnReader Reader)
			{
				typeValueMappingsSeq _Result = new typeValueMappingsSeq();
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
				this.local = ReadConstructImplicit<AttributeTypeAndValue>(Reader, 0);
				this.remote = ReadConstructImplicit<AttributeTypeAndValue>(Reader, 1);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out typeValueMappingsSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new typeValueMappingsSeq();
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
					WriteConstructImplicit(Writer, 0, this.local);
					WriteConstructImplicit(Writer, 1, this.remote);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is typeValueMappingsSeq _Typed)) return false;
				if (this.GetType() == typeof(typeValueMappingsSeq) && Object.GetType() != typeof(typeValueMappingsSeq)) return Object.Equals(this);
				if (!AreEqual(this.local, _Typed.local)) return false;
				if (!AreEqual(this.remote, _Typed.remote)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.local);
				_Result ^= _Result << 5 ^ CalcHashCode(this.remote);
				return _Result;
			}
		}

		public enum _Options
		{
			typeMappings,
			typeValueMappings
		}

		public _Options _choice;
		public typeMappingsSeq typeMappings;
		public typeValueMappingsSeq typeValueMappings;

		public static AttributeMappingsChoice Create(Asn1F.AsnReader Reader)
		{
			AttributeMappingsChoice _Result = new AttributeMappingsChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.typeMappings = ReadConstructImplicit<typeMappingsSeq>(Reader, 0);
					this._choice = _Options.typeMappings;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.typeValueMappings = ReadConstructImplicit<typeValueMappingsSeq>(Reader, 1);
					this._choice = _Options.typeValueMappings;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeMappingsChoice _Result)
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

			_Result = new AttributeMappingsChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.typeMappings:
					if (!(this.typeMappings is null))
						WriteConstructImplicit(Writer, 0, this.typeMappings);
					break;

				case _Options.typeValueMappings:
					if (!(this.typeValueMappings is null))
						WriteConstructImplicit(Writer, 1, this.typeValueMappings);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeMappingsChoice _Typed)) return false;
			if (this.GetType() == typeof(AttributeMappingsChoice) && Object.GetType() != typeof(AttributeMappingsChoice)) return Object.Equals(this);
			if (!AreEqual(this.typeMappings, _Typed.typeMappings)) return false;
			if (!AreEqual(this.typeValueMappings, _Typed.typeValueMappings)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.typeMappings);
			_Result ^= _Result << 5 ^ CalcHashCode(this.typeValueMappings);
			return _Result;
		}
	}

	public partial class AttributeMappingsValue : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public AttributeMappingsChoice[] Value;

		public static AttributeMappingsValue Create(Asn1F.AsnReader Reader)
		{
			AttributeMappingsValue _Result = new AttributeMappingsValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSetOf<AttributeMappingsChoice>(Reader, (Asn1F.AsnReader _Reader1, out AttributeMappingsChoice _Item1) => AttributeMappingsChoice.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteSetOf(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AttributeMappingsChoice _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeMappingsValue _Typed)) return false;
			if (this.GetType() == typeof(AttributeMappingsValue) && Object.GetType() != typeof(AttributeMappingsValue)) return Object.Equals(this);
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
				case "2.5.29.68":   // attributeMappings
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

	public partial class holderNameConstraints : EXTENSION
	{
		public holderNameConstraints()
		{
			this.ExtnType = new HolderNameConstraintsSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_ce_holderNameConstraints;
		}

		public new static holderNameConstraints Create(Asn1F.AsnReader Reader)
		{
			holderNameConstraints _Result = new holderNameConstraints();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out holderNameConstraints _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new holderNameConstraints();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class HolderNameConstraintsSyntax : Waher.Security.PKCS.Certificates.AuthenticationFramework.EXTENSION_ExtnType
	{
		public Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree[] permittedSubtrees;
		public Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree[] excludedSubtrees;

		public static HolderNameConstraintsSyntax Create(Asn1F.AsnReader Reader)
		{
			HolderNameConstraintsSyntax _Result = new HolderNameConstraintsSyntax();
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
			this.permittedSubtrees = ReadArrayImplicit<Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.permittedSubtrees, _DefinedValues.permittedSubtreesSize)))
				throw new Asn1F.AsnContentException("permittedSubtrees out of bounds.");
			TryReadArrayImplicit<Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree _Item1) => Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree.TryCreate(_Reader1, out _Item1), this.excludedSubtrees, out this.excludedSubtrees);
			if (!(this.excludedSubtrees is null))
			{
				if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
					throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out HolderNameConstraintsSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new HolderNameConstraintsSyntax();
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
				if (!(Asn1.Construct.CheckSize(this.permittedSubtrees, _DefinedValues.permittedSubtreesSize)))
					throw new Asn1F.AsnContentException("permittedSubtrees out of bounds.");
				WriteArrayImplicit(Writer, 0, this.permittedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
				if (!(this.excludedSubtrees is null))
				{
					if (!(Asn1.Construct.CheckSize(this.excludedSubtrees, _DefinedValues.excludedSubtreesSize)))
						throw new Asn1F.AsnContentException("excludedSubtrees out of bounds.");
				}
				if (!(this.excludedSubtrees is null))
					WriteArrayImplicit(Writer, 1, this.excludedSubtrees, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HolderNameConstraintsSyntax _Typed)) return false;
			if (this.GetType() == typeof(HolderNameConstraintsSyntax) && Object.GetType() != typeof(HolderNameConstraintsSyntax)) return Object.Equals(this);
			if (!AreEqual(this.permittedSubtrees, _Typed.permittedSubtrees)) return false;
			if (!AreEqual(this.excludedSubtrees, _Typed.excludedSubtrees)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.permittedSubtrees);
			_Result ^= _Result << 5 ^ CalcHashCode(this.excludedSubtrees);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.69":   // holderNameConstraints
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

	public partial class GeneralSubtree : Asn1.Construct
	{
		public GeneralName @base;
		public System.Numerics.BigInteger? minimum = 0;
		public System.Numerics.BigInteger? maximum;

		public static Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree _Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree();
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
			this.@base = GeneralName.Create(Reader);
			TryReadIntegerImplicit(Reader, 0, this.minimum, out this.minimum);
			if (!(this.minimum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
					throw new Asn1F.AsnContentException("minimum out of bounds.");
			}
			TryReadIntegerImplicit(Reader, 1, this.maximum, out this.maximum);
			if (!(this.maximum is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
					throw new Asn1F.AsnContentException("maximum out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions.GeneralSubtree();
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
				this.@base.Write(Writer);
				if (!(this.minimum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.minimum, _DefinedValues.minimumInSet)))
						throw new Asn1F.AsnContentException("minimum out of bounds.");
				}
				if (this.minimum.HasValue && !this.minimum.Value.Equals(0))
					WriteIntegerImplicit(Writer, 0, this.minimum.Value);
				if (!(this.maximum is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.maximum, _DefinedValues.maximumInSet)))
						throw new Asn1F.AsnContentException("maximum out of bounds.");
				}
				if (this.maximum.HasValue)
					WriteIntegerImplicit(Writer, 1, this.maximum.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is GeneralSubtree _Typed)) return false;
			if (this.GetType() == typeof(GeneralSubtree) && Object.GetType() != typeof(GeneralSubtree)) return Object.Equals(this);
			if (!AreEqual(this.@base, _Typed.@base)) return false;
			if (!AreEqual(this.minimum, _Typed.minimum)) return false;
			if (!AreEqual(this.maximum, _Typed.maximum)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.@base);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minimum);
			_Result ^= _Result << 5 ^ CalcHashCode(this.maximum);
			return _Result;
		}
	}

	public partial class pmiUser : OBJECT_CLASS
	{
		public pmiUser()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new attributeCertificateAttribute() };
			this.ldapName = new string[] { "pmiUser" };
			this.ldapDesc = "Privilege holder";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_pmiUser;
		}

		public new static pmiUser Create(Asn1F.AsnReader Reader)
		{
			pmiUser _Result = new pmiUser();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pmiUser _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pmiUser();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pmiAA : OBJECT_CLASS
	{
		public pmiAA()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new aACertificate(), new attributeCertificateRevocationList(), new eeAttrCertificateRevocationList(), new attributeAuthorityRevocationList() };
			this.ldapName = new string[] { "pmiAA" };
			this.ldapDesc = "Privilege authority";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_pmiAA;
		}

		public new static pmiAA Create(Asn1F.AsnReader Reader)
		{
			pmiAA _Result = new pmiAA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pmiAA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pmiAA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pmiSOA : OBJECT_CLASS
	{
		public pmiSOA()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new attributeCertificateRevocationList(), new eeAttrCertificateRevocationList(), new attributeAuthorityRevocationList(), new attributeDescriptorCertificate() };
			this.ldapName = new string[] { "pmiSOA" };
			this.ldapDesc = "Source of authority";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_pmiSOA;
		}

		public new static pmiSOA Create(Asn1F.AsnReader Reader)
		{
			pmiSOA _Result = new pmiSOA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pmiSOA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pmiSOA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attCertCRLDistributionPt : OBJECT_CLASS
	{
		public attCertCRLDistributionPt()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new attributeCertificateRevocationList(), new eeAttrCertificateRevocationList(), new attributeAuthorityRevocationList() };
			this.ldapName = new string[] { "ACRL distribution point" };
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_attCertCRLDistributionPts;
		}

		public new static attCertCRLDistributionPt Create(Asn1F.AsnReader Reader)
		{
			attCertCRLDistributionPt _Result = new attCertCRLDistributionPt();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attCertCRLDistributionPt _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attCertCRLDistributionPt();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pmiDelegationPath : OBJECT_CLASS
	{
		public pmiDelegationPath()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new delegationPath() };
			this.ldapName = new string[] { "pmiDelegationPath" };
			this.ldapDesc = "Privilege delegation path";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_pmiDelegationPath;
		}

		public new static pmiDelegationPath Create(Asn1F.AsnReader Reader)
		{
			pmiDelegationPath _Result = new pmiDelegationPath();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pmiDelegationPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pmiDelegationPath();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class privilegePolicy : OBJECT_CLASS
	{
		public privilegePolicy()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new privPolicy() };
			this.ldapName = new string[] { "privilegePolicy" };
			this.ldapDesc = "Privilege policy";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_privilegePolicy;
		}

		public new static privilegePolicy Create(Asn1F.AsnReader Reader)
		{
			privilegePolicy _Result = new privilegePolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out privilegePolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new privilegePolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class protectedPrivilegePolicy : OBJECT_CLASS
	{
		public protectedPrivilegePolicy()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new protPrivPolicy() };
			this.ldapName = new string[] { "protectedPrivilegePolicy" };
			this.ldapDesc = "Protected privilege policy";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_oc_protectedPrivilegePolicy;
		}

		public new static protectedPrivilegePolicy Create(Asn1F.AsnReader Reader)
		{
			protectedPrivilegePolicy _Result = new protectedPrivilegePolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out protectedPrivilegePolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new protectedPrivilegePolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeCertificateAttribute : ATTRIBUTE
	{
		public attributeCertificateAttribute()
		{
			this.Type = new AttributeCertificate();
			this.equality_match = new attributeCertificateExactMatch();
			this.ldapSyntax = new x509AttributeCertificate().id;
			this.ldapName = new string[] { "attributeCertificateAttribute" };
			this.ldapDesc = "X.509 Attr certificate attribute";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_attributeCertificate;
		}

		public new static attributeCertificateAttribute Create(Asn1F.AsnReader Reader)
		{
			attributeCertificateAttribute _Result = new attributeCertificateAttribute();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeCertificateAttribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeCertificateAttribute();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class aACertificate : ATTRIBUTE
	{
		public aACertificate()
		{
			this.Type = new AttributeCertificate();
			this.equality_match = new attributeCertificateExactMatch();
			this.ldapSyntax = new x509AttributeCertificate().id;
			this.ldapName = new string[] { "aACertificate" };
			this.ldapDesc = "X.509 AA certificate";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_aACertificate;
		}

		public new static aACertificate Create(Asn1F.AsnReader Reader)
		{
			aACertificate _Result = new aACertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out aACertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new aACertificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeDescriptorCertificate : ATTRIBUTE
	{
		public attributeDescriptorCertificate()
		{
			this.Type = new AttributeCertificate();
			this.equality_match = new attributeCertificateExactMatch();
			this.ldapSyntax = new x509AttributeCertificate().id;
			this.ldapName = new string[] { "AttributeDescriptorCertificate" };
			this.ldapDesc = "X.509 Attr descriptor certificate";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_attributeDescriptorCertificate;
		}

		public new static attributeDescriptorCertificate Create(Asn1F.AsnReader Reader)
		{
			attributeDescriptorCertificate _Result = new attributeDescriptorCertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeDescriptorCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeDescriptorCertificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeCertificateRevocationList : ATTRIBUTE
	{
		public attributeCertificateRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "AttrCertificateRevocationList" };
			this.ldapDesc = "X.509 Attr certificate revocation list";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_attributeCertificateRevocationList;
		}

		public new static attributeCertificateRevocationList Create(Asn1F.AsnReader Reader)
		{
			attributeCertificateRevocationList _Result = new attributeCertificateRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeCertificateRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeCertificateRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class eeAttrCertificateRevocationList : ATTRIBUTE
	{
		public eeAttrCertificateRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "EEAttrCertificateRevocationList" };
			this.ldapDesc = "X.509 EEAttr certificate revocation list";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_eeAttrCertificateRevocationList;
		}

		public new static eeAttrCertificateRevocationList Create(Asn1F.AsnReader Reader)
		{
			eeAttrCertificateRevocationList _Result = new eeAttrCertificateRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out eeAttrCertificateRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new eeAttrCertificateRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeAuthorityRevocationList : ATTRIBUTE
	{
		public attributeAuthorityRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "AACertificateRevocationList" };
			this.ldapDesc = "X.509 AA certificate revocation list";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_attributeAuthorityRevocationList;
		}

		public new static attributeAuthorityRevocationList Create(Asn1F.AsnReader Reader)
		{
			attributeAuthorityRevocationList _Result = new attributeAuthorityRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeAuthorityRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeAuthorityRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class delegationPath : ATTRIBUTE
	{
		public delegationPath()
		{
			this.Type = default(AttributeCertificate[]);
			this.ldapSyntax = new ldapAttCertPath().id;
			this.ldapName = new string[] { "delegationPath" };
			this.ldapDesc = "LDAP delegation path";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_delegationPath;
		}

		public new static delegationPath Create(Asn1F.AsnReader Reader)
		{
			delegationPath _Result = new delegationPath();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out delegationPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new delegationPath();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttCertPathValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public AttributeCertificate[] Value;

		public static AttCertPathValue Create(Asn1F.AsnReader Reader)
		{
			AttCertPathValue _Result = new AttCertPathValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<AttributeCertificate>(Reader, (Asn1F.AsnReader _Reader1, out AttributeCertificate _Item1) => AttributeCertificate.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AttributeCertificate _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttCertPathValue _Typed)) return false;
			if (this.GetType() == typeof(AttCertPathValue) && Object.GetType() != typeof(AttCertPathValue)) return Object.Equals(this);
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
				case "2.5.4.73":   // delegationPath
				case "2.5.40.16":   // ldapAttCertPath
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

	public partial class privPolicy : ATTRIBUTE
	{
		public privPolicy()
		{
			this.Type = new PolicySyntax();
			this.ldapSyntax = new ldapPolicySyntax().id;
			this.ldapName = new string[] { "privPolicy" };
			this.ldapDesc = "X.509 privPolicy";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_privPolicy;
		}

		public new static privPolicy Create(Asn1F.AsnReader Reader)
		{
			privPolicy _Result = new privPolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out privPolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new privPolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class protPrivPolicy : ATTRIBUTE
	{
		public protPrivPolicy()
		{
			this.Type = new AttributeCertificate();
			this.equality_match = new attributeCertificateExactMatch();
			this.ldapSyntax = new x509AttributeCertificate().id;
			this.ldapName = new string[] { "protPrivPolicy" };
			this.ldapDesc = "X.509 prot priv policy";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_protPrivPolicy;
		}

		public new static protPrivPolicy Create(Asn1F.AsnReader Reader)
		{
			protPrivPolicy _Result = new protPrivPolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out protPrivPolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new protPrivPolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class xmlPrivPolicy : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public string Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.UTF8String);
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
					case "2.5.4.76":   // xmlPrivPolicy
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

		public xmlPrivPolicy()
		{
			this.Type = default(string);
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "xmlPrivPolicy" };
			this.ldapDesc = "LDAP XML Priv Policy";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_at_xmlPrivPolicy;
		}

		public new static xmlPrivPolicy Create(Asn1F.AsnReader Reader)
		{
			xmlPrivPolicy _Result = new xmlPrivPolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out xmlPrivPolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new xmlPrivPolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attributeCertificateExactMatch : MATCHING_RULE
	{
		public attributeCertificateExactMatch()
		{
			this.AssertionType = new AttributeCertificateExactAssertion();
			this.ldapSyntax = new attCertExactAssertion().id;
			this.ldapName = new string[] { "attributeCertificateExactMatch" };
			this.ldapDesc = "Attribute Certificate Exact Match";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_mr_attributeCertificateExactMatch;
		}

		public new static attributeCertificateExactMatch Create(Asn1F.AsnReader Reader)
		{
			attributeCertificateExactMatch _Result = new attributeCertificateExactMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeCertificateExactMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeCertificateExactMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeCertificateExactAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public System.Numerics.BigInteger serialNumber;
		public AttCertIssuer issuer;

		public static AttributeCertificateExactAssertion Create(Asn1F.AsnReader Reader)
		{
			AttributeCertificateExactAssertion _Result = new AttributeCertificateExactAssertion();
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
			this.serialNumber = ReadInteger(Reader);
			this.issuer = AttCertIssuer.Create(Reader);
			if (!(((!(this.issuer.issuerName is null)) || (!(this.issuer.baseCertificateID is null))) || (!(this.issuer.objectDigestInfo is null))))
				throw new Asn1F.AsnContentException("issuer out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeCertificateExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeCertificateExactAssertion();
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
				WriteInteger(Writer, this.serialNumber);
				if (!(((!(this.issuer.issuerName is null)) || (!(this.issuer.baseCertificateID is null))) || (!(this.issuer.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("issuer out of bounds.");
				this.issuer.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeCertificateExactAssertion _Typed)) return false;
			if (this.GetType() == typeof(AttributeCertificateExactAssertion) && Object.GetType() != typeof(AttributeCertificateExactAssertion)) return Object.Equals(this);
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.45":   // attributeCertificateExactMatch
				case "2.5.40.18":   // attCertExactAssertion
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

	public partial class attributeCertificateMatch : MATCHING_RULE
	{
		public attributeCertificateMatch()
		{
			this.AssertionType = new AttributeCertificateAssertion();
			this.ldapSyntax = new attCertAssertion().id;
			this.ldapName = new string[] { "attributeCertificateMatch" };
			this.ldapDesc = "Attribute Certificate Match";
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_mr_attributeCertificateMatch;
		}

		public new static attributeCertificateMatch Create(Asn1F.AsnReader Reader)
		{
			attributeCertificateMatch _Result = new attributeCertificateMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attributeCertificateMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attributeCertificateMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class AttributeCertificateAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public partial class holderChoice : Asn1.Construct
		{
			public enum _Options
			{
				baseCertificateID,
				holderName
			}

			public _Options _choice;
			public IssuerSerial baseCertificateID;
			public GeneralName[] holderName;

			public static holderChoice Create(Asn1F.AsnReader Reader)
			{
				holderChoice _Result = new holderChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 160: // CONTEXT SPECIFIC [0], constructed
						this.baseCertificateID = ReadConstructImplicit<IssuerSerial>(Reader, 0);
						this._choice = _Options.baseCertificateID;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
						this.holderName = ReadArrayImplicit<GeneralName>(Reader, 1, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.holderName, _DefinedValues.holderNameSize)))
							throw new Asn1F.AsnContentException("holderName out of bounds.");
						this._choice = _Options.holderName;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out holderChoice _Result)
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

				_Result = new holderChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.baseCertificateID:
						if (!(this.baseCertificateID is null))
							WriteConstructImplicit(Writer, 0, this.baseCertificateID);
						break;

					case _Options.holderName:
						if (!(Asn1.Construct.CheckSize(this.holderName, _DefinedValues.holderNameSize)))
							throw new Asn1F.AsnContentException("holderName out of bounds.");
						if (!(this.holderName is null))
							WriteArrayImplicit(Writer, 1, this.holderName, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is holderChoice _Typed)) return false;
				if (this.GetType() == typeof(holderChoice) && Object.GetType() != typeof(holderChoice)) return Object.Equals(this);
				if (!AreEqual(this.baseCertificateID, _Typed.baseCertificateID)) return false;
				if (!AreEqual(this.holderName, _Typed.holderName)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.baseCertificateID);
				_Result ^= _Result << 5 ^ CalcHashCode(this.holderName);
				return _Result;
			}
		}

		public holderChoice holder;
		public GeneralName[] issuer;
		public System.DateTimeOffset? attCertValidity;
		public Asn1.ObjectId[] attType;

		public static AttributeCertificateAssertion Create(Asn1F.AsnReader Reader)
		{
			AttributeCertificateAssertion _Result = new AttributeCertificateAssertion();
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
			TryReadConstructExplicit<holderChoice>(Reader, 0, this.holder, out this.holder);
			TryReadArrayImplicit<GeneralName>(Reader, 1, (Asn1F.AsnReader _Reader1, out GeneralName _Item1) => GeneralName.TryCreate(_Reader1, out _Item1), this.issuer, out this.issuer);
			if (!(this.issuer is null))
			{
				if (!(Asn1.Construct.CheckSize(this.issuer, _DefinedValues.issuerSize)))
					throw new Asn1F.AsnContentException("issuer out of bounds.");
			}
			TryReadGeneralizedTimeImplicit(Reader, 2, this.attCertValidity, out this.attCertValidity);
			TryReadArrayImplicit<Asn1.ObjectId>(Reader, 3, (Asn1F.AsnReader _Reader1, out Asn1.ObjectId _Item1) => TryReadObjectId(_Reader1, default, out _Item1), this.attType, out this.attType);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeCertificateAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeCertificateAssertion();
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
				if (!(this.holder is null))
					WriteConstructExplicit(Writer, 0, this.holder);
				if (!(this.issuer is null))
				{
					if (!(Asn1.Construct.CheckSize(this.issuer, _DefinedValues.issuerSize)))
						throw new Asn1F.AsnContentException("issuer out of bounds.");
				}
				if (!(this.issuer is null))
					WriteArrayImplicit(Writer, 1, this.issuer, (Asn1F.AsnWriter _Writer1, GeneralName _Item1) => _Item1.Write(_Writer1));
				if (this.attCertValidity.HasValue)
					WriteGeneralizedTimeImplicit(Writer, 2, this.attCertValidity.Value);
				if (!(this.attType is null))
					WriteSetOfImplicit(Writer, 3, this.attType, (Asn1F.AsnWriter _Writer1, Asn1.ObjectId _Item1) => WriteObjectId(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeCertificateAssertion _Typed)) return false;
			if (this.GetType() == typeof(AttributeCertificateAssertion) && Object.GetType() != typeof(AttributeCertificateAssertion)) return Object.Equals(this);
			if (!AreEqual(this.holder, _Typed.holder)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.attCertValidity, _Typed.attCertValidity)) return false;
			if (!AreEqual(this.attType, _Typed.attType)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.holder);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attCertValidity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attType);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.42":   // attributeCertificateMatch
				case "2.5.40.19":   // attCertAssertion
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

	public partial class holderIssuerMatch : MATCHING_RULE
	{
		public holderIssuerMatch()
		{
			this.AssertionType = new HolderIssuerAssertion();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_mr_holderIssuerMatch;
		}

		public new static holderIssuerMatch Create(Asn1F.AsnReader Reader)
		{
			holderIssuerMatch _Result = new holderIssuerMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out holderIssuerMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new holderIssuerMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class HolderIssuerAssertion : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
	{
		public Holder holder;
		public AttCertIssuer issuer;

		public static HolderIssuerAssertion Create(Asn1F.AsnReader Reader)
		{
			HolderIssuerAssertion _Result = new HolderIssuerAssertion();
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
			TryReadConstructImplicit<Holder>(Reader, 0, this.holder, out this.holder);
			if (!(this.holder is null))
			{
				if (!(((!(this.holder.baseCertificateID is null)) || (!(this.holder.entityName is null))) || (!(this.holder.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("holder out of bounds.");
			}
			TryReadConstructImplicit<AttCertIssuer>(Reader, 1, this.issuer, out this.issuer);
			if (!(this.issuer is null))
			{
				if (!(((!(this.issuer.issuerName is null)) || (!(this.issuer.baseCertificateID is null))) || (!(this.issuer.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("issuer out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out HolderIssuerAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new HolderIssuerAssertion();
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
				if (!(this.holder is null))
				{
					if (!(((!(this.holder.baseCertificateID is null)) || (!(this.holder.entityName is null))) || (!(this.holder.objectDigestInfo is null))))
						throw new Asn1F.AsnContentException("holder out of bounds.");
				}
				if (!(this.holder is null))
					WriteConstructImplicit(Writer, 0, this.holder);
				if (!(this.issuer is null))
				{
					if (!(((!(this.issuer.issuerName is null)) || (!(this.issuer.baseCertificateID is null))) || (!(this.issuer.objectDigestInfo is null))))
						throw new Asn1F.AsnContentException("issuer out of bounds.");
				}
				if (!(this.issuer is null))
					WriteConstructImplicit(Writer, 1, this.issuer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HolderIssuerAssertion _Typed)) return false;
			if (this.GetType() == typeof(HolderIssuerAssertion) && Object.GetType() != typeof(HolderIssuerAssertion)) return Object.Equals(this);
			if (!AreEqual(this.holder, _Typed.holder)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.holder);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.46":   // holderIssuerMatch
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

	public partial class delegationPathMatch : MATCHING_RULE
	{
		public delegationPathMatch()
		{
			this.AssertionType = new DelMatchSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_mr_delegationPathMatch;
		}

		public new static delegationPathMatch Create(Asn1F.AsnReader Reader)
		{
			delegationPathMatch _Result = new delegationPathMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out delegationPathMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new delegationPathMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class DelMatchSyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
	{
		public AttCertIssuer firstIssuer;
		public Holder lastHolder;

		public static DelMatchSyntax Create(Asn1F.AsnReader Reader)
		{
			DelMatchSyntax _Result = new DelMatchSyntax();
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
			this.firstIssuer = AttCertIssuer.Create(Reader);
			if (!(((!(this.firstIssuer.issuerName is null)) || (!(this.firstIssuer.baseCertificateID is null))) || (!(this.firstIssuer.objectDigestInfo is null))))
				throw new Asn1F.AsnContentException("firstIssuer out of bounds.");
			this.lastHolder = Holder.Create(Reader);
			if (!(((!(this.lastHolder.baseCertificateID is null)) || (!(this.lastHolder.entityName is null))) || (!(this.lastHolder.objectDigestInfo is null))))
				throw new Asn1F.AsnContentException("lastHolder out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DelMatchSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DelMatchSyntax();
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
				if (!(((!(this.firstIssuer.issuerName is null)) || (!(this.firstIssuer.baseCertificateID is null))) || (!(this.firstIssuer.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("firstIssuer out of bounds.");
				this.firstIssuer.Write(Writer);
				if (!(((!(this.lastHolder.baseCertificateID is null)) || (!(this.lastHolder.entityName is null))) || (!(this.lastHolder.objectDigestInfo is null))))
					throw new Asn1F.AsnContentException("lastHolder out of bounds.");
				this.lastHolder.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DelMatchSyntax _Typed)) return false;
			if (this.GetType() == typeof(DelMatchSyntax) && Object.GetType() != typeof(DelMatchSyntax)) return Object.Equals(this);
			if (!AreEqual(this.firstIssuer, _Typed.firstIssuer)) return false;
			if (!AreEqual(this.lastHolder, _Typed.lastHolder)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.firstIssuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.lastHolder);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.13.61":   // delegationPathMatch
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

	public partial class extensionPresenceMatch : MATCHING_RULE
	{
		public extensionPresenceMatch()
		{
			this.AssertionType = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_mr_extensionPresenceMatch;
		}

		public new static extensionPresenceMatch Create(Asn1F.AsnReader Reader)
		{
			extensionPresenceMatch _Result = new extensionPresenceMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extensionPresenceMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extensionPresenceMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapRoleSyntax : SYNTAX_NAME
	{
		public ldapRoleSyntax()
		{
			this.ldapDesc = "LDAP RoleSyntax";
			this.Type = new RoleSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_x509RoleSyntax;
		}

		public new static ldapRoleSyntax Create(Asn1F.AsnReader Reader)
		{
			ldapRoleSyntax _Result = new ldapRoleSyntax();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapRoleSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapRoleSyntax();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapDualStringSyntax : SYNTAX_NAME
	{
		public ldapDualStringSyntax()
		{
			this.ldapDesc = "LDAP DualStringSyntax";
			this.Type = new DualStringSyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_x509DualStringSyntax;
		}

		public new static ldapDualStringSyntax Create(Asn1F.AsnReader Reader)
		{
			ldapDualStringSyntax _Result = new ldapDualStringSyntax();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapDualStringSyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapDualStringSyntax();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x509AttributeCertificate : SYNTAX_NAME
	{
		public x509AttributeCertificate()
		{
			this.ldapDesc = "X.509 AttributeCertificate";
			this.Type = new AttributeCertificate();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_x509AttributeCertificateSyntax;
		}

		public new static x509AttributeCertificate Create(Asn1F.AsnReader Reader)
		{
			x509AttributeCertificate _Result = new x509AttributeCertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x509AttributeCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x509AttributeCertificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapAttCertPath : SYNTAX_NAME
	{
		public ldapAttCertPath()
		{
			this.ldapDesc = "LDAP AttCertPath";
			this.Type = default(AttributeCertificate[]);
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_x509AttCertPath;
		}

		public new static ldapAttCertPath Create(Asn1F.AsnReader Reader)
		{
			ldapAttCertPath _Result = new ldapAttCertPath();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapAttCertPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapAttCertPath();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapPolicySyntax : SYNTAX_NAME
	{
		public ldapPolicySyntax()
		{
			this.ldapDesc = "LDAP Policy syntax";
			this.Type = new PolicySyntax();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_x509PolicySyntax;
		}

		public new static ldapPolicySyntax Create(Asn1F.AsnReader Reader)
		{
			ldapPolicySyntax _Result = new ldapPolicySyntax();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapPolicySyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapPolicySyntax();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attCertExactAssertion : SYNTAX_NAME
	{
		public attCertExactAssertion()
		{
			this.ldapDesc = "Attribute Certificate Exact Match";
			this.Type = new AttributeCertificateExactAssertion();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_attCertExactAssertion;
		}

		public new static attCertExactAssertion Create(Asn1F.AsnReader Reader)
		{
			attCertExactAssertion _Result = new attCertExactAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attCertExactAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attCertExactAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class attCertAssertion : SYNTAX_NAME
	{
		public attCertAssertion()
		{
			this.ldapDesc = "Attribute Certificate Match";
			this.Type = new AttributeCertificateAssertion();
			this.id = Waher.Security.PKCS.Certificates.AttributeCertificateDefinitions._DefinedValues.id_asx_attCertAssertion;
		}

		public new static attCertAssertion Create(Asn1F.AsnReader Reader)
		{
			attCertAssertion _Result = new attCertAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out attCertAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new attCertAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
