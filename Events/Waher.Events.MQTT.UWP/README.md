# Waher.Events.MQTT.UWP

Publish logged events to an MQTT topic. `MqttEventReceptor` provides the receiving side.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Events.MQTT.UWP
```

## Usage

Supply an `MqttClient`, a topic and a flag indicating whether the sink should maintain the connection. The example assumes the host manages the MQTT client named `client`.

```csharp
using Waher.Events.MQTT;
using Waher.Events;

var sink = new MqttEventSink("telemetry", client, "station/events", false);
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.MQTT.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.MQTT)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
