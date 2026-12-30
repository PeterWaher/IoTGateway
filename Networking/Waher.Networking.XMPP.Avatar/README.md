# Waher.Networking.XMPP.Avatar

Manage user avatars with the XMPP client. Retrieve an avatar by bare JID or update the local avatar.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Avatar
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

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Attach the extension to your XMPP client and request the avatar for a contact. Use `UpdateLocalAvatarAsync` to change your own image.

```csharp
using Waher.Networking.XMPP.Avatar;

var avatars = new AvatarClient(client);
var avatar = await avatars.GetAvatarAsync("contact@example.org");
```

The last argument of `UpdateLocalAvatarAsync` controls if a copy of the avatar is stored on the broker. Anyone who can reach the broker can get the copy, also when your client is not connected. Use `UpdateAvatarOnBrokerAsync` to store or remove the copy later, without changing the avatar.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Avatar)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
