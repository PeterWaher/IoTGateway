using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;

namespace Waher.Security.ACME.Test.Responders
{
	/// <summary>
	/// Publishes responses to HTTP-01 and DNS-01 challenges, using the management interface of
	/// the challenge test server of Pebble (pebble-challtestsrv). The challenge test server acts
	/// as DNS server and web server for all identifiers, when Pebble validates challenges.
	/// </summary>
	internal class ChallTestSrv : IChallengeResponder, IDisposable
	{
		private readonly List<string> tokens = new List<string>();
		private readonly List<string> hosts = new List<string>();
		private readonly string challengeType;
		private HttpClient httpClient;

		/// <summary>
		/// Publishes responses to HTTP-01 and DNS-01 challenges, using the management interface of
		/// the challenge test server of Pebble (pebble-challtestsrv).
		/// </summary>
		/// <param name="ManagementEndpoint">HTTP endpoint of the management interface.</param>
		/// <param name="ChallengeType">Type of challenge to respond to (http-01 or dns-01).</param>
		public ChallTestSrv(Uri ManagementEndpoint, string ChallengeType)
		{
			this.challengeType = ChallengeType;
			this.httpClient = new HttpClient()
			{
				BaseAddress = ManagementEndpoint
			};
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
				if (Challenge.Type != this.challengeType)
					continue;

				if (Challenge is AcmeHttpChallenge HttpChallenge)
				{
					await this.Post("add-http01",
						new KeyValuePair<string, object>("token", HttpChallenge.Token),
						new KeyValuePair<string, object>("content", HttpChallenge.KeyAuthorization));

					this.tokens.Add(HttpChallenge.Token);

					return Challenge;
				}
				else if (Challenge is AcmeDnsChallenge DnsChallenge)
				{
					string Host = DnsChallenge.ValidationDomainNamePrefix + Authorization.Value + ".";

					await this.Post("set-txt",
						new KeyValuePair<string, object>("host", Host),
						new KeyValuePair<string, object>("value", DnsChallenge.KeyAuthorization));

					this.hosts.Add(Host);

					return Challenge;
				}
			}

			return null;
		}

		/// <summary>
		/// Removes published responses.
		/// </summary>
		public async Task Clear()
		{
			foreach (string Token in this.tokens)
				await this.Post("del-http01", new KeyValuePair<string, object>("token", Token));

			foreach (string Host in this.hosts)
				await this.Post("clear-txt", new KeyValuePair<string, object>("host", Host));

			this.tokens.Clear();
			this.hosts.Clear();
		}

		private async Task Post(string Resource, params KeyValuePair<string, object>[] Request)
		{
			using HttpContent Content = new StringContent(JSON.Encode(Request, null), Encoding.UTF8, "application/json");
			using HttpResponseMessage Response = await this.httpClient.PostAsync(Resource, Content);

			Response.EnsureSuccessStatusCode();
		}
	}
}
