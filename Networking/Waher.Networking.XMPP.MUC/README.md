# Waher.Networking.XMPP.MUC

Join and manage multi-user chat rooms over XMPP (XEP-0045). The client also supports direct invitations (XEP-0249) and self-ping (XEP-0410).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.MUC
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Provide the address of the chat service and choose a room and nickname. Use `LeaveRoomAsync` to leave the room.

```csharp
using Waher.Networking.XMPP.MUC;

var chat = new MultiUserChatClient(client, "conference.example.org");
var presence = await chat.EnterRoomAsync("sensors", "conference.example.org", "station");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.MUC)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
