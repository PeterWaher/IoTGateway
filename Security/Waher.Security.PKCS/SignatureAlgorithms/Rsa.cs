using System;
using System.Formats.Asn1;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;

namespace Waher.Security.PKCS.SignatureAlgorithms
{
	/// <summary>
	/// Base class for RSA algorithms
	/// </summary>
	public abstract class Rsa : SignatureAlgorithm
	{
		private readonly RSA rsa;

		/// <summary>
		/// Base class for RSA algorithms. The algorithm has no key: Instances with keys are
		/// created using <see cref="Create(RSA)"/>, when the algorithm is found by Object
		/// Identifier.
		/// </summary>
		public Rsa()
		{
			this.rsa = null;
		}

		/// <summary>
		/// Base class for RSA algorithms
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		public Rsa(RSA RSA)
		{
			this.rsa = RSA ?? throw new ArgumentNullException(nameof(RSA));
		}

		/// <summary>
		/// Object Identity for the PKI algorithm.
		/// </summary>
		public override string PkiAlgorithmOID => "1.2.840.113549.1.1.1";

		/// <summary>
		/// Name of hash algorithm to use for signatues.
		/// </summary>
		public abstract HashAlgorithmName HashAlgorithmName
		{
			get;
		}

		/// <summary>
		/// If the algorithm should be supported by the operating system. RSA is supported, if
		/// it is available on the platform.
		/// </summary>
		public override bool SupportedByOS
		{
			get
			{
				try
				{
					using (RSA Algorithm = RSA.Create())
					{
						return true;
					}
				}
				catch (PlatformNotSupportedException)
				{
					return false;
				}
			}
		}

		/// <summary>
		/// Creates a new instance of the algorithm, using a key.
		/// </summary>
		/// <param name="Key">RSA key.</param>
		/// <returns>New instance of the algorithm.</returns>
		/// <exception cref="ArgumentException">If the key is not an RSA key.</exception>
		public override ISignatureAlgorithm Create(AsymmetricAlgorithm Key)
		{
			if (Key is RSA RSA)
				return this.Create(RSA);
			else
				throw new ArgumentException("Not an RSA key.", nameof(Key));
		}

		/// <summary>
		/// Creates a new instance of the algorithm, using an RSA key.
		/// </summary>
		/// <param name="RSA">RSA cryptogaphic service provider.</param>
		/// <returns>New instance of the algorithm.</returns>
		public abstract Rsa Create(RSA RSA);

		/// <summary>
		/// Exports the public key, as an RSAPublicKey (RFC 8017, §A.1.1).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public override void ExportPublicKey(DerEncoder Output)
		{
			RSAParameters Parameters = this.GetKey().ExportParameters(false);

			Output.StartSEQUENCE();
			Output.INTEGER(Parameters.Modulus, false);
			Output.INTEGER(Parameters.Exponent, false);
			Output.EndSEQUENCE();
		}

		/// <summary>
		/// Exports the private key, as an RSAPrivateKey (RFC 8017, §A.1.2).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public override void ExportPrivateKey(DerEncoder Output)
		{
			RSAParameters Parameters = this.GetKey().ExportParameters(true);

			Output.StartSEQUENCE();
			Output.INTEGER(0);	// Version
			Output.INTEGER(Parameters.Modulus, false);
			Output.INTEGER(Parameters.Exponent, false);
			Output.INTEGER(Parameters.D, false);
			Output.INTEGER(Parameters.P, false);
			Output.INTEGER(Parameters.Q, false);
			Output.INTEGER(Parameters.DP, false);
			Output.INTEGER(Parameters.DQ, false);
			Output.INTEGER(Parameters.InverseQ, false);
			Output.EndSEQUENCE();
		}

		/// <summary>
		/// Signs data, creating a signature for Public Key Infrastructure (PKI), using
		/// PKCS #1 v1.5 padding.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		public override byte[] SignPki(byte[] Data)
		{
			return this.SignData(this.GetKey(), Data);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>, using PKCS #1 v1.5 padding.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format,
		/// as defined by PKCS #1 (true), or with the order of the bytes reversed
		/// (false).</param>
		/// <returns>Signature.</returns>
		public override byte[] Sign(byte[] Data, bool BigEndian)
		{
			return ToEndianness(this.SignData(this.GetKey(), Data), BigEndian);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>, using PKCS #1 v1.5 padding. The
		/// data is read from the current position of the stream.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format,
		/// as defined by PKCS #1 (true), or with the order of the bytes reversed
		/// (false).</param>
		/// <returns>Signature.</returns>
		public override byte[] Sign(Stream Data, bool BigEndian)
		{
			return ToEndianness(this.SignData(this.GetKey(), Data), BigEndian);
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/>, made using PKCS #1 v1.5 padding.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature,
		/// encoded as an RSAPublicKey (see <see cref="ExportPublicKey(DerEncoder)"/>).</param>
		/// <param name="BigEndian">Indicates if the signature is in big-endian format, as
		/// defined by PKCS #1 (true), or with the order of the bytes reversed (false).</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		/// <exception cref="ArgumentException">If the public key is not an encoded
		/// RSAPublicKey.</exception>
		public override bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
		{
			using (RSA Key = ImportPublicKey(PublicKey))
			{
				return this.VerifyData(Key, Data, ToEndianness(Signature, BigEndian));
			}
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/>, made using PKCS #1 v1.5 padding.
		/// The data is read from the current position of the stream.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature,
		/// encoded as an RSAPublicKey (see <see cref="ExportPublicKey(DerEncoder)"/>).</param>
		/// <param name="BigEndian">Indicates if the signature is in big-endian format, as
		/// defined by PKCS #1 (true), or with the order of the bytes reversed (false).</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		/// <exception cref="ArgumentException">If the public key is not an encoded
		/// RSAPublicKey.</exception>
		public override bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
		{
			using (RSA Key = ImportPublicKey(PublicKey))
			{
				return this.VerifyData(Key, Data, ToEndianness(Signature, BigEndian));
			}
		}

		/// <summary>
		/// Signs data using PKCS #1 v1.5 padding. By default, the hash value and the
		/// signature are computed by the operating system, using the hash function named by
		/// <see cref="HashAlgorithmName"/>.
		/// </summary>
		/// <param name="Key">RSA key.</param>
		/// <param name="Data">Payload to sign.</param>
		/// <returns>Signature, in big-endian format.</returns>
		protected virtual byte[] SignData(RSA Key, byte[] Data)
		{
			return Key.SignData(Data, this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
		}

		/// <summary>
		/// Signs data using PKCS #1 v1.5 padding. The data is read from the current position
		/// of the stream. By default, the hash value and the signature are computed by the
		/// operating system, using the hash function named by <see cref="HashAlgorithmName"/>.
		/// </summary>
		/// <param name="Key">RSA key.</param>
		/// <param name="Data">Payload to sign.</param>
		/// <returns>Signature, in big-endian format.</returns>
		protected virtual byte[] SignData(RSA Key, Stream Data)
		{
			return Key.SignData(Data, this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
		}

		/// <summary>
		/// Verifies a signature made using PKCS #1 v1.5 padding. By default, the hash value is
		/// computed, and the signature verified, by the operating system, using the hash
		/// function named by <see cref="HashAlgorithmName"/>.
		/// </summary>
		/// <param name="Key">RSA public key.</param>
		/// <param name="Data">Signed payload.</param>
		/// <param name="Signature">Signature, in big-endian format.</param>
		/// <returns>If the signature is valid.</returns>
		protected virtual bool VerifyData(RSA Key, byte[] Data, byte[] Signature)
		{
			return Key.VerifyData(Data, Signature, this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
		}

		/// <summary>
		/// Verifies a signature made using PKCS #1 v1.5 padding. The data is read from the
		/// current position of the stream. By default, the hash value is computed, and the
		/// signature verified, by the operating system, using the hash function named by
		/// <see cref="HashAlgorithmName"/>.
		/// </summary>
		/// <param name="Key">RSA public key.</param>
		/// <param name="Data">Signed payload.</param>
		/// <param name="Signature">Signature, in big-endian format.</param>
		/// <returns>If the signature is valid.</returns>
		protected virtual bool VerifyData(RSA Key, Stream Data, byte[] Signature)
		{
			return Key.VerifyData(Data, Signature, this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
		}

		/// <summary>
		/// Signs a hash value using PKCS #1 v1.5 padding (RFC 8017, §8.2.1), in managed code,
		/// for algorithms using hash functions not supported by the operating system. The
		/// private key operation is blinded, to protect the key against timing attacks.
		/// </summary>
		/// <param name="Key">RSA key, whose private key can be exported.</param>
		/// <param name="HashAlgorithmOID">Object Identity of the hash function, as encoded in
		/// the DigestInfo value signed.</param>
		/// <param name="Hash">Hash value of the payload.</param>
		/// <returns>Signature, in big-endian format.</returns>
		/// <exception cref="CryptographicException">If the private key cannot be exported, or
		/// if the key is too short.</exception>
		protected static byte[] SignHash(RSA Key, string HashAlgorithmOID, byte[] Hash)
		{
			RSAParameters Parameters = Key.ExportParameters(true);
			byte[] Modulus = ToUnsigned(Parameters.Modulus);
			int k = Modulus.Length;
			byte[] EM = EncodeMessage(HashAlgorithmOID, Hash, k)
				?? throw new CryptographicException("RSA key too short.");

			BigInteger n = ToBigInteger(Modulus);
			BigInteger p = ToBigInteger(Parameters.P);
			BigInteger q = ToBigInteger(Parameters.Q);
			BigInteger r;

			// Blinding: The private key operation is performed on m·r^e, where r is random.

			using (RandomNumberGenerator Rnd = RandomNumberGenerator.Create())
			{
				byte[] Bin = new byte[k];

				do
				{
					Rnd.GetBytes(Bin);
					r = ToBigInteger(Bin) % n;
				}
				while (r <= BigInteger.One || !BigInteger.GreatestCommonDivisor(r, n).IsOne);
			}

			BigInteger c = ToBigInteger(EM) * BigInteger.ModPow(r, ToBigInteger(Parameters.Exponent), n) % n;

			// RSASP1, using the Chinese Remainder Theorem (RFC 8017, §5.2.1).

			BigInteger s1 = BigInteger.ModPow(c % p, ToBigInteger(Parameters.DP), p);
			BigInteger s2 = BigInteger.ModPow(c % q, ToBigInteger(Parameters.DQ), q);
			BigInteger h = ToBigInteger(Parameters.InverseQ) * (s1 - s2) % p;

			if (h.Sign < 0)
				h += p;

			return ToBytes((s2 + q * h) * Invert(r, n) % n, k);
		}

		/// <summary>
		/// Verifies a signature of a hash value, made using PKCS #1 v1.5 padding (RFC 8017,
		/// §8.2.2), in managed code, for algorithms using hash functions not supported by the
		/// operating system.
		/// </summary>
		/// <param name="Key">RSA public key.</param>
		/// <param name="HashAlgorithmOID">Object Identity of the hash function, as encoded in
		/// the DigestInfo value signed.</param>
		/// <param name="Hash">Hash value of the payload.</param>
		/// <param name="Signature">Signature, in big-endian format.</param>
		/// <returns>If the signature is valid.</returns>
		protected static bool VerifyHash(RSA Key, string HashAlgorithmOID, byte[] Hash, byte[] Signature)
		{
			RSAParameters Parameters = Key.ExportParameters(false);
			byte[] Modulus = ToUnsigned(Parameters.Modulus);
			int k = Modulus.Length;

			if (Signature is null || Signature.Length != k)
				return false;

			BigInteger n = ToBigInteger(Modulus);
			BigInteger s = ToBigInteger(Signature);

			if (s >= n)
				return false;

			// RSAVP1 (RFC 8017, §5.2.2)

			byte[] EM = ToBytes(BigInteger.ModPow(s, ToBigInteger(Parameters.Exponent), n), k);
			byte[] Expected = EncodeMessage(HashAlgorithmOID, Hash, k);

			if (Expected is null)
				return false;

			int i;

			for (i = 0; i < k; i++)
			{
				if (EM[i] != Expected[i])
					return false;
			}

			return true;
		}

		/// <summary>
		/// Encodes a hash value using EMSA-PKCS1-v1_5 (RFC 8017, §9.2).
		/// </summary>
		/// <param name="HashAlgorithmOID">Object Identity of the hash function.</param>
		/// <param name="Hash">Hash value.</param>
		/// <param name="k">Length of the encoded message, in bytes.</param>
		/// <returns>Encoded message, or null if the encoded message would be too short.</returns>
		private static byte[] EncodeMessage(string HashAlgorithmOID, byte[] Hash, int k)
		{
			byte[] T;

			using (DerEncoder Output = new DerEncoder())
			{
				Output.StartSEQUENCE();     // DigestInfo
				Output.StartSEQUENCE();     // DigestAlgorithmIdentifier
				Output.OBJECT_IDENTIFIER(HashAlgorithmOID);
				Output.NULL();
				Output.EndSEQUENCE();
				Output.OCTET_STRING(Hash);
				Output.EndSEQUENCE();

				T = Output.ToArray();
			}

			int c = T.Length;
			if (k < c + 11)
				return null;

			byte[] EM = new byte[k];    // 0x00 || 0x01 || PS || 0x00 || T
			int i;

			EM[1] = 0x01;

			for (i = k - c - 2; i >= 2; i--)
				EM[i] = 0xff;

			Buffer.BlockCopy(T, 0, EM, k - c, c);

			return EM;
		}

		private static BigInteger ToBigInteger(byte[] BigEndian)
		{
			int c = BigEndian.Length;
			byte[] LittleEndian = new byte[c + 1];  // Last byte zero: Positive number.
			int i;

			for (i = 0; i < c; i++)
				LittleEndian[i] = BigEndian[c - i - 1];

			return new BigInteger(LittleEndian);
		}

		private static byte[] ToBytes(BigInteger Value, int Length)
		{
			byte[] LittleEndian = Value.ToByteArray();
			byte[] Result = new byte[Length];
			int i, c = Math.Min(LittleEndian.Length, Length);

			for (i = 0; i < c; i++)
				Result[Length - i - 1] = LittleEndian[i];

			return Result;
		}

		private static BigInteger Invert(BigInteger x, BigInteger n)
		{
			// Extended Euclidean algorithm.

			BigInteger t = BigInteger.Zero;
			BigInteger t2 = BigInteger.One;
			BigInteger r = n;
			BigInteger r2 = x;

			while (!r2.IsZero)
			{
				BigInteger Quotient = BigInteger.Divide(r, r2);
				BigInteger Temp = t - Quotient * t2;

				t = t2;
				t2 = Temp;

				Temp = r - Quotient * r2;
				r = r2;
				r2 = Temp;
			}

			if (t.Sign < 0)
				t += n;

			return t;
		}

		private static byte[] ToEndianness(byte[] Signature, bool BigEndian)
		{
			if (BigEndian)
				return Signature;

			byte[] Result = (byte[])Signature.Clone();
			Array.Reverse(Result);

			return Result;
		}

		private static RSA ImportPublicKey(byte[] PublicKey)
		{
			if (PublicKey is null)
				throw new ArgumentNullException(nameof(PublicKey));

			RSAParameters Parameters;

			try
			{
				AsnReader Reader = new AsnReader(PublicKey, AsnEncodingRules.DER);
				AsnReader RsaPublicKey = Reader.ReadSequence();

				Parameters = new RSAParameters()
				{
					Modulus = ToUnsigned(RsaPublicKey.ReadIntegerBytes().ToArray()),
					Exponent = ToUnsigned(RsaPublicKey.ReadIntegerBytes().ToArray())
				};

				RsaPublicKey.ThrowIfNotEmpty();
				Reader.ThrowIfNotEmpty();
			}
			catch (AsnContentException ex)
			{
				throw new ArgumentException("Not an encoded RSA public key.", nameof(PublicKey), ex);
			}

			RSA Result = RSA.Create();

			try
			{
				Result.ImportParameters(Parameters);
			}
			catch (Exception)
			{
				Result.Dispose();
				throw;
			}

			return Result;
		}

		private static byte[] ToUnsigned(byte[] Integer)
		{
			int i = 0;
			int c = Integer.Length;

			while (i < c - 1 && Integer[i] == 0)
				i++;

			if (i == 0)
				return Integer;

			byte[] Result = new byte[c - i];
			Buffer.BlockCopy(Integer, i, Result, 0, c - i);

			return Result;
		}

		private RSA GetKey()
		{
			return this.rsa ?? throw new InvalidOperationException("The algorithm has no key.");
		}
	}
}
