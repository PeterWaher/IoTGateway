# Waher.Output.Metering

Store sensor readings from metering jobs in the application's internal database.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Output.Metering
```

## Usage

Configure a `Waher.Persistence` database provider. Create an `InternalDatabaseOutput` node and point the readout task's output reference at it. Implement `ISensorDataOutput` to add another destination.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Output/Waher.Output.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
