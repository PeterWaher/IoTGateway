# Waher.Reports

Present reports and report folders through one data source, independent of the individual report implementations.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Reports
```

## Usage

Create a `ReportsDataSource`, register root nodes with `RegisterRootNode` and expose reports as `ReportNode` instances. Use the `ExecuteReport` command to run a report.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Reports/Waher.Reports)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
