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

The argument of the constructor tells if events are decoupled. If `true`, the client calls `OnSent` handlers in the order packets are sent, but does not wait for them to complete, so a handler can send something else on the same connection and wait for it. The client always waits for `OnReceived` handlers, as they decide if it should continue reading.

Small packets are sent at once, without waiting for earlier packets to be acknowledged. This keeps response times short. Set `client.Client.NoDelay = false` to send fewer packets instead.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
