# Waher.Persistence.RemoteLW

This package defines a lightweight proxy for forwarding `Waher.Persistence` database requests to a remote server. The design uses serializers generated dynamically from class metadata.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.RemoteLW
```

## Implementation status

`RemoteDatabaseProvider` accepts a host, port and encryption flag, but its constructor does not open a connection. Database operations such as `Insert` and `Find` throw `NotImplementedException`. For local file storage, use `Waher.Persistence.FilesLW`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.RemoteLW)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
