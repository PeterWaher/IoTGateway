using System;
using System.IO;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.ResourceRecords
{
	/// <summary>
	/// DNSSEC public key of a zone (RFC 4034, section 2).
	/// </summary>
	public class DNSKEY : ResourceRecord
	{
		/// <summary>
		/// The Zone Key flag: the key signs records of the zone (RFC 4034, section 2.1.1).
		/// </summary>
		public const ushort ZoneKeyFlag = 0x0100;

		/// <summary>
		/// The Revoke flag (RFC 5011, section 3).
		/// </summary>
		public const ushort RevokeFlag = 0x0080;

		/// <summary>
		/// The Secure Entry Point flag, set on key-signing keys (RFC 4034, section 2.1.1).
		/// </summary>
		public const ushort SecureEntryPointFlag = 0x0001;

		private ushort flags;
		private byte protocol;
		private DnsSecAlgorithm algorithm;
		private byte[] publicKey;

		/// <summary>
		/// DNSSEC public key of a zone (RFC 4034, section 2).
		/// </summary>
		public DNSKEY()
			: base()
		{
			this.flags = 0;
			this.protocol = 3;
			this.algorithm = DnsSecAlgorithm.ECDSAP256SHA256;
			this.publicKey = null;
		}

		/// <summary>
		/// DNSSEC public key of a zone (RFC 4034, section 2).
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Resource Record Type</param>
		/// <param name="Class">Resource Record Class</param>
		/// <param name="Ttl">Time to live</param>
		/// <param name="Data">RR-specific binary data.</param>
		/// <param name="EndPos">End position of record.</param>
		public DNSKEY(string Name, TYPE Type, CLASS Class, uint Ttl, Stream Data, long EndPos)
			: base(Name, Type, Class, Ttl)
		{
			this.flags = DnsClient.ReadUInt16(Data);
			this.protocol = (byte)Data.ReadByte();
			this.algorithm = (DnsSecAlgorithm)Data.ReadByte();
			this.publicKey = DnsClient.ReadBytes(Data, EndPos);
		}

		/// <summary>
		/// Flags. See <see cref="ZoneKeyFlag"/>, <see cref="RevokeFlag"/> and <see cref="SecureEntryPointFlag"/>.
		/// </summary>
		[DefaultValue((ushort)0)]
		public ushort Flags
		{
			get => this.flags;
			set => this.flags = value;
		}

		/// <summary>
		/// Protocol. Always 3 (RFC 4034, section 2.1.2).
		/// </summary>
		[DefaultValue((byte)3)]
		public byte Protocol
		{
			get => this.protocol;
			set => this.protocol = value;
		}

		/// <summary>
		/// Algorithm of the public key.
		/// </summary>
		[DefaultValue(DnsSecAlgorithm.ECDSAP256SHA256)]
		public DnsSecAlgorithm Algorithm
		{
			get => this.algorithm;
			set => this.algorithm = value;
		}

		/// <summary>
		/// Public key, in the format of its algorithm.
		/// </summary>
		[DefaultValueNull]
		public byte[] PublicKey
		{
			get => this.publicKey;
			set => this.publicKey = value;
		}

		/// <summary>
		/// If the key signs records of the zone.
		/// </summary>
		[IgnoreMember]
		public bool ZoneKey => (this.flags & ZoneKeyFlag) != 0;

		/// <summary>
		/// If the key has been revoked (RFC 5011).
		/// </summary>
		[IgnoreMember]
		public bool Revoked => (this.flags & RevokeFlag) != 0;

		/// <summary>
		/// If the key is a secure entry point, as key-signing keys are.
		/// </summary>
		[IgnoreMember]
		public bool SecureEntryPoint => (this.flags & SecureEntryPointFlag) != 0;

		/// <summary>
		/// Key tag of the key, as given in RRSIG and DS records that refer to it (RFC 4034, appendix B).
		/// </summary>
		[IgnoreMember]
		public ushort KeyTag
		{
			get
			{
				byte[] Key = this.publicKey ?? Array.Empty<byte>();

				if (this.algorithm == DnsSecAlgorithm.RSAMD5)
				{
					// The most significant 16 bits of the least significant 24 bits of the public key modulus
					// (RFC 4034, appendix B.1).

					int n = Key.Length;
					if (n < 3)
						return 0;

					return (ushort)((Key[n - 3] << 8) | Key[n - 2]);
				}

				// A checksum of the record data, in 16-bit words (RFC 4034, appendix B). The data is the flags (two
				// bytes), the protocol, the algorithm, and the key. Bytes at even positions are high bytes.

				uint Sum = this.flags;
				Sum += (uint)this.protocol << 8;
				Sum += (byte)this.algorithm;

				int i, c = Key.Length;

				for (i = 0; i < c; i++)
				{
					if ((i & 1) == 0)    // Position 4 + i in the record data.
						Sum += (uint)Key[i] << 8;
					else
						Sum += Key[i];
				}

				Sum += (Sum >> 16) & 0xffff;

				return (ushort)Sum;
			}
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return base.ToString() + "\t" + this.flags.ToString() + "\t" + this.protocol.ToString() +
				"\t" + ((int)this.algorithm).ToString() + "\t" +
				Convert.ToBase64String(this.publicKey ?? Array.Empty<byte>());
		}
	}
}
