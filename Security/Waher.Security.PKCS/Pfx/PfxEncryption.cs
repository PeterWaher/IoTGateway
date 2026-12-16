using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Reflection;
using Waher.Content.Asn1;
using Waher.Events;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;

namespace Waher.Security.PKCS.Pfx
{
	/// <summary>
	/// Abstract base class for algorithms used to protect the contents of PKCS#12 (PFX) files.
	/// </summary>
	public abstract class PfxEncryption : IPfxEncryption
	{
		private readonly IPasswordEncryption passwordEncryption;
		private readonly IHashAlgorithm macAlgorithm;

		/// <summary>
		/// Abstract base class for algorithms used to protect the contents of PKCS#12 (PFX)
		/// files.
		/// </summary>
		/// <param name="PasswordEncryption">Password-based encryption algorithm, encrypting
		/// private keys and certificates. Instances protected by the password of the file are
		/// created using <see cref="IPasswordEncryption.Create(string, int)"/>.</param>
		/// <param name="MacAlgorithm">Hash algorithm used to compute the message
		/// authentication code of the file.</param>
		public PfxEncryption(IPasswordEncryption PasswordEncryption, IHashAlgorithm MacAlgorithm)
		{
			this.passwordEncryption = PasswordEncryption ?? throw new ArgumentNullException(nameof(PasswordEncryption));
			this.macAlgorithm = MacAlgorithm ?? throw new ArgumentNullException(nameof(MacAlgorithm));
		}

		/// <summary>
		/// Object Identity of the password-based encryption algorithm, encrypting private keys
		/// and certificates.
		/// </summary>
		public string AlgorithmOID => this.passwordEncryption.AlgorithmOID;

		/// <summary>
		/// Hash algorithm used to compute the message authentication code of the file.
		/// </summary>
		public IHashAlgorithm MacAlgorithm => this.macAlgorithm;

		/// <summary>
		/// Security strength of the algorithms, in bits, as defined in NIST SP 800-57.
		/// Algorithms with greater security strength are preferred.
		/// </summary>
		public abstract int SecurityStrength
		{
			get;
		}

		/// <summary>
		/// If the operating system should be able to load files protected using the
		/// algorithms. By default, files are supported if the password-based encryption
		/// algorithm and the hash algorithm are supported by the operating system.
		/// </summary>
		public virtual bool SupportedByOS
		{
			get => this.passwordEncryption.SupportedByOS && this.macAlgorithm.SupportedByOS;
		}

		/// <summary>
		/// Creates the password-based encryption algorithm used to encrypt private keys and
		/// certificates.
		/// </summary>
		/// <param name="Password">Password protecting the contents of the file.</param>
		/// <param name="Iterations">Number of iterations used when deriving keys from the
		/// password.</param>
		/// <returns>Password-based encryption algorithm.</returns>
		public IPasswordEncryption CreatePasswordEncryption(string Password, int Iterations)
		{
			return this.passwordEncryption.Create(Password, Iterations);
		}

		/// <summary>
		/// How well the algorithms support an Object Identifier. The algorithms support the
		/// Object Identity of their password-based encryption algorithm, if the operating
		/// system should be able to load files protected using the algorithms. (See
		/// <see cref="SupportedByOS"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the algorithms support the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			if (Oid is null || Oid.Oid != this.AlgorithmOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated ASN.1
		/// encoded data, i.e. the algorithm parameters. Algorithm parameters are not decoded
		/// into objects. Values of identifiable types decoded using
		/// <see cref="Construct.DecodeIdentifiable{T}(ObjectId, byte[], AsnEncodingRules)"/>
		/// keep the parameters in encoded form.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>null, as algorithm parameters are not decoded into objects.</returns>
		public virtual IIdentifiableType CreateInstance(AsnReader Reader)
		{
			return null;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return this.GetType().Name;
		}

		/// <summary>
		/// Gets the available algorithms, in order of preference, i.e. by decreasing security
		/// strength. Algorithms are found among the types implementing
		/// <see cref="IPfxEncryption"/>, in the inventory of types maintained by
		/// <see cref="Types"/>. Algorithms not supported by the operating system are
		/// included. (See <see cref="IPfxEncryption.SupportedByOS"/>.)
		/// </summary>
		/// <returns>Available algorithms. If the inventory of types has not been initialized,
		/// the array is empty.</returns>
		public static IPfxEncryption[] GetAlgorithms()
		{
			List<IPfxEncryption> Result = new List<IPfxEncryption>();

			if (Types.IsInitialized)
			{
				foreach (Type T in Types.GetTypesImplementingInterface(typeof(IPfxEncryption)))
				{
					ConstructorInfo CI = Types.GetDefaultConstructor(T);
					if (CI is null)
						continue;

					try
					{
						Result.Add((IPfxEncryption)CI.Invoke(Types.NoParameters));
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}

				Result.Sort((x, y) =>
				{
					int i = y.SecurityStrength - x.SecurityStrength;
					if (i != 0)
						return i;

					return string.CompareOrdinal(x.GetType().FullName, y.GetType().FullName);
				});
			}

			return Result.ToArray();
		}
	}
}
