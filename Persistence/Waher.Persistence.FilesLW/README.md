# Waher.Persistence.FilesLW

Store objects in local files with optional AES-256 encryption. The lightweight provider creates serializers dynamically from class metadata, which also drives indexing, searches and retrieval.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.FilesLW
```

## Usage

Use the `Waher.Persistence.Files` namespace with this package. Supply a writable directory, a default collection and cache settings. This overload creates an unencrypted store. To enable encryption, supply a custom key handler.

```csharp
using Waher.Persistence.Files;
using Waher.Persistence;

var provider = await FilesProvider.CreateAsync("Data", "Default",
    8192, 1000, 8192, System.Text.Encoding.UTF8, 10000);
Database.Register(provider);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FilesLW.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
