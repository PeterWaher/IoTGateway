# Waher.Events.WebHook

Deliver logged events to a webhook using HTTP POST requests.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.WebHook
```

## Usage

Choose a callback URL that accepts the event data. Replace the example URL with your receiver before registering the sink.

```csharp
using Waher.Events.WebHook;
using Waher.Events;

var sink = new WebHookEventSink("station", "https://example.org/events");
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.WebHook)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
