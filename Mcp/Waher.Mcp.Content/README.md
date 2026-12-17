# Waher.Mcp.Content

Give Model Context Protocol (MCP) clients access to Internet content. The server handles GET, POST, PUT, DELETE and query operations as well as content encoding and decoding.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Content
```

## Usage

Register the resource with a configured `HttpServer` named `server`. Grant the intended accounts the privileges for the operations they need. Start with a GET request for a known resource.

```csharp
using Waher.Mcp.Content;

server.Register(new InternetContentMcpServer("/mcp/content", null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Content)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
