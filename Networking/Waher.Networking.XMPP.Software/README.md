# Waher.Networking.XMPP.Software

List, manage and download software packages and updates over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) software update protocol.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Software
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Configure the update component address and a local package folder. List the available packages before choosing which updates to follow.

```csharp
using Waher.Networking.XMPP.Software;

var updates = new SoftwareUpdateClient(client, "updates.example.org",
    System.IO.Path.GetFullPath("packages"));
var available = await updates.GetPackagesAsync();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Software)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
