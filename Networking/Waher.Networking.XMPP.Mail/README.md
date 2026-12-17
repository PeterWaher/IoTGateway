# Waher.Networking.XMPP.Mail

Access the mail extension of an XMPP server such as the [IoT Broker](https://waher.se/Broker.md).

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Mail
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Attach `MailClient` to the account's XMPP connection. Use `GetAsync` to retrieve a stored message and `AppendContent` when constructing message content.

```csharp
using Waher.Networking.XMPP.Mail;

var mail = new MailClient(client);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Mail)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
