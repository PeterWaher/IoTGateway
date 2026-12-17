using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.UsefulDefinitions;
using Waher.Security.PKCS.Certificates.InformationFramework;
using Waher.Security.PKCS.Certificates.AuthenticationFramework;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\PKCS#12\PKCS-10.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.PKCS_10
{
	public static partial class _DefinedValues
	{
		public static readonly Asn1.Construct.ISet valuesSize = new Asn1.Construct.IntervalOpenUp<System.Numerics.BigInteger>(1);
		public static readonly Asn1.Construct.ISet versionInSet = new Asn1.Construct.AllValues();
		public static ALGORITHM[] PKInfoAlgorithms = new ALGORITHM[]
		{
		};
		public static ATTRIBUTE[] CRIAttributes = new ATTRIBUTE[]
		{
		};
		public static ALGORITHM[] SignatureAlgorithms = new ALGORITHM[]
		{
		};
	}

	public partial class CertificationRequestInfo : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			v1 = 0
		}

		public versionEnum version;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.Name subject;
		public Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo subjectPKInfo;
		public Waher.Security.PKCS.Certificates.PKCS_10.Attribute[] attributes;

		public static CertificationRequestInfo Create(Asn1F.AsnReader Reader)
		{
			CertificationRequestInfo _Result = new CertificationRequestInfo();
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
			this.version = ReadEnumeration<versionEnum>(Reader);
			if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
				throw new Asn1F.AsnContentException("version out of bounds.");
			this.subject = Waher.Security.PKCS.Certificates.UsefulDefinitions.Name.Create(Reader);
			this.subjectPKInfo = Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo.Create(Reader);
			this.attributes = ReadArrayImplicit<Waher.Security.PKCS.Certificates.PKCS_10.Attribute>(Reader, 0, (Asn1F.AsnReader _Reader1, out Waher.Security.PKCS.Certificates.PKCS_10.Attribute _Item1) => Waher.Security.PKCS.Certificates.PKCS_10.Attribute.TryCreate(_Reader1, out _Item1));

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificationRequestInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificationRequestInfo();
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
				if (!(Asn1.Construct.CheckInSet(this.version, _DefinedValues.versionInSet)))
					throw new Asn1F.AsnContentException("version out of bounds.");
				WriteInteger(Writer, (long)this.version);
				this.subject.Write(Writer);
				this.subjectPKInfo.Write(Writer);
				WriteSetOfImplicit(Writer, 0, this.attributes, (Asn1F.AsnWriter _Writer1, Waher.Security.PKCS.Certificates.PKCS_10.Attribute _Item1) => _Item1.Write(_Writer1));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificationRequestInfo _Typed)) return false;
			if (this.GetType() == typeof(CertificationRequestInfo) && Object.GetType() != typeof(CertificationRequestInfo)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.subject, _Typed.subject)) return false;
			if (!AreEqual(this.subjectPKInfo, _Typed.subjectPKInfo)) return false;
			if (!AreEqual(this.attributes, _Typed.attributes)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subject);
			_Result ^= _Result << 5 ^ CalcHashCode(this.subjectPKInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.attributes);
			return _Result;
		}
	}

	public partial class SubjectPublicKeyInfo : Asn1.Construct
	{
		public Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier algorithm;
		public byte[] subjectPublicKey;

		public static Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo _Result = new Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo();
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
			this.algorithm = Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier.Create(Reader);
			this.subjectPublicKey = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_10.SubjectPublicKeyInfo();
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

	public partial class Attribute : Asn1.Construct
	{
		public Asn1.ObjectId type;
		public Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type[] values;
		public byte[][] _rawvalues;

		public static Waher.Security.PKCS.Certificates.PKCS_10.Attribute Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_10.Attribute _Result = new Waher.Security.PKCS.Certificates.PKCS_10.Attribute();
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

			Reader.ThrowIfNotEmpty();

			this.values = DecodeIdentifiables<Waher.Security.PKCS.Certificates.UsefulDefinitions.IATTRIBUTE_Type>(this.type, this._rawvalues, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_10.Attribute _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_10.Attribute();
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
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Attribute _Typed)) return false;
			if (this.GetType() == typeof(Attribute) && Object.GetType() != typeof(Attribute)) return Object.Equals(this);
			if (!AreEqual(this.type, _Typed.type)) return false;
			if (!AreEqualIdentifiables(this.values, this._rawvalues, _Typed.values, _Typed._rawvalues)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.type);
			return _Result;
		}
	}

	public partial class CertificationRequest : Asn1.Construct
	{
		public CertificationRequestInfo certificationRequestInfo;
		public Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier signatureAlgorithm;
		public byte[] signature;

		public static CertificationRequest Create(Asn1F.AsnReader Reader)
		{
			CertificationRequest _Result = new CertificationRequest();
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
			this.certificationRequestInfo = CertificationRequestInfo.Create(Reader);
			this.signatureAlgorithm = Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier.Create(Reader);
			this.signature = ReadBitString(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CertificationRequest _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CertificationRequest();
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
				this.certificationRequestInfo.Write(Writer);
				this.signatureAlgorithm.Write(Writer);
				WriteBitString(Writer, this.signature);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CertificationRequest _Typed)) return false;
			if (this.GetType() == typeof(CertificationRequest) && Object.GetType() != typeof(CertificationRequest)) return Object.Equals(this);
			if (!AreEqual(this.certificationRequestInfo, _Typed.certificationRequestInfo)) return false;
			if (!AreEqual(this.signatureAlgorithm, _Typed.signatureAlgorithm)) return false;
			if (!AreEqual(this.signature, _Typed.signature)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.certificationRequestInfo);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signatureAlgorithm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.signature);
			return _Result;
		}
	}

	public partial class AlgorithmIdentifier : Asn1.Construct
	{
		public Asn1.ObjectId algorithm;
		public Waher.Security.PKCS.Certificates.AuthenticationFramework.IALGORITHM_Type parameters;
		public byte[] _rawparameters;

		public static Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier _Result = new Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier();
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

			Reader.ThrowIfNotEmpty();

			this.parameters = DecodeIdentifiable<Waher.Security.PKCS.Certificates.AuthenticationFramework.IALGORITHM_Type>(this.algorithm, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.PKCS_10.AlgorithmIdentifier();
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
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
