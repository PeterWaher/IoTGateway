# Waher.Networking.XMPP.Avatar.UWP

Manage user avatars with the XMPP client. Retrieve an avatar by bare JID or update the local avatar.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Avatar.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Attach the extension to your XMPP client and request the avatar for a contact. Use `UpdateLocalAvatarAsync` to change your own image.

```csharp
using Waher.Networking.XMPP.Avatar;

var avatars = new AvatarClient(client);
var avatar = await avatars.GetAvatarAsync("contact@example.org");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Avatar.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Avatar)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
