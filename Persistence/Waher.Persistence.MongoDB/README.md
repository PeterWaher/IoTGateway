# Waher.Persistence.MongoDB

Use MongoDB as the object database behind `Waher.Persistence`.

## Getting started

This package targets .NET 8 (`net8.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.MongoDB
```

## Initializing the type inventory

The provider finds object serializers, persisted queue implementations and the classes of stored objects through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.MongoDB.MongoDBProvider).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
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

Choose a reachable MongoDB host, database and default collection. Register the provider before using the database facade. Other constructor overloads accept additional connection settings.

```csharp
using Waher.Persistence.MongoDB;

var provider = new MongoDBProvider("localhost", "Station", "Readings");
Waher.Persistence.Database.Register(provider);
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

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.MongoDB)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.MongoDB.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
