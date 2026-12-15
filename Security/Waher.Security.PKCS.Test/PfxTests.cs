using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS.Certificates.PKCS_12;
using Waher.Security.PKCS.EncryptionSchemes;
using Waher.Security.PKCS.HashAlgorithms;
using Waher.Security.PKCS.Passwords;
using Waher.Security.PKCS.PseudoRandomFunctions;
using Waher.Security.PKCS.SignatureAlgorithms;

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
			AssertLoad(new PfxAes256Sha256());
		}

		[TestMethod]
		public void PFX_Test_02_Load_TripleDesSha1()
		{
			AssertLoad(new PfxTripleDesSha1());
		}

		private static void AssertLoad(IPfxEncryption Encryption)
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
			AssertChain(new PfxAes256Sha256());
		}

		[TestMethod]
		public void PFX_Test_04_Chain_TripleDesSha1()
		{
			AssertChain(new PfxTripleDesSha1());
		}

		private static void AssertChain(IPfxEncryption Encryption)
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
			byte[] Pfx = CreatePfx(new PfxAes256Sha256(), leafKey, leaf, ca);

			Assert.Throws<CryptographicException>(() =>
			{
				using X509Certificate2 Certificate = new(Pfx, password + "x", X509KeyStorageFlags.EphemeralKeySet);
			});
		}

		[TestMethod]
		public void PFX_Test_06_Tampered_Contents()
		{
			byte[] Pfx = CreatePfx(new PfxAes256Sha256(), leafKey, leaf, ca);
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
			AssertStructure(new PfxAes256Sha256(), typeof(Pbes2Aes256Cbc),
				Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha256, 32);
		}

		[TestMethod]
		public void PFX_Test_08_Structure_TripleDesSha1()
		{
			AssertStructure(new PfxTripleDesSha1(), typeof(PbeWithShaAnd3KeyTripleDesCbc),
				Certificates.AlgorithmObjectIdentifiers._DefinedValues.id_sha1, 20);
		}

		private static void AssertStructure(IPfxEncryption Encryption, Type EncryptionType,
			ObjectId MacAlgorithm, int MacSize)
		{
			PfxEncoder Encoder = new(password, Encryption);
			IPasswordEncryption Protection = Encoder.CreatePasswordEncryption();
			byte[] LocalKeyId = leaf.GetCertHash();

			Assert.IsInstanceOfType(Protection, EncryptionType);
			Assert.AreEqual(PfxEncoder.DefaultIterations, Protection.Iterations);
			Assert.AreEqual(MacAlgorithm.Oid, Encoder.MacAlgorithm.AlgorithmOID);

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
			byte[] Mac = PfxEncoder.ComputeMac(Encoder.MacAlgorithm, password, Decoded.macData.macSalt,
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
			AssertDotNetDecryptsKey(new PfxAes256Sha256());
		}

		[TestMethod]
		public void PFX_Test_10_DotNet_Decrypts_Key_TripleDesSha1()
		{
			AssertDotNetDecryptsKey(new PfxTripleDesSha1());
		}

		private static void AssertDotNetDecryptsKey(IPfxEncryption Encryption)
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
			await AssertTlsHandshake(new PfxAes256Sha256());
		}

		[TestMethod]
		public async Task PFX_Test_12_Tls_TripleDesSha1()
		{
			await AssertTlsHandshake(new PfxTripleDesSha1());
		}

		private static async Task AssertTlsHandshake(IPfxEncryption Encryption)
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
			byte[] Pfx = CreatePfx(new PfxAes256Sha256(), Key, Certificate, ca);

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
			ObjectId MacAlgorithmOID = Decoded.macData.mac.digestAlgorithm.algorithm;

			Assert.IsTrue(Primitives.TryFindAlgorithm(MacAlgorithmOID, out IHashAlgorithm MacAlgorithm),
				"MAC algorithm not supported: " + MacAlgorithmOID.ToString());

			byte[] Mac = PfxEncoder.ComputeMac(MacAlgorithm, password, Decoded.macData.macSalt,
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
		[DataRow(typeof(Sha1), "smeg", "0A58CF64530D823F", 1, PfxEncoder.KeyMaterial, "8AAAE6297B6CB04642AB5B077851284EB7128F1A2A7FBCA3")]
		[DataRow(typeof(Sha1), "smeg", "0A58CF64530D823F", 1, PfxEncoder.InitializationVector, "79993DFE048D3B76")]
		[DataRow(typeof(Sha1), "smeg", "3D83C0E4546AC140", 1, PfxEncoder.IntegrityKey, "8D967D88F6CAA9D714800AB3D48051D63F73A312")]
		[DataRow(typeof(Sha1), "queeg", "05DEC959ACFF72F7", 1000, PfxEncoder.KeyMaterial, "ED2034E36328830FF09DF1E1A07DD357185DAC0D4F9EB3D4")]
		[DataRow(typeof(Sha1), "queeg", "05DEC959ACFF72F7", 1000, PfxEncoder.InitializationVector, "11DEDAD7758D4860")]
		[DataRow(typeof(Sha1), "queeg", "1682C0FC5B3F7EC5", 1000, PfxEncoder.IntegrityKey, "022DB40D747DA404972B3144296BA4B80A96B1F3")]
		[DataRow(typeof(Sha1), password, "0A58CF64530D823F", 2048, PfxEncoder.KeyMaterial, "10AE5AC9E092A4346615FF092A66AE23A55FC001AB40E6B8")]
		[DataRow(typeof(Sha256), password, "9A1F4C2B7D3E8F60A1B2C3D4E5F60718", 2048, PfxEncoder.IntegrityKey, "7FEF4F1BAF92B825BB8FF396A9CC131A53CE94CB28B67129E15C77A0BDC266BA")]
		[DataRow(typeof(Sha256), password, "9A1F4C2B7D3E8F60A1B2C3D4E5F60718", 2048, PfxEncoder.KeyMaterial, "0D0F141A27DE9611971281B3E8DEC73228861F8C96CCAF3531AD24F2BD9C426017D331E163208D50A6EC7CB457FB041D")]
		[DataRow(typeof(Sha512), password, "0123456789ABCDEF", 1000, PfxEncoder.KeyMaterial, "8AB7AE53CEED07D2A5DD5B5D320F1B197AC66DD8A4175E090B79A0221D6C499C1C1724316CBF8787A2B401B7E652F3464DDB97379D7EFCDA55F3D496271A143A96A807041BE6D7AB1553466224547CC4")]
		public void PFX_Test_17_Key_Derivation(Type HashAlgorithmType, string Password, string Salt,
			int Iterations, byte Purpose, string Expected)
		{
			IHashAlgorithm HashAlgorithm = (IHashAlgorithm)Activator.CreateInstance(HashAlgorithmType);
			byte[] ExpectedBin = Convert.FromHexString(Expected);
			byte[] Result = PfxEncoder.DeriveKey(HashAlgorithm, PfxEncoder.FormatPassword(Password),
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
		[DataRow(typeof(Pbes2Aes128Cbc), typeof(Aes128Cbc), typeof(HmacWithSha1))]
		[DataRow(typeof(Pbes2Aes128Cbc), typeof(Aes128Cbc), typeof(HmacWithSha256))]
		[DataRow(typeof(Pbes2Aes128Cbc), typeof(Aes128Cbc), typeof(HmacWithSha384))]
		[DataRow(typeof(Pbes2Aes128Cbc), typeof(Aes128Cbc), typeof(HmacWithSha512))]
		[DataRow(typeof(Pbes2Aes192Cbc), typeof(Aes192Cbc), typeof(HmacWithSha1))]
		[DataRow(typeof(Pbes2Aes192Cbc), typeof(Aes192Cbc), typeof(HmacWithSha256))]
		[DataRow(typeof(Pbes2Aes192Cbc), typeof(Aes192Cbc), typeof(HmacWithSha384))]
		[DataRow(typeof(Pbes2Aes192Cbc), typeof(Aes192Cbc), typeof(HmacWithSha512))]
		[DataRow(typeof(Pbes2Aes256Cbc), typeof(Aes256Cbc), typeof(HmacWithSha1))]
		[DataRow(typeof(Pbes2Aes256Cbc), typeof(Aes256Cbc), typeof(HmacWithSha256))]
		[DataRow(typeof(Pbes2Aes256Cbc), typeof(Aes256Cbc), typeof(HmacWithSha384))]
		[DataRow(typeof(Pbes2Aes256Cbc), typeof(Aes256Cbc), typeof(HmacWithSha512))]
		public void PFX_Test_19_Pbes2(Type EncryptionType, Type EncryptionSchemeType, Type PseudoRandomFunctionType)
		{
			IPseudoRandomFunction PseudoRandomFunction = (IPseudoRandomFunction)Activator.CreateInstance(PseudoRandomFunctionType);
			Pbes2 Encryption = CreatePbes2(EncryptionType, password, PseudoRandomFunction);

			Assert.AreEqual(Certificates.PKCS5v2_1._DefinedValues.id_PBES2.Oid, Encryption.AlgorithmOID);
			Assert.IsInstanceOfType(Encryption.EncryptionScheme, EncryptionSchemeType);
			Assert.AreSame(PseudoRandomFunction, Encryption.PseudoRandomFunction);
			Assert.IsTrue(Encryption.SupportedByOS);

			AssertPasswordEncryption(Encryption, CreatePbes2(EncryptionType, "Wrong", PseudoRandomFunction));
			AssertPbes2Parameters(Encryption);
			AssertDotNetDecrypts(Encryption);

			// New instances use the same encryption scheme and pseudo-random function.

			Pbes2 Created = (Pbes2)Encryption.Create(password, 2000);

			Assert.IsInstanceOfType(Created, EncryptionType);
			Assert.AreEqual(2000, Created.Iterations);
			Assert.IsInstanceOfType(Created.EncryptionScheme, EncryptionSchemeType);
			Assert.AreSame(PseudoRandomFunction, Created.PseudoRandomFunction);
		}

		private static Pbes2 CreatePbes2(Type EncryptionType, string Password, IPseudoRandomFunction PseudoRandomFunction)
		{
			return (Pbes2)Activator.CreateInstance(EncryptionType, Password, 1000, PseudoRandomFunction);
		}

		private static void AssertPbes2Parameters(Pbes2 Encryption)
		{
			Encryption.Encrypt(Encoding.UTF8.GetBytes("Hello World."), out byte[] Parameters);

			Certificates.PKCS5v2_1.PBES2_params Params = Certificates.PKCS5v2_1.PBES2_params.Create(
				new AsnReader(Parameters, AsnEncodingRules.DER));

			// Encoding of decoded structure is identical.

			Assert.IsTrue(Parameters.AsSpan().SequenceEqual(CertificateRequestTests.Encode(Params)));

			Assert.AreEqual(Certificates.PKCS5v2_1._DefinedValues.id_PBKDF2, Params.keyDerivationFunc.algorithm);
			Assert.AreEqual(Encryption.EncryptionScheme.AlgorithmOID, Params.encryptionScheme.algorithm.Oid);
			Assert.AreEqual(AesCbc.IvSize, new AsnReader(Params.encryptionScheme._rawparameters,
				AsnEncodingRules.DER).ReadOctetString().Length);

			Certificates.PKCS5v2_1.PBKDF2_params KdfParams = Certificates.PKCS5v2_1.PBKDF2_params.Create(
				new AsnReader(Params.keyDerivationFunc._rawparameters, AsnEncodingRules.DER));

			Assert.AreEqual(Certificates.PKCS5v2_1.PBKDF2_params.saltChoice._Options.specified, KdfParams.salt._choice);
			Assert.AreEqual(Pbes2.SaltSize, KdfParams.salt.specified.Length);
			Assert.AreEqual(Encryption.Iterations, (int)KdfParams.iterationCount);
			Assert.IsNull(KdfParams.keyLength);

			// HMAC-SHA1 is the default pseudo-random function, and is omitted (§A.2, RFC 8018).

			if (Encryption.PseudoRandomFunction.AlgorithmOID == Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA1.Oid)
				Assert.IsNull(KdfParams.prf);
			else
				Assert.AreEqual(Encryption.PseudoRandomFunction.AlgorithmOID, KdfParams.prf.algorithm.Oid);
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

			Assert.Throws<ArgumentNullException>(() => new Pbes2Aes256Cbc(password, 1000, null));

			// Pseudo-random functions and encryption schemes not available in .NET.

			Assert.IsFalse(Primitives.TryFindAlgorithm(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA224, out IPseudoRandomFunction _));
			Assert.IsFalse(Primitives.TryFindAlgorithm(Certificates.PKCS5v2_1._DefinedValues.des_EDE3_CBC, out IEncryptionScheme _));
			Assert.IsFalse(Primitives.TryFindAlgorithm(null, out IHashAlgorithm _));

			// PBES2 parameters referring to algorithms not supported, or inconsistent with the
			// encryption scheme.

			Pbes2 Encryption = new Pbes2Aes256Cbc(password, 1000);
			byte[] CipherText = Encryption.Encrypt(Encoding.UTF8.GetBytes("Hello World."), out _);

			Assert.Throws<NotSupportedException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA224,
					Certificates.PKCS5v2_1._DefinedValues.aes256_CBC_PAD, null, AesCbc.IvSize));
			});

			Assert.Throws<NotSupportedException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256,
					Certificates.PKCS5v2_1._DefinedValues.des_EDE3_CBC, null, 8));
			});

			Assert.Throws<NotSupportedException>(() =>
			{
				Encryption.Decrypt(CipherText, EncodePbes2Parameters(Certificates.PKCS5v2_1._DefinedValues.id_hmacWithSHA256,
					Certificates.PKCS5v2_1._DefinedValues.aes256_CBC_PAD, 16, AesCbc.IvSize));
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

			return EncodePbes2Parameters(PseudoRandomFunction, EncryptionScheme, KeyLength,
				new byte[Pbes2.SaltSize], 1000, Writer.Encode());
		}

		private static byte[] EncodePbes2Parameters(ObjectId PseudoRandomFunction, ObjectId EncryptionScheme,
			int? KeyLength, byte[] Salt, int Iterations, byte[] EncryptionSchemeParameters)
		{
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
							specified = Salt
						},
						iterationCount = Iterations,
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
					_rawparameters = EncryptionSchemeParameters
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
		[DataRow(typeof(PfxAes256Sha256))]
		[DataRow(typeof(PfxTripleDesSha1))]
		public void PFX_Test_25_Supported_By_OS(Type EncryptionType)
		{
			IPfxEncryption Encryption = (IPfxEncryption)Activator.CreateInstance(EncryptionType);

			// The library implements the algorithms, on all operating systems. If the
			// operating system can load PFX files protected using the algorithms, depends on
			// the operating system.

			Assert.IsTrue(Encryption.CreatePasswordEncryption(password, 1000).SupportedByOS);
			Assert.IsTrue(Encryption.MacAlgorithm.SupportedByOS);

			if (Encryption is PfxAes256Sha256)
			{
				// PBES2 is supported by Windows Server 2019 (Windows 10, version 1809) and
				// later versions of Windows, and by other operating systems.

				Assert.AreEqual(!OperatingSystem.IsWindows() || OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763),
					Encryption.SupportedByOS);
			}
			else
				Assert.IsTrue(Encryption.SupportedByOS);

			// Containers expected to be supported by the operating system can be loaded.

			if (Encryption.SupportedByOS)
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

		[TestMethod]
		[DataRow("1.3.14.3.2.26", typeof(Sha1), 20, 64, "SHA1")]
		[DataRow("2.16.840.1.101.3.4.2.1", typeof(Sha256), 32, 64, "SHA256")]
		[DataRow("2.16.840.1.101.3.4.2.2", typeof(Sha384), 48, 128, "SHA384")]
		[DataRow("2.16.840.1.101.3.4.2.3", typeof(Sha512), 64, 128, "SHA512")]
		public void PFX_Test_28_Hash_Algorithms(string AlgorithmOID, Type ExpectedType, int HashSize,
			int BlockSize, string DotNetName)
		{
			// Hash algorithms are found by Object Identifier, using the inventory of types.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IHashAlgorithm Algorithm));
			Assert.IsInstanceOfType(Algorithm, ExpectedType);
			Assert.AreEqual(AlgorithmOID, Algorithm.AlgorithmOID);
			Assert.AreEqual(HashSize, Algorithm.HashSize);
			Assert.AreEqual(BlockSize, Algorithm.BlockSize);
			Assert.IsTrue(Algorithm.SupportedByOS);

			// Hash values and message authentication codes are the same as those computed by
			// .NET, also for keys longer than the block size.

			HashAlgorithmName Name = new(DotNetName);
			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");
			byte[] Hash = Algorithm.ComputeHash(Data);

			Assert.AreEqual(HashSize, Hash.Length);

			using (IncrementalHash Expected = IncrementalHash.CreateHash(Name))
			{
				Expected.AppendData(Data);
				Assert.AreEqual(Convert.ToHexString(Expected.GetHashAndReset()), Convert.ToHexString(Hash));
			}

			foreach (int KeySize in new int[] { 16, BlockSize, BlockSize + 1 })
			{
				byte[] Key = PfxEncoder.GetRandomBytes(KeySize);

				using IncrementalHash ExpectedMac = IncrementalHash.CreateHMAC(Name, Key);
				ExpectedMac.AppendData(Data);

				Assert.AreEqual(Convert.ToHexString(ExpectedMac.GetHashAndReset()),
					Convert.ToHexString(Algorithm.ComputeHmac(Key, Data)), KeySize.ToString());
			}
		}

		[TestMethod]
		[DataRow("1.2.840.113549.2.7", typeof(HmacWithSha1), typeof(Sha1))]
		[DataRow("1.2.840.113549.2.9", typeof(HmacWithSha256), typeof(Sha256))]
		[DataRow("1.2.840.113549.2.10", typeof(HmacWithSha384), typeof(Sha384))]
		[DataRow("1.2.840.113549.2.11", typeof(HmacWithSha512), typeof(Sha512))]
		public void PFX_Test_29_Pseudo_Random_Functions(string AlgorithmOID, Type ExpectedType,
			Type HashAlgorithmType)
		{
			// Pseudo-random functions are found by Object Identifier, using the inventory of
			// types.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IPseudoRandomFunction Function));
			Assert.IsInstanceOfType(Function, ExpectedType);
			Assert.AreEqual(AlgorithmOID, Function.AlgorithmOID);
			Assert.IsTrue(Function.SupportedByOS);

			IHashAlgorithm Hash = ((Hmac)Function).HashAlgorithm;

			Assert.IsInstanceOfType(Hash, HashAlgorithmType);
			Assert.AreEqual(Hash.HashSize, Function.OutputSize);

			byte[] Key = PfxEncoder.GetRandomBytes(32);
			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");
			byte[] Output = Function.Compute(Key, Data);

			Assert.AreEqual(Function.OutputSize, Output.Length);
			Assert.AreEqual(Convert.ToHexString(Hash.ComputeHmac(Key, Data)), Convert.ToHexString(Output));
		}

		[TestMethod]
		[DataRow("password", "salt", 1, "0C60C80F961F0E71F3A9B524AF6012062FE037A6")]
		[DataRow("password", "salt", 2, "EA6C014DC72D6F8CCD1ED92ACE1D41F0D8DE8957")]
		[DataRow("password", "salt", 4096, "4B007901B765489ABEAD49D926F721D065A429C1")]
		[DataRow("passwordPASSWORDpassword", "saltSALTsaltSALTsaltSALTsaltSALTsalt", 4096, "3D2EEC4FE41C849B80C8D83662C0E44A8B291A964CF2F07038")]
		public void PFX_Test_30_Pbkdf2_Test_Vectors(string Password, string Salt, int Iterations, string Expected)
		{
			// Test vectors for PBKDF2 with HMAC-SHA1, from RFC 6070.

			byte[] Result = Pbes2.DeriveKey(new HmacWithSha1(), Encoding.UTF8.GetBytes(Password),
				Encoding.UTF8.GetBytes(Salt), Iterations, Expected.Length / 2);

			Assert.AreEqual(Expected, Convert.ToHexString(Result));
		}

		[TestMethod]
		[DataRow(typeof(HmacWithSha1), "SHA1")]
		[DataRow(typeof(HmacWithSha256), "SHA256")]
		[DataRow(typeof(HmacWithSha384), "SHA384")]
		[DataRow(typeof(HmacWithSha512), "SHA512")]
		public void PFX_Test_31_Pbkdf2_DotNet(Type PseudoRandomFunctionType, string DotNetName)
		{
			// Keys derived using PBKDF2 are the same as those derived by .NET, for lengths
			// shorter than, equal to, and longer than the output of the pseudo-random function.

			IPseudoRandomFunction Function = (IPseudoRandomFunction)Activator.CreateInstance(PseudoRandomFunctionType);
			byte[] Password = Encoding.UTF8.GetBytes(password);
			byte[] Salt = PfxEncoder.GetRandomBytes(Pbes2.SaltSize);

			foreach (int NrBytes in new int[] { 1, 16, 20, 32, 33, 48, 64, 65, 100 })
			{
				byte[] Expected = Rfc2898DeriveBytes.Pbkdf2(Password, Salt, 1000, new HashAlgorithmName(DotNetName), NrBytes);
				byte[] Result = Pbes2.DeriveKey(Function, Password, Salt, 1000, NrBytes);

				Assert.AreEqual(Convert.ToHexString(Expected), Convert.ToHexString(Result), NrBytes.ToString());
			}
		}

		[TestMethod]
		[DataRow("2.16.840.1.101.3.4.1.2", typeof(Aes128Cbc), 16)]
		[DataRow("2.16.840.1.101.3.4.1.22", typeof(Aes192Cbc), 24)]
		[DataRow("2.16.840.1.101.3.4.1.42", typeof(Aes256Cbc), 32)]
		public void PFX_Test_32_Encryption_Schemes(string AlgorithmOID, Type ExpectedType, int KeySize)
		{
			// Encryption schemes are found by Object Identifier, using the inventory of types.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out IEncryptionScheme Scheme));
			Assert.IsInstanceOfType(Scheme, ExpectedType);
			Assert.AreEqual(AlgorithmOID, Scheme.AlgorithmOID);
			Assert.AreEqual(KeySize, Scheme.KeySize);
			Assert.IsTrue(Scheme.SupportedByOS);

			byte[] Key = PfxEncoder.GetRandomBytes(KeySize);
			byte[] PlainText = Encoding.UTF8.GetBytes("Hello World. This text is longer than a single cipher block.");
			byte[] CipherText1 = Scheme.Encrypt(PlainText, Key, out byte[] Parameters1);
			byte[] CipherText2 = Scheme.Encrypt(PlainText, Key, out byte[] Parameters2);

			// A new initialization vector (AES-IV) is generated for each encryption.

			byte[] IV = new AsnReader(Parameters1, AsnEncodingRules.DER).ReadOctetString();

			Assert.AreEqual(AesCbc.IvSize, IV.Length);
			Assert.IsFalse(Parameters1.AsSpan().SequenceEqual(Parameters2));
			Assert.IsFalse(CipherText1.AsSpan().SequenceEqual(CipherText2));

			// Data is decrypted by the scheme, and by .NET.

			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(Scheme.Decrypt(CipherText1, Key, Parameters1)));

			using (Aes DotNetAes = Aes.Create())
			{
				DotNetAes.Key = Key;
				Assert.IsTrue(PlainText.AsSpan().SequenceEqual(DotNetAes.DecryptCbc(CipherText1, IV, PaddingMode.PKCS7)));
			}

			// Keys and initialization vectors of the wrong size are rejected.

			AsnWriter Writer = new(AsnEncodingRules.DER);
			Writer.WriteOctetString(new byte[8]);

			Assert.Throws<ArgumentException>(() => Scheme.Encrypt(PlainText, new byte[KeySize + 8], out _));
			Assert.Throws<CryptographicException>(() => Scheme.Decrypt(CipherText1, Key, Writer.Encode()));
		}

		[TestMethod]
		[DataRow("1.2.840.113549.1.1.5", typeof(RsaSha1), "SHA1")]
		[DataRow("1.2.840.113549.1.1.11", typeof(RsaSha256), "SHA256")]
		[DataRow("1.2.840.113549.1.1.12", typeof(RsaSha384), "SHA384")]
		[DataRow("1.2.840.113549.1.1.13", typeof(RsaSha512), "SHA512")]
		public void PFX_Test_33_Signature_Algorithms(string AlgorithmOID, Type ExpectedType, string DotNetName)
		{
			// Signature algorithms are found by the Object Identifiers of their signature
			// algorithms, using the inventory of types. Algorithms found have no keys.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(AlgorithmOID), out ISignatureAlgorithm Prototype));
			Assert.IsInstanceOfType(Prototype, ExpectedType);
			Assert.AreEqual(AlgorithmOID, Prototype.HashAlgorithmOID);
			Assert.AreEqual(Certificates.PKCS_1._DefinedValues.rsaEncryption.Oid, Prototype.PkiAlgorithmOID);
			Assert.IsTrue(Prototype.SupportedByOS);

			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");

			Assert.Throws<InvalidOperationException>(() => Prototype.SignPki(Data));

			using (ECDsa EcKey = ECDsa.Create())
			{
				Assert.Throws<ArgumentException>(() => Prototype.Create(EcKey));
			}

			// Instances with keys are created by the algorithm found.

			ISignatureAlgorithm Algorithm = Prototype.Create(leafKey);
			HashAlgorithmName Name = new(DotNetName);

			Assert.IsInstanceOfType(Algorithm, ExpectedType);
			Assert.IsTrue(leafKey.VerifyData(Data, Algorithm.SignPki(Data), Name, RSASignaturePadding.Pkcs1));

			// Certificate signing requests signed using the algorithm are loaded by .NET, which
			// validates the signature of the request when loading it.

			CertificateRequest Csr = new(Algorithm)
			{
				CommonName = friendlyName
			};

			System.Security.Cryptography.X509Certificates.CertificateRequest DotNetRequest =
				System.Security.Cryptography.X509Certificates.CertificateRequest.LoadSigningRequest(
				Csr.BuildCSR(), Name, CertificateRequestLoadOptions.Default, RSASignaturePadding.Pkcs1);

			Assert.AreEqual("CN=" + friendlyName, DotNetRequest.SubjectName.Name);
		}

		[TestMethod]
		public void PFX_Test_34_Pfx_Encryption_Algorithms()
		{
			// Algorithms protecting PFX files are found using the inventory of types, and are
			// ordered by decreasing security strength.

			IPfxEncryption[] Algorithms = PfxEncryption.GetAlgorithms();
			int i, c = Algorithms.Length;

			for (i = 1; i < c; i++)
				Assert.IsTrue(Algorithms[i - 1].SecurityStrength >= Algorithms[i].SecurityStrength);

			int Aes256 = Array.FindIndex(Algorithms, Algorithm => Algorithm is PfxAes256Sha256);
			int Example = Array.FindIndex(Algorithms, Algorithm => Algorithm is ExamplePfxEncryption);
			int TripleDes = Array.FindIndex(Algorithms, Algorithm => Algorithm is PfxTripleDesSha1);

			Assert.IsTrue(Aes256 >= 0);
			Assert.IsTrue(Example > Aes256);
			Assert.IsTrue(TripleDes > Example);

			AssertPfxEncryption(Algorithms[Aes256], typeof(Pbes2Aes256Cbc), typeof(Sha256), 256);
			AssertPfxEncryption(Algorithms[Example], typeof(Pbes2Aes128Cbc), typeof(Sha256), 128);
			AssertPfxEncryption(Algorithms[TripleDes], typeof(PbeWithShaAnd3KeyTripleDesCbc), typeof(Sha1), 112);

			// Algorithms are found by the Object Identifiers of their password-based encryption
			// algorithms, if supported by the operating system. Of the algorithms using PBES2,
			// the one using AES-256 is preferred.

			IPfxEncryption Found = Types.FindBest<IPfxEncryption, ObjectId>(Certificates.PKCS5v2_1._DefinedValues.id_PBES2);

			if (Algorithms[Aes256].SupportedByOS)
				Assert.IsInstanceOfType(Found, typeof(PfxAes256Sha256));
			else
				Assert.IsNull(Found);

			Found = Types.FindBest<IPfxEncryption, ObjectId>(Certificates.PKCS_12._DefinedValues.pbeWithSHAAnd3_KeyTripleDES_CBC);
			Assert.IsInstanceOfType(Found, typeof(PfxTripleDesSha1));

			// The preferred algorithm supported by the operating system protects containers
			// that can be loaded, as do algorithms defined by other libraries.

			IPfxEncryption Preferred = Array.Find(Algorithms, Algorithm => Algorithm.SupportedByOS);

			Assert.IsNotNull(Preferred);
			AssertLoad(Preferred);

			if (Algorithms[Example].SupportedByOS)
				AssertLoad(Algorithms[Example]);
		}

		private static void AssertPfxEncryption(IPfxEncryption Encryption, Type PasswordEncryptionType,
			Type MacAlgorithmType, int SecurityStrength)
		{
			IPasswordEncryption Protection = Encryption.CreatePasswordEncryption(password, 1000);

			Assert.IsInstanceOfType(Protection, PasswordEncryptionType);
			Assert.AreEqual(1000, Protection.Iterations);
			Assert.AreEqual(Protection.AlgorithmOID, Encryption.AlgorithmOID);
			Assert.IsInstanceOfType(Encryption.MacAlgorithm, MacAlgorithmType);
			Assert.AreEqual(SecurityStrength, Encryption.SecurityStrength);
			Assert.AreEqual(Encryption.GetType().Name, Encryption.ToString());
		}

		[TestMethod]
		public void PFX_Test_35_Instantiate_All_Algorithms()
		{
			// The inventory of types instantiates all algorithms using their default
			// constructors, when finding algorithms by Object Identifier, also when decoding
			// values of other identifiable types. Algorithms support their own Object
			// Identities, if supported by the operating system, and do not decode parameters.

			AssertAlgorithms<IHashAlgorithm>(Algorithm => Algorithm.AlgorithmOID, Algorithm => Algorithm.SupportedByOS, 4);
			AssertAlgorithms<IPseudoRandomFunction>(Algorithm => Algorithm.AlgorithmOID, Algorithm => Algorithm.SupportedByOS, 4);
			AssertAlgorithms<IEncryptionScheme>(Algorithm => Algorithm.AlgorithmOID, Algorithm => Algorithm.SupportedByOS, 3);
			AssertAlgorithms<ISignatureAlgorithm>(Algorithm => Algorithm.HashAlgorithmOID, Algorithm => Algorithm.SupportedByOS, 4);
			AssertAlgorithms<IPfxEncryption>(Algorithm => Algorithm.AlgorithmOID, Algorithm => Algorithm.SupportedByOS, 2);
		}

		private static void AssertAlgorithms<T>(Func<T, string> GetAlgorithmOID, Func<T, bool> SupportedByOS,
			int MinCount)
			where T : class, IIdentifiableType
		{
			byte[] Null = Construct.EncodeAny(DBNull.Value);
			int NrAlgorithms = 0;

			foreach (Type AlgorithmType in Types.GetTypesImplementingInterface(typeof(T)))
			{
				if (AlgorithmType.IsAbstract || AlgorithmType.IsInterface)
					continue;

				T Algorithm = (T)Types.GetDefaultConstructor(AlgorithmType)?.Invoke(Types.NoParameters);
				Assert.IsNotNull(Algorithm, AlgorithmType.FullName);

				ObjectId Oid = new(GetAlgorithmOID(Algorithm));

				Assert.AreEqual(Grade.NotAtAll, Algorithm.Supports(null), AlgorithmType.FullName);
				Assert.AreEqual(Grade.NotAtAll, Algorithm.Supports(new ObjectId("2.999")), AlgorithmType.FullName);
				Assert.AreEqual(SupportedByOS(Algorithm), Algorithm.Supports(Oid) > Grade.NotAtAll, AlgorithmType.FullName);
				Assert.IsNull(Algorithm.CreateInstance(new AsnReader(Null, AsnEncodingRules.DER)), AlgorithmType.FullName);

				NrAlgorithms++;
			}

			Assert.IsTrue(NrAlgorithms >= MinCount, typeof(T).Name + ": " + NrAlgorithms.ToString());
		}

		[TestMethod]
		public void PFX_Test_36_Pbes2_Algorithms_From_Other_Libraries()
		{
			// PBES2 decrypts data using pseudo-random functions and encryption schemes defined
			// by other libraries, found by Object Identifier, using the inventory of types.

			byte[] PlainText = Encoding.UTF8.GetBytes("Hello World.");
			byte[] Salt = PfxEncoder.GetRandomBytes(Pbes2.SaltSize);
			IPseudoRandomFunction Function = new ExamplePseudoRandomFunction();
			IEncryptionScheme Scheme = new ExampleEncryptionScheme();
			byte[] Key = Pbes2.DeriveKey(Function, Encoding.UTF8.GetBytes(password), Salt, 1000, Scheme.KeySize);
			byte[] CipherText = Scheme.Encrypt(PlainText, Key, out byte[] SchemeParameters);
			byte[] Parameters = EncodePbes2Parameters(new ObjectId(Function.AlgorithmOID),
				new ObjectId(Scheme.AlgorithmOID), null, Salt, 1000, SchemeParameters);

			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(new Pbes2Aes256Cbc(password, 1000).Decrypt(CipherText, Parameters)));

			// The example function computes HMAC-SHA256, and the example scheme encrypts data
			// using AES-256 in CBC mode.

			Assert.IsTrue(Key.AsSpan().SequenceEqual(Pbes2.DeriveKey(new HmacWithSha256(),
				Encoding.UTF8.GetBytes(password), Salt, 1000, 32)));
			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(new Aes256Cbc().Decrypt(CipherText, Key, SchemeParameters)));

			// Data is also encrypted using algorithms defined by other libraries.

			Pbes2 Encryption = new Pbes2Aes256Cbc(password, 1000, Function);
			CipherText = Encryption.Encrypt(PlainText, out Parameters);

			Assert.IsTrue(PlainText.AsSpan().SequenceEqual(new Pbes2Aes128Cbc(password, 1000).Decrypt(CipherText, Parameters)));

			// Schemes not supported by the operating system are not selected, even if their
			// Object Identifiers match.

			Scheme = new UnsupportedEncryptionScheme();
			CipherText = Scheme.Encrypt(PlainText, Key, out SchemeParameters);
			Parameters = EncodePbes2Parameters(new ObjectId(Function.AlgorithmOID),
				new ObjectId(Scheme.AlgorithmOID), null, Salt, 1000, SchemeParameters);

			Assert.IsFalse(Primitives.TryFindAlgorithm(new ObjectId(UnsupportedEncryptionScheme.UnsupportedOid), out IEncryptionScheme _));
			Assert.Throws<NotSupportedException>(() => new Pbes2Aes256Cbc(password, 1000).Decrypt(CipherText, Parameters));

			// Hash algorithms and signature algorithms defined by other libraries are also
			// found by Object Identifier.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(ExampleHashAlgorithm.ExampleOid), out IHashAlgorithm Hash));
			Assert.IsInstanceOfType(Hash, typeof(ExampleHashAlgorithm));

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(ExampleSignatureAlgorithm.ExampleOid), out ISignatureAlgorithm Prototype));
			Assert.IsInstanceOfType(Prototype, typeof(ExampleSignatureAlgorithm));

			ISignatureAlgorithm Signer = Prototype.Create(leafKey);

			Assert.IsInstanceOfType(Signer, typeof(ExampleSignatureAlgorithm));
			Assert.IsTrue(leafKey.VerifyData(PlainText, Signer.SignPki(PlainText), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
		}

		[TestMethod]
		[DataRow("1.3.14.3.2.26")]              // id-sha1
		[DataRow("2.16.840.1.101.3.4.2.1")]     // id-sha256
		[DataRow("2.16.840.1.101.3.4.2.2")]     // id-sha384
		[DataRow("2.16.840.1.101.3.4.2.3")]     // id-sha512
		[DataRow("1.2.840.113549.2.7")]         // id-hmacWithSHA1
		[DataRow("1.2.840.113549.2.9")]         // id-hmacWithSHA256
		[DataRow("1.2.840.113549.2.10")]        // id-hmacWithSHA384
		[DataRow("1.2.840.113549.2.11")]        // id-hmacWithSHA512
		[DataRow("2.16.840.1.101.3.4.1.2")]     // aes128-CBC-PAD
		[DataRow("2.16.840.1.101.3.4.1.22")]    // aes192-CBC-PAD
		[DataRow("2.16.840.1.101.3.4.1.42")]    // aes256-CBC-PAD
		[DataRow("1.2.840.113549.1.1.5")]       // sha1WithRSAEncryption
		[DataRow("1.2.840.113549.1.1.11")]      // sha256WithRSAEncryption
		[DataRow("1.2.840.113549.1.1.12")]      // sha384WithRSAEncryption
		[DataRow("1.2.840.113549.1.1.13")]      // sha512WithRSAEncryption
		[DataRow("1.2.840.113549.1.5.13")]      // id-PBES2
		public void PFX_Test_37_Generated_Types_Preferred(string AlgorithmOID)
		{
			// Algorithms are identifiable types, and are candidates when values of other
			// identifiable types are decoded by Object Identifier. Types generated from the
			// ASN.1 definitions, which decode the parameters of the algorithms, are still
			// selected.

			IIdentifiableType Selected = IdentifiableType.FindBest<IIdentifiableType>(new ObjectId(AlgorithmOID));

			Assert.IsNotNull(Selected);
			Assert.IsTrue(Selected.GetType().FullName.StartsWith("Waher.Security.PKCS.Certificates.", StringComparison.Ordinal),
				Selected.GetType().FullName);
		}

		[TestMethod]
		public void PFX_Test_41_Identifiable_Types_Instantiable()
		{
			// Identifiable types are instantiated when searched, so only types with a public
			// parameterless constructor are searched. All identifiable types defined in the
			// library, generated from the ASN.1 definitions or not, can be instantiated, and
			// are therefore found by Object Identifier.

			Assembly Library = typeof(Primitives).Assembly;
			Type[] Candidates = IdentifiableType.GetInstantiableTypes(typeof(IIdentifiableType));
			int NrTypes = 0;

			foreach (Type T in Types.GetTypesImplementingInterface(typeof(IIdentifiableType)))
			{
				if (T.Assembly != Library || T.IsAbstract || T.IsInterface || T.ContainsGenericParameters)
					continue;

				Assert.IsNotNull(Types.GetDefaultConstructor(T), T.FullName);
				CollectionAssert.Contains(Candidates, T, T.FullName);
				NrTypes++;
			}

			Assert.IsTrue(NrTypes > 0);
			CollectionAssert.Contains(Candidates, typeof(RsaSha256));
			CollectionAssert.Contains(Candidates, typeof(Pbes2Aes256Cbc));
		}

		[TestMethod]
		public void PFX_Test_38_Select_By_Key()
		{
			// RSA keys select RSA with SHA-256, using the inventory of types. Without a
			// library implementing elliptic curves in the inventory, such as
			// Waher.Security.EllipticCurves, elliptic curve keys select no algorithm.

			Assert.IsTrue(SignatureAlgorithm.TryCreate(leafKey, out ISignatureAlgorithm Algorithm));
			Assert.AreEqual(typeof(RsaSha256), Algorithm.GetType());
			Assert.AreEqual(Grade.Ok, Algorithm.Supports(leafKey));

			using (ECDsa EcKey = ECDsa.Create(ECCurve.NamedCurves.nistP256))
			{
				Assert.AreEqual(Grade.NotAtAll, Algorithm.Supports(EcKey));
				Assert.IsFalse(SignatureAlgorithm.TryCreate(EcKey, out _));
				Assert.Throws<NotSupportedException>(() => SignatureAlgorithm.CreateFromKey(EcKey));
				Assert.Throws<NotSupportedException>(() => new CertificateRequest(EcKey));
			}

			Assert.IsFalse(SignatureAlgorithm.TryCreate(null, out _));
			Assert.Throws<ArgumentNullException>(() => SignatureAlgorithm.CreateFromKey(null));
			Assert.Throws<ArgumentNullException>(() => new CertificateRequest((AsymmetricAlgorithm)null));
		}

		[TestMethod]
		public void PFX_Test_39_Key_Selects_Algorithm()
		{
			// Certificate requests and PFX containers select the algorithm from the key.

			CertificateRequest Csr = new(leafKey)
			{
				CommonName = friendlyName
			};

			Assert.AreEqual(typeof(RsaSha256), Csr.SignatureAlgorithm.GetType());

			System.Security.Cryptography.X509Certificates.CertificateRequest DotNetRequest =
				System.Security.Cryptography.X509Certificates.CertificateRequest.LoadSigningRequest(
				Csr.BuildCSR(), HashAlgorithmName.SHA256, CertificateRequestLoadOptions.Default, RSASignaturePadding.Pkcs1);

			Assert.AreEqual("CN=" + friendlyName, DotNetRequest.SubjectName.Name);

			PfxEncoder Encoder = new(password, new PfxAes256Sha256());
			byte[] LocalKeyId = leaf.GetCertHash();

			Encoder.AddPrivateKey(leafKey, LocalKeyId, friendlyName);
			Encoder.AddCertificate(leaf, LocalKeyId, friendlyName);

			using X509Certificate2 Certificate = new(Encoder.Encode(), password, X509KeyStorageFlags.EphemeralKeySet);

			Assert.IsTrue(Certificate.HasPrivateKey);
			AssertPrivateKey(Certificate, leaf);
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public void PFX_Test_40_Rsa_Sign_Verify(bool BigEndian)
		{
			// Signatures through the signature algorithm interface, of binary data and of
			// streams. Public keys are encoded as RSAPublicKey (RFC 8017).

			ISignatureAlgorithm Algorithm = new RsaSha256(leafKey);
			byte[] PublicKey;

			using (DerEncoder Output = new())
			{
				Algorithm.ExportPublicKey(Output);
				PublicKey = Output.ToArray();
			}

			byte[] Data = Encoding.UTF8.GetBytes("Hello World.");
			byte[] Signature = Algorithm.Sign(Data, BigEndian);

			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, BigEndian, Signature));
			Assert.IsTrue(Algorithm.Verify(new MemoryStream(Data), PublicKey, BigEndian, Signature));
			Assert.IsTrue(Algorithm.Verify(Data, PublicKey, BigEndian, Algorithm.Sign(new MemoryStream(Data), BigEndian)));

			// Big-endian signatures are PKCS #1 v1.5 signatures, as created by .NET.

			byte[] BigEndianSignature = (byte[])Signature.Clone();
			if (!BigEndian)
				Array.Reverse(BigEndianSignature);

			Assert.IsTrue(leafKey.VerifyData(Data, BigEndianSignature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));

			// Algorithms found by Object Identifier have no keys, and verify signatures
			// using the public key provided.

			Assert.IsTrue(Primitives.TryFindAlgorithm(new ObjectId(Algorithm.HashAlgorithmOID), out ISignatureAlgorithm Prototype));
			Assert.IsTrue(Prototype.Verify(Data, PublicKey, BigEndian, Signature));

			Data[0] ^= 1;

			Assert.IsFalse(Prototype.Verify(Data, PublicKey, BigEndian, Signature));
			Assert.IsFalse(Algorithm.Verify(new MemoryStream(Data), PublicKey, BigEndian, Signature));
			Assert.Throws<ArgumentException>(() => Prototype.Verify(Data, [1, 2, 3], BigEndian, Signature));
		}

		private static byte[] CreatePfx(IPfxEncryption Encryption, RSA Key, X509Certificate2 Certificate,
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
