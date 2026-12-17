# Waher.Events.Statistics

Compute statistics over events received by a `Waher.Events` sink.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Statistics
```

## Usage

Register the sink, then call `GetStatisticsSinceLast` at the end of each sampling interval.

```csharp
using Waher.Events.Statistics;
using Waher.Events;

var sink = new EventStatisticsSink("station");
Log.Register(sink);
Log.Informational("Station ready.");
var interval = sink.GetStatisticsSinceLast();
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Statistics)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
