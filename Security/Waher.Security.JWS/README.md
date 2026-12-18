# Waher.Security.JWS

Encode, decode and validate JSON Web Signatures (JWS) as specified in RFC 7515.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.JWS
```

## Initializing the type inventory

The library finds JWS algorithms (`IJwsAlgorithm` implementations) through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Security.JWS.JwsAlgorithm).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Inspect available algorithm names, then use the implementation required by the application for `Sign` or `IsValid`.

```csharp
using Waher.Security.JWS;

string[] algorithms = JwsAlgorithm.GetAlgorithmNames();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWS)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
