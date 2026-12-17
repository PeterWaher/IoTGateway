# Waher.Networking.WHOIS.UWP

Query Regional Internet Registries for IP address information over WHOIS (RFC 3912).

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.WHOIS.UWP
```

## Usage

Pass an IP address to `WhoIsClient.Query` to obtain the registry's text response. A separate overload accepts a registry hostname and an entity to look up.

```csharp
using Waher.Networking.WHOIS;

var address = System.Net.IPAddress.Parse("1.1.1.1");
string response = await WhoIsClient.Query(address);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.WHOIS.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.WHOIS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.WHOIS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
