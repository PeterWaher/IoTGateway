using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Security\Waher.Security.PKCS\Certificates\Asn1\RFC9629\KEMAlgorithmInformation-2023.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Security.PKCS.Certificates.KEMAlgorithmInformation_2023
{
	public partial class KEM_ALGORITHM : Asn1.Construct
	{
		public Asn1.ObjectId id;
		public object Value;
		public object Params;
		public ParamOptions? paramPresence = ParamOptions.absent;
		public PUBLIC_KEY[] PublicKeySet;
		public object Ukm;
		public ParamOptions? ukmPresence = ParamOptions.absent;
		public SMIME_CAPS smimeCaps;

		public KEM_ALGORITHM()
		{
		}

		public static KEM_ALGORITHM Create(Asn1F.AsnReader Reader)
		{
			KEM_ALGORITHM _Result = new KEM_ALGORITHM();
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
			TryReadArrayExplicit<PUBLIC_KEY>(Reader, 4, (Asn1F.AsnReader _Reader1, out PUBLIC_KEY _Item1) => PUBLIC_KEY.TryCreate(_Reader1, out _Item1), this.PublicKeySet, out this.PublicKeySet);
			TryReadAnyExplicit(Reader, 5, this.Ukm, out this.Ukm);
			TryReadEnumerationExplicit<ParamOptions>(Reader, 6, this.ukmPresence, out this.ukmPresence);
			TryReadConstructExplicit<SMIME_CAPS>(Reader, 7, this.smimeCaps, out this.smimeCaps);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out KEM_ALGORITHM _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new KEM_ALGORITHM();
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
				if (!(this.PublicKeySet is null))
					WriteArrayExplicit(Writer, 4, this.PublicKeySet, (Asn1F.AsnWriter _Writer1, PUBLIC_KEY _Item1) => _Item1.Write(_Writer1));
				if (!(this.Ukm is null))
					WriteAnyExplicit(Writer, 5, this.Ukm);
				if (this.ukmPresence.HasValue && !this.ukmPresence.Value.Equals(ParamOptions.absent))
					WriteEnumerationExplicit(Writer, 6, this.ukmPresence.Value);
				if (!(this.smimeCaps is null))
					WriteConstructExplicit(Writer, 7, this.smimeCaps);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is KEM_ALGORITHM _Typed)) return false;
			if (this.GetType() == typeof(KEM_ALGORITHM) && Object.GetType() != typeof(KEM_ALGORITHM)) return Object.Equals(this);
			if (!AreEqual(this.id, _Typed.id)) return false;
			if (!AreEqual(this.Value, _Typed.Value)) return false;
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
			_Result ^= _Result << 5 ^ CalcHashCode(this.Value);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Params);
			_Result ^= _Result << 5 ^ CalcHashCode(this.paramPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.PublicKeySet);
			_Result ^= _Result << 5 ^ CalcHashCode(this.Ukm);
			_Result ^= _Result << 5 ^ CalcHashCode(this.ukmPresence);
			_Result ^= _Result << 5 ^ CalcHashCode(this.smimeCaps);
			return _Result;
		}
	}

	public interface IKEM_ALGORITHM_Value : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEM_ALGORITHM_Value : Asn1.IdentifiableType, IKEM_ALGORITHM_Value
	{
	}

	public interface IKEM_ALGORITHM_Params : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEM_ALGORITHM_Params : Asn1.IdentifiableType, IKEM_ALGORITHM_Params
	{
	}

	public interface IKEM_ALGORITHM_Ukm : Asn1.IIdentifiableType
	{
	}

	public abstract partial class KEM_ALGORITHM_Ukm : Asn1.IdentifiableType, IKEM_ALGORITHM_Ukm
	{
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
