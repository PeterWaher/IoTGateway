# Waher.Content

Encode and decode Internet content by media type. Built-in support covers text, JSON, CSV, binary data, forms, multipart bodies and common data types. Other assemblies can supply additional codecs.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content
```

## Initializing the type inventory

The library finds content encoders, decoders and converters, URI scheme handlers for getting, posting, putting and deleting resources, and JSON encoders through `Waher.Runtime.Inventory`. Codec libraries, such as `Waher.Content.Xml`, `Waher.Content.Html` or `Waher.Content.Images`, add media types when their assemblies are part of the inventory. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.InternetContent).Assembly,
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

Use `JSON.Parse` for a string you already know is JSON. For a response with a media type and raw bytes, use `InternetContent.DecodeAsync`, which selects a decoder from the type inventory.

```csharp
using Waher.Content;

object data = JSON.Parse("{\"sensor\":\"outside\",\"value\":18}");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
