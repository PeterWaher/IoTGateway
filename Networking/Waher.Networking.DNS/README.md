# Waher.Networking.DNS

Look up host addresses, mail exchangers, services and TXT records. The library supports reverse lookups, internationalized domain names and DNS block lists. The resolver maintains a local resource record cache and supports DNS over HTTPS.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.DNS
```

## Usage

Choose a lookup method for the record type. Set `DnsResolver.DnsOverHttpsUri` if the application should use a DoH endpoint.

```csharp
using Waher.Networking.DNS;

var addresses = await DnsResolver.LookupIP4Addresses("example.org");
var mailHosts = await DnsResolver.LookupMailExchange("example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.DNS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.DNS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
