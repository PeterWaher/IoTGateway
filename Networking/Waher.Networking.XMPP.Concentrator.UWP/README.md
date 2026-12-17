# Waher.Networking.XMPP.Concentrator.UWP

Expose multiple virtual devices over a single XMPP connection using the [Neuro-Foundation](https://neuro-foundation.io/) IoT concentrator protocol.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Concentrator.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Use `ConcentratorServer` to expose data sources. On the consuming side, request the root data sources from the concentrator's JID before browsing child nodes.

```csharp
using Waher.Networking.XMPP.Concentrator;

var concentrator = new ConcentratorClient(client);
var sources = await concentrator.GetRootDataSourcesAsync("gateway@example.org/device");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Concentrator.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Concentrator)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
