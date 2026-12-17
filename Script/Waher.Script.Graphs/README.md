# Waher.Script.Graphs

Create and render graphs in Waher Script. The package includes graph objects, painters and color functions.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Graphs
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Functions.Colors.Color).Assembly);
```

### Waher Script example

Use `Color` to convert a color name to a value that can be passed to plotting functions.

```text
Color("Blue")
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#colorFunctionsWaherScriptGraphs)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Graphs)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
