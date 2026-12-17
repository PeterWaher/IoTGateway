# Waher.Security.TOTP

Calculate and validate HMAC-based one-time passwords (HOTP, RFC 4226) and time-based one-time passwords (TOTP, RFC 6238).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.TOTP
```

## Usage

Choose `HotpCalculator` for a counter or `TotpCalculator` for a timestamp. Pair it with the corresponding validator. The example uses the shared secret bytes and the current UTC time.

```csharp
using Waher.Security.TOTP;

var calculator = new TotpCalculator(secret);
int code = calculator.Compute(System.DateTime.UtcNow);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.TOTP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.TOTP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
