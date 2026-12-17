# Waher.Script.Graphs3D

Create 3D graphs in Waher Script or use the software-rendered `Canvas3D` and its drawing primitives directly. Features include a depth buffer, Phong shading, transparency, oversampling and antialiasing.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Graphs3D
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs3D.Canvas3D).Assembly);
```

### Waher Script example

Begin with a three-dimensional vector. The package also provides matrices, materials, light sources and surface plotting functions.

```text
Vector3(1, 2, 3)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#3dGraphFunctionsWaherScriptGraphs3d)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Graphs3D)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
