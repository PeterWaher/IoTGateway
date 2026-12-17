# Waher.Networking.MQTT.UWP

Publish messages to MQTT topics and subscribe to topic filters with an MQTT client.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.MQTT.UWP
```

## Usage

Configure `MqttClient` with the broker address, port and authentication settings. Attach your content handler and wait for the connected state. With a connected `client`, subscribe to readings from any station.

```csharp
using Waher.Networking.MQTT;

await client.SUBSCRIBE("stations/+/temperature");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.MQTT.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.MQTT)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.MQTT.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
