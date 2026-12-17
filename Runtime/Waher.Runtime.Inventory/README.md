# Waher.Runtime.Inventory

Discover types and interface implementations at runtime and select the best implementation for a task. The inventory supports inversion of control, singleton instances and recursive construction of dependencies for classes, interfaces and abstract types.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Inventory
```

## Usage

Initialize the inventory with the assemblies to scan. Query by interface when several types may implement the same operation.

```csharp
using Waher.Runtime.Inventory;

Types.Initialize(System.Reflection.Assembly.GetExecutingAssembly());
var implementations = Types.GetTypesImplementingInterface(typeof(System.IDisposable));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Inventory)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Inventory.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
