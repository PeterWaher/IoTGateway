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

### Object IDs

MongoDB identifies objects using Object IDs, which contain 12 bytes. The property marked with the `ObjectId` attribute can be of type `MongoDB.Bson.ObjectId`, `string`, `byte[]` or `System.Guid`. GUIDs contain 16 bytes. The provider converts between the two as follows:

- An Object ID is converted to a GUID by appending 4 bytes, which are zero.
- A GUID is converted to an Object ID by truncating its last 4 bytes. If any of these bytes is not zero, an `ArgumentException` is thrown, as information would otherwise be lost. You can therefore use GUIDs created by the provider, but not GUIDs from `Guid.NewGuid()` or from another type of database.

When you load or search for an object, you can identify it with any of these types, regardless of the type of its property. Strings can contain the 24 hexadecimal digits of an Object ID, or a GUID. Arrays can contain the 12 bytes of an Object ID, or the 16 bytes of a GUID.

By default, the provider sets properties of type `string` and `byte[]` to the 24 hexadecimal digits or 12 bytes of the Object ID. If your application expects GUIDs, set the `GuidObjectIds` option. Such properties then get GUIDs, containing 36 characters or 16 bytes.

```csharp
using MongoDB.Driver;
using Waher.Persistence.MongoDB;

var provider = new MongoDBProvider(
    MongoClientSettings.FromConnectionString("mongodb://localhost:27017"),
    "Station", "Readings",
    new MongoDBProviderOptions { GuidObjectIds = true });
```

### Operations on the same object

You can insert, update or delete the same object instance several times, without waiting for each operation to complete. The provider performs the operations in the order you call them. Each operation stores the state the object has when the operation is performed.

### Searching for byte arrays

You can search for objects by comparing properties of type `byte[]` using the filters `FilterFieldEqualTo` and `FilterFieldNotEqualTo`. Filters that compare the order of values throw a `NotSupportedException` for byte arrays, as MongoDB orders byte arrays by length first.

### Encrypted properties

Properties marked with the `Encrypted` attribute are encrypted before they are stored. This requires an encryption key of 32 bytes, which you provide using the `EncryptionKey` option. Create the key once, using a cryptographic random number generator, and store it in a secure location outside of the database. Provide the same key every time you open the database. Without the key, storing objects with encrypted properties, and loading encrypted values, fails with an `InvalidOperationException`. If you lose the key, the encrypted values are lost.

Encrypted values are not decrypted when you export the database. They can only be imported to a database with the same name, using the same key. If you try to import them to another database, a `CryptographicException` is thrown.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.MongoDB)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.MongoDB.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
