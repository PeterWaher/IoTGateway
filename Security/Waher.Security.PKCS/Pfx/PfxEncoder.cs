using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Waher.Content.Asn1;
using Waher.Security.PKCS.Certificates.PKCS_12;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;

namespace Waher.Security.PKCS.Pfx
{
	/// <summary>
	/// Encodes certificates and private keys into PKCS#12 (PFX) files, as defined in RFC 7292.
	/// The file is encoded in memory: Private keys are never written to disk.
	/// </summary>
	/// <remarks>
	/// Certificates are placed in an encrypted SafeContents, and private keys in
	/// pkcs8ShroudedKeyBag bags, each encrypted using the password-based encryption scheme
	/// selected by <see cref="IPfxEncryption"/>. The integrity of the file is protected using
	/// a password-based message authentication code (§5.1, RFC 7292), using the hash
	/// algorithm selected by <see cref="IPfxEncryption"/>. A private key and its certificate
	/// are linked by setting the same local key identifier on both.
	/// </remarks>
	public class PfxEncoder
	{
		/// <summary>
		/// Default number of iterations used when deriving keys from the password (2048).
		/// </summary>
		public const int DefaultIterations = 2048;

		/// <summary>
		/// Size of generated salts used when computing the message authentication code, in
		/// bytes.
		/// </summary>
		public const int MacSaltSize = 20;

		/// <summary>
		/// Purpose ID (§B.3, RFC 7292) used when deriving key material for encryption or
		/// decryption.
		/// </summary>
		public const byte KeyMaterial = 1;

		/// <summary>
		/// Purpose ID (§B.3, RFC 7292) used when deriving initialization vectors for
		/// encryption or decryption.
		/// </summary>
		public const byte InitializationVector = 2;

		/// <summary>
		/// Purpose ID (§B.3, RFC 7292) used when deriving integrity keys for message
		/// authentication codes.
		/// </summary>
		public const byte IntegrityKey = 3;

		internal static readonly byte[] Asn1Null = Construct.EncodeAny(DBNull.Value);
		private static readonly RandomNumberGenerator rnd = RandomNumberGenerator.Create();

		private readonly List<SafeBag> certificateBags = new List<SafeBag>();
		private readonly List<SafeBag> keyBags = new List<SafeBag>();
		private readonly string password;
		private readonly IPfxEncryption encryption;
		private readonly int iterations;

		/// <summary>
		/// Encodes certificates and private keys into PKCS#12 (PFX) files, as defined in
		/// RFC 7292. Contents are protected using <see cref="PfxAes256Sha256"/>.
		/// </summary>
		/// <param name="Password">Password protecting the contents of the file.</param>
		public PfxEncoder(string Password)
			: this(Password, new PfxAes256Sha256())
		{
		}

		/// <summary>
		/// Encodes certificates and private keys into PKCS#12 (PFX) files, as defined in
		/// RFC 7292.
		/// </summary>
		/// <param name="Password">Password protecting the contents of the file.</param>
		/// <param name="Encryption">Algorithms used to protect the contents of the file.</param>
		public PfxEncoder(string Password, IPfxEncryption Encryption)
			: this(Password, Encryption, DefaultIterations)
		{
		}

		/// <summary>
		/// Encodes certificates and private keys into PKCS#12 (PFX) files, as defined in
		/// RFC 7292.
		/// </summary>
		/// <param name="Password">Password protecting the contents of the file.</param>
		/// <param name="Encryption">Algorithms used to protect the contents of the file.</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		public PfxEncoder(string Password, IPfxEncryption Encryption, int Iterations)
		{
			if (Iterations <= 0)
				throw new ArgumentException("Must be positive.", nameof(Iterations));

			this.password = Password ?? throw new ArgumentNullException(nameof(Password));
			this.encryption = Encryption ?? throw new ArgumentNullException(nameof(Encryption));
			this.iterations = Iterations;
		}

		/// <summary>
		/// Algorithms used to protect the contents of the file.
		/// </summary>
		public IPfxEncryption Encryption => this.encryption;

		/// <summary>
		/// Number of iterations used when deriving keys from the password.
		/// </summary>
		public int Iterations => this.iterations;

		/// <summary>
		/// Gets a number of random bytes.
		/// </summary>
		/// <param name="NrBytes">Number of bytes to generate.</param>
		public static byte[] GetRandomBytes(int NrBytes)
		{
			byte[] Result = new byte[NrBytes];

			lock (rnd)
			{
				rnd.GetBytes(Result);
			}

			return Result;
		}

		/// <summary>
		/// Creates the password-based encryption algorithm used to encrypt the contents of
		/// the file.
		/// </summary>
		/// <returns>Password-based encryption algorithm.</returns>
		public IPasswordEncryption CreatePasswordEncryption()
		{
			return this.encryption.CreatePasswordEncryption(this.password, this.iterations);
		}

		/// <summary>
		/// Hash algorithm used to compute the message authentication code of the file.
		/// </summary>
		public IHashAlgorithm MacAlgorithm => this.encryption.MacAlgorithm;

		/// <summary>
		/// Adds a certificate (certBag, §4.2.3 RFC 7292) that is not linked to a private key.
		/// </summary>
		/// <param name="Certificate">Certificate.</param>
		public void AddCertificate(X509Certificate2 Certificate)
		{
			this.AddCertificate(Certificate, null, null);
		}

		/// <summary>
		/// Adds a certificate (certBag, §4.2.3 RFC 7292).
		/// </summary>
		/// <param name="Certificate">Certificate.</param>
		/// <param name="LocalKeyId">Local key identifier, linking the certificate to its
		/// private key, or null if the certificate is not linked to a private key in the
		/// file.</param>
		/// <param name="FriendlyName">Optional friendly name of the certificate.</param>
		public void AddCertificate(X509Certificate2 Certificate, byte[] LocalKeyId, string FriendlyName)
		{
			if (Certificate is null)
				throw new ArgumentNullException(nameof(Certificate));

			this.AddCertificate(Certificate.Export(X509ContentType.Cert), LocalKeyId, FriendlyName);
		}

		/// <summary>
		/// Adds a certificate (certBag, §4.2.3 RFC 7292) that is not linked to a private key.
		/// </summary>
		/// <param name="Certificate">DER-encoded X.509 certificate.</param>
		public void AddCertificate(byte[] Certificate)
		{
			this.AddCertificate(Certificate, null, null);
		}

		/// <summary>
		/// Adds a certificate (certBag, §4.2.3 RFC 7292).
		/// </summary>
		/// <param name="Certificate">DER-encoded X.509 certificate.</param>
		/// <param name="LocalKeyId">Local key identifier, linking the certificate to its
		/// private key, or null if the certificate is not linked to a private key in the
		/// file.</param>
		/// <param name="FriendlyName">Optional friendly name of the certificate.</param>
		public void AddCertificate(byte[] Certificate, byte[] LocalKeyId, string FriendlyName)
		{
			if (Certificate is null)
				throw new ArgumentNullException(nameof(Certificate));

			this.certificateBags.Add(new SafeBag()
			{
				bagId = new ObjectId(_DefinedValues.bagtypes, 3),   // certBag
				bagValue = new CertBag()
				{
					certId = new ObjectId(Certificates.PKCS_9._DefinedValues.certTypes, 1),   // x509Certificate
					certValue = new x509Certificate.TypeValue()
					{
						Value = Certificate
					}
				},
				bagAttributes = GetAttributes(LocalKeyId, FriendlyName)
			});
		}

		/// <summary>
		/// Adds a private key, protected by the password (pkcs8ShroudedKeyBag, §4.2.2 RFC 7292).
		/// </summary>
		/// <param name="PrivateKey">Algorithm containing the private key.</param>
		/// <param name="LocalKeyId">Local key identifier, linking the private key to its
		/// certificate.</param>
		public void AddPrivateKey(SignatureAlgorithms.ISignatureAlgorithm PrivateKey, byte[] LocalKeyId)
		{
			this.AddPrivateKey(PrivateKey, LocalKeyId, null);
		}

		/// <summary>
		/// Adds a private key, protected by the password (pkcs8ShroudedKeyBag, §4.2.2 RFC 7292).
		/// The algorithm encoding the key is selected automatically. (See
		/// <see cref="SignatureAlgorithms.SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out SignatureAlgorithms.ISignatureAlgorithm)"/>.)
		/// </summary>
		/// <param name="PrivateKey">Private key.</param>
		/// <param name="LocalKeyId">Local key identifier, linking the private key to its
		/// certificate.</param>
		/// <exception cref="ArgumentNullException">If <paramref name="PrivateKey"/> is null.</exception>
		/// <exception cref="NotSupportedException">If no algorithm supports the key.</exception>
		/// <exception cref="CryptographicException">If the private key cannot be exported.</exception>
		public void AddPrivateKey(AsymmetricAlgorithm PrivateKey, byte[] LocalKeyId)
		{
			this.AddPrivateKey(PrivateKey, LocalKeyId, null);
		}

		/// <summary>
		/// Adds a private key, protected by the password (pkcs8ShroudedKeyBag, §4.2.2 RFC 7292).
		/// The algorithm encoding the key is selected automatically. (See
		/// <see cref="SignatureAlgorithms.SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out SignatureAlgorithms.ISignatureAlgorithm)"/>.)
		/// </summary>
		/// <param name="PrivateKey">Private key.</param>
		/// <param name="LocalKeyId">Local key identifier, linking the private key to its
		/// certificate.</param>
		/// <param name="FriendlyName">Optional friendly name of the private key.</param>
		/// <exception cref="ArgumentNullException">If <paramref name="PrivateKey"/> is null.</exception>
		/// <exception cref="NotSupportedException">If no algorithm supports the key.</exception>
		/// <exception cref="CryptographicException">If the private key cannot be exported.</exception>
		public void AddPrivateKey(AsymmetricAlgorithm PrivateKey, byte[] LocalKeyId, string FriendlyName)
		{
			this.AddPrivateKey(SignatureAlgorithms.SignatureAlgorithm.CreateFromKey(PrivateKey), LocalKeyId, FriendlyName);
		}

		/// <summary>
		/// Adds a private key, protected by the password (pkcs8ShroudedKeyBag, §4.2.2 RFC 7292).
		/// </summary>
		/// <param name="PrivateKey">Algorithm containing the private key.</param>
		/// <param name="LocalKeyId">Local key identifier, linking the private key to its
		/// certificate.</param>
		/// <param name="FriendlyName">Optional friendly name of the private key.</param>
		public void AddPrivateKey(SignatureAlgorithms.ISignatureAlgorithm PrivateKey, byte[] LocalKeyId, string FriendlyName)
		{
			if (PrivateKey is null)
				throw new ArgumentNullException(nameof(PrivateKey));

			byte[] PrivateKeyInfo = EncodePrivateKeyInfo(PrivateKey);

			try
			{
				IPasswordEncryption Protection = this.CreatePasswordEncryption();
				byte[] Encrypted = Protection.Encrypt(PrivateKeyInfo, out byte[] Parameters);

				this.keyBags.Add(new SafeBag()
				{
					bagId = new ObjectId(_DefinedValues.bagtypes, 2),   // pkcs8ShroudedKeyBag
					bagValue = new Certificates.PKCS_8.EncryptedPrivateKeyInfo()
					{
						encryptionAlgorithm = new Certificates.PKCS5v2_1.AlgorithmIdentifier()
						{
							algorithm = new ObjectId(Protection.AlgorithmOID),
							_rawparameters = Parameters
						},
						encryptedData = Encrypted
					},
					bagAttributes = GetAttributes(LocalKeyId, FriendlyName)
				});
			}
			finally
			{
				Array.Clear(PrivateKeyInfo, 0, PrivateKeyInfo.Length);
			}
		}

		/// <summary>
		/// Encodes a private key as a PrivateKeyInfo (§5, RFC 5208).
		/// </summary>
		/// <param name="PrivateKey">Algorithm containing the private key.</param>
		/// <returns>DER encoding of the PrivateKeyInfo.</returns>
		public static byte[] EncodePrivateKeyInfo(SignatureAlgorithms.ISignatureAlgorithm PrivateKey)
		{
			if (PrivateKey is null)
				throw new ArgumentNullException(nameof(PrivateKey));

			byte[] Key;
			byte[] AlgorithmParameters;

			using (DerEncoder Der = new DerEncoder())
			{
				PrivateKey.ExportPrivateKey(Der);
				Key = Der.ToArray();
			}

			using (DerEncoder Der = new DerEncoder())
			{
				PrivateKey.ExportPkiAlgorithmParameters(Der);
				AlgorithmParameters = Der.ToArray();
			}

			try
			{
				return Encode(new Certificates.PKCS_8.PrivateKeyInfo()
				{
					version = Certificates.PKCS_8.Version.v1,
					privateKeyAlgorithm = new Certificates.PKCS5v2_1.AlgorithmIdentifier()
					{
						algorithm = new ObjectId(PrivateKey.PkiAlgorithmOID),
						_rawparameters = AlgorithmParameters.Length == 0 ? null : AlgorithmParameters
					},
					privateKey = Key
				});
			}
			finally
			{
				Array.Clear(Key, 0, Key.Length);
			}
		}

		private static PKCS12Attribute[] GetAttributes(byte[] LocalKeyId, string FriendlyName)
		{
			List<PKCS12Attribute> Result = null;

			if (!string.IsNullOrEmpty(FriendlyName))
			{
				Result = new List<PKCS12Attribute>()
				{
					new PKCS12Attribute()
					{
						attrId = Certificates.PKCS_9._DefinedValues.pkcs_9_at_friendlyName,
						attrValues = new Certificates.UsefulDefinitions.IATTRIBUTE_Type[]
						{
							new Certificates.PKCS_9.friendlyName.TypeValue()
							{
								Value = FriendlyName
							}
						}
					}
				};
			}

			if (!(LocalKeyId is null))
			{
				if (Result is null)
					Result = new List<PKCS12Attribute>();

				Result.Add(new PKCS12Attribute()
				{
					attrId = Certificates.PKCS_9._DefinedValues.pkcs_9_at_localKeyId,
					attrValues = new Certificates.UsefulDefinitions.IATTRIBUTE_Type[]
					{
						new Certificates.PKCS_9.localKeyId.TypeValue()
						{
							Value = LocalKeyId
						}
					}
				});
			}

			return Result?.ToArray();
		}

		/// <summary>
		/// Encodes the PFX (§4, RFC 7292), containing the certificates and private keys added.
		/// </summary>
		/// <returns>DER-encoded PKCS#12 file.</returns>
		public byte[] Encode()
		{
			List<Certificates.PKCS_7.ContentInfo> AuthenticatedSafe = new List<Certificates.PKCS_7.ContentInfo>();

			if (this.certificateBags.Count > 0)
			{
				IPasswordEncryption Protection = this.CreatePasswordEncryption();
				byte[] SafeContents = Encode(new SafeContentsValue()
				{
					Value = this.certificateBags.ToArray()
				});
				byte[] Encrypted = Protection.Encrypt(SafeContents, out byte[] Parameters);

				AuthenticatedSafe.Add(new Certificates.PKCS_7.ContentInfo()
				{
					contentType = Certificates.PKCS_7._DefinedValues.encryptedData,
					_rawcontent = Encode(new Certificates.PKCS_7.EncryptedData()
					{
						version = 0,
						encryptedContentInfo = new Certificates.PKCS_7.EncryptedContentInfo()
						{
							contentType = Certificates.PKCS_7._DefinedValues.data,
							contentEncryptionAlgorithm = new Certificates.AuthenticationFramework.AlgorithmIdentifier()
							{
								algorithm = new ObjectId(Protection.AlgorithmOID),
								_rawparameters = Parameters
							},
							encryptedContent = Encrypted
						}
					})
				});
			}

			if (this.keyBags.Count > 0)
			{
				// Private keys are already encrypted, in their pkcs8ShroudedKeyBag bags.

				AuthenticatedSafe.Add(new Certificates.PKCS_7.ContentInfo()
				{
					contentType = Certificates.PKCS_7._DefinedValues.data,
					_rawcontent = EncodeOctetString(Encode(new SafeContentsValue()
					{
						Value = this.keyBags.ToArray()
					}))
				});
			}

			AsnWriter Writer = new AsnWriter(AsnEncodingRules.DER);

			using (Writer.PushSequence())   // AuthenticatedSafe ::= SEQUENCE OF ContentInfo
			{
				foreach (Certificates.PKCS_7.ContentInfo Info in AuthenticatedSafe)
					Info.Write(Writer);
			}

			byte[] AuthSafe = Writer.Encode();
			byte[] MacSalt = GetRandomBytes(MacSaltSize);
			IHashAlgorithm MacAlgorithm = this.encryption.MacAlgorithm;

			PFX Pfx = new PFX()
			{
				version = PFX.versionEnum.v3,
				authSafe = new Certificates.PKCS_7.ContentInfo()
				{
					contentType = Certificates.PKCS_7._DefinedValues.data,
					_rawcontent = EncodeOctetString(AuthSafe)
				},
				macData = new MacData()
				{
					mac = new Certificates.PKCS_7.DigestInfo()
					{
						digestAlgorithm = new Certificates.AuthenticationFramework.AlgorithmIdentifier()
						{
							algorithm = new ObjectId(MacAlgorithm.AlgorithmOID),
							_rawparameters = Asn1Null
						},
						digest = ComputeMac(MacAlgorithm, this.password, MacSalt, this.iterations, AuthSafe)
					},
					macSalt = MacSalt,
					iterations = this.iterations
				}
			};

			return Encode(Pfx);
		}

		/// <summary>
		/// Computes the message authentication code of a PKCS#12 file (§5.1, RFC 7292).
		/// </summary>
		/// <param name="HashAlgorithm">Hash algorithm used by the HMAC algorithm, and when
		/// deriving the integrity key.</param>
		/// <param name="Password">Password.</param>
		/// <param name="Salt">Salt used when deriving the integrity key.</param>
		/// <param name="Iterations">Number of iterations used when deriving the integrity
		/// key.</param>
		/// <param name="AuthenticatedSafe">DER encoding of the AuthenticatedSafe, i.e. the
		/// contents of the authSafe of the file.</param>
		/// <returns>Message authentication code.</returns>
		public static byte[] ComputeMac(IHashAlgorithm HashAlgorithm, string Password, byte[] Salt,
			int Iterations, byte[] AuthenticatedSafe)
		{
			if (HashAlgorithm is null)
				throw new ArgumentNullException(nameof(HashAlgorithm));

			byte[] FormattedPassword = FormatPassword(Password);
			byte[] Key = null;

			try
			{
				Key = DeriveKey(HashAlgorithm, FormattedPassword, Salt, Iterations, IntegrityKey,
					HashAlgorithm.HashSize);

				return HashAlgorithm.ComputeHmac(Key, AuthenticatedSafe);
			}
			finally
			{
				Array.Clear(FormattedPassword, 0, FormattedPassword.Length);

				if (!(Key is null))
					Array.Clear(Key, 0, Key.Length);
			}
		}

		/// <summary>
		/// Formats a password as a BMPString with a two-byte zero terminator, as defined in
		/// §B.1, RFC 7292.
		/// </summary>
		/// <param name="Password">Password</param>
		/// <returns>Formatted password</returns>
		public static byte[] FormatPassword(string Password)
		{
			if (Password is null)
				throw new ArgumentNullException(nameof(Password));

			byte[] Bin = Encoding.BigEndianUnicode.GetBytes(Password);
			byte[] Result = new byte[Bin.Length + 2];

			Buffer.BlockCopy(Bin, 0, Result, 0, Bin.Length);
			Array.Clear(Bin, 0, Bin.Length);

			return Result;
		}

		/// <summary>
		/// Derives keys, initialization vectors or integrity keys from a password, using the
		/// key derivation function defined in §B.2, RFC 7292.
		/// </summary>
		/// <param name="HashAlgorithm">Hash algorithm.</param>
		/// <param name="Password">Password, formatted as defined in §B.1, RFC 7292. (See
		/// <see cref="FormatPassword(string)"/>.)</param>
		/// <param name="Salt">Salt.</param>
		/// <param name="Iterations">Iteration count.</param>
		/// <param name="Purpose">Purpose of the derived bytes:
		///
		/// <see cref="KeyMaterial"/> (1): Key material for encryption or decryption.
		///
		/// <see cref="InitializationVector"/> (2): Initialization vector for encryption or
		/// decryption.
		///
		/// <see cref="IntegrityKey"/> (3): Integrity key for message authentication codes.
		/// </param>
		/// <param name="NrBytes">Number of bytes to derive.</param>
		/// <returns>Derived bytes.</returns>
		public static byte[] DeriveKey(IHashAlgorithm HashAlgorithm, byte[] Password, byte[] Salt,
			int Iterations, byte Purpose, int NrBytes)
		{
			if (HashAlgorithm is null)
				throw new ArgumentNullException(nameof(HashAlgorithm));

			if (Password is null)
				throw new ArgumentNullException(nameof(Password));

			if (Salt is null)
				throw new ArgumentNullException(nameof(Salt));

			if (Iterations <= 0)
				throw new ArgumentException("Must be positive.", nameof(Iterations));

			if (NrBytes < 0)
				throw new ArgumentException("Must be non-negative.", nameof(NrBytes));

			int u = HashAlgorithm.HashSize;   // Output size of hash function, in bytes.
			int v = HashAlgorithm.BlockSize;   // Block size of hash function, in bytes.
			byte[] D = new byte[v];
			byte[] S = Extend(Salt, v);
			byte[] P = Extend(Password, v);
			byte[] I = new byte[S.Length + P.Length];
			byte[] DI = new byte[v + I.Length];
			byte[] Result = new byte[NrBytes];
			int Pos = 0;
			int i, j;

			for (i = 0; i < v; i++)
				D[i] = Purpose;

			Buffer.BlockCopy(S, 0, I, 0, S.Length);
			Buffer.BlockCopy(P, 0, I, S.Length, P.Length);
			Buffer.BlockCopy(D, 0, DI, 0, v);

			try
			{
				while (Pos < NrBytes)
				{
					Buffer.BlockCopy(I, 0, DI, v, I.Length);

					byte[] A = HashAlgorithm.ComputeHash(DI);

					for (i = 1; i < Iterations; i++)
						A = HashAlgorithm.ComputeHash(A);

					j = Math.Min(u, NrBytes - Pos);
					Buffer.BlockCopy(A, 0, Result, Pos, j);
					Pos += j;

					if (Pos < NrBytes)
					{
						byte[] B = Extend(A, v);

						for (i = 0; i < I.Length; i += v)
							AddPlusOne(I, i, B);   // I_j = (I_j + B + 1) mod 2^v
					}

					Array.Clear(A, 0, A.Length);
				}
			}
			finally
			{
				Array.Clear(P, 0, P.Length);
				Array.Clear(I, 0, I.Length);
				Array.Clear(DI, 0, DI.Length);
			}

			return Result;
		}

		/// <summary>
		/// Concatenates copies of a binary string, to create a string of length v*ceiling(s/v),
		/// where s is the length of the binary string (§B.2, RFC 7292). If the binary string
		/// is empty, so is the result.
		/// </summary>
		private static byte[] Extend(byte[] Bin, int v)
		{
			int Len = Bin.Length;
			int c = v * ((Len + v - 1) / v);
			byte[] Result = new byte[c];
			int i;

			for (i = 0; i < c; i += Len)
				Buffer.BlockCopy(Bin, 0, Result, i, Math.Min(Len, c - i));

			return Result;
		}

		/// <summary>
		/// Computes Block = (Block + B + 1) mod 2^v, where Block is the v-byte block of Dest
		/// starting at Offset, and v is the length of B.
		/// </summary>
		private static void AddPlusOne(byte[] Dest, int Offset, byte[] B)
		{
			int i = B.Length;
			int Sum = 1;

			while (--i >= 0)
			{
				Sum += Dest[Offset + i] + B[i];
				Dest[Offset + i] = (byte)Sum;
				Sum >>= 8;
			}
		}

		/// <summary>
		/// Encodes an ASN.1 value using the Distinguished Encoding Rules (DER).
		/// </summary>
		/// <param name="Value">Value to encode.</param>
		/// <returns>DER encoding.</returns>
		internal static byte[] Encode(Construct Value)
		{
			AsnWriter Writer = new AsnWriter(AsnEncodingRules.DER);
			Value.Write(Writer);
			return Writer.Encode();
		}

		/// <summary>
		/// Encodes an OCTET STRING using the Distinguished Encoding Rules (DER).
		/// </summary>
		/// <param name="Value">Contents of the OCTET STRING.</param>
		/// <returns>DER encoding.</returns>
		internal static byte[] EncodeOctetString(byte[] Value)
		{
			AsnWriter Writer = new AsnWriter(AsnEncodingRules.DER);
			Writer.WriteOctetString(Value);
			return Writer.Encode();
		}
	}
}
