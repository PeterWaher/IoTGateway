# Waher.Content.Markdown.GraphViz

Generate Graphviz diagrams as part of Markdown rendering. The host needs a local [Graphviz](https://graphviz.org/) installation.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.GraphViz
```

## Initializing the type inventory

The library finds handlers for asynchronous output (`IMarkdownAsynchronousOutput` implementations) through `Waher.Runtime.Inventory`, and `Waher.Content.Markdown` finds the `dot` code block renderers of this library the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Markdown.GraphViz.GraphViz).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Markdown.Contracts.ContractsRenderer).Assembly,
    typeof(Waher.Content.Markdown.Latex.LatexRenderer).Assembly,
    typeof(Waher.Content.Markdown.Wpf.WpfXamlRenderer).Assembly,
    typeof(Waher.Content.Markdown.Xamarin.XamarinFormsXamlRenderer).Assembly,
    typeof(Waher.Content.Semantic.RdfDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly);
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

Point `GraphViz.SetInstallationFolder` at the directory containing the Graphviz executables, then call `GraphViz.Init` with the content root. Put the following graph inside a fenced Markdown block labeled `dot`.

```dot
digraph { Sensor -> Gateway -> Dashboard }
```

## Documentation and feedback

- [Graphviz examples](https://waher.se/Markdown.md#graphvizDiagrams)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.GraphViz)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
