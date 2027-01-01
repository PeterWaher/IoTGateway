using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.Mcp;
using Waher.Networking.HTTP.Mcp.Model;
using Waher.Networking.HTTP.Mcp.Model.Attributes;
using Waher.Networking.HTTP.Mcp.Model.Server;
using Waher.Runtime.Inventory;
using Waher.Security.JWT;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests which values users are required to provide in forms elicited by MCP servers.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class McpInputFormTests
	{
		private const string BaseUrl = "http://localhost:8081";
		private const string FormsResource = "/MCP/Forms";

		private HttpServer server;
		private JwtFactory jwtFactory;
		private FormClient client;

		[TestInitialize]
		public void TestInitialize()
		{
			this.jwtFactory = JwtFactory.CreateHmacSha256(BaseUrl);

			Types.SetModuleParameter("JWT", this.jwtFactory);

			this.server = new HttpServer(8081);
			this.server.Register(new FormsMcpServer());
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.client?.Dispose();
			this.client = null;

			await this.server.DisposeAsync();
			this.jwtFactory.Dispose();
		}

		/// <summary>
		/// The object decides what is required, not how its members are declared.
		/// </summary>
		[TestMethod]
		[Timeout(20000)]
		[DataRow("", "")]
		[DataRow("Text", "Text")]
		[DataRow("Text,Color,Day,Property", "Color,Day,Property,Text")]
		public async Task Test_01_Required_Fields_On_Page(string Required, string Expected)
		{
			string Html = await this.GetForm("Decide", Required);

			Assert.AreEqual(Expected, GetRequiredFields(Html));
			Assert.DoesNotContain("novalidate", Html);

			foreach (string Name in new string[] { "Text", "LongText", "Color", "Day", "Property", "Checked" })
			{
				Match Label = Regex.Match(Html, "<label for=\"" + Name + "\">([^<]*)</label>");

				Assert.IsTrue(Label.Success, Html);
				Assert.AreEqual(Array.IndexOf(Expected.Split(','), Name) >= 0, Label.Groups[1].Value.EndsWith("(Required)"), Label.Value);
			}
		}

		/// <summary>
		/// Browsers only check the input, if the object knows what is required.
		/// </summary>
		[TestMethod]
		[Timeout(20000)]
		public async Task Test_02_Other_Forms_Are_Not_Checked_By_Browser()
		{
			string Html = await this.GetForm("Declared", string.Empty);

			Assert.Contains("novalidate=", Html);
			Assert.AreEqual("LongText", GetRequiredFields(Html));   // A check box always has a value.
		}

		/// <summary>
		/// Browsers select the first option, if none is selected. It must be possible not to select a value.
		/// </summary>
		[TestMethod]
		[Timeout(20000)]
		[DataRow(null, "null")]
		[DataRow("", "null")]
		[DataRow("Blue", "Blue")]
		public async Task Test_03_Optional_Enumerations(string Selected, string Expected)
		{
			string Html = await this.GetForm("Decide", string.Empty);
			Match Options = Regex.Match(Html, "<select[^>]*name=\"Color\"[^>]*>(.*?)</select>", RegexOptions.Singleline);

			Assert.IsTrue(Options.Success, Html);
			Assert.StartsWith("<option value=\"\"></option>", Options.Groups[1].Value.Trim());
			Assert.DoesNotContain("selected", Options.Value);
			Assert.HasCount(3, Regex.Matches(Options.Value, "<option"));

			Match Mandatory = Regex.Match(Html, "<select[^>]*name=\"Mandatory\"[^>]*>(.*?)</select>", RegexOptions.Singleline);

			Assert.IsTrue(Mandatory.Success, Html);
			Assert.HasCount(2, Regex.Matches(Mandatory.Value, "<option"));
			Assert.HasCount(1, Regex.Matches(Mandatory.Value, "selected=\"selected\""));

			Dictionary<string, string> Fields = [];

			if (Selected is not null)
				Fields["Color"] = Selected;

			Assert.Contains("Color: " + Expected, await this.client.Submit(Html, Fields));
		}

		/// <summary>
		/// Clients that display the form themselves are also told what is required.
		/// </summary>
		[TestMethod]
		[Timeout(20000)]
		[DataRow("Decide", "", "[]")]
		[DataRow("Decide", "Text,Day,Property", "[\"Day\",\"Text\",\"Property\"]")]
		[DataRow("Declared", "", null)]
		public async Task Test_04_Required_Fields_In_Schema(string Tool, string Required, string Expected)
		{
			this.client = await FormClient.Connect(BaseUrl + FormsResource, "form");

			Dictionary<string, object> Schema = (Dictionary<string, object>)(await this.client.CallTool(Tool, Required))["requestedSchema"];

			Assert.IsTrue(((Dictionary<string, object>)Schema["properties"]).ContainsKey("Text"));

			if (Expected is null)
				Assert.IsFalse(Schema.ContainsKey("required"));
			else
				Assert.AreEqual(Expected, JSON.Encode(Schema["required"], false));
		}

		/// <summary>
		/// Browsers send text using the encoding of the page, without specifying it.
		/// </summary>
		[TestMethod]
		[Timeout(20000)]
		[DataRow("Räksmörgås")]
		[DataRow("Ж中€🙂")]
		public async Task Test_05_Encoding_Of_Text(string Text)
		{
			string Html = await this.GetForm("Declared", string.Empty);

			Assert.Contains(JSON.Encode(Text), await this.client.Submit(Html, new Dictionary<string, string>()
			{
				{ "Text", Text },
				{ "LongText", "x" }
			}));
		}

		private async Task<string> GetForm(string Tool, string Required)
		{
			this.client = await FormClient.Connect(BaseUrl + FormsResource, "url");

			return await this.client.GetPage((string)(await this.client.CallTool(Tool, Required))["url"]);
		}

		private static string GetRequiredFields(string Html)
		{
			List<string> Names = [];

			foreach (Match M in Regex.Matches(Html, "<(input|select|textarea)[^>]*>"))
			{
				if (Regex.IsMatch(M.Value, " required[ =/>]"))
					Names.Add(Regex.Match(M.Value, " name=\"([^\"]*)\"").Groups[1].Value);
			}

			Names.Sort(StringComparer.Ordinal);

			return string.Join(",", Names);
		}

		private enum Color
		{
			Red,
			Blue
		}

		/// <summary>
		/// Input object, where the declarations decide what is required.
		/// </summary>
		private class DeclaredInput
		{
			[McpStringParameter("Text", "Optional text, by declaration.", 0, 10)]
			public string Text = null;

			[McpStringParameter("Long Text", "Required text, by declaration.", 1, 100)]
			public string LongText = string.Empty;

			[McpParameter("Checked", "Check box.")]
			public bool Checked = false;
		}

		/// <summary>
		/// Input object that decides itself what is required.
		/// </summary>
		private class DecidedInput(string[] Required) : DeclaredInput, IUserInputRequirements
		{
			[McpParameter("Color", "Optional color, by declaration.")]
			[McpEnumValue(McpInputFormTests.Color.Red, "Red color")]
			[McpEnumValue(McpInputFormTests.Color.Blue, "Blue color")]
			public Color? Color = null;

			[McpParameter("Mandatory", "Color that always has a value.")]
			[McpEnumValue(McpInputFormTests.Color.Red, "Red color")]
			[McpEnumValue(McpInputFormTests.Color.Blue, "Blue color")]
			public Color Mandatory = McpInputFormTests.Color.Blue;

			[McpDateParameter("Day", "Optional date, by declaration.")]
			public DateTime? Day = null;

			[McpStringParameter("Property", "Optional property, by declaration.", 0, 10)]
			public string Property { get; set; }

			public bool IsRequired(string Name) => Array.IndexOf(Required, Name) >= 0;
		}

		/// <summary>
		/// Server without scopes, i.e. no login is required.
		/// </summary>
		private sealed class FormsMcpServer()
			: HttpMcpServerResource(FormsResource, "Forms", "Forms", "1.0", "Server used to test forms.", [], null, string.Empty, null)
		{
			[McpServerTool("Decide", "Displays a form, where the object decides what is required.", "", false, false, true, false)]
			[return: McpParameter("Result", "Input received.")]
			public async Task<string> Decide(IJsonRpcCall Call, [McpStringParameter("Required", "Names of required fields.")] string Required)
			{
				DecidedInput Input = new(Required.Split(',', StringSplitOptions.RemoveEmptyEntries));
				await this.Elicit(Call, Input);

				return "Color: " + (Input.Color?.ToString() ?? "null");
			}

			[McpServerTool("Declared", "Displays a form, where the declarations decide what is required.", "", false, false, true, false)]
			[return: McpParameter("Result", "Input received.")]
			public async Task<string> Declared(IJsonRpcCall Call, [McpStringParameter("Required", "Not used.")] string Required)
			{
				DeclaredInput Input = new();
				await this.Elicit(Call, Input);

				return Required + Input.Text;
			}

			private async Task Elicit<T>(IJsonRpcCall Call, T Input)
				where T : class
			{
				if (!(await this.ElicitUserInput(Call, "Provide input.", Input, false, await this.TryGetMcpSession(Call), 5000) ?? false))
					throw new Exception("No input.");
			}
		}

		/// <summary>
		/// MCP client that calls a tool, and handles the form the server elicits.
		/// </summary>
		private sealed class FormClient(string Endpoint) : IDisposable
		{
			private readonly HttpClient client = new();
			private StreamReader events;
			private string sessionId;
			private string url;
			private Task<string> toolCall;

			public static async Task<FormClient> Connect(string Endpoint, string ElicitationMode)
			{
				FormClient Result = new(Endpoint);

				await Result.Post("{\"jsonrpc\":\"2.0\",\"id\":1,\"method\":\"initialize\",\"params\":{\"protocolVersion\":\"2025-11-25\"," +
					"\"capabilities\":{\"elicitation\":{\"" + ElicitationMode + "\":{}}},\"clientInfo\":{\"name\":\"Test\",\"version\":\"1.0\"}}}");
				await Result.Post("{\"jsonrpc\":\"2.0\",\"method\":\"notifications/initialized\"}");

				using HttpRequestMessage Request = Result.CreateRequest(HttpMethod.Get);
				HttpResponseMessage Response = await Result.client.SendAsync(Request, HttpCompletionOption.ResponseHeadersRead);

				Response.EnsureSuccessStatusCode();
				Result.events = new StreamReader(await Response.Content.ReadAsStreamAsync());

				string Row = await Result.events.ReadLineAsync();   // The server listens to events after sending a comment.
				Assert.StartsWith(":", Row);
				await Task.Delay(50);

				return Result;
			}

			public void Dispose()
			{
				this.events?.Dispose();
				this.client.Dispose();
			}

			private HttpRequestMessage CreateRequest(HttpMethod Method)
			{
				HttpRequestMessage Request = new(Method, Endpoint);

				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
				Request.Headers.TryAddWithoutValidation("MCP-Protocol-Version", "2025-11-25");

				if (!string.IsNullOrEmpty(this.sessionId))
					Request.Headers.TryAddWithoutValidation("MCP-Session-Id", this.sessionId);

				return Request;
			}

			private async Task<string> Post(string Json)
			{
				using HttpRequestMessage Request = this.CreateRequest(HttpMethod.Post);

				Request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
				Request.Content = new StringContent(Json, Encoding.UTF8, "application/json");

				using HttpResponseMessage Response = await this.client.SendAsync(Request);
				string Body = await Response.Content.ReadAsStringAsync();

				Assert.IsTrue(Response.IsSuccessStatusCode, Response.StatusCode + ": " + Body);

				if (Response.Headers.TryGetValues("MCP-Session-Id", out IEnumerable<string> Values))
					this.sessionId = string.Concat(Values);

				return Body;
			}

			/// <summary>
			/// Calls a tool, and returns the parameters of the elicitation request of the server.
			/// </summary>
			public async Task<Dictionary<string, object>> CallTool(string Name, string Required)
			{
				this.toolCall = this.Post(JSON.Encode(new Dictionary<string, object>()
				{
					{ "jsonrpc", "2.0" },
					{ "id", 2 },
					{ "method", "tools/call" },
					{ "params", new Dictionary<string, object>()
						{
							{ "name", Name },
							{ "arguments", new Dictionary<string, object>() { { "Required", Required } } }
						}
					}
				}, false));

				using CancellationTokenSource Cancel = new(10000);

				while (true)
				{
					string Row = await this.events.ReadLineAsync(Cancel.Token);
					Assert.IsNotNull(Row, "Stream closed.");

					if (Row.StartsWith("data:") &&
						JSON.Parse(Row[5..]) is Dictionary<string, object> Message &&
						Message.TryGetValue("method", out object Method) &&
						Method.ToString() == "elicitation/create")
					{
						return (Dictionary<string, object>)Message["params"];
					}
				}
			}

			public async Task<string> GetPage(string Url)
			{
				this.url = Url;
				return await this.client.GetStringAsync(Url);
			}

			/// <summary>
			/// Submits a form, and returns the result of the tool.
			/// </summary>
			public async Task<string> Submit(string Html, Dictionary<string, string> Fields)
			{
				using MultipartFormDataContent Form = new()
				{
					{ new StringContent(Regex.Match(Html, "name='_p_' value='([^']*)'").Groups[1].Value), "\"_p_\"" },
					{ new StringContent("true"), "\"_r_\"" }
				};

				foreach (KeyValuePair<string, string> P in Fields)
					Form.Add(new StringContent(P.Value), "\"" + P.Key + "\"");

				foreach (HttpContent Field in Form)
					Field.Headers.ContentType = null;   // Browsers only specify the name.

				using HttpResponseMessage Response = await this.client.PostAsync(this.url, Form);
				Assert.IsTrue(Response.IsSuccessStatusCode, await Response.Content.ReadAsStringAsync());

				return await this.toolCall;
			}
		}
	}
}
