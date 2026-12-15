using System;
using System.Formats.Asn1;
using System.IO;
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
			return this.GetKey().SignData(Data, this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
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
			return ToEndianness(this.GetKey().SignData(Data, this.HashAlgorithmName,
				RSASignaturePadding.Pkcs1), BigEndian);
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
			return ToEndianness(this.GetKey().SignData(Data, this.HashAlgorithmName,
				RSASignaturePadding.Pkcs1), BigEndian);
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
				return Key.VerifyData(Data, ToEndianness(Signature, BigEndian),
					this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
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
				return Key.VerifyData(Data, ToEndianness(Signature, BigEndian),
					this.HashAlgorithmName, RSASignaturePadding.Pkcs1);
			}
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
