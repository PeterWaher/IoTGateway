# Waher.Processors.Metering

Process sensor readings in transit between a metering job and its output. The package includes decision trees, field conditions and unit conversion.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Processors.Metering
```

## Usage

Create a field-processing decision tree and add a `UnitConversion` statement to convert readings. Point the metering task's processor reference at the tree. Implement `ISensorDataProcessor` to supply custom processing.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Processors/Waher.Processors.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
