# Waher.Things.Semantic

Represent Semantic Web devices and expose existing metering data through semantic interfaces, including SPARQL queries.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Semantic
```

## Initializing the type inventory

The IoT Gateway finds `SemanticModule`, and the implementations it uses, through `Waher.Runtime.Inventory`. `Gateway.Start` initializes the inventory implicitly when the gateway starts, using `Waher.Runtime.Inventory.Loader`. It includes the assemblies loaded into the gateway, the assemblies they reference, and the assemblies in the gateway's installation folder. Make sure the assemblies of this package are in that folder, for example by referencing the package from the project hosting the gateway. Explicit initialization is not needed.

## Usage

Include `SemanticModule` in the host. Use `IDynamicGraph` for graphs generated on demand. The data source and machine graphs expose topology information to the query layer.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Semantic)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
