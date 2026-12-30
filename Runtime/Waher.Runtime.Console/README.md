# Waher.Runtime.Console

Queue and serialize console input and output from multiple threads. This helps avoid deadlocks when console access is locked.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Console
```

## Usage

Send standard output through `ConsoleOut` and errors through `ConsoleError`. Use `ConsoleIn` for input. The asynchronous methods let callers wait for the queued operation.

```csharp
using Waher.Runtime.Console;

await ConsoleOut.WriteLineAsync("Ready");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Console)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Console.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
