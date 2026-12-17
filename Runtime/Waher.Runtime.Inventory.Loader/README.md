# Waher.Runtime.Inventory.Loader

Load modules dynamically and initialize the type inventory in `Waher.Runtime.Inventory`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

## Usage

Choose a directory containing the assemblies the application should load. Initialize the loader before looking up implementations in the inventory.

```csharp
using Waher.Runtime.Inventory.Loader;

TypesLoader.Initialize(System.AppContext.BaseDirectory);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Inventory.Loader)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
