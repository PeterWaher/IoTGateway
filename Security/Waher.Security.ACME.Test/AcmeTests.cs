using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Runtime.Console;
using Waher.Runtime.Inventory;
using Waher.Security.PKCS;
using Waher.Security.PKCS.Decoders;
using Waher.Security.PKCS.SignatureAlgorithms;

namespace Waher.Security.ACME.Test
{
	/// <summary>
	/// Tests the ACME protocol implementation against the staging environment of Let's Encrypt.
	/// Certificates are ordered for random domain names, but challenges are not responded to, as
	/// that requires the domain names to be controlled, using a published web server or DNS server.
	/// (Failed validations would also count against the rate limits of the staging environment.)
	/// Certificates are issued by <see cref="PebbleTests"/> and <see cref="StagingIssuanceTests"/>.
	/// </summary>
	[TestClass]
	public class AcmeTests
	{
		private const string directory = "https://acme-staging-v02.api.letsencrypt.org/directory";
		private AcmeClient client;

		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(
				typeof(JSON).Assembly,
				typeof(PemDecoder).Assembly,
				typeof(EllipticCurves.EllipticCurve).Assembly);
		}

		[TestInitialize]
		public void TestInitialize()
		{
			this.client = new AcmeClient(new Uri(directory), AccountKeys.GetPersistedKey(directory));
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;
		}

		[TestMethod]
		public async Task ACME_Test_01_GetDirectory()
		{
			AcmeDirectory Directory = await this.client.GetDirectory();
			Assert.IsNotNull(Directory);
			Assert.IsTrue(Directory.CaaIdentities.Length > 0);
			Assert.IsFalse(Directory.ExternalAccountRequired);
			Assert.IsNotNull(Directory.KeyChange);
			Assert.IsNotNull(Directory.NewAccount);
			Assert.IsNull(Directory.NewAuthz);
			Assert.IsNotNull(Directory.NewNonce);
			Assert.IsNotNull(Directory.NewOrder);
			Assert.IsNotNull(Directory.RevokeCert);
			Assert.IsNotNull(Directory.TermsOfService);
			Assert.IsNotNull(Directory.Website);
		}

		[TestMethod]
		public async Task ACME_Test_02_CreateAccount()
		{
			AcmeAccount Account = await this.CreateAccount();
			Assert.IsNotNull(Account);
			Assert.IsNotNull(Account.Location);
			Assert.AreEqual(AcmeAccountStatus.valid, Account.Status);

			// Let's Encrypt no longer stores contact information, so it is not returned.
		}

		private Task<AcmeAccount> CreateAccount()
		{
			// If an account already exists for the key, it is returned.

			return this.client.CreateAccount(["mailto:unit.test@waher.se"], true);
		}

		[TestMethod]
		public async Task ACME_Test_03_GetAccount()
		{
			AcmeAccount Created = await this.CreateAccount();
			AcmeAccount Account = await this.client.GetAccount();
			Assert.IsNotNull(Account);
			Assert.AreEqual(Created.Location, Account.Location);
			Assert.AreEqual(AcmeAccountStatus.valid, Account.Status);
		}

		[TestMethod]
		public async Task ACME_Test_04_UpdateAccount()
		{
			AcmeAccount Account = await this.CreateAccount();
			Account = await Account.Update(["mailto:unit.test@waher.se", "mailto:unit.test2@waher.se"]);
			Assert.IsNotNull(Account);
			Assert.AreEqual(AcmeAccountStatus.valid, Account.Status);
		}

		[TestMethod]
		public async Task ACME_Test_05_NewKey()
		{
			// The key is changed on an account created by the test, so that the account used
			// by the other tests is not affected.

			RSAParameters OldKey = AccountKeys.CreateKey();
			using AcmeClient Client = new(new Uri(directory), OldKey);
			AcmeAccount Account = await Client.CreateAccount([], true);
			AcmeAccount Account2 = await Account.NewKey();

			Assert.AreEqual(Account.Location, Account2.Location);
			Assert.AreEqual(AcmeAccountStatus.valid, Account2.Status);

			// The new key identifies the account, the old key no longer does.

			using (AcmeClient Client2 = new(new Uri(directory), Client.ExportAccountKey(true)))
			{
				AcmeAccount Account3 = await Client2.GetAccount();
				Assert.AreEqual(Account.Location, Account3.Location);
			}

			using (AcmeClient Client3 = new(new Uri(directory), OldKey))
			{
				await Assert.ThrowsExactlyAsync<AcmeAccountDoesNotExistException>(() => Client3.GetAccount());
			}

			await Account2.Deactivate();
		}

		[TestMethod]
		public async Task ACME_Test_06_OrderCertificate()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);

			try
			{
				Assert.IsNotNull(Order);
				Assert.IsTrue(Order.AuthorizationUris.Length > 0);
				Assert.IsNull(Order.Certificate);
				Assert.IsNotNull(Order.Expires);
				Assert.IsNotNull(Order.Finalize);
				Assert.IsTrue(Order.Identifiers.Length > 0);
				Assert.IsNotNull(Order.Location);
				Assert.IsNull(Order.NotAfter);
				Assert.IsNull(Order.NotBefore);
				Assert.AreEqual(AcmeOrderStatus.pending, Order.Status);
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		private async Task<AcmeOrder> OrderCertificate(params string[] Domains)
		{
			AcmeAccount Account = await this.CreateAccount();
			return await Account.OrderCertificate(Domains, null, null);
		}

		private static async Task DeactivateAuthorizations(AcmeOrder Order)
		{
			// Authorizations are deactivated when a test is done, so that pending authorizations
			// do not accumulate.

			foreach (AcmeAuthorization Authorization in await Order.GetAuthorizations())
			{
				if (Authorization.Status == AcmeAuthorizationStatus.pending)
					await Authorization.Deactivate();
			}
		}

		[TestMethod]
		public async Task ACME_Test_07_PollOrder()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);

			try
			{
				AcmeOrder Order2 = await Order.Poll();

				Assert.IsNotNull(Order2);
				Assert.AreEqual(Order.AuthorizationUris.Length, Order2.AuthorizationUris.Length);
				Assert.IsNull(Order2.Certificate);
				Assert.AreEqual(Order.Expires?.Date, Order2.Expires?.Date);
				Assert.AreEqual(Order.Finalize, Order2.Finalize);
				Assert.AreEqual(Order.Identifiers.Length, Order2.Identifiers.Length);
				Assert.AreEqual(Order.Location, Order2.Location);
				Assert.IsNull(Order2.NotAfter);
				Assert.IsNull(Order2.NotBefore);
				Assert.AreEqual(Order.Status, Order2.Status);
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		[TestMethod]
		public async Task ACME_Test_08_Authorizations()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);

			try
			{
				AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();

				Assert.IsNotNull(Authorizations);
				Assert.AreEqual(Order.AuthorizationUris.Length, Authorizations.Length);

				foreach (AcmeAuthorization Authorization in Authorizations)
				{
					Assert.AreEqual("dns", Authorization.Type);
					Assert.AreEqual(AcmeAuthorizationStatus.pending, Authorization.Status);
					Assert.IsTrue(Authorization.Value == DomainName || Authorization.Value == "www." + DomainName);
				}
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		[TestMethod]
		public async Task ACME_Test_09_PollAuthorization()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);

			try
			{
				AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();

				AcmeAuthorization Authorization = await Authorizations[0].Poll();
				Assert.IsNotNull(Authorization);
				Assert.AreEqual(Authorizations[0].Value, Authorization.Value);
				Assert.AreEqual(Authorizations[0].Status, Authorization.Status);
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		[TestMethod]
		public async Task ACME_Test_10_DeactivateAuthorizations()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);
			AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();
			int i, c = Authorizations.Length;

			for (i = 0; i < c; i++)
			{
				Authorizations[i] = await Authorizations[i].Deactivate();
				Assert.AreEqual(AcmeAuthorizationStatus.deactivated, Authorizations[i].Status);
			}
		}

		[TestMethod]
		public async Task ACME_Test_11_Challenges()
		{
			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);

			try
			{
				AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();

				Print(Authorizations);

				foreach (AcmeAuthorization Authorization in Authorizations)
				{
					bool HasHttpChallenge = false;
					bool HasDnsChallenge = false;

					foreach (AcmeChallenge Challenge in Authorization.Challenges)
					{
						Assert.AreEqual(AcmeChallengeStatus.pending, Challenge.Status);
						Assert.IsNotNull(Challenge.Location);

						if (Challenge is AcmeHttpChallenge)
							HasHttpChallenge = true;
						else if (Challenge is AcmeDnsChallenge)
							HasDnsChallenge = true;
					}

					Assert.IsTrue(HasHttpChallenge);
					Assert.IsTrue(HasDnsChallenge);
				}
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		private static void Print(params AcmeAuthorization[] Authorizations)
		{
			foreach (AcmeAuthorization Authorization in Authorizations)
			{
				ConsoleOut.WriteLine(Authorization.Type);
				ConsoleOut.WriteLine(Authorization.Value);
				ConsoleOut.WriteLine(Authorization.Status);
				ConsoleOut.WriteLine();

				Print(Authorization.Value, Authorization.Challenges);
			}
		}

		private static void Print(string DomainName, params AcmeChallenge[] Challenges)
		{
			foreach (AcmeChallenge Challenge in Challenges)
			{
				ConsoleOut.WriteLine(Challenge.Location);
				ConsoleOut.WriteLine(Challenge.Status.ToString());
				ConsoleOut.WriteLine(Challenge.Token);

				if (Challenge is AcmeHttpChallenge HttpChallenge)
				{
					ConsoleOut.WriteLine(HttpChallenge.ResourceName);
					ConsoleOut.WriteLine(HttpChallenge.KeyAuthorization);
				}
				else if (Challenge is AcmeDnsChallenge DnsChallenge)
				{
					ConsoleOut.WriteLine(DnsChallenge.ValidationDomainNamePrefix + DomainName);
					ConsoleOut.WriteLine(DnsChallenge.KeyAuthorization);
				}

				if (Challenge.Validated.HasValue)
					ConsoleOut.WriteLine(Challenge.Validated.Value);

				ConsoleOut.WriteLine();
			}
		}

		[TestMethod]
		[Ignore]
		public async Task ACME_Test_12_GetOrders()
		{
			AcmeAccount Account = await this.client.GetAccount();
			AcmeOrder[] Orders = await Account.GetOrders();

			foreach (AcmeOrder Order in Orders)
			{
				ConsoleOut.WriteLine(Order.Location);
				ConsoleOut.WriteLine(Order.Status);
				ConsoleOut.WriteLine();

				AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();
				Print(Authorizations);
			}
		}

		[TestMethod]
		public async Task ACME_Test_13_WildcardAuthorization()
		{
			// Wildcard domain names are authorized using the domain name without the wildcard,
			// and can only be validated using DNS-based challenges.

			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate("*." + DomainName);

			try
			{
				AcmeAuthorization[] Authorizations = await Order.GetAuthorizations();

				Print(Authorizations);

				Assert.AreEqual(1, Authorizations.Length);
				Assert.AreEqual(DomainName, Authorizations[0].Value);
				Assert.AreEqual(true, Authorizations[0].Wildcard);

				foreach (AcmeChallenge Challenge in Authorizations[0].Challenges)
					Assert.IsTrue(Challenge.Type.StartsWith("dns-"), Challenge.Type);

				Assert.IsTrue(Array.Exists(Authorizations[0].Challenges, Challenge => Challenge is AcmeDnsChallenge));
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		[TestMethod]
		public async Task ACME_Test_14_RejectedIdentifier()
		{
			// Let's Encrypt refuses to issue certificates for example.com.

			await Assert.ThrowsExactlyAsync<AcmeRejectedIdentifierException>(() =>
				this.OrderCertificate("example.com", "www.example.com"));
		}

		[TestMethod]
		public async Task ACME_Test_15_FinalizeOrder()
		{
			// Orders can only be finalized when all authorizations are valid.

			string DomainName = TestDomains.NewDomainName();
			AcmeOrder Order = await this.OrderCertificate(DomainName, "www." + DomainName);

			try
			{
				using RSA RSA = RSA.Create(2048);

				await Assert.ThrowsExactlyAsync<AcmeOrderNotReadyException>(() => Order.FinalizeOrder(
					new PKCS.CertificateRequest(new RsaSha256(RSA))
					{
						CommonName = DomainName,
						SubjectAlternativeNames = [DomainName, "www." + DomainName],
						EMailAddress = "unit.test@waher.se"
					}));
			}
			finally
			{
				await DeactivateAuthorizations(Order);
			}
		}

		[TestMethod]
		public async Task ACME_Test_90_DeactivateAccount()
		{
			// An account created by the test is deactivated, so that the account used by the
			// other tests is not affected.

			using AcmeClient Client = new(new Uri(directory), AccountKeys.CreateKey());
			AcmeAccount Account = await Client.CreateAccount([], true);

			Account = await Account.Deactivate();
			Assert.AreEqual(AcmeAccountStatus.deactivated, Account.Status);

			await Assert.ThrowsExactlyAsync<AcmeUnauthorizedException>(() => Client.GetAccount());
		}
	}
}
