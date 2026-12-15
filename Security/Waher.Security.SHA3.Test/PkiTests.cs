using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;
using Waher.Security.PKCS.PseudoRandomFunctions;
using Waher.Security.SHA3.PseudoRandomFunctions;

namespace Waher.Security.SHA3.Test
{
	/// <summary>
	/// Tests the SHA-3 hash functions and HMAC-SHA3 pseudo-random functions, as found by
	/// Object Identifier in Public Key Infrastructure (PKI). Results are compared with .NET,
	/// where the operating system supports SHA-3.
	/// </summary>
	[TestClass]
	public class PkiTests
	{
		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			// Algorithms are found using the inventory of types.

			Types.Initialize(
				typeof(Construct).Assembly,     // Waher.Content.Asn1
				typeof(Primitives).Assembly,    // Waher.Security.PKCS
				typeof(Keccak1600).Assembly);   // Waher.Security.SHA3
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.7", typeof(SHA3_224), 28, 144)]
		[DataRow("2.16.840.1.101.3.4.2.8", typeof(SHA3_256), 32, 136)]
		[DataRow("2.16.840.1.101.3.4.2.9", typeof(SHA3_384), 48, 104)]
		[DataRow("2.16.840.1.101.3.4.2.10", typeof(SHA3_512), 64, 72)]
		[DataRow("2.16.840.1.101.3.4.2.11", typeof(SHAKE128), 32, 168)]
		[DataRow("2.16.840.1.101.3.4.2.12", typeof(SHAKE256), 64, 136)]
		public void Test_01_Find_Hash_Function_By_OID(string AlgorithmOID, Type ExpectedType, int HashSize, int BlockSize)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IHashAlgorithm HashAlgorithm));
			Assert.AreEqual(ExpectedType, HashAlgorithm.GetType());
			Assert.AreEqual(AlgorithmOID, HashAlgorithm.AlgorithmOID);
			Assert.AreEqual(HashSize, HashAlgorithm.HashSize);
			Assert.AreEqual(BlockSize, HashAlgorithm.BlockSize);
			Assert.IsTrue(HashAlgorithm.SupportedByOS);
		}

		[TestMethod]
		public void Test_02_Functions_Without_OID()
		{
			// SHAKE functions are only identified when their output has the size defined for
			// PKI (RFC 8692, RFC 8702). RawSHAKE functions have no Object Identifiers.

			ObjectId Shake128 = new("2.16.840.1.101.3.4.2.11");
			ObjectId Shake256 = new("2.16.840.1.101.3.4.2.12");

			Assert.IsNull(new SHAKE128(512).AlgorithmOID);
			Assert.IsNull(new SHAKE256(256).AlgorithmOID);
			Assert.IsNull(new RawSHAKE128(256).AlgorithmOID);
			Assert.IsNull(new RawSHAKE256(512).AlgorithmOID);

			Assert.AreEqual(Grade.NotAtAll, new SHAKE128(512).Supports(Shake128));
			Assert.AreEqual(Grade.NotAtAll, new SHAKE256(256).Supports(Shake256));
			Assert.AreEqual(Grade.NotAtAll, new SHA3_256().Supports(Shake256));
			Assert.AreEqual(Grade.Ok, new SHAKE128().Supports(Shake128));
			Assert.AreEqual(Grade.Ok, new SHAKE256().Supports(Shake256));

			Assert.IsFalse(Primitives.TryFindAlgorithm(new ObjectId("2.16.840.1.101.3.4.2.17"), out IHashAlgorithm _));   // id-shake128-len
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.7")]
		[DataRow("2.16.840.1.101.3.4.2.8")]
		[DataRow("2.16.840.1.101.3.4.2.9")]
		[DataRow("2.16.840.1.101.3.4.2.10")]
		[DataRow("2.16.840.1.101.3.4.2.11")]
		[DataRow("2.16.840.1.101.3.4.2.12")]
		public void Test_03_Compute_Hash(string AlgorithmOID)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IHashAlgorithm HashAlgorithm));

			bool ComparedWithDotNet = false;

			foreach (int Length in new int[] { 0, 1, 71, 72, 73, 135, 136, 137, 168, 1000 })
			{
				byte[] Data = RandomNumberGenerator.GetBytes(Length);
				byte[] Hash = HashAlgorithm.ComputeHash(Data);

				Assert.AreEqual(HashAlgorithm.HashSize, Hash.Length);
				Assert.AreEqual(Convert.ToHexString(((Keccak1600)HashAlgorithm).ComputeVariable(Data)), Convert.ToHexString(Hash));

				byte[] Expected = ComputeDotNetHash(AlgorithmOID, Data);
				if (Expected is not null)
				{
					Assert.AreEqual(Convert.ToHexString(Expected), Convert.ToHexString(Hash));
					ComparedWithDotNet = true;
				}
			}

			if (!ComparedWithDotNet && AlgorithmOID != "2.16.840.1.101.3.4.2.7")    // .NET does not implement SHA3-224.
				Assert.Inconclusive("SHA-3 not supported by the operating system. Hash values not compared with .NET.");
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.8")]
		[DataRow("2.16.840.1.101.3.4.2.9")]
		[DataRow("2.16.840.1.101.3.4.2.10")]
		public void Test_04_HMAC_DotNet(string AlgorithmOID)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IHashAlgorithm HashAlgorithm));

			if (ComputeDotNetHmac(AlgorithmOID, [], []) is null)
				Assert.Inconclusive("HMAC-SHA3 not supported by the operating system.");

			int B = HashAlgorithm.BlockSize;

			foreach (int KeyLength in new int[] { 0, 1, 32, B - 1, B, B + 1, 3 * B })
			{
				foreach (int DataLength in new int[] { 0, 1, 1000 })
				{
					byte[] Key = RandomNumberGenerator.GetBytes(KeyLength);
					byte[] Data = RandomNumberGenerator.GetBytes(DataLength);

					Assert.AreEqual(Convert.ToHexString(ComputeDotNetHmac(AlgorithmOID, Key, Data)),
						Convert.ToHexString(HashAlgorithm.ComputeHmac(Key, Data)),
						"Key length: " + KeyLength.ToString() + ", data length: " + DataLength.ToString());
				}
			}
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.7", 28,
			"332CFD59347FDB8E576E77260BE4ABA2D6DC53117B3BFB52C6D18C04")]
		[DataRow("2.16.840.1.101.3.4.2.8", 32,
			"4FE8E202C4F058E8DDDC23D8C34E467343E23555E24FC2F025D598F558F67205")]
		[DataRow("2.16.840.1.101.3.4.2.9", 48,
			"D588A3C51F3F2D906E8298C1199AA8FF6296218127F6B38A90B6AFE2C5617725BC99987F79B22A557B6520DB710B7F42")]
		[DataRow("2.16.840.1.101.3.4.2.10", 64,
			"4EFD629D6C71BF86162658F29943B1C308CE27CDFA6DB0D9C3CE81763F9CBCE5F7EBE9868031DB1A8F8EB7B6B95E5C5E3F657A8996C86A2F6527E307F0213196")]
		public void Test_05_HMAC_NIST_Example(string AlgorithmOID, int KeyLength, string ExpectedMac)
		{
			// NIST cryptographic standards and guidelines, examples with intermediate values:
			// HMAC with SHA-3, sample #1 (key shorter than the block size).

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IHashAlgorithm HashAlgorithm));

			byte[] Key = new byte[KeyLength];
			int i;

			for (i = 0; i < KeyLength; i++)
				Key[i] = (byte)i;

			byte[] Data = Encoding.ASCII.GetBytes("Sample message for keylen<blocklen");

			Assert.AreEqual(ExpectedMac, Convert.ToHexString(HashAlgorithm.ComputeHmac(Key, Data)));
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.13", typeof(HmacWithSha3_224), "2.16.840.1.101.3.4.2.7")]
		[DataRow("2.16.840.1.101.3.4.2.14", typeof(HmacWithSha3_256), "2.16.840.1.101.3.4.2.8")]
		[DataRow("2.16.840.1.101.3.4.2.15", typeof(HmacWithSha3_384), "2.16.840.1.101.3.4.2.9")]
		[DataRow("2.16.840.1.101.3.4.2.16", typeof(HmacWithSha3_512), "2.16.840.1.101.3.4.2.10")]
		public void Test_06_Find_PRF_By_OID(string AlgorithmOID, Type ExpectedType, string HashAlgorithmOID)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IPseudoRandomFunction Function));
			Assert.AreEqual(ExpectedType, Function.GetType());
			Assert.AreEqual(AlgorithmOID, Function.AlgorithmOID);
			Assert.IsTrue(Function.SupportedByOS);

			IHashAlgorithm HashAlgorithm = ((Hmac)Function).HashAlgorithm;

			Assert.AreEqual(HashAlgorithmOID, HashAlgorithm.AlgorithmOID);
			Assert.AreEqual(HashAlgorithm.HashSize, Function.OutputSize);

			byte[] Key = RandomNumberGenerator.GetBytes(20);
			byte[] Data = RandomNumberGenerator.GetBytes(100);

			Assert.AreEqual(Convert.ToHexString(HashAlgorithm.ComputeHmac(Key, Data)),
				Convert.ToHexString(Function.Compute(Key, Data)));
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.14")]
		[DataRow("2.16.840.1.101.3.4.2.15")]
		[DataRow("2.16.840.1.101.3.4.2.16")]
		public void Test_07_PBKDF2_DotNet(string AlgorithmOID)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IPseudoRandomFunction Function));

			HashAlgorithmName HashName = AlgorithmOID switch
			{
				"2.16.840.1.101.3.4.2.14" => HashAlgorithmName.SHA3_256,
				"2.16.840.1.101.3.4.2.15" => HashAlgorithmName.SHA3_384,
				_ => HashAlgorithmName.SHA3_512
			};

			byte[] Password = Encoding.UTF8.GetBytes("Unit Test Password");
			byte[] Salt = RandomNumberGenerator.GetBytes(16);

			foreach (int NrBytes in new int[] { 1, 16, 32, 33, 48, 64, 65, 100 })
			{
				byte[] Expected;

				try
				{
					Expected = Rfc2898DeriveBytes.Pbkdf2(Password, Salt, 1000, HashName, NrBytes);
				}
				catch (Exception ex) when (ex is PlatformNotSupportedException || ex is CryptographicException)
				{
					Assert.Inconclusive("PBKDF2 with SHA-3 not supported by the operating system: " + ex.Message);
					return;
				}

				Assert.AreEqual(Convert.ToHexString(Expected),
					Convert.ToHexString(Pbes2.DeriveKey(Function, Password, Salt, 1000, NrBytes)));
			}
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.13")]
		[DataRow("2.16.840.1.101.3.4.2.14")]
		[DataRow("2.16.840.1.101.3.4.2.15")]
		[DataRow("2.16.840.1.101.3.4.2.16")]
		public void Test_08_PBES2_HMAC_SHA3(string AlgorithmOID)
		{
			// PBES2 encryption, using an HMAC-SHA3 pseudo-random function. When decrypting,
			// the function is found by the Object Identifier in the parameters.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IPseudoRandomFunction Function));

			Pbes2Aes256Cbc Encryption = new("Unit Test Password", 1000, Function);
			byte[] PlainText = Encoding.UTF8.GetBytes("Hello World, protected using AES-256 and HMAC-SHA3.");
			byte[] CipherText = Encryption.Encrypt(PlainText, out byte[] Parameters);

			byte[] FunctionOid;

			using (DerEncoder Output = new())
			{
				Output.OBJECT_IDENTIFIER(AlgorithmOID);
				FunctionOid = Output.ToArray();
			}

			Assert.IsTrue(Convert.ToHexString(Parameters).Contains(Convert.ToHexString(FunctionOid), StringComparison.Ordinal),
				"Function not identified in the parameters.");

			ObjectId Pbes2Oid = PKCS.Certificates.PKCS5v2_1._DefinedValues.id_PBES2;

			Assert.IsTrue(PasswordEncryption.TryCreate(Pbes2Oid, "Unit Test Password", 1000, out IPasswordEncryption Decryption));
			Assert.AreEqual(Convert.ToHexString(PlainText), Convert.ToHexString(Decryption.Decrypt(CipherText, Parameters)));

			Assert.IsTrue(PasswordEncryption.TryCreate(Pbes2Oid, "Wrong Password", 1000, out IPasswordEncryption WrongPassword));

			try
			{
				byte[] Decrypted = WrongPassword.Decrypt(CipherText, Parameters);
				Assert.AreNotEqual(Convert.ToHexString(PlainText), Convert.ToHexString(Decrypted));
			}
			catch (CryptographicException)
			{
				// Invalid padding.
			}
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.2.7")]
		[DataRow("2.16.840.1.101.3.4.2.8")]
		[DataRow("2.16.840.1.101.3.4.2.9")]
		[DataRow("2.16.840.1.101.3.4.2.10")]
		[DataRow("2.16.840.1.101.3.4.2.11")]
		[DataRow("2.16.840.1.101.3.4.2.12")]
		public void Test_09_Not_Decoded_By_OID(string AlgorithmOID)
		{
			// Hash functions are identifiable types, and therefore candidates when values of
			// identifiable types are decoded by Object Identifier. The ASN.1 definitions
			// define no parameters for these functions, so no types are generated for them.
			// Hash functions create no values, so encodings are kept, as for Object
			// Identifiers without types.

			ObjectId Oid = new(AlgorithmOID);
			byte[] EncodedNull = [0x05, 0x00];
			IIdentifiableType Selected = IdentifiableType.FindBest<IIdentifiableType>(Oid);

			Assert.IsNotNull(Selected);

			if (!Selected.GetType().FullName.StartsWith("Waher.Security.PKCS.Certificates.", StringComparison.Ordinal))
			{
				Assert.IsInstanceOfType<Keccak1600>(Selected);
				Assert.IsNull(Selected.CreateInstance(new System.Formats.Asn1.AsnReader(EncodedNull,
					System.Formats.Asn1.AsnEncodingRules.DER)));
				Assert.IsNull(Construct.DecodeIdentifiable<IIdentifiableType>(Oid, EncodedNull,
					System.Formats.Asn1.AsnEncodingRules.DER));
			}
		}

		[TestMethod]
		public void Test_10_Concurrent_Hashing()
		{
			// Hash values and message authentication codes can be computed by multiple
			// threads, using the same object.

			SHA3_256 HashFunction = new();
			byte[][] Data = new byte[50][];
			string[] ExpectedHashes = new string[50];
			string[] ExpectedMacs = new string[50];
			byte[] Key = RandomNumberGenerator.GetBytes(32);
			int i;

			for (i = 0; i < 50; i++)
			{
				Data[i] = RandomNumberGenerator.GetBytes(i * 37);
				ExpectedHashes[i] = Convert.ToHexString(new SHA3_256().ComputeVariable(Data[i]));
				ExpectedMacs[i] = Convert.ToHexString(new SHA3_256().ComputeHmac(Key, Data[i]));
			}

			Parallel.For(0, 1000, j =>
			{
				int k = j % 50;

				Assert.AreEqual(ExpectedHashes[k], Convert.ToHexString(HashFunction.ComputeHash(Data[k])));
				Assert.AreEqual(ExpectedMacs[k], Convert.ToHexString(HashFunction.ComputeHmac(Key, Data[k])));
			});
		}

		private static byte[] ComputeDotNetHash(string AlgorithmOID, byte[] Data)
		{
			switch (AlgorithmOID)
			{
				case "2.16.840.1.101.3.4.2.8":
					return System.Security.Cryptography.SHA3_256.IsSupported ? System.Security.Cryptography.SHA3_256.HashData(Data) : null;

				case "2.16.840.1.101.3.4.2.9":
					return System.Security.Cryptography.SHA3_384.IsSupported ? System.Security.Cryptography.SHA3_384.HashData(Data) : null;

				case "2.16.840.1.101.3.4.2.10":
					return System.Security.Cryptography.SHA3_512.IsSupported ? System.Security.Cryptography.SHA3_512.HashData(Data) : null;

				case "2.16.840.1.101.3.4.2.11":
					return Shake128.IsSupported ? Shake128.HashData(Data, 32) : null;

				case "2.16.840.1.101.3.4.2.12":
					return Shake256.IsSupported ? Shake256.HashData(Data, 64) : null;

				default:
					return null;
			}
		}

		private static byte[] ComputeDotNetHmac(string AlgorithmOID, byte[] Key, byte[] Data)
		{
			switch (AlgorithmOID)
			{
				case "2.16.840.1.101.3.4.2.8":
					return HMACSHA3_256.IsSupported ? HMACSHA3_256.HashData(Key, Data) : null;

				case "2.16.840.1.101.3.4.2.9":
					return HMACSHA3_384.IsSupported ? HMACSHA3_384.HashData(Key, Data) : null;

				case "2.16.840.1.101.3.4.2.10":
					return HMACSHA3_512.IsSupported ? HMACSHA3_512.HashData(Key, Data) : null;

				default:
					return null;
			}
		}
	}
}
