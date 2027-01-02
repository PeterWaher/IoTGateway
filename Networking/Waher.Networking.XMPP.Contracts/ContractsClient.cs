using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.ExceptionServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Schema;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Content.Xml.Text;
using Waher.Content.Xsl;
using Waher.Events;
using Waher.Events.XMPP;
using Waher.Networking.XMPP.Contracts.EventArguments;
using Waher.Networking.XMPP.Contracts.HumanReadable;
using Waher.Networking.XMPP.Contracts.PublicKeys;
using Waher.Networking.XMPP.Contracts.Search;
using Waher.Networking.XMPP.Events;
using Waher.Networking.XMPP.HttpFileUpload;
using Waher.Networking.XMPP.P2P;
using Waher.Networking.XMPP.P2P.SymmetricCiphers;
using Waher.Networking.XMPP.StanzaErrors;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;
using Waher.Runtime.Inventory;
using Waher.Runtime.Profiling;
using Waher.Runtime.Settings;
using Waher.Runtime.Temporary;
using Waher.Runtime.Threading;
using Waher.Script;
using Waher.Security;
using Waher.Security.CallStack;
using Waher.Security.E2EE;
using Waher.Security.EllipticCurves.E2EE;
using Waher.Security.PQC.E2EE;

namespace Waher.Networking.XMPP.Contracts
{
	/// <summary>
	/// Adds support for legal identities, smart contracts and signatures to an XMPP client.
	/// 
	/// The interface is defined in the Neuro-Foundation XMPP IoT extensions:
	/// https://neuro-foundation.io
	/// </summary>
	public class ContractsClient : XmppExtension
	{
		/// <summary>
		/// urn:ieee:iot:leg:id:1.0
		/// </summary>
		public const string NamespaceLegalIdentitiesIeeeV1 = "urn:ieee:iot:leg:id:1.0";

		/// <summary>
		/// urn:nf:iot:leg:id:1.0
		/// </summary>
		public const string NamespaceLegalIdentitiesNeuroFoundationV1 = "urn:nf:iot:leg:id:1.0";

		/// <summary>
		/// Current namespace for legal identities.
		/// </summary>
		public const string NamespaceLegalIdentitiesCurrent = NamespaceLegalIdentitiesNeuroFoundationV1;

		/// <summary>
		/// Default cipher name for encrypted parameters, if an algorithm is not explicitly defined.
		/// </summary>
		public const SymmetricCipherAlgorithms DefaultCipherAlgorithm = SymmetricCipherAlgorithms.Aes256;

		/// <summary>
		/// Name of semaphore used to synchronize access to End-to-End Encryption keys used 
		/// for legal identities and smart contracts.
		/// </summary>
		public const string E2eKeySemaphoreName = "XMPP.E2E";

		/// <summary>
		/// Namespaces supported for legal identities.
		/// </summary>
		public static readonly string[] NamespacesLegalIdentities = new string[]
		{
			NamespaceLegalIdentitiesIeeeV1,
			NamespaceLegalIdentitiesNeuroFoundationV1
		};

		/// <summary>
		/// If a namespace corresponds to a legal identity namespace.
		/// </summary>
		/// <param name="Namespace">Namespace</param>
		/// <returns>If the namespace corresponds to a legal identity namespace.</returns>
		public static bool IsNamespaceLegalIdentity(string Namespace)
		{
			return Array.IndexOf(NamespacesLegalIdentities, Namespace) >= 0;
		}

		/// <summary>
		/// urn:ieee:iot:leg:sc:1.0
		/// </summary>
		public const string NamespaceSmartContractsIeeeV1 = "urn:ieee:iot:leg:sc:1.0";

		/// <summary>
		/// urn:nf:iot:leg:sc:1.0
		/// </summary>
		public const string NamespaceSmartContractsNeuroFoundationV1 = "urn:nf:iot:leg:sc:1.0";

		/// <summary>
		/// Current namespce for smart contracts.
		/// </summary>
		public const string NamespaceSmartContractsCurrent = NamespaceSmartContractsNeuroFoundationV1;

		/// <summary>
		/// Namespaces supported for smart contracts.
		/// </summary>
		public static readonly string[] NamespacesSmartContracts = new string[]
		{
			NamespaceSmartContractsIeeeV1,
			NamespaceSmartContractsNeuroFoundationV1
		};

		/// <summary>
		/// If a namespace corresponds to a smart contract namespace.
		/// </summary>
		/// <param name="Namespace">Namespace</param>
		/// <returns>If the namespace corresponds to a smart contract namespace.</returns>
		public static bool IsNamespaceSmartContract(string Namespace)
		{
			return Array.IndexOf(NamespacesSmartContracts, Namespace) >= 0;
		}

		/// <summary>
		/// http://waher.se/schema/Onboarding/v1.xsd
		/// </summary>
		public const string NamespaceOnboarding = "http://waher.se/schema/Onboarding/v1.xsd";

		private static readonly string KeySettings = typeof(ContractsClient).FullName + ".";
		private static readonly string ContractKeySettings = typeof(ContractsClient).Namespace + ".Contracts.";

		private const int CacheSchemaDays = 7;
		private const int RememberPeerReviewDays = 365;

		private readonly HashSet<string> otherComponents = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		private readonly Dictionary<string, PeerReviewState> peerReviews = new Dictionary<string, PeerReviewState>();
		private readonly PublicKeyRecords publicKeys = new PublicKeyRecords();
		private readonly Dictionary<string, KeyEventArgs> matchingKeys = new Dictionary<string, KeyEventArgs>();
		private readonly Cache<string, PetitionedContent> contentPerPid = new Cache<string, PetitionedContent>(int.MaxValue, TimeSpan.FromDays(1), TimeSpan.FromDays(1));
		private EndpointSecurity keys;
		private DateTime keysTimestamp = DateTime.MinValue;
		private SymmetricCipherAlgorithms preferredEncryptionAlgorithm = DefaultCipherAlgorithm;
		private ICallStackCheck[] approvedSources = null;
		private readonly string componentAddress;
		private string keySettingsPrefix;
		private string instanceName;
		private string contractKeySettingsPrefix;
		private bool keySettingsPrefixLocked = false;
		private bool useKeysForE2e = false;
		private bool preferredEncryptionAlgorithmLocked = false;
		private bool identitiesRequested = false;
		private RandomNumberGenerator rnd = RandomNumberGenerator.Create();
		private Aes aes;

		private sealed class LoadedKey : IDisposable
		{
			public LoadedKey(IE2eEndpoint Endpoint, bool MustDispose, DateTime Timestamp)
			{
				this.Endpoint = Endpoint;
				this.MustDispose = MustDispose;
				this.Timestamp = Timestamp;
			}

			public IE2eEndpoint Endpoint { get; }
			public bool MustDispose { get; }
			public DateTime Timestamp { get; }

			public void Dispose()
			{
				if (this.MustDispose)
					this.Endpoint?.Dispose();
			}
		}

		private sealed class LoadedKeySet : IDisposable
		{
			private IE2eEndpoint[] keys;
			private bool transferred;

			public LoadedKeySet(IE2eEndpoint[] Keys, DateTime Timestamp)
			{
				this.keys = Keys;
				this.Timestamp = Timestamp;
			}

			public IE2eEndpoint[] Keys => this.keys;
			public DateTime Timestamp { get; }

			public IE2eEndpoint[] TransferKeys()
			{
				this.transferred = true;
				return this.keys;
			}

			public void Dispose()
			{
				if (!this.transferred && !(this.keys is null))
				{
					foreach (IE2eEndpoint Key in this.keys)
						Key.Dispose();
				}

				this.keys = Array.Empty<IE2eEndpoint>();
			}
		}

		private sealed class PetitionedContent
		{
			public PetitionedContent(byte[] Content, bool PeerReview)
			{
				this.Content = Content;
				this.PeerReview = PeerReview;
			}

			public byte[] Content { get; }
			public bool PeerReview { get; }
			public bool Failed { get; set; }
		}

		#region Construction

		/// <summary>
		/// Adds support for legal identities, smart contracts and signatures to an XMPP client.
		/// 
		/// The interface is defined in the Neuro-Foundation XMPP IoT extensions:
		/// https://neuro-foundation.io
		/// 
		/// Before the Contracts Client can be used, you either need to load previously stored
		/// keys using <see cref="LoadKeys(bool)"/>, or generate new keys, calling
		/// <see cref="GenerateNewKeys"/>.
		/// </summary>
		/// <param name="Client">XMPP Client to use.</param>
		/// <param name="ComponentAddress">Address to the contracts component.</param>
		public ContractsClient(XmppClient Client, string ComponentAddress)
			: this(Client, ComponentAddress, null)
		{
		}

		/// <summary>
		/// Adds support for legal identities, smart contracts and signatures to an XMPP client.
		/// 
		/// The interface is defined in the Neuro-Foundation XMPP IoT extensions:
		/// https://neuro-foundation.io
		/// 
		/// Before the Contracts Client can be used, you either need to load previously stored
		/// keys using <see cref="LoadKeys(bool)"/>, or generate new keys, calling
		/// <see cref="GenerateNewKeys"/>.
		/// </summary>
		/// <param name="Client">XMPP Client to use.</param>
		/// <param name="ComponentAddress">Address to the contracts component.</param>
		/// <param name="ApprovedSources">If access to sensitive methods is only accessible from a set of approved sources.</param>
		[Obsolete("Use overload with ICallStackCheck[] instead.")]
		public ContractsClient(XmppClient Client, string ComponentAddress, object[] ApprovedSources)
			: this(Client, ComponentAddress, Assert.Convert(ApprovedSources))
		{
		}

		/// <summary>
		/// Adds support for legal identities, smart contracts and signatures to an XMPP client.
		/// 
		/// The interface is defined in the Neuro-Foundation XMPP IoT extensions:
		/// https://neuro-foundation.io
		/// 
		/// Before the Contracts Client can be used, you either need to load previously stored
		/// keys using <see cref="LoadKeys(bool)"/>, or generate new keys, calling
		/// <see cref="GenerateNewKeys"/>.
		/// </summary>
		/// <param name="Client">XMPP Client to use.</param>
		/// <param name="ComponentAddress">Address to the contracts component.</param>
		/// <param name="ApprovedSources">If access to sensitive methods is only accessible from a set of approved sources.</param>
		public ContractsClient(XmppClient Client, string ComponentAddress, ICallStackCheck[] ApprovedSources)
			: base(Client)
		{
			this.componentAddress = ComponentAddress;
			this.approvedSources = ApprovedSources;
			this.SetLegalIdentityStateAllowedSources(ApprovedSources);
			this.keys = null;

			#region NeuroFoundation V1

			this.client.RegisterMessageHandler("identity", NamespaceLegalIdentitiesNeuroFoundationV1, this.IdentityMessageHandler, true);
			this.client.RegisterMessageHandler("petitionIdentityMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionIdentityMessageHandler, false);
			this.client.RegisterMessageHandler("petitionIdentityResponseMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionIdentityResponseMessageHandler, false);
			this.client.RegisterMessageHandler("petitionSignatureMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionSignatureMessageHandler, false);
			this.client.RegisterMessageHandler("petitionSignatureResponseMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionSignatureResponseMessageHandler, false);
			this.client.RegisterMessageHandler("petitionClientUrl", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionClientUrlEventHandler, false);
			this.client.RegisterMessageHandler("identityReview", NamespaceLegalIdentitiesNeuroFoundationV1, this.IdentityReviewEventHandler, false);
			this.client.RegisterMessageHandler("clientMessage", NamespaceLegalIdentitiesNeuroFoundationV1, this.ClientMessageEventHandler, false);

			this.client.RegisterMessageHandler("contractSigned", NamespaceSmartContractsNeuroFoundationV1, this.ContractSignedMessageHandler, true);
			this.client.RegisterMessageHandler("contractCreated", NamespaceSmartContractsNeuroFoundationV1, this.ContractCreatedMessageHandler, false);
			this.client.RegisterMessageHandler("contractUpdated", NamespaceSmartContractsNeuroFoundationV1, this.ContractUpdatedMessageHandler, false);
			this.client.RegisterMessageHandler("contractDeleted", NamespaceSmartContractsNeuroFoundationV1, this.ContractDeletedMessageHandler, false);
			this.client.RegisterMessageHandler("petitionContractMsg", NamespaceSmartContractsNeuroFoundationV1, this.PetitionContractMessageHandler, false);
			this.client.RegisterMessageHandler("petitionContractResponseMsg", NamespaceSmartContractsNeuroFoundationV1, this.PetitionContractResponseMessageHandler, false);
			this.client.RegisterMessageHandler("contractProposal", NamespaceSmartContractsNeuroFoundationV1, this.ContractProposalMessageHandler, false);

			#endregion

			#region IEEE v1

			this.client.RegisterMessageHandler("identity", NamespaceLegalIdentitiesIeeeV1, this.IdentityMessageHandler, true);
			this.client.RegisterMessageHandler("petitionIdentityMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionIdentityMessageHandler, false);
			this.client.RegisterMessageHandler("petitionIdentityResponseMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionIdentityResponseMessageHandler, false);
			this.client.RegisterMessageHandler("petitionSignatureMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionSignatureMessageHandler, false);
			this.client.RegisterMessageHandler("petitionSignatureResponseMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionSignatureResponseMessageHandler, false);
			this.client.RegisterMessageHandler("petitionClientUrl", NamespaceLegalIdentitiesIeeeV1, this.PetitionClientUrlEventHandler, false);
			this.client.RegisterMessageHandler("identityReview", NamespaceLegalIdentitiesIeeeV1, this.IdentityReviewEventHandler, false);
			this.client.RegisterMessageHandler("clientMessage", NamespaceLegalIdentitiesIeeeV1, this.ClientMessageEventHandler, false);

			this.client.RegisterMessageHandler("contractSigned", NamespaceSmartContractsIeeeV1, this.ContractSignedMessageHandler, true);
			this.client.RegisterMessageHandler("contractCreated", NamespaceSmartContractsIeeeV1, this.ContractCreatedMessageHandler, false);
			this.client.RegisterMessageHandler("contractUpdated", NamespaceSmartContractsIeeeV1, this.ContractUpdatedMessageHandler, false);
			this.client.RegisterMessageHandler("contractDeleted", NamespaceSmartContractsIeeeV1, this.ContractDeletedMessageHandler, false);
			this.client.RegisterMessageHandler("petitionContractMsg", NamespaceSmartContractsIeeeV1, this.PetitionContractMessageHandler, false);
			this.client.RegisterMessageHandler("petitionContractResponseMsg", NamespaceSmartContractsIeeeV1, this.PetitionContractResponseMessageHandler, false);
			this.client.RegisterMessageHandler("contractProposal", NamespaceSmartContractsIeeeV1, this.ContractProposalMessageHandler, false);

			#endregion

			this.aes = Aes.Create();
			this.aes.BlockSize = 128;
			this.aes.KeySize = 256;
			this.aes.Mode = CipherMode.CBC;
			this.aes.Padding = PaddingMode.None;

			this.instanceName = string.Empty;
			this.keySettingsPrefix = KeySettings;
			this.contractKeySettingsPrefix = ContractKeySettings;
		}

		/// <summary>
		/// Disposes of the extension.
		/// </summary>
		public override void Dispose()
		{
			#region NeuroFoundation V1

			this.client.UnregisterMessageHandler("identity", NamespaceLegalIdentitiesNeuroFoundationV1, this.IdentityMessageHandler, true);
			this.client.UnregisterMessageHandler("petitionIdentityMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionIdentityMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionIdentityResponseMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionIdentityResponseMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionSignatureMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionSignatureMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionSignatureResponseMsg", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionSignatureResponseMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionClientUrl", NamespaceLegalIdentitiesNeuroFoundationV1, this.PetitionClientUrlEventHandler, false);
			this.client.UnregisterMessageHandler("identityReview", NamespaceLegalIdentitiesNeuroFoundationV1, this.IdentityReviewEventHandler, false);
			this.client.UnregisterMessageHandler("clientMessage", NamespaceLegalIdentitiesNeuroFoundationV1, this.ClientMessageEventHandler, false);

			this.client.UnregisterMessageHandler("contractSigned", NamespaceSmartContractsNeuroFoundationV1, this.ContractSignedMessageHandler, true);
			this.client.UnregisterMessageHandler("contractCreated", NamespaceSmartContractsNeuroFoundationV1, this.ContractCreatedMessageHandler, false);
			this.client.UnregisterMessageHandler("contractUpdated", NamespaceSmartContractsNeuroFoundationV1, this.ContractUpdatedMessageHandler, false);
			this.client.UnregisterMessageHandler("contractDeleted", NamespaceSmartContractsNeuroFoundationV1, this.ContractDeletedMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionContractMsg", NamespaceSmartContractsNeuroFoundationV1, this.PetitionContractMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionContractResponseMsg", NamespaceSmartContractsNeuroFoundationV1, this.PetitionContractResponseMessageHandler, false);
			this.client.UnregisterMessageHandler("contractProposal", NamespaceSmartContractsNeuroFoundationV1, this.ContractProposalMessageHandler, false);

			#endregion

			#region IEEE v1

			this.client.UnregisterMessageHandler("identity", NamespaceLegalIdentitiesIeeeV1, this.IdentityMessageHandler, true);
			this.client.UnregisterMessageHandler("petitionIdentityMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionIdentityMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionIdentityResponseMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionIdentityResponseMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionSignatureMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionSignatureMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionSignatureResponseMsg", NamespaceLegalIdentitiesIeeeV1, this.PetitionSignatureResponseMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionClientUrl", NamespaceLegalIdentitiesIeeeV1, this.PetitionClientUrlEventHandler, false);
			this.client.UnregisterMessageHandler("identityReview", NamespaceLegalIdentitiesIeeeV1, this.IdentityReviewEventHandler, false);
			this.client.UnregisterMessageHandler("clientMessage", NamespaceLegalIdentitiesIeeeV1, this.ClientMessageEventHandler, false);

			this.client.UnregisterMessageHandler("contractSigned", NamespaceSmartContractsIeeeV1, this.ContractSignedMessageHandler, true);
			this.client.UnregisterMessageHandler("contractCreated", NamespaceSmartContractsIeeeV1, this.ContractCreatedMessageHandler, false);
			this.client.UnregisterMessageHandler("contractUpdated", NamespaceSmartContractsIeeeV1, this.ContractUpdatedMessageHandler, false);
			this.client.UnregisterMessageHandler("contractDeleted", NamespaceSmartContractsIeeeV1, this.ContractDeletedMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionContractMsg", NamespaceSmartContractsIeeeV1, this.PetitionContractMessageHandler, false);
			this.client.UnregisterMessageHandler("petitionContractResponseMsg", NamespaceSmartContractsIeeeV1, this.PetitionContractResponseMessageHandler, false);
			this.client.UnregisterMessageHandler("contractProposal", NamespaceSmartContractsIeeeV1, this.ContractProposalMessageHandler, false);

			#endregion

			this.keys?.Dispose();
			this.keys = null;
			this.keysTimestamp = DateTime.MinValue;

			this.rnd?.Dispose();
			this.rnd = null;

			this.aes?.Dispose();
			this.aes = null;

			base.Dispose();
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public override string[] Extensions => new string[] { };

		/// <summary>
		/// Component address.
		/// </summary>
		public string ComponentAddress => this.componentAddress;

		/// <summary>
		/// Remembers that the client asks a component to process an identity application, so that the messages the
		/// component sends about it later are accepted.
		/// </summary>
		/// <param name="ComponentAddress">Address of the component the client asks.</param>
		private void AcceptMessagesFrom(string ComponentAddress)
		{
			if (!string.IsNullOrEmpty(ComponentAddress) &&
				!string.Equals(ComponentAddress, this.componentAddress, StringComparison.OrdinalIgnoreCase))
			{
				lock (this.otherComponents)
				{
					this.otherComponents.Add(ComponentAddress);
				}
			}
		}

		/// <summary>
		/// Checks that a message comes from the legal component, or from another component the client itself has asked to
		/// process an identity application. Anyone who knows the address of the client can send it messages.
		/// </summary>
		/// <param name="From">Sender of the message.</param>
		/// <returns>If the message comes from a component the client uses for its identity applications.</returns>
		private bool IsFromComponent(string From)
		{
			if (string.Equals(From, this.componentAddress, StringComparison.OrdinalIgnoreCase))
				return true;

			lock (this.otherComponents)
			{
				return this.otherComponents.Contains(From);
			}
		}

		#endregion

		#region Keys

		/// <summary>
		/// Timestamps of current keys used for signatures.
		/// </summary>
		public DateTime KeysTimestamp => this.keysTimestamp;

		/// <summary>
		/// Prefix for client key runtime settings.
		/// </summary>
		public string KeySettingsPrefix => this.keySettingsPrefix;

		/// <summary>
		/// Key instance name.
		/// </summary>
		public string InstanceName => this.instanceName;

		/// <summary>
		/// Prefix for contract key runtime settings.
		/// </summary>
		public string ContractKeySettingsPrefix => this.contractKeySettingsPrefix;

		/// <summary>
		/// Preferred Encryption Algorithm
		/// </summary>
		public SymmetricCipherAlgorithms PreferredEncryptionAlgorithm => this.preferredEncryptionAlgorithm;

		/// <summary>
		/// Sets the preferred encryption algorithm.
		/// </summary>
		/// <param name="Algorithm">Preferred algorithm.</param>
		/// <param name="Lock">If the setting should be locked for the rest of the runtime of the application.</param>
		/// <exception cref="InvalidOperationException">If attempting to change a locked setting.</exception>
		public void SetPreferredEncryptionAlgorithm(SymmetricCipherAlgorithms Algorithm, bool Lock)
		{
			if (this.preferredEncryptionAlgorithm == Algorithm)
				return;

			if (this.preferredEncryptionAlgorithmLocked)
				throw new InvalidOperationException("Preferred Encryptio Algorithm has been locked.");

			this.preferredEncryptionAlgorithm = Algorithm;
			this.preferredEncryptionAlgorithmLocked = Lock;
		}

		/// <summary>
		/// Loads keys from the underlying persistence layer.
		/// </summary>
		/// <param name="CreateIfNone">Allows new keys to be created, if no keys were found in the persistence layer.</param>
		/// <returns>If keys were loaded or generated (i.e. can be used) or not.</returns>
		public Task<bool> LoadKeys(bool CreateIfNone)
		{
			return this.LoadKeys(CreateIfNone, null);
		}

		/// <summary>
		/// Loads keys from the underlying persistence layer.
		/// </summary>
		/// <param name="CreateIfNone">Allows new keys to be created, if no keys were found in the persistence layer.</param>
		/// <param name="Thread">Optional thread to use during profiling.</param>
		/// <returns>If keys were loaded or generated (i.e. can be used) or not.</returns>
		public async Task<bool> LoadKeys(bool CreateIfNone, ProfilerThread Thread)
		{
			using Semaphore Lock = await LockKeys();
			return await this.LoadKeysLocked(CreateIfNone, Thread);
		}

		private static Task<Semaphore> LockKeys()
		{
			return Semaphores.BeginWrite(E2eKeySemaphoreName);
		}

		private async Task<bool> LoadKeysLocked(bool CreateIfNone, ProfilerThread Thread)
		{
			Thread = Thread?.CreateSubThread("Load Keys", ProfilerThreadType.Sequential);
			Thread?.Start();
			try
			{
				using LoadedKeySet LoadedKeys = await this.LoadPersistedKeysAsync(
					CreateIfNone, Thread);

				if (LoadedKeys is null)
					return false;

				this.KeysLoaded(LoadedKeys);

				return true;
			}
			finally
			{
				Thread?.Stop();
			}
		}

		private async Task<LoadedKeySet> LoadPersistedKeysAsync(bool CreateIfNone, ProfilerThread Thread)
		{
			Thread?.NewState("Search");

			List<IE2eEndpoint> Keys = new List<IE2eEndpoint>();
			Dictionary<string, object> Settings = await RuntimeSettings.GetWhereKeyLikeAsync(this.keySettingsPrefix + "*", "*");

			Thread?.NewState("Endpoints");

			IE2eEndpoint[] AvailableEndpoints = E2eEndpoint.CreateEndpoints(256, 192,
				int.MaxValue, new Type[]
				{
					typeof(EllipticCurveEndpoint),
					typeof(ModuleLatticeEndpoint)
				}, Thread);

			DateTime? Timestamp = null;
			byte[] Key;

			try
			{
				Thread?.NewState("Select");

				foreach (KeyValuePair<string, object> Setting in Settings)
				{
					string LocalName = Setting.Key[this.keySettingsPrefix.Length..];

					if (Setting.Value is string d)
					{
						if (string.IsNullOrEmpty(d))
							continue;

						try
						{
							Key = Convert.FromBase64String(d);
						}
						catch (Exception)
						{
							continue;
						}

						foreach (IE2eEndpoint Curve in AvailableEndpoints)
						{
							if (Curve.LocalName == LocalName)
							{
								try
								{
									Keys.Add(Curve.CreatePrivate(Key));
									break;
								}
								catch (Exception ex)
								{
									Log.Exception(ex);
								}
							}
						}
					}
					else if (Setting.Value is DateTime TP && LocalName == "Timestamp")
						Timestamp = TP;
				}

				if (Keys.Count == 0 || (Keys.Count != AvailableEndpoints.Length && CreateIfNone))
				{
					if (!CreateIfNone)
						return null;

					Thread?.NewState("Create");

					int i;
					int c = Keys.Count;

					foreach (IE2eEndpoint Endpoint in AvailableEndpoints)
					{
						for (i = 0; i < c; i++)
						{
							if (Keys[i].LocalName == Endpoint.LocalName)
								break;
						}

						if (i < c)
							continue;

						if (Endpoint is EllipticCurveEndpoint Curve)
							Key = this.GetKey(Curve);
						else if (Endpoint is ModuleLatticeEndpoint ModuleLattice)
							Key = this.GetKey(ModuleLattice);
						else
							continue;

						await RuntimeSettings.SetAsync(this.keySettingsPrefix + Endpoint.LocalName, Convert.ToBase64String(Key));
						Keys.Add(Endpoint);
					}

					Timestamp = DateTime.UtcNow;
					await RuntimeSettings.SetAsync(this.keySettingsPrefix + "Timestamp", Timestamp.Value);

					Log.Notice("Private keys for contracts client created.", this.client.BareJID, string.Empty, "NewKeys");
				}
				else if (!Timestamp.HasValue)
				{
					Thread?.NewState("Time");

					Timestamp = DateTime.UtcNow;
					await RuntimeSettings.SetAsync(this.keySettingsPrefix + "Timestamp", Timestamp.Value);
				}

				return new LoadedKeySet(Keys.ToArray(), Timestamp.Value);
			}
			finally
			{
				Thread?.NewState("Dispose");

				HashSet<IE2eEndpoint> LoadedEndpoints = new HashSet<IE2eEndpoint>(Keys);

				foreach (IE2eEndpoint Curve in AvailableEndpoints)
				{
					if (!LoadedEndpoints.Contains(Curve))
						Curve.Dispose();
				}
			}
		}

		private void KeysLoaded(LoadedKeySet LoadedKeys)
		{
			if (!(this.keys is null))
			{
				if (MatchesLoadedKeys(this.keys, LoadedKeys.Keys))
					return;

				this.keys.Dispose();
				this.keys = null;
			}

			if (this.useKeysForE2e)
				this.keys = new EndpointSecurity(this.client, 128, LoadedKeys.TransferKeys());
			else
				this.keys = new EndpointSecurity(null, 128, LoadedKeys.TransferKeys());

			this.keysTimestamp = LoadedKeys.Timestamp;

			this.ClearMatchingKeyCache();
		}

		private void ClearMatchingKeyCache()
		{
			lock (this.matchingKeys)
			{
				this.matchingKeys.Clear();
			}
		}

		private byte[] GetKey(EllipticCurveEndpoint EcEndpoint)
		{
			string s = EcEndpoint.Curve.Export();
			XmlDocument Doc = XML.ParseXml(s, true);
			s = Doc.DocumentElement.GetAttribute("d");
			return Convert.FromBase64String(s);
		}

		private byte[] GetKey(ModuleLatticeEndpoint MlEndpoint)
		{
			return MlEndpoint.ExportPrivateKey();
		}

		/// <summary>
		/// Generates new keys for the contracts clients.
		/// </summary>
		public async Task GenerateNewKeys()
		{
			List<LegalIdentityState> ActiveStates = await this.GetActiveLegalIdentityStatesAsync(false);

			if (ActiveStates.Count == 0 && this.client.State == XmppState.Connected)
			{
				await this.TryRefreshLegalIdentityStatesAsync();
				ActiveStates = await this.GetActiveLegalIdentityStatesAsync(false);
			}

			using Semaphore Lock = await LockKeys();

			foreach (LegalIdentityState State in ActiveStates)
				await this.TryGetLegalIdentityEndpointAsync(State, true, true);

			await RuntimeSettings.DeleteWhereKeyLikeAsync(this.keySettingsPrefix + "*", "*");
			await this.LoadKeysLocked(true, null);
		}

		private async Task<List<LegalIdentityState>> GetActiveLegalIdentityStatesAsync(bool RefreshStates)
		{
			List<LegalIdentityState> ActiveStates = new List<LegalIdentityState>();

			foreach (LegalIdentityState State in await Database.Find<LegalIdentityState>(
				new FilterFieldEqualTo("BareJid", this.client.BareJID)))
			{
				if (RefreshStates && (State.State == IdentityState.Created || State.State == IdentityState.Approved))
				{
					try
					{
						LegalIdentity Identity = await this.GetLegalIdentityAsync(State.LegalId);   // Make sure we have the latest.
						if (Identity.State != State.State)
						{
							State.State = Identity.State;
							State.Timestamp = Identity.Updated;

							switch (Identity.State)
							{
								case IdentityState.Rejected:
								case IdentityState.Obsoleted:
								case IdentityState.Compromised:
									State.PublicKey = null;
									break;
							}

							await Database.Update(State);
						}
					}
					catch (ItemNotFoundException)
					{
						await Database.Delete(State);
						continue;
					}
					catch (Exception ex)
					{
						Log.Exception(ex, State.LegalId);
						throw;
					}
				}

				switch (State.State)
				{
					case IdentityState.Created:
					case IdentityState.Approved:
						ActiveStates.Add(State);
						break;
				}
			}

			return ActiveStates;
		}

		private async Task TryRefreshLegalIdentityStatesAsync()
		{
			try
			{
				await this.GetLegalIdentitiesAsync();
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static byte[] Clone(byte[] Bin)
		{
			return Bin is null ? null : (byte[])Bin.Clone();
		}

		private static bool AreEqual(byte[] A, byte[] B)
		{
			if (ReferenceEquals(A, B))
				return true;

			if (A is null || B is null || A.Length != B.Length)
				return false;

			int i, c = A.Length;

			for (i = 0; i < c; i++)
			{
				if (A[i] != B[i])
					return false;
			}

			return true;
		}

		private bool TryExportPrivateKey(IE2eEndpoint Endpoint, out string KeyName, out string KeyNamespace, out byte[] PrivateKey)
		{
			KeyName = Endpoint?.LocalName;
			KeyNamespace = Endpoint?.Namespace;
			PrivateKey = null;

			switch (Endpoint)
			{
				case EllipticCurveEndpoint Curve:
					PrivateKey = this.GetKey(Curve);
					break;

				case ModuleLatticeEndpoint ModuleLattice:
					PrivateKey = ModuleLattice.ExportPrivateKey();
					break;

				case RsaEndpoint Rsa:
					PrivateKey = Rsa.Export(true);
					break;

				default:
					return false;
			}

			return !(PrivateKey is null);
		}

		private static bool MatchesLoadedKeys(EndpointSecurity EndpointSecurity, IEnumerable<IE2eEndpoint> Keys)
		{
			if (EndpointSecurity is null)
				return false;

			foreach (IE2eEndpoint Key in Keys)
			{
				IE2eEndpoint ExistingEndpoint = EndpointSecurity.FindLocalEndpoint(Key.LocalName, Key.Namespace);

				if (ExistingEndpoint is null || !AreEqual(ExistingEndpoint.PublicKey, Key.PublicKey))
					return false;
			}

			return true;
		}

		private async Task<Tuple<string, string, byte[]>> GetPersistablePrivateKeyAsync(IE2eEndpoint Endpoint)
		{
			if (Endpoint is null)
				return null;

			string KeyName = Endpoint.LocalName;
			string KeyNamespace = Endpoint.Namespace;
			string RuntimeValue = await RuntimeSettings.GetAsync(this.keySettingsPrefix + KeyName, string.Empty);

			if (!string.IsNullOrEmpty(RuntimeValue))
			{
				try
				{
					byte[] RuntimePrivateKey = Convert.FromBase64String(RuntimeValue);

					if (E2eEndpoint.TryGetEndpoint(KeyName, KeyNamespace, out IE2eEndpoint Template))   // Shared: not disposed.
					{
						using (IE2eEndpoint RuntimeEndpoint = Template.CreatePrivate(RuntimePrivateKey))
						{
							if (AreEqual(RuntimeEndpoint.PublicKey, Endpoint.PublicKey))
								return new Tuple<string, string, byte[]>(KeyName, KeyNamespace, RuntimePrivateKey);
						}
					}
				}
				catch (Exception)
				{
					// Ignore malformed or mismatched runtime values and fall back to endpoint export.
				}
			}

			return this.TryExportPrivateKey(Endpoint, out KeyName, out KeyNamespace, out byte[] PrivateKey) ?
				new Tuple<string, string, byte[]>(KeyName, KeyNamespace, PrivateKey)
				: null;
		}

		private IE2eEndpoint TryCreateLegalIdentityEndpoint(LegalIdentityState State)
		{
			if (State is null ||
				!State.HasPrivateKey ||
				string.IsNullOrEmpty(State.KeyName))
			{
				return null;
			}

			string KeyNamespace = string.IsNullOrEmpty(State.KeyNamespace)
				? E2eEndpoint.IoTHarmonizationE2ECurrent
				: State.KeyNamespace;

			byte[] PrivateKey = State.GetPrivateKey();

			if (PrivateKey is null || !E2eEndpoint.TryGetEndpoint(State.KeyName,
				KeyNamespace, out IE2eEndpoint Template))
			{
				return null;
			}

			try
			{
				return Template.CreatePrivate(PrivateKey);
			}
			catch (Exception ex)
			{
				Log.Exception(ex, State.LegalId);
				return null;
			}
		}

		private async Task<bool> SetLegalIdentityKeySnapshotAsync(LegalIdentityState State, IE2eEndpoint Endpoint)
		{
			Tuple<string, string, byte[]> P = State is null ? null : await this.GetPersistablePrivateKeyAsync(Endpoint);

			if (P is null)
				return false;

			string KeyName = P.Item1;
			string KeyNamespace = P.Item2;
			byte[] PrivateKey = P.Item3;

			bool Updated = !AreEqual(State.PublicKey, Endpoint.PublicKey) ||
				State.KeyName != KeyName ||
				State.KeyNamespace != KeyNamespace ||
				!AreEqual(State.GetPrivateKey(), PrivateKey);

			State.PublicKey = Clone(Endpoint.PublicKey);
			State.KeyName = KeyName;
			State.KeyNamespace = KeyNamespace;
			State.SetPrivateKey(Clone(PrivateKey));

			return Updated;
		}

		private async Task<LoadedKey> TryGetLegalIdentityEndpointAsync(LegalIdentityState State,
			bool MigrateLegacyState, bool Locked)
		{
			IE2eEndpoint Endpoint = this.TryCreateLegalIdentityEndpoint(State);

			// A snapshot from which no endpoint can be created (for instance, if the private key
			// lacks its ML-DSA seed) is treated as missing, and is replaced, if possible.
			bool MissingSnapshot = Endpoint is null;

			if (!(Endpoint is null))
			{
				if (State.PublicKey is null)
				{
					State.PublicKey = Clone(Endpoint.PublicKey);
					if (!string.IsNullOrEmpty(State.ObjectId))
						await Database.Update(State);

					return new LoadedKey(Endpoint, true, State.Timestamp);
				}
				else if (!AreEqual(State.PublicKey, Endpoint.PublicKey))
				{
					Endpoint.Dispose();
					Endpoint = null;
				}
				else
					return new LoadedKey(Endpoint, true, State.Timestamp);
			}

			if (!MigrateLegacyState ||
				!MissingSnapshot ||
				State?.PublicKey is null ||
				!(Locked ? await this.LoadKeysLocked(false, null) : await this.LoadKeys(false)))
			{
				return new LoadedKey(null, false, DateTime.MinValue);
			}

			Endpoint = this.LocalEndpoint.FindLocalEndpoint(State.PublicKey);
			if (Endpoint is null ||
				!await this.SetLegalIdentityKeySnapshotAsync(State, Endpoint))
			{
				return new LoadedKey(Endpoint, false, State.Timestamp);
			}

			if (!string.IsNullOrEmpty(State.ObjectId))
				await Database.Update(State);

			IE2eEndpoint Endpoint2 = this.TryCreateLegalIdentityEndpoint(State);
			return Endpoint2 is null
				? new LoadedKey(Endpoint, false, State.Timestamp)
				: new LoadedKey(Endpoint2, true, State.Timestamp);
		}

		private static bool TryParseContractSharedSecret(string Value, out SymmetricCipherAlgorithms Algorithm,
			out string CreatorJid, out byte[] SharedSecret)
		{
			Algorithm = DefaultCipherAlgorithm;
			CreatorJid = string.Empty;
			SharedSecret = null;

			if (string.IsNullOrEmpty(Value))
				return false;

			string[] Parts = Value.Split('|');
			if (Parts.Length != 3 || !Enum.TryParse(Parts[0], out Algorithm))
				return false;

			CreatorJid = Parts[1];

			try
			{
				SharedSecret = Convert.FromBase64String(Parts[2]);
			}
			catch (Exception)
			{
				return false;
			}

			return true;
		}

		private static Tuple<SymmetricCipherAlgorithms, string, byte[]> CreateContractSharedSecretTuple(
			SymmetricCipherAlgorithms Algorithm, string CreatorJid, byte[] SharedSecret)
		{
			if (SharedSecret is null)
				return null;

			return new Tuple<SymmetricCipherAlgorithms, string, byte[]>(Algorithm, CreatorJid ?? string.Empty,
				(byte[])SharedSecret.Clone());
		}

		private static string EncodeContractSharedSecret(SymmetricCipherAlgorithms Algorithm, string CreatorJid, byte[] SharedSecret)
		{
			if (SharedSecret is null)
				return null;

			return Algorithm.ToString() + "|" + (CreatorJid ?? string.Empty) + "|" + Convert.ToBase64String(SharedSecret);
		}

		private async Task<ContractSharedSecretState> GetContractStateAsync(string ContractId)
		{
			return await Database.FindFirstDeleteRest<ContractSharedSecretState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("ContractId", ContractId)));
		}

		private async Task<bool> SaveContractStateAsync(string ContractId, string CreatorJid, byte[] SharedSecret,
			SymmetricCipherAlgorithms KeyAlgorithm)
		{
			if (string.IsNullOrEmpty(ContractId) || SharedSecret is null)
				return false;

			ContractSharedSecretState State = await this.GetContractStateAsync(ContractId);
			byte[] SecretCopy = (byte[])SharedSecret.Clone();

			if (State is null)
			{
				State = new ContractSharedSecretState(ContractId)
				{
					BareJid = this.client.BareJID,
					CreatorJid = CreatorJid ?? string.Empty,
					KeyAlgorithm = KeyAlgorithm,
					SharedSecret = SecretCopy
				};

				await Database.Insert(State);
			}
			else
			{
				State.CreatorJid = CreatorJid ?? string.Empty;
				State.KeyAlgorithm = KeyAlgorithm;
				State.SharedSecret = SecretCopy;

				await Database.Update(State);
			}

			return true;
		}

		private Tuple<SymmetricCipherAlgorithms, string, byte[]> TryLoadContractSharedSecret(ContractSharedSecretState State)
		{
			if (State is null || string.IsNullOrEmpty(State.ContractId) || !State.HasSharedSecret)
				return null;

			return CreateContractSharedSecretTuple(State.KeyAlgorithm, State.CreatorJid, State.SharedSecret);
		}

		private async Task<Tuple<SymmetricCipherAlgorithms, string, byte[]>> TryLoadLegacyContractSharedSecretAsync(
			string ContractId, bool MigrateToState)
		{
			string Name = this.contractKeySettingsPrefix + ContractId;
			string Value = await RuntimeSettings.GetAsync(Name, string.Empty);

			if (!TryParseContractSharedSecret(Value, out SymmetricCipherAlgorithms Algorithm, out string CreatorJid,
				out byte[] SharedSecret))
			{
				return null;
			}

			if (MigrateToState)
				await this.SaveContractStateAsync(ContractId, CreatorJid, SharedSecret, Algorithm);

			return CreateContractSharedSecretTuple(Algorithm, CreatorJid, SharedSecret);
		}

		private async Task<List<ContractSharedSecretState>> GetExportableContractStatesAsync()
		{
			Dictionary<string, ContractSharedSecretState> ContractStates = new Dictionary<string, ContractSharedSecretState>(StringComparer.Ordinal);
			List<ContractSharedSecretState> Result = new List<ContractSharedSecretState>();

			foreach (ContractSharedSecretState State in await Database.Find<ContractSharedSecretState>(new FilterFieldEqualTo("BareJid", this.client.BareJID)))
			{
				if (string.IsNullOrEmpty(State.ContractId) || !State.HasSharedSecret)
					continue;

				ContractStates[State.ContractId] = State;
			}

			Dictionary<string, object> Settings = await RuntimeSettings.GetWhereKeyLikeAsync(this.contractKeySettingsPrefix + "*", "*");

			foreach (KeyValuePair<string, object> Setting in Settings)
			{
				if (!(Setting.Value is string Value))
					continue;

				string ContractId = Setting.Key[this.contractKeySettingsPrefix.Length..];

				if (ContractStates.ContainsKey(ContractId) ||
					!TryParseContractSharedSecret(Value, out SymmetricCipherAlgorithms Algorithm, out string CreatorJid,
						out byte[] SharedSecret))
				{
					continue;
				}

				if (await this.SaveContractStateAsync(ContractId, CreatorJid, SharedSecret, Algorithm))
				{
					ContractSharedSecretState State = await this.GetContractStateAsync(ContractId);

					if (!(State is null))
						ContractStates[ContractId] = State;
				}
			}

			foreach (ContractSharedSecretState State in ContractStates.Values)
				Result.Add(State);

			return Result;
		}

		/// <summary>
		/// Exports Keys to XML.
		/// </summary>
		/// <returns>XML string.</returns>
		public async Task<string> ExportKeys()
		{
			StringBuilder Xml = new StringBuilder();
			XmlWriterSettings Settings = XML.WriterSettings(false, true);

			using (XmlWriter Output = XmlWriter.Create(Xml, Settings))
			{
				await this.ExportKeys(Output);
			}

			return Xml.ToString();
		}

		/// <summary>
		/// Exports Keys to XML.
		/// </summary>
		/// <param name="Output">XML output.</param>
		public async Task ExportKeys(XmlWriter Output)
		{
			this.AssertAllowed();

			Output.WriteStartElement("LegalId", NamespaceOnboarding);

			Dictionary<string, object> Settings = await RuntimeSettings.GetWhereKeyLikeAsync(this.keySettingsPrefix + "*", "*");

			foreach (KeyValuePair<string, object> Setting in Settings)
			{
				string Name = Setting.Key[this.keySettingsPrefix.Length..];

				if (Setting.Value is string s)
				{
					Output.WriteStartElement("S");
					Output.WriteAttributeString("n", Name);
					Output.WriteAttributeString("v", s);
					Output.WriteEndElement();
				}
				else if (Setting.Value is DateTime TP)
				{
					Output.WriteStartElement("DT");
					Output.WriteAttributeString("n", Name);
					Output.WriteAttributeString("v", XML.Encode(TP));
					Output.WriteEndElement();
				}
			}

			foreach (LegalIdentityState State in await Database.Find<LegalIdentityState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("State", IdentityState.Approved))))
			{
				using LoadedKey Key = await this.TryGetLegalIdentityEndpointAsync(State, true, false);
				IE2eEndpoint Endpoint = Key.Endpoint;

				if (Endpoint is null || State.PublicKey is null || !State.HasPrivateKey || string.IsNullOrEmpty(State.KeyName))
					continue;

				Output.WriteStartElement("State");
				Output.WriteAttributeString("legalId", State.LegalId);
				Output.WriteAttributeString("publicKey", Convert.ToBase64String(State.PublicKey));
				Output.WriteAttributeString("timestamp", XML.Encode(State.Timestamp));
				Output.WriteAttributeString("keyName", State.KeyName);

				if (!string.IsNullOrEmpty(State.KeyNamespace))
					Output.WriteAttributeString("keyNamespace", State.KeyNamespace);

				Output.WriteAttributeString("hasPrivateKey", CommonTypes.Encode(State.HasPrivateKey));
				Output.WriteAttributeString("privateKey", Convert.ToBase64String(State.GetPrivateKey()));
				Output.WriteEndElement();
			}

			foreach (ContractSharedSecretState ContractState in await this.GetExportableContractStatesAsync())
			{
				if (!ContractState.HasSharedSecret)
					continue;

				Output.WriteStartElement("C");
				Output.WriteAttributeString("n", ContractState.ContractId);
				Output.WriteAttributeString("v", EncodeContractSharedSecret(ContractState.KeyAlgorithm,
					ContractState.CreatorJid, ContractState.SharedSecret));
				Output.WriteEndElement();
			}

			Output.WriteEndElement();
		}

		/// <summary>
		/// Imports keys
		/// </summary>
		/// <param name="Xml">XML Definition of keys.</param>
		/// <returns>If keys could be loaded into the client.</returns>
		public Task<bool> ImportKeys(string Xml)
		{
			XmlDocument Doc = XML.ParseXml(Xml);

			return this.ImportKeys(Doc);
		}

		/// <summary>
		/// Imports keys
		/// </summary>
		/// <param name="Xml">XML Definition of keys.</param>
		/// <returns>If keys could be loaded into the client.</returns>
		public Task<bool> ImportKeys(XmlDocument Xml)
		{
			return this.ImportKeys(Xml.DocumentElement);
		}

		/// <summary>
		/// Imports keys
		/// </summary>
		/// <param name="Xml">XML Definition of keys.</param>
		/// <returns>If keys could be loaded into the client.</returns>
		public async Task<bool> ImportKeys(XmlElement Xml)
		{
			this.AssertAllowed();

			if (Xml is null || Xml.LocalName != "LegalId" || Xml.NamespaceURI != NamespaceOnboarding)
				return false;

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				if (E.NamespaceURI != NamespaceOnboarding)
					return false;

				switch (E.LocalName)
				{
					case "S":
						string Name = XML.Attribute(E, "n");
						string StringValue = XML.Attribute(E, "v");

						await RuntimeSettings.SetAsync(this.keySettingsPrefix + Name, StringValue);
						break;

					case "DT":
						Name = XML.Attribute(E, "n");
						DateTime DateTimeValue = XML.Attribute(E, "v", DateTime.MinValue);

						await RuntimeSettings.SetAsync(this.keySettingsPrefix + Name, DateTimeValue);
						break;

					case "C":
						{
							Name = XML.Attribute(E, "n");
							StringValue = XML.Attribute(E, "v");

							if (!TryParseContractSharedSecret(StringValue, out SymmetricCipherAlgorithms ContractAlgorithm,
								out string CreatorJid, out byte[] SharedSecret))
							{
								return false;
							}

							if (!await this.SaveContractStateAsync(Name, CreatorJid, SharedSecret, ContractAlgorithm))
								return false;
							break;
						}

					case "ContractState":
						{
							string ContractId = XML.Attribute(E, "contractId");
							string CreatorJid = XML.Attribute(E, "creatorJid");
							string KeyAlgorithm = XML.Attribute(E, "keyAlgorithm");
							string SharedSecretStr = XML.Attribute(E, "sharedSecret");
							byte[] SharedSecret;

							if (!Enum.TryParse(KeyAlgorithm, out SymmetricCipherAlgorithms ContractAlgorithm))
								return false;

							try
							{
								SharedSecret = Convert.FromBase64String(SharedSecretStr);
							}
							catch (Exception)
							{
								return false;
							}

							if (!await this.SaveContractStateAsync(ContractId, CreatorJid, SharedSecret, ContractAlgorithm))
								return false;
							break;
						}

					case "State":
						string LegalId = XML.Attribute(E, "legalId");
						string PublicKeyStr = XML.Attribute(E, "publicKey");
						string PrivateKeyStr = XML.Attribute(E, "privateKey");
						string KeyName = XML.Attribute(E, "keyName");
						string KeyNamespace = XML.Attribute(E, "keyNamespace");
						byte[] PublicKey;
						byte[] PrivateKey = null;
						DateTimeValue = XML.Attribute(E, "timestamp", DateTime.MinValue);

						try
						{
							PublicKey = Convert.FromBase64String(PublicKeyStr);
						}
						catch (Exception)
						{
							return false;
						}

						if (!string.IsNullOrEmpty(PrivateKeyStr))
						{
							try
							{
								PrivateKey = Convert.FromBase64String(PrivateKeyStr);
							}
							catch (Exception)
							{
								return false;
							}
						}

						LegalIdentityState IdState = await Database.FindFirstDeleteRest<LegalIdentityState>(new FilterAnd(
							new FilterFieldEqualTo("BareJid", this.client.BareJID),
							new FilterFieldEqualTo("LegalId", LegalId)));

						if (IdState is null)
						{
							IdState = new LegalIdentityState()
							{
								BareJid = this.client.BareJID,
								LegalId = LegalId,
								State = IdentityState.Approved,
								Timestamp = DateTimeValue,
								PublicKey = PublicKey,
								KeyName = KeyName,
								KeyNamespace = KeyNamespace,
								PrivateKey = PrivateKey
							};

							await Database.Insert(IdState);
						}
						else
						{
							IdState.State = IdentityState.Approved;
							IdState.Timestamp = DateTimeValue;
							IdState.PublicKey = PublicKey;
							IdState.KeyName = KeyName;
							IdState.KeyNamespace = KeyNamespace;
							IdState.SetPrivateKey(PrivateKey);

							await Database.Update(IdState);
						}
						break;

					default:
						return false;
				}
			}

			if (await this.LoadKeys(false))
				return true;

			foreach (LegalIdentityState State in await Database.Find<LegalIdentityState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("State", IdentityState.Approved))))
			{
				using LoadedKey Key = await this.TryGetLegalIdentityEndpointAsync(State, true, false);

				if (!(Key.Endpoint is null))
					return true;
			}

			return false;
		}

		/// <summary>
		/// Sets the key settings instance name.
		/// </summary>
		/// <param name="InstanceName">Instance name.</param>
		/// <param name="Locked">If the key settings instance name should be locked.</param>
		public void SetKeySettingsInstance(string InstanceName, bool Locked)
		{
			if (this.keySettingsPrefixLocked)
				throw new InvalidOperationException("Key settings instance is locked.");

			this.instanceName = InstanceName;

			if (string.IsNullOrEmpty(InstanceName))
			{
				this.keySettingsPrefix = KeySettings;
				this.contractKeySettingsPrefix = ContractKeySettings;
			}
			else
			{
				this.keySettingsPrefix = InstanceName + "." + KeySettings;
				this.contractKeySettingsPrefix = InstanceName + "." + ContractKeySettings;
			}

			this.keySettingsPrefixLocked = Locked;
		}

		/// <summary>
		/// Enables the keys of the Contracts Client to be used for End-to-End Encrypted
		/// communication over the XMPP client, in general.
		/// </summary>
		public async Task EnableE2eEncryption()
		{
			using Semaphore Lock = await LockKeys();

			if (this.useKeysForE2e)
				return;

			this.useKeysForE2e = true;

			if (this.keys is null)
				await this.LoadKeysLocked(true, null);

			if (this.keys.Client is null)
				this.keys.RegisterHandlers(this.client);
		}

		/// <summary>
		/// Disables the use of the Contracts Client keys for End-to-End Encrypted
		/// communication over the XMPP client, in general.
		/// </summary>
		public async Task DisableE2eEncryption()
		{
			using Semaphore Lock = await LockKeys();

			if (!this.useKeysForE2e)
				return;

			this.useKeysForE2e = false;
			this.keys?.UnregisterHandlers(this.client);
		}

		/// <summary>
		/// If End-to-End encryption is enabled.
		/// </summary>
		public bool IsE2eEncryptionEnabled => EndpointSecurity.IsE2eEncryptionEnabled(this.client);

		/// <summary>
		/// Creates an array of random bytes.
		/// </summary>
		/// <param name="Nr">Number of bytes.</param>
		/// <returns>Array of random bytes.</returns>
		/// <exception cref="ArgumentException">If <paramref name="Nr"/> is negative.</exception>
		public byte[] RandomBytes(int Nr)
		{
			if (Nr < 0)
				throw new ArgumentException(nameof(Nr));

			byte[] Bytes = new byte[Nr];

			this.rnd.GetBytes(Bytes);

			return Bytes;
		}

		/// <summary>
		/// Creates a random long unsigned integer.
		/// </summary>
		/// <returns>Random long integer.</returns>
		public ulong RandomInteger()
		{
			byte[] Bin = this.RandomBytes(8);
			return BitConverter.ToUInt64(Bin, 0);
		}

		/// <summary>
		/// Creates a random long unsigned integer lower than <paramref name="MaxExclusive"/>.
		/// </summary>
		/// <param name="MaxExclusive">Result will be below this value,</param>
		/// <returns>Random long integer.</returns>
		public ulong RandomInteger(ulong MaxExclusive)
		{
			if (MaxExclusive == 0)
				throw new ArgumentException(nameof(MaxExclusive));

			return this.RandomInteger() % MaxExclusive;
		}

		/// <summary>
		/// Creates a random number in a range.
		/// </summary>
		/// <param name="MinInclusive">Smallest allowed value (value included).</param>
		/// <param name="MaxInclusive">Largest allowed value (value included).</param>
		/// <returns>Randomin integer.</returns>
		/// <exception cref="ArgumentException">If <paramref name="MaxInclusive"/> is
		/// smaller than <paramref name="MinInclusive"/>.</exception>
		public int RandomInteger(int MinInclusive, int MaxInclusive)
		{
			if (MaxInclusive < MinInclusive)
				throw new ArgumentException(nameof(MaxInclusive));

			ulong Diff = (uint)(MaxInclusive - MinInclusive);
			if (Diff == 0)
				return MinInclusive;

			int Result = (int)this.RandomInteger(Diff + 1UL);
			Result += MinInclusive;

			return Result;
		}

		#endregion

		#region Security

		/// <summary>
		/// If access to sensitive methods is only accessible from a set of approved sources.
		/// </summary>
		/// <param name="ApprovedSources">Approved sources.</param>
		/// <exception cref="NotSupportedException">If trying to change previously set sources.</exception>
		[Obsolete("Use the overload taking ICallStackCheck instances instead.")]
		public void SetAllowedSources(object[] ApprovedSources)
		{
			this.SetAllowedSources(Assert.Convert(ApprovedSources));
		}

		/// <summary>
		/// If access to sensitive methods is only accessible from a set of approved sources.
		/// </summary>
		/// <param name="ApprovedSources">Approved sources.</param>
		/// <exception cref="NotSupportedException">If trying to change previously set sources.</exception>
		public void SetAllowedSources(ICallStackCheck[] ApprovedSources)
		{
			if (!(this.approvedSources is null))
				throw new NotSupportedException("Changing approved sources not permitted.");

			this.approvedSources = ApprovedSources;
			this.SetLegalIdentityStateAllowedSources(ApprovedSources);
			this.SetContractStateAllowedSources(ApprovedSources);
		}

		private void AssertAllowed()
		{
			if (!(this.approvedSources is null))
				Assert.CallFromSource(this.approvedSources);
		}

		private void SetLegalIdentityStateAllowedSources(ICallStackCheck[] ApprovedSources)
		{
			if (ApprovedSources is null)
				return;

			try
			{
				LegalIdentityState.SetAllowedSources(ApprovedSources);
			}
			catch (NotSupportedException)
			{
				// Sensitive state access has already been configured globally.
			}
		}

		private void SetContractStateAllowedSources(ICallStackCheck[] ApprovedSources)
		{
			if (ApprovedSources is null)
				return;

			try
			{
				ContractSharedSecretState.SetAllowedSources(ApprovedSources);
			}
			catch (NotSupportedException)
			{
				// Sensitive state access has already been configured globally.
			}
		}

		#endregion

		#region URIs

		/// <summary>
		/// Legal identity URI, as a string.
		/// </summary>
		/// <param name="LegalId">Legal ID</param>
		/// <returns>URI String</returns>
		public static string LegalIdUriString(string LegalId)
		{
			return "iotid:" + LegalId;
		}

		/// <summary>
		/// Legal identity URI.
		/// </summary>
		/// <param name="LegalId">Legal ID</param>
		/// <returns>URI</returns>
		public static Uri LegalIdUri(string LegalId)
		{
			return new Uri(LegalIdUriString(LegalId));
		}

		/// <summary>
		/// Contract identity URI, as a string.
		/// </summary>
		/// <param name="ContractId">Contract ID</param>
		/// <returns>URI String</returns>
		public static string ContractIdUriString(string ContractId)
		{
			return "iotsc:" + ContractId;
		}

		/// <summary>
		/// Contract identity URI.
		/// </summary>
		/// <param name="ContractId">Contract ID</param>
		/// <returns>URI</returns>
		public static Uri ContractIdUri(string ContractId)
		{
			return new Uri(ContractIdUriString(ContractId));
		}

		#endregion

		#region Server Public Keys

		/// <summary>
		/// Gets the server public key.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetServerPublicKey(EventHandlerAsync<KeyEventArgs> Callback, object State)
		{
			return this.GetServerPublicKey(this.componentAddress, null, Callback, State);
		}

		/// <summary>
		/// Gets the server public key.
		/// </summary>
		/// <param name="Timestamp">Optional Timestamp for when the public key was used, in UTC.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetServerPublicKey(DateTime? Timestamp,
			EventHandlerAsync<KeyEventArgs> Callback, object State)
		{
			return this.GetServerPublicKey(this.componentAddress, Timestamp, Callback, State);
		}

		/// <summary>
		/// Gets the server public key.
		/// </summary>
		/// <param name="Address">Address of entity whose public key is requested.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetServerPublicKey(string Address, EventHandlerAsync<KeyEventArgs> Callback, object State)
		{
			return this.GetServerPublicKey(Address, null, Callback, State);
		}

		/// <summary>
		/// Gets the server public key.
		/// </summary>
		/// <param name="Address">Address of entity whose public key is requested.</param>
		/// <param name="Timestamp">Optional Timestamp for when the public key was used, in UTC.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public async Task GetServerPublicKey(string Address, DateTime? Timestamp,
			EventHandlerAsync<KeyEventArgs> Callback, object State)
		{
			if (this.publicKeys.TryGetRecord(Address, Timestamp ?? DateTime.UtcNow,
				out KeyEventArgs e0))
			{
				e0 = new KeyEventArgs(e0)
				{
					State = State
				};

				await Callback.Raise(this, e0);
			}
			else
			{
				EventHandlerAsync<PublicKeyEventArgs> h = GetLocalPublicKey;
				if (!(h is null))
				{
					PublicKeyEventArgs e = new PublicKeyEventArgs(Address, Timestamp);
					await h.Raise(this, e, false);

					if (!(e.Key is null) && e.ValidFrom.HasValue)
					{
						if (!(Callback is null))
						{
							XmlDocument Doc = new XmlDocument();
							XmlElement Empty = Doc.CreateElement("Local");

							IqResultEventArgs e1 = new IqResultEventArgs(Empty, string.Empty, string.Empty, string.Empty, true, State);
							KeyEventArgs e2 = new KeyEventArgs(e1, e.Key, e.ValidFrom.Value, e.ValidTo);
							await Callback.Raise(this, e2);
						}

						return;
					}
				}

				StringBuilder sb = new StringBuilder();

				sb.Append("<getPublicKey xmlns=\"");
				sb.Append(NamespaceLegalIdentitiesCurrent);

				if (Timestamp.HasValue)
				{
					sb.Append("\" ts=\"");
					sb.Append(XML.Encode(Timestamp.Value.ToUniversalTime()));
				}

				sb.Append("\"/>");

				await this.client.SendIqGet(Address, sb.ToString(), async (Sender, e) =>
				{
					IE2eEndpoint ServerKey = null;
					XmlElement E;
					DateTime? From = null;
					DateTime? To = null;

					if (e.Ok &&
						!((E = e.FirstElement) is null) &&
						E.LocalName == "publicKey")
					{
						From = XML.Attribute(E, "from", DateTime.MinValue);
						To = E.HasAttribute("to") ?
							XML.Attribute(E, "to", DateTime.MaxValue) : (DateTime?)null;

						foreach (XmlNode N in E.ChildNodes)
						{
							if (N is XmlElement E2)
							{
								ServerKey = EndpointSecurity.ParseE2eKey(E2);
								if (!(ServerKey is null))
									break;
							}
						}

						e.Ok = !(ServerKey is null);
					}
					else
						e.Ok = false;

					e0 = new KeyEventArgs(e, ServerKey, From ?? DateTime.MinValue, To);

					if (e0.Ok)
					{
						this.publicKeys.Add(Address, From ?? DateTime.MinValue,
							To ?? DateTime.UtcNow, e0);
					}

					await Callback.Raise(this, e0);
				}, State);
			}
		}

		/// <summary>
		/// Event raised when a server public key is requested. Allows a local implementation 
		/// to return a local key.
		/// </summary>
		public static event EventHandlerAsync<PublicKeyEventArgs> GetLocalPublicKey = null;

		/// <summary>
		/// Gets the server public key.
		/// </summary>
		/// <returns>Server public key.</returns>
		public Task<IE2eEndpoint> GetServerPublicKeyAsync()
		{
			return this.GetServerPublicKeyAsync(this.componentAddress);
		}

		/// <summary>
		/// Gets the server public key.
		/// </summary>
		/// <param name="Address">Address of entity whose public key is requested.</param>
		/// <returns>Server public key.</returns>
		public async Task<IE2eEndpoint> GetServerPublicKeyAsync(string Address)
		{
			TaskCompletionSource<IE2eEndpoint> Result = new TaskCompletionSource<IE2eEndpoint>();

			await this.GetServerPublicKey(Address, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Key);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get public key."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Matching Local Keys

		/// <summary>
		/// Get the local key that matches the server key.
		/// </summary>
		/// <param name="Callback">Method called when response is available.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetMatchingLocalKey(EventHandlerAsync<KeyEventArgs> Callback, object State)
		{
			return this.GetMatchingLocalKey(this.componentAddress, Callback, State);
		}

		/// <summary>
		/// Endpoint used for identity and contract signatures.
		/// </summary>
		private EndpointSecurity LocalEndpoint
		{
			get
			{
				if (this.keys is null)
					throw new InvalidOperationException("Local keys not loaded or generated.");

				return this.keys;
			}
		}

		/// <summary>
		/// Get the local key that matches a given server key.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Callback">Method called when response is available.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public async Task GetMatchingLocalKey(string Address, EventHandlerAsync<KeyEventArgs> Callback, object State)
		{
			KeyEventArgs e0;

			lock (this.matchingKeys)
			{
				if (!this.matchingKeys.TryGetValue(Address, out e0))
					e0 = null;
			}

			if (!(e0 is null))
			{
				e0 = new KeyEventArgs(e0)
				{
					State = State
				};

				await Callback.Raise(this, e0);
			}
			else
			{
				await this.GetServerPublicKey(Address, async (Sender, e) =>
				{
					IE2eEndpoint LocalKey = null;

					if (e.Ok)
					{
						LocalKey = this.LocalEndpoint.FindLocalEndpoint(e.Key);
						if (LocalKey is null)
							e.Ok = false;
					}

					e0 = new KeyEventArgs(e, LocalKey, e.ValidFrom, e.ValidTo);

					if (e0.Ok)
					{
						lock (this.matchingKeys)
						{
							this.matchingKeys[Address] = e0;
						}
					}

					await Callback.Raise(this, e0);

				}, State);
			}
		}

		/// <summary>
		/// Get the local key that matches the server key.
		/// </summary>
		/// <returns>Local key.</returns>
		public Task<IE2eEndpoint> GetMatchingLocalKeyAsync()
		{
			return this.GetMatchingLocalKeyAsync(this.componentAddress);
		}

		/// <summary>
		/// Get the local key that matches a given server key.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <returns>Local key.</returns>
		public async Task<IE2eEndpoint> GetMatchingLocalKeyAsync(string Address)
		{
			TaskCompletionSource<IE2eEndpoint> Result = new TaskCompletionSource<IE2eEndpoint>();

			await this.GetMatchingLocalKey(Address, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Key);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get matching local key."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region ID Application Attributes

		/// <summary>
		/// Gets attributes relevant for applications for legal identities on the broker.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetIdApplicationAttributes(EventHandlerAsync<IdApplicationAttributesEventArgs> Callback, object State)
		{
			return this.client.SendIqGet(this.componentAddress, "<applicationAttributes xmlns='" + NamespaceLegalIdentitiesCurrent + "'/>", (Sender, e) =>
			{
				return Callback.Raise(this, new IdApplicationAttributesEventArgs(e));

			}, State);
		}

		/// <summary>
		/// Gets attributes relevant for applications for legal identities on the broker.
		/// </summary>
		/// <returns>ID Application attributes</returns>
		public async Task<IdApplicationAttributesEventArgs> GetIdApplicationAttributesAsync()
		{
			TaskCompletionSource<IdApplicationAttributesEventArgs> Result = new TaskCompletionSource<IdApplicationAttributesEventArgs>();

			await this.GetIdApplicationAttributes((Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get ID Application attributes."));

				return Task.CompletedTask;
			}, null);

			return await Result.Task;
		}

		#endregion

		#region Apply for a Legal Identity

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(Property[] Properties, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(this.componentAddress, Properties, false, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(string Address, Property[] Properties, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(Address, Properties, false, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(Property[] Properties, bool Preview, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(this.componentAddress, Properties, Preview, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(string Address, Property[] Properties, bool Preview,
			EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(Address, Properties, null, Preview, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(Property[] Properties, int Days, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(this.componentAddress, Properties, Days, false, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(string Address, Property[] Properties, int Days, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(Address, Properties, Days, false, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Apply(Property[] Properties, int Days, bool Preview, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.Apply(this.componentAddress, Properties, Days, Preview, Callback, State);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task Apply(string Address, Property[] Properties, int? Days, bool Preview,
			EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			this.AssertAllowed();
			this.AcceptMessagesFrom(Address);

			// Avoid signing inside an anonymous callback, as it may cause the
			// callstack checks to fail.

			TaskCompletionSource<IE2eEndpoint> KeyResult = new TaskCompletionSource<IE2eEndpoint>();

			await this.GetMatchingLocalKey(Address, async (Sender, e) =>
			{
				if (e.Ok)
					KeyResult.TrySetResult(e.Key);
				else
				{
					await Callback.Raise(this, new LegalIdentityEventArgs(e, null));
					KeyResult.TrySetResult(null);
				}
			}, State);

			IE2eEndpoint Key = await KeyResult.Task;
			if (Key is null)
				return;

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<apply xmlns=\"");
			Xml.Append(NamespaceLegalIdentitiesCurrent);

			if (Preview)
				Xml.Append("\" preview=\"true");

			if (Days.HasValue && Days.Value > 0)
			{
				Xml.Append("\" days=\"");
				Xml.Append(Days.Value.ToString());
			}

			Xml.Append("\">");

			StringBuilder Identity = new StringBuilder();

			Identity.Append("<identity><clientPublicKey>");
			Key.ToXml(Identity, NamespaceLegalIdentitiesCurrent);
			Identity.Append("</clientPublicKey>");

			foreach (Property Property in Properties)
			{
				Identity.Append("<property name=\"");
				Identity.Append(XML.Encode(Property.Name));
				Identity.Append("\" value=\"");
				Identity.Append(XML.Encode(Property.Value));
				Identity.Append("\"/>");
			}

			string s = Identity.ToString();
			Xml.Append(s);

			s += "</identity>";

			byte[] Bin = Encoding.UTF8.GetBytes(s);
			byte[] Signature = Key.Sign(Bin);

			Xml.Append("<clientSignature>");
			Xml.Append(Convert.ToBase64String(Signature));
			Xml.Append("</clientSignature>");

			Xml.Append("</identity></apply>");

			// Avoid signing inside an anonymous callback, as it may cause the
			// callstack checks to fail.

			TaskCompletionSource<IqResultEventArgs> SetResult = new TaskCompletionSource<IqResultEventArgs>();

			await this.client.SendIqSet(Address, Xml.ToString(), (sender2, e2) =>
			{
				SetResult.TrySetResult(e2);
				return Task.CompletedTask;
			}, State);

			IqResultEventArgs e3 = await SetResult.Task;
			LegalIdentity Identity2 = null;
			XmlElement E;

			if (e3.Ok && !((E = e3.FirstElement) is null) &&
				E.LocalName == "identity")
			{
				Identity2 = LegalIdentity.Parse(E);
				await this.UpdateSettings(Identity2, Key.PublicKey);
			}
			else
				e3.Ok = false;

			await Callback.Raise(this, new LegalIdentityEventArgs(e3, Identity2));
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(Property[] Properties)
		{
			return this.ApplyAsync(this.componentAddress, Properties, false);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(string Address, Property[] Properties)
		{
			return this.ApplyAsync(Address, Properties, false);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(Property[] Properties, bool Preview)
		{
			return this.ApplyAsync(this.componentAddress, Properties, Preview);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(string Address, Property[] Properties, bool Preview)
		{
			return this.ApplyAsync(Address, Properties, null, Preview);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(Property[] Properties, int Days)
		{
			return this.ApplyAsync(this.componentAddress, Properties, Days, false);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(string Address, Property[] Properties, int Days)
		{
			return this.ApplyAsync(Address, Properties, Days, false);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <returns>Identity object representing the application.</returns>
		public Task<LegalIdentity> ApplyAsync(Property[] Properties, int Days, bool Preview)
		{
			return this.ApplyAsync(this.componentAddress, Properties, Days, Preview);
		}

		/// <summary>
		/// Applies for a legal identity to be registered.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Properties">Properties of the legal identity.</param>
		/// <param name="Days">Requested number of days the resulting identity object 
		/// should be valid. The Broker may reduce this number or set its own limit.</param>
		/// <param name="Preview">If the application is a preview application, and the
		/// generated identity should not be permanently registered.</param>
		/// <returns>Identity object representing the application.</returns>
		public async Task<LegalIdentity> ApplyAsync(string Address, Property[] Properties,
			int? Days, bool Preview)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.Apply(Address, Properties, Days, Preview, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to apply for a legal identity to be registered."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Mark Identity as Ready for Approval

		/// <summary>
		/// Marks an Identity as Ready for Approval. Call this after necessary attachments have been
		/// added. If automatic KYC modules exist on the server, they may at this point process
		/// available information, and choose to automatically approve or reject the application.
		/// </summary>
		/// <param name="LegalIdentityId">ID of Legal Identity that is ready for approval.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task ReadyForApproval(string LegalIdentityId, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			return this.ReadyForApproval(this.componentAddress, LegalIdentityId, Callback, State);
		}

		/// <summary>
		/// Marks an Identity as Ready for Approval. Call this after necessary attachments have been
		/// added. If automatic KYC modules exist on the server, they may at this point process
		/// available information, and choose to automatically approve or reject the application.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalIdentityId">ID of Legal Identity that is ready for approval.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task ReadyForApproval(string Address, string LegalIdentityId, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			this.AssertAllowed();
			this.AcceptMessagesFrom(Address);

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<readyForApproval xmlns=\"");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("\" id=\"");
			Xml.Append(XML.Encode(LegalIdentityId));
			Xml.Append("\"/>");

			return this.client.SendIqSet(Address, Xml.ToString(), Callback, State);
		}

		/// <summary>
		/// Marks an Identity as Ready for Approval. Call this after necessary attachments have been
		/// added. If automatic KYC modules exist on the server, they may at this point process
		/// available information, and choose to automatically approve or reject the application.
		/// </summary>
		/// <param name="LegalIdentityId">ID of Legal Identity that is ready for approval.</param>
		public Task ReadyForApprovalAsync(string LegalIdentityId)
		{
			return this.ReadyForApprovalAsync(this.componentAddress, LegalIdentityId);
		}

		/// <summary>
		/// Marks an Identity as Ready for Approval. Call this after necessary attachments have been
		/// added. If automatic KYC modules exist on the server, they may at this point process
		/// available information, and choose to automatically approve or reject the application.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalIdentityId">ID of Legal Identity that is ready for approval.</param>
		public async Task ReadyForApprovalAsync(string Address, string LegalIdentityId)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			await this.ReadyForApproval(Address, LegalIdentityId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(true);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to flag identity as ready for approval."));

				return Task.CompletedTask;

			}, null);

			await Result.Task;
		}

		#endregion

		#region Identity Review message

		private async Task IdentityReviewEventHandler(object Sender, MessageEventArgs e)
		{
			if (!this.IsFromComponent(e.From))
			{
				this.client.Warning("Identity review discarded: Sender is not the legal component: " + e.From + ".");
				return;
			}

			string LegalId = XML.Attribute(e.Content, "id");
			IdentityReviewEventArgs e2 = new IdentityReviewEventArgs(e, LegalId);
			ParseValidationDetails(e.Content, e2);

			if ((e2.IsValid.HasValue && e2.IsValid.Value) ||
				(!e2.IsValid.HasValue && (e2.HasValidatedClaims || e2.HasValidatedPhotos)))
			{
				await this.AddIdentityReviewAttachment(e2);
			}

			await this.IdentityReview.Raise(this, e2);
		}

		/// <summary>
		/// Event raised when an Identity Application has been automatically reviewed.
		/// </summary>
		public event EventHandlerAsync<IdentityReviewEventArgs> IdentityReview;

		/// <summary>
		/// Parses identity review details from an Identity Review message, and fills the 
		/// corresponding properties of the event arguments.
		/// </summary>
		/// <param name="Content">XML content of the Identity Review message.</param>
		/// <param name="e">Event arguments to fill with parsed details.</param>
		public static void ParseValidationDetails(XmlElement Content,
			IdentityReviewEventArgs e)
		{
			ChunkedList<InvalidClaim> InvalidClaims = null;
			ChunkedList<InvalidPhoto> InvalidPhotos = null;
			ChunkedList<ValidationError> ValidationErrors = null;
			ChunkedList<ValidClaim> ValidClaims = null;
			ChunkedList<ValidPhoto> ValidPhotos = null;
			ChunkedList<PotentialClaim> PotentialClaims = null;
			ChunkedList<string> UnvalidatedClaims = null;
			ChunkedList<string> UnvalidatedPhotos = null;

			foreach (XmlNode N in Content.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "invalidClaim":
						string Claim = XML.Attribute(E, "claim");
						string Message = XML.Attribute(E, "message");
						string Code = XML.Attribute(E, "code");
						string Service = XML.Attribute(E, "service");
						string Language = XML.Attribute(E, "xml:lang");

						InvalidClaims ??= new ChunkedList<InvalidClaim>();
						InvalidClaims.Add(new InvalidClaim(Claim, Message, Language, Code, Service));
						break;

					case "invalidPhoto":
						string FileName = XML.Attribute(E, "fileName");
						Message = XML.Attribute(E, "message");
						Code = XML.Attribute(E, "code");
						Service = XML.Attribute(E, "service");
						Language = XML.Attribute(E, "xml:lang");

						InvalidPhotos ??= new ChunkedList<InvalidPhoto>();
						InvalidPhotos.Add(new InvalidPhoto(FileName, Message, Language, Code, Service));
						break;

					case "error":
						ValidationErrorType Type = XML.Attribute(E, "type", ValidationErrorType.Client);
						Message = XML.Attribute(E, "message");
						Code = XML.Attribute(E, "code");
						Service = XML.Attribute(E, "service");
						Language = XML.Attribute(E, "xml:lang");

						ChunkedList<KeyValuePair<string, object>> Tags = null;

						foreach (XmlNode N2 in E.ChildNodes)
						{
							if (!(N2 is XmlElement E2))
								continue;

							if (E2.LocalName == "tag")
							{
								string TagName = XML.Attribute(E2, "name");
								string TagValue = XML.Attribute(E2, "value");
								string TagType = XML.Attribute(E2, "type");

								if (!XmppEventReceptor.TryParse(TagValue, TagType, out object TagValueParsed))
									TagValueParsed = TagValue;

								Tags ??= new ChunkedList<KeyValuePair<string, object>>();
								Tags.Add(new KeyValuePair<string, object>(TagName, TagValueParsed));
							}
						}

						ValidationErrors ??= new ChunkedList<ValidationError>();
						ValidationErrors.Add(new ValidationError(Type, Message, Language, Code, Service,
							Tags?.ToArray() ?? Array.Empty<KeyValuePair<string, object>>()));
						break;

					case "validatedClaim":
						Claim = XML.Attribute(E, "claim");
						Service = XML.Attribute(E, "service");

						ValidClaims ??= new ChunkedList<ValidClaim>();
						ValidClaims.Add(new ValidClaim(Claim, Service));
						break;

					case "validatedPhoto":
						FileName = XML.Attribute(E, "fileName");
						Service = XML.Attribute(E, "service");

						ValidPhotos ??= new ChunkedList<ValidPhoto>();
						ValidPhotos.Add(new ValidPhoto(FileName, Service));
						break;

					case "potentialClaim":
						Claim = XML.Attribute(E, "claim");
						string Value = XML.Attribute(E, "value");
						Service = XML.Attribute(E, "service");

						PotentialClaims ??= new ChunkedList<PotentialClaim>();
						PotentialClaims.Add(new PotentialClaim(Claim, Value, Service));
						break;

					case "unvalidatedClaim":
						Claim = XML.Attribute(E, "claim");

						UnvalidatedClaims ??= new ChunkedList<string>();
						UnvalidatedClaims.Add(Claim);
						break;

					case "unvalidatedPhoto":
						FileName = XML.Attribute(E, "fileName");

						UnvalidatedPhotos ??= new ChunkedList<string>();
						UnvalidatedPhotos.Add(FileName);
						break;
				}
			}

			e.InvalidClaims = InvalidClaims?.ToArray();
			e.InvalidPhotos = InvalidPhotos?.ToArray();
			e.ValidationErrors = ValidationErrors?.ToArray();
			e.ValidClaims = ValidClaims?.ToArray();
			e.ValidPhotos = ValidPhotos?.ToArray();
			e.PotentialClaims = PotentialClaims?.ToArray();
			e.UnvalidatedClaims = UnvalidatedClaims?.ToArray();
			e.UnvalidatedPhotos = UnvalidatedPhotos?.ToArray();
		}

		/// <summary>
		/// Adds an attachment to a legal identity with information about an identity review.
		/// </summary>
		/// <param name="e">Identity Review message event arguments.</param>
		/// <returns>Updated identity.</returns>
		private async Task<LegalIdentity> AddIdentityReviewAttachment(IdentityReviewEventArgs e)
		{
			string Xml = e.Content.OuterXml;
			byte[] Data = Encoding.UTF8.GetBytes(Xml.ToString());
			string FileName = "ApplicationReview.xml";
			string ContentType = XmlCodec.DefaultContentType + "; charset=utf-8";

			return await this.UploadLegalIdAttachmentAsync(e.LegalId, FileName, Data, ContentType);
		}

		#endregion

		#region Client Message

		private async Task ClientMessageEventHandler(object Sender, MessageEventArgs e)
		{
			string LegalId = XML.Attribute(e.Content, "id");

			if (!this.IsFromComponent(e.From) &&
				!await this.IsFromReviewer(e.From, (Review) => Review.ApplicationId == LegalId))
			{
				this.client.Warning("Client message discarded: Sender is not the legal component, nor asked to review the application: " +
					e.From + ".");
				return;
			}

			string Code = XML.Attribute(e.Content, "code");
			ValidationErrorType Type = XML.Attribute(e.Content, "type", ValidationErrorType.Client);
			ClientMessageEventArgs e2 = new ClientMessageEventArgs(e, LegalId, Code, Type);
			ParseValidationDetails(e.Content, e2);

			await this.ClientMessage.Raise(this, e2);
		}

		/// <summary>
		/// Event raised when a Client Message has been received, either from the legal component, or from someone
		/// the client has asked to review the application.
		/// </summary>
		public event EventHandlerAsync<ClientMessageEventArgs> ClientMessage;

		#endregion

		#region Validate Legal Identity

		/// <summary>
		/// Validates a legal identity.
		/// </summary>
		/// <param name="Identity">Legal identity to validate</param>
		/// <param name="Callback">Method to call when validation is completed</param>
		/// <param name="State">State object to pass to callback method.</param>
		public Task Validate(LegalIdentity Identity, EventHandlerAsync<IdentityValidationEventArgs> Callback, object State)
		{
			return this.Validate(Identity, true, true, Callback, State);
		}

		/// <summary>
		/// Validates a legal identity.
		/// </summary>
		/// <param name="Identity">Legal identity to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <param name="Callback">Method to call when validation is completed</param>
		/// <param name="State">State object to pass to callback method.</param>
		public Task Validate(LegalIdentity Identity, bool ValidateState, EventHandlerAsync<IdentityValidationEventArgs> Callback, object State)
		{
			return this.Validate(Identity, ValidateState, true, Callback, State);
		}

		/// <summary>
		/// Validates a legal identity.
		/// </summary>
		/// <param name="Identity">Legal identity to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <param name="ValidateAttachments">If attachments should be validated.</param>
		/// <param name="Callback">Method to call when validation is completed</param>
		/// <param name="State">State object to pass to callback method.</param>
		public async Task Validate(LegalIdentity Identity, bool ValidateState, bool ValidateAttachments,
			EventHandlerAsync<IdentityValidationEventArgs> Callback, object State)
		{
			if (Identity is null)
			{
				await this.ReturnStatus(IdentityStatus.IdentityUndefined, Callback, State);
				return;
			}

			if (ValidateState && Identity.State != IdentityState.Approved)
			{
				await this.ReturnStatus(IdentityStatus.NotApproved, Callback, State,
					new KeyValuePair<string, object>("State", Identity.State));
				return;
			}

			DateTime UtcNow = DateTime.UtcNow;

			if (UtcNow < Identity.From.ToUniversalTime())    // To avoid Time-zone problems
			{
				await this.ReturnStatus(IdentityStatus.NotValidYet, Callback, State,
					new KeyValuePair<string, object>("From", Identity.From));
				return;
			}

			if (UtcNow > Identity.To.ToUniversalTime())      // To avoid Time-zone problems
			{
				await this.ReturnStatus(IdentityStatus.NotValidAnymore, Callback, State,
					new KeyValuePair<string, object>("To", Identity.To));
				return;
			}

			if (string.IsNullOrEmpty(Identity.Provider))
			{
				await this.ReturnStatus(IdentityStatus.NoTrustProvider, Callback, State);
				return;
			}

			if (string.IsNullOrEmpty(Identity.ClientKeyName) ||
				Identity.ClientPubKey is null || Identity.ClientPubKey.Length == 0)
			{
				await this.ReturnStatus(IdentityStatus.NoClientPublicKey, Callback, State);
				return;
			}

			if (Identity.ClientSignature is null || Identity.ClientSignature.Length == 0)
			{
				await this.ReturnStatus(IdentityStatus.NoClientSignature, Callback, State);
				return;
			}

			StringBuilder Xml = new StringBuilder();
			Identity.Serialize(Xml, false, false, false, false, false, false, false);
			byte[] Data = Encoding.UTF8.GetBytes(Xml.ToString());

			bool? b = this.ValidateSignature(Identity, Data, Identity.ClientSignature);
			if (b.HasValue)
			{
				if (!b.Value)
				{
					await this.ReturnStatus(IdentityStatus.ClientSignatureInvalid, Callback, State,
						new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
						new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Identity.ClientSignature)),
						new KeyValuePair<string, object>("ClientKeyName", Identity.ClientKeyName),
						new KeyValuePair<string, object>("ClientPubKeyBase64", Convert.ToBase64String(Identity.ClientPubKey)));
					return;
				}
			}
			else
			{
				await this.ReturnStatus(IdentityStatus.ClientKeyNotRecognized, Callback, State,
					new KeyValuePair<string, object>("KeyName", Identity.ClientKeyName));
				return;
			}

			if (Identity.State == IdentityState.Approved && ValidateState &&
				ValidateAttachments && !(Identity.Attachments is null))
			{
				foreach (Attachment Attachment in Identity.Attachments)
				{
					if (string.IsNullOrEmpty(Attachment.Url))
					{
						await this.ReturnStatus(IdentityStatus.AttachmentLacksUrl, Callback, State,
							new KeyValuePair<string, object>("AttachmentId", Attachment.Id));
						return;
					}

					try
					{
						KeyValuePair<string, TemporaryFile> P = await this.GetAttachmentAsync(Attachment.Url, SignWith.LatestApprovedIdOrCurrentKeys, 30000);
						using TemporaryFile File = P.Value;

						if (P.Key != Attachment.ContentType)
						{
							await this.ReturnStatus(IdentityStatus.AttachmentInconsistency, Callback, State,
								new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
								new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
								new KeyValuePair<string, object>("ExpectedContentType", Attachment.ContentType),
								new KeyValuePair<string, object>("ContentType", P.Key));
							return;
						}

						File.Position = 0;

						b = this.ValidateSignature(Identity, File, Attachment.Signature);
						if (b.HasValue)
						{
							if (!b.Value)
							{
								await this.ReturnStatus(IdentityStatus.AttachmentSignatureInvalid, Callback, State,
									new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
									new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
									new KeyValuePair<string, object>("AttachmentSignatureBase64", Convert.ToBase64String(Attachment.Signature)));
								return;
							}
						}
						else
						{
							await this.ReturnStatus(IdentityStatus.ClientKeyNotRecognized, Callback, State,
								new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
								new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
								new KeyValuePair<string, object>("KeyName", Identity.ClientKeyName));
							return;
						}
					}
					catch (Exception ex)
					{
						this.client.Error("Attachment " + Attachment.Url + " is unavailable: " + ex.Message);
						await this.ReturnStatus(IdentityStatus.AttachmentUnavailable, Callback, State,
							new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
							new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
							new KeyValuePair<string, object>("Error", ex.Message));
						return;
					}
				}
			}

			if (Identity.ServerSignature is null || Identity.ServerSignature.Length == 0)
			{
				await this.ReturnStatus(IdentityStatus.NoProviderSignature, Callback, State);
				return;
			}

			Xml.Clear();
			Identity.Serialize(Xml, false, true, true, true, true, false, false);
			Data = Encoding.UTF8.GetBytes(Xml.ToString());

			bool HasOldPublicKey = this.publicKeys.TryGetRecord(Identity.Provider,
				Identity.Updated, out _);

			await this.GetServerPublicKey(Identity.Provider, Identity.Updated, async (Sender, e) =>
			{
				if (e.Ok && !(e.Key is null))
				{
					bool Valid = e.Key.Verify(Data, Identity.ServerSignature);

					if (Valid)
					{
						await this.ReturnStatus(IdentityStatus.Valid, Callback, State);
						return;
					}

					if (!HasOldPublicKey)
					{
						await this.ReturnStatus(IdentityStatus.ProviderSignatureInvalid, Callback, State,
							new KeyValuePair<string, object>("Provider", Identity.Provider),
							new KeyValuePair<string, object>("LocalName", e.Key.LocalName),
							new KeyValuePair<string, object>("Namespace", e.Key.Namespace),
							new KeyValuePair<string, object>("PublicKeyBase64", e.Key.PublicKeyBase64),
							new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
							new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Identity.ServerSignature)));
						return;
					}

					this.publicKeys.Remove(Identity.Provider);

					await this.GetServerPublicKey(Identity.Provider, Identity.Updated,
						(sender2, e2) =>
						{
							if (e2.Ok && !(e2.Key is null))
							{
								if (e.Key.Equals(e2.Key))
								{
									return this.ReturnStatus(IdentityStatus.ProviderSignatureInvalid, Callback, State,
										new KeyValuePair<string, object>("Provider", Identity.Provider),
										new KeyValuePair<string, object>("LocalName", e.Key.LocalName),
										new KeyValuePair<string, object>("Namespace", e.Key.Namespace),
										new KeyValuePair<string, object>("PublicKeyBase64", e.Key.PublicKeyBase64),
										new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
										new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Identity.ServerSignature)));
								}

								Valid = e2.Key.Verify(Data, Identity.ServerSignature);

								if (Valid)
									return this.ReturnStatus(IdentityStatus.Valid, Callback, State);
								else
								{
									return this.ReturnStatus(IdentityStatus.ProviderSignatureInvalid, Callback, State,
										new KeyValuePair<string, object>("Provider", Identity.Provider),
										new KeyValuePair<string, object>("LocalName", e2.Key.LocalName),
										new KeyValuePair<string, object>("Namespace", e2.Key.Namespace),
										new KeyValuePair<string, object>("PublicKeyBase64", e.Key.PublicKeyBase64),
										new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
										new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Identity.ServerSignature)));
								}
							}
							else
							{
								return this.ReturnStatus(IdentityStatus.NoProviderPublicKey, Callback, State,
									new KeyValuePair<string, object>("Provider", Identity.Provider));
							}

						}, State);
				}
				else if (e.StanzaError is RecipientUnavailableException)
				{
					await this.ReturnStatus(IdentityStatus.NoResponse, Callback, State,
						new KeyValuePair<string, object>("Provider", Identity.Provider));
				}
				else
				{
					await this.ReturnStatus(IdentityStatus.NoProviderPublicKey, Callback, State,
						new KeyValuePair<string, object>("Provider", Identity.Provider));
				}

			}, State);
		}

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="Identity">Legal identity used to create the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <returns>
		/// true = Signature is valid.
		/// false = Signature is invalid.
		/// null = Client key algorithm is unknown, and veracity of signature could not be established.
		/// </returns>
		public bool? ValidateSignature(LegalIdentity Identity, byte[] Data, byte[] Signature)
		{
			if (Identity.ClientKeyName.StartsWith("RSA") &&
				int.TryParse(Identity.ClientKeyName[3..], out int KeySize))
			{
				return RsaEndpoint.Verify(Data, Signature, KeySize, Identity.ClientPubKey);
			}
			else if (E2eEndpoint.TryGetEndpoint(Identity.ClientKeyName,
				GetE2eNamespace(Identity.Namespace), out IE2eEndpoint LocalKey) &&
				LocalKey is EllipticCurveEndpoint LocalEc)
			{
				return LocalEc.Verify(Data, Identity.ClientPubKey, Signature);
			}
			else
				return null;
		}

		internal static string GetE2eNamespace(string Namespace)
		{
			return Namespace.
				Replace(":iot:leg:id:", ":iot:e2e:").
				Replace("urn:ieee:", "urn:nf:");
		}

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="Identity">Legal identity used to create the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <returns>
		/// true = Signature is valid.
		/// false = Signature is invalid.
		/// null = Client key algorithm is unknown, and veracity of signature could not be established.
		/// </returns>
		public bool? ValidateSignature(LegalIdentity Identity, Stream Data, byte[] Signature)
		{
			if (Identity.ClientKeyName.StartsWith("RSA") &&
				int.TryParse(Identity.ClientKeyName[3..], out int KeySize))
			{
				return RsaEndpoint.Verify(Data, Signature, KeySize, Identity.ClientPubKey);
			}
			else if (E2eEndpoint.TryGetEndpoint(Identity.ClientKeyName,
				GetE2eNamespace(Identity.Namespace), out IE2eEndpoint LocalKey) &&
				LocalKey is EllipticCurveEndpoint LocalEc)
			{
				return LocalEc.Verify(Data, Identity.ClientPubKey, Signature);
			}
			else
				return null;
		}

		private async Task ReturnStatus(IdentityStatus Status, EventHandlerAsync<IdentityValidationEventArgs> Callback, object State,
			params KeyValuePair<string, object>[] Tags)
		{
			await Callback.Raise(this, new IdentityValidationEventArgs(Status, State, Tags));
		}

		/// <summary>
		/// Validates a legal identity.
		/// </summary>
		/// <param name="Identity">Legal identity to validate</param>
		/// <returns>Status of validation.</returns>
		public Task<IdentityValidationEventArgs> ValidateAsync(LegalIdentity Identity)
		{
			return this.ValidateAsync(Identity, true, true);
		}

		/// <summary>
		/// Validates a legal identity.
		/// </summary>
		/// <param name="Identity">Legal identity to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <returns>Status of validation.</returns>
		public Task<IdentityValidationEventArgs> ValidateAsync(LegalIdentity Identity, bool ValidateState)
		{
			return this.ValidateAsync(Identity, ValidateState, true);
		}

		/// <summary>
		/// Validates a legal identity.
		/// </summary>
		/// <param name="Identity">Legal identity to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <param name="ValidateAttachments">If attachments should be validated.</param>
		/// <returns>Status of validation.</returns>
		public async Task<IdentityValidationEventArgs> ValidateAsync(LegalIdentity Identity,
			bool ValidateState, bool ValidateAttachments)
		{
			TaskCompletionSource<IdentityValidationEventArgs> Result = new TaskCompletionSource<IdentityValidationEventArgs>();

			await this.Validate(Identity, ValidateState, ValidateAttachments, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;
			}, null);

			return await Result.Task;
		}

		#endregion

		#region Legal Identity update event

		private bool IsFromTrustProvider(string Id, string From)
		{
			int i = Id.IndexOf('@');
			if (i < 0)
				return false;

			Id = Id[(i + 1)..];

			i = From.IndexOf('@');
			if (i >= 0)
				return false;

			return (string.Equals(Id, From, StringComparison.OrdinalIgnoreCase) ||
				From.EndsWith("." + Id, StringComparison.OrdinalIgnoreCase));
		}

		/// <summary>
		/// Checks if an entity sent by a Trust Provider belongs to the Trust Provider sending it. The provider specified in the entity is 
		/// not sufficient, since it is written by the sender, and anyone can operate a Trust Provider.
		/// </summary>
		/// <param name="Id">ID of entity.</param>
		/// <param name="Provider">Trust Provider, as specified by the entity.</param>
		/// <param name="From">Bare JID of sender.</param>
		/// <returns>If the sender is the Trust Provider of the entity.</returns>
		private bool IsFromTrustProvider(string Id, string Provider, string From)
		{
			return
				!string.IsNullOrEmpty(Id) &&
				!string.IsNullOrEmpty(Provider) &&
				string.Equals(From, Provider, StringComparison.OrdinalIgnoreCase) &&
				this.IsFromTrustProvider(Id, From);
		}

		private async Task IdentityMessageHandler(object Sender, MessageEventArgs e)
		{
			LegalIdentity Identity = LegalIdentity.Parse(e.Content);

			if (!this.IsFromTrustProvider(Identity.Id, e.From))
			{
				this.client.Warning("Incoming identity message discarded: " + Identity.Id + " not from " + e.From + ".");
				return;
			}

			if (!string.Equals(e.FromBareJID, Identity.Provider, StringComparison.OrdinalIgnoreCase))
			{
				this.client.Warning("Incoming identity message discarded: Sender " + e.FromBareJID + " not equal to Trust Provider " + Identity.Provider + ".");
				return;
			}

			// Anyone can operate a Trust Provider, and let it issue a valid copy of an identity it has seen.

			if (!this.IsFromComponent(e.From) && !await this.IsKnownIdentity(Identity.Id))
			{
				this.client.Warning("Incoming identity message discarded: Sender is not the legal component, and " + Identity.Id +
					" is not known: " + e.From + ".");
				return;
			}

			IdentityValidationEventArgs e2 = await this.ValidateAsync(Identity, false);

			if (e2.Status != IdentityStatus.Valid)
			{
				this.client.Warning("Invalid legal identity received and discarded. Validation status: " + e2.Status.ToString());

				Log.Warning("Invalid legal identity received and discarded.", this.client.BareJID, e.From,
					new KeyValuePair<string, object>("Status", e2.Status));

				return;
			}

			await this.UpdateSettings(Identity);
			await this.IdentityUpdated.Raise(this, new LegalIdentityEventArgs(new IqResultEventArgs(e.Message, e.Id, e.To, e.From, e.Ok, null), Identity));
		}

		private Task UpdateSettings(LegalIdentity Identity)
		{
			return this.UpdateSettings(Identity, Identity?.ClientPubKey);
		}

		/// <summary>
		/// Checks if the client knows an identity from before. The client gets to know its identities when it applies for them, or
		/// asks for them. An application can be processed by another component than the one the client normally uses, and approved
		/// after the client has been restarted.
		/// </summary>
		/// <param name="LegalId">ID of identity.</param>
		/// <returns>If the identity is known.</returns>
		private async Task<bool> IsKnownIdentity(string LegalId)
		{
			return !(await Database.FindFirstIgnoreRest<LegalIdentityState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("LegalId", LegalId))) is null);
		}

		/// <summary>
		/// Checks if the private key of a legal identity is available. Private keys are required to be able to
		/// sign data, petitions and contracts.
		/// </summary>
		/// <param name="Identity">Legal Identity.</param>
		/// <returns>If the private key of the legal identity is available (and belongs to the Bare JID of the client).</returns>
		public Task<bool> HasPrivateKey(LegalIdentity Identity)
		{
			return this.HasPrivateKey(Identity.Id);
		}

		/// <summary>
		/// Checks if the private key of a legal identity is available. Private keys are required to be able to
		/// sign data, petitions and contracts.
		/// </summary>
		/// <param name="IdentityId">Identity string of Legal Identity.</param>
		/// <returns>If the private key of the legal identity is available (and belongs to the Bare JID of the client).</returns>
		public async Task<bool> HasPrivateKey(string IdentityId)
		{
			LegalIdentityState State = await Database.FindFirstIgnoreRest<LegalIdentityState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("LegalId", IdentityId)));

			using LoadedKey Key = await this.TryGetLegalIdentityEndpointAsync(State, true, false);

			return !(Key.Endpoint is null);
		}

		/// <summary>
		/// Gets the latest approved Legal ID.
		/// </summary>
		/// <returns>Legal ID, if found, null otherwise.</returns>
		public Task<string> GetLatestApprovedLegalId()
		{
			return this.GetLatestApprovedLegalId(null);
		}

		/// <summary>
		/// Gets the (latest) approved Legal ID whose public key matches <paramref name="PublicKey"/>.
		/// </summary>
		/// <param name="PublicKey">Public key</param>
		/// <returns>Legal ID, if found, null otherwise.</returns>
		public async Task<string> GetLatestApprovedLegalId(byte[] PublicKey)
		{
			string PublicKeyBase64 = PublicKey is null ? string.Empty : Convert.ToBase64String(PublicKey);

			foreach (LegalIdentityState State in await this.GetApprovedStates())
			{
				using LoadedKey Key = await this.TryGetLegalIdentityEndpointAsync(State, true, false);

				if (Key.Endpoint is null || State.PublicKey is null)
					continue;

				if (!(PublicKey is null) && Convert.ToBase64String(State.PublicKey) != PublicKeyBase64)
					continue;

				return State.LegalId;
			}

			return null;
		}

		/// <summary>
		/// Gets the approved identities of the client, latest first. Identities issued by the legal component of the client come before
		/// identities issued by others: Earlier versions accepted copies of the identity from anyone operating a Trust Provider.
		/// </summary>
		/// <returns>Approved identities.</returns>
		private async Task<List<LegalIdentityState>> GetApprovedStates()
		{
			List<LegalIdentityState> Own = new List<LegalIdentityState>();
			List<LegalIdentityState> Others = new List<LegalIdentityState>();

			foreach (LegalIdentityState State in await Database.Find<LegalIdentityState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("State", IdentityState.Approved)), "-Timestamp"))
			{
				if (!CaseInsensitiveString.IsNullOrEmpty(State.LegalId) &&
					!string.IsNullOrEmpty(this.componentAddress) &&
					this.IsFromTrustProvider(State.LegalId, this.componentAddress))
				{
					Own.Add(State);
				}
				else
					Others.Add(State);
			}

			Own.AddRange(Others);

			return Own;
		}

		private async Task<LoadedKey> GetLatestApprovedKey(bool ExceptionIfNone)
		{
			bool HaveStates = false;

			foreach (LegalIdentityState State in await this.GetApprovedStates())
			{
				HaveStates = true;

				LoadedKey Key = await this.TryGetLegalIdentityEndpointAsync(State, true, false);
				if (!(Key.Endpoint is null))
					return Key;

				Key.Dispose();
			}

			if (ExceptionIfNone)
			{
				if (HaveStates)
				{
					throw new Exception("Private keys are not available on this device (" + this.client.BareJID +
						"). Were they created on another device?");
				}
				else
					throw new Exception("No approved legal identity available on this device (" + this.client.BareJID + ").");
			}

			return new LoadedKey(null, false, DateTime.MinValue);
		}

		private async Task<LegalIdentityState> FindPreviewStateAsync(byte[] PublicKey, string LegalId)
		{
			if (PublicKey is null)
				return null;

			foreach (LegalIdentityState State in await Database.Find<LegalIdentityState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", this.client.BareJID),
				new FilterFieldEqualTo("State", IdentityState.Created))))
			{
				if (State.LegalId != LegalId && AreEqual(State.PublicKey, PublicKey))
					return State;
			}

			return null;
		}

		private async Task UpdateSettings(LegalIdentity Identity, byte[] PublicKey)
		{
			PublicKey ??= Identity?.ClientPubKey;

			if (!string.IsNullOrEmpty(Identity.Id))
			{
				LegalIdentityState StateObj = Types.Instantiate<LegalIdentityState>(false, Identity.Id);

				if (string.IsNullOrEmpty(StateObj.ObjectId))
				{
					LegalIdentityState StateObj2 = await Database.FindFirstDeleteRest<LegalIdentityState>(new FilterAnd(
						new FilterFieldEqualTo("BareJid", this.client.BareJID),
						new FilterFieldEqualTo("LegalId", Identity.Id)));

					if (StateObj2 is null)
					{
						StateObj2 = await this.FindPreviewStateAsync(PublicKey, Identity.Id);
						if (StateObj2 is null)
							StateObj.BareJid = this.client.BareJID;
						else
						{
							if (!string.IsNullOrEmpty(StateObj2.LegalId))
								Types.UnregisterSingleton(StateObj2, StateObj2.LegalId);

							StateObj2.LegalId = Identity.Id;
							Types.ReplaceSingleton(StateObj2, Identity.Id);
							StateObj = StateObj2;
						}
					}
					else
					{
						Types.ReplaceSingleton(StateObj2, Identity.Id);
						StateObj = StateObj2;
					}
				}

				DateTime Timestamp = Identity.Updated > Identity.Created ? Identity.Updated : Identity.Created;

				if (Timestamp > StateObj.Timestamp ||
					(StateObj.PublicKey is null && !(PublicKey is null)) ||
					(!StateObj.HasPrivateKey && !(PublicKey is null)) ||
					(string.IsNullOrEmpty(StateObj.KeyName) && !(PublicKey is null)) ||
					Identity.State > StateObj.State)
				{
					StateObj.State = Identity.State;
					StateObj.Timestamp = Timestamp;

					if (PublicKey is null)
					{
						switch (Identity.State)
						{
							case IdentityState.Compromised:
							case IdentityState.Obsoleted:
							case IdentityState.Rejected:
								StateObj.PublicKey = null;
								break;
						}
					}
					else
					{
						if (await this.LoadKeys(false))
						{
							IE2eEndpoint Endpoint = this.LocalEndpoint.FindLocalEndpoint(PublicKey);

							if (!(Endpoint is null))
								await this.SetLegalIdentityKeySnapshotAsync(StateObj, Endpoint);
							else
								StateObj.PublicKey = Clone(PublicKey);
						}
						else
							StateObj.PublicKey = Clone(PublicKey);
					}

					if (string.IsNullOrEmpty(StateObj.ObjectId))
						await Database.Insert(StateObj);
					else
						await Database.Update(StateObj);
				}
			}
		}

		/// <summary>
		/// Event raised whenever the legal identity has been updated by the server.
		/// The identity is validated before the event is raised. Invalid identities are discarded.
		/// </summary>
		public event EventHandlerAsync<LegalIdentityEventArgs> IdentityUpdated = null;

		#endregion

		#region Get Legal Identities

		/// <summary>
		/// Gets legal identities registered with the account.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetLegalIdentities(EventHandlerAsync<LegalIdentitiesEventArgs> Callback, object State)
		{
			return this.GetLegalIdentities(this.componentAddress, Callback, State);
		}

		/// <summary>
		/// Gets legal identities registered with the account.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identities are registered.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetLegalIdentities(string Address, EventHandlerAsync<LegalIdentitiesEventArgs> Callback, object State)
		{
			return this.client.SendIqGet(Address, "<getLegalIdentities xmlns=\"" + NamespaceLegalIdentitiesCurrent + "\"/>",
				this.IdentitiesResponse, new object[] { Callback, State });
		}

		private async Task IdentitiesResponse(object Sender, IqResultEventArgs e)
		{
			object[] P = (object[])e.State;
			EventHandlerAsync<LegalIdentitiesEventArgs> Callback = (EventHandlerAsync<LegalIdentitiesEventArgs>)P[0];
			LegalIdentity[] Identities = null;
			XmlElement E;

			if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identities")
			{
				List<LegalIdentity> IdentitiesList = new List<LegalIdentity>();

				foreach (XmlNode N in E.ChildNodes)
				{
					if (N is XmlElement E2 && E2.LocalName == "identity")
					{
						LegalIdentity Identity = LegalIdentity.Parse(E2);
						IdentitiesList.Add(Identity);

						try
						{
							await this.UpdateSettings(Identity);
						}
						catch (Exception ex)
						{
							Log.Exception(ex, Identity.Id);
						}
					}
				}

				Identities = IdentitiesList.ToArray();
			}
			else
				e.Ok = false;

			e.State = P[1];
			await Callback.Raise(this, new LegalIdentitiesEventArgs(e, Identities));
		}

		/// <summary>
		/// Gets legal identities registered with the account.
		/// </summary>
		/// <returns>Set of legal identities registered on the account.</returns>
		public Task<LegalIdentity[]> GetLegalIdentitiesAsync()
		{
			return this.GetLegalIdentitiesAsync(this.componentAddress);
		}

		/// <summary>
		/// Gets legal identities registered with the account.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identities are registered.</param>
		/// <returns>Set of legal identities registered on the account.</returns>
		public async Task<LegalIdentity[]> GetLegalIdentitiesAsync(string Address)
		{
			TaskCompletionSource<LegalIdentity[]> Result = new TaskCompletionSource<LegalIdentity[]>();

			await this.GetLegalIdentities(Address, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identities);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get legal identities."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Legal Identity

		/// <summary>
		/// Gets information about a legal identity given its ID.
		/// </summary>
		/// <param name="LegalIdentityId">ID of the legal identity to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetLegalIdentity(string LegalIdentityId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.GetLegalIdentity(this.GetTrustProvider(LegalIdentityId), LegalIdentityId, Callback, State);
		}

		/// <summary>
		/// Gets the trust provider hosting an entity with a given ID, in the form of LocalId@Provider.
		/// </summary>
		/// <param name="EntityId">ID, in the form of LocalId@Provider.</param>
		/// <returns>Provider</returns>
		public string GetTrustProvider(string EntityId)
		{
			int i = EntityId.IndexOf('@');
			if (i < 0)
				return this.componentAddress;
			else
				return EntityId[(i + 1)..];
		}

		/// <summary>
		/// Gets information about a legal identity given its ID.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalIdentityId">ID of the legal identity to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task GetLegalIdentity(string Address, string LegalIdentityId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.client.SendIqGet(Address, "<getLegalIdentity id=\"" + XML.Encode(LegalIdentityId) + "\" xmlns=\"" +
				NamespaceLegalIdentitiesCurrent + "\"/>", async (Sender, e) =>
			{
				LegalIdentity Identity = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identity")
					Identity = LegalIdentity.Parse(E);
				else
					e.Ok = false;

				await Callback.Raise(this, new LegalIdentityEventArgs(e, Identity));
			}, State);
		}

		/// <summary>
		/// Gets legal identity registered with the account.
		/// </summary>
		/// <param name="LegalIdentityId">ID of the legal identity to get.</param>
		/// <returns>Legal identity object corresponding to <paramref name="LegalIdentityId"/>.</returns>
		public Task<LegalIdentity> GetLegalIdentityAsync(string LegalIdentityId)
		{
			return this.GetLegalIdentityAsync(this.GetTrustProvider(LegalIdentityId), LegalIdentityId);
		}

		/// <summary>
		/// Gets legal identity registered with the account.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalIdentityId">ID of the legal identity to get.</param>
		/// <returns>Legal identity object corresponding to <paramref name="LegalIdentityId"/>.</returns>
		public async Task<LegalIdentity> GetLegalIdentityAsync(string Address, string LegalIdentityId)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.GetLegalIdentity(Address, LegalIdentityId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get legal identity."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Obsolete Legal Identity

		/// <summary>
		/// Obsoletes one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="LegalIdentityId">ID of the legal identity to obsolete.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task ObsoleteLegalIdentity(string LegalIdentityId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.ObsoleteLegalIdentity(this.GetTrustProvider(LegalIdentityId), LegalIdentityId, Callback, State);
		}

		/// <summary>
		/// Obsoletes one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalIdentityId">ID of the legal identity to obsolete.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task ObsoleteLegalIdentity(string Address, string LegalIdentityId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			this.AssertAllowed();

			return this.client.SendIqSet(Address, "<obsoleteLegalIdentity id=\"" + XML.Encode(LegalIdentityId) + "\" xmlns=\"" +
				NamespaceLegalIdentitiesCurrent + "\"/>", async (Sender, e) =>
				{
					LegalIdentity Identity = null;
					XmlElement E;

					if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identity")
					{
						Identity = LegalIdentity.Parse(E);
						await this.UpdateSettings(Identity);
					}
					else
						e.Ok = false;

					await Callback.Raise(this, new LegalIdentityEventArgs(e, Identity));
				}, State);
		}

		/// <summary>
		/// Obsoletes one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="LegalIdentityId">ID of the legal identity to obsolete.</param>
		/// <returns>Legal identity object corresponding to <paramref name="LegalIdentityId"/>.</returns>
		public Task<LegalIdentity> ObsoleteLegalIdentityAsync(string LegalIdentityId)
		{
			return this.ObsoleteLegalIdentityAsync(this.GetTrustProvider(LegalIdentityId), LegalIdentityId);
		}

		/// <summary>
		/// Obsoletes one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalIdentityId">ID of the legal identity to obsolete.</param>
		/// <returns>Legal identity object corresponding to <paramref name="LegalIdentityId"/>.</returns>
		public async Task<LegalIdentity> ObsoleteLegalIdentityAsync(string Address, string LegalIdentityId)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.ObsoleteLegalIdentity(Address, LegalIdentityId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to obsolete legal identity."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Compromised Legal Identity

		/// <summary>
		/// Reports as Compromised one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="LegalIdentityId">ID of the legal identity to compromise.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task CompromisedLegalIdentity(string LegalIdentityId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.CompromisedLegalIdentity(this.GetTrustProvider(LegalIdentityId), LegalIdentityId, Callback, State);
		}

		/// <summary>
		/// Reports as Compromised one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalIdentityId">ID of the legal identity to compromise.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task CompromisedLegalIdentity(string Address, string LegalIdentityId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			this.AssertAllowed();

			return this.client.SendIqSet(Address, "<compromisedLegalIdentity id=\"" + XML.Encode(LegalIdentityId) + "\" xmlns=\"" +
				NamespaceLegalIdentitiesCurrent + "\"/>", async (Sender, e) =>
				{
					LegalIdentity Identity = null;
					XmlElement E;

					if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identity")
					{
						Identity = LegalIdentity.Parse(E);
						await this.UpdateSettings(Identity);
					}
					else
						e.Ok = false;

					await Callback.Raise(this, new LegalIdentityEventArgs(e, Identity));
				}, State);
		}

		/// <summary>
		/// Reports as Compromised one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="LegalIdentityId">ID of the legal identity to compromise.</param>
		/// <returns>Legal identity object corresponding to <paramref name="LegalIdentityId"/>.</returns>
		public Task<LegalIdentity> CompromisedLegalIdentityAsync(string LegalIdentityId)
		{
			return this.CompromisedLegalIdentityAsync(this.GetTrustProvider(LegalIdentityId), LegalIdentityId);
		}

		/// <summary>
		/// Reports as Compromised one of the legal identities of the account, given its ID.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalIdentityId">ID of the legal identity to compromise.</param>
		/// <returns>Legal identity object corresponding to <paramref name="LegalIdentityId"/>.</returns>
		public async Task<LegalIdentity> CompromisedLegalIdentityAsync(string Address, string LegalIdentityId)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.CompromisedLegalIdentity(Address, LegalIdentityId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to compromise legal identity."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Signatures

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <exception cref="SecurityException">If the data is the login to a server that hosts attachments.</exception>
		public Task Sign(byte[] Data, SignWith SignWith, EventHandlerAsync<SignatureEventArgs> Callback, object State)
		{
			return this.Sign(this.componentAddress, Data, SignWith, Callback, State);
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		/// <exception cref="SecurityException">If the data is the login to a server that hosts attachments.</exception>
		public Task Sign(string Address, byte[] Data, SignWith SignWith, EventHandlerAsync<SignatureEventArgs> Callback, object State)
		{
			return this.Sign(Address, Data, SignWith, false, Callback, State);
		}

		private async Task Sign(string Address, byte[] Data, SignWith SignWith, bool IsLogin, EventHandlerAsync<SignatureEventArgs> Callback, object State)
		{
			this.AssertAllowed();

			// Whoever sends a petition chooses what the user is asked to sign. It must not be possible to use the signature to log in as the user.

			if (!IsLogin && NeuroFoundationSign.IsOriginSupported(Data))
				throw new SecurityException("The data to sign is a login to a server that hosts attachments. Nothing was signed.");

			byte[] Signature = null;
			LoadedKey KeyInfo = SignWith switch
			{
				SignWith.CurrentKeys => new LoadedKey(null, false, DateTime.MinValue),
				SignWith.LatestApprovedId => await this.GetLatestApprovedKey(true),
				_ => await this.GetLatestApprovedKey(false),
			};
			IE2eEndpoint Key = KeyInfo.Endpoint;

			if (Key is null)
			{
				KeyInfo.Dispose();

				await this.GetMatchingLocalKey(Address, async (Sender, e) =>
				{
					if (e.Ok)
						Signature = e.Key.Sign(Data);

					await Callback.Raise(this, new SignatureEventArgs(e, Signature));

				}, State);
			}
			else
			{
				using (KeyInfo)
				{
					Signature = Key.Sign(Data);

					await Callback.Raise(this, new SignatureEventArgs(Key, Signature,
						State, KeyInfo.Timestamp));
				}
			}
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <returns>Digital signature.</returns>
		/// <exception cref="SecurityException">If the data is the login to a server that hosts attachments.</exception>
		public Task<byte[]> SignAsync(byte[] Data, SignWith SignWith)
		{
			return this.SignAsync(this.componentAddress, Data, SignWith);
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <returns>Digital signature.</returns>
		/// <exception cref="SecurityException">If the data is the login to a server that hosts attachments.</exception>
		public Task<byte[]> SignAsync(string Address, byte[] Data, SignWith SignWith)
		{
			return this.SignAsync(Address, Data, SignWith, false);
		}

		private async Task<byte[]> SignAsync(string Address, byte[] Data, SignWith SignWith, bool IsLogin)
		{
			TaskCompletionSource<byte[]> Result = new TaskCompletionSource<byte[]>();

			await this.Sign(Address, Data, SignWith, IsLogin, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Signature);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to sign data."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task Sign(Stream Data, SignWith SignWith, EventHandlerAsync<SignatureEventArgs> Callback, object State)
		{
			return this.Sign(this.componentAddress, Data, SignWith, Callback, State);
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public async Task Sign(string Address, Stream Data, SignWith SignWith, EventHandlerAsync<SignatureEventArgs> Callback, object State)
		{
			this.AssertAllowed();

			LoadedKey KeyInfo = SignWith == SignWith.CurrentKeys ?
				new LoadedKey(null, false, DateTime.MinValue)
				: await this.GetLatestApprovedKey(true);
			IE2eEndpoint Key = KeyInfo.Endpoint;
			byte[] Signature = null;

			if (Key is null)
			{
				KeyInfo.Dispose();

				await this.GetMatchingLocalKey(Address, async (Sender, e) =>
				{
					if (e.Ok)
						Signature = e.Key.Sign(Data);

					await Callback.Raise(this, new SignatureEventArgs(e, Signature));

				}, State);
			}
			else
			{
				using (KeyInfo)
				{
					Signature = Key.Sign(Data);

					await Callback.Raise(this, new SignatureEventArgs(Key, Signature,
						State, KeyInfo.Timestamp));
				}
			}
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <returns>Digital signature.</returns>
		public Task<byte[]> SignAsync(Stream Data, SignWith SignWith)
		{
			return this.SignAsync(this.componentAddress, Data, SignWith);
		}

		/// <summary>
		/// Signs binary data with the corresponding private key.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <returns>Digital signature.</returns>
		public async Task<byte[]> SignAsync(string Address, Stream Data, SignWith SignWith)
		{
			TaskCompletionSource<byte[]> Result = new TaskCompletionSource<byte[]>();

			await this.Sign(Address, Data, SignWith, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Signature);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to sign data."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Validating Signatures

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="LegalId">Legal identity used to create the signature. If empty, current approved legal identities will be used to validate the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public Task ValidateSignature(string LegalId, byte[] Data, byte[] Signature, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.ValidateSignature(this.GetTrustProvider(LegalId), LegalId, Data, Signature, Callback, State);
		}

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalId">Legal identity used to create the signature. If empty, current approved legal identities will be used to validate the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to <paramref name="Callback"/>.</param>
		public async Task ValidateSignature(string Address, string LegalId, byte[] Data, byte[] Signature,
			EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			EventHandlerAsync<ValidateSignatureEventArgs> h = ValidateLocalSignature;
			if (!(h is null))
			{
				ValidateSignatureEventArgs e = new ValidateSignatureEventArgs(LegalId, Data, Signature);
				await h.Raise(this, e, false);

				if (e.Valid.HasValue)
				{
					if (!(Callback is null))
					{
						XmlDocument Doc = new XmlDocument();
						XmlElement Empty = Doc.CreateElement("Local");

						IqResultEventArgs e0 = new IqResultEventArgs(Empty, string.Empty, string.Empty, string.Empty, true, State)
						{
							Ok = e.Valid.Value
						};
						LegalIdentityEventArgs e2 = new LegalIdentityEventArgs(e0, e.Valid.Value ? e.Identity : null);
						await Callback.Raise(this, e2);
					}

					return;
				}
			}

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<validateSignature data=\"");
			Xml.Append(Convert.ToBase64String(Data));

			if (!string.IsNullOrEmpty(LegalId))
			{
				Xml.Append("\" id=\"");
				Xml.Append(XML.Encode(LegalId));
			}

			Xml.Append("\" s=\"");
			Xml.Append(Convert.ToBase64String(Signature));

			Xml.Append("\" xmlns=\"");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("\"/>");

			await this.client.SendIqGet(Address, Xml.ToString(), async (Sender, e) =>
			{
				LegalIdentity Identity = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identity")
					Identity = LegalIdentity.Parse(E);
				else
					e.Ok = false;

				await Callback.Raise(this, new LegalIdentityEventArgs(e, Identity));
			}, State);
		}

		/// <summary>
		/// Event raised when a signature is to be validate. Allows a local implementation to
		/// validate local signatures.
		/// </summary>
		public static event EventHandlerAsync<ValidateSignatureEventArgs> ValidateLocalSignature = null;

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="LegalId">Legal identity used to create the signature. If empty, current approved legal identities will be used to validate the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <returns>Legal identity object.</returns>
		public Task<LegalIdentity> ValidateSignatureAsync(string LegalId, byte[] Data, byte[] Signature)
		{
			return this.ValidateSignatureAsync(this.GetTrustProvider(LegalId), LegalId, Data, Signature);
		}

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalId">Legal identity used to create the signature. If empty, current approved legal identities will be used to validate the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <returns>Legal identity object.</returns>
		public async Task<LegalIdentity> ValidateSignatureAsync(string Address, string LegalId, byte[] Data, byte[] Signature)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.ValidateSignature(Address, LegalId, Data, Signature, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to verify signature."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="LegalId">Legal identity used to create the signature. If empty, current approved legal identities will be used to validate the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <returns>Legal identity object, or Exception object.</returns>
		public Task<KeyValuePair<LegalIdentity, Exception>> ValidateSignatureAsyncEx(string LegalId, byte[] Data, byte[] Signature)
		{
			return this.ValidateSignatureAsyncEx(this.GetTrustProvider(LegalId), LegalId, Data, Signature);
		}

		/// <summary>
		/// Validates a signature of binary data.
		/// </summary>
		/// <param name="Address">Address of entity on which the legal identity are registered.</param>
		/// <param name="LegalId">Legal identity used to create the signature. If empty, current approved legal identities will be used to validate the signature.</param>
		/// <param name="Data">Binary data to sign.</param>
		/// <param name="Signature">Digital signature of data</param>
		/// <returns>Legal identity object, or Exception object.</returns>
		public async Task<KeyValuePair<LegalIdentity, Exception>> ValidateSignatureAsyncEx(string Address, string LegalId, byte[] Data, byte[] Signature)
		{
			TaskCompletionSource<KeyValuePair<LegalIdentity, Exception>> Result = new TaskCompletionSource<KeyValuePair<LegalIdentity, Exception>>();

			await this.ValidateSignature(Address, LegalId, Data, Signature, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(new KeyValuePair<LegalIdentity, Exception>(e.Identity, null));
				else
					Result.TrySetResult(new KeyValuePair<LegalIdentity, Exception>(null, e.StanzaError ?? new Exception("Unable to verify signature.")));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Trust Chain

		/// <summary>
		/// Gets the trust chain from the current domain. The trust chain is a list of domains, each
		/// one the parent of the following, starting from the trust anchor (root) and ending
		/// with the domain itself.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetTrustChain(EventHandlerAsync<TrustChainEventArgs> Callback, object State)
		{
			return this.GetTrustChain(this.client.Domain, Callback, State);
		}

		/// <summary>
		/// Gets the trust chain from a domain. The trust chain is a list of domains, each
		/// one the parent of the following, starting from the trust anchor (root) and ending
		/// with the domain itself.
		/// </summary>
		/// <param name="Domain">Domain of broker whose trust chain is requested.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public async Task GetTrustChain(string Domain, EventHandlerAsync<TrustChainEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getTrustChain xmlns=\"");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("\"/>");

			await this.client.SendIqGet(Domain, Xml.ToString(), async (Sender, e) =>
			{
				ChunkedList<string> Brokers = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "trustChain")
				{
					Brokers = new ChunkedList<string>();

					foreach (XmlNode N in E.ChildNodes)
					{
						if (N is XmlElement E2 &&
							E2.LocalName == "broker" &&
							IsNamespaceLegalIdentity(E2.NamespaceURI))
						{
							Brokers.Add(XML.Attribute(E2, "domain"));
						}
					}
				}
				else
					e.Ok = false;

				await Callback.Raise(this, new TrustChainEventArgs(e, Brokers?.ToArray()));
			}, State);
		}

		/// <summary>
		/// Gets the trust chain from the current domain. The trust chain is a list of domains, each
		/// one the parent of the following, starting from the trust anchor (root) and ending
		/// with the domain itself.
		/// </summary>
		/// <returns>Trust chain of domains.</returns>
		public Task<string[]> GetTrustChainAsync()
		{
			return this.GetTrustChainAsync(this.client.Domain);
		}

		/// <summary>
		/// Gets the trust chain from a domain. The trust chain is a list of domains, each
		/// one the parent of the following, starting from the trust anchor (root) and ending
		/// with the domain itself.
		/// </summary>
		/// <param name="Domain">Domain of broker whose trust chain is requested.</param>
		/// <returns>Trust chain of domains.</returns>
		public async Task<string[]> GetTrustChainAsync(string Domain)
		{
			TaskCompletionSource<string[]> Result = new TaskCompletionSource<string[]>();

			await this.GetTrustChain(Domain, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Domains);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get the trust chain of domains from " + Domain + "."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Create Contract

		/// <summary>
		/// Creates a new contract.
		/// </summary>
		/// <param name="ForMachines">Machine-readable content.</param>
		/// <param name="ForHumans">Human-readable localized content. Provide one object for each language supported by the contract.</param>
		/// <param name="Roles">Roles defined in contract.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task CreateContract(XmlElement ForMachines, HumanReadableText[] ForHumans, Role[] Roles,
			Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility, ContractParts PartsMode, Duration? Duration,
			Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter, DateTime? SignBefore, bool CanActAsTemplate,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.CreateContract(this.componentAddress, ForMachines, ForHumans, Roles, Parts, Parameters, Visibility, PartsMode,
				Duration, ArchiveRequired, ArchiveOptional, SignAfter, SignBefore, CanActAsTemplate, Callback, State);
		}

		/// <summary>
		/// Creates a new contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ForMachines">Machine-readable content.</param>
		/// <param name="ForHumans">Human-readable localized content. Provide one object for each language supported by the contract.</param>
		/// <param name="Roles">Roles defined in contract.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task CreateContract(string Address, XmlElement ForMachines, HumanReadableText[] ForHumans, Role[] Roles,
			Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility, ContractParts PartsMode, Duration? Duration,
			Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter, DateTime? SignBefore, bool CanActAsTemplate,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.CreateContract(Address, ForMachines, ForHumans, Roles, Parts, Parameters,
				Visibility, PartsMode, Duration, ArchiveRequired, ArchiveOptional, SignAfter,
				SignBefore, CanActAsTemplate, null, Callback, State);
		}

		/// <summary>
		/// Creates a new contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ForMachines">Machine-readable content.</param>
		/// <param name="ForHumans">Human-readable localized content. Provide one object for each language supported by the contract.</param>
		/// <param name="Roles">Roles defined in contract.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <param name="Algorithm">Algorithm to use for encrypting values.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task CreateContract(string Address, XmlElement ForMachines, HumanReadableText[] ForHumans, Role[] Roles,
			Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility, ContractParts PartsMode, Duration? Duration,
			Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter, DateTime? SignBefore, bool CanActAsTemplate,
			IParameterEncryptionAlgorithm Algorithm, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<createContract xmlns=\"");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("\">");

			Contract Contract = new Contract()
			{
				Namespace = NamespaceSmartContractsCurrent,
				ForMachines = ForMachines,
				ForHumans = ForHumans,
				Roles = Roles,
				Parts = Parts,
				Parameters = Parameters,
				Visibility = Visibility,
				PartsMode = PartsMode,
				Duration = Duration,
				ArchiveRequired = ArchiveRequired,
				ArchiveOptional = ArchiveOptional,
				SignAfter = SignAfter,
				SignBefore = SignBefore,
				CanActAsTemplate = CanActAsTemplate
			};

			byte[] Nonce = Guid.NewGuid().ToByteArray();
			string NonceStr = Convert.ToBase64String(Nonce);
			SymmetricCipherAlgorithms EncryptionAlgorithm = Algorithm?.Algorithm ?? this.preferredEncryptionAlgorithm;

			if (Contract.HasEncryptedParameters)
			{
				Algorithm ??= await ParameterEncryptionAlgorithm.Create(EncryptionAlgorithm, this);

				Contract.EncryptEncryptedParameters(this.client.BareJID, Algorithm);
			}

			Contract.Serialize(Xml, false, false, false, false, false, false, false);

			if (Contract.HasTransientParameters)
			{
				Xml.Append("<transient>");

				foreach (Parameter Parameter in Contract.Parameters)
				{
					if (Parameter.Protection == ProtectionLevel.Transient)
					{
						Parameter.Protection = ProtectionLevel.Normal;
						Parameter.Serialize(Xml, true);
						Parameter.Protection = ProtectionLevel.Transient;
					}
				}

				Xml.Append("</transient>");
			}

			Xml.Append("</createContract>");

			await this.client.SendIqSet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State, Contract.HasEncryptedParameters, Algorithm?.Algorithm, Algorithm?.Key });
		}

		private async Task ContractResponse(object Sender, IqResultEventArgs e)
		{
			object[] P = (object[])e.State;
			EventHandlerAsync<SmartContractEventArgs> Callback = (EventHandlerAsync<SmartContractEventArgs>)P[0];
			Contract Contract = null;
			XmlElement E;

			if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "contract")
			{
				ParsedContract Parsed = await Contract.Parse(E, this, false);
				Contract = Parsed?.Contract;
				if (Contract is null)
					e.Ok = false;
				else if (Contract.HasEncryptedParameters)
				{
					string CreatorJid = this.client.BareJID;

					if (P.Length >= 5 &&
						P[2] is bool HasEncryptedParameters &&
						HasEncryptedParameters &&
						P[3] is SymmetricCipherAlgorithms Algorithm &&
						P[4] is byte[] Key)
					{
						await this.SaveContractSharedSecret(Contract.ContractId,
							CreatorJid, Key, Algorithm, false);
					}
					else
					{
						Tuple<SymmetricCipherAlgorithms, string, byte[]> T = await this.TryLoadContractSharedSecret(Contract.ContractId);

						if (HasEncryptedParameters = !(T is null))
						{
							Algorithm = T.Item1;
							CreatorJid = T.Item2;
							Key = T.Item3;
						}
						else
						{
							Algorithm = this.preferredEncryptionAlgorithm;
							Key = null;
						}
					}

					if (HasEncryptedParameters)
					{
						IParameterEncryptionAlgorithm AlgorithmInstance = await ParameterEncryptionAlgorithm.Create(
							Contract.ContractId, Algorithm, this, CreatorJid, Key);

						Contract.DecryptEncryptedParameters(CreatorJid, AlgorithmInstance);
					}
				}
			}
			else
				e.Ok = false;

			e.State = P[1];
			await Callback.Raise(this, new SmartContractEventArgs(e, Contract));
		}

		/// <summary>
		/// Creates a new contract.
		/// </summary>
		/// <param name="ForMachines">Machine-readable content.</param>
		/// <param name="ForHumans">Human-readable localized content. Provide one object for each language supported by the contract.</param>
		/// <param name="Roles">Roles defined in contract.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <returns>Contract.</returns>
		public Task<Contract> CreateContractAsync(XmlElement ForMachines, HumanReadableText[] ForHumans, Role[] Roles,
			Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility, ContractParts PartsMode, Duration? Duration,
			Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter, DateTime? SignBefore, bool CanActAsTemplate)
		{
			return this.CreateContractAsync(this.componentAddress, ForMachines, ForHumans, Roles, Parts, Parameters, Visibility,
				PartsMode, Duration, ArchiveRequired, ArchiveOptional, SignAfter, SignBefore, CanActAsTemplate);
		}

		/// <summary>
		/// Creates a new contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ForMachines">Machine-readable content.</param>
		/// <param name="ForHumans">Human-readable localized content. Provide one object for each language supported by the contract.</param>
		/// <param name="Roles">Roles defined in contract.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <returns>Contract.</returns>
		public async Task<Contract> CreateContractAsync(string Address, XmlElement ForMachines, HumanReadableText[] ForHumans, Role[] Roles,
			Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility, ContractParts PartsMode, Duration? Duration,
			Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter, DateTime? SignBefore, bool CanActAsTemplate)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.CreateContract(Address, ForMachines, ForHumans, Roles, Parts, Parameters, Visibility, PartsMode, Duration,
				ArchiveRequired, ArchiveOptional, SignAfter, SignBefore, CanActAsTemplate, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to create the contract."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Create Contract From Template

		/// <summary>
		/// Creates a new contract from a template.
		/// </summary>
		/// <param name="TemplateId">ID of contract to be used as a template.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task CreateContract(string TemplateId, Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility,
			ContractParts PartsMode, Duration? Duration, Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter,
			DateTime? SignBefore, bool CanActAsTemplate, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.CreateContract(this.componentAddress, TemplateId, Parts, Parameters, Visibility, PartsMode, Duration,
				ArchiveRequired, ArchiveOptional, SignAfter, SignBefore, CanActAsTemplate, null, Callback, State);
		}

		/// <summary>
		/// Creates a new contract from a template.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="TemplateId">ID of contract to be used as a template.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task CreateContract(string Address, string TemplateId, Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility,
			ContractParts PartsMode, Duration? Duration, Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter,
			DateTime? SignBefore, bool CanActAsTemplate, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.CreateContract(Address, TemplateId, Parts, Parameters, Visibility,
				PartsMode, Duration, ArchiveRequired, ArchiveOptional, SignAfter,
				SignBefore, CanActAsTemplate, null, Callback, State);
		}


		/// <summary>
		/// Creates a new contract from a template.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="TemplateId">ID of contract to be used as a template.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <param name="Algorithm">Algorithm to use for encrypting values.</param>
		/// <param name="Callback">Method to call when registration response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task CreateContract(string Address, string TemplateId, Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility,
			ContractParts PartsMode, Duration? Duration, Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter,
			DateTime? SignBefore, bool CanActAsTemplate, IParameterEncryptionAlgorithm Algorithm,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();
			uint i, c = (uint)(Parameters?.Length ?? 0);
			bool HasEncryptedParameters = false;

			for (i = 0; i < c; i++)
			{
				Parameter P = Parameters[i];

				if (P.Protection == ProtectionLevel.Encrypted)
				{
					HasEncryptedParameters = true;
					break;
				}
			}

			byte[] Nonce = Guid.NewGuid().ToByteArray();
			string NonceStr = Convert.ToBase64String(Nonce);
			SymmetricCipherAlgorithms EncryptionAlgorithm = Algorithm?.Algorithm ?? this.preferredEncryptionAlgorithm;

			if (HasEncryptedParameters)
			{
				Algorithm ??= await ParameterEncryptionAlgorithm.Create(EncryptionAlgorithm, this);

				for (i = 0; i < c; i++)
				{
					Parameter P = Parameters[i];

					if (P.Protection == ProtectionLevel.Encrypted && P.ProtectedValue is null)
						P.ProtectedValue = Algorithm.Encrypt(P.Name, P.ParameterType, i, this.client.BareJID, Nonce, P.ObjectValue is null ? null : P.StringValue);
				}
			}

			Xml.Append("<createContract xmlns=\"");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("\"><template archiveOpt=\"");
			Xml.Append(ArchiveOptional.ToString());
			Xml.Append("\" archiveReq=\"");
			Xml.Append(ArchiveRequired.ToString());
			Xml.Append("\" canActAsTemplate=\"");
			Xml.Append(CommonTypes.Encode(CanActAsTemplate));
			Xml.Append("\" duration=\"");
			Xml.Append(Duration.ToString());
			Xml.Append("\" id=\"");
			Xml.Append(XML.Encode(TemplateId));
			Xml.Append("\" nonce=\"");
			Xml.Append(NonceStr);
			Xml.Append('"');

			if (SignAfter.HasValue && SignAfter > DateTime.MinValue)
			{
				Xml.Append(" signAfter=\"");
				Xml.Append(XML.Encode(SignAfter.Value));
				Xml.Append('"');
			}

			if (SignBefore.HasValue && SignBefore < DateTime.MaxValue)
			{
				Xml.Append(" signBefore=\"");
				Xml.Append(XML.Encode(SignBefore.Value));
				Xml.Append('"');
			}

			Xml.Append(" visibility=\"");
			Xml.Append(Visibility.ToString());
			Xml.Append("\"><parts>");

			switch (PartsMode)
			{
				case ContractParts.Open:
					Xml.Append("<open/>");
					break;

				case ContractParts.TemplateOnly:
					Xml.Append("<templateOnly/>");
					break;

				case ContractParts.ExplicitlyDefined:
					if (!(Parts is null))
					{
						foreach (Part Part in Parts)
						{
							Xml.Append("<part legalId=\"");
							Xml.Append(XML.Encode(Part.LegalId));
							Xml.Append("\" role=\"");
							Xml.Append(XML.Encode(Part.Role));
							Xml.Append("\"/>");
						}
					}
					break;
			}

			Xml.Append("</parts>");

			LinkedList<Parameter> TransientParameters = null;

			if (!(Parameters is null) && Parameters.Length > 0)
			{
				Xml.Append("<parameters>");

				foreach (Parameter Parameter in Parameters)
				{
					if (Parameter.Protection == ProtectionLevel.Transient)
					{
						Parameter.ProtectedValue ??= Guid.NewGuid().ToByteArray();

						TransientParameters ??= new LinkedList<Parameter>();
						TransientParameters.AddLast(Parameter);
					}

					Parameter.Serialize(Xml, true);
				}

				Xml.Append("</parameters>");
			}

			Xml.Append("</template>");

			if (!(TransientParameters is null))
			{
				Xml.Append("<transient>");

				foreach (Parameter Parameter in TransientParameters)
				{
					Parameter.Protection = ProtectionLevel.Normal;
					Parameter.Serialize(Xml, true);
					Parameter.Protection = ProtectionLevel.Transient;
				}

				Xml.Append("</transient>");
			}

			Xml.Append("</createContract>");

			await this.client.SendIqSet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State, HasEncryptedParameters, Algorithm?.Algorithm, Algorithm?.Key });
		}

		/// <summary>
		/// Creates a new contract from a template.
		/// </summary>
		/// <param name="TemplateId">ID of contract to be used as a template.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <returns>Contract.</returns>
		public Task<Contract> CreateContractAsync(string TemplateId, Part[] Parts, Parameter[] Parameters, ContractVisibility Visibility,
			ContractParts PartsMode, Duration? Duration, Duration? ArchiveRequired, Duration? ArchiveOptional, DateTime? SignAfter,
			DateTime? SignBefore, bool CanActAsTemplate)
		{
			return this.CreateContractAsync(this.componentAddress, TemplateId, Parts, Parameters, Visibility,
				PartsMode, Duration, ArchiveRequired, ArchiveOptional, SignAfter, SignBefore, CanActAsTemplate);
		}

		/// <summary>
		/// Creates a new contract from a template.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="TemplateId">ID of contract to be used as a template.</param>
		/// <param name="Parts">Parts defined in contract. Can be empty or null, if creating an open contract or a template.</param>
		/// <param name="Parameters">Any contractual parameters defined for the contract.</param>
		/// <param name="Visibility">Visibility of the contract.</param>
		/// <param name="PartsMode">How parts are defined in the contract. If equal to <see cref="ContractParts.ExplicitlyDefined"/>,
		/// then the explicitly defined parts must be provided in <paramref name="Parts"/>.</param>
		/// <param name="Duration">Duration of the contract, once signed.</param>
		/// <param name="ArchiveRequired">Required archivation duration, after signed contract has become obsolete.</param>
		/// <param name="ArchiveOptional">Optional archivation duration, after required archivation duration has elapsed.</param>
		/// <param name="SignAfter">Signatures will only be accepted after this point in time, if provided.</param>
		/// <param name="SignBefore">Signatures will only be accepted until this point in time, if provided.</param>
		/// <param name="CanActAsTemplate">If the contract can act as a template.</param>
		/// <returns>Contract.</returns>
		public async Task<Contract> CreateContractAsync(string Address, string TemplateId, Part[] Parts, Parameter[] Parameters,
			ContractVisibility Visibility, ContractParts PartsMode, Duration? Duration, Duration? ArchiveRequired, Duration? ArchiveOptional,
			DateTime? SignAfter, DateTime? SignBefore, bool CanActAsTemplate)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.CreateContract(Address, TemplateId, Parts, Parameters, Visibility, PartsMode, Duration,
				ArchiveRequired, ArchiveOptional, SignAfter, SignBefore, CanActAsTemplate, (Sender, e) =>
				{
					if (e.Ok)
						Result.TrySetResult(e.Contract);
					else
						Result.TrySetException(e.StanzaError ?? new Exception("Unable to create the contract."));

					return Task.CompletedTask;

				}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Created Contract References

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContractReferences(EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			return this.GetCreatedContractReferences(this.componentAddress, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContractReferences(string Address, EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			return this.GetCreatedContractReferences(Address, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContractReferences(int Offset, int MaxCount, EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			return this.GetCreatedContractReferences(this.componentAddress, Offset, MaxCount, Callback, State);
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContractReferences(string Address, int Offset, int MaxCount, EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			if (Offset < 0)
				throw new ArgumentException("Offsets cannot be negative.", nameof(Offset));

			if (MaxCount <= 0)
				throw new ArgumentException("Must be postitive.", nameof(MaxCount));

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getCreatedContracts references='true' xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);

			if (Offset > 0)
			{
				Xml.Append("' offset='");
				Xml.Append(Offset.ToString());
			}

			if (MaxCount < int.MaxValue)
			{
				Xml.Append("' maxCount='");
				Xml.Append(MaxCount.ToString());
			}

			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.IdReferencesResponse, new object[] { Callback, State });
		}

		private async Task IdReferencesResponse(object Sender, IqResultEventArgs e)
		{
			object[] P = (object[])e.State;
			EventHandlerAsync<IdReferencesEventArgs> Callback = (EventHandlerAsync<IdReferencesEventArgs>)P[0];
			XmlElement E = e.FirstElement;
			List<string> IDs = new List<string>();

			if (e.Ok && !(E is null))
			{
				foreach (XmlNode N in E.ChildNodes)
				{
					if (N is XmlElement E2 && E2.LocalName == "ref")
					{
						string Id = XML.Attribute(E2, "id");
						IDs.Add(Id);
					}
				}
			}
			else
				e.Ok = false;

			e.State = P[1];
			await Callback.Raise(this, new IdReferencesEventArgs(e, IDs.ToArray()));
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <returns>Contract IDs</returns>
		public Task<string[]> GetCreatedContractReferencesAsync()
		{
			return this.GetCreatedContractReferencesAsync(this.componentAddress, 0, int.MaxValue);
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <returns>Contract IDs</returns>
		public Task<string[]> GetCreatedContractReferencesAsync(string Address)
		{
			return this.GetCreatedContractReferencesAsync(Address, 0, int.MaxValue);
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Contract IDs</returns>
		public Task<string[]> GetCreatedContractReferencesAsync(int Offset, int MaxCount)
		{
			return this.GetCreatedContractReferencesAsync(this.componentAddress, Offset, MaxCount);
		}

		/// <summary>
		/// Get references to contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Contract IDs</returns>
		public async Task<string[]> GetCreatedContractReferencesAsync(string Address, int Offset, int MaxCount)
		{
			TaskCompletionSource<string[]> Result = new TaskCompletionSource<string[]>();

			await this.GetCreatedContractReferences(Address, Offset, MaxCount, (Sender, e) =>
				{
					if (e.Ok)
						Result.TrySetResult(e.References);
					else
						Result.TrySetException(e.StanzaError ?? new Exception("Unable to get created contract references."));

					return Task.CompletedTask;

				}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Created Contracts

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContracts(EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			return this.GetCreatedContracts(this.componentAddress, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContracts(string Address, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			return this.GetCreatedContracts(Address, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContracts(int Offset, int MaxCount, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			return this.GetCreatedContracts(this.componentAddress, Offset, MaxCount, Callback, State);
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetCreatedContracts(string Address, int Offset, int MaxCount, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			if (Offset < 0)
				throw new ArgumentException("Offsets cannot be negative.", nameof(Offset));

			if (MaxCount <= 0)
				throw new ArgumentException("Must be postitive.", nameof(MaxCount));

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getCreatedContracts references='false' xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);

			if (Offset > 0)
			{
				Xml.Append("' offset='");
				Xml.Append(Offset.ToString());
			}

			if (MaxCount < int.MaxValue)
			{
				Xml.Append("' maxCount='");
				Xml.Append(MaxCount.ToString());
			}

			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.ContractsResponse, new object[] { Callback, State });
		}

		private async Task ContractsResponse(object Sender, IqResultEventArgs e)
		{
			object[] P = (object[])e.State;
			EventHandlerAsync<ContractsEventArgs> Callback = (EventHandlerAsync<ContractsEventArgs>)P[0];
			XmlElement E = e.FirstElement;
			List<Contract> Contracts = new List<Contract>();
			List<string> References = new List<string>();

			if (e.Ok && !(E is null))
			{
				foreach (XmlNode N in E.ChildNodes)
				{
					if (N is XmlElement E2)
					{
						switch (E2.LocalName)
						{
							case "contract":
								ParsedContract ParsedContract = await Contract.Parse(E2, this, false);

								if (!(ParsedContract is null))
									Contracts.Add(ParsedContract.Contract);
								break;

							case "ref":
								string ContractId = XML.Attribute(E2, "id");
								References.Add(ContractId);
								break;
						}
					}
				}
			}
			else
				e.Ok = false;

			e.State = P[1];
			await Callback.Raise(this, new ContractsEventArgs(e, Contracts.ToArray(), References.ToArray()));
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <returns>Response with results.</returns>
		public Task<ContractsEventArgs> GetCreatedContractsAsync()
		{
			return this.GetCreatedContractsAsync(this.componentAddress, 0, int.MaxValue);
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <returns>Response with results.</returns>
		public Task<ContractsEventArgs> GetCreatedContractsAsync(string Address)
		{
			return this.GetCreatedContractsAsync(Address, 0, int.MaxValue);
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Response with results.</returns>
		public Task<ContractsEventArgs> GetCreatedContractsAsync(int Offset, int MaxCount)
		{
			return this.GetCreatedContractsAsync(this.componentAddress, Offset, MaxCount);
		}

		/// <summary>
		/// Get contracts the account has created.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Response with results.</returns>
		public async Task<ContractsEventArgs> GetCreatedContractsAsync(string Address, int Offset, int MaxCount)
		{
			TaskCompletionSource<ContractsEventArgs> Result = new TaskCompletionSource<ContractsEventArgs>();

			await this.GetCreatedContracts(Address, Offset, MaxCount, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Sign Contract

		/// <summary>
		/// Signs a contract
		/// </summary>
		/// <param name="Contract">Smart Contract to sign.</param>
		/// <param name="Role">Role of the legal idenity, in the contract.</param>
		/// <param name="Transferable">If the signature should be transferable or not.
		/// Transferable signatures are copied to contracts based on the current contract as a template,
		/// and only if no parameters and attributes are changed. (Otherwise the signature would break.)</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task SignContract(Contract Contract, string Role, bool Transferable, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.SignContract(this.GetTrustProvider(Contract.ContractId), Contract, Role, Transferable, Callback, State);
		}

		/// <summary>
		/// Signs a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Contract">Smart Contract to sign.</param>
		/// <param name="Role">Role of the legal idenity, in the contract.</param>
		/// <param name="Transferable">If the signature should be transferable or not.
		/// Transferable signatures are copied to contracts based on the current contract as a template,
		/// and only if no parameters and attributes are changed. (Otherwise the signature would break.)</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task SignContract(string Address, Contract Contract, string Role, bool Transferable,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			if (Contract.HasEncryptedParameters)
			{
				Tuple<SymmetricCipherAlgorithms, string, byte[]> T = await this.TryLoadContractSharedSecret(Contract.ContractId);
				if (!(T is null))
				{
					IParameterEncryptionAlgorithm Algorithm = await ParameterEncryptionAlgorithm.Create(
						Contract.ContractId, T.Item1, this, T.Item2, T.Item3);

					Contract.EncryptEncryptedParameters(T.Item2, Algorithm);
				}
			}

			StringBuilder Xml = new StringBuilder();
			Contract.Serialize(Xml, false, false, false, false, false, false, false);
			byte[] Data = Encoding.UTF8.GetBytes(Xml.ToString());

			await this.Sign(Address, Data, SignWith.LatestApprovedId, async (Sender, e) =>
			{
				if (e.Ok)
				{
					Xml.Clear();
					Xml.Append("<signContract xmlns='");
					Xml.Append(NamespaceSmartContractsCurrent);
					Xml.Append("' id='");
					Xml.Append(XML.Encode(Contract.ContractId));
					Xml.Append("' role='");
					Xml.Append(XML.Encode(Role));

					if (Transferable)
						Xml.Append("' transferable='true");

					Xml.Append("' s='");
					Xml.Append(Convert.ToBase64String(e.Signature));
					Xml.Append("'/>");

					await this.client.SendIqSet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State });
				}
				else
					await Callback.Raise(this, new SmartContractEventArgs(e, null));
			}, State);
		}

		/// <summary>
		/// Signs a contract
		/// </summary>
		/// <param name="Contract">Smart Contract to sign.</param>
		/// <param name="Role">Role of the legal idenity, in the contract.</param>
		/// <param name="Transferable">If the signature should be transferable or not.
		/// Transferable signatures are copied to contracts based on the current contract as a template,
		/// and only if no parameters and attributes are changed. (Otherwise the signature would break.)</param>
		/// <returns>Contract</returns>
		public Task<Contract> SignContractAsync(Contract Contract, string Role, bool Transferable)
		{
			return this.SignContractAsync(this.GetTrustProvider(Contract.ContractId), Contract, Role, Transferable);
		}

		/// <summary>
		/// Signs a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Contract">Smart Contract to sign.</param>
		/// <param name="Role">Role of the legal idenity, in the contract.</param>
		/// <param name="Transferable">If the signature should be transferable or not.
		/// Transferable signatures are copied to contracts based on the current contract as a template,
		/// and only if no parameters and attributes are changed. (Otherwise the signature would break.)</param>
		/// <returns>Contract</returns>
		public async Task<Contract> SignContractAsync(string Address, Contract Contract, string Role, bool Transferable)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.SignContract(Address, Contract, Role, Transferable, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to sign the contract."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Signed Contract References

		/// <summary>
		/// Get references to contracts the account has signed.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContractReferences(EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			return this.GetSignedContractReferences(this.componentAddress, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get references to contracts the account has signed.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContractReferences(string Address, EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			return this.GetSignedContractReferences(Address, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get references to contracts the account has signed.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContractReferences(string Address, int Offset, int MaxCount, EventHandlerAsync<IdReferencesEventArgs> Callback, object State)
		{
			if (Offset < 0)
				throw new ArgumentException("Offsets cannot be negative.", nameof(Offset));

			if (MaxCount <= 0)
				throw new ArgumentException("Must be postitive.", nameof(MaxCount));

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getSignedContracts references='true' xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);

			if (Offset > 0)
			{
				Xml.Append("' offset='");
				Xml.Append(Offset.ToString());
			}

			if (MaxCount < int.MaxValue)
			{
				Xml.Append("' maxCount='");
				Xml.Append(MaxCount.ToString());
			}

			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.IdReferencesResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Get references to contracts the account has signed.
		/// </summary>
		/// <returns>Contract IDs</returns>
		public Task<string[]> GetSignedContractReferencesAsync()
		{
			return this.GetSignedContractReferencesAsync(this.componentAddress, 0, int.MaxValue);
		}

		/// <summary>
		/// Get references to contracts the account has signed.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Contract IDs</returns>
		public Task<string[]> GetSignedContractReferencesAsync(int Offset, int MaxCount)
		{
			return this.GetSignedContractReferencesAsync(this.componentAddress, Offset, MaxCount);
		}

		/// <summary>
		/// Get references to contracts the account has signed.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Contract IDs</returns>
		public async Task<string[]> GetSignedContractReferencesAsync(string Address, int Offset, int MaxCount)
		{
			TaskCompletionSource<string[]> Result = new TaskCompletionSource<string[]>();

			await this.GetSignedContractReferences(Address, Offset, MaxCount, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.References);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get signed contract references."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Signed Contracts

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContracts(EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			return this.GetSignedContracts(this.componentAddress, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContracts(string Address, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			return this.GetSignedContracts(Address, 0, int.MaxValue, Callback, State);
		}

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContracts(int Offset, int MaxCount, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			return this.GetSignedContracts(this.componentAddress, Offset, MaxCount, Callback, State);
		}

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSignedContracts(string Address, int Offset, int MaxCount, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			if (Offset < 0)
				throw new ArgumentException("Offsets cannot be negative.", nameof(Offset));

			if (MaxCount <= 0)
				throw new ArgumentException("Must be postitive.", nameof(MaxCount));

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getSignedContracts references='false' xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);

			if (Offset > 0)
			{
				Xml.Append("' offset='");
				Xml.Append(Offset.ToString());
			}

			if (MaxCount < int.MaxValue)
			{
				Xml.Append("' maxCount='");
				Xml.Append(MaxCount.ToString());
			}

			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.ContractsResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <returns>Response with results.</returns>
		public Task<ContractsEventArgs> GetSignedContractsAsync()
		{
			return this.GetSignedContractsAsync(this.componentAddress, 0, int.MaxValue);
		}

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Response with results.</returns>
		public Task<ContractsEventArgs> GetSignedContractsAsync(int Offset, int MaxCount)
		{
			return this.GetSignedContractsAsync(this.componentAddress, Offset, MaxCount);
		}

		/// <summary>
		/// Get contracts the account has signed.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <returns>Response with results.</returns>
		public async Task<ContractsEventArgs> GetSignedContractsAsync(string Address, int Offset, int MaxCount)
		{
			TaskCompletionSource<ContractsEventArgs> Result = new TaskCompletionSource<ContractsEventArgs>();

			await this.GetSignedContracts(Address, Offset, MaxCount, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Contract Signature event

		private async Task ContractSignedMessageHandler(object Sender, MessageEventArgs e)
		{
			string ContractId = XML.Attribute(e.Content, "contractId");
			string LegalId = XML.Attribute(e.Content, "legalId");
			string Role = XML.Attribute(e.Content, "role");
			bool Signed = XML.Attribute(e.Content, "signed", false);

			if (XmppClient.GetDomain(ContractId) != e.From)
			{
				this.Error("Client signature message ignored. Source domain (" +
					e.FromBareJID + ") not equal to contract domain (" +
					ContractId + ").");
				return;
			}

			Contract Contract = null;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (N is XmlElement E && E.LocalName == "contract" && IsNamespaceSmartContract(E.NamespaceURI))
				{
					ParsedContract ParsedContract = await Contract.Parse(E, this, false);
					Contract = ParsedContract?.Contract;
					break;
				}
			}

			if (Contract is null)
			{
				this.Error("Client signature message ignored. Unable to parse embedded contract.");
				return;
			}

			await this.ContractSigned.Raise(this, new ContractSignedEventArgs(ContractId, LegalId, Role, Signed, Contract));
		}

		/// <summary>
		/// Event raised whenever a contract has been signed.
		/// </summary>
		public event EventHandlerAsync<ContractSignedEventArgs> ContractSigned = null;

		#endregion

		#region Get Contract

		/// <summary>
		/// Gets a contract
		/// </summary>
		/// <param name="ContractId">ID of contract to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContract(string ContractId, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.GetContract(this.GetTrustProvider(ContractId), ContractId, Callback, State);
		}

		/// <summary>
		/// Gets a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of contract to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContract(string Address, string ContractId, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getContract xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Gets a contract
		/// </summary>
		/// <param name="ContractId">ID of contract to get.</param>
		/// <returns>Contract</returns>
		public Task<Contract> GetContractAsync(string ContractId)
		{
			return this.GetContractAsync(this.GetTrustProvider(ContractId), ContractId);
		}

		/// <summary>
		/// Gets a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of contract to get.</param>
		/// <returns>Contract</returns>
		public async Task<Contract> GetContractAsync(string Address, string ContractId)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.GetContract(Address, ContractId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get the contract."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Contracts

		/// <summary>
		/// Gets a collection of contracts
		/// </summary>
		/// <param name="ContractIds">IDs of contracts to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task GetContracts(string[] ContractIds, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			Dictionary<string, List<string>> ByTrustProvider = new Dictionary<string, List<string>>();
			string LastTrustProvider = string.Empty;
			List<string> LastList = null;

			foreach (string ContractId in ContractIds)
			{
				string TrustProvider = this.GetTrustProvider(ContractId);

				if (TrustProvider != LastTrustProvider || LastList is null)
				{
					if (!ByTrustProvider.TryGetValue(TrustProvider, out LastList))
					{
						LastList = new List<string>();
						ByTrustProvider[TrustProvider] = LastList;
					}

					LastTrustProvider = TrustProvider;
				}

				LastList.Add(ContractId);
			}

			List<Contract> Contracts = new List<Contract>();
			List<string> References = new List<string>();
			bool Ok = true;
			int NrLeft = ByTrustProvider.Count;

			foreach (KeyValuePair<string, List<string>> P in ByTrustProvider)
			{
				await this.GetContracts(P.Key, P.Value.ToArray(), async (Sender, e) =>
				{
					lock (Contracts)
					{
						if (e.Ok)
						{
							Contracts.AddRange(e.Contracts);
							References.AddRange(e.References);
						}
						else
							Ok = false;

						NrLeft--;
						if (NrLeft > 0)
							return;
					}

					ContractsEventArgs e2 = new ContractsEventArgs(e, Contracts.ToArray(), References.ToArray())
					{
						Ok = Ok
					};

					await Callback.Raise(this, e2);

				}, State);
			}
		}

		/// <summary>
		/// Gets a collection of contracts
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractIds">IDs of contracts to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContracts(string Address, string[] ContractIds, EventHandlerAsync<ContractsEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getContracts xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("'>");

			foreach (string ContractId in ContractIds)
			{
				Xml.Append("<ref id='");
				Xml.Append(XML.Encode(ContractId));
				Xml.Append("'/>");
			}

			Xml.Append("</getContracts>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.ContractsResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Gets a collection of contracts
		/// </summary>
		/// <param name="ContractIds">IDs of contracts to get.</param>
		/// <returns>Contract</returns>
		public async Task<ContractsEventArgs> GetContractsAsync(string[] ContractIds)
		{
			TaskCompletionSource<ContractsEventArgs> Result = new TaskCompletionSource<ContractsEventArgs>();

			await this.GetContracts(ContractIds, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Gets a collection of contracts
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractIds">IDs of contracts to get.</param>
		/// <returns>Contracts that could be retrieved, and references for the IDs that could not be retrieved.</returns>
		public async Task<ContractsEventArgs> GetContractsAsync(string Address, string[] ContractIds)
		{
			TaskCompletionSource<ContractsEventArgs> Result = new TaskCompletionSource<ContractsEventArgs>();

			await this.GetContracts(Address, ContractIds, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Obsolete Contract

		/// <summary>
		/// Obsoletes a contract
		/// </summary>
		/// <param name="ContractId">ID of contract to obsolete.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task ObsoleteContract(string ContractId, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.ObsoleteContract(this.GetTrustProvider(ContractId), ContractId, Callback, State);
		}

		/// <summary>
		/// Obsoletes a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of contract to obsolete.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task ObsoleteContract(string Address, string ContractId,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<obsoleteContract xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("'/>");

			return this.client.SendIqSet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Obsoletes a contract
		/// </summary>
		/// <param name="ContractId">ID of contract to obsolete.</param>
		/// <returns>Contract</returns>
		public Task<Contract> ObsoleteContractAsync(string ContractId)
		{
			return this.ObsoleteContractAsync(this.GetTrustProvider(ContractId), ContractId);
		}

		/// <summary>
		/// Obsoletes a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of contract to obsolete.</param>
		/// <returns>Contract</returns>
		public async Task<Contract> ObsoleteContractAsync(string Address, string ContractId)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.ObsoleteContract(Address, ContractId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to obsolete the contract."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Delete Contract

		/// <summary>
		/// Deletes a contract
		/// </summary>
		/// <param name="ContractId">ID of contract to delete.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task DeleteContract(string ContractId, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.DeleteContract(this.GetTrustProvider(ContractId), ContractId, Callback, State);
		}

		/// <summary>
		/// Deletes a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of contract to delete.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task DeleteContract(string Address, string ContractId,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<deleteContract xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("'/>");

			return this.client.SendIqSet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Deletes a contract
		/// </summary>
		/// <param name="ContractId">ID of contract to delete.</param>
		/// <returns>Contract</returns>
		public Task<Contract> DeleteContractAsync(string ContractId)
		{
			return this.DeleteContractAsync(this.GetTrustProvider(ContractId), ContractId);
		}

		/// <summary>
		/// Deletes a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of contract to delete.</param>
		/// <returns>Contract</returns>
		public async Task<Contract> DeleteContractAsync(string Address, string ContractId)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.DeleteContract(Address, ContractId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to delete the contract."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Contract Created event

		private Task ContractCreatedMessageHandler(object Sender, MessageEventArgs e)
		{
			string ContractId = XML.Attribute(e.Content, "contractId");

			if (!this.IsFromTrustProvider(ContractId, e.From))
				return Task.CompletedTask;

			return this.ContractCreated.Raise(this, new ContractReferenceEventArgs(ContractId));
		}

		/// <summary>
		/// Event raised whenever a contract has been created.
		/// </summary>
		public event EventHandlerAsync<ContractReferenceEventArgs> ContractCreated = null;

		#endregion

		#region Contract Updated event

		private Task ContractUpdatedMessageHandler(object Sender, MessageEventArgs e)
		{
			string ContractId = XML.Attribute(e.Content, "contractId");

			if (!this.IsFromTrustProvider(ContractId, e.From))
				return Task.CompletedTask;

			return this.ContractUpdated.Raise(this, new ContractReferenceEventArgs(ContractId));
		}

		/// <summary>
		/// Event raised whenever a contract has been updated.
		/// </summary>
		public event EventHandlerAsync<ContractReferenceEventArgs> ContractUpdated = null;

		#endregion

		#region Contract Deleted event

		private Task ContractDeletedMessageHandler(object Sender, MessageEventArgs e)
		{
			string ContractId = XML.Attribute(e.Content, "contractId");

			if (!this.IsFromTrustProvider(ContractId, e.From))
				return Task.CompletedTask;

			return this.ContractDeleted.Raise(this, new ContractReferenceEventArgs(ContractId));
		}

		/// <summary>
		/// Event raised whenever a contract has been deleted.
		/// </summary>
		public event EventHandlerAsync<ContractReferenceEventArgs> ContractDeleted = null;

		#endregion

		#region Update Contract

		/// <summary>
		/// Updates a contract
		/// </summary>
		/// <param name="Contract">Contract to update.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task UpdateContract(Contract Contract, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.UpdateContract(this.GetTrustProvider(Contract.ContractId), Contract, Callback, State);
		}

		/// <summary>
		/// Updates a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Contract">Contract to update.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task UpdateContract(string Address, Contract Contract,
			EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			if (Contract.HasEncryptedParameters)
			{
				Tuple<SymmetricCipherAlgorithms, string, byte[]> KeyInfo =
					await this.TryLoadContractSharedSecret(Contract.ContractId);

				if (!(KeyInfo is null))
				{
					IParameterEncryptionAlgorithm Algorithm = await ParameterEncryptionAlgorithm.Create(
						Contract.ContractId, KeyInfo.Item1, this, KeyInfo.Item2, KeyInfo.Item3);

					Contract.EncryptEncryptedParameters(this.client.BareJID, Algorithm);
				}
			}

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<updateContract xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("'>");

			Contract.Serialize(Xml, false, true, true, true, false, false, false);

			Xml.Append("</updateContract>");

			await this.client.SendIqSet(Address, Xml.ToString(), this.ContractResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Updates a contract
		/// </summary>
		/// <param name="Contract">Contract to update.</param>
		/// <returns>Contract</returns>
		public Task<Contract> UpdateContractAsync(Contract Contract)
		{
			return this.UpdateContractAsync(this.GetTrustProvider(Contract.ContractId), Contract);
		}

		/// <summary>
		/// Updates a contract
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Contract">Contract to update.</param>
		/// <returns>Contract</returns>
		public async Task<Contract> UpdateContractAsync(string Address, Contract Contract)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.UpdateContract(Address, Contract, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to update the contract."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Validate Contract

		/// <summary>
		/// Validates a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to validate</param>
		/// <param name="Callback">Method to call when validation is completed</param>
		/// <param name="State">State object to pass to callback method.</param>
		public Task Validate(Contract Contract, EventHandlerAsync<ContractValidationEventArgs> Callback, object State)
		{
			return this.Validate(Contract, true, true, true, true, Callback, State);
		}

		/// <summary>
		/// Validates a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <param name="Callback">Method to call when validation is completed</param>
		/// <param name="State">State object to pass to callback method.</param>
		public Task Validate(Contract Contract, bool ValidateState, EventHandlerAsync<ContractValidationEventArgs> Callback, object State)
		{
			return this.Validate(Contract, ValidateState, true, true, true, Callback, State);
		}

		/// <summary>
		/// Validates a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <param name="ValidateAttachments">If contract attachments should be validated.</param>
		/// <param name="ValidateIdentities">If identities signing the contract should be validated.</param>
		/// <param name="ValidateIdentityAttachments">If the attachments associated with identities
		/// signing the contract should be verified.</param>
		/// <param name="Callback">Method to call when validation is completed</param>
		/// <param name="State">State object to pass to callback method.</param>
		public async Task Validate(Contract Contract, bool ValidateState, bool ValidateAttachments,
			bool ValidateIdentities, bool ValidateIdentityAttachments,
			EventHandlerAsync<ContractValidationEventArgs> Callback, object State)
		{
			if (Contract is null)
			{
				await this.ReturnStatus(ContractStatus.ContractUndefined, Callback, State);
				return;
			}

			if (ValidateState &&
				Contract.State != ContractState.Approved &&
				Contract.State != ContractState.BeingSigned &&
				Contract.State != ContractState.Signed)
			{
				await this.ReturnStatus(ContractStatus.NotApproved, Callback, State,
					new KeyValuePair<string, object>("State", Contract.State));
				return;
			}

			DateTime UtcNow = DateTime.UtcNow;

			if (UtcNow < Contract.From.ToUniversalTime())
			{
				await this.ReturnStatus(ContractStatus.NotValidYet, Callback, State,
					new KeyValuePair<string, object>("From", Contract.From));
				return;
			}

			if (UtcNow > Contract.To.ToUniversalTime())
			{
				await this.ReturnStatus(ContractStatus.NotValidAnymore, Callback, State,
					new KeyValuePair<string, object>("To", Contract.To));
				return;
			}

			if (string.IsNullOrEmpty(Contract.Provider))
			{
				await this.ReturnStatus(ContractStatus.NoTrustProvider, Callback, State);
				return;
			}

			if (Contract.PartsMode == ContractParts.TemplateOnly)
			{
				await this.ReturnStatus(ContractStatus.TemplateOnly, Callback, State);
				return;
			}

			if (Contract.ClientSignatures is null || Contract.ClientSignatures.Length == 0)
			{
				await this.ReturnStatus(ContractStatus.NoClientSignatures, Callback, State);
				return;
			}

			if (!await Contract.IsLegallyBinding(false, this))
			{
				await this.ReturnStatus(ContractStatus.NotLegallyBinding, Callback, State);
				return;
			}

			if (!await IsHumanReadableWellDefined(Contract))
			{
				await this.ReturnStatus(ContractStatus.HumanReadableNotWellDefined, Callback, State);
				return;
			}

			if ((Contract.Parameters?.Length ?? 0) > 0)
			{
				try
				{
					Variables Variables = new Variables()
					{
						{ "Duration", Contract.Duration }
					};

					DateTime? FirstSignature = Contract.FirstSignatureAt;
					if (FirstSignature.HasValue)
					{
						Variables["Now"] = FirstSignature.Value.ToLocalTime();
						Variables["NowUtc"] = FirstSignature.Value.ToUniversalTime();
					}

					foreach (Parameter Parameter in Contract.Parameters)
						Parameter.Populate(Variables);

					ChunkedList<KeyValuePair<string, object>> Tags = null;

					foreach (Parameter Parameter in Contract.Parameters)
					{
						if (!await Parameter.IsParameterValid(Variables, this))
						{
							Tags ??= new ChunkedList<KeyValuePair<string, object>>();

							Tags.Add(new KeyValuePair<string, object>(Parameter.Name, Parameter.ErrorText));
							if (Parameter.ErrorReason.HasValue)
								Tags.Add(new KeyValuePair<string, object>(Parameter.Name + "_Reason", Parameter.ErrorReason.Value));
						}
					}

					if (!(Tags is null))
					{
						await this.ReturnStatus(ContractStatus.ParameterValuesNotValid, Callback,
							State, Tags.ToArray());
						return;
					}
				}
				catch (RecipientUnavailableException ex)
				{
					await this.ReturnStatus(ContractStatus.NoResponse, Callback, State,
						new KeyValuePair<string, object>("Error", ex.Message));
					return;
				}
				catch (Exception ex)
				{
					await this.ReturnStatus(ContractStatus.ParameterValuesNotValid, Callback, State,
						new KeyValuePair<string, object>("Error", ex.Message));
					return;
				}
			}

			if (string.IsNullOrEmpty(Contract.ForMachinesLocalName) ||
				string.IsNullOrEmpty(Contract.ForMachinesNamespace) ||
				Contract.ForMachines is null ||
				Contract.ForMachinesLocalName != Contract.ForMachines.LocalName ||
				Contract.ForMachinesNamespace != Contract.ForMachines.NamespaceURI)
			{
				await this.ReturnStatus(ContractStatus.MachineReadableNotWellDefined, Callback, State);
				return;
			}

			XmlDocument Doc;

			try
			{
				Doc = XML.ParseXml(Contract.ForMachines.OuterXml, true);
			}
			catch (Exception ex)
			{
				await this.ReturnStatus(ContractStatus.MachineReadableNotWellDefined, Callback, State,
					new KeyValuePair<string, object>("Error", ex.Message));
				return;
			}

			Dictionary<string, XmlSchema> Schemas = new Dictionary<string, XmlSchema>();
			ChunkedList<XmlElement> ToCheck = new ChunkedList<XmlElement>
			{
				Doc.DocumentElement
			};
			XmlElement E;
			string LastNamespace = null;
			string Namespace;
			XmlSchema Schema;

			while (ToCheck.HasFirstItem)
			{
				E = ToCheck.RemoveFirst();
				Namespace = E.NamespaceURI;
				if (!string.IsNullOrEmpty(Namespace) && Namespace != LastNamespace)
				{
					Schemas[Namespace] = null;
					LastNamespace = Namespace;
				}

				if (E.HasAttributes)
				{
					foreach (XmlAttribute Attr in E.Attributes)
					{
						Namespace = Attr.NamespaceURI;

						if (!string.IsNullOrEmpty(Namespace) &&
							Namespace != LastNamespace &&
							Namespace != "http://www.w3.org/XML/1998/namespace" &&
							Namespace != "http://www.w3.org/2000/xmlns/")
						{
							Schemas[Namespace] = null;  // Only change LastNamespace when element namespaces change.
						}
					}
				}

				foreach (XmlNode N in E.ChildNodes)
				{
					if (N is XmlElement E2)
						ToCheck.Add(E2);
				}
			}

			int NrSchemas = Schemas.Count;
			if (NrSchemas == 0 || !Schemas.ContainsKey(Contract.ForMachinesNamespace))
			{
				await this.ReturnStatus(ContractStatus.MachineReadableNotWellDefined, Callback, State,
					new KeyValuePair<string, object>("Namespace", Contract.ForMachinesNamespace));
				return;
			}

			Tuple<XmlSchema, ContractStatus?, Exception> SchemaResult;

			SchemaResult = await this.LoadSchema(this.componentAddress, Contract.ForMachinesNamespace,
				Contract.ContentSchemaHashFunction, Contract.ContentSchemaDigest);

			if (SchemaResult.Item2.HasValue)
			{
				await this.ReturnStatus(SchemaResult.Item2.Value, Callback, State,
					new KeyValuePair<string, object>("Error", SchemaResult.Item3?.Message ?? string.Empty),
					new KeyValuePair<string, object>("Namespace", Contract.ForMachinesNamespace),
					new KeyValuePair<string, object>("HashFunction", Contract.ContentSchemaHashFunction),
					new KeyValuePair<string, object>("Digest", Convert.ToBase64String(Contract.ContentSchemaDigest)));
				return;
			}
			else if (SchemaResult.Item1 is null)
			{
				await this.ReturnStatus(ContractStatus.NoSchemaAccess, Callback, State);
				return;
			}
			else
			{
				Schema = SchemaResult.Item1;
				Schemas[Contract.ForMachinesNamespace] = Schema;
			}

			string[] Namespaces = new string[Schemas.Count];
			Schemas.Keys.CopyTo(Namespaces, 0);

			string ContractComponent;
			int i = Contract.ContractId.IndexOf('@');
			if (i < 0)
				ContractComponent = this.componentAddress;
			else
				ContractComponent = Contract.ContractId[(i + 1)..];

			foreach (string Namespace2 in Namespaces)
			{
				if (Schemas.TryGetValue(Namespace2, out Schema) && !(Schema is null))
					continue;

				SchemaResult = await this.LoadSchema(this.componentAddress, Namespace2, null, null);

				if (SchemaResult.Item2.HasValue)
				{
					await this.ReturnStatus(SchemaResult.Item2.Value, Callback, State,
						new KeyValuePair<string, object>("Error", SchemaResult.Item3?.Message ?? string.Empty),
						new KeyValuePair<string, object>("Namespace", Namespace2));
					return;
				}
				else if (SchemaResult.Item1 is null)
				{
					await this.ReturnStatus(ContractStatus.NoSchemaAccess, Callback, State,
						new KeyValuePair<string, object>("Namespace", Namespace2));
					return;
				}
				else
				{
					Schema = SchemaResult.Item1;
					Schemas[Namespace2] = Schema;
				}
			}

			try
			{
				XmlSchema[] Schemas2 = new XmlSchema[Schemas.Count];
				Schemas.Values.CopyTo(Schemas2, 0);

				XSL.Validate(string.Empty, Doc, Contract.ForMachinesLocalName, Contract.ForMachinesNamespace, Schemas2);
			}
			catch (XmlSchemaException ex)
			{
				// TODO: Remove
				Log.Alert(ex);
				Log.Debug("Unable to validate Machine-readable content. Following events record the contents of the operation.");
				Log.Debug("Error:\r\n\r\n```\r\n" + ex.Message + "\r\n```");
				Log.Debug("XML:\r\n\r\n```\r\n" + Doc.OuterXml + "\r\n```");

				foreach (KeyValuePair<string, XmlSchema> P in Schemas)
				{
					using MemoryStream ms = new MemoryStream();
					P.Value.Write(ms);

					Log.Debug("`" + P.Key + "`\r\n\r\n```\r\n" +
						Encoding.UTF8.GetString(ms.ToArray()) + "\r\n```");
				}

				Log.Debug("End of schemas.");

				await this.ReturnStatus(ContractStatus.FraudulentMachineReadable, Callback, State,
					new KeyValuePair<string, object>("Error", ex.Message));

				return;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);

				await this.ReturnStatus(ContractStatus.FraudulentMachineReadable, Callback, State,
					new KeyValuePair<string, object>("Error", ex.Message));

				return;
			}

			StringBuilder Xml = new StringBuilder();
			Contract.Serialize(Xml, false, false, false, false, false, false, false);
			byte[] Data = Encoding.UTF8.GetBytes(Xml.ToString());
			Dictionary<string, LegalIdentity> Identities = new Dictionary<string, LegalIdentity>();

			if (ValidateIdentities)
			{
				foreach (ClientSignature Signature in Contract.ClientSignatures)
				{
					if (Identities.ContainsKey(Signature.LegalId))
						continue;

					KeyValuePair<LegalIdentity, Exception> P = await this.ValidateSignatureAsyncEx(Signature.LegalId, Data, Signature.DigitalSignature);
					LegalIdentity Identity = P.Key;

					if (Identity is null)
					{
						if (P.Value is RecipientUnavailableException)
						{
							await this.ReturnStatus(ContractStatus.NoResponse, Callback, State,
								new KeyValuePair<string, object>("LegalId", Signature.LegalId));
						}
						else if (!(P.Value is null))
						{
							await this.ReturnStatus(ContractStatus.ClientSignatureNotValidated, Callback, State,
								new KeyValuePair<string, object>("LegalId", Signature.LegalId),
								new KeyValuePair<string, object>("Exception", P.Value.GetType().FullName),
								new KeyValuePair<string, object>("Message", P.Value.Message));
						}
						else
						{
							await this.ReturnStatus(ContractStatus.ClientSignatureInvalid, Callback, State,
								new KeyValuePair<string, object>("LegalId", Signature.LegalId),
								new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
								new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Signature.DigitalSignature)));
						}
						return;
					}

					IdentityValidationEventArgs e = await this.ValidateAsync(Identity, true, ValidateIdentityAttachments);
					if (e.Status != IdentityStatus.Valid)
					{
						await this.ReturnStatus(ContractStatus.ClientIdentityInvalid, Callback,
							State, e.Tags.Join(
								new KeyValuePair<string, object>("IdentityStatus", e.Status),
								new KeyValuePair<string, object>("LegalId", Identity.Id)));
						return;
					}

					Identities[Signature.LegalId] = Identity;
				}
			}

			if (ValidateAttachments && !(Contract.Attachments is null))
			{
				foreach (Attachment Attachment in Contract.Attachments)
				{
					if (string.IsNullOrEmpty(Attachment.Url))
					{
						await this.ReturnStatus(ContractStatus.AttachmentLacksUrl, Callback, State,
							new KeyValuePair<string, object>("AttachmentId", Attachment.Id));
						return;
					}

					try
					{
						KeyValuePair<string, TemporaryFile> P = await this.GetAttachmentAsync(Attachment.Url, SignWith.LatestApprovedId, 30000);
						bool? IsValid;
						using TemporaryFile File = P.Value;

						if (P.Key != Attachment.ContentType)
						{
							await this.ReturnStatus(ContractStatus.AttachmentInconsistency, Callback, State,
								new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
								new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
								new KeyValuePair<string, object>("ExpectedContentType", Attachment.ContentType),
								new KeyValuePair<string, object>("ContentType", P.Key));
							return;
						}

						File.Position = 0;

						if (Identities.TryGetValue(Attachment.LegalId, out LegalIdentity Identity))
							IsValid = this.ValidateSignature(Identity, File, Attachment.Signature);
						else
						{
							MemoryStream ms = new MemoryStream();
							await File.CopyToAsync(ms);
							Data = ms.ToArray();

							try
							{
								Identity = await this.ValidateSignatureAsync(Attachment.LegalId, Data, Attachment.Signature);
								Identities[Attachment.LegalId] = Identity;
								IsValid = true;
							}
							catch (Exception)
							{
								IsValid = false;
							}
						}

						if (IsValid.HasValue)
						{
							if (!IsValid.Value)
							{
								await this.ReturnStatus(ContractStatus.AttachmentSignatureInvalid, Callback, State,
									new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
									new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
									new KeyValuePair<string, object>("AttachmentSignatureBase64", Convert.ToBase64String(Attachment.Signature)));
								return;
							}
						}
						else
						{
							await this.ReturnStatus(ContractStatus.AttachmentSignatureInvalid, Callback, State,
								new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
								new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
								new KeyValuePair<string, object>("KeyName", Identity.ClientKeyName));
							return;
						}
					}
					catch (Exception ex)
					{
						await this.ReturnStatus(ContractStatus.AttachmentUnavailable, Callback, State,
							new KeyValuePair<string, object>("AttachmentId", Attachment.Id),
							new KeyValuePair<string, object>("AttachmentUrl", Attachment.Url),
							new KeyValuePair<string, object>("Error", ex.Message));
						return;
					}
				}
			}

			if (Contract.ServerSignature is null)
			{
				await this.ReturnStatus(ContractStatus.NoProviderSignature, Callback, State);
				return;
			}

			Xml.Clear();
			Contract.Serialize(Xml, false, true, true, true, true, false, false);
			Data = Encoding.UTF8.GetBytes(Xml.ToString());

			bool HasOldPublicKey = this.publicKeys.TryGetRecord(Contract.Provider,
				Contract.Updated, out _);

			await this.GetServerPublicKey(Contract.Provider, Contract.Updated, async (Sender, e) =>
			{
				if (e.Ok && !(e.Key is null))
				{
					bool Valid = e.Key.Verify(Data, Contract.ServerSignature.DigitalSignature);

					if (Valid)
					{
						await this.ReturnStatus(ContractStatus.Valid, Callback, State);
						return;
					}

					if (!HasOldPublicKey)
					{
						await this.ReturnStatus(ContractStatus.ProviderSignatureInvalid, Callback, State,
							new KeyValuePair<string, object>("Provider", Contract.Provider),
							new KeyValuePair<string, object>("LocalName", e.Key.LocalName),
							new KeyValuePair<string, object>("Namespace", e.Key.Namespace),
							new KeyValuePair<string, object>("PublicKeyBase64", e.Key.PublicKeyBase64),
							new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
							new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Contract.ServerSignature.DigitalSignature)));
						return;
					}

					this.publicKeys.Remove(Contract.Provider);

					await this.GetServerPublicKey(Contract.Provider, Contract.Updated,
						(sender2, e2) =>
						{
							if (e2.Ok && !(e2.Key is null))
							{
								if (e.Key.Equals(e2.Key))
								{
									return this.ReturnStatus(ContractStatus.ProviderSignatureInvalid, Callback, State,
										new KeyValuePair<string, object>("Provider", Contract.Provider),
										new KeyValuePair<string, object>("LocalName", e.Key.LocalName),
										new KeyValuePair<string, object>("Namespace", e.Key.Namespace),
										new KeyValuePair<string, object>("PublicKeyBase64", e.Key.PublicKeyBase64),
										new KeyValuePair<string, object>("DataBase64", Convert.ToBase64String(Data)),
										new KeyValuePair<string, object>("SignatureBase64", Convert.ToBase64String(Contract.ServerSignature.DigitalSignature)));
								}

								Valid = e2.Key.Verify(Data, Contract.ServerSignature.DigitalSignature);

								if (Valid)
									return this.ReturnStatus(ContractStatus.Valid, Callback, State);
								else
									return this.ReturnStatus(ContractStatus.ProviderSignatureInvalid, Callback, State);
							}
							else
							{
								return this.ReturnStatus(ContractStatus.NoProviderPublicKey, Callback, State,
									new KeyValuePair<string, object>("Provider", Contract.Provider),
									new KeyValuePair<string, object>("ErrorText", e2.ErrorText));
							}

						}, State);
				}
				else
				{
					await this.ReturnStatus(ContractStatus.NoProviderPublicKey, Callback, State,
						new KeyValuePair<string, object>("Provider", Contract.Provider),
						new KeyValuePair<string, object>("ErrorText", e.ErrorText));
				}

			}, State);
		}

		private async Task<Tuple<XmlSchema, ContractStatus?, Exception>> LoadSchema(string ContractComponent, string Namespace,
			HashFunction? HashFunction, byte[] SchemaDigest)
		{
			string SchemaKey = SchemaDigest is null ? Namespace : Namespace + "#" + Convert.ToBase64String(SchemaDigest);
			byte[] SchemaBin;
			XmlSchema Schema;

			lock (this.schemas)
			{
				if (this.schemas.TryGetValue(SchemaKey, out Tuple<byte[], XmlSchema, DateTime> P) &&
					P.Item3 >= DateTime.UtcNow)
				{
					return new Tuple<XmlSchema, ContractStatus?, Exception>(P.Item2, null, null);
				}
			}

			SchemaReferenceEventArgs e = new SchemaReferenceEventArgs(Namespace,
				SchemaDigest is null ? null : new SchemaDigest(HashFunction.Value, SchemaDigest));

			await GetLocalSchema.Raise(this, e, false);

			if (!(e.XmlSchema is null))
			{
				SchemaBin = e.XmlSchema;
				Schema = XSL.LoadSchema(SchemaBin, SchemaKey);

				lock (this.schemas)
				{
					this.schemas[SchemaKey] = new Tuple<byte[], XmlSchema, DateTime>(SchemaBin, Schema, DateTime.UtcNow.AddDays(CacheSchemaDays));
				}

				return new Tuple<XmlSchema, ContractStatus?, Exception>(Schema, null, null);
			}

			if (string.IsNullOrEmpty(ContractComponent))
				ContractComponent = this.componentAddress;

			try
			{
				SchemaBin = await this.GetSchemaAsync(ContractComponent, Namespace,
					SchemaDigest is null ? null : new SchemaDigest(HashFunction.Value, SchemaDigest));
			}
			catch (Exception ex)
			{
				return new Tuple<XmlSchema, ContractStatus?, Exception>(null, ContractStatus.NoSchemaAccess, ex);
			}

			if (!(SchemaDigest is null))
			{
				byte[] Digest = Hashes.ComputeHash(HashFunction.Value, SchemaBin);

				if (Convert.ToBase64String(Digest) != Convert.ToBase64String(SchemaDigest))
					return new Tuple<XmlSchema, ContractStatus?, Exception>(null, ContractStatus.FraudulentSchema, null);
			}

			try
			{
				Schema = XSL.LoadSchema(SchemaBin, SchemaKey);
			}
			catch (Exception ex)
			{
				return new Tuple<XmlSchema, ContractStatus?, Exception>(null, ContractStatus.CorruptSchema, ex);
			}

			lock (this.schemas)
			{
				this.schemas[SchemaKey] = new Tuple<byte[], XmlSchema, DateTime>(SchemaBin, Schema, DateTime.UtcNow.AddDays(CacheSchemaDays));
			}

			return new Tuple<XmlSchema, ContractStatus?, Exception>(Schema, null, null);
		}

		/// <summary>
		/// Event raised when a local schema reference is requested.
		/// </summary>
		public static event EventHandlerAsync<SchemaReferenceEventArgs> GetLocalSchema = null;

		private readonly Dictionary<string, Tuple<byte[], XmlSchema, DateTime>> schemas = new Dictionary<string, Tuple<byte[], XmlSchema, DateTime>>();

		private Task ReturnStatus(ContractStatus Status, EventHandlerAsync<ContractValidationEventArgs> Callback, object State,
			params KeyValuePair<string, object>[] Tags)
		{
			return Callback.Raise(this, new ContractValidationEventArgs(Status, State, Tags));
		}

		private static async Task<bool> IsHumanReadableWellDefined(HumanReadableText[] Texts)
		{
			if (Texts is null)
				return false;

			foreach (HumanReadableText Text in Texts)
			{
				if (!(await Text.IsWellDefined() is null))
					return false;
			}

			return true;
		}

		private static async Task<bool> IsHumanReadableWellDefined(Contract Contract)
		{
			if (!await IsHumanReadableWellDefined(Contract.ForHumans))
				return false;

			if (!(Contract.Roles is null))
			{
				foreach (Role Role in Contract.Roles)
				{
					if (!await IsHumanReadableWellDefined(Role.Descriptions))
						return false;
				}
			}

			if (!(Contract.Parameters is null))
			{
				foreach (Parameter Parameter in Contract.Parameters)
				{
					if (!await IsHumanReadableWellDefined(Parameter.Descriptions))
						return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Validates a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to validate</param>
		/// <returns>Validation result.</returns>
		public Task<ContractValidationEventArgs> ValidateAsync(Contract Contract)
		{
			return this.ValidateAsync(Contract, true, true, true, true);
		}

		/// <summary>
		/// Validates a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <returns>Validation result.</returns>
		public Task<ContractValidationEventArgs> ValidateAsync(Contract Contract, bool ValidateState)
		{
			return this.ValidateAsync(Contract, ValidateState, true, true, true);
		}

		/// <summary>
		/// Validates a smart contract.
		/// </summary>
		/// <param name="Contract">Contract to validate</param>
		/// <param name="ValidateState">If the state attribute should be validated. (Default=true)</param>
		/// <param name="ValidateAttachments">If contract attachments should be validated.</param>
		/// <param name="ValidateIdentities">If identities signing the contract should be validated.</param>
		/// <param name="ValidateIdentityAttachments">If the attachments associated with identities
		/// signing the contract should be verified.</param>
		/// <returns>Validation result.</returns>
		public async Task<ContractValidationEventArgs> ValidateAsync(Contract Contract,
			bool ValidateState, bool ValidateAttachments,
			bool ValidateIdentities, bool ValidateIdentityAttachments)
		{
			TaskCompletionSource<ContractValidationEventArgs> Result = new TaskCompletionSource<ContractValidationEventArgs>();

			await this.Validate(Contract, ValidateState, ValidateAttachments,
				ValidateIdentities, ValidateIdentityAttachments, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;
			}, null);

			return await Result.Task;
		}

		#endregion

		#region Can Sign As

		/// <summary>
		/// Checks if an identity can sign for another reference identity (i.e. the old might have been obsoleted and/or
		/// compromized, and the signatory ID is a new ID for the same account and person).
		/// </summary>
		/// <param name="ReferenceId">Reference ID</param>
		/// <param name="SignatoryId">ID used for signature</param>
		/// <returns>If the Signatory ID can be used to sign for the reference ID.</returns>
		public async Task<bool> CanSignAs(CaseInsensitiveString ReferenceId, CaseInsensitiveString SignatoryId)
		{
			string ReferenceDomain = XmppClient.GetDomain(ReferenceId);
			string SignatoryDomain = XmppClient.GetDomain(SignatoryId);

			if (ReferenceDomain != SignatoryDomain)
				return false;

			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<canSignAs xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' referenceId='");
			Xml.Append(XML.Encode(ReferenceId));
			Xml.Append("' signatoryId='");
			Xml.Append(XML.Encode(SignatoryId));
			Xml.Append("'/>");

			await this.client.SendIqGet(ReferenceDomain, Xml.ToString(), (_, e) =>
			{
				Result.TrySetResult(e.Ok);
				return Task.CompletedTask;
			}, null);

			return await Result.Task;
		}

		#endregion

		#region SendContractProposal

		/// <summary>
		/// Sends a contract proposal to a recipient. If the contract contains encrypted parameters, and End-to-End encryption is
		/// enabled, the proposal will be sent End-to-End encrypted with the shared secret.
		/// </summary>
		/// <param name="Contract">Proposed contract.</param>
		/// <param name="Role">Proposed role of recipient.</param>
		/// <param name="To">Recipient Address (Bare or Full JID).</param>
		public Task SendContractProposal(Contract Contract, string Role, string To)
		{
			return this.SendContractProposal(Contract, Role, To, string.Empty);
		}

		/// <summary>
		/// Sends a contract proposal to a recipient. If the contract contains encrypted parameters, and End-to-End encryption is
		/// enabled, the proposal will be sent End-to-End encrypted with the shared secret.
		/// </summary>
		/// <param name="Contract">Proposed contract.</param>
		/// <param name="Role">Proposed role of recipient.</param>
		/// <param name="To">Recipient Address (Bare or Full JID).</param>
		/// <param name="Message">Optional message included in message.</param>
		public async Task SendContractProposal(Contract Contract, string Role, string To, string Message)
		{
			if (Contract.HasEncryptedParameters)
			{
				Tuple<SymmetricCipherAlgorithms, string, byte[]> T = await this.TryLoadContractSharedSecret(Contract.ContractId);

				if (!(T is null))
				{
					await this.SendContractProposal(Contract.ContractId, Role, To, Message, T.Item3, T.Item1);
					return;
				}
			}

			await this.SendContractProposal(Contract.ContractId, Role, To, Message, null, SymmetricCipherAlgorithms.Aes256);
		}

		/// <summary>
		/// Sends a contract proposal to a recipient.
		/// </summary>
		/// <param name="ContractId">ID of proposed contract.</param>
		/// <param name="Role">Proposed role of recipient.</param>
		/// <param name="To">Recipient Address (Bare or Full JID).</param>
		public Task SendContractProposal(string ContractId, string Role, string To)
		{
			return this.SendContractProposal(ContractId, Role, To, string.Empty);
		}

		/// <summary>
		/// Sends a contract proposal to a recipient.
		/// </summary>
		/// <param name="ContractId">ID of proposed contract.</param>
		/// <param name="Role">Proposed role of recipient.</param>
		/// <param name="To">Recipient Address (Bare or Full JID).</param>
		/// <param name="Message">Optional message included in message.</param>
		public Task SendContractProposal(string ContractId, string Role, string To, string Message)
		{
			return this.SendContractProposal(ContractId, Role, To, Message, null, SymmetricCipherAlgorithms.Aes256);
		}

		/// <summary>
		/// Sends a contract proposal to a recipient.
		/// </summary>
		/// <param name="ContractId">ID of proposed contract.</param>
		/// <param name="Role">Proposed role of recipient.</param>
		/// <param name="To">Recipient Address (Bare or Full JID).</param>
		/// <param name="Message">Optional message included in message.</param>
		/// <param name="Key">Key used to protect confidential parameters in contract.</param>
		/// <param name="KeyAlgorithm">Key algorithm used to protect confidential parameters in contract.</param>
		public async Task SendContractProposal(string ContractId, string Role, string To, string Message, byte[] Key,
			SymmetricCipherAlgorithms KeyAlgorithm)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<contractProposal xmlns=\"");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("\" contractId=\"");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("\" role=\"");
			Xml.Append(XML.Encode(Role));

			if (!string.IsNullOrEmpty(Message))
			{
				Xml.Append("\" message=\"");
				Xml.Append(XML.Encode(Message));
			}

			Xml.Append('"');

			if (Key is null)
			{
				Xml.Append("/>");

				if (EndpointSecurity.TryGetEndpointSecurity(this.client, out EndpointSecurity E2ee))
				{
					await E2ee.SendMessage(this.client, E2ETransmission.NormalIfNotE2E, QoSLevel.Unacknowledged, MessageType.Normal,
						string.Empty, To, Xml.ToString(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, null, null);
				}
				else
				{
					await this.client.SendMessage(MessageType.Normal, To, Xml.ToString(), string.Empty, string.Empty, string.Empty,
						string.Empty, string.Empty);
				}
			}
			else
			{
				Xml.Append("><sharedSecret key=\"");
				Xml.Append(Convert.ToBase64String(Key));
				Xml.Append("\" algorithm=\"");

				switch (KeyAlgorithm)
				{
					case SymmetricCipherAlgorithms.Aes256:
						Xml.Append("aes");
						break;

					case SymmetricCipherAlgorithms.ChaCha20:
						Xml.Append("cha");
						break;

					case SymmetricCipherAlgorithms.AeadChaCha20Poly1305:
						Xml.Append("acp");
						break;

					default:
						throw new ArgumentException("Algorithm not recognized.", nameof(KeyAlgorithm));
				}

				Xml.Append("\"/></contractProposal>");

				if (!EndpointSecurity.TryGetEndpointSecurity(this.client, out EndpointSecurity E2ee))
					throw new InvalidOperationException("End-to-End encryption not enabled.");

				if (XmppClient.GetBareJID(To) == To)
				{
					RosterItem Item = this.client[To]
						?? throw new ArgumentException("Recipient not in roster.", nameof(To));

					To = Item.LastPresenceFullJid;
					if (string.IsNullOrEmpty(To))
						throw new ArgumentException("Recipient not online.", nameof(To));
				}

				await E2ee.SendMessage(this.client, E2ETransmission.AssertE2E, QoSLevel.Unacknowledged, MessageType.Normal,
					string.Empty, To, Xml.ToString(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, null, null);
			}
		}

		private async Task ContractProposalMessageHandler(object Sender, MessageEventArgs e)
		{
			string ContractId = XML.Attribute(e.Content, "contractId");
			string Role = XML.Attribute(e.Content, "role");
			string Message = XML.Attribute(e.Content, "message");
			byte[] Key = null;
			SymmetricCipherAlgorithms KeyAlgorithm = SymmetricCipherAlgorithms.Aes256;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (N is XmlElement E && E.LocalName == "sharedSecret" && E.NamespaceURI == e.Content.NamespaceURI)
				{
					if (!e.UsesE2eEncryption)
					{
						this.client.Error("Confidential Proposal not sent using end-to-end encryption. Message discarded.");
						return;
					}

					try
					{
						Key = Convert.FromBase64String(XML.Attribute(E, "key"));
					}
					catch (Exception)
					{
						this.client.Error("Invalid base64-encoded shared secret. Message discarded.");
						return;
					}

					string Cipher = XML.Attribute(E, "algorithm");

					switch (Cipher)
					{
						case "aes":
							KeyAlgorithm = SymmetricCipherAlgorithms.Aes256;
							break;

						case "cha":
							KeyAlgorithm = SymmetricCipherAlgorithms.ChaCha20;
							break;

						case "acp":
							KeyAlgorithm = SymmetricCipherAlgorithms.AeadChaCha20Poly1305;
							break;

						default:
							this.client.Error("Unrecognized key algorithm. Message discarded.");
							return;
					}
				}
			}

			if (!(Key is null))
				await this.SaveContractSharedSecret(ContractId, e.FromBareJID, Key, KeyAlgorithm, true);

			await this.ContractProposalReceived.Raise(this, new ContractProposalEventArgs(e, ContractId, Role, Message, Key, KeyAlgorithm));
		}

		internal async Task<bool> SaveContractSharedSecret(string ContractId, string CreatorJid, byte[] Key,
			SymmetricCipherAlgorithms KeyAlgorithm, bool OnlyIfNew)
		{
			if (OnlyIfNew)
			{
				ContractSharedSecretState State = await this.GetContractStateAsync(ContractId);

				if (!(State is null) && State.HasSharedSecret)
					return false;

				if (!(await this.TryLoadLegacyContractSharedSecretAsync(ContractId, true) is null))
					return false;
			}

			return await this.SaveContractStateAsync(ContractId, CreatorJid, Key, KeyAlgorithm);
		}

		internal async Task<Tuple<SymmetricCipherAlgorithms, string, byte[]>> TryLoadContractSharedSecret(string ContractId)
		{
			ContractSharedSecretState State = await this.GetContractStateAsync(ContractId);
			Tuple<SymmetricCipherAlgorithms, string, byte[]> Result = this.TryLoadContractSharedSecret(State);

			if (!(Result is null))
				return Result;

			if (!(State is null))
				return null;

			return await this.TryLoadLegacyContractSharedSecretAsync(ContractId, true);
		}

		/// <summary>
		/// Event raised when a new contract proposal has been received.
		/// </summary>
		public event EventHandlerAsync<ContractProposalEventArgs> ContractProposalReceived = null;

		#endregion

		#region Get Schemas

		/// <summary>
		/// Gets available schemas.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSchemas(EventHandlerAsync<SchemaReferencesEventArgs> Callback, object State)
		{
			return this.GetSchemas(this.componentAddress, Callback, State);
		}

		/// <summary>
		/// Gets available schemas.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSchemas(string Address, EventHandlerAsync<SchemaReferencesEventArgs> Callback, object State)
		{
			return this.client.SendIqGet(Address, "<getSchemas xmlns='" + NamespaceSmartContractsCurrent + "'/>",
				async (Sender, e) =>
				{
					XmlElement E = e.FirstElement;
					List<SchemaReference> Schemas = new List<SchemaReference>();

					if (e.Ok && !(E is null) && E.LocalName == "schemas")
					{
						foreach (XmlNode N in E.ChildNodes)
						{
							if (N is XmlElement E2 && E2.LocalName == "schemaRef")
							{
								string Namespace = XML.Attribute(E2, "namespace");
								List<SchemaDigest> Digests = new List<SchemaDigest>();

								foreach (XmlNode N2 in E2.ChildNodes)
								{
									if (N2 is XmlElement E3 && E3.LocalName == "digest")
									{
										if (!Enum.TryParse(XML.Attribute(E3, "function"), out HashFunction Function))
											continue;

										byte[] Digest = Convert.FromBase64String(E3.InnerText);

										Digests.Add(new SchemaDigest(Function, Digest));
									}
								}

								Schemas.Add(new SchemaReference(Namespace, Digests.ToArray()));
							}
						}
					}
					else
						e.Ok = false;

					await Callback.Raise(this, new SchemaReferencesEventArgs(e, Schemas.ToArray()));

				}, State);
		}

		/// <summary>
		/// Gets available schemas.
		/// </summary>
		/// <returns>XML Schema references.</returns>
		public Task<SchemaReference[]> GetSchemasAsync()
		{
			return this.GetSchemasAsync(this.componentAddress);
		}

		/// <summary>
		/// Gets available schemas.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <returns>XML Schema references.</returns>
		public async Task<SchemaReference[]> GetSchemasAsync(string Address)
		{
			TaskCompletionSource<SchemaReference[]> Result = new TaskCompletionSource<SchemaReference[]>();

			await this.GetSchemas(Address, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.References);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get schemas."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Schema

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSchema(string Namespace, EventHandlerAsync<SchemaEventArgs> Callback, object State)
		{
			return this.GetSchema(this.componentAddress, Namespace, null, Callback, State);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <param name="Digest">Specifies a specific schema version. If not provided (or null), the most recently recorded schema will be returned.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSchema(string Namespace, SchemaDigest Digest, EventHandlerAsync<SchemaEventArgs> Callback, object State)
		{
			return this.GetSchema(this.componentAddress, Namespace, Digest, Callback, State);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetSchema(string Address, string Namespace, EventHandlerAsync<SchemaEventArgs> Callback, object State)
		{
			return this.GetSchema(Address, Namespace, null, Callback, State);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <param name="Digest">Specifies a specific schema version. If not provided (or null), the most recently recorded schema will be returned.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public async Task GetSchema(string Address, string Namespace, SchemaDigest Digest, EventHandlerAsync<SchemaEventArgs> Callback, object State)
		{
			SchemaReferenceEventArgs e = new SchemaReferenceEventArgs(Namespace, Digest);
			await GetLocalSchema.Raise(this, e, false);

			if (!(e.XmlSchema is null))
			{
				if (!(Callback is null))
				{
					XmlDocument Doc = new XmlDocument();
					XmlElement Empty = Doc.CreateElement("Local");

					IqResultEventArgs e0 = new IqResultEventArgs(Empty, string.Empty, string.Empty, string.Empty, true, State);
					SchemaEventArgs e2 = new SchemaEventArgs(e0, e.XmlSchema);
					await Callback.Raise(this, e2);
				}

				return;
			}

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getSchema xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' namespace='");
			Xml.Append(XML.Encode(Namespace));

			if (Digest is null)
				Xml.Append("'/>");
			else
			{
				Xml.Append("'><digest function='");
				Xml.Append(Digest.Function.ToString());
				Xml.Append("'>");
				Xml.Append(Convert.ToBase64String(Digest.Digest));
				Xml.Append("</digest></getSchema>");
			}

			await this.client.SendIqGet(Address, Xml.ToString(),
				async (Sender, e) =>
				{
					XmlElement E = e.FirstElement;
					byte[] Schema = null;

					if (e.Ok && !(E is null) && E.LocalName == "schema")
						Schema = Convert.FromBase64String(E.InnerText);
					else
						e.Ok = false;

					await Callback.Raise(this, new SchemaEventArgs(e, Schema));

				}, State);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <returns>Binary XML schema.</returns>
		public Task<byte[]> GetSchemaAsync(string Namespace)
		{
			return this.GetSchemaAsync(this.componentAddress, Namespace, null);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <param name="Digest">Specifies a specific schema version. If not provided (or null), the most recently recorded schema will be returned.</param>
		/// <returns>Binary XML schema.</returns>
		public Task<byte[]> GetSchemaAsync(string Namespace, SchemaDigest Digest)
		{
			return this.GetSchemaAsync(this.componentAddress, Namespace, Digest);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <returns>Binary XML schema.</returns>
		public Task<byte[]> GetSchemaAsync(string Address, string Namespace)
		{
			return this.GetSchemaAsync(Address, Namespace, null);
		}

		/// <summary>
		/// Gets a schema.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Namespace">Namespace of schema to get.</param>
		/// <param name="Digest">Specifies a specific schema version. If not provided (or null), the most recently recorded schema will be returned.</param>
		/// <returns>Binary XML schema.</returns>
		public async Task<byte[]> GetSchemaAsync(string Address, string Namespace, SchemaDigest Digest)
		{
			TaskCompletionSource<byte[]> Result = new TaskCompletionSource<byte[]>();

			await this.GetSchema(Address, Namespace, Digest, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Schema);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get schema."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Legal Identities of a contract

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContractLegalIdentities(string ContractId, EventHandlerAsync<LegalIdentitiesEventArgs> Callback, object State)
		{
			return this.GetContractLegalIdentities(this.GetTrustProvider(ContractId), ContractId, false, true, Callback, State);
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <param name="Current">If current legal identities are to be returned. (Default=false).</param>
		/// <param name="Historic">If legal identities at the time of signature are to be returned. (Default=true).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContractLegalIdentities(string ContractId, bool Current, bool Historic, EventHandlerAsync<LegalIdentitiesEventArgs> Callback, object State)
		{
			return this.GetContractLegalIdentities(this.GetTrustProvider(ContractId), ContractId, Current, Historic, Callback, State);
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContractLegalIdentities(string Address, string ContractId, EventHandlerAsync<LegalIdentitiesEventArgs> Callback, object State)
		{
			return this.GetContractLegalIdentities(Address, ContractId, false, true, Callback, State);
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <param name="Current">If current legal identities are to be returned. (Default=false).</param>
		/// <param name="Historic">If legal identities at the time of signature are to be returned. (Default=true).</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContractLegalIdentities(string Address, string ContractId, bool Current, bool Historic, EventHandlerAsync<LegalIdentitiesEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getLegalIdentities xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' contractId='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("' current='");
			Xml.Append(CommonTypes.Encode(Current));
			Xml.Append("' historic='");
			Xml.Append(CommonTypes.Encode(Historic));
			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), this.IdentitiesResponse, new object[] { Callback, State });
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <returns>Legal identities.</returns>
		public Task<LegalIdentity[]> GetContractLegalIdentitiesAsync(string ContractId)
		{
			return this.GetContractLegalIdentitiesAsync(this.GetTrustProvider(ContractId), ContractId, false, true);
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <param name="Current">If current legal identities are to be returned. (Default=false).</param>
		/// <param name="Historic">If legal identities at the time of signature are to be returned. (Default=true).</param>
		/// <returns>Legal identities.</returns>
		public Task<LegalIdentity[]> GetContractLegalIdentitiesAsync(string ContractId, bool Current, bool Historic)
		{
			return this.GetContractLegalIdentitiesAsync(this.GetTrustProvider(ContractId), ContractId, Current, Historic);
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <returns>Legal identities.</returns>
		public Task<LegalIdentity[]> GetContractLegalIdentitiesAsync(string Address, string ContractId)
		{
			return this.GetContractLegalIdentitiesAsync(Address, ContractId, false, true);
		}

		/// <summary>
		/// Gets available legal identities related to a contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Get legal identities related to the contract identified by this identity.</param>
		/// <param name="Current">If current legal identities are to be returned. (Default=false).</param>
		/// <param name="Historic">If legal identities at the time of signature are to be returned. (Default=true).</param>
		/// <returns>Legal identities.</returns>
		public async Task<LegalIdentity[]> GetContractLegalIdentitiesAsync(string Address, string ContractId, bool Current, bool Historic)
		{
			TaskCompletionSource<LegalIdentity[]> Result = new TaskCompletionSource<LegalIdentity[]>();

			await this.GetContractLegalIdentities(Address, ContractId, Current, Historic, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identities);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get legal identities."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Get Network Identities of a contract

		/// <summary>
		/// Gets available network identities related to a contract.
		/// </summary>
		/// <param name="ContractId">Get network identities related to the contract identified by this identity.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContractNetworkIdentities(string ContractId, EventHandlerAsync<NetworkIdentitiesEventArgs> Callback, object State)
		{
			return this.GetContractNetworkIdentities(this.GetTrustProvider(ContractId), ContractId, Callback, State);
		}

		/// <summary>
		/// Gets available network identities related to a contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Get network identities related to the contract identified by this identity.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task GetContractNetworkIdentities(string Address, string ContractId, EventHandlerAsync<NetworkIdentitiesEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<getNetworkIdentities xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' contractId='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("'/>");

			return this.client.SendIqGet(Address, Xml.ToString(), async (Sender, e) =>
			{
				NetworkIdentity[] Identities = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "networkIdentities")
				{
					List<NetworkIdentity> IdentitiesList = new List<NetworkIdentity>();

					foreach (XmlNode N in E.ChildNodes)
					{
						if (N is XmlElement E2 && E2.LocalName == "networkIdentity")
						{
							string BareJid = XML.Attribute(E2, "bareJid");
							string LegalId = XML.Attribute(E2, "legalId");

							IdentitiesList.Add(new NetworkIdentity(BareJid, LegalId));
						}
					}

					Identities = IdentitiesList.ToArray();
				}
				else
					e.Ok = false;

				await Callback.Raise(this, new NetworkIdentitiesEventArgs(e, Identities));
			}, State);
		}

		/// <summary>
		/// Gets available network identities related to a contract.
		/// </summary>
		/// <param name="ContractId">Get network identities related to the contract identified by this identity.</param>
		/// <returns>Network identities.</returns>
		public Task<NetworkIdentity[]> GetContractNetworkIdentitiesAsync(string ContractId)
		{
			return this.GetContractNetworkIdentitiesAsync(this.GetTrustProvider(ContractId), ContractId);
		}

		/// <summary>
		/// Gets available network identities related to a contract.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Get network identities related to the contract identified by this identity.</param>
		/// <returns>Network identities.</returns>
		public async Task<NetworkIdentity[]> GetContractNetworkIdentitiesAsync(string Address, string ContractId)
		{
			TaskCompletionSource<NetworkIdentity[]> Result = new TaskCompletionSource<NetworkIdentity[]>();

			await this.GetContractNetworkIdentities(Address, ContractId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identities);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to get network identities."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Search Public Contracts

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Filter">Search filters.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Search(SearchFilter[] Filter, EventHandlerAsync<SearchResultEventArgs> Callback, object State)
		{
			return this.Search(this.componentAddress, 0, int.MaxValue, Filter, Callback, State);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Filter">Search filters.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Search(string Address, SearchFilter[] Filter, EventHandlerAsync<SearchResultEventArgs> Callback, object State)
		{
			return this.Search(Address, 0, int.MaxValue, Filter, Callback, State);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Filter">Search filters.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Search(int Offset, int MaxCount, SearchFilter[] Filter, EventHandlerAsync<SearchResultEventArgs> Callback, object State)
		{
			return this.Search(this.componentAddress, Offset, MaxCount, Filter, Callback, State);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Filter">Search filters.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to the callback method.</param>
		public Task Search(string Address, int Offset, int MaxCount, SearchFilter[] Filter, EventHandlerAsync<SearchResultEventArgs> Callback, object State)
		{
			if (Offset < 0)
				throw new ArgumentException("Offsets cannot be negative.", nameof(Offset));

			if (MaxCount <= 0)
				throw new ArgumentException("Must be postitive.", nameof(MaxCount));

			StringBuilder Xml = new StringBuilder();

			Xml.Append("<searchPublicContracts xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);

			if (Offset > 0)
			{
				Xml.Append("' offset='");
				Xml.Append(Offset.ToString());
			}

			if (MaxCount < int.MaxValue)
			{
				Xml.Append("' maxCount='");
				Xml.Append(MaxCount.ToString());
			}

			Xml.Append("'>");

			Filter = (SearchFilter[])Filter.Clone();
			Array.Sort(Filter, (f1, f2) => f1.Order - f2.Order);

			int PrevOrder = 0;
			int PrevOrderCount = 0;
			int Order;

			foreach (SearchFilter F in Filter)
			{
				Order = F.Order;
				if (Order != PrevOrder)
				{
					PrevOrder = Order;
					PrevOrderCount = 1;
				}
				else
				{
					PrevOrderCount++;
					if (PrevOrderCount >= F.MaxOccurs)
					{
						throw new ArgumentException("Maximum number of occurrences of " + F.GetType().FullName + " in a search is " +
							F.MaxOccurs.ToString() + ".", nameof(Filter));
					}
				}

				F.Serialize(Xml);
			}

			Xml.Append("</searchPublicContracts>");

			return this.client.SendIqGet(Address, Xml.ToString(), async (Sender, e) =>
			{
				XmlElement E = e.FirstElement;
				List<string> IDs = null;
				bool More = false;

				if (e.Ok && !(E is null) && E.LocalName == "searchResult")
				{
					More = XML.Attribute(E, "more", false);
					IDs = new List<string>();

					foreach (XmlNode N in E.ChildNodes)
					{
						if (N is XmlElement E2 && E2.LocalName == "ref")
						{
							string Id = XML.Attribute(E2, "id");
							IDs.Add(Id);
						}
					}
				}
				else
					e.Ok = false;

				await Callback.Raise(this, new SearchResultEventArgs(e, Offset, MaxCount, More, IDs?.ToArray()));
			}, State);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Filter">Search filters.</param>
		/// <returns>Search result.</returns>
		public Task<SearchResultEventArgs> SearchAsync(SearchFilter[] Filter)
		{
			return this.SearchAsync(this.componentAddress, 0, int.MaxValue, Filter);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Filter">Search filters.</param>
		public Task<SearchResultEventArgs> SearchAsync(string Address, SearchFilter[] Filter)
		{
			return this.SearchAsync(Address, 0, int.MaxValue, Filter);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Filter">Search filters.</param>
		public Task<SearchResultEventArgs> SearchAsync(int Offset, int MaxCount, SearchFilter[] Filter)
		{
			return this.SearchAsync(this.componentAddress, Offset, MaxCount, Filter);
		}

		/// <summary>
		/// Performs a search of public smart contracts.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="Offset">Result will start with the response at this offset into result set.</param>
		/// <param name="MaxCount">Result will be limited to this number of items.</param>
		/// <param name="Filter">Search filters.</param>
		public async Task<SearchResultEventArgs> SearchAsync(string Address, int Offset, int MaxCount, SearchFilter[] Filter)
		{
			TaskCompletionSource<SearchResultEventArgs> Result = new TaskCompletionSource<SearchResultEventArgs>();

			await this.Search(Address, Offset, MaxCount, Filter, (Sender, e) =>
			{
				Result.TrySetResult(e);
				return Task.CompletedTask;
			}, null);

			return await Result.Task;
		}

		#endregion

		#region Identity petitions

		/// <summary>
		/// Sends a petition to the owner of a legal identity, to access the information in the identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionIdentityAsync(string LegalId, string PetitionId, string Purpose)
		{
			return this.PetitionIdentityAsync(this.GetTrustProvider(LegalId), LegalId, PetitionId, Purpose, null, null, null);
		}

		/// <summary>
		/// Sends a petition to the owner of a legal identity, to access the information in the identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionIdentityAsync(string Address, string LegalId, string PetitionId, string Purpose)
		{
			return this.PetitionIdentityAsync(Address, LegalId, PetitionId, Purpose, null, null, null);
		}

		/// <summary>
		/// Sends a petition to the owner of a legal identity, to access the information in the identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition.</param>
		public Task PetitionIdentityAsync(string Address, string LegalId, string PetitionId, string Purpose, string ContextXml)
		{
			return this.PetitionIdentityAsync(Address, LegalId, PetitionId, Purpose, ContextXml, null, null);
		}

		/// <summary>
		/// Sends a petition to the owner of a legal identity, to access the information in the identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="Properties">Names of the properties you need. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of the attachments you need (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public Task PetitionIdentityAsync(string LegalId, string PetitionId, string Purpose,
			string[] Properties, string[] Attachments)
		{
			return this.PetitionIdentityAsync(this.GetTrustProvider(LegalId), LegalId, PetitionId, Purpose, null,
				Properties, Attachments);
		}

		/// <summary>
		/// Sends a petition to the owner of a legal identity, to access the information in the identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="Properties">Names of the properties you need. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of the attachments you need (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public Task PetitionIdentityAsync(string Address, string LegalId, string PetitionId, string Purpose,
			string[] Properties, string[] Attachments)
		{
			return this.PetitionIdentityAsync(Address, LegalId, PetitionId, Purpose, null,
				Properties, Attachments);
		}

		/// <summary>
		/// Sends a petition to the owner of a legal identity, to access the information in the identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition.</param>
		/// <param name="Properties">Names of the properties you need. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of the attachments you need (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public async Task PetitionIdentityAsync(string Address, string LegalId, string PetitionId, string Purpose, string ContextXml,
			string[] Properties, string[] Attachments)
		{
			StringBuilder Xml = new StringBuilder();
			byte[] Nonce = this.RandomBytes(32);

			string NonceStr = Convert.ToBase64String(Nonce);
			byte[] Data = Encoding.UTF8.GetBytes(PetitionId + ":" + LegalId + ":" + Purpose + ":" + NonceStr + ":" + this.client.BareJID.ToLower());
			byte[] Signature = await this.SignAsync(Data, SignWith.LatestApprovedId);

			Xml.Append("<petitionIdentity xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(LegalId));
			Xml.Append("' pid='");
			Xml.Append(XML.Encode(PetitionId));
			Xml.Append("' purpose='");
			Xml.Append(XML.Encode(Purpose));
			Xml.Append("' nonce='");
			Xml.Append(NonceStr);
			Xml.Append("' s='");
			Xml.Append(Convert.ToBase64String(Signature));

			Xml.Append("'>");

			AppendHints(Xml, Properties, Attachments);

			if (!string.IsNullOrEmpty(ContextXml))
				Xml.Append(ContextXml);

			Xml.Append("</petitionIdentity>");

			await this.client.IqSetAsync(Address, Xml.ToString());
		}

		private static void AppendHints(StringBuilder Xml, string[] Properties, string[] Attachments)
		{
			if (!(Properties is null))
			{
				Xml.Append("<properties>");

				foreach (string Property in Properties)
				{
					Xml.Append("<property>");
					Xml.Append(XML.Encode(Property));
					Xml.Append("</property>");
				}

				Xml.Append("</properties>");
			}

			if (!(Attachments is null))
			{
				Xml.Append("<attachments>");

				foreach (string Attachment in Attachments)
				{
					Xml.Append("<attachment>");
					Xml.Append(XML.Encode(Attachment));
					Xml.Append("</attachment>");
				}

				Xml.Append("</attachments>");
			}
		}

		/// <summary>
		/// Sends a response to a petition for information about a legal identity.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		public Task PetitionIdentityResponseAsync(string LegalId, string PetitionId, string RequestorBareJid, bool Response)
		{
			return this.PetitionIdentityResponseAsync(this.GetTrustProvider(LegalId), 
				LegalId, PetitionId, RequestorBareJid, Response, null);
		}

		/// <summary>
		/// Sends a response to a petition for information about a legal identity.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition response.</param>
		public Task PetitionIdentityResponseAsync(string LegalId, string PetitionId, string RequestorBareJid, bool Response, string ContextXml)
		{
			return this.PetitionIdentityResponseAsync(this.GetTrustProvider(LegalId), 
				LegalId, PetitionId, RequestorBareJid, Response, ContextXml);
		}

		/// <summary>
		/// Sends a response to a petition for information about a legal identity.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		public Task PetitionIdentityResponseAsync(string Address, string LegalId, 
			string PetitionId, string RequestorBareJid, bool Response)
		{
			return this.PetitionIdentityResponseAsync(Address, LegalId, PetitionId, 
				RequestorBareJid, Response, null);
		}

		/// <summary>
		/// Sends a response to a petition for information about a legal identity.
		/// When a petition is received, the <see cref="PetitionForIdentityReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedIdentityResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition response.</param>
		public async Task PetitionIdentityResponseAsync(string Address, string LegalId, 
			string PetitionId, string RequestorBareJid, bool Response, string ContextXml)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<petitionIdentityResponse xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(LegalId));
			Xml.Append("' pid='");
			Xml.Append(XML.Encode(PetitionId));
			Xml.Append("' jid='");
			Xml.Append(XML.Encode(RequestorBareJid));
			Xml.Append("' response='");
			Xml.Append(CommonTypes.Encode(Response));

			if (string.IsNullOrEmpty(ContextXml))
				Xml.Append("'/>");
			else
			{
				Xml.Append("'>");
				Xml.Append(ContextXml);
				Xml.Append("</petitionIdentityResponse>");
			}

			await this.client.IqSetAsync(Address, Xml.ToString());
		}

		private async Task PetitionIdentityMessageHandler(object Sender, MessageEventArgs e)
		{
			string LegalId = XML.Attribute(e.Content, "id");
			string PetitionId = XML.Attribute(e.Content, "pid");
			string Purpose = XML.Attribute(e.Content, "purpose");
			string From = XML.Attribute(e.Content, "from");
			string ClientEndpoint = XML.Attribute(e.Content, "clientEp");

			if (!TryGetContext(e.Content, out XmlElement Context, out string _,
				out string[] Properties, out string[] Attachments, out LegalIdentity Identity))
			{
				this.client.Error("Invalid context. Ignoring message.");
				return;
			}

			if (Identity is null)
			{
				this.client.Error("No identity in message. Ignoring message.");
				return;
			}

			if (string.Compare(e.FromBareJID, this.componentAddress, true) == 0)
			{
				await this.Validate(Identity, true, async (sender2, e2) =>
				{
					if (e2.Status != IdentityStatus.Valid)
					{
						this.client.Error("Invalid legal identity received and discarded: " +
							e2.Status.ToString());

						Log.Warning("Invalid legal identity received and discarded.", this.client.BareJID, e.From,
							new KeyValuePair<string, object>("Status", e2.Status));
						return;
					}

					await this.PetitionForIdentityReceived.Raise(this, new LegalIdentityPetitionEventArgs(e,
						Identity, From, LegalId, PetitionId, Purpose, ClientEndpoint, Context, Properties, Attachments));
				}, null);
			}
		}

		/// <summary>
		/// Checks if an element in a petition, or in the answer to one, can be its context. The context comes from the other client, and uses another
		/// namespace than the petition. Everything else comes from the server, such as the identity of the other client.
		/// </summary>
		/// <param name="Petition">Petition, or answer to a petition.</param>
		/// <param name="E">Child element.</param>
		/// <returns>If the element can be a context.</returns>
		private static bool CanBeContext(XmlElement Petition, XmlElement E)
		{
			return !IsNamespaceLegalIdentity(E.NamespaceURI) &&
				!(IsNamespaceSmartContract(E.NamespaceURI) && IsNamespaceSmartContract(Petition.NamespaceURI));
		}

		private static bool TryGetContext(XmlElement Query, out XmlElement Context,
			out string Content, out string[] Properties, out string[] Attachments,
			out LegalIdentity Identity)
		{
			ChunkedList<string> PropertyList = null;
			ChunkedList<string> AttachmentList = null;
			Context = null;
			Properties = null;
			Attachments = null;
			Content = null;
			Identity = null;

			foreach (XmlNode N in Query)
			{
				if (!(N is XmlElement E))
					continue;

				if (CanBeContext(Query, E))
				{
					if (!(Context is null))
						return false;

					Context = E;
					continue;
				}

				switch (E.LocalName)
				{
					case "identity":
						if (!(Identity is null))
							return false;

						Identity = LegalIdentity.Parse(E);
						continue;

					case "content":
						if (string.IsNullOrEmpty(Content))
						{
							Content = E.InnerText;
							continue;
						}
						else
							return false;

					case "properties":
						PropertyList ??= new ChunkedList<string>();	// An empty list means no properties are requested.

						foreach (XmlNode N2 in E.ChildNodes)
						{
							if (!(N2 is XmlElement E2))
								continue;

							if (E2.LocalName == "property")
								PropertyList.Add(E2.InnerText);
							else
								return false;
						}
						continue;

					case "attachments":
						AttachmentList ??= new ChunkedList<string>();	// An empty list means no attachments are requested.

						foreach (XmlNode N2 in E.ChildNodes)
						{
							if (!(N2 is XmlElement E2))
								continue;

							if (E2.LocalName == "attachment")
								AttachmentList.Add(E2.InnerText);
							else
								return false;
						}
						continue;
				}
			}

			Properties = PropertyList?.ToArray();
			Attachments = AttachmentList?.ToArray();

			return true;
		}

		/// <summary>
		/// Event raised when someone requests access to one of the legal identities owned by the client.
		/// </summary>
		public event EventHandlerAsync<LegalIdentityPetitionEventArgs> PetitionForIdentityReceived = null;

		private async Task PetitionIdentityResponseMessageHandler(object Sender, MessageEventArgs e)
		{
			string PetitionId = XML.Attribute(e.Content, "pid");
			bool Response = XML.Attribute(e.Content, "response", false);
			string ClientEndpoint = XML.Attribute(e.Content, "clientEp");
			LegalIdentity Identity = null;
			XmlElement Context = null;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				bool IsContext = CanBeContext(e.Content, E);

				if (IsContext && Context is null)
					Context = E;
				else if (!IsContext && E.LocalName == "identity" && Identity is null)
					Identity = LegalIdentity.Parse(E);
				else
				{
					this.client.Warning("Invalid content. Response ignored.");
					return;
				}
			}

			if (!Response || this.IsFromTrustProvider(Identity?.Id, Identity?.Provider, e.FromBareJID))
				await this.PetitionedIdentityResponseReceived.Raise(this, new LegalIdentityPetitionResponseEventArgs(e, Identity, PetitionId, Response, ClientEndpoint, Context));
			else
				this.client.Warning("Sender invalid. Response ignored.");
		}

		/// <summary>
		/// Event raised when a response to an identity petition has been received by the client.
		/// </summary>
		public event EventHandlerAsync<LegalIdentityPetitionResponseEventArgs> PetitionedIdentityResponseReceived = null;

		#endregion

		#region Signature petitions

		/// <summary>
		/// Sends a petition to a third party to request a digital signature of some content. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionSignatureAsync(string LegalId, byte[] Content, string PetitionId, string Purpose)
		{
			return this.PetitionSignatureAsync(this.GetTrustProvider(LegalId), LegalId, Content, PetitionId, Purpose, false, null, null, null);
		}

		/// <summary>
		/// Sends a petition to a third party to request a digital signature of some content. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionSignatureAsync(string Address, string LegalId, byte[] Content, string PetitionId, string Purpose)
		{
			return this.PetitionSignatureAsync(Address, LegalId, Content, PetitionId, Purpose, false, null, null, null);
		}

		/// <summary>
		/// Sends a petition to a third party to request a digital signature of some content. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition.</param>
		public Task PetitionSignatureAsync(string Address, string LegalId, byte[] Content, string PetitionId, string Purpose, string ContextXml)
		{
			return this.PetitionSignatureAsync(Address, LegalId, Content, PetitionId, Purpose, false, ContextXml, null, null);
		}

		/// <summary>
		/// Sends a petition to a third party to request a digital signature of some content. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="Properties">Names of the properties you need. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of the attachments you need (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public Task PetitionSignatureAsync(string LegalId, byte[] Content, string PetitionId, string Purpose,
			string[] Properties, string[] Attachments)
		{
			return this.PetitionSignatureAsync(this.GetTrustProvider(LegalId), LegalId, Content, PetitionId, Purpose, false, null,
				Properties, Attachments);
		}

		/// <summary>
		/// Sends a petition to a third party to request a digital signature of some content. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="Properties">Names of the properties you need. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of the attachments you need (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public Task PetitionSignatureAsync(string Address, string LegalId, byte[] Content, string PetitionId, string Purpose,
			string[] Properties, string[] Attachments)
		{
			return this.PetitionSignatureAsync(Address, LegalId, Content, PetitionId, Purpose, false, null,
				Properties, Attachments);
		}

		/// <summary>
		/// Sends a petition to a third party to request a digital signature of some content. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition.</param>
		/// <param name="Properties">Names of the properties you need. If the petition is accepted, only
		/// these are returned. If null, all properties are returned.</param>
		/// <param name="Attachments">Names of the attachments you need (file names without extensions).
		/// If the petition is accepted, only these are returned. If null, all attachments are returned.</param>
		public Task PetitionSignatureAsync(string Address, string LegalId, byte[] Content, string PetitionId, string Purpose, string ContextXml,
			string[] Properties, string[] Attachments)
		{
			return this.PetitionSignatureAsync(Address, LegalId, Content, PetitionId, Purpose, false, ContextXml,
				Properties, Attachments);
		}

		private Task PetitionSignatureAsync(string Address, string LegalId, byte[] Content, string PetitionId,
			string Purpose, bool PeerReview, string ContextXml, string[] Properties, string[] Attachments)
		{
			return this.PetitionSignatureAsync(Address, LegalId, Content, PetitionId, Purpose, PeerReview, null, ContextXml,
				Properties, Attachments);
		}

		private async Task PetitionSignatureAsync(string Address, string LegalId, byte[] Content, string PetitionId,
			string Purpose, bool PeerReview, string ApplicationId, string ContextXml, string[] Properties, string[] Attachments)
		{
			if (this.contentPerPid.TryGetValue(PetitionId, out PetitionedContent Rec))
			{
				if (Convert.ToBase64String(Content) != Convert.ToBase64String(Rec.Content) || PeerReview != Rec.PeerReview)
					throw new InvalidOperationException("Petition ID must be unique for outstanding petitions.");

				if (!Rec.Failed)
					return;

				Rec.Failed = false;
			}
			else
			{
				Rec = new PetitionedContent(Content, PeerReview);
				this.contentPerPid[PetitionId] = Rec;
			}

			try
			{
				await this.SendSignaturePetitionAsync(Address, LegalId, Content, PetitionId, Purpose, PeerReview, ApplicationId,
					ContextXml, Properties, Attachments);
			}
			catch (Exception)
			{
				// The petition can be sent again. The content is still remembered: If there was no answer in time, the petition
				// may have been received anyway, and a response can follow.

				Rec.Failed = true;
				throw;
			}
		}

		private async Task SendSignaturePetitionAsync(string Address, string LegalId, byte[] Content, string PetitionId,
			string Purpose, bool PeerReview, string ApplicationId, string ContextXml, string[] Properties, string[] Attachments)
		{
			StringBuilder Xml = new StringBuilder();
			byte[] Nonce = this.RandomBytes(32);

			string NonceStr = Convert.ToBase64String(Nonce);
			string ContentStr = Convert.ToBase64String(Content);
			byte[] Data = Encoding.UTF8.GetBytes(PetitionId + ":" + LegalId + ":" + Purpose + ":" + NonceStr + ":" + this.client.BareJID.ToLower() + ":" + ContentStr);
			byte[] Signature = await this.SignAsync(Data, PeerReview ? SignWith.CurrentKeys : SignWith.LatestApprovedId);

			Xml.Append("<petitionSignature xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(LegalId));
			Xml.Append("' pid='");
			Xml.Append(XML.Encode(PetitionId));
			Xml.Append("' purpose='");
			Xml.Append(XML.Encode(Purpose));
			Xml.Append("' nonce='");
			Xml.Append(NonceStr);
			Xml.Append("' s='");
			Xml.Append(Convert.ToBase64String(Signature));
			Xml.Append("'>");
			AppendHints(Xml, Properties, Attachments);

			if (!string.IsNullOrEmpty(ContentStr))
			{
				Xml.Append("<content>");
				Xml.Append(ContentStr);
				Xml.Append("</content>");
			}

			if (!string.IsNullOrEmpty(ContextXml))
				Xml.Append(ContextXml);

			Xml.Append("</petitionSignature>");

			// Must be done after signing, as it may otherwise cause the callstack checks to fail,
			// and before sending the petition, as the reviewer may send messages immediately.

			if (PeerReview)
				await this.RememberPeerReview(PetitionId, LegalId, ApplicationId);

			await this.client.IqSetAsync(Address, Xml.ToString());
		}

		/// <summary>
		/// Sends a response to a petition for a signature by the client.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="Signature">Digital signature of content, made by the legal identity.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		public Task PetitionSignatureResponseAsync(string LegalId, byte[] Content,
			byte[] Signature, string PetitionId, string RequestorBareJid, bool Response)
		{
			return this.PetitionSignatureResponseAsync(this.GetTrustProvider(LegalId), 
				LegalId, Content, Signature, PetitionId, RequestorBareJid, Response, null);
		}

		/// <summary>
		/// Sends a response to a petition for a signature by the client.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="Signature">Digital signature of content, made by the legal identity.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition response.</param>
		public Task PetitionSignatureResponseAsync(string LegalId, byte[] Content,
			byte[] Signature, string PetitionId, string RequestorBareJid, bool Response, 
			string ContextXml)
		{
			return this.PetitionSignatureResponseAsync(this.GetTrustProvider(LegalId), 
				LegalId, Content, Signature, PetitionId, RequestorBareJid, Response, 
				ContextXml);
		}

		/// <summary>
		/// Sends a response to a petition for a signature by the client.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="Signature">Digital signature of content, made by the legal identity.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		public Task PetitionSignatureResponseAsync(string Address, string LegalId, 
			byte[] Content, byte[] Signature, string PetitionId, string RequestorBareJid, 
			bool Response)
		{
			return this.PetitionSignatureResponseAsync(Address, LegalId, Content, 
				Signature, PetitionId, RequestorBareJid, Response, null);
		}

		/// <summary>
		/// Sends a response to a petition for a signature by the client.
		/// When a petition is received, the <see cref="PetitionForSignatureReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedSignatureResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity petitioned.</param>
		/// <param name="Content">Content to be signed.</param>
		/// <param name="Signature">Digital signature of content, made by the legal identity.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition response.</param>
		public async Task PetitionSignatureResponseAsync(string Address, string LegalId, 
			byte[] Content, byte[] Signature, string PetitionId, string RequestorBareJid, 
			bool Response, string ContextXml)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<petitionSignatureResponse xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(LegalId));
			Xml.Append("' pid='");
			Xml.Append(XML.Encode(PetitionId));
			Xml.Append("' jid='");
			Xml.Append(XML.Encode(RequestorBareJid));
			Xml.Append("' response='");
			Xml.Append(CommonTypes.Encode(Response));
			Xml.Append("'>");

			if (Response)
			{
				Xml.Append("<content>");
				Xml.Append(Convert.ToBase64String(Content));
				Xml.Append("</content><signature>");
				Xml.Append(Convert.ToBase64String(Signature));
				Xml.Append("</signature>");
			}

			if (!string.IsNullOrEmpty(ContextXml))
				Xml.Append(ContextXml);

			Xml.Append("</petitionSignatureResponse>");

			await this.client.IqSetAsync(Address, Xml.ToString());
		}

		private async Task PetitionSignatureMessageHandler(object Sender, MessageEventArgs e)
		{
			string LegalId = XML.Attribute(e.Content, "id");
			string PetitionId = XML.Attribute(e.Content, "pid");
			string Purpose = XML.Attribute(e.Content, "purpose");
			string From = XML.Attribute(e.Content, "from");
			string ClientEndpoint = XML.Attribute(e.Content, "clientEp");
			byte[] Content;
			bool PeerReview = false;

			if (!TryGetContext(e.Content, out XmlElement Context, out string ContentStr,
				out string[] Properties, out string[] Attachments, out LegalIdentity Identity))
			{
				this.client.Error("Invalid context. Ignoring message.");
				return;
			}

			if (string.IsNullOrEmpty(ContentStr))
			{
				this.client.Error("No content in message to sign. Ignoring message.");
				return;
			}

			try
			{
				Content = Convert.FromBase64String(ContentStr);
			}
			catch (Exception)
			{
				this.client.Error("Invalid BASE64-encoded content in message to sign. Ignoring message.");
				return;
			}

			if (Identity is null)
			{
				string s = Encoding.UTF8.GetString(Content);
				if (s.StartsWith("<identity") && s.EndsWith("</identity>"))
				{
					try
					{
						XmlDocument Doc = XML.ParseXml(s);

						if (Doc.DocumentElement.LocalName == "identity")
						{
							LegalIdentity TempId = LegalIdentity.Parse(Doc.DocumentElement);

							if (TempId.State == IdentityState.Created &&
								string.Compare(TempId[PersonalInformation.JidTag], XmppClient.GetBareJID(From), true) == 0)
							{
								Identity = TempId;
								PeerReview = true;
							}
						}
					}
					catch (Exception)
					{
						// Ignore
					}
				}

				if (Identity is null)
					return;
			}

			if (string.Compare(e.FromBareJID, this.componentAddress, true) != 0)
			{
				if (string.Compare(e.FromBareJID, XmppClient.GetDomain(Identity.Id), true) != 0)
					return;

				if (!(Properties is null && Attachments is null))
				{
					// The component has not received the petition. It would return the entire identity, as it does not know what the petition lists.

					this.client.Warning("Signature petition discarded: Sender is not the legal component, and the petition lists properties or attachments: " +
						e.From + ".");
					return;
				}
			}

			EventHandlerAsync<SignaturePetitionEventArgs> h = PeerReview ? this.PetitionForPeerReviewIDReceived : this.PetitionForSignatureReceived;

			await this.Validate(Identity, !PeerReview, async (sender2, e2) =>
			{
				if (e2.Status != IdentityStatus.Valid && e2.Status != IdentityStatus.NoProviderSignature)
				{
					this.client.Error("Invalid legal identity received and discarded: " +
						e2.Status.ToString());

					Log.Warning("Invalid legal identity received and discarded.", this.client.BareJID, e.From,
						new KeyValuePair<string, object>("Status", e2.Status));

					return;
				}

				await h.Raise(this, new SignaturePetitionEventArgs(e, Identity, From, LegalId,
					PetitionId, Purpose, Content, ClientEndpoint, Context, Properties, Attachments));

			}, null);
		}

		/// <summary>
		/// Event raised when someone requests access to one of the legal identities owned by the client.
		/// </summary>
		public event EventHandlerAsync<SignaturePetitionEventArgs> PetitionForSignatureReceived = null;

		private async Task PetitionSignatureResponseMessageHandler(object Sender, MessageEventArgs e)
		{
			string PetitionId = XML.Attribute(e.Content, "pid");
			bool Response = XML.Attribute(e.Content, "response", false);
			string ClientEndpoint = XML.Attribute(e.Content, "clientEp");
			string ContentStr = string.Empty;
			byte[] Content = null;
			string SignatureStr = string.Empty;
			byte[] Signature = null;
			LegalIdentity Identity = null;
			XmlElement Context = null;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (N is XmlElement E)
				{
					if (!CanBeContext(e.Content, E))
					{
						switch (E.LocalName)
						{
							case "identity":
								if (!(Identity is null))
								{
									this.client.Warning("Invalid content. Response ignored.");
									return;
								}

								Identity = LegalIdentity.Parse(E);
								break;

							case "content":
								ContentStr = E.InnerText;
								Content = Convert.FromBase64String(ContentStr);
								break;

							case "signature":
								SignatureStr = E.InnerText;
								Signature = Convert.FromBase64String(SignatureStr);
								break;

							default:
								this.client.Warning("Invalid content. Response ignored.");
								return;
						}
					}
					else
					{
						if (!(Context is null))
						{
							this.client.Warning("Invalid content. Response ignored.");
							return;
						}

						Context = E;
					}
				}
			}

			if (!this.contentPerPid.TryGetValue(PetitionId, out PetitionedContent P))
			{
				this.client.Warning("Petition ID not recognized: " + PetitionId + ".  Response ignored.");
				return;
			}

			EventHandlerAsync<SignaturePetitionResponseEventArgs> h = P.PeerReview ? this.PetitionedPeerReviewIDResponseReceived : this.PetitionedSignatureResponseReceived;

			if (Response)
			{
				if (Identity is null)
				{
					this.client.Warning("Identity missing. Response ignored.");
					return;
				}

				if (!(Content is null))
				{
					int i, c = Content.Length;

					if (c != P.Content.Length)
					{
						this.client.Warning("Content length does not match original petition. Response ignored.");
						return;
					}

					for (i = 0; i < c; i++)
					{
						if (Content[i] != P.Content[i])
						{
							this.client.Warning("Content does not match original petition. Response ignored.");
							return;
						}
					}
				}

				if (Signature is null)
				{
					this.client.Warning("Signature missing. Response ignored.");
					return;
				}

				bool? Result = this.ValidateSignature(Identity, P.Content, Signature);
				if (!Result.HasValue)
				{
					this.client.Warning("Unable to validate signature. Response ignored.");
					return;
				}

				if (!Result.Value)
				{
					this.client.Warning("Invalid signature. Response ignored.");
					return;
				}
			}

			if (!Response || this.IsFromTrustProvider(Identity?.Id, Identity?.Provider, e.FromBareJID))
			{
				try
				{
					this.Client.Information(h.Method.Name);

					await h.Raise(this, new SignaturePetitionResponseEventArgs(e, Identity, PetitionId, Signature, Response, ClientEndpoint, Context));
				}
				finally
				{
					this.contentPerPid.Remove(PetitionId);
				}
			}
			else
				this.client.Warning("Sender invalid. Response ignored.");
		}

		/// <summary>
		/// Event raised when a response to a signature petition has been received by the client.
		/// </summary>
		public event EventHandlerAsync<SignaturePetitionResponseEventArgs> PetitionedSignatureResponseReceived = null;

		#endregion

		#region Peer Review of IDs

		/// <summary>
		/// Sends a petition to a third party to peer review a new legal identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForPeerReviewIDReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedPeerReviewIDResponseReceived"/> event is raised.
		/// 
		/// Note: This is a special case of requesting a signature from a third party. In the normal
		/// case, both parties have valid legal identities. In this case, the requestor does not need a
		/// valid legal identity. However, the legal identity must be in an applied state, and the request
		/// properly signed. The identity also needs a JID meta-data tag equal to the bare JID of the
		/// client making the petition.
		/// </summary>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Identity">Legal Identity to peer review.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionPeerReviewIDAsync(string LegalId, LegalIdentity Identity, string PetitionId, string Purpose)
		{
			return this.PetitionPeerReviewIDAsync(this.GetTrustProvider(LegalId), LegalId, Identity, PetitionId, Purpose);
		}

		/// <summary>
		/// Sends a petition to a third party to peer review a new legal identity. The petition is not
		/// guaranteed to return a response. Response is returned if the recipient accepts the petition.
		/// When a petition is received, the <see cref="PetitionForPeerReviewIDReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedPeerReviewIDResponseReceived"/> event is raised.
		/// 
		/// Note: This is a special case of requesting a signature from a third party. In the normal
		/// case, both parties have valid legal identities. In this case, the requestor does not need a
		/// valid legal identity. However, the legal identity must be in an applied state, and the request
		/// properly signed. The identity also needs a JID meta-data tag equal to the bare JID of the
		/// client making the petition.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">Legal Identity to petition.</param>
		/// <param name="Identity">Legal Identity to peer review.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionPeerReviewIDAsync(string Address, string LegalId, LegalIdentity Identity, string PetitionId, string Purpose)
		{
			StringBuilder Xml = new StringBuilder();
			Identity.Serialize(Xml, true, true, true, true, true, true, true);
			byte[] Content = Encoding.UTF8.GetBytes(Xml.ToString());

			return this.PetitionSignatureAsync(Address, LegalId, Content, PetitionId, Purpose, true, Identity.Id, null, null, null);
		}

		/// <summary>
		/// Remembers a peer review requested by the client, so that messages from the reviewer can be recognized, also
		/// after the client has been restarted.
		/// </summary>
		/// <param name="PetitionId">Petition ID.</param>
		/// <param name="ReviewerId">Legal ID of the reviewer.</param>
		/// <param name="ApplicationId">Legal ID of the application to review.</param>
		private async Task RememberPeerReview(string PetitionId, string ReviewerId, string ApplicationId)
		{
			PeerReviewState Review = new PeerReviewState()
			{
				BareJid = this.client.BareJID,
				PetitionId = PetitionId,
				ReviewerId = ReviewerId,
				ApplicationId = ApplicationId,
				Timestamp = DateTime.UtcNow
			};

			lock (this.peerReviews)
			{
				this.peerReviews[PetitionId] = Review;
			}

			await Database.FindDelete<PeerReviewState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", Review.BareJid),
				new FilterFieldEqualTo("PetitionId", PetitionId)));

			await Database.FindDelete<PeerReviewState>(new FilterAnd(
				new FilterFieldEqualTo("BareJid", Review.BareJid),
				new FilterFieldLesserThan("Timestamp", Review.Timestamp.AddDays(-RememberPeerReviewDays))));

			await Database.Insert(Review);
		}

		/// <summary>
		/// Checks that a message comes from someone the client has asked to review an identity application.
		/// </summary>
		/// <param name="From">Sender of the message.</param>
		/// <param name="IsAbout">Checks if the message is about a peer review.</param>
		/// <returns>If the client has asked the sender to perform the peer review the message is about.</returns>
		private async Task<bool> IsFromReviewer(string From, Predicate<PeerReviewState> IsAbout)
		{
			// Reviews requested since the client was started are not loaded from the database, as the message could then be
			// processed after the response that follows it.

			lock (this.peerReviews)
			{
				foreach (PeerReviewState Review in this.peerReviews.Values)
				{
					if (IsAbout(Review) && Review.IsOnReviewerServer(From))
						return true;
				}
			}

			foreach (PeerReviewState Review in await Database.Find<PeerReviewState>(
				new FilterFieldEqualTo("BareJid", this.client.BareJID)))
			{
				if (IsAbout(Review) && Review.IsOnReviewerServer(From))
					return true;
			}

			return false;
		}

		/// <summary>
		/// Event raised when someone makes a request to one of the legal identities owned by the client, for a peer review of a newly created legal identity.
		/// </summary>
		public event EventHandlerAsync<SignaturePetitionEventArgs> PetitionForPeerReviewIDReceived = null;

		/// <summary>
		/// Event raised when a response to a ID Peer Review petition has been received by the client.
		/// </summary>
		public event EventHandlerAsync<SignaturePetitionResponseEventArgs> PetitionedPeerReviewIDResponseReceived = null;

		/// <summary>
		/// Adds an attachment to a legal identity with information about a peer review of the identity.
		/// </summary>
		/// <param name="Identity">Legal Identity being reviewed.</param>
		/// <param name="ReviewerLegalIdentity">Identity of reviewer.</param>
		/// <param name="PeerSignature">Signature made by reviewer.</param>
		/// <returns>Updated identity.</returns>
		public async Task<LegalIdentity> AddPeerReviewIDAttachment(LegalIdentity Identity,
			LegalIdentity ReviewerLegalIdentity, byte[] PeerSignature)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<peerReview s='");
			Xml.Append(Convert.ToBase64String(PeerSignature));
			Xml.Append("' tp='");
			Xml.Append(XML.Encode(DateTime.UtcNow));
			Xml.Append("' xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("'><reviewed>");
			Identity.Serialize(Xml, true, true, true, true, true, true, true);
			Xml.Append("</reviewed><reviewer>");
			ReviewerLegalIdentity.Serialize(Xml, true, true, true, true, true, true, true);
			Xml.Append("</reviewer></peerReview>");

			byte[] Data = Encoding.UTF8.GetBytes(Xml.ToString());
			string FileName = ReviewerLegalIdentity.Id + ".xml";
			string ContentType = "text/xml; charset=utf-8";

			return await this.UploadLegalIdAttachmentAsync(Identity.Id, FileName, Data, ContentType);
		}

		#endregion

		#region Contract petitions

		/// <summary>
		/// Sends a petition to the parts of a smart contract, to access the information in the contract. The petition is not
		/// guaranteed to return a response. Response is returned if one of the parts accepts the petition.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionContractAsync(string ContractId, string PetitionId, string Purpose)
		{
			return this.PetitionContractAsync(this.GetTrustProvider(ContractId), ContractId, PetitionId, Purpose, null);
		}

		/// <summary>
		/// Sends a petition to the parts of a smart contract, to access the information in the contract. The petition is not
		/// guaranteed to return a response. Response is returned if one of the parts accepts the petition.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		public Task PetitionContractAsync(string Address, string ContractId, string PetitionId, string Purpose)
		{
			return this.PetitionContractAsync(Address, ContractId, PetitionId, Purpose, null);
		}

		/// <summary>
		/// Sends a petition to the parts of a smart contract, to access the information in the contract. The petition is not
		/// guaranteed to return a response. Response is returned if one of the parts accepts the petition.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="Purpose">Purpose string to show to the owner.</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition.</param>
		public async Task PetitionContractAsync(string Address, string ContractId, string PetitionId, string Purpose, string ContextXml)
		{
			StringBuilder Xml = new StringBuilder();
			byte[] Nonce = this.RandomBytes(32);

			string NonceStr = Convert.ToBase64String(Nonce);
			byte[] Data = Encoding.UTF8.GetBytes(PetitionId + ":" + ContractId + ":" + Purpose + ":" + NonceStr + ":" + this.client.BareJID.ToLower());
			byte[] Signature = await this.SignAsync(Data, SignWith.LatestApprovedId);

			Xml.Append("<petitionContract xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("' pid='");
			Xml.Append(XML.Encode(PetitionId));
			Xml.Append("' purpose='");
			Xml.Append(XML.Encode(Purpose));
			Xml.Append("' nonce='");
			Xml.Append(NonceStr);
			Xml.Append("' s='");
			Xml.Append(Convert.ToBase64String(Signature));

			if (string.IsNullOrEmpty(ContextXml))
				Xml.Append("'/>");
			else
			{
				Xml.Append("'>");
				Xml.Append(ContextXml);
				Xml.Append("</petitionContract>");
			}

			await this.client.IqSetAsync(Address, Xml.ToString());
		}

		/// <summary>
		/// Sends a response to a petition to access a smart contract.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		public Task PetitionContractResponseAsync(string ContractId, string PetitionId, 
			string RequestorBareJid, bool Response)
		{
			return this.PetitionContractResponseAsync(this.GetTrustProvider(ContractId), 
				ContractId, PetitionId, RequestorBareJid, Response, null);
		}

		/// <summary>
		/// Sends a response to a petition to access a smart contract.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition response.</param>
		public Task PetitionContractResponseAsync(string ContractId, string PetitionId, 
			string RequestorBareJid, bool Response, string ContextXml)
		{
			return this.PetitionContractResponseAsync(this.GetTrustProvider(ContractId), 
				ContractId, PetitionId, RequestorBareJid, Response, ContextXml);
		}

		/// <summary>
		/// Sends a response to a petition to access a smart contract.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		public Task PetitionContractResponseAsync(string Address, string ContractId, 
			string PetitionId, string RequestorBareJid, bool Response)
		{
			return this.PetitionContractResponseAsync(Address, ContractId, PetitionId, 
				RequestorBareJid, Response, null);
		}

		/// <summary>
		/// Sends a response to a petition to access a smart contract.
		/// When a petition for a contract is received, the <see cref="PetitionForContractReceived"/> event is raised.
		/// When a response to a petition is received, the <see cref="PetitionedContractResponseReceived"/> event is raised.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">Smart Contract to petition.</param>
		/// <param name="PetitionId">A petition identifier. This identifier will follow the petition, and can be used
		/// to identify the petition request.</param>
		/// <param name="RequestorBareJid">Bare JID of requestor.</param>
		/// <param name="Response">If the petition is accepted (true) or rejected (false).</param>
		/// <param name="ContextXml">Any machine-readable context XML element you want to include in the petition response.</param>
		public async Task PetitionContractResponseAsync(string Address, string ContractId, 
			string PetitionId, string RequestorBareJid, bool Response, string ContextXml)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<petitionContractResponse xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("' pid='");
			Xml.Append(XML.Encode(PetitionId));
			Xml.Append("' jid='");
			Xml.Append(XML.Encode(RequestorBareJid));
			Xml.Append("' response='");
			Xml.Append(CommonTypes.Encode(Response));

			if (string.IsNullOrEmpty(ContextXml))
				Xml.Append("'/>");
			else
			{
				Xml.Append("'>");
				Xml.Append(ContextXml);
				Xml.Append("</petitionContractResponse>");
			}

			await this.client.IqSetAsync(Address, Xml.ToString());
		}

		private async Task PetitionContractMessageHandler(object Sender, MessageEventArgs e)
		{
			string ContractId = XML.Attribute(e.Content, "id");
			string PetitionId = XML.Attribute(e.Content, "pid");
			string Purpose = XML.Attribute(e.Content, "purpose");
			string From = XML.Attribute(e.Content, "from");
			string ClientEndpoint = XML.Attribute(e.Content, "clientEp");
			int i = ContractId.IndexOf('@');

			if (!TryGetContext(e.Content, out XmlElement Context, out string ContentStr,
				out string[] Properties, out string[] Attachments, out LegalIdentity Identity))
			{
				this.client.Error("Invalid context. Ignoring message.");
				return;
			}

			if (Identity is null)
			{
				this.client.Error("No identity in message. Ignoring message.");
				return;
			}

			if (!this.IsFromTrustProvider(ContractId, e.FromBareJID))
			{
				this.client.Error("Contract not hosted on trust provider. Ignoring message.");
				return;
			}

			// Contracts the client has signed can be hosted by other Trust Providers. Anyone can operate a Trust Provider, and ask for
			// access to contracts the client knows nothing about.

			if (string.Compare(e.FromBareJID, this.componentAddress, true) != 0 && !await this.HasSigned(ContractId))
			{
				this.client.Warning("Contract petition discarded: Sender is not the legal component, and it has not been possible to confirm that the client has signed " +
					ContractId + ": " + e.From + ".");
				return;
			}

			await this.Validate(Identity, true, async (sender2, e2) =>
			{
				if (e2.Status != IdentityStatus.Valid)
				{
					this.client.Error("Invalid identity received and discarded: " +
						e2.Status.ToString());

					Log.Warning("Invalid identity received and discarded.", this.client.BareJID, e.From,
						new KeyValuePair<string, object>("Status", e2.Status));
					return;
				}

				await this.PetitionForContractReceived.Raise(this, new ContractPetitionEventArgs(e,
					Identity, From, ContractId, PetitionId, Purpose, ClientEndpoint, Context, Properties, Attachments));

			}, null);
		}

		/// <summary>
		/// Checks if the client has signed a contract hosted by another Trust Provider. What the Trust Provider says about who has signed the
		/// contract is not sufficient. The contract must contain a signature made with one of the identities of the client.
		/// </summary>
		/// <param name="ContractId">ID of contract.</param>
		/// <returns>If the client has signed the contract.</returns>
		private async Task<bool> HasSigned(string ContractId)
		{
			try
			{
				Contract Contract = await this.GetContractAsync(ContractId);
				if (Contract?.ClientSignatures is null ||
					!string.Equals(Contract.ContractId, ContractId, StringComparison.OrdinalIgnoreCase))
				{
					return false;
				}

				StringBuilder Xml = new StringBuilder();
				Contract.Serialize(Xml, false, false, false, false, false, false, false);
				byte[] Data = Encoding.UTF8.GetBytes(Xml.ToString());

				foreach (ClientSignature Signature in Contract.ClientSignatures)
				{
					if (!await this.IsKnownIdentity(Signature.LegalId))
					{
						// An identity the client has not asked for since it was installed.

						if (this.identitiesRequested ||
							!string.Equals(Signature.BareJid, this.client.BareJID, StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}

						this.identitiesRequested = true;
						await this.GetLegalIdentitiesAsync();

						if (!await this.IsKnownIdentity(Signature.LegalId))
							continue;
					}

					KeyValuePair<LegalIdentity, Exception> P = await this.ValidateSignatureAsyncEx(Signature.LegalId, Data, Signature.DigitalSignature);
					if (!(P.Key is null))
						return true;
				}
			}
			catch (Exception ex)
			{
				this.client.Exception(ex);
			}

			return false;
		}

		/// <summary>
		/// Event raised when someone requests access to a smart contract to which the client is part. The contract can be hosted by another
		/// Trust Provider than the one the client uses, if the client has signed it.
		/// </summary>
		public event EventHandlerAsync<ContractPetitionEventArgs> PetitionForContractReceived = null;

		private async Task PetitionContractResponseMessageHandler(object Sender, MessageEventArgs e)
		{
			string PetitionId = XML.Attribute(e.Content, "pid");
			bool Response = XML.Attribute(e.Content, "response", false);
			string From = XML.Attribute(e.Content, "from");
			string ClientEndpoint = XML.Attribute(e.Content, "clientEp");
			Contract Contract = null;
			XmlElement Context = null;
			bool HasContract = false;

			foreach (XmlNode N in e.Content.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				bool IsContext = CanBeContext(e.Content, E);

				if (IsContext && Context is null)
					Context = E;
				else if (!IsContext && E.LocalName == "contract" && !HasContract)
				{
					ParsedContract Parsed = await Contract.Parse(E, this, false);
					Contract = Parsed?.Contract;
					HasContract = true;
				}
				else
				{
					this.client.Warning("Invalid content. Response ignored.");
					return;
				}
			}

			if (!Response || this.IsFromTrustProvider(Contract?.ContractId, Contract?.Provider, e.FromBareJID))
			{
				ContractPetitionResponseEventArgs e2 = new ContractPetitionResponseEventArgs(
					e, Contract, PetitionId, Response, From, ClientEndpoint, Context);

				await this.PetitionedContractResponseReceived.Raise(this, e2);
			}
			else
				this.client.Warning("Sender invalid. Response ignored.");
		}

		/// <summary>
		/// Event raised when a response to a contract petition has been received by the client.
		/// </summary>
		public event EventHandlerAsync<ContractPetitionResponseEventArgs> PetitionedContractResponseReceived = null;

		#endregion

		#region Attachments

		/// <summary>
		/// Adds an attachment to a newly created legal identity.
		/// </summary>
		/// <param name="LegalId">ID of Legal Identity.</param>
		/// <param name="GetUrl">The GET URL of the attachment to associate with the legal identity.
		/// The URL might previously have been provided by the HTTP Upload Service.</param>
		/// <param name="Signature">Signature of the content of the attachment, made by the same private key used when
		/// creating the legal identity object.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		[Obsolete("To avoid security issues, use the UploadLegalIdAttachmentAsync method instead.")]
		public Task AddLegalIdAttachment(string LegalId, string GetUrl, byte[] Signature, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			return this.AddLegalIdAttachmentPrivate(LegalId, GetUrl, Signature, Callback, State);
		}

		private Task AddLegalIdAttachmentPrivate(string LegalId, string GetUrl, byte[] Signature, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<addAttachment xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(LegalId));
			Xml.Append("' getUrl='");
			Xml.Append(XML.Encode(GetUrl));
			Xml.Append("' s='");
			Xml.Append(Convert.ToBase64String(Signature));
			Xml.Append("'/>");

			return this.client.SendIqSet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				LegalIdentity Identity = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identity")
					Identity = LegalIdentity.Parse(E);
				else
					e.Ok = false;

				await Callback.Raise(this, new LegalIdentityEventArgs(e, Identity));
			}, State);
		}

		/// <summary>
		/// Adds an attachment to a newly created legal identity.
		/// </summary>
		/// <param name="LegalId">ID of Legal Identity.</param>
		/// <param name="GetUrl">The GET URL of the attachment to associate with the legal identity.
		/// The URL is previously provided by the HTTP Upload Service.</param>
		/// <param name="Signature">Signature of the content of the attachment, made by the same private key used when
		/// creating the legal identity object.</param>
		[Obsolete("To avoid security issues, use the UploadLegalIdAttachmentAsync method instead.")]
		public Task<LegalIdentity> AddLegalIdAttachmentAsync(string LegalId, string GetUrl, byte[] Signature)
		{
			return this.AddLegalIdAttachmentAsyncPrivate(LegalId, GetUrl, Signature);
		}

		private async Task<LegalIdentity> AddLegalIdAttachmentAsyncPrivate(string LegalId, string GetUrl, byte[] Signature)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.AddLegalIdAttachmentPrivate(LegalId, GetUrl, Signature, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to add attachment."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Uploads an attachment to a Legal Identity application.
		/// </summary>
		/// <param name="LegalId">Identifier of application.</param>
		/// <param name="FileName">Name of file to upload.</param>
		/// <param name="Data">Binary data of file to upload.</param>
		/// <param name="ContentType">Content-Type of file to upload.</param>
		/// <returns>Updated Legal Identity application.</returns>
		public async Task<LegalIdentity> UploadLegalIdAttachmentAsync(string LegalId,
			string FileName, byte[] Data, string ContentType)
		{
			using MemoryStream ms = new MemoryStream(Data);
			return await this.UploadLegalIdAttachmentAsync(LegalId, FileName, ms, ContentType);
		}

		/// <summary>
		/// Uploads an attachment to a Legal Identity application.
		/// </summary>
		/// <param name="LegalId">Identifier of application.</param>
		/// <param name="FileName">Name of file to upload.</param>
		/// <param name="Data">Binary data of file to upload.</param>
		/// <param name="ContentType">Content-Type of file to upload.</param>
		/// <returns>Updated Legal Identity application.</returns>
		public async Task<LegalIdentity> UploadLegalIdAttachmentAsync(string LegalId,
			string FileName, Stream Data, string ContentType)
		{
			if (!this.client.TryGetExtension(out HttpFileUploadClient HttpFileUploadClient))
				throw new InvalidOperationException("No HTTP File Upload extension added to the XMPP Client.");

			byte[] Signature = await this.SignAsync(Data, SignWith.CurrentKeys);

			try
			{
				await HttpFileUploadClient.PrepareFileUpload(FileName, ContentType, Data.Length,
					FilePurpose.InternalTransfer);
			}
			catch (Exception ex)
			{
				Log.Warning("File upload preparation failed: " + ex.Message,
					HttpFileUploadClient.FileUploadJid,
					new KeyValuePair<string, object>("LegalId", LegalId),
					new KeyValuePair<string, object>("FileName", FileName),
					new KeyValuePair<string, object>("ContentType", ContentType),
					new KeyValuePair<string, object>("Size", Data.Length));
			}

			HttpFileUploadEventArgs e2 = await HttpFileUploadClient.RequestUploadSlotAsync(FileName,
				ContentType, Data.Length);

			if (!e2.Ok)
			{
				throw new IOException("Unable to upload attachment " + FileName + " to broker: " +
					e2.ErrorText);
			}

			await e2.PUT(Data, ContentType, 10000); // Will set position to 0.

			return await this.AddLegalIdAttachmentAsyncPrivate(LegalId, e2.GetUrl, Signature);
		}

		/// <summary>
		/// Adds an attachment to a proposed or approved contract before it is being signed.
		/// </summary>
		/// <param name="ContractId">ID of Smart Contract.</param>
		/// <param name="GetUrl">The GET URL of the attachment to associate with the smart contract.
		/// The URL might previously have been provided by the HTTP Upload Service.</param>
		/// <param name="Signature">Signature of the content of the attachment, made by an approved legal identity of the sender.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		[Obsolete("To avoid security issues, use the UploadContractAttachmentAsync method instead.")]
		public Task AddContractAttachment(string ContractId, string GetUrl, byte[] Signature, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			return this.AddContractAttachmentPrivate(ContractId, GetUrl, Signature, Callback, State);
		}

		private Task AddContractAttachmentPrivate(string ContractId, string GetUrl, byte[] Signature, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<addAttachment xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' contractId='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("' getUrl='");
			Xml.Append(XML.Encode(GetUrl));
			Xml.Append("' s='");
			Xml.Append(Convert.ToBase64String(Signature));
			Xml.Append("'/>");

			return this.client.SendIqSet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				Contract Contract = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "contract")
				{
					ParsedContract Parsed = await Contract.Parse(E, this, false);
					if (Parsed is null)
						e.Ok = false;
					else
						Contract = Parsed.Contract;
				}
				else
					e.Ok = false;

				await Callback.Raise(this, new SmartContractEventArgs(e, Contract));
			}, State);
		}

		/// <summary>
		/// Adds an attachment to a proposed or approved contract before it is being signed.
		/// </summary>
		/// <param name="ContractId">ID of Smart Contract.</param>
		/// <param name="GetUrl">The GET URL of the attachment to associate with the smart contract.
		/// The URL might previously have been provided by the HTTP Upload Service.</param>
		/// <param name="Signature">Signature of the content of the attachment, made by an approved legal identity of the sender.</param>
		[Obsolete("To avoid security issues, use the UploadContractAttachmentAsync method instead.")]
		public Task<Contract> AddContractAttachmentAsync(string ContractId, string GetUrl, byte[] Signature)
		{
			return this.AddContractAttachmentAsyncPrivate(ContractId, GetUrl, Signature);
		}

		private async Task<Contract> AddContractAttachmentAsyncPrivate(string ContractId, string GetUrl, byte[] Signature)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.AddContractAttachmentPrivate(ContractId, GetUrl, Signature, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to add attachment."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Uploads an attachment to a Smart Contract.
		/// </summary>
		/// <param name="ContractId">Identifier of contract.</param>
		/// <param name="FileName">Name of file to upload.</param>
		/// <param name="Data">Binary data of file to upload.</param>
		/// <param name="ContentType">Content-Type of file to upload.</param>
		/// <returns>Updated Smart Contract.</returns>
		public async Task<Contract> UploadContractAttachmentAsync(string ContractId,
			string FileName, byte[] Data, string ContentType)
		{
			using MemoryStream ms = new MemoryStream(Data);
			return await this.UploadContractAttachmentAsync(ContractId, FileName, ms, ContentType);
		}

		/// <summary>
		/// Uploads an attachment to a Smart Contract.
		/// </summary>
		/// <param name="ContractId">Identifier of contract.</param>
		/// <param name="FileName">Name of file to upload.</param>
		/// <param name="Data">Binary data of file to upload.</param>
		/// <param name="ContentType">Content-Type of file to upload.</param>
		/// <returns>Updated Smart Contract.</returns>
		public async Task<Contract> UploadContractAttachmentAsync(string ContractId,
			string FileName, Stream Data, string ContentType)
		{
			if (!this.client.TryGetExtension(out HttpFileUploadClient HttpFileUploadClient))
				throw new InvalidOperationException("No HTTP File Upload extension added to the XMPP Client.");

			byte[] Signature = await this.SignAsync(Data, SignWith.CurrentKeys);

			try
			{
				await HttpFileUploadClient.PrepareFileUpload(FileName, ContentType, Data.Length,
					FilePurpose.InternalTransfer);
			}
			catch (Exception ex)
			{
				Log.Warning("File upload preparation failed: " + ex.Message,
					HttpFileUploadClient.FileUploadJid,
					new KeyValuePair<string, object>("ContractId", ContractId),
					new KeyValuePair<string, object>("FileName", FileName),
					new KeyValuePair<string, object>("ContentType", ContentType),
					new KeyValuePair<string, object>("Size", Data.Length));
			}

			HttpFileUploadEventArgs e2 = await HttpFileUploadClient.RequestUploadSlotAsync(FileName,
				ContentType, Data.Length);

			if (!e2.Ok)
				throw new IOException("Unable to upload attachment " + FileName + " to broker.");

			await e2.PUT(Data, ContentType, 10000); // Will set position to 0.

			return await this.AddContractAttachmentAsyncPrivate(ContractId, e2.GetUrl, Signature);
		}

		/// <summary>
		/// Gets an attachment from a Trust Provider
		/// </summary>
		/// <param name="Url">URL to attachment.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <returns>Content-Type, and attachment.</returns>
		public Task<KeyValuePair<string, TemporaryFile>> GetAttachmentAsync(string Url, SignWith SignWith)
		{
			return this.GetAttachmentAsync(Url, SignWith, 30000);
		}

		/// <summary>
		/// Gets an attachment from a Trust Provider
		/// </summary>
		/// <param name="Url">URL to attachment.</param>
		/// <param name="SignWith">What keys that can be used to sign the data.</param>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		/// <returns>Content-Type, and attachment.</returns>
		/// <exception cref="SecurityException">If the server requests a signature of something that is not a random number.</exception>
		public async Task<KeyValuePair<string, TemporaryFile>> GetAttachmentAsync(string Url, SignWith SignWith, int Timeout)
		{
			using HttpClient HttpClient = new HttpClient()
			{
				Timeout = TimeSpan.FromMilliseconds(Timeout)
			};
			HttpRequestMessage Request;
			HttpResponseMessage Response = null;

			Request = new HttpRequestMessage()
			{
				RequestUri = new Uri(Url),
				Method = HttpMethod.Get
			};

			try
			{
				Response = await HttpClient.SendAsync(Request);

				if (Response.StatusCode == System.Net.HttpStatusCode.Unauthorized &&
					!(Response.Headers.WwwAuthenticate is null))
				{
					foreach (AuthenticationHeaderValue Header in Response.Headers.WwwAuthenticate)
					{
						if (Header.Scheme == "NeuroFoundation.Sign")
						{
							KeyValuePair<string, string>[] Parameters = CommonTypes.ParseFieldValues(Header.Parameter);
							string Realm = null;
							string NonceStr = null;
							byte[] Nonce = null;

							foreach (KeyValuePair<string, string> P in Parameters)
							{
								switch (P.Key)
								{
									case "realm":
										Realm = P.Value;
										break;

									case "n":
										NonceStr = P.Value;
										Nonce = Convert.FromBase64String(NonceStr);
										break;
								}
							}

							if (!string.IsNullOrEmpty(Realm) && !string.IsNullOrEmpty(NonceStr))
							{
								if (!NeuroFoundationSign.IsNonce(Nonce))
								{
									throw new SecurityException("The server requested a signature of something that is not a random number. Nothing was signed. URL: " +
										Url);
								}

								// The client can have been redirected. The answer is for the server that sent the nonce, and is only sent there. The
								// first address could redirect the client to somebody else, together with the answer.

								Uri Address = Response.RequestMessage.RequestUri;
								string Origin = NeuroFoundationSign.IsOriginSupported(Nonce) ? NeuroFoundationSign.GetOrigin(Address) : null;
								byte[] Signature = await this.SignAsync(this.componentAddress, NeuroFoundationSign.GetDataToSign(Nonce, Origin), SignWith, true);
								StringBuilder sb = new StringBuilder();

								sb.Append("jid=\"");
								sb.Append(this.client.FullJID);
								sb.Append("\", realm=\"");
								sb.Append(Realm);

								if (!(Origin is null))
								{
									sb.Append("\", origin=\"");
									sb.Append(Origin);
								}

								sb.Append("\", n=\"");
								sb.Append(NonceStr);
								sb.Append("\", s=\"");
								sb.Append(Convert.ToBase64String(Signature));
								sb.Append('"');

								Request.Dispose();
								Request = new HttpRequestMessage()
								{
									RequestUri = Address,
									Method = HttpMethod.Get
								};

								Request.Headers.Authorization = new AuthenticationHeaderValue(Header.Scheme, sb.ToString());

								Response.Dispose();
								Response = null;
								Response = await HttpClient.SendAsync(Request);
							}
							break;
						}
					}
				}

				if (!Response.IsSuccessStatusCode)
				{
					ContentResponse Temp = await Content.Getters.WebGetter.ProcessResponse(Response, Request.RequestUri);
					Temp.AssertOk();
				}

				string ContentType = Response.Content.Headers.ContentType.ToString();
				TemporaryFile File = new TemporaryFile();
				try
				{
					await Response.Content.CopyToAsync(File);
				}
				catch (Exception ex)
				{
					File.Dispose();
					File = null;

					ExceptionDispatchInfo.Capture(ex).Throw();
				}

				return new KeyValuePair<string, TemporaryFile>(ContentType, File);
			}
			finally
			{
				Request?.Dispose();
				Response?.Dispose();
			}
		}

		/// <summary>
		/// Removes an attachment from a newly created legal identity.
		/// </summary>
		/// <param name="AttachmentId">ID of Attachment.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task RemoveLegalIdAttachment(string AttachmentId, EventHandlerAsync<LegalIdentityEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<removeAttachment xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' attachmentId='");
			Xml.Append(XML.Encode(AttachmentId));
			Xml.Append("'/>");

			return this.client.SendIqSet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				LegalIdentity Identity = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "identity")
					Identity = LegalIdentity.Parse(E);
				else
					e.Ok = false;

				await Callback.Raise(this, new LegalIdentityEventArgs(e, Identity));
			}, State);
		}

		/// <summary>
		/// Removes an attachment from a newly created legal identity.
		/// </summary>
		/// <param name="AttachmentId">ID of Attachment.</param>
		public async Task<LegalIdentity> RemoveLegalIdAttachmentAsync(string AttachmentId)
		{
			TaskCompletionSource<LegalIdentity> Result = new TaskCompletionSource<LegalIdentity>();

			await this.RemoveLegalIdAttachment(AttachmentId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Identity);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to remove attachment."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		/// <summary>
		/// Removes an attachment from a proposed or approved contract before it is being signed.
		/// </summary>
		/// <param name="AttachmentId">ID of Attachment.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task RemoveContractAttachment(string AttachmentId, EventHandlerAsync<SmartContractEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<removeAttachment xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' attachmentId='");
			Xml.Append(XML.Encode(AttachmentId));
			Xml.Append("'/>");

			return this.client.SendIqSet(this.componentAddress, Xml.ToString(), async (Sender, e) =>
			{
				Contract Contract = null;
				XmlElement E;

				if (e.Ok && !((E = e.FirstElement) is null) && E.LocalName == "contract")
				{
					ParsedContract Parsed = await Contract.Parse(E, this, false);
					if (Parsed is null)
						e.Ok = false;
					else
						Contract = Parsed.Contract;
				}
				else
					e.Ok = false;

				await Callback.Raise(this, new SmartContractEventArgs(e, Contract));
			}, State);
		}

		/// <summary>
		/// Removes an attachment from a proposed or approved contract before it is being signed.
		/// </summary>
		/// <param name="AttachmentId">ID of Attachment.</param>
		public async Task<Contract> RemoveContractAttachmentAsync(string AttachmentId)
		{
			TaskCompletionSource<Contract> Result = new TaskCompletionSource<Contract>();

			await this.RemoveContractAttachment(AttachmentId, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(e.Contract);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to remove attachment."));

				return Task.CompletedTask;

			}, null);

			return await Result.Task;
		}

		#endregion

		#region Encryption

		/// <summary>
		/// Encrypts a message for an intended recipient given its public key and
		/// key algorithm name.
		/// </summary>
		/// <param name="Message">Message to encrypt.</param>
		/// <param name="Nonce">Nonce-value to use during encryption. Size does not matter,
		/// but must be unique for every message.</param>
		/// <param name="RecipientPublicKey">Public key of recipient.</param>
		/// <param name="RecipientPublicKeyName">Name of key algorithm of recipient.</param>
		/// <returns>Encrypted message, together with the public key used to obtain the shared secret.</returns>
		public (byte[], byte[]) Encrypt(byte[] Message, byte[] Nonce, byte[] RecipientPublicKey, string RecipientPublicKeyName)
		{
			return this.Encrypt(Message, Nonce, RecipientPublicKey, RecipientPublicKeyName, string.Empty);
		}

		/// <summary>
		/// Encrypts a message for an intended recipient given its public key and
		/// key algorithm name.
		/// </summary>
		/// <param name="Message">Message to encrypt.</param>
		/// <param name="Nonce">Nonce-value to use during encryption. Size does not matter,
		/// but must be unique for every message.</param>
		/// <param name="RecipientPublicKey">Public key of recipient.</param>
		/// <param name="RecipientPublicKeyName">Name of key algorithm of recipient.</param>
		/// <param name="RecipientPublicKeyNamespace">Optional Namespace of key algorithm of recipient.</param>
		/// <returns>Encrypted message, together with the public key used to obtain the shared secret.</returns>
		public (byte[], byte[]) Encrypt(byte[] Message, byte[] Nonce, byte[] RecipientPublicKey, string RecipientPublicKeyName,
			string RecipientPublicKeyNamespace)
		{
			IE2eEndpoint LocalEndpoint = this.keys.FindLocalEndpoint(RecipientPublicKeyName, RecipientPublicKeyNamespace)
				?? throw new NotSupportedException("Unable to find matching local key.");

			IE2eEndpoint RemoteEndpoint = LocalEndpoint.CreatePublic(RecipientPublicKey);
			Aes256 SymmetricCipher = new Aes256();
			byte[] LocalPublicKey = LocalEndpoint.PublicKey;
			byte[] Secret = LocalEndpoint.GetSharedSecretForEncryption(RemoteEndpoint,
				SymmetricCipher, out byte[] KeyCipherText);
			int KeyCipherTextLen = KeyCipherText is null ? 0 : KeyCipherText.Length;
			byte[] Digest = Hashes.ComputeSHA256Hash(Secret);
			byte[] NonceDigest = Hashes.ComputeSHA256Hash(Nonce);
			byte[] Key = new byte[16];
			byte[] IV = new byte[16];
			byte[] Encrypted;
			byte[] ToEncrypt;
			int i, j, c;

			for (i = 0; i < 32; i++)
				Digest[i] ^= NonceDigest[i];

			i = Message.Length;
			c = 0;

			do
			{
				i >>= 7;
				c++;
			}
			while (i > 0);

			i = c + Message.Length;
			c = (i + 15) & ~0xf;

			ToEncrypt = new byte[c];
			i = Message.Length;
			j = 0;

			do
			{
				ToEncrypt[j] = (byte)(i & 127);
				i >>= 7;
				if (i > 0)
					ToEncrypt[j] |= 0x80;

				j++;
			}
			while (i > 0);

			Buffer.BlockCopy(Message, 0, ToEncrypt, j, Message.Length);
			j += Message.Length;

			if (j < c)
				this.rnd.GetBytes(ToEncrypt, j, c - j);

			Buffer.BlockCopy(Digest, 0, Key, 0, 16);
			Buffer.BlockCopy(Digest, 16, IV, 0, 16);

			lock (this.aes)
			{
				using ICryptoTransform Aes = this.aes.CreateEncryptor(Key, IV);
				Encrypted = Aes.TransformFinalBlock(ToEncrypt, 0, c);
			}

			if (LocalEndpoint.SharedSecretUseCipherText)
			{
				c = 0;
				i = KeyCipherTextLen;

				do
				{
					i >>= 7;
					c++;
				}
				while (i > 0);

				c += KeyCipherTextLen + Encrypted.Length;

				byte[] Encrypted2 = new byte[c];

				i = KeyCipherTextLen;
				j = 0;

				do
				{
					Encrypted2[j] = (byte)(i & 127);
					i >>= 7;
					if (i > 0)
						Encrypted2[j] |= 0x80;

					j++;
				}
				while (i > 0);

				Buffer.BlockCopy(KeyCipherText, 0, Encrypted2, j, KeyCipherTextLen);
				j += KeyCipherTextLen;

				Buffer.BlockCopy(Encrypted, 0, Encrypted2, j, Encrypted.Length);

				Encrypted = Encrypted2;
			}
			else if (KeyCipherTextLen > 0)
				throw new InvalidOperationException("Shared secret ciphertexts not supported.");

			return (Encrypted, LocalPublicKey);
		}

		/// <summary>
		/// Decrypts a message that was aimed at the client using the current keys.
		/// </summary>
		/// <param name="EncryptedMessage">Encrypted message.</param>
		/// <param name="SenderPublicKey">Public key of the sender.</param>
		/// <param name="Nonce">Nonce-value to use during decryption. Must be the same
		/// as the one used during encryption.</param>
		/// <returns>Decrypted message.</returns>
		public byte[] DecryptReceivedMessage(byte[] EncryptedMessage, byte[] SenderPublicKey,
			byte[] Nonce)
		{
			IE2eEndpoint[] LocalEndpoints = this.keys?.FindCompatibleLocalEndpoints(SenderPublicKey) ?? Array.Empty<IE2eEndpoint>();
			ChunkedList<Exception> Exceptions = null;

			foreach (IE2eEndpoint LocalEndpoint in LocalEndpoints)
			{
				try
				{
					IE2eEndpoint RemoteEndpoint = LocalEndpoint.CreatePublic(SenderPublicKey);
					byte[] KeyCipherText;
					int i, j, c;
					byte b;

					i = 0;
					c = 0;

					if (LocalEndpoint.SharedSecretUseCipherText)
					{
						do
						{
							b = EncryptedMessage[i++];
							c <<= 7;
							c |= b & 0x7f;
						}
						while ((b & 0x80) != 0);

						if (c < 0 || c > EncryptedMessage.Length - i)
							throw new InvalidOperationException("Unable to decrypt message.");

						KeyCipherText = new byte[c];
						Buffer.BlockCopy(EncryptedMessage, 0, KeyCipherText, 0, c);
					}
					else
						KeyCipherText = null;

					byte[] Secret = LocalEndpoint.GetSharedSecretForDecryption(RemoteEndpoint, KeyCipherText);
					byte[] Digest = Hashes.ComputeSHA256Hash(Secret);
					byte[] NonceDigest = Hashes.ComputeSHA256Hash(Nonce);
					byte[] Key = new byte[16];
					byte[] IV = new byte[16];
					byte[] Decrypted;

					for (j = 0; j < 32; j++)
						Digest[j] ^= NonceDigest[j];

					Buffer.BlockCopy(Digest, 0, Key, 0, 16);
					Buffer.BlockCopy(Digest, 16, IV, 0, 16);

					lock (this.aes)
					{
						using ICryptoTransform Aes = this.aes.CreateDecryptor(Key, IV);
						Decrypted = Aes.TransformFinalBlock(EncryptedMessage, i, EncryptedMessage.Length - i);
					}

					i = 0;
					c = 0;
					do
					{
						b = Decrypted[i++];
						c <<= 7;
						c |= b & 0x7f;
					}
					while ((b & 0x80) != 0);

					if (c < 0 || c > Decrypted.Length - i)
					{
						Exceptions ??= new ChunkedList<Exception>();
						Exceptions.Add(new InvalidOperationException("Unable to decrypt message."));
						continue;
					}

					byte[] Message = new byte[c];

					Buffer.BlockCopy(Decrypted, i, Message, 0, c);

					return Message;
				}
				catch (Exception ex)
				{
					Exceptions ??= new ChunkedList<Exception>();
					Exceptions.Add(ex);
				}
			}

			if (Exceptions is null)
				throw new NotSupportedException("No compatible local key found.");
			else if (Exceptions.Count == 1)
				throw Exceptions.FirstItem;
			else
				throw new AggregateException(Exceptions.ToArray());
		}

		/// <summary>
		/// Decrypts a message that was sent by the client using the current keys.
		/// </summary>
		/// <param name="EncryptedMessage">Encrypted message.</param>
		/// <param name="SenderPublicKey">Public key of the sender.</param>
		/// <param name="Nonce">Nonce-value to use during decryption. Must be the same
		/// as the one used during encryption.</param>
		/// <returns>Decrypted message.</returns>
		public byte[] DecryptSentMessage(byte[] EncryptedMessage, byte[] SenderPublicKey,
			byte[] Nonce)
		{
			IE2eEndpoint LocalEndpoint = this.keys.FindLocalEndpoint(SenderPublicKey);
			IE2eEndpoint RemoteEndpoint = LocalEndpoint.CreatePublic(SenderPublicKey);
			byte[] KeyCipherText;
			int i, j, c;
			byte b;

			i = 0;
			c = 0;

			if (LocalEndpoint.SharedSecretUseCipherText)
			{
				do
				{
					b = EncryptedMessage[i++];
					c <<= 7;
					c |= b & 0x7f;
				}
				while ((b & 0x80) != 0);

				if (c < 0 || c > EncryptedMessage.Length - i)
					throw new InvalidOperationException("Unable to decrypt message.");

				KeyCipherText = new byte[c];
				Buffer.BlockCopy(EncryptedMessage, 0, KeyCipherText, 0, c);
			}

			IE2eSymmetricCipher SymmetricCipher = new Aes256();
			byte[] Secret = LocalEndpoint.GetSharedSecretForEncryption(RemoteEndpoint, SymmetricCipher, out _);
			byte[] Digest = Hashes.ComputeSHA256Hash(Secret);
			byte[] NonceDigest = Hashes.ComputeSHA256Hash(Nonce);
			byte[] Key = new byte[16];
			byte[] IV = new byte[16];
			byte[] Decrypted;

			for (j = 0; j < 32; j++)
				Digest[j] ^= NonceDigest[j];

			Buffer.BlockCopy(Digest, 0, Key, 0, 16);
			Buffer.BlockCopy(Digest, 16, IV, 0, 16);

			lock (this.aes)
			{
				using ICryptoTransform Aes = this.aes.CreateDecryptor(Key, IV);
				Decrypted = Aes.TransformFinalBlock(EncryptedMessage, i, EncryptedMessage.Length - i);
			}

			i = 0;
			c = 0;
			do
			{
				b = Decrypted[i++];
				c <<= 7;
				c |= b & 0x7f;
			}
			while ((b & 0x80) != 0);

			if (c < 0 || c > Decrypted.Length - i)
				throw new InvalidOperationException("Unable to decrypt message.");

			byte[] Message = new byte[c];

			Buffer.BlockCopy(Decrypted, i, Message, 0, c);

			return Message;
		}

		#endregion

		#region Explicit authorization of access to Legal IDs

		/// <summary>
		/// Authorizes access to (or revokes access to) a Legal ID of the caller.
		/// </summary>
		/// <param name="LegalId">ID of Legal ID</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Legal ID or not. (Setting false, revokes earlier authorization.)</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task AuthorizeAccessToId(string LegalId, string RemoteId, bool Authorized, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			return this.AuthorizeAccessToId(this.GetTrustProvider(LegalId), LegalId, RemoteId, Authorized, Callback, State);
		}

		/// <summary>
		/// Authorizes access to (or revokes access to) a Legal ID of the caller.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">ID of Legal ID</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Legal ID or not. (Setting false, revokes earlier authorization.)</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task AuthorizeAccessToId(string Address, string LegalId, string RemoteId, bool Authorized, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<authorizeAccess xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(LegalId));
			Xml.Append("' remoteId='");
			Xml.Append(XML.Encode(RemoteId));
			Xml.Append("' auth='");
			Xml.Append(CommonTypes.Encode(Authorized));
			Xml.Append("'/>");

			return this.client.SendIqSet(Address, Xml.ToString(), Callback, State);
		}

		/// <summary>
		/// Authorizes access to (or revokes access to) a Legal ID of the caller.
		/// </summary>
		/// <param name="LegalId">ID of Legal ID</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Legal ID or not. (Setting false, revokes earlier authorization.)</param>
		public Task AuthorizeAccessToIdAsync(string LegalId, string RemoteId, bool Authorized)
		{
			return this.AuthorizeAccessToIdAsync(this.GetTrustProvider(LegalId), LegalId, RemoteId, Authorized);
		}

		/// <summary>
		/// Authorizes access to (or revokes access to) a Legal ID of the caller.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="LegalId">ID of Legal ID</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Legal ID or not. (Setting false, revokes earlier authorization.)</param>
		public async Task AuthorizeAccessToIdAsync(string Address, string LegalId, string RemoteId, bool Authorized)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			await this.AuthorizeAccessToId(Address, LegalId, RemoteId, Authorized, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(true);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to authorize access to legal identity."));

				return Task.CompletedTask;

			}, null);

			await Result.Task;
		}

		#endregion

		#region Explicit authorization of access to Contracts

		/// <summary>
		/// Authorizes access to (or revokes access to) a Contract of which the caller is part and can access.
		/// </summary>
		/// <param name="ContractId">ID of Contract</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Contract or not. (Setting false, revokes earlier authorization.)</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task AuthorizeAccessToContract(string ContractId, string RemoteId, bool Authorized, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			return this.AuthorizeAccessToContract(this.GetTrustProvider(ContractId), ContractId, RemoteId, Authorized, Callback, State);
		}

		/// <summary>
		/// Authorizes access to (or revokes access to) a Contract of which the caller is part and can access.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of Contract</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Contract or not. (Setting false, revokes earlier authorization.)</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task AuthorizeAccessToContract(string Address, string ContractId, string RemoteId, bool Authorized, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<authorizeAccess xmlns='");
			Xml.Append(NamespaceSmartContractsCurrent);
			Xml.Append("' id='");
			Xml.Append(XML.Encode(ContractId));
			Xml.Append("' remoteId='");
			Xml.Append(XML.Encode(RemoteId));
			Xml.Append("' auth='");
			Xml.Append(CommonTypes.Encode(Authorized));
			Xml.Append("'/>");

			return this.client.SendIqSet(Address, Xml.ToString(), Callback, State);
		}

		/// <summary>
		/// Authorizes access to (or revokes access to) a Contract of which the caller is part and can access.
		/// </summary>
		/// <param name="ContractId">ID of Contract</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Contract or not. (Setting false, revokes earlier authorization.)</param>
		public Task AuthorizeAccessToContractAsync(string ContractId, string RemoteId, bool Authorized)
		{
			return this.AuthorizeAccessToContractAsync(this.GetTrustProvider(ContractId), ContractId, RemoteId, Authorized);
		}

		/// <summary>
		/// Authorizes access to (or revokes access to) a Contract of which the caller is part and can access.
		/// </summary>
		/// <param name="Address">Address of server (component).</param>
		/// <param name="ContractId">ID of Contract</param>
		/// <param name="RemoteId">ID of Legal ID of remote party</param>
		/// <param name="Authorized">If the remote party is authorized access to the referenced Contract or not. (Setting false, revokes earlier authorization.)</param>
		public async Task AuthorizeAccessToContractAsync(string Address, string ContractId, string RemoteId, bool Authorized)
		{
			TaskCompletionSource<bool> Result = new TaskCompletionSource<bool>();

			await this.AuthorizeAccessToContract(Address, ContractId, RemoteId, Authorized, (Sender, e) =>
			{
				if (e.Ok)
					Result.TrySetResult(true);
				else
					Result.TrySetException(e.StanzaError ?? new Exception("Unable to authorize access to legal identity."));

				return Task.CompletedTask;

			}, null);

			await Result.Task;
		}

		#endregion

		#region Peer-review service providers

		/// <summary>
		/// Gets available service providers who can help review an ID application.
		/// </summary>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetPeerReviewIdServiceProviders(EventHandlerAsync<ServiceProvidersEventArgs<ServiceProviderWithLegalId>> Callback, object State)
		{
			return this.GetPeerReviewIdServiceProviders(this.componentAddress, Callback, State);
		}

		/// <summary>
		/// Gets available service providers who can help review an ID application.
		/// </summary>
		/// <param name="ComponentAddress">Address of component.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task GetPeerReviewIdServiceProviders(string ComponentAddress,
			EventHandlerAsync<ServiceProvidersEventArgs<ServiceProviderWithLegalId>> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<reviewIdProviders xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("'/>");

			return this.client.SendIqGet(ComponentAddress, Xml.ToString(), async (Sender, e) =>
			{
				List<ServiceProviderWithLegalId> Providers = null;
				XmlElement E;

				if (e.Ok &&
					!((E = e.FirstElement) is null) &&
					E.LocalName == "providers")
				{
					Providers = new List<ServiceProviderWithLegalId>();

					foreach (XmlNode N in E.ChildNodes)
					{
						if (N is XmlElement E2 && E2.LocalName == "provider")
						{
							ServiceProviderWithLegalId Provider = this.ParseServiceProviderWithLegalId(E2);

							if (!(Provider is null))
								Providers.Add(Provider);
						}
					}
				}
				else
					e.Ok = false;

				await Callback.Raise(this, new ServiceProvidersEventArgs<ServiceProviderWithLegalId>(e, Providers?.ToArray()));

			}, State);
		}

		private ServiceProviderWithLegalId ParseServiceProviderWithLegalId(XmlElement Xml)
		{
			string Id = null;
			string Type = null;
			string Name = null;
			string IconUrl = null;
			string LegalId = null;
			int IconWidth = -1;
			int IconHeight = -1;
			bool External = false;

			foreach (XmlAttribute Attr in Xml.Attributes)
			{
				switch (Attr.Name)
				{
					case "id":
						Id = Attr.Value;
						break;

					case "type":
						Type = Attr.Value;
						break;

					case "name":
						Name = Attr.Value;
						break;

					case "iconUrl":
						IconUrl = Attr.Value;
						break;

					case "iconWidth":
						if (!int.TryParse(Attr.Value, out IconWidth))
							return null;
						break;

					case "iconHeight":
						if (!int.TryParse(Attr.Value, out IconHeight))
							return null;
						break;

					case "legalId":
						LegalId = Attr.Value;
						break;

					case "external":
						if (!CommonTypes.TryParse(Attr.Value, out External))
							return null;
						break;
				}
			}

			if (Id is null || Type is null || Name is null)
				return null;

			if (string.IsNullOrEmpty(IconUrl))
				return new ServiceProviderWithLegalId(Id, Type, Name, LegalId, External);
			else
			{
				if (IconWidth < 0 || IconHeight < 0)
					return null;

				return new ServiceProviderWithLegalId(Id, Type, Name, LegalId, External, IconUrl, IconWidth, IconHeight);
			}
		}

		/// <summary>
		/// Gets available service providers who can help review an ID application.
		/// </summary>
		/// <returns>Peer Review Services available.</returns>
		public Task<ServiceProviderWithLegalId[]> GetPeerReviewIdServiceProvidersAsync()
		{
			return this.GetPeerReviewIdServiceProvidersAsync(this.componentAddress);
		}

		/// <summary>
		/// Gets available service providers who can help review an ID application.
		/// </summary>
		/// <param name="ComponentAddress">Address of component.</param>
		/// <returns>Peer Review Services available.</returns>
		public async Task<ServiceProviderWithLegalId[]> GetPeerReviewIdServiceProvidersAsync(string ComponentAddress)
		{
			TaskCompletionSource<ServiceProviderWithLegalId[]> Providers = new TaskCompletionSource<ServiceProviderWithLegalId[]>();

			await this.GetPeerReviewIdServiceProviders(ComponentAddress, (Sender, e) =>
			{
				if (e.Ok)
					Providers.TrySetResult(e.ServiceProviders);
				else
					Providers.TrySetException(e.StanzaError ?? new Exception("Unable to get service providers."));

				return Task.CompletedTask;

			}, null);

			return await Providers.Task;
		}

		#endregion

		#region Select Peer-review service

		/// <summary>
		/// Selects a service provider for peer review. This needs to be done before requesting the trust provider
		/// (given its JID) to peer review an identity application. Such service providers are returned by calling
		/// the GetPeerReviewIdServiceProviders method (or overloads), looking for results with External=false.
		/// </summary>
		/// <param name="Provider">Identifies the Peer Review Service Provider on the server.</param>
		/// <param name="ServiceId">Identifies the Peer Review Service hosted by the service provider.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task SelectPeerReviewService(string Provider, string ServiceId, EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			return this.SelectPeerReviewService(this.componentAddress, Provider, ServiceId, Callback, State);
		}

		/// <summary>
		/// Selects a service provider for peer review. This needs to be done before requesting the trust provider
		/// (given its JID) to peer review an identity application. Such service providers are returned by calling
		/// the GetPeerReviewIdServiceProviders method (or overloads), looking for results with External=false.
		/// </summary>
		/// <param name="ComponentAddress">Address of component.</param>
		/// <param name="Provider">Identifies the Peer Review Service Provider on the server.</param>
		/// <param name="ServiceId">Identifies the Peer Review Service hosted by the service provider.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task SelectPeerReviewService(string ComponentAddress, string Provider, string ServiceId,
			EventHandlerAsync<IqResultEventArgs> Callback, object State)
		{
			StringBuilder Xml = new StringBuilder();

			Xml.Append("<selectReviewService xmlns='");
			Xml.Append(NamespaceLegalIdentitiesCurrent);
			Xml.Append("' provider='");
			Xml.Append(XML.Encode(Provider));
			Xml.Append("' serviceId='");
			Xml.Append(XML.Encode(ServiceId));
			Xml.Append("'/>");

			return this.client.SendIqSet(ComponentAddress, Xml.ToString(), Callback, State);
		}

		/// <summary>
		/// Selects a service provider for peer review. This needs to be done before requesting the trust provider
		/// (given its JID) to peer review an identity application. Such service providers are returned by calling
		/// the GetPeerReviewIdServiceProviders method (or overloads), looking for results with External=false.
		/// </summary>
		/// <param name="Provider">Identifies the Peer Review Service Provider on the server.</param>
		/// <param name="ServiceId">Identifies the Peer Review Service hosted by the service provider.</param>
		public Task SelectPeerReviewServiceAsync(string Provider, string ServiceId)
		{
			return this.SelectPeerReviewServiceAsync(this.componentAddress, Provider, ServiceId);
		}

		/// <summary>
		/// Selects a service provider for peer review. This needs to be done before requesting the trust provider
		/// (given its JID) to peer review an identity application. Such service providers are returned by calling
		/// the GetPeerReviewIdServiceProviders method (or overloads), looking for results with External=false.
		/// </summary>
		/// <param name="ComponentAddress">Address of component.</param>
		/// <param name="Provider">Identifies the Peer Review Service Provider on the server.</param>
		/// <param name="ServiceId">Identifies the Peer Review Service hosted by the service provider.</param>
		public async Task SelectPeerReviewServiceAsync(string ComponentAddress, string Provider, string ServiceId)
		{
			TaskCompletionSource<bool> Providers = new TaskCompletionSource<bool>();

			await this.SelectPeerReviewService(ComponentAddress, Provider, ServiceId, (Sender, e) =>
			{
				if (e.Ok)
					Providers.TrySetResult(true);
				else
					Providers.TrySetException(e.StanzaError ?? new Exception("Unable to select peer review service."));

				return Task.CompletedTask;

			}, null);

			await Providers.Task;
		}

		#endregion

		#region Petition Client URL event

		private async Task PetitionClientUrlEventHandler(object Sender, MessageEventArgs e)
		{
			string PetitionId = XML.Attribute(e.Content, "pid");
			string Url = XML.Attribute(e.Content, "url");

			if (!await this.IsFromReviewer(e.From, (Review) => Review.PetitionId == PetitionId))
			{
				this.client.Warning("Client URL discarded: Sender has not been asked for a peer review with petition ID " + PetitionId +
					": " + e.From + ".");
				return;
			}

			await this.PetitionClientUrlReceived.Raise(this, new PetitionClientUrlEventArgs(e, PetitionId, Url));
		}

		/// <summary>
		/// Event raised when a Client URL has been sent to the client as part of a
		/// petition process. Such an URL must be opened by the client to complete 
		/// the petition. The event is only raised if the client itself has petitioned the
		/// sender for a peer review, using the same petition ID.
		/// </summary>
		public event EventHandlerAsync<PetitionClientUrlEventArgs> PetitionClientUrlReceived;

		#endregion
	}
}
