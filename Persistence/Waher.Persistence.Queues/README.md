# Waher.Persistence.Queues

Keep objects in persistent first-in, first-out (FIFO) queues backed by local files. Class metadata drives serialization, including support for dynamically compiled serializers. Queues inherit the file provider's AES-256 encryption setting.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Queues
```

## Initializing the type inventory

`Waher.Persistence.Files` finds the queue collection of this library (an `IPersistedQueueCollection` implementation) through `Waher.Runtime.Inventory`, and the queues find the classes of queued objects the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.Queues.FileQueueCollection).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly,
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

Use a `Waher.Persistence.Files` provider, and request a named queue after registering the provider.

```csharp
var queue = await Waher.Persistence.Database.GetQueue("readings");
```

### Queued objects

Objects are serialized using the metadata of their classes. The class of a queued object must:

- be public and defined in a namespace. Classes declared next to top-level statements have no namespace.
- have a public constructor without parameters, unless the class is abstract.

Otherwise, adding or reading objects of the class fails.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Queues)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Queues.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
