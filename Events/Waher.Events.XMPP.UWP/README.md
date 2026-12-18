# Waher.Events.XMPP.UWP

Forward events over XMPP using XEP-0337. Use `XmppEventReceptor` to receive them.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Events.XMPP.UWP
```

## Initializing the type inventory

The library uses `XmppClient` in `Waher.Networking.XMPP.UWP`, which finds alternative transports, such as BOSH and web sockets, through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Events.XMPP.XmppEventSink).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

## Usage

Pass an `XmppClient` and the destination JID to the sink. This example assumes the host manages the connection for `client`.

```csharp
using Waher.Events.XMPP;
using Waher.Events;

var sink = new XmppEventSink("station", client, "logs@example.org", false);
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.XMPP.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.XMPP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
