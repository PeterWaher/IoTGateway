# Waher.Networking.XMPP.Synchronization.UWP

Measure and monitor clock differences between XMPP entities using the [Neuro-Foundation](https://neuro-foundation.io/) synchronization extension.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Synchronization.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Choose an XMPP entity that provides clock information. Use `MeasureClockDifferenceAsync` for a single sample or `MonitorClockDifference` for repeated measurements.

```csharp
using Waher.Networking.XMPP.Synchronization;

var clock = new SynchronizationClient(client);
var sample = await clock.MeasureClockDifferenceAsync("clock@example.org/source");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Synchronization.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Synchronization)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
