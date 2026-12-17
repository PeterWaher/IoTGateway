# Waher.Content.Markdown.Contracts

Render Markdown as smart contract XML in the format defined by the [Neuro-Foundation](https://neuro-foundation.io/).

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Contracts
```

## Usage

Import the renderer's namespace to make `GenerateSmartContractXml` available on a parsed Markdown document.

```csharp
using Waher.Content.Markdown.Contracts;
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("## Delivery\n\nWithin 14 days.");
string xml = await document.GenerateSmartContractXml();
```

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Contracts)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
