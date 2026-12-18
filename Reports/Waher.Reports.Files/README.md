# Waher.Reports.Files

Publish file-based reports from application data folders. XML defines the report structure and Waher Script supplies the processing logic.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Reports.Files
```

## Initializing the type inventory

Report files use Waher Script, which finds functions, constants and keywords through `Waher.Runtime.Inventory`, and `Waher.Reports` finds the node types of this library the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Reports.Files.ReportFilesFolder).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Content.Xsl.XSL).Assembly,
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Networking.XMPP.Provisioning.ProvisioningClient).Assembly,
    typeof(Waher.Networking.XMPP.Sensor.SensorClient).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Reports.ReportsDataSource).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly,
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

Use `ReportFilesFolder` to represent the directory in the report hierarchy. Each `ReportFileNode` exposes an execution command for its report. Check the report definition against the XML schema in the project.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Reports/Waher.Reports.Files)
- [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Reports/Waher.Reports.Files/Schema/ReportFile.xsd)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
