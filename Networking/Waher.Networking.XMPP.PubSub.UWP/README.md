# Waher.Networking.XMPP.PubSub.UWP

Publish and subscribe to nodes on an XMPP Publish-Subscribe service (XEP-0060).

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.PubSub.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Provide the address of the PubSub service. Use `GetNodeConfiguration` to inspect a node, then `Subscribe` to request its notifications.

```csharp
using Waher.Networking.XMPP.PubSub;

var pubsub = new PubSubClient(client, "pubsub.example.org");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.PubSub.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.PubSub)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
