# Waher.Networking.XMPP.Synchronization

Measure and monitor clock differences between XMPP entities using the [Neuro-Foundation](https://neuro-foundation.io/) synchronization extension.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Synchronization
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Choose an XMPP entity that provides clock information. Use `MeasureClockDifferenceAsync` for a single sample or `MonitorClockDifference` for repeated measurements.

```csharp
using Waher.Networking.XMPP.Synchronization;

var clock = new SynchronizationClient(client);
var sample = await clock.MeasureClockDifferenceAsync("clock@example.org/source");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Synchronization)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
