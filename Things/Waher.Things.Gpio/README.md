# Waher.Things.Gpio

Expose onboard general-purpose input/output (GPIO) pins as UWP metering nodes.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

The library uses the UWP builds `Waher.Networking.XMPP.UWP` and `Waher.Things.Metering.UWP`. The .NET Standard 2.1 packages `Waher.Networking.XMPP` and `Waher.Things.Metering` are incompatible with this UWP target.

```powershell
Install-Package Waher.Things.Gpio
```

## Usage

Use hardware that exposes a default Windows GPIO controller. Add a `Controller` at the metering root, then configure `DigitalInput` or `DigitalOutput` children for the selected pins.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Gpio)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
