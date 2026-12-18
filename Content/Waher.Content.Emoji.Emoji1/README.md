# Waher.Content.Emoji.Emoji1

Use locally stored Emoji One artwork from [Emoji One](https://emojione.com/) with the `Waher.Content.Emoji` interfaces. The provider supports PNG and SVG files.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Emoji.Emoji1
```

## Initializing the type inventory

The library records the state of the local emoji files with `Waher.Runtime.Settings`, which stores settings in the object database, and handles images with `Waher.Content`. Both find implementations through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Emoji.Emoji1.Emoji1LocalFiles).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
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

Supply the path to your Emoji One archive and a writable application data directory. Choose the source format separately from the display dimensions. Keep the provider alive while rendering and dispose it afterwards.

```csharp
using Waher.Content.Emoji.Emoji1;

using var images = new Emoji1LocalFiles(Emoji1SourceFileType.Png64, 24, 24,
    System.IO.Path.GetFullPath("Emoji1.zip"), System.IO.Path.GetFullPath("data"));
bool ready = images.WaitUntilInitialized(5000);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Emoji.Emoji1)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
