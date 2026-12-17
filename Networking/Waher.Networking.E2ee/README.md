# Waher.Networking.E2ee

Add end-to-end encrypted communication to a binary transport using `Waher.Networking` and `Waher.Security.E2ee`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.E2ee
```

## Usage

Wrap an `IBinaryTransportLayer` in `E2eeLayer`. Configure the initiator and responder with compatible security strength and signature settings. Use `NegotiateKeys` during connection setup before exchanging application data.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.E2ee)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
