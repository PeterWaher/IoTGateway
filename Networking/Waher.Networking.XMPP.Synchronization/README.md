# Waher.Networking.XMPP.Synchronization

Measure and monitor clock differences between XMPP entities using the [Neuro-Foundation](https://neuro-foundation.io/) synchronization extension.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Synchronization
```

## Initializing the type inventory

The library uses `XmppClient` in `Waher.Networking.XMPP`, which finds alternative transports, such as BOSH and web sockets, through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.XMPP.Synchronization.SynchronizationClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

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
