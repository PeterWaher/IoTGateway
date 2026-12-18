# Waher.Script.Graphs3D

Create 3D graphs in Waher Script or use the software-rendered `Canvas3D` and its drawing primitives directly. Features include a depth buffer, Phong shading, transparency, oversampling and antialiasing.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Graphs3D
```

## Initializing the type inventory

The script engine in `Waher.Script` finds the functions of this extension through `Waher.Runtime.Inventory` when it parses a script, so the extension must be part of the inventory. The library also finds graph types by name the same way when it parses graphs from XML. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Graphs3D.Canvas3D).Assembly,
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

## Using the extension

Once the extension is part of the type inventory, its functions are available in the scripts the application evaluates.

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
