# Waher.Security.DTLS.UWP

Protect datagrams with DTLS 1.2 (RFC 6347). The library supports connection identifiers (RFC 9146), pre-shared keys and AES-CCM. The transport is abstracted from the DTLS protocol.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Security.DTLS.UWP
```

## Initializing the type inventory

The library finds cipher suites (`ICipher` implementations) through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(typeof(Waher.Security.DTLS.DtlsEndpoint).Assembly);
```

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

## Usage

Use `DtlsOverUdp` with a UDP client or create a `DtlsEndpoint` over an `ICommunicationLayer` implementation. Configure the endpoint mode and credentials before starting the handshake.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
