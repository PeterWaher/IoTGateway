using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Networking.Sniffers;
using Waher.Networking.XMPP.Contracts;
using Waher.Networking.XMPP.Contracts.EventArguments;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Runtime.Inventory;
using Waher.Security;
using Waher.Security.E2EE;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Anyone who knows the address of a client can send messages to it. Messages about its identities and identity applications are only accepted
	/// from the legal component, and from those the client has asked to process or review the application. Petitions for contracts are also accepted
	/// from other Trust Providers, if the client has signed the contract.
	/// </summary>
	[TestClass]
	public class ContractsClientSenderTests
	{
		private const string Account = "applicant@example.org";
		private const string Component = "legal.example.org";
		private const string ApplicationId = "1@legal.example.org";
		private const string ReviewerId = "2@legal.example.net";
		private const string Reviewer = "reviewer@example.net/a";
		private const string Stranger = "other@example.com/a";
		private const string PetitionId = "P";
		private const string OtherProvider = "legal.example.net";
		private const string ContractId = "1@" + OtherProvider;

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(30);
		private static IE2eEndpoint serverKey;
		private static string serverKeyXml;

		private FilesProvider provider;
		private XmppClient client;
		private ContractsClient contractsClient;
		private readonly Dictionary<string, LegalIdentity> identities = [];
		private readonly List<string> petitions = [];
		private readonly ConcurrentDictionary<string, string> contexts = [];
		private readonly List<string> requests = [];
		private string contractXml;
		private string accountIdentity;
		private XmlElement sentPetition;
		private Func<string, Task<bool>> receive;
		private TaskCompletionSource<bool> reported;
		private string dataFolder;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			Assert.IsTrue(E2eEndpoint.TryCreateEndpoint("ed448", E2eEndpoint.IoTHarmonizationE2ECurrent, out serverKey));

			StringBuilder Xml = new();

			Xml.Append("<publicKey xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' from='2026-01-01T00:00:00Z'>");
			serverKey.ToXml(Xml, ContractsClient.NamespaceLegalIdentitiesCurrent);
			Xml.Append("</publicKey>");

			serverKeyXml = Xml.ToString();
		}

		[ClassCleanup]
		public static void ClassCleanup()
		{
			serverKey?.Dispose();
			serverKey = null;
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			this.dataFolder = Path.Combine("Data", "ContractsClientSenderTests");
			this.DeleteDatabase();     // If an earlier test was interrupted.

			this.provider = await FilesProvider.CreateAsync(this.dataFolder, "Default", 8192, 1000, 8192, Encoding.UTF8, 10000, false);
			Database.Register(this.provider, false);

			await this.StartClient();
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await this.StopClient();

			Database.Register(new NullDatabaseProvider(), false);
			await this.provider.DisposeAsync();

			this.DeleteDatabase();
		}

		private void DeleteDatabase()
		{
			if (Directory.Exists(this.dataFolder))
				Directory.Delete(this.dataFolder, true);
		}

		/// <summary>
		/// The client signs reviews it receives, and adds them to the application. They must come from the legal component.
		/// </summary>
		/// <param name="From">Sender of the review.</param>
		/// <param name="Expected">If it is to be accepted.</param>
		[TestMethod]
		[DataRow(Component, true)]
		[DataRow("Legal.Example.Org", true)]
		[DataRow(Stranger, false)]
		[DataRow(Account, false)]
		[DataRow("example.org", false)]
		[DataRow("legal.example.com", false)]
		[DataRow("legal.example.org.example.com", false)]
		[DataRow("legal.exam\u00ADple.org", false)]     // Only looks the same.
		public async Task ContractsClient_Sender_Test_01_IdentityReview(string From, bool Expected)
		{
			Assert.AreEqual(Expected, await this.Receive(From, IdentityReview(ApplicationId)));
		}

		/// <summary>
		/// If nobody has been asked for a review, only the legal component can send messages about applications, and nobody can send pages to open.
		/// </summary>
		/// <param name="From">Sender of the messages.</param>
		/// <param name="Expected">If the message about the application is to be accepted.</param>
		[TestMethod]
		[DataRow(Component, true)]
		[DataRow(Reviewer, false)]
		[DataRow(Stranger, false)]
		public async Task ContractsClient_Sender_Test_02_NotAsked(string From, bool Expected)
		{
			Assert.AreEqual(Expected, await this.Receive(From, ClientMessage(ApplicationId)));
			Assert.IsFalse(await this.Receive(From, PetitionClientUrl(PetitionId)));
		}

		/// <summary>
		/// The one who has been asked for a review can send messages about the application, and pages to open, also after the client has been
		/// restarted. Reviewers have accounts on the server that hosts their legal identities.
		/// </summary>
		/// <param name="From">Sender of the messages.</param>
		/// <param name="Expected">If the messages are to be accepted.</param>
		[TestMethod]
		[DataRow(Reviewer, true)]
		[DataRow("Reviewer@Example.Net", true)]
		[DataRow("legal.example.net", true)]
		[DataRow(Stranger, false)]
		[DataRow("other@example.org/a", false)]
		[DataRow("other@test.example.net/a", false)]
		[DataRow("reviewer@example.net.example.com/a", false)]
		[DataRow("reviewer@exam\u00ADple.net/a", false)]
		public async Task ContractsClient_Sender_Test_03_Asked(string From, bool Expected)
		{
			await this.AskForReview(PetitionId);

			Assert.AreEqual(Expected, await this.Receive(From, PetitionClientUrl(PetitionId)));
			Assert.AreEqual(Expected, await this.Receive(From, ClientMessage(ApplicationId)));

			await this.StopClient();
			await this.StartClient();

			Assert.AreEqual(Expected, await this.Receive(From, PetitionClientUrl(PetitionId)));
			Assert.AreEqual(Expected, await this.Receive(From, ClientMessage(ApplicationId)));
		}

		/// <summary>
		/// The one who has been asked for a review can only send messages about it.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_04_OtherReviews()
		{
			await this.AskForReview(PetitionId);

			Assert.IsFalse(await this.Receive(Reviewer, PetitionClientUrl("Other")));
			Assert.IsFalse(await this.Receive(Reviewer, ClientMessage("3@legal.example.org")));
			Assert.IsFalse(await this.Receive(Reviewer, IdentityReview(ApplicationId)));

			// The legal component does not perform peer reviews.

			Assert.IsFalse(await this.Receive(Component, PetitionClientUrl(PetitionId)));
		}

		/// <summary>
		/// If the client asks another component than its own to process an application, the messages from that component are accepted.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_05_OtherComponent()
		{
			const string Other = "legal.example.net";

			Assert.IsFalse(await this.Receive(Other, IdentityReview(ApplicationId)));
			Assert.IsFalse(await this.Receive(Other, ClientMessage(ApplicationId)));

			await this.contractsClient.ReadyForApprovalAsync("Legal.Example.Net", ApplicationId).WaitAsync(timeout);

			Assert.IsTrue(await this.Receive(Other, IdentityReview(ApplicationId)));
			Assert.IsTrue(await this.Receive(Other, ClientMessage(ApplicationId)));
			Assert.IsFalse(await this.Receive(Stranger, IdentityReview(ApplicationId)));
		}

		/// <summary>
		/// Reviews are forgotten after a year. If a petition ID is used again, the last review counts.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_06_OldReviews()
		{
			await Database.Insert(
				Review(Account, "Old", DateTime.UtcNow.AddYears(-1).AddDays(-2)),
				Review(Account, "Recent", DateTime.UtcNow.AddMonths(-11)),
				Review(Account, PetitionId, DateTime.UtcNow.AddMonths(-1)),
				Review("somebody.else@example.org", PetitionId, DateTime.UtcNow.AddMonths(-1)));

			await this.AskForReview(PetitionId);

			PeerReviewState[] Reviews = (await Database.Find<PeerReviewState>()).ToArray();
			PeerReviewState[] Own = Array.FindAll(Reviews, (R) => R.BareJid == Account);

			Assert.HasCount(3, Reviews);
			Assert.HasCount(2, Own);

			PeerReviewState Last = Array.Find(Own, (R) => R.PetitionId == PetitionId);

			Assert.IsNotNull(Array.Find(Own, (R) => R.PetitionId == "Recent"));
			Assert.IsNotNull(Last);
			Assert.AreEqual(ReviewerId, Last.ReviewerId.Value);
			Assert.AreEqual(ApplicationId, Last.ApplicationId.Value);
			Assert.IsTrue(Last.Timestamp > DateTime.UtcNow.AddMinutes(-5));

			static PeerReviewState Review(string BareJid, string PetitionId, DateTime Timestamp)
			{
				return new PeerReviewState()
				{
					BareJid = BareJid,
					PetitionId = PetitionId,
					ReviewerId = "4@legal.example.com",
					ApplicationId = "5@legal.example.org",
					Timestamp = Timestamp
				};
			}
		}

		/// <summary>
		/// Anyone can operate a Trust Provider, and let it issue a valid copy of an identity it has seen. Identities are only accepted from the
		/// legal component.
		/// </summary>
		/// <param name="From">Sender of the identity.</param>
		/// <param name="Id">ID of the identity.</param>
		/// <param name="Provider">Trust Provider, as specified by the identity.</param>
		/// <param name="Expected">If it is to be accepted.</param>
		[TestMethod]
		[DataRow(Component, "2@legal.example.org", Component, true)]
		[DataRow("Legal.Example.Org", "2@legal.example.org", Component, true)]
		[DataRow("legal.example.com", "2@legal.example.com", "legal.example.com", false)]
		[DataRow("example.org", "2@example.org", "example.org", false)]
		[DataRow("legal.example.org.example.com", "2@legal.example.org.example.com", "legal.example.org.example.com", false)]
		[DataRow("legal.exam\u00ADple.org", "2@legal.exam\u00ADple.org", "legal.exam\u00ADple.org", false)]     // Only looks the same.
		[DataRow("legal.exam\u00ADple.org", ApplicationId, Component, false)]
		[DataRow(Stranger, ApplicationId, Component, false)]
		public async Task ContractsClient_Sender_Test_07_Identity(string From, string Id, string Provider, bool Expected)
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);

			Assert.AreEqual(ApplicationId, await this.contractsClient.GetLatestApprovedLegalId());
			Assert.AreEqual(Expected, await this.Receive(From, Issue(Identity, Id, Provider, IdentityState.Approved, 5)));
			Assert.AreEqual(Expected ? Id : ApplicationId, await this.contractsClient.GetLatestApprovedLegalId());
		}

		/// <summary>
		/// If the client applies for an identity with another Trust Provider, messages with that identity are accepted, also after the client has
		/// been restarted. Other identities from the same Trust Provider are not.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_08_OtherTrustProvider()
		{
			const string Other = "legal.example.net";
			const string Id = "1@" + Other;

			LegalIdentity Identity = await this.Apply(Other);
			Assert.AreEqual(Id, Identity.Id);

			await this.StopClient();
			await this.StartClient();

			Assert.IsTrue(await this.Receive(Other, Issue(Identity, Id, Other, IdentityState.Approved, 10)));
			Assert.AreEqual(Id, await this.contractsClient.GetLatestApprovedLegalId());

			Assert.IsFalse(await this.Receive(Other, Issue(Identity, "2@" + Other, Other, IdentityState.Approved, 5)));
			Assert.AreEqual(Id, await this.contractsClient.GetLatestApprovedLegalId());
		}

		/// <summary>
		/// The client uses identities from its legal component before those from others, even if the others are newer. Earlier versions of the
		/// client can have accepted copies of its identities from others.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_09_OwnIdentityFirst()
		{
			const string Other = "legal.example.net";
			byte[] Data = Encoding.UTF8.GetBytes("Text to sign");

			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);
			await this.contractsClient.GenerateNewKeys();
			LegalIdentity OtherIdentity = await this.CreateApprovedIdentity(Other, 5);

			Assert.AreEqual(ApplicationId, await this.contractsClient.GetLatestApprovedLegalId());

			byte[] Signature = await this.contractsClient.SignAsync(Data, SignWith.LatestApprovedId);
			Assert.IsTrue(this.contractsClient.ValidateSignature(Identity, Data, Signature));
			Assert.IsFalse(this.contractsClient.ValidateSignature(OtherIdentity, Data, Signature));

			// Without identities from the legal component, others are used.

			Assert.IsTrue(await this.Receive(Component, Issue(Identity, ApplicationId, Component, IdentityState.Obsoleted, 1)));
			Assert.AreEqual("1@" + Other, await this.contractsClient.GetLatestApprovedLegalId());

			Signature = await this.contractsClient.SignAsync(Data, SignWith.LatestApprovedId);
			Assert.IsTrue(this.contractsClient.ValidateSignature(OtherIdentity, Data, Signature));
		}

		/// <summary>
		/// Petitions for contracts hosted by the legal component are reported, without first asking for the contract.
		/// </summary>
		[TestMethod]
		[DataRow(Component)]
		[DataRow("Legal.Example.Org")]
		public async Task ContractsClient_Sender_Test_10_ContractPetition(string From)
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);

			Assert.IsTrue(await this.Receive(From, ContractPetition("1@" + Component, Identity)));
			Assert.IsFalse(this.requests.Contains("getContract"));
		}

		/// <summary>
		/// Contracts the client has signed can be hosted by other Trust Providers. Petitions are accepted from the one hosting the contract, and only
		/// from that one. The identity of the one asking is also validated.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_11_OtherTrustProvider()
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);

			await this.SignContract(ApplicationId, Account);

			foreach (string From in new string[] { Stranger, Account, "legal.example.com", "legal.example.net.example.com", "legal.exam\u00ADple.net" })
				await this.receive(Message(From, ContractPetition(ContractId, Identity)));

			Identity.ServerSignature[0] ^= 1;
			await this.receive(Message(OtherProvider, ContractPetition(ContractId, Identity)));
			Identity.ServerSignature[0] ^= 1;

			Assert.IsTrue(await this.Receive(OtherProvider, ContractPetition(ContractId, Identity)));
			Assert.IsTrue(await this.Receive("Legal.Example.Net", ContractPetition(ContractId, Identity)));
			Assert.AreEqual(OtherProvider + ", Legal.Example.Net", string.Join(", ", this.petitions));
		}

		/// <summary>
		/// Anyone can operate a Trust Provider, and claim that the client has signed a contract.
		/// </summary>
		/// <param name="LegalId">ID of the identity that has signed the contract, according to the Trust Provider.</param>
		/// <param name="BareJid">Address of the one who has signed the contract, according to the Trust Provider.</param>
		/// <param name="SignsOther">If the signature was made for another contract.</param>
		[TestMethod]
		[DataRow(null, null, false)]                    // Not signed.
		[DataRow(ApplicationId, Account, true)]         // Not a signature of this contract.
		[DataRow("2@" + OtherProvider, Account, false)] // Valid signature, according to the Trust Provider hosting the contract.
		[DataRow("2@" + Component, Account, false)]     // Valid signature, made by someone else.
		[DataRow("2@" + Component, "other@example.org", false)]
		public async Task ContractsClient_Sender_Test_12_NotSigned(string LegalId, string BareJid, bool SignsOther)
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);

			if (string.IsNullOrEmpty(LegalId))
				await this.HostContract(ContractId);
			else
			{
				this.identities[LegalId] = Identity;
				await this.SignContract(LegalId, BareJid);

				if (SignsOther)
					this.contractXml = this.contractXml.Replace("Test text", "Other text");
			}

			Assert.IsFalse(await this.Receive(OtherProvider, ContractPetition(ContractId, Identity)));
			Assert.IsFalse(await this.Receive(OtherProvider, ContractPetition(ContractId, Identity)));
			Assert.IsEmpty(this.petitions);

			// The client asks for its identities once, and only if the contract could have been signed by one it does not know.

			Assert.AreEqual(BareJid == Account && LegalId != ApplicationId ? 1 : 0, this.requests.FindAll((s) => s == "getLegalIdentities").Count);
		}

		/// <summary>
		/// The contract can have been signed on another device, or before the client was installed.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_13_SignedOnOtherDevice()
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);

			await this.SignContract(ApplicationId, Account);
			await this.StopClient();
			await Database.Clear("LegalIdentityStates");
			await this.StartClient();

			Assert.IsNull(await Database.FindFirstIgnoreRest<LegalIdentityState>());
			Assert.IsTrue(await this.Receive(OtherProvider, ContractPetition(ContractId, Identity)));
			Assert.IsTrue(await this.Receive(OtherProvider, ContractPetition(ContractId, Identity)));
			Assert.HasCount(1, this.requests.FindAll((s) => s == "getLegalIdentities"));
		}

		/// <summary>
		/// If the contract cannot be fetched, it is not possible to know if the client has signed it.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Sender_Test_14_NoAccessToContract()
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);

			Assert.IsFalse(await this.Receive(OtherProvider, ContractPetition(ContractId, Identity)));
			Assert.IsEmpty(this.petitions);
		}

		/// <summary>
		/// Petitions can list the properties and attachments the client needs. Nothing else is then returned. The lists are always sent, and the owner
		/// receives them as they are. An empty list means that nothing is needed. Without a list, everything is returned.
		/// </summary>
		/// <param name="Properties">Names of properties, separated by semicolons, or null if there is no list.</param>
		/// <param name="Attachments">Names of attachments, separated by semicolons, or null if there is no list.</param>
		[TestMethod]
		[DataRow(null, null)]
		[DataRow("", null)]
		[DataRow(null, "")]
		[DataRow("FIRST;A & B", "<Passport>;Photo")]
		public async Task ContractsClient_Sender_Test_15_RequestedParts(string Properties, string Attachments)
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);
			string[] PropertyNames = Properties?.Split(';', StringSplitOptions.RemoveEmptyEntries);
			string[] AttachmentNames = Attachments?.Split(';', StringSplitOptions.RemoveEmptyEntries);
			PetitionEventArgs Received = null;

			this.contractsClient.PetitionForIdentityReceived += (_, e) =>
			{
				Received = e;
				return this.Reported(true);
			};

			this.contractsClient.PetitionForSignatureReceived += (_, e) =>
			{
				Received = e;
				return this.Reported(true);
			};

			async Task AssertReceived()
			{
				// The owner receives the petition from the legal component, which adds the identity of the requestor.

				string Name = this.sentPetition.LocalName + "Msg";

				Assert.IsTrue(await this.Receive(Component, "<" + Name + " xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' id='" +
					Identity.Id + "' pid='" + PetitionId + "' purpose='Test' from='" + Account + "'>" + this.sentPetition.InnerXml + Serialize(Identity) +
					"</" + Name + ">"));

				CollectionAssert.AreEqual(PropertyNames, Received.Properties);
				CollectionAssert.AreEqual(AttachmentNames, Received.Attachments);
			}

			await this.contractsClient.PetitionIdentityAsync(Identity.Id, PetitionId, "Test", PropertyNames, AttachmentNames);
			await AssertReceived();

			await this.contractsClient.PetitionIdentityAsync(Component, Identity.Id, PetitionId, "Test", "<context xmlns='http://example.com/Test'/>",
				PropertyNames, AttachmentNames);
			await AssertReceived();

			await this.contractsClient.PetitionSignatureAsync(Identity.Id, [1, 2, 3], PetitionId, "Test", PropertyNames, AttachmentNames);
			await AssertReceived();
		}

		/// <summary>
		/// Petitions, and the answers to them, can contain one context from the other client. It can be placed anywhere, and uses another namespace than
		/// the information from the server.
		/// </summary>
		/// <param name="Name">Name of the message.</param>
		[TestMethod]
		[DataRow("petitionIdentityMsg")]
		[DataRow("petitionIdentityResponseMsg")]
		[DataRow("petitionSignatureMsg")]
		[DataRow("petitionSignatureResponseMsg")]
		[DataRow("petitionContractMsg")]
		[DataRow("petitionContractResponseMsg")]
		public async Task ContractsClient_Sender_Test_16_Context(string Name)
		{
			const string Context = "<test xmlns=\"http://example.com/Test\" nr=\"1\">A &amp; <b>B</b></test>";

			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);
			string Contents = await this.ServerContents(Name, Identity);

			this.ReportPetitions();

			Assert.AreEqual(string.Empty, await this.ReceivePetition(Name, Contents));
			Assert.AreEqual(Context, await this.ReceivePetition(Name, Context + Contents));
			Assert.AreEqual(Context, await this.ReceivePetition(Name, Contents + Context));

			await this.AssertIgnored(Name, Contents, Context + Contents + Context);
			await this.AssertIgnored(Name, Contents, Contents + "<test xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "'/>" + Context + Context);
		}

		/// <summary>
		/// The server adds the identity of the other client, or the contract, to petitions and to the answers to them. If there are two, the other client has
		/// added one of them, perhaps to appear to be somebody else.
		/// </summary>
		/// <param name="Name">Name of the message.</param>
		/// <param name="Namespace">Namespace of the one added.</param>
		[TestMethod]
		[DataRow("petitionIdentityMsg", ContractsClient.NamespaceLegalIdentitiesNeuroFoundationV1)]
		[DataRow("petitionIdentityMsg", ContractsClient.NamespaceLegalIdentitiesIeeeV1)]
		[DataRow("petitionIdentityResponseMsg", ContractsClient.NamespaceLegalIdentitiesNeuroFoundationV1)]
		[DataRow("petitionIdentityResponseMsg", ContractsClient.NamespaceLegalIdentitiesIeeeV1)]
		[DataRow("petitionSignatureMsg", ContractsClient.NamespaceLegalIdentitiesNeuroFoundationV1)]
		[DataRow("petitionSignatureMsg", ContractsClient.NamespaceLegalIdentitiesIeeeV1)]
		[DataRow("petitionSignatureResponseMsg", ContractsClient.NamespaceLegalIdentitiesNeuroFoundationV1)]
		[DataRow("petitionSignatureResponseMsg", ContractsClient.NamespaceLegalIdentitiesIeeeV1)]
		[DataRow("petitionContractMsg", ContractsClient.NamespaceLegalIdentitiesNeuroFoundationV1)]
		[DataRow("petitionContractMsg", ContractsClient.NamespaceLegalIdentitiesIeeeV1)]
		[DataRow("petitionContractResponseMsg", ContractsClient.NamespaceSmartContractsNeuroFoundationV1)]
		[DataRow("petitionContractResponseMsg", ContractsClient.NamespaceSmartContractsIeeeV1)]
		public async Task ContractsClient_Sender_Test_17_OtherInformation(string Name, string Namespace)
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);
			string Contents = await this.ServerContents(Name, Identity);
			string Other;

			if (Name == "petitionContractResponseMsg")
				Other = (await this.HostedContract("2@" + Component)).Replace(ContractsClient.NamespaceSmartContractsCurrent, Namespace);
			else
				Other = Issue(Identity, "2@" + Component, Component, IdentityState.Approved, 5).Replace(Identity.Namespace, Namespace);

			this.ReportPetitions();

			await this.AssertIgnored(Name, Contents, Other + Contents);
			await this.AssertIgnored(Name, Contents, Contents + Other);
		}

		/// <summary>
		/// Other Trust Providers can send signature petitions directly to the client. The legal component, which returns the answer, then does not know what
		/// the petition lists, and would return the entire identity. The client would promise something else. Such petitions are discarded.
		/// </summary>
		/// <param name="From">Sender of the petition.</param>
		/// <param name="Lists">What the petition lists.</param>
		/// <param name="Expected">If it is to be accepted.</param>
		[TestMethod]
		[DataRow(OtherProvider, "", true)]
		[DataRow(OtherProvider, "<properties><property>FIRST</property></properties>", false)]
		[DataRow(OtherProvider, "<attachments/>", false)]
		[DataRow(Component, "<properties><property>FIRST</property></properties><attachments/>", true)]
		public async Task ContractsClient_Sender_Test_18_ListsFromOtherTrustProvider(string From, string Lists, bool Expected)
		{
			LegalIdentity Identity = await this.CreateApprovedIdentity(Component, 10);
			string Requestor = Issue(Identity, "3@" + OtherProvider, OtherProvider, IdentityState.Approved, 5);

			this.ReportPetitions();

			Assert.AreEqual(Expected, await this.Receive(From, Petition("petitionSignatureMsg", PetitionId, Lists + "<content>AQID</content>" + Requestor)));
		}

		/// <summary>
		/// Gets what the server adds to a petition, or to the answer to one.
		/// </summary>
		/// <param name="Name">Name of the message.</param>
		/// <param name="Identity">Identity of the other client.</param>
		/// <returns>XML</returns>
		private async Task<string> ServerContents(string Name, LegalIdentity Identity)
		{
			switch (Name)
			{
				case "petitionContractResponseMsg":
					return await this.HostedContract("1@" + Component);

				case "petitionSignatureMsg":
					return "<content>AQID</content>" + Serialize(Identity);

				case "petitionSignatureResponseMsg":
					return "<signature>" + Convert.ToBase64String(await this.contractsClient.SignAsync([1, 2, 3], SignWith.LatestApprovedId)) + "</signature>" +
						Serialize(Identity);

				default:
					return Serialize(Identity);
			}
		}

		/// <summary>
		/// Gets a contract hosted by the legal component.
		/// </summary>
		/// <param name="ContractId">ID of contract.</param>
		/// <returns>XML</returns>
		private async Task<string> HostedContract(string ContractId)
		{
			await this.HostContract(ContractId);

			return this.contractXml.Replace("</contract>", "<status created='2026-01-01T00:00:00Z' provider='" + Component + "' state='Signed'/></contract>");
		}

		/// <summary>
		/// Petitions for identities and signatures, and answers to petitions, are only reported to the tests that need them.
		/// </summary>
		private void ReportPetitions()
		{
			this.contractsClient.PetitionForIdentityReceived += (_, e) => this.ReportedPetition(e.PetitionId, e.Context);
			this.contractsClient.PetitionForSignatureReceived += (_, e) => this.ReportedPetition(e.PetitionId, e.Context);
			this.contractsClient.PetitionedIdentityResponseReceived += (_, e) => this.ReportedPetition(e.PetitionId, e.Context);
			this.contractsClient.PetitionedSignatureResponseReceived += (_, e) => this.ReportedPetition(e.PetitionId, e.Context);
			this.contractsClient.PetitionedContractResponseReceived += (_, e) => this.ReportedPetition(e.PetitionId, e.Context);
		}

		/// <summary>
		/// The client ignores a message. The next one is received as usual.
		/// </summary>
		/// <param name="Name">Name of the message.</param>
		/// <param name="Contents">Valid contents.</param>
		/// <param name="Invalid">Contents the client is to ignore.</param>
		private async Task AssertIgnored(string Name, string Contents, string Invalid)
		{
			const string InvalidId = "Invalid";

			await this.PreparePetition(Name, InvalidId);

			string Xml = Petition(Name, InvalidId, Invalid);

			if (Name.EndsWith("ResponseMsg"))
				Assert.IsFalse(await this.Receive(Component, Xml));
			else
				await this.receive(Message(Component, Xml));    // The client does not warn.

			await this.ReceivePetition(Name, Contents);
			Assert.IsFalse(this.contexts.ContainsKey(InvalidId), "Message was not ignored.");
		}

		/// <summary>
		/// The client receives a petition, or the answer to one.
		/// </summary>
		/// <param name="Name">Name of the message.</param>
		/// <param name="Contents">Contents of the message.</param>
		/// <returns>Context of the petition.</returns>
		private async Task<string> ReceivePetition(string Name, string Contents)
		{
			await this.PreparePetition(Name, PetitionId);

			Assert.IsTrue(await this.Receive(Component, Petition(Name, PetitionId, Contents)));
			Assert.IsTrue(this.contexts.TryRemove(PetitionId, out string Context));

			return Context;
		}

		/// <summary>
		/// The client only accepts signatures it has petitioned.
		/// </summary>
		/// <param name="Name">Name of the message the client is to receive.</param>
		/// <param name="PetitionId">ID of petition.</param>
		private async Task PreparePetition(string Name, string PetitionId)
		{
			if (Name == "petitionSignatureResponseMsg")
				await this.contractsClient.PetitionSignatureAsync(ApplicationId, [1, 2, 3], PetitionId, "Test").WaitAsync(timeout);
		}

		private async Task StartClient()
		{
			NestingTests.TestTransport Transport = new();

			this.client = new XmppClient(Transport, XmppState.Connected,
				"<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>", "</stream:stream>", Account,
				typeof(ContractsClientSenderTests).Assembly, new InMemorySniffer("Test"));

			this.contractsClient = new ContractsClient(this.client, Component);
			Assert.IsTrue(await this.contractsClient.LoadKeys(true));

			this.contractsClient.IdentityReview += (_, e) => this.Reported(true);
			this.contractsClient.ClientMessage += (_, e) => this.Reported(true);
			this.contractsClient.PetitionClientUrlReceived += (_, e) => this.Reported(true);
			this.contractsClient.IdentityUpdated += (_, e) => this.Reported(true);
			this.contractsClient.PetitionForContractReceived += (_, e) =>
			{
				this.petitions.Add(e.From);
				return this.ReportedPetition(e.PetitionId, e.Context);
			};

			// The client warns when it discards a message.

			this.client.OnWarning += (Text) =>
			{
				this.Reported(false);
				return Text;
			};

			// Everybody responds to requests, has the same public key, registers applications, and hosts the same contract.

			Transport.OnTextSent += (_, Text) =>
			{
				Match Id = Regex.Match(Text, "^<iq [^>]*id='([^']*)'");
				Match To = Regex.Match(Text, "^<iq [^>]*to='([^']*)'");

				if (Id.Success)
				{
					XmlElement Request = (XmlElement)XML.ParseXml(Text, true).DocumentElement.FirstChild;
					string Address = To.Groups[1].Value;
					string Response = string.Empty;
					bool Ok = true;

					this.requests.Add(Request.LocalName);

					switch (Request.LocalName)
					{
						case "getPublicKey":
							Response = serverKeyXml;
							break;

						case "apply":
							LegalIdentity Application = LegalIdentity.Parse((XmlElement)Request.GetElementsByTagName("identity")[0]);
							Response = Issue(Application, "1@" + Address, Address, IdentityState.Created, 20);
							break;

						case "getLegalIdentities":
							Response = "<identities xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "'>" + this.accountIdentity + "</identities>";
							break;

						case "getContract":
							Response = this.contractXml;
							Ok = !string.IsNullOrEmpty(Response);
							break;

						case "petitionIdentity":
						case "petitionSignature":
							this.sentPetition = Request;
							break;

						case "validateSignature":
							Ok = this.identities.TryGetValue(XML.Attribute(Request, "id"), out LegalIdentity Signatory) &&
								this.contractsClient.ValidateSignature(Signatory, Convert.FromBase64String(XML.Attribute(Request, "data")),
								Convert.FromBase64String(XML.Attribute(Request, "s"))) == true;

							if (Ok)
								Response = Serialize(Signatory);
							break;
					}

					if (!Ok)
						Response = "<error type='auth'><forbidden xmlns='urn:ietf:params:xml:ns:xmpp-stanzas'/></error>";

					Task.Run(() => Transport.Receive("<iq type='" + (Ok ? "result" : "error") + "' id='" + Id.Groups[1].Value + "' from='" + Address + "'>" +
						Response + "</iq>"));
				}

				return Task.FromResult(true);
			};

			this.receive = Transport.Receive;
		}

		private async Task StopClient()
		{
			if (this.client is not null)
			{
				this.contractsClient.Dispose();
				await this.client.DisposeAsync();
				this.client = null;

				// Information about identities is also kept in memory. The next client is to get it from its database.

				foreach (LegalIdentityState State in await Database.Find<LegalIdentityState>())
				{
					if (!CaseInsensitiveString.IsNullOrEmpty(State.LegalId))
						Types.UnregisterSingleton(State, State.LegalId.Value);
				}
			}
		}

		private Task Reported(bool Accepted)
		{
			this.reported?.TrySetResult(Accepted);
			return Task.CompletedTask;
		}

		private Task ReportedPetition(string PetitionId, XmlElement Context)
		{
			this.contexts[PetitionId] = Context?.OuterXml ?? string.Empty;
			return this.Reported(true);
		}

		/// <summary>
		/// The client receives a message.
		/// </summary>
		/// <param name="From">Sender of the message.</param>
		/// <param name="Xml">Contents of the message.</param>
		/// <returns>If the client reported the message (true), or discarded it (false).</returns>
		private async Task<bool> Receive(string From, string Xml)
		{
			TaskCompletionSource<bool> Reported = new(TaskCreationOptions.RunContinuationsAsynchronously);

			this.reported = Reported;
			await this.receive(Message(From, Xml));

			return await Reported.Task.WaitAsync(timeout);
		}

		private static string Message(string From, string Xml)
		{
			return "<message from='" + From + "' to='" + Account + "'>" + Xml + "</message>";
		}

		private Task AskForReview(string PetitionId)
		{
			LegalIdentity Application = new()
			{
				Id = ApplicationId,
				Namespace = ContractsClient.NamespaceLegalIdentitiesCurrent,
				Provider = Component
			};

			return this.contractsClient.PetitionPeerReviewIDAsync(ReviewerId, Application, PetitionId, "Purpose").WaitAsync(timeout);
		}

		private Task<LegalIdentity> Apply(string Provider)
		{
			return this.contractsClient.ApplyAsync(Provider, [new Property("FIRST", "Jon"), new Property("JID", Account)]).WaitAsync(timeout);
		}

		private async Task<LegalIdentity> CreateApprovedIdentity(string Provider, int MinutesAgo)
		{
			LegalIdentity Identity = await this.Apply(Provider);
			string Xml = Issue(Identity, Identity.Id, Provider, IdentityState.Approved, MinutesAgo);

			Assert.IsTrue(await this.Receive(Provider, Xml));

			this.identities[Identity.Id] = Identity;
			this.accountIdentity = Xml;

			return Identity;
		}

		/// <summary>
		/// The client signs a contract hosted by another Trust Provider.
		/// </summary>
		/// <param name="LegalId">ID of identity, as specified by the contract.</param>
		/// <param name="BareJid">Address of the client, as specified by the contract.</param>
		private async Task SignContract(string LegalId, string BareJid)
		{
			Contract Contract = await this.HostContract(ContractId);
			StringBuilder Xml = new();

			Contract.Serialize(Xml, false, false, false, false, false, false, false);

			await this.HostContract(ContractId, new ClientSignature()
			{
				LegalId = LegalId,
				BareJid = BareJid,
				Role = "Part",
				Timestamp = DateTime.UtcNow.Date,
				DigitalSignature = await this.contractsClient.SignAsync(Encoding.UTF8.GetBytes(Xml.ToString()), SignWith.LatestApprovedId)
			});
		}

		/// <summary>
		/// A Trust Provider hosts a contract.
		/// </summary>
		/// <param name="ContractId">ID of contract.</param>
		/// <param name="Signatures">Signatures of the contract.</param>
		/// <returns>Contract</returns>
		private async Task<Contract> HostContract(string ContractId, params ClientSignature[] Signatures)
		{
			const string Text = "<paragraph><text>Test text</text></paragraph>";
			ParsedContract Parsed = await Contract.Parse(XML.ParseXml("<contract xmlns='" + ContractsClient.NamespaceSmartContractsCurrent + "' id='" + ContractId +
				"' visibility='Public' duration='P1Y' archiveReq='P1Y' archiveOpt='P1Y' canActAsTemplate='false'><test xmlns='http://example.org/test'/>" +
				"<role name='Part' minCount='1' maxCount='2'><description xml:lang='en'>" + Text + "</description></role>" +
				"<parts><open/></parts><humanReadableText xml:lang='en'>" + Text + "</humanReadableText></contract>", true).DocumentElement, null, true);

			Parsed.Contract.ClientSignatures = Signatures;

			StringBuilder Xml = new();
			Parsed.Contract.Serialize(Xml, true, true, true, false, false, false, false);
			this.contractXml = Xml.ToString();

			return Parsed.Contract;
		}

		/// <summary>
		/// Trust Provider issues an identity the client has applied for.
		/// </summary>
		/// <param name="Identity">Identity, signed by the client.</param>
		/// <param name="Id">ID of the issued identity.</param>
		/// <param name="Provider">Trust Provider.</param>
		/// <param name="State">State of the issued identity.</param>
		/// <param name="MinutesAgo">When the identity was updated.</param>
		/// <returns>XML of the issued identity.</returns>
		private static string Issue(LegalIdentity Identity, string Id, string Provider, IdentityState State, int MinutesAgo)
		{
			DateTime Now = DateTime.UtcNow.AddMinutes(-MinutesAgo);

			Identity.Id = Id;
			Identity.Provider = Provider;
			Identity.State = State;
			Identity.Created = Now.Date.AddDays(-1);
			Identity.Updated = new DateTime(Now.Year, Now.Month, Now.Day, Now.Hour, Now.Minute, Now.Second, DateTimeKind.Utc);
			Identity.From = Identity.Created;
			Identity.To = Identity.Created.AddYears(1);

			StringBuilder Xml = new();
			Identity.Serialize(Xml, false, true, true, true, true, false, false);
			Identity.ServerSignature = serverKey.Sign(Encoding.UTF8.GetBytes(Xml.ToString()));

			return Serialize(Identity);
		}

		private static string Serialize(LegalIdentity Identity)
		{
			StringBuilder Xml = new();
			Identity.Serialize(Xml, true, true, true, true, true, true, true);

			return Xml.ToString();
		}

		private static string IdentityReview(string ApplicationId)
		{
			return "<identityReview xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' id='" + ApplicationId +
				"'><invalidClaim claim='FIRST' message='Not valid.'/></identityReview>";
		}

		private static string ClientMessage(string ApplicationId)
		{
			return "<clientMessage xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' id='" + ApplicationId + "' code='Test'/>";
		}

		private static string PetitionClientUrl(string PetitionId)
		{
			return "<petitionClientUrl xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' pid='" + PetitionId +
				"' url='https://example.net/review'/>";
		}

		private static string Petition(string Name, string PetitionId, string Contents)
		{
			return "<" + Name + " xmlns='" + (Name.Contains("Contract") ? ContractsClient.NamespaceSmartContractsCurrent :
				ContractsClient.NamespaceLegalIdentitiesCurrent) + "' id='1@" + Component + "' pid='" + PetitionId + "' purpose='Test' from='" + Stranger +
				"' response='true' clientEp='127.0.0.1'>" + Contents + "</" + Name + ">";
		}

		private static string ContractPetition(string ContractId, LegalIdentity Requestor)
		{
			return "<petitionContractMsg xmlns='" + ContractsClient.NamespaceSmartContractsCurrent + "' id='" + ContractId + "' pid='" + PetitionId +
				"' purpose='Test' from='" + Stranger + "' clientEp='127.0.0.1'>" + Serialize(Requestor) + "</petitionContractMsg>";
		}
	}
}
