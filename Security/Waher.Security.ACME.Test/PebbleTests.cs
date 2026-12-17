using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Waher.Security.ACME.Test.Responders;
using Waher.Security.PKCS;
using Waher.Security.PKCS.SignatureAlgorithms;
using AlgorithmOIDs = Waher.Security.PKCS.Certificates.AlgorithmObjectIdentifiers._DefinedValues;
using ObjectId = Waher.Content.Asn1.ObjectId;

namespace Waher.Security.ACME.Test
{
	/// <summary>
	/// Issues certificates using Pebble, the ACME test server of Let's Encrypt
	/// (https://github.com/letsencrypt/pebble), running on the local machine. Challenges are
	/// responded to using the challenge test server of Pebble (pebble-challtestsrv), which acts
	/// as DNS server and web server for all identifiers when Pebble validates challenges, so no
	/// web server needs to be published. Start both servers using the docker-compose.yml file
	/// in the project folder:
	///
	/// docker compose up -d
	///
	/// If the servers are not running, the tests are inconclusive. Pebble rejects some nonces
	/// at random, and issues certificates asynchronously, to test the robustness of clients.
	/// </summary>
	[TestClass]
	public class PebbleTests
	{
		private const string directory = "https://localhost:14000/dir";
		private const string management = "https://localhost:15000/";
		private const string challengeTestServer = "http://localhost:8055/";
		private const string idEcPublicKey = "1.2.840.10045.2.1";
		private static readonly TimeSpan timeout = TimeSpan.FromMinutes(1);
		private static RSAParameters accountKey;
		private static bool? available = null;
		private AcmeClient client;
		private AcmeAccount account;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			// Pebble does not persist accounts.

			accountKey = AccountKeys.CreateKey();
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			available ??= await IsAvailable();

			if (!available.Value)
				Assert.Inconclusive("Pebble is not running. Start Pebble, and its challenge test server, using the docker-compose.yml file of the project.");

			this.client = CreateClient(accountKey);
			this.account = await this.client.CreateAccount(["mailto:unit.test@waher.se"], true);
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;
		}

		private static AcmeClient CreateClient(RSAParameters AccountKey)
		{
			// Pebble uses a test certificate authority for its HTTPS interfaces. As the tests only
			// connect to Pebble on the local machine, its certificate is not validated.

			return new AcmeClient(new Uri(directory), AccountKey, new HttpClientHandler()
			{
				ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
			});
		}

		private static async Task<bool> IsAvailable()
		{
			try
			{
				using (AcmeClient Client = CreateClient(accountKey))
				{
					await Client.GetDirectory();
				}

				using (HttpClient Client = new HttpClient())
				{
					await Client.GetAsync(challengeTestServer);
				}

				return true;
			}
			catch (HttpRequestException)
			{
				return false;
			}
			catch (TaskCanceledException)
			{
				return false;
			}
		}

		[TestMethod]
		public async Task PEBBLE_Test_01_Issue_Http01()
		{
			string DomainName = TestDomains.NewDomainName();
			using ChallTestSrv Responder = new(new Uri(challengeTestServer), "http-01");

			X509Certificate2[] Certificates = await Issuance.IssueCertificate(this.account, Responder,
				timeout, DomainName, "www." + DomainName);

			await AssertIssuedByPebble(Certificates);
		}

		[TestMethod]
		public async Task PEBBLE_Test_02_Issue_Dns01()
		{
			string DomainName = TestDomains.NewDomainName();
			using ChallTestSrv Responder = new(new Uri(challengeTestServer), "dns-01");

			X509Certificate2[] Certificates = await Issuance.IssueCertificate(this.account, Responder,
				timeout, DomainName, "www." + DomainName);

			await AssertIssuedByPebble(Certificates);
		}

		[TestMethod]
		public async Task PEBBLE_Test_03_Issue_Wildcard()
		{
			// Wildcard domain names can only be validated using DNS-01 challenges.

			string DomainName = TestDomains.NewDomainName();
			using ChallTestSrv Responder = new(new Uri(challengeTestServer), "dns-01");

			X509Certificate2[] Certificates = await Issuance.IssueCertificate(this.account, Responder,
				timeout, "*." + DomainName, DomainName);

			await AssertIssuedByPebble(Certificates);
		}

		[TestMethod]
		public async Task PEBBLE_Test_04_Invalid_Response()
		{
			// Acknowledging a challenge, without publishing the response, invalidates the
			// authorization, and the order.

			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.account.OrderCertificate(DomainName, null, null);
			AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();
			AcmeAuthorization Authorization = Authorizations[0];
			bool Acknowledged = false;

			foreach (AcmeChallenge Challenge in Authorization.Challenges)
			{
				if (Challenge is AcmeHttpChallenge)
				{
					await Challenge.AcknowledgeChallenge();
					Acknowledged = true;
					break;
				}
			}

			Assert.IsTrue(Acknowledged);

			Authorization = await Authorization.PollWhile(AcmeAuthorizationStatus.pending, timeout);
			Assert.AreEqual(AcmeAuthorizationStatus.invalid, Authorization.Status);

			Order = await Order.Poll();
			Assert.AreEqual(AcmeOrderStatus.invalid, Order.Status);
		}

		[TestMethod]
		public async Task PEBBLE_Test_05_FinalizeOrder_NotReady()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.account.OrderCertificate(DomainName, null, null);
			using RSA RSA = RSA.Create(2048);

			await Assert.ThrowsExactlyAsync<AcmeOrderNotReadyException>(() => Order.FinalizeOrder(
				new PKCS.CertificateRequest(new RsaSha256(RSA))
				{
					CommonName = DomainName,
					SubjectAlternativeNames = [DomainName]
				}));
		}

		[TestMethod]
		public async Task PEBBLE_Test_06_NewKey()
		{
			RSAParameters OldKey = AccountKeys.CreateKey();
			using AcmeClient Client = CreateClient(OldKey);
			AcmeAccount Account = await Client.CreateAccount([], true);
			AcmeAccount Account2 = await Account.NewKey();

			Assert.AreEqual(Account.Location, Account2.Location);
			Assert.AreEqual(AcmeAccountStatus.valid, Account2.Status);

			// The new key identifies the account, the old key no longer does.

			using (AcmeClient Client2 = CreateClient(Client.ExportAccountKey(true)))
			{
				AcmeAccount Account3 = await Client2.GetAccount();
				Assert.AreEqual(Account.Location, Account3.Location);
			}

			using (AcmeClient Client3 = CreateClient(OldKey))
			{
				await Assert.ThrowsExactlyAsync<AcmeAccountDoesNotExistException>(() => Client3.GetAccount());
			}
		}

		[TestMethod]
		public async Task PEBBLE_Test_07_DeactivateAccount()
		{
			using AcmeClient Client = CreateClient(AccountKeys.CreateKey());
			AcmeAccount Account = await Client.CreateAccount([], true);

			Account = await Account.Deactivate();
			Assert.AreEqual(AcmeAccountStatus.deactivated, Account.Status);

			await Assert.ThrowsExactlyAsync<AcmeUnauthorizedException>(() => Client.GetAccount());
		}

		[TestMethod]
		public async Task PEBBLE_Test_08_Issue_ECDSA_P256()
		{
			await this.IssueEcdsaCertificate(AlgorithmOIDs.secp256r1, typeof(EllipticCurves.NistP256));
		}

		[TestMethod]
		public async Task PEBBLE_Test_09_Issue_ECDSA_P384()
		{
			await this.IssueEcdsaCertificate(AlgorithmOIDs.secp384r1, typeof(EllipticCurves.NistP384));
		}

		/// <summary>
		/// Issues a certificate for an ECDSA key on a named curve. The key is created as the
		/// gateway and Waher.Utility.Acme create keys: by the constructor of the signature
		/// algorithm best supporting the curve, among the algorithms in the inventory of types.
		/// .NET is only used to check the issued certificate.
		/// </summary>
		/// <param name="CurveOid">Object Identifier of the named curve.</param>
		/// <param name="ExpectedType">Type of algorithm expected to be found for the curve.</param>
		private async Task IssueEcdsaCertificate(ObjectId CurveOid, Type ExpectedType)
		{
			Assert.IsTrue(Primitives.TryFindAlgorithm(CurveOid, out ISignatureAlgorithm Algorithm),
				"No algorithm found for " + CurveOid.Oid);
			Assert.IsInstanceOfType(Algorithm, ExpectedType);

			ISignatureAlgorithm Key = (ISignatureAlgorithm)Activator.CreateInstance(Algorithm.GetType());
			string DomainName = TestDomains.NewDomainName();
			using ChallTestSrv Responder = new(new Uri(challengeTestServer), "http-01");

			X509Certificate2[] Certificates = await Issuance.IssueCertificate(this.account, Responder,
				timeout, Key, DomainName, "www." + DomainName);

			await AssertIssuedByPebble(Certificates);

			// The certificate contains the public key of the request: an ECDSA key on the
			// requested curve, that verifies signatures made using the private key.

			Assert.AreEqual(idEcPublicKey, Certificates[0].GetKeyAlgorithm());

			using ECDsa PublicKey = Certificates[0].GetECDsaPublicKey();
			Oid Curve = PublicKey.ExportParameters(false).Curve.Oid;

			Assert.AreEqual(CurveOid.Oid, Curve.Value ?? Oid.FromFriendlyName(Curve.FriendlyName, OidGroup.All).Value);

			byte[] Data = RandomNumberGenerator.GetBytes(64);
			byte[] Signature = Key.SignPki(Data);

			Assert.IsTrue(PublicKey.VerifyData(Data, Signature, GetHashAlgorithm(Key.HashAlgorithmOID),
				DSASignatureFormat.Rfc3279DerSequence), "Certificate does not contain the public key of the request.");
		}

		private static HashAlgorithmName GetHashAlgorithm(string SignatureAlgorithmOid)
		{
			return SignatureAlgorithmOid switch
			{
				"1.2.840.10045.4.3.2" => HashAlgorithmName.SHA256,  // ecdsa-with-SHA256
				"1.2.840.10045.4.3.3" => HashAlgorithmName.SHA384,  // ecdsa-with-SHA384
				"1.2.840.10045.4.3.4" => HashAlgorithmName.SHA512,  // ecdsa-with-SHA512
				_ => throw new AssertFailedException("Unexpected signature algorithm: " + SignatureAlgorithmOid)
			};
		}

		private static async Task AssertIssuedByPebble(X509Certificate2[] Certificates)
		{
			// The root certificate of Pebble is generated when Pebble starts, and is available
			// using its management interface.

			using HttpClient Client = new(new HttpClientHandler()
			{
				ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
			});

			string Pem = await Client.GetStringAsync(management + "roots/0");
			using X509Certificate2 Root = X509Certificate2.CreateFromPem(Pem);
			using X509Chain Chain = new();

			Chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
			Chain.ChainPolicy.CustomTrustStore.Add(Root);
			Chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;

			for (int i = 1; i < Certificates.Length; i++)
				Chain.ChainPolicy.ExtraStore.Add(Certificates[i]);

			Assert.IsTrue(Chain.Build(Certificates[0]), "Certificate not issued by Pebble.");
		}
	}
}
