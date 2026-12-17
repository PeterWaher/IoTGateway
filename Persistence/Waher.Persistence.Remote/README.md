# Waher.Persistence.Remote

This package defines a proxy for forwarding `Waher.Persistence` database requests to a remote server. The design uses class metadata and dynamically compiled serializers for object storage and retrieval.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Remote
```

## Implementation status

The `RemoteDatabaseProvider` constructor accepts a host, port and encryption flag, but its body is empty. Database operations such as `Insert` and `Find` throw `NotImplementedException`. For a functioning database, use an implemented provider such as `Waher.Persistence.Files`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Remote)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
