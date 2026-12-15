using System;
using Waher.Security.PKCS.HashAlgorithms;

namespace Waher.Security.PKCS.PseudoRandomFunctions
{
	/// <summary>
	/// Abstract base class for pseudo-random functions using HMAC (RFC 2104) with a hash
	/// algorithm (§B.1, RFC 8018).
	/// </summary>
	public abstract class Hmac : PseudoRandomFunction
	{
		private readonly IHashAlgorithm hashAlgorithm;

		/// <summary>
		/// Abstract base class for pseudo-random functions using HMAC (RFC 2104) with a hash
		/// algorithm (§B.1, RFC 8018).
		/// </summary>
		/// <param name="HashAlgorithm">Hash algorithm used by HMAC.</param>
		public Hmac(IHashAlgorithm HashAlgorithm)
			: base()
		{
			this.hashAlgorithm = HashAlgorithm ?? throw new ArgumentNullException(nameof(HashAlgorithm));
		}

		/// <summary>
		/// Hash algorithm used by HMAC.
		/// </summary>
		public IHashAlgorithm HashAlgorithm => this.hashAlgorithm;

		/// <summary>
		/// Size of the output of the function, in bytes.
		/// </summary>
		public override int OutputSize => this.hashAlgorithm.HashSize;

		/// <summary>
		/// If the function should be supported by the operating system, i.e. if its hash
		/// algorithm is supported by the operating system.
		/// </summary>
		public override bool SupportedByOS => this.hashAlgorithm.SupportedByOS;

		/// <summary>
		/// Computes the function.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <param name="Data">Input data.</param>
		/// <returns>Output of the function, of <see cref="OutputSize"/> bytes.</returns>
		public override byte[] Compute(byte[] Key, byte[] Data)
		{
			return this.hashAlgorithm.ComputeHmac(Key, Data);
		}
	}
}
