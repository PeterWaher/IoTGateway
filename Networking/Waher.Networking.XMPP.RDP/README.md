# Waher.Networking.XMPP.RDP

Open and manage remote desktop sessions over XMPP from a client application.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.RDP
```

## Initializing the type inventory

Sessions are encrypted end-to-end with `EndpointSecurity` in `Waher.Networking.XMPP.P2P`, which finds encryption endpoints and symmetric ciphers through `Waher.Runtime.Inventory`, and `XmppClient` finds alternative transports the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.XMPP.RDP.RemoteDesktopClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Counters.RuntimeCounters).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.ChaChaPoly.ChaCha20).Assembly,
    typeof(Waher.Security.E2EE.E2eEndpoint).Assembly,
    typeof(Waher.Security.EllipticCurves.NistP256).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.PQC.ML_KEM).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly);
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

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the examples. Create the `RemoteDesktopClient` with the `EndpointSecurity` instance that handles the end-to-end encryption of the XMPP client, and with a `Socks5Proxy`:

```csharp
using Waher.Networking.XMPP.P2P;
using Waher.Networking.XMPP.P2P.SOCKS5;
using Waher.Networking.XMPP.RDP;

var security = new EndpointSecurity(client, 128);
var desktop = new RemoteDesktopClient(client, security, new Socks5Proxy(client));
```

Create a session with the Full JID of the remote computer. Register event handlers before you start it, so that no events are lost:

```csharp
var session = new RemoteDesktopSession(Guid.NewGuid().ToString(), remoteFullJid, desktop);

session.TileUpdated += (sender, e) => ShowTile(e.X * session.TileSize, e.Y * session.TileSize, e.Tile);
session.StateChanged += (sender, e) =>
{
    ShowState(session.State);
    return Task.CompletedTask;
};

await desktop.StartSessionAsync(session);
```

Each tile is a PNG image of a part of the screen. Call methods such as `MouseMoved`, `MouseDown` and `KeyDown` on the session to send input. When finished, stop the session:

```csharp
await desktop.StopSessionAsync(session.RemoteJid, session.SessionId);
```

### How the screen is received

The library connects to the remote computer, and encrypts and decrypts everything that is sent, using the endpoints of the `EndpointSecurity` instance. The application only receives events. The screen is received in the first of the following ways that is available. In the first two, it is encrypted using keys that are created for the session, and exchanged using these endpoints. The `Transport` property of the session shows which way is used.

1. **Peer-to-peer:** directly from the remote computer. This has to be enabled, see below.
2. **SOCKS5:** through the SOCKS5 proxy of the broker, if there is one. If you do not provide a `Socks5Proxy`, this step is skipped. Older versions of Lil'Sis' do not encrypt what they send this way. The library logs a warning if this happens.
3. **XMPP:** in messages that pass the broker. This is normally the slowest way.

### Enabling peer-to-peer connections

```csharp
security.ServerlessMessaging = new XmppServerlessMessaging("My Application", client.FullJID);
```

This opens a port in the Internet gateway, using UPnP, and makes the IP addresses of the computer known to the contacts of the client. Set the `FullJid` property of the object if the client reconnects with another Full JID. When finished, set `ServerlessMessaging` to `null`, and call `DisposeAsync` on the object. This closes the port.

A peer-to-peer connection requires that both computers are behind an Internet gateway that supports UPnP, and that the remote computer supports peer-to-peer connections for remote desktop sessions. Otherwise, the next way is used. Establishing the connection can take a few seconds.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.RDP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
