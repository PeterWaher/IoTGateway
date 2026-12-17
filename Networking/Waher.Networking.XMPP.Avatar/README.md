# Waher.Networking.XMPP.Avatar

Manage user avatars with the XMPP client. Retrieve an avatar by bare JID or update the local avatar.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Avatar
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Attach the extension to your XMPP client and request the avatar for a contact. Use `UpdateLocalAvatarAsync` to change your own image.

```csharp
using Waher.Networking.XMPP.Avatar;

var avatars = new AvatarClient(client);
var avatar = await avatars.GetAvatarAsync("contact@example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Avatar)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
