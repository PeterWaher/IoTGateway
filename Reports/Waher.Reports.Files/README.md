# Waher.Reports.Files

Publish file-based reports from application data folders. XML defines the report structure and Waher Script supplies the processing logic.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Reports.Files
```

## Usage

Use `ReportFilesFolder` to represent the directory in the report hierarchy. Each `ReportFileNode` exposes an execution command for its report. Check the report definition against the XML schema in the project.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Reports/Waher.Reports.Files)
- [XML schema](https://github.com/PeterWaher/IoTGateway/blob/master/Reports/Waher.Reports.Files/Schema/ReportFile.xsd)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
