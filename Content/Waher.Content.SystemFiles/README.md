# Waher.Content.SystemFiles

Locate files and installed applications for integrations with external tools.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.SystemFiles
```

## Usage

Choose the search roots and a filename pattern. Here the search stays within the supplied directory and stops at the first match.

```csharp
using Waher.Content.SystemFiles;

string[] matches = FileSystem.FindFiles(
    new[] { System.AppContext.BaseDirectory }, "*.config", false, true);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.SystemFiles)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
