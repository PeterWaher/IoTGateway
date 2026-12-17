# Waher.Events.XMPP.UWP

Forward events over XMPP using XEP-0337. Use `XmppEventReceptor` to receive them.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Events.XMPP.UWP
```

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
