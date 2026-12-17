using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PasswordPolicy.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PasswordPolicy
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_at_userPwd = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 85);
		public static readonly Asn1.ObjectId id_oa_pwdStartTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 22);
		public static readonly Asn1.ObjectId id_oa_pwdExpiryTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 23);
		public static readonly Asn1.ObjectId id_oa_pwdEndTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 24);
		public static readonly Asn1.ObjectId id_oa_pwdFails = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 25);
		public static readonly Asn1.ObjectId id_oa_pwdFailureTime = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 26);
		public static readonly Asn1.ObjectId id_oa_pwdGracesUsed = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 27);
		public static readonly Asn1.ObjectId id_oa_userPwdHistory = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 28);
		public static readonly Asn1.ObjectId id_oa_userPwdRecentlyExpired = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 29);
		public static readonly Asn1.ObjectId id_oa_pwdModifyEntryAllowed = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 30);
		public static readonly Asn1.ObjectId id_oa_pwdChangeAllowed = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 31);
		public static readonly Asn1.ObjectId id_oa_pwdMaxAge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 32);
		public static readonly Asn1.ObjectId id_oa_pwdExpiryAge = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 33);
		public static readonly Asn1.ObjectId id_oa_pwdMinLength = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 34);
		public static readonly Asn1.ObjectId id_oa_pwdVocabulary = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 35);
		public static readonly Asn1.ObjectId id_oa_pwdAlphabet = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 36);
		public static readonly Asn1.ObjectId id_oa_pwdDictionaries = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 37);
		public static readonly Asn1.ObjectId id_oa_pwdExpiryWarning = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 38);
		public static readonly Asn1.ObjectId id_oa_pwdGraces = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 39);
		public static readonly Asn1.ObjectId id_oa_pwdFailureDuration = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 40);
		public static readonly Asn1.ObjectId id_oa_pwdLockoutDuration = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 41);
		public static readonly Asn1.ObjectId id_oa_pwdMaxFailures = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 42);
		public static readonly Asn1.ObjectId id_oa_pwdMaxTimeInHistory = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 43);
		public static readonly Asn1.ObjectId id_oa_pwdMinTimeInHistory = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 44);
		public static readonly Asn1.ObjectId id_oa_pwdHistorySlots = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 45);
		public static readonly Asn1.ObjectId id_oa_pwdRecentlyExpiredDuration = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 46);
		public static readonly Asn1.ObjectId id_oa_pwdEncAlg = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oa, 47);
		public static readonly Asn1.ObjectId id_mr_userPwdMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 71);
		public static readonly Asn1.ObjectId id_mr_userPwdHistoryMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 72);
		public static readonly Asn1.ObjectId id_mr_pwdEncAlgMatch = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_mr, 73);
		public static readonly Asn1.ObjectId id_asx_userPwdDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 0);
		public static readonly Asn1.ObjectId id_asx_pwdVocabularyDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 1);
		public static readonly Asn1.ObjectId id_asx_pwdAlphabetDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 2);
		public static readonly Asn1.ObjectId id_asx_pwdEncAlgDescription = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 3);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet3 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeInSet4 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeInSet5 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet6 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeInSet7 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet8 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet9 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet10 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeInSet11 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet TypeInSet12 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet TypeInSet13 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(2);
		public static readonly Asn1.Construct.ISet TypeInSet14 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
	}

	public partial class userPwd : ATTRIBUTE
	{
		public userPwd()
		{
			this.Type = new UserPwd();
			this.equality_match = new userPwdMatch();
			this.single_valued = true;
			this.ldapSyntax = new userPwdDescription().id;
			this.ldapName = new string[] { "userPwd" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_at_userPwd;
		}

		public new static userPwd Create(Asn1F.AsnReader Reader)
		{
			userPwd _Result = new userPwd();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPwd _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPwd();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class UserPwd : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public partial class encryptedSeq : Asn1.Construct
		{
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
			public byte[] encryptedString;

			public static encryptedSeq Create(Asn1F.AsnReader Reader)
			{
				encryptedSeq _Result = new encryptedSeq();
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
				this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
				this.encryptedString = ReadOctetString(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out encryptedSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new encryptedSeq();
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
					this.algorithmIdentifier.Write(Writer);
					WriteOctetString(Writer, this.encryptedString);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is encryptedSeq _Typed)) return false;
				if (this.GetType() == typeof(encryptedSeq) && Object.GetType() != typeof(encryptedSeq)) return Object.Equals(this);
				if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
				if (!AreEqual(this.encryptedString, _Typed.encryptedString)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
				_Result ^= _Result << 5 ^ CalcHashCode(this.encryptedString);
				return _Result;
			}
		}

		public enum _Options
		{
			clear,
			encrypted
		}

		public _Options _choice;
		public string clear;
		public encryptedSeq encrypted;

		public static UserPwd Create(Asn1F.AsnReader Reader)
		{
			UserPwd _Result = new UserPwd();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 12: // UTF8String
				case 44: // UTF8String, constructed
					this.clear = ReadString(Reader, Asn1F.UniversalTagNumber.UTF8String);
					this._choice = _Options.clear;
					break;

				case 48: // SequenceOf, constructed
					this.encrypted = encryptedSeq.Create(Reader);
					this._choice = _Options.encrypted;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out UserPwd _Result)
		{
			if (!Reader.HasData)
			{
				_Result = null;
				return false;
			}

			switch (ToInt32(Reader.PeekTag()))
			{
				case 12:
				case 44:
				case 48:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new UserPwd();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.clear:
					if (!(this.clear is null))
						WriteString(Writer, this.clear, Asn1F.UniversalTagNumber.UTF8String);
					break;

				case _Options.encrypted:
					if (!(this.encrypted is null))
						this.encrypted.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is UserPwd _Typed)) return false;
			if (this.GetType() == typeof(UserPwd) && Object.GetType() != typeof(UserPwd)) return Object.Equals(this);
			if (!AreEqual(this.clear, _Typed.clear)) return false;
			if (!AreEqual(this.encrypted, _Typed.encrypted)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.clear);
			_Result ^= _Result << 5 ^ CalcHashCode(this.encrypted);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.85":   // userPwd
				case "2.5.18.29":   // userPwdRecentlyExpired
				case "2.5.13.71":   // userPwdMatch
				case "2.5.13.72":   // userPwdHistoryMatch
				case "2.5.40.0":   // userPwdDescription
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

	public partial class pwdStartTime : ATTRIBUTE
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
					case "2.5.18.22":   // pwdStartTime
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

		public pwdStartTime()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "pwdStartTime" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdStartTime;
		}

		public new static pwdStartTime Create(Asn1F.AsnReader Reader)
		{
			pwdStartTime _Result = new pwdStartTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdStartTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdStartTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdExpiryTime : ATTRIBUTE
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
					case "2.5.18.23":   // pwdExpiryTime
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

		public pwdExpiryTime()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "pwdExpiryTime" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdExpiryTime;
		}

		public new static pwdExpiryTime Create(Asn1F.AsnReader Reader)
		{
			pwdExpiryTime _Result = new pwdExpiryTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdExpiryTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdExpiryTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdEndTime : ATTRIBUTE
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
					case "2.5.18.24":   // pwdEndTime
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

		public pwdEndTime()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "pwdEndTime" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdEndTime;
		}

		public new static pwdEndTime Create(Asn1F.AsnReader Reader)
		{
			pwdEndTime _Result = new pwdEndTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdEndTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdEndTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdFails : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.25":   // pwdFails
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

		public pwdFails()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdFails" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdFails;
		}

		public new static pwdFails Create(Asn1F.AsnReader Reader)
		{
			pwdFails _Result = new pwdFails();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdFails _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdFails();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdFailureTime : ATTRIBUTE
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
					case "2.5.18.26":   // pwdFailureTime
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

		public pwdFailureTime()
		{
			this.Type = default(System.DateTimeOffset);
			this.equality_match = new generalizedTimeMatch();
			this.ordering_match = new generalizedTimeOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new generalizedTime().id;
			this.ldapName = new string[] { "pwdFailureTime" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdFailureTime;
		}

		public new static pwdFailureTime Create(Asn1F.AsnReader Reader)
		{
			pwdFailureTime _Result = new pwdFailureTime();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdFailureTime _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdFailureTime();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdGracesUsed : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.27":   // pwdGracesUsed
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

		public pwdGracesUsed()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdGracesUsed" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdGracesUsed;
		}

		public new static pwdGracesUsed Create(Asn1F.AsnReader Reader)
		{
			pwdGracesUsed _Result = new pwdGracesUsed();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdGracesUsed _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdGracesUsed();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userPwdHistory : ATTRIBUTE
	{
		public partial class TypeSeq : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public System.DateTimeOffset time;
			public UserPwd password;

			public static TypeSeq Create(Asn1F.AsnReader Reader)
			{
				TypeSeq _Result = new TypeSeq();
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
				this.time = ReadGeneralizedTime(Reader);
				this.password = UserPwd.Create(Reader);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out TypeSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new TypeSeq();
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
					WriteGeneralizedTime(Writer, this.time);
					this.password.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is TypeSeq _Typed)) return false;
				if (this.GetType() == typeof(TypeSeq) && Object.GetType() != typeof(TypeSeq)) return Object.Equals(this);
				if (!AreEqual(this.time, _Typed.time)) return false;
				if (!AreEqual(this.password, _Typed.password)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.time);
				_Result ^= _Result << 5 ^ CalcHashCode(this.password);
				return _Result;
			}

			public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
			{
				switch (Oid?.Oid)
				{
					case "2.5.18.28":   // userPwdHistory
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

		public userPwdHistory()
		{
			this.Type = new TypeSeq();
			this.equality_match = new userPwdHistoryMatch();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_userPwdHistory;
		}

		public new static userPwdHistory Create(Asn1F.AsnReader Reader)
		{
			userPwdHistory _Result = new userPwdHistory();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPwdHistory _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPwdHistory();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userPwdRecentlyExpired : ATTRIBUTE
	{
		public userPwdRecentlyExpired()
		{
			this.Type = new UserPwd();
			this.equality_match = new userPwd().equality_match;
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_userPwdRecentlyExpired;
		}

		public new static userPwdRecentlyExpired Create(Asn1F.AsnReader Reader)
		{
			userPwdRecentlyExpired _Result = new userPwdRecentlyExpired();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPwdRecentlyExpired _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPwdRecentlyExpired();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdModifyEntryAllowed : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public bool Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBoolean(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBoolean(Writer, this.Value);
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
					case "2.5.18.30":   // pwdModifyEntryAllowed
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

		public pwdModifyEntryAllowed()
		{
			this.Type = default(bool);
			this.equality_match = new booleanMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new boolean().id;
			this.ldapName = new string[] { "pwdModifyEntryAllowed" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdModifyEntryAllowed;
		}

		public new static pwdModifyEntryAllowed Create(Asn1F.AsnReader Reader)
		{
			pwdModifyEntryAllowed _Result = new pwdModifyEntryAllowed();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdModifyEntryAllowed _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdModifyEntryAllowed();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdChangeAllowed : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
		{
			public bool Value;

			public static TypeValue Create(Asn1F.AsnReader Reader)
			{
				TypeValue _Result = new TypeValue();
				_Result.Read(Reader);
				return _Result;
			}

			public override void Read(Asn1F.AsnReader Reader)
			{
				this.Value = ReadBoolean(Reader);
			}

			public override void Write(Asn1F.AsnWriter Writer)
			{
				WriteBoolean(Writer, this.Value);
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
					case "2.5.18.31":   // pwdChangeAllowed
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

		public pwdChangeAllowed()
		{
			this.Type = default(bool);
			this.equality_match = new booleanMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new boolean().id;
			this.ldapName = new string[] { "pwdChangeAllowed" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdChangeAllowed;
		}

		public new static pwdChangeAllowed Create(Asn1F.AsnReader Reader)
		{
			pwdChangeAllowed _Result = new pwdChangeAllowed();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdChangeAllowed _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdChangeAllowed();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdMaxAge : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.32":   // pwdMaxAge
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

		public pwdMaxAge()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdMaxAge" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdMaxAge;
		}

		public new static pwdMaxAge Create(Asn1F.AsnReader Reader)
		{
			pwdMaxAge _Result = new pwdMaxAge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdMaxAge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdMaxAge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdExpiryAge : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.33":   // pwdExpiryAge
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

		public pwdExpiryAge()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdExpiryAge" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdExpiryAge;
		}

		public new static pwdExpiryAge Create(Asn1F.AsnReader Reader)
		{
			pwdExpiryAge _Result = new pwdExpiryAge();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdExpiryAge _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdExpiryAge();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdMinLength : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.34":   // pwdMinLength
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

		public pwdMinLength()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdMinLength" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdMinLength;
		}

		public new static pwdMinLength Create(Asn1F.AsnReader Reader)
		{
			pwdMinLength _Result = new pwdMinLength();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdMinLength _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdMinLength();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdVocabulary : ATTRIBUTE
	{
		public pwdVocabulary()
		{
			this.Type = default(PwdVocabulary);
			this.equality_match = new bitStringMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new pwdVocabularyDescription().id;
			this.ldapName = new string[] { "pwdVocabulary" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdVocabulary;
		}

		public new static pwdVocabulary Create(Asn1F.AsnReader Reader)
		{
			pwdVocabulary _Result = new pwdVocabulary();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdVocabulary _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdVocabulary();
			_Result.Read(Reader);
			return true;
		}
	}

	[System.Flags]
	public enum PwdVocabulary
	{
		noDictionaryWords = 1,
		noPersonNames = 2,
		noGeographicalNames = 4
	}

	public partial class PwdVocabularyValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public PwdVocabulary Value;

		public static PwdVocabularyValue Create(Asn1F.AsnReader Reader)
		{
			PwdVocabularyValue _Result = new PwdVocabularyValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadEnumeration<PwdVocabulary>(Reader);
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteBitString(Writer, this.Value);
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PwdVocabularyValue _Typed)) return false;
			if (this.GetType() == typeof(PwdVocabularyValue) && Object.GetType() != typeof(PwdVocabularyValue)) return Object.Equals(this);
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
				case "2.5.18.35":   // pwdVocabulary
				case "2.5.40.1":   // pwdVocabularyDescription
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

	public partial class pwdAlphabet : ATTRIBUTE
	{
		public pwdAlphabet()
		{
			this.Type = default(string[]);
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new pwdAlphabetDescription().id;
			this.ldapName = new string[] { "pwdAlphabet" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdAlphabet;
		}

		public new static pwdAlphabet Create(Asn1F.AsnReader Reader)
		{
			pwdAlphabet _Result = new pwdAlphabet();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdAlphabet _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdAlphabet();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PwdAlphabetValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public string[] Value;

		public static PwdAlphabetValue Create(Asn1F.AsnReader Reader)
		{
			PwdAlphabetValue _Result = new PwdAlphabetValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<string>(Reader, (Asn1F.AsnReader _Reader1, out string _Item1) => TryReadString(_Reader1, Asn1F.UniversalTagNumber.UTF8String, default, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, string _Item1) => WriteString(_Writer1, _Item1, Asn1F.UniversalTagNumber.UTF8String));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PwdAlphabetValue _Typed)) return false;
			if (this.GetType() == typeof(PwdAlphabetValue) && Object.GetType() != typeof(PwdAlphabetValue)) return Object.Equals(this);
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
				case "2.5.18.36":   // pwdAlphabet
				case "2.5.40.2":   // pwdAlphabetDescription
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

	public partial class pwdDictionaries : ATTRIBUTE
	{
		public pwdDictionaries()
		{
			this.derivation = new uri();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "pwdDictionaries" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdDictionaries;
		}

		public new static pwdDictionaries Create(Asn1F.AsnReader Reader)
		{
			pwdDictionaries _Result = new pwdDictionaries();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdDictionaries _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdDictionaries();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdExpiryWarning : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.38":   // pwdExpiryWarning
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

		public pwdExpiryWarning()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdExpiryWarning" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdExpiryWarning;
		}

		public new static pwdExpiryWarning Create(Asn1F.AsnReader Reader)
		{
			pwdExpiryWarning _Result = new pwdExpiryWarning();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdExpiryWarning _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdExpiryWarning();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdGraces : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.39":   // pwdGraces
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

		public pwdGraces()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdGraces" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdGraces;
		}

		public new static pwdGraces Create(Asn1F.AsnReader Reader)
		{
			pwdGraces _Result = new pwdGraces();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdGraces _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdGraces();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdFailureDuration : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.40":   // pwdFailureDuration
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

		public pwdFailureDuration()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdFailureDuration" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdFailureDuration;
		}

		public new static pwdFailureDuration Create(Asn1F.AsnReader Reader)
		{
			pwdFailureDuration _Result = new pwdFailureDuration();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdFailureDuration _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdFailureDuration();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdLockoutDuration : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.41":   // pwdLockoutDuration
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

		public pwdLockoutDuration()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdLockoutDuration" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdLockoutDuration;
		}

		public new static pwdLockoutDuration Create(Asn1F.AsnReader Reader)
		{
			pwdLockoutDuration _Result = new pwdLockoutDuration();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdLockoutDuration _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdLockoutDuration();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdMaxFailures : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.42":   // pwdMaxFailures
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

		public pwdMaxFailures()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdMaxFailures" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdMaxFailures;
		}

		public new static pwdMaxFailures Create(Asn1F.AsnReader Reader)
		{
			pwdMaxFailures _Result = new pwdMaxFailures();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdMaxFailures _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdMaxFailures();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdMaxTimeInHistory : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.43":   // pwdMaxTimeInHistory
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

		public pwdMaxTimeInHistory()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdMaxTimeInHistory" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdMaxTimeInHistory;
		}

		public new static pwdMaxTimeInHistory Create(Asn1F.AsnReader Reader)
		{
			pwdMaxTimeInHistory _Result = new pwdMaxTimeInHistory();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdMaxTimeInHistory _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdMaxTimeInHistory();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdMinTimeInHistory : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.44":   // pwdMinTimeInHistory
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

		public pwdMinTimeInHistory()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdMinTimeInHistory" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdMinTimeInHistory;
		}

		public new static pwdMinTimeInHistory Create(Asn1F.AsnReader Reader)
		{
			pwdMinTimeInHistory _Result = new pwdMinTimeInHistory();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdMinTimeInHistory _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdMinTimeInHistory();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdHistorySlots : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.45":   // pwdHistorySlots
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

		public pwdHistorySlots()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdHistorySlots" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdHistorySlots;
		}

		public new static pwdHistorySlots Create(Asn1F.AsnReader Reader)
		{
			pwdHistorySlots _Result = new pwdHistorySlots();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdHistorySlots _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdHistorySlots();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdRecentlyExpiredDuration : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "2.5.18.46":   // pwdRecentlyExpiredDuration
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

		public pwdRecentlyExpiredDuration()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.equality_match = new integerMatch();
			this.ordering_match = new integerOrderingMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "pwdRecentlyExpiredDuration" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdRecentlyExpiredDuration;
		}

		public new static pwdRecentlyExpiredDuration Create(Asn1F.AsnReader Reader)
		{
			pwdRecentlyExpiredDuration _Result = new pwdRecentlyExpiredDuration();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdRecentlyExpiredDuration _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdRecentlyExpiredDuration();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdEncAlg : ATTRIBUTE
	{
		public pwdEncAlg()
		{
			this.Type = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
			this.equality_match = new pwdEncAlgMatch();
			this.single_valued = true;
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new pwdEncAlgDescription().id;
			this.ldapName = new string[] { "pwdEncAlg" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_oa_pwdEncAlg;
		}

		public new static pwdEncAlg Create(Asn1F.AsnReader Reader)
		{
			pwdEncAlg _Result = new pwdEncAlg();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdEncAlg _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdEncAlg();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userPwdMatch : MATCHING_RULE
	{
		public userPwdMatch()
		{
			this.AssertionType = new UserPwd();
			this.ldapSyntax = new userPwdDescription().id;
			this.ldapName = new string[] { "userPwdMatch" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_mr_userPwdMatch;
		}

		public new static userPwdMatch Create(Asn1F.AsnReader Reader)
		{
			userPwdMatch _Result = new userPwdMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPwdMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPwdMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdEncAlgMatch : MATCHING_RULE
	{
		public pwdEncAlgMatch()
		{
			this.AssertionType = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
			this.ldapSyntax = new pwdEncAlgDescription().id;
			this.ldapName = new string[] { "pwdEncAlgMatch" };
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_mr_pwdEncAlgMatch;
		}

		public new static pwdEncAlgMatch Create(Asn1F.AsnReader Reader)
		{
			pwdEncAlgMatch _Result = new pwdEncAlgMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdEncAlgMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdEncAlgMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userPwdHistoryMatch : MATCHING_RULE
	{
		public userPwdHistoryMatch()
		{
			this.AssertionType = new UserPwd();
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_mr_userPwdHistoryMatch;
		}

		public new static userPwdHistoryMatch Create(Asn1F.AsnReader Reader)
		{
			userPwdHistoryMatch _Result = new userPwdHistoryMatch();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPwdHistoryMatch _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPwdHistoryMatch();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userPwdDescription : SYNTAX_NAME
	{
		public userPwdDescription()
		{
			this.ldapDesc = "User Password Description";
			this.Type = new UserPwd();
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_asx_userPwdDescription;
		}

		public new static userPwdDescription Create(Asn1F.AsnReader Reader)
		{
			userPwdDescription _Result = new userPwdDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPwdDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPwdDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdVocabularyDescription : SYNTAX_NAME
	{
		public pwdVocabularyDescription()
		{
			this.ldapDesc = "Password Vocabulary Description";
			this.Type = default(PwdVocabulary);
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_asx_pwdVocabularyDescription;
		}

		public new static pwdVocabularyDescription Create(Asn1F.AsnReader Reader)
		{
			pwdVocabularyDescription _Result = new pwdVocabularyDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdVocabularyDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdVocabularyDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdAlphabetDescription : SYNTAX_NAME
	{
		public pwdAlphabetDescription()
		{
			this.ldapDesc = "Password Alphabet Description";
			this.Type = default(string[]);
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_asx_pwdAlphabetDescription;
		}

		public new static pwdAlphabetDescription Create(Asn1F.AsnReader Reader)
		{
			pwdAlphabetDescription _Result = new pwdAlphabetDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdAlphabetDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdAlphabetDescription();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pwdEncAlgDescription : SYNTAX_NAME
	{
		public pwdEncAlgDescription()
		{
			this.ldapDesc = "Password Alphabet Description";
			this.Type = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
			this.id = Waher.Security.PKCS.Certificates.PasswordPolicy._DefinedValues.id_asx_pwdEncAlgDescription;
		}

		public new static pwdEncAlgDescription Create(Asn1F.AsnReader Reader)
		{
			pwdEncAlgDescription _Result = new pwdEncAlgDescription();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pwdEncAlgDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pwdEncAlgDescription();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
