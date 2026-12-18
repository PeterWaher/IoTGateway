# Waher.Persistence.Remote

This package defines a proxy for forwarding `Waher.Persistence` database requests to a remote server. The design uses class metadata and dynamically compiled serializers for object storage and retrieval.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Remote
```

## Initializing the type inventory

The provider serializes objects with `Waher.Persistence.Serialization.Compiled`, which finds object serializers and the classes of stored objects through `Waher.Runtime.Inventory`. It secures the communication with `Waher.Security.E2ee`, which finds encryption algorithms the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.Remote.RemoteDatabaseProvider).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly,
    typeof(Waher.Runtime.Counters.RuntimeCounters).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.ChaChaPoly.ChaCha20).Assembly,
    typeof(Waher.Security.E2EE.E2eEndpoint).Assembly,
    typeof(Waher.Security.EllipticCurves.NistP256).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.PQC.ML_KEM).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly);
```

Also include the assemblies containing your persisted classes, so that stored objects are loaded as instances of their classes.

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Implementation status

The `RemoteDatabaseProvider` constructor accepts a host, port and encryption flag, but its body is empty. Database operations such as `Insert` and `Find` throw `NotImplementedException`. For a functioning database, use an implemented provider such as `Waher.Persistence.Files`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Remote)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
