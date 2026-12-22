using System.IO;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Persistence.Attributes;

namespace Waher.Networking.DNS.ResourceRecords
{
	/// <summary>
	/// TLS certificate association, used by DANE (RFC 6698). Published at a name such as _443._tcp.example.com, it
	/// tells which certificate, or which public key, the TLS server on that port presents.
	/// </summary>
	public class TLSA : ResourceRecord
	{
		private TlsaCertificateUsage certificateUsage;
		private TlsaSelector selector;
		private TlsaMatchingType matchingType;
		private byte[] certificateAssociationData;

		/// <summary>
		/// TLS certificate association, used by DANE (RFC 6698).
		/// </summary>
		public TLSA()
			: base()
		{
			this.certificateUsage = TlsaCertificateUsage.DANE_EE;
			this.selector = TlsaSelector.SPKI;
			this.matchingType = TlsaMatchingType.SHA2_256;
			this.certificateAssociationData = null;
		}

		/// <summary>
		/// TLS certificate association, used by DANE (RFC 6698).
		/// </summary>
		/// <param name="Name">Name</param>
		/// <param name="Type">Resource Record Type</param>
		/// <param name="Class">Resource Record Class</param>
		/// <param name="Ttl">Time to live</param>
		/// <param name="Data">RR-specific binary data.</param>
		/// <param name="EndPos">End position of record.</param>
		public TLSA(string Name, TYPE Type, CLASS Class, uint Ttl, Stream Data, long EndPos)
			: base(Name, Type, Class, Ttl)
		{
			this.certificateUsage = (TlsaCertificateUsage)Data.ReadByte();
			this.selector = (TlsaSelector)Data.ReadByte();
			this.matchingType = (TlsaMatchingType)Data.ReadByte();
			this.certificateAssociationData = DnsClient.ReadBytes(Data, EndPos);
		}

		/// <summary>
		/// How the record constrains the certificate the server presents.
		/// </summary>
		[DefaultValue(TlsaCertificateUsage.DANE_EE)]
		public TlsaCertificateUsage CertificateUsage
		{
			get => this.certificateUsage;
			set => this.certificateUsage = value;
		}

		/// <summary>
		/// Which part of the certificate is matched.
		/// </summary>
		[DefaultValue(TlsaSelector.SPKI)]
		public TlsaSelector Selector
		{
			get => this.selector;
			set => this.selector = value;
		}

		/// <summary>
		/// How <see cref="CertificateAssociationData"/> is matched against the selected part.
		/// </summary>
		[DefaultValue(TlsaMatchingType.SHA2_256)]
		public TlsaMatchingType MatchingType
		{
			get => this.matchingType;
			set => this.matchingType = value;
		}

		/// <summary>
		/// The selected part of the certificate, or its hash, depending on <see cref="MatchingType"/>.
		/// </summary>
		[DefaultValueNull]
		public byte[] CertificateAssociationData
		{
			get => this.certificateAssociationData;
			set => this.certificateAssociationData = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return base.ToString() + "\t" + ((int)this.certificateUsage).ToString() +
				"\t" + ((int)this.selector).ToString() + "\t" + ((int)this.matchingType).ToString() +
				"\t" + ToHex(this.certificateAssociationData);
		}
	}
}
