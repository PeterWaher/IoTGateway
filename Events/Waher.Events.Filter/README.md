# Waher.Events.Filter

Filter logged events before forwarding them to another sink. Use a separate filter for each destination that needs a different subset of events.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Filter
```

## Usage

Wrap the destination and register the filter. Registering the destination separately would also deliver unfiltered events to it.

```csharp
using Waher.Events.Filter;
using Waher.Events;

var destination = new DebugEventSink();
var filter = new EventFilter("warnings", destination, EventType.Warning);
Log.Register(filter);
```

When the sink is no longer needed, call `Log.Unregister(filter)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Filter)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
