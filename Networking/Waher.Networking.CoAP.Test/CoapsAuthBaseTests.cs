using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Security;

namespace Waher.Networking.CoAP.Test
{
	public class CoapsAuthBaseTests
	{
		protected static string userName = null;
		protected static byte[] password = null;

		[ClassInitialize(InheritanceBehavior.BeforeEachDerivedClass)]
		public static async Task ClassInitialize(TestContext _)
		{
			// Registering Leshan endpoint at:
			// https://leshan.eclipseprojects.io/#/clients

			using RandomNumberGenerator Rnd = RandomNumberGenerator.Create();
			byte[] B1 = new byte[16];
			byte[] B2 = new byte[16];

			Rnd.GetBytes(B1);
			Rnd.GetBytes(B2);

			userName = Hashes.BinaryToString(B1);
			password = B2;

			using HttpClient Client = new();
			using StringContent Content = new("{\"endpoint\":\"" + userName + "\"," +
				"\"tls\":{\"mode\":\"psk\",\"details\":{\"identity\":\"" +
				userName + "\",\"key\":\"" + Hashes.BinaryToString(B2) + "\"}}}",
				Encoding.UTF8, "application/json");
			using HttpResponseMessage Response = await Client.PutAsync(
				"https://leshan.eclipseprojects.io/api/security/clients/", Content,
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
