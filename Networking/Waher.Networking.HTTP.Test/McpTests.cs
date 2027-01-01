using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Markdown;
using Waher.Content.Markdown.Model;
using Waher.Events;
using Waher.Events.Console;
using Waher.Mcp.Events;
using Waher.Mcp.Files;
using Waher.Mcp.Publish;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.Mcp.Model.Server;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.HTTP.OAuth.Interfaces;
using Waher.Networking.Sniffers;
using Waher.Persistence;
using Waher.Runtime.Inventory;
using Waher.Security;
using Waher.Security.JWT;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// End-to-end unit tests for the HTTP MCP server implementation.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class McpTests : IDynamicUserSource, IThingRegistryUserSource, IDisposable
	{
		private const string BaseUrl = "http://localhost:8081";
		private const string EventLogResource = "/MCP/Events";
		private const string FilesResource = "/MCP/Files";
		private const string PublishResource = "/MCP/Publish";
		private const string InputResource = "/MCP/Input";
		private const string JoinedResource = "/MCP";
		private const string ProtocolVersion = "2025-11-25";
		private const string TestUserName = "User";
		private const string TestPassword = "Password";
		private const string PromptUserName = "PromptUser";
		private const string PromptPassword = "PromptPassword";
		private const string PublishUserName = "PublishUser";
		private const string PublishPassword = "PublishPassword";
		private const string LimitedPublishUserName = "LimitedPublishUser";
		private const string AccountDomain = "@example.org";
		private const string AccountPassword = "AccountPassword";

		private const string PageHeaders = "Title: Test\r\nUserVariable: User\r\nPrivilege: Test\r\n";
		private const string LoginScript = "AuthenticateSession(Request,\"User\");Authorize(User,\"Test\");";

		private const string EventToolsScope = "MCP:EventLog:Tools";
		private const string EventPromptsScope = "MCP:EventLog:Prompts";
		private const string FilesToolsScope = "MCP:Files:Tools";
		private const string FilesResourcesScope = "MCP:Files:Resources";
		private const string PublishToolsScope = "MCP:Publish:Tools";
		private const string PublishResourcesScope = "MCP:Publish:Resources";
		private const string AllScopes = EventToolsScope + " " + EventPromptsScope + " " +
			FilesToolsScope + " " + FilesResourcesScope;

		private Dictionary<string, User> users;
		private HttpServer server;
		private ConsoleEventSink sink = null;
		private XmlFileSniffer xmlSniffer = null;
		private XmlFileSnifferSet xmlSnifferSet = null;
		private JwtFactory jwtFactory = null;
		private OAuth2Environment environment = null;
		private TestEventLogMcpServer eventLogServer = null;
		private FileStorageMcpServer fileStorageServer = null;
		private PublishMcpServer publishServer = null;
		private string fileStorageRoot = null;
		private string accessToken = null;

		[ClassInitialize]
		public static void ClassInitialize(TestContext TestContext)
		{
			if (Directory.Exists("Sniffers"))
			{
				foreach (string FileName in Directory.GetFiles("Sniffers", "*.xml", SearchOption.AllDirectories))
					File.Delete(FileName);
			}
		}

		/// <summary>
		/// Test context.
		/// </summary>
		public TestContext TestContext { get; set; }

		[TestInitialize]
		public async Task TestInitialize()
		{
			string SnifferFileName = this.TestContext.TestName;
			if (string.IsNullOrEmpty(SnifferFileName))
				SnifferFileName = "Sniffer";

			SnifferFileName += ".xml";

			this.sink = new ConsoleEventSink();
			Log.Register(this.sink);

			this.xmlSniffer = new XmlFileSniffer("Sniffers\\HTTP\\" + SnifferFileName,
				@"..\..\..\..\..\Waher.IoTGateway.Resources\Transforms\SnifferXmlToHtml.xslt",
				7, BinaryPresentationMethod.ByteCount);

			this.xmlSnifferSet = new XmlFileSnifferSet("Sniffers\\MCP", SnifferFileName,
				TimeSpan.FromHours(1),
				@"..\..\..\..\..\Waher.IoTGateway.Resources\Transforms\SnifferXmlToHtml.xslt",
				7, BinaryPresentationMethod.ByteCount);

			this.jwtFactory = JwtFactory.CreateHmacSha256(BaseUrl);
			JwtFactory.ValidateAudience += (sender, e) =>
			{
				foreach (string Audience in e.Audience)
				{
					if (this.users.ContainsKey(Audience))
					{
						e.Acceptable = true;
						break;
					}
				}
			};

			this.server = new HttpServer(8081, this.xmlSniffer);

			await Database.Clear("OAuthRedirectUris");
			await Database.Clear("OAuthClients");

			this.environment = new();
			this.environment.Register(this.jwtFactory);
			this.environment.Register(this);

			Types.SetModuleParameter("JWT", this.jwtFactory);
			Types.SetModuleParameter("Users", this);
			Types.SetModuleParameter("Domain", "localhost");
			Types.SetModuleParameter("Realm", "TestServer");
			Types.SetModuleParameter("HTTP", this.server);
			Types.SetModuleParameter("OAUTH2", this.environment);

			this.server.Register(new ProtectedResourceMetaData(this.environment));
			this.server.Register(new OAuthTokenResource(this.environment));
			this.server.Register(new OAuthIntrospectionResource(this.environment));
			this.server.Register(new OAuthRegistrationResource(this.environment));
			this.server.Register(new OAuthManagementResource(this.environment));
			this.server.Register(new OAuthDeviceAuthorizationResource(this.environment));
			this.server.Register(new OAuthAuthorizeResource(this.environment));
			this.server.Register(new AuthorizationServerMetaData(this.environment));
			this.fileStorageRoot = Path.Combine(Path.GetTempPath(),
				"Waher.Mcp.Tests." + Guid.NewGuid().ToString("N"));
			string UserFolder = Path.Combine(this.fileStorageRoot, TestUserName);
			Directory.CreateDirectory(UserFolder);

			for (int i = 0; i < 25; i++)
			{
				File.WriteAllText(Path.Combine(UserFolder,
					"Resource" + i.ToString("D2") + ".txt"),
					"Resource content " + i.ToString("D2") + ".", Encoding.UTF8);
			}

			File.WriteAllText(Path.Combine(UserFolder, "editable.txt"),
				"Original contents.", Encoding.UTF8);
			File.WriteAllBytes(Path.Combine(UserFolder, "Binary.bin"),
				[0, 1, 2, 3, 254, 255]);

			this.eventLogServer = new TestEventLogMcpServer(EventLogResource, this.xmlSnifferSet);
			this.fileStorageServer = new FileStorageMcpServer(FilesResource,
				this.fileStorageRoot, this.xmlSnifferSet);

			this.server.Register(this.eventLogServer);
			this.server.Register(this.fileStorageServer);

			string Prefix = OAuthResource.OAuthScopePrivilegePrefix;
			this.users = new Dictionary<string, User>()
			{
				{ TestUserName, new User(TestUserName, TestPassword,
					[
						Prefix + EventToolsScope.Replace(':', '.'),
						Prefix + EventPromptsScope.Replace(':', '.'),
						Prefix + FilesToolsScope.Replace(':', '.'),
						Prefix + FilesResourcesScope.Replace(':', '.'),

						Prefix + "MCP.EventLog.Tools.Log.Debug",
						Prefix + "MCP.EventLog.Tools.Log.Information",
						Prefix + "MCP.EventLog.Tools.Log.Notice",
						Prefix + "MCP.EventLog.Tools.Log.Warning",
						Prefix + "MCP.EventLog.Tools.Log.Error",
						Prefix + "MCP.EventLog.Tools.Log.Critical",
						Prefix + "MCP.EventLog.Tools.Log.Alert",
						Prefix + "MCP.EventLog.Tools.Log.Emergency",
						Prefix + "MCP.EventLog.Tools.Search",
						Prefix + "MCP.EventLog.Prompts.FindSensitiveInfo",

						Prefix + "MCP.Files.Resources.List",
						Prefix + "MCP.Files.Resources.Read",
						Prefix + "MCP.Files.Tools.Create",
						Prefix + "MCP.Files.Tools.Append",
						Prefix + "MCP.Files.Tools.Update",
						Prefix + "MCP.Files.Tools.Delete",
						Prefix + "MCP.Files.Tools.Search",
						Prefix + "MCP.Files.Tools.Edit"
					]) },
				{ PromptUserName, new User(PromptUserName, PromptPassword,
					[
						Prefix + EventPromptsScope.Replace(':', '.'),
						Prefix + "MCP.EventLog.Prompts.FindSensitiveInfo"
					]) },
				{ PublishUserName, new UserWithAllPrivileges(PublishUserName, PublishPassword) },
				{ LimitedPublishUserName, new UserWithLimitedScript(LimitedPublishUserName, PublishPassword) }
			};

			this.accessToken = await Login(AllScopes);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.server is not null)
			{
				await this.server.DisposeAsync();
				this.server = null;
			}

			if (this.fileStorageServer is not null)
			{
				this.fileStorageServer.Dispose();
				this.fileStorageServer = null;
			}

			if (this.publishServer is not null)
			{
				this.publishServer.Dispose();
				this.publishServer = null;
			}

			this.eventLogServer = null;

			if (this.xmlSniffer is not null)
			{
				await this.xmlSniffer.DisposeAsync();
				this.xmlSniffer = null;
			}

			if (this.sink is not null)
			{
				Log.Unregister(this.sink);
				await this.sink.DisposeAsync();
				this.sink = null;
			}

			if (this.jwtFactory is not null)
			{
				this.jwtFactory.Dispose();
				this.jwtFactory = null;
			}

			if (this.environment is not null)
			{
				this.environment.Dispose();
				this.environment = null;
			}

			if (!string.IsNullOrEmpty(this.fileStorageRoot) &&
				Directory.Exists(this.fileStorageRoot))
			{
				Directory.Delete(this.fileStorageRoot, true);
			}
		}

		public bool Disposed => true;   // Will make it possible to re-register Users module parameter.
		public void Dispose() { }		// Do nothing by default.

		public Task<IUser> TryGetUser(string UserName)
		{
			if (this.users.TryGetValue(UserName, out User User))
				return Task.FromResult<IUser>(User);
			else
				return Task.FromResult<IUser>(null);
		}

		public Task<IRegistration> RegisterUser(IRegistrationRequest RegistrationRequest)
		{
			string UserName;
			string Password;

			do
			{
				UserName = Guid.NewGuid().ToString();
			}
			while (this.users.ContainsKey(UserName));

			Password = Guid.NewGuid().ToString();

			User User = new(UserName, Password, []);
			this.users[User.UserName] = User;

			return Task.FromResult<IRegistration>(
				new Registration(UserName, Password, RegistrationRequest));
		}

		public async Task<IRegistration> UpdateUser(string UserName,
			IRegistrationRequest RegistrationRequest)
		{
			IUser User = await this.TryGetUser(UserName);
			if (User is null)
				return null;

			if (!string.IsNullOrEmpty(RegistrationRequest.ClientSecret))
			{
				if (User is not User TypedUser)
					return null;

				this.users[User.UserName] = new User(TypedUser.UserName,
					RegistrationRequest.ClientSecret, TypedUser.Owner,
					TypedUser.Privileges);
			}

			return new Registration(UserName,
				RegistrationRequest.ClientSecret ?? string.Empty, RegistrationRequest);
		}

		public Task<bool> DeleteUser(string UserName, string RemoteEndPoint)
		{
			return Task.FromResult(this.users.Remove(UserName));
		}

		public Task<IUser> TryGetOwner(IUser Device)
		{
			string OwnerId = (Device as User)?.Owner;
			if (string.IsNullOrEmpty(OwnerId))
				return Task.FromResult<IUser>(null);

			return this.TryGetUser(OwnerId);
		}

		private class Registration(string UserName, string Password,
			IRegistrationRequest Request) : IRegistration
		{
			public string ClientId { get; } = UserName;
			public string ClientSecret { get; } = Password;
			public DateTime? ClientSecretExpiresAt => null;
			public IRegistrationRequest Request { get; } = Request;
		}

		[TestMethod]
		public async Task Test_001_Initialize_EventLog_Server()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = Connection.InitializeResult;

			Assert.AreEqual(ProtocolVersion, Required<string>(Result, "protocolVersion"));
			Dictionary<string, object> Capabilities = RequiredDictionary(Result, "capabilities");
			Assert.IsTrue(Capabilities.ContainsKey("tools"));
			Assert.IsTrue(Capabilities.ContainsKey("prompts"));
			Assert.IsFalse(Capabilities.ContainsKey("resources"));
			Assert.IsTrue(Required<bool>(RequiredDictionary(Capabilities, "tools"), "listChanged"));
			Assert.IsTrue(Required<bool>(RequiredDictionary(Capabilities, "prompts"), "listChanged"));

			Dictionary<string, object> ServerInfo = RequiredDictionary(Result, "serverInfo");
			Assert.AreEqual("EventLog", Required<string>(ServerInfo, "name"));
			Assert.AreEqual("Event Log", Required<string>(ServerInfo, "title"));
			Assert.AreEqual(BaseUrl + EventLogResource,
				Required<string>(ServerInfo, "websiteUrl"));
			Assert.IsFalse(string.IsNullOrEmpty(Required<string>(Result, "instructions")));
		}

		[TestMethod]
		public async Task Test_002_Initialize_File_Server()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			Dictionary<string, object> Result = Connection.InitializeResult;

			Assert.AreEqual(ProtocolVersion, Required<string>(Result, "protocolVersion"));
			Dictionary<string, object> Capabilities = RequiredDictionary(Result, "capabilities");
			Assert.IsTrue(Capabilities.ContainsKey("tools"));
			Assert.IsTrue(Capabilities.ContainsKey("resources"));
			Assert.IsFalse(Capabilities.ContainsKey("prompts"));

			Dictionary<string, object> Resources = RequiredDictionary(Capabilities, "resources");
			Assert.IsTrue(Required<bool>(Resources, "subscribe"));
			Assert.IsTrue(Required<bool>(Resources, "listChanged"));

			Dictionary<string, object> ServerInfo = RequiredDictionary(Result, "serverInfo");
			Assert.AreEqual("FileStorage", Required<string>(ServerInfo, "name"));
			Assert.AreEqual("File Storage", Required<string>(ServerInfo, "title"));
			Assert.AreEqual(BaseUrl + FilesResource,
				Required<string>(ServerInfo, "websiteUrl"));
		}

		[TestMethod]
		public async Task Test_003_Mcp_Session_Header_Is_Required()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			JsonRpcHttpResponse Response = await Connection.CallRawAsync("tools/list",
				[], false);

			Assert.AreEqual(HttpStatusCode.BadRequest, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_004_OAuth_Scopes_Filter_Mcp_Capabilities()
		{
			string PromptsOnlyToken = await Login(PromptUserName, PromptPassword,
				EventPromptsScope);
			await using McpConnection Connection = await Connect(EventLogResource,
				PromptsOnlyToken, CreateElicitationCapabilities(true, true));

			Dictionary<string, object> ToolResult = await Connection.CallAsync("tools/list",
				[]);
			Assert.IsEmpty(RequiredArray(ToolResult, "tools"));

			Dictionary<string, object> PromptResult = await Connection.CallAsync("prompts/list",
				[]);
			Assert.HasCount(20, RequiredArray(PromptResult, "prompts"));
		}

		[TestMethod]
		public async Task Test_005_Tools_List_Contains_Schemas_And_Annotations()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = await Connection.CallAsync("tools/list",
				[]);

			object[] Tools = RequiredArray(Result, "tools");
			Assert.HasCount(20, Tools);
			Assert.AreEqual("20", Required<string>(Result, "nextCursor"));

			Dictionary<string, object> Tool = FindByName(Tools, "LogInformational");
			Assert.AreEqual("Log Informational Event", Required<string>(Tool, "title"));
			Assert.IsFalse(string.IsNullOrEmpty(Required<string>(Tool, "description")));

			Dictionary<string, object> InputSchema = RequiredDictionary(Tool, "inputSchema");
			Assert.AreEqual("object", Required<string>(InputSchema, "type"));
			Dictionary<string, object> Properties = RequiredDictionary(InputSchema, "properties");
			Dictionary<string, object> Message = RequiredDictionary(Properties, "Message");
			Assert.AreEqual("string", Required<string>(Message, "type"));
			Assert.AreEqual("Event Message", Required<string>(Message, "title"));
			AssertArrayContains(RequiredArray(InputSchema, "required"), "Message");

			Dictionary<string, object> Execution = RequiredDictionary(Tool, "execution");
			Assert.AreEqual("optional", Required<string>(Execution, "taskSupport"));

			Dictionary<string, object> Annotations = RequiredDictionary(Tool, "annotations");
			Assert.IsTrue(Annotations.ContainsKey("readOnlyHint"));
			Assert.IsTrue(Annotations.ContainsKey("destructiveHint"));
			Assert.IsTrue(Annotations.ContainsKey("idempotentHint"));
			Assert.IsTrue(Annotations.ContainsKey("openWorldHint"));
		}

		[TestMethod]
		public async Task Test_006_Tools_Cursors_Return_All_Authorized_Tools()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> First = await Connection.CallAsync("tools/list",
				[]);
			Dictionary<string, object> Second = await Connection.CallAsync("tools/list",
				new Dictionary<string, object>()
				{
					{ "cursor", Required<string>(First, "nextCursor") }
				});

			object[] FirstPage = RequiredArray(First, "tools");
			object[] SecondPage = RequiredArray(Second, "tools");
			Assert.HasCount(20, FirstPage);
			Assert.HasCount(9, SecondPage);
			Assert.IsFalse(Second.ContainsKey("nextCursor"));
			AssertUniqueNames(29, FirstPage, SecondPage);

			Dictionary<string, object> BeyondEnd = await Connection.CallAsync("tools/list",
				new Dictionary<string, object>() { { "cursor", "999" } });
			Assert.IsEmpty(RequiredArray(BeyondEnd, "tools"));
		}

		[TestMethod]
		[DataRow(EventLogResource, "tools/list", "not-a-cursor")]
		[DataRow(EventLogResource, "tools/list", "-1")]
		[DataRow(EventLogResource, "prompts/list", "not-a-cursor")]
		[DataRow(EventLogResource, "prompts/list", "-1")]
		[DataRow(FilesResource, "resources/list", "not-a-cursor")]
		[DataRow(FilesResource, "resources/list", "-1")]
		public async Task Test_007_Invalid_Cursors_Are_Rejected(string Resource,
			string Method, string Cursor)
		{
			await using McpConnection Connection = await this.Connect(Resource);
			JsonRpcHttpResponse Response = await Connection.CallRawAsync(Method,
				new Dictionary<string, object>() { { "cursor", Cursor } });

			Assert.AreEqual(HttpStatusCode.BadRequest, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_008_Execute_EventLog_Tool()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = await Connection.CallAsync("tools/call",
				new Dictionary<string, object>()
				{
					{ "name", "LogInformational" },
					{ "arguments", new Dictionary<string, object>()
						{
							{ "Message", "MCP unit test event." },
							{ "Object", "McpTests" },
							{ "Actor", TestUserName },
							{ "EventId", "McpUnitTest" }
						}
					}
				});

			AssertMcpOperationSucceeded(Result);
			Assert.IsEmpty(RequiredArray(Result, "content"));
		}

		[TestMethod]
		public async Task Test_009_Execute_File_Tool_And_Verify_Side_Effect()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			Dictionary<string, object> Result = await Connection.CallAsync("tools/call",
				new Dictionary<string, object>()
				{
					{ "name", "CreateTextFile" },
					{ "arguments", new Dictionary<string, object>()
						{
							{ "LocalFileName", "created.txt" },
							{ "Content", "Created by MCP." },
							{ "AppendCrLf", false }
						}
					}
				});

			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual(BaseUrl + FilesResource + "/created.txt", GetSingleTextContent(Result));

			string FullFileName = Path.Combine(this.fileStorageRoot, TestUserName, "created.txt");
			Assert.IsTrue(File.Exists(FullFileName));
			Assert.AreEqual("Created by MCP.", File.ReadAllText(FullFileName));
		}

		[TestMethod]
		public async Task Test_010_File_Tools_List_Contains_Edit_File_Schema()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			Dictionary<string, object> Result = await Connection.CallAsync("tools/list",
				[]);

			object[] Tools = RequiredArray(Result, "tools");
			Assert.HasCount(9, Tools);
			Assert.IsFalse(Result.ContainsKey("nextCursor"));

			Dictionary<string, object> Tool = FindByName(Tools, "EditFile");
			Assert.AreEqual("Edit", Required<string>(Tool, "title"));
			Dictionary<string, object> InputSchema = RequiredDictionary(Tool, "inputSchema");
			Dictionary<string, object> Properties = RequiredDictionary(InputSchema, "properties");
			Assert.AreEqual("string", Required<string>(
				RequiredDictionary(Properties, "LocalFileName"), "type"));
			Assert.AreEqual("boolean", Required<string>(
				RequiredDictionary(Properties, "Sensitive"), "type"));
			object[] RequiredArguments = RequiredArray(InputSchema, "required");
			AssertArrayContains(RequiredArguments, "LocalFileName");
			AssertArrayContains(RequiredArguments, "Sensitive");
		}

		[TestMethod]
		public async Task Test_011_Invalid_Tool_Arguments_Return_Mcp_Error_Result()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = await Connection.CallAsync("tools/call",
				new Dictionary<string, object>()
				{
					{ "name", "LogInformational" },
					{ "arguments", new Dictionary<string, object>() }
				});

			Assert.IsTrue(Required<bool>(Result, "isError"));
			string ErrorText = GetSingleTextContent(Result);
			Assert.IsTrue(ErrorText.Contains("Missing", StringComparison.OrdinalIgnoreCase),
				ErrorText);
		}

		[TestMethod]
		public async Task Test_012_Unknown_Tool_Is_Rejected()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			JsonRpcHttpResponse Response = await Connection.CallRawAsync("tools/call",
				new Dictionary<string, object>()
				{
					{ "name", "NoSuchTool" },
					{ "arguments", new Dictionary<string, object>() }
				});

			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_013_Prompts_List_Contains_Arguments()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = await Connection.CallAsync("prompts/list",
				[]);

			object[] Prompts = RequiredArray(Result, "prompts");
			Assert.HasCount(20, Prompts);
			Assert.AreEqual("20", Required<string>(Result, "nextCursor"));

			Dictionary<string, object> Prompt = FindByName(Prompts, "FindSensitiveInformation");
			Assert.AreEqual("Find Sensitive Information", Required<string>(Prompt, "title"));
			Assert.IsFalse(string.IsNullOrEmpty(Required<string>(Prompt, "description")));

			object[] Arguments = RequiredArray(Prompt, "arguments");
			Assert.HasCount(10, Arguments);
			Dictionary<string, object> NrDays = FindByName(Arguments, "NrDays");
			Assert.IsFalse(Required<bool>(NrDays, "required"));
			Assert.AreEqual("Number of Days", Required<string>(NrDays, "title"));
		}

		[TestMethod]
		public async Task Test_014_Prompt_Cursors_Return_All_Authorized_Prompts()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> First = await Connection.CallAsync("prompts/list",
				[]);
			Dictionary<string, object> Second = await Connection.CallAsync("prompts/list",
				new Dictionary<string, object>()
				{
					{ "cursor", Required<string>(First, "nextCursor") }
				});

			object[] FirstPage = RequiredArray(First, "prompts");
			object[] SecondPage = RequiredArray(Second, "prompts");
			Assert.HasCount(20, FirstPage);
			Assert.HasCount(1, SecondPage);
			Assert.IsFalse(Second.ContainsKey("nextCursor"));
			AssertUniqueNames(21, FirstPage, SecondPage);
		}

		[TestMethod]
		public async Task Test_015_Get_Prompt_Returns_Role_And_Content_Blocks()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = await Connection.CallAsync("prompts/get",
				new Dictionary<string, object>()
				{
					{ "name", "FindSensitiveInformation" },
					{ "arguments", new Dictionary<string, object>()
						{
							{ "NrDays", 3 },
							{ "EditEvents", true },
							{ "DeleteEvents", false }
						}
					}
				});

			AssertMcpOperationSucceeded(Result);
			object[] Messages = RequiredArray(Result, "messages");
			Assert.HasCount(2, Messages);

			Dictionary<string, object> UserMessage = AsDictionary(Messages[0], "messages[0]");
			Assert.AreEqual("user", Required<string>(UserMessage, "role"));
			string UserText = GetTextBlock(RequiredDictionary(UserMessage, "content"));
			Assert.Contains("last 3 days", UserText);
			Assert.Contains("sensitive information", UserText);

			Dictionary<string, object> AssistantMessage = AsDictionary(Messages[1], "messages[1]");
			Assert.AreEqual("assistant", Required<string>(AssistantMessage, "role"));
			string AssistantText = GetTextBlock(RequiredDictionary(AssistantMessage, "content"));
			Assert.Contains("Search for Events", AssistantText);
			Assert.Contains("Edit Events", AssistantText);
		}

		[TestMethod]
		public async Task Test_016_Invalid_Prompt_Arguments_Return_Mcp_Error_Result()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			Dictionary<string, object> Result = await Connection.CallAsync("prompts/get",
				new Dictionary<string, object>()
				{
					{ "name", "FindSensitiveInformation" },
					{ "arguments", new Dictionary<string, object>()
						{
							{ "NrDays", "not-an-integer" }
						}
					}
				});

			Assert.IsTrue(Required<bool>(Result, "isError"));
			object[] Messages = RequiredArray(Result, "messages");
			Assert.HasCount(1, Messages);
			string ErrorText = GetTextBlock(RequiredDictionary(
				AsDictionary(Messages[0], "messages[0]"), "content"));
			Assert.IsFalse(string.IsNullOrEmpty(ErrorText));
		}

		[TestMethod]
		public async Task Test_017_Unknown_Prompt_Is_Rejected()
		{
			await using McpConnection Connection = await this.Connect(EventLogResource);
			JsonRpcHttpResponse Response = await Connection.CallRawAsync("prompts/get",
				new Dictionary<string, object>()
				{
					{ "name", "NoSuchPrompt" },
					{ "arguments", new Dictionary<string, object>() }
				});

			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_018_Resources_List_Returns_Resource_Descriptors()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			Dictionary<string, object> Result = await Connection.CallAsync("resources/list",
				[]);

			object[] Resources = RequiredArray(Result, "resources");
			Assert.HasCount(20, Resources);
			Assert.AreEqual("20", Required<string>(Result, "nextCursor"));

			foreach (object Item in Resources)
			{
				Dictionary<string, object> Resource = AsDictionary(Item, "resource");
				Assert.IsFalse(string.IsNullOrEmpty(Required<string>(Resource, "name")));
				Assert.IsTrue(Required<string>(Resource, "uri").StartsWith(
					BaseUrl + FilesResource + "/", StringComparison.Ordinal));
				Assert.IsFalse(string.IsNullOrEmpty(Required<string>(Resource, "mimeType")));
				Assert.IsGreaterThanOrEqualTo(0, Convert.ToInt64(Required<object>(Resource, "size")));
			}
		}

		[TestMethod]
		public async Task Test_019_Resource_Cursors_Return_All_Authorized_Resources()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			Dictionary<string, object> First = await Connection.CallAsync("resources/list",
				[]);
			Dictionary<string, object> Second = await Connection.CallAsync("resources/list",
				new Dictionary<string, object>()
				{
					{ "cursor", Required<string>(First, "nextCursor") }
				});

			object[] FirstPage = RequiredArray(First, "resources");
			object[] SecondPage = RequiredArray(Second, "resources");
			Assert.HasCount(20, FirstPage);
			Assert.HasCount(7, SecondPage);
			Assert.IsFalse(Second.ContainsKey("nextCursor"));
			AssertUniqueNames(27, FirstPage, SecondPage);
		}

		[TestMethod]
		public async Task Test_020_Read_Text_Resource()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			string Uri = BaseUrl + FilesResource + "/Resource05.txt";
			Dictionary<string, object> Result = await Connection.CallAsync("resources/read",
				new Dictionary<string, object>() { { "uri", Uri } });

			object[] Contents = RequiredArray(Result, "contents");
			Assert.HasCount(1, Contents);
			Dictionary<string, object> Content = AsDictionary(Contents[0], "contents[0]");
			Assert.AreEqual(Uri, Required<string>(Content, "uri"));
			Assert.AreEqual("Resource content 05.", Required<string>(Content, "text"));
			Assert.IsTrue(Required<string>(Content, "mimeType").StartsWith(
				"text/plain", StringComparison.OrdinalIgnoreCase));
		}

		[TestMethod]
		public async Task Test_021_Read_Binary_Resource()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			string Uri = BaseUrl + FilesResource + "/Binary.bin";
			Dictionary<string, object> Result = await Connection.CallAsync("resources/read",
				new Dictionary<string, object>() { { "uri", Uri } });

			object[] Contents = RequiredArray(Result, "contents");
			Assert.HasCount(1, Contents);
			Dictionary<string, object> Content = AsDictionary(Contents[0], "contents[0]");
			Assert.AreEqual(Uri, Required<string>(Content, "uri"));
			Assert.AreEqual(Convert.ToBase64String(new byte[] { 0, 1, 2, 3, 254, 255 }),
				Required<string>(Content, "blob"));
			Assert.AreEqual("application/octet-stream",
				Required<string>(Content, "mimeType"));
		}

		[TestMethod]
		public async Task Test_022_Unknown_Resource_Is_Rejected()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			JsonRpcHttpResponse Response = await Connection.CallRawAsync("resources/read",
				new Dictionary<string, object>()
				{
					{ "uri", BaseUrl + FilesResource + "/missing.txt" }
				});

			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_023_Form_Elicitation_Accepts_User_Input()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, false);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");

			Assert.AreEqual("form", Required<string>(Parameters, "mode"));
			Assert.IsFalse(Parameters.ContainsKey("url"));
			Assert.IsFalse(Parameters.ContainsKey("elicitationId"));
			Assert.IsFalse(string.IsNullOrEmpty(Required<string>(Parameters, "message")));

			Dictionary<string, object> Schema = RequiredDictionary(Parameters, "requestedSchema");
			Assert.AreEqual("object", Required<string>(Schema, "type"));
			Dictionary<string, object> Properties = RequiredDictionary(Schema, "properties");
			Dictionary<string, object> FileContents = RequiredDictionary(Properties, "FileContents");
			Assert.AreEqual("string", Required<string>(FileContents, "type"));
			Assert.AreEqual("Text", Required<string>(FileContents, "title"));

			await Connection.PostClientResultAsync(Required<object>(Elicitation, "id"),
				new Dictionary<string, object>()
				{
					{ "action", "accept" },
					{ "content", new Dictionary<string, object>()
						{
							{ "FileContents", "Edited using form elicitation." }
						}
					}
				});

			Dictionary<string, object> Result = await ToolTask;
			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual(BaseUrl + FilesResource + "/editable.txt", GetSingleTextContent(Result));
			Assert.AreEqual("Edited using form elicitation.", this.ReadEditableFile());
		}

		[TestMethod]
		[DataRow("decline", "declined")]
		[DataRow("cancel", "expected")]
		public async Task Test_024_Form_Elicitation_Decline_And_Cancel(string Action,
			string ExpectedErrorText)
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, false);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Assert.AreEqual("form", Required<string>(RequiredDictionary(Elicitation, "params"), "mode"));

			await Connection.PostClientResultAsync(Required<object>(Elicitation, "id"),
				new Dictionary<string, object>() { { "action", Action } });

			Dictionary<string, object> Result = await ToolTask;
			Assert.IsTrue(Required<bool>(Result, "isError"));
			string ErrorText = GetSingleTextContent(Result);
			Assert.IsTrue(ErrorText.Contains(ExpectedErrorText,
				StringComparison.OrdinalIgnoreCase), ErrorText);
			Assert.AreEqual("Original contents.", this.ReadEditableFile());
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_025_Url_Elicitation_Uses_Protected_Form_For_Sensitive_Input()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");

			Assert.AreEqual("url", Required<string>(Parameters, "mode"));
			Assert.IsFalse(Parameters.ContainsKey("requestedSchema"));
			string ElicitationId = Required<string>(Parameters, "elicitationId");
			string Url = Required<string>(Parameters, "url");
			Assert.AreEqual(Required<object>(Elicitation, "id").ToString(), ElicitationId);
			Assert.AreEqual(BaseUrl + FilesResource + "/" + ElicitationId, Url);

			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			Assert.AreEqual(HttpStatusCode.OK, Form.StatusCode, Form.Body);
			AssertHeaderContains(Form.Headers, "X-Frame-Options", "DENY");
			AssertHeaderContains(Form.Headers, "Content-Security-Policy", "frame-ancestors 'none'");
			AssertHeaderContains(Form.Headers, "Content-Security-Policy", "form-action 'self'");
			AssertHeaderContains(Form.Headers, "Cache-Control", "no-store");
			AssertHeaderContains(Form.Headers, "Pragma", "no-cache");
			Assert.Contains("InputForm", Form.Body);
			Assert.Contains("FileContents", Form.Body);
			Assert.Contains("Original contents.", Form.Body);

			string ParametersToken = ExtractHiddenInput(Form.Body, "_p_");
			await Connection.PostInputFormAsync(Url, ParametersToken, true,
				new Dictionary<string, string>()
				{
					{ "FileContents", "Edited using URL elicitation." }
				});

			Dictionary<string, object> Result = await ToolTask;
			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual("Edited using URL elicitation.", this.ReadEditableFile());

			Dictionary<string, object> Complete = await Sse.WaitForMethodAsync(
				"notifications/elicitation/complete");
			Assert.AreEqual(ElicitationId,
				Required<object>(RequiredDictionary(Complete, "params"), "elicitationId").ToString());
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_026_Url_Elicitation_Can_Be_Cancelled_From_Protected_Form()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");
			string ElicitationId = Required<string>(Parameters, "elicitationId");
			string Url = Required<string>(Parameters, "url");
			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			string ParametersToken = ExtractHiddenInput(Form.Body, "_p_");

			await Connection.PostInputFormAsync(Url, ParametersToken, false,
				new Dictionary<string, string>()
				{
					{ "FileContents", string.Empty }
				});

			Dictionary<string, object> Result = await ToolTask;
			Assert.IsTrue(Required<bool>(Result, "isError"));
			Assert.Contains("declined", GetSingleTextContent(Result));
			Assert.AreEqual("Original contents.", this.ReadEditableFile());

			Dictionary<string, object> Complete = await Sse.WaitForMethodAsync(
				"notifications/elicitation/complete");
			Assert.AreEqual(ElicitationId,
				Required<object>(RequiredDictionary(Complete, "params"), "elicitationId").ToString());
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_027_NonSensitive_Elicitation_Falls_Back_To_Url_When_Form_Is_Unsupported()
		{
			Dictionary<string, object> UrlOnlyCapabilities = CreateElicitationCapabilities(false, true);
			await using McpConnection Connection = await Connect(FilesResource,
				this.accessToken, UrlOnlyCapabilities);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, false);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");
			Assert.AreEqual("url", Required<string>(Parameters, "mode"));
			string Url = Required<string>(Parameters, "url");
			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			Assert.AreEqual(HttpStatusCode.OK, Form.StatusCode, Form.Body);
			string ParametersToken = ExtractHiddenInput(Form.Body, "_p_");

			await Connection.PostInputFormAsync(Url, ParametersToken, true,
				new Dictionary<string, string>()
					{
						{ "FileContents", "Edited through URL fallback." }
					});

			Dictionary<string, object> Result = await ToolTask;
			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual("Edited through URL fallback.", this.ReadEditableFile());

			Dictionary<string, object> Complete = await Sse.WaitForMethodAsync(
				"notifications/elicitation/complete");
			Assert.AreEqual(Required<object>(Elicitation, "id").ToString(),
				Required<object>(RequiredDictionary(Complete, "params"), "elicitationId").ToString());
		}

		[TestMethod]
		public async Task Test_028_Elicitation_Requires_Client_Capability()
		{
			await using McpConnection Connection = await Connect(FilesResource,
				this.accessToken, []);
			Dictionary<string, object> Result = await Connection.CallAsync("tools/call",
				new Dictionary<string, object>()
				{
					{ "name", "EditFile" },
					{ "arguments", new Dictionary<string, object>()
						{
							{ "LocalFileName", "editable.txt" },
							{ "Sensitive", false }
						}
					}
				});

			Assert.IsTrue(Required<bool>(Result, "isError"));
			string ErrorText = GetSingleTextContent(Result);
			Assert.IsTrue(ErrorText.Contains("Unavailable", StringComparison.OrdinalIgnoreCase),
				ErrorText);
			Assert.AreEqual("Original contents.", this.ReadEditableFile());
		}

		[TestMethod]
		public async Task Test_029_Resources_In_Subfolders()
		{
			this.WriteFile("Contents of file in subfolder.", TestUserName, "Sub folder", "My file.txt");

			await using McpConnection Connection = await this.Connect(FilesResource);
			string Uri = BaseUrl + FilesResource + "/Sub+folder/My+file.txt";

			Assert.Contains(Uri, await GetResourceUris(Connection));
			Assert.AreEqual("Contents of file in subfolder.", await ReadTextResource(Connection, Uri));
		}

		[TestMethod]
		[DataRow("/../Other/Secret.txt")]
		[DataRow("/%2E%2E/Other/Secret.txt")]
		[DataRow("/..%2FOther%2FSecret.txt")]
		[DataRow("/..%5COther%5CSecret.txt")]
		[DataRow("/x/../../Other/Secret.txt")]
		[DataRow("/ROOT/Other/Secret.txt")]
		public async Task Test_030_Resources_Of_Other_Users_Are_Rejected(string ResourcePath)
		{
			this.WriteFile("Secret of other user.", "Other", "Secret.txt");

			await using McpConnection Connection = await this.Connect(FilesResource);
			await this.AssertNotReadable(Connection, BaseUrl + FilesResource + ResourcePath);
		}

		[TestMethod]
		[DataRow(".", "/Other/Secret.txt")]
		[DataRow("Other.", "/Secret.txt")]
		public async Task Test_031_Names_Of_Users_Give_No_Access_To_Other_Folders(string UserName,
			string ResourcePath)
		{
			this.WriteFile("Secret of other user.", "Other", "Secret.txt");
			this.users[UserName] = new UserWithAllPrivileges(UserName, TestPassword);

			string AccessToken = await Login(UserName, TestPassword, FilesToolsScope + " " + FilesResourcesScope);

			await using McpConnection Connection = await Connect(FilesResource, AccessToken, []);
			JsonRpcHttpResponse Response = await Connection.CallRawAsync("resources/list", []);
			Assert.DoesNotContain("Secret.txt", Response.Body);
			Assert.AreNotEqual(HttpStatusCode.OK, Response.StatusCode, Response.Body);

			Response = await Connection.CallRawAsync("resources/read",
				new Dictionary<string, object>()
				{
					{ "uri", BaseUrl + FilesResource + ResourcePath }
				});
			Assert.DoesNotContain("Secret of other user.", Response.Body);
			Assert.AreNotEqual(HttpStatusCode.OK, Response.StatusCode, Response.Body);

			await AssertToolFails(Connection, "SearchFiles", new Dictionary<string, object>()
			{
				{ "Pattern", "*.*" }
			});

			await AssertToolFails(Connection, "CreateTextFile", new Dictionary<string, object>()
			{
				{ "LocalFileName", "New.txt" },
				{ "Content", "New file" },
				{ "AppendCrLf", false }
			});

			Assert.IsEmpty(Directory.GetFiles(this.fileStorageRoot, "New.txt", SearchOption.AllDirectories));
		}

		[TestMethod]
		[DataRow("")]
		[DataRow(".")]
		[DataRow("..")]
		[DataRow("../User")]
		[DataRow("..\\User")]
		[DataRow("User/x")]
		[DataRow("User.")]
		public void Test_032_Folders_Of_Users(string UserName)
		{
			Assert.AreEqual(Path.Combine(Path.GetFullPath(this.fileStorageRoot), TestUserName),
				this.fileStorageServer.GetUserFolder(TestUserName));

			Assert.ThrowsExactly<ForbiddenException>(() => this.fileStorageServer.GetUserFolder(UserName));
		}

		[TestMethod]
		public async Task Test_033_Create_First_File_Of_User()
		{
			const string UserName = "NewUser";

			this.users[UserName] = new UserWithAllPrivileges(UserName, TestPassword);

			await using McpConnection Connection = await Connect(FilesResource,
				await Login(UserName, TestPassword, FilesToolsScope + " " + FilesResourcesScope), []);

			AssertMcpOperationSucceeded(await CallTool(Connection, "CreateTextFile", new Dictionary<string, object>()
			{
				{ "LocalFileName", "New.txt" },
				{ "Content", "New file" },
				{ "AppendCrLf", false }
			}));

			Assert.AreEqual("New file", File.ReadAllText(Path.Combine(this.fileStorageRoot, UserName, "New.txt")));
		}

		[TestMethod]
		public async Task Test_034_Published_Files()
		{
			await using McpConnection Connection = await this.ConnectToPublishServer();

			CollectionAssert.AreEquivalent(new string[]
			{
				BaseUrl + "/Page.txt",
				BaseUrl + "/Sub+folder/Page.txt"
			}, await GetResourceUris(Connection));

			Assert.AreEqual("Published.", await ReadTextResource(Connection, BaseUrl + "/Page.txt"));
			Assert.AreEqual("Published in subfolder.",
				await ReadTextResource(Connection, BaseUrl + "/Sub+folder/Page.txt"));

			Dictionary<string, object> Result = await CallTool(Connection, "PublishTextFile", new Dictionary<string, object>()
			{
				{ "LocalFileName", "New page.txt" },
				{ "Content", "New page." },
				{ "AppendCrLf", false }
			});

			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual(BaseUrl + "/New+page.txt", GetSingleTextContent(Result));
			Assert.AreEqual("New page.", await ReadTextResource(Connection, BaseUrl + "/New+page.txt"));
		}

		[TestMethod]
		[DataRow("/../Other/Secret.txt")]
		[DataRow("/%2E%2E/Other/Secret.txt")]
		[DataRow("/..%2FOther%2FSecret.txt")]
		[DataRow("/..%5COther%5CSecret.txt")]
		[DataRow("/x/../../Other/Secret.txt")]
		[DataRow("/ROOT/Other/Secret.txt")]
		public async Task Test_035_Files_Outside_Published_Folder_Are_Rejected(string ResourcePath)
		{
			this.WriteFile("Secret of other user.", "Other", "Secret.txt");

			await using McpConnection Connection = await this.ConnectToPublishServer();
			await this.AssertNotReadable(Connection, BaseUrl + ResourcePath);
		}

		[TestMethod]
		[DataRow("PublishTextFile", "New.md ")]
		[DataRow("PublishTextFile", "New.md.")]
		[DataRow("UpdatePublishedTextFile", "LONGPA~1.HTM")]
		public async Task Test_036_Published_Files_With_Other_Names_Are_Rejected(string ToolName,
			string LocalFileName)
		{
			// Content is checked for script, depending on the file extension. The file system must not interpret
			// the name as another name, having another file extension.

			string FileName = this.WriteFile("Original contents.", "Root", "Long page name.htmlx");

			await using McpConnection Connection = await this.ConnectToPublishServer();
			await AssertToolFails(Connection, ToolName, new Dictionary<string, object>()
			{
				{ "LocalFileName", LocalFileName },
				{ "Content", "New contents." },
				{ "AppendCrLf", false }
			});

			Assert.AreEqual("Original contents.", File.ReadAllText(FileName));
			Assert.IsFalse(File.Exists(Path.Combine(this.fileStorageRoot, "Root", "New.md")));
		}

		[TestMethod]
		[DataRow("Page.md", PageHeaders + "\r\nNo script.")]
		[DataRow("Page.md", PageHeaders + "\r\nHello {User.UserName}.")]
		[DataRow("Page.md", PageHeaders + "\r\n```json\r\n{\"a\": {\"b\": [1, 2]}}\r\n```\r\n")]
		[DataRow("Page.md", "Title: Test\r\n\r\n{{" + LoginScript + "\"Hello\"}} {{User.UserName}}")]
		[DataRow("Page.md", PageHeaders + "\r\n{{" + LoginScript + "x:=1;}}Hello {x}")]
		[DataRow("Page.markdown", PageHeaders + "\r\nHello {User.UserName}.")]
		[DataRow("Page.htmlx", "<html><body>{{Request.Header.Host.Value}}</body></html>")]
		[DataRow("Page.jsx", "function f() { return { \"id\": \"{{Theme.Id}}\" }; }")]
		[DataRow("Page.cssx", "body { color: \u00A4Theme.TextColor\u00A4; }")]
		[DataRow("Page.ws", LoginScript + "{\"a\": 1}")]
		[DataRow("Page.xml", "<Test a=\"{1}\"/>")]
		[DataRow("Page.xml", "Not XML {")]
		public async Task Test_037_Publish_Pages(string LocalFileName, string Content)
		{
			await using McpConnection Connection = await this.ConnectToPublishServer();

			AssertMcpOperationSucceeded(await PublishTextFile(Connection, LocalFileName, Content));
			Assert.AreEqual(Content, File.ReadAllText(this.GetPublishedFileName(LocalFileName)));
		}

		[TestMethod]
		[DataRow("Page.md", "Title: Test\r\n\r\nNo script.", "Authentication of user is lacking.")]
		[DataRow("Page.md", "Title: Test\r\nPrivilege: Test\r\n\r\nNo script.", "Authentication of user is lacking.")]
		[DataRow("Page.md", "Title: Test\r\nUserVariable: User\r\n\r\nNo script.", "authorization of action is lacking.")]
		[DataRow("Page.md", PageHeaders + "\r\n{{Now}}", "Authentication of user is lacking.")]
		[DataRow("Page.md", "{{Now}}\r\n\r\n{{" + LoginScript + "1}}", "Authentication of user is lacking.")]
		[DataRow("Page.markdown", "Title: Test\r\n\r\nNo script.", "Authentication of user is lacking.")]
		[DataRow("Page.ws", "Now", "Authentication of user is lacking.")]
		public async Task Test_038_Published_Pages_Must_Check_User(string LocalFileName, string Content,
			string ExpectedError)
		{
			await using McpConnection Connection = await this.ConnectToPublishServer();

			await this.AssertNotPublished(Connection, LocalFileName, Content, ExpectedError);
		}

		[TestMethod]
		[DataRow("Page.md", PageHeaders + "\r\n{Exp(1)}")]
		[DataRow("Page.md", PageHeaders + "\r\n| A |\r\n|---|\r\n| {Exp(1)} |\r\n")]
		[DataRow("Page.md", PageHeaders + "\r\n\\{1 // {Exp(1)}")]
		[DataRow("Page.md", "{{" + LoginScript + "Exp(1)}}")]
		[DataRow("Page.markdown", PageHeaders + "\r\n{Exp(1)}")]
		[DataRow("Page.htmlx", "<html><body>{{Exp(1)}}</body></html>")]
		[DataRow("Page.ws", LoginScript + "Exp(1)")]
		public async Task Test_039_Published_Script_Must_Be_Authorized(string LocalFileName, string Content)
		{
			await using McpConnection Connection = await this.ConnectToPublishServer(LimitedPublishUserName);

			await this.AssertNotPublished(Connection, LocalFileName, Content, "Attempt to publish unauthorized script.");
		}

		[TestMethod]
		[DataRow("Page.md", "{{" + LoginScript + "\"{Exp(1)}\"}}")]
		[DataRow("Page.md", PageHeaders + "\r\n```testscript\r\nExp(1)\r\n```\r\n")]
		[DataRow("Page.md", PageHeaders + "Script: Data.txt\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Script: ../Other/Data.script\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Init: Data.txt\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Master: Data.txt\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Master: Data.txt#.md\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Master: ../Other/Master.md\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Master: C:/Other/Master.md\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Master: //Other/Master.md\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "Login: /Data.txt\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "\r\n![Data](../Other/Data.md)")]
		[DataRow("Page.md", PageHeaders + "\r\n![Data](Data?a=.md)")]
		[DataRow("Page.md", PageHeaders + "\r\n![Data][1]\r\n\r\n[1]: ../Other/Data.md \"Data\"\r\n")]
		[DataRow("Page.xml", "<?xml version=\"1.0\"?>\r\n<Layout2D xmlns=\"http://waher.se/Schema/Layout2D.xsd\"/>")]
		public async Task Test_040_Unknown_Script_Requires_Privilege(string LocalFileName, string Content)
		{
			// Script that is not known when a file is published requires the privilege to use the Evaluate function.

			await using McpConnection LimitedConnection = await this.ConnectToPublishServer(LimitedPublishUserName);
			await this.AssertNotPublished(LimitedConnection, LocalFileName, Content, "script function Evaluate");

			await using McpConnection Connection = await Connect(PublishResource, await Login(PublishUserName,
				PublishPassword, PublishToolsScope + " " + PublishResourcesScope), []);
			AssertMcpOperationSucceeded(await PublishTextFile(Connection, LocalFileName, Content));
		}

		[TestMethod]
		[DataRow("Page.md", PageHeaders + "\r\nHello {User.UserName}.")]
		[DataRow("Page.md", PageHeaders + "Script: /Scripts/Page.script\r\nInit: Page.ws\r\nMaster: /Master.md\r\nLogin: /Login.md\r\n\r\nText.")]
		[DataRow("Page.md", PageHeaders + "\r\n![Data](Sub/Data.md?a=1)")]
		[DataRow("Page.md", PageHeaders + "\r\nText.\r\n\r\nScript: Data.txt")]		// Not a header
		[DataRow("Page.htmlx", "<html><body>{{Request.Header.Host.Value}}</body></html>")]
		[DataRow("Page.ws", LoginScript + "1")]
		[DataRow("Page.xml", "<Layout2D xmlns=\"http://example.com/\"/>")]
		public async Task Test_041_Publish_Known_Script(string LocalFileName, string Content)
		{
			await using McpConnection Connection = await this.ConnectToPublishServer(LimitedPublishUserName);

			AssertMcpOperationSucceeded(await PublishTextFile(Connection, LocalFileName, Content));
			Assert.AreEqual(Content, File.ReadAllText(this.GetPublishedFileName(LocalFileName)));
		}

		[TestMethod]
		[DataRow("a{{6007*7}}b")]
		[DataRow("a\" onfocus=\"alert(1)")]
		[DataRow("Text with *Markdown*, <b>HTML</b>, 'quotes' and [links](http://example.org/)...")]
		[DataRow("Row 1\r\n\r\n* {{6007*7}}\r\n</textarea><script>alert(1)</script>\r\n\r\n```async\r\n6007*7\r\n```\r\n\r\n\tRow  2")]
		public async Task Test_042_Values_In_Forms_Are_Encoded(string Value)
		{
			this.WriteFile(Value, TestUserName, "editable.txt");

			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			string Url = Required<string>(RequiredDictionary(Elicitation, "params"), "url");

			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			Assert.AreEqual(HttpStatusCode.OK, Form.StatusCode, Form.Body);

			Match Match = Regex.Match(Form.Body, Value.Contains('\n') ?
				"<textarea id=\"FileContents\"[^>]*>([^<]*)</textarea>" :
				"<input id=\"FileContents\" name=\"FileContents\" value=\"([^\"]*)\"");

			Assert.IsTrue(Match.Success, Form.Body);
			Assert.AreEqual(Value, WebUtility.HtmlDecode(Match.Groups[1].Value));

			await Connection.PostInputFormAsync(Url, ExtractHiddenInput(Form.Body, "_p_"), true,
				new Dictionary<string, string>()
				{
					{ "FileContents", "Edited." }
				});

			AssertMcpOperationSucceeded(await ToolTask);
		}

		[TestMethod]
		public async Task Test_043_Joined_Server_Tools_And_Prompts()
		{
			await using McpConnection Connection = await this.ConnectJoined(this.accessToken);

			AssertMcpOperationSucceeded(await CallTool(Connection, "LogInformational", new Dictionary<string, object>()
			{
				{ "Message", "MCP unit test event through joined server." }
			}));

			Dictionary<string, object> Result = await CallTool(Connection, "CreateTextFile", new Dictionary<string, object>()
			{
				{ "LocalFileName", "created.txt" },
				{ "Content", "Created by MCP." },
				{ "AppendCrLf", false }
			});

			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual(BaseUrl + JoinedResource + "/created.txt", GetSingleTextContent(Result));
			Assert.AreEqual("Created by MCP.", File.ReadAllText(Path.Combine(this.fileStorageRoot, TestUserName, "created.txt")));

			Result = await Connection.CallAsync("prompts/get", new Dictionary<string, object>()
			{
				{ "name", "FindSensitiveInformation" },
				{ "arguments", new Dictionary<string, object>() { { "NrDays", 3 } } }
			});

			AssertMcpOperationSucceeded(Result);
			Assert.HasCount(2, RequiredArray(Result, "messages"));
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_044_Joined_Server_Form_Elicitation()
		{
			await using McpConnection Connection = await this.ConnectJoined(this.accessToken);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, false);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Assert.AreEqual("form", Required<string>(RequiredDictionary(Elicitation, "params"), "mode"));

			await Connection.PostClientResultAsync(Required<object>(Elicitation, "id"),
				new Dictionary<string, object>()
				{
					{ "action", "accept" },
					{ "content", new Dictionary<string, object>() { { "FileContents", "Edited through joined server." } } }
				});

			AssertMcpOperationSucceeded(await ToolTask);
			Assert.AreEqual("Edited through joined server.", this.ReadEditableFile());
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_045_Joined_Server_Url_Elicitation()
		{
			await using McpConnection Connection = await this.ConnectJoined(this.accessToken);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");
			string ElicitationId = Required<string>(Parameters, "elicitationId");
			string Url = Required<string>(Parameters, "url");

			Assert.AreEqual("url", Required<string>(Parameters, "mode"));
			Assert.AreEqual(BaseUrl + JoinedResource + "/" + ElicitationId, Url);

			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			Assert.AreEqual(HttpStatusCode.OK, Form.StatusCode, Form.Body);

			await Connection.PostInputFormAsync(Url, ExtractHiddenInput(Form.Body, "_p_"), true,
				new Dictionary<string, string>() { { "FileContents", "Edited through joined server." } });

			AssertMcpOperationSucceeded(await ToolTask);
			Assert.AreEqual("Edited through joined server.", this.ReadEditableFile());

			Dictionary<string, object> Complete = await Sse.WaitForMethodAsync("notifications/elicitation/complete");
			Assert.AreEqual(ElicitationId,
				Required<object>(RequiredDictionary(Complete, "params"), "elicitationId").ToString());
		}

		[TestMethod]
		public async Task Test_046_Joined_Server_Resources()
		{
			await using McpConnection Connection = await this.ConnectJoined(this.accessToken);
			Dictionary<string, object> Result = await Connection.CallAsync("resources/list", []);
			string Uri = BaseUrl + JoinedResource + "/Resource05.txt";

			Assert.HasCount(20, RequiredArray(Result, "resources"));
			Assert.Contains(Uri, JSON.Encode(Result, false));

			Result = await Connection.CallAsync("resources/read", new Dictionary<string, object>() { { "uri", Uri } });
			Assert.AreEqual("Resource content 05.", Required<string>(
				AsDictionary(RequiredArray(Result, "contents")[0], "contents[0]"), "text"));

			JsonRpcHttpResponse Response = await Connection.CallRawAsync("resources/read",
				new Dictionary<string, object>() { { "uri", BaseUrl + JoinedResource + "/missing.txt" } });
			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_047_Joined_Server_Resources_Require_Scopes()
		{
			// The scope privileges required by a joined server are required also when its resources are accessed via the joined server.

			await using McpConnection Connection = await this.ConnectJoined(await Login(EventToolsScope));

			User User = this.users[TestUserName];
			List<string> Privileges = [.. User.Privileges];
			Assert.IsTrue(Privileges.Remove(OAuthResource.OAuthScopePrivilegePrefix + FilesResourcesScope.Replace(':', '.')));
			this.users[TestUserName] = new User(TestUserName, TestPassword, [.. Privileges]);

			await using McpConnection Connection2 = await Connect(JoinedResource, await Login(EventToolsScope), []);
			Dictionary<string, object> Result = await Connection2.CallAsync("resources/list", []);
			Assert.IsEmpty(RequiredArray(Result, "resources"));

			JsonRpcHttpResponse Response = await Connection2.CallRawAsync("resources/read",
				new Dictionary<string, object>() { { "uri", BaseUrl + JoinedResource + "/Resource05.txt" } });
			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		[Timeout(10000)]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_048_Url_Elicitation_Accepted_By_Client(bool Joined)
		{
			// In URL mode, accepting the request means the user has agreed to open the page. The response contains no
			// content, and the user has not completed the form yet. Reference:
			// https://modelcontextprotocol.io/specification/2025-11-25/client/elicitation

			await using McpConnection Connection = Joined ? await this.ConnectJoined(this.accessToken) :
				await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");
			string ElicitationId = Required<string>(Parameters, "elicitationId");
			string Url = Required<string>(Parameters, "url");

			await Connection.PostClientResultAsync(Required<object>(Elicitation, "id"),
				new Dictionary<string, object>() { { "action", "accept" } });

			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			await Connection.PostInputFormAsync(Url, ExtractHiddenInput(Form.Body, "_p_"), true,
				new Dictionary<string, string>() { { "FileContents", "Edited after client accepted request." } });

			AssertMcpOperationSucceeded(await ToolTask);
			Assert.AreEqual("Edited after client accepted request.", this.ReadEditableFile());

			Dictionary<string, object> Complete = await Sse.WaitForMethodAsync("notifications/elicitation/complete");
			Assert.AreEqual(ElicitationId,
				Required<object>(RequiredDictionary(Complete, "params"), "elicitationId").ToString());
		}

		[TestMethod]
		[Timeout(10000)]
		[DataRow("decline", "declined")]
		[DataRow("cancel", "expected")]
		public async Task Test_049_Url_Elicitation_Decline_And_Cancel(string Action, string ExpectedErrorText)
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			string Url = Required<string>(RequiredDictionary(Elicitation, "params"), "url");

			await Connection.PostClientResultAsync(Required<object>(Elicitation, "id"),
				new Dictionary<string, object>() { { "action", Action } });

			Dictionary<string, object> Result = await ToolTask;
			Assert.IsTrue(Required<bool>(Result, "isError"));
			string ErrorText = GetSingleTextContent(Result);
			Assert.IsTrue(ErrorText.Contains(ExpectedErrorText, StringComparison.OrdinalIgnoreCase), ErrorText);
			Assert.AreEqual("Original contents.", this.ReadEditableFile());

			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			Assert.DoesNotContain("InputForm", Form.Body);
		}

		[TestMethod]
		[DataRow("result")]
		[DataRow("error")]
		public async Task Test_050_Unknown_Client_Response(string ResponseType)
		{
			// 404 Not Found means the session has been terminated. Clients respond to it by creating a new session.
			// Reference: https://modelcontextprotocol.io/specification/2025-11-25/basic/transports

			await using McpConnection Connection = await this.Connect(FilesResource);

			JsonRpcHttpResponse Response = await Connection.PostClientResponseAsync("Unknown", ResponseType,
				new Dictionary<string, object>()
				{
					{ "action", "cancel" },
					{ "code", -1 },
					{ "message", "Error message." }
				});

			Assert.AreEqual(HttpStatusCode.BadRequest, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		[Timeout(10000)]
		[DataRow("", "Answer: null")]
		[DataRow("CheckedField", "CheckedField, Answer: null")]
		[DataRow("CheckedProperty,ClearedField", "CheckedProperty, ClearedField, Answer: null")]
		[DataRow("CheckedField,CheckedProperty,ClearedField,Answer", "CheckedField, CheckedProperty, ClearedField, Answer: true")]
		public async Task Test_051_Checkboxes(string CheckedInForm, string Expected)
		{
			// Browsers only include checkboxes that are checked, when a form is submitted.

			await using McpConnection Connection = await this.ConnectToInputServer();
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallTool(Connection, "Checkboxes", []);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");
			string Url = Required<string>(RequiredDictionary(Elicitation, "params"), "url");
			HtmlFormResponse Form = await Connection.GetInputFormAsync(Url);
			Dictionary<string, string> Fields = [];

			foreach (string Name in CheckedInForm.Split(',', StringSplitOptions.RemoveEmptyEntries))
				Fields[Name] = "on";

			await Connection.PostInputFormAsync(Url, ExtractHiddenInput(Form.Body, "_p_"), true, Fields);

			Dictionary<string, object> Result = await ToolTask;
			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual(Expected, GetSingleTextContent(Result));
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_052_Open_Page()
		{
			await using McpConnection Connection = await this.ConnectToInputServer();
			await using SseConnection Sse = await Connection.OpenSseAsync();

			for (int i = 0; i < 2; i++)
			{
				AssertMcpOperationSucceeded(await CallTool(Connection, "OpenPage", []));

				// The server does not know when the user has completed the interaction on a page hosted by another party.
				// It should not notify the client that it has been completed.

				Dictionary<string, object> Elicitation = await Sse.WaitForMessageAsync();
				Assert.AreEqual("elicitation/create", Required<string>(Elicitation, "method"));

				Dictionary<string, object> Parameters = RequiredDictionary(Elicitation, "params");
				Assert.AreEqual("url", Required<string>(Parameters, "mode"));
				Assert.AreEqual("https://example.com/Page", Required<string>(Parameters, "url"));
				Assert.AreEqual(Required<object>(Elicitation, "id").ToString(),
					Required<string>(Parameters, "elicitationId"));

				await Connection.PostClientResultAsync(Required<object>(Elicitation, "id"),
					new Dictionary<string, object>() { { "action", "accept" } });
			}
		}

		[TestMethod]
		[Timeout(10000)]
		public async Task Test_053_Elicitation_Answered_With_Error()
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			await using SseConnection Sse = await Connection.OpenSseAsync();

			Task<Dictionary<string, object>> ToolTask = CallEditFile(Connection, true);
			Dictionary<string, object> Elicitation = await Sse.WaitForMethodAsync("elicitation/create");

			await Connection.PostAcceptedClientResponseAsync(Required<object>(Elicitation, "id"), "error",
				new Dictionary<string, object>()
				{
					{ "code", -32602 },
					{ "message", "Mode not supported." }
				});

			Dictionary<string, object> Result = await ToolTask;
			Assert.IsTrue(Required<bool>(Result, "isError"));
			Assert.Contains("Mode not supported.", GetSingleTextContent(Result));
			Assert.AreEqual("Original contents.", this.ReadEditableFile());
		}

		/// <summary>
		/// Users can log in using accounts that only the OAuth environment knows. The MCP servers accept them as well,
		/// even if they were registered before the accounts became available. An account must not get access to the files
		/// of a user with the same name.
		/// </summary>
		[TestMethod]
		public async Task Test_054_Files_Of_Account_With_Name_Of_User()
		{
			this.RegisterAccounts(new Account(TestUserName, this.users[TestUserName].Privileges));

			await using McpConnection Connection = await Connect(FilesResource,
				await Login(TestUserName + AccountDomain, AccountPassword, FilesToolsScope + " " + FilesResourcesScope), []);

			Assert.IsEmpty(await GetResourceUris(Connection));

			AssertMcpOperationSucceeded(await CallTool(Connection, "CreateTextFile", new Dictionary<string, object>()
			{
				{ "LocalFileName", "New.txt" },
				{ "Content", "File of account" },
				{ "AppendCrLf", false }
			}));

			string[] Uris = await GetResourceUris(Connection);
			Assert.HasCount(1, Uris);
			Assert.AreEqual("File of account", await ReadTextResource(Connection, Uris[0]));

			Assert.AreEqual("File of account", File.ReadAllText(Path.Combine(this.fileStorageRoot, TestUserName + AccountDomain, "New.txt")));
			Assert.IsFalse(File.Exists(Path.Combine(this.fileStorageRoot, TestUserName, "New.txt")));

			await using McpConnection ConnectionOfUser = await this.Connect(FilesResource);

			AssertToolIsAvailable(true, await ConnectionOfUser.CallAsync("tools/list", []));
			Assert.HasCount(27, await GetResourceUris(ConnectionOfUser));
		}

		/// <summary>
		/// Both users and accounts need privileges. If a privilege is missing, the client must be able to see the difference
		/// from an invalid login.
		/// </summary>
		[TestMethod]
		public async Task Test_055_Missing_Privileges()
		{
			// Reference: https://modelcontextprotocol.io/specification/2025-11-25/basic/authorization#error-handling

			User User = new("NoPrivileges", TestPassword, []);
			this.users[User.UserName] = User;

			Account Account = new(User.UserName, []);
			this.RegisterAccounts(Account);

			foreach (IUserWithClaims Caller in new IUserWithClaims[] { User, Account })
			{
				await using McpConnection Connection = await Connect(FilesResource,
					await Caller.CreateToken(this.jwtFactory, false), []);

				AssertToolIsAvailable(false, await Connection.CallAsync("tools/list", []));

				await AssertForbidden(Connection, "tools/call", new Dictionary<string, object>()
				{
					{ "name", "SearchFiles" },
					{ "arguments", new Dictionary<string, object>() { { "Pattern", "*.*" } } }
				});
				await AssertForbidden(Connection, "resources/list", []);
				await AssertForbidden(Connection, "resources/read", new Dictionary<string, object>()
				{
					{ "uri", BaseUrl + FilesResource }
				});
			}

			Assert.AreEqual(HttpStatusCode.Unauthorized, await SendRequest("resources/list", [], null));
		}

		[TestMethod]
		public async Task Test_056_Disabled_Accounts_Are_Rejected()
		{
			Account Account = new("Disabled", this.users[TestUserName].Privileges);
			this.RegisterAccounts(Account);

			await using McpConnection Connection = await Connect(FilesResource,
				await Login("Disabled", AccountPassword, FilesToolsScope), []);

			AssertToolIsAvailable(true, await Connection.CallAsync("tools/list", []));

			Account.Enabled = false;

			JsonRpcHttpResponse Response = await Connection.CallRawAsync("tools/list", []);
			Assert.AreEqual(HttpStatusCode.Unauthorized, Response.StatusCode, Response.Body);
		}

		[TestMethod]
		public async Task Test_057_OAuth_User_Source()
		{
			OAuthUserSource Source = OAuthUserSource.Instance;

			Assert.AreSame(this.users[TestUserName], await Source.TryGetUser(TestUserName));
			Assert.IsNull(await Source.TryGetUser("Alice"));

			Account Alice = new("Alice", ["P1"]);
			Account Namesake = new(TestUserName, ["P1"]);
			this.RegisterAccounts(Alice, Namesake);

			OAuthUser User = (OAuthUser)await Source.TryGetUser("Alice" + AccountDomain);

			Assert.AreSame(Alice, User.User);
			Assert.AreEqual("Alice" + AccountDomain, User.UserName);
			Assert.AreEqual("Alice" + AccountDomain, User.FederatedUserName);
			Assert.AreEqual("Alice", User.FriendlyName);
			Assert.AreEqual(AccountPassword, User.PasswordHash);
			Assert.AreEqual(string.Empty, User.PasswordHashType);
			Assert.IsTrue(User.HasPrivilege("P1"));
			Assert.IsFalse(User.HasPrivilege("P2"));

			// Tokens of accounts contain the address of the account. If a token contains the name of a user that has been
			// removed, it does not belong to the account with the same name.

			Assert.IsNull(await Source.TryGetUser("Alice"));

			Assert.AreSame(this.users[TestUserName], await Source.TryGetUser(TestUserName));
			Assert.AreSame(Namesake, ((OAuthUser)await Source.TryGetUser(TestUserName + AccountDomain)).User);
			Assert.IsNull(await Source.TryGetUser("Bob" + AccountDomain));

			Alice.Enabled = false;
			Assert.IsNull(await Source.TryGetUser("Alice" + AccountDomain));

			this.environment.Register((IUserSource)null);
			Assert.IsNull(await Source.TryGetUser(TestUserName + AccountDomain));
			Assert.AreSame(this.users[TestUserName], await Source.TryGetUser(TestUserName));
		}

		/// <summary>
		/// Accounts can only be used with access tokens. Passwords sent directly to the server are only checked for users.
		/// </summary>
		[TestMethod]
		public async Task Test_058_Accounts_Need_Access_Tokens()
		{
			this.RegisterAccounts(new Account("Alice", this.users[TestUserName].Privileges));

			AuthenticationHeaderValue Bearer = new("Bearer", await Login("Alice", AccountPassword, FilesResourcesScope));

			// The login is checked first. If it is accepted, the request is refused because there is no session.

			Assert.AreEqual(HttpStatusCode.BadRequest, await SendRequest("resources/list", [], Bearer));
			Assert.AreEqual(HttpStatusCode.BadRequest, await SendRequest("resources/list", [], Basic(TestUserName, TestPassword)));
			Assert.AreEqual(HttpStatusCode.Unauthorized, await SendRequest("resources/list", [], Basic("Alice", AccountPassword)));
			Assert.AreEqual(HttpStatusCode.Unauthorized, await SendRequest("resources/list", [],
				Basic("Alice" + AccountDomain, AccountPassword)));
		}

		/// <summary>
		/// If the client has closed its event stream, questions to the user cannot reach it. The server must notice this, and
		/// not wait for an answer that never comes.
		/// </summary>
		/// <param name="HttpVersion">Version of HTTP used by the event stream.</param>
		[TestMethod]
		[Timeout(15000)]
		[DataRow("1.1")]
		[DataRow("2.0")]
		public async Task Test_059_Closed_Event_Stream(string HttpVersion)
		{
			await using McpConnection Connection = await this.Connect(FilesResource);
			SseConnection Sse = await Connection.OpenSseAsync(Version.Parse(HttpVersion));

			Assert.AreEqual(1, await this.fileStorageServer.SendEvent("Open"));

			await Sse.DisposeAsync();

			while (await this.fileStorageServer.SendEvent("Closed") > 0)
				await Task.Delay(50);	// It takes a moment until the server is informed.

			Dictionary<string, object> Result = await CallEditFile(Connection, true);

			Assert.IsTrue(Required<bool>(Result, "isError"));
			Assert.Contains("Session no longer active.", GetSingleTextContent(Result));
			Assert.AreEqual("Original contents.", this.ReadEditableFile());
		}

		/// <summary>
		/// A token only gives access to what its scope includes, even if the user has more privileges. The client must be told which
		/// scopes it needs, so that it can request a new token.
		/// </summary>
		[TestMethod]
		public async Task Test_060_Scope_Of_Token_Limits_Access()
		{
			// Reference: https://modelcontextprotocol.io/specification/2025-11-25/basic/authorization#scope-challenge-handling

			await using McpConnection Connection = await Connect(FilesResource, await Login(EventPromptsScope), []);

			AssertToolIsAvailable(false, await Connection.CallAsync("tools/list", []));

			await AssertInsufficientScope(Connection, FilesResource, EventPromptsScope + " " + FilesToolsScope, "tools/call", SearchFiles());
			await AssertInsufficientScope(Connection, FilesResource, EventPromptsScope + " " + FilesResourcesScope, "resources/list", []);
			await AssertInsufficientScope(Connection, FilesResource, EventPromptsScope + " " + FilesResourcesScope, "resources/read",
				new Dictionary<string, object>() { { "uri", BaseUrl + FilesResource + "/Resource05.txt" } });

			// The client gets access with a token that has the scopes it was told to request.

			Connection.AccessToken = await Login(EventPromptsScope + " " + FilesToolsScope);
			AssertToolIsAvailable(true, await Connection.CallAsync("tools/list", []));
			AssertMcpOperationSucceeded(await Connection.CallAsync("tools/call", SearchFiles()));
			await AssertInsufficientScope(Connection, FilesResource, EventPromptsScope + " " + FilesToolsScope + " " + FilesResourcesScope,
				"resources/list", []);

			Connection.AccessToken = await Login(FilesResourcesScope);
			Assert.HasCount(27, await GetResourceUris(Connection));
			Assert.AreEqual("Resource content 05.", await ReadTextResource(Connection, BaseUrl + FilesResource + "/Resource05.txt"));
			await AssertInsufficientScope(Connection, FilesResource, FilesResourcesScope + " " + FilesToolsScope, "tools/call", SearchFiles());
		}

		/// <summary>
		/// A token without a scope gives the client all rights of the user.
		/// </summary>
		[TestMethod]
		public async Task Test_061_Token_Without_Scope()
		{
			await using McpConnection Connection = await Connect(FilesResource, await Login(string.Empty), []);

			AssertToolIsAvailable(true, await Connection.CallAsync("tools/list", []));
			AssertMcpOperationSucceeded(await Connection.CallAsync("tools/call", SearchFiles()));
			Assert.HasCount(27, await GetResourceUris(Connection));
		}

		/// <summary>
		/// If the user itself lacks a privilege, the client must not be asked to request a token with a larger scope.
		/// </summary>
		[TestMethod]
		public async Task Test_062_User_Without_Privilege()
		{
			await using McpConnection Connection = await Connect(FilesResource,
				await Login(PromptUserName, PromptPassword, EventPromptsScope), []);

			JsonRpcHttpResponse Response = await Connection.CallRawAsync("tools/call", SearchFiles());

			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode, Response.Body);
			Assert.IsFalse(Response.Headers.ContainsKey("WWW-Authenticate"));
		}

		/// <summary>
		/// The scope of the token must include the scopes of the server a tool comes from, also if it is used via a joined server.
		/// </summary>
		[TestMethod]
		public async Task Test_063_Scope_Of_Token_In_Joined_Server()
		{
			await using McpConnection Connection = await this.ConnectJoined(await Login(EventToolsScope));

			AssertToolIsAvailable(false, await Connection.CallAsync("tools/list", []));
			AssertMcpOperationSucceeded(await CallTool(Connection, "LogInformational", new Dictionary<string, object>()
			{
				{ "Message", "MCP unit test event through joined server." }
			}));

			await AssertInsufficientScope(Connection, JoinedResource, EventToolsScope + " " + FilesToolsScope, "tools/call", SearchFiles());

			Assert.IsEmpty(RequiredArray(await Connection.CallAsync("resources/list", []), "resources"));

			JsonRpcHttpResponse Response = await Connection.CallRawAsync("resources/read",
				new Dictionary<string, object>() { { "uri", BaseUrl + JoinedResource + "/Resource05.txt" } });
			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		private static Dictionary<string, object> SearchFiles()
		{
			return new Dictionary<string, object>()
			{
				{ "name", "SearchFiles" },
				{ "arguments", new Dictionary<string, object>() { { "Pattern", "*.*" } } }
			};
		}

		private static async Task AssertInsufficientScope(McpConnection Connection, string Resource, string ExpectedScope, string Method,
			Dictionary<string, object> Parameters)
		{
			JsonRpcHttpResponse Response = await Connection.CallRawAsync(Method, Parameters);

			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode, Method + ": " + Response.Body);
			AssertHeaderContains(Response.Headers, "WWW-Authenticate", "error=\"insufficient_scope\"");
			AssertHeaderContains(Response.Headers, "WWW-Authenticate", "scope=\"" + ExpectedScope + "\"");
			AssertHeaderContains(Response.Headers, "WWW-Authenticate",
				"resource_metadata=\"" + BaseUrl + "/.well-known/oauth-protected-resource" + Resource + "\"");
		}

		/// <summary>
		/// JSON does not have types for durations and time spans. Clients send them as strings.
		/// </summary>
		/// <param name="Duration">Duration sent to the server.</param>
		/// <param name="Time">Time sent to the server.</param>
		/// <param name="OptionalDuration">Optional duration, not sent if null.</param>
		/// <param name="OptionalTime">Optional time, not sent if null.</param>
		/// <param name="Expected">Expected result.</param>
		[TestMethod]
		[DataRow("P1Y2M3DT4H5M6S", "1.02:03:04", null, null, "P1Y2M3DT4H5M6S, 1.02:03:04, null, null")]
		[DataRow("-P1M", "00:30", "PT1H", "-00:00:10.5", "-P1M, 00:30:00, PT1H, -00:00:10.5000000")]
		public async Task Test_064_Durations_And_Times(string Duration, string Time, string OptionalDuration, string OptionalTime,
			string Expected)
		{
			await using McpConnection Connection = await this.ConnectToInputServer();
			Dictionary<string, object> Tool = FindByName(RequiredArray(await Connection.CallAsync("tools/list", []), "tools"), "Times");
			Dictionary<string, object> Properties = RequiredDictionary(RequiredDictionary(Tool, "inputSchema"), "properties");
			Dictionary<string, object> Arguments = new()
			{
				{ "Duration", Duration },
				{ "Time", Time }
			};

			if (OptionalDuration is not null)
				Arguments["OptionalDuration"] = OptionalDuration;

			if (OptionalTime is not null)
				Arguments["OptionalTime"] = OptionalTime;

			// Clients check values using the schema, before they call the tool.

			foreach (KeyValuePair<string, object> Argument in Arguments)
			{
				Dictionary<string, object> Schema = RequiredDictionary(Properties, Argument.Key);

				Assert.AreEqual("string", Required<string>(Schema, "type"));
				Assert.IsTrue(Regex.IsMatch((string)Argument.Value, Required<string>(Schema, "pattern")), Argument.Key);
			}

			Dictionary<string, object> Result = await CallTool(Connection, "Times", Arguments);

			AssertMcpOperationSucceeded(Result);
			Assert.AreEqual(Expected, GetSingleTextContent(Result));
		}

		[TestMethod]
		[DataRow("1 month", "00:30")]
		[DataRow("1M", "00:30")]
		[DataRow("P99999999999Y", "00:30")]
		[DataRow("P1M", "half an hour")]
		public async Task Test_065_Invalid_Durations_And_Times(string Duration, string Time)
		{
			await using McpConnection Connection = await this.ConnectToInputServer();

			await AssertToolFails(Connection, "Times", new Dictionary<string, object>()
			{
				{ "Duration", Duration },
				{ "Time", Time }
			});
		}

		private static AuthenticationHeaderValue Basic(string UserName, string Password)
		{
			return new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.Latin1.GetBytes(UserName + ":" + Password)));
		}

		private static async Task<HttpStatusCode> SendRequest(string Method, Dictionary<string, object> Parameters,
			AuthenticationHeaderValue Authorization)
		{
			using HttpClient Client = new();
			using HttpRequestMessage Request = new(HttpMethod.Post, BaseUrl + FilesResource)
			{
				Content = new StringContent(JSON.Encode(new Dictionary<string, object>()
				{
					{ "jsonrpc", "2.0" },
					{ "id", 1 },
					{ "method", Method },
					{ "params", Parameters }
				}, false), Encoding.UTF8, "application/json")
			};

			Request.Headers.Authorization = Authorization;
			Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

			using HttpResponseMessage Response = await Client.SendAsync(Request);

			return Response.StatusCode;
		}

		private static async Task AssertForbidden(McpConnection Connection, string Method, Dictionary<string, object> Parameters)
		{
			JsonRpcHttpResponse Response = await Connection.CallRawAsync(Method, Parameters);
			Assert.AreEqual(HttpStatusCode.Forbidden, Response.StatusCode, Method + ": " + Response.Body);
		}

		private void RegisterAccounts(params Account[] Accounts)
		{
			this.environment.Register(new UsersAndAccounts(this, Accounts));
		}

		private static void AssertToolIsAvailable(bool Expected, Dictionary<string, object> ToolsListResult)
		{
			object[] Tools = RequiredArray(ToolsListResult, "tools");
			Assert.AreEqual(Expected, Array.Exists(Tools, (Tool) => Required<string>(Tool, "name") == "SearchFiles"));
		}

		private Task<McpConnection> ConnectToInputServer()
		{
			this.server.Register(new TestInputMcpServer(InputResource, this.xmlSnifferSet));
			return this.Connect(InputResource);
		}

		private Task<McpConnection> ConnectJoined(string AccessToken)
		{
			this.server.Register(new StdioMcpServer([this.eventLogServer, this.fileStorageServer], JoinedResource,
				"Joined", "Joined MCP Server", [], null, this.xmlSnifferSet));

			return Connect(JoinedResource, AccessToken, CreateElicitationCapabilities(true, true));
		}

		private string GetPublishedFileName(string LocalFileName)
		{
			return Path.Combine(this.fileStorageRoot, "Root", LocalFileName);
		}

		private static Task<Dictionary<string, object>> PublishTextFile(McpConnection Connection,
			string LocalFileName, string Content)
		{
			return CallTool(Connection, "PublishTextFile", new Dictionary<string, object>()
			{
				{ "LocalFileName", LocalFileName },
				{ "Content", Content },
				{ "AppendCrLf", false }
			});
		}

		private async Task AssertNotPublished(McpConnection Connection, string LocalFileName, string Content,
			string ExpectedError)
		{
			Dictionary<string, object> Result = await PublishTextFile(Connection, LocalFileName, Content);

			Assert.IsTrue(Result.TryGetValue("isError", out object IsError) && IsError is bool b && b,
				"File was published.");
			Assert.Contains(ExpectedError, GetSingleTextContent(Result));
			Assert.IsFalse(File.Exists(this.GetPublishedFileName(LocalFileName)));
		}

		private string WriteFile(string Contents, params string[] Path)
		{
			string FileName = System.IO.Path.Combine(this.fileStorageRoot, System.IO.Path.Combine(Path));

			Directory.CreateDirectory(System.IO.Path.GetDirectoryName(FileName));
			File.WriteAllText(FileName, Contents, Encoding.UTF8);

			return FileName;
		}

		private Task<McpConnection> ConnectToPublishServer()
		{
			return this.ConnectToPublishServer(PublishUserName);
		}

		private async Task<McpConnection> ConnectToPublishServer(string UserName)
		{
			this.WriteFile("Published.", "Root", "Page.txt");
			this.WriteFile("Published in subfolder.", "Root", "Sub folder", "Page.txt");

			// The root folder of the gateway ends with a directory separator character.

			this.publishServer = new PublishMcpServer(PublishResource,
				Path.Combine(this.fileStorageRoot, "Root") + Path.DirectorySeparatorChar, this.xmlSnifferSet);
			this.server.Register(this.publishServer);

			return await Connect(PublishResource, await Login(UserName, PublishPassword,
				PublishToolsScope + " " + PublishResourcesScope), []);
		}

		private static async Task<string[]> GetResourceUris(McpConnection Connection)
		{
			List<string> Result = [];
			Dictionary<string, object> Page = await Connection.CallAsync("resources/list", []);

			while (true)
			{
				foreach (object Item in RequiredArray(Page, "resources"))
					Result.Add(Required<string>(Item, "uri"));

				if (!Page.ContainsKey("nextCursor"))
					return [.. Result];

				Page = await Connection.CallAsync("resources/list", new Dictionary<string, object>()
				{
					{ "cursor", Required<string>(Page, "nextCursor") }
				});
			}
		}

		private static async Task<string> ReadTextResource(McpConnection Connection, string Uri)
		{
			Dictionary<string, object> Result = await Connection.CallAsync("resources/read",
				new Dictionary<string, object>() { { "uri", Uri } });

			object[] Contents = RequiredArray(Result, "contents");
			Assert.HasCount(1, Contents);

			return Required<string>(Contents[0], "text");
		}

		private async Task AssertNotReadable(McpConnection Connection, string Uri)
		{
			JsonRpcHttpResponse Response = await Connection.CallRawAsync("resources/read",
				new Dictionary<string, object>()
				{
					{ "uri", Uri.Replace("ROOT", this.fileStorageRoot.Replace(Path.DirectorySeparatorChar, '/')) }
				});

			Assert.DoesNotContain("Secret of other user.", Response.Body);
			Assert.AreEqual(HttpStatusCode.NotFound, Response.StatusCode, Response.Body);
		}

		private static Task<Dictionary<string, object>> CallTool(McpConnection Connection, string ToolName,
			Dictionary<string, object> Arguments)
		{
			return Connection.CallAsync("tools/call", new Dictionary<string, object>()
			{
				{ "name", ToolName },
				{ "arguments", Arguments }
			});
		}

		private static async Task AssertToolFails(McpConnection Connection, string ToolName,
			Dictionary<string, object> Arguments)
		{
			Dictionary<string, object> Result = await CallTool(Connection, ToolName, Arguments);

			Assert.IsTrue(Result.TryGetValue("isError", out object IsError) && IsError is bool b && b,
				ToolName + " did not fail.");
		}

		/// <summary>
		/// User with all privileges.
		/// </summary>
		private sealed class UserWithAllPrivileges(string UserName, string Password)
			: User(UserName, Password, []), IHasPrivileges
		{
			bool IHasPrivileges.HasPrivilege(string Privilege) => true;
		}

		/// <summary>
		/// User with all privileges, except the privileges to use the script functions Evaluate and Exp.
		/// </summary>
		private sealed class UserWithLimitedScript(string UserName, string Password)
			: User(UserName, Password, []), IHasPrivileges
		{
			bool IHasPrivileges.HasPrivilege(string Privilege)
			{
				return Privilege != "Script." + typeof(Script.Functions.Strings.Evaluate).FullName &&
					Privilege != "Script." + typeof(Script.Functions.Analytic.Exp).FullName;
			}
		}

		/// <summary>
		/// Account, whose name can be the same as the name of a user.
		/// </summary>
		private sealed class Account(string UserName, string[] Privileges) : IUserWithClaims
		{
			private readonly User user = new(UserName + AccountDomain, AccountPassword, Privileges);

			public bool Enabled { get; set; } = true;
			public string UserName { get; } = UserName;
			public string FederatedUserName => this.user.UserName;
			public string FriendlyName => this.UserName;
			public string PasswordHash => this.user.PasswordHash;
			public string PasswordHashType => this.user.PasswordHashType;
			public bool HasPrivilege(string Privilege) => this.user.HasPrivilege(Privilege);

			public Task<IEnumerable<KeyValuePair<string, object>>> CreateClaims(bool Encrypted)
			{
				return this.Enabled ? this.user.CreateClaims(Encrypted) : Task.FromResult<IEnumerable<KeyValuePair<string, object>>>(null);
			}

			public Task<string> CreateToken(JwtFactory Factory, bool Encrypted, params KeyValuePair<string, object>[] AdditionalClaims)
			{
				return this.Enabled ? this.user.CreateToken(Factory, Encrypted, AdditionalClaims) : Task.FromResult<string>(null);
			}
		}

		/// <summary>
		/// User source containing both users and accounts. Accounts are found using their names, or addresses.
		/// </summary>
		private sealed class UsersAndAccounts(IUserSource Users, Account[] Accounts) : IUserSource
		{
			public async Task<IUser> TryGetUser(string UserName)
			{
				return await Users.TryGetUser(UserName) ??
					Array.Find(Accounts, (Account) => Account.UserName == UserName || Account.FederatedUserName == UserName);
			}
		}

		/// <summary>
		/// Code blocks that evaluate script, as code blocks with 2D layouts do.
		/// </summary>
		public class CodeBlockWithScript : ICodeContent
		{
			public bool EvaluatesScript => true;
			public Grade Supports(string Language) => Language == "testscript" ? Grade.Excellent : Grade.NotAtAll;
			public void Register(MarkdownDocument Document) { }		// Do nothing.
		}

		private string ReadEditableFile()
		{
			return File.ReadAllText(Path.Combine(this.fileStorageRoot,
				TestUserName, "editable.txt"));
		}

		private static Task<Dictionary<string, object>> CallEditFile(McpConnection Connection,
			bool Sensitive)
		{
			return Connection.CallAsync("tools/call",
				new Dictionary<string, object>()
				{
					{ "name", "EditFile" },
					{ "arguments", new Dictionary<string, object>()
						{
							{ "LocalFileName", "editable.txt" },
							{ "Sensitive", Sensitive }
						}
					}
				});
		}

		private Task<McpConnection> Connect(string Resource)
		{
			return Connect(Resource, this.accessToken,
				CreateElicitationCapabilities(true, true));
		}

		private static Task<McpConnection> Connect(string Resource, string AccessToken,
			Dictionary<string, object> Capabilities)
		{
			return McpConnection.CreateAsync(BaseUrl + Resource, AccessToken,
				ProtocolVersion, Capabilities);
		}

		private static Dictionary<string, object> CreateElicitationCapabilities(bool Form,
			bool Url)
		{
			Dictionary<string, object> Elicitation = [];

			if (Form)
				Elicitation["form"] = new Dictionary<string, object>();

			if (Url)
				Elicitation["url"] = new Dictionary<string, object>();

			return new Dictionary<string, object>()
			{
				{ "elicitation", Elicitation }
			};
		}

		private static Task<string> Login(string Scope)
		{
			return Login(TestUserName, TestPassword, Scope);
		}

		private static async Task<string> Login(string UserName, string Password,
			string Scope)
		{
			Dictionary<string, string> Request = new()
			{
				{ "grant_type", "password" },
				{ "username", UserName },
				{ "password", Password }
			};

			if (!string.IsNullOrEmpty(Scope))
				Request["scope"] = Scope;

			ContentResponse TokenResponse = await InternetContent.PostAsync(
				new Uri(BaseUrl + OAuthTokenResource.DefaultResourcePath), Request);

			TokenResponse.AssertOk();
			object Parsed = JSON.Parse(Encoding.UTF8.GetString(TokenResponse.Encoded));
			Assert.AreEqual("Bearer", Required<string>(Parsed, "token_type"));
			string AccessToken = Required<string>(Parsed, "access_token");
			Assert.IsFalse(string.IsNullOrEmpty(AccessToken));
			return AccessToken;
		}

		private static void AssertMcpOperationSucceeded(Dictionary<string, object> Result)
		{
			if (Result.TryGetValue("isError", out object IsError) &&
				IsError is bool Error && Error)
			{
				Assert.Fail(GetSingleTextContent(Result));
			}
		}

		private static string GetSingleTextContent(Dictionary<string, object> Result)
		{
			object[] Content = RequiredArray(Result, "content");
			Assert.HasCount(1, Content);
			return GetTextBlock(AsDictionary(Content[0], "content[0]"));
		}

		private static string GetTextBlock(Dictionary<string, object> Content)
		{
			Assert.AreEqual("text", Required<string>(Content, "type"));
			return Required<string>(Content, "text");
		}

		private static Dictionary<string, object> FindByName(object[] Items, string Name)
		{
			foreach (object Item in Items)
			{
				Dictionary<string, object> Dictionary = AsDictionary(Item, Name);
				if (Dictionary.TryGetValue("name", out object Value) &&
					Value is string s && s == Name)
				{
					return Dictionary;
				}
			}

			Assert.Fail("Item not found: " + Name);
			return null;
		}

		private static void AssertUniqueNames(int ExpectedCount, params object[][] Pages)
		{
			HashSet<string> Names = [];

			foreach (object[] Page in Pages)
			{
				foreach (object Item in Page)
				{
					Dictionary<string, object> Dictionary = AsDictionary(Item, "paged item");
					string Name = Required<string>(Dictionary, "name");
					Assert.IsTrue(Names.Add(Name), "Duplicate item returned across pages: " + Name);
				}
			}

			Assert.HasCount(ExpectedCount, Names);
		}

		private static void AssertArrayContains(object[] Values, string Expected)
		{
			foreach (object Value in Values)
			{
				if (Expected == Value?.ToString())
					return;
			}

			Assert.Fail("Expected array to contain: " + Expected);
		}

		private static void AssertHeaderContains(Dictionary<string, string[]> Headers,
			string HeaderName, string ExpectedText)
		{
			Assert.IsTrue(Headers.TryGetValue(HeaderName, out string[] Values),
				"Missing HTTP header: " + HeaderName);

			foreach (string Value in Values)
			{
				if (Value.Contains(ExpectedText, StringComparison.OrdinalIgnoreCase))
					return;
			}

			Assert.Fail("Expected " + HeaderName + " to contain: " + ExpectedText);
		}

		private static string ExtractHiddenInput(string Html, string Name)
		{
			Match Match = Regex.Match(Html,
				"<input[^>]*name=[\\\"']" + Regex.Escape(Name) +
				"[\\\"'][^>]*value=[\\\"']([^\\\"']*)[\\\"'][^>]*>",
				RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

			Assert.IsTrue(Match.Success, "Hidden input not found: " + Name);
			return WebUtility.HtmlDecode(Match.Groups[1].Value);
		}

		private static Dictionary<string, object> RequiredDictionary(object Dictionary,
			string Key)
		{
			return AsDictionary(Required<object>(Dictionary, Key), Key);
		}

		private static Dictionary<string, object> AsDictionary(object Value, string Name)
		{
			if (Value is Dictionary<string, object> Dictionary)
				return Dictionary;

			if (Value is IDictionary<string, object> Interface)
				return new Dictionary<string, object>(Interface);

			throw new Exception("Expected JSON object: " + Name + " (" +
				(Value?.GetType().FullName ?? "null") + ")");
		}

		private static object[] RequiredArray(object Dictionary, string Key)
		{
			object Value = Required<object>(Dictionary, Key);

			if (Value is object[] ObjectArray)
				return ObjectArray;

			if (Value is Array Array)
			{
				object[] Result = new object[Array.Length];
				Array.CopyTo(Result, 0);
				return Result;
			}

			if (Value is IEnumerable Enumerable && Value is not string)
			{
				List<object> Result = [];
				foreach (object Item in Enumerable)
					Result.Add(Item);
				return [.. Result];
			}

			throw new Exception("Expected JSON array: " + Key + " (" +
				Value.GetType().FullName + ")");
		}

		private static T Required<T>(object Dictionary, string Key)
		{
			object Result;

			if (Dictionary is IDictionary<string, object> Typed &&
				Typed.TryGetValue(Key, out object GenericValue))
			{
				Result = GenericValue;
			}
			else if (Dictionary is IDictionary Untyped && Untyped.Contains(Key))
				Result = Untyped[Key];
			else
				throw new Exception("Expected JSON object to contain key: " + Key);

			if (Result is null)
				throw new Exception("Property value is null: " + Key);

			if (Result is T TypedResult)
				return TypedResult;

			if (typeof(T) == typeof(object))
				return (T)Result;

			try
			{
				return (T)Convert.ChangeType(Result, typeof(T));
			}
			catch (Exception ex)
			{
				throw new Exception("Property value not of expected type: " + Key +
					" (" + Result.GetType().FullName + ")", ex);
			}
		}

		private sealed class JsonRpcHttpResponse
		{
			public HttpStatusCode StatusCode;
			public string Body;
			public Dictionary<string, string[]> Headers;
			public Dictionary<string, object> Json;
		}

		private sealed class HtmlFormResponse
		{
			public HttpStatusCode StatusCode;
			public string Body;
			public Dictionary<string, string[]> Headers;
		}

		private sealed class McpConnection : IAsyncDisposable
		{
			private readonly HttpClient client;
			private readonly string endpoint;
			private readonly string protocolVersion;
			private int nextId = 1;
			private bool disposed;

			private McpConnection(string Endpoint, string AccessToken,
				string ProtocolVersion)
			{
				this.endpoint = Endpoint;
				this.AccessToken = AccessToken;
				this.protocolVersion = ProtocolVersion;
				this.client = new HttpClient()
				{
					Timeout = Timeout.InfiniteTimeSpan
				};
			}

			public string AccessToken { get; set; }
			public string SessionId { get; private set; }
			public Dictionary<string, object> InitializeResult { get; private set; }

			public static async Task<McpConnection> CreateAsync(string Endpoint,
				string AccessToken, string ProtocolVersion,
				Dictionary<string, object> Capabilities)
			{
				McpConnection Result = new(Endpoint, AccessToken, ProtocolVersion);
				await Result.Initialize(Capabilities);
				return Result;
			}

			private async Task Initialize(Dictionary<string, object> Capabilities)
			{
				int Id = this.NextId();
				JsonRpcHttpResponse Response = await this.SendJsonAsync(
					new Dictionary<string, object>()
					{
						{ "jsonrpc", "2.0" },
						{ "id", Id },
						{ "method", "initialize" },
						{ "params", new Dictionary<string, object>()
							{
								{ "protocolVersion", this.protocolVersion },
								{ "capabilities", Capabilities },
								{ "clientInfo", new Dictionary<string, object>()
									{
										{ "name", "Waher.Networking.HTTP.Test" },
										{ "title", "MCP Unit Tests" },
										{ "version", "1.0" }
									}
								}
							}
						}
					}, false);

				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode, Response.Body);
				Assert.IsNotNull(Response.Json, Response.Body);
				Assert.AreEqual("2.0", Required<string>(Response.Json, "jsonrpc"));
				Assert.AreEqual(Id, Convert.ToInt32(Required<object>(Response.Json, "id")));
				Assert.IsFalse(Response.Json.ContainsKey("error"), Response.Body);
				this.InitializeResult = RequiredDictionary(Response.Json, "result");

				Assert.IsTrue(Response.Headers.TryGetValue("MCP-Session-Id",
					out string[] SessionHeaders), "Missing MCP-Session-Id response header.");
				Assert.HasCount(1, SessionHeaders);
				this.SessionId = SessionHeaders[0];
				Assert.IsFalse(string.IsNullOrEmpty(this.SessionId));

				JsonRpcHttpResponse Initialized = await this.SendJsonAsync(
					new Dictionary<string, object>()
					{
						{ "jsonrpc", "2.0" },
						{ "method", "notifications/initialized" }
					}, true);

				Assert.AreEqual(HttpStatusCode.Accepted, Initialized.StatusCode,
					Initialized.Body);
			}

			public async Task<Dictionary<string, object>> CallAsync(string Method,
				Dictionary<string, object> Parameters)
			{
				JsonRpcHttpResponse Response = await this.CallRawAsync(Method, Parameters);
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode, Response.Body);
				Assert.IsNotNull(Response.Json, Response.Body);
				Assert.AreEqual("2.0", Required<string>(Response.Json, "jsonrpc"));
				Assert.IsFalse(Response.Json.ContainsKey("error"), Response.Body);
				return RequiredDictionary(Response.Json, "result");
			}

			public Task<JsonRpcHttpResponse> CallRawAsync(string Method,
				Dictionary<string, object> Parameters)
			{
				return this.CallRawAsync(Method, Parameters, true);
			}

			public Task<JsonRpcHttpResponse> CallRawAsync(string Method,
				Dictionary<string, object> Parameters, bool IncludeSession)
			{
				return this.SendJsonAsync(new Dictionary<string, object>()
				{
					{ "jsonrpc", "2.0" },
					{ "id", this.NextId() },
					{ "method", Method },
					{ "params", Parameters }
				}, IncludeSession);
			}

			public Task<JsonRpcHttpResponse> PostClientResponseAsync(object Id, string ResponseType,
				Dictionary<string, object> Response)
			{
				return this.SendJsonAsync(new Dictionary<string, object>()
				{
					{ "jsonrpc", "2.0" },
					{ "id", Id },
					{ ResponseType, Response }
				}, true);
			}

			public Task PostClientResultAsync(object Id, Dictionary<string, object> Result)
			{
				return this.PostAcceptedClientResponseAsync(Id, "result", Result);
			}

			public async Task PostAcceptedClientResponseAsync(object Id, string ResponseType,
				Dictionary<string, object> Response)
			{
				// If the server accepts a response, it must return 202 Accepted with no body.
				// Reference: https://modelcontextprotocol.io/specification/2025-11-25/basic/transports

				JsonRpcHttpResponse Acknowledgement = await this.PostClientResponseAsync(Id, ResponseType, Response);

				Assert.AreEqual(HttpStatusCode.Accepted, Acknowledgement.StatusCode, Acknowledgement.Body);
				Assert.IsTrue(string.IsNullOrEmpty(Acknowledgement.Body), Acknowledgement.Body);
			}

			public Task<SseConnection> OpenSseAsync()
			{
				return this.OpenSseAsync(HttpVersion.Version11);
			}

			public async Task<SseConnection> OpenSseAsync(Version Version)
			{
				HttpRequestMessage Request = new(HttpMethod.Get, this.endpoint)
				{
					Version = Version,
					VersionPolicy = HttpVersionPolicy.RequestVersionExact
				};

				this.SetCommonHeaders(Request, true);
				Request.Headers.Accept.Clear();
				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));

				using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(15));
				HttpResponseMessage Response = await this.client.SendAsync(Request,
					HttpCompletionOption.ResponseHeadersRead, Timeout.Token);
				if (Response.StatusCode != HttpStatusCode.OK)
				{
					HttpStatusCode StatusCode = Response.StatusCode;
					string Body = await Response.Content.ReadAsStringAsync(Timeout.Token);
					Request.Dispose();
					Response.Dispose();
					Assert.Fail("Unable to open SSE stream: " + StatusCode + ": " + Body);
				}

				Assert.AreEqual("text/event-stream",
					Response.Content.Headers.ContentType?.MediaType);
				Stream Stream = await Response.Content.ReadAsStreamAsync(Timeout.Token);
				SseConnection Result = new(Request, Response, Stream);
				await Result.WaitUntilOpenAsync();

				return Result;
			}

			public async Task<HtmlFormResponse> GetInputFormAsync(string Url)
			{
				using HttpRequestMessage Request = new(HttpMethod.Get, Url);
				this.SetCommonHeaders(Request, true);
				Request.Headers.Accept.Clear();
				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));

				using HttpResponseMessage Response = await this.client.SendAsync(Request);
				string Body = await Response.Content.ReadAsStringAsync();
				return new HtmlFormResponse()
				{
					StatusCode = Response.StatusCode,
					Body = Body,
					Headers = GetHeaders(Response)
				};
			}

			public async Task PostInputFormAsync(string Url, string ParametersToken,
				bool Accept, Dictionary<string, string> Fields)
			{
				using MultipartFormDataContent Content = [];
				Content.Add(new StringContent(ParametersToken), "_p_");
				Content.Add(new StringContent(Accept ? "true" : "false"), "_r_");

				foreach (KeyValuePair<string, string> Field in Fields)
					Content.Add(new StringContent(Field.Value ?? string.Empty), Field.Key);

				foreach (HttpContent Field in Content)
					Field.Headers.ContentType = null;   // Browsers only specify the name.

				using HttpRequestMessage Request = new(HttpMethod.Post, Url)
				{
					Content = Content
				};
				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));
				this.SetCommonHeaders(Request, true);

				using HttpResponseMessage Response = await this.client.SendAsync(Request);
				string Body = await Response.Content.ReadAsStringAsync();
				Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode, Body);
			}

			private async Task<JsonRpcHttpResponse> SendJsonAsync(
				Dictionary<string, object> Payload, bool IncludeSession)
			{
				using HttpRequestMessage Request = new(HttpMethod.Post,
					this.endpoint)
				{
					Content = new StringContent(JSON.Encode(Payload, false), Encoding.UTF8,
						"application/json")
				};
				this.SetCommonHeaders(Request, IncludeSession);

				using HttpResponseMessage Response = await this.client.SendAsync(Request,
					HttpCompletionOption.ResponseContentRead, CancellationToken.None);
				string Body = await Response.Content.ReadAsStringAsync();
				Dictionary<string, object> Json = null;

				if (!string.IsNullOrWhiteSpace(Body))
				{
					try
					{
						object Parsed = JSON.Parse(Body);
						if (Parsed is Dictionary<string, object> ParsedDictionary)
							Json = ParsedDictionary;
					}
					catch
					{
						// Error responses are not required to contain a JSON body.
					}
				}

				return new JsonRpcHttpResponse()
				{
					StatusCode = Response.StatusCode,
					Body = Body,
					Headers = GetHeaders(Response),
					Json = Json
				};
			}

			private void SetCommonHeaders(HttpRequestMessage Request, bool IncludeSession)
			{
				Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",
					this.AccessToken);
				Request.Headers.TryAddWithoutValidation("MCP-Protocol-Version",
					this.protocolVersion);

				if (IncludeSession)
				{
					Request.Headers.TryAddWithoutValidation("MCP-Session-Id",
						this.SessionId);
				}

				if (Request.Headers.Accept.Count == 0)
				{
					Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
					Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
				}
			}

			private static Dictionary<string, string[]> GetHeaders(HttpResponseMessage Response)
			{
				Dictionary<string, string[]> Result = new(StringComparer.OrdinalIgnoreCase);

				foreach (KeyValuePair<string, IEnumerable<string>> Header in Response.Headers)
					Result[Header.Key] = ToArray(Header.Value);

				foreach (KeyValuePair<string, IEnumerable<string>> Header in Response.Content.Headers)
					Result[Header.Key] = ToArray(Header.Value);

				return Result;
			}

			private static string[] ToArray(IEnumerable<string> Values)
			{
				List<string> Result = [];
				foreach (string Value in Values)
					Result.Add(Value);
				return [.. Result];
			}

			private int NextId()
			{
				return Interlocked.Increment(ref this.nextId);
			}

			public async ValueTask DisposeAsync()
			{
				if (this.disposed)
					return;

				this.disposed = true;

				if (!string.IsNullOrEmpty(this.SessionId))
				{
					try
					{
						using HttpRequestMessage Request = new(HttpMethod.Delete,
							this.endpoint);
						this.SetCommonHeaders(Request, true);
						using HttpResponseMessage Response = await this.client.SendAsync(Request);
					}
					catch
					{
						// Cleanup must not mask the test result.
					}
				}

				this.client.Dispose();
			}
		}

		private sealed class SseConnection(HttpRequestMessage Request, 
			HttpResponseMessage Response, Stream Stream) : IAsyncDisposable
		{
			private readonly HttpRequestMessage request = Request;
			private readonly HttpResponseMessage response = Response;
			private readonly StreamReader reader = new(Stream, Encoding.UTF8, true, 4096, false);
			private bool disposed;

			public async Task WaitUntilOpenAsync()
			{
				using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(15));

				while (true)
				{
					string Line = await this.reader.ReadLineAsync(Timeout.Token)
						?? throw new EndOfStreamException(
							"The MCP SSE stream was closed before initialization.");
					if (Line.Length > 0 && Line[0] == ':')
					{
						// The server registers the SSE subscription immediately after
						// flushing this initial comment. Yield briefly so the request that
						// triggers elicitation cannot overtake that registration.
						await Task.Delay(50, Timeout.Token);
						return;
					}
				}
			}

			public async Task<Dictionary<string, object>> WaitForMethodAsync(string Method)
			{
				using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(15));

				while (true)
				{
					Dictionary<string, object> Message = await this.ReadJsonMessageAsync(Timeout.Token);
					if (Message.TryGetValue("method", out object Value) &&
						Value is string s && s == Method)
					{
						return Message;
					}
				}
			}

			public async Task<Dictionary<string, object>> WaitForMessageAsync()
			{
				using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(15));
				return await this.ReadJsonMessageAsync(Timeout.Token);
			}

			private async Task<Dictionary<string, object>> ReadJsonMessageAsync(
				CancellationToken CancellationToken)
			{
				StringBuilder Data = new();

				while (true)
				{
					string Line = await this.reader.ReadLineAsync(CancellationToken)
						?? throw new EndOfStreamException("The MCP SSE stream was closed.");

					if (Line.Length == 0)
					{
						if (Data.Length == 0)
							continue;

						object Parsed = JSON.Parse(Data.ToString());
						return AsDictionary(Parsed, "SSE data");
					}

					if (Line[0] == ':')
						continue;

					if (Line.StartsWith("data:", StringComparison.Ordinal))
					{
						if (Data.Length > 0)
							Data.AppendLine();

						string Value = Line[5..];
						if (Value.StartsWith(' '))
							Value = Value[1..];

						Data.Append(Value);
					}
				}
			}

			public ValueTask DisposeAsync()
			{
				if (!this.disposed)
				{
					this.disposed = true;
					this.reader.Dispose();
					this.response.Dispose();
					this.request.Dispose();
				}

				return ValueTask.CompletedTask;
			}
		}

		/// <summary>
		/// Server without scopes, used to test interaction with the user.
		/// </summary>
		private sealed class TestInputMcpServer(string ResourceName, ISnifferSet SnifferSet)
			: HttpMcpServerResource(ResourceName, "Input", "Input", "1.0", "Synthetic server used to test user input.",
				[], null, string.Empty, SnifferSet)
		{
			private class CheckboxInput
			{
				[McpParameter("Checked field", "Checked when form is presented.")]
				public bool CheckedField = true;

				[McpParameter("Checked property", "Checked when form is presented.")]
				public bool CheckedProperty { get; set; } = true;

				[McpParameter("Cleared field", "Cleared when form is presented.")]
				public bool ClearedField = false;

				[McpParameter("Answer", "Without default value.")]
				public bool? Answer = null;
			}

			[McpServerTool("Checkboxes", "Synthetic tool used to test checkboxes.", "", false, false, true, false)]
			[return: McpParameter("Result", "Names of boxes checked.")]
			public async Task<string> Checkboxes(IJsonRpcCall Call)
			{
				CheckboxInput Input = new();
				Session Session = await this.TryGetMcpSession(Call);

				if (!(await this.ElicitUserInput(Call, "Check boxes.", Input, true, Session, 5000) ?? false))
					throw new Exception("No input.");

				return (Input.CheckedField ? "CheckedField, " : string.Empty) +
					(Input.CheckedProperty ? "CheckedProperty, " : string.Empty) +
					(Input.ClearedField ? "ClearedField, " : string.Empty) +
					"Answer: " + (Input.Answer.HasValue ? CommonTypes.Encode(Input.Answer.Value) : "null");
			}

			[McpServerTool("Open Page", "Synthetic tool used to test opening pages.", "", false, false, true, false)]
			[return: McpParameter("Result", "Result of operation.")]
			public async Task<string> OpenPage(IJsonRpcCall Call)
			{
				Session Session = await this.TryGetMcpSession(Call);

				if (!await this.ElicitOpenUrl(Call, "Open page.", "https://example.com/Page", Session))
					throw new Exception("Page not opened.");

				return "Page opened.";
			}

			[McpServerTool("Times", "Synthetic tool used to test durations and time spans.", "", false, false, true, false)]
			[return: McpParameter("Result", "Values received.")]
			public static string Times(
				[McpParameter("Duration", "A duration.")]
				Duration Duration,

				[McpParameter("Time", "A time.")]
				TimeSpan Time,

				[McpParameter("Optional duration", "An optional duration.")]
				Duration? OptionalDuration = null,

				[McpParameter("Optional time", "An optional time.")]
				TimeSpan? OptionalTime = null)
			{
				return Duration + ", " + Time + ", " + (OptionalDuration?.ToString() ?? "null") + ", " + (OptionalTime?.ToString() ?? "null");
			}
		}

		/// <summary>
		/// Adds enough deterministic tools and prompts to the Event Log server to exercise
		/// the fixed 20-item cursor page size while retaining the real Event Log methods.
		/// </summary>
		private sealed class TestEventLogMcpServer(string ResourceName, 
			ISnifferSet SnifferSet) : EventLogMcpServer(ResourceName, SnifferSet)
		{
			[McpServerTool("Cursor Tool 01", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool01()
			{
			}

			[McpServerTool("Cursor Tool 02", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool02()
			{
			}

			[McpServerTool("Cursor Tool 03", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool03()
			{
			}

			[McpServerTool("Cursor Tool 04", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool04()
			{
			}

			[McpServerTool("Cursor Tool 05", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool05()
			{
			}

			[McpServerTool("Cursor Tool 06", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool06()
			{
			}

			[McpServerTool("Cursor Tool 07", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool07()
			{
			}

			[McpServerTool("Cursor Tool 08", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool08()
			{
			}

			[McpServerTool("Cursor Tool 09", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool09()
			{
			}

			[McpServerTool("Cursor Tool 10", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool10()
			{
			}

			[McpServerTool("Cursor Tool 11", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool11()
			{
			}

			[McpServerTool("Cursor Tool 12", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool12()
			{
			}

			[McpServerTool("Cursor Tool 13", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool13()
			{
			}

			[McpServerTool("Cursor Tool 14", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool14()
			{
			}

			[McpServerTool("Cursor Tool 15", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool15()
			{
			}

			[McpServerTool("Cursor Tool 16", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool16()
			{
			}

			[McpServerTool("Cursor Tool 17", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool17()
			{
			}

			[McpServerTool("Cursor Tool 18", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool18()
			{
			}

			[McpServerTool("Cursor Tool 19", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool19()
			{
			}

			[McpServerTool("Cursor Tool 20", "Synthetic tool used to test MCP cursor pagination.", "", false, false, true, false)]
			public static void ZCursorTool20()
			{
			}

			[McpServerPrompt("Cursor Prompt 01", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt01()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 01.");
			}

			[McpServerPrompt("Cursor Prompt 02", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt02()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 02.");
			}

			[McpServerPrompt("Cursor Prompt 03", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt03()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 03.");
			}

			[McpServerPrompt("Cursor Prompt 04", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt04()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 04.");
			}

			[McpServerPrompt("Cursor Prompt 05", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt05()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 05.");
			}

			[McpServerPrompt("Cursor Prompt 06", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt06()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 06.");
			}

			[McpServerPrompt("Cursor Prompt 07", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt07()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 07.");
			}

			[McpServerPrompt("Cursor Prompt 08", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt08()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 08.");
			}

			[McpServerPrompt("Cursor Prompt 09", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt09()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 09.");
			}

			[McpServerPrompt("Cursor Prompt 10", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt10()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 10.");
			}

			[McpServerPrompt("Cursor Prompt 11", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt11()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 11.");
			}

			[McpServerPrompt("Cursor Prompt 12", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt12()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 12.");
			}

			[McpServerPrompt("Cursor Prompt 13", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt13()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 13.");
			}

			[McpServerPrompt("Cursor Prompt 14", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt14()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 14.");
			}

			[McpServerPrompt("Cursor Prompt 15", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt15()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 15.");
			}

			[McpServerPrompt("Cursor Prompt 16", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt16()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 16.");
			}

			[McpServerPrompt("Cursor Prompt 17", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt17()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 17.");
			}

			[McpServerPrompt("Cursor Prompt 18", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt18()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 18.");
			}

			[McpServerPrompt("Cursor Prompt 19", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt19()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 19.");
			}

			[McpServerPrompt("Cursor Prompt 20", "Synthetic prompt used to test MCP cursor pagination.", "")]
			public static PromptMessage ZCursorPrompt20()
			{
				return new PromptMessage(McpRole.User, "Cursor prompt 20.");
			}

		}
	}
}
