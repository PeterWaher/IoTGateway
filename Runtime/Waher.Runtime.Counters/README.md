# Waher.Runtime.Counters

Count events across application runs using persistent, platform-independent counters.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Counters
```

## Usage

Configure the application's persistence provider before updating counters. Use a stable key for each event and flush pending changes as part of shutdown.

```csharp
using Waher.Runtime.Counters;

long total = await RuntimeCounters.IncrementCounter("readings");
await RuntimeCounters.FlushAsync();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Counters)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
