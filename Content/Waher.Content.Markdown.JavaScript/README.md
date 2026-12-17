# Waher.Content.Markdown.JavaScript

Generate JavaScript from Markdown for use in a browser. The generated code creates the DOM objects needed to display the document dynamically.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.JavaScript
```

## Usage

Import the JavaScript renderer namespace, parse the source and call `GenerateJavaScript` on the document.

```csharp
using Waher.Content.Markdown.JavaScript;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Status");
string javascript = await document.GenerateJavaScript();
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.JavaScript)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
