using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.UpperBounds;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;
using Waher.Security.PKCS.Certificates.CryptographicMessageSyntax;
using Waher.Security.PKCS.Certificates.PKCS_8;
using Waher.Security.PKCS.Certificates.PKCS_12;
using Waher.Security.PKCS.Certificates.PKCS_15;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-9.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_9
{
	public static partial class _DefinedValues
	{
		public static readonly System.Numerics.BigInteger pkcs_9_ub_pkcs9String = 255;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_emailAddress = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_unstructuredName = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_unstructuredAddress = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_challengePassword = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_friendlyName = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_signingDescription = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_match = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_pkcs9String;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_pseudonym = Waher.Security.PKCS.Certificates.UpperBounds._DefinedValues.ub_name;
		public static readonly System.Numerics.BigInteger pkcs_9_ub_placeOfBirth = Waher.Security.PKCS.Certificates.UpperBounds._DefinedValues.ub_name;
		public static readonly Asn1.ObjectId pkcs_9 = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 113549 /* rsadsi */, 1 /* pkcs */, 9);
		public static readonly Asn1.ObjectId pkcs_9_mo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 0);
		public static readonly Asn1.ObjectId pkcs_9_oc = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 24);
		public static readonly Asn1.ObjectId pkcs_9_at = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 25);
		public static readonly Asn1.ObjectId pkcs_9_sx = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 26);
		public static readonly Asn1.ObjectId pkcs_9_mr = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 27);
		public static readonly Asn1.ObjectId pkcs_9_oc_pkcsEntity = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_oc, 1);
		public static readonly Asn1.ObjectId pkcs_9_oc_naturalPerson = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_oc, 2);
		public static readonly Asn1.ObjectId pkcs_9_at_emailAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 1);
		public static readonly Asn1.ObjectId pkcs_9_at_unstructuredName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 2);
		public static readonly Asn1.ObjectId pkcs_9_at_contentType = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 3);
		public static readonly Asn1.ObjectId pkcs_9_at_messageDigest = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 4);
		public static readonly Asn1.ObjectId pkcs_9_at_signingTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 5);
		public static readonly Asn1.ObjectId pkcs_9_at_counterSignature = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 6);
		public static readonly Asn1.ObjectId pkcs_9_at_challengePassword = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 7);
		public static readonly Asn1.ObjectId pkcs_9_at_unstructuredAddress = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 8);
		public static readonly Asn1.ObjectId pkcs_9_at_extendedCertificateAttributes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 9);
		public static readonly Asn1.ObjectId pkcs_9_at_signingDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 13);
		public static readonly Asn1.ObjectId pkcs_9_at_extensionRequest = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 14);
		public static readonly Asn1.ObjectId pkcs_9_at_smimeCapabilities = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 15);
		public static readonly Asn1.ObjectId pkcs_9_at_friendlyName = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 20);
		public static readonly Asn1.ObjectId pkcs_9_at_localKeyId = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 21);
		public static readonly Asn1.ObjectId pkcs_9_at_userPKCS12 = new Asn1.ObjectId(2, 16, 840, 1, 113730, 3, 1, 216);
		public static readonly Asn1.ObjectId pkcs_9_at_pkcs15Token = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at, 1);
		public static readonly Asn1.ObjectId pkcs_9_at_encryptedPrivateKeyInfo = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at, 2);
		public static readonly Asn1.ObjectId pkcs_9_at_randomNonce = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at, 3);
		public static readonly Asn1.ObjectId pkcs_9_at_sequenceNumber = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at, 4);
		public static readonly Asn1.ObjectId pkcs_9_at_pkcs7PDU = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at, 5);
		public static readonly Asn1.ObjectId ietf_at = new Asn1.ObjectId(1, 3, 6, 1, 5, 5, 7, 9);
		public static readonly Asn1.ObjectId pkcs_9_at_dateOfBirth = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.ietf_at, 1);
		public static readonly Asn1.ObjectId pkcs_9_at_placeOfBirth = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.ietf_at, 2);
		public static readonly Asn1.ObjectId pkcs_9_at_gender = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.ietf_at, 3);
		public static readonly Asn1.ObjectId pkcs_9_at_countryOfCitizenship = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.ietf_at, 4);
		public static readonly Asn1.ObjectId pkcs_9_at_countryOfResidence = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.ietf_at, 5);
		public static readonly Asn1.ObjectId pkcs_9_sx_pkcs9String = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_sx, 1);
		public static readonly Asn1.ObjectId pkcs_9_sx_signingTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_sx, 2);
		public static readonly Asn1.ObjectId pkcs_9_mr_caseIgnoreMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_mr, 1);
		public static readonly Asn1.ObjectId pkcs_9_mr_signingTimeMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_mr, 2);
		public static readonly Asn1.ObjectId smime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 16);
		public static readonly Asn1.ObjectId certTypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 22);
		public static readonly Asn1.ObjectId crlTypes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9, 23);
		public static readonly Asn1.ObjectId id_at_pseudonym = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 65);
		public static ATTRIBUTE[] PKCSEntityAttributeSet = new ATTRIBUTE[]
		{
			new pKCS7PDU(),
			new userPKCS12(),
			new pKCS15Token(),
			new encryptedPrivateKeyInfo()
		};
		public static ATTRIBUTE[] NaturalPersonAttributeSet = new ATTRIBUTE[]
		{
			new emailAddress(),
			new unstructuredName(),
			new unstructuredAddress(),
			new dateOfBirth(),
			new placeOfBirth(),
			new gender(),
			new countryOfCitizenship(),
			new countryOfResidence(),
			new Waher.Security.PKCS.Certificates.PKCS_9.pseudonym(),
			new serialNumber()
		};
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_emailAddress);
		public static readonly Asn1.Construct.ISet ia5StringSize = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_unstructuredName);
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet teletexStringSize2 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize2 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize2 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize2 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize2 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet teletexStringSize3 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize3 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize3 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize3 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize3 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeFrom = new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.Union(new Asn1.Construct.SingleValue<string>("M"), new Asn1.Construct.SingleValue<string>("F")), new Asn1.Construct.SingleValue<string>("m")), new Asn1.Construct.SingleValue<string>("f"));
		public static readonly Asn1.Construct.ISet TypeSize3 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet TypeSize4 = new Asn1.Construct.SingleValue<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet teletexStringSize4 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize4 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize4 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize4 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize4 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet TypeSize5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(4);
		public static readonly Asn1.Construct.ISet TypeInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet teletexStringSize5 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize5 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize5 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize5 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize5 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet TypeSize6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeSize7 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_friendlyName);
		public static readonly Asn1.Construct.ISet teletexStringSize6 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize6 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize6 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize6 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize6 = new Asn1.Construct.AllValues();
		public static ALGORITHM[] SMIMEv3Algorithms = new ALGORITHM[]
		{
		};
		public static readonly Asn1.Construct.ISet ia5StringSize2 = new Asn1.Construct.Interval<System.Numerics.BigInteger>(1, Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_ub_match);
		public static readonly Asn1.Construct.ISet teletexStringSize7 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize7 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize7 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize7 = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize7 = new Asn1.Construct.AllValues();
	}

	public partial class pkcsEntity : OBJECT_CLASS
	{
		public pkcsEntity()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new pKCS7PDU(), new userPKCS12(), new pKCS15Token(), new encryptedPrivateKeyInfo() };
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_oc_pkcsEntity;
		}

		public new static pkcsEntity Create(Asn1F.AsnReader Reader)
		{
			pkcsEntity _Result = new pkcsEntity();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkcsEntity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkcsEntity();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class naturalPerson : OBJECT_CLASS
	{
		public naturalPerson()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new emailAddress(), new unstructuredName(), new unstructuredAddress(), new dateOfBirth(), new placeOfBirth(), new gender(), new countryOfCitizenship(), new countryOfResidence(), new Waher.Security.PKCS.Certificates.PKCS_9.pseudonym(), new serialNumber() };
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_oc_naturalPerson;
		}

		public new static naturalPerson Create(Asn1F.AsnReader Reader)
		{
			naturalPerson _Result = new naturalPerson();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out naturalPerson _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new naturalPerson();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pKCS7PDU : ATTRIBUTE
	{
		public pKCS7PDU()
		{
			this.Type = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.ContentInfo();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_pkcs7PDU;
		}

		public new static pKCS7PDU Create(Asn1F.AsnReader Reader)
		{
			pKCS7PDU _Result = new pKCS7PDU();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pKCS7PDU _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pKCS7PDU();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userPKCS12 : ATTRIBUTE
	{
		public userPKCS12()
		{
			this.Type = new PFX();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_userPKCS12;
		}

		public new static userPKCS12 Create(Asn1F.AsnReader Reader)
		{
			userPKCS12 _Result = new userPKCS12();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPKCS12 _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPKCS12();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pKCS15Token : ATTRIBUTE
	{
		public pKCS15Token()
		{
			this.Type = new PKCS15Token();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_pkcs15Token;
		}

		public new static pKCS15Token Create(Asn1F.AsnReader Reader)
		{
			pKCS15Token _Result = new pKCS15Token();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pKCS15Token _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pKCS15Token();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class encryptedPrivateKeyInfo : ATTRIBUTE
	{
		public encryptedPrivateKeyInfo()
		{
			this.Type = new EncryptedPrivateKeyInfo();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_encryptedPrivateKeyInfo;
		}

		public new static encryptedPrivateKeyInfo Create(Asn1F.AsnReader Reader)
		{
			encryptedPrivateKeyInfo _Result = new encryptedPrivateKeyInfo();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedPrivateKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new encryptedPrivateKeyInfo();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class emailAddress : ATTRIBUTE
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.IA5String);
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
					case "1.2.840.113549.1.9.1":   // emailAddress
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

		public emailAddress()
		{
			this.Type = default(string);
			this.equality_match = new pkcs9CaseIgnoreMatch();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_emailAddress;
		}

		public new static emailAddress Create(Asn1F.AsnReader Reader)
		{
			emailAddress _Result = new emailAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out emailAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new emailAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unstructuredName : ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public partial class directoryStringChoice : Asn1.Construct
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

				public static directoryStringChoice Create(Asn1F.AsnReader Reader)
				{
					directoryStringChoice _Result = new directoryStringChoice();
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

				public static bool TryCreate(Asn1F.AsnReader Reader, out directoryStringChoice _Result)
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

					_Result = new directoryStringChoice();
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
					if (!(Object is directoryStringChoice _Typed)) return false;
					if (this.GetType() == typeof(directoryStringChoice) && Object.GetType() != typeof(directoryStringChoice)) return Object.Equals(this);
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

			public enum _Options
			{
				ia5String,
				directoryString
			}

			public _Options _choice;
			public string ia5String;
			public directoryStringChoice directoryString;

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 22: // IA5String
					case 54: // IA5String, constructed
						this.ia5String = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
						if (!(Asn1.Construct.CheckSize(this.ia5String, _DefinedValues.ia5StringSize)))
							throw new Asn1F.AsnContentException("ia5String out of bounds.");
						this._choice = _Options.ia5String;
						break;

					case 12: // UTF8String
					case 19: // PrintableString
					case 20: // TeletexString
					case 28: // UniversalString
					case 30: // BMPString
					case 44: // UTF8String, constructed
					case 51: // PrintableString, constructed
					case 52: // TeletexString, constructed
					case 60: // UniversalString, constructed
					case 62: // BMPString, constructed
						this.directoryString = directoryStringChoice.Create(Reader);
						this._choice = _Options.directoryString;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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
					case 22:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 54:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.ia5String:
						if (!(Asn1.Construct.CheckSize(this.ia5String, _DefinedValues.ia5StringSize)))
							throw new Asn1F.AsnContentException("ia5String out of bounds.");
						if (!(this.ia5String is null))
							WriteString(Writer, this.ia5String, Asn1F.UniversalTagNumber.IA5String);
						break;

					case _Options.directoryString:
						if (!(this.directoryString is null))
							this.directoryString.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.ia5String, _Typed.ia5String)) return false;
				if (!AreEqual(this.directoryString, _Typed.directoryString)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.ia5String);
				_Result ^= _Result << 5 ^ CalcHashCode(this.directoryString);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.9.2":   // unstructuredName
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

		public unstructuredName()
		{
			this.Type = new TypeChoice();
			this.equality_match = new pkcs9CaseIgnoreMatch();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_unstructuredName;
		}

		public new static unstructuredName Create(Asn1F.AsnReader Reader)
		{
			unstructuredName _Result = new unstructuredName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unstructuredName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unstructuredName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class unstructuredAddress : ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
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
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize2)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize2)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize2)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize2)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize2)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize2)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize2)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize2)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize2)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize2)))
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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
					case "1.2.840.113549.1.9.8":   // unstructuredAddress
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

		public unstructuredAddress()
		{
			this.Type = new TypeChoice();
			this.equality_match = new caseIgnoreMatch();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_unstructuredAddress;
		}

		public new static unstructuredAddress Create(Asn1F.AsnReader Reader)
		{
			unstructuredAddress _Result = new unstructuredAddress();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out unstructuredAddress _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new unstructuredAddress();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class dateOfBirth : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public System.DateTimeOffset Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadGeneralizedTime(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteGeneralizedTime(Writer, this.Value);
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
					case "1.3.6.1.5.5.7.9.1":   // dateOfBirth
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

		public dateOfBirth()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_dateOfBirth;
		}

		public new static dateOfBirth Create(Asn1F.AsnReader Reader)
		{
			dateOfBirth _Result = new dateOfBirth();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out dateOfBirth _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new dateOfBirth();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class placeOfBirth : ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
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
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize3)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize3)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize3)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize3)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize3)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize3)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize3)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize3)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize3)))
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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
					case "1.3.6.1.5.5.7.9.2":   // placeOfBirth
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

		public placeOfBirth()
		{
			this.Type = new TypeChoice();
			this.equality_match = new caseExactMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_placeOfBirth;
		}

		public new static placeOfBirth Create(Asn1F.AsnReader Reader)
		{
			placeOfBirth _Result = new placeOfBirth();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out placeOfBirth _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new placeOfBirth();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class gender : ATTRIBUTE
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.PrintableString);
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
					case "1.3.6.1.5.5.7.9.3":   // gender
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

		public gender()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_gender;
		}

		public new static gender Create(Asn1F.AsnReader Reader)
		{
			gender _Result = new gender();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out gender _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new gender();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class countryOfCitizenship : ATTRIBUTE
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.PrintableString);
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
					case "1.3.6.1.5.5.7.9.4":   // countryOfCitizenship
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

		public countryOfCitizenship()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_countryOfCitizenship;
		}

		public new static countryOfCitizenship Create(Asn1F.AsnReader Reader)
		{
			countryOfCitizenship _Result = new countryOfCitizenship();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryOfCitizenship _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryOfCitizenship();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class countryOfResidence : ATTRIBUTE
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.PrintableString);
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
					case "1.3.6.1.5.5.7.9.5":   // countryOfResidence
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

		public countryOfResidence()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_countryOfResidence;
		}

		public new static countryOfResidence Create(Asn1F.AsnReader Reader)
		{
			countryOfResidence _Result = new countryOfResidence();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out countryOfResidence _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new countryOfResidence();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pseudonym : ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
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
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize4)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize4)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize4)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize4)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize4)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize4)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize4)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize4)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize4)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize4)))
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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
					case "2.5.4.65":   // pseudonym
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

		public pseudonym()
		{
			this.Type = new TypeChoice();
			this.equality_match = new caseExactMatch();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.id_at_pseudonym;
		}

		public new static Waher.Security.PKCS.Certificates.PKCS_9.pseudonym Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_9.pseudonym _Result = new Waher.Security.PKCS.Certificates.PKCS_9.pseudonym();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_9.pseudonym _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_9.pseudonym();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class contentType : ATTRIBUTE
	{
		public contentType()
		{
			this.Type = default(Asn1.ObjectId);
			this.equality_match = new objectIdentifierMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_contentType;
		}

		public new static contentType Create(Asn1F.AsnReader Reader)
		{
			contentType _Result = new contentType();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out contentType _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new contentType();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ContentTypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId Value;

		public static ContentTypeValue Create(Asn1F.AsnReader Reader)
		{
			ContentTypeValue _Result = new ContentTypeValue();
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
			if (!(Object is ContentTypeValue _Typed)) return false;
			if (this.GetType() == typeof(ContentTypeValue) && Object.GetType() != typeof(ContentTypeValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.3":   // contentType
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

	public partial class messageDigest : ATTRIBUTE
	{
		public messageDigest()
		{
			this.Type = default(byte[]);
			this.equality_match = new octetStringMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_messageDigest;
		}

		public new static messageDigest Create(Asn1F.AsnReader Reader)
		{
			messageDigest _Result = new messageDigest();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out messageDigest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new messageDigest();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class MessageDigestValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public byte[] Value;

		public static MessageDigestValue Create(Asn1F.AsnReader Reader)
		{
			MessageDigestValue _Result = new MessageDigestValue();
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
			if (!(Object is MessageDigestValue _Typed)) return false;
			if (this.GetType() == typeof(MessageDigestValue) && Object.GetType() != typeof(MessageDigestValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.4":   // messageDigest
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

	public partial class signingTime : ATTRIBUTE
	{
		public signingTime()
		{
			this.Type = new Waher.Security.PKCS.Certificates.AuthenticationFramework.Time();
			this.equality_match = new signingTimeMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_signingTime;
		}

		public new static signingTime Create(Asn1F.AsnReader Reader)
		{
			signingTime _Result = new signingTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out signingTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new signingTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class randomNonce : ATTRIBUTE
	{
		public randomNonce()
		{
			this.Type = default(byte[]);
			this.equality_match = new octetStringMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_randomNonce;
		}

		public new static randomNonce Create(Asn1F.AsnReader Reader)
		{
			randomNonce _Result = new randomNonce();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out randomNonce _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new randomNonce();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class RandomNonceValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public byte[] Value;

		public static RandomNonceValue Create(Asn1F.AsnReader Reader)
		{
			RandomNonceValue _Result = new RandomNonceValue();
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
			if (!(Object is RandomNonceValue _Typed)) return false;
			if (this.GetType() == typeof(RandomNonceValue) && Object.GetType() != typeof(RandomNonceValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.25.3":   // randomNonce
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

	public partial class sequenceNumber : ATTRIBUTE
	{
		public sequenceNumber()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_sequenceNumber;
		}

		public new static sequenceNumber Create(Asn1F.AsnReader Reader)
		{
			sequenceNumber _Result = new sequenceNumber();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out sequenceNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new sequenceNumber();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SequenceNumberValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public System.Numerics.BigInteger Value;

		public static SequenceNumberValue Create(Asn1F.AsnReader Reader)
		{
			SequenceNumberValue _Result = new SequenceNumberValue();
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
			if (!(Object is SequenceNumberValue _Typed)) return false;
			if (this.GetType() == typeof(SequenceNumberValue) && Object.GetType() != typeof(SequenceNumberValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.25.4":   // sequenceNumber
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

	public partial class counterSignature : ATTRIBUTE
	{
		public counterSignature()
		{
			this.Type = new Waher.Security.PKCS.Certificates.CryptographicMessageSyntax.SignerInfo();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_counterSignature;
		}

		public new static counterSignature Create(Asn1F.AsnReader Reader)
		{
			counterSignature _Result = new counterSignature();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out counterSignature _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new counterSignature();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class challengePassword : ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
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
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize5)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize5)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize5)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize5)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize5)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize5)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize5)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize5)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize5)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize5)))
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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
					case "1.2.840.113549.1.9.7":   // challengePassword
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

		public challengePassword()
		{
			this.Type = new TypeChoice();
			this.equality_match = new caseExactMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_challengePassword;
		}

		public new static challengePassword Create(Asn1F.AsnReader Reader)
		{
			challengePassword _Result = new challengePassword();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out challengePassword _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new challengePassword();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class extensionRequest : ATTRIBUTE
	{
		public extensionRequest()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension[]);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_extensionRequest;
		}

		public new static extensionRequest Create(Asn1F.AsnReader Reader)
		{
			extensionRequest _Result = new extensionRequest();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extensionRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extensionRequest();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ExtensionRequestValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension[] Value;

		public static ExtensionRequestValue Create(Asn1F.AsnReader Reader)
		{
			ExtensionRequestValue _Result = new ExtensionRequestValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension _Item1) => Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.AuthenticationFramework.Extension _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ExtensionRequestValue _Typed)) return false;
			if (this.GetType() == typeof(ExtensionRequestValue) && Object.GetType() != typeof(ExtensionRequestValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.14":   // extensionRequest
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

	public partial class extendedCertificateAttributes : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[] Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.TryCreate(_Reader1, out _Item1));
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteSetOf(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute _Item1) => _Item1.Write(_Writer1));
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
					case "1.2.840.113549.1.9.9":   // extendedCertificateAttributes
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

		public extendedCertificateAttributes()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute[]);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_extendedCertificateAttributes;
		}

		public new static extendedCertificateAttributes Create(Asn1F.AsnReader Reader)
		{
			extendedCertificateAttributes _Result = new extendedCertificateAttributes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out extendedCertificateAttributes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new extendedCertificateAttributes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class friendlyName : ATTRIBUTE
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
				this.Value = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteString(Writer, this.Value, Asn1F.UniversalTagNumber.BMPString);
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
					case "1.2.840.113549.1.9.20":   // friendlyName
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

		public friendlyName()
		{
			this.Type = default(string);
			this.equality_match = new caseIgnoreMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_friendlyName;
		}

		public new static friendlyName Create(Asn1F.AsnReader Reader)
		{
			friendlyName _Result = new friendlyName();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out friendlyName _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new friendlyName();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class localKeyId : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "1.2.840.113549.1.9.21":   // localKeyId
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

		public localKeyId()
		{
			this.Type = default(byte[]);
			this.equality_match = new octetStringMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_localKeyId;
		}

		public new static localKeyId Create(Asn1F.AsnReader Reader)
		{
			localKeyId _Result = new localKeyId();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out localKeyId _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new localKeyId();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class signingDescription : ATTRIBUTE
	{
		public partial class TypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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

			public static TypeChoice Create(Asn1F.AsnReader Reader)
			{
				TypeChoice _Result = new TypeChoice();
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
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize6)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						this._choice = _Options.teletexString;
						break;

					case 19: // PrintableString
					case 51: // PrintableString, constructed
						this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize6)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						this._choice = _Options.printableString;
						break;

					case 30: // BMPString
					case 62: // BMPString, constructed
						this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize6)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						this._choice = _Options.bmpString;
						break;

					case 28: // UniversalString
					case 60: // UniversalString, constructed
						this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize6)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						this._choice = _Options.universalString;
						break;

					case 12: // UTF8String
					case 44: // UTF8String, constructed
						this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize6)))
							throw new Asn1F.AsnContentException("uTF8String out of bounds.");
						this._choice = _Options.uTF8String;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeChoice _Result)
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

				_Result = new TypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.teletexString:
						if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize6)))
							throw new Asn1F.AsnContentException("teletexString out of bounds.");
						if (!(this.teletexString is null))
							WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
						break;

					case _Options.printableString:
						if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize6)))
							throw new Asn1F.AsnContentException("printableString out of bounds.");
						if (!(this.printableString is null))
							WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
						break;

					case _Options.bmpString:
						if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize6)))
							throw new Asn1F.AsnContentException("bmpString out of bounds.");
						if (!(this.bmpString is null))
							WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
						break;

					case _Options.universalString:
						if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize6)))
							throw new Asn1F.AsnContentException("universalString out of bounds.");
						if (!(this.universalString is null))
							WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
						break;

					case _Options.uTF8String:
						if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize6)))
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
				if (!(Object is TypeChoice _Typed)) return false;
				if (this.GetType() == typeof(TypeChoice) && Object.GetType() != typeof(TypeChoice)) return Object.Equals(this);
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
					case "1.2.840.113549.1.9.13":   // signingDescription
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

		public signingDescription()
		{
			this.Type = new TypeChoice();
			this.equality_match = new caseIgnoreMatch();
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_signingDescription;
		}

		public new static signingDescription Create(Asn1F.AsnReader Reader)
		{
			signingDescription _Result = new signingDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out signingDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new signingDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class smimeCapabilities : ATTRIBUTE
	{
		public smimeCapabilities()
		{
			this.Type = default(SMIMECapability[]);
			this.single_valued = true;
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_at_smimeCapabilities;
		}

		public new static smimeCapabilities Create(Asn1F.AsnReader Reader)
		{
			smimeCapabilities _Result = new smimeCapabilities();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out smimeCapabilities _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new smimeCapabilities();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SMIMECapabilitiesValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public SMIMECapability[] Value;

		public static SMIMECapabilitiesValue Create(Asn1F.AsnReader Reader)
		{
			SMIMECapabilitiesValue _Result = new SMIMECapabilitiesValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<SMIMECapability>(Reader, (Asn1F.AsnReader _Reader1, out SMIMECapability _Item1) => SMIMECapability.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, SMIMECapability _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SMIMECapabilitiesValue _Typed)) return false;
			if (this.GetType() == typeof(SMIMECapabilitiesValue) && Object.GetType() != typeof(SMIMECapabilitiesValue)) return Object.Equals(this);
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
				case "1.2.840.113549.1.9.15":   // smimeCapabilities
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

	public partial class SMIMECapability : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.IALGORITHM_Type parameters;
		public byte[] _rawparameters;

		public static SMIMECapability Create(Asn1F.AsnReader Reader)
		{
			SMIMECapability _Result = new SMIMECapability();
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
			this.algorithm = ReadObjectId(Reader);
			this._rawparameters = ReadEncoded(Reader);

			Reader.ThrowIfNotEmpty();

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AuthenticationFramework.IALGORITHM_Type>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SMIMECapability _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SMIMECapability();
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
				WriteObjectId(Writer, this.algorithm);
				WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SMIMECapability _Typed)) return false;
			if (this.GetType() == typeof(SMIMECapability) && Object.GetType() != typeof(SMIMECapability)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			return _Result;
		}
	}

	public partial class pkcs9CaseIgnoreMatch : MATCHING_RULE
	{
		public partial class AssertionTypeChoice : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
		{
			public partial class directoryStringChoice : Asn1.Construct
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

				public static directoryStringChoice Create(Asn1F.AsnReader Reader)
				{
					directoryStringChoice _Result = new directoryStringChoice();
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
							if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize7)))
								throw new Asn1F.AsnContentException("teletexString out of bounds.");
							this._choice = _Options.teletexString;
							break;

						case 19: // PrintableString
						case 51: // PrintableString, constructed
							this.printableString = ReadString(Reader, Asn1F.UniversalTagNumber.PrintableString);
							if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize7)))
								throw new Asn1F.AsnContentException("printableString out of bounds.");
							this._choice = _Options.printableString;
							break;

						case 30: // BMPString
						case 62: // BMPString, constructed
							this.bmpString = ReadString(Reader, Asn1F.UniversalTagNumber.BMPString);
							if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize7)))
								throw new Asn1F.AsnContentException("bmpString out of bounds.");
							this._choice = _Options.bmpString;
							break;

						case 28: // UniversalString
						case 60: // UniversalString, constructed
							this.universalString = ReadString(Reader, Asn1F.UniversalTagNumber.UniversalString);
							if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize7)))
								throw new Asn1F.AsnContentException("universalString out of bounds.");
							this._choice = _Options.universalString;
							break;

						case 12: // UTF8String
						case 44: // UTF8String, constructed
							this.uTF8String = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
							if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize7)))
								throw new Asn1F.AsnContentException("uTF8String out of bounds.");
							this._choice = _Options.uTF8String;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out directoryStringChoice _Result)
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

					_Result = new directoryStringChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.teletexString:
							if (!(Asn1.Construct.CheckSize(this.teletexString, _DefinedValues.teletexStringSize7)))
								throw new Asn1F.AsnContentException("teletexString out of bounds.");
							if (!(this.teletexString is null))
								WriteString(Writer, this.teletexString, Asn1F.UniversalTagNumber.TeletexString);
							break;

						case _Options.printableString:
							if (!(Asn1.Construct.CheckSize(this.printableString, _DefinedValues.printableStringSize7)))
								throw new Asn1F.AsnContentException("printableString out of bounds.");
							if (!(this.printableString is null))
								WriteString(Writer, this.printableString, Asn1F.UniversalTagNumber.PrintableString);
							break;

						case _Options.bmpString:
							if (!(Asn1.Construct.CheckSize(this.bmpString, _DefinedValues.bmpStringSize7)))
								throw new Asn1F.AsnContentException("bmpString out of bounds.");
							if (!(this.bmpString is null))
								WriteString(Writer, this.bmpString, Asn1F.UniversalTagNumber.BMPString);
							break;

						case _Options.universalString:
							if (!(Asn1.Construct.CheckSize(this.universalString, _DefinedValues.universalStringSize7)))
								throw new Asn1F.AsnContentException("universalString out of bounds.");
							if (!(this.universalString is null))
								WriteString(Writer, this.universalString, Asn1F.UniversalTagNumber.UniversalString);
							break;

						case _Options.uTF8String:
							if (!(Asn1.Construct.CheckSize(this.uTF8String, _DefinedValues.uTF8StringSize7)))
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
					if (!(Object is directoryStringChoice _Typed)) return false;
					if (this.GetType() == typeof(directoryStringChoice) && Object.GetType() != typeof(directoryStringChoice)) return Object.Equals(this);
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

			public enum _Options
			{
				ia5String,
				directoryString
			}

			public _Options _choice;
			public string ia5String;
			public directoryStringChoice directoryString;

			public static AssertionTypeChoice Create(Asn1F.AsnReader Reader)
			{
				AssertionTypeChoice _Result = new AssertionTypeChoice();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				Asn1F.Asn1Tag Tag = Reader.PeekTag();

				switch (ToInt32(Tag))
				{
					case 22: // IA5String
					case 54: // IA5String, constructed
						this.ia5String = ReadString(Reader, Asn1F.UniversalTagNumber.IA5String);
						if (!(Asn1.Construct.CheckSize(this.ia5String, _DefinedValues.ia5StringSize2)))
							throw new Asn1F.AsnContentException("ia5String out of bounds.");
						this._choice = _Options.ia5String;
						break;

					case 12: // UTF8String
					case 19: // PrintableString
					case 20: // TeletexString
					case 28: // UniversalString
					case 30: // BMPString
					case 44: // UTF8String, constructed
					case 51: // PrintableString, constructed
					case 52: // TeletexString, constructed
					case 60: // UniversalString, constructed
					case 62: // BMPString, constructed
						this.directoryString = directoryStringChoice.Create(Reader);
						this._choice = _Options.directoryString;
						break;

					default:
						throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out AssertionTypeChoice _Result)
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
					case 22:
					case 28:
					case 30:
					case 44:
					case 51:
					case 52:
					case 54:
					case 60:
					case 62:
						break;

					default:
						_Result = null;
						return false;
				}

				_Result = new AssertionTypeChoice();
				_Result.Read(Reader);
				return true;
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				switch (this._choice)
				{
					case _Options.ia5String:
						if (!(Asn1.Construct.CheckSize(this.ia5String, _DefinedValues.ia5StringSize2)))
							throw new Asn1F.AsnContentException("ia5String out of bounds.");
						if (!(this.ia5String is null))
							WriteString(Writer, this.ia5String, Asn1F.UniversalTagNumber.IA5String);
						break;

					case _Options.directoryString:
						if (!(this.directoryString is null))
							this.directoryString.Write(Writer);
						break;

					default:
						throw new Asn1F.AsnContentException("No option selected.");
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is AssertionTypeChoice _Typed)) return false;
				if (this.GetType() == typeof(AssertionTypeChoice) && Object.GetType() != typeof(AssertionTypeChoice)) return Object.Equals(this);
				if (!AreEqual(this.ia5String, _Typed.ia5String)) return false;
				if (!AreEqual(this.directoryString, _Typed.directoryString)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.ia5String);
				_Result ^= _Result << 5 ^ CalcHashCode(this.directoryString);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "1.2.840.113549.1.9.27.1":   // pkcs9CaseIgnoreMatch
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

		public pkcs9CaseIgnoreMatch()
		{
			this.AssertionType = new AssertionTypeChoice();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_mr_caseIgnoreMatch;
		}

		public new static pkcs9CaseIgnoreMatch Create(Asn1F.AsnReader Reader)
		{
			pkcs9CaseIgnoreMatch _Result = new pkcs9CaseIgnoreMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkcs9CaseIgnoreMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkcs9CaseIgnoreMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class signingTimeMatch : MATCHING_RULE
	{
		public signingTimeMatch()
		{
			this.AssertionType = new Waher.Security.PKCS.Certificates.AuthenticationFramework.Time();
			this.id = Waher.Security.PKCS.Certificates.PKCS_9._DefinedValues.pkcs_9_mr_signingTimeMatch;
		}

		public new static signingTimeMatch Create(Asn1F.AsnReader Reader)
		{
			signingTimeMatch _Result = new signingTimeMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out signingTimeMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new signingTimeMatch();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
