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

## Colors in graphs

When the sources report graphs, the graphs are combined into one. Each source has its own color, and a legend shows which one.

If you only provide the size of the palette, as in the previous example, sources are given colors in the order in which they report their graphs. If you know the names of the possible sources, provide them instead. The colors are then determined from the start, and only depend on the names. Consolidators created with the same names use the same colors, regardless of which sources report graphs, and in which order. This makes it easier to compare graphs that are shown together.

```csharp
string[] sources = { "Attic", "Kitchen", "Porch" };
var temperatures = new Consolidator("temperatures", sources);
var humidities = new Consolidator("humidities", sources);
```

## Error messages

A report whose content ends with a `font` element of class `error`, which is how errors are returned in chat sessions, is an error message. Error messages do not change how the other reports are consolidated. The consolidated Markdown presents them in a separate table after the consolidated content, and after the legend of a consolidated graph. The first column contains the source, and the second the formatted error message. A source that has only reported error messages keeps any default content added with `AddDefault`. Otherwise, it only appears in the table of error messages.

```csharp
await reports.Add("Attic", "<font class=\"error\">\n\nSensor not found.\n\n</font>");
string combined = await reports.GenerateMarkdownAsync();
```

The combined Markdown now ends with the following table:

```markdown
| Source | Error |
|:-------|:------|
| `Attic` | <font class="error">Sensor not found\.</font> |
```

## Reporting results in script

`ConsolidationReporter` turns the content of a consolidator into a script result. The result is available when the expected number of sources have reported their content, when the time runs out, or when the consolidator is disposed. Until then, the content available can be previewed.

Reports are generated in the background, one at a time, always from the most recent content. Sources never have to wait for a preview to be presented. Content they add in the meantime is included in the next report, so that the steps in between are ignored. This matters when content is rendered as graphs or diagrams, since presenting one can take longer than it takes for all sources to respond.

Create the reporter before sources start to report their content. The `expression` and `variables` in this example are the expression being executed and its variables collection, whose `OnPreview` event receives the previews.

```csharp
var consolidator = new Consolidator("temperatures", 8);
var reporter = new ConsolidationReporter(consolidator, 2, true, expression, variables);

// Sources call consolidator.Add, in any order, and in parallel.

IElement result = await reporter.WaitForResult(60000);
```

Call `PreviewContent` to preview the default content of the consolidator, before any source has responded.

The reporter gets its results from `GenerateResultAsync`, which you can also call yourself. The result is the same as when converting the consolidated Markdown to a script element. But when possible, a consolidated graph is returned as it is, as it takes time to convert a lot of data to text and back. You can change the series of the graph, without affecting the content of the consolidator. Its settings are shared with the graph of the first source.

```csharp
IElement current = await consolidator.GenerateResultAsync();
```

If you know the names of the sources, provide them instead of their number. The reporter then knows which sources it is waiting for. If one of them becomes unavailable, call `SourceUnavailable`, and the reporter stops waiting for it. If the list of names is empty, there is nothing to wait for, and the result is available at once.

```csharp
var reporter = new ConsolidationReporter(consolidator, new string[] { "Kitchen", "Porch" }, true, expression, variables);

// If the sensor on the porch is lost, before it has reported its content:
reporter.SourceUnavailable("Porch");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Consolidation)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
