# Waher.Script.Persistence

Query, create, update and delete objects in a `Waher.Persistence` database from Waher Script. SQL queries operate on the object database. SPARQL queries support Semantic Web graphs, linked data and graph databases.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Persistence
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Persistence.Functions.FindObjects).Assembly);
```

### Waher Script example

Register the database provider in the host before accessing data. Use an existing collection and field name in place of `Readings` and `Temperature`.

```text
SELECT Temperature FROM Readings
```

## Documentation and feedback

- [Object database queries](https://waher.se/Script.md#accessToObjectDatabase)
- [Persistence functions](https://waher.se/Script.md#persistenceRelatedFunctionsWaherScriptPersistence)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Persistence)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
