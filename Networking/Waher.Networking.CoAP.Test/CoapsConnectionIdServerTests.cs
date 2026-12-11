using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading.Tasks;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;
using Waher.Security;
using Waher.Security.DTLS;

namespace Waher.Networking.CoAP.Test
{
	/// <summary>
	/// Runs the CoAP over DTLS server tests, with Connection IDs (RFC 9146) enabled.
	/// </summary>
	[TestClass]
	public class CoapsConnectionIdServerTests : CoapsServerTests
	{
		private InMemorySniffer clientSniffer;

		protected override void SetupClientServer()
		{
			this.clientSniffer = new InMemorySniffer("Test sniffer");

			this.server = new CoapEndpoint(null, [CoapEndpoint.DefaultCoapsPort + 10],
				new Users(new User(userName, Hashes.BinaryToString(password), "HEX", "CoAP")), "CoAP", false, true, 4);
			this.client = new CoapEndpoint(null, [CoapEndpoint.DefaultCoapsPort + 12],
				null, null, true, false, 0, this.clientSniffer);
			this.clientCredentials = new PresharedKey(userName, password);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_23_ConnectionIds()
		{
			Assert.AreEqual(4, this.server.ConnectionIdLength.Value);
			Assert.AreEqual(0, this.client.ConnectionIdLength.Value);

			object Response = await this.Get("coaps://127.0.0.1:5694/test");
			Assert.AreEqual(ResponseTest, Response);

			// The client includes the Connection ID of the server in the records it sends.

			DateTime Timeout = DateTime.Now.AddSeconds(10);
			bool Found = false;

			while (!Found && DateTime.Now < Timeout)
			{
				foreach (SnifferEvent Event in this.clientSniffer.ToArray())
				{
					if (Event is SnifferTextEvent TextEvent && TextEvent.Text.Contains(", cid: "))
					{
						Found = true;
						break;
					}
				}

				if (!Found)
					await Task.Delay(100, this.TestContext.CancellationToken);
			}

			Assert.IsTrue(Found, "No records with Connection IDs sent.");
		}

		public TestContext TestContext { get; set; }
	}
}
