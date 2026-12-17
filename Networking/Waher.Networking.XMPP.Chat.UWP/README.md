# Waher.Networking.XMPP.Chat.UWP

Provide an interactive chat interface to an IoT device over XMPP.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Chat.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Create a `ChatServer` using the device's `XmppClient`, `BobClient` for Bits of Binary and `SensorServer` for readings. Keep it active for the lifetime of the connection.

```csharp
using Waher.Networking.XMPP.Chat;

var chat = new ChatServer(client, bobClient, sensorServer);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Chat.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Chat)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
