using System;
using System.Formats.Asn1;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;
using System.Xml;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS;
using Waher.Security.PKCS.Pfx;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.EllipticCurves
{
	/// <summary>
	/// Abstract base class for elliptic curves.
	/// </summary>
	/// <remarks>
	/// Curves with an Object Identity (see <see cref="CurveOID"/>) are found by Object
	/// Identifier, and by key, among the signature algorithms in the inventory of types
	/// maintained by <see cref="Types"/>. (See
	/// <see cref="Primitives.TryFindAlgorithm{T}(ObjectId, out T)"/> and
	/// <see cref="SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.)
	/// They can then be used to create certificate requests
	/// (<see cref="PKCS.CertificateRequest"/>), and their private keys can be stored in PFX
	/// containers (<see cref="PfxEncoder"/>).
	/// </remarks>
	public abstract class EllipticCurve : ISignatureAlgorithm
	{
		/// <summary>
		/// http://waher.se/Schema/EllipticCurves.xsd
		/// </summary>
		public const string Namespace = "http://waher.se/Schema/EllipticCurves.xsd";

		/// <summary>
		/// 2
		/// </summary>
		public static readonly BigInteger Two = new BigInteger(2);

		/// <summary>
		/// "EllipticCurve"
		/// </summary>
		public const string ElementName = "EllipticCurve";

		/// <summary>
		/// Random number generator
		/// </summary>
		protected static readonly RandomNumberGenerator rnd = RandomNumberGenerator.Create();

		/// <summary>
		/// Base point
		/// </summary>
		protected readonly PointOnCurve g;

		/// <summary>
		/// Order
		/// </summary>
		protected readonly BigInteger n;

		/// <summary>
		/// cofactor
		/// </summary>
		protected readonly int cofactor;

		/// <summary>
		/// Number of bits used for the order of the curve.
		/// </summary>
		protected readonly int orderBits;

		/// <summary>
		/// Number of bytes used for the order of the curve.
		/// </summary>
		protected readonly int orderBytes;

		/// <summary>
		/// Number of bytes used for big integers in the curve. 
		/// </summary>
		protected readonly int bigIntegerBytes;

		/// <summary>
		/// Mask for most significant byte of scalars.
		/// </summary>
		protected readonly byte msbOrderMask;

		private byte[] secret;
		private byte[] privateKey;
		private byte[] publicKey;
		private byte[] publicKeyBigEndian;
		private byte[] additionalInfo;
		private PointOnCurve publicKeyPoint;

		/// <summary>
		/// Abstract base class for elliptic curves.
		/// </summary>
		/// <param name="BasePoint">Base-point.</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		public EllipticCurve(PointOnCurve BasePoint, BigInteger Order, int Cofactor)
			: this(BasePoint, Order, Cofactor, null)
		{
		}

		/// <summary>
		/// Abstract base class for elliptic curves.
		/// </summary>
		/// <param name="BasePoint">Base-point.</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		/// <param name="Secret">Secret.</param>
		public EllipticCurve(PointOnCurve BasePoint, BigInteger Order, int Cofactor,
			byte[] Secret)
		{
			this.g = BasePoint;
			this.n = Order;
			this.cofactor = Cofactor;
			this.secret = Secret;
			this.privateKey = null;
			this.publicKey = null;
			this.publicKeyBigEndian = null;
			this.additionalInfo = null;

			this.orderBits = ModulusP.CalcBits(this.n);
			this.orderBytes = this.bigIntegerBytes = (this.orderBits + 7) >> 3;
			this.msbOrderMask = 0xff;

			int MaskBits = (8 - this.orderBits) & 7;
			if (MaskBits == 0)
			{
				this.bigIntegerBytes++;
				this.msbOrderMask = 0;
			}
			else
				this.msbOrderMask >>= MaskBits;
		}

		/// <summary>
		/// Method initiazing the elliptic curve properties.
		/// </summary>
		protected virtual void Init()
		{
			if (this.secret is null)
				this.secret = this.GenerateSecret();

			this.SetPrivateKey(this.secret);
		}

		/// <summary>
		/// Private key
		/// </summary>
		protected byte[] PrivateKey
		{
			get
			{
				if (this.privateKey is null)
					this.Init();

				return this.privateKey;
			}
		}

		/// <summary>
		/// Encoded public key
		/// </summary>
		public virtual byte[] PublicKey
		{
			get
			{
				if (this.publicKey is null)
					this.Init();

				return this.publicKey;
			}
		}

		/// <summary>
		/// Returns a big-endian representation of the public key.
		/// </summary>
		public virtual byte[] PublicKeyBigEndian
		{
			get
			{
				if (this.publicKeyBigEndian is null)
					this.Init();

				return this.publicKeyBigEndian;
			}
		}

		/// <summary>
		/// Curve-specific additional information
		/// </summary>
		protected byte[] AdditionalInfo
		{
			get
			{
				if (this.additionalInfo is null)
					this.Init();

				return this.additionalInfo;
			}
		}

		/// <summary>
		/// Public key, as a point on the elliptic curve.
		/// </summary>
		public virtual PointOnCurve PublicKeyPoint
		{
			get
			{
				if (this.publicKey is null)
					this.Init();

				return this.publicKeyPoint;
			}

			internal set
			{
				this.publicKeyPoint = value;
			}
		}

		/// <summary>
		/// Name of curve.
		/// </summary>
		public abstract string CurveName
		{
			get;
		}

		/// <summary>
		/// Order of curve.
		/// </summary>
		public BigInteger Order => this.n;

		/// <summary>
		/// Number of bytes required to represent the order of the curve.
		/// </summary>
		public int OrderBytes => this.orderBytes;

		/// <summary>
		/// Number of bytes required to represent coordinates using <see cref="BigInteger"/> of the curve.
		/// This number may differ from <see cref="OrderBytes"/> by one, if the most significant
		/// bit is used, to avoid generating negative integers.
		/// </summary>
		public int BigIntegerBytes => this.bigIntegerBytes;

		/// <summary>
		/// Number of bits required to represent the order of the curve.
		/// </summary>
		public int OrderBits => this.orderBits;

		/// <summary>
		/// Cofactor of curve.
		/// </summary>
		public int Cofactor => this.cofactor;

		/// <summary>
		/// Base-point of curve.
		/// </summary>
		public PointOnCurve BasePoint => this.g;

		/// <summary>
		/// Mask for most significant byte of scalars (as byte arrays of size
		/// <see cref="BigIntegerBytes"/>).
		/// </summary>
		public byte MsbOrderMask => this.msbOrderMask;

		/// <summary>
		/// Generates a new secret.
		/// </summary>
		/// <returns>Generated secret.</returns>
		public abstract byte[] GenerateSecret();

		/// <summary>
		/// Sets the private key (and therefore also the public key) of the curve.
		/// </summary>
		/// <param name="Secret">Secret</param>
		public virtual void SetPrivateKey(byte[] Secret)
		{
			Tuple<byte[], byte[]> Info = this.CalculatePrivateKey(Secret);
			PointOnCurve P = this.ScalarMultiplication(Info.Item1, this.g, true);

			this.publicKey = this.Encode(P, false);
			this.publicKeyBigEndian = this.Encode(P, true);
			this.publicKeyPoint = P;
			this.privateKey = Info.Item1;
			this.additionalInfo = Info.Item2;
			this.secret = Secret;
		}

		/// <summary>
		/// Calculates a private key from a secret.
		/// </summary>
		/// <param name="Secret">Binary secret.</param>
		/// <returns>Private key, and curve-specific information</returns>
		public virtual Tuple<byte[], byte[]> CalculatePrivateKey(byte[] Secret)
		{
			return new Tuple<byte[], byte[]>(Secret, null);
		}

		/// <summary>
		/// Encodes a point on the curve.
		/// </summary>
		/// <param name="Point">Normalized point to encode.</param>
		/// <returns>Encoded point.</returns>
		public byte[] Encode(PointOnCurve Point)
		{
			return this.Encode(Point, false);
		}

		/// <summary>
		/// Encodes a point on the curve.
		/// </summary>
		/// <param name="Point">Normalized point to encode.</param>
		/// <param name="BigEndian">If the encoded point should be in big-endian format.</param>
		/// <returns>Encoded point.</returns>
		public virtual byte[] Encode(PointOnCurve Point, bool BigEndian)
		{
			byte[] X = Point.X.ToByteArray();   // Little endian
			byte[] Y = Point.Y.ToByteArray();   // Little endian
			byte[] Result = new byte[this.orderBytes << 1];

			if (X.Length != this.orderBytes)
				Array.Resize(ref X, this.orderBytes);

			if (Y.Length != this.orderBytes)
				Array.Resize(ref Y, this.orderBytes);

			if (BigEndian)
			{
				Array.Reverse(X);   // Big endian
				Array.Reverse(Y);   // Big endian
			}

			Buffer.BlockCopy(X, 0, Result, 0, this.orderBytes);
			Buffer.BlockCopy(Y, 0, Result, this.orderBytes, this.orderBytes);

			return Result;
		}

		/// <summary>
		/// Decodes an encoded point on the curve.
		/// </summary>
		/// <param name="Point">Encoded point.</param>
		/// <returns>Decoded point.</returns>
		public PointOnCurve Decode(byte[] Point)
		{
			return this.Decode(Point, false);
		}

		/// <summary>
		/// Decodes an encoded point on the curve.
		/// </summary>
		/// <param name="Point">Encoded point.</param>
		/// <param name="BigEndian">If the point is encoded in big-endian format</param>
		/// <returns>Decoded point.</returns>
		public virtual PointOnCurve Decode(byte[] Point, bool BigEndian)
		{
			if (Point.Length != this.orderBytes << 1)
				throw new ArgumentException("Invalid point.", nameof(Point));

			byte[] X = new byte[this.orderBytes];
			byte[] Y = new byte[this.orderBytes];

			Buffer.BlockCopy(Point, 0, X, 0, this.orderBytes);
			Buffer.BlockCopy(Point, this.orderBytes, Y, 0, this.orderBytes);

			return new PointOnCurve(ToInt(X, BigEndian), ToInt(Y, BigEndian));
		}

		/// <summary>
		/// Generates a new Private Key.
		/// </summary>
		public void GenerateKeys()
		{
			this.SetPrivateKey(this.GenerateSecret());
		}

		/// <summary>
		/// Performs the scalar multiplication of <paramref name="N"/>*<paramref name="P"/>.
		/// </summary>
		/// <param name="N">Scalar</param>
		/// <param name="P">Point</param>
		/// <param name="Normalize">If normalized output is expected.</param>
		/// <returns><paramref name="N"/>*<paramref name="P"/></returns>
		public PointOnCurve ScalarMultiplication(BigInteger N, PointOnCurve P, bool Normalize)
		{
			return this.ScalarMultiplication(N.ToByteArray(), P, Normalize);
		}

		/// <summary>
		/// Performs the scalar multiplication of <paramref name="N"/>*<paramref name="P"/>.
		/// </summary>
		/// <param name="N">Scalar, in binary, little-endian form.</param>
		/// <param name="P">Point</param>
		/// <param name="Normalize">If normalized output is expected.</param>
		/// <returns><paramref name="N"/>*<paramref name="P"/></returns>
		public virtual PointOnCurve ScalarMultiplication(byte[] N, PointOnCurve P, bool Normalize)
		{
			PointOnCurve Result = this.Zero;
			int i, c = N.Length;
			byte b, Bit;

			for (i = 0; i < c; i++)
			{
				b = N[i];

				for (Bit = 1; Bit != 0; Bit <<= 1)
				{
					if ((b & Bit) != 0)
						this.AddTo(ref Result, P);

					this.Double(ref P);
				}
			}

			return Result;
		}

		/// <summary>
		/// Neutral point.
		/// </summary>
		public virtual PointOnCurve Zero
		{
			get
			{
				return new PointOnCurve(BigInteger.Zero, BigInteger.Zero);
			}
		}

		/// <summary>
		/// Adds <paramref name="Q"/> to <paramref name="P"/>.
		/// </summary>
		/// <param name="P">Point 1.</param>
		/// <param name="Q">Point 2.</param>
		/// <returns>P+Q</returns>
		public abstract void AddTo(ref PointOnCurve P, PointOnCurve Q);

		/// <summary>
		/// Doubles a point on the curve.
		/// </summary>
		/// <param name="P">Point</param>
		public abstract void Double(ref PointOnCurve P);

		/// <summary>
		/// Gets a shared key, as a point, using the Elliptic Curve Diffie-Hellman (ECDH) 
		/// algorithm.
		/// </summary>
		/// <param name="RemotePublicKey">Public key of the remote party.</param>
		/// <returns>Shared secret, as a point.</returns>
		public PointOnCurve GetSharedPoint(byte[] RemotePublicKey)
		{
			return this.GetSharedPoint(RemotePublicKey, false);
		}

		/// <summary>
		/// Gets a shared key, as a point, using the Elliptic Curve Diffie-Hellman (ECDH) 
		/// algorithm.
		/// </summary>
		/// <param name="RemotePublicKey">Public key of the remote party.</param>
		/// <param name="BigEndian">Indicates if the remote public key is in big-endian format.</param>
		/// <returns>Shared secret, as a point.</returns>
		public virtual PointOnCurve GetSharedPoint(byte[] RemotePublicKey, bool BigEndian)
		{
			return ECDH.GetSharedPoint(this.PrivateKey, RemotePublicKey, BigEndian, this);
		}

		/// <summary>
		/// Gets a shared key using the Elliptic Curve Diffie-Hellman (ECDH) algorithm.
		/// </summary>
		/// <param name="RemotePublicKey">Public key of the remote party.</param>
		/// <param name="HashFunction">A Hash function is applied to the derived key to generate the shared secret.
		/// The derived key, as a byte array of equal size as the order of the prime field, ordered by most significant byte first,
		/// is passed on to the hash function before being returned as the shared key.</param>
		/// <returns>Shared secret.</returns>
		public virtual byte[] GetSharedKey(byte[] RemotePublicKey, HashFunctionArray HashFunction)
		{
			return this.GetSharedKey(RemotePublicKey, false, HashFunction);
		}

		/// <summary>
		/// Gets a shared key using the Elliptic Curve Diffie-Hellman (ECDH) algorithm.
		/// </summary>
		/// <param name="RemotePublicKey">Public key of the remote party.</param>
		///	<param name="BigEndian">Indicates if the remote public key is in big-endian format.</param>
		/// <param name="HashFunction">A Hash function is applied to the derived key to generate the shared secret.
		/// The derived key, as a byte array of equal size as the order of the prime field, ordered by most significant byte first,
		/// is passed on to the hash function before being returned as the shared key.</param>
		/// <returns>Shared secret.</returns>
		public virtual byte[] GetSharedKey(byte[] RemotePublicKey, bool BigEndian,
			HashFunctionArray HashFunction)
		{
			return ECDH.GetSharedKey(this.PrivateKey, RemotePublicKey, BigEndian,
				HashFunction, this);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/> using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <returns>Signature.</returns>
		public byte[] Sign(byte[] Data)
		{
			return this.Sign(Data, false);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/> using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		public abstract byte[] Sign(byte[] Data, bool BigEndian);

		/// <summary>
		/// Creates a signature of <paramref name="Data"/> using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <returns>Signature.</returns>
		public byte[] Sign(Stream Data)
		{
			return this.Sign(Data, false);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/> using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		public abstract byte[] Sign(Stream Data, bool BigEndian);

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public bool Verify(byte[] Data, byte[] PublicKey, byte[] Signature)
		{
			return this.Verify(Data, PublicKey, false, Signature);
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">If the public key is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public abstract bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian,
			byte[] Signature);

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public bool Verify(Stream Data, byte[] PublicKey, byte[] Signature)
		{
			return this.Verify(Data, PublicKey, false, Signature);
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">If the public key is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public abstract bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature);

		/// <summary>
		/// Exports the curve parameters to XML.
		/// </summary>
		/// <param name="Output">Output</param>
		public virtual void Export(XmlWriter Output)
		{
			if (this.secret is null)
				this.Init();

			Output.WriteStartElement(ElementName, Namespace);
			Output.WriteAttributeString("type", this.GetType().FullName);
			Output.WriteAttributeString("d", Convert.ToBase64String(this.secret));
			Output.WriteEndElement();
		}

		/// <summary>
		/// Exports the curve parameters to an XML string.
		/// </summary>
		public string Export()
		{
			XmlWriterSettings Settings = new XmlWriterSettings()
			{
				Indent = false,
				OmitXmlDeclaration = true
			};
			StringBuilder sb = new StringBuilder();
			using (XmlWriter w = XmlWriter.Create(sb, Settings))
			{
				this.Export(w);
				w.Flush();
			}

			return sb.ToString();
		}

		/// <summary>
		/// Converts a little-endian binary representation of a big integer to a 
		/// <see cref="BigInteger"/>.
		/// </summary>
		/// <param name="Binary">Little-endian binary representation of a big integer</param>
		/// <param name="BigEndian">If the integer is encoded in big-endian format</param>
		/// <returns><see cref="BigInteger"/> value</returns>
		public static BigInteger ToInt(byte[] Binary, bool BigEndian)
		{
			if (BigEndian)
			{
				Binary = (byte[])Binary.Clone();
				Array.Reverse(Binary);
			}

			return ToInt(Binary);
		}

		/// <summary>
		/// Converts a little-endian binary representation of a big integer to a 
		/// <see cref="BigInteger"/>.
		/// </summary>
		/// <param name="Binary">Little-endian binary representation of a big integer</param>
		/// <returns><see cref="BigInteger"/> value</returns>
		public static BigInteger ToInt(byte[] Binary)
		{
			int c = Binary.Length;
			if ((Binary[c - 1] & 0x80) != 0)
				Array.Resize(ref Binary, c + 1);

			return new BigInteger(Binary);
		}

		/// <summary>
		/// Checks if an encoded point is on the curve.
		/// </summary>
		/// <param name="Point">Encoded point</param>
		/// <returns>If the point is on the curve.</returns>
		public virtual bool IsPoint(byte[] Point)
		{
			return this.IsPoint(Point, false);
		}

		/// <summary>
		/// Checks if an encoded point is on the curve.
		/// </summary>
		/// <param name="Point">Encoded point</param>
		/// <param name="BigEndian">If the point is encoded in big-endian format</param>
		/// <returns>If the point is on the curve.</returns>
		public virtual bool IsPoint(byte[] Point, bool BigEndian)
		{
			return this.IsPoint(this.Decode(Point, BigEndian));
		}

		/// <summary>
		/// Checks if a point is on the curve.
		/// </summary>
		/// <param name="Point">Point</param>
		/// <returns>If the point is on the curve.</returns>
		public abstract bool IsPoint(PointOnCurve Point);

		#region Public Key Infrastructure (PKI)

		/// <summary>
		/// Object Identity of the curve, or null, if the curve has no Object Identity.
		/// </summary>
		public virtual string CurveOID => null;

		/// <summary>
		/// Object Identity for the PKI algorithm, i.e. the algorithm of the key, as used in
		/// algorithm identifiers of public keys, or null, if keys of the curve cannot be used
		/// in Public Key Infrastructure (PKI). By default, the Object Identity of the curve is
		/// used, as for the curves of RFC 8410.
		/// </summary>
		public virtual string PkiAlgorithmOID => this.CurveOID;

		/// <summary>
		/// Object Identity of the signature algorithm used in signatures for Public Key
		/// Infrastructure (PKI), or null, if the curve cannot create PKI signatures. (See
		/// <see cref="SignPki(byte[])"/>.)
		/// </summary>
		public virtual string HashAlgorithmOID => null;

		/// <summary>
		/// If the algorithm should be supported by the operating system. Elliptic curves are
		/// implemented in managed code, and are supported on all platforms.
		/// </summary>
		public virtual bool SupportedByOS => true;

		/// <summary>
		/// Creates a new instance of the curve, using a key.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>New instance of the curve, using the key.</returns>
		/// <exception cref="ArgumentException">If the key cannot be used by the curve. By
		/// default, keys cannot be used.</exception>
		public virtual ISignatureAlgorithm Create(AsymmetricAlgorithm Key)
		{
			throw new ArgumentException("Key cannot be used with " + this.CurveName + ".", nameof(Key));
		}

		/// <summary>
		/// Exports the parameters of the PKI algorithm using DER, as used in algorithm
		/// identifiers of public keys. By default, parameters are absent, as for the curves
		/// of RFC 8410.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public virtual void ExportPkiAlgorithmParameters(DerEncoder Output)
		{
		}

		/// <summary>
		/// Exports the parameters of the signature algorithm identified by
		/// <see cref="HashAlgorithmOID"/> using DER, as used in algorithm identifiers of
		/// signatures. Parameters are absent for ECDSA (RFC 5758, §3.2) and EdDSA (RFC 8410,
		/// §3) signatures.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public virtual void ExportHashAlgorithmParameters(DerEncoder Output)
		{
		}

		/// <summary>
		/// Exports the public key, as encoded in the subjectPublicKey field of public key
		/// information. By default, the encoded public key is exported, as defined for the
		/// curves of RFC 8410. (See <see cref="PublicKey"/>.)
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public virtual void ExportPublicKey(DerEncoder Output)
		{
			Output.Raw(this.PublicKey);
		}

		/// <summary>
		/// Exports the private key, as encoded in the privateKey field of private key
		/// information (PKCS #8).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		/// <exception cref="NotSupportedException">If the private key cannot be exported. By
		/// default, private keys cannot be exported.</exception>
		public virtual void ExportPrivateKey(DerEncoder Output)
		{
			throw new NotSupportedException("Private keys of " + this.CurveName + " cannot be exported.");
		}

		/// <summary>
		/// Signs data, creating a signature for Public Key Infrastructure (PKI), encoded as
		/// defined for the signature algorithm identified by <see cref="HashAlgorithmOID"/>
		/// in X.509 certificates.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="NotSupportedException">If the curve cannot create PKI signatures.
		/// By default, PKI signatures are not supported.</exception>
		public virtual byte[] SignPki(byte[] Data)
		{
			throw new NotSupportedException(this.CurveName + " cannot create signatures for Public Key Infrastructure (PKI).");
		}

		/// <summary>
		/// How well the curve supports an Object Identifier. The curve supports its own Object
		/// Identity. (See <see cref="CurveOID"/>.)
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the curve supports the Object Identifier.</returns>
		public virtual Grade Supports(ObjectId Oid)
		{
			string CurveOID = this.CurveOID;

			if (Oid is null || CurveOID is null || Oid.Oid != CurveOID || !this.SupportedByOS)
				return Grade.NotAtAll;
			else
				return Grade.Ok;
		}

		/// <summary>
		/// How well the curve supports a key, when an algorithm is selected for a key. (See
		/// <see cref="SignatureAlgorithm.TryCreate(AsymmetricAlgorithm, out ISignatureAlgorithm)"/>.)
		/// By default, keys are not supported.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>How well the curve supports the key.</returns>
		public virtual Grade Supports(AsymmetricAlgorithm Key)
		{
			return Grade.NotAtAll;
		}

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated ASN.1
		/// encoded data. Curves are not created from encoded data.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>null, as curves are not created from encoded data.</returns>
		public virtual IIdentifiableType CreateInstance(AsnReader Reader)
		{
			return null;
		}

		/// <summary>
		/// Secret, from which the private key is calculated.
		/// </summary>
		protected byte[] Secret
		{
			get
			{
				if (this.secret is null)
					this.Init();

				return this.secret;
			}
		}

		#endregion
	}
}
