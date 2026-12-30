# Waher.Networking.XMPP.Avatar.UWP

Manage user avatars with the XMPP client. Retrieve an avatar by bare JID or update the local avatar.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Avatar.UWP
```

## Initializing the type inventory

`AvatarClient` stores avatars and settings in the object database (`Waher.Persistence`), whose providers find persisted classes through `Waher.Runtime.Inventory`, and uses `PepClient`, which finds personal event types the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.XMPP.Avatar.AvatarClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

When a database provider is registered with `Waher.Persistence`, also include its assemblies and the assemblies containing your persisted classes. For `Waher.Persistence.Files`, add `typeof(Waher.Persistence.Files.FilesProvider).Assembly` and `typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly`.

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Attach the extension to your XMPP client and request the avatar for a contact. Use `UpdateLocalAvatarAsync` to change your own image.

```csharp
using Waher.Networking.XMPP.Avatar;

var avatars = new AvatarClient(client);
var avatar = await avatars.GetAvatarAsync("contact@example.org");
```

The last argument of `UpdateLocalAvatarAsync` controls if a copy of the avatar is stored on the broker. Anyone who can reach the broker can get the copy, also when your client is not connected. Use `UpdateAvatarOnBrokerAsync` to store or remove the copy later, without changing the avatar.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Avatar.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Avatar)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
