# Waher.Networking.HTTP.JsonRpc

Expose JSON-RPC 2.0 methods through `Waher.Networking.HTTP` and call remote methods using the JSON-RPC client.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.JsonRpc
```

## Initializing the type inventory

The client and web service encode and decode messages with `InternetContent` and `JSON` in `Waher.Content`, which find content encoders, decoders and JSON encoders through `Waher.Runtime.Inventory`. The web service also uses Waher Script and Markdown, which find functions and renderers the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.HTTP.JsonRpc.JsonRpcClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Networking.HTTP.OAuth.HttpProtectedResource).Assembly,
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Networking.XMPP.Provisioning.ProvisioningClient).Assembly,
    typeof(Waher.Networking.XMPP.Sensor.SensorClient).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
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

For a client request, use the service endpoint and the method name published by that service. Use `Notify` for a notification or `BatchProcess` to group calls.

```csharp
using Waher.Networking.HTTP.JsonRpc;

var client = new JsonRpcClient("https://example.org/rpc");
var result = await client.Request("status");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.JsonRpc)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
