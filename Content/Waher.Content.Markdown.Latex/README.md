# Waher.Content.Markdown.Latex

Render a Markdown document as LaTeX using the extensible rendering system in `Waher.Content.Markdown`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Latex
```

## Usage

Use `GenerateLaTeX` for the default rendering. Pass a `LaTeXSettings` instance to customize the output.

```csharp
using Waher.Content.Markdown.Latex;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Measurements");
string latex = await document.GenerateLaTeX();
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Latex)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
