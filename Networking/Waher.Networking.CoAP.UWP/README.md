# Waher.Networking.CoAP.UWP

Exchange Constrained Application Protocol (CoAP) messages and serve resources. The DTLS integration supports connection identifiers as defined in RFC 9146.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.CoAP.UWP
```

## Usage

Use `CoapEndpoint` to register resources or send requests. Select the destination, acknowledgment mode and credentials for the request. For encrypted traffic configure the DTLS implementation from `Waher.Security.DTLS.UWP`.

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.CoAP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
