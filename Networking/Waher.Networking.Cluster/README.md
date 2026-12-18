# Waher.Networking.Cluster

Coordinate applications over a UDP multicast channel using AES-256 encrypted datagrams and a shared secret. Cluster members can exchange unacknowledged, acknowledged or assured messages, execute request/response commands, serialize objects and lock shared resources.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.Cluster
```

## Initializing the type inventory

The endpoint finds property serializers (`IProperty` implementations) and the classes of received objects through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(typeof(Waher.Networking.Cluster.ClusterEndpoint).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Configure each `ClusterEndpoint` with the same multicast address, port and shared secret. Register the assemblies containing your messages with the type inventory. Choose `SendMessageAcknowledgedAsync` when the sender needs acknowledgments.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Cluster)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Cluster.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
