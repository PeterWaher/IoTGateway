# Waher.Networking.Modbus

Communicate with Modbus TCP devices using a client that reads and writes coils and registers.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.Modbus
```

## Usage

Use the device's unit address and register map. This example reads two registers starting at reference zero on unit 1.

```csharp
using Waher.Networking.Modbus;

using var device = await ModbusTcpClient.Connect("device.example.org", 502);
ushort[] values = await device.ReadMultipleRegisters(1, 0, 2);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Modbus)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Modbus.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
