# Waher.Runtime.Temporary

Work with temporary files and streams. `TemporaryStream` keeps small content in memory and switches to a `TemporaryFile` when it exceeds the size threshold. Disposing a temporary file handles cleanup.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Temporary
```

## Usage

Write to the stream normally. Rewind it before handing it to a reader and dispose it when finished.

```csharp
using Waher.Runtime.Temporary;

using var stream = new TemporaryStream();
byte[] bytes = System.Text.Encoding.UTF8.GetBytes("sample");
await stream.WriteAsync(bytes, 0, bytes.Length);
stream.Position = 0;
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Temporary)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
