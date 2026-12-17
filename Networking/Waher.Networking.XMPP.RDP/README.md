# Waher.Networking.XMPP.RDP

Open and manage remote desktop sessions over XMPP from a client application.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.RDP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Provide an `EndpointSecurity` instance as `security`. Call `StartSessionAsync` to open a session, display the incoming screen tiles and call `StopSessionAsync` when finished.

```csharp
using Waher.Networking.XMPP.RDP;

var desktop = new RemoteDesktopClient(client, security);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.RDP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
