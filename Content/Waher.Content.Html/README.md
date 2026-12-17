# Waher.Content.Html

Parse HTML and extract page information, including standard HTML metadata, Open Graph properties and Twitter Card tags.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Html
```

## Usage

Pass the page markup to `HtmlDocument`. Use `GetMetaData` for a consolidated view or inspect the `Meta` elements individually.

```csharp
using Waher.Content.Html;

var page = new HtmlDocument("<html><head><title>Station</title></head></html>");
var metadata = page.GetMetaData();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Html)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Html.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
