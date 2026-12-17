# Waher.Events.MQTT

Publish logged events to an MQTT topic. `MqttEventReceptor` provides the receiving side.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.MQTT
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

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.MQTT)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
