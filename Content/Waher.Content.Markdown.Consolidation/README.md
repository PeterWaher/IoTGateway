# Waher.Content.Markdown.Consolidation

Combine Markdown reports from multiple sources into one document using `Waher.Content.Markdown`. A consolidator tracks the contributions to a conversation by source.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Consolidation
```

## Initializing the type inventory

The library parses and renders Markdown with `Waher.Content.Markdown`, which finds code block renderers and other extensions through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Markdown.Consolidation.Consolidator).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Layout.Layout2D.Layout2DDocument).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Use a shared thread ID for reports that belong together and a distinct source name for each producer. Generate the combined Markdown after adding the reports.

```csharp
using Waher.Content.Markdown.Consolidation;
using Waher.Content.Markdown;

var reports = new Consolidator("temperatures", 8);
await reports.Add("Kitchen", await MarkdownDocument.CreateAsync("21 °C"));
await reports.Add("Porch", await MarkdownDocument.CreateAsync("12 °C"));
string combined = await reports.GenerateMarkdownAsync();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Consolidation)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
