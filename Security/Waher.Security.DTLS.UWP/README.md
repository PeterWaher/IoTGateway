# Waher.Security.DTLS.UWP

Protect datagrams with DTLS 1.2 (RFC 6347). The library supports connection identifiers (RFC 9146), pre-shared keys and AES-CCM. The transport is abstracted from the DTLS protocol.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Security.DTLS.UWP
```

## Usage

Use `DtlsOverUdp` with a UDP client or create a `DtlsEndpoint` over an `ICommunicationLayer` implementation. Configure the endpoint mode and credentials before starting the handshake.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
