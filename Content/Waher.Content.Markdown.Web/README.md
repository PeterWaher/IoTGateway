# Waher.Content.Markdown.Web

Publish Markdown as HTML on a `Waher.Networking.HTTP` server. The converter uses `Waher.Content.Markdown` to parse documents on demand.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Web
```

## Initializing the type inventory

When the web server serves Markdown files, `InternetContent` in `Waher.Content` finds the converters of this library through `Waher.Runtime.Inventory`, and `Waher.Content.Markdown` finds code block renderers the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Markdown.Web.MarkdownToHtmlConverter).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Markdown.Contracts.ContractsRenderer).Assembly,
    typeof(Waher.Content.Markdown.Latex.LatexRenderer).Assembly,
    typeof(Waher.Content.Markdown.Wpf.WpfXamlRenderer).Assembly,
    typeof(Waher.Content.Markdown.Xamarin.XamarinFormsXamlRenderer).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly);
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

Enable Markdown conversion for the folder being served. Request a Markdown file with `Accept: text/html` to exercise the converter.

```csharp
using Waher.Content.Markdown.Web;

var converter = new MarkdownToHtmlConverter();
var inputs = converter.FromContentTypes;
var outputs = converter.ToContentTypes;
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Web)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
