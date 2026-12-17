# Waher.Content.Markdown.Consolidation

Combine Markdown reports from multiple sources into one document using `Waher.Content.Markdown`. A consolidator tracks the contributions to a conversation by source.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.Consolidation
```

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

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Consolidation)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
