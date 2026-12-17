# Waher.Events.Console

Send application events from `Waher.Events` to the console.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Console
```

## Usage

Register the console sink once at startup. Subsequent calls to `Log` reach the console alongside any other registered destinations.

```csharp
using Waher.Events.Console;
using Waher.Events;

var sink = new ConsoleEventSink();
Log.Register(sink);
Log.Informational("Console logging enabled.");
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Console)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
