# Waher.Networking.XMPP.PubSub

Publish and subscribe to nodes on an XMPP Publish-Subscribe service (XEP-0060).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.PubSub
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Provide the address of the PubSub service. Use `GetNodeConfiguration` to inspect a node, then `Subscribe` to request its notifications.

```csharp
using Waher.Networking.XMPP.PubSub;

var pubsub = new PubSubClient(client, "pubsub.example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.PubSub)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
