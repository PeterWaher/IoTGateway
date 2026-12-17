# Waher.Groups

Organize nodes from multiple data sources into logical groups. Group membership is represented by references to the original nodes.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Groups
```

## Usage

Expose a `GroupSource` in the host, create a `Group` and add a `NodeReference` for each member. Keep the source and node identifiers together when referring to nodes in different sources.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Groups/Waher.Groups)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
