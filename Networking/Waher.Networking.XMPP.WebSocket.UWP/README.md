# Waher.Networking.XMPP.WebSocket.UWP

Connect an XMPP client over WebSocket using the XMPP subprotocol defined in RFC 7395.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.WebSocket.UWP
```

## Usage

Register the binding assembly in the type inventory before creating the client. Set `UriEndpoint` on your `XmppCredentials` to the server's XMPP WebSocket endpoint.

```csharp
using Waher.Networking.XMPP.WebSocket;

Waher.Runtime.Inventory.Types.Initialize(typeof(WebSocketBinding).Assembly);
credentials.UriEndpoint = "wss://example.org/xmpp-websocket";
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.WebSocket.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.WebSocket)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
