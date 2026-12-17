# Waher.Content.Markdown.Web.UWP

Publish dynamic Markdown content from a UWP application using `Waher.Networking.HTTP.UWP`. The HTTP server provides the service and authentication infrastructure for users and privileges. `Waher.Content.Markdown` parses the pages.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Content.Markdown.Web.UWP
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
- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Web.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Web)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
