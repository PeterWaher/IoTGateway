# Waher.Security.DTLS

Protect datagrams with DTLS 1.2 (RFC 6347). The library supports connection identifiers (RFC 9146), pre-shared keys and AES-CCM. The transport is abstracted from the DTLS protocol.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.DTLS
```

## Usage

Use `DtlsOverUdp` with a UDP client or create a `DtlsEndpoint` over an `ICommunicationLayer` implementation. Configure the endpoint mode and credentials before starting the handshake.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.DTLS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
