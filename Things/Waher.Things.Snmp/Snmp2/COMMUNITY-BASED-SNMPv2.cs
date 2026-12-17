using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Things\Waher.Things.Snmp\Snmp2\Asn1\COMMUNITY-BASED-SNMPv2.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Things.Snmp.Snmp2.COMMUNITY_BASED_SNMPv2
{
	public partial class Message : Asn1.Construct
	{
		[Asn1.Extensible]
		public enum versionEnum : long
		{
			version = 1
		}

		public versionEnum version;
		public byte[] community;
		public object data;

		public static Message Create(Asn1F.AsnReader Reader)
		{
			Message _Result = new Message();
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
			this.community = ReadOctetString(Reader);
			this.data = ReadAny(Reader);

			Reader.ThrowIfNotEmpty();
		}

		public static bool TryCreate(Asn1F.AsnReader Reader, out Message _Result)
		{
			if (!Reader.HasData || !Reader.PeekTag().HasSameClassAndValue(Asn1F.Asn1Tag.Sequence))
			{
				_Result = null;
				return false;
			}

			_Result = new Message();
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
				WriteOctetString(Writer, this.community);
				WriteAny(Writer, this.data);
			}
		}

		public override bool Equals(object Object)
		{
			if (!(Object is Message _Typed)) return false;
			if (this.GetType() == typeof(Message) && Object.GetType() != typeof(Message)) return Object.Equals(this);
			if (!AreEqual(this.version, _Typed.version)) return false;
			if (!AreEqual(this.community, _Typed.community)) return false;
			if (!AreEqual(this.data, _Typed.data)) return false;
			return true;
		}

		public override int GetHashCode()
		{
			int _Result = 0;
			_Result ^= _Result << 5 ^ CalcHashCode(this.version);
			_Result ^= _Result << 5 ^ CalcHashCode(this.community);
			_Result ^= _Result << 5 ^ CalcHashCode(this.data);
			return _Result;
		}
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
