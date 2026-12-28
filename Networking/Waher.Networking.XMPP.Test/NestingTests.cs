using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Contracts;
using Waher.Networking.XMPP.Events;
using Waher.Script;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Stanzas are received from others. If elements are nested too deeply, recursive processing exhausts the stack, which
	/// terminates the process. Such stanzas are ignored. If they closed the connection, any sender could disconnect the receiver.
	/// </summary>
	[TestClass]
	public class NestingTests
	{
		private const int Many = 50000;
		private const string Stream = " xmlns:stream='http://etherx.jabber.org/streams'>";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(10);

		private static string Nest(string Before, string Inner, string After, int Levels)
		{
			StringBuilder sb = new();

			sb.Insert(0, Before, Levels);
			sb.Append(Inner);
			sb.Insert(sb.Length, After, Levels);

			return sb.ToString();
		}

		/// <summary>
		/// Message with a form containing nested sections.
		/// </summary>
		private static string Message(string Id, int Levels)
		{
			return "<message id='" + Id + "' type='normal' from='sender@example.org/a' to='receiver@example.org'><body>" + Id + "</body>" +
				"<x xmlns='jabber:x:data' type='form'><page xmlns='http://jabber.org/protocol/xdata-layout'>" +
				Nest("<section>", string.Empty, "</section>", Levels) + "</page></x></message>";
		}

		[TestMethod]
		public async Task Test_01_Client()
		{
			TestTransport Transport = new();
			TaskCompletionSource<string> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);
			XmppClient Client = new(Transport, XmppState.Connected, "<stream:stream xmlns='jabber:client'" + Stream, "</stream:stream>",
				"receiver@example.org", typeof(NestingTests).Assembly);

			try
			{
				Client.OnNormalMessage += (_, e) =>
				{
					Received.TrySetResult(e.Id);
					return Task.CompletedTask;
				};

				Assert.IsTrue(await Transport.Receive(Message("1", Expression.MaxNestingDepth)));
				Assert.IsTrue(await Transport.Receive(Message("2", Many)));
				Assert.AreEqual(XmppState.Connected, Client.State);

				Assert.IsTrue(await Transport.Receive(Message("3", 50)));
				Assert.AreEqual("3", await Received.Task.WaitAsync(timeout));
				Assert.AreEqual(XmppState.Connected, Client.State);
			}
			finally
			{
				await Client.DisposeAsync();
			}
		}

		[TestMethod]
		public async Task Test_02_Component()
		{
			TcpListener Listener = new(IPAddress.Loopback, 0);
			TaskCompletionSource<string> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);
			XmppComponent Component = null;

			Listener.Start();
			try
			{
				Component = new XmppComponent("127.0.0.1", ((IPEndPoint)Listener.LocalEndpoint).Port, "receiver.example.org", "secret",
					"collaboration", "test", "Test component");

				Component.OnNormalMessage += (_, e) =>
				{
					Received.TrySetResult(e.Id);
					return Task.CompletedTask;
				};

				using TcpClient Server = await Listener.AcceptTcpClientAsync().WaitAsync(timeout);
				NetworkStream Data = Server.GetStream();

				await WaitFor(Data, Stream).WaitAsync(timeout);		// A server answers the stream header of the component.
				await Send(Data, "<?xml version='1.0'?><stream:stream id='1' from='receiver.example.org' xmlns='jabber:component:accept'" + Stream);
				await WaitFor(Data, "</handshake>").WaitAsync(timeout);
				await Send(Data, "<handshake/>");

				await Send(Data, Message("1", Expression.MaxNestingDepth));
				await Send(Data, Message("2", Many));
				await Send(Data, Message("3", 50));

				Assert.AreEqual("3", await Received.Task.WaitAsync(timeout));
				Assert.AreEqual(XmppState.Connected, Component.State);
			}
			finally
			{
				if (Component is not null)
					await Component.DisposeAsync();

				Listener.Stop();
			}
		}

		[TestMethod]
		public void Test_03_NormalizeContract()
		{
			XmlDocument Doc = new();
			StringBuilder sb = new();
			string Max = Nest("<a>", string.Empty, "</a>", Expression.MaxNestingDepth - 1);

			Doc.LoadXml(Max);
			Contract.NormalizeXml(Doc.DocumentElement, sb, string.Empty);
			Assert.IsTrue(XML.IsValidXml(sb.ToString()));

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
			{
				Doc.LoadXml(Nest("<a>", string.Empty, "</a>", Levels));     // Does not check nesting.
				Assert.ThrowsExactly<XmlNestingDepthException>(() => Contract.NormalizeXml(Doc.DocumentElement, new StringBuilder(), string.Empty));
			}
		}

		[TestMethod]
		public async Task Test_04_ParseContract()
		{
			const int LevelsOutside = 4;	// Contract, human readable text, paragraph and text.

			static XmlDocument LoadContract(int Levels)
			{
				XmlDocument Doc = new();

				Doc.LoadXml("<contract xmlns='" + ContractsClient.NamespaceSmartContractsCurrent +		// Does not check nesting.
					"' visibility='Public' duration='P1Y' archiveReq='P1Y' archiveOpt='P1Y' canActAsTemplate='false'>" +
					"<Nop xmlns='urn:example'/><parts><open/></parts><humanReadableText xml:lang='en'><paragraph>" +
					Nest("<bold>", "<text>x</text>", "</bold>", Levels) + "</paragraph></humanReadableText></contract>");

				return Doc;
			}

			XmlDocument Doc = LoadContract(Expression.MaxNestingDepth - LevelsOutside);
			ParsedContract Parsed = await Contract.Parse(Doc.DocumentElement, null, false);

			Assert.IsNotNull(Parsed);
			Assert.HasCount(1, Parsed.Contract.ForHumans);
			Assert.IsNotNull(await Contract.Parse(Doc.DocumentElement, null, true));
			Assert.IsNotNull(await Contract.Parse(Doc, null));

			foreach (int Levels in new int[] { Expression.MaxNestingDepth - LevelsOutside + 1, Many })
			{
				Doc = LoadContract(Levels);

				Assert.IsNull(await Contract.Parse(Doc.DocumentElement, null, false));
				await Assert.ThrowsExactlyAsync<XmlNestingDepthException>(() => Contract.Parse(Doc.DocumentElement, null, true));
				await Assert.ThrowsExactlyAsync<XmlNestingDepthException>(() => Contract.Parse(Doc, null));
			}
		}

		[TestMethod]
		[DataRow("clientSignature")]
		[DataRow("serverSignature")]
		public void Test_05_ParseIdentity(string Element)
		{
			XmlElement LoadIdentity(int Levels)
			{
				XmlDocument Doc = new();

				Doc.LoadXml("<identity xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' id='1'><" + Element + ">" +
					Nest("<a>", "AQID", "</a>", Levels) + "</" + Element + "></identity>");		// Does not check nesting.

				return Doc.DocumentElement;
			}

			LegalIdentity Identity = LegalIdentity.Parse(LoadIdentity(Expression.MaxNestingDepth - 2));

			Assert.AreEqual("1", Identity.Id);
			CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, Element == "clientSignature" ? Identity.ClientSignature : Identity.ServerSignature);

			foreach (int Levels in new int[] { Expression.MaxNestingDepth - 1, Many })
				Assert.ThrowsExactly<XmlNestingDepthException>(() => LegalIdentity.Parse(LoadIdentity(Levels)));
		}

		internal static async Task Send(NetworkStream Stream, string Xml)
		{
			await Stream.WriteAsync(Encoding.UTF8.GetBytes(Xml));
		}

		internal static async Task<string> WaitFor(NetworkStream Stream, string Text)
		{
			StringBuilder sb = new();
			byte[] Buffer = new byte[1024];

			while (!sb.ToString().Contains(Text))
			{
				int Nr = await Stream.ReadAsync(Buffer);
				if (Nr == 0)
					throw new Exception("Connection closed.");

				sb.Append(Encoding.UTF8.GetString(Buffer, 0, Nr));
			}

			return sb.ToString();
		}

		internal class TestTransport : ITextTransportLayer
		{
			public event TextEventHandler OnTextSent;
			public event TextEventHandler OnTextReceived;

			public bool Paused => false;

			public void Continue()
			{
			}

			public Task<bool> Receive(string Xml)
			{
				return this.OnTextReceived(this, Xml);
			}

			public Task<bool> SendAsync(string Text)
			{
				return this.SendAsync(Text, null, null);
			}

			public async Task<bool> SendAsync(string Text, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback, object State)
			{
				TextEventHandler h = this.OnTextSent;
				if (h is not null)
					await h(this, Text);

				if (DeliveryCallback is not null)
					await DeliveryCallback(this, new DeliveryEventArgs(State, true));

				return true;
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
