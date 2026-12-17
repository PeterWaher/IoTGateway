# Waher.Security.PQC

Use the post-quantum ML-KEM key encapsulation mechanism (FIPS 203) and ML-DSA signatures (FIPS 204). Supported parameter sets are ML-KEM-512, ML-KEM-768, ML-KEM-1024, ML-DSA-44, ML-DSA-65 and ML-DSA-87.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.PQC
```

## Usage

Select `ML_KEM` for key encapsulation or `ML_DSA` for signing. Match the parameter set to the other end of the protocol. See the test project for key generation, encapsulation and signature examples.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PQC)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.PQC.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
