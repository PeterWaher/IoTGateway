# Waher.Networking.HTTP.Brotli

Add Brotli response compression to a `Waher.Networking.HTTP` server. Static and dynamic compression can be configured separately.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.Brotli
```

## Initializing the type inventory

`Waher.Networking.HTTP` finds the Brotli content encoding of this library (an `IContentEncoding` implementation) through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.HTTP.Brotli.BrotliContentEncoding).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly);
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

Supply an application data directory to `BrotliContentEncoding.Init`. A client can request the encoding with `Accept-Encoding: br`.

```csharp
using Waher.Networking.HTTP.Brotli;

BrotliContentEncoding.Init(System.IO.Path.GetFullPath("data"));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.Brotli)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
