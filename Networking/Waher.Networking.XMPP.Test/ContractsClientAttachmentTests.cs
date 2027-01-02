using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Networking.HTTP;
using Waher.Networking.XMPP.Contracts;
using Waher.Networking.XMPP.Contracts.EventArguments;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Runtime.Inventory;
using Waher.Runtime.Temporary;
using Waher.Security;

namespace Waher.Networking.XMPP.Test
{
	/// <summary>
	/// Servers ask clients to sign a nonce, before they return an attachment. The same key signs payments, contracts and petitions. Anyone can host
	/// attachments, and clients download them by themselves when they validate identities. Nothing but nonces must therefore be signed.
	/// </summary>
	[TestClass]
	public class ContractsClientAttachmentTests
	{
		private const string Account = "signer@example.org";
		private const string LegalId = "1@legal.example.org";
		private const string Realm = "legal.example.net";
		private const string Url = "http://localhost:8095/Attachment.txt";
		private const string ContentType = "text/plain; charset=utf-8";
		private const int NonceLength = 128;

		// Payment order of the same size as a nonce.
		private const string Payment = "edaler:id=3f2504e0-4f89-11d3-9a0c-0305e82c3301;f=signer@example.org;t=x@a.io;am=100;cu=EUR;" +
			"cr=2027-01-02T10:00:00Z;ex=2027-01-05";

		private static readonly TimeSpan timeout = TimeSpan.FromSeconds(30);
		private static readonly byte[] attachment = Encoding.UTF8.GetBytes("Hello");

		private readonly List<string> authorizations = [];
		private FilesProvider provider;
		private HttpServer webServer;
		private XmppClient client;
		private ContractsClient contractsClient;
		private LegalIdentityState identity;
		private IE2eEndpoint key;
		private string dataFolder;
		private string nonce;

		[TestInitialize]
		public async Task TestInitialize()
		{
			this.dataFolder = Path.Combine("Data", "ContractsClientAttachmentTests");
			this.DeleteDatabase();     // If an earlier test was interrupted.

			this.provider = await FilesProvider.CreateAsync(this.dataFolder, "Default", 8192, 1000, 8192, Encoding.UTF8, 10000, false);
			Database.Register(this.provider, false);

			this.webServer = new HttpServer(8095);
			this.webServer.Register("/Attachment.txt", this.GetAttachment);

			this.client = new XmppClient(new NestingTests.TestTransport(), XmppState.Connected,
				"<stream:stream xmlns='jabber:client' xmlns:stream='http://etherx.jabber.org/streams'>", "</stream:stream>", Account,
				typeof(ContractsClientAttachmentTests).Assembly);

			this.contractsClient = new ContractsClient(this.client, "legal.example.org");
			Assert.IsTrue(await this.contractsClient.LoadKeys(true));

			Assert.IsTrue(Security.E2EE.E2eEndpoint.TryCreateEndpoint("ed448", Security.E2EE.E2eEndpoint.IoTHarmonizationE2ECurrent, out this.key));

			string Xml = ((Security.EllipticCurves.E2EE.EllipticCurveEndpoint)this.key).Curve.Export();

			this.identity = new LegalIdentityState(LegalId)
			{
				BareJid = Account,
				PublicKey = (byte[])this.key.PublicKey.Clone(),
				KeyName = this.key.LocalName,
				KeyNamespace = this.key.Namespace,
				PrivateKey = Convert.FromBase64String(Regex.Match(Xml, " d=[\"']([^\"']*)[\"']").Groups[1].Value),
				State = IdentityState.Approved,
				Timestamp = DateTime.UtcNow
			};

			await Database.Insert(this.identity);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.contractsClient.Dispose();
			await this.client.DisposeAsync();
			await this.webServer.DisposeAsync();

			this.key.Dispose();
			Types.UnregisterSingleton(this.identity, LegalId);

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
		/// Nonces are signed, and the attachment is returned.
		/// </summary>
		[TestMethod]
		public async Task ContractsClient_Attachment_Test_01_Nonce()
		{
			for (int i = 0; i < 10; i++)
			{
				byte[] Nonce = RandomNumberGenerator.GetBytes(NonceLength);

				CollectionAssert.AreEqual(attachment, await this.Download(Nonce));
				this.AssertSigned(Nonce);
			}
		}

		/// <summary>
		/// Texts are not signed. A payment order that is signed can be used by anyone, to take money from the one who has signed it.
		/// </summary>
		/// <param name="Text">Text that the server sends instead of a nonce.</param>
		/// <param name="Count">Number of times the text is repeated.</param>
		[TestMethod]
		[DataRow(Payment, 1)]
		[DataRow(Payment + ";m=VGVzdA==", 1)]
		[DataRow(" ", NonceLength)]
		[DataRow("\u00E5", NonceLength / 2)]
		[DataRow("\U0001F600", NonceLength / 4)]
		[DataRow("\uFFFD\uFFFD  ", NonceLength / 8)]
		public async Task ContractsClient_Attachment_Test_02_Text(string Text, int Count)
		{
			byte[] Data = Encoding.UTF8.GetBytes(string.Concat(Enumerable.Repeat(Text, Count)));

			await Assert.ThrowsAsync<SecurityException>(() => this.Download(Data));
			this.AssertNotSigned();
		}

		/// <summary>
		/// Data of another size is not signed. It could for instance be the hash of a document.
		/// </summary>
		/// <param name="Length">Number of bytes.</param>
		[TestMethod]
		[DataRow(1)]
		[DataRow(32)]
		[DataRow(64)]
		[DataRow(NonceLength - 1)]
		[DataRow(NonceLength + 1)]
		[DataRow(2 * NonceLength)]
		public async Task ContractsClient_Attachment_Test_03_Length(int Length)
		{
			byte[] Data = RandomNumberGenerator.GetBytes(Length);
			Data[0] = 0xff;	// Never occurs in a text.

			await Assert.ThrowsAsync<SecurityException>(() => this.Download(Data));
			this.AssertNotSigned();
		}

		/// <summary>
		/// The client downloads attachments when it validates an identity, for instance of somebody who sends a petition. The user is not asked first.
		/// </summary>
		/// <param name="IsNonce">If the server asks for a signature of a nonce. Otherwise, it sends a payment order.</param>
		/// <param name="Expected">Expected result. The identity lacks the signature of its provider, which is validated after the attachments.</param>
		[TestMethod]
		[DataRow(true, IdentityStatus.NoProviderSignature)]
		[DataRow(false, IdentityStatus.AttachmentUnavailable)]
		public async Task ContractsClient_Attachment_Test_04_Validate(bool IsNonce, IdentityStatus Expected)
		{
			byte[] Nonce = IsNonce ? RandomNumberGenerator.GetBytes(NonceLength) : Encoding.UTF8.GetBytes(Payment);
			LegalIdentity Identity = new()
			{
				Id = "2@" + Realm,
				Provider = Realm,
				State = IdentityState.Approved,
				Created = DateTime.UtcNow.AddDays(-1),
				From = DateTime.UtcNow.AddDays(-1),
				To = DateTime.UtcNow.AddDays(1),
				Properties = [],
				ClientKeyName = this.key.LocalName,
				ClientPubKey = this.key.PublicKey,
				Attachments =
				[
					new()
					{
						Id = "3@" + Realm,
						LegalId = "2@" + Realm,
						ContentType = ContentType,
						FileName = "Attachment.txt",
						Signature = this.key.Sign(attachment),
						Timestamp = DateTime.UtcNow.AddDays(-1),
						Url = Url
					}
				]
			};

			StringBuilder Xml = new();
			Identity.Serialize(Xml, false, false, false, false, false, false, false);
			Identity.ClientSignature = this.key.Sign(Encoding.UTF8.GetBytes(Xml.ToString()));

			this.Ask(Nonce);

			IdentityValidationEventArgs e = await this.contractsClient.ValidateAsync(Identity).WaitAsync(timeout);
			Assert.AreEqual(Expected, e.Status);

			if (IsNonce)
				this.AssertSigned(Nonce);
			else
				this.AssertNotSigned();
		}

		/// <summary>
		/// The web resource of the server that hosts the attachment.
		/// </summary>
		private async Task GetAttachment(HttpRequest Request, HttpResponse Response)
		{
			string Authorization = Request.Header.Authorization?.Value;

			this.authorizations.Add(Authorization);

			if (Authorization is null)
			{
				Response.StatusCode = 401;
				Response.StatusMessage = "Unauthorized";
				Response.SetHeader("WWW-Authenticate", "NeuroFoundation.Sign realm=\"" + Realm + "\", n=\"" + this.nonce + "\"");
			}
			else
			{
				Response.ContentType = ContentType;
				await Response.Write(true, attachment);
			}

			await Response.SendResponse();
		}

		/// <summary>
		/// Selects what the server asks the client to sign.
		/// </summary>
		/// <param name="Nonce">Data to sign.</param>
		private void Ask(byte[] Nonce)
		{
			this.nonce = Convert.ToBase64String(Nonce);
			this.authorizations.Clear();
		}

		private async Task<byte[]> Download(byte[] Nonce)
		{
			this.Ask(Nonce);

			using TemporaryFile File = (await this.contractsClient.GetAttachmentAsync(Url, SignWith.LatestApprovedId).WaitAsync(timeout)).Value;
			using MemoryStream ms = new();

			File.Position = 0;
			await File.CopyToAsync(ms);

			return ms.ToArray();
		}

		private void AssertSigned(byte[] Nonce)
		{
			Assert.HasCount(2, this.authorizations);
			Assert.IsNull(this.authorizations[0]);

			Match M = Regex.Match(this.authorizations[1], "^NeuroFoundation[.]Sign jid=\"" + Regex.Escape(Account) + "[^\"]*\", realm=\"" +
				Regex.Escape(Realm) + "\", n=\"([^\"]*)\", s=\"([^\"]*)\"$");

			Assert.IsTrue(M.Success, this.authorizations[1]);
			Assert.AreEqual(Convert.ToBase64String(Nonce), M.Groups[1].Value);
			Assert.IsTrue(this.key.Verify(Nonce, Convert.FromBase64String(M.Groups[2].Value)), "Invalid signature.");
		}

		private void AssertNotSigned()
		{
			Assert.HasCount(1, this.authorizations);
			Assert.IsNull(this.authorizations[0]);
		}
	}
}
