using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;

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
		private readonly HashSet<string> pushedRosterItems = new HashSet<string>(StringComparer.CurrentCultureIgnoreCase);
		private readonly object synchObject = new object();
		private readonly int nr;
		private ITextTransportLayer transport = null;
		private int fragmentLength = 0;
		private int inputState = 0;
		private int inputDepth = 0;
		private bool processing = false;
		private bool sessionCreated = false;
		private bool negotiated = false;
		private bool rosterFetched = false;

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
		/// If the server has responded to a request for the roster on the connection. The roster is fetched at most once per connection.
		/// </summary>
		public bool RosterFetched
		{
			get => this.rosterFetched;
			set => this.rosterFetched = value;
		}

		/// <summary>
		/// Bare JIDs of contacts the server has informed the client about, while the client was fetching the roster on the connection. The
		/// roster can be older than that information, even if it is processed later. The corresponding items in the roster are therefore
		/// ignored.
		/// </summary>
		public HashSet<string> PushedRosterItems => this.pushedRosterItems;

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

		/// <summary>
		/// Checks if a fragment is well-formed, apart from its use of namespaces. If so, the stream it was received on is intact, even if the
		/// fragment itself cannot be processed.
		/// </summary>
		/// <param name="Fragment">XML fragment.</param>
		/// <returns>If the fragment is well-formed.</returns>
		public static bool IsWellFormed(string Fragment)
		{
			try
			{
				using (XmlTextReader Reader = CreateReader(Fragment))
				{
					while (Reader.Read())
					{
						// Only checks the XML.
					}
				}

				return true;
			}
			catch (XmlException)
			{
				return false;
			}
		}

		private static XmlTextReader CreateReader(string Fragment)
		{
			return new XmlTextReader(new StringReader(Fragment))
			{
				Namespaces = false,
				Normalization = false,
				DtdProcessing = DtdProcessing.Prohibit,
				XmlResolver = null
			};
		}

		/// <summary>
		/// Checks if XML can be sent as a stanza, i.e. if it is exactly one element, that a recipient can read by itself. If the recipient cannot
		/// read it, it closes the connection. If the XML contains a value provided by somebody else that has not been encoded, it could also
		/// contain another stanza, which the recipient would believe comes from this program.
		/// </summary>
		/// <param name="Xml">XML of stanza. Characters that are not permitted in XML are replaced.</param>
		/// <param name="MaxLength">Maximum number of characters a recipient accepts.</param>
		/// <param name="Reason">Reason the XML cannot be sent. Is null, if it can.</param>
		/// <returns>If the XML can be sent.</returns>
		public static bool CanBeSent(ref string Xml, int MaxLength, out string Reason)
		{
			if (Xml.Length > MaxLength)
			{
				Reason = "It is too large: " + Xml.Length.ToString() + " characters.";
				return false;
			}

			try
			{
				Xml = ReplaceInvalidCharacters(Xml);

				// Is read inside another element, as the recipient reads it inside a stream. The nesting depth is limited.

				XmlNodeList Nodes = XML.ParseXml("<x>" + Xml + "</x>", true).DocumentElement.ChildNodes;

				if (Nodes.Count != 1 || !(Nodes[0] is XmlElement))
					Reason = "It is not one element.";
				else if (Xml.IndexOf("<?", StringComparison.Ordinal) >= 0 && ContainsProcessingInstruction(Xml))
					Reason = "It contains a processing instruction.";
				else
					Reason = null;
			}
			catch (Exception ex)
			{
				Reason = ex.Message;
			}

			return Reason is null;
		}

		private static bool ContainsProcessingInstruction(string Fragment)
		{
			using (XmlTextReader Reader = CreateReader(Fragment))
			{
				while (Reader.Read())
				{
					if (Reader.NodeType == XmlNodeType.ProcessingInstruction || Reader.NodeType == XmlNodeType.XmlDeclaration)
						return true;
				}
			}

			return false;
		}

		/// <summary>
		/// Replaces characters that are not permitted in XML with the replacement character, as done when incorrect text is encoded using UTF-8.
		/// They cannot be read. They can come from references in received XML, as references are not checked.
		/// </summary>
		/// <param name="Xml">XML that can contain such characters.</param>
		/// <returns>XML without such characters.</returns>
		public static string ReplaceInvalidCharacters(string Xml)
		{
			char[] Valid = null;
			int i, c = Xml.Length;

			for (i = 0; i < c; i++)
			{
				if (XmlConvert.IsXmlChar(Xml[i]))
					continue;

				if (i + 1 < c && XmlConvert.IsXmlSurrogatePair(Xml[i + 1], Xml[i]))
					i++;
				else
				{
					if (Valid is null)
						Valid = Xml.ToCharArray();

					Valid[i] = '\ufffd';
				}
			}

			return Valid is null ? Xml : new string(Valid);
		}
	}
}
