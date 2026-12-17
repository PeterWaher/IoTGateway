# Waher.Script.Fractals

Generate fractal images and color palettes in Waher Script, for example to create backgrounds.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Fractals
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Fractals.ColorModels.LinearColors).Assembly);
```

### Waher Script example

Use `LinearColors` to interpolate a palette from a vector of colors. The following expression requests 64 colors between black and white.

```text
LinearColors(["Black","White"], 64)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#paletteGenerationFunctionsWaherScriptFractals)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Fractals)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
