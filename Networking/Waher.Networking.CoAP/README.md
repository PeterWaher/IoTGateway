# Waher.Networking.CoAP

Exchange Constrained Application Protocol (CoAP) messages and serve resources. The DTLS integration supports connection identifiers as defined in RFC 9146.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.CoAP
```

## Usage

Use `CoapEndpoint` to register resources or send requests. Select the destination, acknowledgment mode and credentials for the request. For encrypted traffic configure the DTLS implementation from `Waher.Security.DTLS`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
