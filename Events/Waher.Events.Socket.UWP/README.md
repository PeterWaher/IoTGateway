# Waher.Events.Socket.UWP

Send logged events to a TCP listener as XML fragments. `SocketEventRecipient` handles the receiving side.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Events.Socket.UWP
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

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Socket.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Socket)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Socket.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
