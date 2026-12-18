# Waher.Runtime.HashStore

Keep persistent hash receipts in separate realms and verify whether a hash has been recorded. The architecture also supports distributing hashes through a ledger.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.HashStore
```

## Initializing the type inventory

Database providers, such as `Waher.Persistence.Files`, find object serializers and the classes of stored objects through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before creating the database provider. Until then, the provider throws an exception saying that the inventory engine is not initialized properly. Classes in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include: this library, the database provider and the libraries it uses, and your own assemblies containing persisted classes. The following example uses `Waher.Persistence.Files`.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Runtime.HashStore.PersistedHashes).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Persistence.Files.FilesProvider).Assembly,
    typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly,
    typeof(Waher.Script.Expression).Assembly);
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

Set up persistence and use the same realm when adding and checking a hash. The example assumes `digest` contains the hash bytes.

```csharp
using Waher.Runtime.HashStore;

await PersistedHashes.AddHash("receipts", digest);
bool recorded = await PersistedHashes.VerifyHash("receipts", digest);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.HashStore)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
