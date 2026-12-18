# Waher.Networking.CoAP

Exchange Constrained Application Protocol (CoAP) messages and serve resources. The DTLS integration supports connection identifiers as defined in RFC 9146.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.CoAP
```

## Initializing the type inventory

The library finds content formats and options (`ICoapContentFormat` and `ICoapOption` implementations) through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.CoAP.CoapEndpoint).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.DTLS.DtlsEndpoint).Assembly);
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

Use `CoapEndpoint` to register resources or send requests. Select the destination, acknowledgment mode and credentials for the request. For encrypted traffic configure the DTLS implementation from `Waher.Security.DTLS`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
