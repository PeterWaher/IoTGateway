# Waher.Runtime.Inventory

Discover types and interface implementations at runtime and select the best implementation for a task. The inventory supports inversion of control, singleton instances and recursive construction of dependencies for classes, interfaces and abstract types.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Inventory
```

## Initializing the type inventory

Initialize the inventory once, when the application starts, before looking up types. Until then, lookups such as `GetTypesImplementingInterface`, `GetType` and `FindBest` throw an exception saying that the inventory engine is not initialized properly. Only types in assemblies that are part of the inventory are found. `Types.IsInitialized` tells whether the inventory has been initialized.

**Explicit initialization:** list the assemblies to include. The inventory always includes this library and the core library. Calling `Types.Initialize` again adds the assemblies that are not already included.

```csharp
Waher.Runtime.Inventory.Types.Initialize(System.Reflection.Assembly.GetExecutingAssembly());
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

## Usage

Query by interface when several types may implement the same operation.

```csharp
using Waher.Runtime.Inventory;

var implementations = Types.GetTypesImplementingInterface(typeof(System.IDisposable));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Inventory)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Inventory.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
