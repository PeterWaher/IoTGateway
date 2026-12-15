using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using Waher.Content.Asn1;
using AlgorithmOIDs = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues;

namespace Waher.Security.EllipticCurves
{
	/// <summary>
	/// Implements the Elliptic Curve Digital Signature Algorithm (ECDSA).
	/// </summary>
	public static class ECDSA
	{
		/// <summary>
		/// Object Identities of ECDSA signature algorithms, by Object Identity of the hash
		/// algorithm used: RFC 5758 (SHA-2), NIST Computer Security Objects Register (SHA-3)
		/// and RFC 8692 (SHAKE).
		/// </summary>
		private static readonly Dictionary<string, string> signatureAlgorithms = new Dictionary<string, string>()
		{
			{ AlgorithmOIDs.id_sha1.Oid, PKCS.Certificates.ANSI_X9_62._DefinedValues.ecdsa_with_SHA1.Oid },
			{ AlgorithmOIDs.id_sha224.Oid, AlgorithmOIDs.ecdsa_with_SHA224.Oid },
			{ AlgorithmOIDs.id_sha256.Oid, AlgorithmOIDs.ecdsa_with_SHA256.Oid },
			{ AlgorithmOIDs.id_sha384.Oid, AlgorithmOIDs.ecdsa_with_SHA384.Oid },
			{ AlgorithmOIDs.id_sha512.Oid, AlgorithmOIDs.ecdsa_with_SHA512.Oid },
			{ AlgorithmOIDs.id_sha3_224.Oid, new ObjectId(AlgorithmOIDs.sigAlgs, 9).Oid },	// id-ecdsa-with-sha3-224
			{ AlgorithmOIDs.id_sha3_256.Oid, new ObjectId(AlgorithmOIDs.sigAlgs, 10).Oid },	// id-ecdsa-with-sha3-256
			{ AlgorithmOIDs.id_sha3_384.Oid, new ObjectId(AlgorithmOIDs.sigAlgs, 11).Oid },	// id-ecdsa-with-sha3-384
			{ AlgorithmOIDs.id_sha3_512.Oid, new ObjectId(AlgorithmOIDs.sigAlgs, 12).Oid },	// id-ecdsa-with-sha3-512
			{ AlgorithmOIDs.id_shake128.Oid, "1.3.6.1.5.5.7.6.32" },						// id-ecdsa-with-shake128
			{ AlgorithmOIDs.id_shake256.Oid, "1.3.6.1.5.5.7.6.33" }							// id-ecdsa-with-shake256
		};

		/// <summary>
		/// Gets the Object Identity of the ECDSA signature algorithm using a given hash
		/// algorithm, as used in algorithm identifiers of signatures in X.509 certificates.
		/// </summary>
		/// <param name="HashAlgorithmOID">Object Identity of the hash algorithm.</param>
		/// <param name="SignatureAlgorithmOID">Object Identity of the signature algorithm, if
		/// defined.</param>
		/// <returns>If an ECDSA signature algorithm is defined for the hash algorithm.</returns>
		public static bool TryGetSignatureAlgorithmOID(string HashAlgorithmOID, out string SignatureAlgorithmOID)
		{
			if (HashAlgorithmOID is null)
			{
				SignatureAlgorithmOID = null;
				return false;
			}
			else
				return signatureAlgorithms.TryGetValue(HashAlgorithmOID, out SignatureAlgorithmOID);
		}

		/// <summary>
		/// Signs data using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Data to be signed.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <param name="PrivateKey">Private key.</param>
		/// <param name="HashFunction">Hash function to use</param>
		/// <param name="Curve">Elliptic curve</param>
		/// <returns>Signature</returns>
		public static byte[] Sign(byte[] Data, bool BigEndian, byte[] PrivateKey,
			HashFunctionArray HashFunction, PrimeFieldCurve Curve)
		{
			BigInteger e = CalcE(Data, HashFunction, Curve);
			BigInteger r, s, PrivateKeyInt = EllipticCurve.ToInt(PrivateKey);
			PointOnCurve P1;
			int OrderBytes = Curve.OrderBytes;
			byte[] k;

			do
			{
				do
				{
					k = Curve.GenerateSecret();
					P1 = Curve.ScalarMultiplication(k, Curve.BasePoint, true);
				}
				while (P1.IsXZero);

				r = BigInteger.Remainder(P1.X, Curve.Order);
				s = Curve.ModulusN.Divide(Curve.ModulusN.Add(e,
					Curve.ModulusN.Multiply(r, PrivateKeyInt)), EllipticCurve.ToInt(k));
			}
			while (s.IsZero);

			if (r.Sign < 0)
				r += Curve.Prime;

			P1.Normalize(Curve);

			byte[] Signature = new byte[OrderBytes << 1];

			byte[] S = r.ToByteArray();     // Little endian
			if (S.Length != OrderBytes)
				Array.Resize(ref S, OrderBytes);

			if (BigEndian)
				Array.Reverse(S);

			Buffer.BlockCopy(S, 0, Signature, 0, OrderBytes);

			S = s.ToByteArray();        // Little endian
			if (S.Length != OrderBytes)
				Array.Resize(ref S, OrderBytes);

			if (BigEndian)
				Array.Reverse(S);

			Buffer.BlockCopy(S, 0, Signature, OrderBytes, OrderBytes);

			return Signature;
		}

		private static BigInteger CalcE(byte[] Data, HashFunctionArray HashFunction,
			PrimeFieldCurve Curve)
		{
			return CalcE(HashFunction(Data), Curve);
		}

		private static BigInteger CalcE(Stream Data, HashFunctionStream HashFunction,
			PrimeFieldCurve Curve)
		{
			return CalcE(HashFunction(Data), Curve);
		}

		private static BigInteger CalcE(byte[] Hash, PrimeFieldCurve Curve)
		{
			//Console.Out.WriteLine("Hash: " + Hashes.BinaryToString(Hash));

			int c = Hash.Length;
			int MaxC = Curve.OrderBytes;

			if (c != MaxC)
			{
				byte[] Hash2 = new byte[MaxC];

				if (c < MaxC)
					Buffer.BlockCopy(Hash, 0, Hash2, MaxC - c, c);
				else
					Buffer.BlockCopy(Hash, 0, Hash2, 0, MaxC);

				Hash = Hash2;
			}

			//Console.Out.WriteLine("Hash (padded): " + Hashes.BinaryToString(Hash));

			BigInteger e = EllipticCurve.ToInt(Hash, true);

			//Console.Out.WriteLine("e: " + e.ToString());

			return e;
		}

		/// <summary>
		/// Signs data using the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Data to be signed.</param>
		/// <param name="BigEndian">Indicates if the signature should be in big-endian format.</param>
		/// <param name="PrivateKey">Private key.</param>
		/// <param name="HashFunction">Hash function to use</param>
		/// <param name="Curve">Elliptic curve</param>
		/// <returns>Signature</returns>
		public static byte[] Sign(Stream Data, bool BigEndian, byte[] PrivateKey,
			HashFunctionStream HashFunction, PrimeFieldCurve Curve)
		{
			BigInteger e = CalcE(Data, HashFunction, Curve);
			BigInteger r, s, PrivateKeyInt = EllipticCurve.ToInt(PrivateKey);
			PointOnCurve P1;
			int OrderBytes = Curve.OrderBytes;
			byte[] k;

			do
			{
				do
				{
					k = Curve.GenerateSecret();
					P1 = Curve.ScalarMultiplication(k, Curve.BasePoint, true);
				}
				while (P1.IsXZero);

				r = BigInteger.Remainder(P1.X, Curve.Order);
				s = Curve.ModulusN.Divide(Curve.ModulusN.Add(e,
					Curve.ModulusN.Multiply(r, PrivateKeyInt)), EllipticCurve.ToInt(k));
			}
			while (s.IsZero);

			if (r.Sign < 0)
				r += Curve.Prime;

			P1.Normalize(Curve);

			byte[] Signature = new byte[OrderBytes << 1];

			byte[] S = r.ToByteArray();     // Little endian
			if (S.Length != OrderBytes)
				Array.Resize(ref S, OrderBytes);

			if (BigEndian)
				Array.Reverse(S);           // Big endian

			Buffer.BlockCopy(S, 0, Signature, 0, OrderBytes);

			S = s.ToByteArray();            // Little endian
			if (S.Length != OrderBytes)
				Array.Resize(ref S, OrderBytes);

			if (BigEndian)
				Array.Reverse(S);           // Big endian

			Buffer.BlockCopy(S, 0, Signature, OrderBytes, OrderBytes);

			return Signature;
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the public key is in big-endian format.</param>
		/// <param name="HashFunction">Hash function to use.</param>
		/// <param name="Curve">Elliptic curve</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public static bool Verify(byte[] Data, byte[] PublicKey, bool BigEndian,
			HashFunctionArray HashFunction, PrimeFieldCurve Curve, byte[] Signature)
		{
			int c = Signature.Length;
			if (c != Curve.OrderBytes << 1)
				return false;

			c >>= 1;

			byte[] Bin = new byte[c];
			Buffer.BlockCopy(Signature, 0, Bin, 0, c);

			BigInteger r = EllipticCurve.ToInt(Bin, BigEndian);

			Bin = new byte[c];
			Buffer.BlockCopy(Signature, c, Bin, 0, c);

			BigInteger s = EllipticCurve.ToInt(Bin, BigEndian);
			PointOnCurve PublicKeyPoint = Curve.Decode(PublicKey, BigEndian);

			return Verify(Data, PublicKeyPoint, HashFunction, Curve, r, s);
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKeyPoint">Public Key of the entity that generated the signature.</param>
		/// <param name="HashFunction">Hash function to use.</param>
		/// <param name="Curve">Elliptic curve</param>
		/// <param name="r">r part of signature.</param>
		/// <param name="s">s part of signature.</param>
		/// <returns>If the signature is valid.</returns>
		public static bool Verify(byte[] Data, PointOnCurve PublicKeyPoint,
			HashFunctionArray HashFunction, PrimeFieldCurve Curve, BigInteger r,
			BigInteger s)
		{
			if (!PublicKeyPoint.NonZero || r.IsZero || s.IsZero || r >= Curve.Order || s >= Curve.Order)
				return false;

			BigInteger e = CalcE(Data, HashFunction, Curve);
			BigInteger w = Curve.ModulusN.Invert(s);
			BigInteger u1 = Curve.ModulusN.Multiply(e, w);
			BigInteger u2 = Curve.ModulusN.Multiply(r, w);
			PointOnCurve P2 = Curve.ScalarMultiplication(u1, Curve.BasePoint, true);
			PointOnCurve P3 = Curve.ScalarMultiplication(u2, PublicKeyPoint, true);
			Curve.AddTo(ref P2, P3);

			if (!P2.NonZero)
				return false;

			P2.Normalize(Curve);

			BigInteger Compare = BigInteger.Remainder(P2.X, Curve.Order);
			if (Compare.Sign < 0)
				Compare += Curve.Order;

			return Compare == r;
		}

		/// <summary>
		/// Verifies a signature of <paramref name="Data"/> made by the ECDSA algorithm.
		/// </summary>
		/// <param name="Data">Payload to sign.</param>
		/// <param name="PublicKey">Public Key of the entity that generated the signature.</param>
		/// <param name="BigEndian">Indicates if the public key is in big-endian format.</param>
		/// <param name="HashFunction">Hash function to use.</param>
		/// <param name="Curve">Elliptic curve</param>
		/// <param name="Signature">Signature</param>
		/// <returns>If the signature is valid.</returns>
		public static bool Verify(Stream Data, byte[] PublicKey, bool BigEndian,
			HashFunctionStream HashFunction, PrimeFieldCurve Curve, byte[] Signature)
		{
			int c = Signature.Length;
			if (c != Curve.OrderBytes << 1)
				return false;

			c >>= 1;

			byte[] Bin = new byte[c];
			Buffer.BlockCopy(Signature, 0, Bin, 0, c);

			BigInteger r = EllipticCurve.ToInt(Bin, BigEndian);

			Bin = new byte[c];
			Buffer.BlockCopy(Signature, c, Bin, 0, c);

			BigInteger s = EllipticCurve.ToInt(Bin, BigEndian);
			PointOnCurve PublicKeyPoint = Curve.Decode(PublicKey, BigEndian);

			if (!PublicKeyPoint.NonZero || r.IsZero || s.IsZero || r >= Curve.Order || s >= Curve.Order)
				return false;

			BigInteger e = CalcE(Data, HashFunction, Curve);
			BigInteger w = Curve.ModulusN.Invert(s);
			BigInteger u1 = Curve.ModulusN.Multiply(e, w);
			BigInteger u2 = Curve.ModulusN.Multiply(r, w);
			PointOnCurve P2 = Curve.ScalarMultiplication(u1, Curve.BasePoint, true);
			PointOnCurve P3 = Curve.ScalarMultiplication(u2, PublicKeyPoint, true);
			Curve.AddTo(ref P2, P3);

			if (!P2.NonZero)
				return false;

			P2.Normalize(Curve);

			BigInteger Compare = BigInteger.Remainder(P2.X, Curve.Order);
			if (Compare.Sign < 0)
				Compare += Curve.Order;

			return Compare == r;
		}

	}
}
