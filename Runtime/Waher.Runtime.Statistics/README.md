# Waher.Runtime.Statistics

Calculate statistical aggregates from sampled values using time buckets held in memory or persisted to a database.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Statistics
```

## Usage

Configure `Buckets` with a start time, period and persistence option. Use a consistent identifier for each series. `SampleStatistic` exposes the count, mean and other aggregates.

```csharp
using Waher.Runtime.Statistics;

var result = await buckets.Sample("temperature", 21.5);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Statistics)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
