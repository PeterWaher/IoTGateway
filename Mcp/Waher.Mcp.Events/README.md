# Waher.Mcp.Events

Expose the event log to MCP clients. Agents can record and search events and use prompts to identify sensitive information in the log.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Events
```

## Usage

Register the resource with the host's HTTP server. Configure persistent event logging for history searches. Use `Search` to retrieve records and `FindSensitiveInformation` to request a review. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Events;

server.Register(new EventLogMcpServer("/mcp/events", null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Events)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
