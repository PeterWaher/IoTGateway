using System;
using System.Formats.Asn1;
using System.Text;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Value of an unknown type (ANY, or open types), whose encoding cannot be reproduced
	/// from the decoded value alone. This is the case for instance for character strings
	/// other than UTF8String, bit strings, enumerated values, sets, time values, and
	/// tagged values. The encoding is kept, so that the value is encoded exactly as it
	/// was decoded.
	/// </summary>
	public class EncodedValue
	{
		private readonly byte[] encoding;
		private readonly object value;

		/// <summary>
		/// Value of an unknown type (ANY, or open types), whose encoding cannot be
		/// reproduced from the decoded value alone.
		/// </summary>
		/// <param name="Encoding">Encoding of value, including tag and length.</param>
		/// <param name="Value">Decoded value, if available.</param>
		public EncodedValue(byte[] Encoding, object Value)
		{
			this.encoding = Encoding ?? throw new ArgumentNullException(nameof(Encoding));
			this.value = Value;
		}

		/// <summary>
		/// Encoding of value, including tag and length.
		/// </summary>
		public byte[] Encoding => this.encoding;

		/// <summary>
		/// Decoded value, if available.
		/// </summary>
		public object Value => this.value;

		/// <summary>
		/// Tag of encoded value.
		/// </summary>
		public Asn1Tag Tag => Asn1Tag.Decode(this.encoding, out _);

		/// <inheritdoc/>
		public override bool Equals(object obj)
		{
			if (!(obj is EncodedValue Value))
				return false;

			int i, c = this.encoding.Length;
			if (Value.encoding.Length != c)
				return false;

			for (i = 0; i < c; i++)
			{
				if (this.encoding[i] != Value.encoding[i])
					return false;
			}

			return true;
		}

		/// <inheritdoc/>
		public override int GetHashCode()
		{
			int Result = 0;

			foreach (byte b in this.encoding)
				Result = (Result << 5) ^ (Result >> 27) ^ b;

			return Result;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			if (!(this.value is null) && !(this.value is byte[]))
				return this.value.ToString();

			StringBuilder sb = new StringBuilder();

			foreach (byte b in this.encoding)
				sb.Append(b.ToString("x2"));

			return sb.ToString();
		}
	}
}
