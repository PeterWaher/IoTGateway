using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.StanzaErrors;
using Waher.Runtime.Collections;
using Waher.Security;
using Waher.Security.ChaChaPoly.E2EE;
using Waher.Security.E2EE;

namespace Waher.Networking.XMPP.P2P
{
	/// <summary>
	/// Class managing end-to-end encryption.
	/// </summary>
	public class EndpointSecurity : IEndToEndEncryption
	{
		private static readonly Random rnd = new Random();

		/// <summary>
		/// urn:ieee:iot:p2p:1.0
		/// </summary>
		public const string IoTHarmonizationP2PIeeeV1 = "urn:ieee:iot:p2p:1.0";

		/// <summary>
		/// urn:nf:iot:p2p:1.0
		/// </summary>
		public const string IoTHarmonizationP2PNeuroFoundationV1 = "urn:nf:iot:p2p:1.0";

		/// <summary>
		/// Current namespace for peer-to-peer communication
		/// </summary>
		public const string IoTHarmonizationP2PCurrent = IoTHarmonizationP2PNeuroFoundationV1;

		/// <summary>
		/// Namespaces supported for Peer-to-peer communication.
		/// </summary>
		public static readonly string[] NamespacesIoTHarmonizationP2P = new string[]
		{
			IoTHarmonizationP2PNeuroFoundationV1,
			IoTHarmonizationP2PIeeeV1
		};

		private readonly Dictionary<string, RemoteEndPoints> contacts;
		private XmppClient client;
		private readonly HashSet<XmppClient> registeredClients = new HashSet<XmppClient>();
		private readonly Dictionary<string, DateTimeOffset> lastPresence = new Dictionary<string, DateTimeOffset>(StringComparer.OrdinalIgnoreCase);
		private readonly System.Threading.SemaphoreSlim presenceSynch = new System.Threading.SemaphoreSlim(1, 1);
		private XmppServerlessMessaging serverlessMessaging;
		private Dictionary<string, IE2eEndpoint> oldKeys = null;
		private Dictionary<string, IE2eEndpoint> keys = null;
		private IE2eEndpoint[] oldKeysSorted = null;
		private IE2eEndpoint[] keysSorted = null;
		private readonly Guid instanceId = Guid.NewGuid();
		private readonly UTF8Encoding encoding = new UTF8Encoding(false, false);
		private readonly object synchObject = new object();
		private readonly int securityStrength;
		private readonly bool ephemeralKeys;
		private Aes256 aes = new Aes256();
		private AeadChaCha20Poly1305 acp = new AeadChaCha20Poly1305();
		private ChaCha20 cha = new ChaCha20();

		private class RemoteEndPoints
		{
			public Dictionary<string, IE2eEndpoint> ByFqn;
			public Dictionary<int, IE2eEndpoint> DefaultByMinStrength;
			public Dictionary<int, IE2eEndpoint> PqcDefaultByMinStrength;
			public bool Aes;
			public bool Cha;
			public bool Acp;
		}

		/// <summary>
		/// Class managing end-to-end encryption.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="SecurityStrength">Desired security strength.</param>
		public EndpointSecurity(XmppClient Client, int SecurityStrength)
			: this(Client, null, SecurityStrength)
		{
		}

		/// <summary>
		/// Class managing end-to-end encryption.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="ServerlessMessaging">Reference to serverless messaging object.</param>
		/// <param name="SecurityStrength">Desired security strength.</param>
		public EndpointSecurity(XmppClient Client, XmppServerlessMessaging ServerlessMessaging, int SecurityStrength)
			: this(Client, ServerlessMessaging, SecurityStrength, null)
		{
		}

		/// <summary>
		/// Class managing end-to-end encryption.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="SecurityStrength">Desired security strength.</param>
		/// <param name="LocalEndpoints">Local endpoints to use</param>
		public EndpointSecurity(XmppClient Client, int SecurityStrength, params IE2eEndpoint[] LocalEndpoints)
			: this(Client, null, SecurityStrength, LocalEndpoints)
		{
		}

		/// <summary>
		/// Class managing end-to-end encryption.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="ServerlessMessaging">Reference to serverless messaging object.</param>
		/// <param name="SecurityStrength">Desired security strength.</param>
		/// <param name="LocalEndpoints">Local endpoints to use</param>
		public EndpointSecurity(XmppClient Client, XmppServerlessMessaging ServerlessMessaging, int SecurityStrength,
			params IE2eEndpoint[] LocalEndpoints)
			: base()
		{
			this.securityStrength = SecurityStrength;
			this.client = Client;
			this.serverlessMessaging = ServerlessMessaging;
			this.contacts = new Dictionary<string, RemoteEndPoints>(StringComparer.CurrentCultureIgnoreCase);

			if (LocalEndpoints is null)
			{
				LocalEndpoints = E2eEndpoint.CreateEndpoints(SecurityStrength, 0, int.MaxValue);
				this.ephemeralKeys = true;
			}
			else
				this.ephemeralKeys = false;

			this.keys = new Dictionary<string, IE2eEndpoint>();
			this.keysSorted = null;

			foreach (IE2eEndpoint Endpoint in LocalEndpoints)
				this.keys[Endpoint.Namespace + "#" + Endpoint.LocalName] = Endpoint;

			if (!(this.client is null))
				this.RegisterHandlers(this.client);
		}

		/// <summary>
		/// Current keys.
		/// </summary>
		internal IE2eEndpoint[] Keys
		{
			get
			{
				this.keysSorted ??= SortedArray(this.keys);
				return this.keysSorted;
			}
		}

		/// <summary>
		/// Previous keys.
		/// </summary>
		internal IE2eEndpoint[] OldKeys
		{
			get
			{
				this.oldKeysSorted ??= SortedArray(this.oldKeys);
				return this.oldKeysSorted;
			}
		}

		/// <summary>
		/// Associated XMPP client, if any.
		/// </summary>
		public XmppClient Client => this.client;

		/// <summary>
		/// Serverless messaging object, if any. While it is set, addresses for peer-to-peer connections are exchanged with other entities,
		/// together with the public keys. Set it to null before disposing of the serverless messaging object.
		/// </summary>
		public XmppServerlessMessaging ServerlessMessaging
		{
			get => this.serverlessMessaging;
			set => this.serverlessMessaging = value;
		}

		private Task Client_CustomPresenceXml(object Sender, CustomPresenceEventArgs e)
		{
			this.AppendE2eInfo(e.Stanza);
			this.serverlessMessaging?.AppendP2pInfo(e.Stanza);

			return Task.CompletedTask;
		}

		/// <summary>
		/// ID of <see cref="IEndToEndEncryption"/> instance.
		/// </summary>
		public Guid InstanceId => this.instanceId;

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public virtual void Dispose()
		{
			XmppClient[] Clients;

			lock (this.registeredClients)
			{
				Clients = new XmppClient[this.registeredClients.Count];
				this.registeredClients.CopyTo(Clients);
			}

			foreach (XmppClient Client in Clients)
				this.UnregisterHandlers(Client);

			this.client = null;

			lock (this.synchObject)
			{
				if (!(this.oldKeys is null))
				{
					foreach (IE2eEndpoint E2e in this.OldKeys)
						E2e.Dispose();
				}

				if (!(this.keys is null))
				{
					foreach (IE2eEndpoint E2e in this.Keys)
						E2e.Dispose();
				}
			}

			lock (this.contacts)
			{
				foreach (RemoteEndPoints Endpoints in this.contacts.Values)
				{
					foreach (IE2eEndpoint Endpoint in Endpoints.ByFqn.Values)
						Endpoint.Dispose();
				}

				this.contacts.Clear();
			}

			lock (this.sentMessages)
			{
				this.sentMessages.Clear();
				this.sentMessagesSize = 0;
			}

			this.aes?.Dispose();
			this.aes = null;

			this.acp?.Dispose();
			this.acp = null;

			this.cha?.Dispose();
			this.cha = null;
		}

		private Task Client_OnStateChanged(object Sender, XmppState NewState)
		{
			if (NewState == XmppState.RequestingSession && this.ephemeralKeys)
				this.GenerateNewKey();

			return Task.CompletedTask;
		}

		/// <summary>
		/// Generates new local keys.
		/// </summary>
		public void GenerateNewKey()
		{
			lock (this.synchObject)
			{
				IE2eEndpoint[] Keys = this.OldKeys;

				this.oldKeys = this.keys;
				this.oldKeysSorted = this.keysSorted;

				if (!(Keys is null))
				{
					foreach (IE2eEndpoint E2e in Keys)
						E2e.Dispose();
				}

				Dictionary<string, IE2eEndpoint> NewKeys = new Dictionary<string, IE2eEndpoint>();

				foreach (KeyValuePair<string, IE2eEndpoint> P in this.keys)
				{
					IE2eEndpoint NewKey = P.Value.Create(this.securityStrength);
					NewKey.Previous = P.Value;
					P.Value.Previous = null;
					NewKeys[P.Key] = NewKey;
				}

				this.keys = NewKeys;
				this.keysSorted = null;
			}
		}

		/// <summary>
		/// Tries to get a registered endpoint security manager from an XMPP client.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="EndpointSecurity">Endpoint security manager, if found.</param>
		/// <returns>If an endpoint security manager was found.</returns>
		public static bool TryGetEndpointSecurity(XmppClient Client, out EndpointSecurity EndpointSecurity)
		{
			if (Client.TryGetTag("E2E", out EndpointSecurity Typed))
			{
				EndpointSecurity = Typed;
				return true;
			}
			else
			{
				EndpointSecurity = null;
				return false;
			}
		}

		/// <summary>
		/// If End-to-End encryption is enabled on an XMPP client.
		/// </summary>
		public static bool IsE2eEncryptionEnabled(XmppClient Client)
		{
			return TryGetEndpointSecurity(Client, out _);
		}

		/// <summary>
		/// Registers XMPP stanza handlers on a client. The first client registered becomes the
		/// main client (<see cref="Client"/>). Further clients, such as peer-to-peer clients created
		/// by <see cref="XmppServerlessMessaging"/>, are registered in addition to it, so that
		/// encrypted stanzas can be received on all of them.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		public virtual void RegisterHandlers(XmppClient Client)
		{
			if (Client is null)
				return;

			lock (this.registeredClients)
			{
				if (!this.registeredClients.Add(Client))
					return;     // Already registered.
			}

			bool IsMain = this.client is null || this.client == Client;
			if (IsMain)
				this.client = Client;

			Client.SetTag("E2E", this);

			#region Neuro-Foundation V1

			Client?.RegisterMessageHandler("aes", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AesMessageHandler, false);
			Client?.RegisterIqGetHandler("aes", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AesIqGetHandler, false);
			Client?.RegisterIqSetHandler("aes", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AesIqSetHandler, false);
			Client?.RegisterMessageHandler("acp", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AcpMessageHandler, false);
			Client?.RegisterIqGetHandler("acp", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AcpIqGetHandler, false);
			Client?.RegisterIqSetHandler("acp", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AcpIqSetHandler, false);
			Client?.RegisterMessageHandler("cha", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.ChaMessageHandler, false);
			Client?.RegisterIqGetHandler("cha", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.ChaIqGetHandler, false);
			Client?.RegisterIqSetHandler("cha", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.ChaIqSetHandler, false);
			Client?.RegisterMessageHandler("unreadable", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.UnreadableMessageHandler, false);
			#endregion

			#region IEEE v1

			Client?.RegisterMessageHandler("aes", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AesMessageHandler, false);
			Client?.RegisterIqGetHandler("aes", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AesIqGetHandler, false);
			Client?.RegisterIqSetHandler("aes", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AesIqSetHandler, false);
			Client?.RegisterMessageHandler("acp", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AcpMessageHandler, false);
			Client?.RegisterIqGetHandler("acp", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AcpIqGetHandler, false);
			Client?.RegisterIqSetHandler("acp", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AcpIqSetHandler, false);
			Client?.RegisterMessageHandler("cha", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.ChaMessageHandler, false);
			Client?.RegisterIqGetHandler("cha", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.ChaIqGetHandler, false);
			Client?.RegisterIqSetHandler("cha", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.ChaIqSetHandler, false);
			Client?.RegisterMessageHandler("unreadable", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.UnreadableMessageHandler, false);
			#endregion

			if (IsMain)
			{
				// Key rotation and key exchange follow the main client only. On other clients, such as peer-to-peer clients, the address of the
				// sender is not verified by a broker. Anyone claiming to be a contact could otherwise replace the keys of that contact.

				Client.RegisterIqSetHandler("synchE2e", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.SynchE2eHandler, false);
				Client.RegisterIqSetHandler("synchE2e", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.SynchE2eHandler, false);

				Client.OnStateChanged += this.Client_OnStateChanged;
				Client.OnPresence += this.Client_OnPresence;
				Client.CustomPresenceXml += this.Client_CustomPresenceXml;
			}
		}

		/// <summary>
		/// Unregisters XMPP stanza handlers
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		public virtual void UnregisterHandlers(XmppClient Client)
		{
			if (Client is null)
				return;

			lock (this.registeredClients)
			{
				this.registeredClients.Remove(Client);
			}

			Client.RemoveTag("E2E");
			if (this.client == Client)
				this.client = null;

			#region Neuro-Foundation V1

			Client?.UnregisterMessageHandler("aes", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AesMessageHandler, false);
			Client?.UnregisterIqGetHandler("aes", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AesIqGetHandler, false);
			Client?.UnregisterIqSetHandler("aes", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AesIqSetHandler, false);
			Client?.UnregisterMessageHandler("acp", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AcpMessageHandler, false);
			Client?.UnregisterIqGetHandler("acp", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AcpIqGetHandler, false);
			Client?.UnregisterIqSetHandler("acp", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.AcpIqSetHandler, false);
			Client?.UnregisterMessageHandler("cha", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.ChaMessageHandler, false);
			Client?.UnregisterIqGetHandler("cha", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.ChaIqGetHandler, false);
			Client?.UnregisterIqSetHandler("cha", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.ChaIqSetHandler, false);
			Client?.UnregisterMessageHandler("unreadable", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.UnreadableMessageHandler, false);
			Client?.UnregisterIqSetHandler("synchE2e", E2eEndpoint.IoTHarmonizationE2ENeuroFoundationV1, this.SynchE2eHandler, false);
			#endregion

			#region IEEE v1

			Client?.UnregisterMessageHandler("aes", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AesMessageHandler, false);
			Client?.UnregisterIqGetHandler("aes", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AesIqGetHandler, false);
			Client?.UnregisterIqSetHandler("aes", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AesIqSetHandler, false);
			Client?.UnregisterMessageHandler("acp", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AcpMessageHandler, false);
			Client?.UnregisterIqGetHandler("acp", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AcpIqGetHandler, false);
			Client?.UnregisterIqSetHandler("acp", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.AcpIqSetHandler, false);
			Client?.UnregisterMessageHandler("cha", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.ChaMessageHandler, false);
			Client?.UnregisterIqGetHandler("cha", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.ChaIqGetHandler, false);
			Client?.UnregisterIqSetHandler("cha", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.ChaIqSetHandler, false);
			Client?.UnregisterMessageHandler("unreadable", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.UnreadableMessageHandler, false);
			Client?.UnregisterIqSetHandler("synchE2e", E2eEndpoint.IoTHarmonizationE2EIeeeV1, this.SynchE2eHandler, false);

			#endregion

			Client.OnStateChanged -= this.Client_OnStateChanged;
			Client.OnPresence -= this.Client_OnPresence;
			Client.CustomPresenceXml -= this.Client_CustomPresenceXml;
		}

		/// <summary>
		/// Parses a set of E2E keys from XML.
		/// </summary>
		/// <param name="E2E">E2E element.</param>
		/// <param name="SecurityStrength">Desired security strength.</param>
		/// <returns>List of E2E keys.</returns>
		public static Dictionary<string, IE2eEndpoint> ParseE2eKeys(XmlElement E2E, int SecurityStrength)
		{
			Dictionary<string, IE2eEndpoint> Endpoints = null;

			foreach (XmlNode N in E2E.ChildNodes)
			{
				if (N is XmlElement E)
				{
					IE2eEndpoint Endpoint = ParseE2eKey(E);

					if (!(Endpoint is null) && Endpoint.SecurityStrength >= SecurityStrength)
					{
						Endpoints ??= new Dictionary<string, IE2eEndpoint>();
						Endpoints[Endpoint.Namespace + "#" + Endpoint.LocalName] = Endpoint;
					}
				}
			}

			return Endpoints;
		}

		/// <summary>
		/// Parses a single E2E key from XML.
		/// </summary>
		/// <param name="E">E2E element.</param>
		/// <returns>E2E keys, if recognized, or null if not.</returns>
		public static IE2eEndpoint ParseE2eKey(XmlElement E)
		{
			if (E2eEndpoint.TryGetEndpoint(E.LocalName, E.NamespaceURI, out IE2eEndpoint Endpoint))
				return Endpoint.Parse(E);
			else
				return null;
		}

		/// <summary>
		/// Adds E2E information about a peer.
		/// </summary>
		/// <param name="FullJID">Full JID of peer.</param>
		/// <param name="E2E">E2E information.</param>
		/// <returns>If information was found and added.</returns>
		public bool AddPeerPkiInfo(string FullJID, XmlElement E2E)
		{
			if (E2E is null)
			{
				this.RemovePeerPkiInfo(FullJID);
				return false;
			}

			try
			{
				Dictionary<string, IE2eEndpoint> Endpoints = null;
				bool Aes = XML.Attribute(E2E, "aes", false);
				bool Cha = XML.Attribute(E2E, "cha", false);
				bool Acp = XML.Attribute(E2E, "acp", false);
				bool HasSymmetricAttributes = Aes || Cha || Acp;

				if (!HasSymmetricAttributes)
				{
					if (!E2E.HasAttribute("aes") &&
						!E2E.HasAttribute("cha") &&
						!E2E.HasAttribute("acp"))
					{
						Aes = Cha = Acp = true;
					}
					else
					{
						this.RemovePeerPkiInfo(FullJID);
						return false;
					}
				}

				if (!(E2E is null))
					Endpoints = ParseE2eKeys(E2E, this.securityStrength);

				if (Endpoints is null)
				{
					this.RemovePeerPkiInfo(FullJID);
					return false;
				}

				bool SymmetricCiphersSupported = true;

				foreach (IE2eEndpoint Endpoint in Endpoints.Values)
				{
					if (!Endpoint.DefaultSymmetricCipher.Supported(E2E))
					{
						SymmetricCiphersSupported = false;
						break;
					}
				}

				if (!SymmetricCiphersSupported)
				{
					ChunkedList<IE2eSymmetricCipher> SymmetricCiphers = new ChunkedList<IE2eSymmetricCipher>(3);
					IE2eSymmetricCipher SymmetricCipher;

					if (Aes)
						SymmetricCiphers.Add(new Aes256());

					if (Cha)
						SymmetricCiphers.Add(new ChaCha20());

					if (Acp)
						SymmetricCiphers.Add(new AeadChaCha20Poly1305());

					if (SymmetricCiphers.Count == 1)
						SymmetricCipher = SymmetricCiphers.FirstItem;
					else
					{
						lock (rnd)
						{
							SymmetricCipher = SymmetricCiphers[rnd.Next(SymmetricCiphers.Count)];
						}
					}

					foreach (IE2eEndpoint Endpoint in Endpoints.Values)
						Endpoint.DefaultSymmetricCipher = SymmetricCipher;
				}

				RemoteEndPoints OldEndpoints;

				lock (this.contacts)
				{
					if (!this.contacts.TryGetValue(FullJID, out OldEndpoints))
						OldEndpoints = null;

					this.contacts[FullJID] = new RemoteEndPoints()
					{
						ByFqn = Endpoints,
						Aes = Aes,
						Cha = Cha,
						Acp = Acp
					};
				}

				if (!(OldEndpoints is null))
				{
					foreach (IE2eEndpoint Endpoint in OldEndpoints.ByFqn.Values)
						Endpoint.Dispose();
				}

				return true;
			}
			catch (Exception)
			{
				this.RemovePeerPkiInfo(FullJID);
				return false;
			}
		}

		/// <summary>
		/// Removes E2E information about a peer.
		/// </summary>
		/// <param name="FullJID">Full JID of peer.</param>
		/// <returns>If E2E information was found and removed.</returns>
		public bool RemovePeerPkiInfo(string FullJID)
		{
			RemoteEndPoints Keys;

			lock (this.contacts)
			{
				if (!this.contacts.TryGetValue(FullJID, out Keys))
					return false;
				else
					this.contacts.Remove(FullJID);
			}

			foreach (IE2eEndpoint Endpoint in Keys.ByFqn.Values)
				Endpoint.Dispose();

			return true;
		}

		/// <summary>
		/// If infomation is available for a given endpoint.
		/// </summary>
		/// <param name="FullJid">Full JID of endpoint.</param>
		/// <returns>If E2E information is available.</returns>
		public bool ContainsKey(string FullJid)
		{
			lock (this.contacts)
			{
				return this.contacts.ContainsKey(FullJid);
			}
		}

		/// <summary>
		/// Gets available E2E options for a given endpoint.
		/// </summary>
		/// <param name="FullJid">Full JID of endpoint.</param>
		/// <returns>Available E2E options for endpoint.</returns>
		public IE2eEndpoint[] GetE2eEndpoints(string FullJid)
		{
			lock (this.contacts)
			{
				if (this.contacts.TryGetValue(FullJid, out RemoteEndPoints Endpoints))
					return SortedArray(Endpoints.ByFqn);
			}

			if (!(this.client is null) && 
				string.Compare(FullJid, this.client.BareJID) == 0)
			{
				StringBuilder Xml = new StringBuilder();

				this.AppendE2eInfo(Xml);

				XmlDocument Doc = XML.ParseXml(Xml.ToString(), true);

				return SortedArray(ParseE2eKeys(Doc.DocumentElement, this.securityStrength) ?? new Dictionary<string, IE2eEndpoint>());
			}

			return Array.Empty<E2eEndpoint>();
		}

		private static IE2eEndpoint[] SortedArray(Dictionary<string, IE2eEndpoint> Endpoints)
		{
			int c = Endpoints?.Count ?? 0;
			IE2eEndpoint[] Result = new IE2eEndpoint[c];

			if (c > 0)
			{
				Endpoints.Values.CopyTo(Result, 0);

				Array.Sort(Result, (ep1, ep2) =>
				{
					int Diff = (ep2.PostQuantumCryptography ? 1 : 0) - (ep1.PostQuantumCryptography ? 1 : 0);
					if (Diff != 0)
						return Diff;

					Diff = (ep2.Safe ? 1 : 0) - (ep1.Safe ? 1 : 0);
					if (Diff != 0)
						return Diff;

					Diff = ep2.SecurityStrength - ep1.SecurityStrength;
					if (Diff != 0)
						return Diff;

					Diff = (ep1.Slow ? 1 : 0) - (ep2.Slow ? 1 : 0);
					if (Diff != 0)
						return Diff;

					Diff = (ep2.SupportsSignatures ? 1 : 0) - (ep1.SupportsSignatures ? 1 : 0);
					if (Diff != 0)
						return Diff;

					return ep2.Score - ep1.Score;
				});
			}

			return Result;
		}

		/// <summary>
		/// Encrypts binary data for transmission to an endpoint.
		/// </summary>
		/// <param name="Id">Id attribute</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="From">From attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Data">Binary data</param>
		/// <returns>Encrypted data (or null if no E2E information is found for endpoint)
		/// together with a reference to the endpoint used for encryption (or null if not found).</returns>
		public Task<KeyValuePair<byte[], IE2eEndpoint>> Encrypt(string Id, string Type, 
			string From, string To, byte[] Data)
		{
			return this.Encrypt(Id, Type, From, To, false, 0, Data);
		}

		/// <summary>
		/// Encrypts binary data for transmission to an endpoint.
		/// </summary>
		/// <param name="Id">Id attribute</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="From">From attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Pqc">If Post-Quantum Cryptography (PQC) is required.</param>
		/// <param name="MinSecurityStrength">Minimum security strength of encryption.</param>
		/// <param name="Data">Binary data</param>
		/// <returns>Encrypted data (or null if no E2E information is found for endpoint)
		/// together with a reference to the endpoint used for encryption (or null if not found).</returns>
		public virtual async Task<KeyValuePair<byte[], IE2eEndpoint>> Encrypt(string Id, string Type, string From, string To,
			bool Pqc, int MinSecurityStrength, byte[] Data)
		{
			IE2eEndpoint RemoteEndpoint = this.FindRemoteEndpoint(To, Pqc, MinSecurityStrength);
			if (RemoteEndpoint is null)
				return new KeyValuePair<byte[], IE2eEndpoint>(null, null);

			IE2eEndpoint EndpointReference = this.FindLocalEndpoint(RemoteEndpoint);
			if (EndpointReference is null)
				return new KeyValuePair<byte[], IE2eEndpoint>(null, null);

			uint Counter = await EndpointReference.GetNextCounter();
			byte[] Encrypted = EndpointReference.DefaultSymmetricCipher.Encrypt(Id, Type, From, To, Counter, Data, EndpointReference, RemoteEndpoint);

			return new KeyValuePair<byte[], IE2eEndpoint>(Encrypted, EndpointReference);
		}

		/// <summary>
		/// Decrypts binary data from an endpoint.
		/// </summary>
		/// <param name="EndpointReference">Endpoint reference.</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="From">From attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Data">Binary data</param>
		/// <param name="SymmetricCipher">Type of symmetric cipher to use to decrypt content.</param>
		/// <returns>Decrypted data, or null if no E2E information is found for endpoint.</returns>
		public virtual Task<byte[]> Decrypt(string EndpointReference, string Id, string Type, string From, string To, byte[] Data,
			IE2eSymmetricCipher SymmetricCipher)
		{
			IE2eEndpoint RemoteEndpoint = this.FindRemoteEndpoint(From, EndpointReference);
			if (RemoteEndpoint is null)
				return Task.FromResult<byte[]>(null);

			IE2eEndpoint LocalEndpoint = this.FindLocalEndpoint(RemoteEndpoint);
			if (LocalEndpoint is null)
				return Task.FromResult<byte[]>(null);

			IE2eSymmetricCipher Cipher = LocalEndpoint.DefaultSymmetricCipher;
			if (!(SymmetricCipher is null) && Cipher.GetType() != SymmetricCipher.GetType())
				Cipher = SymmetricCipher;

			byte[] Decrypted = Cipher.Decrypt(Id, Type, From, To, Data, RemoteEndpoint, LocalEndpoint);

			return Task.FromResult(Decrypted);
		}

		private IE2eEndpoint FindRemoteEndpoint(string RemoteJid, bool Pqc, int MinSecurityStrength)
		{
			return this.FindRemoteEndpoint(RemoteJid, null, Pqc, MinSecurityStrength);
		}

		private IE2eEndpoint FindRemoteEndpoint(string RemoteJid, string EndpointReference)
		{
			return this.FindRemoteEndpoint(RemoteJid, EndpointReference, false, 0);
		}

		private IE2eEndpoint FindRemoteEndpoint(string RemoteJid, string EndpointReference,
			bool Pqc, int MinSecurityStrength)
		{
			lock (this.contacts)
			{
				if (!this.contacts.TryGetValue(RemoteJid, out RemoteEndPoints Endpoints))
					return null;

				if (EndpointReference is null)
				{
					// The choice depends on Pqc and MinSecurityStrength, so it is cached per
					// combination, also when no key meets them (as null). The keys of a contact
					// never change: new keys come in a new RemoteEndPoints object.

					Dictionary<int, IE2eEndpoint> Defaults = Pqc ?
						(Endpoints.PqcDefaultByMinStrength ??= new Dictionary<int, IE2eEndpoint>()) :
						(Endpoints.DefaultByMinStrength ??= new Dictionary<int, IE2eEndpoint>());

					if (!Defaults.TryGetValue(MinSecurityStrength, out IE2eEndpoint Default))
					{
						IE2eEndpoint[] Ordered = SortedArray(Endpoints.ByFqn);
						IE2eEndpoint LastSafeAndFastAndSignaturesAndPqcAndSharedSecrets = null;
						IE2eEndpoint LastSafeAndFastAndSignaturesAndPqc = null;
						IE2eEndpoint LastSafeAndFastAndSignatures = null;
						IE2eEndpoint LastSafeAndFast = null;
						IE2eEndpoint LastSafe = null;
						IE2eEndpoint First = null;

						foreach (IE2eEndpoint Endpoint in Ordered)
						{
							if (Pqc && !Endpoint.PostQuantumCryptography)
								continue;

							if (Endpoint.SecurityStrength < MinSecurityStrength)
								continue;

							First ??= Endpoint;

							if (Endpoint.Safe)
							{
								LastSafe = Endpoint;

								if (!Endpoint.Slow)
								{
									LastSafeAndFast = Endpoint;

									if (Endpoint.SupportsSignatures)
									{
										LastSafeAndFastAndSignatures = Endpoint;

										if (Endpoint.PostQuantumCryptography)
										{
											LastSafeAndFastAndSignaturesAndPqc = Endpoint;

											if (!Endpoint.SharedSecretUseCipherText)
												LastSafeAndFastAndSignaturesAndPqcAndSharedSecrets = Endpoint;
										}
									}
								}
							}
						}

						// A key that does not meet the requirements is never used, not even as a
						// last resort: if no key meets them, nothing is encrypted.

						Default =
							LastSafeAndFastAndSignaturesAndPqcAndSharedSecrets ??
							LastSafeAndFastAndSignaturesAndPqc ??
							LastSafeAndFastAndSignatures ??
							LastSafeAndFast ?? LastSafe ??
							First;

						Defaults[MinSecurityStrength] = Default;
					}

					return Default;
				}

				if (EndpointReference.IndexOf('#') < 0)
					EndpointReference = E2eEndpoint.IoTHarmonizationE2ECurrent + "#" + EndpointReference;
				else
					EndpointReference = EndpointReference.Replace("urn:ieee:", "urn:nf:");

				if (Endpoints.ByFqn.TryGetValue(EndpointReference, out IE2eEndpoint Selected))
					return Selected;
				else
					return null;
			}
		}

		/// <summary>
		/// Encrypts binary data that can be sent to an XMPP client out of band.
		/// </summary>
		/// <param name="Id">ID Attribute.</param>
		/// <param name="Type">Type Attribute.</param>
		/// <param name="From">From attribute.</param>
		/// <param name="To">To attribute.</param>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Encrypted">Encrypted data will be stored here.</param>
		/// <returns>If encryption was possible, a reference to the endpoint performing the encryption, null otherwise.</returns>
		public Task<IE2eEndpoint> Encrypt(string Id, string Type, string From,
			string To, Stream Data, Stream Encrypted)
		{
			return this.Encrypt(Id, Type, From, To, false, 0, Data, Encrypted);
		}

		/// <summary>
		/// Encrypts binary data that can be sent to an XMPP client out of band.
		/// </summary>
		/// <param name="Id">ID Attribute.</param>
		/// <param name="Type">Type Attribute.</param>
		/// <param name="From">From attribute.</param>
		/// <param name="To">To attribute.</param>
		/// <param name="Pqc">If Post-Quantum Cryptography (PQC) is required.</param>
		/// <param name="MinSecurityStrength">Minimum security strength of encryption.</param>
		/// <param name="Data">Data to encrypt.</param>
		/// <param name="Encrypted">Encrypted data will be stored here.</param>
		/// <returns>If encryption was possible, a reference to the endpoint performing the encryption, null otherwise.</returns>
		public virtual async Task<IE2eEndpoint> Encrypt(string Id, string Type, string From,
			string To, bool Pqc, int MinSecurityStrength, Stream Data, Stream Encrypted)
		{
			IE2eEndpoint RemoteEndpoint = this.FindRemoteEndpoint(To, Pqc, MinSecurityStrength);
			if (RemoteEndpoint is null)
				return null;

			IE2eEndpoint LocalEndpoint = this.FindLocalEndpoint(RemoteEndpoint);
			if (LocalEndpoint is null)
				return null;

			uint Counter = await LocalEndpoint.GetNextCounter();
			await LocalEndpoint.DefaultSymmetricCipher.Encrypt(Id, Type, From, To, Counter, Data, Encrypted, LocalEndpoint, RemoteEndpoint);

			return LocalEndpoint;
		}

		/// <summary>
		/// Decrypts binary data received from an XMPP client out of band.
		/// </summary>
		/// <param name="EndpointReference">Endpoint reference.</param>
		/// <param name="Id">ID Attribute.</param>
		/// <param name="Type">Type Attribute.</param>
		/// <param name="From">From attribute.</param>
		/// <param name="To">To attribute.</param>
		/// <param name="Data">Data to decrypt.</param>
		/// <param name="SymmetricCipher">Type of symmetric cipher to use to decrypt content.</param>
		/// <returns>Decrypted data, if decryption was possible from the recipient, or null if not.</returns>
		public virtual async Task<Stream> Decrypt(string EndpointReference, string Id, string Type, string From, string To, Stream Data,
			IE2eSymmetricCipher SymmetricCipher)
		{
			IE2eEndpoint RemoteEndpoint = this.FindRemoteEndpoint(From, EndpointReference);
			if (RemoteEndpoint is null)
				return null;

			IE2eEndpoint LocalEndpoint = this.FindLocalEndpoint(RemoteEndpoint);
			if (LocalEndpoint is null)
				return null;

			IE2eSymmetricCipher Cipher = LocalEndpoint.DefaultSymmetricCipher;
			if (!(SymmetricCipher is null) && Cipher.GetType() != SymmetricCipher.GetType())
				Cipher = SymmetricCipher;

			return await Cipher.Decrypt(Id, Type, From, To, Data, RemoteEndpoint, LocalEndpoint);
		}

		/// <summary>
		/// Encrypts XML data for transmission to an endpoint.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="From">From attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="DataXml">XML data</param>
		/// <param name="Xml">Output</param>
		/// <returns>If E2E information was available and encryption was possible.</returns>
		public Task<bool> Encrypt(XmppClient Client, string Id, string Type, string From, string To,
			string DataXml, StringBuilder Xml)
		{
			return this.Encrypt(Client, Id, Type, From, To, false, 0, DataXml, Xml);
		}

		/// <summary>
		/// Encrypts XML data for transmission to an endpoint.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="From">From attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Pqc">If Post-Quantum Cryptography (PQC) is required.</param>
		/// <param name="MinSecurityStrength">Minimum security strength of encryption.</param>
		/// <param name="DataXml">XML data</param>
		/// <param name="Xml">Output</param>
		/// <returns>If E2E information was available and encryption was possible.</returns>
		public virtual async Task<bool> Encrypt(XmppClient Client, string Id, string Type, string From,
			string To, bool Pqc, int MinSecurityStrength, string DataXml, StringBuilder Xml)
		{
			bool SniffE2eInfo = Client.HasSniffers && Client.TryGetTag("ShowE2E", out bool b) && b;
			IE2eEndpoint RemoteEndpoint = this.FindRemoteEndpoint(To, Pqc, MinSecurityStrength);
			if (RemoteEndpoint is null)
			{
				if (SniffE2eInfo)
					Client.Warning("Remote E2E endpoint not found. Unable to encrypt message.");

				return false;
			}

			IE2eEndpoint LocalEndpoint = this.FindLocalEndpoint(RemoteEndpoint);
			if (LocalEndpoint is null)
			{
				if (SniffE2eInfo)
					Client.Warning("Local E2E endpoint matching remote endpoint not found. Unable to encrypt message.");

				return false;
			}

			byte[] Data = this.encoding.GetBytes(DataXml);
			uint Counter = await LocalEndpoint.GetNextCounter();
			bool Result = LocalEndpoint.DefaultSymmetricCipher.Encrypt(Id, Type, From, To, Counter, Data, Xml, LocalEndpoint, RemoteEndpoint);

			if (SniffE2eInfo)
				Client.Information(DataXml);

			return Result;
		}

		/// <summary>
		/// Returns the local endpoint that matches a given remote endpoint.
		/// </summary>
		/// <param name="RemoteEndpoint">Remote endpoint.</param>
		/// <returns>Matching key, or null if none found.</returns>
		public IE2eEndpoint FindLocalEndpoint(IE2eEndpoint RemoteEndpoint)
		{
			return this.FindLocalEndpoint(RemoteEndpoint.LocalName, RemoteEndpoint.Namespace);
		}

		/// <summary>
		/// Returns the local endpoint that matches a given key name.
		/// </summary>
		/// <param name="KeyName">Key (algorithm) name.</param>
		/// <returns>Matching key, or null if none found.</returns>
		public IE2eEndpoint FindLocalEndpoint(string KeyName)
		{
			return this.FindLocalEndpoint(KeyName, E2eEndpoint.IoTHarmonizationE2ECurrent);
		}

		/// <summary>
		/// Returns the local endpoint that matches a given key name and namespace.
		/// </summary>
		/// <param name="KeyName">Key (algorithm) name.</param>
		/// <param name="KeyNamespace">Optional Key (algorithm) namespace.</param>
		/// <returns>Matching key, or null if none found.</returns>
		public IE2eEndpoint FindLocalEndpoint(string KeyName, string KeyNamespace)
		{
			if (string.IsNullOrEmpty(KeyNamespace))
				KeyNamespace = E2eEndpoint.IoTHarmonizationE2ECurrent;

			if (this.keys?.TryGetValue(KeyNamespace + "#" + KeyName, out IE2eEndpoint Result) ?? false)
				return Result;
			else
				return null;
		}

		/// <summary>
		/// Returns the local endpoint that matches a given type.
		/// </summary>
		/// <param name="KeyType">Type of key to get.</param>
		/// <returns>Key, if found, or null if not.</returns>
		public IE2eEndpoint FindLocalEndpoint(Type KeyType)
		{
			lock (this.synchObject)
			{
				foreach (IE2eEndpoint Endpoint in this.Keys)
				{
					if (Endpoint.GetType() == KeyType)
						return Endpoint;
				}
			}

			if (!typeof(IE2eEndpoint).IsAssignableFrom(KeyType.GetTypeInfo()))
				throw new ArgumentException("Not assignable from " + typeof(IE2eEndpoint).FullName, nameof(KeyType));

			return null;
		}

		/// <summary>
		/// Returns the local endpoint that matches a given public key.
		/// </summary>
		/// <param name="PublicKey">Public key</param>
		/// <returns>Key, if found, or null if not.</returns>
		public IE2eEndpoint FindLocalEndpoint(byte[] PublicKey)
		{
			if (PublicKey is null)
				return null;

			string s = Convert.ToBase64String(PublicKey);

			lock (this.synchObject)
			{
				foreach (IE2eEndpoint Endpoint in this.Keys)
				{
					if (Endpoint.PublicKeyBase64 == s)
						return Endpoint;
				}
			}

			return null;
		}

		/// <summary>
		/// Returns all local endpoints that are compatible with a given public key,
		/// based on its length.
		/// </summary>
		/// <param name="PublicKey">Public key.</param>
		/// <returns>Array (possibly empty) of local endpoints with public keys
		/// matching in length to <paramref name="PublicKey"/>.</returns>
		public IE2eEndpoint[] FindCompatibleLocalEndpoints(byte[] PublicKey)
		{
			ChunkedList<IE2eEndpoint> Result = null;
			int Len = PublicKey?.Length ?? 0;

			lock (this.synchObject)
			{
				foreach (IE2eEndpoint Endpoint in this.Keys)
				{
					if ((Endpoint.PublicKey?.Length ?? 0) == Len)
					{
						Result ??= new ChunkedList<IE2eEndpoint>();
						Result.Add(Endpoint);
					}
				}
			}

			return Result?.ToArray() ?? Array.Empty<IE2eEndpoint>();
		}

		/// <summary>
		/// Decrypts XML data from an endpoint.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="From">From attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="E2eElement">Encrypted XML data</param>
		/// <param name="SymmetricCipher">Type of symmetric cipher to use to decrypt content.</param>
		/// <returns>Decrypted XML, together with an endpoint reference, if successful, null otherwise..</returns>
		public virtual Tuple<string, string> Decrypt(XmppClient Client, string Id, string Type, string From, string To, XmlElement E2eElement,
			IE2eSymmetricCipher SymmetricCipher)
		{
			bool SniffE2eInfo = Client.HasSniffers && Client.TryGetTag("ShowE2E", out bool b) && b;
			string EndpointReference = XML.Attribute(E2eElement, "r");
			IE2eEndpoint RemoteEndpoint = this.FindRemoteEndpoint(From, EndpointReference);
			if (RemoteEndpoint is null)
			{
				if (SniffE2eInfo)
					Client.Error("Remote E2E endpoint not found. Unable to decrypt message.");

				return null;
			}

			IE2eEndpoint LocalEndpoint = this.FindLocalEndpoint(RemoteEndpoint);
			if (LocalEndpoint is null)
			{
				if (SniffE2eInfo)
					Client.Error("Local E2E endpoint matching remote endpoint not found. Unable to decrypt message.");

				return null;
			}

			IE2eSymmetricCipher Cipher = LocalEndpoint.DefaultSymmetricCipher;
			if (!(SymmetricCipher is null) && Cipher.GetType() != SymmetricCipher.GetType())
				Cipher = SymmetricCipher;

			string Xml;

			try
			{
				Xml = Cipher.Decrypt(Id, Type, From, To, E2eElement, RemoteEndpoint, LocalEndpoint);
			}
			catch (Exception ex)
			{
				// Some algorithms throw an exception, if the wrong keys are used.

				Client.Error(ex.Message);
				return null;
			}

			if (Xml is null)
				return null;

			if (SniffE2eInfo)
				Client.Information(Xml);

			return new Tuple<string, string>(Xml, EndpointReference);
		}

		/// <summary>
		/// Tries to parse decrypted XML. If neither the endpoints nor the cipher can verify what is decrypted, using the wrong keys results in text
		/// that is not XML.
		/// </summary>
		/// <param name="Xml">Decrypted XML.</param>
		/// <param name="Doc">Parsed XML document, if successful.</param>
		/// <returns>If the XML could be parsed.</returns>
		private static bool TryParseXml(string Xml, out XmlDocument Doc)
		{
			try
			{
				Doc = XML.ParseXml(Xml, true);
				return !(Doc.DocumentElement is null);
			}
			catch (Exception)
			{
				Doc = null;
				return false;
			}
		}

		private Task AesMessageHandler(object Sender, MessageEventArgs e)
		{
			return this.E2eMessageHandler(Sender, e, this.aes);
		}

		private Task AcpMessageHandler(object Sender, MessageEventArgs e)
		{
			return this.E2eMessageHandler(Sender, e, this.acp);
		}

		private Task ChaMessageHandler(object Sender, MessageEventArgs e)
		{
			return this.E2eMessageHandler(Sender, e, this.cha);
		}

		private Task E2eMessageHandler(object Sender, MessageEventArgs e, IE2eSymmetricCipher Cipher)
		{
			XmppClient Client = Sender as XmppClient;
			Tuple<string, string> T = this.Decrypt(Client, e.Id, e.Message.GetAttribute("type"), e.From, e.To, e.Content, Cipher);
			if (T is null || !TryParseXml(T.Item1, out XmlDocument Doc))
				return this.ReturnUnableToDecrypt(Client, e);

			MessageEventArgs e2 = new MessageEventArgs(Client, Doc.DocumentElement)
			{
				From = e.From,
				To = e.To,
				Id = e.Id,
				E2eEncryption = this,
				E2eReference = T.Item2,
				Envelope = e
			};

			Client.ProcessMessage(e2);

			return Task.CompletedTask;
		}

		/// <summary>
		/// Informs the sender of a message that it is unreadable, i.e. that it cannot be decrypted or verified. The sender can synchronize E2E parameters,
		/// and send the message again. Errors are never answered. Neither are messages in chat rooms, nor messages from senders that are not permitted
		/// to synchronize E2E parameters.
		/// </summary>
		/// <param name="Client">XMPP Client that received the message.</param>
		/// <param name="e">Encrypted message.</param>
		private Task ReturnUnableToDecrypt(XmppClient Client, MessageEventArgs e)
		{
			if (e.Type == MessageType.Error || e.Type == MessageType.GroupChat || string.IsNullOrEmpty(e.Id) || !this.CanSynchronizeE2e(e.FromBareJID))
			{
				Client.Error("Unable to decrypt or verify message.");
				return Task.CompletedTask;
			}

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<unreadable xmlns=\"");
			Xml.Append(E2eEndpoint.IoTHarmonizationE2ECurrent);
			Xml.Append("\"/>");
			Xml.Append(Client.ExceptionToXmppXml(new ForbiddenException("Unable to decrypt or verify message.", e.Message)));

			return Client.SendMessage(QoSLevel.Unacknowledged, MessageType.Error, e.Id, e.From, Xml.ToString(), string.Empty,
				string.Empty, string.Empty, string.Empty, string.Empty, null, null);
		}

		/// <summary>
		/// Tries to get a symmetric cipher from a reference.
		/// </summary>
		/// <param name="LocalName">Local Name</param>
		/// <param name="Namespace">Namespace</param>
		/// <param name="Cipher">Symmetric cipher, if found.</param>
		/// <returns>If a symmetric cipher was found with the given name.</returns>
		public virtual bool TryGetSymmetricCipher(string LocalName, string Namespace, out IE2eSymmetricCipher Cipher)
		{
			switch (LocalName)
			{
				case "aes": Cipher = this.aes; return true;
				case "acp": Cipher = this.acp; return true;
				case "cha": Cipher = this.cha; return true;
			}

			Cipher = null;
			return false;
		}

		/// <summary>
		/// Response handler for E2E encrypted iq stanzas
		/// </summary>
		/// <param name="Sender">Sender of event</param>
		/// <param name="e">Event arguments</param>
		protected virtual async Task IqResult(object Sender, IqResultEventArgs e)
		{
			XmppClient Client = Sender as XmppClient;
			XmlElement E = e.FirstElement;
			object[] P = (object[])e.State;
			EventHandlerAsync<IqResultEventArgs> Callback = (EventHandlerAsync<IqResultEventArgs>)P[0];
			object State = P[1];

			if (E is null || !this.TryGetSymmetricCipher(E.LocalName, E.NamespaceURI, out IE2eSymmetricCipher Cipher))
				Cipher = null;

			if (!(Cipher is null))
			{
				Tuple<string, string> T = this.Decrypt(Client, e.Id, e.Response.GetAttribute("type"), e.From, e.To, E, Cipher);
				if (T is null || !TryParseXml(EmbedIq(e.Id, e.From, e.To, e.Ok ? "result" : "error", T.Item1), out XmlDocument Doc))
				{
					await ReportRequestFailed(Client, e.Id, e.From, Callback, State,
						new UndefinedConditionException("Unable to decrypt or verify response.", null));
					return;
				}

				IqResultEventArgs e2 = new IqResultEventArgs(this, T.Item2, Cipher,
					Doc.DocumentElement, e.Id, e.To, e.From, e.Ok, State);
				await Callback.Raise(Sender, e2);
			}
			else if (!e.Ok && this.IsForbidden(e.ErrorElement))
			{
				E2ETransmission E2ETransmission = (E2ETransmission)P[2];
				string To = (string)P[4];
				string Xml = (string)P[5];
				string Type = (string)P[6];
				int RetryTimeout = (int)P[7];
				int NrRetries = (int)P[8];
				bool DropOff = (bool)P[9];
				int MaxRetryTimeout = (int)P[10];
				bool PkiSynchronized = (bool)P[11];

				if (PkiSynchronized)
				{
					e.State = State;
					await Callback.Raise(Sender, e);
				}
				else
				{
					await this.SynchronizeE2e(To, async (Sender2, e2) =>
					{
						if (e2.Ok)
						{
							// The request is sent as a new request, with a new ID. Recipients remember responses returned, and would
							// return the same error again, if they receive a request with the same ID.

							await this.SendIq(Client, E2ETransmission, null, To, Xml, Type, Callback, State,
								RetryTimeout, NrRetries, DropOff, MaxRetryTimeout, true);
						}
						else
						{
							e.State = State;
							await Callback.Raise(Sender, e);
						}
					});
				}
				;
			}
			else
			{
				e.State = State;
				await Callback.Raise(Sender, e);
			}
		}

		/// <summary>
		/// Reports to the sender of a request that it failed, when there is no error from the recipient to report.
		/// </summary>
		/// <param name="Client">XMPP Client used to send the request.</param>
		/// <param name="Id">ID of request.</param>
		/// <param name="To">Recipient of request.</param>
		/// <param name="Callback">Method to call.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="Reason">Why the request failed.</param>
		private static Task ReportRequestFailed(XmppClient Client, string Id, string To, EventHandlerAsync<IqResultEventArgs> Callback,
			object State, StanzaExceptionException Reason)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<iq xmlns='");
			Xml.Append(XmppClient.NamespaceClient);
			Xml.Append("' type='error' id='");
			Xml.Append(XML.Encode(Id));
			Xml.Append("' from='");
			Xml.Append(XML.Encode(To));
			Xml.Append("'>");
			Xml.Append(Client.ExceptionToXmppXml(Reason));
			Xml.Append("</iq>");

			XmlDocument Doc = XML.ParseXml(Xml.ToString(), true);

			return Callback.Raise(Client, new IqResultEventArgs(Doc.DocumentElement, Id, Client.FullJID, To, false, State));
		}

		private bool IsForbidden(XmlElement E)
		{
			if (E is null)
				return false;

			XmlElement E2;

			foreach (XmlNode N in E.ChildNodes)
			{
				E2 = N as XmlElement;
				if (E2 is null)
					continue;

				if (E2.LocalName == "forbidden" && E2.NamespaceURI == XmppClient.NamespaceXmppStanzas)
					return true;
			}

			return false;
		}

		private static string EmbedIq(string Id, string From, string To, string Type, string Content)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<iq xmlns=\"jabber:client\" id=\"");
			Xml.Append(XML.Encode(Id));
			Xml.Append("\" from=\"");
			Xml.Append(XML.Encode(From));
			Xml.Append("\" to=\"");
			Xml.Append(XML.Encode(To));
			Xml.Append("\" type=\"");
			Xml.Append(Type);
			Xml.Append("\">");
			Xml.Append(Content);
			Xml.Append("</iq>");

			return Xml.ToString();
		}

		private Task AesIqGetHandler(object Sender, IqEventArgs e)
		{
			return this.E2eIqGetHandler(Sender, e, this.aes);
		}

		private Task AcpIqGetHandler(object Sender, IqEventArgs e)
		{
			return this.E2eIqGetHandler(Sender, e, this.acp);
		}

		private Task ChaIqGetHandler(object Sender, IqEventArgs e)
		{
			return this.E2eIqGetHandler(Sender, e, this.cha);
		}

		private async Task E2eIqGetHandler(object Sender, IqEventArgs e, IE2eSymmetricCipher Cipher)
		{
			XmppClient Client = Sender as XmppClient;
			Tuple<string, string> T = this.Decrypt(Client, e.Id, e.IQ.GetAttribute("type"), e.From, e.To, e.Query, Cipher);
			if (T is null || !TryParseXml(EmbedIq(e.Id, e.From, e.To, "get", T.Item1), out XmlDocument Doc))
			{
				await ReturnUnableToDecrypt(Client, e);
				return;
			}

			IqEventArgs e2 = new IqEventArgs(Client, this, T.Item2, Cipher, Doc.DocumentElement, e.Id, e.To, e.From);
			await Client.ProcessIqGet(e2);
		}

		private Task AesIqSetHandler(object Sender, IqEventArgs e)
		{
			return this.E2eIqSetHandler(Sender, e, this.aes);
		}

		private Task AcpIqSetHandler(object Sender, IqEventArgs e)
		{
			return this.E2eIqSetHandler(Sender, e, this.acp);
		}

		private Task ChaIqSetHandler(object Sender, IqEventArgs e)
		{
			return this.E2eIqSetHandler(Sender, e, this.cha);
		}

		private async Task E2eIqSetHandler(object Sender, IqEventArgs e, IE2eSymmetricCipher Cipher)
		{
			XmppClient Client = Sender as XmppClient;
			Tuple<string, string> T = this.Decrypt(Client, e.Id, e.IQ.GetAttribute("type"), e.From, e.To, e.Query, Cipher);
			if (T is null || !TryParseXml(EmbedIq(e.Id, e.From, e.To, "set", T.Item1), out XmlDocument Doc))
			{
				await ReturnUnableToDecrypt(Client, e);
				return;
			}

			IqEventArgs e2 = new IqEventArgs(Client, this, T.Item2, Cipher, Doc.DocumentElement, e.Id, e.To, e.From);
			await Client.ProcessIqSet(e2);
		}

		/// <summary>
		/// Returns an error to the sender of a request that cannot be decrypted or verified. In contrast to other responses, it is not
		/// remembered by the client. The sender can synchronize E2E information, and send the request again. Earlier versions do this using
		/// the same ID, and would receive the same error again, even if the request can be decrypted.
		/// </summary>
		/// <param name="Client">XMPP Client that received the request.</param>
		/// <param name="e">Encrypted request.</param>
		private static Task ReturnUnableToDecrypt(XmppClient Client, IqEventArgs e)
		{
			string Xml = Client.ExceptionToXmppXml(new ForbiddenException("Unable to decrypt or verify message.", e.IQ));
			return Client.SendIq(e.Id, e.From, Xml, "error", null, null, 0, 0, false, 0);
		}

		/// <summary>
		/// Sends an XMPP message to an endpoint. If the recipient informs that the message is unreadable, E2E parameters are synchronized with the
		/// recipient, and the message is sent again, once. Later messages to the same recipient wait meanwhile, so that the order is kept.
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="QoS">Quality of Service options</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="CustomXml">Custom XML</param>
		/// <param name="Body">Message body</param>
		/// <param name="Subject">Subject</param>
		/// <param name="Language">Language</param>
		/// <param name="ThreadId">Thread ID</param>
		/// <param name="ParentThreadId">Parent Thread ID</param>
		/// <param name="DeliveryCallback">Method to call when message has been delivered.</param>
		/// <param name="State">State object to pass on to <paramref name="DeliveryCallback"/>.</param>
		public async Task SendMessage(XmppClient Client, E2ETransmission E2ETransmission, QoSLevel QoS,
			MessageType Type, string Id, string To, string CustomXml, string Body, string Subject,
			string Language, string ThreadId, string ParentThreadId, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback,
			object State)
		{
			if (string.IsNullOrEmpty(Id))
				Id = Client.NextId();

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<message");

			switch (Type)
			{
				case MessageType.Chat:
					Xml.Append(" type=\"chat\"");
					break;

				case MessageType.Error:
					Xml.Append(" type=\"error\"");
					break;

				case MessageType.GroupChat:
					Xml.Append(" type=\"groupchat\"");
					break;

				case MessageType.Headline:
					Xml.Append(" type=\"headline\"");
					break;
			}

			if (!string.IsNullOrEmpty(Language))
			{
				Xml.Append(" xml:lang=\"");
				Xml.Append(XML.Encode(Language));
				Xml.Append('"');
			}

			Xml.Append('>');

			if (!string.IsNullOrEmpty(Subject))
			{
				Xml.Append("<subject>");
				Xml.Append(XML.Encode(Subject));
				Xml.Append("</subject>");
			}

			if (!string.IsNullOrEmpty(Body))
			{
				Xml.Append("<body>");
				Xml.Append(XML.Encode(Body));
				Xml.Append("</body>");
			}

			if (!string.IsNullOrEmpty(ThreadId))
			{
				Xml.Append("<thread");

				if (!string.IsNullOrEmpty(ParentThreadId))
				{
					Xml.Append(" parent=\"");
					Xml.Append(XML.Encode(ParentThreadId));
					Xml.Append('"');
				}

				Xml.Append(">");
				Xml.Append(XML.Encode(ThreadId));
				Xml.Append("</thread>");
			}

			if (!string.IsNullOrEmpty(CustomXml))
			{
				if (!XML.IsValidXml(CustomXml, true, true, true, true, false, false))
				{
					if (CustomXml.Length > 1000)
						CustomXml = CustomXml.Substring(0, 1000) + "...";

					throw new ArgumentException("Not valid XML: " + CustomXml, nameof(CustomXml));
				}

				Xml.Append(CustomXml);
			}

			Xml.Append("</message>");

			OutgoingMessage Message = new OutgoingMessage()
			{
				Nr = System.Threading.Interlocked.Increment(ref this.lastMessageNr),
				Client = Client,
				E2ETransmission = E2ETransmission,
				QoS = QoS,
				Id = Id,
				To = To,
				Xml = Xml.ToString(),
				DeliveryCallback = DeliveryCallback,
				State = State
			};

			if (E2ETransmission == E2ETransmission.NormalIfNotE2E)
			{
				Message.SendUnencrypted = () => Client.SendMessage(QoS, Type, Id, To, CustomXml, Body, Subject, Language,
					ThreadId, ParentThreadId, DeliveryCallback, State);
			}

			await this.SendMessage(Message, false, true);
		}

		/// <summary>
		/// Sends an XMPP message to an endpoint.
		/// </summary>
		/// <param name="Message">Message to send.</param>
		/// <param name="PkiSynchronized">If E2E parameters have been synchronized</param>
		/// <param name="Queue">If the message has to wait, when earlier messages to the same recipient are to be sent again.</param>
		private async Task SendMessage(OutgoingMessage Message, bool PkiSynchronized, bool Queue)
		{
			XmppClient Client = Message.Client;
			string To = Message.To;

			if (this.client is null)
				throw new ObjectDisposedException("Endpoint security object disposed.");

			if (await this.EncryptAndSend(Message, Queue))
				return;

			if (XmppClient.GetBareJID(To) == To)
			{
				RosterItem Item = Client.GetRosterItem(To);
				bool Found = false;

				if (!(Item is null))
				{
					foreach (PresenceEventArgs e in Item.Resources)
					{
						if (await this.EncryptAndSend(Message.CopyTo(e.From), Queue))
							Found = true;
					}
				}

				if (Found)
					return;
			}

			if (Message.E2ETransmission == E2ETransmission.IgnoreIfNotE2E)
				return;

			if (!PkiSynchronized)
			{
				await this.SynchronizeE2e(To, async (Sender, e) =>
				{
					if (e.Ok)
						await this.SendMessage(Message, true, Queue);
					else if (!(Message.SendUnencrypted is null))
						await Message.SendUnencrypted();
					else if (!(Message.DeliveryCallback is null))   // null Callbacks are common, and should not result in a warning in sniffers.
						await Message.DeliveryCallback.Raise(Sender, new DeliveryEventArgs(Message.State, false));

				}, Message.State);
			}
			else if (!(Message.SendUnencrypted is null))
				await Message.SendUnencrypted();
			else if (!(Message.DeliveryCallback is null))
				await Message.DeliveryCallback.Raise(Client, new DeliveryEventArgs(Message.State, false));
			else
				throw new InvalidOperationException("End-to-End Encryption not available between " + Client.FullJID + " and " + To + ".");
		}

		/// <summary>
		/// Encrypts a message, and sends it.
		/// </summary>
		/// <param name="Message">Message to send.</param>
		/// <param name="Queue">If the message has to wait, when earlier messages to the same recipient are to be sent again.</param>
		/// <returns>If the message has been encrypted and sent, or if it waits. If false, it was not possible to encrypt the message.</returns>
		private async Task<bool> EncryptAndSend(OutgoingMessage Message, bool Queue)
		{
			if (Queue && !this.BeginSend(Message))
				return true;

			try
			{
				XmppClient Client = Message.Client;
				StringBuilder Encrypted = new StringBuilder();

				// TODO: Custom signal strength
				if (!await this.Encrypt(Client, Message.Id, string.Empty, Client.FullJID, Message.To,
					Message.E2ETransmission == E2ETransmission.AssertE2EPQC, this.securityStrength, Message.Xml, Encrypted))
				{
					return false;
				}

				EventHandlerAsync<DeliveryEventArgs> DeliveryCallback = Message.DeliveryCallback;
				object State = Message.State;

				Message.SendUnencrypted = null;

				if (Message.QoS == QoSLevel.Unacknowledged)
				{
					if (Message.IsUnreadable)
						DeliveryCallback = (Sender, e) => e.Ok ? Task.CompletedTask : Message.ReportNotDelivered();
					else
					{
						// The callback is only called the first time the message is sent.

						Message.DeliveryCallback = null;
						Message.State = null;

						this.RememberSentMessage(Message);
					}
				}
				else if (!Message.IsUnreadable)
				{
					DeliveryCallback = (Sender, e) =>
					{
						if (!e.Ok && e is MessageDeliveryEventArgs e2 && e2.StanzaError is ForbiddenException)
							return this.SendAgain(Message, () => Message.ReportDelivery(Sender, e));
						else
							return Message.ReportDelivery(Sender, e);
					};
				}

				await Client.SendMessage(Message.QoS, MessageType.Normal, Message.Id, Message.To, Encrypted.ToString(), string.Empty,
					string.Empty, string.Empty, string.Empty, string.Empty, DeliveryCallback, State);

				return true;
			}
			finally
			{
				if (Queue)
					await this.EndSend(Message.To);
			}
		}

		/// <summary>
		/// Time, in seconds, a message sent without acknowledgement is remembered. If the recipient returns it as unreadable after this, it is not
		/// sent again.
		/// </summary>
		private const int SentMessagesTimeoutSeconds = 60;

		/// <summary>
		/// Maximum size, in bytes, of messages remembered. If exceeded, the oldest are forgotten.
		/// </summary>
		private const int MaxSentMessagesSize = 1024 * 1024;

		private readonly Dictionary<string, Recipient> recipients = new Dictionary<string, Recipient>(StringComparer.OrdinalIgnoreCase);
		private readonly LinkedList<OutgoingMessage> sentMessages = new LinkedList<OutgoingMessage>();
		private int sentMessagesSize = 0;
		private bool forgettingSentMessages = false;
		private long lastMessageNr = 0;

		/// <summary>
		/// A message to send encrypted.
		/// </summary>
		private class OutgoingMessage
		{
			public long Nr;
			public XmppClient Client;
			public E2ETransmission E2ETransmission;
			public QoSLevel QoS;
			public string Id;
			public string To;
			public string Xml;
			public EventHandlerAsync<DeliveryEventArgs> DeliveryCallback;
			public object State;
			public DateTime Sent;

			/// <summary>
			/// Sends the message unencrypted. Is null if not permitted. A message that has been encrypted is never sent unencrypted afterwards.
			/// </summary>
			public Func<Task> SendUnencrypted;

			/// <summary>
			/// Informs the application that the message has not been delivered. Is null, until the recipient returns the message as unreadable.
			/// </summary>
			public Func<Task> ReportNotDelivered;

			/// <summary>
			/// Result of the synchronization of E2E parameters that the message has waited for. Is null, if the message has not waited for any, or
			/// if the result is not known yet.
			/// </summary>
			public bool? Synchronized;

			/// <summary>
			/// If the recipient has returned the message as unreadable.
			/// </summary>
			public bool IsUnreadable => !(this.ReportNotDelivered is null);

			/// <summary>
			/// Approximate size of message in memory, in bytes.
			/// </summary>
			public int Size => 500 + 2 * this.Xml.Length;

			/// <summary>
			/// Creates a copy of the message, for one of the resources of a contact.
			/// </summary>
			/// <param name="FullJid">Full JID of resource.</param>
			/// <returns>Copy of message</returns>
			public OutgoingMessage CopyTo(string FullJid)
			{
				return new OutgoingMessage()
				{
					Nr = this.Nr,
					Client = this.Client,
					E2ETransmission = this.E2ETransmission,
					QoS = this.QoS,
					Id = this.Id,
					To = FullJid,
					Xml = this.Xml,
					DeliveryCallback = this.DeliveryCallback,
					State = this.State
				};
			}

			/// <summary>
			/// Reports the delivery of the message to the application.
			/// </summary>
			/// <param name="Sender">Sender of event.</param>
			/// <param name="e">Event arguments.</param>
			public Task ReportDelivery(object Sender, DeliveryEventArgs e)
			{
				if (this.DeliveryCallback is null)
					return Task.CompletedTask;
				else
					return this.DeliveryCallback.Raise(Sender, e);
			}
		}

		/// <summary>
		/// A recipient that messages are being sent to, or that messages wait for.
		/// </summary>
		private class Recipient
		{
			/// <summary>
			/// Number of messages being sent.
			/// </summary>
			public int NrSending;

			/// <summary>
			/// Messages waiting for E2E parameters to be synchronized, in the order they were sent by the application. Is null if messages do not
			/// have to wait.
			/// </summary>
			public SortedDictionary<long, OutgoingMessage> Waiting;
		}

		/// <summary>
		/// Registers that a message is being sent. If earlier messages to the same recipient are to be sent again, the message has to wait.
		/// </summary>
		/// <param name="Message">Message to send.</param>
		/// <returns>If the message can be sent. If so, <see cref="EndSend"/> must be called afterwards. If false, it is sent later.</returns>
		private bool BeginSend(OutgoingMessage Message)
		{
			lock (this.recipients)
			{
				if (!this.recipients.TryGetValue(Message.To, out Recipient Recipient))
				{
					Recipient = new Recipient();
					this.recipients[Message.To] = Recipient;
				}

				if (!(Recipient.Waiting is null))
				{
					Recipient.Waiting[Message.Nr] = Message;
					return false;
				}

				Recipient.NrSending++;
				return true;
			}
		}

		/// <summary>
		/// Registers that a message has been sent. If messages wait for the recipient, E2E parameters are synchronized, once nothing more is being
		/// sent to it.
		/// </summary>
		/// <param name="To">Recipient</param>
		private Task EndSend(string To)
		{
			Recipient Recipient;

			lock (this.recipients)
			{
				if (!this.recipients.TryGetValue(To, out Recipient) || --Recipient.NrSending > 0)
					return Task.CompletedTask;

				if (Recipient.Waiting is null)
				{
					this.recipients.Remove(To);
					return Task.CompletedTask;
				}
			}

			return this.SynchronizeRecipient(To, Recipient);
		}

		/// <summary>
		/// Sends a message again, that the recipient has returned as unreadable. This is done only once per message, and only after E2E parameters
		/// have been synchronized with the recipient. If not possible, the application is informed.
		/// </summary>
		/// <param name="Message">Message to send again.</param>
		/// <param name="ReportNotDelivered">Method to call, if the message cannot be sent again.</param>
		private Task SendAgain(OutgoingMessage Message, Func<Task> ReportNotDelivered)
		{
			if (Message.Synchronized == false)
				return ReportNotDelivered();	// E2E parameters could not be synchronized just before the message was sent.

			Recipient Recipient;

			lock (this.recipients)
			{
				Message.ReportNotDelivered = ReportNotDelivered;
				Message.Synchronized = null;

				if (this.recipients.TryGetValue(Message.To, out Recipient))
				{
					Recipient.Waiting ??= new SortedDictionary<long, OutgoingMessage>();
					Recipient.Waiting[Message.Nr] = Message;

					return Task.CompletedTask;	// E2E parameters are synchronized by EndSend or SendWaitingMessages.
				}

				Recipient = new Recipient()
				{
					Waiting = new SortedDictionary<long, OutgoingMessage>()
					{
						{ Message.Nr, Message }
					}
				};

				this.recipients[Message.To] = Recipient;
			}

			return this.SynchronizeRecipient(Message.To, Recipient);
		}

		/// <summary>
		/// Synchronizes E2E parameters with a recipient. Messages waiting for the recipient are sent afterwards.
		/// </summary>
		/// <param name="To">Recipient</param>
		/// <param name="Recipient">Messages to the recipient.</param>
		private Task SynchronizeRecipient(string To, Recipient Recipient)
		{
			return this.SynchronizeE2e(To, (Sender, e) =>
			{
				bool Synchronized = e.Ok && !(e.FirstElement is null) && this.ContainsKey(To);

				// Sending the messages must not delay the processing of other stanzas.
				_ = Task.Run(() => this.SendWaitingMessages(To, Recipient, Synchronized));

				return Task.CompletedTask;
			});
		}

		/// <summary>
		/// Sends messages waiting for a recipient, in the order they were sent by the application.
		/// </summary>
		/// <param name="To">Recipient</param>
		/// <param name="Recipient">Messages to the recipient.</param>
		/// <param name="Synchronized">If E2E parameters have been synchronized with the recipient.</param>
		private async Task SendWaitingMessages(string To, Recipient Recipient, bool Synchronized)
		{
			lock (this.recipients)
			{
				foreach (OutgoingMessage Message in Recipient.Waiting.Values)
					Message.Synchronized = Synchronized;
			}

			while (true)
			{
				OutgoingMessage Next = null;

				lock (this.recipients)
				{
					foreach (OutgoingMessage Message in Recipient.Waiting.Values)
					{
						Next = Message;
						break;
					}

					if (Next is null)
					{
						this.recipients.Remove(To);
						return;
					}

					// A message returned after the synchronization needs a new one.

					if (!Next.IsUnreadable || Next.Synchronized.HasValue)
						Recipient.Waiting.Remove(Next.Nr);
					else
						Next = null;
				}

				if (Next is null)
				{
					await this.SynchronizeRecipient(To, Recipient);
					return;
				}

				await this.SendWaitingMessage(Next);
			}
		}

		/// <summary>
		/// Sends a message that has waited for E2E parameters to be synchronized with its recipient.
		/// </summary>
		/// <param name="Message">Message to send.</param>
		private async Task SendWaitingMessage(OutgoingMessage Message)
		{
			try
			{
				if (!Message.IsUnreadable)
					await this.SendMessage(Message, true, false);
				else if (Message.Synchronized != true || !await this.EncryptAndSend(Message, false))
					await Message.ReportNotDelivered();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);

				if (Message.IsUnreadable)
					await Message.ReportNotDelivered();
				else
					await Message.ReportDelivery(Message.Client, new DeliveryEventArgs(Message.State, false));
			}
		}

		/// <summary>
		/// Remembers a message sent without acknowledgement, for a limited time, in case the recipient returns it as unreadable.
		/// </summary>
		/// <param name="Message">Message being sent.</param>
		private void RememberSentMessage(OutgoingMessage Message)
		{
			if (Message.Size > MaxSentMessagesSize)
				return;

			Message.Sent = DateTime.UtcNow;

			lock (this.sentMessages)
			{
				while (this.sentMessagesSize + Message.Size > MaxSentMessagesSize)
					this.ForgetSentMessageLocked(this.sentMessages.First);

				this.sentMessages.AddLast(Message);
				this.sentMessagesSize += Message.Size;

				if (this.forgettingSentMessages)
					return;

				this.forgettingSentMessages = true;
			}

			_ = this.ForgetSentMessages();
		}

		private void ForgetSentMessageLocked(LinkedListNode<OutgoingMessage> Node)
		{
			this.sentMessages.Remove(Node);
			this.sentMessagesSize -= Node.Value.Size;
		}

		/// <summary>
		/// Forgets messages sent without acknowledgement, when enough time has passed.
		/// </summary>
		private async Task ForgetSentMessages()
		{
			TimeSpan Timeout = TimeSpan.FromSeconds(SentMessagesTimeoutSeconds);

			try
			{
				while (true)
				{
					TimeSpan Left = TimeSpan.Zero;

					lock (this.sentMessages)
					{
						while (Left == TimeSpan.Zero)
						{
							if (this.sentMessages.First is null)
							{
								this.forgettingSentMessages = false;
								return;
							}

							TimeSpan Age = DateTime.UtcNow - this.sentMessages.First.Value.Sent;

							if (Age >= TimeSpan.Zero && Age < Timeout)
								Left = Timeout - Age;
							else
								this.ForgetSentMessageLocked(this.sentMessages.First);
						}
					}

					await Task.Delay(Left);
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Finds a message sent without acknowledgement, and forgets it. This way, a message is only sent again once. If the application has sent
		/// several messages with the same id, the last one is found first, as earlier ones would have been returned before.
		/// </summary>
		/// <param name="Client">XMPP Client used to send the message.</param>
		/// <param name="To">Recipient of message.</param>
		/// <param name="Id">Id of message.</param>
		/// <param name="Message">Message, if found.</param>
		/// <returns>If the message was found.</returns>
		private bool TryRemoveSentMessage(XmppClient Client, string To, string Id, out OutgoingMessage Message)
		{
			lock (this.sentMessages)
			{
				for (LinkedListNode<OutgoingMessage> Node = this.sentMessages.Last; !(Node is null); Node = Node.Previous)
				{
					Message = Node.Value;

					if (Message.Id == Id && Message.Client == Client && string.Equals(Message.To, To, StringComparison.OrdinalIgnoreCase))
					{
						this.ForgetSentMessageLocked(Node);
						return true;
					}
				}
			}

			Message = null;
			return false;
		}

		/// <summary>
		/// Is called when the recipient of a message informs that it is unreadable, i.e. that it has not been able to decrypt or verify it.
		/// </summary>
		/// <param name="Sender">Sender of event.</param>
		/// <param name="e">Error message returned.</param>
		private Task UnreadableMessageHandler(object Sender, MessageEventArgs e)
		{
			if (!(Sender is XmppClient Client))
				return Task.CompletedTask;

			if (e.Type == MessageType.Error && this.TryRemoveSentMessage(Client, e.From, e.Id, out OutgoingMessage Message))
				return this.SendAgain(Message, () => ReportUnreadable(Client, e));
			else
				return ReportUnreadable(Client, e);
		}

		/// <summary>
		/// Lets the client process an error message about an unreadable message as any other error message.
		/// </summary>
		/// <param name="Client">XMPP Client that received the error message.</param>
		/// <param name="e">Error message returned.</param>
		private static Task ReportUnreadable(XmppClient Client, MessageEventArgs e)
		{
			foreach (string Namespace in E2eEndpoint.NamespacesIoTHarmonizationE2E)
			{
				XmlElement E;

				while (!((E = e.Message["unreadable", Namespace]) is null))
					e.Message.RemoveChild(E);	// Otherwise, the client would call UnreadableMessageHandler again.
			}

			Client.ProcessMessage(new MessageEventArgs(Client, e.Message)
			{
				From = e.From,
				To = e.To,
				Id = e.Id,
				E2eEncryption = e.E2eEncryption,
				E2eReference = e.E2eReference,
				Envelope = e.Envelope
			});

			return Task.CompletedTask;
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "get", Callback, State, Client.DefaultRetryTimeout,
				Client.DefaultNrRetries, Client.DefaultDropOff, Client.DefaultMaxRetryTimeout, false);
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "get", Callback, State, RetryTimeout, NrRetries, false,
				RetryTimeout, false);
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DropOff">If the retry timeout should be doubled between retries (true), or if the same retry timeout 
		/// should be used for all retries. The retry timeout will never exceed <paramref name="MaxRetryTimeout"/>.</param>
		/// <param name="MaxRetryTimeout">Maximum retry timeout. Used if <paramref name="DropOff"/> is true.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff,
			int MaxRetryTimeout)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "get", Callback, State, RetryTimeout,
				NrRetries, DropOff, MaxRetryTimeout, false);
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "set", Callback, State,
				Client.DefaultRetryTimeout, Client.DefaultNrRetries, Client.DefaultDropOff,
				Client.DefaultMaxRetryTimeout, false);
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "set", Callback, State, RetryTimeout,
				NrRetries, false, RetryTimeout, false);
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DropOff">If the retry timeout should be doubled between retries (true), or if the same retry timeout 
		/// should be used for all retries. The retry timeout will never exceed <paramref name="MaxRetryTimeout"/>.</param>
		/// <param name="MaxRetryTimeout">Maximum retry timeout. Used if <paramref name="DropOff"/> is true.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff,
			int MaxRetryTimeout)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "set", Callback, State, RetryTimeout,
				NrRetries, DropOff, MaxRetryTimeout, false);
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "get", Callback, State, Client.DefaultRetryTimeout,
				Client.DefaultNrRetries, Client.DefaultDropOff, Client.DefaultMaxRetryTimeout, false, DeliveryCallback);
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries,
			EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "get", Callback, State, RetryTimeout, NrRetries, false,
				RetryTimeout, false, DeliveryCallback);
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DropOff">If the retry timeout should be doubled between retries (true), or if the same retry timeout 
		/// should be used for all retries. The retry timeout will never exceed <paramref name="MaxRetryTimeout"/>.</param>
		/// <param name="MaxRetryTimeout">Maximum retry timeout. Used if <paramref name="DropOff"/> is true.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff,
			int MaxRetryTimeout, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "get", Callback, State, RetryTimeout,
				NrRetries, DropOff, MaxRetryTimeout, false, DeliveryCallback);
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "set", Callback, State,
				Client.DefaultRetryTimeout, Client.DefaultNrRetries, Client.DefaultDropOff,
				Client.DefaultMaxRetryTimeout, false, DeliveryCallback);
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries,
			EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "set", Callback, State, RetryTimeout,
				NrRetries, false, RetryTimeout, false, DeliveryCallback);
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DropOff">If the retry timeout should be doubled between retries (true), or if the same retry timeout 
		/// should be used for all retries. The retry timeout will never exceed <paramref name="MaxRetryTimeout"/>.</param>
		/// <param name="MaxRetryTimeout">Maximum retry timeout. Used if <paramref name="DropOff"/> is true.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza.</returns>
		public Task<uint> SendIqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml,
			EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff,
			int MaxRetryTimeout, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			return this.SendIq(Client, E2ETransmission, null, To, Xml, "set", Callback, State, RetryTimeout,
				NrRetries, DropOff, MaxRetryTimeout, false, DeliveryCallback);
		}

		/// <summary>
		/// Sends an IQ Result stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		public Task SendIqResult(XmppClient Client, E2ETransmission E2ETransmission, string Id, string To, string Xml)
		{
			return this.SendIq(Client, E2ETransmission, Id, To, Xml, "result", null, null, 0, 0, false, 0, false);
		}

		/// <summary>
		/// Sends an IQ Error stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		public Task SendIqError(XmppClient Client, E2ETransmission E2ETransmission, string Id, string To, string Xml)
		{
			return this.SendIq(Client, E2ETransmission, Id, To, Xml, "error", null, null, 0, 0, false, 0, false);
		}

		/// <summary>
		/// Sends an IQ Error stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="ex">Exception object</param>
		public Task SendIqError(XmppClient Client, E2ETransmission E2ETransmission, string Id, string To,
			Exception ex)
		{
			return this.SendIqError(Client, E2ETransmission, Id, To, Client.ExceptionToXmppXml(ex));
		}

		/// <summary>
		/// Sends an IQ stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DropOff">If the retry timeout should be doubled between retries (true), or if the same retry timeout 
		/// should be used for all retries. The retry timeout will never exceed <paramref name="MaxRetryTimeout"/>.</param>
		/// <param name="MaxRetryTimeout">Maximum retry timeout. Used if <paramref name="DropOff"/> is true.</param>
		/// <param name="PkiSynchronized">If E2E information has been synchronized. If not, and a forbidden response is returned,
		/// E2E information is first synchronized, and the operation retried, before conceding failure.</param>
		/// <returns>ID of IQ stanza, if none provided in <paramref name="Id"/>.</returns>
		/// <exception cref="ObjectDisposedException">If endpoint security object has been disposed.</exception>
		/// <exception cref="InvalidOperationException">If E2E transmission is asserted, but no E2E-encrypted channel could be established, and
		/// there is no callback method to report the error to.</exception>
		protected Task<uint> SendIq(XmppClient Client, E2ETransmission E2ETransmission, string Id, string To, string Xml,
			string Type, EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff,
			int MaxRetryTimeout, bool PkiSynchronized)
		{
			return this.SendIq(Client, E2ETransmission, Id, To, Xml, Type, Callback, State, RetryTimeout, NrRetries, DropOff,
				MaxRetryTimeout, PkiSynchronized, null);
		}

		/// <summary>
		/// Sends an IQ stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="Id">Id attribute</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Type">Type attribute</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <param name="RetryTimeout">Retry Timeout, in milliseconds.</param>
		/// <param name="NrRetries">Number of retries.</param>
		/// <param name="DropOff">If the retry timeout should be doubled between retries (true), or if the same retry timeout 
		/// should be used for all retries. The retry timeout will never exceed <paramref name="MaxRetryTimeout"/>.</param>
		/// <param name="MaxRetryTimeout">Maximum retry timeout. Used if <paramref name="DropOff"/> is true.</param>
		/// <param name="PkiSynchronized">If E2E information has been synchronized. If not, and a forbidden response is returned,
		/// E2E information is first synchronized, and the operation retried, before conceding failure.</param>
		/// <param name="DeliveryCallback">Optional callback called when request has been sent.</param>
		/// <returns>ID of IQ stanza, if none provided in <paramref name="Id"/>.</returns>
		/// <exception cref="ObjectDisposedException">If endpoint security object has been disposed.</exception>
		/// <exception cref="InvalidOperationException">If E2E transmission is asserted, but no E2E-encrypted channel could be established, and
		/// there is no callback method to report the error to.</exception>
		protected async Task<uint> SendIq(XmppClient Client, E2ETransmission E2ETransmission, string Id, string To, string Xml,
			string Type, EventHandlerAsync<IqResultEventArgs> Callback, object State, int RetryTimeout, int NrRetries, bool DropOff,
			int MaxRetryTimeout, bool PkiSynchronized, EventHandlerAsync<DeliveryEventArgs> DeliveryCallback)
		{
			if (this.client is null)
				throw new ObjectDisposedException("Endpoint security object disposed.");

			if (string.IsNullOrEmpty(Id))
				Id = Client.NextId();

			StringBuilder Encrypted = new StringBuilder();

			if (await this.Encrypt(Client, Id, Type, Client.FullJID, To,
				E2ETransmission == E2ETransmission.AssertE2EPQC, this.securityStrength, Xml, Encrypted))
			{
				string XmlEnc = Encrypted.ToString();

				return await Client.SendIq(Id, To, XmlEnc, Type, this.IqResult,
					new object[] { Callback, State, E2ETransmission, Id, To, Xml, Type, RetryTimeout, NrRetries, DropOff, MaxRetryTimeout, PkiSynchronized },
					RetryTimeout, NrRetries, DropOff, MaxRetryTimeout, DeliveryCallback);
			}

			if (E2ETransmission == E2ETransmission.IgnoreIfNotE2E)
			{
				if (uint.TryParse(Id, out uint SeqNr))
					return SeqNr;
				else
					return 0;
			}

			if (!PkiSynchronized)
			{
				if (!uint.TryParse(Id, out uint SeqNr))
				{
					Id = Client.NextId();
					SeqNr = uint.Parse(Id);
				}

				await this.SynchronizeE2e(To, async (Sender, e) =>
				{
					if (e.Ok)
					{
						await this.SendIq(Client, E2ETransmission, Id, To, Xml, Type, Callback, State,
							RetryTimeout, NrRetries, DropOff, MaxRetryTimeout, true, DeliveryCallback);
					}
					else if (E2ETransmission == E2ETransmission.NormalIfNotE2E)
					{
						await Client.SendIq(Id, To, Xml, Type, Callback, State, RetryTimeout,
							NrRetries, DropOff, MaxRetryTimeout, DeliveryCallback);
					}
					else
					{
						if (!(DeliveryCallback is null))
							await DeliveryCallback.Raise(Sender, new DeliveryEventArgs(State, false));

						await Callback.Raise(Sender, e);
					}
				}, State);

				return SeqNr;
			}
			else if (E2ETransmission == E2ETransmission.NormalIfNotE2E)
			{
				return await Client.SendIq(Id, To, Xml, Type, Callback, State, RetryTimeout,
					NrRetries, DropOff, MaxRetryTimeout, DeliveryCallback);
			}
			else
			{
				string Reason = "End-to-End Encryption not available between " + Client.FullJID + " and " + To + ".";

				if (Callback is null)
					throw new InvalidOperationException(Reason);

				// E2E information has been synchronized in the background. The sender of the request waits for a response, and would not
				// catch an exception.

				if (!(DeliveryCallback is null))
					await DeliveryCallback.Raise(Client, new DeliveryEventArgs(State, false));

				await ReportRequestFailed(Client, Id, To, Callback, State, new FeatureNotImplementedException(Reason, null));

				return uint.TryParse(Id, out uint SeqNr) ? SeqNr : 0;
			}
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Timeout">Timeout in milliseconds.</param>
		/// <returns>Response XML element.</returns>
		/// <exception cref="TimeoutException">If a timeout occurred.</exception>
		/// <exception cref="XmppException">If an IQ error is returned.</exception>
		public XmlElement IqGet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml, int Timeout)
		{
			Task<XmlElement> Result = this.IqGetAsync(Client, E2ETransmission, To, Xml);

			if (!Result.Wait(Timeout))
				throw new TimeoutException();

			return Result.Result;
		}

		/// <summary>
		/// Sends an IQ Get stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <returns>Response XML element.</returns>
		/// <exception cref="TimeoutException">If a timeout occurred.</exception>
		/// <exception cref="XmppException">If an IQ error is returned.</exception>
		public async Task<XmlElement> IqGetAsync(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml)
		{
			TaskCompletionSource<XmlElement> Result = new TaskCompletionSource<XmlElement>(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.SendIqGet(Client, E2ETransmission, To, Xml, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Response);
				else
					Result.TrySetException(e.StanzaError ?? new XmppException("Unable to perform IQ Get."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <param name="Timeout">Timeout in milliseconds.</param>
		/// <returns>Response XML element.</returns>
		/// <exception cref="TimeoutException">If a timeout occurred.</exception>
		/// <exception cref="XmppException">If an IQ error is returned.</exception>
		public XmlElement IqSet(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml, int Timeout)
		{
			Task<XmlElement> Result = this.IqSetAsync(Client, E2ETransmission, To, Xml);

			if (!Result.Wait(Timeout))
				throw new TimeoutException();

			return Result.Result;
		}

		/// <summary>
		/// Sends an IQ Set stanza
		/// </summary>
		/// <param name="Client">XMPP Client</param>
		/// <param name="E2ETransmission">End-to-end Encryption options</param>
		/// <param name="To">To attribute</param>
		/// <param name="Xml">Payload XML</param>
		/// <returns>Response XML element.</returns>
		/// <exception cref="TimeoutException">If a timeout occurred.</exception>
		/// <exception cref="XmppException">If an IQ error is returned.</exception>
		public async Task<XmlElement> IqSetAsync(XmppClient Client, E2ETransmission E2ETransmission, string To, string Xml)
		{
			TaskCompletionSource<XmlElement> Result = new TaskCompletionSource<XmlElement>(TaskCreationOptions.RunContinuationsAsynchronously);

			await this.SendIqSet(Client, E2ETransmission, To, Xml, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Response);
				else
					Result.TrySetException(e.StanzaError ?? new XmppException("Unable to perform IQ Set."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Appends E2E information to XML.
		/// </summary>
		/// <param name="Xml">XML Output.</param>
		public void AppendE2eInfo(StringBuilder Xml)
		{
			lock (this.synchObject)
			{
				Xml.Append("<e2e xmlns=\"");
				Xml.Append(E2eEndpoint.IoTHarmonizationE2ECurrent);
				Xml.Append("\" aes=\"true\" cha=\"true\" acp=\"true\">");

				foreach (IE2eEndpoint E2e in this.Keys)
					E2e.ToXml(Xml, E2eEndpoint.IoTHarmonizationE2ECurrent);

				Xml.Append("</e2e>");
			}
		}

		/// <summary>
		/// Synchronizes End-to-End Encryption and Peer-to-Peer connectivity parameters with a remote entity.
		/// </summary>
		/// <param name="FullJID">Full JID of remote entity.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		public Task SynchronizeE2e(string FullJID, EventHandlerAsync<IqResultEventArgs> Callback)
		{
			return this.SynchronizeE2e(FullJID, Callback, null);
		}

		/// <summary>
		/// Synchronizes End-to-End Encryption and Peer-to-Peer connectivity parameters with a remote entity.
		/// </summary>
		/// <param name="FullJID">Full JID of remote entity.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public async Task SynchronizeE2e(string FullJID, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			SynchRec Rec = new SynchRec()
			{
				Callback = Callback,
				State = State
			};
			PendingSynchronization Pending;

			lock (this.synchronizationTasks)
			{
				if (this.synchronizationTasks.TryGetValue(FullJID, out Pending))
				{
					Pending.Callbacks.AddLast(Rec);
					return;
				}

				Pending = new PendingSynchronization();
				Pending.Callbacks.AddLast(Rec);

				this.synchronizationTasks[FullJID] = Pending;
			}

			// Later synchronizations with the same entity wait for this one. If it is never
			// answered, they must not wait forever, so it has a timeout of its own.
			_ = this.SynchronizationTimeout(FullJID, Pending);

			XmppClient Client = this.client;

			if (Client is null)
			{
				await this.SynchronizationFailed(null, FullJID, Pending, "No XMPP client available.");
				return;
			}

			try
			{
				await Client.SendIqSet(FullJID, this.GetE2eXml(), async (Sender, e) =>
				{
					bool Removed = this.RemoveSynchronization(FullJID, Pending);

					if (e.Ok && !(e.FirstElement is null))
						await this.ParseE2e(e.FirstElement, FullJID);

					if (Removed)
						await Pending.Completed(Sender, e);
				}, State);
			}
			catch (Exception ex)
			{
				await this.SynchronizationFailed(Client, FullJID, Pending, ex.Message);
			}
		}

		/// <summary>
		/// Time, in seconds, a synchronization request can remain unanswered, before it is
		/// considered lost. Normally, the client reports a timeout well before this.
		/// </summary>
		private const int SynchronizationTimeoutSeconds = 60;

		private async Task SynchronizationTimeout(string FullJID, PendingSynchronization Pending)
		{
			try
			{
				await Task.Delay(SynchronizationTimeoutSeconds * 1000);
				await this.SynchronizationFailed(this.client, FullJID, Pending, "Timeout.");
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Removes a pending synchronization, if it is still the one registered for the remote entity.
		/// </summary>
		/// <param name="FullJID">Full JID of remote entity.</param>
		/// <param name="Pending">Pending synchronization.</param>
		/// <returns>If the synchronization was removed. If not, it has already been completed.</returns>
		private bool RemoveSynchronization(string FullJID, PendingSynchronization Pending)
		{
			lock (this.synchronizationTasks)
			{
				if (!this.synchronizationTasks.TryGetValue(FullJID, out PendingSynchronization Registered) ||
					Registered != Pending)
				{
					return false;
				}

				this.synchronizationTasks.Remove(FullJID);
				return true;
			}
		}

		/// <summary>
		/// Reports a synchronization as failed to everyone waiting for it, unless it has
		/// already been completed.
		/// </summary>
		/// <param name="Client">XMPP client used for the synchronization, if any.</param>
		/// <param name="FullJID">Full JID of remote entity.</param>
		/// <param name="Pending">Pending synchronization.</param>
		/// <param name="Reason">Reason for the failure.</param>
		private async Task SynchronizationFailed(XmppClient Client, string FullJID, PendingSynchronization Pending,
			string Reason)
		{
			if (!this.RemoveSynchronization(FullJID, Pending))
				return;

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<iq xmlns='");
			Xml.Append(XmppClient.NamespaceClient);
			Xml.Append("' type='error' from='");
			Xml.Append(XML.Encode(FullJID));
			Xml.Append("'><error type='wait'><recipient-unavailable xmlns='");
			Xml.Append(XmppClient.NamespaceXmppStanzas);
			Xml.Append("'/><text xmlns='");
			Xml.Append(XmppClient.NamespaceXmppStanzas);
			Xml.Append("'>");
			Xml.Append(XML.Encode(Reason));
			Xml.Append("</text></error></iq>");

			XmlDocument Doc = XML.ParseXml(Xml.ToString(), true);
			IqResultEventArgs e = new IqResultEventArgs(Doc.DocumentElement, string.Empty, string.Empty, FullJID, false, null);

			await Pending.Completed(Client, e);
		}

		private readonly Dictionary<string, PendingSynchronization> synchronizationTasks = new Dictionary<string, PendingSynchronization>();

		private class SynchRec
		{
			public EventHandlerAsync<IqResultEventArgs> Callback;
			public object State;
		}

		/// <summary>
		/// A synchronization request that has not been answered yet, and the callers waiting for it.
		/// </summary>
		private class PendingSynchronization
		{
			public readonly LinkedList<SynchRec> Callbacks = new LinkedList<SynchRec>();

			/// <summary>
			/// Reports the result of the synchronization to everyone waiting for it.
			/// </summary>
			/// <param name="Sender">Sender of the result.</param>
			/// <param name="e">Result.</param>
			public async Task Completed(object Sender, IqResultEventArgs e)
			{
				foreach (SynchRec Rec in this.Callbacks)
				{
					e.State = Rec.State;
					await Rec.Callback.Raise(Sender, e);
				}
			}
		}

		private string GetE2eXml()
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<synchE2e xmlns=\"");
			Xml.Append(E2eEndpoint.IoTHarmonizationE2ECurrent);
			Xml.Append("\">");

			this.AppendE2eInfo(Xml);
			this.serverlessMessaging?.AppendP2pInfo(Xml);

			Xml.Append("</synchE2e>");

			return Xml.ToString();
		}

		private async Task ParseE2e(XmlElement E, string RemoteFullJID)
		{
			XmlElement E2E = null;
			XmlElement P2P = null;

			if (!(E is null) && E.LocalName == "synchE2e")
			{
				foreach (XmlNode N in E.ChildNodes)
				{
					if (N is XmlElement E2)
					{
						switch (E2.LocalName)
						{
							case "e2e":
								if (Array.IndexOf(E2eEndpoint.NamespacesIoTHarmonizationE2E, E2.NamespaceURI) >= 0)
									E2E = E2;
								break;

							case "p2p":
								if (Array.IndexOf(NamespacesIoTHarmonizationP2P, E2.NamespaceURI) >= 0)
									P2P = E2;
								break;
						}
					}
				}
			}

			bool HasE2E = this.AddPeerPkiInfo(RemoteFullJID, E2E);
			XmppServerlessMessaging ServerlessMessaging = this.serverlessMessaging;
			bool HasP2P = !(ServerlessMessaging is null) && await ServerlessMessaging.AddPeerAddressInfo(RemoteFullJID, P2P);

			await this.PeerUpdated.Raise(this, new PeerSynchronizedEventArgs(RemoteFullJID, HasE2E, HasP2P));
		}

		private async Task SynchE2eHandler(object Sender, IqEventArgs e)
		{
			if (!this.CanSynchronizeE2e(e.FromBareJid))
				throw new ForbiddenException("Access denied. Unable to synchronize E2EE.", e.IQ);

			await this.ParseE2e(e.Query, e.From);
			await e.IqResult(this.GetE2eXml());
		}

		/// <summary>
		/// If a remote entity is permitted to synchronize E2E parameters. Only contacts are, and other clients using the same account.
		/// </summary>
		/// <param name="BareJid">Bare JID of remote entity.</param>
		/// <returns>If the entity can synchronize E2E parameters.</returns>
		private bool CanSynchronizeE2e(string BareJid)
		{
			XmppClient Client = this.client;
			if (Client is null)
				return false;

			if (BareJid == Client.BareJID)
				return true;

			RosterItem Item = Client.GetRosterItem(BareJid);

			return !(Item is null) &&
				Item.State != SubscriptionState.None &&
				Item.State != SubscriptionState.Remove &&
				Item.State != SubscriptionState.Unknown;
		}

		/// <summary>
		/// Checks if a presence stanza is older than the latest presence already processed from
		/// the same sender. Presence handlers may run concurrently, and servers replay stored
		/// presence (marked with a XEP-0203 delay stamp), so an older presence can be processed
		/// after a newer one. Its E2E keys and P2P addresses would then replace newer ones.
		/// </summary>
		/// <param name="e">Presence event arguments.</param>
		/// <returns>If the presence is older than the latest presence processed.</returns>
		private bool IsStalePresence(PresenceEventArgs e)
		{
			DateTimeOffset Timestamp = DateTimeOffset.UtcNow;

			foreach (XmlNode N in e.Presence.ChildNodes)
			{
				if (N is XmlElement E && E.LocalName == "delay" && E.NamespaceURI == "urn:xmpp:delay" &&
					XML.TryParse(XML.Attribute(E, "stamp"), out DateTimeOffset Stamp))
				{
					Timestamp = Stamp;
					break;
				}
			}

			lock (this.lastPresence)
			{
				if (this.lastPresence.TryGetValue(e.From, out DateTimeOffset Last) && Timestamp < Last)
					return true;

				if (e.Type == PresenceType.Unavailable)
					this.lastPresence.Remove(e.From);
				else
					this.lastPresence[e.From] = Timestamp;

				return false;
			}
		}

		private async Task Client_OnPresence(object Sender, PresenceEventArgs e)
		{
			switch (e.Type)
			{
				case PresenceType.Available:
					XmlElement E2E = null;
					XmlElement P2P = null;

					foreach (XmlNode N in e.Presence.ChildNodes)
					{
						if (N is XmlElement E)
						{
							switch (E.LocalName)
							{
								case "e2e":
									if (Array.IndexOf(E2eEndpoint.NamespacesIoTHarmonizationE2E, E.NamespaceURI) >= 0)
										E2E = E;
									break;

								case "p2p":
									if (Array.IndexOf(NamespacesIoTHarmonizationP2P, E.NamespaceURI) >= 0)
										P2P = E;
									break;
							}
						}
					}

					XmppServerlessMessaging ServerlessMessaging = this.serverlessMessaging;
					bool HasE2E;
					bool HasP2P;

					// Presence handlers may run concurrently. Checking for staleness and applying the
					// information must be done as one step, or an older presence may overwrite a newer.
					await this.presenceSynch.WaitAsync();
					try
					{
						if (this.IsStalePresence(e))
							return;

						HasE2E = this.AddPeerPkiInfo(e.From, E2E);
						HasP2P = !(ServerlessMessaging is null) && await ServerlessMessaging.AddPeerAddressInfo(e.From, P2P);
					}
					finally
					{
						this.presenceSynch.Release();
					}

					await this.PeerAvailable.Raise(this, new AvailableEventArgs(e, HasE2E, HasP2P));
					break;

				case PresenceType.Unavailable:
					await this.presenceSynch.WaitAsync();
					try
					{
						if (this.IsStalePresence(e))
							return;
					}
					finally
					{
						this.presenceSynch.Release();
					}

					await this.PeerUnavailable.Raise(this, e);
					break;
			}
		}

		/// <summary>
		/// Event raised whenever a peer has become available.
		/// </summary>
		public event EventHandlerAsync<AvailableEventArgs> PeerAvailable = null;

		/// <summary>
		/// Event raised whenever a peer has become unavailable.
		/// </summary>
		public event EventHandlerAsync<PresenceEventArgs> PeerUnavailable = null;

		/// <summary>
		/// Event raised whenever information about a peer has been updated.
		/// </summary>
		public event EventHandlerAsync<PeerSynchronizedEventArgs> PeerUpdated = null;

		/// <inheritdoc/>
		public override string ToString()
		{
			return this.instanceId.ToString();
		}

	}
}
