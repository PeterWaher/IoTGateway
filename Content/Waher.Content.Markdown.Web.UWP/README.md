# Waher.Content.Markdown.Web.UWP

Publish dynamic Markdown content from a UWP application using `Waher.Networking.HTTP.UWP`. The HTTP server provides the service and authentication infrastructure for users and privileges. `Waher.Content.Markdown` parses the pages.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Content.Markdown.Web.UWP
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

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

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
- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Web.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Web)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
