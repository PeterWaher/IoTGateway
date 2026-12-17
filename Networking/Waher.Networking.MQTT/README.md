# Waher.Networking.MQTT

Publish messages to MQTT topics and subscribe to topic filters with an MQTT client.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.MQTT
```

## Usage

Configure `MqttClient` with the broker address, port and authentication settings. Attach your content handler and wait for the connected state. With a connected `client`, subscribe to readings from any station.

```csharp
using Waher.Networking.MQTT;

await client.SUBSCRIBE("stations/+/temperature");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.MQTT)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.MQTT.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
