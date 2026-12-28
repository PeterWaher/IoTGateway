using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Networking.Sniffers;
using Waher.Networking.XMPP.Contracts;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Security;
using Waher.Security.E2EE;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Anyone who knows the address of a client can send messages to it. Messages about its identity applications are only accepted from the legal
	/// component, and from those the client has asked to review the application.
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

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(30);
		private static string serverKey;

		private FilesProvider provider;
		private XmppClient client;
		private ContractsClient contractsClient;
		private Func<string, Task<bool>> receive;
		private TaskCompletionSource<bool> reported;
		private string dataFolder;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			Assert.IsTrue(E2eEndpoint.TryCreateEndpoint("ed448", E2eEndpoint.IoTHarmonizationE2ECurrent, out IE2eEndpoint Key));

			StringBuilder Xml = new();

			Xml.Append("<publicKey xmlns='" + ContractsClient.NamespaceLegalIdentitiesCurrent + "' from='2026-01-01T00:00:00Z'>");
			Key.ToXml(Xml, ContractsClient.NamespaceLegalIdentitiesCurrent);
			Xml.Append("</publicKey>");

			serverKey = Xml.ToString();
			Key.Dispose();
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			this.dataFolder = Path.Combine("Data", "ContractsClientSenderTests");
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

			// The client warns when it discards a message.

			this.client.OnWarning += (Text) =>
			{
				this.Reported(false);
				return Text;
			};

			// The server responds to requests, and has a public key.

			Transport.OnTextSent += (_, Text) =>
			{
				Match M = Regex.Match(Text, "^<iq [^>]*id='([^']*)'");

				if (M.Success)
				{
					string Response = Text.Contains("<getPublicKey ") ? serverKey : string.Empty;
					Task.Run(() => Transport.Receive("<iq type='result' id='" + M.Groups[1].Value + "' from='" + Component + "'>" + Response + "</iq>"));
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
			}
		}

		private Task Reported(bool Accepted)
		{
			this.reported?.TrySetResult(Accepted);
			return Task.CompletedTask;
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
			await this.receive("<message from='" + From + "' to='" + Account + "'>" + Xml + "</message>");

			return await Reported.Task.WaitAsync(timeout);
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
	}
}
