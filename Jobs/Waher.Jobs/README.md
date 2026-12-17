# Waher.Jobs

Publish a data source for defining and executing jobs. The job model separates scheduling, individual tasks and execution status.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Jobs
```

## Usage

Expose `JobSource` in your host, create a `Job` and add task nodes from a package such as `Waher.Jobs.Script`. Use `ExecuteJob` for an initial run before setting up a schedule.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Jobs/Waher.Jobs)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
