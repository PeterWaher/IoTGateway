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

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Provide an `EndpointSecurity` instance as `security`. Call `StartSessionAsync` to open a session, display the incoming screen tiles and call `StopSessionAsync` when finished.

```csharp
using Waher.Networking.XMPP.RDP;

var desktop = new RemoteDesktopClient(client, security);
```

### Receiving the screen over SOCKS5

If there is a SOCKS5 proxy, the remote computer offers a SOCKS5 stream for its screen, which is faster than XMPP. The Stream ID is the Session ID. The stream is encrypted end-to-end, with keys that only exist during the session. Accept it if `TryOpenStream` returns `true`:

```csharp
using System.Threading.Tasks;
using Waher.Networking.XMPP.P2P.SOCKS5;

var proxy = new Socks5Proxy(client);

proxy.OnOpen += (sender, e) =>
{
    if (desktop.TryGetSession(e.StreamId, out RemoteDesktopSession session) && session.TryOpenStream(e))
        e.AcceptStream(DataReceived, StreamClosed, session);

    return Task.CompletedTask;
};
```

Each block in the stream starts with its length in two bytes, the most significant byte first. Decrypt each block with `DecryptBlock`, and close the stream if it returns `null`. An application that does not accept the stream receives the screen over XMPP instead, which is also encrypted end-to-end.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.RDP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
