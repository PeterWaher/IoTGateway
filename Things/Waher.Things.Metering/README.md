# Waher.Things.Metering

Define a metering topology for devices, sensors and actuators. The package supplies a data source, base node types and support for reporting momentary values.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Metering
```

## Usage

Use `MeteringTopology` to expose the hierarchy. Derive a device type from `MeteringNode` or `ProvisionedMeteringNode` and implement the applicable interfaces from `Waher.Things`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
