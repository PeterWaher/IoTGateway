using System.Numerics;
using Waher.Security.PKCS;

namespace Waher.Security.EllipticCurves
{
    /// <summary>
    /// Base class of different types of Edwards curves over a prime field.
    /// </summary>
    public abstract class EdwardsCurveBase : PrimeFieldCurve
    {
        /// <summary>
        /// Edwards curve coefficient
        /// </summary>
        protected BigInteger d;

        /// <summary>
        /// Edwards curve coefficient * 2 mod p
        /// </summary>
        protected BigInteger d2;

		/// <summary>
		/// Base class of different types of Edwards curves over a prime field.
		/// </summary>
		/// <param name="Prime">Prime base of field.</param>
		/// <param name="BasePoint">Base-point in (X,Y) coordinates.</param>
		/// <param name="d">Edwards curve coefficient</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		public EdwardsCurveBase(BigInteger Prime, PointOnCurve BasePoint,
            BigInteger d, BigInteger Order, int Cofactor)
            : this(Prime, BasePoint, d, Order, Cofactor, null)
        {
        }

		/// <summary>
		/// Base class of different types of Edwards curves over a prime field.
		/// </summary>
		/// <param name="Prime">Prime base of field.</param>
		/// <param name="BasePoint">Base-point in (X,Y) coordinates.</param>
		/// <param name="d">Edwards curve coefficient</param>
		/// <param name="Order">Order of base-point.</param>
		/// <param name="Cofactor">Cofactor of curve.</param>
		/// <param name="Secret">Secret.</param>
		public EdwardsCurveBase(BigInteger Prime, PointOnCurve BasePoint, BigInteger d,
            BigInteger Order, int Cofactor, byte[] Secret)
            : base(Prime, BasePoint, Order, Cofactor, Secret)
        {
            this.d = d;
            this.d2 = BigInteger.Remainder(d << 1, this.p);
        }

        /// <summary>
        /// Number of bits used to encode the y-coordinate.
        /// </summary>
        public abstract int CoordinateBits
        {
            get;
        }

        /// <summary>
        /// Neutral point.
        /// </summary>
        public override PointOnCurve Zero
        {
            get
            {
                return new PointOnCurve(BigInteger.Zero, BigInteger.One);
            }
        }

        /// <summary>
        /// d coefficient of Edwards curve.
        /// </summary>
        public BigInteger D => this.d;

		/// <summary>
		/// Gets the X-coordinate that corresponds to a given Y-coordainte, and the 
		/// first bit of the X-coordinate.
		/// </summary>
		/// <param name="Y">Y-coordinate.</param>
		/// <param name="X0">First bit of X-coordinate.</param>
		/// <returns>X-coordinate</returns>
		public abstract BigInteger GetX(BigInteger Y, bool X0);

        /// <summary>
        /// Encodes a point on the curve.
        /// </summary>
        /// <param name="Point">Normalized point to encode.</param>
        /// <param name="BigEndian">If the encoded point should be in big-endian format.</param>
        /// <returns>Encoded point.</returns>
        public override byte[] Encode(PointOnCurve Point, bool BigEndian)
        {
            return EdDSA.Encode(Point, BigEndian, this);
        }

        /// <summary>
        /// Decodes an encoded point on the curve.
        /// </summary>
        /// <param name="Point">Encoded point.</param>
        /// <param name="BigEndian">If the encoded point is in big-endian format.</param>
        /// <returns>Decoded point.</returns>
        public override PointOnCurve Decode(byte[] Point, bool BigEndian)
        {
            return EdDSA.Decode(Point, BigEndian, this);
        }

        /// <summary>
        /// Negates a point on the curve.
        /// </summary>
        /// <param name="P">Point</param>
        public void Negate(ref PointOnCurve P)
        {
            P.X = this.p - P.X;
        }

		/// <summary>
		/// Object Identity of the signature algorithm used in signatures for Public Key
		/// Infrastructure (PKI): The Object Identity of the curve, which identifies both the
		/// key and the EdDSA signature algorithm (RFC 8410, §3), if the curve has an Object
		/// Identity.
		/// </summary>
		public override string HashAlgorithmOID => this.CurveOID;

		/// <summary>
		/// Signs data using EdDSA (PureEdDSA, RFC 8032), creating a signature for Public Key
		/// Infrastructure (PKI), as defined in RFC 8410, §6.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <returns>Signature.</returns>
		/// <exception cref="System.NotSupportedException">If the curve has no Object Identity.</exception>
		public override byte[] SignPki(byte[] Data)
		{
			if (this.CurveOID is null)
				return base.SignPki(Data);
			else
				return this.Sign(Data, false);
		}

		/// <summary>
		/// Exports the private key, as a CurvePrivateKey (RFC 8410, §7): The secret of the
		/// key, as defined in RFC 8032.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		/// <param name="SecretSize">Size of secrets, as defined in RFC 8032.</param>
		/// <param name="HashSecret">If the private key is calculated by hashing the secret, as
		/// defined in RFC 8032.</param>
		/// <exception cref="System.NotSupportedException">If the private key is not calculated
		/// from a secret of the size defined in RFC 8032.</exception>
		protected void ExportPrivateKey(DerEncoder Output, int SecretSize, bool HashSecret)
		{
			byte[] Secret = this.Secret;

			if (!HashSecret || Secret.Length != SecretSize || this.CurveOID is null)
			{
				throw new System.NotSupportedException("Private keys of " + this.CurveName +
					" can only be exported if calculated from a secret of " + SecretSize.ToString() +
					" bytes, as defined in RFC 8032.");
			}

			Output.OCTET_STRING(Secret);
		}
	}
}
