# Waher.Networking.SMTP

Send formatted email and attachments through an SMTP server.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.SMTP
```

## Initializing the type inventory

The client authenticates with `Waher.Networking.SASL`, renders Markdown with `Waher.Content.Markdown` and encodes messages with `InternetContent` in `Waher.Content`. These find authentication mechanisms, code block renderers and content encoders through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.SMTP.SimpleSmtpClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.SASL.SaslModule).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly);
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

Create a `SimpleSmtpClient` with the sending domain, SMTP host and port. Configure the transport and authentication for that server. Use `SendFormattedEMail` for a formatted message or the SMTP command methods for a custom exchange.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.SMTP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
