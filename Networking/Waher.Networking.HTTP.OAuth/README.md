# Waher.Networking.HTTP.OAuth

Add OAuth 2.0 and 2.1 support to `Waher.Networking.HTTP`. The implementation covers authorization server and protected resource metadata, token refresh, dynamic client registration and device authorization.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.OAuth
```

## Initializing the type inventory

The library validates tokens with `Waher.Security.JWS` and `Waher.Security.JWT`, renders pages with Markdown and stores client registrations in the object database. These find signature algorithms, code block renderers and persisted classes through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.HTTP.OAuth.HttpProtectedResource).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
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
    typeof(Waher.Things.ThingReference).Assembly);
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

Configure an `OAuth2Environment` for the host and register the resources required for the chosen flow. For device authorization, review `OAuthDeviceAuthorizationResource` together with the token endpoint.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.OAuth)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
