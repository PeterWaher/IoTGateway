using System.IO;
using System.Text;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.ResourceRecords
{
	/// <summary>
	/// Abstract base class for a resource record.
	/// </summary>
	[TypeName(TypeNameSerialization.LocalName)]
	public abstract class ResourceRecord
	{
		private string name;
		private TYPE type;
		private CLASS _class;
		private uint ttl;

		/// <summary>
		/// Abstract base class for a resource record.
		/// </summary>
		public ResourceRecord()
		{
			this.name = string.Empty;
			this.type = TYPE.A;
			this._class = CLASS.IN;
			this.ttl = 0;
		}

		/// <summary>
		/// Abstract base class for a resource record.
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Resource Record Type</param>
		/// <param name="Class">Resource Record Class</param>
		/// <param name="Ttl">Time to live</param>
		public ResourceRecord(string Name, TYPE Type, CLASS Class, uint Ttl)
		{
			this.name = Name;
			this.type = Type;
			this._class = Class;
			this.ttl = Ttl;
		}

		/// <summary>
		/// Name
		/// </summary>
		[DefaultValueStringEmpty]
		public string Name
		{
			get => this.name;
			set => this.name = value;
		}

		/// <summary>
		/// Resource Record Type
		/// </summary>
		[DefaultValue(TYPE.A)]
		public TYPE Type
		{
			get => this.type;
			set => this.type = value;
		}

		/// <summary>
		/// Resource Record Class
		/// </summary>
		[DefaultValue(CLASS.IN)]
		public CLASS Class
		{
			get => this._class;
			set => this._class = value;
		}

		/// <summary>
		/// Time To Live
		/// </summary>
		[DefaultValue(0)]
		public uint Ttl
		{
			get => this.ttl;
			set => this.ttl = value;
		}

		/// <summary>
		/// Creates a resource record from its binary representation-
		/// </summary>
		/// <param name="Data">Binary representation of a resource record.</param>
		/// <returns>Resource Record.</returns>
		internal static ResourceRecord Create(Stream Data)
		{
			string NAME = DnsClient.ReadName(Data);
			TYPE TYPE = (TYPE)DnsClient.ReadUInt16(Data);
			CLASS CLASS = (CLASS)DnsClient.ReadUInt16(Data);
			uint TTL = DnsClient.ReadUInt32(Data);
			ushort RDLENGTH = DnsClient.ReadUInt16(Data);
			long EndPos = Data.Position + RDLENGTH;
			ResourceRecord Response;

			if (EndPos > Data.Length)
				throw new IOException("Unexpected end of stream.");

			switch (TYPE)
			{
				case TYPE.A: Response = new A(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.NS: Response = new NS(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MD: Response = new MD(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MF: Response = new MF(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.CNAME: Response = new CNAME(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.SOA: Response = new SOA(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MB: Response = new MB(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MG: Response = new MG(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MR: Response = new MR(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.NULL: Response = new NULL(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.WKS: Response = new WKS(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.PTR: Response = new PTR(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.HINFO: Response = new HINFO(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MINFO: Response = new MINFO(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.MX: Response = new MX(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.TXT: Response = new TXT(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.AAAA: Response = new AAAA(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.SRV: Response = new SRV(NAME, TYPE, CLASS, TTL, Data); break;
				case TYPE.OPT: Response = new OPT(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.DS: Response = new DS(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.RRSIG: Response = new RRSIG(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.DNSKEY: Response = new DNSKEY(NAME, TYPE, CLASS, TTL, Data, EndPos); break;
				case TYPE.TLSA: Response = new TLSA(NAME, TYPE, CLASS, TTL, Data, EndPos); break;

				default:
					Response = null;    // Unrecognized Resource Record.
					break;
			}

			if (Data.Position > EndPos)
				throw new IOException("Resource record data shorter than its fields.");

			Data.Position = EndPos;

			return Response;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return this.name + "\t" + this.type.ToString() + "\t" + this._class.ToString() +
				"\t" + this.ttl.ToString();
		}

		/// <summary>
		/// Converts binary data to a hexadecimal string, as in the presentation format of DS and TLSA records.
		/// </summary>
		/// <param name="Data">Binary data.</param>
		/// <returns>Hexadecimal string, in upper case.</returns>
		protected static string ToHex(byte[] Data)
		{
			if (Data is null)
				return string.Empty;

			StringBuilder sb = new StringBuilder(Data.Length * 2);

			foreach (byte b in Data)
				sb.Append(b.ToString("X2"));

			return sb.ToString();
		}

	}
}
