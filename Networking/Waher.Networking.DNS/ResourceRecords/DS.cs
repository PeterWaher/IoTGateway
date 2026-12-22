using System.IO;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.ResourceRecords
{
	/// <summary>
	/// Delegation Signer (RFC 4034, section 5). Published in a parent zone, it holds a digest of a DNSKEY record of
	/// the child zone, and so links the chain of trust from the parent to the child.
	/// </summary>
	public class DS : ResourceRecord
	{
		private ushort keyTag;
		private DnsSecAlgorithm algorithm;
		private DsDigestType digestType;
		private byte[] digest;

		/// <summary>
		/// Delegation Signer (RFC 4034, section 5).
		/// </summary>
		public DS()
			: base()
		{
			this.keyTag = 0;
			this.algorithm = DnsSecAlgorithm.ECDSAP256SHA256;
			this.digestType = DsDigestType.SHA256;
			this.digest = null;
		}

		/// <summary>
		/// Delegation Signer (RFC 4034, section 5).
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Resource Record Type</param>
		/// <param name="Class">Resource Record Class</param>
		/// <param name="Ttl">Time to live</param>
		/// <param name="Data">RR-specific binary data.</param>
		/// <param name="EndPos">End position of record.</param>
		public DS(string Name, TYPE Type, CLASS Class, uint Ttl, Stream Data, long EndPos)
			: base(Name, Type, Class, Ttl)
		{
			this.keyTag = DnsClient.ReadUInt16(Data);
			this.algorithm = (DnsSecAlgorithm)Data.ReadByte();
			this.digestType = (DsDigestType)Data.ReadByte();
			this.digest = DnsClient.ReadBytes(Data, EndPos);
		}

		/// <summary>
		/// Key tag of the DNSKEY record the digest is made of.
		/// </summary>
		[DefaultValue((ushort)0)]
		public ushort KeyTag
		{
			get => this.keyTag;
			set => this.keyTag = value;
		}

		/// <summary>
		/// Algorithm of the DNSKEY record the digest is made of.
		/// </summary>
		[DefaultValue(DnsSecAlgorithm.ECDSAP256SHA256)]
		public DnsSecAlgorithm Algorithm
		{
			get => this.algorithm;
			set => this.algorithm = value;
		}

		/// <summary>
		/// Digest algorithm.
		/// </summary>
		[DefaultValue(DsDigestType.SHA256)]
		public DsDigestType DigestType
		{
			get => this.digestType;
			set => this.digestType = value;
		}

		/// <summary>
		/// Digest of the owner name and data of the DNSKEY record.
		/// </summary>
		[DefaultValueNull]
		public byte[] Digest
		{
			get => this.digest;
			set => this.digest = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return base.ToString() + "\t" + this.keyTag.ToString() + "\t" + ((int)this.algorithm).ToString() +
				"\t" + ((int)this.digestType).ToString() + "\t" + ToHex(this.digest);
		}
	}
}
