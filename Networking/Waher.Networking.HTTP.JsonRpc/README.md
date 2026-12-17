# Waher.Networking.HTTP.JsonRpc

Expose JSON-RPC 2.0 methods through `Waher.Networking.HTTP` and call remote methods using the JSON-RPC client.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.JsonRpc
```

## Usage

For a client request, use the service endpoint and the method name published by that service. Use `Notify` for a notification or `BatchProcess` to group calls.

```csharp
using Waher.Networking.HTTP.JsonRpc;

var client = new JsonRpcClient("https://example.org/rpc");
var result = await client.Request("status");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.JsonRpc)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
