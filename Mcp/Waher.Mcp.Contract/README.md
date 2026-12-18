# Waher.Mcp.Contract

Build and upload new smart contracts through MCP without starting from an existing contract template.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Contract
```

## Initializing the type inventory

The server uses `ContractsClient`, Markdown and `InternetContent`, which find parameter value renderers, code block renderers and content encoders through `Waher.Runtime.Inventory`. It builds on `Waher.Networking.HTTP.Mcp`, which finds MCP content block types the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Mcp.Contract.ContractMcpServer).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Markdown.Contracts.ContractsRenderer).Assembly,
    typeof(Waher.Content.Toon.TOON).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Content.Xsl.XSL).Assembly,
    typeof(Waher.Mcp.Identity.IdentityMcpServer).Assembly,
    typeof(Waher.Mcp.Xmpp.XmppMcpServer).Assembly,
    typeof(Waher.Networking.DNS.DnsResolver).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Networking.HTTP.Mcp.HttpMcpServerResource).Assembly,
    typeof(Waher.Networking.HTTP.OAuth.HttpProtectedResource).Assembly,
    typeof(Waher.Networking.XMPP.Contracts.ContractsClient).Assembly,
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Networking.XMPP.Provisioning.ProvisioningClient).Assembly,
    typeof(Waher.Networking.XMPP.Sensor.SensorClient).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Counters.RuntimeCounters).Assembly,
    typeof(Waher.Runtime.Geo.GeoPosition).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Content.Functions.Encoding.Base64Encode).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly,
    typeof(Waher.Security.ChaChaPoly.ChaCha20).Assembly,
    typeof(Waher.Security.E2EE.E2eEndpoint).Assembly,
    typeof(Waher.Security.EllipticCurves.NistP256).Assembly,
    typeof(Waher.Security.JWS.JwsAlgorithm).Assembly,
    typeof(Waher.Security.JWT.JwtToken).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.PQC.ML_KEM).Assembly,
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

Create the file storage and identity resources first. Pass them to `ContractMcpServer` and register it with the HTTP server. Start with `CreateContractModel`, then configure visibility, lifecycle and signing times. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Contract;

server.Register(new ContractMcpServer("/mcp/contracts", files, identity, null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Contract)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
