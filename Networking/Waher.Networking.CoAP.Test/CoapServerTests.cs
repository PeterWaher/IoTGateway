using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Events;
using Waher.Networking.CoAP.CoRE;
using Waher.Networking.CoAP.Options;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;

namespace Waher.Networking.CoAP.Test
{
	[TestClass]
	public class CoapServerTests : CoapServerTestsBase
	{
		[TestMethod]
		public async Task CoAP_Server_Test_01_GET()
		{
			// Default test resource
			object Response = await this.Get("coap://127.0.0.1:5693/test");
			Assert.AreEqual(ResponseTest, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_02_Root()
		{
			object Response = await this.Get("coap://127.0.0.1:5693/");
			Assert.AreEqual(ResponseRoot, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_03_Discover()
		{
			LinkDocument Doc = await this.Get("coap://127.0.0.1:5693/.well-known/core") as LinkDocument;
			Assert.IsNotNull(Doc);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_04_Separate()
		{
			// Resource which cannot be served immediately and which cannot be acknowledged in a piggy-backed way
			object Response = await this.Get("coap://127.0.0.1:5693/separate");
			Assert.AreEqual(ResponseTest, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_05_LongPath()
		{
			// Long path resource
			object Response = await this.Get("coap://127.0.0.1:5693/seg1");
			Assert.AreEqual(ResponseTest, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_06_LongPath()
		{
			// Long path resource
			object Response = await this.Get("coap://127.0.0.1:5693/seg1/seg2");
			Assert.AreEqual(ResponseTest, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_07_LongPath()
		{
			// Long path resource
			object Response = await this.Get("coap://127.0.0.1:5693/seg1/seg2/seg3");
			Assert.AreEqual(ResponseTest, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_08_Large()
		{
			// Large resource
			object Response = await this.Get("coap://127.0.0.1:5693/large");
			Assert.AreEqual(ResponseLarge, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_09_LargeSeparate()
		{
			// Large resource
			object Response = await this.Get("coap://127.0.0.1:5693/large-separate");
			Assert.AreEqual(ResponseLarge, Response);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_10_MultiFormat()
		{
			// Resource that exists in different content formats (text/plain utf8 and application/xml)
			string s = await this.Get("coap://127.0.0.1:5693/multi-format", new CoapOptionAccept(0)) as string;
			AssertNotNull(s);

			XmlDocument Xml = await this.Get("coap://127.0.0.1:5693/multi-format", new CoapOptionAccept(41)) as XmlDocument;
			AssertNotNull(Xml);
		}

		private static void AssertNotNull(object Obj)
		{
			Assert.IsTrue(Obj is not null);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_11_Hierarchical()
		{
			// Hierarchical link description entry
			Assert.AreEqual(ResponseHierarchical, (await this.Get("coap://127.0.0.1:5693/path")).ToString());
			Assert.AreEqual("/path/sub1", await this.Get("coap://127.0.0.1:5693/path/sub1"));
			Assert.AreEqual("/path/sub2", await this.Get("coap://127.0.0.1:5693/path/sub2"));
			Assert.AreEqual("/path/sub3", await this.Get("coap://127.0.0.1:5693/path/sub3"));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_12_Query()
		{
			// Hierarchical link description entry
			Assert.AreEqual("?A=1&B=2", await this.Get("coap://127.0.0.1:5693/query?A=1&B=2"));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_13_Observable()
		{
			// Observable resource which changes every 5 seconds
			AssertNotNull(await this.Observe("coap://127.0.0.1:5693/obs") as string);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_14_Observable_Large()
		{
			// Observable resource which changes every 5 seconds
			AssertNotNull(await this.Observe("coap://127.0.0.1:5693/obs-large") as string);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_15_Observable_NON()
		{
			// Observable resource which changes every 5 seconds
			AssertNotNull(await this.Observe("coap://127.0.0.1:5693/obs-non") as string);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_16_Observable_Pumping()
		{
			// Observable resource which changes every 5 seconds
			AssertNotNull(await this.Observe("coap://127.0.0.1:5693/obs-pumping") as string);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_17_Observable_Pumping_NON()
		{
			// Observable resource which changes every 5 seconds
			AssertNotNull(await this.Observe("coap://127.0.0.1:5693/obs-pumping-non") as string);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_18_POST()
		{
			// Perform POST transaction with responses containing several Location-Query options (CON mode)
			await this.Post("coap://127.0.0.1:5693/location-query", Encoding.UTF8.GetBytes("Hello"), 64, new CoapOptionContentFormat(0));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_19_POST_Large()
		{
			// Large resource that can be created using POST method

			string s = "0123456789";
			s = s + s + s + s + s + s + s + s + s + s;
			s = s + s + s + s + s + s + s + s + s + s;
			s += s;

			await this.Post("coap://127.0.0.1:5693/large-create", Encoding.UTF8.GetBytes(s), 64, new CoapOptionContentFormat(0));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_20_POST_Large_Response()
		{
			// Handle POST with two-way blockwise transfer

			string s = "0123456789";
			s = s + s + s + s + s + s + s + s + s + s;
			s = s + s + s + s + s + s + s + s + s + s;
			s += s;

			await this.Post("coap://127.0.0.1:5693/large-post", Encoding.UTF8.GetBytes(s), 64, new CoapOptionContentFormat(0));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_21_PUT()
		{
			// Large resource that can be updated using PUT method
			await this.Put("coap://127.0.0.1:5693/large-update", Encoding.UTF8.GetBytes("Hello"), 64, new CoapOptionContentFormat(0));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_22_PUT_Large()
		{
			// Large resource that can be updated using PUT method

			string s = "0123456789";
			s = s + s + s + s + s + s + s + s + s + s;
			s = s + s + s + s + s + s + s + s + s + s;
			s += s;

			await this.Put("coap://127.0.0.1:5693/large-update", Encoding.UTF8.GetBytes(s), 64, new CoapOptionContentFormat(0));
		}

		[TestMethod]
		public async Task CoAP_Server_Test_23_EmptyMessages()
		{
			// §4.1, RFC 7252: Empty messages, such as the acknowledgement of a separate response,
			// must not contain a token, options or payload. Some implementations treat them as
			// message format errors otherwise.

			InMemorySniffer Sniffer = new("Test");
			this.client.Add(Sniffer);

			object Response = await this.Get("coap://127.0.0.1:5693/separate");
			Assert.AreEqual(ResponseTest, Response);

			DateTime Timeout = DateTime.Now.AddSeconds(10);
			SnifferTxBinary Ack = null;

			while (Ack is null && DateTime.Now < Timeout)
			{
				foreach (SnifferEvent Event in Sniffer.ToArray())
				{
					if (Event is SnifferTxBinary TxBinary && TxBinary.Count >= 4 && TxBinary.Data[TxBinary.Offset + 1] == 0)
					{
						Ack = TxBinary;
						break;
					}
				}

				if (Ack is null)
					await Task.Delay(100);
			}

			Assert.IsNotNull(Ack, "No empty message sent.");
			Assert.AreEqual(4, Ack.Count);
		}

		[TestMethod]
		public async Task CoAP_Server_Test_24_ErrorResponses()
		{
			// §4.2, RFC 7252: Reset messages must be empty. Errors are returned in responses,
			// piggy-backed in the acknowledgement of a confirmable request.

			await this.AssertErrorResponse(CoapCode.NotFound, Callback =>
				this.client.GET("coap://127.0.0.1:5693/unknown", true, this.clientCredentials, Callback, null));

			await this.AssertErrorResponse(CoapCode.MethodNotAllowed, Callback =>
				this.client.DELETE("coap://127.0.0.1:5693/test", true, this.clientCredentials, Callback, null));

			await this.AssertErrorResponse(CoapCode.NotAcceptable, Callback =>
				this.client.GET("coap://127.0.0.1:5693/multi-format", true, this.clientCredentials, Callback, null,
					new CoapOptionAccept(50)));  // application/json
		}

		private async Task AssertErrorResponse(CoapCode ExpectedCode, Func<EventHandlerAsync<CoapResponseEventArgs>, Task> Request)
		{
			ManualResetEvent Done = new(false);
			CoapResponseEventArgs Response = null;

			await Request((Sender, e) =>
			{
				Response = e;
				Done.Set();
				return Task.CompletedTask;
			});

			Assert.IsTrue(Done.WaitOne(10000), "No response received.");
			Assert.IsFalse(Response.Ok);
			Assert.AreEqual(CoapMessageType.ACK, Response.Message.Type);
			Assert.AreEqual(ExpectedCode, Response.Message.Code);
		}

		/*
		</obs-reset>,
		</validate>;title="Resource which varies",	(Test with ETag)
		*/
	}
}
