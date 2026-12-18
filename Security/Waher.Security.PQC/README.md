# Waher.Security.PQC

Use the post-quantum ML-KEM key encapsulation mechanism (FIPS 203) and ML-DSA signatures (FIPS 204). Supported parameter sets are ML-KEM-512, ML-KEM-768, ML-KEM-1024, ML-DSA-44, ML-DSA-65 and ML-DSA-87.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.PQC
```

## Usage

Select `ML_KEM` for key encapsulation or `ML_DSA` for signing. Match the parameter set to the other end of the protocol. See the test project for key generation, encapsulation and signature examples.

To use ML-DSA keys in Public Key Infrastructure (PKI), as defined in RFC 9881, use `MlDsa44`, `MlDsa65` or `MlDsa87` in the `Waher.Security.PQC.SignatureAlgorithms` namespace. They sign certificate requests (`Waher.Security.PKCS.CertificateRequest`), and export private keys to PFX files (`Waher.Security.PKCS.Pfx.PfxEncoder`). `Waher.Security.PKCS` finds them through `Waher.Runtime.Inventory`, so include this library when you initialize the type inventory, for example with `typeof(Waher.Security.PQC.ML_DSA).Assembly`. The `Waher.Security.PKCS` documentation describes how to initialize the inventory.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PQC)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PQC.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
