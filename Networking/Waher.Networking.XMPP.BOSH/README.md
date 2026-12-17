# Waher.Networking.XMPP.BOSH

Connect an XMPP client over HTTP using Bidirectional-streams Over Synchronous HTTP (BOSH, XEP-0124) and XMPP over BOSH (XEP-0206).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.BOSH
```

## Usage

Register the binding assembly in the type inventory before creating the client. Set `UriEndpoint` on your `XmppCredentials` to the BOSH URL advertised by the server.

```csharp
using Waher.Networking.XMPP.BOSH;

Waher.Runtime.Inventory.Types.Initialize(typeof(HttpBinding).Assembly);
credentials.UriEndpoint = "https://example.org/http-bind";
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.BOSH)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
