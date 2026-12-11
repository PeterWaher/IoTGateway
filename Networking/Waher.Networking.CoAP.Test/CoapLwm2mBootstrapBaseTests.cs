using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Security;

namespace Waher.Networking.CoAP.Test
{
	public class CoapLwm2mBootstrapBaseTests
	{
		protected static string endpointName = null;

		[ClassInitialize(InheritanceBehavior.BeforeEachDerivedClass)]
		public static async Task ClassInitialize(TestContext _)
		{
			// Registering a bootstrap configuration for a new endpoint at:
			// https://leshan.eclipseprojects.io/bs/
			//
			// The configuration contains the bootstrap server account (used by later
			// bootstrap requests), and an account for the Leshan server, where the client
			// registers after bootstrapping. Existing bootstrap information is deleted first,
			// using a Bootstrap-Delete on the root (/), which is what the client supports.

			using RandomNumberGenerator Rnd = RandomNumberGenerator.Create();
			byte[] B = new byte[16];

			Rnd.GetBytes(B);

			endpointName = Hashes.BinaryToString(B);

			using HttpClient Client = new();
			using StringContent Content = new("{\"toDelete\":[\"/\"]," +
				"\"servers\":{\"0\":{\"shortId\":123,\"lifetime\":300,\"defaultMinPeriod\":1," +
				"\"notifIfDisabled\":true,\"binding\":\"U\"}}," +
				"\"security\":{" +
				"\"0\":{\"uri\":\"coap://leshan.eclipseprojects.io:5783\",\"bootstrapServer\":true," +
				"\"securityMode\":\"NO_SEC\",\"publicKeyOrId\":[],\"serverPublicKey\":[],\"secretKey\":[]}," +
				"\"1\":{\"uri\":\"coap://leshan.eclipseprojects.io:5683\",\"bootstrapServer\":false," +
				"\"securityMode\":\"NO_SEC\",\"publicKeyOrId\":[],\"serverPublicKey\":[],\"secretKey\":[]," +
				"\"serverId\":123}}}",
				Encoding.UTF8, "application/json");
			using HttpResponseMessage Response = await Client.PostAsync(
				"https://leshan.eclipseprojects.io/bs/api/bootstrap/" + endpointName, Content,
				CancellationToken.None);

			string ResponseContent = await Response.Content.ReadAsStringAsync(
				CancellationToken.None);

			if (!Response.IsSuccessStatusCode)
			{
				throw new System.Exception(Response.StatusCode.ToString() + " " +
					Response.ReasonPhrase + ": " + ResponseContent);
			}
		}
	}
}
