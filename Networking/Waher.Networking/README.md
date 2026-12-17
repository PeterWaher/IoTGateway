# Waher.Networking

Build network clients and servers with shared abstractions for binary and text protocols. The library includes communication layers and sniffers for observing traffic.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking
```

## Usage

Choose a binary or text transport to match the protocol. For a TCP client, attach the receive handlers before calling `ConnectAsync` and check the result before sending data.

```csharp
using Waher.Networking;

var client = new BinaryTcpClient(false);
bool connected = await client.ConnectAsync("device.example.org", 9000);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
