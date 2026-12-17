# Waher.Content.Images

Encode and decode image media types, read EXIF metadata and convert SVG paths into geometry or raster images.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Images
```

## Usage

Pass the contents of an SVG `d` attribute to `SvgPath.Parse`. The result is a SkiaSharp path. For raster output, use `SvgPathToBitmap` or `SvgPathToImage`.

```csharp
using Waher.Content.Images;

using var triangle = SvgPath.Parse("M 0 0 L 16 0 L 8 16 Z");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Images)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Images.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
