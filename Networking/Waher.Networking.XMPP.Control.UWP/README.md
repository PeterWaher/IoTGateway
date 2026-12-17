# Waher.Networking.XMPP.Control.UWP

Read and set actuator parameters over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) IoT control extension.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Control.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Use `ControlServer` on the device. On the client side, request its control form with `GetForm` to discover the available parameters before calling `Set`.

```csharp
using Waher.Networking.XMPP.Control;

var controls = new ControlClient(client);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Control.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Control)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
