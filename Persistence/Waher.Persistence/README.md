# Waher.Persistence

Store and query objects using metadata on their .NET classes. The database abstraction lets an application use the same object model with different storage providers.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence
```

## Initializing the type inventory

Database providers, such as `Waher.Persistence.Files`, find object serializers and the classes of stored objects through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before creating the database provider. Until then, the provider throws an exception saying that the inventory engine is not initialized properly. Classes in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include: this library, the database provider and the libraries it uses, and your own assemblies containing persisted classes. The following example uses `Waher.Persistence.Files`.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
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

Choose a provider such as `Waher.Persistence.Files` or `Waher.Persistence.MongoDB`. Register the configured `IDatabaseProvider` once during startup before inserting or querying objects. Here `reading` is an instance of a persisted class, such as the `Reading` class below.

```csharp
using Waher.Persistence;

Database.Register(provider);
await Database.Insert(reading);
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

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
