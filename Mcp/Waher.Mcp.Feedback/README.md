# Waher.Mcp.Feedback

Let MCP clients send comments, questions, requests and security reports to the gateway operator.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Feedback
```

## Usage

Provide the host's `IdentityMcpServer` as `identity` and register the feedback resource. Use the `Send` tool with the feedback type and message. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Feedback;

server.Register(new FeedbackMcpServer("/mcp/feedback", identity, null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Feedback)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
