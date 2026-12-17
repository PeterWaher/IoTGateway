# Waher.Script.FullTextSearch

Index and search persisted content in Waher Script through `Waher.Persistence.FullTextSearch`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.FullTextSearch
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.FullTextSearch.Functions.GetFtsCollections).Assembly);
```

### Waher Script example

Configure a persistence provider and the full-text search module in the host. Pass the name of an existing index to list its associated collections.

```text
GetFtsCollections("Articles")
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.FullTextSearch)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
