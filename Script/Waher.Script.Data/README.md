# Waher.Script.Data

Connect Waher Script to external Microsoft SQL Server, OLE DB and ODBC data sources.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Data
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Data.Functions.ConnectMsSql).Assembly);
```

### Waher Script example

Supply a connection string through a host variable named `connectionString`. Use the connector matching your provider. OLE DB and ODBC require the appropriate provider or driver on the host.

```text
db := ConnectMsSql(connectionString)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#externalDatabaseRelatedFunctionsWaherScriptData)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Data)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
