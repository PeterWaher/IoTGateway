# Waher.Mcp.Identity

Allow MCP clients to apply for digital identities and use them to sign information.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Identity
```

## Usage

Supply the host's `XmppMcpServer` as `xmpp`. Register the identity resource and request `GetIdentityApplicationProperties` to learn which details the application requires. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Identity;

server.Register(new IdentityMcpServer("/mcp/identity", xmpp, null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Identity)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
