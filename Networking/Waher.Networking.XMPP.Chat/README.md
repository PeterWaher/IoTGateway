# Waher.Networking.XMPP.Chat

Provide an interactive chat interface to an IoT device over XMPP.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Chat
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Create a `ChatServer` using the device's `XmppClient`, `BobClient` for Bits of Binary and `SensorServer` for readings. Keep it active for the lifetime of the connection.

```csharp
using Waher.Networking.XMPP.Chat;

var chat = new ChatServer(client, bobClient, sensorServer);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Chat)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
