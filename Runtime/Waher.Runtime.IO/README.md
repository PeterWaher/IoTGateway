# Waher.Runtime.IO

Simplify file, stream, string and certificate handling with I/O utilities and extension methods.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.IO
```

## Usage

Use `Files` for asynchronous file operations. This example reads an existing configuration file into a string.

```csharp
using Waher.Runtime.IO;

string text = await Files.ReadAllTextAsync("settings.json");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.IO)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
