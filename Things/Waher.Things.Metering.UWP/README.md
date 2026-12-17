# Waher.Things.Metering.UWP

Define a metering topology for devices, sensors and actuators. The package supplies a data source, base node types and support for reporting momentary values.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Things.Metering.UWP
```

## Usage

Use `MeteringTopology` to expose the hierarchy. Derive a device type from `MeteringNode` or `ProvisionedMeteringNode` and implement the applicable interfaces from `Waher.Things`.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Metering.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
