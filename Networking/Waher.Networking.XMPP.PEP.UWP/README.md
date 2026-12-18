# Waher.Networking.XMPP.PEP.UWP

Publish and receive personal events with the XMPP Personal Eventing Protocol (XEP-0163). The extension covers user location (XEP-0080), avatar (XEP-0084), mood (XEP-0107), activity (XEP-0108) and tune (XEP-0118).

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.PEP.UWP
```

## Initializing the type inventory

`PepClient` finds personal event types (`IPersonalEvent` implementations) through `Waher.Runtime.Inventory` when it parses received events. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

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
