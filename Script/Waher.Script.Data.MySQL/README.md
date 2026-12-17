# Waher.Script.Data.MySQL

Access external MySQL databases from Waher Script.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Data.MySQL
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Data.MySQL.Functions.ConnectMySql).Assembly);
```

### Waher Script example

Supply the MySQL connection string in the host's `connectionString` variable. The expression stores the resulting database object in `db`.

```text
db := ConnectMySql(connectionString)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#externalMySQLDatabaseRelatedFunctionsWaherScriptDataMySQL)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Data.MySQL)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
