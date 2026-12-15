using System;
using System.Formats.Asn1;
using System.Numerics;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS.Passwords
{
	/// <summary>
	/// Abstract base class for password-based encryption algorithms
	/// </summary>
	public abstract class PasswordEncryption : IPasswordEncryption
	{
		private readonly string password;
		private readonly int iterations;

		/// <summary>
		/// Abstract base class for password-based encryption algorithms
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		public PasswordEncryption(string Password, int Iterations)
		{
			if (Iterations <= 0)
				throw new ArgumentException("Must be positive.", nameof(Iterations));

			this.password = Password ?? throw new ArgumentNullException(nameof(Password));
			this.iterations = Iterations;
		}

		/// <summary>
		/// Password.
		/// </summary>
		protected string Password => this.password;

		/// <summary>
		/// Number of iterations used when deriving keys from the password.
		/// </summary>
		public int Iterations => this.iterations;

		/// <summary>
		/// Object Identity for the algorithm.
		/// </summary>
		public abstract string AlgorithmOID
		{
			get;
		}

		/// <summary>
		/// If the algorithm should be supported by the operating system, for instance, when
		/// PKCS#12 (PFX) files protected using the algorithm are loaded using
		/// <see cref="System.Security.Cryptography.X509Certificates.X509Certificate2"/>.
		/// </summary>
		public abstract bool SupportedByOS
		{
			get;
		}

		/// <summary>
		/// Creates a new instance of the algorithm.
		/// </summary>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		/// <returns>New instance of the algorithm.</returns>
		public abstract IPasswordEncryption Create(string Password, int Iterations);

		/// <summary>
		/// Encrypts data. A new random salt (and initialization vector, if used by the
		/// algorithm) is generated for each call.
		/// </summary>
		/// <param name="PlainText">Data to encrypt.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, to be used in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Encrypted data.</returns>
		public abstract byte[] Encrypt(byte[] PlainText, out byte[] Parameters);

		/// <summary>
		/// Decrypts data.
		/// </summary>
		/// <param name="CipherText">Encrypted data.</param>
		/// <param name="Parameters">DER encoding of the algorithm parameters, as available in
		/// the AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <returns>Decrypted data.</returns>
		/// <exception cref="System.Security.Cryptography.CryptographicException">If data could
		/// not be decrypted, for instance, if the password is incorrect.</exception>
		public abstract byte[] Decrypt(byte[] CipherText, byte[] Parameters);

		/// <summary>
		/// How well the algorithm supports an Object Identifier. The algorithm supports its
		/// own Object Identity, if the algorithm is supported by the operating system. (See
		/// <see cref="SupportedByOS"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the algorithm supports the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			if (Oid is null || Oid.Oid != this.AlgorithmOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated ASN.1
		/// encoded data, i.e. the algorithm parameters. Algorithm parameters are processed
		/// when data is encrypted or decrypted, and are not decoded into objects. Values of
		/// identifiable types decoded using
		/// <see cref="Construct.DecodeIdentifiable{T}(ObjectId, byte[], AsnEncodingRules)"/>
		/// keep the parameters in encoded form.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>null, as algorithm parameters are not decoded into objects.</returns>
		public virtual IIdentifiableType CreateInstance(AsnReader Reader)
		{
			return null;
		}

		/// <summary>
		/// Creates an object implementing the password-based encryption algorithm identified by
		/// an Object Identity, for instance, to decrypt data encrypted by other applications.
		/// The algorithm best supporting the Object Identity is selected, among the types
		/// implementing <see cref="IPasswordEncryption"/>, in the inventory of types maintained
		/// by <see cref="Types"/>. Algorithms not supported by the operating system are not
		/// selected. (See <see cref="IPasswordEncryption.SupportedByOS"/>.)
		/// </summary>
		/// <param name="AlgorithmOID">Object Identity of the algorithm, as given in the
		/// AlgorithmIdentifier identifying the encryption algorithm.</param>
		/// <param name="Password">Password</param>
		/// <param name="Iterations">Number of iterations used when encrypting data. Data is
		/// decrypted using the iteration count given in the algorithm parameters.</param>
		/// <param name="Encryption">Password-based encryption algorithm, if found.</param>
		/// <returns>If an algorithm was found. No algorithm is found if the inventory of types
		/// has not been initialized.</returns>
		/// <remarks>
		/// PBES2 (id-PBES2) is implemented by <see cref="Pbes2Aes256Cbc"/>, which decrypts data
		/// using the encryption scheme and pseudo-random function given in the algorithm
		/// parameters. (See <see cref="Pbes2"/>.)
		/// </remarks>
		public static bool TryCreate(ObjectId AlgorithmOID, string Password, int Iterations,
			out IPasswordEncryption Encryption)
		{
			IPasswordEncryption Algorithm;

			if (AlgorithmOID is null || !Types.IsInitialized)
				Algorithm = null;
			else
				Algorithm = Types.FindBest<IPasswordEncryption, ObjectId>(AlgorithmOID);

			if (Algorithm is null)
			{
				Encryption = null;
				return false;
			}

			Encryption = Algorithm.Create(Password, Iterations);
			return true;
		}

		/// <summary>
		/// Gets an iteration count from encoded algorithm parameters.
		/// </summary>
		/// <param name="Iterations">Encoded iteration count.</param>
		/// <returns>Iteration count.</returns>
		/// <exception cref="ArgumentException">If the iteration count is not supported.</exception>
		protected static int GetIterations(BigInteger Iterations)
		{
			if (Iterations <= 0 || Iterations > int.MaxValue)
				throw new ArgumentException("Unsupported iteration count.", nameof(Iterations));

			return (int)Iterations;
		}
	}
}
