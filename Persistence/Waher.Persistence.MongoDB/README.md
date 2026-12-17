# Waher.Persistence.MongoDB

Use MongoDB as the object database behind `Waher.Persistence`.

## Getting started

This package targets .NET 8 (`net8.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.MongoDB
```

## Usage

Choose a reachable MongoDB host, database and default collection. Register the provider before using the database facade. Other constructor overloads accept additional connection settings.

```csharp
using Waher.Persistence.MongoDB;

var provider = new MongoDBProvider("localhost", "Station", "Readings");
Waher.Persistence.Database.Register(provider);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.MongoDB)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.MongoDB.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
