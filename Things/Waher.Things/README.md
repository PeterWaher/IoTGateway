# Waher.Things

Define devices and other things through shared interfaces for nodes, data sources, sensor readings, actuator controls and commands.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things
```

## Usage

Use `INode` for a device's place in the topology. Check for `ISensor` before requesting readings or `IActuator` before offering controls.

```csharp
using Waher.Things;

bool canMeasure = node is ISensor;
bool canControl = node is IActuator;
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
