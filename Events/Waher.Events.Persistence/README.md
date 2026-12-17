# Waher.Events.Persistence

Store logged events in a local object database through `Waher.Persistence`. Set the retention period in days when creating the sink and query historical records by time or event type.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Persistence
```

## Usage

Register the database provider before creating the log. This example selects a 30-day lifetime and reads up to 50 events from the last day.

```csharp
using Waher.Events.Persistence;
using Waher.Events;

var sink = new PersistedEventLog(30);
Log.Register(sink);
var now = System.DateTime.Now;
var recent = await sink.GetEvents(0, 50, now.AddDays(-1), now);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Persistence)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
