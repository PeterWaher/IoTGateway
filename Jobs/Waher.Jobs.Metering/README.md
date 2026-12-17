# Waher.Jobs.Metering

Build jobs that read sensor data from metering nodes. A job can route readings to processors and outputs. For actuator control, use the control interface of the target metering node.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Jobs.Metering
```

## Usage

Add a `SensorDataReadoutTaskNode` to a job and attach a `MeteringNodeReference` or `GroupReference`. Select the field names, field types and timeout. Add `ProcessorReference` and `OutputReference` nodes for processing and storage.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Jobs/Waher.Jobs.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
