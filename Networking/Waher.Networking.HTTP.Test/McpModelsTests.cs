using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Events;
using Waher.Mcp.Models;
using Waher.Mcp.Models.Model;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.OAuth;
using Waher.Runtime.Inventory;
using Waher.Security;
using Waher.Security.JWT;
using Waher.Things;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// End-to-end unit tests for MCP servers defined in model files.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class McpModelsTests : IUserSource, IDisposable
	{
		private const string BaseUrl = "http://localhost:8081";
		private const string TestResource = "/MCP/Test";
		private const string JoinedResource = "/MCP";
		private const string Scopes = "MCP:Test:Tools MCP:Test:Prompts";
		private const string FullUser = "FullUser";
		private const string LimitedUser = "LimitedUser";
		private const string PromptUser = "PromptUser";
		private const string TestPassword = "Password";

		private const string ServerHeader = """
			<Name>Test</Name>
			<Title>Test *Server* {1+1}</Title>
			<Version>1.0.0</Version>
			<Description>
				Server with *several* rows.

				Second paragraph: {1+1}
			</Description>
			<Icon>http://localhost:8081/Icon.png?a=1&amp;b=%20</Icon>
			<WebSite>https://example.com/A%20B</WebSite>
			<Instructions>
				First row.
					Indented row.
				Last row.
			</Instructions>
			""";

		private const string ToolAttributes = "canModifyEnvironment=\"false\" canDestroyEnvironment=\"false\" " +
			"idempotent=\"true\" openWorldAccess=\"false\"";

		/// <summary>
		/// Tool that requires a privilege, and uses the privileges of the user in its script.
		/// </summary>
		private const string EditTool = "<Tool name=\"Edit\" title=\"Edit\" description=\"Edit.\" " + ToolAttributes + """
			>
				<RequiredPrivilege>Calendar.Edit</RequiredPrivilege>
				<Input/>
				<OnExecute userVariable="TheUser">
					Edit:=TheUser.HasPrivilege("Calendar.Edit");
					Delete:=TheUser.HasPrivilege("Calendar.Delete");
				</OnExecute>
				<Output title="Output" description="Output.">
					<Property name="Edit" variable="Edit" type="Boolean" title="Edit" description="If the user can edit."/>
					<Property name="Delete" variable="Delete" type="Boolean" title="Delete" description="If the user can delete."/>
				</Output>
			</Tool>
			""";

		private const string AddTool = "<Tool name=\"Add\" title=\"Add\" description=\"Adds two numbers.\" " + ToolAttributes + """
			>
				<Input>
					<IntegerArgument name="A" title="A" description="First term."/>
					<IntegerArgument name="B" title="B" description="Second term." default="5"/>
				</Input>
				<OnExecute>Sum:=A+B;</OnExecute>
				<Output title="Result" description="Result">
					<Property name="Sum" variable="Sum" type="Integer" title="Sum" description="The sum."/>
				</Output>
			</Tool>
			""";

		private const string TypesTool = "<Tool name=\"Types\" title=\"Types\" description=\"Returns its arguments.\" " + ToolAttributes + """
			>
				<Input>
					<StringArgument name="Text" title="Text" description="A text." optional="true" minLength="2" maxLength="5" pattern="[a-zåäö]*"/>
					<IntegerArgument name="Whole" title="Integer" description="An integer." optional="true" min="-5" max="5"/>
					<FloatingPointArgument name="Real" title="Number" description="A number." optional="true" min="0" max="1" step="0.25"/>
					<BooleanArgument name="Flag" title="Boolean" description="A Boolean value." optional="true"/>
					<DateArgument name="Day" title="Date" description="A date." optional="true" min="2026-01-01" max="2026-12-31"/>
					<DateTimeArgument name="Moment" title="Date and time" description="A date and time." optional="true" min="2026-01-01T00:00:00Z"/>
					<EnumArgument name="Color" title="Color" description="A color." optional="true" default="Red">
						<EnumValue value="Red" title="Red color"/>
						<EnumValue value="Blue" title="Blue | color"/>
					</EnumArgument>
					<MultiSelectArgument name="Colors" title="Colors" description="Several colors." optional="true" minItems="1" maxItems="2">
						<EnumValue value="Red" title="Red color"/>
						<EnumValue value="Blue" title="Blue color"/>
						<EnumValue value="Green" title="Green color"/>
					</MultiSelectArgument>
					<EMailArgument name="Mail" title="Mail" description="An e-mail address." optional="true"/>
					<UriArgument name="Link" title="Link" description="A link." optional="true"/>
					<PasswordArgument name="Secret" title="Secret" description="A password." optional="true" minLength="3"/>
					<FileUploadArgument name="File" title="File" description="A file." optional="true" accept="image/png"/>
				</Input>
				<OnExecute/>
				<Output title="Arguments" description="Values of the arguments.">
					<Property name="Text" variable="Text" optional="true" type="String" title="Text" description="Text."/>
					<Property name="Whole" variable="Whole" optional="true" type="Integer" title="Integer" description="Integer."/>
					<Property name="Real" variable="Real" optional="true" type="Number" title="Number" description="Number."/>
					<Property name="Flag" variable="Flag" optional="true" type="Boolean" title="Boolean" description="Boolean."/>
					<Property name="Day" variable="Day" optional="true" type="Date" title="Date" description="Date."/>
					<Property name="Moment" variable="Moment" optional="true" type="DateTime" title="Moment" description="Date and time."/>
					<Property name="Color" variable="Color" type="String" title="Color" description="Color."/>
					<Property name="Colors" variable="Colors" optional="true" type="String" array="true" title="Colors" description="Colors."/>
					<Property name="Mail" variable="Mail" optional="true" type="String" title="Mail" description="Mail."/>
					<Property name="Link" variable="Link" optional="true" type="Uri" title="Link" description="Link."/>
					<Property name="Secret" variable="Secret" optional="true" type="String" title="Secret" description="Secret."/>
					<Property name="File" variable="File" optional="true" type="String" title="File" description="File."/>
				</Output>
			</Tool>
			""";

		private Dictionary<string, User> users;
		private HttpServer server;
		private JwtFactory jwtFactory;
		private OAuth2Environment environment;
		private McpModelsManager manager;
		private CollectingSink events;
		private string folder;

		[TestInitialize]
		public void TestInitialize()
		{
			this.events = new CollectingSink();
			Log.Register(this.events);

			this.jwtFactory = JwtFactory.CreateHmacSha256(BaseUrl);
			JwtFactory.ValidateAudience += this.ValidateAudience;

			this.server = new HttpServer(8081);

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
			this.server.Register(new AuthorizationServerMetaData(this.environment));

			string Prefix = OAuthResource.OAuthScopePrivilegePrefix;

			this.users = new Dictionary<string, User>()
			{
				{ FullUser, new User(FullUser, TestPassword,
					[
						Prefix + "MCP.Test.Tools",
						Prefix + "MCP.Test.Prompts",
						Prefix + "MCP.Test.Tools.Secret",
						Prefix + "MCP.Test.Prompts.Secret"
					]) },
				{ LimitedUser, new User(LimitedUser, TestPassword,
					[
						Prefix + "MCP.Test.Tools",
						Prefix + "MCP.Test.Prompts"
					]) },
				{ PromptUser, new User(PromptUser, TestPassword,
					[
						Prefix + "MCP.Test.Prompts",
						Prefix + "MCP.Test.Prompts.Secret"
					]) }
			};

			this.folder = Path.Combine(Path.GetTempPath(), "Waher.Mcp.Models.Tests." + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(this.folder);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			JwtFactory.ValidateAudience -= this.ValidateAudience;

			if (this.manager is not null)
			{
				await this.manager.DisposeAsync();
				this.manager = null;
			}

			await this.server.DisposeAsync();
			this.jwtFactory.Dispose();
			this.environment.Dispose();

			Log.Unregister(this.events);
			await this.events.DisposeAsync();

			Directory.Delete(this.folder, true);
		}

		private void ValidateAudience(object Sender, AudienceEventArgs e)
		{
			foreach (string Audience in e.Audience)
			{
				if (this.users.ContainsKey(Audience))
					e.Acceptable = true;
			}
		}

		public bool Disposed => true;   // Will make it possible to re-register Users module parameter.
		public void Dispose() { }       // Do nothing by default.

		public Task<IUser> TryGetUser(string UserName)
		{
			return Task.FromResult<IUser>(this.users.TryGetValue(UserName, out User User) ? User : null);
		}

		#region Tools

		[TestMethod]
		public async Task Test_001_Initialize()
		{
			await this.Start(AddTool);

			McpClient Client = new(TestResource, null);

			Assert.AreEqual("""{"protocolVersion":"2025-11-25","capabilities":{"tools":{"listChanged":true}},"serverInfo":{"name":"Test","title":"Test *Server* {1+1}","version":"1.0.0","description":"Server with *several* rows.\n\nSecond paragraph: {1+1}","icons":[{"src":"http://localhost:8081/Icon.png?a=1&b=%20","mimeType":"image/png"}],"websiteUrl":"https://example.com/A%20B"},"instructions":"First row.\n\tIndented row.\nLast row."}""",
				await Client.Initialize());
		}

		[TestMethod]
		public async Task Test_002_ListTools()
		{
			await this.Start(TypesTool);

			McpClient Client = await this.Connect();
			Dictionary<string, object> Tool = await GetFirst(Client, "tools");
			Dictionary<string, object> InputSchema = (Dictionary<string, object>)Tool["inputSchema"];
			Dictionary<string, object> OutputSchema = (Dictionary<string, object>)Tool["outputSchema"];
			Dictionary<string, object> Result = (Dictionary<string, object>)((Dictionary<string, object>)OutputSchema["properties"])["result"];

			Assert.AreEqual("Types", Tool["name"]);
			Assert.AreEqual("Types", Tool["title"]);
			Assert.AreEqual("Returns its arguments.", Tool["description"]);
			Assert.AreEqual("""{"readOnlyHint":true,"destructiveHint":false,"idempotentHint":true,"openWorldHint":false}""",
				JSON.Encode(Tool["annotations"], false));

			AssertJson("object", InputSchema["type"]);
			AssertJson(Array.Empty<object>(), InputSchema["required"]);
			AssertProperties((Dictionary<string, object>)InputSchema["properties"],
				"Text", """{"type":"string","title":"Text","description":"A text.","minLength":2,"maxLength":5,"pattern":"^(?:[a-zåäö]*)$"}""",
				"Whole", """{"type":"integer","title":"Integer","description":"An integer.","minimum":-5,"maximum":5}""",
				"Real", """{"type":"number","title":"Number","description":"A number.","minimum":0.0,"maximum":1.0,"multipleOf":0.25}""",
				"Flag", """{"type":"boolean","title":"Boolean","description":"A Boolean value."}""",
				"Day", """{"type":"string","title":"Date","description":"A date. Format: YYYY-MM-DD. Minimum value: 2026-01-01. Maximum value: 2026-12-31.","format":"date"}""",
				"Moment", """{"type":"string","title":"Date and time","description":"A date and time. Format: YYYY-MM-DDThh:mm:ssZ. Minimum value: 2026-01-01T00:00:00.000Z.","format":"date-time"}""",
				"Color", """{"type":"string","default":"Red","title":"Color","description":"A color.","oneOf":[{"const":"Red","title":"Red color"},{"const":"Blue","title":"Blue | color"}]}""",
				"Colors", """{"type":"array","items":{"type":"string","anyOf":[{"const":"Red","title":"Red color"},{"const":"Blue","title":"Blue color"},{"const":"Green","title":"Green color"}]},"title":"Colors","description":"Several colors.","uniqueItems":true,"minItems":1,"maxItems":2}""",
				"Mail", """{"type":"string","title":"Mail","description":"An e-mail address.","format":"email"}""",
				"Link", """{"type":"string","title":"Link","description":"A link.","format":"uri"}""",
				"Secret", """{"type":"string","title":"Secret","description":"A password.","minLength":3,"writeOnly":true}""",
				"File", """{"type":"string","title":"File","description":"A file. Format: BASE64-encoded string. Content-Type: image/png.","contentEncoding":"base64","pattern":"^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{2}==|[A-Za-z0-9+/]{3}=)?$"}""");

			AssertJson(new object[] { "result" }, OutputSchema["required"]);
			Assert.AreEqual("Arguments", Result["title"]);
			Assert.AreEqual("Values of the arguments.", Result["description"]);
			AssertJson(new object[] { "Color" }, Result["required"]);
			AssertProperties((Dictionary<string, object>)Result["properties"],
				"Text", """{"type":"string","title":"Text","description":"Text."}""",
				"Whole", """{"type":"integer","title":"Integer","description":"Integer."}""",
				"Real", """{"type":"number","title":"Number","description":"Number."}""",
				"Flag", """{"type":"boolean","title":"Boolean","description":"Boolean."}""",
				"Day", """{"type":"string","format":"date","title":"Date","description":"Date."}""",
				"Moment", """{"type":"string","format":"date-time","title":"Moment","description":"Date and time."}""",
				"Color", """{"type":"string","title":"Color","description":"Color."}""",
				"Colors", """{"type":"array","items":{"type":"string"},"title":"Colors","description":"Colors."}""",
				"Mail", """{"type":"string","title":"Mail","description":"Mail."}""",
				"Link", """{"type":"string","format":"uri","title":"Link","description":"Link."}""",
				"Secret", """{"type":"string","title":"Secret","description":"Secret."}""",
				"File", """{"type":"string","title":"File","description":"File."}""");
		}

		[TestMethod]
		public async Task Test_003_CallTool()
		{
			await this.Start(AddTool + TypesTool);

			McpClient Client = await this.Connect();

			Assert.AreEqual("""{"content":[{"type":"text","text":"{\"Sum\":3}"}],"structuredContent":{"result":{"Sum":3}}}""",
				await Client.Call("tools/call", """{"name":"Add","arguments":{"A":1,"B":2}}"""));

			await AssertResult(Client, "Add", """{"A":1}""", """{"Sum":6}""");
			await AssertResult(Client, "Add", """{"A":-1,"B":null}""", """{"Sum":4}""");
			await AssertResult(Client, "Types", "{}", """{"Color":"Red"}""");
			await AssertResult(Client, "Types", """{"Text":null,"Whole":null,"Real":null,"Flag":null,"Day":null,"Moment":null,"Color":null,"Colors":null,"Mail":null,"Link":null,"Secret":null,"File":null}""", """{"Color":"Red"}""");
			await AssertResult(Client, "Types",
				"""{"Text":"abcå","Whole":3,"Real":0.5,"Flag":true,"Day":"2026-12-25","Moment":"2026-12-25T10:00:00+02:00","Color":"Blue","Colors":["Green","Red"],"Mail":"a@example.com","Link":"https://example.com/?q=å","Secret":"abc","File":"AQID"}""",
				"""{"Text":"abcå","Whole":3,"Real":0.5,"Flag":true,"Day":"2026-12-25","Moment":"2026-12-25T08:00:00.000Z","Color":"Blue","Colors":["Green","Red"],"Mail":"a@example.com","Link":"https://example.com/?q=%C3%A5","Secret":"abc","File":"AQID"}""");

			// Texts are converted, if possible. Not all clients send values using the correct type.

			await AssertResult(Client, "Types",
				"""{"Whole":"-5","Real":"1","Flag":"false","Colors":"Red"}""",
				"""{"Whole":-5,"Real":1.0,"Flag":false,"Color":"Red","Colors":["Red"]}""");
			await AssertResult(Client, "Types", """{"Colors":"[\"Red\",\"Blue\"]"}""", """{"Color":"Red","Colors":["Red","Blue"]}""");

			// Arguments can be omitted, if there are no required arguments.

			Assert.AreEqual("""{"content":[{"type":"text","text":"{\"Color\":\"Red\"}"}],"structuredContent":{"result":{"Color":"Red"}}}""",
				await Client.Call("tools/call", """{"name":"Types"}"""));
		}

		[TestMethod]
		[DataRow("Add", """{}""", "Missing required parameters. Not specified: A.")]
		[DataRow("Add", """{"B":1}""", "Missing required parameters. Not specified: A.")]
		[DataRow("Add", """{"A":null}""", "Invalid value for parameter A. A value must be provided.")]
		[DataRow("Add", """{"A":""}""", "Invalid value for parameter A. A value must be provided.")]
		[DataRow("Add", """{"A":1.5}""", "Invalid value for parameter A. Expected an integer.")]
		[DataRow("Add", """{"A":"1+1"}""", "Invalid value for parameter A. Expected an integer.")]
		[DataRow("Add", """{"A":{"B":1}}""", "Invalid value for parameter A. Expected an integer.")]
		[DataRow("Add", """{"A":[1]}""", "Invalid value for parameter A. Expected an integer.")]
		[DataRow("Add", """{"A":1,"C":1}""", "Invalid parameter name: C")]
		[DataRow("Add", """{"A":1,"JsonRpcId":1}""", "Invalid parameter name: JsonRpcId")]
		[DataRow("Types", """{"Text":"a"}""", "Invalid value for parameter Text. Minimum length: 2.")]
		[DataRow("Types", """{"Text":"abcdef"}""", "Invalid value for parameter Text. Maximum length: 5.")]
		[DataRow("Types", """{"Text":"abC"}""", "Invalid value for parameter Text. Expected format: [a-zåäö]*")]
		[DataRow("Types", """{"Text":"abc\n"}""", "Invalid value for parameter Text. Expected format: [a-zåäö]*")]
		[DataRow("Types", """{"Whole":6}""", "Invalid value for parameter Whole. Maximum value: 5.")]
		[DataRow("Types", """{"Whole":-6}""", "Invalid value for parameter Whole. Minimum value: -5.")]
		[DataRow("Types", """{"Whole":true}""", "Invalid value for parameter Whole. Expected an integer.")]
		[DataRow("Types", """{"Real":1.25}""", "Invalid value for parameter Real. Maximum value: 1.")]
		[DataRow("Types", """{"Real":-0.25}""", "Invalid value for parameter Real. Minimum value: 0.")]
		[DataRow("Types", """{"Real":0.3}""", "Invalid value for parameter Real. Step size: 0.25, from 0.")]
		[DataRow("Types", """{"Real":"NaN"}""", "Invalid value for parameter Real. Expected a number.")]
		[DataRow("Types", """{"Flag":"maybe"}""", "Invalid value for parameter Flag. Expected true or false.")]
		[DataRow("Types", """{"Day":"2026-02-30"}""", "Invalid value for parameter Day. Expected a date in the format YYYY-MM-DD.")]
		[DataRow("Types", """{"Day":"2025-12-31"}""", "Invalid value for parameter Day. Minimum value: 2026-01-01.")]
		[DataRow("Types", """{"Day":"2027-01-01"}""", "Invalid value for parameter Day. Maximum value: 2026-12-31.")]
		[DataRow("Types", """{"Moment":"2026-12-25"}""", "Invalid value for parameter Moment. Expected a date and time in the format YYYY-MM-DDThh:mm:ss, followed by Z for UTC, or the offset to UTC.")]
		[DataRow("Types", """{"Moment":"2026-01-01T00:00:00+01:00"}""", "Invalid value for parameter Moment. Minimum value: 2026-01-01T00:00:00.000Z.")]
		[DataRow("Types", """{"Color":"Green"}""", "Invalid value for parameter Color. Possible values: \"Red\", \"Blue\".")]
		[DataRow("Types", """{"Color":"red"}""", "Invalid value for parameter Color. Possible values: \"Red\", \"Blue\".")]
		[DataRow("Types", """{"Colors":["Red","Black"]}""", "Invalid value for parameter Colors. Possible values: \"Red\", \"Blue\", \"Green\".")]
		[DataRow("Types", """{"Colors":[]}""", "Invalid value for parameter Colors. Minimum number of values: 1.")]
		[DataRow("Types", """{"Colors":["Red","Blue","Green"]}""", "Invalid value for parameter Colors. Maximum number of values: 2.")]
		[DataRow("Types", """{"Mail":"example.com"}""", "Invalid value for parameter Mail. Expected an e-mail address.")]
		[DataRow("Types", """{"Link":"/Index.md"}""", "Invalid value for parameter Link. Expected an absolute URI.")]
		[DataRow("Types", """{"Link":"C:\\Windows"}""", "Invalid value for parameter Link. Expected an absolute URI.")]
		[DataRow("Types", """{"Secret":"ab"}""", "Invalid value for parameter Secret. Minimum length: 3.")]
		[DataRow("Types", """{"File":"#"}""", "Invalid value for parameter File. Expected a BASE64-encoded string.")]
		public async Task Test_004_InvalidArguments(string Tool, string Arguments, string Message)
		{
			await this.Start(AddTool + TypesTool);
			await AssertError(await this.Connect(), Tool, Arguments, Message);
		}

		[TestMethod]
		public async Task Test_005_OutputTypes()
		{
			await this.Start(GetTool("Objects", """
				Items:=[
					{"Name":"A","Count":3,"Ratio":0.5,"Created":DateTimeUtc(2026,12,25,10,0,0),"Tags":["x","y"],"Internal":"Not returned"},
					{"Name":"B","Count":0,"Ratio":1e30,"Created":null,"Tags":null}
				];
				Any:={"a":1,"b":[1,2,"3",true,null],"c":{"d":DateTimeUtc(2026,12,25,10,0,0)}};
				Numbers:=[1,2,3];
				Single:="One";
				Table:=[[1,2],[3,4]];
				Missing:=null;
				""", """
				<Property name="Items" variable="Items" array="true" title="Items" description="Items.">
					<Property name="Name" title="Name" type="String" description="Name."/>
					<Property name="Count" title="Count" type="Integer" description="Count."/>
					<Property name="Ratio" title="Ratio" type="Number" description="Ratio."/>
					<Property name="Created" title="Created" type="DateTime" optional="true" description="Created."/>
					<Property name="Tags" title="Tags" type="String" array="true" optional="true" description="Tags."/>
				</Property>
				<Property name="Any" variable="Any" title="Any" description="Any."/>
				<Property name="Numbers" variable="Numbers" type="Integer" array="true" title="Numbers" description="Numbers."/>
				<Property name="Single" variable="Single" type="String" array="true" title="Single" description="Single."/>
				<Property name="Table" variable="Table" title="Table" description="Table."/>
				<Property name="Missing" variable="Missing" title="Missing" description="Missing."/>
				<Property name="Undefined" variable="Undefined" optional="true" title="Undefined" description="Undefined."/>
				"""));

			McpClient Client = await this.Connect();

			await AssertResult(Client, "Objects", "{}",
				"""{"Items":[{"Name":"A","Count":3,"Ratio":0.5,"Created":"2026-12-25T10:00:00.000Z","Tags":["x","y"]},{"Name":"B","Count":0,"Ratio":1E+30}],"Any":{"a":1,"b":[1,2,"3",true,null],"c":{"d":"2026-12-25T10:00:00.000Z"}},"Numbers":[1,2,3],"Single":["One"],"Table":[[1,2],[3,4]],"Missing":null}""");

			Dictionary<string, object> Tool = await GetFirst(Client, "tools");

			AssertJson(JSON.Parse("""{"type":"object","title":"Result","description":"Result returned after executing the tool.","properties":{"result":{"type":"object","title":"Output","description":"Output.","properties":{"Items":{"type":"array","items":{"type":"object","properties":{"Name":{"type":"string","title":"Name","description":"Name."},"Count":{"type":"integer","title":"Count","description":"Count."},"Ratio":{"type":"number","title":"Ratio","description":"Ratio."},"Created":{"type":"string","format":"date-time","title":"Created","description":"Created."},"Tags":{"type":"array","items":{"type":"string"},"title":"Tags","description":"Tags."}},"required":["Name","Count","Ratio"]},"title":"Items","description":"Items."},"Any":{"title":"Any","description":"Any."},"Numbers":{"type":"array","items":{"type":"integer"},"title":"Numbers","description":"Numbers."},"Single":{"type":"array","items":{"type":"string"},"title":"Single","description":"Single."},"Table":{"title":"Table","description":"Table."},"Missing":{"title":"Missing","description":"Missing."},"Undefined":{"title":"Undefined","description":"Undefined."}},"required":["Items","Any","Numbers","Single","Table","Missing"]}},"required":["result"]}"""),
				Tool["outputSchema"]);
		}

		[TestMethod]
		[DataRow("A:=1;", "type=\"Integer\"", """{"X":1}""", null)]
		[DataRow("A:=1.5;", "type=\"Integer\"", null, "The value of the output property X is not of the type Integer.")]
		[DataRow("A:=true;", "type=\"Number\"", null, "The value of the output property X is not of the type Number.")]
		[DataRow("A:=1;", "type=\"Boolean\"", null, "The value of the output property X is not of the type Boolean.")]
		[DataRow("A:=1;", "type=\"DateTime\"", null, "The value of the output property X is not of the type DateTime.")]
		[DataRow("A:=\"/Index.md\";", "type=\"Uri\"", null, "The value of the output property X is not of the type Uri.")]
		[DataRow("A:=[1,2];", "type=\"Object\"", null, "The value of the output property X is not of the type Object.")]
		[DataRow("A:=1/0;", "type=\"Number\"", null, "The value of the output property X is not of the type Number.")]
		[DataRow("A:=1/0;", "", """{"X":null}""", null)]
		[DataRow("A:=3;", "type=\"String\"", """{"X":"3"}""", null)]
		[DataRow("A:=\"\";", "type=\"String\"", """{"X":""}""", null)]
		[DataRow("A:=null;", "type=\"String\"", null, "No value available for the output property X.")]
		[DataRow("A:=null;", "type=\"String\" optional=\"true\"", "{}", null)]
		[DataRow("", "type=\"String\"", null, "No value available for the output property X.")]
		[DataRow("", "", null, "No value available for the output property X.")]
		[DataRow("", "optional=\"true\"", "{}", null)]
		[DataRow("A:=[];", "type=\"String\" array=\"true\"", """{"X":[]}""", null)]
		[DataRow("A:=[\"x\",null];", "type=\"String\" array=\"true\"", """{"X":["x"]}""", null)]
		[DataRow("A:=[\"x\",null];", "array=\"true\"", """{"X":["x",null]}""", null)]
		[DataRow("A:=Create(System.Text.StringBuilder);", "", null, "Objects of type System.Text.StringBuilder can only be returned if the properties to return are defined in the output.")]
		public async Task Test_006_OutputValues(string Script, string Attributes, string Result, string Message)
		{
			await this.Start(GetTool("Test", Script,
				"<Property name=\"X\" variable=\"A\" title=\"X\" description=\"X.\" " + Attributes + "/>"));

			McpClient Client = await this.Connect();

			if (Message is null)
				await AssertResult(Client, "Test", "{}", Result);
			else
				await AssertError(Client, "Test", "{}", Message);
		}

		[TestMethod]
		public async Task Test_007_ObjectProperties()
		{
			// Only the properties defined are returned. Properties of .NET objects can be used.

			await this.Start(GetTool("Test", "V:=Create(System.Version,\"1.2.3\");", """
				<Property name="Version" variable="V" title="Version" description="Version.">
					<Property name="Major" title="Major" type="Integer" description="Major."/>
					<Property name="Minor" title="Minor" type="Integer" description="Minor."/>
				</Property>
				""") + GetTool("Test2", "V:=Create(System.Version,\"1.2.3\");", """
				<Property name="Version" variable="V" title="Version" description="Version.">
					<Property name="Patch" title="Patch" type="Integer" description="Patch."/>
				</Property>
				"""));

			McpClient Client = await this.Connect();

			await AssertResult(Client, "Test", "{}", """{"Version":{"Major":1,"Minor":2}}""");
			await AssertError(Client, "Test2", "{}", "No value available for the output property Version.Patch.");
		}

		[TestMethod]
		public async Task Test_008_ToolWithoutOutput()
		{
			await this.Start(GetTool("Test", "A:=1;", string.Empty));

			McpClient Client = await this.Connect();

			Assert.IsFalse((await GetFirst(Client, "tools")).ContainsKey("outputSchema"));
			Assert.AreEqual("""{"content":[]}""", await Client.Call("tools/call", """{"name":"Test","arguments":{}}"""));
		}

		[TestMethod]
		public async Task Test_009_ScriptErrors()
		{
			await this.Start(
				GetTool("Error", "error(\"The article does not exist.\");", string.Empty) +
				GetTool("BadRequest", "BadRequest(\"The article does not exist.\");", string.Empty) +
				GetTool("Fault", "Secret:=\"MySecretKey\"; Undefined1+Secret;", string.Empty));

			McpClient Client = await this.Connect();

			await AssertError(Client, "Error", "{}", "The article does not exist.");
			await AssertError(Client, "BadRequest", "{}", "Bad Request: The article does not exist.");

			// The script is not shown to clients, but it is available in the event log.

			this.events.Clear();

			string Response = await Client.Call("tools/call", """{"name":"Fault","arguments":{}}""");

			Assert.Contains("\"isError\":true", Response);
			Assert.Contains("Undefined1", Response);
			Assert.DoesNotContain("MySecretKey", Response);
			Assert.DoesNotContain(".mcp", Response);
			Assert.IsTrue(this.events.Contains("Undefined1"));
		}

		[TestMethod]
		public async Task Test_010_SpecialVariables()
		{
			await this.Start("""
				<Tool name="Test" title="Test" description="Test." canModifyEnvironment="false" canDestroyEnvironment="false" idempotent="true" openWorldAccess="false">
					<Input/>
					<OnExecute sessionVariable="TheSession" userVariable="TheUser" callVariable="TheCall" requestVariable="TheRequest" responseVariable="TheResponse" metaDataVariable="TheMetaData" idVariable="TheId">
						SessionId:=TheSession.SessionId;
						UserName:=TheUser.UserName;
						SameUser:=TheCall.User.UserName=TheUser.UserName;
						Method:=TheRequest.Header.Method;
						HasResponse:=exists(TheResponse.StatusCode);
						Meta:=TheMetaData;
					</OnExecute>
					<Output title="Output" description="Output.">
						<Property name="SessionId" variable="SessionId" type="String" title="SessionId" description="SessionId."/>
						<Property name="UserName" variable="UserName" type="String" title="UserName" description="UserName."/>
						<Property name="SameUser" variable="SameUser" type="Boolean" title="SameUser" description="SameUser."/>
						<Property name="Method" variable="Method" type="String" title="Method" description="Method."/>
						<Property name="HasResponse" variable="HasResponse" type="Boolean" title="HasResponse" description="HasResponse."/>
						<Property name="Id" variable="TheId" title="Id" description="Id."/>
						<Property name="Meta" variable="Meta" optional="true" title="Meta" description="Meta."/>
					</Output>
				</Tool>
				""");

			McpClient Client = await this.Connect();
			string Expected = "{\"SessionId\":\"" + Client.SessionId + "\",\"UserName\":\"" + FullUser +
				"\",\"SameUser\":true,\"Method\":\"POST\",\"HasResponse\":true,\"Id\":";

			AssertJson(JSON.Parse(Expected + "\"abc\",\"Meta\":{\"k\":1}}"), GetStructuredContent(
				await Client.Call("tools/call", """{"name":"Test","arguments":{},"_meta":{"k":1}}""", "\"abc\"")));

			AssertJson(JSON.Parse(Expected + "77}"), GetStructuredContent(
				await Client.Call("tools/call", """{"name":"Test","arguments":{}}""", "77")));
		}

		[TestMethod]
		public async Task Test_011_CommonScript()
		{
			await this.Start(GetTool("Test", "Nr:=Counter; Counter:=Counter+1; Twice:=F(21);", """
				<Property name="Nr" variable="Nr" title="Nr" description="Nr."/>
				<Property name="Twice" variable="Twice" title="Twice" description="Twice."/>
				""") + AddTool + "<Common>Counter:=10; F(x):=2*x; Sum:=1000; A:=1000;</Common>");

			McpClient Client = await this.Connect();
			int i;

			// Calls do not change common variables, or variables of other calls.

			for (i = 0; i < 3; i++)
				await AssertResult(Client, "Test", "{}", """{"Nr":10,"Twice":42}""");

			Task[] Tasks = new Task[50];

			for (i = 0; i < Tasks.Length; i++)
				Tasks[i] = AssertResult(Client, "Add", "{\"A\":" + i.ToString() + ",\"B\":1000}", "{\"Sum\":" + (i + 1000).ToString() + "}");

			await Task.WhenAll(Tasks);
		}

		[TestMethod]
		public async Task Test_012_Privileges()
		{
			await this.Start(AddTool + """
				<Tool name="Secret" title="Secret" description="Secret." canModifyEnvironment="false" canDestroyEnvironment="false" idempotent="true" openWorldAccess="false">
					<RequiredPrivilege>OAUTH.Scope.MCP.Test.Tools.Secret</RequiredPrivilege>
					<Input/>
					<OnExecute>X:=1</OnExecute>
					<Output title="Output" description="Output."><Property name="X" variable="X" title="X" description="X"/></Output>
				</Tool>
				<Prompt name="SecretPrompt" title="Secret" description="Secret.">
					<RequiredPrivilege>OAUTH.Scope.MCP.Test.Prompts.Secret</RequiredPrivilege>
					<Input/>
					<PromptMessage role="User">
						<OnExecute>X:="Hello"</OnExecute>
						<Output title="Output" description="Output."><Property name="X" variable="X" title="X" description="X"/></Output>
					</PromptMessage>
				</Prompt>
				""");

			McpClient Full = await this.Connect(FullUser, Scopes);
			McpClient Limited = await this.Connect(LimitedUser, Scopes);
			McpClient PromptsOnly = await this.Connect(PromptUser, "MCP:Test:Prompts");
			McpClient Anonymous = new(TestResource, null);
			await Anonymous.Initialize();

			await AssertResult(Full, "Secret", "{}", """{"X":1}""");
			await AssertResult(Limited, "Add", """{"A":1}""", """{"Sum":6}""");
			await AssertHttpError(Limited, 403, "tools/call", """{"name":"Secret","arguments":{}}""");
			await AssertHttpError(Limited, 403, "prompts/get", """{"name":"SecretPrompt","arguments":{}}""");
			await AssertHttpError(PromptsOnly, 403, "tools/call", """{"name":"Add","arguments":{"A":1}}""");
			await AssertHttpError(Anonymous, 401, "tools/call", """{"name":"Add","arguments":{"A":1}}""");
			await AssertHttpError(Anonymous, 401, "tools/list", "{}");
			await AssertHttpError(Anonymous, 401, "prompts/get", """{"name":"SecretPrompt","arguments":{}}""");

			// Clients find the authorization server using the challenge.

			Assert.Contains("resource_metadata=\"" + BaseUrl + "/.well-known/oauth-protected-resource" +
				TestResource + "\"", Anonymous.LastChallenge);

			Assert.AreEqual("Add,Secret", await GetNames(Full, "tools"));
			Assert.AreEqual("Add", await GetNames(Limited, "tools"));
			Assert.AreEqual(string.Empty, await GetNames(PromptsOnly, "tools"));
			Assert.AreEqual("SecretPrompt", await GetNames(Full, "prompts"));
			Assert.AreEqual(string.Empty, await GetNames(Limited, "prompts"));
			Assert.AreEqual("SecretPrompt", await GetNames(PromptsOnly, "prompts"));
		}

		[TestMethod]
		public async Task Test_013_ServerWithoutScopes()
		{
			await this.WriteModel("Test.mcp", TestResource, string.Empty, AddTool);
			this.manager = await McpModelsManager.Create(this.server, this.folder, null);

			McpClient Client = new(TestResource, null);
			await Client.Initialize();

			await AssertResult(Client, "Add", """{"A":1}""", """{"Sum":6}""");
			Assert.AreEqual("Add", await GetNames(Client, "tools"));
		}

		#endregion

		#region Prompts

		[TestMethod]
		public async Task Test_014_Prompts()
		{
			await this.Start("""
				<Prompt name="Review" title="Review title" description="Reviews an article.">
					<Input>
						<StringArgument name="Title" title="Title" description="Title of article." maxLength="50"/>
						<IntegerArgument name="Count" title="Count" description="Number of comments." default="3" min="1" max="10"/>
						<EnumArgument name="Tone" title="Tone" description="Tone to use." optional="true">
							<EnumValue value="Kind" title="Kind"/>
							<EnumValue value="Strict" title="Strict"/>
						</EnumArgument>
					</Input>
					<PromptMessage role="User">
						<OnExecute>Text:="Review "+Title+" "+(Count+1)+" "+(Tone??"-");</OnExecute>
						<Output title="Message" description="Message."><Property name="Text" variable="Text" title="Text" description="Text"/></Output>
					</PromptMessage>
					<PromptMessage role="Assistant">
						<OnExecute>T:="text"; Text:="Previous: "+Text;</OnExecute>
						<Output title="Message" description="Message.">
							<Property name="type" variable="T" title="Type" description="Type"/>
							<Property name="text" variable="Text" title="Text" description="Text"/>
						</Output>
					</PromptMessage>
					<PromptMessage role="User">
						<OnExecute/>
						<Output title="Message" description="Message."><Property name="Count" variable="Count" title="Count" description="Count"/></Output>
					</PromptMessage>
					<PromptMessage role="User">
						<OnExecute/>
						<Output title="Message" description="Message.">
							<Property name="Count" variable="Count" title="Count" description="Count"/>
							<Property name="Title" variable="Title" title="Title" description="Title"/>
						</Output>
					</PromptMessage>
				</Prompt>
				""");

			McpClient Client = await this.Connect();

			Assert.AreEqual("""{"prompts":[{"name":"Review","arguments":[{"name":"Title","required":true,"title":"Title","description":"Title of article. Maximum length: 50."},{"name":"Count","required":false,"title":"Count","description":"Number of comments. Minimum value: 1. Maximum value: 10. Default value: 3."},{"name":"Tone","required":false,"title":"Tone","description":"Tone to use. Possible values: \"Kind\", \"Strict\"."}],"title":"Review title","description":"Reviews an article.","icons":[{"src":"http://localhost:8081/Icon.png?a=1&b=%20","mimeType":"image/png"}]}]}""",
				await Client.Call("prompts/list", "{}"));

			Assert.AreEqual("""{"title":"Review title","description":"Reviews an article.","messages":[{"role":"user","content":{"type":"text","text":"Review \"X\" 4 -"}},{"role":"assistant","content":{"type":"text","text":"Previous: Review \"X\" 4 -"}},{"role":"user","content":{"type":"text","text":"3"}},{"role":"user","content":{"type":"text","text":"{\"Count\":3,\"Title\":\"\\\"X\\\"\"}"}}]}""",
				await Client.Call("prompts/get", """{"name":"Review","arguments":{"Title":"\"X\""}}"""));

			// Arguments of prompts are sent as texts.

			Assert.Contains("Review Y 8 Kind", await Client.Call("prompts/get", """{"name":"Review","arguments":{"Title":"Y","Count":"7","Tone":"Kind"}}"""));

			Assert.Contains("Invalid value for parameter Count. Maximum value: 10.",
				await Client.Call("prompts/get", """{"name":"Review","arguments":{"Title":"Y","Count":"11"}}"""));
			Assert.Contains("Invalid value for parameter Tone. Possible values: \\\"Kind\\\", \\\"Strict\\\".",
				await Client.Call("prompts/get", """{"name":"Review","arguments":{"Title":"Y","Tone":"X"}}"""));
			Assert.Contains("Missing required parameters. Not specified: Title.",
				await Client.Call("prompts/get", """{"name":"Review"}"""));
		}

		#endregion

		#region Documentation

		[TestMethod]
		public async Task Test_015_Documentation()
		{
			string Text = "*x* {1+1} <b>b</b> `c` a|b [l](http://example.com) &amp; {{3+4}}";
			string Xml = Text.Replace("&", "&amp;").Replace("<", "&lt;");

			await this.Start("<Tool name=\"Test\" title=\"T1 " + Xml + "\" description=\"D1 " + Xml + "\" " + ToolAttributes + ">" +
				"<RequiredPrivilege>OAUTH.Scope.MCP.Test.Tools.Secret</RequiredPrivilege><Input>" +
				"<StringArgument name=\"A\" title=\"T2 " + Xml + "\" description=\"D2 " + Xml + "\" default=\"V1 " + Xml + "\" maxLength=\"100\"/>" +
				"<EnumArgument name=\"B\" title=\"T3\" description=\"D3 " + Xml + "\"><EnumValue value=\"V2 " + Xml + "\" title=\"T4 " + Xml + "\"/></EnumArgument>" +
				"<DateArgument name=\"C\" title=\"T5\" description=\"D5\" default=\"2026-12-25\"/>" +
				"<UriArgument name=\"D\" title=\"T6\" description=\"D6\" default=\"http://example.com/?a={1+1}\"/>" +
				"</Input><OnExecute/><Output title=\"T7\" description=\"D7 " + Xml + "\">" +
				"<Property name=\"P1\" variable=\"A\" title=\"T8\" description=\"D8 " + Xml + "\" type=\"String\"/>" +
				"</Output></Tool>");

			string Page = await GetPage(TestResource);

			// Texts of the model are shown as they are written.

			foreach (string Label in new string[] { "T1 ", "D1 ", "D2 ", "V1 ", "D3 ", "V2 ", "T4 ", "D7 ", "D8 " })
				Assert.Contains(Label + Text, Page);

			Assert.Contains("Test *Server* {1+1}", Page);
			Assert.Contains("Server with *several* rows.", Page);
			Assert.Contains("Second paragraph: {1+1}", Page);
			Assert.Contains("OAUTH.Scope.MCP.Test.Tools.Secret", Page);
			Assert.Contains("Maximum length: 100.", Page);
			Assert.Contains("\"2026-12-25\"", Page);
			Assert.Contains("http://example.com/?a={1+1}", Page);

			// Arguments set by the server are not shown.

			Assert.DoesNotContain("JsonRpcCall", Page);
			Assert.DoesNotContain("JsonRpcId", Page);
			Assert.DoesNotContain("JsonRpcMetaData", Page);

			// The tool, as well as the methods that list and call tools, prompts and resources, require a user.

			Assert.AreEqual(9, CountAuthentication(Page, "Yes"));
			Assert.AreEqual(5, CountAuthentication(Page, "No"));
		}

		[TestMethod]
		public async Task Test_022_DocumentationWithoutScopes()
		{
			await this.WriteModel("Test.mcp", TestResource, string.Empty, AddTool);
			this.manager = await McpModelsManager.Create(this.server, this.folder, null);

			string Page = await GetPage(TestResource);

			Assert.AreEqual(0, CountAuthentication(Page, "Yes"));
			Assert.AreEqual(14, CountAuthentication(Page, "No"));
		}

		private static int CountAuthentication(string Page, string Value)
		{
			return Regex.Count(Page, "Required:\\s*</td>\\s*<td[^>]*>\\s*" + Value + "\\s*</td>");
		}

		#endregion

		#region Files

		[TestMethod]
		public async Task Test_016_ChangedFiles()
		{
			this.manager = await McpModelsManager.Create(this.server, this.folder, null);
			await AssertServers();

			// New file

			await this.WriteModel("A.mcp", "/MCP/A", string.Empty, GetTool("T1"));
			await AssertServers("/MCP/A", "T1");
			Assert.AreEqual(1, this.events.Count("Starting MCP server model."));

			// Changed file. Sessions continue to work, and clients are notified.

			McpClient Client = new("/MCP/A", null);
			await Client.Initialize();

			await using EventStream Stream = await Client.ListenToEvents();

			await this.WriteModel("A.mcp", "/MCP/A", string.Empty, GetTool("T1") + GetTool("T2"));
			await AssertServers("/MCP/A", "T1,T2");
			Assert.AreEqual(1, this.events.Count("Restarting MCP server model"));
			Assert.AreEqual("T1,T2", await GetNames(Client, "tools"));
			await Stream.WaitFor("notifications/tools/list_changed");
			await Stream.WaitFor("notifications/prompts/list_changed");

			await this.WriteModel("A.mcp", "/MCP/A", string.Empty, GetTool("T2"));
			await AssertServers("/MCP/A", "T2");
			await Stream.WaitFor("notifications/tools/list_changed");

			// Invalid file

			await File.WriteAllTextAsync(Path.Combine(this.folder, "A.mcp"), "<McpServer");
			await this.events.WaitFor("The previous version of the MCP server is kept.");
			await AssertServers("/MCP/A", "T2");

			// File corrected

			await this.WriteModel("A.mcp", "/MCP/A", string.Empty, GetTool("T3"));
			await AssertServers("/MCP/A", "T3");

			// File renamed

			File.Move(Path.Combine(this.folder, "A.mcp"), Path.Combine(this.folder, "B.mcp"));
			await this.events.WaitFor("Stopping MCP server model.");
			await AssertServers("/MCP/A", "T3");

			// Programs that write a temporary file, and replace the original when done

			await this.WriteModel("B.tmp", "/MCP/A", string.Empty, GetTool("T4"));
			File.Move(Path.Combine(this.folder, "B.tmp"), Path.Combine(this.folder, "B.mcp"), true);
			await AssertServers("/MCP/A", "T4");

			// Changed resource name

			await this.WriteModel("B.mcp", "/MCP/B", string.Empty, GetTool("T5"));
			await AssertServers("/MCP/A", null, "/MCP/B", "T5");

			// File that is locked while it is being written

			using (FileStream fs = new(Path.Combine(this.folder, "C.mcp"), FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				fs.Write(Encoding.UTF8.GetBytes(GetModel("/MCP/C", string.Empty, GetTool("T6"))));
				fs.Flush();
				await Task.Delay(1500);
			}

			await AssertServers("/MCP/B", "T5", "/MCP/C", "T6");

			// Deleted files

			File.Delete(Path.Combine(this.folder, "B.mcp"));
			await AssertServers("/MCP/B", null, "/MCP/C", "T6");

			await this.manager.DisposeAsync();
			await AssertServers("/MCP/B", null, "/MCP/C", null);

			Assert.AreEqual(1, this.events.Count("Invalid MCP server model"));
			Assert.AreEqual(0, this.events.Count("Unable to start"));
		}

		[TestMethod]
		public async Task Test_017_ResourceConflicts()
		{
			await this.WriteModel("A.mcp", "/MCP/A", string.Empty, GetTool("T1"));
			await this.WriteModel("B.mcp", "/MCP/A", string.Empty, GetTool("T2"));
			await this.WriteModel("C.mcp", "/MCP/C", string.Empty, GetTool("T3"));

			this.manager = await McpModelsManager.Create(this.server, this.folder, null);

			await AssertServers("/MCP/A", "T1", "/MCP/C", "T3");
			Assert.AreEqual(1, this.events.Count("Unable to start MCP server model: Resource name already registered: /MCP/A"));

			// A server that conflicts with another server continues to run as before.

			await this.WriteModel("C.mcp", "/MCP/A", string.Empty, GetTool("T4"));
			await this.events.WaitFor("Unable to start MCP server model: Resource name already registered: /MCP/A", 2);
			await AssertServers("/MCP/A", "T1", "/MCP/C", "T3");

			// The resource becomes available.

			File.Delete(Path.Combine(this.folder, "A.mcp"));
			await AssertServers("/MCP/A", "T2", "/MCP/C", "T3");

			// Files exchanging resources with each other.

			await this.WriteModel("B.mcp", "/MCP/C", string.Empty, GetTool("T2"));
			await AssertServers("/MCP/A", "T4", "/MCP/C", "T2");
		}

		[TestMethod]
		public async Task Test_018_JoinedServer()
		{
			await this.Start(AddTool);

			StdioMcpServer Joined = new(this.server.GetRegisteredResources<HttpMcpServerResource>(),
				JoinedResource, "Joined", "Joined MCP Server", [], null, null);
			this.server.Register(Joined);

			McpClient Client = await this.Connect(FullUser, Scopes, JoinedResource);
			McpClient PromptsOnly = await this.Connect(PromptUser, "MCP:Test:Prompts", JoinedResource);

			await AssertResult(Client, "Add", """{"A":1}""", """{"Sum":6}""");
			await AssertHttpError(PromptsOnly, 403, "tools/call", """{"name":"Add","arguments":{"A":1}}""");
			Assert.AreEqual("Add", await GetNames(Client, "tools"));
			Assert.AreEqual(string.Empty, await GetNames(PromptsOnly, "tools"));

			// Changes are visible in the joined server.

			await this.WriteModel("Test.mcp", TestResource, "MCP:Test", GetTool("T1"));
			await AssertNames(Client, "T1");

			await this.WriteModel("Test2.mcp", "/MCP/Test2", "MCP:Test", GetTool("T2"));
			await AssertNames(Client, "T1,T2");

			File.Delete(Path.Combine(this.folder, "Test.mcp"));
			await AssertNames(Client, "T2");
		}

		[TestMethod]
		[DataRow("<Name>Test</Name>", "<Name2>Test</Name2>", "Name2")]
		[DataRow("resourceName=\"/MCP/Test\"", "resourceName=\"MCP/Test\"", "Resource names must start with /")]
		[DataRow("scopeRoot=\"MCP:Test\"", "scopeRoot=\"MCP Test\"", "Invalid scope root: MCP Test")]
		[DataRow("<WebSite>https://example.com/A%20B", "<WebSite>/Index.md", "WebSite is not an absolute URI: /Index.md")]
		[DataRow("name=\"Add\"", "name=\"Add two\"", "Names of tools and prompts can only contain letters A-Z, digits, underscores, hyphens and periods: Add two")]
		[DataRow("name=\"Add\"", "name=\"Add\" iconsMethod=\"GetIcons\"", "There is no method returning icons with the name GetIcons.")]
		[DataRow("name=\"A\"", "name=\"A B\"", "Argument name cannot be used as a variable name: A B")]
		[DataRow("name=\"A\"", "name=\"b\"", "Argument defined more than once: B")]
		[DataRow("default=\"5\"", "default=\"11\" max=\"10\"", "Invalid value of attribute default for argument B. Maximum value: 10.")]
		[DataRow("<Input>", "<RequiredPrivilege> </RequiredPrivilege><Input>", "A required privilege is empty.")]
		[DataRow("Sum:=A+B;", "Sum:=(A+B;", "")]
		[DataRow("variable=\"Sum\"", "variable=\"\"", "No variable defined for the output property Sum.")]
		[DataRow("type=\"Integer\"", "type=\"Int\"", "Int")]
		[DataRow("</Output>", "</Output><MetaData name=\"N\" type=\"xs:int\" value=\"X\"/>", "Value of meta-data N is not of type xs:int: X")]
		[DataRow("</Tool>", "</Tool>" + AddTool, "Tool defined more than once: Add")]
		[DataRow("</Tool>", "</Tool><Common>error(\"Not available\")</Common>", "Not available")]
		public async Task Test_019_InvalidModels(string Text, string NewText, string Message)
		{
			string Model = GetModel(TestResource, "MCP:Test", AddTool);
			Assert.Contains(Text, Model);

			string FileName = Path.Combine(this.folder, "Test.mcp");
			await File.WriteAllTextAsync(FileName, Model.Replace(Text, NewText));

			Exception ex = await Assert.ThrowsAsync<Exception>(() => McpServerModel.Create(FileName, this.server, null));

			Assert.Contains(Message, ex.Message);
			await AssertServers(TestResource, null);
		}

		#endregion

		#region Protocol

		[TestMethod]
		public async Task Test_020_Ping()
		{
			await this.Start(AddTool);

			McpClient Client = new(TestResource, null);
			Assert.AreEqual("{}", await Client.Call("ping", null));

			Client = await this.Connect();
			Assert.AreEqual("{}", await Client.Call("ping", null));
			Assert.AreEqual("{}", await Client.Call("ping", "{}"));
			Assert.AreEqual("{}", await Client.Call("ping", """{"_meta":{"progressToken":1}}"""));
		}

		[TestMethod]
		[DataRow("notifications/cancelled", """{"requestId":1001,"reason":"Timeout"}""")]
		[DataRow("notifications/cancelled", """{"requestId":"A"}""")]
		[DataRow("notifications/cancelled", "{}")]
		[DataRow("notifications/roots/list_changed", null)]
		public async Task Test_021_Notifications(string Method, string Parameters)
		{
			await this.Start(AddTool);

			McpClient Client = await this.Connect();
			using HttpResponseMessage Response = await Client.Send(Method, Parameters, null);

			Assert.AreEqual(202, (int)Response.StatusCode);
			Assert.AreEqual(string.Empty, await Response.Content.ReadAsStringAsync());

			await AssertNames(Client, "Add");
		}

		[TestMethod]
		public async Task Test_023_SimultaneousCalls()
		{
			// All calls use the same parsed script. Arguments and results of one call must not be seen by another.

			await this.Start("<Tool name=\"Test\" title=\"Test\" description=\"Test.\" " + ToolAttributes + """
				>
					<Input>
						<StringArgument name="Text" title="Text" description="A text."/>
					</Input>
					<OnExecute>
						<![CDATA[
						Wrong:=0;
						Name:="Name"+Text;
						foreach i in 1..200 do
						(
							Builder:=Create(System.Text.StringBuilder,Name);
							Builder.Append(Name);
							Number:=0;
							System.Int32.TryParse(Text,Number);
							if Builder.ToString()!=Name+Name or Str(Number)!=Text then Wrong:=Wrong+1
						)
						]]>
					</OnExecute>
					<Output title="Output" description="Output.">
						<Property name="Text" variable="Text" title="Text" description="The text."/>
						<Property name="Wrong" variable="Wrong" title="Wrong" description="Number of errors."/>
					</Output>
				</Tool>
				""");

			McpClient Client = await this.Connect();
			Task[] Tasks = new Task[20];

			for (int i = 0; i < Tasks.Length; i++)
				Tasks[i] = AssertResult(Client, "Test", "{\"Text\":\"" + (1000 + i).ToString() + "\"}", "{\"Text\":\"" + (1000 + i).ToString() + "\",\"Wrong\":0}");

			await Task.WhenAll(Tasks);
		}

		/// <summary>
		/// The scope of the token decides which tools the client can use. What the tools can do on behalf of the user, depends on the
		/// privileges of the user itself. If the server does not have scopes, the scope of the token limits these privileges.
		/// </summary>
		[TestMethod]
		public async Task Test_024_ScopeOfToken()
		{
			this.users[FullUser] = new RequestOriginUser(FullUser, TestPassword, [.. this.users[FullUser].Privileges, "Calendar.Edit"]);
			await this.Start(AddTool + EditTool);

			McpClient Client = await this.Connect();
			McpClient PromptsOnly = await this.Connect(FullUser, "MCP:Test:Prompts");

			Assert.AreEqual("Add,Edit", await GetNames(Client, "tools"));
			await AssertResult(Client, "Edit", "{}", """{"Edit":true,"Delete":false}""");

			Assert.AreEqual(string.Empty, await GetNames(PromptsOnly, "tools"));
			await AssertHttpError(PromptsOnly, 403, "tools/call", """{"name":"Add","arguments":{"A":1}}""");
			Assert.Contains("error=\"insufficient_scope\"", PromptsOnly.LastChallenge);
			Assert.Contains("scope=\"MCP:Test:Prompts MCP:Test:Tools\"", PromptsOnly.LastChallenge);

			// Server without scopes

			await this.WriteModel("NoScopes.mcp", "/NoScopes", string.Empty, AddTool + EditTool);
			await this.events.WaitFor("Starting MCP server model.", 2);

			Client = await this.Connect(FullUser, Scopes, "/NoScopes");
			Assert.AreEqual("Add", await GetNames(Client, "tools"));
			await AssertHttpError(Client, 403, "tools/call", """{"name":"Edit","arguments":{}}""");

			Client = await this.Connect(FullUser, string.Empty, "/NoScopes");
			Assert.AreEqual("Add,Edit", await GetNames(Client, "tools"));
			await AssertResult(Client, "Edit", "{}", """{"Edit":true,"Delete":false}""");
		}

		/// <summary>
		/// Script can do things on behalf of the user, for instance ask for nodes. A token with a scope limits what can be done, but does
		/// not change who the user is.
		/// </summary>
		[TestMethod]
		public async Task Test_025_OriginOfRequests()
		{
			const string OriginTool = "<Tool name=\"Origin\" title=\"Origin\" description=\"Origin.\" " + ToolAttributes + """
				>
					<Input/>
					<OnExecute userVariable="User">
						Origin:=User.GetOrigin();
						From:=Origin.From;
						Edit:=Origin.HasPrivilege("Calendar.Edit");
					</OnExecute>
					<Output title="Output" description="Output.">
						<Property name="From" variable="From" title="From" description="Address of the user."/>
						<Property name="Edit" variable="Edit" type="Boolean" title="Edit" description="If the user can edit."/>
					</Output>
				</Tool>
				""";

			this.users[FullUser] = new RequestOriginUser(FullUser, TestPassword, [.. this.users[FullUser].Privileges, "Calendar.Edit"]);
			await this.Start(EditTool + OriginTool);
			await this.WriteModel("NoScopes.mcp", "/NoScopes", string.Empty, EditTool + OriginTool);
			await this.events.WaitFor("Starting MCP server model.", 2);

			McpClient Client = await this.Connect();
			await AssertResult(Client, "Origin", "{}", """{"From":"FullUser@example.org","Edit":true}""");

			Client = await this.Connect(FullUser, string.Empty, "/NoScopes");
			await AssertResult(Client, "Origin", "{}", """{"From":"FullUser@example.org","Edit":true}""");

			Client = await this.Connect(FullUser, Scopes, "/NoScopes");
			await AssertResult(Client, "Origin", "{}", """{"From":"FullUser@example.org","Edit":false}""");
		}

		private sealed class RequestOriginUser(string UserName, string Password, string[] Privileges)
			: User(UserName, Password, Privileges), IRequestOrigin
		{
			public Task<RequestOrigin> GetOrigin()
			{
				return Task.FromResult(new RequestOrigin(this.UserName + "@example.org", null, null, null, this));
			}
		}

		#endregion

		#region Helpers
		private static string GetTool(string Name)
		{
			return GetTool(Name, "X:=1;", "<Property name=\"X\" variable=\"X\" title=\"X\" description=\"X.\"/>");
		}

		private static string GetTool(string Name, string Script, string Properties)
		{
			return "<Tool name=\"" + Name + "\" title=\"" + Name + "\" description=\"" + Name + ".\" " + ToolAttributes +
				"><Input/><OnExecute><![CDATA[" + Script + "]]></OnExecute><Output title=\"Output\" description=\"Output.\">" +
				Properties + "</Output></Tool>";
		}

		private static string GetModel(string Resource, string ScopeRoot, string Contents)
		{
			return "<McpServer xmlns=\"http://waher.se/Schema/McpServer.xsd\" resourceName=\"" + Resource +
				"\" scopeRoot=\"" + ScopeRoot + "\">" + ServerHeader + Contents + "</McpServer>";
		}

		private Task WriteModel(string FileName, string Resource, string ScopeRoot, string Contents)
		{
			return File.WriteAllTextAsync(Path.Combine(this.folder, FileName), GetModel(Resource, ScopeRoot, Contents));
		}

		private async Task Start(string Contents)
		{
			await this.WriteModel("Test.mcp", TestResource, "MCP:Test", Contents);

			this.manager = await McpModelsManager.Create(this.server, this.folder, null);

			Assert.AreEqual(1, this.events.Count("Starting MCP server model."), this.events.ToString());
		}

		private Task<McpClient> Connect()
		{
			return this.Connect(FullUser, Scopes);
		}

		private Task<McpClient> Connect(string UserName, string Scope)
		{
			return this.Connect(UserName, Scope, TestResource);
		}

		private async Task<McpClient> Connect(string UserName, string Scope, string Resource)
		{
			Dictionary<string, string> Request = new()
			{
				{ "grant_type", "password" },
				{ "username", UserName },
				{ "password", this.users[UserName].PasswordHash }
			};

			if (!string.IsNullOrEmpty(Scope))
				Request["scope"] = Scope;

			using HttpClient Client = new();
			using HttpResponseMessage Response = await Client.PostAsync(BaseUrl + OAuthTokenResource.DefaultResourcePath,
				new FormUrlEncodedContent(Request));

			Dictionary<string, object> Token = (Dictionary<string, object>)JSON.Parse(await Response.Content.ReadAsStringAsync());

			McpClient Result = new(Resource, (string)Token["access_token"]);
			await Result.Initialize();

			return Result;
		}

		private static async Task<string> GetPage(string Resource)
		{
			using HttpClient Client = new();
			Client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));

			string Html = await Client.GetStringAsync(BaseUrl + Resource);

			return System.Net.WebUtility.HtmlDecode(Html);
		}

		private static void AssertJson(object Expected, object Actual)
		{
			Assert.AreEqual(JSON.Encode(Sort(Expected), false), JSON.Encode(Sort(Actual), false));
		}

		/// <summary>
		/// The order of properties has no meaning in JSON.
		/// </summary>
		private static object Sort(object Value)
		{
			if (Value is Dictionary<string, object> Object)
			{
				Dictionary<string, object> Result = [];

				foreach (string Key in Object.Keys.OrderBy(Key => Key, StringComparer.Ordinal))
					Result[Key] = Sort(Object[Key]);

				return Result;
			}
			else if (Value is object[] Items)
				return Array.ConvertAll(Items, Sort);
			else
				return Value;
		}

		private static void AssertProperties(Dictionary<string, object> Properties, params string[] NamesAndSchemas)
		{
			int i, c = NamesAndSchemas.Length;

			for (i = 0; i < c; i += 2)
			{
				Assert.IsTrue(Properties.TryGetValue(NamesAndSchemas[i], out object Schema), NamesAndSchemas[i]);
				AssertJson(JSON.Parse(NamesAndSchemas[i + 1]), Schema);
			}

			Assert.HasCount(c / 2, Properties);
		}

		private static object GetStructuredContent(string Response)
		{
			Dictionary<string, object> Result = (Dictionary<string, object>)JSON.Parse(Response);

			if (!Result.TryGetValue("structuredContent", out object Content))
				Assert.Fail(Response);

			return ((Dictionary<string, object>)Content)["result"];
		}

		private static async Task AssertResult(McpClient Client, string Tool, string Arguments, string Expected)
		{
			string Response = await Client.Call("tools/call", "{\"name\":\"" + Tool + "\",\"arguments\":" + Arguments + "}");
			AssertJson(JSON.Parse(Expected), GetStructuredContent(Response));
		}

		private static async Task AssertError(McpClient Client, string Tool, string Arguments, string Message)
		{
			AssertJson(new Dictionary<string, object>()
			{
				{ "isError", true },
				{ "content", new object[]
					{
						new Dictionary<string, object>() { { "type", "text" }, { "text", Message } }
					}
				}
			}, JSON.Parse(await Client.Call("tools/call", "{\"name\":\"" + Tool + "\",\"arguments\":" + Arguments + "}")));
		}

		private static async Task AssertHttpError(McpClient Client, int StatusCode, string Method, string Parameters)
		{
			using HttpResponseMessage Response = await Client.Send(Method, Parameters, "1");
			Assert.AreEqual(StatusCode, (int)Response.StatusCode);
		}

		private static async Task<Dictionary<string, object>> GetFirst(McpClient Client, string Type)
		{
			Dictionary<string, object> Result = (Dictionary<string, object>)JSON.Parse(await Client.Call(Type + "/list", "{}"));
			return (Dictionary<string, object>)((Array)Result[Type]).GetValue(0);
		}

		private static async Task<string> GetNames(McpClient Client, string Type)
		{
			Dictionary<string, object> Result = (Dictionary<string, object>)JSON.Parse(await Client.Call(Type + "/list", "{}"));
			List<string> Names = [];

			foreach (Dictionary<string, object> Item in (Array)Result[Type])
				Names.Add((string)Item["name"]);

			return string.Join(',', Names);
		}

		/// <summary>
		/// Waits until a client can see the expected tools.
		/// </summary>
		private static async Task AssertNames(McpClient Client, string Names)
		{
			string Current = null;

			for (int i = 0; i < 50 && (Current = await GetNames(Client, "tools")) != Names; i++)
				await Task.Delay(100);

			Assert.AreEqual(Names, Current);
		}

		/// <summary>
		/// Waits until the expected servers are available.
		/// </summary>
		/// <param name="ResourcesAndTools">Pairs of resource names and names of tools. If null, the server should not be available.</param>
		private static async Task AssertServers(params string[] ResourcesAndTools)
		{
			for (int i = 0; i < ResourcesAndTools.Length; i += 2)
			{
				string Expected = ResourcesAndTools[i + 1] ?? "404";
				string Current = null;

				for (int j = 0; j < 50; j++)
				{
					McpClient Client = new(ResourcesAndTools[i], null);

					using (HttpResponseMessage Response = await Client.Send("tools/list", "{}", "1"))
					{
						Current = ((int)Response.StatusCode).ToString();
					}

					// A server that is to be removed, can disappear between two requests.

					if (Current != "404" && Expected != "404")
					{
						await Client.Initialize();
						Current = await GetNames(Client, "tools");
					}

					if (Current == Expected)
						break;

					await Task.Delay(100);
				}

				Assert.AreEqual(Expected, Current, ResourcesAndTools[i]);
			}
		}

		private class McpClient(string Resource, string AccessToken)
		{
			private static readonly HttpClient client = new();
			private int id = 1000;

			public string SessionId { get; private set; } = string.Empty;
			public string LastChallenge { get; private set; } = string.Empty;

			public async Task<string> Initialize()
			{
				string Result = await this.Call("initialize", """{"protocolVersion":"2025-11-25","capabilities":{},"clientInfo":{"name":"Test","version":"1.0"}}""");
				using HttpResponseMessage Response = await this.Send("notifications/initialized", null, null);

				Assert.IsTrue(Response.IsSuccessStatusCode);

				return Result;
			}

			public Task<string> Call(string Method, string Parameters)
			{
				return this.Call(Method, Parameters, Interlocked.Increment(ref this.id).ToString());
			}

			public async Task<string> Call(string Method, string Parameters, string Id)
			{
				using HttpResponseMessage Response = await this.Send(Method, Parameters, Id);
				string s = await Response.Content.ReadAsStringAsync();

				Assert.IsTrue(Response.IsSuccessStatusCode, Method + ": " + Response.StatusCode + " " + s);

				if (Response.Headers.TryGetValues("MCP-Session-Id", out IEnumerable<string> SessionIds))
					this.SessionId = string.Concat(SessionIds);

				Dictionary<string, object> Message = (Dictionary<string, object>)JSON.Parse(s);
				Assert.AreEqual(Id, JSON.Encode(Message["id"], false));
				Assert.IsTrue(Message.TryGetValue("result", out object Result), s);

				return JSON.Encode(Result, false);
			}

			public async Task<HttpResponseMessage> Send(string Method, string Parameters, string Id)
			{
				using HttpRequestMessage Request = this.CreateRequest(HttpMethod.Post);

				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				Request.Content = new StringContent("{\"jsonrpc\":\"2.0\",\"method\":\"" + Method + "\"" +
					(Id is null ? string.Empty : ",\"id\":" + Id) +
					(Parameters is null ? string.Empty : ",\"params\":" + Parameters) + "}",
					Encoding.UTF8, "application/json");

				HttpResponseMessage Response = await client.SendAsync(Request);
				this.LastChallenge = Response.Headers.WwwAuthenticate.ToString();

				return Response;
			}

			private HttpRequestMessage CreateRequest(HttpMethod Method)
			{
				HttpRequestMessage Request = new(Method, BaseUrl + Resource);

				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
				Request.Headers.TryAddWithoutValidation("MCP-Protocol-Version", "2025-11-25");

				if (!string.IsNullOrEmpty(this.SessionId))
					Request.Headers.TryAddWithoutValidation("MCP-Session-Id", this.SessionId);

				if (!string.IsNullOrEmpty(AccessToken))
					Request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", AccessToken);

				return Request;
			}

			public async Task<EventStream> ListenToEvents()
			{
				using HttpRequestMessage Request = this.CreateRequest(HttpMethod.Get);
				HttpResponseMessage Response = await client.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead);

				Assert.AreEqual("text/event-stream", Response.Content.Headers.ContentType?.MediaType);

				return new EventStream(Response, new StreamReader(await Response.Content.ReadAsStreamAsync()));
			}
		}

		private sealed class EventStream(HttpResponseMessage Response, StreamReader Reader) : IAsyncDisposable
		{
			public async Task WaitFor(string Text)
			{
				using CancellationTokenSource Timeout = new(10000);
				string Row;

				do
				{
					Row = await Reader.ReadLineAsync(Timeout.Token);
					Assert.IsNotNull(Row, "Stream closed.");
				}
				while (!Row.Contains(Text));
			}

			public ValueTask DisposeAsync()
			{
				Reader.Dispose();
				Response.Dispose();

				return ValueTask.CompletedTask;
			}
		}

		private sealed class CollectingSink() : EventSink("Collecting Event Sink")
		{
			private readonly List<string> messages = [];

			public override Task Queue(Event Event)
			{
				lock (this.messages)
				{
					this.messages.Add(Event.Message);
				}

				return Task.CompletedTask;
			}

			public int Count(string Text)
			{
				lock (this.messages)
				{
					return this.messages.FindAll(Message => Message.Contains(Text)).Count;
				}
			}

			public bool Contains(string Text)
			{
				return this.Count(Text) > 0;
			}

			public void Clear()
			{
				lock (this.messages)
				{
					this.messages.Clear();
				}
			}

			public Task WaitFor(string Text)
			{
				return this.WaitFor(Text, 1);
			}

			public async Task WaitFor(string Text, int Count)
			{
				for (int i = 0; i < 100 && this.Count(Text) < Count; i++)
					await Task.Delay(100);

				Assert.IsGreaterThanOrEqualTo(Count, this.Count(Text), this.ToString());
			}

			public override string ToString()
			{
				lock (this.messages)
				{
					return string.Join("\r\n", this.messages);
				}
			}
		}

		#endregion
	}
}
