using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.Test
{
	[TestClass]
	public class XmppQoSMessagingTests : CommunicationTests
	{
		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			SetupSnifferAndLog();
		}

		[ClassCleanup]
		public static async Task ClassCleanup()
		{
			await DisposeSnifferAndLog();
		}

		[TestMethod]
		public async Task QoS_Test_01_Unacknowledged_Service()
		{
			await this.QoSTest(QoSLevel.Unacknowledged);
		}

		[TestMethod]
		public async Task QoS_Test_02_Acknowledged_Service()
		{
			await this.QoSTest(QoSLevel.Acknowledged);
		}

		[TestMethod]
		public async Task QoS_Test_03_Assured_Service()
		{
			await this.QoSTest(QoSLevel.Assured);
		}

		private async Task QoSTest(QoSLevel Level)
		{
			try
			{
				await this.ConnectClients(128, false);

				ManualResetEvent Received = new(false);
				ManualResetEvent Delivered = new(false);

				this.client2.OnNormalMessage += (Sender, e) => { Received.Set(); return Task.CompletedTask; };

				await this.client1.SendMessage(Level, MessageType.Normal, this.client2.FullJID, string.Empty, "Hello", string.Empty, "en",
					string.Empty, string.Empty, (Sender, e) => { Delivered.Set(); return Task.CompletedTask; }, null);

				Assert.IsTrue(Delivered.WaitOne(10000), "Message not delivered properly.");
				Assert.IsTrue(Received.WaitOne(10000), "Message not received properly.");
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		[TestMethod]
		public async Task QoS_Test_04_Timeout()
		{
			ManualResetEvent Done = new(false);
			IqResultEventArgs e2 = null;

			try
			{
				await this.ConnectClients(128, false);

				this.client2.RegisterIqGetHandler("test", "test", (Sender, e) =>
				{
					// Do nothing. Do not return result or error.
					return Task.CompletedTask;
				}, false);

				await this.client1.SendIqGet(this.client2.FullJID, "<test:test xmlns:test='test'/>", (Sender, e) =>
				{
					e2 = e;
					Done.Set();
					return Task.CompletedTask;
				}, null, 1000, 3, true, int.MaxValue);

				Assert.IsTrue(Done.WaitOne(20000), "Retry function not working properly.");
				Assert.IsFalse(e2.Ok, "Request not properly cancelled.");
			}
			finally
			{
				await this.DisposeClients();
			}
		}

		/// <summary>
		/// Assured messages wait until their senders release them. The number of messages that wait is limited, both for each sender, and in
		/// total. Messages that have been released make room for others.
		/// </summary>
		[TestMethod]
		public async Task QoS_Test_05_Assured_Limits()
		{
			const string From1 = "sender1@example.org/a";
			const string From2 = "sender2@example.org/a";
			const string Ok = "result";
			const string Error = "error";

			NestingTests.TestTransport Transport = new();
			List<string> Received = [];
			string Response = null;
			int NrRequests = 0;

			Transport.OnTextSent += (_, Text) =>
			{
				Response = Text;
				return Task.FromResult(true);
			};

			XmppClient Client = new(Transport, XmppState.Connected, "<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>",
				"</stream:stream>", "receiver@example.org/a", typeof(XmppQoSMessagingTests).Assembly)
			{
				MaxAssuredMessagesPendingFromSource = 2,
				MaxAssuredMessagesPendingTotal = 3
			};

			try
			{
				Client.OnNormalMessage += (_, e) =>
				{
					lock (Received)
					{
						Received.Add(e.Body);
					}

					return Task.CompletedTask;
				};

				await Request(string.Empty, "<query xmlns='" + XmppClient.NamespaceRoster + "'><item jid='sender1@example.org' subscription='both'/></query>");
				await Request(string.Empty, "<query xmlns='" + XmppClient.NamespaceRoster + "'><item jid='sender2@example.org' subscription='both'/></query>");

				for (int Round = 1; Round <= 2; Round++)
				{
					Assert.AreEqual(Ok, await Send(From1, "A"));
					Assert.AreEqual(Ok, await Send(From1, "B"));
					Assert.AreEqual(Error, await Send(From1, "C"));		// Too many from the same sender.
					Assert.AreEqual(Ok, await Send(From1, "A"));		// Repeated, as the sender did not receive the response.
					Assert.AreEqual(Ok, await Send(From2, "D"));
					Assert.AreEqual(Error, await Send(From2, "E"));		// Too many in total.

					Assert.AreEqual(Ok, await Release(From1, "A"));
					Assert.AreEqual(Ok, await Release(From1, "A"));		// Repeated. The message is not received again.
					Assert.AreEqual(Ok, await Send(From2, "E"));

					Assert.AreEqual(Ok, await Release(From1, "B"));
					Assert.AreEqual(Ok, await Release(From2, "D"));
					Assert.AreEqual(Ok, await Release(From2, "E"));

					for (int i = 0; i < 100 && Received.Count < 4 * Round; i++)
						await Task.Delay(50);

					Received.Sort();
					Assert.AreEqual(Round == 1 ? "ABDE" : "AABBDDEE", string.Concat(Received));
				}
			}
			finally
			{
				await Client.DisposeAsync();
			}

			Task<string> Send(string From, string Id)
			{
				return Request(From, "<assured xmlns='" + XmppClient.NamespaceQualityOfServiceCurrent + "' msgId='" + Id +
					"'><message type='normal'><body>" + Id + "</body></message></assured>");
			}

			Task<string> Release(string From, string Id)
			{
				return Request(From, "<deliver xmlns='" + XmppClient.NamespaceQualityOfServiceCurrent + "' msgId='" + Id + "'/>");
			}

			async Task<string> Request(string From, string Content)
			{
				string Id = "r" + (++NrRequests).ToString();

				Response = null;
				await Transport.Receive("<iq type='set' id='" + Id + "' to='receiver@example.org/a'" +
					(string.IsNullOrEmpty(From) ? string.Empty : " from='" + From + "'") + ">" + Content + "</iq>");

				for (int i = 0; i < 100 && Response is null; i++)
					await Task.Delay(50);

				Assert.Contains("id='" + Id + "'", Response ?? string.Empty);
				return Response.Contains("type='" + Error + "'") ? Error : Ok;
			}
		}
	}
}
