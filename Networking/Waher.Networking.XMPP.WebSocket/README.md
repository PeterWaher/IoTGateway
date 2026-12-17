# Waher.Networking.XMPP.WebSocket

Connect an XMPP client over WebSocket using the XMPP subprotocol defined in RFC 7395.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.WebSocket
```

## Usage

Register the binding assembly in the type inventory before creating the client. Set `UriEndpoint` on your `XmppCredentials` to the server's XMPP WebSocket endpoint.

```csharp
using Waher.Networking.XMPP.WebSocket;

Waher.Runtime.Inventory.Types.Initialize(typeof(WebSocketBinding).Assembly);
credentials.UriEndpoint = "wss://example.org/xmpp-websocket";
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.WebSocket)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
