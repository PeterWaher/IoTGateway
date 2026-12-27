using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Waher.Events;
using Waher.Networking.Sniffers;
using Waher.Networking.Sniffers.Model;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// When the event log is being sniffed, each logged event generates a message to the remote client. If each failure to send a
	/// message generated a new event, one failure would generate a never-ending sequence of events.
	/// </summary>
	[TestClass]
	public class RemoteSnifferTests
	{
		private const string FullJid = "viewer@example.org/a";
		private const int Many = 10;

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private TestTransport transport;
		private XmppClient client;
		private TestSniffer sniffer;
		private SniffedEventLog eventLog;

		private void Start(string Namespace)
		{
			this.transport = new TestTransport();
			this.client = new XmppClient(this.transport, XmppState.Connected, "<stream:stream xmlns='jabber:client' " +
				"xmlns:stream='http://etherx.jabber.org/streams'>", "</stream:stream>", "neuron@example.org/a", typeof(RemoteSnifferTests).Assembly);
			this.sniffer = new TestSniffer(this.client, Namespace);
			this.eventLog = new SniffedEventLog(this.sniffer);

			Log.Register(this.eventLog);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.eventLog is not null)
			{
				Log.Unregister(this.eventLog);
				await this.sniffer.DisposeAsync();
				await this.client.DisposeAsync();
				this.eventLog = null;
			}
		}

		/// <summary>
		/// Logs events, and checks how many events they lead to.
		/// </summary>
		private async Task LogEvents(string Message, int Count, int NrWarnings)
		{
			for (int i = 0; i < Count; i++)
				Log.Informational(Message, nameof(RemoteSnifferTests));

			for (int i = 0; i < Count + NrWarnings; i++)
				Assert.IsTrue(await this.sniffer.Processed.WaitAsync(timeout), "Event missing.");

			Assert.IsFalse(await this.sniffer.Processed.WaitAsync(100), "Too many events.");
		}

		[TestMethod]
		public async Task Test_01_ControlCharacters()
		{
			this.Start("urn:test");
			await this.LogEvents("A & <B>\u0001", 1, 0);

			Assert.HasCount(1, this.transport.Sent);

			XmlDocument Doc = new();
			Doc.LoadXml(this.transport.Sent[0]);

			Assert.AreEqual("A & <B><SOH>", Doc.DocumentElement.InnerText);
			Assert.IsEmpty(this.eventLog.Warnings);
		}

		[TestMethod]
		public async Task Test_02_NotConnected()
		{
			this.Start("urn:test");

			for (int i = 1; i <= 3; i++)
			{
				this.transport.Connected = false;
				await this.LogEvents("Not sent", Many, 1);
				AssertWarnings(i, "Not connected.", this.eventLog.Warnings);

				this.transport.Connected = true;
				await this.LogEvents("Sent", Many, 0);
				AssertWarnings(i, "Not connected.", this.eventLog.Warnings);
				Assert.HasCount(i * Many, this.transport.Sent);
			}
		}

		[TestMethod]
		public async Task Test_03_InvalidXml()
		{
			int NrUnobserved = 0;

			void UnobservedTaskException(object Sender, UnobservedTaskExceptionEventArgs e)
			{
				if (e.Exception.InnerException is ArgumentException)
				{
					Interlocked.Increment(ref NrUnobserved);
					e.SetObserved();
				}
			}

			TaskScheduler.UnobservedTaskException += UnobservedTaskException;
			try
			{
				this.Start("urn:\u0001");		// Makes all messages invalid.
				await this.LogEvents("Confidential", Many, 1);

				GC.Collect();
				GC.WaitForPendingFinalizers();

				Assert.AreEqual(0, NrUnobserved);
				Assert.IsEmpty(this.transport.Sent);
				AssertWarnings(1, "Not valid XML.", this.eventLog.Warnings);	// What is being sniffed is not logged.
			}
			finally
			{
				TaskScheduler.UnobservedTaskException -= UnobservedTaskException;
			}
		}

		private static void AssertWarnings(int Count, string Reason, Event[] Warnings)
		{
			Assert.HasCount(Count, Warnings);

			foreach (Event Event in Warnings)
			{
				Assert.AreEqual(FullJid, Event.Actor);
				Assert.HasCount(1, Event.Tags);
				Assert.AreEqual(Reason, Event.Tags[0].Value);
			}
		}

		private class TestSniffer(XmppClient Client, string Namespace)
			: RemoteSniffer(FullJid, DateTime.UtcNow.AddHours(1), new CommunicationLayer(false), Client, Namespace)
		{
			public SemaphoreSlim Processed { get; } = new(0);

			public override async Task Process(SnifferInformation Event, CancellationToken Cancel)
			{
				await base.Process(Event, Cancel);
				this.Processed.Release();
			}
		}

		/// <summary>
		/// Forwards logged events to a sniffer, as when the event log is being sniffed.
		/// </summary>
		private class SniffedEventLog(ISniffer Sniffer) : EventSink(nameof(SniffedEventLog))
		{
			private readonly List<Event> warnings = [];

			public Event[] Warnings
			{
				get
				{
					lock (this.warnings)
					{
						return [.. this.warnings];
					}
				}
			}

			public override Task Queue(Event Event)
			{
				if (Event.EventId == "SnifferEventNotSent")
				{
					lock (this.warnings)
					{
						this.warnings.Add(Event);
					}
				}
				else if (Event.Object != nameof(RemoteSnifferTests))
					return Task.CompletedTask;	// From something else.

				Sniffer.Information(Event.Timestamp, Event.Message);
				return Task.CompletedTask;
			}
		}

		private class TestTransport : ITextTransportLayer
		{
			public event TextEventHandler OnTextSent { add { } remove { } }
			public event TextEventHandler OnTextReceived { add { } remove { } }

			public List<string> Sent { get; } = [];
			public bool Connected { get; set; } = true;
			public bool Paused => false;

			public void Continue()
			{
			}

			public Task<bool> SendAsync(string Text)
			{
				return this.SendAsync(Text, null, null);
			}

			public async Task<bool> SendAsync(string Text, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback, object State)
			{
				bool Ok = this.Connected;

				if (Ok && Text.StartsWith("<message"))
					this.Sent.Add(Text);

				if (DeliveryCallback is not null)
					await DeliveryCallback(this, new DeliveryEventArgs(State, Ok));

				return Ok;
			}

			[Obsolete("Use DisposeAsync instead.")]
			public void Dispose()
			{
			}

			public Task DisposeAsync()
			{
				return Task.CompletedTask;
			}
		}
	}
}
