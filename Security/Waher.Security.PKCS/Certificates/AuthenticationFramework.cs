using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.SupportedInformationObjects;
using Waher.Security.PKCS.Certificates.CertificateExtensions;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\AuthenticationFramework.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.AuthenticationFramework
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.ObjectId id_ecPublicKey = new Asn1.ObjectId(1 /* iso */, 2 /* member_body */, 840 /* us */, 10045 /* ansi_X9_62 */, 2 /* keyType */, 1);
		public static readonly Asn1.ObjectId dummyCurv = new Asn1.ObjectId(2, 5, 5);
		public static readonly Asn1.ObjectId der = new Asn1.ObjectId(2 /* joint_iso_itu_t */, 1 /* asn1 */, 2 /* ber_derived */, 1 /* distinguished_encoding */);
		public static readonly Asn1.ObjectId id_oc_cRLDistributionPoint = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 19);
		public static readonly Asn1.ObjectId id_oc_pkiUser = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 21);
		public static readonly Asn1.ObjectId id_oc_pkiCA = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 22);
		public static readonly Asn1.ObjectId id_oc_deltaCRL = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 23);
		public static readonly Asn1.ObjectId id_oc_cpCps = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 30);
		public static readonly Asn1.ObjectId id_oc_pkiCertPath = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_oc, 31);
		public static readonly Asn1.ObjectId id_nf_cRLDistPtNameForm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_nf, 14);
		public static readonly Asn1.ObjectId id_at_userPassword = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 35);
		public static readonly Asn1.ObjectId id_at_userCertificate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 36);
		public static readonly Asn1.ObjectId id_at_cAcertificate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 37);
		public static readonly Asn1.ObjectId id_at_authorityRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 38);
		public static readonly Asn1.ObjectId id_at_certificateRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 39);
		public static readonly Asn1.ObjectId id_at_crossCertificatePair = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 40);
		public static readonly Asn1.ObjectId id_at_supportedAlgorithms = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 52);
		public static readonly Asn1.ObjectId id_at_deltaRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 53);
		public static readonly Asn1.ObjectId id_at_certificationPracticeStmt = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 68);
		public static readonly Asn1.ObjectId id_at_certificatePolicy = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 69);
		public static readonly Asn1.ObjectId id_at_pkiPath = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 70);
		public static readonly Asn1.ObjectId id_at_eepkCertificateRevocationList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 101);
		public static readonly Asn1.ObjectId id_at_supportedPublicKeyAlgorithms = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_at, 103);
		public static readonly Asn1.ObjectId id_asx_x509SupportedPublicKeyAlgos = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_asx, 10);
		public static readonly Asn1.ObjectId id_lsx_x509Certificate = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 8);
		public static readonly Asn1.ObjectId id_lsx_x509CertificateList = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 9);
		public static readonly Asn1.ObjectId id_lsx_x509CertificatePair = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 10);
		public static readonly Asn1.ObjectId id_lsx_x509SupportedAlgorithm = new Asn1.ObjectId(Waher.Security.PKCS.Certificates.UsefulDefinitions._DefinedValues.id_lsx, 49);
		public static ALGORITHM[] SupportedAlgorithms = new ALGORITHM[]
		{
		};
		public static ALGORITHM[] SupportedAltAlgorithms = new ALGORITHM[]
		{
		};
		public static readonly Asn1.Construct.ISet TypeInSet = new Asn1.Construct.AllValues();
		public static EXTENSION[] ExtensionSet = new EXTENSION[]
		{
		};
		public static readonly Asn1.Construct.ISet extensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet certificationPathSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet theCACertificatesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlEntryExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet crlExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet serialNumberInSet = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
		public static readonly Asn1.Construct.ISet entriesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet entryExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet avlExtensionsSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet ldapNameSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet intendedCertificatePoliciesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet nameSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static TYPE_IDENTIFIER[] Policies = new TYPE_IDENTIFIER[]
		{
		};
		public static readonly Asn1.Construct.ISet TypeSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static ATTRIBUTE[] ExtAttributes = new ATTRIBUTE[]
		{
		};
		public static readonly Asn1.Construct.ISet extensionsSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static ALGORITHM[] SupportedPublicKeyAlgos = new ALGORITHM[]
		{
		};
		public static readonly Asn1.Construct.ISet TypeSize2 = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(0);
	}

	public partial class SIGNATURE : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static SIGNATURE Create(Asn1F.AsnReader Reader)
		{
			SIGNATURE _Result = new SIGNATURE();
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
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SIGNATURE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SIGNATURE();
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
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SIGNATURE _Typed)) return false;
			if (this.GetType() == typeof(SIGNATURE) && Object.GetType() != typeof(SIGNATURE)) return Object.Equals(this);
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}
	}

	public partial class HASH : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] hashValue;

		public static HASH Create(Asn1F.AsnReader Reader)
		{
			HASH _Result = new HASH();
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
			this.hashValue = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out HASH _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new HASH();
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
				WriteBitString(Writer, this.hashValue);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is HASH _Typed)) return false;
			if (this.GetType() == typeof(HASH) && Object.GetType() != typeof(HASH)) return Object.Equals(this);
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.hashValue, _Typed.hashValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.hashValue);
			return _Result;
		}
	}

	public partial class ALGORITHM : Asn1.Construct
	{
		public object Type;
		public object DynParms;
		public object Transfer;
		public Asn1.ObjectId id;

		public ALGORITHM()
		{
		}

		public static ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			ALGORITHM _Result = new ALGORITHM();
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
			TryReadAny(Reader, this.Type, out this.Type);
			TryReadAny(Reader, this.DynParms, out this.DynParms);
			TryReadAny(Reader, this.Transfer, out this.Transfer);
			this.id = ReadObjectId(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ALGORITHM();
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
				if (!(this.Type is null))
					WriteAny(Writer, this.Type);
				if (!(this.DynParms is null))
					WriteAny(Writer, this.DynParms);
				if (!(this.Transfer is null))
					WriteAny(Writer, this.Transfer);
				WriteObjectId(Writer, this.id);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(ALGORITHM) && Object.GetType() != typeof(ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			if (!AreEqual(this.DynParms, _Typed.DynParms)) return false;
			if (!AreEqual(this.Transfer, _Typed.Transfer)) return false;
			if (!AreEqual(this.id, _Typed.id)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			_Result ^= _Result << 5 ^ CalcHashCode(this.DynParms);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Transfer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			return _Result;
		}
	}

	public interface IALGORITHM_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ALGORITHM_Type : Asn1.IdentifiableType, IALGORITHM_Type
	{
	}

	public interface IALGORITHM_DynParms : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ALGORITHM_DynParms : Asn1.IdentifiableType, IALGORITHM_DynParms
	{
	}

	public interface IALGORITHM_Transfer : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ALGORITHM_Transfer : Asn1.IdentifiableType, IALGORITHM_Transfer
	{
	}

	public partial class AlgorithmWithInvoke : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public IALGORITHM_Type parameters;
		public byte[] _rawparameters;
		public IALGORITHM_DynParms dynamParms;
		public byte[] _rawdynamParms;
		public IALGORITHM_Transfer transfer;
		public byte[] _rawtransfer;

		public static AlgorithmWithInvoke Create(Asn1F.AsnReader Reader)
		{
			AlgorithmWithInvoke _Result = new AlgorithmWithInvoke();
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
			TryReadEncodedExplicit(Reader, 0, this._rawparameters, out this._rawparameters);
			TryReadEncodedExplicit(Reader, 1, this._rawdynamParms, out this._rawdynamParms);
			TryReadEncodedExplicit(Reader, 2, this._rawtransfer, out this._rawtransfer);

			this.parameters = DecodeIdentifiable<IALGORITHM_Type>(this.algorithm, this._rawparameters, Reader.RuleSet);
			this.dynamParms = DecodeIdentifiable<IALGORITHM_DynParms>(this.algorithm, this._rawdynamParms, Reader.RuleSet);
			this.transfer = DecodeIdentifiable<IALGORITHM_Transfer>(this.algorithm, this._rawtransfer, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AlgorithmWithInvoke _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AlgorithmWithInvoke();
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
				if (!(this.parameters is null) || !(this._rawparameters is null))
					WriteEncodedExplicit(Writer, 0, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
				if (!(this.dynamParms is null) || !(this._rawdynamParms is null))
					WriteEncodedExplicit(Writer, 1, EncodeIdentifiable(this.dynamParms, this._rawdynamParms, Writer.RuleSet));
				if (!(this.transfer is null) || !(this._rawtransfer is null))
					WriteEncodedExplicit(Writer, 2, EncodeIdentifiable(this.transfer, this._rawtransfer, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AlgorithmWithInvoke _Typed)) return false;
			if (this.GetType() == typeof(AlgorithmWithInvoke) && Object.GetType() != typeof(AlgorithmWithInvoke)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
			if (!AreEqualIdentifiable(this.dynamParms, this._rawdynamParms, _Typed.dynamParms, _Typed._rawdynamParms)) return false;
			if (!AreEqualIdentifiable(this.transfer, this._rawtransfer, _Typed.transfer, _Typed._rawtransfer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			return _Result;
		}
	}

	public partial class AlgorithmIdentifier : EXTENSION_ExtnType, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type
	{
		public Asn1.ObjectId algorithm;
		public IALGORITHM_Type parameters;
		public byte[] _rawparameters;

		public static Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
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
			TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

			this.parameters = DecodeIdentifiable<IALGORITHM_Type>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier();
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
				if (!(this.parameters is null) || !(this._rawparameters is null))
					WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AlgorithmIdentifier _Typed)) return false;
			if (this.GetType() == typeof(AlgorithmIdentifier) && Object.GetType() != typeof(AlgorithmIdentifier)) return Object.Equals(this);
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.29.73":   // altSignatureAlgorithm
				case "2.5.13.40":   // algorithmIdentifierMatch
				case "1.3.6.1.1.15.7":   // algorithmIdentifier
				case "2.5.18.47":   // pwdEncAlg
				case "2.5.13.73":   // pwdEncAlgMatch
				case "2.5.40.3":   // pwdEncAlgDescription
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

	public partial class AlgoInvoke : Asn1.Construct
	{
		public object dynamParms;
		public object transfer;

		public static AlgoInvoke Create(Asn1F.AsnReader Reader)
		{
			AlgoInvoke _Result = new AlgoInvoke();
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
			TryReadAnyExplicit(Reader, 1, this.dynamParms, out this.dynamParms);
			TryReadAnyExplicit(Reader, 2, this.transfer, out this.transfer);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out AlgoInvoke _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new AlgoInvoke();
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
				if (!(this.dynamParms is null))
					WriteAnyExplicit(Writer, 1, this.dynamParms);
				if (!(this.transfer is null))
					WriteAnyExplicit(Writer, 2, this.transfer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is AlgoInvoke _Typed)) return false;
			if (this.GetType() == typeof(AlgoInvoke) && Object.GetType() != typeof(AlgoInvoke)) return Object.Equals(this);
			if (!AreEqual(this.dynamParms, _Typed.dynamParms)) return false;
			if (!AreEqual(this.transfer, _Typed.transfer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.dynamParms);
			_Result ^= _Result << 5 ^ CalcHashCode(this.transfer);
			return _Result;
		}
	}

	public partial class FingerPrint : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] fingerprint;

		public static FingerPrint Create(Asn1F.AsnReader Reader)
		{
			FingerPrint _Result = new FingerPrint();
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
			this.fingerprint = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out FingerPrint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new FingerPrint();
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
				WriteBitString(Writer, this.fingerprint);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is FingerPrint _Typed)) return false;
			if (this.GetType() == typeof(FingerPrint) && Object.GetType() != typeof(FingerPrint)) return Object.Equals(this);
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.fingerprint, _Typed.fingerprint)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fingerprint);
			return _Result;
		}
	}

	public partial class ecPublicKey : ALGORITHM
	{
		public ecPublicKey()
		{
			this.Type = default(Asn1.ObjectId);
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_ecPublicKey;
		}

		public new static ecPublicKey Create(Asn1F.AsnReader Reader)
		{
			ecPublicKey _Result = new ecPublicKey();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out ecPublicKey _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new ecPublicKey();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SupportedCurvesValue : ALGORITHM_Type
	{
		public Asn1.ObjectId Value;

		public static SupportedCurvesValue Create(Asn1F.AsnReader Reader)
		{
			SupportedCurvesValue _Result = new SupportedCurvesValue();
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
			if (!(Object is SupportedCurvesValue _Typed)) return false;
			if (this.GetType() == typeof(SupportedCurvesValue) && Object.GetType() != typeof(SupportedCurvesValue)) return Object.Equals(this);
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
				case "1.2.840.10045.2.1":   // ecPublicKey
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

	public partial class Certificate : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public TBSCertificate toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static Certificate Create(Asn1F.AsnReader Reader)
		{
			Certificate _Result = new Certificate();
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
			this.toBeSigned = TBSCertificate.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Certificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Certificate();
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
			if (!(Object is Certificate _Typed)) return false;
			if (this.GetType() == typeof(Certificate) && Object.GetType() != typeof(Certificate)) return Object.Equals(this);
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
				case "2.5.4.36":   // userCertificate
				case "2.5.4.37":   // cACertificate
				case "1.3.6.1.4.1.1466.115.121.1.8":   // x509Certificate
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

	public partial class TBSCertificate : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Version? version = Waher.Security.PKCS.Certificates.AuthenticationFramework.Version.v1;
		public System.Numerics.BigInteger serialNumber;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signature;
		public Name issuer;
		public Validity validity;
		public Name subject;
		public SubjectPublicKeyInfo subjectPublicKeyInfo;
		public byte[] issuerUniqueIdentifier;
		public byte[] subjectUniqueIdentifier;
		public Extension[] extensions;

		public static TBSCertificate Create(Asn1F.AsnReader Reader)
		{
			TBSCertificate _Result = new TBSCertificate();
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
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Version>(Reader, 0, this.version, out this.version);
			this.serialNumber = ReadInteger(Reader);
			this.signature = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.issuer = Name.Create(Reader);
			this.validity = Validity.Create(Reader);
			this.subject = Name.Create(Reader);
			this.subjectPublicKeyInfo = SubjectPublicKeyInfo.Create(Reader);
			TryReadBitStringImplicit(Reader, 1, this.issuerUniqueIdentifier, out this.issuerUniqueIdentifier);
			TryReadBitStringImplicit(Reader, 2, this.subjectUniqueIdentifier, out this.subjectUniqueIdentifier);
			TryReadArrayExplicit<Extension>(Reader, 3, (Asn1F.AsnReader _Reader1, out Extension _Item1) => Extension.TryCreate(_Reader1, out _Item1), this.extensions, out this.extensions);
			if (!(this.extensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
					throw new Asn1F.AsnContentException("extensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TBSCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TBSCertificate();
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
				if (this.version.HasValue && !this.version.Value.Equals(Waher.Security.PKCS.Certificates.AuthenticationFramework.Version.v1))
					WriteIntegerExplicit(Writer, 0, (long)this.version.Value);
				WriteInteger(Writer, this.serialNumber);
				this.signature.Write(Writer);
				this.issuer.Write(Writer);
				this.validity.Write(Writer);
				this.subject.Write(Writer);
				this.subjectPublicKeyInfo.Write(Writer);
				if (!(this.issuerUniqueIdentifier is null))
					WriteBitStringImplicit(Writer, 1, this.issuerUniqueIdentifier);
				if (!(this.subjectUniqueIdentifier is null))
					WriteBitStringImplicit(Writer, 2, this.subjectUniqueIdentifier);
				if (!(this.extensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize)))
						throw new Asn1F.AsnContentException("extensions out of bounds.");
				}
				if (!(this.extensions is null))
					WriteArrayExplicit(Writer, 3, this.extensions, (Asn1F.AsnWriter _Writer1, Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TBSCertificate _Typed)) return false;
			if (this.GetType() == typeof(TBSCertificate) && Object.GetType() != typeof(TBSCertificate)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.validity, _Typed.validity)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.subjectPublicKeyInfo, _Typed.subjectPublicKeyInfo)) return false;
			if (!AreEqual(this.issuerUniqueIdentifier, _Typed.issuerUniqueIdentifier)) return false;
			if (!AreEqual(this.subjectUniqueIdentifier, _Typed.subjectUniqueIdentifier)) return false;
			if (!AreEqual(this.extensions, _Typed.extensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.validity);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPublicKeyInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerUniqueIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectUniqueIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensions);
			return _Result;
		}
	}

	[Asn1.Extensible]
	public enum Version : long
	{
		v1 = 0,
		v2 = 1,
		v3 = 2
	}

	public partial class Validity : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time notBefore;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time notAfter;

		public static Validity Create(Asn1F.AsnReader Reader)
		{
			Validity _Result = new Validity();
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
			this.notBefore = Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.Create(Reader);
			this.notAfter = Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Validity _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Validity();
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
				this.notBefore.Write(Writer);
				this.notAfter.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Validity _Typed)) return false;
			if (this.GetType() == typeof(Validity) && Object.GetType() != typeof(Validity)) return Object.Equals(this);
			if (!AreEqual(this.notBefore, _Typed.notBefore)) return false;
			if (!AreEqual(this.notAfter, _Typed.notAfter)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.notBefore);
			_Result ^= _Result << 5 ^ CalcHashCode(this.notAfter);
			return _Result;
		}
	}

	public partial class SubjectPublicKeyInfo : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithm;
		public byte[] subjectPublicKey;

		public static SubjectPublicKeyInfo Create(Asn1F.AsnReader Reader)
		{
			SubjectPublicKeyInfo _Result = new SubjectPublicKeyInfo();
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
			this.algorithm = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.subjectPublicKey = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SubjectPublicKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SubjectPublicKeyInfo();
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
				this.algorithm.Write(Writer);
				WriteBitString(Writer, this.subjectPublicKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SubjectPublicKeyInfo _Typed)) return false;
			if (this.GetType() == typeof(SubjectPublicKeyInfo) && Object.GetType() != typeof(SubjectPublicKeyInfo)) return Object.Equals(this);
			if (!AreEqual(this.algorithm, _Typed.algorithm)) return false;
			if (!AreEqual(this.subjectPublicKey, _Typed.subjectPublicKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPublicKey);
			return _Result;
		}
	}

	public partial class Time : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.IMATCHING_RULE_AssertionType
	{
		public enum _Options
		{
			utcTime,
			generalizedTime
		}

		public _Options _choice;
		public System.DateTimeOffset? utcTime;
		public System.DateTimeOffset? generalizedTime;

		public static Waher.Security.PKCS.Certificates.AuthenticationFramework.Time Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AuthenticationFramework.Time _Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.Time();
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

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AuthenticationFramework.Time _Result)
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

			_Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.Time();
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

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "1.2.840.113549.1.9.5":   // signingTime
				case "1.2.840.113549.1.9.27.2":   // signingTimeMatch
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

	public partial class Extension : Asn1.Construct
	{
		public Asn1.ObjectId extnId;
		public bool? critical = false;
		public IEXTENSION_ExtnType extnValue;
		public byte[] _rawextnValue;

		public static Extension Create(Asn1F.AsnReader Reader)
		{
			Extension _Result = new Extension();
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
			this.extnId = ReadObjectId(Reader);
			TryReadBoolean(Reader, this.critical, out this.critical);
			this._rawextnValue = ReadOctetString(Reader);

			this.extnValue = DecodeIdentifiable<IEXTENSION_ExtnType>(this.extnId, this._rawextnValue, Asn1F.AsnEncodingRules.DER);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Extension _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Extension();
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
				WriteObjectId(Writer, this.extnId);
				if (this.critical.HasValue && !this.critical.Value.Equals(false))
					WriteBoolean(Writer, this.critical.Value);
				WriteOctetString(Writer, EncodeIdentifiable(this.extnValue, this._rawextnValue, Asn1F.AsnEncodingRules.DER));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Extension _Typed)) return false;
			if (this.GetType() == typeof(Extension) && Object.GetType() != typeof(Extension)) return Object.Equals(this);
			if (!AreEqual(this.extnId, _Typed.extnId)) return false;
			if (!AreEqual(this.critical, _Typed.critical)) return false;
			if (!AreEqualIdentifiable(this.extnValue, this._rawextnValue, _Typed.extnValue, _Typed._rawextnValue)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.extnId);
			_Result ^= _Result << 5 ^ CalcHashCode(this.critical);
			return _Result;
		}
	}

	public partial class EXTENSION : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object ExtnType;

		public EXTENSION()
		{
		}

		public static EXTENSION Create(Asn1F.AsnReader Reader)
		{
			EXTENSION _Result = new EXTENSION();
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
			this.id = ReadObjectId(Reader);
			this.ExtnType = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out EXTENSION _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new EXTENSION();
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
				WriteObjectId(Writer, this.id);
				WriteAny(Writer, this.ExtnType);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is EXTENSION _Typed)) return false;
			if (this.GetType() == typeof(EXTENSION) && Object.GetType() != typeof(EXTENSION)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.ExtnType, _Typed.ExtnType)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ExtnType);
			return _Result;
		}
	}

	public interface IEXTENSION_ExtnType : Asn1.IIdentifiableType
	{
	}

	public abstract partial class EXTENSION_ExtnType : Asn1.IdentifiableType, IEXTENSION_ExtnType
	{
	}

	public partial class Certificates : Asn1.Construct
	{
		public Certificate userCertificate;
		public Certificate[][] certificationPath;

		public static Certificates Create(Asn1F.AsnReader Reader)
		{
			Certificates _Result = new Certificates();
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
			this.userCertificate = Certificate.Create(Reader);
			TryReadSequenceOf<Certificate[]>(Reader, (Asn1F.AsnReader _Reader1, out Certificate[] _Item1) => TryReadSetOf<Certificate>(_Reader1, (Asn1F.AsnReader _Reader2, out Certificate _Item2) => Certificate.TryCreate(_Reader2, out _Item2), default, out _Item1), this.certificationPath, out this.certificationPath);
			if (!(this.certificationPath is null))
			{
				if (!(Asn1.Construct.CheckSize(this.certificationPath, _DefinedValues.certificationPathSize)))
					throw new Asn1F.AsnContentException("certificationPath out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Certificates _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Certificates();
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
				this.userCertificate.Write(Writer);
				if (!(this.certificationPath is null))
				{
					if (!(Asn1.Construct.CheckSize(this.certificationPath, _DefinedValues.certificationPathSize)))
						throw new Asn1F.AsnContentException("certificationPath out of bounds.");
				}
				if (!(this.certificationPath is null))
					WriteArray(Writer, this.certificationPath, (Asn1F.AsnWriter _Writer1, Certificate[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Certificate _Item2) => _Item2.Write(_Writer2)));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Certificates _Typed)) return false;
			if (this.GetType() == typeof(Certificates) && Object.GetType() != typeof(Certificates)) return Object.Equals(this);
			if (!AreEqual(this.userCertificate, _Typed.userCertificate)) return false;
			if (!AreEqual(this.certificationPath, _Typed.certificationPath)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.userCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificationPath);
			return _Result;
		}
	}

	public partial class CertificationPath : Asn1.Construct
	{
		public Certificate userCertificate;
		public CertificatePair[] theCACertificates;

		public static Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath _Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath();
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
			this.userCertificate = Certificate.Create(Reader);
			TryReadSequenceOf<CertificatePair>(Reader, (Asn1F.AsnReader _Reader1, out CertificatePair _Item1) => CertificatePair.TryCreate(_Reader1, out _Item1), this.theCACertificates, out this.theCACertificates);
			if (!(this.theCACertificates is null))
			{
				if (!(Asn1.Construct.CheckSize(this.theCACertificates, _DefinedValues.theCACertificatesSize)))
					throw new Asn1F.AsnContentException("theCACertificates out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.CertificationPath();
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
				this.userCertificate.Write(Writer);
				if (!(this.theCACertificates is null))
				{
					if (!(Asn1.Construct.CheckSize(this.theCACertificates, _DefinedValues.theCACertificatesSize)))
						throw new Asn1F.AsnContentException("theCACertificates out of bounds.");
				}
				if (!(this.theCACertificates is null))
					WriteArray(Writer, this.theCACertificates, (Asn1F.AsnWriter _Writer1, CertificatePair _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificationPath _Typed)) return false;
			if (this.GetType() == typeof(CertificationPath) && Object.GetType() != typeof(CertificationPath)) return Object.Equals(this);
			if (!AreEqual(this.userCertificate, _Typed.userCertificate)) return false;
			if (!AreEqual(this.theCACertificates, _Typed.theCACertificates)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.userCertificate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.theCACertificates);
			return _Result;
		}
	}

	public partial class PkiPathValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public Certificate[] Value;

		public static PkiPathValue Create(Asn1F.AsnReader Reader)
		{
			PkiPathValue _Result = new PkiPathValue();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			this.Value = ReadSequenceOf<Certificate>(Reader, (Asn1F.AsnReader _Reader1, out Certificate _Item1) => Certificate.TryCreate(_Reader1, out _Item1));
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			WriteArray(Writer, this.Value, (Asn1F.AsnWriter _Writer1, Certificate _Item1) => _Item1.Write(_Writer1));
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PkiPathValue _Typed)) return false;
			if (this.GetType() == typeof(PkiPathValue) && Object.GetType() != typeof(PkiPathValue)) return Object.Equals(this);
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
				case "2.5.4.70":   // pkiPath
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

	public partial class CertificateList : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public CertificateListContent toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static CertificateList Create(Asn1F.AsnReader Reader)
		{
			CertificateList _Result = new CertificateList();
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
			this.toBeSigned = CertificateListContent.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateList();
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
			if (!(Object is CertificateList _Typed)) return false;
			if (this.GetType() == typeof(CertificateList) && Object.GetType() != typeof(CertificateList)) return Object.Equals(this);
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
				case "2.5.4.39":   // certificateRevocationList
				case "2.5.4.101":   // eepkCertificateRevocationList
				case "2.5.4.38":   // authorityRevocationList
				case "2.5.4.53":   // deltaRevocationList
				case "1.3.6.1.4.1.1466.115.121.1.9":   // x509CertificateList
				case "2.5.4.59":   // attributeCertificateRevocationList
				case "2.5.4.102":   // eeAttrCertificateRevocationList
				case "2.5.4.63":   // attributeAuthorityRevocationList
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

	public partial class CertificateListContent : Asn1.Construct
	{
		public partial class revokedCertificatesSeq : Asn1.Construct
		{
			public System.Numerics.BigInteger serialNumber;
			public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time revocationDate;
			public Extension[] crlEntryExtensions;

			public static revokedCertificatesSeq Create(Asn1F.AsnReader Reader)
			{
				revokedCertificatesSeq _Result = new revokedCertificatesSeq();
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
				this.revocationDate = Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.Create(Reader);
				TryReadSequenceOf<Extension>(Reader, (Asn1F.AsnReader _Reader1, out Extension _Item1) => Extension.TryCreate(_Reader1, out _Item1), this.crlEntryExtensions, out this.crlEntryExtensions);
				if (!(this.crlEntryExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlEntryExtensions, _DefinedValues.crlEntryExtensionsSize)))
						throw new Asn1F.AsnContentException("crlEntryExtensions out of bounds.");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out revokedCertificatesSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new revokedCertificatesSeq();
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
					this.revocationDate.Write(Writer);
					if (!(this.crlEntryExtensions is null))
					{
						if (!(Asn1.Construct.CheckSize(this.crlEntryExtensions, _DefinedValues.crlEntryExtensionsSize)))
							throw new Asn1F.AsnContentException("crlEntryExtensions out of bounds.");
					}
					if (!(this.crlEntryExtensions is null))
						WriteArray(Writer, this.crlEntryExtensions, (Asn1F.AsnWriter _Writer1, Extension _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is revokedCertificatesSeq _Typed)) return false;
				if (this.GetType() == typeof(revokedCertificatesSeq) && Object.GetType() != typeof(revokedCertificatesSeq)) return Object.Equals(this);
				if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
				if (!AreEqual(this.revocationDate, _Typed.revocationDate)) return false;
				if (!AreEqual(this.crlEntryExtensions, _Typed.crlEntryExtensions)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
				_Result ^= _Result << 5 ^ CalcHashCode(this.revocationDate);
				_Result ^= _Result << 5 ^ CalcHashCode(this.crlEntryExtensions);
				return _Result;
			}
		}

		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Version? version = Waher.Security.PKCS.Certificates.AuthenticationFramework.Version.v2;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signature;
		public Name issuer;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time thisUpdate;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Time nextUpdate;
		public revokedCertificatesSeq[] revokedCertificates;
		public Extension[] crlExtensions;

		public static CertificateListContent Create(Asn1F.AsnReader Reader)
		{
			CertificateListContent _Result = new CertificateListContent();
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
			TryReadEnumeration<Waher.Security.PKCS.Certificates.AuthenticationFramework.Version>(Reader, Asn1F.UniversalTagNumber.Integer, this.version, out this.version);
			this.signature = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.issuer = Name.Create(Reader);
			this.thisUpdate = Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.Create(Reader);
			Waher.Security.PKCS.Certificates.AuthenticationFramework.Time.TryCreate(Reader, out this.nextUpdate);
			TryReadSequenceOf<revokedCertificatesSeq>(Reader, (Asn1F.AsnReader _Reader1, out revokedCertificatesSeq _Item1) => revokedCertificatesSeq.TryCreate(_Reader1, out _Item1), this.revokedCertificates, out this.revokedCertificates);
			TryReadArrayExplicit<Extension>(Reader, 0, (Asn1F.AsnReader _Reader1, out Extension _Item1) => Extension.TryCreate(_Reader1, out _Item1), this.crlExtensions, out this.crlExtensions);
			if (!(this.crlExtensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.crlExtensions, _DefinedValues.crlExtensionsSize)))
					throw new Asn1F.AsnContentException("crlExtensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificateListContent _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificateListContent();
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
				if (this.version.HasValue && !this.version.Value.Equals(Waher.Security.PKCS.Certificates.AuthenticationFramework.Version.v2))
					WriteInteger(Writer, (long)this.version.Value);
				this.signature.Write(Writer);
				this.issuer.Write(Writer);
				this.thisUpdate.Write(Writer);
				if (!(this.nextUpdate is null))
					this.nextUpdate.Write(Writer);
				if (!(this.revokedCertificates is null))
					WriteArray(Writer, this.revokedCertificates, (Asn1F.AsnWriter _Writer1, revokedCertificatesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.crlExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.crlExtensions, _DefinedValues.crlExtensionsSize)))
						throw new Asn1F.AsnContentException("crlExtensions out of bounds.");
				}
				if (!(this.crlExtensions is null))
					WriteArrayExplicit(Writer, 0, this.crlExtensions, (Asn1F.AsnWriter _Writer1, Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificateListContent _Typed)) return false;
			if (this.GetType() == typeof(CertificateListContent) && Object.GetType() != typeof(CertificateListContent)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.thisUpdate, _Typed.thisUpdate)) return false;
			if (!AreEqual(this.nextUpdate, _Typed.nextUpdate)) return false;
			if (!AreEqual(this.revokedCertificates, _Typed.revokedCertificates)) return false;
			if (!AreEqual(this.crlExtensions, _Typed.crlExtensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.thisUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.nextUpdate);
			_Result ^= _Result << 5 ^ CalcHashCode(this.revokedCertificates);
			_Result ^= _Result << 5 ^ CalcHashCode(this.crlExtensions);
			return _Result;
		}
	}

	public partial class CertAVL : Asn1.Construct
	{
		public TBSCertAVL toBeSigned;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public byte[] signature;

		public static CertAVL Create(Asn1F.AsnReader Reader)
		{
			CertAVL _Result = new CertAVL();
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
			this.toBeSigned = TBSCertAVL.Create(Reader);
			this.algorithmIdentifier = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertAVL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertAVL();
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
			if (!(Object is CertAVL _Typed)) return false;
			if (this.GetType() == typeof(CertAVL) && Object.GetType() != typeof(CertAVL)) return Object.Equals(this);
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

	public partial class TBSCertAVL : Asn1.Construct
	{
		public partial class entriesSeq : Asn1.Construct
		{
			public partial class idTypeChoice : Asn1.Construct
			{
				public enum _Options
				{
					certIdentifier,
					entityGroup
				}

				public _Options _choice;
				public PKCertIdentifier certIdentifier;
				public Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[][] entityGroup;

				public static idTypeChoice Create(Asn1F.AsnReader Reader)
				{
					idTypeChoice _Result = new idTypeChoice();
					_Result.Read(Reader);
					return _Result;
				}

				public override void Read(Asn1F.AsnReader Reader)
				{
					Asn1F.Asn1Tag Tag = Reader.PeekTag();

					switch (ToInt32(Tag))
					{
						case 160: // CONTEXT SPECIFIC [0], constructed
							this.certIdentifier = ReadConstructExplicit<PKCertIdentifier>(Reader, 0);
							this._choice = _Options.certIdentifier;
							break;

						case 48: // SequenceOf, constructed
							this.entityGroup = ReadSequenceOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[]>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => TryReadSetOf<Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue>(_Reader1, (Asn1F.AsnReader _Reader2, out Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue.TryCreate(_Reader2, out _Item2), default, out _Item1));
							this._choice = _Options.entityGroup;
							break;

						default:
							throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
					}
				}

				public static bool TryCreate(Asn1F.AsnReader Reader, out idTypeChoice _Result)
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

					_Result = new idTypeChoice();
					_Result.Read(Reader);
					return true;
				}

				public override void Write(Asn1F.AsnWriter Writer)
				{
					switch (this._choice)
					{
						case _Options.certIdentifier:
							if (!(this.certIdentifier is null))
								WriteConstructExplicit(Writer, 0, this.certIdentifier);
							break;

						case _Options.entityGroup:
							if (!(this.entityGroup is null))
								WriteArray(Writer, this.entityGroup, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue[] _Item1) => WriteSetOf(_Writer1, _Item1, (Asn1F.AsnWriter _Writer2, Waher.Security.PKCS.Certificates.UsefulDefinitions.AttributeTypeAndValue _Item2) => _Item2.Write(_Writer2)));
							break;

						default:
							throw new Asn1F.AsnContentException("No option selected.");
					}
				}

				public override bool Equals(object Object)
				{
					if (!(Object is idTypeChoice _Typed)) return false;
					if (this.GetType() == typeof(idTypeChoice) && Object.GetType() != typeof(idTypeChoice)) return Object.Equals(this);
					if (!AreEqual(this.certIdentifier, _Typed.certIdentifier)) return false;
					if (!AreEqual(this.entityGroup, _Typed.entityGroup)) return false;
					return true;
				}

				public override int GetHashCode()
				{
					int _Result = 0;
					_Result ^= _Result << 5 ^ CalcHashCode(this.certIdentifier);
					_Result ^= _Result << 5 ^ CalcHashCode(this.entityGroup);
					return _Result;
				}
			}

			public idTypeChoice idType;
			public Extension[] entryExtensions;

			public static entriesSeq Create(Asn1F.AsnReader Reader)
			{
				entriesSeq _Result = new entriesSeq();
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
				this.idType = idTypeChoice.Create(Reader);
				TryReadArrayImplicit<Extension>(Reader, 1, (Asn1F.AsnReader _Reader1, out Extension _Item1) => Extension.TryCreate(_Reader1, out _Item1), this.entryExtensions, out this.entryExtensions);
				if (!(this.entryExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.entryExtensions, _DefinedValues.entryExtensionsSize)))
						throw new Asn1F.AsnContentException("entryExtensions out of bounds.");
				}
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out entriesSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new entriesSeq();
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
					this.idType.Write(Writer);
					if (!(this.entryExtensions is null))
					{
						if (!(Asn1.Construct.CheckSize(this.entryExtensions, _DefinedValues.entryExtensionsSize)))
							throw new Asn1F.AsnContentException("entryExtensions out of bounds.");
					}
					if (!(this.entryExtensions is null))
						WriteArrayImplicit(Writer, 1, this.entryExtensions, (Asn1F.AsnWriter _Writer1, Extension _Item1) => _Item1.Write(_Writer1));
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is entriesSeq _Typed)) return false;
				if (this.GetType() == typeof(entriesSeq) && Object.GetType() != typeof(entriesSeq)) return Object.Equals(this);
				if (!AreEqual(this.idType, _Typed.idType)) return false;
				if (!AreEqual(this.entryExtensions, _Typed.entryExtensions)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.idType);
				_Result ^= _Result << 5 ^ CalcHashCode(this.entryExtensions);
				return _Result;
			}
		}

		public Waher.Security.PKCS.Certificates.AuthenticationFramework.Version? version = Waher.Security.PKCS.Certificates.AuthenticationFramework.Version.v1;
		public System.Numerics.BigInteger? serialNumber;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier signature;
		public Name issuer;
		public bool constrained;
		public entriesSeq[] entries;
		public Extension[] avlExtensions;

		public static TBSCertAVL Create(Asn1F.AsnReader Reader)
		{
			TBSCertAVL _Result = new TBSCertAVL();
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
			TryReadEnumerationImplicit<Waher.Security.PKCS.Certificates.AuthenticationFramework.Version>(Reader, 0, this.version, out this.version);
			TryReadInteger(Reader, this.serialNumber, out this.serialNumber);
			if (!(this.serialNumber is null))
			{
				if (!(Asn1.Construct.CheckInSet(this.serialNumber, _DefinedValues.serialNumberInSet)))
					throw new Asn1F.AsnContentException("serialNumber out of bounds.");
			}
			this.signature = Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier.Create(Reader);
			this.issuer = Name.Create(Reader);
			this.constrained = ReadBoolean(Reader);
			this.entries = ReadSequenceOf<entriesSeq>(Reader, (Asn1F.AsnReader _Reader1, out entriesSeq _Item1) => entriesSeq.TryCreate(_Reader1, out _Item1));
			if (!(Asn1.Construct.CheckSize(this.entries, _DefinedValues.entriesSize)))
				throw new Asn1F.AsnContentException("entries out of bounds.");
			TryReadSequenceOf<Extension>(Reader, (Asn1F.AsnReader _Reader1, out Extension _Item1) => Extension.TryCreate(_Reader1, out _Item1), this.avlExtensions, out this.avlExtensions);
			if (!(this.avlExtensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.avlExtensions, _DefinedValues.avlExtensionsSize)))
					throw new Asn1F.AsnContentException("avlExtensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out TBSCertAVL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new TBSCertAVL();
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
				if (this.version.HasValue && !this.version.Value.Equals(Waher.Security.PKCS.Certificates.AuthenticationFramework.Version.v1))
					WriteIntegerImplicit(Writer, 0, (long)this.version.Value);
				if (!(this.serialNumber is null))
				{
					if (!(Asn1.Construct.CheckInSet(this.serialNumber, _DefinedValues.serialNumberInSet)))
						throw new Asn1F.AsnContentException("serialNumber out of bounds.");
				}
				if (this.serialNumber.HasValue)
					WriteInteger(Writer, this.serialNumber.Value);
				this.signature.Write(Writer);
				this.issuer.Write(Writer);
				WriteBoolean(Writer, this.constrained);
				if (!(Asn1.Construct.CheckSize(this.entries, _DefinedValues.entriesSize)))
					throw new Asn1F.AsnContentException("entries out of bounds.");
				WriteArray(Writer, this.entries, (Asn1F.AsnWriter _Writer1, entriesSeq _Item1) => _Item1.Write(_Writer1));
				if (!(this.avlExtensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.avlExtensions, _DefinedValues.avlExtensionsSize)))
						throw new Asn1F.AsnContentException("avlExtensions out of bounds.");
				}
				if (!(this.avlExtensions is null))
					WriteArray(Writer, this.avlExtensions, (Asn1F.AsnWriter _Writer1, Extension _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is TBSCertAVL _Typed)) return false;
			if (this.GetType() == typeof(TBSCertAVL) && Object.GetType() != typeof(TBSCertAVL)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.constrained, _Typed.constrained)) return false;
			if (!AreEqual(this.entries, _Typed.entries)) return false;
			if (!AreEqual(this.avlExtensions, _Typed.avlExtensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.constrained);
			_Result ^= _Result << 5 ^ CalcHashCode(this.entries);
			_Result ^= _Result << 5 ^ CalcHashCode(this.avlExtensions);
			return _Result;
		}
	}

	public partial class PKCertIdentifier : Asn1.Construct
	{
		public enum _Options
		{
			issuerSerialNumber,
			fingerprintPKC,
			fingerprintPK
		}

		public _Options _choice;
		public IssuerSerialNumber issuerSerialNumber;
		public FingerPrint fingerprintPKC;
		public FingerPrint fingerprintPK;

		public static PKCertIdentifier Create(Asn1F.AsnReader Reader)
		{
			PKCertIdentifier _Result = new PKCertIdentifier();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 48: // SequenceOf, constructed
					this.issuerSerialNumber = IssuerSerialNumber.Create(Reader);
					this._choice = _Options.issuerSerialNumber;
					break;

				case 160: // CONTEXT SPECIFIC [0], constructed
					this.fingerprintPKC = ReadConstructImplicit<FingerPrint>(Reader, 0);
					this._choice = _Options.fingerprintPKC;
					break;

				case 161: // CONTEXT SPECIFIC [1], constructed
					this.fingerprintPK = ReadConstructImplicit<FingerPrint>(Reader, 1);
					this._choice = _Options.fingerprintPK;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PKCertIdentifier _Result)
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
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new PKCertIdentifier();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.issuerSerialNumber:
					if (!(this.issuerSerialNumber is null))
						this.issuerSerialNumber.Write(Writer);
					break;

				case _Options.fingerprintPKC:
					if (!(this.fingerprintPKC is null))
						WriteConstructImplicit(Writer, 0, this.fingerprintPKC);
					break;

				case _Options.fingerprintPK:
					if (!(this.fingerprintPK is null))
						WriteConstructImplicit(Writer, 1, this.fingerprintPK);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PKCertIdentifier _Typed)) return false;
			if (this.GetType() == typeof(PKCertIdentifier) && Object.GetType() != typeof(PKCertIdentifier)) return Object.Equals(this);
			if (!AreEqual(this.issuerSerialNumber, _Typed.issuerSerialNumber)) return false;
			if (!AreEqual(this.fingerprintPKC, _Typed.fingerprintPKC)) return false;
			if (!AreEqual(this.fingerprintPK, _Typed.fingerprintPK)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuerSerialNumber);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fingerprintPKC);
			_Result ^= _Result << 5 ^ CalcHashCode(this.fingerprintPK);
			return _Result;
		}
	}

	public partial class IssuerSerialNumber : Asn1.Construct
	{
		public Name issuer;
		public System.Numerics.BigInteger serialNumber;

		public static IssuerSerialNumber Create(Asn1F.AsnReader Reader)
		{
			IssuerSerialNumber _Result = new IssuerSerialNumber();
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
			this.issuer = Name.Create(Reader);
			this.serialNumber = ReadInteger(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out IssuerSerialNumber _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new IssuerSerialNumber();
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
				this.issuer.Write(Writer);
				WriteInteger(Writer, this.serialNumber);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is IssuerSerialNumber _Typed)) return false;
			if (this.GetType() == typeof(IssuerSerialNumber) && Object.GetType() != typeof(IssuerSerialNumber)) return Object.Equals(this);
			if (!AreEqual(this.issuer, _Typed.issuer)) return false;
			if (!AreEqual(this.serialNumber, _Typed.serialNumber)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuer);
			_Result ^= _Result << 5 ^ CalcHashCode(this.serialNumber);
			return _Result;
		}
	}

	public partial class pkiUser : OBJECT_CLASS
	{
		public pkiUser()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new userCertificate() };
			this.ldapName = new string[] { "pkiUser" };
			this.ldapDesc = "X.509 PKI User";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_oc_pkiUser;
		}

		public new static pkiUser Create(Asn1F.AsnReader Reader)
		{
			pkiUser _Result = new pkiUser();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkiUser _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkiUser();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pkiCA : OBJECT_CLASS
	{
		public pkiCA()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new cACertificate(), new certificateRevocationList(), new eepkCertificateRevocationList(), new authorityRevocationList(), new crossCertificatePair() };
			this.ldapName = new string[] { "pkiCA" };
			this.ldapDesc = "X.509 PKI Certificate Authority";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_oc_pkiCA;
		}

		public new static pkiCA Create(Asn1F.AsnReader Reader)
		{
			pkiCA _Result = new pkiCA();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkiCA _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkiCA();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class cRLDistributionPoint : OBJECT_CLASS
	{
		public cRLDistributionPoint()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.structural;
			this.MandatoryAttributes = new ATTRIBUTE[] { new commonName() };
			this.OptionalAttributes = new ATTRIBUTE[] { new certificateRevocationList(), new eepkCertificateRevocationList(), new authorityRevocationList(), new deltaRevocationList() };
			this.ldapName = new string[] { "cRLDistributionPoint" };
			this.ldapDesc = "X.509 CRL distribution point";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_oc_cRLDistributionPoint;
		}

		public new static cRLDistributionPoint Create(Asn1F.AsnReader Reader)
		{
			cRLDistributionPoint _Result = new cRLDistributionPoint();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cRLDistributionPoint _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cRLDistributionPoint();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class cRLDistPtNameForm : NAME_FORM
	{
		public cRLDistPtNameForm()
		{
			this.namedObjectClass = new cRLDistributionPoint();
			this.MandatoryAttributes = new ATTRIBUTE[] { new commonName() };
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_nf_cRLDistPtNameForm;
		}

		public new static cRLDistPtNameForm Create(Asn1F.AsnReader Reader)
		{
			cRLDistPtNameForm _Result = new cRLDistPtNameForm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cRLDistPtNameForm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cRLDistPtNameForm();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class deltaCRL : OBJECT_CLASS
	{
		public deltaCRL()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new deltaRevocationList() };
			this.ldapName = new string[] { "deltaCRL" };
			this.ldapDesc = "X.509 delta CRL";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_oc_deltaCRL;
		}

		public new static deltaCRL Create(Asn1F.AsnReader Reader)
		{
			deltaCRL _Result = new deltaCRL();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out deltaCRL _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new deltaCRL();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class cpCps : OBJECT_CLASS
	{
		public cpCps()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new certificatePolicy(), new certificationPracticeStmt() };
			this.ldapName = new string[] { "cpCps" };
			this.ldapDesc = "Certificate Policy and Certification Practice Statement";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_oc_cpCps;
		}

		public new static cpCps Create(Asn1F.AsnReader Reader)
		{
			cpCps _Result = new cpCps();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cpCps _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cpCps();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class pkiCertPath : OBJECT_CLASS
	{
		public pkiCertPath()
		{
			this.Superclasses = new OBJECT_CLASS[] { new top() };
			this.kind = Waher.Security.PKCS.Certificates.UsefulDefinitions.ObjectClassKind.auxiliary;
			this.OptionalAttributes = new ATTRIBUTE[] { new pkiPath() };
			this.ldapName = new string[] { "pkiCertPath" };
			this.ldapDesc = "PKI Certification Path";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_oc_pkiCertPath;
		}

		public new static pkiCertPath Create(Asn1F.AsnReader Reader)
		{
			pkiCertPath _Result = new pkiCertPath();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkiCertPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkiCertPath();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class userCertificate : ATTRIBUTE
	{
		public userCertificate()
		{
			this.Type = new Certificate();
			this.equality_match = new certificateExactMatch();
			this.ldapSyntax = new Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate().id;
			this.ldapName = new string[] { "userCertificate" };
			this.ldapDesc = "X.509 user certificate";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_userCertificate;
		}

		public new static userCertificate Create(Asn1F.AsnReader Reader)
		{
			userCertificate _Result = new userCertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userCertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userCertificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class cACertificate : ATTRIBUTE
	{
		public cACertificate()
		{
			this.Type = new Certificate();
			this.equality_match = new certificateExactMatch();
			this.ldapSyntax = new Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate().id;
			this.ldapName = new string[] { "cACertificate" };
			this.ldapDesc = "X.509 CA certificate";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_cAcertificate;
		}

		public new static cACertificate Create(Asn1F.AsnReader Reader)
		{
			cACertificate _Result = new cACertificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out cACertificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new cACertificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class crossCertificatePair : ATTRIBUTE
	{
		public crossCertificatePair()
		{
			this.Type = new CertificatePair();
			this.equality_match = new certificatePairExactMatch();
			this.ldapSyntax = new x509CertificatePair().id;
			this.ldapName = new string[] { "crossCertificatePair" };
			this.ldapDesc = "X.509 cross certificate pair";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_crossCertificatePair;
		}

		public new static crossCertificatePair Create(Asn1F.AsnReader Reader)
		{
			crossCertificatePair _Result = new crossCertificatePair();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out crossCertificatePair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new crossCertificatePair();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class CertificatePair : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Certificate issuedToThisCA;
		public Certificate issuedByThisCA;

		public static CertificatePair Create(Asn1F.AsnReader Reader)
		{
			CertificatePair _Result = new CertificatePair();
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
			TryReadConstructExplicit<Certificate>(Reader, 0, this.issuedToThisCA, out this.issuedToThisCA);
			TryReadConstructExplicit<Certificate>(Reader, 1, this.issuedByThisCA, out this.issuedByThisCA);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificatePair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificatePair();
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
				if (!(this.issuedToThisCA is null))
					WriteConstructExplicit(Writer, 0, this.issuedToThisCA);
				if (!(this.issuedByThisCA is null))
					WriteConstructExplicit(Writer, 1, this.issuedByThisCA);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificatePair _Typed)) return false;
			if (this.GetType() == typeof(CertificatePair) && Object.GetType() != typeof(CertificatePair)) return Object.Equals(this);
			if (!AreEqual(this.issuedToThisCA, _Typed.issuedToThisCA)) return false;
			if (!AreEqual(this.issuedByThisCA, _Typed.issuedByThisCA)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuedToThisCA);
			_Result ^= _Result << 5 ^ CalcHashCode(this.issuedByThisCA);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.40":   // crossCertificatePair
				case "1.3.6.1.4.1.1466.115.121.1.10":   // x509CertificatePair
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

	public partial class certificateRevocationList : ATTRIBUTE
	{
		public certificateRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "certificateRevocationList" };
			this.ldapDesc = "X.509 certificate revocation list";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_certificateRevocationList;
		}

		public new static certificateRevocationList Create(Asn1F.AsnReader Reader)
		{
			certificateRevocationList _Result = new certificateRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificateRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificateRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class eepkCertificateRevocationList : ATTRIBUTE
	{
		public eepkCertificateRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "eepkCertificateRevocationList" };
			this.ldapDesc = "X.509 EEPK certificate revocation list";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_eepkCertificateRevocationList;
		}

		public new static eepkCertificateRevocationList Create(Asn1F.AsnReader Reader)
		{
			eepkCertificateRevocationList _Result = new eepkCertificateRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out eepkCertificateRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new eepkCertificateRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class authorityRevocationList : ATTRIBUTE
	{
		public authorityRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "authorityRevocationList" };
			this.ldapDesc = "X.509 authority revocation list";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_authorityRevocationList;
		}

		public new static authorityRevocationList Create(Asn1F.AsnReader Reader)
		{
			authorityRevocationList _Result = new authorityRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out authorityRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new authorityRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class deltaRevocationList : ATTRIBUTE
	{
		public deltaRevocationList()
		{
			this.Type = new CertificateList();
			this.equality_match = new certificateListExactMatch();
			this.ldapSyntax = new x509CertificateList().id;
			this.ldapName = new string[] { "deltaRevocationList" };
			this.ldapDesc = "X.509 delta revocation list";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_deltaRevocationList;
		}

		public new static deltaRevocationList Create(Asn1F.AsnReader Reader)
		{
			deltaRevocationList _Result = new deltaRevocationList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out deltaRevocationList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new deltaRevocationList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedAlgorithms : ATTRIBUTE
	{
		public supportedAlgorithms()
		{
			this.Type = new SupportedAlgorithm();
			this.equality_match = new algorithmIdentifierMatch();
			this.ldapSyntax = new x509SupportedAlgorithm().id;
			this.ldapName = new string[] { "supportedAlgorithms" };
			this.ldapDesc = "X.509 support algorithms";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_supportedAlgorithms;
		}

		public new static supportedAlgorithms Create(Asn1F.AsnReader Reader)
		{
			supportedAlgorithms _Result = new supportedAlgorithms();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedAlgorithms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedAlgorithms();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SupportedAlgorithm : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public KeyUsage? intendedUsage;
		public Waher.Security.PKCS.Certificates.CertificateExtensions.PolicyInformation[] intendedCertificatePolicies;

		public static SupportedAlgorithm Create(Asn1F.AsnReader Reader)
		{
			SupportedAlgorithm _Result = new SupportedAlgorithm();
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
			TryReadEnumerationExplicit<KeyUsage>(Reader, 0, this.intendedUsage, out this.intendedUsage);
			TryReadArrayExplicit<Waher.Security.PKCS.Certificates.CertificateExtensions.PolicyInformation>(Reader, 1, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CertificateExtensions.PolicyInformation _Item1) => Waher.Security.PKCS.Certificates.CertificateExtensions.PolicyInformation.TryCreate(_Reader1, out _Item1), this.intendedCertificatePolicies, out this.intendedCertificatePolicies);
			if (!(this.intendedCertificatePolicies is null))
			{
				if (!(Asn1.Construct.CheckSize(this.intendedCertificatePolicies, _DefinedValues.intendedCertificatePoliciesSize)))
					throw new Asn1F.AsnContentException("intendedCertificatePolicies out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SupportedAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SupportedAlgorithm();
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
				if (this.intendedUsage.HasValue)
					WriteBitStringExplicit(Writer, 0, this.intendedUsage.Value);
				if (!(this.intendedCertificatePolicies is null))
				{
					if (!(Asn1.Construct.CheckSize(this.intendedCertificatePolicies, _DefinedValues.intendedCertificatePoliciesSize)))
						throw new Asn1F.AsnContentException("intendedCertificatePolicies out of bounds.");
				}
				if (!(this.intendedCertificatePolicies is null))
					WriteArrayExplicit(Writer, 1, this.intendedCertificatePolicies, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CertificateExtensions.PolicyInformation _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SupportedAlgorithm _Typed)) return false;
			if (this.GetType() == typeof(SupportedAlgorithm) && Object.GetType() != typeof(SupportedAlgorithm)) return Object.Equals(this);
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.intendedUsage, _Typed.intendedUsage)) return false;
			if (!AreEqual(this.intendedCertificatePolicies, _Typed.intendedCertificatePolicies)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.intendedUsage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.intendedCertificatePolicies);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.52":   // supportedAlgorithms
				case "1.3.6.1.4.1.1466.115.121.1.49":   // x509SupportedAlgorithm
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

	public partial class certificationPracticeStmt : ATTRIBUTE
	{
		public certificationPracticeStmt()
		{
			this.Type = new InfoSyntax();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_certificationPracticeStmt;
		}

		public new static certificationPracticeStmt Create(Asn1F.AsnReader Reader)
		{
			certificationPracticeStmt _Result = new certificationPracticeStmt();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificationPracticeStmt _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificationPracticeStmt();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class InfoSyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type
	{
		public partial class pointerSeq : Asn1.Construct
		{
			public Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName[] name;
			public HASH hash;

			public static pointerSeq Create(Asn1F.AsnReader Reader)
			{
				pointerSeq _Result = new pointerSeq();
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
				this.name = ReadSequenceOf<Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName>(Reader, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName _Item1) => Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName.TryCreate(_Reader1, out _Item1));
				if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
					throw new Asn1F.AsnContentException("name out of bounds.");
				HASH.TryCreate(Reader, out this.hash);
			}

			public static bool TryCreate(Asn1F.AsnReader Reader, out pointerSeq _Result)
			{
				if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
				{
					_Result = null;
					return false;
				}

				_Result = new pointerSeq();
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
					if (!(Asn1.Construct.CheckSize(this.name, _DefinedValues.nameSize)))
						throw new Asn1F.AsnContentException("name out of bounds.");
					WriteArray(Writer, this.name, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.CertificateExtensions.GeneralName _Item1) => _Item1.Write(_Writer1));
					if (!(this.hash is null))
						this.hash.Write(Writer);
				}
			}

			public override bool Equals(object Object)
			{
				if (!(Object is pointerSeq _Typed)) return false;
				if (this.GetType() == typeof(pointerSeq) && Object.GetType() != typeof(pointerSeq)) return Object.Equals(this);
				if (!AreEqual(this.name, _Typed.name)) return false;
				if (!AreEqual(this.hash, _Typed.hash)) return false;
				return true;
			}

			public override int GetHashCode()
			{
				int _Result = 0;
				_Result ^= _Result << 5 ^ CalcHashCode(this.name);
				_Result ^= _Result << 5 ^ CalcHashCode(this.hash);
				return _Result;
			}
		}

		public enum _Options
		{
			content,
			pointer
		}

		public _Options _choice;
		public UnboundedDirectoryString content;
		public pointerSeq pointer;

		public static InfoSyntax Create(Asn1F.AsnReader Reader)
		{
			InfoSyntax _Result = new InfoSyntax();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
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
					this.content = UnboundedDirectoryString.Create(Reader);
					this._choice = _Options.content;
					break;

				case 48: // SequenceOf, constructed
					this.pointer = pointerSeq.Create(Reader);
					this._choice = _Options.pointer;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out InfoSyntax _Result)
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
				case 48:
				case 51:
				case 52:
				case 60:
				case 62:
					break;

				default:
					_Result = null;
					return false;
			}

			_Result = new InfoSyntax();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.content:
					if (!(this.content is null))
						this.content.Write(Writer);
					break;

				case _Options.pointer:
					if (!(this.pointer is null))
						this.pointer.Write(Writer);
					break;

				default:
					throw new Asn1F.AsnContentException("No option selected.");
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is InfoSyntax _Typed)) return false;
			if (this.GetType() == typeof(InfoSyntax) && Object.GetType() != typeof(InfoSyntax)) return Object.Equals(this);
			if (!AreEqual(this.content, _Typed.content)) return false;
			if (!AreEqual(this.pointer, _Typed.pointer)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.content);
			_Result ^= _Result << 5 ^ CalcHashCode(this.pointer);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.68":   // certificationPracticeStmt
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

	public interface IPOLICY_Type : ITYPE_IDENTIFIER_Type
	{
	}

	public abstract partial class POLICY_Type : TYPE_IDENTIFIER_Type, IPOLICY_Type
	{
	}

	public partial class certificatePolicy : ATTRIBUTE
	{
		public certificatePolicy()
		{
			this.Type = new PolicySyntax();
			this.equality_match = new policyMatch();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_certificatePolicy;
		}

		public new static certificatePolicy Create(Asn1F.AsnReader Reader)
		{
			certificatePolicy _Result = new certificatePolicy();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out certificatePolicy _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new certificatePolicy();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class PolicySyntax : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Asn1.ObjectId policyIdentifier;
		public InfoSyntax policySyntax;

		public static PolicySyntax Create(Asn1F.AsnReader Reader)
		{
			PolicySyntax _Result = new PolicySyntax();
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
			this.policyIdentifier = ReadObjectId(Reader);
			this.policySyntax = InfoSyntax.Create(Reader);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PolicySyntax _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PolicySyntax();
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
				WriteObjectId(Writer, this.policyIdentifier);
				this.policySyntax.Write(Writer);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PolicySyntax _Typed)) return false;
			if (this.GetType() == typeof(PolicySyntax) && Object.GetType() != typeof(PolicySyntax)) return Object.Equals(this);
			if (!AreEqual(this.policyIdentifier, _Typed.policyIdentifier)) return false;
			if (!AreEqual(this.policySyntax, _Typed.policySyntax)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.policyIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.policySyntax);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.69":   // certificatePolicy
				case "2.5.4.71":   // privPolicy
				case "2.5.40.17":   // ldapPolicySyntax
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

	public partial class PolicyIDValue : Waher.Security.PKCS.Certificates.UsefulDefinitions.MATCHING_RULE_AssertionType
	{
		public Asn1.ObjectId Value;

		public static PolicyIDValue Create(Asn1F.AsnReader Reader)
		{
			PolicyIDValue _Result = new PolicyIDValue();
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
			if (!(Object is PolicyIDValue _Typed)) return false;
			if (this.GetType() == typeof(PolicyIDValue) && Object.GetType() != typeof(PolicyIDValue)) return Object.Equals(this);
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
				case "2.5.13.60":   // policyMatch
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

	public partial class pkiPath : ATTRIBUTE
	{
		public pkiPath()
		{
			this.Type = default(Certificate[]);
			this.equality_match = new pkiPathMatch();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_pkiPath;
		}

		public new static pkiPath Create(Asn1F.AsnReader Reader)
		{
			pkiPath _Result = new pkiPath();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out pkiPath _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new pkiPath();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class supportedPublicKeyAlgorithms : ATTRIBUTE
	{
		public supportedPublicKeyAlgorithms()
		{
			this.Type = new Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms();
			this.equality_match = new algorithmIdentifierMatch();
			this.ldapSyntax = new x509SupportedPublicKeyAlgos().id;
			this.ldapName = new string[] { "supportedPublicKeyAlgorithms" };
			this.ldapDesc = "X.509 supported publiv key algorithms";
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_supportedPublicKeyAlgorithms;
		}

		public new static supportedPublicKeyAlgorithms Create(Asn1F.AsnReader Reader)
		{
			supportedPublicKeyAlgorithms _Result = new supportedPublicKeyAlgorithms();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out supportedPublicKeyAlgorithms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new supportedPublicKeyAlgorithms();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class SupportedPublicKeyAlgorithms : Waher.Security.PKCS.Certificates.UsefulDefinitions.ATTRIBUTE_Type, Waher.Security.PKCS.Certificates.UsefulDefinitions.ISYNTAX_NAME_Type
	{
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.AlgorithmIdentifier algorithmIdentifier;
		public System.Numerics.BigInteger minKeySize;
		public OidOrAttr[] extensions;

		public static Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms _Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms();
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
			this.minKeySize = ReadInteger(Reader);
			TryReadArrayExplicit<OidOrAttr>(Reader, 0, (Asn1F.AsnReader _Reader1, out OidOrAttr _Item1) => OidOrAttr.TryCreate(_Reader1, out _Item1), this.extensions, out this.extensions);
			if (!(this.extensions is null))
			{
				if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize2)))
					throw new Asn1F.AsnContentException("extensions out of bounds.");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms();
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
				WriteInteger(Writer, this.minKeySize);
				if (!(this.extensions is null))
				{
					if (!(Asn1.Construct.CheckSize(this.extensions, _DefinedValues.extensionsSize2)))
						throw new Asn1F.AsnContentException("extensions out of bounds.");
				}
				if (!(this.extensions is null))
					WriteArrayExplicit(Writer, 0, this.extensions, (Asn1F.AsnWriter _Writer1, OidOrAttr _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SupportedPublicKeyAlgorithms _Typed)) return false;
			if (this.GetType() == typeof(SupportedPublicKeyAlgorithms) && Object.GetType() != typeof(SupportedPublicKeyAlgorithms)) return Object.Equals(this);
			if (!AreEqual(this.algorithmIdentifier, _Typed.algorithmIdentifier)) return false;
			if (!AreEqual(this.minKeySize, _Typed.minKeySize)) return false;
			if (!AreEqual(this.extensions, _Typed.extensions)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.algorithmIdentifier);
			_Result ^= _Result << 5 ^ CalcHashCode(this.minKeySize);
			_Result ^= _Result << 5 ^ CalcHashCode(this.extensions);
			return _Result;
		}

		public override Waher.Runtime.Inventory.Grade Supports(Asn1.ObjectId Oid)
		{
			switch (Oid?.Oid)
			{
				case "2.5.4.103":   // supportedPublicKeyAlgorithms
				case "2.5.40.10":   // x509SupportedPublicKeyAlgos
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

	public partial class OidOrAttr : Asn1.Construct
	{
		public enum _Options
		{
			oid,
			attribute
		}

		public _Options _choice;
		public Asn1.ObjectId oid;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute attribute;

		public static OidOrAttr Create(Asn1F.AsnReader Reader)
		{
			OidOrAttr _Result = new OidOrAttr();
			_Result.Read(Reader);
			return _Result;
		}

		public override void Read(Asn1F.AsnReader Reader)
		{
			Asn1F.Asn1Tag Tag = Reader.PeekTag();

			switch (ToInt32(Tag))
			{
				case 6: // ObjectIdentifier
					this.oid = ReadObjectId(Reader);
					this._choice = _Options.oid;
					break;

				case 48: // SequenceOf, constructed
					this.attribute = Waher.Security.PKCS.Certificates.UsefulDefinitions.Attribute.Create(Reader);
					this._choice = _Options.attribute;
					break;

				default:
					throw new Asn1F.AsnContentException("Unexpected tag: " + Tag.TagClass.ToString() + ", " + Tag.TagValue.ToString() + ".");
			}
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out OidOrAttr _Result)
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

			_Result = new OidOrAttr();
			_Result.Read(Reader);
			return true;
		}

		public override void Write(Asn1F.AsnWriter Writer)
		{
			switch (this._choice)
			{
				case _Options.oid:
					if (!(this.oid is null))
						WriteObjectId(Writer, this.oid);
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
			if (!(Object is OidOrAttr _Typed)) return false;
			if (this.GetType() == typeof(OidOrAttr) && Object.GetType() != typeof(OidOrAttr)) return Object.Equals(this);
			if (!AreEqual(this.oid, _Typed.oid)) return false;
			if (!AreEqual(this.attribute, _Typed.attribute)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.oid);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attribute);
			return _Result;
		}
	}

	public partial class userPassword : ATTRIBUTE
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
					case "2.5.4.35":   // userPassword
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

		public userPassword()
		{
			this.Type = default(byte[]);
			this.equality_match = new octetStringMatch();
			this.ldapSyntax = new octetString().id;
			this.ldapName = new string[] { "userPassword" };
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_at_userPassword;
		}

		public new static userPassword Create(Asn1F.AsnReader Reader)
		{
			userPassword _Result = new userPassword();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out userPassword _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new userPassword();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x509SupportedPublicKeyAlgos : SYNTAX_NAME
	{
		public x509SupportedPublicKeyAlgos()
		{
			this.ldapDesc = "X.509 supported publiv key algorithms";
			this.Type = new Waher.Security.PKCS.Certificates.AuthenticationFramework.SupportedPublicKeyAlgorithms();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_asx_x509SupportedPublicKeyAlgos;
		}

		public new static x509SupportedPublicKeyAlgos Create(Asn1F.AsnReader Reader)
		{
			x509SupportedPublicKeyAlgos _Result = new x509SupportedPublicKeyAlgos();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x509SupportedPublicKeyAlgos _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x509SupportedPublicKeyAlgos();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x509Certificate : SYNTAX_NAME
	{
		public x509Certificate()
		{
			this.ldapDesc = "X.509 Certificate";
			this.Type = new Certificate();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_lsx_x509Certificate;
		}

		public new static Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate _Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AuthenticationFramework.x509Certificate();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x509CertificateList : SYNTAX_NAME
	{
		public x509CertificateList()
		{
			this.ldapDesc = "X.509 Certificate List";
			this.Type = new CertificateList();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_lsx_x509CertificateList;
		}

		public new static x509CertificateList Create(Asn1F.AsnReader Reader)
		{
			x509CertificateList _Result = new x509CertificateList();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x509CertificateList _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x509CertificateList();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x509CertificatePair : SYNTAX_NAME
	{
		public x509CertificatePair()
		{
			this.ldapDesc = "X.509 Certificate Pair";
			this.Type = new CertificatePair();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_lsx_x509CertificatePair;
		}

		public new static x509CertificatePair Create(Asn1F.AsnReader Reader)
		{
			x509CertificatePair _Result = new x509CertificatePair();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x509CertificatePair _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x509CertificatePair();
			_Result.Read(Reader);
			return true;
		}
	}

	public partial class x509SupportedAlgorithm : SYNTAX_NAME
	{
		public x509SupportedAlgorithm()
		{
			this.ldapDesc = "X.509 Supported Algorithm";
			this.Type = new SupportedAlgorithm();
			this.id = Waher.Security.PKCS.Certificates.AuthenticationFramework._DefinedValues.id_lsx_x509SupportedAlgorithm;
		}

		public new static x509SupportedAlgorithm Create(Asn1F.AsnReader Reader)
		{
			x509SupportedAlgorithm _Result = new x509SupportedAlgorithm();
			_Result.Read(Reader);
			return _Result;
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out x509SupportedAlgorithm _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new x509SupportedAlgorithm();
			_Result.Read(Reader);
			return true;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
