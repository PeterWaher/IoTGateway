using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.SHA3.SignatureAlgorithms
{
	/// <summary>
	/// Abstract base class for RSA signatures using SHA-3 hash functions and PKCS #1 v1.5
	/// padding (RFC 9688).
	/// </summary>
	/// <remarks>
	/// If the operating system supports the hash function (see <see cref="SupportedByOS"/>),
	/// signatures are created and verified by the operating system. Otherwise, hash values
	/// are computed using the SHA-3 implementation of this library, and signatures are
	/// created and verified in managed code, which requires the private key to be exportable
	/// when signing. Algorithms not supported by the operating system are not found by Object
	/// Identifier, or selected for keys, but can be used explicitly.
	/// </remarks>
	public abstract class RsaSha3 : Rsa
	{
		private static readonly Dictionary<string, bool> supportedHashFunctions = new Dictionary<string, bool>();

		/// <summary>
		/// Abstract base class for RSA signatures using SHA-3 hash functions. The algorithm has
		/// no key: Instances with keys are created using <see cref="Rsa.Create(RSA)"/>, when the
		/// algorithm is found by Object Identifier.
		/// </summary>
		public RsaSha3()
			: base()
		{
		}

		/// <summary>
		/// Abstract base class for RSA signatures using SHA-3 hash functions.
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		public RsaSha3(RSA RSA)
			: base(RSA)
		{
		}

		/// <summary>
		/// If the algorithm should be supported by the operating system, i.e. if the operating
		/// system supports RSA, and the SHA-3 hash function used.
		/// </summary>
		public override bool SupportedByOS => IsSupportedByOS(this.HashAlgorithmName) && base.SupportedByOS;

		/// <summary>
		/// Creates an instance of the SHA-3 hash function used by the algorithm.
		/// </summary>
		/// <returns>Hash function.</returns>
		protected abstract Keccak1600 CreateHashFunction();

		/// <summary>
		/// Signs data using PKCS #1 v1.5 padding.
		/// </summary>
		/// <param name="Key">RSA key.</param>
		/// <param name="Data">Payload to sign.</param>
		/// <returns>Signature, in big-endian format.</returns>
		protected override byte[] SignData(RSA Key, byte[] Data)
		{
			if (this.SupportedByOS)
				return base.SignData(Key, Data);

			Keccak1600 HashFunction = this.CreateHashFunction();
			return SignHash(Key, HashFunction.AlgorithmOID, HashFunction.ComputeVariable(Data));
		}

		/// <summary>
		/// Signs data using PKCS #1 v1.5 padding. The data is read from the current position
		/// of the stream.
		/// </summary>
		/// <param name="Key">RSA key.</param>
		/// <param name="Data">Payload to sign.</param>
		/// <returns>Signature, in big-endian format.</returns>
		protected override byte[] SignData(RSA Key, Stream Data)
		{
			if (this.SupportedByOS)
				return base.SignData(Key, Data);

			Keccak1600 HashFunction = this.CreateHashFunction();
			return SignHash(Key, HashFunction.AlgorithmOID, ComputeHash(HashFunction, Data));
		}

		/// <summary>
		/// Verifies a signature made using PKCS #1 v1.5 padding.
		/// </summary>
		/// <param name="Key">RSA public key.</param>
		/// <param name="Data">Signed payload.</param>
		/// <param name="Signature">Signature, in big-endian format.</param>
		/// <returns>If the signature is valid.</returns>
		protected override bool VerifyData(RSA Key, byte[] Data, byte[] Signature)
		{
			if (this.SupportedByOS)
				return base.VerifyData(Key, Data, Signature);

			Keccak1600 HashFunction = this.CreateHashFunction();
			return VerifyHash(Key, HashFunction.AlgorithmOID, HashFunction.ComputeVariable(Data), Signature);
		}

		/// <summary>
		/// Verifies a signature made using PKCS #1 v1.5 padding. The data is read from the
		/// current position of the stream.
		/// </summary>
		/// <param name="Key">RSA public key.</param>
		/// <param name="Data">Signed payload.</param>
		/// <param name="Signature">Signature, in big-endian format.</param>
		/// <returns>If the signature is valid.</returns>
		protected override bool VerifyData(RSA Key, Stream Data, byte[] Signature)
		{
			if (this.SupportedByOS)
				return base.VerifyData(Key, Data, Signature);

			Keccak1600 HashFunction = this.CreateHashFunction();
			return VerifyHash(Key, HashFunction.AlgorithmOID, ComputeHash(HashFunction, Data), Signature);
		}

		/// <summary>
		/// Computes the hash value of the data from the current position of a stream, as is
		/// done by the operating system.
		/// </summary>
		/// <param name="HashFunction">Hash function.</param>
		/// <param name="Data">Stream of data.</param>
		/// <returns>Hash value.</returns>
		private static byte[] ComputeHash(Keccak1600 HashFunction, Stream Data)
		{
			if (Data.CanSeek && Data.Position == 0)
				return HashFunction.ComputeVariable(Data);   // Hashes the entire stream.

			using (MemoryStream Rest = new MemoryStream())
			{
				Data.CopyTo(Rest);
				return HashFunction.ComputeVariable(Rest.ToArray());
			}
		}

		/// <summary>
		/// Checks if the operating system supports a hash function. The result is cached.
		/// </summary>
		/// <param name="HashAlgorithmName">Name of hash function.</param>
		/// <returns>If the hash function is supported by the operating system.</returns>
		private static bool IsSupportedByOS(HashAlgorithmName HashAlgorithmName)
		{
			string Name = HashAlgorithmName.Name;

			lock (supportedHashFunctions)
			{
				if (!supportedHashFunctions.TryGetValue(Name, out bool Supported))
				{
					try
					{
						using (IncrementalHash Hash = IncrementalHash.CreateHash(HashAlgorithmName))
						{
							Supported = true;
						}
					}
					catch (Exception ex) when (ex is CryptographicException || ex is PlatformNotSupportedException)
					{
						Supported = false;
					}

					supportedHashFunctions[Name] = Supported;
				}

				return Supported;
			}
		}
	}
}
