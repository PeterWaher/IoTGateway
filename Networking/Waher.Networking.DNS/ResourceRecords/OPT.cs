using System.IO;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.ResourceRecords
{
	/// <summary>
	/// EDNS(0) pseudo-record (RFC 6891, section 6.1). It is not part of any zone: it carries extensions of the
	/// message it is in. Its class field holds the largest UDP payload the sender can receive, and its time to live
	/// field holds the upper bits of the response code, the EDNS version, and flags, such as the DNSSEC OK (DO) bit.
	/// </summary>
	public class OPT : ResourceRecord
	{
		/// <summary>
		/// The DNSSEC OK (DO) bit, in the flags of the record (RFC 3225).
		/// </summary>
		public const ushort DnsSecOkFlag = 0x8000;

		private byte[] options;

		/// <summary>
		/// EDNS(0) pseudo-record (RFC 6891, section 6.1).
		/// </summary>
		public OPT()
			: base()
		{
			this.options = null;
		}

		/// <summary>
		/// EDNS(0) pseudo-record (RFC 6891, section 6.1).
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Resource Record Type</param>
		/// <param name="Class">Resource Record Class</param>
		/// <param name="Ttl">Time to live</param>
		/// <param name="Data">RR-specific binary data.</param>
		/// <param name="EndPos">End position of record.</param>
		public OPT(string Name, TYPE Type, CLASS Class, uint Ttl, Stream Data, long EndPos)
			: base(Name, Type, Class, Ttl)
		{
			this.options = DnsClient.ReadBytes(Data, EndPos);
		}

		/// <summary>
		/// Largest UDP payload, in bytes, the sender of the message can receive.
		/// </summary>
		[IgnoreMember]
		public ushort UdpPayloadSize => (ushort)this.Class;

		/// <summary>
		/// Upper 8 bits of the 12-bit response code of the message.
		/// </summary>
		[IgnoreMember]
		public byte ExtendedRCode => (byte)(this.Ttl >> 24);

		/// <summary>
		/// EDNS version.
		/// </summary>
		[IgnoreMember]
		public byte Version => (byte)(this.Ttl >> 16);

		/// <summary>
		/// EDNS flags.
		/// </summary>
		[IgnoreMember]
		public ushort Flags => (ushort)this.Ttl;

		/// <summary>
		/// If the DNSSEC OK (DO) bit is set: the sender can handle DNSSEC records (RFC 3225).
		/// </summary>
		[IgnoreMember]
		public bool DnsSecOk => (this.Flags & DnsSecOkFlag) != 0;

		/// <summary>
		/// EDNS options, as encoded in the record: pairs of 16-bit option code and length, each followed by the
		/// data of the option.
		/// </summary>
		[DefaultValueNull]
		public byte[] Options
		{
			get => this.options;
			set => this.options = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return "OPT\tUDP payload: " + this.UdpPayloadSize.ToString() + "\tVersion: " + this.Version.ToString() +
				"\tDO: " + this.DnsSecOk.ToString();
		}
	}
}
