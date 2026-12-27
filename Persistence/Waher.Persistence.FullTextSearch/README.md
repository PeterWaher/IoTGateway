# Waher.Persistence.FullTextSearch

Index and search data across `Waher.Persistence` providers. Sources include class instances, objects created in scripts and files. Custom tokenizers can handle additional classes and file formats.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.FullTextSearch
```

## Initializing the type inventory

The library finds tokenizers for objects and files (`ITokenizer` and `IFileTokenizer` implementations) and the classes of indexed objects through `Waher.Runtime.Inventory`, and stores its index in the object database (`Waher.Persistence`). The version of the library is stored as a runtime setting (`Waher.Runtime.Settings`). Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Persistence.FullTextSearch.Search).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

When a database provider is registered with `Waher.Persistence`, also include its assemblies and the assemblies containing your persisted classes. For `Waher.Persistence.Files`, add `typeof(Waher.Persistence.Files.FilesProvider).Assembly` and `typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly`.

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Configure the database provider and start the full-text search module in your host. Use `FullTextSearchAttribute` to mark searchable data. Parse the query into keywords and pass them to `Search.FullTextSearch<T>` for the target index.

```csharp
using Waher.Persistence.FullTextSearch;

var keywords = Search.ParseKeywords("temperature sensor");
```

## Reindexing

The first time the module starts with a new major or minor version of the library, it reindexes all collections. Collections are not reindexed if only the release number has changed, for example from 1.3.4 to 1.3.5. Call `Search.ReindexCollections` to reindex all collections at any other time, or `Search.ReindexCollection` to reindex the collections of a specific index.

Reindexing may take some time. It is done in the background, and does not delay the start of the module. Objects can be searched for, added, updated and deleted at the same time, as indices are only locked for short periods of time. Searches may give incomplete results until the reindexation is completed. Events are logged when the reindexation of a new version starts and ends. If a reindexation is interrupted, for instance if the module is stopped, all collections are reindexed the next time the module starts.

`Search.ReindexationOngoing` shows if a reindexation is underway. The event `Search.ReindexationOngoingChanged` is raised when it starts and when it ends:

```csharp
Search.ReindexationOngoingChanged += (Sender, e) =>
{
	if (e.Ongoing)
		Console.Out.WriteLine("Searches may give incomplete results.");
	else if (e.Completed)
		Console.Out.WriteLine("Reindexation completed.");

	return Task.CompletedTask;
};
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FullTextSearch)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.FullTextSearch.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
