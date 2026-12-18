# Waher.Networking.CoAP.UWP

Exchange Constrained Application Protocol (CoAP) messages and serve resources. The DTLS integration supports connection identifiers as defined in RFC 9146.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.CoAP.UWP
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

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

## Usage

Use `CoapEndpoint` to register resources or send requests. Select the destination, acknowledgment mode and credentials for the request. For encrypted traffic configure the DTLS implementation from `Waher.Security.DTLS.UWP`.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
