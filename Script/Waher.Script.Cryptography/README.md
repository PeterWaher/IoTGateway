# Waher.Script.Cryptography

Use cryptographic functions in Waher Script, including random byte generation and elliptic curve operations.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Cryptography
```

## Initializing the type inventory

The script engine in `Waher.Script` finds the functions of this extension through `Waher.Runtime.Inventory` when it parses a script, so the extension must be part of the inventory. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Cryptography.Functions.RandomBytes).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Counters.RuntimeCounters).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.ChaChaPoly.ChaCha20).Assembly,
    typeof(Waher.Security.E2EE.E2eEndpoint).Assembly,
    typeof(Waher.Security.EllipticCurves.NistP256).Assembly,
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

## Using the extension

Once the extension is part of the type inventory, its functions are available in the scripts the application evaluates.

### Waher Script example

The argument to `RandomBytes` specifies the number of bytes to generate.

```text
RandomBytes(32)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#cryptographyRelatedFunctionsWaherScriptCryptography)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Cryptography)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
