# Waher.Persistence.Serialization.UWP

Serialize objects to binary data using class metadata. This package creates serializers dynamically and shares a binary format with `Waher.Persistence.Serialization` and `Waher.Persistence.Serialization.Compiled`. It is the Universal Windows Platform (UWP) version of `Waher.Persistence.Serialization`, and is built from the same source code.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Persistence.Serialization.UWP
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

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

## Usage

Use `BinarySerializer` and `BinaryDeserializer` when working with the binary format directly. Write and read values in the same order using the same encoding.

```csharp
using Waher.Persistence.Serialization;

var writer = new BinarySerializer("Readings", System.Text.Encoding.UTF8);
writer.Write("kitchen");
byte[] bytes = writer.GetSerialization();
```

### Serialized classes

Database providers, such as `Waher.Persistence.FilesLW.UWP`, use this package to serialize objects using the metadata of their classes. Such a class must:

- be public and defined in a namespace.
- have a public constructor without parameters, unless the class is abstract.

Otherwise, serializing objects of the class fails.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Serialization.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Serialization)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
