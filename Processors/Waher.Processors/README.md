# Waher.Processors

Manage data processing nodes in a dedicated data source. A job can reference processors separately from the input devices and output destinations.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Processors
```

## Usage

Expose `ProcessorSource` in the host and add a processor implementation such as one from `Waher.Processors.Metering`. Reference the processor from the job that produces the data.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Processors/Waher.Processors)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
