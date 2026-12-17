# Waher.Mcp.Xmpp

Let agents communicate over XMPP through MCP. The server exposes messaging and roster information to clients.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Xmpp
```

## Usage

Register `XmppMcpServer` with the HTTP server and configure XMPP access for the account. Other MCP resources such as `IdentityMcpServer` can reuse this server instance. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Xmpp;

var xmpp = new XmppMcpServer("/mcp/xmpp", null);
server.Register(xmpp);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Xmpp)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
