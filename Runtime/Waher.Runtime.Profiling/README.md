# Waher.Runtime.Profiling

Profile sequences of actions across threads and benchmark operations. Export the accumulated measurements as XML or PlantUML diagrams.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Profiling
```

## Usage

Start the profiler before the operation and stop it before exporting. Use `CreateThread` for additional timelines.

```csharp
using Waher.Runtime.Profiling;

var profiler = new Profiler();
profiler.Start();
// Run the operation being measured here.
profiler.Stop();
string xml = profiler.ExportXml(TimeUnit.MilliSeconds);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Profiling)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Profiling.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
