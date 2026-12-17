# Waher.Mcp.Script

Provide MCP tools for parsing, validating, testing and executing Waher Script under the caller's privileges.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Script
```

## Usage

Register the script resource on the host's HTTP server. Configure permissions for the intended users and start with a simple arithmetic expression such as `2 + 3`. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Script;

server.Register(new ScriptMcpServer("/mcp/script", null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Script)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
