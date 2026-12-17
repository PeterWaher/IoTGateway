# Waher.Networking.XMPP.PEP.UWP

Publish and receive personal events with the XMPP Personal Eventing Protocol (XEP-0163). The extension covers user location (XEP-0080), avatar (XEP-0084), mood (XEP-0107), activity (XEP-0108) and tune (XEP-0118).

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.PEP.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Attach a `PepClient` to the account. Use `RegisterHandler` for the event types to receive and `PublishAsync` to publish a payload on a personal event node.

```csharp
using Waher.Networking.XMPP.PEP;

var events = new PepClient(client);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.PEP.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.PEP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
