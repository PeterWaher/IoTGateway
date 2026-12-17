# Waher.Runtime.Threading.Sync

Run asynchronous work that needs synchronization on a particular thread. The library includes `ThreadExecutor` and an asynchronous mutex.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Threading.Sync
```

## Usage

Share the mutex between callers and release it only after acquiring it. The timeout in this example is in milliseconds.

```csharp
using Waher.Runtime.Threading.Sync;

using var mutex = new AsyncMutex();
if (await mutex.WaitOne(1000))
{
    try
    {
        // Work requiring exclusive access goes here.
    }
    finally
    {
        await mutex.ReleaseMutex();
    }
}
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Threading.Sync)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
