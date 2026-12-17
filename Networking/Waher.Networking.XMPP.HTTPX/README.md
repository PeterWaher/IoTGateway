# Waher.Networking.XMPP.HTTPX

Exchange HTTP requests and responses over XMPP using HTTP over XMPP (XEP-0332).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.HTTPX
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Attach `HttpxClient` to the XMPP client and choose a maximum chunk size in bytes. Send a GET or POST to a peer offering the HTTPX service.

```csharp
using Waher.Networking.XMPP.HTTPX;

var httpx = new HttpxClient(client, 4096);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.HTTPX)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
