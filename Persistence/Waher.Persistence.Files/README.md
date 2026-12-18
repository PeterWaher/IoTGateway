# Waher.Persistence.Files

Store objects in local files with optional AES-256 encryption. Class metadata controls storage, indexing, searches and retrieval. The provider supports dynamically generated, compiled serializers.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Files
```

## Initializing the type inventory

The provider finds object serializers, persisted queue implementations and the classes of stored objects through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.Files.FilesProvider).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly,
    typeof(Waher.Script.Expression).Assembly);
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

## Usage

Choose a writable database directory, a default collection and cache settings. This example enables encryption. Register the provider once and keep it open for the lifetime of the database.

```csharp
using Waher.Persistence.Files;
using Waher.Persistence;

var provider = await FilesProvider.CreateAsync("Data", "Default",
    8192, 1000, 8192, System.Text.Encoding.UTF8, 10000, true);
Database.Register(provider);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Files)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Files.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
