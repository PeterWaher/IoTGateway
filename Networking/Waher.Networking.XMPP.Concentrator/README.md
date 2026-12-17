# Waher.Networking.XMPP.Concentrator

Expose multiple virtual devices over a single XMPP connection using the [Neuro-Foundation](https://neuro-foundation.io/) IoT concentrator protocol.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Concentrator
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Use `ConcentratorServer` to expose data sources. On the consuming side, request the root data sources from the concentrator's JID before browsing child nodes.

```csharp
using Waher.Networking.XMPP.Concentrator;

var concentrator = new ConcentratorClient(client);
var sources = await concentrator.GetRootDataSourcesAsync("gateway@example.org/device");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Concentrator)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
