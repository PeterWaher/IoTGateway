# Waher.Events.Pipe

Forward events between processes on the same computer through a named pipe.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Pipe
```

## Usage

Start a `PipeEventRecipient` in the reading process. Give the writing process the same pipe name when creating its sink.

```csharp
using Waher.Events.Pipe;
using Waher.Events;

var sink = new PipeEventSink("producer", "station-events");
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Pipe)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Pipe.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
