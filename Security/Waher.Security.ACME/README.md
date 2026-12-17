# Waher.Security.ACME

Request and manage certificates from ACME-compatible servers using ACME v2.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.ACME
```

## Usage

Create an `AcmeClient` using the authority's directory URI and the RSA parameters for the account. Retrieve the directory before working with accounts, orders and authorization challenges.

```csharp
using Waher.Security.ACME;

using var client = new AcmeClient(directoryUri, accountKey);
var directory = await client.GetDirectory();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.ACME)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.ACME.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
