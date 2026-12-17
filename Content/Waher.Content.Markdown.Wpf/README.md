# Waher.Content.Markdown.Wpf

Render Markdown as XAML for Windows Presentation Foundation (WPF).

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Wpf
```

## Usage

Import the WPF renderer namespace and generate a XAML string from the parsed document. Use `XamlSettings` to customize the presentation.

```csharp
using Waher.Content.Markdown.Wpf;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Status");
string xaml = await document.GenerateXAML();
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Wpf)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
