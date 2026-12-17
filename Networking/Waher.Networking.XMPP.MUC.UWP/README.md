# Waher.Networking.XMPP.MUC.UWP

Join and manage multi-user chat rooms over XMPP (XEP-0045).

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.MUC.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Provide the address of the chat service and choose a room and nickname. Use `LeaveRoomAsync` to leave the room.

```csharp
using Waher.Networking.XMPP.MUC;

var chat = new MultiUserChatClient(client, "conference.example.org");
var presence = await chat.EnterRoomAsync("sensors", "conference.example.org", "station");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.MUC.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.MUC)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
