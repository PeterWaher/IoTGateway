using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\UsefulDefinitions.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.UsefulDefinitions
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId ds = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 5 /* Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds */);
		public static readonly Asn1.ObjectId objectClass_oid = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 6);
		public static readonly Asn1.ObjectId id_oc = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.objectClass_oid;
		public static readonly Asn1.ObjectId id_oc_top = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 0);
		public static readonly Asn1.ObjectId attributeType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 4);
		public static readonly Asn1.ObjectId id_at = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.attributeType;
		public static readonly Asn1.ObjectId id_at_objectClass = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 0);
		public static readonly Asn1.ObjectId matchingRule = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 13);
		public static readonly Asn1.ObjectId id_mr = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.matchingRule;
		public static readonly Asn1.ObjectId id_mr_objectIdentifierMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 0);
		public static readonly Asn1.ObjectId id_at_name = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 41);
		public static readonly Asn1.ObjectId id_at_commonName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 3);
		public static readonly Asn1.ObjectId id_at_dnsName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 100);
		public static readonly Asn1.ObjectId id_mr_dnsNameMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 74);
		public static readonly Asn1.ObjectId attributeSyntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 40);
		public static readonly Asn1.ObjectId id_asx = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.attributeSyntax;
		public static readonly Asn1.ObjectId id_asx_dnsString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 9);
		public static readonly Asn1.ObjectId id_at_objectIdentifier = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 106);
		public static readonly Asn1.ObjectId id_mr_caseIgnoreMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 2);
		public static readonly Asn1.ObjectId id_mr_caseIgnoreSubstringsMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 4);
		public static readonly Asn1.ObjectId id_mr_integerMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 14);
		public static readonly Asn1.ObjectId id_mr_octetStringMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 17);
		public static readonly Asn1.ObjectId internet = new Asn1.ObjectId(1 /* iso */, 3 /* identified_organization */, 6 /* dod */, 1 /* Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.internet */);
		public static readonly Asn1.ObjectId ldap_enterprise = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.internet, 4 /* @private */, 1 /* enterprise */);
		public static readonly Asn1.ObjectId ldap_wall = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_enterprise, 1466 /* wahl */);
		public static readonly Asn1.ObjectId ldap_syntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_wall, 115, 121, 1);
		public static readonly Asn1.ObjectId id_lsx = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_syntax;
		public static readonly Asn1.ObjectId id_lsx_directoryString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 15);
		public static readonly Asn1.ObjectId id_lsx_integer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 27);
		public static readonly Asn1.ObjectId id_lsx_oid = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 38);
		public static readonly Asn1.ObjectId id_lsx_octetString = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 40);
		public static readonly Asn1.ObjectId id_lsx_substringAssertion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 58);
		public static readonly Asn1.ObjectId id = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 17 /* registration_procedures */, 1 /* Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.module */, 2 /* directory_defs */);
		public static readonly Asn1.ObjectId ldap_dir = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.internet, 1 /* directory */);
		public static readonly Asn1.ObjectId intSecurity = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.internet, 5 /* security */);
		public static readonly Asn1.ObjectId ldap_x509 = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_dir, 15 /* x509 */);
		public static readonly Asn1.ObjectId ldap_openLDAP = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_enterprise, 4203 /* openLDAP */, 1 /* ldap */);
		public static readonly Asn1.ObjectId openLDAP_attributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_openLDAP, 3 /* Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.attributeType */);
		public static readonly Asn1.ObjectId openLDAP_controls = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_openLDAP, 10 /* controls */);
		public static readonly Asn1.ObjectId ldap_dynExt = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_wall, 101, 119);
		public static readonly Asn1.ObjectId ldap_attr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_wall, 101, 120);
		public static readonly Asn1.ObjectId ldap_match = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_wall, 109, 114);
		public static readonly Asn1.ObjectId cosine = new Asn1.ObjectId(0 /* itu_t */, 9 /* data */, 2342 /* pss */, 19200300 /* ucl */, 100 /* pilot */);
		public static readonly Asn1.ObjectId cosineAttr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.cosine, 1 /* pilotAttributeType */);
		public static readonly Asn1.ObjectId module = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 1);
		public static readonly Asn1.ObjectId serviceElement = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 2);
		public static readonly Asn1.ObjectId applicationContext = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 3);
		public static readonly Asn1.ObjectId attributeSyntaxVendor = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 5);
		public static readonly Asn1.ObjectId abstractSyntax = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 9);
		public static readonly Asn1.ObjectId dsaOperationalAttribute = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 12);
		public static readonly Asn1.ObjectId knowledgeMatchingRule = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 14);
		public static readonly Asn1.ObjectId nameForm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 15);
		public static readonly Asn1.ObjectId @group = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 16);
		public static readonly Asn1.ObjectId subentry = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 17);
		public static readonly Asn1.ObjectId operationalAttributeType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 18);
		public static readonly Asn1.ObjectId operationalBinding = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 19);
		public static readonly Asn1.ObjectId schemaObjectClass = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 20);
		public static readonly Asn1.ObjectId schemaOperationalAttribute = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 21);
		public static readonly Asn1.ObjectId administrativeRoles = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 23);
		public static readonly Asn1.ObjectId accessControlAttribute = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 24);
		public static readonly Asn1.ObjectId accessControlSchemes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 28);
		public static readonly Asn1.ObjectId certificateExtension = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 29);
		public static readonly Asn1.ObjectId managementObject = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 30);
		public static readonly Asn1.ObjectId attributeValueContext = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 31);
		public static readonly Asn1.ObjectId idmProtocol = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 33);
		public static readonly Asn1.ObjectId problem = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 34);
		public static readonly Asn1.ObjectId notification = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 35);
		public static readonly Asn1.ObjectId matchingRestriction = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 36);
		public static readonly Asn1.ObjectId controlAttributeType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 37);
		public static readonly Asn1.ObjectId keyPurposes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 38);
		public static readonly Asn1.ObjectId passwordQuality = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 39);
		public static readonly Asn1.ObjectId avRestriction = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 41);
		public static readonly Asn1.ObjectId cmsContentType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 42);
		public static readonly Asn1.ObjectId wrapperProtocolType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 43);
		public static readonly Asn1.ObjectId algorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ds, 44);
		public static readonly Asn1.ObjectId id_as = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.abstractSyntax;
		public static readonly Asn1.ObjectId id_nf = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.nameForm;
		public static readonly Asn1.ObjectId id_sc = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.subentry;
		public static readonly Asn1.ObjectId id_oa = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.operationalAttributeType;
		public static readonly Asn1.ObjectId id_ob = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.operationalBinding;
		public static readonly Asn1.ObjectId id_doa = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.dsaOperationalAttribute;
		public static readonly Asn1.ObjectId id_kmr = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.knowledgeMatchingRule;
		public static readonly Asn1.ObjectId id_soc = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.schemaObjectClass;
		public static readonly Asn1.ObjectId id_soa = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.schemaOperationalAttribute;
		public static readonly Asn1.ObjectId id_ar = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.administrativeRoles;
		public static readonly Asn1.ObjectId id_aca = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.accessControlAttribute;
		public static readonly Asn1.ObjectId id_ac = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.applicationContext;
		public static readonly Asn1.ObjectId id_acScheme = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.accessControlSchemes;
		public static readonly Asn1.ObjectId id_ce = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.certificateExtension;
		public static readonly Asn1.ObjectId id_mgt = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.managementObject;
		public static readonly Asn1.ObjectId id_avc = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.attributeValueContext;
		public static readonly Asn1.ObjectId id_idm = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.idmProtocol;
		public static readonly Asn1.ObjectId id_pr = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.problem;
		public static readonly Asn1.ObjectId id_not = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.notification;
		public static readonly Asn1.ObjectId id_mre = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.matchingRestriction;
		public static readonly Asn1.ObjectId id_cat = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.controlAttributeType;
		public static readonly Asn1.ObjectId id_kp = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.keyPurposes;
		public static readonly Asn1.ObjectId id_pq = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.passwordQuality;
		public static readonly Asn1.ObjectId id_ats = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.attributeSyntax;
		public static readonly Asn1.ObjectId id_ldx = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_x509;
		public static readonly Asn1.ObjectId id_lat = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_attr;
		public static readonly Asn1.ObjectId id_lmr = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.ldap_match;
		public static readonly Asn1.ObjectId id_oat = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.openLDAP_attributes;
		public static readonly Asn1.ObjectId id_coat = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.cosineAttr;
		public static readonly Asn1.ObjectId id_avr = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.avRestriction;
		public static readonly Asn1.ObjectId id_cmsct = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.cmsContentType;
		public static readonly Asn1.ObjectId id_wrprot = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.wrapperProtocolType;
		public static readonly Asn1.ObjectId id_algo = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.algorithm;
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static ATTRIBUTE[] SupportedAttributes = new ATTRIBUTE[]
		{
		};
		public static CONTEXT[] SupportedContexts = new CONTEXT[]
		{
		};
		public static readonly Asn1.Construct.ISet contextValuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet valuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet valuesWithContextSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet contextListSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet uTF8StringSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nAddressesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet hourInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, 23);
		public static readonly Asn1.Construct.ISet minuteInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, 59);
		public static readonly Asn1.Construct.ISet secondInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(0, 59);
		public static readonly Asn1.Construct.ISet timesOfDaySize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet periodicSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet timeZoneInSet = new Asn1.Construct.Interval<System.Numerics.BigInteger>(-12, 12);
	}

	public partial class Attribute : Asn1.Construct
	{
		public partial class valuesWithContextSeq : Asn1.Construct
		{
			public object @value;
			public Context[] contextList;

			public static valuesWithContextSeq Create(Asn1F.AsnReader Reader)
			{
				valuesWithContextSeq _Result = new valuesWithContextSeq();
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
				this.@value = ReadAny(Reader);
				this.contextList = ReadSetOf<Context>(Reader, (Asn1F.AsnReader _Reader1, out Context _Item1) => Context.TryCreate(_Reader1, out _Item1));
				if (!(Asn1.Construct.CheckSize(this.contextList, _DefinedValues.contextListSize)))
					throw new Asn1F.AsnContentException("contextList out of bounds.");
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out valuesWithContextSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new valuesWithContextSeq();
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
					WriteAny(Writer, this.@value);
					if (!(Asn1.Construct.CheckSize(this.contextList, _DefinedValues.contextListSize)))
						throw new Asn1F.AsnContentException("contextList out of bounds.");
					WriteSetOf(Writer, this.contextList, (Asn1F.AsnWriter _Writer1, Context _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is valuesWithContextSeq _Typed)) return false;
				if (this.GetType() == typeof(valuesWithContextSeq) && Object.GetType() != typeof(valuesWithContextSeq)) return Object.Equals(this);
				if (!AreEqual(this.@value, _Typed.@value)) return false;
				if (!AreEqual(this.contextList, _Typed.contextList)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.@value);
				_Result ^= _Result << 5 ^ CalcHashCode(this.contextList);
				return _Result;
			}
		}

		public Asn1.ObjectId type;
		public IATTRIBUTE_Type[] values;
		public byte[][] _rawvalues;
		public valuesWithContextSeq[] valuesWithContext;

		public static Attribute Create(Asn1F.AsnReader Reader)
		{
			Attribute _Result = new Attribute();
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
			this._rawvalues = ReadSetOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1));
			if (!(this._rawvalues is null))
			{
				if (!(Asn1.Construct.CheckSize(this._rawvalues, _DefinedValues.valuesSize)))
					throw new Asn1F.AsnContentException("values out of bounds.");
			}
			TryReadSetOf<valuesWithContextSeq>(Reader, (Asn1F.AsnReader _Reader1, out valuesWithContextSeq _Item1) => valuesWithContextSeq.TryCreate(_Reader1, out _Item1), this.valuesWithContext, out this.valuesWithContext);
			if (!(this.valuesWithContext is null))
			{
				if (!(Asn1.Construct.CheckSize(this.valuesWithContext, _DefinedValues.valuesWithContextSize)))
					throw new Asn1F.AsnContentException("valuesWithContext out of bounds.");
			}

			this.values = DecodeIdentifiables<IATTRIBUTE_Type>(this.type, this._rawvalues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Attribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Attribute();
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
				if (!(this._rawvalues is null))
				{
					if (!(Asn1.Construct.CheckSize(this._rawvalues, _DefinedValues.valuesSize)))
						throw new Asn1F.AsnContentException("values out of bounds.");
				}
				WriteSetOf(Writer, EncodeIdentifiables(this.values, this._rawvalues, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
				if (!(this.valuesWithContext is null))
				{
					if (!(Asn1.Construct.CheckSize(this.valuesWithContext, _DefinedValues.valuesWithContextSize)))
						throw new Asn1F.AsnContentException("valuesWithContext out of bounds.");
				}
				if (!(this.valuesWithContext is null))
					WriteSetOf(Writer, this.valuesWithContext, (Asn1F.AsnWriter _Writer1, valuesWithContextSeq _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Attribute _Typed)) return false;
			if (this.GetType() == typeof(Attribute) && Object.GetType() != typeof(Attribute)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiables(this.values, this._rawvalues, _Typed.values, _Typed._rawvalues)) return false;
			if (!AreEqual(this.valuesWithContext, _Typed.valuesWithContext)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.valuesWithContext);
			return _Result;
		}
	}

	public partial class Context : Asn1.Construct
	{
		public Asn1.ObjectId contextType;
		public ICONTEXT_Type[] contextValues;
		public byte[][] _rawcontextValues;
		public bool? fallback = false;

		public static Context Create(Asn1F.AsnReader Reader)
		{
			Context _Result = new Context();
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
			this.contextType = ReadObjectId(Reader);
			this._rawcontextValues = ReadSetOf<byte[]>(Reader, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadEncoded(_Reader1, default, out _Item1));
			if (!(this._rawcontextValues is null))
			{
				if (!(Asn1.Construct.CheckSize(this._rawcontextValues, _DefinedValues.contextValuesSize)))
					throw new Asn1F.AsnContentException("contextValues out of bounds.");
			}
			TryReadBoolean(Reader, this.fallback, out this.fallback);

			this.contextValues = DecodeIdentifiables<ICONTEXT_Type>(this.contextType, this._rawcontextValues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Context _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Context();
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
				WriteObjectId(Writer, this.contextType);
				if (!(this._rawcontextValues is null))
				{
					if (!(Asn1.Construct.CheckSize(this._rawcontextValues, _DefinedValues.contextValuesSize)))
						throw new Asn1F.AsnContentException("contextValues out of bounds.");
				}
				WriteSetOf(Writer, EncodeIdentifiables(this.contextValues, this._rawcontextValues, Writer.RuleSet), (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteEncoded(_Writer1, _Item1));
				if (this.fallback.HasValue && !this.fallback.Value.Equals(false))
					WriteBoolean(Writer, this.fallback.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Context _Typed)) return false;
			if (this.GetType() == typeof(Context) && Object.GetType() != typeof(Context)) return Object.Equals(this);
			if (!AreEqual(this.contextType, _Typed.contextType)) return false;
			if (!AreEqualIdentifiables(this.contextValues, this._rawcontextValues, _Typed.contextValues, _Typed._rawcontextValues)) return false;
			if (!AreEqual(this.fallback, _Typed.fallback)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.contextType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fallback);
			return _Result;
		}
	}

	public partial class Name : MATCHING_RULE_AssertionType
	{
		public enum _Options
		{
			rdnSequence,
			dnsName,
			oid
		}

		public _Options _choice;
		public AttributeTypeAndValue[][] rdnSequence;
		public string dnsName;
		public Asn1.ObjectId oid;

		public static Name Create(Asn1F.AsnReader Reader)
		{
			Name _Result = new Name();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.rdnSequence = ReadSequenceOf<AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
					this._choice = _Options.rdnSequence;
					break;

				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.dnsName = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					this._choice = _Options.dnsName;
					break;

				case 6: // ObjectIdentifier
					this.oid = ReadObjectId(Reader);
					this._choice = _Options.oid;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Name _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 6:
				case 12:
				case 44:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new Name();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.rdnSequence:
					if (!(this.rdnSequence is null))
						WriteArray(Writer, this.rdnSequence, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
					break;

				case _Options.dnsName:
					if (!(this.dnsName is null))
						WriteString(Writer, this.dnsName, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.oid:
					if (!(this.oid is null))
						WriteObjectId(Writer, this.oid);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Name _Typed)) return false;
			if (this.GetType() == typeof(Name) && Object.GetType() != typeof(Name)) return Object.Equals(this);
			if (!AreEqual(this.rdnSequence, _Typed.rdnSequence)) return false;
			if (!AreEqual(this.dnsName, _Typed.dnsName)) return false;
			if (!AreEqual(this.oid, _Typed.oid)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.rdnSequence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dnsName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.oid);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.14.0":   // accessPointMatch
				case "2.5.14.3":   // supplierAndConsumersMatch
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

	public partial class DomainNameValue : ATTRIBUTE_Type, IMATCHING_RULE_AssertionType, ISYNTAX_NAME_Type
	{
		public string Value;

		public static DomainNameValue Create(Asn1F.AsnReader Reader)
		{
			DomainNameValue _Result = new DomainNameValue();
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
			if (!(Object is DomainNameValue _Typed)) return false;
			if (this.GetType() == typeof(DomainNameValue) && Object.GetType() != typeof(DomainNameValue)) return Object.Equals(this);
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
				case "2.5.4.100":   // dnsName
				case "2.5.13.74":   // dnsNameMatch
				case "2.5.40.9":   // dnsString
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

	public partial class DistinguishedNameValue : ATTRIBUTE_Type, IMATCHING_RULE_AssertionType, ISYNTAX_NAME_Type
	{
		public AttributeTypeAndValue[][] Value;

		public static DistinguishedNameValue Create(Asn1F.AsnReader Reader)
		{
			DistinguishedNameValue _Result = new DistinguishedNameValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out AttributeTypeAndValue[] _Item1) => TryReadSetOf<AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out AttributeTypeAndValue _Item2) => AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DistinguishedNameValue _Typed)) return false;
			if (this.GetType() == typeof(DistinguishedNameValue) && Object.GetType() != typeof(DistinguishedNameValue)) return Object.Equals(this);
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
				case "2.5.4.1":   // aliasedEntryName
				case "2.5.13.1":   // distinguishedNameMatch
				case "2.5.18.3":   // creatorsName
				case "2.5.18.4":   // modifiersName
				case "2.5.18.10":   // subschemaSubentryList
				case "2.5.18.11":   // accessControlSubentryList
				case "2.5.18.12":   // collectiveAttributeSubentryList
				case "2.5.18.13":   // contextDefaultSubentryList
				case "2.5.18.15":   // serviceAdminSubentryList
				case "2.5.18.21":   // pwdAdminSubentryList
				case "2.5.18.19":   // hierarchyParent
				case "2.5.18.20":   // hierarchyTop
				case "2.5.4.49":   // distinguishedName
				case "1.3.6.1.4.1.1466.115.121.1.12":   // dn
				case "1.3.6.1.4.1.1466.101.120.5":   // namingContexts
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

	public partial class AttributeTypeAndValue : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public IATTRIBUTE_Type @value;
		public byte[] _rawvalue;

		public static AttributeTypeAndValue Create(Asn1F.AsnReader Reader)
		{
			AttributeTypeAndValue _Result = new AttributeTypeAndValue();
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
			this._rawvalue = ReadEncoded(Reader);

			this.@value = DecodeIdentifiable<IATTRIBUTE_Type>(this.type, this._rawvalue, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AttributeTypeAndValue _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AttributeTypeAndValue();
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
				WriteEncoded(Writer, EncodeIdentifiable(this.@value, this._rawvalue, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AttributeTypeAndValue _Typed)) return false;
			if (this.GetType() == typeof(AttributeTypeAndValue) && Object.GetType() != typeof(AttributeTypeAndValue)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiable(this.@value, this._rawvalue, _Typed.@value, _Typed._rawvalue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			return _Result;
		}
	}

	public partial class OBJECT_CLASS : Asn1.Construct
	{
		public OBJECT_CLASS[] Superclasses;
		public ObjectClassKind? kind = ObjectClassKind.structural;
		public ATTRIBUTE[] MandatoryAttributes;
		public ATTRIBUTE[] OptionalAttributes;
		public string[] ldapName;
		public string ldapDesc;
		public Asn1.ObjectId id;

		public OBJECT_CLASS()
		{
		}

		public static OBJECT_CLASS Create(Asn1F.AsnReader Reader)
		{
			OBJECT_CLASS _Result = new OBJECT_CLASS();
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
			TryReadSequenceOf<OBJECT_CLASS>(Reader, (Asn1F.AsnReader _Reader1, out OBJECT_CLASS _Item1) => OBJECT_CLASS.TryCreate(_Reader1, out _Item1), this.Superclasses, out this.Superclasses);
			TryReadEnumeration<ObjectClassKind>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.kind, out this.kind);
			TryReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.MandatoryAttributes, out this.MandatoryAttributes);
			TryReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.OptionalAttributes, out this.OptionalAttributes);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.ldapName, out this.ldapName);
			if (!(this.ldapName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize3)))
					throw new Asn1F.AsnContentException("ldapName out of bounds.");
			}
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.ldapDesc, out this.ldapDesc);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OBJECT_CLASS _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new OBJECT_CLASS();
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
				if (!(this.Superclasses is null))
					WriteArray(Writer, this.Superclasses, (Asn1F.AsnWriter _Writer1, OBJECT_CLASS _Item1) => _Item1.Write(_Writer1));
				if (this.kind.HasValue && !this.kind.Value.Equals(ObjectClassKind.structural))
					WriteEnumeration(Writer, this.kind.Value);
				if (!(this.MandatoryAttributes is null))
					WriteArray(Writer, this.MandatoryAttributes, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.OptionalAttributes is null))
					WriteArray(Writer, this.OptionalAttributes, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.ldapName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize3)))
						throw new Asn1F.AsnContentException("ldapName out of bounds.");
				}
				if (!(this.ldapName is null))
					WriteArray(Writer, this.ldapName, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
				if (!(this.ldapDesc is null))
					WriteString(Writer, this.ldapDesc, Asn1F.UniversalTagNumber.UTF8String);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is OBJECT_CLASS _Typed)) return false;
			if (this.GetType() == typeof(OBJECT_CLASS) && Object.GetType() != typeof(OBJECT_CLASS)) return Object.Equals(this);
			if (!AreEqual(this.Superclasses, _Typed.Superclasses)) return false;
			if (!AreEqual(this.kind, _Typed.kind)) return false;
			if (!AreEqual(this.MandatoryAttributes, _Typed.MandatoryAttributes)) return false;
			if (!AreEqual(this.OptionalAttributes, _Typed.OptionalAttributes)) return false;
			if (!AreEqual(this.ldapName, _Typed.ldapName)) return false;
			if (!AreEqual(this.ldapDesc, _Typed.ldapDesc)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Superclasses);
			_Result ^= _Result << 5 ^ CalcHashCode(this.kind);
			_Result ^= _Result << 5 ^ CalcHashCode(this.MandatoryAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.OptionalAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapDesc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public enum ObjectClassKind
	{
		@abstract = 0,
		structural = 1,
		auxiliary = 2
	}

	public partial class top : OBJECT_CLASS
	{
		public top()
		{
			this.kind = ObjectClassKind.@abstract;
			this.MandatoryAttributes = new ATTRIBUTE[] { new objectClass() };
			this.ldapName = new string[] { "top" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc_top;
		}

		public new static top Create(Asn1F.AsnReader Reader)
		{
			top _Result = new top();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out top _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new top();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ATTRIBUTE : Asn1.Construct
	{
		public ATTRIBUTE derivation;
		public object Type;
		public MATCHING_RULE equality_match;
		public MATCHING_RULE ordering_match;
		public MATCHING_RULE substrings_match;
		public bool? single_valued = false;
		public bool? collective = false;
		public bool? dummy = false;
		public bool? no_user_modification = false;
		public AttributeUsage? usage = AttributeUsage.userApplications;
		public Asn1.ObjectId ldapSyntax;
		public string[] ldapName;
		public string ldapDesc;
		public bool? obsolete = false;
		public Asn1.ObjectId id;

		public ATTRIBUTE()
		{
		}

		public static ATTRIBUTE Create(Asn1F.AsnReader Reader)
		{
			ATTRIBUTE _Result = new ATTRIBUTE();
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
			ATTRIBUTE.TryCreate(Reader, out this.derivation);
			TryReadAny(Reader, this.Type, out this.Type);
			MATCHING_RULE.TryCreate(Reader, out this.equality_match);
			MATCHING_RULE.TryCreate(Reader, out this.ordering_match);
			MATCHING_RULE.TryCreate(Reader, out this.substrings_match);
			TryReadBoolean(Reader, this.single_valued, out this.single_valued);
			TryReadBoolean(Reader, this.collective, out this.collective);
			TryReadBoolean(Reader, this.dummy, out this.dummy);
			TryReadBoolean(Reader, this.no_user_modification, out this.no_user_modification);
			TryReadEnumeration<AttributeUsage>(Reader, Asn1F.UniversalTagNumber.Enumerated, this.usage, out this.usage);
			TryReadObjectId(Reader, this.ldapSyntax, out this.ldapSyntax);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.ldapName, out this.ldapName);
			if (!(this.ldapName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize2)))
					throw new Asn1F.AsnContentException("ldapName out of bounds.");
			}
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.ldapDesc, out this.ldapDesc);
			TryReadBoolean(Reader, this.obsolete, out this.obsolete);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ATTRIBUTE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ATTRIBUTE();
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
				if (!(this.derivation is null))
					this.derivation.Write(Writer);
				if (!(this.Type is null))
					WriteAny(Writer, this.Type);
				if (!(this.equality_match is null))
					this.equality_match.Write(Writer);
				if (!(this.ordering_match is null))
					this.ordering_match.Write(Writer);
				if (!(this.substrings_match is null))
					this.substrings_match.Write(Writer);
				if (this.single_valued.HasValue && !this.single_valued.Value.Equals(false))
					WriteBoolean(Writer, this.single_valued.Value);
				if (this.collective.HasValue && !this.collective.Value.Equals(false))
					WriteBoolean(Writer, this.collective.Value);
				if (this.dummy.HasValue && !this.dummy.Value.Equals(false))
					WriteBoolean(Writer, this.dummy.Value);
				if (this.no_user_modification.HasValue && !this.no_user_modification.Value.Equals(false))
					WriteBoolean(Writer, this.no_user_modification.Value);
				if (this.usage.HasValue && !this.usage.Value.Equals(AttributeUsage.userApplications))
					WriteEnumeration(Writer, this.usage.Value);
				if (!(this.ldapSyntax is null))
					WriteObjectId(Writer, this.ldapSyntax);
				if (!(this.ldapName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize2)))
						throw new Asn1F.AsnContentException("ldapName out of bounds.");
				}
				if (!(this.ldapName is null))
					WriteArray(Writer, this.ldapName, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
				if (!(this.ldapDesc is null))
					WriteString(Writer, this.ldapDesc, Asn1F.UniversalTagNumber.UTF8String);
				if (this.obsolete.HasValue && !this.obsolete.Value.Equals(false))
					WriteBoolean(Writer, this.obsolete.Value);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ATTRIBUTE _Typed)) return false;
			if (this.GetType() == typeof(ATTRIBUTE) && Object.GetType() != typeof(ATTRIBUTE)) return Object.Equals(this);
			if (!AreEqual(this.derivation, _Typed.derivation)) return false;
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			if (!AreEqual(this.equality_match, _Typed.equality_match)) return false;
			if (!AreEqual(this.ordering_match, _Typed.ordering_match)) return false;
			if (!AreEqual(this.substrings_match, _Typed.substrings_match)) return false;
			if (!AreEqual(this.single_valued, _Typed.single_valued)) return false;
			if (!AreEqual(this.collective, _Typed.collective)) return false;
			if (!AreEqual(this.dummy, _Typed.dummy)) return false;
			if (!AreEqual(this.no_user_modification, _Typed.no_user_modification)) return false;
			if (!AreEqual(this.usage, _Typed.usage)) return false;
			if (!AreEqual(this.ldapSyntax, _Typed.ldapSyntax)) return false;
			if (!AreEqual(this.ldapName, _Typed.ldapName)) return false;
			if (!AreEqual(this.ldapDesc, _Typed.ldapDesc)) return false;
			if (!AreEqual(this.obsolete, _Typed.obsolete)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.derivation);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.equality_match);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ordering_match);
			_Result ^= _Result << 5 ^ CalcHashCode(this.substrings_match);
			_Result ^= _Result << 5 ^ CalcHashCode(this.single_valued);
			_Result ^= _Result << 5 ^ CalcHashCode(this.collective);
			_Result ^= _Result << 5 ^ CalcHashCode(this.dummy);
			_Result ^= _Result << 5 ^ CalcHashCode(this.no_user_modification);
			_Result ^= _Result << 5 ^ CalcHashCode(this.usage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapSyntax);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapDesc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.obsolete);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface IATTRIBUTE_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ATTRIBUTE_Type : Asn1.IdentifiableType, IATTRIBUTE_Type
	{
	}

	[Asn1.Extensible]
	public enum AttributeUsage
	{
		userApplications = 0,
		directoryOperation = 1,
		distributedOperation = 2,
		dSAOperation = 3
	}

	public partial class objectClass : ATTRIBUTE
	{
		public partial class TypeValue : ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadObjectId(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteObjectId(Writer, this.Value);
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
					case "2.5.4.0":   // objectClass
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

		public objectClass()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "objectClass" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at_objectClass;
		}

		public new static objectClass Create(Asn1F.AsnReader Reader)
		{
			objectClass _Result = new objectClass();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out objectClass _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new objectClass();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class MATCHING_RULE : Asn1.Construct
	{
		public MATCHING_RULE[] ParentMatchingRules;
		public object AssertionType;
		public ATTRIBUTE uniqueMatchIndicator;
		public Asn1.ObjectId ldapSyntax;
		public string[] ldapName;
		public string ldapDesc;
		public Asn1.ObjectId id;

		public MATCHING_RULE()
		{
		}

		public static MATCHING_RULE Create(Asn1F.AsnReader Reader)
		{
			MATCHING_RULE _Result = new MATCHING_RULE();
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
			TryReadSequenceOf<MATCHING_RULE>(Reader, (Asn1F.AsnReader _Reader1, out MATCHING_RULE _Item1) => MATCHING_RULE.TryCreate(_Reader1, out _Item1), this.ParentMatchingRules, out this.ParentMatchingRules);
			TryReadAny(Reader, this.AssertionType, out this.AssertionType);
			ATTRIBUTE.TryCreate(Reader, out this.uniqueMatchIndicator);
			TryReadObjectId(Reader, this.ldapSyntax, out this.ldapSyntax);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.ldapName, out this.ldapName);
			if (!(this.ldapName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize)))
					throw new Asn1F.AsnContentException("ldapName out of bounds.");
			}
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.ldapDesc, out this.ldapDesc);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MATCHING_RULE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MATCHING_RULE();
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
				if (!(this.ParentMatchingRules is null))
					WriteArray(Writer, this.ParentMatchingRules, (Asn1F.AsnWriter _Writer1, MATCHING_RULE _Item1) => _Item1.Write(_Writer1));
				if (!(this.AssertionType is null))
					WriteAny(Writer, this.AssertionType);
				if (!(this.uniqueMatchIndicator is null))
					this.uniqueMatchIndicator.Write(Writer);
				if (!(this.ldapSyntax is null))
					WriteObjectId(Writer, this.ldapSyntax);
				if (!(this.ldapName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize)))
						throw new Asn1F.AsnContentException("ldapName out of bounds.");
				}
				if (!(this.ldapName is null))
					WriteArray(Writer, this.ldapName, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
				if (!(this.ldapDesc is null))
					WriteString(Writer, this.ldapDesc, Asn1F.UniversalTagNumber.UTF8String);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MATCHING_RULE _Typed)) return false;
			if (this.GetType() == typeof(MATCHING_RULE) && Object.GetType() != typeof(MATCHING_RULE)) return Object.Equals(this);
			if (!AreEqual(this.ParentMatchingRules, _Typed.ParentMatchingRules)) return false;
			if (!AreEqual(this.AssertionType, _Typed.AssertionType)) return false;
			if (!AreEqual(this.uniqueMatchIndicator, _Typed.uniqueMatchIndicator)) return false;
			if (!AreEqual(this.ldapSyntax, _Typed.ldapSyntax)) return false;
			if (!AreEqual(this.ldapName, _Typed.ldapName)) return false;
			if (!AreEqual(this.ldapDesc, _Typed.ldapDesc)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ParentMatchingRules);
			_Result ^= _Result << 5 ^ CalcHashCode(this.AssertionType);
			_Result ^= _Result << 5 ^ CalcHashCode(this.uniqueMatchIndicator);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapSyntax);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapDesc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface IMATCHING_RULE_AssertionType : Asn1.IIdentifiableType
	{
	}

	public abstract partial class MATCHING_RULE_AssertionType : Asn1.IdentifiableType, IMATCHING_RULE_AssertionType
	{
	}

	public partial class objectIdentifierMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : MATCHING_RULE_AssertionType
		{
			public Asn1.ObjectId Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadObjectId(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteObjectId(Writer, this.Value);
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
					case "2.5.13.0":   // objectIdentifierMatch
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

		public objectIdentifierMatch()
		{
			this.AssertionType = default(Asn1.ObjectId);
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "objectIdentifierMatch" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr_objectIdentifierMatch;
		}

		public new static objectIdentifierMatch Create(Asn1F.AsnReader Reader)
		{
			objectIdentifierMatch _Result = new objectIdentifierMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out objectIdentifierMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new objectIdentifierMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class NAME_FORM : Asn1.Construct
	{
		public OBJECT_CLASS namedObjectClass;
		public ATTRIBUTE[] MandatoryAttributes;
		public ATTRIBUTE[] OptionalAttributes;
		public string[] ldapName;
		public string ldapDesc;
		public Asn1.ObjectId id;

		public NAME_FORM()
		{
		}

		public static NAME_FORM Create(Asn1F.AsnReader Reader)
		{
			NAME_FORM _Result = new NAME_FORM();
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
			this.namedObjectClass = OBJECT_CLASS.Create(Reader);
			this.MandatoryAttributes = ReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1));
			TryReadSequenceOf<ATTRIBUTE>(Reader, (Asn1F.AsnReader _Reader1, out ATTRIBUTE _Item1) => ATTRIBUTE.TryCreate(_Reader1, out _Item1), this.OptionalAttributes, out this.OptionalAttributes);
			TryReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1), this.ldapName, out this.ldapName);
			if (!(this.ldapName is null))
			{
				if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize4)))
					throw new Asn1F.AsnContentException("ldapName out of bounds.");
			}
			TryReadString(Reader, Asn1F.UniversalTagNumber.UTF8String, this.ldapDesc, out this.ldapDesc);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NAME_FORM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new NAME_FORM();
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
				this.namedObjectClass.Write(Writer);
				WriteArray(Writer, this.MandatoryAttributes, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.OptionalAttributes is null))
					WriteArray(Writer, this.OptionalAttributes, (Asn1F.AsnWriter _Writer1, ATTRIBUTE _Item1) => _Item1.Write(_Writer1));
				if (!(this.ldapName is null))
				{
					if (!(Asn1.Construct.CheckSize(this.ldapName, _DefinedValues.ldapNameSize4)))
						throw new Asn1F.AsnContentException("ldapName out of bounds.");
				}
				if (!(this.ldapName is null))
					WriteArray(Writer, this.ldapName, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
				if (!(this.ldapDesc is null))
					WriteString(Writer, this.ldapDesc, Asn1F.UniversalTagNumber.UTF8String);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NAME_FORM _Typed)) return false;
			if (this.GetType() == typeof(NAME_FORM) && Object.GetType() != typeof(NAME_FORM)) return Object.Equals(this);
			if (!AreEqual(this.namedObjectClass, _Typed.namedObjectClass)) return false;
			if (!AreEqual(this.MandatoryAttributes, _Typed.MandatoryAttributes)) return false;
			if (!AreEqual(this.OptionalAttributes, _Typed.OptionalAttributes)) return false;
			if (!AreEqual(this.ldapName, _Typed.ldapName)) return false;
			if (!AreEqual(this.ldapDesc, _Typed.ldapDesc)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.namedObjectClass);
			_Result ^= _Result << 5 ^ CalcHashCode(this.MandatoryAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.OptionalAttributes);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapName);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapDesc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public partial class CONTEXT : Asn1.Construct
	{
		public object Type;
		public object defaultValue;
		public object Assertion;
		public bool? absentMatch = true;
		public Asn1.ObjectId id;

		public CONTEXT()
		{
		}

		public static CONTEXT Create(Asn1F.AsnReader Reader)
		{
			CONTEXT _Result = new CONTEXT();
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
			this.Type = ReadAny(Reader);
			TryReadAny(Reader, this.defaultValue, out this.defaultValue);
			TryReadAny(Reader, this.Assertion, out this.Assertion);
			TryReadBoolean(Reader, this.absentMatch, out this.absentMatch);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CONTEXT _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CONTEXT();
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
				WriteAny(Writer, this.Type);
				if (!(this.defaultValue is null))
					WriteAny(Writer, this.defaultValue);
				if (!(this.Assertion is null))
					WriteAny(Writer, this.Assertion);
				if (this.absentMatch.HasValue && !this.absentMatch.Value.Equals(true))
					WriteBoolean(Writer, this.absentMatch.Value);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CONTEXT _Typed)) return false;
			if (this.GetType() == typeof(CONTEXT) && Object.GetType() != typeof(CONTEXT)) return Object.Equals(this);
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			if (!AreEqual(this.defaultValue, _Typed.defaultValue)) return false;
			if (!AreEqual(this.Assertion, _Typed.Assertion)) return false;
			if (!AreEqual(this.absentMatch, _Typed.absentMatch)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.defaultValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Assertion);
			_Result ^= _Result << 5 ^ CalcHashCode(this.absentMatch);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface ICONTEXT_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class CONTEXT_Type : Asn1.IdentifiableType, ICONTEXT_Type
	{
	}

	public interface ICONTEXT_Assertion : Asn1.IIdentifiableType
	{
	}

	public abstract partial class CONTEXT_Assertion : Asn1.IdentifiableType, ICONTEXT_Assertion
	{
	}

	public partial class SYNTAX_NAME : Asn1.Construct
	{
		public string ldapDesc;
		public object Type;
		public Asn1.ObjectId id;

		public SYNTAX_NAME()
		{
		}

		public static SYNTAX_NAME Create(Asn1F.AsnReader Reader)
		{
			SYNTAX_NAME _Result = new SYNTAX_NAME();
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
			this.ldapDesc = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
			TryReadAny(Reader, this.Type, out this.Type);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SYNTAX_NAME _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SYNTAX_NAME();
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
				WriteString(Writer, this.ldapDesc, Asn1F.UniversalTagNumber.UTF8String);
				if (!(this.Type is null))
					WriteAny(Writer, this.Type);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SYNTAX_NAME _Typed)) return false;
			if (this.GetType() == typeof(SYNTAX_NAME) && Object.GetType() != typeof(SYNTAX_NAME)) return Object.Equals(this);
			if (!AreEqual(this.ldapDesc, _Typed.ldapDesc)) return false;
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.ldapDesc);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface ISYNTAX_NAME_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class SYNTAX_NAME_Type : Asn1.IdentifiableType, ISYNTAX_NAME_Type
	{
	}

	public partial class UnboundedDirectoryString : ATTRIBUTE_Type, IMATCHING_RULE_AssertionType, ISYNTAX_NAME_Type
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

		public static UnboundedDirectoryString Create(Asn1F.AsnReader Reader)
		{
			UnboundedDirectoryString _Result = new UnboundedDirectoryString();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out UnboundedDirectoryString _Result)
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

			_Result = new UnboundedDirectoryString();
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
			if (!(Object is UnboundedDirectoryString _Typed)) return false;
			if (this.GetType() == typeof(UnboundedDirectoryString) && Object.GetType() != typeof(UnboundedDirectoryString)) return Object.Equals(this);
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.41":   // name
				case "2.5.4.3":   // commonName
				case "2.5.13.2":   // caseIgnoreMatch
				case "1.3.6.1.4.1.1466.115.121.1.15":   // directoryString
				case "2.5.4.2":   // knowledgeInformation
				case "2.5.4.4":   // surname
				case "2.5.4.42":   // givenName
				case "2.5.4.43":   // initials
				case "2.5.4.44":   // generationQualifier
				case "2.5.4.65":   // pseudonym
				case "2.5.4.7":   // localityName
				case "2.5.4.8":   // stateOrProvinceName
				case "2.5.4.9":   // streetAddress
				case "2.5.4.51":   // houseIdentifier
				case "2.5.4.10":   // organizationName
				case "2.5.4.11":   // organizationalUnitName
				case "2.5.4.12":   // title
				case "2.5.4.97":   // organizationIdentifier
				case "2.5.4.13":   // description
				case "2.5.4.15":   // businessCategory
				case "2.5.4.17":   // postalCode
				case "2.5.4.18":   // postOfficeBox
				case "2.5.4.19":   // physicalDeliveryOfficeName
				case "2.5.4.54":   // dmdName
				case "0.9.2342.19200300.100.1.1":   // uid
				case "2.5.13.5":   // caseExactMatch
				case "2.5.13.6":   // caseExactOrderingMatch
				case "2.5.13.3":   // caseIgnoreOrderingMatch
				case "2.5.13.41":   // storedPrefixMatch
				case "2.5.13.31":   // directoryStringFirstComponentMatch
				case "2.5.13.32":   // wordMatch
				case "2.5.13.33":   // keywordMatch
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

	public partial class name : ATTRIBUTE
	{
		public name()
		{
			this.Type = new UnboundedDirectoryString();
			this.equality_match = new caseIgnoreMatch();
			this.substrings_match = new caseIgnoreSubstringsMatch();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "name" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at_name;
		}

		public new static name Create(Asn1F.AsnReader Reader)
		{
			name _Result = new name();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out name _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new name();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class commonName : ATTRIBUTE
	{
		public commonName()
		{
			this.derivation = new name();
			this.Type = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "cn", "commonName" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at_commonName;
		}

		public new static commonName Create(Asn1F.AsnReader Reader)
		{
			commonName _Result = new commonName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out commonName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new commonName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dnsName : ATTRIBUTE
	{
		public dnsName()
		{
			this.Type = default(string);
			this.equality_match = new dnsNameMatch();
			this.ldapSyntax = new dnsString().id;
			this.ldapName = new string[] { "DNS name" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at_dnsName;
		}

		public new static dnsName Create(Asn1F.AsnReader Reader)
		{
			dnsName _Result = new dnsName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dnsName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dnsName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dnsNameMatch : MATCHING_RULE
	{
		public dnsNameMatch()
		{
			this.AssertionType = default(string);
			this.ldapSyntax = new dnsString().id;
			this.ldapName = new string[] { "dnsNameMatch" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr_dnsNameMatch;
		}

		public new static dnsNameMatch Create(Asn1F.AsnReader Reader)
		{
			dnsNameMatch _Result = new dnsNameMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dnsNameMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dnsNameMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dnsString : SYNTAX_NAME
	{
		public dnsString()
		{
			this.ldapDesc = "DNS Name String";
			this.Type = default(string);
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx_dnsString;
		}

		public new static dnsString Create(Asn1F.AsnReader Reader)
		{
			dnsString _Result = new dnsString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dnsString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dnsString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class objectIdentifier : ATTRIBUTE
	{
		public partial class TypeValue : ATTRIBUTE_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadObjectId(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteObjectId(Writer, this.Value);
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
					case "2.5.4.106":   // objectIdentifier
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

		public objectIdentifier()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "Object Identifier" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at_objectIdentifier;
		}

		public new static objectIdentifier Create(Asn1F.AsnReader Reader)
		{
			objectIdentifier _Result = new objectIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out objectIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new objectIdentifier();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PresentationAddress : ATTRIBUTE_Type, IMATCHING_RULE_AssertionType, ISYNTAX_NAME_Type
	{
		public byte[] pSelector;
		public byte[] sSelector;
		public byte[] tSelector;
		public byte[][] nAddresses;

		public static PresentationAddress Create(Asn1F.AsnReader Reader)
		{
			PresentationAddress _Result = new PresentationAddress();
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
			TryReadOctetStringExplicit(Reader, 0, this.pSelector, out this.pSelector);
			TryReadOctetStringExplicit(Reader, 1, this.sSelector, out this.sSelector);
			TryReadOctetStringExplicit(Reader, 2, this.tSelector, out this.tSelector);
			this.nAddresses = ReadArrayExplicit<byte[]>(Reader, 3, (Asn1F.AsnReader _Reader1, out byte[] _Item1) => TryReadOctetString(_Reader1, default, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.nAddresses, _DefinedValues.nAddressesSize)))
				throw new Asn1F.AsnContentException("nAddresses out of bounds.");
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PresentationAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PresentationAddress();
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
				if (!(this.pSelector is null))
					WriteOctetStringExplicit(Writer, 0, this.pSelector);
				if (!(this.sSelector is null))
					WriteOctetStringExplicit(Writer, 1, this.sSelector);
				if (!(this.tSelector is null))
					WriteOctetStringExplicit(Writer, 2, this.tSelector);
				if (!(Asn1.Construct.CheckSize(this.nAddresses, _DefinedValues.nAddressesSize)))
					throw new Asn1F.AsnContentException("nAddresses out of bounds.");
				WriteSetOfExplicit(Writer, 3, this.nAddresses, (Asn1F.AsnWriter _Writer1, byte[] _Item1) => WriteOctetString(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PresentationAddress _Typed)) return false;
			if (this.GetType() == typeof(PresentationAddress) && Object.GetType() != typeof(PresentationAddress)) return Object.Equals(this);
			if (!AreEqual(this.pSelector, _Typed.pSelector)) return false;
			if (!AreEqual(this.sSelector, _Typed.sSelector)) return false;
			if (!AreEqual(this.tSelector, _Typed.tSelector)) return false;
			if (!AreEqual(this.nAddresses, _Typed.nAddresses)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.pSelector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.sSelector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.tSelector);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nAddresses);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.29":   // presentationAddress
				case "2.5.13.22":   // presentationAddressMatch
				case "1.3.6.1.4.1.1466.115.121.1.43":   // presentationAddr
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

	public partial class caseIgnoreMatch : MATCHING_RULE
	{
		public caseIgnoreMatch()
		{
			this.AssertionType = new UnboundedDirectoryString();
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "caseIgnoreMatch" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr_caseIgnoreMatch;
		}

		public new static caseIgnoreMatch Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreMatch _Result = new caseIgnoreMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class caseIgnoreSubstringsMatch : MATCHING_RULE
	{
		public caseIgnoreSubstringsMatch()
		{
			this.AssertionType = default(SubstringAssertionChoice[]);
			this.ldapSyntax = new substringAssertion().id;
			this.ldapName = new string[] { "caseIgnoreSubstringsMatch" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr_caseIgnoreSubstringsMatch;
		}

		public new static caseIgnoreSubstringsMatch Create(Asn1F.AsnReader Reader)
		{
			caseIgnoreSubstringsMatch _Result = new caseIgnoreSubstringsMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out caseIgnoreSubstringsMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new caseIgnoreSubstringsMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SubstringAssertionChoice : Asn1.Construct
	{
		public enum _Options
		{
			initial,
			any,
			final,
			control
		}

		public _Options _choice;
		public UnboundedDirectoryString initial;
		public UnboundedDirectoryString any;
		public UnboundedDirectoryString final;
		public Attribute control;

		public static SubstringAssertionChoice Create(Asn1F.AsnReader Reader)
		{
			SubstringAssertionChoice _Result = new SubstringAssertionChoice();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 160: // CONTEXT SPECIFIC [0], constructed
					this.initial = ReadConstructExplicit<UnboundedDirectoryString>(Reader, 0);
					this._choice = _Options.initial;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.any = ReadConstructExplicit<UnboundedDirectoryString>(Reader, 1);
					this._choice = _Options.any;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.final = ReadConstructExplicit<UnboundedDirectoryString>(Reader, 2);
					this._choice = _Options.final;
					break;

				case 48: // SequenceOf, constructed
					this.control = Attribute.Create(Reader);
					this._choice = _Options.control;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubstringAssertionChoice _Result)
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

			_Result = new SubstringAssertionChoice();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.initial:
					if (!(this.initial is null))
						WriteConstructExplicit(Writer, 0, this.initial);
					break;

				case _Options.any:
					if (!(this.any is null))
						WriteConstructExplicit(Writer, 1, this.any);
					break;

				case _Options.final:
					if (!(this.final is null))
						WriteConstructExplicit(Writer, 2, this.final);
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
			if (!(Object is SubstringAssertionChoice _Typed)) return false;
			if (this.GetType() == typeof(SubstringAssertionChoice) && Object.GetType() != typeof(SubstringAssertionChoice)) return Object.Equals(this);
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

	public partial class SubstringAssertionValue : MATCHING_RULE_AssertionType, ISYNTAX_NAME_Type
	{
		public SubstringAssertionChoice[] Value;

		public static SubstringAssertionValue Create(Asn1F.AsnReader Reader)
		{
			SubstringAssertionValue _Result = new SubstringAssertionValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<SubstringAssertionChoice>(Reader, (Asn1F.AsnReader _Reader1, out SubstringAssertionChoice _Item1) => SubstringAssertionChoice.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, SubstringAssertionChoice _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubstringAssertionValue _Typed)) return false;
			if (this.GetType() == typeof(SubstringAssertionValue) && Object.GetType() != typeof(SubstringAssertionValue)) return Object.Equals(this);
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
				case "2.5.13.4":   // caseIgnoreSubstringsMatch
				case "1.3.6.1.4.1.1466.115.121.1.58":   // substringAssertion
				case "2.5.13.7":   // caseExactSubstringsMatch
				case "2.5.13.10":   // numericStringSubstringsMatch
				case "2.5.13.12":   // caseIgnoreListSubstringsMatch
				case "2.5.13.21":   // telephoneNumberSubstringsMatch
				case "2.5.13.64":   // facsimileNumberSubstringsMatch
				case "2.5.13.48":   // generalWordMatch
				case "1.3.6.1.4.1.1466.109.114.2":   // caseIgnoreIA5SubstringsMatch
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

	public partial class integerMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : MATCHING_RULE_AssertionType
		{
			public System.Numerics.BigInteger Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadInteger(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteInteger(Writer, this.Value);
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
					case "2.5.13.14":   // integerMatch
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

		public integerMatch()
		{
			this.AssertionType = default(System.Numerics.BigInteger);
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "integerMatch" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr_integerMatch;
		}

		public new static integerMatch Create(Asn1F.AsnReader Reader)
		{
			integerMatch _Result = new integerMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out integerMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new integerMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class octetStringMatch : MATCHING_RULE
	{
		public partial class AssertionTypeValue : MATCHING_RULE_AssertionType
		{
			public byte[] Value;

			public static AssertionTypeValue Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeValue _Result = new AssertionTypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadOctetString(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteOctetString(Writer, this.Value);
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
					case "2.5.13.17":   // octetStringMatch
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

		public octetStringMatch()
		{
			this.AssertionType = default(byte[]);
			this.ldapSyntax = new octetString().id;
			this.ldapName = new string[] { "octetStringMatch" };
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr_octetStringMatch;
		}

		public new static octetStringMatch Create(Asn1F.AsnReader Reader)
		{
			octetStringMatch _Result = new octetStringMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out octetStringMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new octetStringMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class directoryString : SYNTAX_NAME
	{
		public directoryString()
		{
			this.ldapDesc = "Directory String";
			this.Type = new UnboundedDirectoryString();
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx_directoryString;
		}

		public new static directoryString Create(Asn1F.AsnReader Reader)
		{
			directoryString _Result = new directoryString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out directoryString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new directoryString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class integer : SYNTAX_NAME
	{
		public partial class TypeValue : SYNTAX_NAME_Type
		{
			public System.Numerics.BigInteger Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadInteger(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteInteger(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.27":   // integer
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

		public integer()
		{
			this.ldapDesc = "INTEGER";
			this.Type = default(System.Numerics.BigInteger);
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx_integer;
		}

		public new static integer Create(Asn1F.AsnReader Reader)
		{
			integer _Result = new integer();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out integer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new integer();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class oid : SYNTAX_NAME
	{
		public partial class TypeValue : SYNTAX_NAME_Type
		{
			public Asn1.ObjectId Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadObjectId(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteObjectId(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.38":   // oid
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

		public oid()
		{
			this.ldapDesc = "OID";
			this.Type = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx_oid;
		}

		public new static oid Create(Asn1F.AsnReader Reader)
		{
			oid _Result = new oid();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out oid _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new oid();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class octetString : SYNTAX_NAME
	{
		public partial class TypeValue : SYNTAX_NAME_Type
		{
			public byte[] Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadOctetString(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteOctetString(Writer, this.Value);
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
					case "1.3.6.1.4.1.1466.115.121.1.40":   // octetString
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

		public octetString()
		{
			this.ldapDesc = "Octet String";
			this.Type = default(byte[]);
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx_octetString;
		}

		public new static octetString Create(Asn1F.AsnReader Reader)
		{
			octetString _Result = new octetString();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out octetString _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new octetString();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class substringAssertion : SYNTAX_NAME
	{
		public substringAssertion()
		{
			this.ldapDesc = "Substring Assertion";
			this.Type = default(SubstringAssertionChoice[]);
			this.id = Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx_substringAssertion;
		}

		public new static substringAssertion Create(Asn1F.AsnReader Reader)
		{
			substringAssertion _Result = new substringAssertion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out substringAssertion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new substringAssertion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class TimeSpecification : CONTEXT_Type, Waher.Security.PKCS.Certificates.AuthenticationFramework.IEXTENSION_ExtnType
	{
		public partial class timeChoice : Asn1.Construct
		{
			public partial class absoluteSeq : Asn1.Construct
			{
				public System.DateTimeOffset? startTime;
				public System.DateTimeOffset? endTime;

				public static absoluteSeq Create(Asn1F.AsnReader Reader)
				{
					absoluteSeq _Result = new absoluteSeq();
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
					TryReadGeneralizedTimeExplicit(Reader, 0, this.startTime, out this.startTime);
					TryReadGeneralizedTimeExplicit(Reader, 1, this.endTime, out this.endTime);
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out absoluteSeq _Result)
				{
					if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
					{
						_Result = null;
						return false;
					}

					_Result = new absoluteSeq();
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
						if (this.startTime.HasValue)
							WriteGeneralizedTimeExplicit(Writer, 0, this.startTime.Value);
						if (this.endTime.HasValue)
							WriteGeneralizedTimeExplicit(Writer, 1, this.endTime.Value);
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is absoluteSeq _Typed)) return false;
					if (this.GetType() == typeof(absoluteSeq) && Object.GetType() != typeof(absoluteSeq)) return Object.Equals(this);
					if (!AreEqual(this.startTime, _Typed.startTime)) return false;
					if (!AreEqual(this.endTime, _Typed.endTime)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.startTime);
					_Result ^= _Result << 5 ^ CalcHashCode(this.endTime);
					return _Result;
				}
			}

			public enum _Options
			{
				absolute,
				periodic
			}

			public _Options _choice;
			public absoluteSeq absolute;
			public Period[] periodic;

			public static timeChoice Create(Asn1F.AsnReader Reader)
			{
				timeChoice _Result = new timeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 48: // SequenceOf, constructed
						this.absolute = absoluteSeq.Create(Reader);
						this._choice = _Options.absolute;
						break;

					case 49: // Set, constructed
						this.periodic = ReadSetOf<Period>(Reader, (Asn1F.AsnReader _Reader1, out Period _Item1) => Period.TryCreate(_Reader1, out _Item1));
						if (!(Asn1.Construct.CheckSize(this.periodic, _DefinedValues.periodicSize)))
							throw new Asn1F.AsnContentException("periodic out of bounds.");
						this._choice = _Options.periodic;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out timeChoice _Result)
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

				_Result = new timeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.absolute:
						if (!(this.absolute is null))
							this.absolute.Write(Writer);
						break;

					case _Options.periodic:
						if (!(Asn1.Construct.CheckSize(this.periodic, _DefinedValues.periodicSize)))
							throw new Asn1F.AsnContentException("periodic out of bounds.");
						if (!(this.periodic is null))
							WriteSetOf(Writer, this.periodic, (Asn1F.AsnWriter _Writer1, Period _Item1) => _Item1.Write(_Writer1));
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is timeChoice _Typed)) return false;
				if (this.GetType() == typeof(timeChoice) && Object.GetType() != typeof(timeChoice)) return Object.Equals(this);
				if (!AreEqual(this.absolute, _Typed.absolute)) return false;
				if (!AreEqual(this.periodic, _Typed.periodic)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.absolute);
				_Result ^= _Result << 5 ^ CalcHashCode(this.periodic);
				return _Result;
			}
		}

		public timeChoice time;
		public bool? notThisTime = false;
		public System.Numerics.BigInteger? timeZone;

		public static TimeSpecification Create(Asn1F.AsnReader Reader)
		{
			TimeSpecification _Result = new TimeSpecification();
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
			this.time = timeChoice.Create(Reader);
			TryReadBoolean(Reader, this.notThisTime, out this.notThisTime);
			TryReadInteger(Reader, this.timeZone, out this.timeZone);
			if (!(this.timeZone is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.timeZone, _DefinedValues.timeZoneInSet)))
					throw new Asn1F.AsnContentException("timeZone out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TimeSpecification _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TimeSpecification();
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
				this.time.Write(Writer);
				if (this.notThisTime.HasValue && !this.notThisTime.Value.Equals(false))
					WriteBoolean(Writer, this.notThisTime.Value);
				if (!(this.timeZone is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.timeZone, _DefinedValues.timeZoneInSet)))
						throw new Asn1F.AsnContentException("timeZone out of bounds.");
				}
				if (this.timeZone.HasValue)
					WriteInteger(Writer, this.timeZone.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TimeSpecification _Typed)) return false;
			if (this.GetType() == typeof(TimeSpecification) && Object.GetType() != typeof(TimeSpecification)) return Object.Equals(this);
			if (!AreEqual(this.time, _Typed.time)) return false;
			if (!AreEqual(this.notThisTime, _Typed.notThisTime)) return false;
			if (!AreEqual(this.timeZone, _Typed.timeZone)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.time);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notThisTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.timeZone);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.31.1":   // temporalContext
				case "2.5.29.43":   // timeSpecification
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

	public partial class Period : Asn1.Construct
	{
		public partial class daysChoice : Asn1.Construct
		{
			[System.Flags]
			public enum bitDayEnum
			{
				sunday = 1,
				monday = 2,
				tuesday = 4,
				wednesday = 8,
				thursday = 16,
				friday = 32,
				saturday = 64
			}

			public enum _Options
			{
				intDay,
				bitDay,
				dayOf
			}

			public _Options _choice;
			public System.Numerics.BigInteger[] intDay;
			public bitDayEnum? bitDay;
			public XDayOf dayOf;

			public static daysChoice Create(Asn1F.AsnReader Reader)
			{
				daysChoice _Result = new daysChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 49: // Set, constructed
						this.intDay = ReadSetOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));
						this._choice = _Options.intDay;
						break;

					case 3: // BitString
					case 35: // BitString, constructed
						this.bitDay = ReadEnumeration<bitDayEnum>(Reader);
						this._choice = _Options.bitDay;
						break;

					case 161: // CONTEXT SPECIFIC [1], constructed
					case 162: // CONTEXT SPECIFIC [2], constructed
					case 163: // CONTEXT SPECIFIC [3], constructed
					case 164: // CONTEXT SPECIFIC [4], constructed
					case 165: // CONTEXT SPECIFIC [5], constructed
						this.dayOf = XDayOf.Create(Reader);
						this._choice = _Options.dayOf;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out daysChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 3:
					case 35:
					case 49:
					case 161:
					case 162:
					case 163:
					case 164:
					case 165:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new daysChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.intDay:
						if (!(this.intDay is null))
							WriteSetOf(Writer, this.intDay, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
						break;

					case _Options.bitDay:
						if (this.bitDay.HasValue)
							WriteBitString(Writer, this.bitDay.Value);
						break;

					case _Options.dayOf:
						if (!(this.dayOf is null))
							this.dayOf.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is daysChoice _Typed)) return false;
				if (this.GetType() == typeof(daysChoice) && Object.GetType() != typeof(daysChoice)) return Object.Equals(this);
				if (!AreEqual(this.intDay, _Typed.intDay)) return false;
				if (!AreEqual(this.bitDay, _Typed.bitDay)) return false;
				if (!AreEqual(this.dayOf, _Typed.dayOf)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.intDay);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bitDay);
				_Result ^= _Result << 5 ^ CalcHashCode(this.dayOf);
				return _Result;
			}
		}

		public partial class weeksChoice : Asn1.Construct
		{
			[System.Flags]
			public enum bitWeekEnum
			{
				week1 = 1,
				week2 = 2,
				week3 = 4,
				week4 = 8,
				week5 = 16
			}

			public enum _Options
			{
				allWeeks,
				intWeek,
				bitWeek
			}

			public _Options _choice;
			public object allWeeks;
			public System.Numerics.BigInteger[] intWeek;
			public bitWeekEnum? bitWeek;

			public static weeksChoice Create(Asn1F.AsnReader Reader)
			{
				weeksChoice _Result = new weeksChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 5: // Null
						this.allWeeks = ReadNull(Reader);
						this._choice = _Options.allWeeks;
						break;

					case 49: // Set, constructed
						this.intWeek = ReadSetOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));
						this._choice = _Options.intWeek;
						break;

					case 3: // BitString
					case 35: // BitString, constructed
						this.bitWeek = ReadEnumeration<bitWeekEnum>(Reader);
						this._choice = _Options.bitWeek;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out weeksChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 3:
					case 5:
					case 35:
					case 49:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new weeksChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.allWeeks:
						WriteNull(Writer);
						break;

					case _Options.intWeek:
						if (!(this.intWeek is null))
							WriteSetOf(Writer, this.intWeek, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
						break;

					case _Options.bitWeek:
						if (this.bitWeek.HasValue)
							WriteBitString(Writer, this.bitWeek.Value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is weeksChoice _Typed)) return false;
				if (this.GetType() == typeof(weeksChoice) && Object.GetType() != typeof(weeksChoice)) return Object.Equals(this);
				if (!AreEqual(this.allWeeks, _Typed.allWeeks)) return false;
				if (!AreEqual(this.intWeek, _Typed.intWeek)) return false;
				if (!AreEqual(this.bitWeek, _Typed.bitWeek)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.allWeeks);
				_Result ^= _Result << 5 ^ CalcHashCode(this.intWeek);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bitWeek);
				return _Result;
			}
		}

		public partial class monthsChoice : Asn1.Construct
		{
			[System.Flags]
			public enum bitMonthEnum
			{
				january = 1,
				february = 2,
				march = 4,
				april = 8,
				may = 16,
				june = 32,
				july = 64,
				august = 128,
				september = 256,
				october = 512,
				november = 1024,
				december = 2048
			}

			public enum _Options
			{
				allMonths,
				intMonth,
				bitMonth
			}

			public _Options _choice;
			public object allMonths;
			public System.Numerics.BigInteger[] intMonth;
			public bitMonthEnum? bitMonth;

			public static monthsChoice Create(Asn1F.AsnReader Reader)
			{
				monthsChoice _Result = new monthsChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 5: // Null
						this.allMonths = ReadNull(Reader);
						this._choice = _Options.allMonths;
						break;

					case 49: // Set, constructed
						this.intMonth = ReadSetOf<System.Numerics.BigInteger>(Reader, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1));
						this._choice = _Options.intMonth;
						break;

					case 3: // BitString
					case 35: // BitString, constructed
						this.bitMonth = ReadEnumeration<bitMonthEnum>(Reader);
						this._choice = _Options.bitMonth;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out monthsChoice _Result)
			{
				if (!Reader.HasData)
				{
					_Result = null;
					return false;
				}

				switch (ToInt32(Reader.PeekTag()))
				{
					case 3:
					case 5:
					case 35:
					case 49:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new monthsChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.allMonths:
						WriteNull(Writer);
						break;

					case _Options.intMonth:
						if (!(this.intMonth is null))
							WriteSetOf(Writer, this.intMonth, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
						break;

					case _Options.bitMonth:
						if (this.bitMonth.HasValue)
							WriteBitString(Writer, this.bitMonth.Value);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is monthsChoice _Typed)) return false;
				if (this.GetType() == typeof(monthsChoice) && Object.GetType() != typeof(monthsChoice)) return Object.Equals(this);
				if (!AreEqual(this.allMonths, _Typed.allMonths)) return false;
				if (!AreEqual(this.intMonth, _Typed.intMonth)) return false;
				if (!AreEqual(this.bitMonth, _Typed.bitMonth)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.allMonths);
				_Result ^= _Result << 5 ^ CalcHashCode(this.intMonth);
				_Result ^= _Result << 5 ^ CalcHashCode(this.bitMonth);
				return _Result;
			}
		}

		public DayTimeBand[] timesOfDay;
		public daysChoice days;
		public weeksChoice weeks;
		public monthsChoice months;
		public System.Numerics.BigInteger[] years;

		public static Period Create(Asn1F.AsnReader Reader)
		{
			Period _Result = new Period();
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
			TryReadArrayExplicit<DayTimeBand>(Reader, 0, (Asn1F.AsnReader _Reader1, out DayTimeBand _Item1) => DayTimeBand.TryCreate(_Reader1, out _Item1), this.timesOfDay, out this.timesOfDay);
			if (!(this.timesOfDay is null))
			{
				if (!(Asn1.Construct.CheckSize(this.timesOfDay, _DefinedValues.timesOfDaySize)))
					throw new Asn1F.AsnContentException("timesOfDay out of bounds.");
			}
			TryReadConstructExplicit<daysChoice>(Reader, 1, this.days, out this.days);
			TryReadConstructExplicit<weeksChoice>(Reader, 2, this.weeks, out this.weeks);
			TryReadConstructExplicit<monthsChoice>(Reader, 3, this.months, out this.months);
			TryReadArrayExplicit<System.Numerics.BigInteger>(Reader, 4, (Asn1F.AsnReader _Reader1, out System.Numerics.BigInteger? _Item1) => TryReadInteger(_Reader1, default, out _Item1), this.years, out this.years);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Period _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Period();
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
				if (!(this.timesOfDay is null))
				{
					if (!(Asn1.Construct.CheckSize(this.timesOfDay, _DefinedValues.timesOfDaySize)))
						throw new Asn1F.AsnContentException("timesOfDay out of bounds.");
				}
				if (!(this.timesOfDay is null))
					WriteSetOfExplicit(Writer, 0, this.timesOfDay, (Asn1F.AsnWriter _Writer1, DayTimeBand _Item1) => _Item1.Write(_Writer1));
				if (!(this.days is null))
					WriteConstructExplicit(Writer, 1, this.days);
				if (!(this.weeks is null))
					WriteConstructExplicit(Writer, 2, this.weeks);
				if (!(this.months is null))
					WriteConstructExplicit(Writer, 3, this.months);
				if (!(this.years is null))
					WriteSetOfExplicit(Writer, 4, this.years, (Asn1F.AsnWriter _Writer1, System.Numerics.BigInteger _Item1) => WriteInteger(_Writer1, _Item1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Period _Typed)) return false;
			if (this.GetType() == typeof(Period) && Object.GetType() != typeof(Period)) return Object.Equals(this);
			if (!AreEqual(this.timesOfDay, _Typed.timesOfDay)) return false;
			if (!AreEqual(this.days, _Typed.days)) return false;
			if (!AreEqual(this.weeks, _Typed.weeks)) return false;
			if (!AreEqual(this.months, _Typed.months)) return false;
			if (!AreEqual(this.years, _Typed.years)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.timesOfDay);
			_Result ^= _Result << 5 ^ CalcHashCode(this.days);
			_Result ^= _Result << 5 ^ CalcHashCode(this.weeks);
			_Result ^= _Result << 5 ^ CalcHashCode(this.months);
			_Result ^= _Result << 5 ^ CalcHashCode(this.years);
			return _Result;
		}
	}

	public partial class XDayOf : Asn1.Construct
	{
		public enum _Options
		{
			first,
			second,
			third,
			fourth,
			fifth
		}

		public _Options _choice;
		public NamedDay first;
		public NamedDay second;
		public NamedDay third;
		public NamedDay fourth;
		public NamedDay fifth;

		public static XDayOf Create(Asn1F.AsnReader Reader)
		{
			XDayOf _Result = new XDayOf();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 161: // CONTEXT SPECIFIC [1], constructed
					this.first = ReadConstructExplicit<NamedDay>(Reader, 1);
					this._choice = _Options.first;
					break;

				case 162: // CONTEXT SPECIFIC [2], constructed
					this.second = ReadConstructExplicit<NamedDay>(Reader, 2);
					this._choice = _Options.second;
					break;

				case 163: // CONTEXT SPECIFIC [3], constructed
					this.third = ReadConstructExplicit<NamedDay>(Reader, 3);
					this._choice = _Options.third;
					break;

				case 164: // CONTEXT SPECIFIC [4], constructed
					this.fourth = ReadConstructExplicit<NamedDay>(Reader, 4);
					this._choice = _Options.fourth;
					break;

				case 165: // CONTEXT SPECIFIC [5], constructed
					this.fifth = ReadConstructExplicit<NamedDay>(Reader, 5);
					this._choice = _Options.fifth;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out XDayOf _Result)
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
				case 163:
				case 164:
				case 165:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new XDayOf();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.first:
					if (!(this.first is null))
						WriteConstructExplicit(Writer, 1, this.first);
					break;

				case _Options.second:
					if (!(this.second is null))
						WriteConstructExplicit(Writer, 2, this.second);
					break;

				case _Options.third:
					if (!(this.third is null))
						WriteConstructExplicit(Writer, 3, this.third);
					break;

				case _Options.fourth:
					if (!(this.fourth is null))
						WriteConstructExplicit(Writer, 4, this.fourth);
					break;

				case _Options.fifth:
					if (!(this.fifth is null))
						WriteConstructExplicit(Writer, 5, this.fifth);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is XDayOf _Typed)) return false;
			if (this.GetType() == typeof(XDayOf) && Object.GetType() != typeof(XDayOf)) return Object.Equals(this);
			if (!AreEqual(this.first, _Typed.first)) return false;
			if (!AreEqual(this.second, _Typed.second)) return false;
			if (!AreEqual(this.third, _Typed.third)) return false;
			if (!AreEqual(this.fourth, _Typed.fourth)) return false;
			if (!AreEqual(this.fifth, _Typed.fifth)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.first);
			_Result ^= _Result << 5 ^ CalcHashCode(this.second);
			_Result ^= _Result << 5 ^ CalcHashCode(this.third);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fourth);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fifth);
			return _Result;
		}
	}

	public partial class NamedDay : Asn1.Construct
	{
		public enum intNamedDaysEnum
		{
			sunday = 1,
			monday = 2,
			tuesday = 3,
			wednesday = 4,
			thursday = 5,
			friday = 6,
			saturday = 7
		}

		[System.Flags]
		public enum bitNamedDaysEnum
		{
			sunday = 1,
			monday = 2,
			tuesday = 4,
			wednesday = 8,
			thursday = 16,
			friday = 32,
			saturday = 64
		}

		public enum _Options
		{
			intNamedDays,
			bitNamedDays
		}

		public _Options _choice;
		public intNamedDaysEnum? intNamedDays;
		public bitNamedDaysEnum? bitNamedDays;

		public static NamedDay Create(Asn1F.AsnReader Reader)
		{
			NamedDay _Result = new NamedDay();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 10: // Enumerated
					this.intNamedDays = ReadEnumeration<intNamedDaysEnum>(Reader);
					this._choice = _Options.intNamedDays;
					break;

				case 3: // BitString
				case 35: // BitString, constructed
					this.bitNamedDays = ReadEnumeration<bitNamedDaysEnum>(Reader);
					this._choice = _Options.bitNamedDays;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out NamedDay _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 3:
				case 10:
				case 35:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new NamedDay();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.intNamedDays:
					if (this.intNamedDays.HasValue)
						WriteEnumeration(Writer, this.intNamedDays.Value);
					break;

				case _Options.bitNamedDays:
					if (this.bitNamedDays.HasValue)
						WriteBitString(Writer, this.bitNamedDays.Value);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is NamedDay _Typed)) return false;
			if (this.GetType() == typeof(NamedDay) && Object.GetType() != typeof(NamedDay)) return Object.Equals(this);
			if (!AreEqual(this.intNamedDays, _Typed.intNamedDays)) return false;
			if (!AreEqual(this.bitNamedDays, _Typed.bitNamedDays)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.intNamedDays);
			_Result ^= _Result << 5 ^ CalcHashCode(this.bitNamedDays);
			return _Result;
		}
	}

	public partial class DayTimeBand : Asn1.Construct
	{
		public DayTime startDayTime = new DayTime() { hour = 0 };
		public DayTime endDayTime = new DayTime() { hour = 23, minute = 59, second = 59 };

		public static DayTimeBand Create(Asn1F.AsnReader Reader)
		{
			DayTimeBand _Result = new DayTimeBand();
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
			TryReadConstructExplicit<DayTime>(Reader, 0, this.startDayTime, out this.startDayTime);
			TryReadConstructExplicit<DayTime>(Reader, 1, this.endDayTime, out this.endDayTime);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DayTimeBand _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DayTimeBand();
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
				if (!(this.startDayTime is null) && !AreEqual(this.startDayTime, new DayTime() { hour = 0 }))
					WriteConstructExplicit(Writer, 0, this.startDayTime);
				if (!(this.endDayTime is null) && !AreEqual(this.endDayTime, new DayTime() { hour = 23, minute = 59, second = 59 }))
					WriteConstructExplicit(Writer, 1, this.endDayTime);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DayTimeBand _Typed)) return false;
			if (this.GetType() == typeof(DayTimeBand) && Object.GetType() != typeof(DayTimeBand)) return Object.Equals(this);
			if (!AreEqual(this.startDayTime, _Typed.startDayTime)) return false;
			if (!AreEqual(this.endDayTime, _Typed.endDayTime)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.startDayTime);
			_Result ^= _Result << 5 ^ CalcHashCode(this.endDayTime);
			return _Result;
		}
	}

	public partial class DayTime : Asn1.Construct
	{
		public System.Numerics.BigInteger hour;
		public System.Numerics.BigInteger? minute = 0;
		public System.Numerics.BigInteger? second = 0;

		public static DayTime Create(Asn1F.AsnReader Reader)
		{
			DayTime _Result = new DayTime();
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
			this.hour = ReadIntegerExplicit(Reader, 0);
			if (!(Asn1.Construct.CheckInSet(this.hour, _DefinedValues.hourInSet)))
				throw new Asn1F.AsnContentException("hour out of bounds.");
			TryReadIntegerExplicit(Reader, 1, this.minute, out this.minute);
			if (!(this.minute is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.minute, _DefinedValues.minuteInSet)))
					throw new Asn1F.AsnContentException("minute out of bounds.");
			}
			TryReadIntegerExplicit(Reader, 2, this.second, out this.second);
			if (!(this.second is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.second, _DefinedValues.secondInSet)))
					throw new Asn1F.AsnContentException("second out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DayTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DayTime();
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
				if (!(Asn1.Construct.CheckInSet(this.hour, _DefinedValues.hourInSet)))
					throw new Asn1F.AsnContentException("hour out of bounds.");
				WriteIntegerExplicit(Writer, 0, this.hour);
				if (!(this.minute is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.minute, _DefinedValues.minuteInSet)))
						throw new Asn1F.AsnContentException("minute out of bounds.");
				}
				if (this.minute.HasValue && !this.minute.Value.Equals(0))
					WriteIntegerExplicit(Writer, 1, this.minute.Value);
				if (!(this.second is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.second, _DefinedValues.secondInSet)))
						throw new Asn1F.AsnContentException("second out of bounds.");
				}
				if (this.second.HasValue && !this.second.Value.Equals(0))
					WriteIntegerExplicit(Writer, 2, this.second.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DayTime _Typed)) return false;
			if (this.GetType() == typeof(DayTime) && Object.GetType() != typeof(DayTime)) return Object.Equals(this);
			if (!AreEqual(this.hour, _Typed.hour)) return false;
			if (!AreEqual(this.minute, _Typed.minute)) return false;
			if (!AreEqual(this.second, _Typed.second)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.hour);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minute);
			_Result ^= _Result << 5 ^ CalcHashCode(this.second);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
