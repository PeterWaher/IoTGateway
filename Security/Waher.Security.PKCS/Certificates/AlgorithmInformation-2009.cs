using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.PKIX1Implicit_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC5912\AlgorithmInformation-2009.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.AlgorithmInformation_2009
{
	[Asn1.Extensible]
	public enum ParamOptions
	{
		required,
		preferredPresent,
		preferredAbsent,
		absent,
		inheritable,
		optional
	}

	public partial class DIGEST_ALGORITHM : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;

		public DIGEST_ALGORITHM()
		{
		}

		public static DIGEST_ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			DIGEST_ALGORITHM _Result = new DIGEST_ALGORITHM();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out DIGEST_ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new DIGEST_ALGORITHM();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is DIGEST_ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(DIGEST_ALGORITHM) && Object.GetType() != typeof(DIGEST_ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			return _Result;
		}
	}

	public interface IDIGEST_ALGORITHM_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class DIGEST_ALGORITHM_Params : Asn1.IdentifiableType, IDIGEST_ALGORITHM_Params
	{
	}

	public partial class SIGNATURE_ALGORITHM : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Value;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public DIGEST_ALGORITHM[] HashSet;
		public PUBLIC_KEY[] PublicKeySet;
		public SMIME_CAPS smimeCaps;

		public SIGNATURE_ALGORITHM()
		{
		}

		public static SIGNATURE_ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			SIGNATURE_ALGORITHM _Result = new SIGNATURE_ALGORITHM();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Value, out this.Value);
			TryReadAnyExplicit(Reader, 2, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 3, this.paramPresence, out this.paramPresence);
			TryReadArrayExplicit<DIGEST_ALGORITHM>(Reader, 4, (Asn1F.AsnReader _Reader1, out DIGEST_ALGORITHM _Item1) => DIGEST_ALGORITHM.TryCreate(_Reader1, out _Item1), this.HashSet, out this.HashSet);
			TryReadArrayExplicit<PUBLIC_KEY>(Reader, 5, (Asn1F.AsnReader _Reader1, out PUBLIC_KEY _Item1) => PUBLIC_KEY.TryCreate(_Reader1, out _Item1), this.PublicKeySet, out this.PublicKeySet);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 6, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SIGNATURE_ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SIGNATURE_ALGORITHM();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Value is null))
					WriteAnyExplicit(Writer, 1, this.Value);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 2, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 3, this.paramPresence.Value);
				if (!(this.HashSet is null))
					WriteArrayExplicit(Writer, 4, this.HashSet, (Asn1F.AsnWriter _Writer1, DIGEST_ALGORITHM _Item1) => _Item1.Write(_Writer1));
				if (!(this.PublicKeySet is null))
					WriteArrayExplicit(Writer, 5, this.PublicKeySet, (Asn1F.AsnWriter _Writer1, PUBLIC_KEY _Item1) => _Item1.Write(_Writer1));
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 6, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SIGNATURE_ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(SIGNATURE_ALGORITHM) && Object.GetType() != typeof(SIGNATURE_ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Value, _Typed.Value)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.HashSet, _Typed.HashSet)) return false;
			if (!AreEqual(this.PublicKeySet, _Typed.PublicKeySet)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.HashSet);
			_Result ^= _Result << 5 ^ CalcHashCode(this.PublicKeySet);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface ISIGNATURE_ALGORITHM_Value : Asn1.IIdentifiableType
	{
	}

	public abstract partial class SIGNATURE_ALGORITHM_Value : Asn1.IdentifiableType, ISIGNATURE_ALGORITHM_Value
	{
	}

	public interface ISIGNATURE_ALGORITHM_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class SIGNATURE_ALGORITHM_Params : Asn1.IdentifiableType, ISIGNATURE_ALGORITHM_Params
	{
	}

	public partial class PUBLIC_KEY : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object KeyValue;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage? keyUsage;
		public object PrivateKey;

		public PUBLIC_KEY()
		{
		}

		public static PUBLIC_KEY Create(Asn1F.AsnReader Reader)
		{
			PUBLIC_KEY _Result = new PUBLIC_KEY();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.KeyValue, out this.KeyValue);
			TryReadAnyExplicit(Reader, 2, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 3, this.paramPresence, out this.paramPresence);
			TryReadEnumerationExplicit<Waher.Security.PKCS.Certificates.PKIX1Implicit_2009.KeyUsage>(Reader, 4, this.keyUsage, out this.keyUsage);
			TryReadAnyExplicit(Reader, 5, this.PrivateKey, out this.PrivateKey);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out PUBLIC_KEY _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new PUBLIC_KEY();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.KeyValue is null))
					WriteAnyExplicit(Writer, 1, this.KeyValue);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 2, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 3, this.paramPresence.Value);
				if (this.keyUsage.HasValue)
					WriteBitStringExplicit(Writer, 4, this.keyUsage.Value);
				if (!(this.PrivateKey is null))
					WriteAnyExplicit(Writer, 5, this.PrivateKey);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is PUBLIC_KEY _Typed)) return false;
			if (this.GetType() == typeof(PUBLIC_KEY) && Object.GetType() != typeof(PUBLIC_KEY)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.KeyValue, _Typed.KeyValue)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.keyUsage, _Typed.keyUsage)) return false;
			if (!AreEqual(this.PrivateKey, _Typed.PrivateKey)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.KeyValue);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyUsage);
			_Result ^= _Result << 5 ^ CalcHashCode(this.PrivateKey);
			return _Result;
		}
	}

	public interface IPUBLIC_KEY_KeyValue : Asn1.IIdentifiableType
	{
	}

	public abstract partial class PUBLIC_KEY_KeyValue : Asn1.IdentifiableType, IPUBLIC_KEY_KeyValue
	{
	}

	public interface IPUBLIC_KEY_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class PUBLIC_KEY_Params : Asn1.IdentifiableType, IPUBLIC_KEY_Params
	{
	}

	public interface IPUBLIC_KEY_PrivateKey : Asn1.IIdentifiableType
	{
	}

	public abstract partial class PUBLIC_KEY_PrivateKey : Asn1.IdentifiableType, IPUBLIC_KEY_PrivateKey
	{
	}

	public partial class KEY_TRANSPORT : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public PUBLIC_KEY[] PublicKeySet;
		public SMIME_CAPS smimeCaps;

		public KEY_TRANSPORT()
		{
		}

		public static KEY_TRANSPORT Create(Asn1F.AsnReader Reader)
		{
			KEY_TRANSPORT _Result = new KEY_TRANSPORT();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			TryReadArrayExplicit<PUBLIC_KEY>(Reader, 3, (Asn1F.AsnReader _Reader1, out PUBLIC_KEY _Item1) => PUBLIC_KEY.TryCreate(_Reader1, out _Item1), this.PublicKeySet, out this.PublicKeySet);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 4, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEY_TRANSPORT _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEY_TRANSPORT();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				if (!(this.PublicKeySet is null))
					WriteArrayExplicit(Writer, 3, this.PublicKeySet, (Asn1F.AsnWriter _Writer1, PUBLIC_KEY _Item1) => _Item1.Write(_Writer1));
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 4, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEY_TRANSPORT _Typed)) return false;
			if (this.GetType() == typeof(KEY_TRANSPORT) && Object.GetType() != typeof(KEY_TRANSPORT)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.PublicKeySet, _Typed.PublicKeySet)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.PublicKeySet);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IKEY_TRANSPORT_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEY_TRANSPORT_Params : Asn1.IdentifiableType, IKEY_TRANSPORT_Params
	{
	}

	public partial class KEY_AGREE : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public PUBLIC_KEY[] PublicKeySet;
		public object Ukm;
		public ParamOptions? ukmPresence = ParamOptions.absent;
		public SMIME_CAPS smimeCaps;

		public KEY_AGREE()
		{
		}

		public static KEY_AGREE Create(Asn1F.AsnReader Reader)
		{
			KEY_AGREE _Result = new KEY_AGREE();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			TryReadArrayExplicit<PUBLIC_KEY>(Reader, 3, (Asn1F.AsnReader _Reader1, out PUBLIC_KEY _Item1) => PUBLIC_KEY.TryCreate(_Reader1, out _Item1), this.PublicKeySet, out this.PublicKeySet);
			TryReadAnyExplicit(Reader, 4, this.Ukm, out this.Ukm);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 5, this.ukmPresence, out this.ukmPresence);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 6, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEY_AGREE _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEY_AGREE();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				if (!(this.PublicKeySet is null))
					WriteArrayExplicit(Writer, 3, this.PublicKeySet, (Asn1F.AsnWriter _Writer1, PUBLIC_KEY _Item1) => _Item1.Write(_Writer1));
				if (!(this.Ukm is null))
					WriteAnyExplicit(Writer, 4, this.Ukm);
				if (this.ukmPresence.HasValue && !this.ukmPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 5, this.ukmPresence.Value);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 6, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEY_AGREE _Typed)) return false;
			if (this.GetType() == typeof(KEY_AGREE) && Object.GetType() != typeof(KEY_AGREE)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.PublicKeySet, _Typed.PublicKeySet)) return false;
			if (!AreEqual(this.Ukm, _Typed.Ukm)) return false;
			if (!AreEqual(this.ukmPresence, _Typed.ukmPresence)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.PublicKeySet);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Ukm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ukmPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IKEY_AGREE_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEY_AGREE_Params : Asn1.IdentifiableType, IKEY_AGREE_Params
	{
	}

	public interface IKEY_AGREE_Ukm : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEY_AGREE_Ukm : Asn1.IdentifiableType, IKEY_AGREE_Ukm
	{
	}

	public partial class KEY_WRAP : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public SMIME_CAPS smimeCaps;

		public KEY_WRAP()
		{
		}

		public static KEY_WRAP Create(Asn1F.AsnReader Reader)
		{
			KEY_WRAP _Result = new KEY_WRAP();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 3, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEY_WRAP _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEY_WRAP();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 3, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEY_WRAP _Typed)) return false;
			if (this.GetType() == typeof(KEY_WRAP) && Object.GetType() != typeof(KEY_WRAP)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IKEY_WRAP_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEY_WRAP_Params : Asn1.IdentifiableType, IKEY_WRAP_Params
	{
	}

	public partial class KEY_DERIVATION : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public SMIME_CAPS smimeCaps;

		public KEY_DERIVATION()
		{
		}

		public static KEY_DERIVATION Create(Asn1F.AsnReader Reader)
		{
			KEY_DERIVATION _Result = new KEY_DERIVATION();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 3, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEY_DERIVATION _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEY_DERIVATION();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 3, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEY_DERIVATION _Typed)) return false;
			if (this.GetType() == typeof(KEY_DERIVATION) && Object.GetType() != typeof(KEY_DERIVATION)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IKEY_DERIVATION_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEY_DERIVATION_Params : Asn1.IdentifiableType, IKEY_DERIVATION_Params
	{
	}

	public partial class MAC_ALGORITHM : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public bool keyed;
		public SMIME_CAPS smimeCaps;

		public MAC_ALGORITHM()
		{
		}

		public static MAC_ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			MAC_ALGORITHM _Result = new MAC_ALGORITHM();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			this.keyed = ReadBooleanExplicit(Reader, 3);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 4, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out MAC_ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new MAC_ALGORITHM();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				WriteBooleanExplicit(Writer, 3, this.keyed);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 4, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is MAC_ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(MAC_ALGORITHM) && Object.GetType() != typeof(MAC_ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.keyed, _Typed.keyed)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.keyed);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IMAC_ALGORITHM_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class MAC_ALGORITHM_Params : Asn1.IdentifiableType, IMAC_ALGORITHM_Params
	{
	}

	public partial class CONTENT_ENCRYPTION : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public SMIME_CAPS smimeCaps;

		public CONTENT_ENCRYPTION()
		{
		}

		public static CONTENT_ENCRYPTION Create(Asn1F.AsnReader Reader)
		{
			CONTENT_ENCRYPTION _Result = new CONTENT_ENCRYPTION();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 3, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out CONTENT_ENCRYPTION _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new CONTENT_ENCRYPTION();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 3, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is CONTENT_ENCRYPTION _Typed)) return false;
			if (this.GetType() == typeof(CONTENT_ENCRYPTION) && Object.GetType() != typeof(CONTENT_ENCRYPTION)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface ICONTENT_ENCRYPTION_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class CONTENT_ENCRYPTION_Params : Asn1.IdentifiableType, ICONTENT_ENCRYPTION_Params
	{
	}

	public partial class ALGORITHM : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public SMIME_CAPS smimeCaps;

		public ALGORITHM()
		{
		}

		public static Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM _Result = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Params, out this.Params);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 2, this.paramPresence, out this.paramPresence);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 3, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.ALGORITHM();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Params is null))
					WriteAnyExplicit(Writer, 1, this.Params);
				if (this.paramPresence.HasValue && !this.paramPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 2, this.paramPresence.Value);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 3, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(ALGORITHM) && Object.GetType() != typeof(ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Params, _Typed.Params)) return false;
			if (!AreEqual(this.paramPresence, _Typed.paramPresence)) return false;
			if (!AreEqual(this.smimeCaps, _Typed.smimeCaps)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IALGORITHM_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class ALGORITHM_Params : Asn1.IdentifiableType, IALGORITHM_Params
	{
	}

	public partial class SMIME_CAPS : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Type;

		public SMIME_CAPS()
		{
		}

		public static SMIME_CAPS Create(Asn1F.AsnReader Reader)
		{
			SMIME_CAPS _Result = new SMIME_CAPS();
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
			this.id = ReadObjectIdExplicit(Reader, 0);
			TryReadAnyExplicit(Reader, 1, this.Type, out this.Type);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out SMIME_CAPS _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new SMIME_CAPS();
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
				WriteObjectIdExplicit(Writer, 0, this.id);
				if (!(this.Type is null))
					WriteAnyExplicit(Writer, 1, this.Type);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SMIME_CAPS _Typed)) return false;
			if (this.GetType() == typeof(SMIME_CAPS) && Object.GetType() != typeof(SMIME_CAPS)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Type, _Typed.Type)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.id);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Type);
			return _Result;
		}
	}

	public interface ISMIME_CAPS_Type : Asn1.IIdentifiableType
	{
	}

	public abstract partial class SMIME_CAPS_Type : Asn1.IdentifiableType, ISMIME_CAPS_Type
	{
	}

	public partial class SMIMECapability : Asn1.Construct
	{
		public Asn1.ObjectId capabilityID;
		public ISMIME_CAPS_Type parameters;
		public byte[] _rawparameters;

		public static Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIMECapability Create(Asn1F.AsnReader Reader)
		{
			Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIMECapability _Result = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIMECapability();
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
			this.capabilityID = ReadObjectId(Reader);
			TryReadEncoded(Reader, this._rawparameters, out this._rawparameters);

			Reader.ThrowIfNotEmpty();

			this.parameters = DecodeIdentifiable<ISMIME_CAPS_Type>(this.capabilityID, this._rawparameters, Reader.RuleSet);
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIMECapability _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Waher.Security.PKCS.Certificates.AlgorithmInformation_2009.SMIMECapability();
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
				WriteObjectId(Writer, this.capabilityID);
				if (!(this.parameters is null) || !(this._rawparameters is null))
					WriteEncoded(Writer, EncodeIdentifiable(this.parameters, this._rawparameters, Writer.RuleSet));
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is SMIMECapability _Typed)) return false;
			if (this.GetType() == typeof(SMIMECapability) && Object.GetType() != typeof(SMIMECapability)) return Object.Equals(this);
			if (!AreEqual(this.capabilityID, _Typed.capabilityID)) return false;
			if (!AreEqualIdentifiable(this.parameters, this._rawparameters, _Typed.parameters, _Typed._rawparameters)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.capabilityID);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
