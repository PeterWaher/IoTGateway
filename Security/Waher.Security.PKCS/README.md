# Waher.Security.PKCS

Work with Public Key Cryptography Standards (PKCS), certificate requests and DER-encoded values.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.PKCS
```

## Initializing the type inventory

The library finds signature algorithms and PFX encryption methods (`ISignatureAlgorithm` and `IPfxEncryption` implementations), and ASN.1 types identified by object identifiers, through `Waher.Runtime.Inventory`. Include the assemblies of the algorithms you use, such as `Waher.Security.EllipticCurves` or `Waher.Security.PQC`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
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

For a basic DER value, write an integer to `DerEncoder` and retrieve its encoded bytes. Use `CertificateRequest` for certificate request data.

```csharp
using Waher.Security.PKCS;

using var encoder = new DerEncoder();
encoder.INTEGER(42);
byte[] der = encoder.ToArray();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PKCS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PKCS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
