# Waher.Content.Markdown.PlantUml

Generate [PlantUML](https://plantuml.com/) diagrams while rendering Markdown. Install Java and the PlantUML JAR on the host.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.PlantUml
```

## Initializing the type inventory

The library finds handlers for asynchronous output (`IMarkdownAsynchronousOutput` implementations) through `Waher.Runtime.Inventory`, and `Waher.Content.Markdown` finds the `plantuml` code block renderers of this library the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Markdown.PlantUml.PlantUml).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Markdown.Contracts.ContractsRenderer).Assembly,
    typeof(Waher.Content.Markdown.Latex.LatexRenderer).Assembly,
    typeof(Waher.Content.Markdown.Wpf.WpfXamlRenderer).Assembly,
    typeof(Waher.Content.Markdown.Xamarin.XamarinFormsXamlRenderer).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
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

Use `PlantUml.SetPath` with the JAR and Java executable paths and call `PlantUml.Init` with the content root. Place the following sequence in a fenced Markdown block labeled `plantuml`.

```text
@startuml
Sensor -> Gateway: Reading
@enduml
```

## Documentation and feedback

- [PlantUML examples](https://waher.se/Markdown.md#umlWithPlantuml)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.PlantUml)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
