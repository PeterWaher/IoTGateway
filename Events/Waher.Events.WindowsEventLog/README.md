# Waher.Events.WindowsEventLog

Write events from `Waher.Events` to the Windows Event Log.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.WindowsEventLog
```

## Usage

Run on Windows with permission to write to the chosen event source. Supply the source name when creating the sink.

```csharp
using Waher.Events.WindowsEventLog;
using Waher.Events;

var sink = new WindowsEventLog("Station");
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.WindowsEventLog)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
