# Waher.Security.PKCS

Work with Public Key Cryptography Standards (PKCS), certificate requests and DER-encoded values.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.PKCS
```

## Usage

For a basic DER value, write an integer to `DerEncoder` and retrieve its encoded bytes. Use `CertificateRequest` for certificate request data.

```csharp
using Waher.Security.PKCS;

using var encoder = new DerEncoder();
encoder.INTEGER(42);
byte[] der = encoder.ToArray();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PKCS)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PKCS.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
