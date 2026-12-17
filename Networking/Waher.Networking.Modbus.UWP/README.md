# Waher.Networking.Modbus.UWP

Communicate with Modbus TCP devices using a client that reads and writes coils and registers.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.Modbus.UWP
```

## Usage

Use the device's unit address and register map. This example reads two registers starting at reference zero on unit 1.

```csharp
using Waher.Networking.Modbus;

using var device = await ModbusTcpClient.Connect("device.example.org", 502);
ushort[] values = await device.ReadMultipleRegisters(1, 0, 2);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Modbus.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Modbus)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Modbus.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
