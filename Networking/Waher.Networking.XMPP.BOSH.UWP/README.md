# Waher.Networking.XMPP.BOSH.UWP

Connect an XMPP client over HTTP using Bidirectional-streams Over Synchronous HTTP (BOSH, XEP-0124) and XMPP over BOSH (XEP-0206).

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.XMPP.BOSH.UWP
```

## Usage

Register the binding assembly in the type inventory before creating the client. Set `UriEndpoint` on your `XmppCredentials` to the BOSH URL advertised by the server.

```csharp
using Waher.Networking.XMPP.BOSH;

Waher.Runtime.Inventory.Types.Initialize(typeof(HttpBinding).Assembly);
credentials.UriEndpoint = "https://example.org/http-bind";
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.BOSH.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.BOSH)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
