using System;
using System.Globalization;
using System.IO;
using System.Numerics;
using Waher.Security.PKCS;

namespace Waher.Security.EllipticCurves
{
    /// <summary>
    /// Edwards25519 Elliptic Curve, as defined in RFC7748 and RFC8032:
    /// https://tools.ietf.org/html/rfc7748
    /// https://tools.ietf.org/html/rfc8032
    /// </summary>
    public class Edwards25519 : EdwardsTwistedCurve
    {
        private static readonly BigInteger p0 = BigInteger.Pow(2, 255) - 19;
        private static readonly BigInteger d0 = BigInteger.Parse("37095705934669439343138083508754565189542113879843219016388785533085940283555");
        private static readonly BigInteger n0 = BigInteger.Pow(2, 252) + BigInteger.Parse("14def9dea2f79cd65812631a5cf5d3ed", NumberStyles.HexNumber);
        private static readonly BigInteger BasePointX = BigInteger.Parse("15112221349535400772501151409588531511454012693041857206046113283949847762202");
        private static readonly BigInteger BasePointY = BigInteger.Parse("46316835694926478169428394003475163141307993866256225615783033603165251855960");
        private readonly bool hashSecret;

        /// <summary>
        /// Edwards25519 Elliptic Curve, as defined in RFC7748 and RFC8032:
        /// https://tools.ietf.org/html/rfc7748
        /// https://tools.ietf.org/html/rfc8032
        /// </summary>
        public Edwards25519()
            : this(null, true)
        {
        }

        /// <summary>
        /// Edwards25519 Elliptic Curve, as defined in RFC7748 and RFC8032:
        /// https://tools.ietf.org/html/rfc7748
        /// https://tools.ietf.org/html/rfc8032
        /// </summary>
        /// <param name="Secret">Secret.</param>
        public Edwards25519(byte[] Secret)
            : this(Secret, true)
        {
        }

        /// <summary>
        /// Edwards25519 Elliptic Curve, as defined in RFC7748 and RFC8032:
        /// https://tools.ietf.org/html/rfc7748
        /// https://tools.ietf.org/html/rfc8032
        /// </summary>
        /// <param name="Secret">Secret.</param>
        /// <param name="HashSecret">If the secret should be hashed to create the private key.</param>
        public Edwards25519(byte[] Secret, bool HashSecret)
            : base(p0, new PointOnCurve(BasePointX, BasePointY), d0, n0, 8, Secret)
        {
            this.hashSecret = HashSecret;
        }

        /// <summary>
        /// Name of curve.
        /// </summary>
        public override string CurveName => "Edwards25519";

		/// <summary>
		/// Object Identity of the curve: id-Ed25519 (RFC 8410).
		/// </summary>
		public override string CurveOID => Definitions.Safecurves_pkix_18._DefinedValues.id_Ed25519.Oid;

		/// <summary>
		/// Exports the private key, as a CurvePrivateKey (RFC 8410, §7): The 32-byte secret
		/// of the key, as defined in RFC 8032.
		/// </summary>
		/// <param name="Output">Encoded output.</param>
		/// <exception cref="NotSupportedException">If the private key is not calculated by
		/// hashing a secret of 32 bytes, as defined in RFC 8032.</exception>
		public override void ExportPrivateKey(DerEncoder Output)
		{
			this.ExportPrivateKey(Output, 32, this.hashSecret);
		}

        /// <summary>
        /// Number of bits used to encode the y-coordinate.
        /// </summary>
        public override int CoordinateBits => 254;

        /// <summary>
        /// Calculates a private key from a secret.
        /// </summary>
        /// <param name="Secret">Binary secret.</param>
        /// <returns>Private key</returns>
        public override Tuple<byte[], byte[]> CalculatePrivateKey(byte[] Secret)
        {
            byte[] Bin = Hashes.ComputeSHA512Hash(Secret);
            byte[] AdditionalInfo = new byte[32];
            byte[] PrivateKey = new byte[32];

            if (this.hashSecret)
				Buffer.BlockCopy(Bin, 0, PrivateKey, 0, 32);
            else
				Buffer.BlockCopy(Secret, 0, PrivateKey, 0, Math.Min(32, Secret.Length));

			Buffer.BlockCopy(Bin, 32, AdditionalInfo, 0, 32);

            PrivateKey[0] &= 0xf8;
            PrivateKey[31] &= 0x3f;
            PrivateKey[31] |= 0x40;

            return new Tuple<byte[], byte[]>(PrivateKey, AdditionalInfo);
        }

        /// <summary>
        /// Creates a signature of <paramref name="Data"/> using the EdDSA algorithm.
        /// </summary>
        /// <param name="Data">Payload to sign.</param>
        /// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
        /// <returns>Signature.</returns>
        public override byte[] Sign(byte[] Data, bool BigEndian)
        {
            return EdDSA.Sign(Data, BigEndian, this.PrivateKey, this.AdditionalInfo, Hashes.ComputeSHA512Hash, this);
        }

        /// <summary>
        /// Creates a signature of <paramref name="Data"/> using the EdDSA algorithm.
        /// </summary>
        /// <param name="Data">Payload to sign.</param>
        /// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
        /// <returns>Signature.</returns>
        public override byte[] Sign(Stream Data, bool BigEndian)
        {
            return EdDSA.Sign(Data, BigEndian, this.PrivateKey, this.AdditionalInfo, Hashes.ComputeSHA512Hash, this);
        }

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the EdDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the public key is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public override bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
        {
            return EdDSA.Verify(Data, PublicKey, BigEndian, Hashes.ComputeSHA512Hash, this, Signature);
        }

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the EdDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the public key is in big-endian format.</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public override bool Verify(Stream Data, byte[] PublicKey, bool BigEndian, byte[] Signature)
        {
            return EdDSA.Verify(Data, PublicKey, BigEndian, Hashes.ComputeSHA512Hash, this, Signature);
        }

    }
}
