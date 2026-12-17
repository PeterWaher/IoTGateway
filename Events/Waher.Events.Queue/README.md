# Waher.Events.Queue

Buffer logged events in a local persistent queue through `Waher.Persistence` and a queue provider.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Queue
```

## Usage

Configure persistent queue storage in the host first. Choose a queue name that the consuming process can also identify.

```csharp
using Waher.Events.Queue;
using Waher.Events;

var sink = new EventQueue("logger", "station-events");
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Queue)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
