# Waher.Networking.XMPP.Push

Configure TAG Neuron push notifications for an XMPP client that goes offline. Forwarding rules map message types and content to mobile notification channels.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Push
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Register the platform token with `NewTokenAsync` and add rules with `AddRuleAsync`. Remove tokens that are no longer associated with the device.

```csharp
using Waher.Networking.XMPP.Push;

var push = new PushNotificationClient(client);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Push)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
