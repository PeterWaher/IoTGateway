# Waher.Processors.Metering

Process sensor readings in transit between a metering job and its output. The package includes decision trees, field conditions and unit conversion.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Processors.Metering
```

## Initializing the type inventory

`Waher.Processors` finds the node types of this library through `Waher.Runtime.Inventory`, and script processing nodes evaluate Waher Script, which finds functions the same way. Nodes are stored in the object database (`Waher.Persistence`), whose providers also find persisted classes through the inventory. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Processors.Metering.NodeTypes.Fields.DecisionTree).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Groups.GroupSource).Assembly,
    typeof(Waher.Jobs.JobSource).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Processors.ProcessorSource).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Runtime.Statistics.Bucket).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Things.ThingReference).Assembly);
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

Create a field-processing decision tree and add a `UnitConversion` statement to convert readings. Point the metering task's processor reference at the tree. Implement `ISensorDataProcessor` to supply custom processing.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Processors/Waher.Processors.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
