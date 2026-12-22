# Waher.Networking.DNS

Look up host addresses, mail exchangers, services and TXT records. The library supports reverse lookups, internationalized domain names and DNS block lists. The resolver maintains a local resource record cache and supports DNS over HTTPS.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.DNS
```

## Initializing the type inventory

The resolver looks up the platform's mapping for international domain names (`System.Globalization.IdnMapping`) through `Waher.Runtime.Inventory` when it encodes or decodes names. When a database provider is registered, the resolver also caches responses in the object database. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.DNS.DnsResolver).Assembly,
    typeof(Waher.Persistence.Database).Assembly);
```

When a database provider is registered with `Waher.Persistence`, also include its assemblies and the assemblies containing your persisted classes. For `Waher.Persistence.Files`, add `typeof(Waher.Persistence.Files.FilesProvider).Assembly` and `typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly`.

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Choose a lookup method for the record type. Set `DnsResolver.DnsOverHttpsUri` if the application should use a DoH endpoint.

```csharp
using Waher.Networking.DNS;

var addresses = await DnsResolver.LookupIP4Addresses("example.org");
var mailHosts = await DnsResolver.LookupMailExchange("example.org");
```

## DNSSEC

The library does not validate DNSSEC signatures itself. It can ask the DNS server it uses, which must be a validating resolver, whether it validated a response:

```csharp
using Waher.Networking.DNS;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;

DnsResponse response = await DnsResolver.Query("example.org", QTYPE.A, QCLASS.IN, true);
bool validated = response.AuthenticData;
```

The last argument sets the DNSSEC OK (DO) bit of an EDNS(0) record in the request. The response then includes the signatures (`RRSIG` records) of the records it contains, and `AuthenticData` tells whether the server set the Authentic Data (AD) flag. The flag is only accepted from the default server, or the DoH server if one is used, and never for truncated responses. It can only be trusted as far as that server, and the channel to it, can: prefer a DoH endpoint of a validating resolver, or a validating resolver on the same host. `DS`, `DNSKEY`, `RRSIG` and `TLSA` records are parsed.

For DANE, `DnsResolver.TryLookupTlsa("example.org", 443, "tcp")` returns only validated TLSA records. An empty array means there are none that can be used, and null means the look-up failed: a DANE client must then not connect.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.DNS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.DNS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
