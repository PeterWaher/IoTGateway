# Waher.Networking.XMPP.Contracts

Work with legal identities, smart contracts and signatures over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) protocols.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Contracts
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Create a `ContractsClient` for the contracts component. Configure identity keys and load the keys for the account before starting workflows that require signatures.

```csharp
using Waher.Networking.XMPP.Contracts;

var contracts = new ContractsClient(client, "contracts.example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Contracts)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
