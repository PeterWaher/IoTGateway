using System;
using System.Formats.Asn1;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using Waher.Security.PKCS;
using Waher.Security.PKCS.Certificates.AlgorithmInformation_2009;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.PQC.SignatureAlgorithms
{
	/// <summary>
	/// Abstract base class for ML-DSA signatures (FIPS 204), as used in Public Key
	/// Infrastructure (PKI), as defined in RFC 9881.
	/// </summary>
	/// <remarks>
	/// The algorithms are found by Object Identifier, among the signature algorithms in the
	/// inventory of types maintained by <see cref="Waher.Runtime.Inventory.Types"/>. (See
	/// <see cref="Primitives.TryFindAlgorithm{T}(Waher.Content.Asn1.ObjectId, out T)"/>.)
	/// They can be used to create certificate requests (<see cref="CertificateRequest"/>),
	/// and their private keys can be stored in PFX containers
	/// (<see cref="PKCS.Pfx.PfxEncoder"/>).
	///
	/// The same Object Identifier identifies the key and the signature algorithm, and
	/// algorithm identifiers have no parameters (RFC 9881, §2). Signatures are pure ML-DSA
	/// signatures, created with an empty context string (RFC 9881, §3). HashML-DSA is not
	/// used (RFC 9881, §8.3).
	///
	/// ML-DSA keys are not represented by <see cref="AsymmetricAlgorithm"/> objects, so the
	/// algorithms are not selected for such keys. (See
	/// <see cref="SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.)
	/// Instances with keys are created using constructors with keys, or using
	/// <see cref="Create(ML_DSA_Keys)"/>, when the algorithm is found by Object Identifier.
	/// </remarks>
	public abstract class MlDsa : SignatureAlgorithm
	{
		private readonly ML_DSA model;
		private ML_DSA_Keys keys;

		/// <summary>
		/// Abstract base class for ML-DSA signatures. A new key pair is generated when it is
		/// first needed. (See <see cref="Keys"/>.)
		/// </summary>
		/// <param name="Model">ML-DSA parameter set.</param>
		public MlDsa(ML_DSA Model)
		{
			this.model = Model ?? throw new ArgumentNullException(nameof(Model));
			this.keys = null;
		}

		/// <summary>
		/// Abstract base class for ML-DSA signatures.
		/// </summary>
		/// <param name="Model">ML-DSA parameter set.</param>
		/// <param name="Keys">Keys. The public key is required. Without a private key, the
		/// algorithm can export the public key, and verify signatures, but cannot sign data,
		/// or export the private key.</param>
		/// <exception cref="ArgumentException">If the sizes of the keys do not match the
		/// parameter set.</exception>
		public MlDsa(ML_DSA Model, ML_DSA_Keys Keys)
		{
			this.model = Model ?? throw new ArgumentNullException(nameof(Model));

			if (Keys is null)
				throw new ArgumentNullException(nameof(Keys));

			if (Keys.PublicKey is null || Keys.PublicKey.Length != Model.PublicKeyLength)
				throw new ArgumentException("Not an " + Model.Name + " public key.", nameof(Keys));

			if (Keys.HasPrivateKey && Keys.PrivateKey.Length != Model.PrivateKeyLength)
				throw new ArgumentException("Not an " + Model.Name + " private key.", nameof(Keys));

			if (!(Keys.Seed is null) && Keys.Seed.Length != 32)
				throw new ArgumentException("Seeds must be 32 bytes long.", nameof(Keys));

			this.keys = Keys;
		}

		/// <summary>
		/// ML-DSA parameter set.
		/// </summary>
		public ML_DSA Model => this.model;

		/// <summary>
		/// Keys used by the algorithm. If the algorithm was created without keys, a new key
		/// pair is generated when first needed. Its seed is kept, so that the private key can
		/// be exported in the seed format recommended by RFC 9881 (§8.1).
		/// </summary>
		public ML_DSA_Keys Keys => LazyInitializer.EnsureInitialized(ref this.keys, () => this.model.KeyGen(true));

		/// <summary>
		/// Encoded public key, as defined in FIPS 204.
		/// </summary>
		public byte[] PublicKey => this.Keys.PublicKey;

		/// <summary>
		/// Object Identity for the PKI algorithm: The Object Identity of the signature
		/// algorithm, which identifies both the key and the signature algorithm (RFC 9881,
		/// §2).
		/// </summary>
		public override string PkiAlgorithmOID => this.HashAlgorithmOID;

		/// <summary>
		/// If the algorithm should be supported by the operating system. ML-DSA is
		/// implemented in managed code, and is supported on all platforms.
		/// </summary>
		public override bool SupportedByOS => true;

		/// <summary>
		/// Creates a new instance of the algorithm, using a key. ML-DSA keys are not
		/// represented by <see cref="AsymmetricAlgorithm"/> objects. Use
		/// <see cref="Create(ML_DSA_Keys)"/> instead.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>Nothing, as an exception is always thrown.</returns>
		/// <exception cref="ArgumentException">Always thrown, as the key cannot be used by
		/// the algorithm.</exception>
		public override ISignatureAlgorithm Create(AsymmetricAlgorithm Key)
		{
			throw new ArgumentException("Key cannot be used with " + this.model.Name + ".", nameof(Key));
		}

		/// <summary>
		/// Creates a new instance of the algorithm, using keys of the parameter set.
		/// </summary>
		/// <param name="Keys">Keys.</param>
		/// <returns>New instance of the algorithm.</returns>
		/// <exception cref="ArgumentException">If the sizes of the keys do not match the
		/// parameter set.</exception>
		public abstract MlDsa Create(ML_DSA_Keys Keys);

		/// <summary>
		/// Exports the parameters of the PKI algorithm. Parameters are absent (RFC 9881, §2).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public override void ExportPkiAlgorithmParameters(DerEncoder Output)
		{
		}

		/// <summary>
		/// Exports the parameters of the signature algorithm. Parameters are absent (RFC
		/// 9881, §2).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public override void ExportHashAlgorithmParameters(DerEncoder Output)
		{
		}

		/// <summary>
		/// Exports the public key: The encoded public key, as defined in FIPS 204, without
		/// further encoding (RFC 9881, §4).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public override void ExportPublicKey(DerEncoder Output)
		{
			Output.Raw(this.Keys.PublicKey);
		}

		/// <summary>
		/// Exports the private key, as defined in RFC 9881 (§6): In the seed format, if the
		/// seed is available, as recommended by RFC 9881 (§8.1), and in the expandedKey
		/// format otherwise.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		/// <exception cref="InvalidOperationException">If the algorithm has no private
		/// key.</exception>
		public override void ExportPrivateKey(DerEncoder Output)
		{
			ML_DSA_Keys Keys = this.Keys;
			PUBLIC_KEY_PrivateKey PrivateKey;

			if (!(Keys.Seed is null))
				PrivateKey = this.CreatePrivateKey(Keys.Seed, null);
			else if (Keys.HasPrivateKey)
				PrivateKey = this.CreatePrivateKey(null, Keys.PrivateKey);
			else
				throw new InvalidOperationException("The algorithm has no private key.");

			AsnWriter Writer = new AsnWriter(AsnEncodingRules.DER);
			PrivateKey.Write(Writer);

			byte[] Encoded = Writer.Encode();

			try
			{
				Output.Raw(Encoded);
			}
			finally
			{
				Array.Clear(Encoded, 0, Encoded.Length);
			}
		}

		/// <summary>
		/// Creates the value of a private key, as defined in RFC 9881 (§6), using the type
		/// generated for private keys of the parameter set, from the ASN.1 module of RFC 9881.
		/// </summary>
		/// <param name="Seed">Seed, for the seed format, or null.</param>
		/// <param name="ExpandedKey">Expanded private key, for the expandedKey format, if
		/// <paramref name="Seed"/> is null.</param>
		/// <returns>Value of the private key.</returns>
		protected abstract PUBLIC_KEY_PrivateKey CreatePrivateKey(byte[] Seed, byte[] ExpandedKey);

		/// <summary>
		/// Signs data using pure ML-DSA, with an empty context string, creating a signature
		/// for Public Key Infrastructure (PKI), as defined in RFC 9881 (§3).
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="InvalidOperationException">If the algorithm has no private
		/// key.</exception>
		public override byte[] SignPki(byte[] Data)
		{
			return this.Sign(Data);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>, using pure ML-DSA, with an empty
		/// context string.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Not used: ML-DSA signatures are byte strings, as defined
		/// in FIPS 204, and have no byte order.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="InvalidOperationException">If the algorithm has no private
		/// key.</exception>
		public override byte[] Sign(byte[] Data, bool BigEndian)
		{
			return this.Sign(Data);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/>, using pure ML-DSA, with an empty
		/// context string. The data is read from the current position of the stream.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Not used: ML-DSA signatures are byte strings, as defined
		/// in FIPS 204, and have no byte order.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="InvalidOperationException">If the algorithm has no private
		/// key.</exception>
		public override byte[] Sign(Stream Data, bool BigEndian)
		{
			return this.Sign(ReadToEnd(Data));
		}

		/// <summary>
		/// Verifies a pure ML-DSA signature of <paramref name="Data"/>, created with an empty
		/// context string.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature,
		/// encoded as defined in FIPS 204. (See <see cref="ExportPublicKey(DerEncoder)"/>.)</param>
		/// <param name="BigEndian">Not used: ML-DSA signatures are byte strings, as defined
		/// in FIPS 204, and have no byte order.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid. Public keys and signatures of the wrong size
		/// are not valid.</returns>
		public override bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
		{
			if (Data is null)
				throw new ArgumentNullException(nameof(Data));

			return this.model.Verify(PublicKey, Data, Signature);
		}

		/// <summary>
		/// Verifies a pure ML-DSA signature of <paramref name="Data"/>, created with an empty
		/// context string. The data is read from the current position of the stream.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature,
		/// encoded as defined in FIPS 204. (See <see cref="ExportPublicKey(DerEncoder)"/>.)</param>
		/// <param name="BigEndian">Not used: ML-DSA signatures are byte strings, as defined
		/// in FIPS 204, and have no byte order.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid. Public keys and signatures of the wrong size
		/// are not valid.</returns>
		public override bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
		{
			return this.Verify(ReadToEnd(Data), PublicKey, BigEndian, Signature);
		}

		private byte[] Sign(byte[] Data)
		{
			if (Data is null)
				throw new ArgumentNullException(nameof(Data));

			ML_DSA_Keys Keys = this.Keys;

			if (!Keys.HasPrivateKey)
				throw new InvalidOperationException("The algorithm has no private key.");

			return this.model.Sign(Keys, Data, out _);
		}

		private static byte[] ReadToEnd(Stream Data)
		{
			if (Data is null)
				throw new ArgumentNullException(nameof(Data));

			using (MemoryStream Rest = new MemoryStream())
			{
				Data.CopyTo(Rest);
				return Rest.ToArray();
			}
		}
	}
}
