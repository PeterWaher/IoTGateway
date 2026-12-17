# Waher.Networking.XMPP.PEP

Publish and receive personal events with the XMPP Personal Eventing Protocol (XEP-0163). The extension covers user location (XEP-0080), avatar (XEP-0084), mood (XEP-0107), activity (XEP-0108) and tune (XEP-0118).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.PEP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Attach a `PepClient` to the account. Use `RegisterHandler` for the event types to receive and `PublishAsync` to publish a payload on a personal event node.

```csharp
using Waher.Networking.XMPP.PEP;

var events = new PepClient(client);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.PEP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
