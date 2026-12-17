# Waher.Events.Syslog

Forward events to an external Syslog collector over TCP, with support for TLS.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Syslog
```

## Usage

Match the collector's port and message framing. This example uses TLS with octet counting and identifies the sending application as `station`.

```csharp
using Waher.Events.Syslog;
using Waher.Events;

var sink = new SyslogEventSink("logs.example.org", 6514, true,
    "station.example.org", "station", SyslogEventSeparation.OctetCounting, "syslog");
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Syslog)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Syslog.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
