# Waher.Mcp.Publish

Publish web content and web services on a gateway through MCP.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Publish
```

## Usage

Select the publishing root and configure the host's account privileges. Register the resource, then use `PublishTextFile` for a first text page. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Publish;

string root = System.IO.Path.GetFullPath("published");
server.Register(new PublishMcpServer("/mcp/publish", root, null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Publish)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
