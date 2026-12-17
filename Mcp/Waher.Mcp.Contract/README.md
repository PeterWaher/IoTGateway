# Waher.Mcp.Contract

Build and upload new smart contracts through MCP without starting from an existing contract template.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Contract
```

## Usage

Create the file storage and identity resources first. Pass them to `ContractMcpServer` and register it with the HTTP server. Start with `CreateContractModel`, then configure visibility, lifecycle and signing times. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Contract;

server.Register(new ContractMcpServer("/mcp/contracts", files, identity, null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Contract)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
