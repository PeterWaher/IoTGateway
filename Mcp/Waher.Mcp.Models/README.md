# Waher.Mcp.Models

Generate MCP servers from XML models. Models define tools and prompts and use Waher Script for processing.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Models
```

## Initializing the type inventory

The servers evaluate the Waher Script defined in the models, and the script engine finds functions, constants and keywords through `Waher.Runtime.Inventory`. The library builds on `Waher.Networking.HTTP.Mcp`, which finds MCP content block types the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Mcp.Models.McpModelsManager).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Toon.TOON).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Content.Xsl.XSL).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Networking.HTTP.Mcp.HttpMcpServerResource).Assembly,
    typeof(Waher.Networking.HTTP.OAuth.HttpProtectedResource).Assembly,
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Networking.XMPP.Provisioning.ProvisioningClient).Assembly,
    typeof(Waher.Networking.XMPP.Sensor.SensorClient).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Counters.RuntimeCounters).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Content.Functions.Encoding.Base64Encode).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly,
    typeof(Waher.Security.JWS.JwsAlgorithm).Assembly,
    typeof(Waher.Security.JWT.JwtToken).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly,
    typeof(Waher.Security.Users.Users).Assembly,
    typeof(Waher.Things.ThingReference).Assembly,
    typeof(Waher.Things.Http.HttpModule).Assembly,
    typeof(Waher.Things.Metering.MeteringTopology).Assembly);
```

When a database provider is registered with `Waher.Persistence`, also include its assemblies and the assemblies containing your persisted classes. For `Waher.Persistence.Files`, add `typeof(Waher.Persistence.Files.FilesProvider).Assembly` and `typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly`.

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Point `McpModelsManager.Create` at the directory containing the `*.mcp` model files and the host's HTTP server. Keep the manager alive for the lifetime of the servers and dispose it when shutting down. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Models;

var models = await McpModelsManager.Create(server, "Models", null);
```

Each file defines one MCP server. Files can be added, changed and removed while the application is running: the corresponding servers are started, replaced and stopped, and connected clients are informed. Errors in model files are logged in the event log. If a changed file contains errors, the previous version of the server is kept.

The IoT Gateway creates a manager when it starts. It reads model files from the `MCP\Models` folder, in the folder where the gateway stores its data.

## Model files

The following file defines an MCP server with a tool and a prompt:

```xml
<?xml version="1.0" encoding="utf-8" ?>
<McpServer xmlns="http://waher.se/Schema/McpServer.xsd" resourceName="/MCP/Calendar" scopeRoot="MCP:Calendar">
	<Name>Calendar</Name>
	<Title>Calendar</Title>
	<Version>1.0</Version>
	<Description>Calculates with dates.</Description>
	<Instructions>Use this server to calculate with dates.</Instructions>
	<Tool name="DaysBetween" title="Days between dates" description="Calculates the number of days between two dates."
	      canModifyEnvironment="false" canDestroyEnvironment="false" idempotent="true" openWorldAccess="false">
		<RequiredPrivilege>OAUTH.Scope.MCP.Calendar.Tools.DaysBetween</RequiredPrivilege>
		<Input>
			<DateArgument name="FirstDate" title="First date" description="Date to count from."/>
			<DateArgument name="LastDate" title="Last date" description="Date to count to."/>
		</Input>
		<OnExecute><![CDATA[
			if LastDate<FirstDate then error("The last date precedes the first date.");

			Days:=(LastDate-FirstDate).Days;
			Weekday:=LastDate.DayOfWeek
		]]></OnExecute>
		<Output title="Result" description="Result of the calculation.">
			<Property name="Days" variable="Days" title="Days" description="Number of days." type="Integer"/>
			<Property name="Weekday" variable="Weekday" title="Weekday" description="Weekday of the last date." type="String"/>
		</Output>
	</Tool>
	<Prompt name="PlanMeeting" title="Plan a meeting" description="Asks for a suitable day for a meeting.">
		<Input>
			<StringArgument name="Subject" title="Subject" description="What the meeting is about." maxLength="100"/>
		</Input>
		<PromptMessage role="User">
			<OnExecute><![CDATA[
				Type:="text";
				Text:="Suggest a working day, at least five days from now, for a meeting about: "+Subject
			]]></OnExecute>
			<Output title="Message" description="Message to send to the model.">
				<Property name="type" variable="Type" title="Type" description="Type of message."/>
				<Property name="text" variable="Text" title="Text" description="Text of message."/>
			</Output>
		</PromptMessage>
	</Prompt>
</McpServer>
```

The [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Mcp/Waher.Mcp.Models/Schema/McpServer.xsd) defines all elements and attributes, and the order in which the elements appear.

- `resourceName` is the address of the MCP server on the web server. When opened in a browser, it shows a page describing the server, its tools and its prompts.
- `scopeRoot` is the first part of the OAuth scopes used by the server. In the example, clients use the scopes `MCP:Calendar:Tools` and `MCP:Calendar:Prompts`. The corresponding user privileges are `OAUTH.Scope.MCP.Calendar.Tools` and `OAUTH.Scope.MCP.Calendar.Prompts`. If `scopeRoot` is empty, users only need to log in to use tools and prompts that require privileges. Clients that have been given a token with a scope can only use the tools and prompts covered by it. A token without a scope gives the client all rights of the user.
- `RequiredPrivilege` is a privilege users need, apart from the privileges of the scopes, to use the tool or prompt. Tools and prompts are only listed for users who can use them. Only the user needs the privilege: the scope of the client's token does not have to cover it, unless `scopeRoot` is empty.
- `Common` can be added as the last element. It contains script that is evaluated once, when the file is loaded. Functions and variables it defines can be used by all tools and prompts.

### Arguments

Arguments are checked before the script is evaluated. In script, they are available as variables with the same names.

| Element | Value in script |
|---------|-----------------|
| `StringArgument`, `EMailArgument`, `PasswordArgument`, `EnumArgument` | String |
| `IntegerArgument`, `FloatingPointArgument` | Number |
| `BooleanArgument` | Boolean value |
| `DateArgument`, `DateTimeArgument` | Date and time |
| `MultiSelectArgument` | Array containing the selected values |
| `UriArgument` | `System.Uri` object |
| `FileUploadArgument` | Contents of the file, as an array of bytes. Clients send the contents BASE64-encoded. |

Clients do not need to provide arguments that have a `default` value, or that are marked with `optional="true"`. Optional arguments without a default value are `null` in script, if they are not provided.

Values of arguments come from clients. Use them as values only, for example in the `where` clause of a `select` statement. Do not use them to build script or SQL that is then evaluated.

### Script

Script in `OnExecute` calculates the result, and assigns it to variables. Use `error("Message")` to send an error message to the client. Other errors are logged in the event log, and the client receives a description without the script.

Attributes of `OnExecute` make information about the call available, in variables with the given names: `userVariable`, `sessionVariable`, `callVariable`, `requestVariable`, `responseVariable`, `metaDataVariable` and `idVariable`. If the server has scopes, `userVariable` contains the user with all its privileges, since the scope of the client's token has already been checked. Otherwise, the user only has the privileges covered by the scope of the token.

### Output

`Property` elements define the properties of the result. Tools without them do not return a result. In a `PromptMessage`, they define the properties of the message.

- `variable` is the name of the variable containing the value.
- `type` can be `String`, `Integer`, `Number`, `Boolean`, `Date`, `DateTime`, `Uri` or `Object`. Values of type `DateTime` are returned in UTC.
- `array="true"` means that the property contains an array of such values.
- `optional="true"` means that the property can be left out. If other properties do not have a value, the client receives an error message.

Properties of type `Object` contain `Property` elements of their own, without the `variable` attribute. Only the properties defined are returned to the client. In this way, a tool can return objects from the database, without returning all their properties.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Models)
- [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Mcp/Waher.Mcp.Models/Schema/McpServer.xsd)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
