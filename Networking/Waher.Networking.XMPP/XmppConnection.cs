using System.Text;
using System.Threading.Tasks;

namespace Waher.Networking.XMPP
{
	/// <summary>
	/// Contains the state of one connection to a broker. A new object is created each time a connection is made. Text from
	/// an old connection, still being processed when a new connection is made, is therefore never mixed with text received
	/// on the new connection.
	/// </summary>
	internal class XmppConnection
	{
		private readonly TextTcpClient client;
		private readonly StringBuilder fragment = new StringBuilder();
		private readonly object synchObject = new object();
		private readonly int nr;
		private ITextTransportLayer transport = null;
		private int fragmentLength = 0;
		private int inputState = 0;
		private int inputDepth = 0;
		private bool processing = false;
		private bool sessionCreated = false;
		private bool negotiated = false;

		/// <summary>
		/// Contains the state of one connection to a broker, whose number is not used.
		/// </summary>
		/// <param name="Client">TCP client used, or null if another transport layer is used.</param>
		internal XmppConnection(TextTcpClient Client)
			: this(Client, 0)
		{
		}

		/// <summary>
		/// Contains the state of one connection to a broker.
		/// </summary>
		/// <param name="Client">TCP client used, or null if another transport layer is used.</param>
		/// <param name="Nr">Number of the connection. Each connection an XMPP client makes has a different number.</param>
		internal XmppConnection(TextTcpClient Client, int Nr)
		{
			this.client = Client;
			this.nr = Nr;
		}

		/// <summary>
		/// Number of the connection. Each connection an XMPP client makes has a different number. It is never zero. XMPP components do not number
		/// their connections. For them, it is zero.
		/// </summary>
		public int Nr => this.nr;

		/// <summary>
		/// TCP client used, or null if another transport layer is used.
		/// </summary>
		public TextTcpClient Client => this.client;

		/// <summary>
		/// Text transport layer used, or null if a TCP client is used.
		/// </summary>
		public ITextTransportLayer Transport
		{
			get => this.transport;
			set => this.transport = value;
		}

		/// <summary>
		/// XML fragment being received.
		/// </summary>
		public StringBuilder Fragment => this.fragment;

		/// <summary>
		/// Length of XML fragment being received.
		/// </summary>
		public int FragmentLength
		{
			get => this.fragmentLength;
			set => this.fragmentLength = value;
		}

		/// <summary>
		/// State of the parser of the stream being received. If negative, text received is ignored.
		/// </summary>
		public int InputState
		{
			get => this.inputState;
			set => this.inputState = value;
		}

		/// <summary>
		/// Depth of the element being received.
		/// </summary>
		public int InputDepth
		{
			get => this.inputDepth;
			set => this.inputDepth = value;
		}

		/// <summary>
		/// If an alternative transport has created its session, i.e. if something has been received from it.
		/// </summary>
		public bool SessionCreated
		{
			get => this.sessionCreated;
			set => this.sessionCreated = value;
		}

		/// <summary>
		/// If the stream has been negotiated. Before that, only what is part of the negotiation can be sent, as a server
		/// answers a stanza written in the middle of the stream negotiation with a stream error.
		/// </summary>
		public bool Negotiated
		{
			get => this.negotiated;
			set => this.negotiated = value;
		}

		/// <summary>
		/// Closes the connection. If the XMPP client was created using a transport layer that was already connected, that
		/// transport layer is not closed.
		/// </summary>
		public async Task Close()
		{
			this.client?.DisposeWhenDone();

			if (this.transport is IAlternativeTransport AlternativeTransport)
			{
				AlternativeTransport.CloseSession();

				// A transport that is still creating its session must not be disposed. It would fail when it continues, and
				// as no one waits for it, the exception would not be caught.
				if (this.sessionCreated)
					await AlternativeTransport.DisposeAsync();
			}
		}

		/// <summary>
		/// Called before received text is processed.
		/// </summary>
		public void BeginProcess()
		{
			lock (this.synchObject)
			{
				this.processing = true;
			}
		}

		/// <summary>
		/// Called when received text has been processed.
		/// </summary>
		public void EndProcess()
		{
			lock (this.synchObject)
			{
				this.processing = false;
			}
		}

		/// <summary>
		/// Gets the beginning of a fragment whose end has not been received.
		/// </summary>
		/// <returns>Beginning of fragment. Is empty if there is none, or if received text is currently being processed.</returns>
		public string GetPartialFragment()
		{
			lock (this.synchObject)
			{
				return this.processing ? string.Empty : this.fragment.ToString();
			}
		}
	}
}
