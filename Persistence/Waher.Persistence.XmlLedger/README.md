# Waher.Persistence.XmlLedger

Record database changes in XML ledger files and control how long files are retained. The ledger handles new, updated and deleted entries and cleared collections.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.XmlLedger
```

## Initializing the type inventory

The ledger records changes made through the object database (`Waher.Persistence`), whose providers find serializers and persisted classes through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.XmlLedger.XmlFileLedger).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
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

Choose a file path in the program data directory and specify the retention period in days. Register the ledger with the persistence layer and enable recording of database events in the host. The example uses a relative path.

```csharp
using Waher.Persistence.XmlLedger;

var ledger = new XmlFileLedger("changes.xml", 30);
Waher.Persistence.Ledger.Register(ledger);
Waher.Persistence.Ledger.StartListeningToDatabaseEvents();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.XmlLedger)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.XmlLedger.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
