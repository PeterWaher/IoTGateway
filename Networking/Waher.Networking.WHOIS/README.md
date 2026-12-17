# Waher.Networking.WHOIS

Query Regional Internet Registries for IP address information over WHOIS (RFC 3912).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.WHOIS
```

## Usage

Pass an IP address to `WhoIsClient.Query` to obtain the registry's text response. A separate overload accepts a registry hostname and an entity to look up.

```csharp
using Waher.Networking.WHOIS;

var address = System.Net.IPAddress.Parse("1.1.1.1");
string response = await WhoIsClient.Query(address);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.WHOIS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.WHOIS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
