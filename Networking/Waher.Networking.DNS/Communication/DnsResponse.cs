using System;
using System.Text;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.Communication
{
	/// <summary>
	/// Stored DNS Query
	/// </summary>
	[CollectionName("DnsCache")]
	[NoBackup("High probability DNS records are not up-to-date at time of restoration. By not including these records, new ones will be fetched, if requested.")]
	[Index("Name", "Type", "Class")]
	public class DnsResponse
	{
		private Guid objectId = Guid.Empty;
		private string name = string.Empty;
		private QTYPE type = QTYPE.A;
		private QCLASS _class = QCLASS.IN;
		private DateTime expires = DateTime.MinValue;
		private ResourceRecord[] answer = null;
		private ResourceRecord[] authority = null;
		private ResourceRecord[] additional = null;
		private byte[] raw = null;
		private bool dnssecOk = false;
		private bool authenticData = false;

		/// <summary>
		/// Stored DNS Query
		/// </summary>
		public DnsResponse()
		{
		}

		/// <summary>
		/// Object ID
		/// </summary>
		[ObjectId]
		public Guid ObjectId
		{
			get => this.objectId;
			set => this.objectId = value;
		}

		/// <summary>
		/// Domain name
		/// </summary>
		public string Name
		{
			get => this.name;
			set => this.name = value;
		}

		/// <summary>
		/// Question TYPE
		/// </summary>
		public QTYPE Type
		{
			get => this.type;
			set => this.type = value;
		}

		/// <summary>
		/// Question CLASS
		/// </summary>
		public QCLASS Class
		{
			get => this._class;
			set => this._class = value;
		}

		/// <summary>
		/// When record expires
		/// </summary>
		[DefaultValueDateTimeMinValue]
		public DateTime Expires
		{
			get => this.expires;
			set => this.expires = value;
		}

		/// <summary>
		/// Answer resource records
		/// </summary>
		[DefaultValueNull]
		public ResourceRecord[] Answer
		{
			get => this.answer;
			set => this.answer = value;
		}

		/// <summary>
		/// Authority resource records
		/// </summary>
		[DefaultValueNull]
		public ResourceRecord[] Authority
		{
			get => this.authority;
			set => this.authority = value;
		}

		/// <summary>
		/// Additional resource records
		/// </summary>
		[DefaultValueNull]
		public ResourceRecord[] Additional
		{
			get => this.additional;
			set => this.additional = value;
		}

		/// <summary>
		/// Raw DNS message
		/// </summary>
		[DefaultValueNull]
		public byte[] Raw
		{
			get => this.raw;
			set => this.raw = value;
		}

		/// <summary>
		/// If DNSSEC records were asked for (the DNSSEC OK bit was set in the request). The response then includes
		/// the signatures (RRSIG records) of the records it contains, if the zone is signed.
		/// </summary>
		[DefaultValue(false)]
		public bool DnsSecOk
		{
			get => this.dnssecOk;
			set => this.dnssecOk = value;
		}

		/// <summary>
		/// If the default DNS server (or the DNS over HTTPS server, if one is used) validated the response with
		/// DNSSEC, and set the Authentic Data (AD) flag (RFC 4035, section 3.2.3). Never set for responses from
		/// other servers, such as authoritative name servers met when following referrals, or for truncated
		/// responses. The flag can only be trusted as far as the server, and the channel to it, can.
		/// </summary>
		[DefaultValue(false)]
		public bool AuthenticData
		{
			get => this.authenticData;
			set => this.authenticData = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append("Name: ");
			sb.AppendLine(this.name);
			sb.Append("Type: ");
			sb.AppendLine(this.type.ToString());
			sb.Append("Class: ");
			sb.AppendLine(this._class.ToString());
			sb.Append("Expires: ");
			sb.AppendLine(this.expires.ToString());
			sb.Append("DNSSEC OK: ");
			sb.AppendLine(this.dnssecOk.ToString());
			sb.Append("Authentic Data: ");
			sb.AppendLine(this.authenticData.ToString());

			Append(sb, "Answer", this.answer);
			Append(sb, "Authority", this.authority);
			Append(sb, "Additional", this.additional);

			return sb.ToString();
		}

		private static void Append(StringBuilder sb, string Label, ResourceRecord[] Records)
		{
			if ((Records?.Length ?? 0) > 0)
			{
				sb.AppendLine();
				sb.AppendLine(Label);
				sb.AppendLine(new string('=', Label.Length + 3));

				foreach (ResourceRecord Rec in Records)
				{
					sb.AppendLine();
					sb.AppendLine(Rec.ToString());
				}
			}
		}

	}
}
