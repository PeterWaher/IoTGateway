# Waher.Content.QR

Encode QR codes in managed code. Render them as block characters on text displays or generate images with custom dot shapes, colors, overlays and procedural coloring.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.QR
```

## Usage

Choose an error correction level and generate a matrix. The same matrix can be used for different representations.

```csharp
using Waher.Content.QR;

using var encoder = new QrEncoder();
var matrix = encoder.GenerateMatrix(CorrectionLevel.M, "Station 42");
string text = matrix.ToHalfBlockText();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.QR)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.QR.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
