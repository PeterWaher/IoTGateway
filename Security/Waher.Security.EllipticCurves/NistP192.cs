using System.Numerics;

namespace Waher.Security.EllipticCurves
{
	/// <summary>
	/// NIST P-192 Elliptic Curve, as defined in NIST FIPS BUB 186-4:
	/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.186-4.pdf
	/// </summary>
	public class NistP192 : NistPrimeCurve
	{
		private static readonly BigInteger p0 = BigInteger.Pow(2, 192) - BigInteger.Pow(2, 64) - 1;
		private static readonly BigInteger n0 = BigInteger.Parse("6277101735386680763835789423176059013767194773182842284081");
		private static readonly BigInteger B0 = ToBigInteger(new uint[]
		{
			0x64210519, 0xe59c80e7, 0x0fa7e9ab, 0x72243049, 0xfeb8deec, 0xc146b9b1
		});
		private static readonly BigInteger BasePointX = ToBigInteger(new uint[]
		{
			0x188da80e, 0xb03090f6, 0x7cbf20eb, 0x43a18800, 0xf4ff0afd, 0x82ff1012
		});
		private static readonly BigInteger BasePointY = ToBigInteger(new uint[]
		{
			0x07192b95, 0xffc8da78, 0x631011ed, 0x6b24cdd5, 0x73f977a1, 0x1e794811
		});

		/// <summary>
		/// NIST P-192 Elliptic Curve, as defined in NIST FIPS BUB 186-4:
		/// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.186-4.pdf
		/// </summary>
		public NistP192()
			: base(p0, new PointOnCurve(BasePointX, BasePointY), B0, n0)
		{
		}

        /// <summary>
        /// NIST P-192 Elliptic Curve, as defined in NIST FIPS BUB 186-4:
        /// https://nvlpubs.nist.gov/nistpubs/FIPS/NIST.FIPS.186-4.pdf
        /// </summary>
        /// <param name="Secret">Secret.</param>
        public NistP192(byte[] Secret)
			: base(p0, new PointOnCurve(BasePointX, BasePointY), B0, n0, Secret)
		{
		}

		/// <summary>
		/// Name of curve.
		/// </summary>
		public override string CurveName => "NIST P-192";

		/// <summary>
		/// Object Identity of the curve: secp192r1 (RFC 5480).
		/// </summary>
		public override string CurveOID => PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues.secp192r1.Oid;

	}
}
