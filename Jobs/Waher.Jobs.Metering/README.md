# Waher.Jobs.Metering

Build jobs that read sensor data from metering nodes. A job can route readings to processors and outputs. For actuator control, use the control interface of the target metering node.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Jobs.Metering
```

## Initializing the type inventory

`Waher.Jobs` finds the node types of this library through `Waher.Runtime.Inventory`, and stores the nodes in the object database (`Waher.Persistence`), whose providers find persisted classes the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Jobs.Metering.NodeTypes.SensorDataReadoutTaskNode).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Groups.GroupSource).Assembly,
    typeof(Waher.Groups.Metering.NodeTypes.MeteringGroup).Assembly,
    typeof(Waher.Jobs.JobSource).Assembly,
    typeof(Waher.Output.OutputSource).Assembly,
    typeof(Waher.Output.Metering.NodeTypes.InternalDatabaseOutput).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Processors.ProcessorSource).Assembly,
    typeof(Waher.Processors.Metering.NodeTypes.Fields.DecisionTree).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Runtime.Statistics.Bucket).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly,
    typeof(Waher.Things.ThingReference).Assembly,
    typeof(Waher.Things.Metering.MeteringTopology).Assembly);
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

Add a `SensorDataReadoutTaskNode` to a job and attach a `MeteringNodeReference` or `GroupReference`. Select the field names, field types and timeout. Add `ProcessorReference` and `OutputReference` nodes for processing and storage.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Jobs/Waher.Jobs.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
