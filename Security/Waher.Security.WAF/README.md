# Waher.Security.WAF

Apply XML-defined web application firewall rules to requests handled by `Waher.Networking.HTTP`. The firewall can use a login auditor. Persistent users, roles, credential hashes and hierarchical privileges are provided separately by `Waher.Security.Users`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.WAF
```

## Usage

Prepare a rules file using the WAF schema. Supply an `ILoginAuditor` and an application data directory, then assign the loaded firewall to the host's `HttpServer`.

```csharp
using Waher.Security.WAF;

server.WebApplicationFirewall = WebApplicationFirewall.LoadFromFile(
    "WAF.xml", loginAuditor, dataFolder);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.WAF)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.WAF.Test)
- [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Security/Waher.Security.WAF/Schema/WAF.xsd)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
