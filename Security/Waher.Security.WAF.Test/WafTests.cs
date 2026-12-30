using System.Security.Cryptography.X509Certificates;
using System.Text;
using Waher.Content;
using Waher.Content.Getters;
using Waher.Events;
using Waher.Events.Console;
using Waher.Networking;
using Waher.Networking.HTTP;
using Waher.Networking.Sniffers;
using Waher.Persistence;
using Waher.Persistence.Files;
using Waher.Persistence.Serialization;
using Waher.Persistence.XmlLedger;
using Waher.Runtime.Counters;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Script;
using Waher.Security.LoginMonitor;
using Waher.Security.WAF.Model.Conditions;

namespace Waher.Security.WAF.Test
{
	[TestClass]
	public sealed class WafTests
	{
		internal static LoginAuditor auditor = null;
		private static FilesProvider filesProvider = null;
		private static ConsoleEventSink eventSink = null;
		private static XmlFileLedger ledger = null;
		private HttpServer server = null;
		private X509Certificate2 certificate;
		private ConsoleOutSniffer sniffer;

		[AssemblyInitialize]
		public static async Task AssemblyInitialize(TestContext _)
		{
			Types.Initialize(
				typeof(HttpServer).Assembly,
				typeof(WafTests).Assembly,
				typeof(Expression).Assembly,
				typeof(WebApplicationFirewall).Assembly,
				typeof(InternetContent).Assembly,
				typeof(Database).Assembly,
				typeof(FilesProvider).Assembly,
				typeof(ObjectSerializer).Assembly,
				typeof(LoginAuditor).Assembly,
				typeof(XmlFileLedger).Assembly,
				typeof(RuntimeCounters).Assembly);

			eventSink = new ConsoleEventSink(false);
			Log.Register(eventSink);

			filesProvider = await FilesProvider.CreateAsync("Data", "Default", 8192, 10000, 8192, Encoding.UTF8, 10000, true);
			Database.Register(filesProvider);

			ledger = new XmlFileLedger(Console.Out);
			await ledger.Start();
			Ledger.Register(ledger);
			Ledger.StartListeningToDatabaseEvents();

			auditor = new LoginAuditor("Login Auditor",
				new LoginInterval(4, TimeSpan.FromHours(1)),    // Maximum 4 failed login attempts in an hour
				new LoginInterval(2, TimeSpan.FromDays(1)),     // Maximum 2x4 failed login attempts in a day
				new LoginInterval(2, TimeSpan.FromDays(7)),     // Maximum 2x2x4 failed login attempts in a week
				new LoginInterval(2, TimeSpan.MaxValue));       // Maximum 2x2x2x4 failed login attempts in total, then blocked.

			Log.Register(auditor);

			await ResetEndpoint();	// State is persisted. Start each run from a clean state.

			InternetContent.SetDefaultTimeout(3000, false);
		}

		[AssemblyCleanup]
		public static async Task AssemblyCleanup()
		{
			if (filesProvider is not null)
			{
				await filesProvider.DisposeAsync();
				filesProvider = null;
			}

			if (eventSink is not null)
			{
				Log.Unregister(eventSink);
				await eventSink.DisposeAsync();
				eventSink = null;
			}

			Ledger.StopListeningToDatabaseEvents();

			if (ledger is not null)
			{
				await ledger.Stop();
				ledger = null;
			}

			if (auditor is not null)
			{
				Log.Unregister(auditor);
				await auditor.DisposeAsync();
				auditor = null;
			}
		}

		public TestContext TestContext { get; set; }

		/// <summary>
		/// Unblocks the local endpoint, clears all its login counters and timestamps, and persists the result.
		/// </summary>
		private static Task ResetEndpoint()
		{
			return auditor.UnblockAndReset("[::1]");
		}

		private Task SetupServer(string FirewallFileName)
		{
			WebApplicationFirewall Firewall = WebApplicationFirewall.LoadFromFile(
				Path.Combine("Data", FirewallFileName), auditor, "Data");

			return this.SetupServer(Firewall);
		}

		private async Task SetupServer(WebApplicationFirewall Firewall)
		{
			this.certificate = Certificates.LoadCertificate("Waher.Security.WAF.Test.Data.certificate.pfx", "testexamplecom");  // Certificate from http://www.cert-depot.com/
			this.server = new([8084], [8091], this.certificate, false,
				ClientCertificates.Optional, true, [], false)
			{
				WebApplicationFirewall = Firewall
			};

			Types.SetModuleParameter("HTTP", this.server);

			this.server.Register("/A", (req, resp) => resp.Return("Hello World!"));
			this.server.Register("/A/C", (req, resp) => resp.Return("Hello again."));
			this.server.Register("/B", (req, resp) => resp.Return("SubPath: " + req.SubPath), true, true);
			this.server.Register("/P", null, async (req, resp) => await resp.Return((await req.DecodeDataAsync()).Decoded));
			this.server.Register(new HttpFolderResource(string.Empty, "Data", false, false, true, true));

			this.sniffer = new ConsoleOutSniffer(BinaryPresentationMethod.Base64, LineEnding.NewLine);
			this.server.Add(this.sniffer);

			await Database.Clear("OpenIntelligence");
			await Database.Clear("WafLists");
			await Database.Clear("WafListsIgnoreCase");
		}

		private async Task CloseServer()
		{
			if (this.server is not null)
			{
				await this.server?.DisposeAsync();
				this.server = null;
			}

			if (this.sniffer is not null)
			{
				await this.sniffer.FlushAsync();
				await this.sniffer.DisposeAsync();
			}

			if (ledger is not null)
				await ledger.Flush();
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			string TestName = this.TestContext!.TestName;
			await this.SetupServer(TestName + ".xml");
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await this.CloseServer();
		}

		private Task Get(string RelativeUrl, int ExpectedStatusCode, bool Encrypted)
		{
			return this.Get(RelativeUrl, ExpectedStatusCode, null, Encrypted);
		}

		private Task Get(string RelativeUrl, Type ExpectedException, bool Encrypted)
		{
			return this.Get(RelativeUrl, 0, ExpectedException, Encrypted);
		}

		private async Task Get(string RelativeUrl, int ExpectedStatusCode,
			Type ExpectedException, bool Encrypted)
		{
			Uri Uri = GetUri(RelativeUrl, Encrypted);
			ContentResponse Response;

			try
			{
				if (ExpectedStatusCode >= 300 && ExpectedStatusCode <= 309)
				{
					HttpClientHandler Handler = WebGetter.GetClientHandler(this.certificate,
						null, Uri);

					Handler.AllowAutoRedirect = false;

					using HttpClient HttpClient = new(Handler, true)
					{
						Timeout = TimeSpan.FromMilliseconds(10000)
					};

					using HttpRequestMessage Request = new()
					{
						RequestUri = Uri,
						Method = HttpMethod.Get
					};

					WebGetter.PrepareHeaders(Request,
						[new KeyValuePair<string, string>("Accept", "*/*")],
						Handler);

					HttpResponseMessage Response2 = await HttpClient.SendAsync(Request);

					Response = await WebGetter.ProcessResponse(Response2, Uri);
				}
				else
				{
					Response = await InternetContent.GetAsync(Uri, this.certificate,
						new KeyValuePair<string, string>("Accept", "*/*"));
				}
			}
			catch (Exception ex)
			{
				Response = new ContentResponse(ex);
			}

			CheckResponse(Response, ExpectedStatusCode, ExpectedException);
		}

		private Task Post(string RelativeUrl, object Data, int ExpectedStatusCode,
			bool Encrypted)
		{
			return this.Post(RelativeUrl, Data, ExpectedStatusCode, null, Encrypted);
		}

		//private Task Post(string RelativeUrl, object Data, Type ExpectedException, 
		//	bool Encrypted)
		//{
		//	return this.Post(RelativeUrl, Data, 0, ExpectedException, Encrypted);
		//}

		private async Task Post(string RelativeUrl, object Data,
			int ExpectedStatusCode, Type ExpectedException, bool Encrypted)
		{
			Uri Uri = GetUri(RelativeUrl, Encrypted);
			ContentResponse Response;

			try
			{
				Response = await InternetContent.PostAsync(Uri, Data, this.certificate,
					new KeyValuePair<string, string>("Accept", "*/*"));
			}
			catch (Exception ex)
			{
				Response = new ContentResponse(ex);
			}

			CheckResponse(Response, ExpectedStatusCode, ExpectedException);
		}

		private static Uri GetUri(string RelativeUrl, bool Encrypted)
		{
			if (Encrypted)
				return new Uri("https://localhost:8091" + RelativeUrl);
			else
				return new Uri("http://localhost:8084" + RelativeUrl);
		}

		private static void CheckResponse(ContentResponse Response, int ExpectedStatusCode,
			Type ExpectedException)
		{
			if (ExpectedStatusCode == 200)
				Response.AssertOk();
			else
			{
				Assert.IsTrue(Response.HasError, "Error response expected.");

				if (ExpectedException is null)
				{
					WebException ErrorResponse = Response.Error as WebException;
					Assert.IsNotNull(ErrorResponse, "Error response not of type WebException: " + Response.Error.GetType().FullName);

					Assert.AreEqual(ExpectedStatusCode, (int)ErrorResponse.StatusCode, "Unexpected status code in error response.");
				}
				else
					Assert.AreEqual(ExpectedException, Response.Error.GetType());
			}
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_001_Allow(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_002_Forbid(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 404, false)]
		[DataRow("/A/C", 404, false)]
		[DataRow("/B", 404, false)]
		[DataRow("/B/C", 404, false)]
		[DataRow("/P", 404, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_003_NotFound(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 429, false)]
		[DataRow("/A/C", 429, false)]
		[DataRow("/B", 429, false)]
		[DataRow("/B/C", 429, false)]
		[DataRow("/P", 429, false)]
		[DataRow("/X", 429, false)]
		public async Task Test_004_RateLimited(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", typeof(TaskCanceledException), false)]
		[DataRow("/A/C", typeof(TaskCanceledException), false)]
		[DataRow("/B", typeof(TaskCanceledException), false)]
		[DataRow("/B/C", typeof(TaskCanceledException), false)]
		[DataRow("/P", typeof(TaskCanceledException), false)]
		[DataRow("/X", typeof(TaskCanceledException), false)]
		public async Task Test_005_Ignore(string Resource, Type ExpectedException,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedException, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", typeof(HttpRequestException), false)]
		[DataRow("/A/C", typeof(HttpRequestException), false)]
		[DataRow("/B", typeof(HttpRequestException), false)]
		[DataRow("/B/C", typeof(HttpRequestException), false)]
		[DataRow("/P", typeof(HttpRequestException), false)]
		[DataRow("/X", typeof(HttpRequestException), false)]
		public async Task Test_006_Close(string Resource, Type ExpectedException,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedException, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_007_UriMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_008_PathMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_009_ResourceMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", "Hello", 403, false)]
		[DataRow("/A/C", "Hello", 403, false)]
		[DataRow("/B", "Hello", 403, false)]
		[DataRow("/B/C", "Hello", 403, false)]
		[DataRow("/P", "Hello", 200, false)]
		[DataRow("/X", "Hello", 403, false)]
		public async Task Test_010_MethodMatch(string Resource, object Data,
			int ExpectedStatusCode, bool Encrypted)
		{
			await this.Post(Resource, Data, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", "Hello", 405, false)]
		[DataRow("/A/C", "Hello", 405, false)]
		[DataRow("/B", "Hello", 405, false)]
		[DataRow("/B/C", "Hello", 405, false)]
		[DataRow("/P", "Hello", 200, false)]
		[DataRow("/P", true, 403, false)]
		[DataRow("/X", "Hello", 404, false)]
		public async Task Test_011_ContentTypeMatch(string Resource, object Data,
			int ExpectedStatusCode, bool Encrypted)
		{
			await this.Post(Resource, Data, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", "Hello", 405, false)]
		[DataRow("/A/C", "Hello", 405, false)]
		[DataRow("/B", "Hello", 405, false)]
		[DataRow("/B/C", "Hello", 405, false)]
		[DataRow("/P", "Hello", 200, false)]
		[DataRow("/P", "Bye", 403, false)]
		[DataRow("/X", "Hello", 404, false)]
		public async Task Test_012_ContentMatch(string Resource, object Data,
			int ExpectedStatusCode, bool Encrypted)
		{
			await this.Post(Resource, Data, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_013_EndpointMatch1(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_014_EndpointMatch2(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, true)]
		[DataRow("/A/C", 200, true)]
		[DataRow("/B", 200, true)]
		[DataRow("/B/C", 200, true)]
		[DataRow("/P", 405, true)]
		[DataRow("/X", 404, true)]
		public async Task Test_015_CertificateSubjectMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, true)]
		[DataRow("/A/C", 200, true)]
		[DataRow("/B", 200, true)]
		[DataRow("/B/C", 200, true)]
		[DataRow("/P", 405, true)]
		[DataRow("/X", 404, true)]
		public async Task Test_016_CertificateIssuerMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, true)]
		[DataRow("/A/C", 200, true)]
		[DataRow("/B", 200, true)]
		[DataRow("/B/C", 200, true)]
		[DataRow("/P", 405, true)]
		[DataRow("/X", 404, true)]
		public async Task Test_017_CertificateSerialNumberMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_018_HeaderMatch1(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_019_HeaderMatch2(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		[DataRow("/A?x=1", 403, false)]
		[DataRow("/A/C?x=1", 403, false)]
		[DataRow("/B?x=1", 403, false)]
		[DataRow("/B/C?x=1", 403, false)]
		[DataRow("/P?x=1", 403, false)]
		[DataRow("/X?x=1", 403, false)]
		[DataRow("/A?x=2", 200, false)]
		[DataRow("/A/C?x=2", 200, false)]
		[DataRow("/B?x=2", 200, false)]
		[DataRow("/B/C?x=2", 200, false)]
		[DataRow("/P?x=2", 405, false)]
		[DataRow("/X?x=2", 404, false)]
		public async Task Test_020_QueryMatch(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false, false)]
		[DataRow("/A/C", 200, false, false)]
		[DataRow("/B", 200, false, false)]
		[DataRow("/B/C", 200, false, false)]
		[DataRow("/P", 405, false, false)]
		[DataRow("/X", 404, false, false)]
		[DataRow("/A", 403, false, true)]
		[DataRow("/A/C", 403, false, true)]
		[DataRow("/B", 403, false, true)]
		[DataRow("/B/C", 403, false, true)]
		[DataRow("/P", 403, false, true)]
		[DataRow("/X", 403, false, true)]
		public async Task Test_021_IsBlocked(string Resource, int ExpectedStatusCode,
			bool Encrypted, bool Blocked)
		{
			RemoteEndpoint EP = await auditor.GetAnnotatedStateObject("[::1]", true);
			EP.Blocked = Blocked;

			try
			{
				await this.Get(Resource, ExpectedStatusCode, Encrypted);
			}
			finally
			{
				await ResetEndpoint();
			}
		}

		[TestMethod]
		[DataRow("/A", 200, false, false)]
		[DataRow("/A/C", 200, false, false)]
		[DataRow("/B", 200, false, false)]
		[DataRow("/B/C", 200, false, false)]
		[DataRow("/P", 405, false, false)]
		[DataRow("/X", 404, false, false)]
		[DataRow("/A", 403, false, true)]
		[DataRow("/A/C", 403, false, true)]
		[DataRow("/B", 403, false, true)]
		[DataRow("/B/C", 403, false, true)]
		[DataRow("/P", 403, false, true)]
		[DataRow("/X", 403, false, true)]
		public async Task Test_022_IsTemporarilyBlocked(string Resource, int ExpectedStatusCode,
			bool Encrypted, bool Blocked)
		{
			RemoteEndpoint EP = await auditor.GetAnnotatedStateObject("[::1]", true);

			if (Blocked)
			{
				EP.State[0] = 5;
				EP.Timestamps[0] = DateTime.Now.AddMinutes(1);
			}

			try
			{
				await this.Get(Resource, ExpectedStatusCode, Encrypted);
			}
			finally
			{
				await ResetEndpoint();
			}
		}

		[TestMethod]
		[DataRow("/A", 200, false, false)]
		[DataRow("/A/C", 200, false, false)]
		[DataRow("/B", 200, false, false)]
		[DataRow("/B/C", 200, false, false)]
		[DataRow("/P", 405, false, false)]
		[DataRow("/X", 404, false, false)]
		[DataRow("/A", 403, false, true)]
		[DataRow("/A/C", 403, false, true)]
		[DataRow("/B", 403, false, true)]
		[DataRow("/B/C", 403, false, true)]
		[DataRow("/P", 403, false, true)]
		[DataRow("/X", 403, false, true)]
		public async Task Test_023_IsPermanentlyBlocked(string Resource, int ExpectedStatusCode,
			bool Encrypted, bool Blocked)
		{
			RemoteEndpoint EP = await auditor.GetAnnotatedStateObject("[::1]", true);
			EP.Blocked = Blocked;

			try
			{
				await this.Get(Resource, ExpectedStatusCode, Encrypted);
			}
			finally
			{
				await ResetEndpoint();
			}
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		[DataRow("/A", 200, true)]
		[DataRow("/A/C", 200, true)]
		[DataRow("/B", 200, true)]
		[DataRow("/B/C", 200, true)]
		[DataRow("/P", 405, true)]
		[DataRow("/X", 404, true)]
		public async Task Test_024_IsUnencrypted(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		[DataRow("/A", 200, true)]
		[DataRow("/A/C", 200, true)]
		[DataRow("/B", 200, true)]
		[DataRow("/B/C", 200, true)]
		[DataRow("/P", 405, true)]
		[DataRow("/X", 404, true)]
		public async Task Test_025_IsEncrypted1(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		[DataRow("/A", 403, true)]
		[DataRow("/A/C", 403, true)]
		[DataRow("/B", 403, true)]
		[DataRow("/B/C", 403, true)]
		[DataRow("/P", 403, true)]
		[DataRow("/X", 403, true)]
		public async Task Test_026_IsEncrypted2(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/Test_027_IsContent.xml", 200, false)]
		[DataRow("/Text/Test_027_IsContent.txt", 200, false)]
		[DataRow("/Text/Test_027_IsContent.png", 404, false)]
		[DataRow("/Test_027_IsContent.manifest", 403, false)]
		public async Task Test_027_IsContent(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false, 1)]
		[DataRow("/A", 200, false, 2)]
		[DataRow("/A", 200, false, 3)]
		[DataRow("/A", 429, false, 4)]
		public async Task Test_028_RequestsExceeded1(string Resource, int ExpectedStatusCode,
			bool Encrypted, int NrRequests)
		{
			while (NrRequests-- > 0)
				await this.Get(Resource, NrRequests == 0 ? ExpectedStatusCode : 200, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false, 1, 1, 1)]
		[DataRow("/A", 200, false, 2, 1, 2)]
		[DataRow("/A", 200, false, 3, 1, 3)]
		[DataRow("/A", 429, false, 4, 1, 4)]
		public async Task Test_029_RequestsExceeded2(string Resource, int ExpectedStatusCode,
			bool Encrypted, int NrRequests1, int SecondsDelay, int NrRequests2)
		{
			while (NrRequests1-- > 0)
				await this.Get(Resource, NrRequests1 == 0 ? ExpectedStatusCode : 200, Encrypted);

			await Task.Delay(SecondsDelay * 1000);

			while (NrRequests2-- > 0)
				await this.Get(Resource, NrRequests2 == 0 ? ExpectedStatusCode : 200, Encrypted);
		}

		[TestMethod]
		[DataRow("/P", "Hello", 200, false, 1)]
		[DataRow("/P", "Hello", 200, false, 2)]
		[DataRow("/P", "Hello", 200, false, 3)]
		[DataRow("/P", "Hello", 200, false, 4)]
		[DataRow("/P", "Hello", 429, false, 5)]
		public async Task Test_030_BytesExceeded1(string Resource, object Data,
			int ExpectedStatusCode, bool Encrypted, int NrRequests)
		{
			while (NrRequests-- > 0)
				await this.Post(Resource, Data, NrRequests == 0 ? ExpectedStatusCode : 200, Encrypted);
		}

		[TestMethod]
		[DataRow("/P", "Hello", 200, false, 1, 1, 1)]
		[DataRow("/P", "Hello", 200, false, 2, 1, 2)]
		[DataRow("/P", "Hello", 200, false, 3, 1, 3)]
		[DataRow("/P", "Hello", 200, false, 4, 1, 4)]
		[DataRow("/P", "Hello", 429, false, 5, 1, 5)]
		public async Task Test_031_BytesExceeded2(string Resource, object Data,
			int ExpectedStatusCode, bool Encrypted, int NrRequests1, int SecondsDelay,
			int NrRequests2)
		{
			while (NrRequests1-- > 0)
				await this.Post(Resource, Data, NrRequests1 == 0 ? ExpectedStatusCode : 200, Encrypted);

			await Task.Delay(SecondsDelay * 1000);

			while (NrRequests2-- > 0)
				await this.Post(Resource, Data, NrRequests2 == 0 ? ExpectedStatusCode : 200, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false, 1)]
		[DataRow("/A", 200, false, 2)]
		[DataRow("/A", 200, false, 3)]
		[DataRow("/A", 429, false, 4)]
		public async Task Test_032_ConnectionsExceeded1(string Resource, int ExpectedStatusCode,
			bool Encrypted, int NrConnections)
		{
			while (NrConnections-- > 0)
				await this.Get(Resource, NrConnections == 0 ? ExpectedStatusCode : 200, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false, 1, 1, 1)]
		[DataRow("/A", 200, false, 2, 1, 2)]
		[DataRow("/A", 200, false, 3, 1, 3)]
		[DataRow("/A", 429, false, 4, 1, 4)]
		public async Task Test_033_ConnectionsExceeded2(string Resource, int ExpectedStatusCode,
			bool Encrypted, int NrConnections1, int SecondsDelay, int NrConnections2)
		{
			while (NrConnections1-- > 0)
				await this.Get(Resource, NrConnections1 == 0 ? ExpectedStatusCode : 200, Encrypted);

			await Task.Delay(SecondsDelay * 1000);

			while (NrConnections2-- > 0)
				await this.Get(Resource, NrConnections2 == 0 ? ExpectedStatusCode : 200, Encrypted);
		}

		[TestMethod]
		[DataRow("/P", "Hello", 200, false)]
		[DataRow("/P", "Hello World", 200, false)]
		[DataRow("/P", "Hello World.", 200, false)]
		[DataRow("/P", "Kilroy was here.", 200, false)]
		[DataRow("/P", "Kilroy was here.....", 200, false)]
		[DataRow("/P", "Kilroy was here......", 429, false)]
		public async Task Test_034_ContentSizeExceeded(string Resource, object Data,
			int ExpectedStatusCode, bool Encrypted)
		{
			await this.Post(Resource, Data, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false, "CL", "Chile", "Valparaiso", "Viña del Mar")]
		[DataRow("/A", 403, false, "SE", "Sweden", "Stockholm", "Värmdö")]
		[DataRow("/A", 200, false, "AB", "Abcdef", "ABC", "City")]
		[DataRow("/A", 200, false, "AB", "Abcdef", "ABC", "Town")]
		[DataRow("/A", 200, false, "AB", "Abcdef", "ABD", "City")]
		[DataRow("/A", 200, false, "CD", "Cdefgh", "ABC", "City")]
		public async Task Test_035_FromIpLocation(string Resource, int ExpectedStatusCode,
			bool Encrypted, string CountryCode, string Country, string Region, string City)
		{
			IpLocalizationService.SetLocation(CountryCode, Country, Region, City, 0, 0);
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_036_FromIp1(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/P", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_037_FromIp2(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_038_FromIp3(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Type=Informational&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A/C?Type=Notice&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/B?Type=Warning&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/B/C?Type=Error&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/P?Type=Critical&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 405, false)]
		[DataRow("/X?Type=Alert&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 404, false)]
		[DataRow("/Y?Type=Emergency&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 404, false)]
		[DataRow("/Z?Type=Debug&Protocol=Minor&EventId=UnitTest&Facility=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 404, false)]
		public async Task Test_039_LogEvent(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_040_LedgerEntry(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=Informational&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A/C?Vector=Notice&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/B?Vector=Warning&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/B/C?Vector=Error&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/P?Vector=Critical&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 405, false)]
		[DataRow("/X?Vector=Alert&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 404, false)]
		[DataRow("/Y?Vector=Emergency&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 404, false)]
		[DataRow("/Z?Vector=Debug&Protocol=Minor&Classification=UnitTest&Code=VS&Message=Hello&N1=A&V1=B&N2=C&V2=D", 404, false)]
		public async Task Test_041_AddOpenIntelligence(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_042_HasOpenIntelligence1(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_043_HasOpenIntelligence2(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_044_HasOpenIntelligence3(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_045_HasOpenIntelligence4(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_046_HasOpenIntelligence5(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_047_HasOpenIntelligence6(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_048_HasOpenIntelligence7(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_049_HasOpenIntelligence8(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?Vector=V&Protocol=P&Classification=C&Code=123&Message=Hello&N1=A&V1=B&N2=C&V2=D", 200, false)]
		[DataRow("/A?Vector=W&Protocol=Q&Classification=D&Code=234&Message=Bye&N1=A&V1=B2&N2=C&V2=D2", 403, false)]
		public async Task Test_050_HasOpenIntelligence9(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?S=0", 200, false)]
		[DataRow("/A/C?S=0.5", 200, false)]
		[DataRow("/B?S=1", 200, false)]
		[DataRow("/B/C?S=1.5", 200, false)]
		[DataRow("/P?S=2", 405, false)]
		[DataRow("/X?S=2.5", 404, false)]
		public async Task Test_051_Delay(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_052_Call(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A?N=5", 403, false)]
		[DataRow("/A/C?N=10", 403, false)]
		[DataRow("/B?N=15", 403, false)]
		[DataRow("/B/C?N=20", 200, false)]
		[DataRow("/P?N=25", 405, false)]
		[DataRow("/X?N=30", 404, false)]
		public async Task Test_053_If(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C?B=1", 403, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C?B=1", 403, false)]
		[DataRow("/P", 405, false)]
		[DataRow("/X?B=1", 403, false)]
		public async Task Test_054_BlockEndpoint(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			try
			{
				await this.Get(Resource, ExpectedStatusCode, Encrypted);
			}
			finally
			{
				await ResetEndpoint();
			}
		}

		[TestMethod]
		[DataRow("/B/Alpha", 200, false)]
		[DataRow("/B/Beta", 403, false)]
		[DataRow("/B/Gamma", 403, false)]
		[DataRow("/B/Charlie", 200, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_055_ContainsRegex(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_056_StartsWithRegex(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_057_EndsWithRegex(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_058_ExactRegex(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/B/Alpha", 200, false)]
		[DataRow("/B/Beta", 200, false)]
		[DataRow("/B/Gamma", 200, false)]
		[DataRow("/B/Charlie", 200, false)]
		[DataRow("/b/alpha", 200, false)]
		[DataRow("/b/beta", 200, false)]
		[DataRow("/b/gamma", 200, false)]
		[DataRow("/b/charlie", 200, false)]
		public async Task Test_059_ContainsRegexIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 200, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 403, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_060_StartsWithRegexIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 200, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 200, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_061_EndsWithRegexIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 200, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 200, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_062_ExactRegexIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/B/Alpha", 200, false)]
		[DataRow("/B/Beta", 403, false)]
		[DataRow("/B/Gamma", 403, false)]
		[DataRow("/B/Charlie", 403, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_063_ContainsConstant(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 403, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_064_StartsWithConstant(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_065_EndsWithConstant(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 403, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 403, false)]
		public async Task Test_066_ExactConstant(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/B/Alpha", 403, false)]
		[DataRow("/B/Beta", 403, false)]
		[DataRow("/B/Gamma", 403, false)]
		[DataRow("/B/Charlie", 200, false)]
		[DataRow("/b/alpha", 403, false)]
		[DataRow("/b/beta", 403, false)]
		[DataRow("/b/gamma", 403, false)]
		[DataRow("/b/charlie", 200, false)]
		public async Task Test_067_ContainsConstantIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 403, false)]
		[DataRow("/a", 403, false)]
		[DataRow("/b", 200, false)]
		[DataRow("/b/c", 200, false)]
		[DataRow("/c", 403, false)]
		public async Task Test_068_StartsWithConstantIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 403, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 200, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_069_EndsWithConstantIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/B", 403, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/C", 403, false)]
		[DataRow("/a", 403, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 200, false)]
		[DataRow("/c", 403, false)]
		public async Task Test_070_ExactConstantIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 200, false)]
		[DataRow("/b", 200, false)]
		[DataRow("/b/c", 403, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_071_Script(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 403, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 403, false)]
		[DataRow("/c", 403, false)]
		public async Task Test_072_List(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 200, false)]
		[DataRow("/b", 200, false)]
		[DataRow("/b/c", 403, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_073_ListIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 403, false)]
		[DataRow("/b", 403, false)]
		[DataRow("/b/c", 403, false)]
		[DataRow("/c", 403, false)]
		public async Task Test_074_FileList(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/a", 200, false)]
		[DataRow("/b", 200, false)]
		[DataRow("/b/c", 403, false)]
		[DataRow("/c", 404, false)]
		public async Task Test_075_FileListIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false, "TestList", "/B", "/C")]
		[DataRow("/B", 200, false, "TestList", "/B", "/C")]
		[DataRow("/B/C", 403, false, "TestList", "/B", "/C")]
		[DataRow("/C", 404, false, "TestList", "/B", "/C")]
		[DataRow("/a", 403, false, "TestList", "/B", "/C")]
		[DataRow("/b", 403, false, "TestList", "/B", "/C")]
		[DataRow("/b/c", 403, false, "TestList", "/B", "/C")]
		[DataRow("/c", 403, false, "TestList", "/B", "/C")]
		public async Task Test_076_DatabaseList(string Resource, int ExpectedStatusCode,
			bool Encrypted, string List, string Property1, string Property2)
		{
			await Database.Insert(new WafListProperty()
			{
				List = List,
				Property = Property1
			});

			await Database.Insert(new WafListProperty()
			{
				List = List,
				Property = Property2
			});

			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false, "TestList", "/B", "/C")]
		[DataRow("/B", 200, false, "TestList", "/B", "/C")]
		[DataRow("/B/C", 403, false, "TestList", "/B", "/C")]
		[DataRow("/C", 404, false, "TestList", "/B", "/C")]
		[DataRow("/a", 403, false, "TestList", "/B", "/C")]
		[DataRow("/b", 200, false, "TestList", "/B", "/C")]
		[DataRow("/b/c", 403, false, "TestList", "/B", "/C")]
		[DataRow("/c", 404, false, "TestList", "/B", "/C")]
		public async Task Test_077_DatabaseListIgnoreCase(string Resource, int ExpectedStatusCode,
			bool Encrypted, string List, string Property1, string Property2)
		{
			await Database.Insert(new WafListPropertyIgnoreCase()
			{
				List = List,
				Property = Property1
			});

			await Database.Insert(new WafListPropertyIgnoreCase()
			{
				List = List,
				Property = Property2
			});

			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false, 1)]
		[DataRow("/A", 200, false, 2)]
		[DataRow("/A", 200, false, 3)]
		[DataRow("/A", 429, false, 4)]
		public async Task Test_078_AuditFailure(string Resource, int ExpectedStatusCode,
			bool Encrypted, int NrConnections)
		{
			await ResetEndpoint();

			try
			{
				while (NrConnections-- > 0)
					await this.Get(Resource, NrConnections == 0 ? ExpectedStatusCode : 200, Encrypted);
			}
			finally
			{
				await ResetEndpoint();
			}
		}

		[TestMethod]
		[DataRow("/A", 200, false, 1)]
		[DataRow("/A", 200, false, 2)]
		[DataRow("/A", 200, false, 3)]
		[DataRow("/A", 200, false, 4)]
		[DataRow("/A", 200, false, 5)]
		public async Task Test_079_AuditSuccess(string Resource, int ExpectedStatusCode,
			bool Encrypted, int NrConnections)
		{
			await ResetEndpoint();

			try
			{
				while (NrConnections-- > 0)
					await this.Get(Resource, NrConnections == 0 ? ExpectedStatusCode : 200, Encrypted);
			}
			finally
			{
				await ResetEndpoint();
			}
		}

		[TestMethod]
		[DataRow("/A", 200, false, "TestCounter", 1)]
		[DataRow("/A/C", 200, false, "TestCounter", 1)]
		[DataRow("/B", 200, false, "TestCounter", 2)]
		[DataRow("/B/C", 200, false, "TestCounter", 2)]
		[DataRow("/C", 404, false, "TestCounter", 3)]
		[DataRow("/X", 404, false, "TestCounter", 0)]
		public async Task Test_080_IncrementCounter(string Resource, int ExpectedStatusCode,
			bool Encrypted, string CounterName, long Delta)
		{
			long Counter0 = await RuntimeCounters.GetCount(CounterName);
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
			long Counter1 = await RuntimeCounters.GetCount(CounterName);

			Assert.AreEqual(Delta, Counter1 - Counter0);
		}

		[TestMethod]
		[DataRow("/A", 200, false, "TestCounter", -1)]
		[DataRow("/A/C", 200, false, "TestCounter", -1)]
		[DataRow("/B", 200, false, "TestCounter", -2)]
		[DataRow("/B/C", 200, false, "TestCounter", -2)]
		[DataRow("/C", 404, false, "TestCounter", -3)]
		[DataRow("/X", 404, false, "TestCounter", 0)]
		public async Task Test_081_DecrementCounter(string Resource, int ExpectedStatusCode,
			bool Encrypted, string CounterName, long Delta)
		{
			long Counter0 = await RuntimeCounters.GetCount(CounterName);
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
			long Counter1 = await RuntimeCounters.GetCount(CounterName);

			Assert.AreEqual(Delta, Counter1 - Counter0);
		}

		[TestMethod]
		[DataRow("/A", 200, false, "TestCounter")]
		[DataRow("/A/C", 200, false, "TestCounter")]
		[DataRow("/B", 200, false, "TestCounter")]
		[DataRow("/B/C", 200, false, "TestCounter")]
		[DataRow("/C", 404, false, "TestCounter")]
		[DataRow("/X", 404, false, "TestCounter")]
		public async Task Test_082_ClearCounter(string Resource, int ExpectedStatusCode,
			bool Encrypted, string CounterName)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
			long Counter = await RuntimeCounters.GetCount(CounterName);

			Assert.AreEqual(0, Counter);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B", 200, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_083_TestCounter1(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/B/Charlie", 403, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_084_TestCounter2(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 403, false)]
		[DataRow("/A/C", 200, false)]
		[DataRow("/B/C", 200, false)]
		[DataRow("/B/Charlie", 403, false)]
		[DataRow("/C", 403, false)]
		[DataRow("/X", 403, false)]
		public async Task Test_085_TestCounter3(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 200, false)]
		[DataRow("/A/C", 403, false)]
		[DataRow("/B/C", 403, false)]
		[DataRow("/B/Charlie", 200, false)]
		[DataRow("/C", 404, false)]
		[DataRow("/X", 404, false)]
		public async Task Test_086_TestCounter4(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 307, false)]
		[DataRow("/A/C", 307, false)]
		[DataRow("/B", 307, false)]
		[DataRow("/B/C", 307, false)]
		[DataRow("/P", 307, false)]
		[DataRow("/X", 307, false)]
		public async Task Test_087_TemporaryRedirection(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 308, false)]
		[DataRow("/A/C", 308, false)]
		[DataRow("/B", 308, false)]
		[DataRow("/B/C", 308, false)]
		[DataRow("/P", 308, false)]
		[DataRow("/X", 308, false)]
		public async Task Test_088_PermanentRedirection(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		[TestMethod]
		[DataRow("/A", 303, false)]
		[DataRow("/A/C", 303, false)]
		[DataRow("/B", 303, false)]
		[DataRow("/B/C", 303, false)]
		[DataRow("/P", 303, false)]
		[DataRow("/X", 303, false)]
		public async Task Test_089_SeeOther(string Resource, int ExpectedStatusCode,
			bool Encrypted)
		{
			await this.Get(Resource, ExpectedStatusCode, Encrypted);
		}

		/// <summary>
		/// The server does not store content that is too large. The firewall sees its size anyway.
		/// </summary>
		[TestMethod]
		[DataRow("/P", 1000, 200, false)]
		[DataRow("/P", 1500, 413, false)]
		[DataRow("/P", 2500, 429, false)]
		public async Task Test_090_ContentSizeExceeded2(string Resource, int Size,
			int ExpectedStatusCode, bool Encrypted)
		{
			this.server.MaxAnonymousContentSize = 1200;
			await this.Post(Resource, new string('a', Size), ExpectedStatusCode, Encrypted);
		}

		/// <summary>
		/// The bytes are counted, whether the server stores them or not.
		/// </summary>
		[TestMethod]
		[DataRow("/P", 1000, 200, 429, false)]
		[DataRow("/P", 1500, 413, 429, false)]
		public async Task Test_091_BytesExceeded3(string Resource, int Size,
			int ExpectedStatusCode1, int ExpectedStatusCode2, bool Encrypted)
		{
			this.server.MaxAnonymousContentSize = 1200;

			for (int NrBytes = Size; NrBytes <= 4000; NrBytes += Size)
				await this.Post(Resource, new string('a', Size), ExpectedStatusCode1, Encrypted);

			await this.Post(Resource, new string('a', Size), ExpectedStatusCode2, Encrypted);
		}

	}
}
