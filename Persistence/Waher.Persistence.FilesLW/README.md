# Waher.Persistence.FilesLW

Store objects in local files with optional AES-256 encryption. The lightweight provider creates serializers dynamically from class metadata, which also drives indexing, searches and retrieval.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.FilesLW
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

Use the `Waher.Persistence.Files` namespace with this package. Supply a writable directory, a default collection and cache settings. This overload creates an unencrypted store. To enable encryption, supply a custom key handler.

```csharp
using Waher.Persistence.Files;
using Waher.Persistence;

var provider = await FilesProvider.CreateAsync("Data", "Default",
    8192, 1000, 8192, System.Text.Encoding.UTF8, 10000);
Database.Register(provider);
```

### Persisted classes

A persisted class must:

- be public and defined in a namespace. Classes declared next to top-level statements have no namespace.
- have a public constructor without parameters, unless the class is abstract.
- have a public property marked with the `ObjectId` attribute, if its objects are stored with `Database.Insert`. The provider sets the property when the object is inserted.

Otherwise, storing or loading objects of the class fails.

```csharp
namespace Station.Model
{
    public class Reading
    {
        [Waher.Persistence.Attributes.ObjectId]
        public string ObjectId { get; set; }

        public string Sensor { get; set; }
        public double Value { get; set; }
    }
}
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
