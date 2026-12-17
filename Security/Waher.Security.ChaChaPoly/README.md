# Waher.Security.ChaChaPoly

Use the ChaCha20 stream cipher, Poly1305 authenticator and AEAD_CHACHA20_POLY1305 construction specified in RFC 8439.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.ChaChaPoly
```

## Usage

For a protocol requiring authenticated encryption, start with `AeadChaCha20Poly1305`. The separate `ChaCha20` and `Poly1305` classes expose the individual primitives. The tests linked below include examples of the operations.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.ChaChaPoly)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.ChaChaPoly.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
