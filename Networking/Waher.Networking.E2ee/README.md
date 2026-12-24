# Waher.Networking.E2ee

Add end-to-end encrypted communication to a binary transport using `Waher.Networking` and `Waher.Security.E2ee`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.E2ee
```

## Initializing the type inventory

`Waher.Security.E2ee` finds end-to-end encryption endpoints and symmetric ciphers (`IE2eEndpoint` and `IE2eSymmetricCipher` implementations) through `Waher.Runtime.Inventory`. Include the assemblies of the algorithms the peers use. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.E2ee.E2eeLayer).Assembly,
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

Wrap an `IBinaryTransportLayer` in `E2eeLayer`. Configure the initiator and responder with the same shared secret, with compatible security strength and signature settings, and with the same hash algorithm (SHA-256, if not specified). Use `NegotiateKeys` during connection setup before exchanging application data.

The keys that protect messages are derived from the shared secret and from the keys the parties negotiate. A party in the middle that does not know the shared secret can neither read messages, nor change them or send its own without being detected. Use at least 32 random bytes as shared secret, not a password, and let only the two parties know it. `NegotiateKeys` does not detect if the parties use different secrets. In that case, the first message is rejected, and `OnProtocolError` is raised on both sides.

A message is rejected if it has been changed, repeated or reordered on the way, or if an earlier message is missing. An HMAC is added to messages if the symmetric cipher selected does not authenticate them itself.

Several threads can send messages at the same time. The layer encrypts and queues one message at a time, and sends them in that order.

Events are decoupled by default. The layer does not wait for event handlers to complete, so they can wait for something else that happens on the same connection, such as sending a message or receiving a reply. Event handlers for received messages are called in the order the messages arrive, but a call can start before previous calls have completed. To process one message at a time, pass `false` in the `DecoupledEvents` argument. Event handlers must then not wait for other messages on the same connection.

The negotiation always waits for the event handler of `OnRemoteEndpoints`, so that it can reject the remote party by setting `Valid` to `false`. The remote party is also rejected if the event handler fails.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.E2ee)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
