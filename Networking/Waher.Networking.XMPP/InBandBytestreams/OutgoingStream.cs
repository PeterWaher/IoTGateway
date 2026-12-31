using System;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.InBandBytestreams
{
	/// <summary>
	/// Class managing the transmission of an in-band bytestream.
	/// </summary>
	public class OutgoingStream : OutgoingByteStream
	{
		private readonly XmppClient client;
		private readonly IEndToEndEncryption e2e;
		private ushort seq = 0;		// Starts again at 0, after 65535.

		internal OutgoingStream(XmppClient Client, string To, string StreamId, int BlockSize, IEndToEndEncryption E2E)
			: base(StreamId, To, BlockSize)
		{
			this.client = Client;
			this.e2e = E2E;
		}

		/// <summary>
		/// Event raised when the stream has been closed or aborted, and its resources have been released.
		/// </summary>
		internal event EventHandler OnDisposed = null;

		/// <summary>
		/// Event raised when stream han been opened.
		/// </summary>
		public EventHandlerAsync<OpenStreamEventArgs> OnOpened = null;

		internal Task Opened(IqResultEventArgs e)
		{
			this.SetOpened();

			return this.OnOpened.Raise(this, new OpenStreamEventArgs(e, this));
		}

		/// <inheritdoc/>
		protected override void Ended(bool Sent)
		{
			this.OnDisposed?.Invoke(this, EventArgs.Empty);
		}

		/// <inheritdoc/>
		protected override async Task<bool> SendBlock(byte[] Block)
		{
			TaskCompletionSource<bool> Received = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<data xmlns='");
			Xml.Append(IbbClient.Namespace);
			Xml.Append("' seq='");
			Xml.Append(this.seq++.ToString());
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.StreamId));
			Xml.Append("'>");
			Xml.Append(Convert.ToBase64String(Block));
			Xml.Append("</data>");

			await this.SendIqSet(Xml.ToString(), (Sender, e) =>
			{
				Received.TrySetResult(e.Ok);
				return Task.CompletedTask;
			});

			return await Received.Task;
		}

		/// <inheritdoc/>
		protected override async Task<bool> SendClose()
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<close xmlns='");
			Xml.Append(IbbClient.Namespace);
			Xml.Append("' sid='");
			Xml.Append(XML.Encode(this.StreamId));
			Xml.Append("'/>");

			await this.SendIqSet(Xml.ToString(), null);

			return true;
		}

		private Task SendIqSet(string Xml, EventHandlerAsync<IqResultEventArgs> Callback)
		{
			if (!(this.e2e is null))
				return this.e2e.SendIqSet(this.client, E2ETransmission.NormalIfNotE2E, this.To, Xml, Callback, null);
			else
				return this.client.SendIqSet(this.To, Xml, Callback, null);
		}
	}
}