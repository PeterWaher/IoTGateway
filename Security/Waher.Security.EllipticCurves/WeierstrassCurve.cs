using System;
using System.IO;
using System.Numerics;
using System.Security.Cryptography;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.SignatureAlgorithms;
using AlgorithmOIDs = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues;

namespace Waher.Security.EllipticCurves
{
    /// <summary>
    /// Base class of Weierstrass curves (y²=x³+ax+b) over a prime field.
    /// </summary>
	/// <remarks>
	/// In Public Key Infrastructure (PKI), keys are identified as elliptic curve public keys
	/// (id-ecPublicKey) on named curves (RFC 5480), and signatures are created using ECDSA
	/// (RFC 5758), with the hash function of the curve, unless another hash algorithm is
	/// selected. (See <see cref="PkiHashAlgorithm"/>.)
	/// </remarks>
    public abstract class WeierstrassCurve : PrimeFieldCurve
	{
		private readonly BigInteger a;
		private readonly BigInteger b;
		private IHashAlgorithm pkiHashAlgorithm = null;

		/// <summary>
		/// Base class of Weierstrass curves (y²=x³+ax+b) over a prime field.
		/// </summary>
		/// <param name="Prime">Prime base of field.</param>
		/// <param name="BasePoint">Base-point.</param>
		/// <param name="a">Coefficient in the Weierstrass equation.</param>
		/// <param name="b">Coefficient in the Weierstrass equation.</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		public WeierstrassCurve(BigInteger Prime, PointOnCurve BasePoint, BigInteger a, 
            BigInteger b, BigInteger Order, int Cofactor)
            : this(Prime, BasePoint, a, b, Order, Cofactor, (byte[])null)
		{
		}

		/// <summary>
		/// Base class of Weierstrass curves (y²=x³+ax+b) over a prime field.
		/// </summary>
		/// <param name="Prime">Prime base of field.</param>
		/// <param name="BasePoint">Base-point.</param>
		/// <param name="a">Coefficient in the Weierstrass equation.</param>
		/// <param name="b">Coefficient in the Weierstrass equation.</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		/// <param name="Secret">Secret.</param>
		public WeierstrassCurve(BigInteger Prime, PointOnCurve BasePoint, BigInteger a,
			BigInteger b, BigInteger Order, int Cofactor, byte[] Secret)
			: base(Prime, BasePoint, Order, Cofactor, Secret)
		{
            this.a = a;
            this.b = b;
		}

		/// <summary>
		/// Base class of Weierstrass curves (y²=x³+ax+b) over a prime field.
		/// </summary>
		/// <param name="Prime">Prime base of field.</param>
		/// <param name="BasePoint">Base-point.</param>
		/// <param name="a">Coefficient in the Weierstrass equation.</param>
		/// <param name="b">Coefficient in the Weierstrass equation.</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		/// <param name="Secret">Secret.</param>
		public WeierstrassCurve(BigInteger Prime, PointOnCurve BasePoint, BigInteger a,
			BigInteger b, BigInteger Order, int Cofactor, uint[] Secret)
			: base(Prime, BasePoint, Order, Cofactor, Secret)
		{
			this.a = a;
            this.b = b;
		}

		/// <summary>
		/// Coefficient a.
		/// </summary>
		public BigInteger A => this.a;

		/// <summary>
		/// Coefficient b.
		/// </summary>
		public BigInteger B => this.b;

		/// <summary>
		/// Negates a point on the curve.
		/// </summary>
		/// <param name="P">Point</param>
		public void Negate(ref PointOnCurve P)
        {
            P.Y = this.p - P.Y;
        }

        /// <summary>
        /// Adds <paramref name="Q"/> to <paramref name="P"/>.
        /// </summary>
        /// <param name="P">Point 1.</param>
        /// <param name="Q">Point 2.</param>
        /// <returns>P+Q</returns>
        public override void AddTo(ref PointOnCurve P, PointOnCurve Q)
        {
            if (P.NonZero)
            {
                if (Q.NonZero)
                {
                    BigInteger sDividend = this.modP.Subtract(P.Y, Q.Y);
                    BigInteger sDivisor = this.modP.Subtract(P.X, Q.X);
                    BigInteger s, xR, yR;

                    if (sDivisor.IsZero)
                    {
                        if (sDividend.IsZero)   // P=Q
                            this.Double(ref P);
                        else
                            P = this.Zero;
                    }
                    else
                    {
                        s = this.modP.Divide(sDividend, sDivisor);
                        xR = this.modP.Subtract(this.modP.Multiply(s, s), this.modP.Add(P.X, Q.X));
                        yR = this.modP.Add(P.Y, this.modP.Multiply(s, this.modP.Subtract(xR, P.X)));

                        P.X = xR;
                        P.Y = this.p - yR;
                    }
                }
            }
            else
                P.CopyFrom(Q);
        }

        /// <summary>
        /// Doubles a point on the curve.
        /// </summary>
        /// <param name="P">Point</param>
        public override void Double(ref PointOnCurve P)
        {
            if (P.NonZero)
            {
                BigInteger sDividend = this.modP.Add(3 * this.modP.Multiply(P.X, P.X), this.a);
                BigInteger sDivisor = this.modP.Multiply(Two, P.Y);

                BigInteger s = this.modP.Divide(sDividend, sDivisor);
                BigInteger xR = this.modP.Subtract(this.modP.Multiply(s, s), this.modP.Add(P.X, P.X));
                BigInteger yR = this.modP.Add(P.Y, this.modP.Multiply(s, this.modP.Subtract(xR, P.X)));

                P.X = xR;
                P.Y = this.p - yR;
            }
        }

		/// <summary>
		/// Checks if a point is on the curve.
		/// </summary>
		/// <param name="Point">Point</param>
		/// <returns>If the point is on the curve.</returns>
		public override bool IsPoint(PointOnCurve Point)
		{
			// Check if point matches y²=x³+ax+b=x(x²+a)+b

			BigInteger Left = this.modP.Multiply(Point.Y, Point.Y);

            BigInteger Right = this.modP.Add(
                this.modP.Multiply(
                    Point.X,
                    this.modP.Add(
                        this.modP.Multiply(Point.X, Point.X),
                        this.a)),
                this.b);

			return Left == Right;
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/> using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		public override byte[] Sign(byte[] Data, bool BigEndian)
		{
			return ECDSA.Sign(Data, BigEndian, this.PrivateKey, this.HashFunction, this);
		}

		/// <summary>
		/// Creates a signature of <paramref name="Data"/> using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <returns>Signature.</returns>
		public override byte[] Sign(Stream Data, bool BigEndian)
		{
			return ECDSA.Sign(Data, BigEndian, this.PrivateKey, this.HashFunctionStream, this);
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the public key is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public override bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
		{
			return ECDSA.Verify(Data, PublicKey, BigEndian, this.HashFunction, this, Signature);
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the public key is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public override bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
		{
			return ECDSA.Verify(Data, PublicKey, BigEndian, this.HashFunctionStream, this, Signature);
		}

		#region Public Key Infrastructure (PKI)

		/// <summary>
		/// Hash algorithm used in ECDSA signatures for Public Key Infrastructure (PKI), such
		/// as signatures of certificate requests, or null, if the hash function of the curve
		/// is used. (See <see cref="PrimeFieldCurve.HashFunction"/> and
		/// <see cref="PrimeFieldCurve.HashFunctionOID"/>.) Hash algorithms are found by Object
		/// Identifier using <see cref="Primitives.TryFindAlgorithm{T}(ObjectId, out T)"/>,
		/// including the SHA-3 and SHAKE hash functions of the Waher.Security.SHA3 library.
		/// </summary>
		/// <exception cref="ArgumentException">If no ECDSA signature algorithm is defined
		/// for the hash algorithm.</exception>
		public IHashAlgorithm PkiHashAlgorithm
		{
			get => this.pkiHashAlgorithm;
			set
			{
				if (!(value is null) && !ECDSA.TryGetSignatureAlgorithmOID(value.AlgorithmOID, out _))
				{
					throw new ArgumentException("No ECDSA signature algorithm is defined for the hash algorithm " +
						value.AlgorithmOID + ".", nameof(this.PkiHashAlgorithm));
				}

				this.pkiHashAlgorithm = value;
			}
		}

		/// <summary>
		/// Object Identity for the PKI algorithm: Elliptic curve public keys (id-ecPublicKey,
		/// RFC 5480), if the curve has an Object Identity. (See
		/// <see cref="EllipticCurve.CurveOID"/>.)
		/// </summary>
		public override string PkiAlgorithmOID
		{
			get
			{
				if (this.CurveOID is null)
					return null;
				else
					return AlgorithmOIDs.id_ecPublicKey.Oid;
			}
		}

		/// <summary>
		/// Object Identity of the ECDSA signature algorithm used in signatures for Public Key
		/// Infrastructure (PKI), given the hash algorithm used, or null, if the curve has no
		/// Object Identity, or if no ECDSA signature algorithm is defined for the hash
		/// function of the curve.
		/// </summary>
		public override string HashAlgorithmOID
		{
			get
			{
				if (this.CurveOID is null)
					return null;

				string HashOID = this.pkiHashAlgorithm?.AlgorithmOID ?? this.HashFunctionOID;

				if (ECDSA.TryGetSignatureAlgorithmOID(HashOID, out string SignatureOID))
					return SignatureOID;
				else
					return null;
			}
		}

		/// <summary>
		/// Creates a new instance of the curve, using an ECDSA key on the same named curve.
		/// The hash algorithm used in PKI signatures is preserved. (See
		/// <see cref="PkiHashAlgorithm"/>.)
		/// </summary>
		/// <param name="Key">ECDSA key.</param>
		/// <returns>New instance of the curve, using the key.</returns>
		/// <exception cref="ArgumentException">If the key is not an ECDSA key on the curve.</exception>
		/// <exception cref="CryptographicException">If the private key cannot be exported.</exception>
		public override ISignatureAlgorithm Create(AsymmetricAlgorithm Key)
		{
			string CurveOID = this.CurveOID;

			if (!(Key is ECDsa EcKey))
				throw new ArgumentException("Not an ECDSA key.", nameof(Key));

			if (CurveOID is null)
				throw new ArgumentException("Keys cannot be used with " + this.CurveName + ".", nameof(Key));

			ECParameters Parameters = EcKey.ExportParameters(true);
			byte[] D = Parameters.D;

			try
			{
				if (GetCurveOID(Parameters.Curve) != CurveOID)
					throw new ArgumentException("Not a key on the " + this.CurveName + " curve.", nameof(Key));

				byte[] Secret = (byte[])D.Clone();
				Array.Reverse(Secret);      // Little-endian

				WeierstrassCurve Result = (WeierstrassCurve)Activator.CreateInstance(this.GetType());
				Result.SetPrivateKey(Secret);
				Result.pkiHashAlgorithm = this.pkiHashAlgorithm;

				PointOnCurve PublicKey = Result.PublicKeyPoint;

				if (PublicKey.X != ToInt(Parameters.Q.X, true) || PublicKey.Y != ToInt(Parameters.Q.Y, true))
					throw new ArgumentException("Public key does not match private key.", nameof(Key));

				return Result;
			}
			finally
			{
				if (!(D is null))
					Array.Clear(D, 0, D.Length);
			}
		}

		/// <summary>
		/// How well the curve supports a key, when an algorithm is selected for a key. ECDSA
		/// keys on the named curve are supported, if the curve has an Object Identity.
		/// </summary>
		/// <param name="Key">Key.</param>
		/// <returns>How well the curve supports the key.</returns>
		public override Grade Supports(AsymmetricAlgorithm Key)
		{
			string CurveOID = this.CurveOID;

			if (CurveOID is null || !(Key is ECDsa EcKey) || !this.SupportedByOS)
				return Grade.NotAtAll;

			try
			{
				if (GetCurveOID(EcKey.ExportParameters(false).Curve) == CurveOID)
					return Grade.Ok;
				else
					return Grade.NotAtAll;
			}
			catch (CryptographicException)
			{
				return Grade.NotAtAll;
			}
		}

		/// <summary>
		/// Gets the Object Identity of a named curve, or null, if the curve is not named.
		/// </summary>
		/// <param name="Curve">Curve.</param>
		/// <returns>Object Identity of the curve, if named.</returns>
		private static string GetCurveOID(ECCurve Curve)
		{
			if (!Curve.IsNamed || Curve.Oid is null)
				return null;

			string Value = Curve.Oid.Value;
			if (!string.IsNullOrEmpty(Value))
				return Value;

			string FriendlyName = Curve.Oid.FriendlyName;
			if (string.IsNullOrEmpty(FriendlyName))
				return null;

			try
			{
				return Oid.FromFriendlyName(FriendlyName, OidGroup.All).Value;
			}
			catch (CryptographicException)
			{
				return null;
			}
		}

		/// <summary>
		/// Exports the parameters of the PKI algorithm: The Object Identity of the named
		/// curve (RFC 5480, §2.1.1).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		/// <exception cref="NotSupportedException">If the curve has no Object Identity.</exception>
		public override void ExportPkiAlgorithmParameters(DerEncoder Output)
		{
			Output.OBJECT_IDENTIFIER(this.GetPkiCurveOID());
		}

		/// <summary>
		/// Exports the public key, as an uncompressed point (RFC 5480, §2.2).
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		public override void ExportPublicKey(DerEncoder Output)
		{
			Output.Raw(this.EncodeUncompressedPoint(this.PublicKeyPoint));
		}

		/// <summary>
		/// Exports the private key, as an ECPrivateKey (RFC 5915, §3), including the named
		/// curve and the public key.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		/// <exception cref="NotSupportedException">If the curve has no Object Identity.</exception>
		public override void ExportPrivateKey(DerEncoder Output)
		{
			string CurveOID = this.GetPkiCurveOID();
			byte[] D = ToBigEndian(ToInt(this.PrivateKey), this.orderBytes);

			try
			{
				Output.StartSEQUENCE();
				Output.INTEGER(1);      // ecPrivkeyVer1
				Output.OCTET_STRING(D);
				Output.StartContent(Asn1TypeClass.ContextSpecific, 0);
				Output.OBJECT_IDENTIFIER(CurveOID);
				Output.EndContent(Asn1TypeClass.ContextSpecific, 0);
				Output.StartContent(Asn1TypeClass.ContextSpecific, 1);
				Output.BITSTRING(this.EncodeUncompressedPoint(this.PublicKeyPoint));
				Output.EndContent(Asn1TypeClass.ContextSpecific, 1);
				Output.EndSEQUENCE();
			}
			finally
			{
				Array.Clear(D, 0, D.Length);
			}
		}

		/// <summary>
		/// Signs data using ECDSA, creating a signature for Public Key Infrastructure (PKI),
		/// encoded as an Ecdsa-Sig-Value (RFC 5480, §2.2.3 and RFC 3279, §2.2.3).
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="NotSupportedException">If the curve has no Object Identity, or
		/// if no ECDSA signature algorithm is defined for the hash function of the
		/// curve.</exception>
		public override byte[] SignPki(byte[] Data)
		{
			if (this.HashAlgorithmOID is null)
				throw new NotSupportedException(this.CurveName + " cannot create signatures for Public Key Infrastructure (PKI).");

			IHashAlgorithm HashAlgorithm = this.pkiHashAlgorithm;
			byte[] Signature;

			if (HashAlgorithm is null)
				Signature = ECDSA.Sign(Data, true, this.PrivateKey, this.HashFunction, this);
			else
				Signature = ECDSA.Sign(Data, true, this.PrivateKey, HashAlgorithm.ComputeHash, this);

			int c = Signature.Length >> 1;
			byte[] r = new byte[c];
			byte[] s = new byte[c];

			Buffer.BlockCopy(Signature, 0, r, 0, c);
			Buffer.BlockCopy(Signature, c, s, 0, c);

			using (DerEncoder Output = new DerEncoder())
			{
				Output.StartSEQUENCE();
				Output.INTEGER(r, false);
				Output.INTEGER(s, false);
				Output.EndSEQUENCE();

				return Output.ToArray();
			}
		}

		private string GetPkiCurveOID()
		{
			return this.CurveOID ?? throw new NotSupportedException(this.CurveName +
				" has no Object Identity, and cannot be used in Public Key Infrastructure (PKI).");
		}

		/// <summary>
		/// Encodes a point as an uncompressed point, as defined in SEC 1, §2.3.3: A 0x04
		/// octet, followed by the X and Y coordinates, in big-endian format, each using the
		/// number of octets required to represent field elements.
		/// </summary>
		/// <param name="Point">Normalized point to encode.</param>
		/// <returns>Encoded point.</returns>
		public byte[] EncodeUncompressedPoint(PointOnCurve Point)
		{
			int FieldBytes = (ModulusP.CalcBits(this.p) + 7) >> 3;
			byte[] X = ToBigEndian(Point.X, FieldBytes);
			byte[] Y = ToBigEndian(Point.Y, FieldBytes);
			byte[] Result = new byte[1 + (FieldBytes << 1)];

			Result[0] = 0x04;
			Buffer.BlockCopy(X, 0, Result, 1, FieldBytes);
			Buffer.BlockCopy(Y, 0, Result, 1 + FieldBytes, FieldBytes);

			return Result;
		}

		private static byte[] ToBigEndian(BigInteger Value, int NrBytes)
		{
			byte[] Bin = Value.ToByteArray();   // Little-endian
			int c = Math.Min(Bin.Length, NrBytes);
			byte[] Result = new byte[NrBytes];
			int i;

			for (i = 0; i < c; i++)
				Result[NrBytes - 1 - i] = Bin[i];

			Array.Clear(Bin, 0, Bin.Length);

			return Result;
		}

		#endregion
	}
}
