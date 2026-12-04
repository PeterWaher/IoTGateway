using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;

namespace Waher.Security.ACME.Test.Responders
{
	/// <summary>
	/// Publishes responses to DNS-01 challenges, using an acme-dns server
	/// (https://github.com/joohoi/acme-dns). The _acme-challenge name of the domain must be
	/// delegated to the acme-dns server, using a CNAME record pointing to the full domain name
	/// of the acme-dns registration. acme-dns keeps the two most recent responses, which allows
	/// a domain name and its wildcard to be validated at the same time.
	/// </summary>
	internal class AcmeDns : IChallengeResponder, IDisposable
	{
		private readonly string subDomain;
		private HttpClient httpClient;

		/// <summary>
		/// Publishes responses to DNS-01 challenges, using an acme-dns server.
		/// </summary>
		/// <param name="ApiEndpoint">HTTP endpoint of the acme-dns API.</param>
		/// <param name="UserName">User name of the acme-dns registration.</param>
		/// <param name="Password">Password of the acme-dns registration.</param>
		/// <param name="SubDomain">Sub-domain of the acme-dns registration.</param>
		public AcmeDns(Uri ApiEndpoint, string UserName, string Password, string SubDomain)
		{
			string Url = ApiEndpoint.AbsoluteUri;

			if (!Url.EndsWith("/"))
				ApiEndpoint = new Uri(Url + "/");

			this.subDomain = SubDomain;
			this.httpClient = new HttpClient()
			{
				BaseAddress = ApiEndpoint
			};

			this.httpClient.DefaultRequestHeaders.Add("X-Api-User", UserName);
			this.httpClient.DefaultRequestHeaders.Add("X-Api-Key", Password);
		}

		/// <summary>
		/// Creates an acme-dns responder, configured using the environment variables
		/// ACME_TEST_ACMEDNS_URL, ACME_TEST_ACMEDNS_USERNAME, ACME_TEST_ACMEDNS_PASSWORD and
		/// ACME_TEST_ACMEDNS_SUBDOMAIN.
		/// </summary>
		/// <returns>Responder, or null if not configured.</returns>
		public static AcmeDns FromEnvironment()
		{
			string Url = Environment.GetEnvironmentVariable("ACME_TEST_ACMEDNS_URL");
			string UserName = Environment.GetEnvironmentVariable("ACME_TEST_ACMEDNS_USERNAME");
			string Password = Environment.GetEnvironmentVariable("ACME_TEST_ACMEDNS_PASSWORD");
			string SubDomain = Environment.GetEnvironmentVariable("ACME_TEST_ACMEDNS_SUBDOMAIN");

			if (string.IsNullOrEmpty(Url) || string.IsNullOrEmpty(UserName) ||
				string.IsNullOrEmpty(Password) || string.IsNullOrEmpty(SubDomain))
			{
				return null;
			}

			return new AcmeDns(new Uri(Url), UserName, Password, SubDomain);
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			this.httpClient?.Dispose();
			this.httpClient = null;
		}

		/// <summary>
		/// Publishes the response to one of the challenges of an authorization.
		/// </summary>
		/// <param name="Authorization">Authorization.</param>
		/// <returns>Challenge whose response has been published, and that can be acknowledged,
		/// or null, if the authorization has no challenge the responder can respond to.</returns>
		public async Task<AcmeChallenge> Publish(AcmeAuthorization Authorization)
		{
			foreach (AcmeChallenge Challenge in Authorization.Challenges)
			{
				if (Challenge is AcmeDnsChallenge DnsChallenge)
				{
					string Json = JSON.Encode(new KeyValuePair<string, object>[]
					{
						new KeyValuePair<string, object>("subdomain", this.subDomain),
						new KeyValuePair<string, object>("txt", DnsChallenge.KeyAuthorization)
					}, null);

					using HttpContent Content = new StringContent(Json, Encoding.UTF8, "application/json");
					using HttpResponseMessage Response = await this.httpClient.PostAsync("update", Content);

					Response.EnsureSuccessStatusCode();

					return Challenge;
				}
			}

			return null;
		}

		/// <summary>
		/// Removes published responses. (acme-dns only keeps the two most recent responses, so
		/// nothing needs to be removed.)
		/// </summary>
		public Task Clear()
		{
			return Task.CompletedTask;
		}
	}
}
