# Waher.Content.Rss

Read and write RSS feeds in versions 0.91, 0.92, 2.0 and 2.0.1. Extensions can handle additional content by qualified XML name.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Rss
```

## Initializing the type inventory

The library finds RSS extensions (`IRssExtension` implementations) through `Waher.Runtime.Inventory`, and `InternetContent` in `Waher.Content` finds the RSS decoder of this library the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Rss.RssDocument).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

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
