# Waher.Security.SPF

Evaluate Sender Policy Framework (SPF) records as defined in RFC 7208.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.SPF
```

## Initializing the type inventory

The resolver uses `Waher.Networking.DNS`, which looks up the platform's mapping for international domain names through `Waher.Runtime.Inventory` when it encodes or decodes names. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Security.SPF.SpfResolver).Assembly,
    typeof(Waher.Networking.DNS.DnsResolver).Assembly,
    typeof(Waher.Persistence.Database).Assembly);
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

Use `SpfResolver.CheckHost` with the sending IP address, domain, envelope sender, greeting domain and receiving host domain. The result pairs an `SpfResult` with an explanation. The resolver needs access to DNS.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.SPF)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.SPF.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
