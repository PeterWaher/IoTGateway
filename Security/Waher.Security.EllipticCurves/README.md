# Waher.Security.EllipticCurves

Work with elliptic curve Diffie–Hellman (ECDH), the Elliptic Curve Digital Signature Algorithm (ECDSA) and the Edwards-curve Digital Signature Algorithm (EdDSA).

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.EllipticCurves
```

## Usage

Select a curve supported by the protocol and peer. The example inspects the curve name of the NIST P-256 implementation.

```csharp
using Waher.Security.EllipticCurves;

var curve = new NistP256();
string name = curve.CurveName;
```

## Curves

NIST P-192, P-224, P-256, P-384 and P-521, Curve25519, Curve448, Edwards25519, Edwards448 (Goldilocks), and Brainpool P-160, P-192, P-224, P-256, P-320, P-384 and P-512.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.EllipticCurves)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.EllipticCurves.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
