# Waher.Networking.HTTP.Mcp

Build Model Context Protocol (MCP) servers over HTTP or standard I/O. The server framework supports tools, prompts and resources. For event logging, searching and prompts that help identify sensitive information, use the `Waher.Mcp.Events` implementation.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.Mcp
```

## Usage

Derive an HTTP resource from `HttpMcpServerResource` and register the instance with `HttpServer.Register`. Use `RegisterTool` and `RegisterPrompt` to supply operations. For standard I/O, start with `StdioMcpServer`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.Mcp)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
