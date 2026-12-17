# Waher.Content.Markdown.Xamarin

Render Markdown as XAML for Xamarin.Forms.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Xamarin
```

## Usage

Import the Xamarin renderer namespace and generate the XAML from a parsed document. Use `XamlSettings` to customize the presentation.

```csharp
using Waher.Content.Markdown.Xamarin;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Status");
string xaml = await document.GenerateXamarinForms();
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Xamarin)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
