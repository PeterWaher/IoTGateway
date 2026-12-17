# Waher.Events.XMPP

Forward events over XMPP using XEP-0337. Use `XmppEventReceptor` to receive them.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.XMPP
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

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.XMPP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
