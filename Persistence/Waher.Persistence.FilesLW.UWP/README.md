# Waher.Persistence.FilesLW.UWP

Store objects in local files with optional AES-256 encryption. The lightweight provider creates serializers dynamically from class metadata, which also drives indexing, searches and retrieval. This package is the Universal Windows Platform (UWP) version of `Waher.Persistence.FilesLW`, and is built from the same source code.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Persistence.FilesLW.UWP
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

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

## Usage

Use the `Waher.Persistence.Files` namespace with this package. Supply a writable directory, a default collection and cache settings. A UWP app can write to its local application data folder. This overload creates an unencrypted store. To enable encryption, supply a custom key handler.

```csharp
using Waher.Persistence.Files;
using Waher.Persistence;

string Folder = System.IO.Path.Combine(
    Windows.Storage.ApplicationData.Current.LocalFolder.Path, "Data");

var provider = await FilesProvider.CreateAsync(Folder, "Default",
    8192, 1000, 8192, System.Text.Encoding.UTF8, 10000);
Database.Register(provider);
```

### Persisted classes

A persisted class must:

- be public and defined in a namespace.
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

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
