# Waher.Things.Arduino

Represent Arduino boards and connected modules as UWP metering nodes using Firmata and Windows Remote Arduino.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

The library uses the UWP builds `Waher.Networking.XMPP.UWP` and `Waher.Things.Metering.UWP`. The .NET Standard 2.1 packages `Waher.Networking.XMPP` and `Waher.Things.Metering` are incompatible with this UWP target.

```powershell
Install-Package Waher.Things.Arduino
```

## Usage

Use a board running Firmata and configure the UWP application for access to its serial connection. Add a `UsbConnectedDevice` at the metering root, set `PortName` and add `AnalogInput`, `DigitalInput` or `DigitalOutput` children for the connected pins.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Arduino)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
