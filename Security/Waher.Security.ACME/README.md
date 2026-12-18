# Waher.Security.ACME

Request and manage certificates from ACME-compatible servers using ACME v2.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.ACME
```

## Initializing the type inventory

The client signs requests with `Waher.Security.JWS` and creates certificate requests with `Waher.Security.PKCS`, which find signature algorithms through `Waher.Runtime.Inventory`. On platforms where it needs the legacy RSA implementation, the client also finds it through the inventory when it creates keys. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Security.ACME.AcmeClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.JWS.JwsAlgorithm).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly);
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

Create an `AcmeClient` using the authority's directory URI and the RSA parameters for the account. Retrieve the directory before working with accounts, orders and authorization challenges.

```csharp
using Waher.Security.ACME;

using var client = new AcmeClient(directoryUri, accountKey);
var directory = await client.GetDirectory();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.ACME)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.ACME.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
