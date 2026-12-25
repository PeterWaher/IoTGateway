using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Mcp.Models.Model;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.OAuth;
using Waher.Runtime.Inventory;
using Waher.Security;
using Waher.Security.JWT;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests of MCP servers that are defined in model files, and of the descriptions of tools and prompts that are sent to clients.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class McpModelTests : IUserSource, IDisposable
	{
		private const string BaseUrl = "http://localhost:8081";
		private const string ModelResource = "/MCP/Model";
		private const string TypesResource = "/MCP/Types";
		private const string ProtocolVersion = "2025-11-25";
		private const string UserName = "User";
		private const string RestrictedUserName = "RestrictedUser";
		private const string Password = "Password";
		private const string Scope = "MCP:Model:Tools MCP:Model:Prompts";
		private const string RestrictedPrivilege = "Test.Restricted";

		private const string Model = """
			<?xml version="1.0" encoding="utf-8" ?>
			<McpServer xmlns="http://waher.se/Schema/McpServer.xsd" resourceName="/MCP/Model" scopeRoot="MCP:Model">
				<Name>Model</Name>
				<Title>Test Model</Title>
				<Version>1.0</Version>
				<Description>MCP server defined in a model file.</Description>
				<Instructions>Used by unit tests.</Instructions>
				<Tool name="Repeat" title="Repeat" description="Repeats a text." canModifyEnvironment="false" canDestroyEnvironment="false"
					  idempotent="true" openWorldAccess="false">
					<Input>
						<StringArgument name="Text" title="Text" description="Text to repeat."/>
						<IntegerArgument name="Count" title="Count" description="Number of times." default="2"/>
					</Input>
					<OnExecute sessionVariable="Session" userVariable="User" callVariable="Call" requestVariable="Request"
							   responseVariable="Response" metaDataVariable="MetaData" idVariable="Id"><![CDATA[
						Result:="";
						N:=Count+0;
						i:=0;
						while i<N do (Result+=Text;i++);
						UserName:=User.UserName;
						Method:=Request.Header.Method;
						HasCall:=Call!=null;
						HasSession:=Session!=null;
						HasResponse:=Response!=null;
						Extra:=MetaData=null?"":MetaData["Extra"];
					]]></OnExecute>
					<Output title="Result" description="Result of operation.">
						<Property name="Result" variable="Result" title="Result" description="Repeated text."/>
						<Property name="UserName" variable="UserName" title="User" description="Name of user."/>
						<Property name="Method" variable="Method" title="Method" description="HTTP method."/>
						<Property name="Id" variable="Id" title="ID" description="ID of request."/>
						<Property name="HasCall" variable="HasCall" title="Call" description="If the call is available."/>
						<Property name="HasSession" variable="HasSession" title="Session" description="If the session is available."/>
						<Property name="HasResponse" variable="HasResponse" title="Response" description="If the response is available."/>
						<Property name="Extra" variable="Extra" title="Extra" description="Value from the meta-data."/>
					</Output>
				</Tool>
				<Tool name="Restricted" title="Restricted" description="Requires a privilege." canModifyEnvironment="false"
					  canDestroyEnvironment="false" idempotent="true" openWorldAccess="false">
					<RequiredPrivilege>Test.Restricted</RequiredPrivilege>
					<Input/>
					<OnExecute>Result:="OK"</OnExecute>
					<Output title="Result" description="Result of operation.">
						<Property name="Result" variable="Result" title="Result" description="Result."/>
					</Output>
				</Tool>
				<Prompt name="Greeting" title="Greeting" description="Greets somebody.">
					<Input>
						<StringArgument name="Name" title="Name" description="Name to greet."/>
					</Input>
					<PromptMessage role="User">
						<OnExecute userVariable="User" requestVariable="Request" idVariable="Id"><![CDATA[
							Type:="text";
							Text:="Greetings to "+Name+", from "+User.UserName+", using "+Request.Header.Method+" "+Id;
						]]></OnExecute>
						<Output title="Result" description="Message.">
							<Property name="type" variable="Type" title="Type" description="Type of message."/>
							<Property name="text" variable="Text" title="Text" description="Text of message."/>
						</Output>
					</PromptMessage>
				</Prompt>
				<Prompt name="RestrictedGreeting" title="Restricted greeting" description="Requires a privilege.">
					<RequiredPrivilege>Test.Restricted</RequiredPrivilege>
					<Input/>
					<PromptMessage role="Assistant">
						<OnExecute><![CDATA[
							Type:="text";
							Text:="OK";
						]]></OnExecute>
						<Output title="Result" description="Message.">
							<Property name="type" variable="Type" title="Type" description="Type of message."/>
							<Property name="text" variable="Text" title="Text" description="Text of message."/>
						</Output>
					</PromptMessage>
				</Prompt>
			</McpServer>
			""";

		private readonly Dictionary<string, User> users = [];
		private HttpServer server;
		private JwtFactory jwtFactory;
		private OAuth2Environment environment;
		private McpServerModel model;
		private string modelFileName;
		private int lastId = 0;

		[TestInitialize]
		public async Task TestInitialize()
		{
			string Prefix = OAuthResource.OAuthScopePrivilegePrefix;

			this.users[UserName] = new User(UserName, Password,
				[Prefix + "MCP.Model.Tools", Prefix + "MCP.Model.Prompts", RestrictedPrivilege]);
			this.users[RestrictedUserName] = new User(RestrictedUserName, Password,
				[Prefix + "MCP.Model.Tools", Prefix + "MCP.Model.Prompts"]);

			this.jwtFactory = JwtFactory.CreateHmacSha256(BaseUrl);
			this.server = new HttpServer(8081);

			this.environment = new OAuth2Environment();
			this.environment.Register(this.jwtFactory);
			this.environment.Register(this);

			Types.SetModuleParameter("JWT", this.jwtFactory);
			Types.SetModuleParameter("Users", this);
			Types.SetModuleParameter("Domain", "localhost");
			Types.SetModuleParameter("Realm", "TestServer");
			Types.SetModuleParameter("HTTP", this.server);
			Types.SetModuleParameter("OAUTH2", this.environment);

			this.server.Register(new OAuthTokenResource(this.environment));

			this.modelFileName = Path.Combine(Path.GetTempPath(), "Waher.Mcp.Tests." + Guid.NewGuid().ToString("N") + ".mcp");
			await File.WriteAllTextAsync(this.modelFileName, Model, Encoding.UTF8);

			this.model = await McpServerModel.Create(this.modelFileName, this.server, null);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.model?.Dispose();
			this.model = null;

			if (this.server is not null)
			{
				await this.server.DisposeAsync();
				this.server = null;
			}

			this.environment?.Dispose();
			this.environment = null;

			this.jwtFactory?.Dispose();
			this.jwtFactory = null;

			if (File.Exists(this.modelFileName))
				File.Delete(this.modelFileName);
		}

		public bool Disposed => true;   // Will make it possible to re-register Users module parameter.
		public void Dispose() { }       // Do nothing by default.

		public Task<IUser> TryGetUser(string UserName)
		{
			return Task.FromResult<IUser>(this.users.TryGetValue(UserName, out User User) ? User : null);
		}

		[TestMethod]
		public async Task McpModels_Test_01_ListTools()
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.Call("tools/list", []);
			Dictionary<string, object> Tool = Find(Result["tools"], "Repeat");
			Dictionary<string, object> Schema = ToDictionary(Tool["inputSchema"]);

			// Values provided by the server, for instance the HTTP request, must not be described to the client.

			CollectionAssert.AreEquivalent(new string[] { "Text", "Count" }, Names(Schema["properties"]));
			CollectionAssert.AreEquivalent(new object[] { "Text" }, ToArray(Schema["required"]));

			Dictionary<string, object> Properties = ToDictionary(Schema["properties"]);
			Assert.AreEqual("string", ToDictionary(Properties["Text"])["type"]);
			Assert.AreEqual("integer", ToDictionary(Properties["Count"])["type"]);
			Assert.AreEqual(2, ToDictionary(Properties["Count"])["default"]);
		}

		[TestMethod]
		public async Task McpModels_Test_02_ListPrompts()
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.Call("prompts/list", []);
			Dictionary<string, object> Prompt = Find(Result["prompts"], "Greeting");
			object[] Arguments = ToArray(Prompt["arguments"]);

			Assert.HasCount(1, Arguments);
			Assert.AreEqual("Name", ToDictionary(Arguments[0])["name"]);
		}

		[TestMethod]
		public async Task McpModels_Test_03_CallTool()
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.CallTool("Repeat",
				new Dictionary<string, object>()
				{
					{ "Text", "Abc" },
					{ "Count", 3 }
				});

			Assert.AreEqual("AbcAbcAbc", Result["Result"]);
			Assert.AreEqual(UserName, Result["UserName"]);
			Assert.AreEqual("POST", Result["Method"]);
			Assert.AreEqual(this.lastId.ToString(), Result["Id"].ToString());
			Assert.IsTrue((bool)Result["HasCall"]);
			Assert.IsTrue((bool)Result["HasSession"]);
			Assert.IsTrue((bool)Result["HasResponse"]);
		}

		[TestMethod]
		public async Task McpModels_Test_04_CallTool_DefaultValue()
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.CallTool("Repeat",
				new Dictionary<string, object>()
				{
					{ "Text", "Abc" }
				});

			Assert.AreEqual("AbcAbc", Result["Result"]);
		}

		[TestMethod]
		[DataRow("HttpRequest")]
		[DataRow("HttpResponse")]
		[DataRow("JsonRpcCall")]
		[DataRow("JsonRpcId")]
		[DataRow("JsonRpcMetaData")]
		public async Task McpModels_Test_05_ServerValuesCannotBeSetByClient(string ArgumentName)
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.Call("tools/call", new Dictionary<string, object>()
			{
				{ "name", "Repeat" },
				{ "arguments", new Dictionary<string, object>()
					{
						{ "Text", "Abc" },
						{ ArgumentName, new Dictionary<string, object>()
							{
								{ "Extra", "From client" }
							}
						}
					}
				}
			});

			if (Result.TryGetValue("isError", out object Obj) && Obj is bool IsError && IsError)
				return;     // Refused by server.

			Result = ToDictionary(ToDictionary(Result["structuredContent"])["result"]);

			Assert.AreEqual(this.lastId.ToString(), Result["Id"].ToString());
			Assert.AreEqual("POST", Result["Method"]);
			Assert.AreEqual(string.Empty, Result["Extra"]);
			Assert.IsTrue((bool)Result["HasCall"]);
			Assert.IsTrue((bool)Result["HasResponse"]);
		}

		[TestMethod]
		public async Task McpModels_Test_06_GetPrompt()
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.Call("prompts/get", new Dictionary<string, object>()
			{
				{ "name", "Greeting" },
				{ "arguments", new Dictionary<string, object>()
					{
						{ "Name", "Kalle" }
					}
				}
			});

			object[] Messages = ToArray(Result["messages"]);
			Assert.HasCount(1, Messages);

			Dictionary<string, object> Message = ToDictionary(Messages[0]);
			Assert.AreEqual("user", Message["role"]);
			Assert.AreEqual("Greetings to Kalle, from User, using POST " + this.lastId.ToString(),
				ToDictionary(Message["content"])["text"]);
		}

		[TestMethod]
		public async Task McpModels_Test_07_RequiredPrivilege()
		{
			McpClient Client = await this.Connect(ModelResource, UserName);
			Dictionary<string, object> Result = await Client.Call("tools/list", []);
			CollectionAssert.AreEquivalent(new string[] { "Repeat", "Restricted" }, Names(ToArray(Result["tools"])));

			Result = await Client.Call("prompts/list", []);
			CollectionAssert.AreEquivalent(new string[] { "Greeting", "RestrictedGreeting" }, Names(ToArray(Result["prompts"])));

			Result = await Client.CallTool("Restricted", []);
			Assert.AreEqual("OK", Result["Result"]);

			Result = await Client.Call("prompts/get", GetArguments("RestrictedGreeting"));
			Assert.HasCount(1, ToArray(Result["messages"]));
		}

		[TestMethod]
		public async Task McpModels_Test_08_MissingPrivilege()
		{
			McpClient Client = await this.Connect(ModelResource, RestrictedUserName);
			Dictionary<string, object> Result = await Client.Call("tools/list", []);
			CollectionAssert.AreEquivalent(new string[] { "Repeat" }, Names(ToArray(Result["tools"])));

			Result = await Client.Call("prompts/list", []);
			CollectionAssert.AreEquivalent(new string[] { "Greeting" }, Names(ToArray(Result["prompts"])));

			await Client.AssertDenied("tools/call", GetArguments("Restricted"));
			await Client.AssertDenied("prompts/get", GetArguments("RestrictedGreeting"));
		}

		[TestMethod]
		[Timeout(10000, CooperativeCancellation = true)]
		public async Task McpModels_Test_09_RecursiveTypes()
		{
			this.server.Register(new TypesMcpServer());

			McpClient Client = await this.Connect(TypesResource, UserName);
			Dictionary<string, object> Result = await Client.Call("tools/list", []);
			Dictionary<string, object> Tool = Find(Result["tools"], nameof(TypesMcpServer.CountNodes));
			Dictionary<string, object> Schema = ToDictionary(ToDictionary(ToDictionary(Tool["inputSchema"])["properties"])["Root"]);

			// Objects can refer to objects of the same type. The type is described once.

			Dictionary<string, object> Properties = ToDictionary(Schema["properties"]);
			CollectionAssert.AreEquivalent(new string[] { "Name", "Parent", "Children", "First", "Second" }, Names(Properties));

			Dictionary<string, object> Parent = ToDictionary(Properties["Parent"]);
			Assert.AreEqual("object", Parent["type"]);
			Assert.IsFalse(Parent.ContainsKey("properties"));

			Dictionary<string, object> Children = ToDictionary(Properties["Children"]);
			Assert.AreEqual("array", Children["type"]);
			Assert.AreEqual("object", ToDictionary(Children["items"])["type"]);

			// Different properties of the same type are both described.

			CollectionAssert.AreEquivalent(new string[] { "X", "Y" }, Names(ToDictionary(Properties["First"])["properties"]));
			CollectionAssert.AreEquivalent(new string[] { "X", "Y" }, Names(ToDictionary(Properties["Second"])["properties"]));
		}

		private static Dictionary<string, object> GetArguments(string Name)
		{
			return new Dictionary<string, object>()
			{
				{ "name", Name },
				{ "arguments", new Dictionary<string, object>() }
			};
		}

		private static Dictionary<string, object> ToDictionary(object Value)
		{
			if (Value is Dictionary<string, object> Result)
				return Result;

			Assert.Fail("Object expected. Received: " + JSON.Encode(Value, false));
			return null;
		}

		private static object[] ToArray(object Value)
		{
			if (Value is not Array A)
			{
				Assert.Fail("Array expected. Received: " + JSON.Encode(Value, false));
				return null;
			}

			object[] Result = new object[A.Length];
			Array.Copy(A, Result, A.Length);
			return Result;
		}

		private static string[] Names(object Properties)
		{
			return [.. ToDictionary(Properties).Keys];
		}

		private static string[] Names(object[] Items)
		{
			return Array.ConvertAll(Items, (Item) => (string)ToDictionary(Item)["name"]);
		}

		private static Dictionary<string, object> Find(object Items, string Name)
		{
			foreach (object Item in ToArray(Items))
			{
				Dictionary<string, object> Result = ToDictionary(Item);
				if (Name.Equals(Result["name"]))
					return Result;
			}

			Assert.Fail("Not found: " + Name);
			return null;
		}

		private async Task<McpClient> Connect(string Resource, string UserName)
		{
			ContentResponse Response = await InternetContent.PostAsync(
				new Uri(BaseUrl + OAuthTokenResource.DefaultResourcePath),
				new Dictionary<string, string>()
				{
					{ "grant_type", "password" },
					{ "username", UserName },
					{ "password", Password },
					{ "scope", Scope }
				});

			Response.AssertOk();

			string AccessToken = (string)ToDictionary(JSON.Parse(Encoding.UTF8.GetString(Response.Encoded)))["access_token"];
			McpClient Client = new(this, BaseUrl + Resource, AccessToken);

			await Client.Call("initialize", new Dictionary<string, object>()
			{
				{ "protocolVersion", ProtocolVersion },
				{ "capabilities", new Dictionary<string, object>() },
				{ "clientInfo", new Dictionary<string, object>()
					{
						{ "name", "Waher.Networking.HTTP.Test" },
						{ "version", "1.0" }
					}
				}
			});

			return Client;
		}

		/// <summary>
		/// Simple MCP client.
		/// </summary>
		private class McpClient(McpModelTests Tests, string Uri, string AccessToken)
		{
			private readonly McpModelTests tests = Tests;
			private readonly string uri = Uri;
			private readonly string accessToken = AccessToken;
			private string sessionId = null;

			public async Task<Dictionary<string, object>> Call(string Method, Dictionary<string, object> Parameters)
			{
				(HttpStatusCode StatusCode, string Body) = await this.Send(Method, Parameters);
				Assert.AreEqual(HttpStatusCode.OK, StatusCode, Body);

				Dictionary<string, object> Response = ToDictionary(JSON.Parse(Body));
				Assert.IsFalse(Response.ContainsKey("error"), Body);

				return ToDictionary(Response["result"]);
			}

			public async Task<Dictionary<string, object>> CallTool(string Name, Dictionary<string, object> Arguments)
			{
				Dictionary<string, object> Result = await this.Call("tools/call", new Dictionary<string, object>()
				{
					{ "name", Name },
					{ "arguments", Arguments }
				});

				Assert.IsFalse(Result.TryGetValue("isError", out object Obj) && Obj is bool IsError && IsError,
					JSON.Encode(Result, false));

				return ToDictionary(ToDictionary(Result["structuredContent"])["result"]);
			}

			public async Task AssertDenied(string Method, Dictionary<string, object> Parameters)
			{
				(HttpStatusCode StatusCode, string Body) = await this.Send(Method, Parameters);

				if (StatusCode == HttpStatusCode.OK)
				{
					Dictionary<string, object> Response = ToDictionary(JSON.Parse(Body));
					Assert.IsTrue(Response.ContainsKey("error"), Body);
				}
				else
					Assert.AreEqual(HttpStatusCode.Forbidden, StatusCode, Body);
			}

			private async Task<(HttpStatusCode, string)> Send(string Method, Dictionary<string, object> Parameters)
			{
				using HttpClient Client = new()
				{
					Timeout = TimeSpan.FromSeconds(20)
				};

				string Payload = JSON.Encode(new Dictionary<string, object>()
				{
					{ "jsonrpc", "2.0" },
					{ "id", ++this.tests.lastId },
					{ "method", Method },
					{ "params", Parameters }
				}, false);

				using HttpRequestMessage Request = new(HttpMethod.Post, this.uri)
				{
					Content = new StringContent(Payload, Encoding.UTF8, "application/json")
				};

				Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", this.accessToken);
				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
				Request.Headers.TryAddWithoutValidation("MCP-Protocol-Version", ProtocolVersion);

				if (!string.IsNullOrEmpty(this.sessionId))
					Request.Headers.TryAddWithoutValidation("MCP-Session-Id", this.sessionId);

				using HttpResponseMessage Response = await Client.SendAsync(Request);

				if (Response.Headers.TryGetValues("MCP-Session-Id", out IEnumerable<string> Values))
					this.sessionId = string.Join(string.Empty, Values);

				return (Response.StatusCode, await Response.Content.ReadAsStringAsync());
			}
		}

		/// <summary>
		/// MCP server with a tool that has a complex parameter.
		/// </summary>
		private class TypesMcpServer() : HttpMcpServerResource(TypesResource, "Types", "Types", "1.0", "Test server", [], null,
			"Used by unit tests.", null)
		{
			[McpServerTool("Count nodes", "Counts the nodes.", "", false, false, true, false)]
			public static int CountNodes(Node Root)
			{
				int Result = 0;

				while (Root is not null)
				{
					Result++;
					Root = Root.Parent;
				}

				return Result;
			}
		}

		/// <summary>
		/// Object that refers to objects of the same type.
		/// </summary>
		public class Node
		{
			public string Name { get; set; }
			public Node Parent { get; set; }
			public Node[] Children { get; set; }
			public Position First { get; set; }
			public Position Second { get; set; }
		}

		/// <summary>
		/// Object used in more than one place.
		/// </summary>
		public class Position
		{
			public int X { get; set; }
			public int Y { get; set; }
		}
	}
}
