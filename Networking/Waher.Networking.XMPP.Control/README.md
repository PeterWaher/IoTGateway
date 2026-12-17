# Waher.Networking.XMPP.Control

Read and set actuator parameters over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) IoT control extension.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Control
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Use `ControlServer` on the device. On the client side, request its control form with `GetForm` to discover the available parameters before calling `Set`.

```csharp
using Waher.Networking.XMPP.Control;

var controls = new ControlClient(client);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Control)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
