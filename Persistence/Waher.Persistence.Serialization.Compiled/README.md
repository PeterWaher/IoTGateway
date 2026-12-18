# Waher.Persistence.Serialization.Compiled

Serialize objects to binary data using dynamically generated serializers with runtime compilation support. The format is compatible with `Waher.Persistence.Serialization` and uses metadata from the class definitions.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Serialization.Compiled
```

## Initializing the type inventory

The library finds object serializers (`IObjectSerializer` implementations) and the classes of serialized objects through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

Also include the assemblies containing the classes you serialize.

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Use the shared `Waher.Persistence.Serialization` namespace. The example writes a string using the binary format. Read the values in the same order with `BinaryDeserializer`.

```csharp
using Waher.Persistence.Serialization;

var writer = new BinarySerializer("Readings", System.Text.Encoding.UTF8);
writer.Write("kitchen");
byte[] bytes = writer.GetSerialization();
```

### Serialized classes

Database providers, such as `Waher.Persistence.Files`, use this package to serialize objects using the metadata of their classes. Such a class must:

- be public and defined in a namespace. Classes declared next to top-level statements have no namespace.
- have a public constructor without parameters, unless the class is abstract.

Otherwise, serializing objects of the class fails.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Serialization.Compiled)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
