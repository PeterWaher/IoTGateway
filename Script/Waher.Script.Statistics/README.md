# Waher.Script.Statistics

Compute statistics in Waher Script, including histograms and special functions.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Statistics
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Statistics.Functions.Histogram).Assembly);
```

### Waher Script example

Pass a sample vector, the lower and upper bounds and the number of bins to `Histogram`.

```text
Histogram([1,2,2,3,4], 0, 5, 5)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#statisticsRelatedFunctionsWaherScriptStatistics)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Statistics)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
