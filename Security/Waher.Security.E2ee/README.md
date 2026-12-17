# Waher.Security.E2ee

Define end-to-end encryption endpoints and hybrid ciphers. An asymmetric key agreement supplies the shared secret used by a symmetric cipher.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.E2ee
```

## Usage

Use `E2eEndpoint` for the asymmetric endpoint and `E2eSymmetricCipher` for the data cipher. Choose implementations matching the protocol used by the peer. The package includes `RsaEndpoint` and `Aes256`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.E2ee)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
