# Waher.Content.Markdown.Xml

Export parsed Markdown as XML using the rendering system in `Waher.Content.Markdown`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Xml
```

## Usage

Import the XML renderer namespace and call `ExportXml` on the document. An overload accepts a `StringBuilder` and `XmlWriterSettings` for control over the XML output.

```csharp
using Waher.Content.Markdown.Xml;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Status");
string xml = await document.ExportXml();
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Xml)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
