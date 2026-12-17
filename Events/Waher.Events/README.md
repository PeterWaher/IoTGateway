# Waher.Events

Route application events through the static `Log` class. Register any number of sinks to send the same event to different destinations. Changing the sinks lets you change logging behavior independently of the code that records events.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events
```

## Usage

Register a sink at application startup. This example writes to the debug output. Call `Log.Unregister(sink)` when the application no longer needs the sink.

```csharp
using Waher.Events;

var sink = new DebugEventSink();
Log.Register(sink);
Log.Informational("Gateway started.");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
