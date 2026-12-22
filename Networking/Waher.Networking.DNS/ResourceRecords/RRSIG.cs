using System;
using System.IO;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.ResourceRecords
{
	/// <summary>
	/// DNSSEC signature over the set of records of one name and type (RFC 4034, section 3).
	/// </summary>
	public class RRSIG : ResourceRecord
	{
		private TYPE typeCovered;
		private DnsSecAlgorithm algorithm;
		private byte labels;
		private uint originalTtl;
		private DateTime signatureExpiration;
		private DateTime signatureInception;
		private ushort keyTag;
		private string signerName;
		private byte[] signature;

		/// <summary>
		/// DNSSEC signature over the set of records of one name and type (RFC 4034, section 3).
		/// </summary>
		public RRSIG()
			: base()
		{
			this.typeCovered = TYPE.A;
			this.algorithm = DnsSecAlgorithm.ECDSAP256SHA256;
			this.labels = 0;
			this.originalTtl = 0;
			this.signatureExpiration = DateTime.MinValue;
			this.signatureInception = DateTime.MinValue;
			this.keyTag = 0;
			this.signerName = string.Empty;
			this.signature = null;
		}

		/// <summary>
		/// DNSSEC signature over the set of records of one name and type (RFC 4034, section 3).
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Resource Record Type</param>
		/// <param name="Class">Resource Record Class</param>
		/// <param name="Ttl">Time to live</param>
		/// <param name="Data">RR-specific binary data.</param>
		/// <param name="EndPos">End position of record.</param>
		public RRSIG(string Name, TYPE Type, CLASS Class, uint Ttl, Stream Data, long EndPos)
			: base(Name, Type, Class, Ttl)
		{
			this.typeCovered = (TYPE)DnsClient.ReadUInt16(Data);
			this.algorithm = (DnsSecAlgorithm)Data.ReadByte();
			this.labels = (byte)Data.ReadByte();
			this.originalTtl = DnsClient.ReadUInt32(Data);
			this.signatureExpiration = DnsClient.ReadTimestamp(Data);
			this.signatureInception = DnsClient.ReadTimestamp(Data);
			this.keyTag = DnsClient.ReadUInt16(Data);
			this.signerName = DnsClient.ReadName(Data);
			this.signature = DnsClient.ReadBytes(Data, EndPos);
		}

		/// <summary>
		/// Type of the records signed.
		/// </summary>
		[DefaultValue(TYPE.A)]
		public TYPE TypeCovered
		{
			get => this.typeCovered;
			set => this.typeCovered = value;
		}

		/// <summary>
		/// Signature algorithm.
		/// </summary>
		[DefaultValue(DnsSecAlgorithm.ECDSAP256SHA256)]
		public DnsSecAlgorithm Algorithm
		{
			get => this.algorithm;
			set => this.algorithm = value;
		}

		/// <summary>
		/// Number of labels in the owner name of the signed records, not counting a leading wildcard label.
		/// </summary>
		[DefaultValue((byte)0)]
		public byte Labels
		{
			get => this.labels;
			set => this.labels = value;
		}

		/// <summary>
		/// Time to live of the signed records, as published in the zone.
		/// </summary>
		[DefaultValue(0U)]
		public uint OriginalTtl
		{
			get => this.originalTtl;
			set => this.originalTtl = value;
		}

		/// <summary>
		/// When the signature expires, in UTC.
		/// </summary>
		[DefaultValueDateTimeMinValue]
		public DateTime SignatureExpiration
		{
			get => this.signatureExpiration;
			set => this.signatureExpiration = value;
		}

		/// <summary>
		/// When the signature becomes valid, in UTC.
		/// </summary>
		[DefaultValueDateTimeMinValue]
		public DateTime SignatureInception
		{
			get => this.signatureInception;
			set => this.signatureInception = value;
		}

		/// <summary>
		/// Key tag of the DNSKEY record that validates the signature.
		/// </summary>
		[DefaultValue((ushort)0)]
		public ushort KeyTag
		{
			get => this.keyTag;
			set => this.keyTag = value;
		}

		/// <summary>
		/// Name of the zone that signed the records.
		/// </summary>
		[DefaultValueStringEmpty]
		public string SignerName
		{
			get => this.signerName;
			set => this.signerName = value;
		}

		/// <summary>
		/// Signature, in the format of its algorithm.
		/// </summary>
		[DefaultValueNull]
		public byte[] Signature
		{
			get => this.signature;
			set => this.signature = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return base.ToString() + "\t" + this.typeCovered.ToString() + "\t" + ((int)this.algorithm).ToString() +
				"\t" + this.labels.ToString() + "\t" + this.originalTtl.ToString() +
				"\t" + this.signatureExpiration.ToString("yyyyMMddHHmmss") +
				"\t" + this.signatureInception.ToString("yyyyMMddHHmmss") +
				"\t" + this.keyTag.ToString() + "\t" + this.signerName +
				"\t" + Convert.ToBase64String(this.signature ?? Array.Empty<byte>());
		}
	}
}
