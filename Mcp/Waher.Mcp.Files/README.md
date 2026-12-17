# Waher.Mcp.Files

Give MCP clients a folder for each account on the gateway. The server exposes tools for storing, searching and manipulating files.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mcp.Files
```

## Usage

Choose a writable root directory and configure account access in the host. Register the resource on the HTTP server. `GetUserFolder` resolves the folder for a particular user. Here `server` is the host's `HttpServer`.

```csharp
using Waher.Mcp.Files;

string root = System.IO.Path.GetFullPath("account-files");
server.Register(new FileStorageMcpServer("/mcp/files", root, null));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mcp/Waher.Mcp.Files)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
