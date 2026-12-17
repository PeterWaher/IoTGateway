# Waher.Persistence.Files

Store objects in local files with optional AES-256 encryption. Class metadata controls storage, indexing, searches and retrieval. The provider supports dynamically generated, compiled serializers.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Files
```

## Usage

Choose a writable database directory, a default collection and cache settings. This example enables encryption. Register the provider once and keep it open for the lifetime of the database.

```csharp
using Waher.Persistence.Files;
using Waher.Persistence;

var provider = await FilesProvider.CreateAsync("Data", "Default",
    8192, 1000, 8192, System.Text.Encoding.UTF8, 10000, true);
Database.Register(provider);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Files)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Files.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
