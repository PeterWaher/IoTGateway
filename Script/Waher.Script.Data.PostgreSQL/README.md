# Waher.Script.Data.PostgreSQL

Access external PostgreSQL databases from Waher Script.

## Getting started

This package targets .NET 8 (`net8.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Data.PostgreSQL
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Data.PostgreSQL.Functions.ConnectPostgreSql).Assembly);
```

### Waher Script example

Supply the PostgreSQL connection string in the host's `connectionString` variable. The expression stores the resulting database object in `db`.

```text
db := ConnectPostgreSql(connectionString)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#externalPostgreSQLDatabaseRelatedFunctionsWaherScriptDataPostgreSQL)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Data.PostgreSQL)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
