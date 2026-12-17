# Waher.Networking.XMPP.Sensor

Request and publish IoT sensor data over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) sensor data extension.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Sensor
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Attach `SensorClient` to request a readout with `RequestReadout` or use `Subscribe` for ongoing updates. A device can expose its readings through `SensorServer`.

```csharp
using Waher.Networking.XMPP.Sensor;

var sensors = new SensorClient(client);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Sensor)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
