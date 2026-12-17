# Waher.Networking.XMPP.Provisioning.UWP

Implement IoT provisioning over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) protocols.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.Provisioning.UWP
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP.UWP` as `client` in the example.

Configure the provisioning server address. Use `IsFriend`, `CanRead` and `CanControl` to request decisions for a peer. `ThingRegistryClient` handles interactions with the thing registry.

```csharp
using Waher.Networking.XMPP.Provisioning;

var provisioning = new ProvisioningClient(client, "provisioning.example.org");
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Provisioning.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Provisioning)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
