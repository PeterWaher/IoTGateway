# Waher.Mcp.Models

Generate MCP servers from XML models. Models define tools, prompts and resources and use Waher Script for processing.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Models
```

## Usage

Point `McpModelsManager.Create` at the directory containing the `*.mcp` model files and the host's HTTP server. Keep the manager alive for the lifetime of the servers and dispose it when shutting down. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Models;

var models = await McpModelsManager.Create(server, "Models", null);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Models)
- [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Mcp/Waher.Mcp.Models/Schema/McpServer.xsd)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
