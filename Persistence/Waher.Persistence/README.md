# Waher.Persistence

Store and query objects using metadata on their .NET classes. The database abstraction lets an application use the same object model with different storage providers.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence
```

## Usage

Choose a provider such as `Waher.Persistence.Files` or `Waher.Persistence.MongoDB`. Register the configured `IDatabaseProvider` once during startup before inserting or querying objects. Here `reading` is an instance of your model class.

```csharp
using Waher.Persistence;

Database.Register(provider);
await Database.Insert(reading);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
