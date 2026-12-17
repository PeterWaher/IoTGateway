# Waher.Networking.UWP

Build network clients and servers with shared abstractions for binary and text protocols. The library includes communication layers and sniffers for observing traffic.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.UWP
```

## Usage

Choose a binary or text transport to match the protocol. For a TCP client, attach the receive handlers before calling `ConnectAsync` and check the result before sending data.

```csharp
using Waher.Networking;

var client = new BinaryTcpClient(false);
bool connected = await client.ConnectAsync("device.example.org", 9000);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
