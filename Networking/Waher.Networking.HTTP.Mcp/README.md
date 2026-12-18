# Waher.Networking.HTTP.Mcp

Build Model Context Protocol (MCP) servers over HTTP or standard I/O. The server framework supports tools, prompts and resources. For event logging, searching and prompts that help identify sensitive information, use the `Waher.Mcp.Events` implementation.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.Mcp
```

## Initializing the type inventory

The library finds MCP content block types (`IContentBlock` implementations) through `Waher.Runtime.Inventory`, and uses libraries that find content encoders, script functions and other implementations the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.HTTP.Mcp.HttpMcpServerResource).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Toon.TOON).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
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

Derive an HTTP resource from `HttpMcpServerResource` and register the instance with `HttpServer.Register`. Use `RegisterTool` and `RegisterPrompt` to supply operations. For standard I/O, start with `StdioMcpServer`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.Mcp)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
