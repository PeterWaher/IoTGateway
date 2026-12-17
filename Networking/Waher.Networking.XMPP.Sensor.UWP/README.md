# Waher.Networking.XMPP.Sensor.UWP

Request and publish IoT sensor data over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) sensor data extension.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Sensor.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Attach `SensorClient` to request a readout with `RequestReadout` or use `Subscribe` for ongoing updates. A device can expose its readings through `SensorServer`.

```csharp
using Waher.Networking.XMPP.Sensor;

var sensors = new SensorClient(client);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Sensor.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Sensor)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
