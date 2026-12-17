# Waher.Output

Manage data output destinations through a shared data source. The model lets jobs refer to output nodes independently of the destination implementation.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Output
```

## Usage

Add `OutputSource` to the host and include an output implementation such as `Waher.Output.Metering`. Use `OutputSource.GetNode` to look up a configured destination.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Output/Waher.Output)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
