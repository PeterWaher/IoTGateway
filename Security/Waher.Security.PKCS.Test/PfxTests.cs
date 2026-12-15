using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.Certificates.PKCS_12;
using Waher.Security.PKCS.Passwords;

namespace Waher.Security.PKCS.Test
{
	[TestClass]
	public class PfxTests
	{
		private const string password = "5d2e3c8b0a1f4e6d7c9b8a7f6e5d4c3b2a19087f6e5d4c3b2a1908f7e6d5c4b3";
		private const string friendlyName = "example.org";

		private static RSA caKey;
		private static RSA leafKey;
		private static X509Certificate2 ca;
		private static X509Certificate2 leaf;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			caKey = RSA.Create(2048);
			leafKey = RSA.Create(2048);
			ca = CreateCaCertificate(caKey);
			leaf = CreateServerCertificate(leafKey, ca, caKey);
		}

		[ClassCleanup]
		public static void ClassCleanup()
		{
			leaf?.Dispose();
			leaf = null;

			ca?.Dispose();
			ca = null;

			leafKey?.Dispose();
			leafKey = null;

			caKey?.Dispose();
			caKey = null;
		}

		[TestMethod]
		public void PFX_Test_01_Load_Aes256Sha256()
		{
			AssertLoad(PfxEncryption.Aes256Sha256);
		}

		[TestMethod]
		public void PFX_Test_02_Load_TripleDesSha1()
		{
			AssertLoad(PfxEncryption.TripleDesSha1);
		}

		private static void AssertLoad(PfxEncryption Encryption)
		{
			byte[] Pfx = CreatePfx(Encryption, leafKey, leaf, ca);

			using X509Certificate2 Certificate = new(Pfx, password, X509KeyStorageFlags.EphemeralKeySet);

			Assert.IsTrue(Certificate.HasPrivateKey);
			Assert.AreEqual(leaf.Thumbprint, Certificate.Thumbprint);

			AssertPrivateKey(Certificate, leaf);
		}

		private static void AssertPrivateKey(X509Certificate2 Loaded, X509Certificate2 Original)
		{
			// Private keys loaded from PFX files cannot be exported on Windows, unless the
			// X509KeyStorageFlags.Exportable flag is used. The private key is checked by
			// signing data, and validating the signature using the original public key.

			using RSA PrivateKey = Loaded.GetRSAPrivateKey();
			Assert.IsNotNull(PrivateKey);

			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");
			byte[] Signature = PrivateKey.SignData(Data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

			using RSA PublicKey = Original.GetRSAPublicKey();
			Assert.IsTrue(PublicKey.VerifyData(Data, Signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
		}

		[TestMethod]
		public void PFX_Test_03_Chain_Aes256Sha256()
		{
			AssertChain(PfxEncryption.Aes256Sha256);
		}

		[TestMethod]
		public void PFX_Test_04_Chain_TripleDesSha1()
		{
			AssertChain(PfxEncryption.TripleDesSha1);
		}

		private static void AssertChain(PfxEncryption Encryption)
		{
			byte[] Pfx = CreatePfx(Encryption, leafKey, leaf, ca);
			X509Certificate2Collection Certificates = [];

			Certificates.Import(Pfx, password, X509KeyStorageFlags.EphemeralKeySet);

			try
			{
				Assert.AreEqual(2, Certificates.Count);

				foreach (X509Certificate2 Certificate in Certificates)
				{
					if (Certificate.Thumbprint == leaf.Thumbprint)
						Assert.IsTrue(Certificate.HasPrivateKey);
					else
					{
						Assert.AreEqual(ca.Thumbprint, Certificate.Thumbprint);
						Assert.IsFalse(Certificate.HasPrivateKey);
					}
				}
			}
			finally
			{
				foreach (X509Certificate2 Certificate in Certificates)
					Certificate.Dispose();
			}
		}

		[TestMethod]
		public void PFX_Test_05_Wrong_Password()
		{
			byte[] Pfx = CreatePfx(PfxEncryption.Aes256Sha256, leafKey, leaf, ca);

			Assert.Throws<CryptographicException>(() =>
			{
				using X509Certificate2 Certificate = new(Pfx, password + "x", X509KeyStorageFlags.EphemeralKeySet);
			});
		}

		[TestMethod]
		public void PFX_Test_06_Tampered_Contents()
		{
			byte[] Pfx = CreatePfx(PfxEncryption.Aes256Sha256, leafKey, leaf, ca);
			byte[] AuthSafe = GetAuthenticatedSafe(Decode(Pfx));
			int Offset = Pfx.AsSpan().IndexOf(AuthSafe);

			Assert.IsTrue(Offset > 0);

			// Modifies a byte in the middle of the encrypted certificates. The message
			// authentication code no longer matches the contents.

			Pfx[Offset + AuthSafe.Length / 2] ^= 1;

			Assert.Throws<CryptographicException>(() =>
			{
				using X509Certificate2 Certificate = new(Pfx, password, X509KeyStorageFlags.EphemeralKeySet);
			});
		}

		[TestMethod]
		public void PFX_Test_07_Structure_Aes256Sha256()
		{
			AssertStructure(PfxEncryption.Aes256Sha256, typeof(Pbes2Aes256Cbc),
				Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha256, 32);
		}

		[TestMethod]
		public void PFX_Test_08_Structure_TripleDesSha1()
		{
			AssertStructure(PfxEncryption.TripleDesSha1, typeof(PbeWithShaAnd3KeyTripleDesCbc),
				Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha1, 20);
		}

		private static void AssertStructure(PfxEncryption Encryption, Type EncryptionType,
			ObjectId MacAlgorithm, int MacSize)
		{
			PfxEncoder Encoder = new(password, Encryption);
			PasswordEncryption Protection = Encoder.CreatePasswordEncryption();
			byte[] LocalKeyId = leaf.GetCertHash();

			Assert.IsInstanceOfType(Protection, EncryptionType);

			Encoder.AddPrivateKey(new RsaSha256(leafKey), LocalKeyId, friendlyName);
			Encoder.AddCertificate(leaf, LocalKeyId, friendlyName);
			Encoder.AddCertificate(ca);

			byte[] Pfx = Encoder.Encode();
			PFX Decoded = Decode(Pfx);

			// Encoding of decoded structure is identical.

			Assert.IsTrue(Pfx.AsSpan().SequenceEqual(CertificateRequestTests.Encode(Decoded)));

			Assert.AreEqual(PFX.versionEnum.v3, Decoded.version);
			Assert.AreEqual(Certificates.PKCS_7._DefinedValues.data, Decoded.authSafe.contentType);

			// Message Authentication Code

			Assert.IsNotNull(Decoded.macData);
			Assert.AreEqual(MacAlgorithm, Decoded.macData.mac.digestAlgorithm.algorithm);
			Assert.AreEqual(MacSize, Decoded.macData.mac.digest.Length);
			Assert.AreEqual(PfxEncoder.MacSaltSize, Decoded.macData.macSalt.Length);
			Assert.AreEqual(PfxEncoder.DefaultIterations, (int)Decoded.macData.iterations.Value);

			byte[] AuthSafe = GetAuthenticatedSafe(Decoded);
			byte[] Mac = PfxEncoder.ComputeMac(Encoder.MacHashFunction, password, Decoded.macData.macSalt,
				PfxEncoder.DefaultIterations, AuthSafe);

			Assert.IsTrue(Mac.AsSpan().SequenceEqual(Decoded.macData.mac.digest));

			// AuthenticatedSafe: Encrypted certificates, followed by shrouded keys.

			Certificates.PKCS_7.ContentInfo[] Contents = DecodeAuthenticatedSafe(AuthSafe);

			Assert.AreEqual(2, Contents.Length);
			Assert.AreEqual(Certificates.PKCS_7._DefinedValues.encryptedData, Contents[0].contentType);
			Assert.AreEqual(Certificates.PKCS_7._DefinedValues.data, Contents[1].contentType);

			// Certificates

			Certificates.PKCS_7.EncryptedData EncryptedData = Certificates.PKCS_7.EncryptedData.Create(
				new AsnReader(Contents[0]._rawcontent, AsnEncodingRules.DER));
			Certificates.PKCS_7.EncryptedContentInfo EncryptedContent = EncryptedData.encryptedContentInfo;

			Assert.AreEqual(0, (int)EncryptedData.version);
			Assert.AreEqual(Certificates.PKCS_7._DefinedValues.data, EncryptedContent.contentType);
			Assert.AreEqual(Protection.AlgorithmOID, EncryptedContent.contentEncryptionAlgorithm.algorithm.Oid);

			byte[] SafeContents = Protection.Decrypt(EncryptedContent.encryptedContent,
				EncryptedContent.contentEncryptionAlgorithm._rawparameters);
			SafeBag[] Bags = DecodeSafeContents(SafeContents);

			Assert.AreEqual(2, Bags.Length);

			AssertCertificateBag(Bags[0], leaf, LocalKeyId, friendlyName);
			AssertCertificateBag(Bags[1], ca, null, null);

			// Private key

			Bags = DecodeSafeContents(new AsnReader(Contents[1]._rawcontent, AsnEncodingRules.DER).ReadOctetString());

			Assert.AreEqual(1, Bags.Length);
			Assert.AreEqual(new ObjectId(Certificates.PKCS_12._DefinedValues.bagtypes, 2), Bags[0].bagId);
			AssertAttributes(Bags[0], LocalKeyId, friendlyName);

			Certificates.PKCS_8.EncryptedPrivateKeyInfo EncryptedKey = Certificates.PKCS_8.EncryptedPrivateKeyInfo.Create(
				new AsnReader(Bags[0]._rawbagValue, AsnEncodingRules.DER));

			Assert.AreEqual(Protection.AlgorithmOID, EncryptedKey.encryptionAlgorithm.algorithm.Oid);

			byte[] PrivateKeyInfo = Protection.Decrypt(EncryptedKey.encryptedData,
				EncryptedKey.encryptionAlgorithm._rawparameters);
			Certificates.PKCS_8.PrivateKeyInfo KeyInfo = Certificates.PKCS_8.PrivateKeyInfo.Create(
				new AsnReader(PrivateKeyInfo, AsnEncodingRules.DER));

			Assert.AreEqual(Certificates.PKCS_8.Version.v1, KeyInfo.version);
			Assert.AreEqual(Certificates.PKCS_1._DefinedValues.rsaEncryption, KeyInfo.privateKeyAlgorithm.algorithm);

			using RSA Key = RSA.Create();
			Key.ImportPkcs8PrivateKey(PrivateKeyInfo, out int NrRead);

			Assert.AreEqual(PrivateKeyInfo.Length, NrRead);
			AssertSameKey(leafKey, Key);
		}

		private static void AssertCertificateBag(SafeBag Bag, X509Certificate2 Certificate, byte[] LocalKeyId,
			string FriendlyName)
		{
			Assert.AreEqual(new ObjectId(Certificates.PKCS_12._DefinedValues.bagtypes, 3), Bag.bagId);

			CertBag CertBag = CertBag.Create(new AsnReader(Bag._rawbagValue, AsnEncodingRules.DER));

			Assert.AreEqual(new ObjectId(Certificates.PKCS_9._DefinedValues.certTypes, 1), CertBag.certId);

			byte[] Encoded = new AsnReader(CertBag._rawcertValue, AsnEncodingRules.DER).ReadOctetString();

			Assert.IsTrue(Encoded.AsSpan().SequenceEqual(Certificate.RawData));

			AssertAttributes(Bag, LocalKeyId, FriendlyName);
		}

		private static void AssertAttributes(SafeBag Bag, byte[] LocalKeyId, string FriendlyName)
		{
			byte[] FoundLocalKeyId = null;
			string FoundFriendlyName = null;

			foreach (PKCS12Attribute Attribute in Bag.bagAttributes ?? [])
			{
				Assert.AreEqual(1, Attribute._rawattrValues.Length);

				AsnReader Reader = new(Attribute._rawattrValues[0], AsnEncodingRules.DER);

				if (Attribute.attrId.Equals(Certificates.PKCS_9._DefinedValues.pkcs_9_at_localKeyId))
					FoundLocalKeyId = Reader.ReadOctetString();
				else if (Attribute.attrId.Equals(Certificates.PKCS_9._DefinedValues.pkcs_9_at_friendlyName))
					FoundFriendlyName = Reader.ReadCharacterString(UniversalTagNumber.BMPString);
				else
					Assert.Fail("Unexpected attribute: " + Attribute.attrId.ToString());
			}

			if (LocalKeyId is null)
				Assert.IsNull(FoundLocalKeyId);
			else
				Assert.IsTrue(LocalKeyId.AsSpan().SequenceEqual(FoundLocalKeyId));

			Assert.AreEqual(FriendlyName, FoundFriendlyName);
		}

		[TestMethod]
		public void PFX_Test_09_DotNet_Decrypts_Key_Aes256Sha256()
		{
			AssertDotNetDecryptsKey(PfxEncryption.Aes256Sha256);
		}

		[TestMethod]
		public void PFX_Test_10_DotNet_Decrypts_Key_TripleDesSha1()
		{
			AssertDotNetDecryptsKey(PfxEncryption.TripleDesSha1);
		}

		private static void AssertDotNetDecryptsKey(PfxEncryption Encryption)
		{
			// The EncryptedPrivateKeyInfo in a pkcs8ShroudedKeyBag is decrypted by .NET.

			PfxEncoder Encoder = new(password, Encryption);
			Encoder.AddPrivateKey(new RsaSha256(leafKey), leaf.GetCertHash());

			PFX Decoded = Decode(Encoder.Encode());
			Certificates.PKCS_7.ContentInfo[] Contents = DecodeAuthenticatedSafe(GetAuthenticatedSafe(Decoded));

			Assert.AreEqual(1, Contents.Length);

			SafeBag[] Bags = DecodeSafeContents(new AsnReader(Contents[0]._rawcontent, AsnEncodingRules.DER).ReadOctetString());

			Assert.AreEqual(1, Bags.Length);

			using RSA Key = RSA.Create();
			Key.ImportEncryptedPkcs8PrivateKey(password, Bags[0]._rawbagValue, out int NrRead);

			Assert.AreEqual(Bags[0]._rawbagValue.Length, NrRead);
			AssertSameKey(leafKey, Key);
		}

		[TestMethod]
		public async Task PFX_Test_11_Tls_Aes256Sha256()
		{
			await AssertTlsHandshake(PfxEncryption.Aes256Sha256);
		}

		[TestMethod]
		public async Task PFX_Test_12_Tls_TripleDesSha1()
		{
			await AssertTlsHandshake(PfxEncryption.TripleDesSha1);
		}

		private static async Task AssertTlsHandshake(PfxEncryption Encryption)
		{
			byte[] Pfx = CreatePfx(Encryption, leafKey, leaf, ca);

			// On Windows, SChannel requires the private key of a server certificate to be
			// stored in a key container. Default key storage flags are used.

			using X509Certificate2 ServerCertificate = new(Pfx, password);
			TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			try
			{
				int Port = ((IPEndPoint)Listener.LocalEndpoint).Port;
				byte[] Message = Encoding.UTF8.GetBytes("Hello World.");

				Task<byte[]> ServerTask = Task.Run(async () =>
				{
					using TcpClient Client = await Listener.AcceptTcpClientAsync();
					using SslStream Server = new(Client.GetStream(), false);

					await Server.AuthenticateAsServerAsync(new SslServerAuthenticationOptions()
					{
						ServerCertificate = ServerCertificate,
						ClientCertificateRequired = false,
						CertificateRevocationCheckMode = X509RevocationMode.NoCheck
					});

					byte[] Received = new byte[Message.Length];
					await Server.ReadExactlyAsync(Received);
					await Server.WriteAsync(Received);
					await Server.FlushAsync();

					return Received;
				});

				using TcpClient Client = new();
				await Client.ConnectAsync(IPAddress.Loopback, Port);

				bool ChainValid = false;

				using SslStream ClientStream = new(Client.GetStream(), false,
					(Sender, Certificate, Chain, Errors) =>
					{
						if ((Errors & SslPolicyErrors.RemoteCertificateNameMismatch) != 0 ||
							Certificate is null)
						{
							return false;
						}

						using X509Certificate2 Received = new(Certificate);
						using X509Chain CustomChain = new();

						CustomChain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
						CustomChain.ChainPolicy.CustomTrustStore.Add(ca);
						CustomChain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;

						ChainValid = CustomChain.Build(Received) && Received.Thumbprint == leaf.Thumbprint;

						return ChainValid;
					});

				await ClientStream.AuthenticateAsClientAsync(friendlyName).WaitAsync(TimeSpan.FromSeconds(30));
				await ClientStream.WriteAsync(Message);
				await ClientStream.FlushAsync();

				byte[] Echo = new byte[Message.Length];
				await ClientStream.ReadExactlyAsync(Echo).AsTask().WaitAsync(TimeSpan.FromSeconds(30));

				byte[] ReceivedByServer = await ServerTask.WaitAsync(TimeSpan.FromSeconds(30));

				Assert.IsTrue(ChainValid);
				Assert.IsTrue(Message.AsSpan().SequenceEqual(Echo));
				Assert.IsTrue(Message.AsSpan().SequenceEqual(ReceivedByServer));
			}
			finally
			{
				Listener.Stop();
			}
		}

		[TestMethod]
		public void PFX_Test_13_RSACryptoServiceProvider()
		{
			// Same type of key as used by the IoT Gateway.

			using RSACryptoServiceProvider Key = new(2048);
			using X509Certificate2 Certificate = CreateServerCertificate(Key, ca, caKey);
			byte[] Pfx = CreatePfx(PfxEncryption.Aes256Sha256, Key, Certificate, ca);

			using X509Certificate2 Loaded = new(Pfx, password, X509KeyStorageFlags.EphemeralKeySet);

			Assert.IsTrue(Loaded.HasPrivateKey);
			Assert.AreEqual(Certificate.Thumbprint, Loaded.Thumbprint);

			AssertPrivateKey(Loaded, Certificate);
		}

		[TestMethod]
		public void PFX_Test_14_Decode_DotNet_Pfx()
		{
			// The message authentication code, encrypted certificates and shrouded key of a
			// PFX file generated by .NET (or the operating system) are verified and decrypted
			// using the key derivation and password-based encryption implemented by the
			// library.

			using X509Certificate2 WithKey = leaf.CopyWithPrivateKey(leafKey);
			byte[] Pfx = WithKey.Export(X509ContentType.Pkcs12, password);
			PFX Decoded = Decode(Pfx, AsnEncodingRules.BER);
			byte[] AuthSafe = GetAuthenticatedSafe(Decoded);
			HashFunction MacFunction;

			if (Decoded.macData.mac.digestAlgorithm.algorithm.Equals(Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha1))
				MacFunction = HashFunction.SHA1;
			else if (Decoded.macData.mac.digestAlgorithm.algorithm.Equals(Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha256))
				MacFunction = HashFunction.SHA256;
			else
			{
				Assert.Inconclusive("MAC algorithm not supported by test: " + Decoded.macData.mac.digestAlgorithm.algorithm.ToString());
				return;
			}

			byte[] Mac = PfxEncoder.ComputeMac(MacFunction, password, Decoded.macData.macSalt,
				(int)(Decoded.macData.iterations ?? 1), AuthSafe);

			Assert.IsTrue(Mac.AsSpan().SequenceEqual(Decoded.macData.mac.digest));

			int NrKeys = 0;
			int NrCertificates = 0;

			foreach (Certificates.PKCS_7.ContentInfo Content in DecodeAuthenticatedSafe(AuthSafe))
			{
				byte[] SafeContents;

				if (Content.contentType.Equals(Certificates.PKCS_7._DefinedValues.data))
					SafeContents = new AsnReader(Content._rawcontent, AsnEncodingRules.BER).ReadOctetString();
				else if (Content.contentType.Equals(Certificates.PKCS_7._DefinedValues.encryptedData))
				{
					Certificates.PKCS_7.EncryptedContentInfo EncryptedContent = Certificates.PKCS_7.EncryptedData.Create(
						new AsnReader(Content._rawcontent, AsnEncodingRules.BER)).encryptedContentInfo;

					SafeContents = Decrypt(EncryptedContent.contentEncryptionAlgorithm.algorithm,
						EncryptedContent.contentEncryptionAlgorithm._rawparameters, EncryptedContent.encryptedContent);
				}
				else
				{
					Assert.Fail("Unexpected content type: " + Content.contentType.ToString());
					continue;
				}

				foreach (SafeBag Bag in DecodeSafeContents(SafeContents))
				{
					if (Bag.bagId.Equals(new ObjectId(Certificates.PKCS_12._DefinedValues.bagtypes, 2)))     // pkcs8ShroudedKeyBag
					{
						Certificates.PKCS_8.EncryptedPrivateKeyInfo EncryptedKey = Certificates.PKCS_8.EncryptedPrivateKeyInfo.Create(
							new AsnReader(Bag._rawbagValue, AsnEncodingRules.BER));

						byte[] PrivateKeyInfo = Decrypt(EncryptedKey.encryptionAlgorithm.algorithm,
							EncryptedKey.encryptionAlgorithm._rawparameters, EncryptedKey.encryptedData);

						using RSA Key = RSA.Create();
						Key.ImportPkcs8PrivateKey(PrivateKeyInfo, out _);

						AssertSameKey(leafKey, Key);
						NrKeys++;
					}
					else if (Bag.bagId.Equals(new ObjectId(Certificates.PKCS_12._DefinedValues.bagtypes, 3)))    // certBag
					{
						CertBag CertBag = CertBag.Create(new AsnReader(Bag._rawbagValue, AsnEncodingRules.BER));
						byte[] Encoded = new AsnReader(CertBag._rawcertValue, AsnEncodingRules.BER).ReadOctetString();

						Assert.IsTrue(Encoded.AsSpan().SequenceEqual(leaf.RawData));
						NrCertificates++;
					}
				}
			}

			Assert.AreEqual(1, NrKeys);
			Assert.AreEqual(1, NrCertificates);
		}

		private static byte[] Decrypt(ObjectId Algorithm, byte[] Parameters, byte[] CipherText)
		{
			Assert.IsTrue(PasswordEncryption.TryCreate(Algorithm, password, PfxEncoder.DefaultIterations,
				out IPasswordEncryption Protection), "Algorithm not supported: " + Algorithm.ToString());

			return Protection.Decrypt(CipherText, Parameters);
		}

		[TestMethod]
		public void PFX_Test_15_Password_Encryption_Aes256()
		{
			AssertPasswordEncryption(new Pbes2Aes256Cbc(password, 1000), new Pbes2Aes256Cbc("Wrong", 1000));
		}

		[TestMethod]
		public void PFX_Test_16_Password_Encryption_TripleDes()
		{
			AssertPasswordEncryption(new PbeWithShaAnd3KeyTripleDesCbc(password, 1000),
				new PbeWithShaAnd3KeyTripleDesCbc("Wrong", 1000));
		}

		private static void AssertPasswordEncryption(IPasswordEncryption Encryption, IPasswordEncryption WrongPassword)
		{
			byte[] PlainText = Encoding.UTF8.GetBytes("Hello World. This text is longer than a single cipher block.");
			byte[] CipherText1 = Encryption.Encrypt(PlainText, out byte[] Parameters1);
			byte[] CipherText2 = Encryption.Encrypt(PlainText, out byte[] Parameters2);

			// New salts (and initialization vectors) are generated for each encryption.

			Assert.IsFalse(Parameters1.AsSpan().SequenceEqual(Parameters2));
			Assert.IsFalse(CipherText1.AsSpan().SequenceEqual(CipherText2));
			Assert.IsFalse(CipherText1.AsSpan().IndexOf(PlainText.AsSpan(0, 8)) >= 0);

			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(Encryption.Decrypt(CipherText1, Parameters1)));
			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(Encryption.Decrypt(CipherText2, Parameters2)));

			try
			{
				byte[] Decrypted = WrongPassword.Decrypt(CipherText1, Parameters1);
				Assert.IsFalse(PlainText.AsSpan().SequenceEqual(Decrypted));
			}
			catch (CryptographicException)
			{
				// Invalid padding: Expected, in most cases, when using the wrong password.
			}
		}

		[TestMethod]
		[DataRow(HashFunction.SHA1, "smeg", "0A58CF64530D823F", 1, PfxEncoder.KeyMaterial, "8AAAE6297B6CB04642AB5B077851284EB7128F1A2A7FBCA3")]
		[DataRow(HashFunction.SHA1, "smeg", "0A58CF64530D823F", 1, PfxEncoder.InitializationVector, "79993DFE048D3B76")]
		[DataRow(HashFunction.SHA1, "smeg", "3D83C0E4546AC140", 1, PfxEncoder.IntegrityKey, "8D967D88F6CAA9D714800AB3D48051D63F73A312")]
		[DataRow(HashFunction.SHA1, "queeg", "05DEC959ACFF72F7", 1000, PfxEncoder.KeyMaterial, "ED2034E36328830FF09DF1E1A07DD357185DAC0D4F9EB3D4")]
		[DataRow(HashFunction.SHA1, "queeg", "05DEC959ACFF72F7", 1000, PfxEncoder.InitializationVector, "11DEDAD7758D4860")]
		[DataRow(HashFunction.SHA1, "queeg", "1682C0FC5B3F7EC5", 1000, PfxEncoder.IntegrityKey, "022DB40D747DA404972B3144296BA4B80A96B1F3")]
		[DataRow(HashFunction.SHA1, password, "0A58CF64530D823F", 2048, PfxEncoder.KeyMaterial, "10AE5AC9E092A4346615FF092A66AE23A55FC001AB40E6B8")]
		[DataRow(HashFunction.SHA256, password, "9A1F4C2B7D3E8F60A1B2C3D4E5F60718", 2048, PfxEncoder.IntegrityKey, "7FEF4F1BAF92B825BB8FF396A9CC131A53CE94CB28B67129E15C77A0BDC266BA")]
		[DataRow(HashFunction.SHA256, password, "9A1F4C2B7D3E8F60A1B2C3D4E5F60718", 2048, PfxEncoder.KeyMaterial, "0D0F141A27DE9611971281B3E8DEC73228861F8C96CCAF3531AD24F2BD9C426017D331E163208D50A6EC7CB457FB041D")]
		[DataRow(HashFunction.SHA512, password, "0123456789ABCDEF", 1000, PfxEncoder.KeyMaterial, "8AB7AE53CEED07D2A5DD5B5D320F1B197AC66DD8A4175E090B79A0221D6C499C1C1724316CBF8787A2B401B7E652F3464DDB97379D7EFCDA55F3D496271A143A96A807041BE6D7AB1553466224547CC4")]
		public void PFX_Test_17_Key_Derivation(HashFunction HashFunction, string Password, string Salt,
			int Iterations, byte Purpose, string Expected)
		{
			byte[] ExpectedBin = Convert.FromHexString(Expected);
			byte[] Result = PfxEncoder.DeriveKey(HashFunction, PfxEncoder.FormatPassword(Password),
				Convert.FromHexString(Salt), Iterations, Purpose, ExpectedBin.Length);

			Assert.AreEqual(Expected, Convert.ToHexString(Result));
		}

		[TestMethod]
		public void PFX_Test_18_Format_Password()
		{
			Assert.AreEqual("0073006D006500670000", Convert.ToHexString(PfxEncoder.FormatPassword("smeg")));
			Assert.AreEqual("0000", Convert.ToHexString(PfxEncoder.FormatPassword(string.Empty)));
		}

		[TestMethod]
		[DataRow(16, HashFunction.SHA1)]
		[DataRow(16, HashFunction.SHA256)]
		[DataRow(16, HashFunction.SHA384)]
		[DataRow(16, HashFunction.SHA512)]
		[DataRow(24, HashFunction.SHA1)]
		[DataRow(24, HashFunction.SHA256)]
		[DataRow(24, HashFunction.SHA384)]
		[DataRow(24, HashFunction.SHA512)]
		[DataRow(32, HashFunction.SHA1)]
		[DataRow(32, HashFunction.SHA256)]
		[DataRow(32, HashFunction.SHA384)]
		[DataRow(32, HashFunction.SHA512)]
		public void PFX_Test_19_Pbes2(int KeySize, HashFunction PseudoRandomFunction)
		{
			Pbes2 Encryption = CreatePbes2(password, KeySize, PseudoRandomFunction);

			Assert.AreEqual(Certificates.PKCS5v2_1._DefinedValues.id_PBES2.Oid, Encryption.AlgorithmOID);
			Assert.AreEqual(KeySize, Encryption.KeySize);
			Assert.AreEqual(PseudoRandomFunction, Encryption.PseudoRandomFunction);

			AssertPasswordEncryption(Encryption, CreatePbes2("Wrong", KeySize, PseudoRandomFunction));
			AssertPbes2Parameters(Encryption);
			AssertDotNetDecrypts(Encryption);

			// New instances use the same encryption scheme and pseudo-random function.

			Pbes2 Created = (Pbes2)Encryption.Create(password, 2000);

			Assert.IsInstanceOfType(Created, Encryption.GetType());
			Assert.AreEqual(2000, Created.Iterations);
			Assert.AreEqual(KeySize, Created.KeySize);
			Assert.AreEqual(PseudoRandomFunction, Created.PseudoRandomFunction);
		}

		private static Pbes2 CreatePbes2(string Password, int KeySize, HashFunction PseudoRandomFunction)
		{
			return KeySize switch
			{
				16 => new Pbes2Aes128Cbc(Password, 1000, PseudoRandomFunction),
				24 => new Pbes2Aes192Cbc(Password, 1000, PseudoRandomFunction),
				32 => new Pbes2Aes256Cbc(Password, 1000, PseudoRandomFunction),
				_ => throw new ArgumentException("Key size not supported.", nameof(KeySize))
			};
		}

		private static void AssertPbes2Parameters(Pbes2 Encryption)
		{
			Encryption.Encrypt(Encoding.UTF8.GetBytes("Hello World."), out byte[] Parameters);

			Certificates.PKCS5v2_1.PBES2_params Params = Certificates.PKCS5v2_1.PBES2_params.Create(
				new AsnReader(Parameters, AsnEncodingRules.DER));

			// Encoding of decoded structure is identical.

			Assert.IsTrue(Parameters.AsSpan().SequenceEqual(CertificateRequestTests.Encode(Params)));

			Assert.AreEqual(Certificates.PKCS5v2_1._DefinedValues.id_PBKDF2, Params.keyDerivationFunc.algorithm);
			Assert.AreEqual(Encryption.EncryptionSchemeOID, Params.encryptionScheme.algorithm.Oid);
			Assert.AreEqual(Pbes2.IvSize, new AsnReader(Params.encryptionScheme._rawparameters,
				AsnEncodingRules.DER).ReadOctetString().Length);

			Certificates.PKCS5v2_1.PBKDF2_params KdfParams = Certificates.PKCS5v2_1.PBKDF2_params.Create(
				new AsnReader(Params.keyDerivationFunc._rawparameters, AsnEncodingRules.DER));

			Assert.AreEqual(Certificates.PKCS5v2_1.PBKDF2_params.saltChoice._Options.specified, KdfParams.salt._choice);
			Assert.AreEqual(Pbes2.SaltSize, KdfParams.salt.specified.Length);
			Assert.AreEqual(Encryption.Iterations, (int)KdfParams.iterationCount);
			Assert.IsNull(KdfParams.keyLength);

			// HMAC-SHA1 is the default pseudo-random function, and is omitted (§A.2, RFC 8018).

			if (Encryption.PseudoRandomFunction == HashFunction.SHA1)
				Assert.IsNull(KdfParams.prf);
			else
				Assert.AreEqual(GetPseudoRandomFunctionOID(Encryption.PseudoRandomFunction), KdfParams.prf.algorithm);
		}

		private static ObjectId GetPseudoRandomFunctionOID(HashFunction HashFunction)
		{
			return HashFunction switch
			{
				HashFunction.SHA1 => Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA1,
				HashFunction.SHA256 => Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256,
				HashFunction.SHA384 => Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA384,
				HashFunction.SHA512 => Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA512,
				_ => throw new ArgumentException("Hash function not supported.", nameof(HashFunction))
			};
		}

		private static void AssertDotNetDecrypts(IPasswordEncryption Encryption)
		{
			// A private key encrypted by the library is decrypted by .NET.

			byte[] PrivateKeyInfo = PfxEncoder.EncodePrivateKeyInfo(new RsaSha256(leafKey));
			byte[] EncryptedKey = Encryption.Encrypt(PrivateKeyInfo, out byte[] Parameters);
			byte[] EncryptedPrivateKeyInfo = CertificateRequestTests.Encode(new Certificates.PKCS_8.EncryptedPrivateKeyInfo()
			{
				encryptionAlgorithm = new Certificates.PKCS5v2_1.AlgorithmIdentifier()
				{
					algorithm = new ObjectId(Encryption.AlgorithmOID),
					_rawparameters = Parameters
				},
				encryptedData = EncryptedKey
			});

			using RSA Key = RSA.Create();
			Key.ImportEncryptedPkcs8PrivateKey(password, EncryptedPrivateKeyInfo, out int NrRead);

			Assert.AreEqual(EncryptedPrivateKeyInfo.Length, NrRead);
			AssertSameKey(leafKey, Key);
		}

		[TestMethod]
		[DataRow("1.2.840.113549.1.12.1.3", typeof(PbeWithShaAnd3KeyTripleDesCbc), 24)]
		[DataRow("1.2.840.113549.1.12.1.4", typeof(PbeWithShaAnd2KeyTripleDesCbc), 16)]
		[DataRow("1.2.840.113549.1.12.1.5", typeof(PbeWithShaAnd128BitRc2Cbc), 16)]
		[DataRow("1.2.840.113549.1.12.1.6", typeof(PbeWithShaAnd40BitRc2Cbc), 5)]
		public void PFX_Test_20_Pbe_Pkcs12(string AlgorithmOID, Type ExpectedType, int KeySize)
		{
			Assert.IsTrue(PasswordEncryption.TryCreate(new ObjectId(AlgorithmOID), password, 1000, out IPasswordEncryption Encryption));
			Assert.IsTrue(PasswordEncryption.TryCreate(new ObjectId(AlgorithmOID), "Wrong", 1000, out IPasswordEncryption WrongPassword));

			Assert.IsInstanceOfType(Encryption, ExpectedType);
			Assert.AreEqual(AlgorithmOID, Encryption.AlgorithmOID);
			Assert.AreEqual(1000, Encryption.Iterations);
			Assert.AreEqual(KeySize, ((PbePkcs12)Encryption).KeySize);
			Assert.AreEqual(8, ((PbePkcs12)Encryption).IvSize);

			AssertPasswordEncryption(Encryption, WrongPassword);
			AssertDotNetDecrypts(Encryption);
		}

		[TestMethod]
		[DataRow(PbeEncryptionAlgorithm.TripleDes3KeyPkcs12, "SHA1")]
		[DataRow(PbeEncryptionAlgorithm.Aes128Cbc, "SHA1")]
		[DataRow(PbeEncryptionAlgorithm.Aes128Cbc, "SHA256")]
		[DataRow(PbeEncryptionAlgorithm.Aes128Cbc, "SHA384")]
		[DataRow(PbeEncryptionAlgorithm.Aes128Cbc, "SHA512")]
		[DataRow(PbeEncryptionAlgorithm.Aes192Cbc, "SHA1")]
		[DataRow(PbeEncryptionAlgorithm.Aes192Cbc, "SHA256")]
		[DataRow(PbeEncryptionAlgorithm.Aes192Cbc, "SHA384")]
		[DataRow(PbeEncryptionAlgorithm.Aes192Cbc, "SHA512")]
		[DataRow(PbeEncryptionAlgorithm.Aes256Cbc, "SHA1")]
		[DataRow(PbeEncryptionAlgorithm.Aes256Cbc, "SHA256")]
		[DataRow(PbeEncryptionAlgorithm.Aes256Cbc, "SHA384")]
		[DataRow(PbeEncryptionAlgorithm.Aes256Cbc, "SHA512")]
		public void PFX_Test_21_Decrypt_DotNet_Key(PbeEncryptionAlgorithm Algorithm, string HashAlgorithm)
		{
			// A private key encrypted by .NET is decrypted by the library.

			byte[] Encrypted = leafKey.ExportEncryptedPkcs8PrivateKey(password,
				new PbeParameters(Algorithm, new HashAlgorithmName(HashAlgorithm), 1000));
			Certificates.PKCS_8.EncryptedPrivateKeyInfo EncryptedKey = Certificates.PKCS_8.EncryptedPrivateKeyInfo.Create(
				new AsnReader(Encrypted, AsnEncodingRules.DER));

			byte[] PrivateKeyInfo = Decrypt(EncryptedKey.encryptionAlgorithm.algorithm,
				EncryptedKey.encryptionAlgorithm._rawparameters, EncryptedKey.encryptedData);

			using RSA Key = RSA.Create();
			Key.ImportPkcs8PrivateKey(PrivateKeyInfo, out int NrRead);

			Assert.AreEqual(PrivateKeyInfo.Length, NrRead);
			AssertSameKey(leafKey, Key);
		}

		[TestMethod]
		public void PFX_Test_22_Unsupported_Algorithms()
		{
			// RC4 is not available in .NET. PBES1 (§6.1, RFC 8018) uses DES or RC2 with 56- or
			// 64-bit keys, and MD2, MD5 or SHA-1.

			Assert.IsFalse(PasswordEncryption.TryCreate(Certificates.PKCS_12._DefinedValues.pbeWithSHAAnd128BitRC4, password, 1000, out _));
			Assert.IsFalse(PasswordEncryption.TryCreate(Certificates.PKCS_12._DefinedValues.pbeWithSHAAnd40BitRC4, password, 1000, out _));
			Assert.IsFalse(PasswordEncryption.TryCreate(Certificates.PKCS5v2_1._DefinedValues.pbeWithMD5AndDES_CBC, password, 1000, out _));
			Assert.IsFalse(PasswordEncryption.TryCreate(Certificates.PKCS5v2_1._DefinedValues.pbeWithSHA1AndDES_CBC, password, 1000, out _));
			Assert.IsFalse(PasswordEncryption.TryCreate(null, password, 1000, out _));

			Assert.Throws<NotSupportedException>(() => new Pbes2Aes256Cbc(password, 1000, HashFunction.MD5));

			// PBES2 parameters referring to algorithms not supported, or inconsistent with the
			// encryption scheme.

			Pbes2 Encryption = new Pbes2Aes256Cbc(password, 1000);
			byte[] CipherText = Encryption.Encrypt(Encoding.UTF8.GetBytes("Hello World."), out _);

			Assert.Throws<NotSupportedException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA224,
					Certificates.PKCS5v2_1._DefinedValues.aes256_CBC_PAD, null, Pbes2.IvSize));
			});

			Assert.Throws<NotSupportedException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256,
					Certificates.PKCS5v2_1._DefinedValues.des_EDE3_CBC, null, 8));
			});

			Assert.Throws<NotSupportedException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256,
					Certificates.PKCS5v2_1._DefinedValues.aes256_CBC_PAD, 16, Pbes2.IvSize));
			});

			Assert.Throws<CryptographicException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256,
					Certificates.PKCS5v2_1._DefinedValues.aes256_CBC_PAD, null, 8));
			});
		}

		private static byte[] EncodePbes2Parameters(ObjectId PseudoRandomFunction, ObjectId EncryptionScheme,
			int? KeyLength, int IvSize)
		{
			AsnWriter Writer = new(AsnEncodingRules.DER);
			Writer.WriteOctetString(new byte[IvSize]);

			return CertificateRequestTests.Encode(new Certificates.PKCS5v2_1.PBES2_params()
			{
				keyDerivationFunc = new Certificates.PKCS5v2_1.AlgorithmIdentifier()
				{
					algorithm = Certificates.PKCS5v2_1._DefinedValues.id_PBKDF2,
					parameters = new Certificates.PKCS5v2_1.PBKDF2_params()
					{
						salt = new Certificates.PKCS5v2_1.PBKDF2_params.saltChoice()
						{
							_choice = Certificates.PKCS5v2_1.PBKDF2_params.saltChoice._Options.specified,
							specified = new byte[Pbes2.SaltSize]
						},
						iterationCount = 1000,
						keyLength = KeyLength,
						prf = new Certificates.PKCS5v2_1.AlgorithmIdentifier()
						{
							algorithm = PseudoRandomFunction,
							_rawparameters = Construct.EncodeAny(DBNull.Value)
						}
					}
				},
				encryptionScheme = new Certificates.PKCS5v2_1.AlgorithmIdentifier()
				{
					algorithm = EncryptionScheme,
					_rawparameters = Writer.Encode()
				}
			});
		}

		[TestMethod]
		[DataRow("1.2.840.113549.1.5.13", typeof(Pbes2Aes256Cbc))]
		[DataRow("1.2.840.113549.1.12.1.3", typeof(PbeWithShaAnd3KeyTripleDesCbc))]
		[DataRow("1.2.840.113549.1.12.1.4", typeof(PbeWithShaAnd2KeyTripleDesCbc))]
		[DataRow("1.2.840.113549.1.12.1.5", typeof(PbeWithShaAnd128BitRc2Cbc))]
		[DataRow("1.2.840.113549.1.12.1.6", typeof(PbeWithShaAnd40BitRc2Cbc))]
		public void PFX_Test_23_Find_By_Oid(string AlgorithmOID, Type ExpectedType)
		{
			// Algorithms are found by Object Identifier, using the inventory of types. Of the
			// PBES2 algorithms, the one using AES-256 is preferred. Algorithms not supported by
			// the operating system are not found.

			ObjectId Oid = new(AlgorithmOID);
			IPasswordEncryption Expected = (IPasswordEncryption)Activator.CreateInstance(ExpectedType, password, 1000);
			IPasswordEncryption Algorithm = Types.FindBest<IPasswordEncryption, ObjectId>(Oid);

			if (!Expected.SupportedByOS)
			{
				Assert.IsNull(Algorithm);
				Assert.IsFalse(PasswordEncryption.TryCreate(Oid, password, 1000, out _));
				return;
			}

			Assert.IsInstanceOfType(Algorithm, ExpectedType);
			Assert.AreEqual(AlgorithmOID, Algorithm.AlgorithmOID);

			Assert.IsTrue(PasswordEncryption.TryCreate(Oid, password, 1000, out IPasswordEncryption Encryption));
			Assert.IsInstanceOfType(Encryption, ExpectedType);
			Assert.AreEqual(1000, Encryption.Iterations);

			// Data encrypted by the algorithm found is decrypted by an algorithm created
			// directly, and vice versa.

			byte[] PlainText = Encoding.UTF8.GetBytes("Hello World.");
			byte[] CipherText = Encryption.Encrypt(PlainText, out byte[] Parameters);

			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(Expected.Decrypt(CipherText, Parameters)));

			CipherText = Expected.Encrypt(PlainText, out Parameters);

			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(Encryption.Decrypt(CipherText, Parameters)));
		}

		[TestMethod]
		public void PFX_Test_24_Instantiate_Algorithms()
		{
			// The inventory of types instantiates all algorithms, when finding algorithms by
			// Object Identifier, also when decoding values of other identifiable types. Each
			// algorithm creates new instances of the same algorithm.

			int NrAlgorithms = 0;

			foreach (Type T in Types.GetTypesImplementingInterface(typeof(IPasswordEncryption)))
			{
				if (T.IsAbstract || T.IsInterface)
					continue;

				IPasswordEncryption Prototype = (IPasswordEncryption)Types.Instantiate(T);
				IPasswordEncryption Encryption = Prototype.Create(password, 1000);

				Assert.IsInstanceOfType(Encryption, T);
				Assert.AreEqual(Prototype.AlgorithmOID, Encryption.AlgorithmOID);
				Assert.AreEqual(1000, Encryption.Iterations);

				// The algorithm supports its own Object Identity, if supported by the operating
				// system.

				Assert.AreEqual(Grade.NotAtAll, Prototype.Supports(null));
				Assert.AreEqual(Grade.NotAtAll, Prototype.Supports(new ObjectId("2.999")));
				Assert.AreEqual(Prototype.SupportedByOS,
					Prototype.Supports(new ObjectId(Prototype.AlgorithmOID)) > Grade.NotAtAll);

				// Algorithm parameters are not decoded into objects.

				Encryption.Encrypt(Encoding.UTF8.GetBytes("Hello World."), out byte[] Parameters);
				Assert.IsNull(Prototype.CreateInstance(new AsnReader(Parameters, AsnEncodingRules.DER)));

				AssertPasswordEncryption(Encryption, Prototype.Create("Wrong", 1000));
				NrAlgorithms++;
			}

			Assert.IsTrue(NrAlgorithms >= 7, NrAlgorithms.ToString());
		}

		[TestMethod]
		[DataRow(PfxEncryption.Aes256Sha256)]
		[DataRow(PfxEncryption.TripleDesSha1)]
		public void PFX_Test_25_Supported_By_OS(PfxEncryption Encryption)
		{
			PfxEncoder Encoder = new(password, Encryption);

			Assert.AreEqual(Encoder.CreatePasswordEncryption().SupportedByOS, Encoder.SupportedByOS);

			if (Encryption == PfxEncryption.Aes256Sha256)
			{
				// PBES2 is supported by Windows Server 2019 (Windows 10, version 1809) and
				// later versions of Windows, and by other operating systems.

				Assert.AreEqual(!OperatingSystem.IsWindows() || OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763),
					Encoder.SupportedByOS);
			}
			else
				Assert.IsTrue(Encoder.SupportedByOS);

			// Containers expected to be supported by the operating system can be loaded.

			if (Encoder.SupportedByOS)
				AssertLoad(Encryption);
		}

		[TestMethod]
		public void PFX_Test_26_Algorithms_From_Other_Libraries()
		{
			// Other libraries can add support for more algorithms. Algorithms not supported by
			// the operating system are not selected, even if their Object Identifiers match.

			Assert.IsTrue(PasswordEncryption.TryCreate(new ObjectId(ExamplePasswordEncryption.ExampleOid),
				password, 1000, out IPasswordEncryption Encryption));
			Assert.IsInstanceOfType(Encryption, typeof(ExamplePasswordEncryption));

			AssertPasswordEncryption(Encryption, new ExamplePasswordEncryption("Wrong", 1000));

			ObjectId Unsupported = new(UnsupportedPasswordEncryption.UnsupportedOid);

			Assert.AreEqual(Grade.NotAtAll, new UnsupportedPasswordEncryption().Supports(Unsupported));
			Assert.IsNull(Types.FindBest<IPasswordEncryption, ObjectId>(Unsupported));
			Assert.IsFalse(PasswordEncryption.TryCreate(Unsupported, password, 1000, out _));
		}

		[TestMethod]
		public void PFX_Test_27_Decode_Algorithm_Parameters()
		{
			// Password-based encryption algorithms are identifiable types, and are candidates
			// when values of other identifiable types are decoded by Object Identifier.
			// Parameters of PBES2 are still decoded using the type generated from the ASN.1
			// definitions. Parameters of PKCS#12 algorithms, which have no such type, remain
			// encoded.

			new Pbes2Aes256Cbc(password, 1000).Encrypt(Encoding.UTF8.GetBytes("Hello World."),
				out byte[] Parameters);

			Certificates.PKIX1Explicit88.AlgorithmIdentifier Decoded = AssertDecodeAlgorithmIdentifier(
				Certificates.PKCS5v2_1._DefinedValues.id_PBES2, Parameters);

			Assert.IsInstanceOfType(Decoded.parameters, typeof(Certificates.PKCS5v2_1.PBES2_params));

			new PbeWithShaAnd3KeyTripleDesCbc(password, 1000).Encrypt(Encoding.UTF8.GetBytes("Hello World."),
				out Parameters);

			Decoded = AssertDecodeAlgorithmIdentifier(
				Certificates.PKCS_12._DefinedValues.pbeWithSHAAnd3_KeyTripleDES_CBC, Parameters);

			Assert.IsNull(Decoded.parameters);
		}

		private static Certificates.PKIX1Explicit88.AlgorithmIdentifier AssertDecodeAlgorithmIdentifier(
			ObjectId Algorithm, byte[] Parameters)
		{
			byte[] Encoded = CertificateRequestTests.Encode(new Certificates.PKIX1Explicit88.AlgorithmIdentifier()
			{
				algorithm = Algorithm,
				_rawparameters = Parameters
			});

			Certificates.PKIX1Explicit88.AlgorithmIdentifier Decoded = Certificates.PKIX1Explicit88.AlgorithmIdentifier.Create(
				new AsnReader(Encoded, AsnEncodingRules.DER));

			Assert.AreEqual(Algorithm, Decoded.algorithm);
			Assert.IsTrue(Parameters.AsSpan().SequenceEqual(Decoded._rawparameters));

			// Encoding of decoded structure is identical.

			Assert.IsTrue(Encoded.AsSpan().SequenceEqual(CertificateRequestTests.Encode(Decoded)));

			return Decoded;
		}

		private static byte[] CreatePfx(PfxEncryption Encryption, RSA Key, X509Certificate2 Certificate,
			params X509Certificate2[] Chain)
		{
			PfxEncoder Encoder = new(password, Encryption);
			byte[] LocalKeyId = Certificate.GetCertHash();

			Encoder.AddPrivateKey(new RsaSha256(Key), LocalKeyId, friendlyName);
			Encoder.AddCertificate(Certificate, LocalKeyId, friendlyName);

			foreach (X509Certificate2 Issuer in Chain)
				Encoder.AddCertificate(Issuer);

			return Encoder.Encode();
		}

		private static X509Certificate2 CreateCaCertificate(RSA Key)
		{
			System.Security.Cryptography.X509Certificates.CertificateRequest Request = new(
				"CN=Unit Test CA, O=Example, C=SE", Key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

			Request.CertificateExtensions.Add(new X509BasicConstraintsExtension(true, true, 0, true));
			Request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.KeyCertSign |
				X509KeyUsageFlags.CrlSign, true));
			Request.CertificateExtensions.Add(new X509SubjectKeyIdentifierExtension(Request.PublicKey, false));

			return Request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(30));
		}

		private static X509Certificate2 CreateServerCertificate(RSA Key, X509Certificate2 Issuer, RSA IssuerKey)
		{
			System.Security.Cryptography.X509Certificates.CertificateRequest Request = new(
				"CN=" + friendlyName, Key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			SubjectAlternativeNameBuilder AltNamesBuilder = new();

			AltNamesBuilder.AddDnsName(friendlyName);

			Request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, false));
			Request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature |
				X509KeyUsageFlags.KeyEncipherment, true));
			Request.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(
				[new Oid("1.3.6.1.5.5.7.3.1")], false));
			Request.CertificateExtensions.Add(AltNamesBuilder.Build());

			byte[] SerialNumber = PfxEncoder.GetRandomBytes(16);
			SerialNumber[0] &= 0x7f;

			return Request.Create(Issuer.SubjectName, X509SignatureGenerator.CreateForRSA(IssuerKey,
				RSASignaturePadding.Pkcs1), DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(29),
				SerialNumber);
		}

		private static PFX Decode(byte[] Pfx)
		{
			return Decode(Pfx, AsnEncodingRules.DER);
		}

		private static PFX Decode(byte[] Pfx, AsnEncodingRules Rules)
		{
			AsnReader Reader = new(Pfx, Rules);
			PFX Result = PFX.Create(Reader);

			Assert.IsFalse(Reader.HasData);

			return Result;
		}

		private static byte[] GetAuthenticatedSafe(PFX Pfx)
		{
			return new AsnReader(Pfx.authSafe._rawcontent, AsnEncodingRules.BER).ReadOctetString();
		}

		private static Certificates.PKCS_7.ContentInfo[] DecodeAuthenticatedSafe(byte[] AuthenticatedSafe)
		{
			AsnReader Reader = new AsnReader(AuthenticatedSafe, AsnEncodingRules.BER).ReadSequence();
			List<Certificates.PKCS_7.ContentInfo> Result = [];

			while (Reader.HasData)
				Result.Add(Certificates.PKCS_7.ContentInfo.Create(Reader));

			return [.. Result];
		}

		private static SafeBag[] DecodeSafeContents(byte[] SafeContents)
		{
			AsnReader Reader = new(SafeContents, AsnEncodingRules.BER);
			SafeContentsValue Result = SafeContentsValue.Create(Reader);

			Assert.IsFalse(Reader.HasData);

			return Result.Value;
		}

		private static void AssertSameKey(RSA Expected, RSA Key)
		{
			RSAParameters P1 = Expected.ExportParameters(true);
			RSAParameters P2 = Key.ExportParameters(true);

			Assert.IsTrue(P1.Modulus.AsSpan().SequenceEqual(P2.Modulus));
			Assert.IsTrue(P1.Exponent.AsSpan().SequenceEqual(P2.Exponent));
			Assert.IsTrue(P1.D.AsSpan().SequenceEqual(P2.D));
			Assert.IsTrue(P1.P.AsSpan().SequenceEqual(P2.P));
			Assert.IsTrue(P1.Q.AsSpan().SequenceEqual(P2.Q));
		}
	}
}
