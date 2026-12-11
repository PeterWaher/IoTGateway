using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Waher.Security;
using Waher.Security.DTLS;

namespace Waher.Networking.CoAP.Test
{
	/// <summary>
	/// Tests Connection IDs (RFC 9146) in CoAP over DTLS, with the client behind a simulated NAT,
	/// whose mapping changes (NAT rebinding).
	/// </summary>
	[TestClass]
	public class CoapsConnectionIdTests : CoapsAuthBaseTests
	{
		private const int ServerPort = CoapEndpoint.DefaultCoapsPort + 20;
		private const int ClientPort = CoapEndpoint.DefaultCoapsPort + 22;

		private readonly IDtlsCredentials credentials = new PresharedKey(userName, password);
		private CoapEndpoint server;
		private CoapEndpoint client;
		private NatSimulator nat;
		private CoapResource observable;
		private List<RemoteEndpointChangedEventArgs> endpointChanges;
		private int counter;

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.client is not null)
			{
				await this.client.DisposeAsync();
				this.client = null;
			}

			if (this.server is not null)
			{
				await this.server.DisposeAsync();
				this.server = null;
			}

			this.nat?.Dispose();
			this.nat = null;
		}

		/// <summary>
		/// Creates the server and client endpoints, and the NAT between them.
		/// </summary>
		/// <param name="ServerConnectionIdLength">Connection ID length of server, passed on
		/// to the constructor, or null to use the constructor without Connection IDs.</param>
		/// <param name="ClientConnectionIdLength">Connection ID length of client, passed on
		/// to the constructor, or null to use the constructor without Connection IDs.</param>
		private void Setup(int? ServerConnectionIdLength, int? ClientConnectionIdLength)
		{
			Users Users = new(new User(userName, Hashes.BinaryToString(password), "HEX", "CoAP"));

			if (ServerConnectionIdLength.HasValue)
				this.server = new CoapEndpoint(null, [ServerPort], Users, "CoAP", false, true, ServerConnectionIdLength.Value);
			else
				this.server = new CoapEndpoint(null, [ServerPort], Users, "CoAP", false, true);

			if (ClientConnectionIdLength.HasValue)
				this.client = new CoapEndpoint(null, [ClientPort], null, null, true, false, ClientConnectionIdLength.Value);
			else
				this.client = new CoapEndpoint(null, [ClientPort], null, null, true, false);

			this.endpointChanges = [];
			this.counter = 0;

			this.server.OnRemoteEndpointChanged += (Sender, e) =>
			{
				lock (this.endpointChanges)
				{
					this.endpointChanges.Add(e);
				}

				return Task.CompletedTask;
			};

			this.server.Register("/echo", async (req, resp) =>
			{
				await resp.RespondAsync(CoapCode.Content, "Hello", 64);
			}, Notifications.None, "Echo resource");

			this.observable = this.server.Register("/obs", async (req, resp) =>
			{
				await resp.RespondAsync(CoapCode.Content, this.counter.ToString(), 64);
			}, Notifications.Acknowledged, "Observable resource, changed by the test", ["observe"]);

			this.nat = new NatSimulator(new IPEndPoint(IPAddress.Loopback, ServerPort));
		}

		[TestMethod]
		public async Task Test_01_Request_NatRebinding()
		{
			this.Setup(4, 0);
			await this.RequestNatRebinding();
		}

		[TestMethod]
		public async Task Test_02_Request_NatRebinding_PropertyConfiguration()
		{
			this.Setup(null, null);

			Assert.IsNull(this.server.ConnectionIdLength);
			Assert.IsNull(this.client.ConnectionIdLength);

			this.server.ConnectionIdLength = 4;
			this.client.ConnectionIdLength = 0;

			await this.RequestNatRebinding();
		}

		private async Task RequestNatRebinding()
		{
			IPEndPoint Mapping1 = this.nat.OutsideEndpoint;
			Assert.AreEqual("Hello", await this.Get("/echo"));

			this.nat.Rebind();
			IPEndPoint Mapping2 = this.nat.OutsideEndpoint;
			Assert.AreNotEqual(Mapping1, Mapping2);

			// The DTLS session survives the new mapping.

			Assert.AreEqual("Hello", await this.Get("/echo"));

			Assert.HasCount(1, this.endpointChanges);
			Assert.AreEqual<object>(Mapping1, this.endpointChanges[0].OldRemoteEndpoint);
			Assert.AreEqual<object>(Mapping2, this.endpointChanges[0].RemoteEndpoint);
		}

		[TestMethod]
		public async Task Test_03_Observe_NatRebinding()
		{
			// Observation registrations follow the client to its new address. Notifications
			// are confirmable, so acknowledgements from the new address must also be matched
			// with the notifications sent.

			this.Setup(4, 0);

			List<string> Notifications = [];
			ulong Token = 0;

			await this.client.Observe(this.Uri("/obs"), true, this.credentials, async (Sender, e) =>
			{
				if (e.Ok)
				{
					Token = e.Message.Token;
					string s = (string)await e.Message.DecodeAsync();

					lock (Notifications)
					{
						Notifications.Add(s);
					}
				}
			}, null);

			await WaitUntil(() => Count(Notifications) == 1);       // Initial response.

			this.counter++;
			await this.observable.TriggerAll();
			await WaitUntil(() => Count(Notifications) == 2);
			await WaitUntil(() => this.server.GetActiveMessageIDs().Length == 0);   // Notification acknowledged.

			IPEndPoint Mapping1 = this.nat.OutsideEndpoint;
			this.nat.Rebind();
			IPEndPoint Mapping2 = this.nat.OutsideEndpoint;

			// The server learns about the new address when the client sends a record from it.

			Assert.AreEqual("Hello", await this.Get("/echo"));
			Assert.HasCount(1, this.endpointChanges);
			Assert.AreEqual<object>(Mapping1, this.endpointChanges[0].OldRemoteEndpoint);
			Assert.AreEqual<object>(Mapping2, this.endpointChanges[0].RemoteEndpoint);

			ObservationRegistration[] Registrations = this.observable.GetRegistrations();
			Assert.HasCount(1, Registrations);
			Assert.AreEqual(Mapping2, Registrations[0].Request.From);

			this.counter++;
			await this.observable.TriggerAll();
			await WaitUntil(() => Count(Notifications) == 3);
			await WaitUntil(() => this.server.GetActiveMessageIDs().Length == 0);   // Acknowledged from new address.

			lock (Notifications)
			{
				Assert.AreSequenceEqual(["0", "1", "2"], Notifications);
			}

			// The registration can be removed from the new address.

			TaskCompletionSource<bool> Unregistered = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.client.UnregisterObservation(this.Uri("/obs"), true, Token, this.credentials, (Sender, e) =>
			{
				Unregistered.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null);

			Assert.IsTrue(await Unregistered.Task.WaitAsync(TimeSpan.FromSeconds(10), 
				this.TestContext.CancellationToken));
			Assert.IsEmpty(this.observable.GetRegistrations());
		}

		[TestMethod]
		public async Task Test_04_PendingNotification_NatRebinding()
		{
			// A confirmable notification is sent to the expired mapping, and is lost. When the 
			// server learns about the new address of the client, retransmissions follow the 
			// client, and the acknowledgement from the new address completes the exchange.

			this.Setup(4, 0);

			List<string> Notifications = [];
			ulong Token = 0;

			await this.client.Observe(this.Uri("/obs"), true, this.credentials, async (Sender, e) =>
			{
				if (e.Ok)
				{
					Token = e.Message.Token;
					string s = (string)await e.Message.DecodeAsync();

					lock (Notifications)
					{
						Notifications.Add(s);
					}
				}
			}, null);

			await WaitUntil(() => Count(Notifications) == 1);       // Initial response.

			this.nat.Rebind();

			this.counter++;
			await this.observable.TriggerAll();
			await WaitUntil(() => this.server.GetActiveMessageIDs().Length == 1);   // Awaiting acknowledgement.

			Assert.AreEqual("Hello", await this.Get("/echo"));       // Server learns the new address.
			Assert.HasCount(1, this.endpointChanges);

			await WaitUntil(() => Count(Notifications) == 2, 20);   // Retransmission received.
			await WaitUntil(() => this.server.GetActiveMessageIDs().Length == 0, 20);

			lock (Notifications)
			{
				Assert.AreSequenceEqual(["0", "1"], Notifications);
			}

			TaskCompletionSource<bool> Unregistered = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.client.UnregisterObservation(this.Uri("/obs"), true, Token, this.credentials, (Sender, e) =>
			{
				Unregistered.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null);

			Assert.IsTrue(await Unregistered.Task.WaitAsync(TimeSpan.FromSeconds(10),
				this.TestContext.CancellationToken));
			Assert.IsEmpty(this.observable.GetRegistrations());
		}

		[TestMethod]
		public async Task Test_05_Constructors()
		{
			Users Users = new(new User(userName, Hashes.BinaryToString(password), "HEX", "CoAP"));

			await CheckConnectionIdLength(new CoapEndpoint(ServerPort, Users, 4), 4);
			await CheckConnectionIdLength(new CoapEndpoint(ServerPort, Users, "CoAP", 8), 8);
			await CheckConnectionIdLength(new CoapEndpoint(null, [ServerPort], Users, "CoAP", false, false, 255), 255);

			// Existing constructors leave Connection IDs disabled.

			await CheckConnectionIdLength(new CoapEndpoint(ServerPort, Users), null);
			await CheckConnectionIdLength(new CoapEndpoint(ServerPort, Users, "CoAP"), null);
			await CheckConnectionIdLength(new CoapEndpoint(null, [ServerPort], Users, "CoAP", false, false), null);

			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { new CoapEndpoint(ServerPort, Users, -1); });
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { new CoapEndpoint(ServerPort, Users, "CoAP", 256); });
			Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { new CoapEndpoint(null, [ServerPort], Users, "CoAP", false, false, -1); });

			CoapEndpoint Endpoint = new(ServerPort, Users);
			try
			{
				Endpoint.ConnectionIdLength = 4;
				Assert.AreEqual(4, Endpoint.ConnectionIdLength.Value);

				Endpoint.ConnectionIdLength = null;
				Assert.IsNull(Endpoint.ConnectionIdLength);

				Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => { Endpoint.ConnectionIdLength = 256; });
				Assert.IsNull(Endpoint.ConnectionIdLength);
			}
			finally
			{
				await Endpoint.DisposeAsync();
			}
		}

		private static async Task CheckConnectionIdLength(CoapEndpoint Endpoint, int? Expected)
		{
			try
			{
				Assert.AreEqual(Expected, Endpoint.ConnectionIdLength);
			}
			finally
			{
				await Endpoint.DisposeAsync();
			}
		}

		private string Uri(string Path)
		{
			return "coaps://127.0.0.1:" + this.nat.InsideEndpoint.Port.ToString() + Path;
		}

		private async Task<object> Get(string Path)
		{
			TaskCompletionSource<object> Result = new(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.client.GET(this.Uri(Path), true, this.credentials, async (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(await e.Message.DecodeAsync());
				else
					Result.TrySetException(new Exception("Request failed."));
			}, null);

			return await Result.Task.WaitAsync(TimeSpan.FromSeconds(10), this.TestContext.CancellationToken);
		}

		private static int Count(List<string> Notifications)
		{
			lock (Notifications)
			{
				return Notifications.Count;
			}
		}

		private static async Task WaitUntil(Func<bool> Condition, int TimeoutSeconds = 10)
		{
			DateTime Timeout = DateTime.Now.AddSeconds(TimeoutSeconds);

			while (!Condition())
			{
				if (DateTime.Now >= Timeout)
					Assert.Fail("Condition not met in time.");

				await Task.Delay(50);
			}
		}

		public TestContext TestContext { get; set; }
	}
}
