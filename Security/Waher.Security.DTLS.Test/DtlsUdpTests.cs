using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Events;
using Waher.Events.Console;
using Waher.Runtime.Inventory;

namespace Waher.Security.DTLS.Test
{
	/// <summary>
	/// Tests the DTLS client endpoint against the public Leshan sandbox, which uses an
	/// independent implementation of DTLS, supporting Connection IDs (RFC 9146).
	/// </summary>
	[TestClass]
	public class DtlsUdpTests : DtlsUdpTestsBase
	{
		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(typeof(ICipher).Assembly);
			Log.Register(new ConsoleEventSink());
		}

		[ClassInitialize]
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

		protected override IPEndPoint GetRemoteEndpoint()
		{
			return new IPEndPoint(Dns.GetHostAddresses("leshan.eclipseprojects.io", AddressFamily.InterNetwork)[0], 5684);
		}
	}
}
