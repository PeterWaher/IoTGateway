# Waher.Networking.SASL

Implement Simple Authentication and Security Layer (SASL) exchanges on the client or server. The package includes SCRAM-SHA-256, SCRAM-SHA-1 and other mechanisms.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.SASL
```

## Usage

Connect the transport through `ISaslClientSide` or `ISaslServerSide`. Select an `IAuthenticationMechanism` offered by both endpoints and allowed by the application's policy. `ScramSha256` implements the SCRAM-SHA-256 exchange.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.SASL)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
