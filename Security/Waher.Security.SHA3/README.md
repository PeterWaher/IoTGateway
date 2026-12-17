# Waher.Security.SHA3

Compute SHA-3 hashes with the Keccak implementation from NIST FIPS 202. The package also includes the general Keccak permutation and the SHAKE128, SHAKE256, RawSHAKE128 and RawSHAKE256 extendable-output functions.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.SHA3
```

## Usage

Choose a fixed digest size or an extendable-output function. This example computes a SHA3-256 digest of a UTF-8 string.

```csharp
using Waher.Security.SHA3;

byte[] input = System.Text.Encoding.UTF8.GetBytes("abc");
byte[] digest = new SHA3_256().ComputeHash(input);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.SHA3)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.SHA3.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
