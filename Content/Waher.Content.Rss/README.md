# Waher.Content.Rss

Read and write RSS feeds in versions 0.91, 0.92, 2.0 and 2.0.1. Extensions can handle additional content by qualified XML name.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Rss
```

## Usage

Load the XML and supply the feed URI so relative references can be resolved. Inspect `Channels` for the data and `Warnings` for parsing issues.

```csharp
using Waher.Content.Rss;

var xml = new System.Xml.XmlDocument();
xml.LoadXml("<rss version='2.0'><channel><title>News</title>" +
    "<link>https://example.org/</link><description>Updates</description></channel></rss>");
var feed = new RssDocument(xml, new System.Uri("https://example.org/feed"));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Rss)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Rss.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
