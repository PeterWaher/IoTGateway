# Waher.Things.Modbus

Represent Modbus devices and their coils, discrete inputs and registers in the metering topology.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Modbus
```

## Usage

Configure a `ModbusGatewayNode` with its host and port. Add a `ModbusUnitNode` for each unit address, then add children matching the device's register map, such as `ModbusUnitHoldingRegisterNode`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Modbus)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
