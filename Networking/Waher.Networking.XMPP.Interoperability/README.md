# Waher.Networking.XMPP.Interoperability

Discover the IoT interfaces supported by another XMPP entity.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Interoperability
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Expose interface information through `InteroperabilityServer`. Use `SendGetInterfacesRequest` to query a device or `GetInterfaces` for a synchronous query with a timeout.

```csharp
using Waher.Networking.XMPP.Interoperability;

var discovery = new InteroperabilityClient(client);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Interoperability)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
