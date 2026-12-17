# Waher.Persistence.FullTextSearch

Index and search data across `Waher.Persistence` providers. Sources include class instances, objects created in scripts and files. Custom tokenizers can handle additional classes and file formats.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.FullTextSearch
```

## Usage

Configure the database provider and start the full-text search module in your host. Use `FullTextSearchAttribute` to mark searchable data. Parse the query into keywords and pass them to `Search.FullTextSearch<T>` for the target index.

```csharp
using Waher.Persistence.FullTextSearch;

var keywords = Search.ParseKeywords("temperature sensor");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FullTextSearch)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FullTextSearch.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
