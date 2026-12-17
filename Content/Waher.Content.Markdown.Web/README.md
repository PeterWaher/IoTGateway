# Waher.Content.Markdown.Web

Publish Markdown as HTML on a `Waher.Networking.HTTP` server. The converter uses `Waher.Content.Markdown` to parse documents on demand.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Web
```

## Usage

Include the converter assembly in the type inventory when configuring the host. Enable Markdown conversion for the folder being served. Request a Markdown file with `Accept: text/html` to exercise the converter.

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
