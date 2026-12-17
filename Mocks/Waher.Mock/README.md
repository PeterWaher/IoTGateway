# Waher.Mock

Build small networked applications using helpers for XMPP client configuration and component connections.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Mock
```

## Usage

Load a saved configuration and pass the credentials to `SimpleXmppConfiguration.GetClient`. The final argument controls whether the helper connects immediately.

```csharp
using Waher.Mock;

var credentials = SimpleXmppConfiguration.Load("Xmpp.config");
var client = SimpleXmppConfiguration.GetClient(credentials, "en",
    System.Reflection.Assembly.GetExecutingAssembly(), false);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Mocks/Waher.Mock)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
