using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Waher.Security.ACME.Test.Responders;

namespace Waher.Security.ACME.Test
{
	/// <summary>
	/// Issues certificates using the staging environment of Let's Encrypt, responding to DNS-01
	/// challenges using an acme-dns server (https://github.com/joohoi/acme-dns), so that no web
	/// server needs to be published. The tests are configured using the following environment
	/// variables, and are inconclusive if they are not set:
	///
	/// ACME_TEST_DNS01_DOMAIN: Domain name to issue certificates for. Its _acme-challenge name
	/// must be delegated to the acme-dns server, using a CNAME record pointing to the full domain
	/// name of the acme-dns registration.
	///
	/// ACME_TEST_ACMEDNS_URL: URL of the acme-dns API.
	///
	/// ACME_TEST_ACMEDNS_USERNAME, ACME_TEST_ACMEDNS_PASSWORD, ACME_TEST_ACMEDNS_SUBDOMAIN: User
	/// name, password and sub-domain of the acme-dns registration.
	/// </summary>
	[TestClass]
	public class StagingIssuanceTests
	{
		private const string directory = "https://acme-staging-v02.api.letsencrypt.org/directory";
		private static readonly TimeSpan timeout = TimeSpan.FromMinutes(2);
		private AcmeDns responder;
		private string domainName;
		private AcmeClient client;

		[TestInitialize]
		public void TestInitialize()
		{
			this.domainName = Environment.GetEnvironmentVariable("ACME_TEST_DNS01_DOMAIN");
			this.responder = AcmeDns.FromEnvironment();

			if (string.IsNullOrEmpty(this.domainName) || this.responder is null)
				Assert.Inconclusive("DNS-01 challenges not configured. See the documentation of " + nameof(StagingIssuanceTests) + ".");

			this.client = new AcmeClient(new Uri(directory), AccountKeys.GetPersistedKey(directory));
		}

		[TestCleanup]
		public void TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;

			this.responder?.Dispose();
			this.responder = null;
		}

		[TestMethod]
		public async Task STAGING_Test_01_Issue_Dns01()
		{
			AcmeAccount Account = await this.client.CreateAccount(["mailto:unit.test@waher.se"], true);

			X509Certificate2[] Certificates = await Issuance.IssueCertificate(Account, this.responder,
				timeout, this.domainName, "*." + this.domainName);

			// Certificates issued by the staging environment are not trusted.

			Assert.IsTrue(Certificates.Length > 1);
			Assert.IsTrue(Certificates[0].Issuer.Contains("(STAGING)"), Certificates[0].Issuer);
		}
	}
}
