# Waher.Script.Networking

Use network protocols from Waher Script. The package includes DNS, reverse DNS, WHOIS and RDAP functions.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Networking
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Networking.Functions.Dns).Assembly);
```

### Waher Script example

With DNS access available to the host, supply a domain name to the resolver.

```text
Dns("example.org")
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#networkingRelatedFunctionsWaherScriptNetworking)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Networking)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
