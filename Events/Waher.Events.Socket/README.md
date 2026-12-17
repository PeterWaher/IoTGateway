# Waher.Events.Socket

Send logged events to a TCP listener as XML fragments. `SocketEventRecipient` handles the receiving side.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Socket
```

## Usage

Configure the recipient and sender with matching transport settings. Replace the example host and port with your listener's address. The last argument enables TLS.

```csharp
using Waher.Events.Socket;
using Waher.Events;

var sink = new SocketEventSink("station", "logs.example.org", 8443, true);
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Socket)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Socket.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
