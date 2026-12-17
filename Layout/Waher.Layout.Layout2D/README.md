# Waher.Layout.Layout2D

Lay out graphical objects in two dimensions and render the result as an image. The XML representation includes a schema for validation and editor completion.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Layout.Layout2D
```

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
