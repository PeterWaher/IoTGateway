# Waher.Networking.XMPP

Communicate over XMPP using a client-to-server connection or a component-to-server connection. Applications can extend the client through separate modules. Other extensions are available in [separate packages](https://waher.se/IoTGateway/Libraries.md#networking).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP
```

## Usage

Use `XmppClient` for a user account or `XmppComponent` for a server component. Supply your configured `XmppCredentials` as `credentials`. Attach state and message handlers before connecting, and wait for the connected state before sending messages.

```csharp
using Waher.Networking.XMPP;

var client = new XmppClient(credentials, "en",
    System.Reflection.Assembly.GetExecutingAssembly());
await client.Connect();
```

## XMPP extensions

- XEP-0004 — Data Forms
- XEP-0030 — Service Discovery
- XEP-0047 — In-band Bytestreams
- XEP-0049 — Private XML Storage
- XEP-0055 — Jabber Search
- XEP-0059 — Result Set Management
- XEP-0068 — Field Standardization for Data Forms
- XEP-0077 — In-band Registration
- XEP-0092 — Software Version
- XEP-0114 — Jabber Component Protocol
- XEP-0115 — Entity Capabilities
- XEP-0122 — Data Forms Validation
- XEP-0128 — Service Discovery Extensions
- XEP-0141 — Data Forms Layout
- XEP-0172 — User Nickname
- XEP-0184 — Message Delivery Receipts
- XEP-0191 — Blocking Command
- XEP-0199 — XMPP Ping
- XEP-0221 — Data Forms Media Element
- XEP-0231 — Bits of Binary
- XEP-0331 — Data Forms - Color Field Types
- XEP-0336 — Data Forms - Dynamic Forms
- XEP-0348 — Signing Forms
- XEP-0363 — HTTP File Upload
- XEP-0377 — Spam Reporting

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
