# Waher.Runtime.Inventory.Loader

Load modules dynamically and initialize the type inventory in `Waher.Runtime.Inventory`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

## Usage

Call `TypesLoader.Initialize` once, when the application starts, before looking up implementations in the inventory. It initializes the inventory implicitly, with all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder (the folder containing `Waher.Runtime.Inventory.Loader.dll`). Calling it again adds the assemblies that are not already included.

```csharp
using Waher.Runtime.Inventory.Loader;

TypesLoader.Initialize();
```

To load the assemblies of another folder, pass its path. Another overload takes a predicate that selects the files to load. Only the top folder is searched. In .NET applications, an assembly file in the folder must be listed in the application's `deps.json` file to be loaded. Files that cannot be loaded are logged as errors through `Waher.Events`.

```csharp
TypesLoader.Initialize(System.AppContext.BaseDirectory);
```

To list the assemblies yourself instead, call `Waher.Runtime.Inventory.Types.Initialize` with the assemblies to include.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Inventory.Loader)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
