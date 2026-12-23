# Waher.Content.Markdown.Wpf

Render Markdown as XAML for Windows Presentation Foundation (WPF).

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Wpf
```

## Initializing the type inventory

When rendering, `Waher.Content.Markdown` finds the code block renderers that produce WPF XAML (`ICodeContentWpfXamlRenderer` implementations) through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Markdown.Wpf.WpfXamlRenderer).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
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

## Usage

Import the WPF renderer namespace and generate a XAML string from the parsed document. Use `XamlSettings` to customize the presentation.

```csharp
using Waher.Content.Markdown.Wpf;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Status");
string xaml = await document.GenerateXAML();
```

### Sections

Sections are shown as areas with a border and a background color. If a section has multiple columns, they are shown next to each other, but paragraphs and other blocks are not split between columns. The default colors are made for dark text. If the application shows light text, choose other colors, or remove the background colors:

```csharp
var settings = new XamlSettings()
{
    SectionBackgroundColor = null,
    TableOfContentsBackgroundColor = null
};

string xaml = await document.GenerateXAML(settings);
```

### Tables of contents

A table of contents links to the headers of the document. The links consist of a `#`, followed by the name of the element showing the header. WPF leaves it to the application to follow links. Handle the `Hyperlink.RequestNavigate` event in the window, or in another element containing the document:

```csharp
private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
{
    string url = e.Uri.OriginalString;

    if (url.StartsWith("#") &&
        e.OriginalSource is Hyperlink link &&
        link.FindName(url.Substring(1)) is FrameworkElement header)
    {
        header.BringIntoView();
    }
}
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Wpf)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
