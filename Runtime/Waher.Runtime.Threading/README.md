# Waher.Runtime.Threading

Coordinate multiple readers and a single writer in asynchronous code. A section can span an `await` even when the continuation runs on a different thread.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Threading
```

## Usage

Share one lock between all readers and writers. Pair each successful entry with the corresponding exit in a `finally` block. Writers use `BeginWrite` and `EndWrite`.

```csharp
using Waher.Runtime.Threading;

var gate = new MultiReadSingleWriteObject();
await gate.BeginRead();
try
{
    // Read the shared state here.
}
finally
{
    await gate.EndRead();
}
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Threading)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Threading.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
