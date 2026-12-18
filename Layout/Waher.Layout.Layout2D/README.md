# Waher.Layout.Layout2D

Lay out graphical objects in two dimensions and render the result as an image. The XML representation includes a schema for validation and editor completion.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Layout.Layout2D
```

## Initializing the type inventory

The library finds layout element types (`ILayoutElement` implementations) through `Waher.Runtime.Inventory` when it parses layout XML. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Layout.Layout2D.Layout2DDocument).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly);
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

Parse a layout with `Layout2DDocument.FromXml`. Call `Render` with `RenderSettings` to obtain the image and any associated maps. Use the Layout2D namespace on the root element.

```xml
<Layout2D xmlns="http://waher.se/Schema/Layout2D.xsd" />
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Layout/Waher.Layout.Layout2D)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Layout/Waher.Layout.Layout2D.Test)
- [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Layout/Waher.Layout.Layout2D/Schema/Layout2D.xsd)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
