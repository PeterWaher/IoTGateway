using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.DirectoryAbstractService;
using Waher.Security.PKCS.Certificates.SelectedAttributeTypes;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\LdapSystemSchema.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.LdapSystemSchema
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_lat_namingContexts = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 5);
		public static readonly Asn1.ObjectId id_lat_altServer = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 6);
		public static readonly Asn1.ObjectId id_lat_supportedExtension = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 7);
		public static readonly Asn1.ObjectId id_lat_supportedControl = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 13);
		public static readonly Asn1.ObjectId id_lat_supportedSASLMechanisms = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 14);
		public static readonly Asn1.ObjectId id_lat_supportedLDAPVersion = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 15);
		public static readonly Asn1.ObjectId id_soa_ldapSyntaxes = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lat, 16);
		public static readonly Asn1.ObjectId id_oat_supportedFeatures = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oat, 5);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet teletexStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet printableStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet bmpStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet universalStringSize = new Asn1.Construct.AllValues();
		public static readonly Asn1.Construct.ISet uTF8StringSize = new Asn1.Construct.AllValues();
	}

	public partial class namingContexts : ATTRIBUTE
	{
		public namingContexts()
		{
			this.Type = default(Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][]);
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new dn().id;
			this.ldapName = new string[] { "namingContexts" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_lat_namingContexts;
		}

		public new static namingContexts Create(Asn1F.AsnReader Reader)
		{
			namingContexts _Result = new namingContexts();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out namingContexts _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new namingContexts();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class altServer : ATTRIBUTE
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
					case "1.3.6.1.4.1.1466.101.120.6":   // altServer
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

		public altServer()
		{
			this.Type = default(string);
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new ia5String().id;
			this.ldapName = new string[] { "altServer" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_lat_altServer;
		}

		public new static altServer Create(Asn1F.AsnReader Reader)
		{
			altServer _Result = new altServer();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out altServer _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new altServer();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedExtension : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "1.3.6.1.4.1.1466.101.120.7":   // supportedExtension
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

		public supportedExtension()
		{
			this.Type = default(Asn1.ObjectId);
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "supportedExtension" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_lat_supportedExtension;
		}

		public new static supportedExtension Create(Asn1F.AsnReader Reader)
		{
			supportedExtension _Result = new supportedExtension();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedExtension _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedExtension();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedControl : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "1.3.6.1.4.1.1466.101.120.13":   // supportedControl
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

		public supportedControl()
		{
			this.Type = default(Asn1.ObjectId);
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "supportedControl" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_lat_supportedControl;
		}

		public new static supportedControl Create(Asn1F.AsnReader Reader)
		{
			supportedControl _Result = new supportedControl();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedControl _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedControl();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedSASLMechanisms : ATTRIBUTE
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
					case "1.3.6.1.4.1.1466.101.120.14":   // supportedSASLMechanisms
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

		public supportedSASLMechanisms()
		{
			this.Type = new TypeChoice();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new directoryString().id;
			this.ldapName = new string[] { "supportedSASLMechanisms" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_lat_supportedSASLMechanisms;
		}

		public new static supportedSASLMechanisms Create(Asn1F.AsnReader Reader)
		{
			supportedSASLMechanisms _Result = new supportedSASLMechanisms();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedSASLMechanisms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedSASLMechanisms();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedLDAPVersion : ATTRIBUTE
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
					case "1.3.6.1.4.1.1466.101.120.15":   // supportedLDAPVersion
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

		public supportedLDAPVersion()
		{
			this.Type = default(System.Numerics.BigInteger);
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new integer().id;
			this.ldapName = new string[] { "supportedLDAPVersion" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_lat_supportedLDAPVersion;
		}

		public new static supportedLDAPVersion Create(Asn1F.AsnReader Reader)
		{
			supportedLDAPVersion _Result = new supportedLDAPVersion();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedLDAPVersion _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedLDAPVersion();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedFeatures : ATTRIBUTE
	{
		public partial class TypeValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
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
					case "1.3.6.1.4.1.4203.1.3.5":   // supportedFeatures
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

		public supportedFeatures()
		{
			this.Type = default(Asn1.ObjectId);
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.dSAOperation;
			this.ldapSyntax = new oid().id;
			this.ldapName = new string[] { "supportedFeatures" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_oat_supportedFeatures;
		}

		public new static supportedFeatures Create(Asn1F.AsnReader Reader)
		{
			supportedFeatures _Result = new supportedFeatures();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedFeatures _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedFeatures();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class ldapSyntaxes : ATTRIBUTE
	{
		public ldapSyntaxes()
		{
			this.Type = new LdapSyntaxDescription();
			this.equality_match = new objectIdentifierFirstComponentMatch();
			this.usage = Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeUsage.directoryOperation;
			this.ldapSyntax = new ldapSyntaxDescription().id;
			this.ldapName = new string[] { "ldapSyntax" };
			this.id = Waher.Security.PKCS.Certificates.LdapSystemSchema._DefinedValues.id_soa_ldapSyntaxes;
		}

		public new static ldapSyntaxes Create(Asn1F.AsnReader Reader)
		{
			ldapSyntaxes _Result = new ldapSyntaxes();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ldapSyntaxes _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ldapSyntaxes();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class LdapSyntaxDescription : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Asn1.ObjectId identifier;
		public UnboundedDirectoryString description;

		public static LdapSyntaxDescription Create(Asn1F.AsnReader Reader)
		{
			LdapSyntaxDescription _Result = new LdapSyntaxDescription();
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
			UnboundedDirectoryString.TryCreate(Reader, out this.description);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out LdapSyntaxDescription _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new LdapSyntaxDescription();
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
				if (!(this.description is null))
					this.description.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is LdapSyntaxDescription _Typed)) return false;
			if (this.GetType() == typeof(LdapSyntaxDescription) && Object.GetType() != typeof(LdapSyntaxDescription)) return Object.Equals(this);
			if (!AreEqual(this.identifier, _Typed.identifier)) return false;
			if (!AreEqual(this.description, _Typed.description)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.identifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.description);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.3.6.1.4.1.1466.101.120.16":   // ldapSyntaxes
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

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
