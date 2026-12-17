# Waher.Networking.XMPP.Provisioning

Implement IoT provisioning over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) protocols.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Provisioning
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Configure the provisioning server address. Use `IsFriend`, `CanRead` and `CanControl` to request decisions for a peer. `ThingRegistryClient` handles interactions with the thing registry.

```csharp
using Waher.Networking.XMPP.Provisioning;

var provisioning = new ProvisioningClient(client, "provisioning.example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Provisioning)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
