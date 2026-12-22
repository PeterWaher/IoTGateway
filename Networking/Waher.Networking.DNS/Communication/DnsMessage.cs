using System.Collections.Generic;
using System.IO;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;

namespace Waher.Networking.DNS.Communication
{
	/// <summary>
	/// Represents a DNS message
	/// </summary>
	public class DnsMessage
	{
		private readonly byte[] binary;
		private readonly ushort id;
		private readonly bool response;
		private readonly OpCode opCode;
		private readonly bool authoritativeAnswer;
		private readonly bool truncation;
		private readonly bool recursionDesired;
		private readonly bool recursionAvailable;
		private readonly bool authenticData;
		private readonly bool checkingDisabled;
		private readonly RCode rCode;
		private readonly OPT edns = null;
		private readonly Question[] questions;
		private readonly ResourceRecord[] answer;
		private readonly ResourceRecord[] authority;
		private readonly ResourceRecord[] additional;

		/// <summary>
		/// Represents a DNS message
		/// </summary>
		/// <param name="Data">Binary representation of a DNS message.</param>
		public DnsMessage(byte[] Data)
		{
			this.binary = Data;

			using (MemoryStream ms = new MemoryStream(Data))
			{
				this.id = DnsClient.ReadUInt16(ms);

				byte b = (byte)ms.ReadByte();
				this.response = (b & 0x80) != 0;
				this.opCode = (OpCode)((b >> 3) & 15);
				this.authoritativeAnswer = (b & 4) != 0;
				this.truncation = (b & 2) != 0;
				this.recursionDesired = (b & 1) != 0;

				b = (byte)ms.ReadByte();
				this.recursionAvailable = (b & 128) != 0;
				this.authenticData = (b & 32) != 0;     // RFC 4035, section 3.2.3.
				this.checkingDisabled = (b & 16) != 0;  // RFC 4035, section 3.2.2.

				int Code = b & 15;   // The bits above it are RA, Z, AD and CD.

				ushort QDCOUNT = DnsClient.ReadUInt16(ms);
				ushort ANCOUNT = DnsClient.ReadUInt16(ms);
				ushort NSCOUNT = DnsClient.ReadUInt16(ms);
				ushort ARCOUNT = DnsClient.ReadUInt16(ms);

				this.questions = new Question[QDCOUNT];
				ushort i;

				for (i = 0; i < QDCOUNT; i++)
				{
					string QNAME = DnsClient.ReadName(ms);
					QTYPE QTYPE = (QTYPE)DnsClient.ReadUInt16(ms);
					QCLASS QCLASS = (QCLASS)DnsClient.ReadUInt16(ms);

					this.questions[i] = new Question(QNAME, QTYPE, QCLASS);
				}

				this.answer = DnsClient.ReadResourceRecords(ms, ANCOUNT);
				this.authority = DnsClient.ReadResourceRecords(ms, NSCOUNT);
				ResourceRecord[] Additional = DnsClient.ReadResourceRecords(ms, ARCOUNT);

				// The OPT pseudo-record describes the message, not the domain: it is kept apart from the other
				// records (RFC 6891, section 6.1.1). Its time to live field is not a time to live, so it must
				// not shorten how long the records are cached.

				List<ResourceRecord> Records = new List<ResourceRecord>(Additional.Length);

				foreach (ResourceRecord RR in Additional)
				{
					if (RR is OPT Opt)
					{
						if (this.edns is null)
							this.edns = Opt;
					}
					else
						Records.Add(RR);
				}

				this.additional = Records.Count == Additional.Length ? Additional : Records.ToArray();

				if (!(this.edns is null))
					Code |= this.edns.ExtendedRCode << 4;    // RFC 6891, section 6.1.3.

				this.rCode = (RCode)Code;
			}
		}

		/// <summary>
		/// Binary response.
		/// </summary>
		public byte[] Binary => this.binary;

		/// <summary>
		/// Message identifier
		/// </summary>
		public ushort ID => this.id;

		/// <summary>
		/// If a Response (true) or a query (false)
		/// </summary>
		public bool Response => this.response;

		/// <summary>
		/// Operation code
		/// </summary>
		public OpCode OpCode => this.opCode;

		/// <summary>
		/// Responding name server is an authority for the domain name in question section
		/// </summary>
		public bool AuthoritativeAnswer => this.authoritativeAnswer;

		/// <summary>
		/// Message was truncated due to length greater than that permitted on the transmission channel
		/// </summary>
		public bool Truncation => this.truncation;

		/// <summary>
		/// Directs the name server to pursue the query recursively
		/// </summary>
		public bool RecursionDesired => this.recursionDesired;

		/// <summary>
		/// Denotes whether recursive query support is available in the name server
		/// </summary>
		public bool RecursionAvailable => this.recursionAvailable;

		/// <summary>
		/// Authentic Data (AD): the server validated all records in the answer and authority sections with DNSSEC
		/// (RFC 4035, section 3.2.3). Only a validating resolver that is trusted, and reached over a secure channel,
		/// can vouch for that.
		/// </summary>
		public bool AuthenticData => this.authenticData;

		/// <summary>
		/// Checking Disabled (CD): DNSSEC validation was not wanted (RFC 4035, section 3.2.2).
		/// </summary>
		public bool CheckingDisabled => this.checkingDisabled;

		/// <summary>
		/// Response code. If the message has an <see cref="Edns"/> record, its upper bits come from it
		/// (RFC 6891, section 6.1.3).
		/// </summary>
		public RCode RCode => this.rCode;

		/// <summary>
		/// EDNS(0) pseudo-record of the message, if any (RFC 6891). It is not included in
		/// <see cref="Additional"/>.
		/// </summary>
		public OPT Edns => this.edns;

		/// <summary>
		/// Question section
		/// </summary>
		public Question[] Questions => this.questions;

		/// <summary>
		/// Answer section
		/// </summary>
		public ResourceRecord[] Answer => this.answer;

		/// <summary>
		/// Authority section
		/// </summary>
		public ResourceRecord[] Authority => this.authority;

		/// <summary>
		/// Additional section
		/// </summary>
		public ResourceRecord[] Additional => this.additional;

	}
}
