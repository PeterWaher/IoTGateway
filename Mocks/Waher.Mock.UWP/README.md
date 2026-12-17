# Waher.Mock.UWP

Build small networked applications using helpers for XMPP client configuration and component connections.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Mock.UWP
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

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Mocks/Waher.Mock.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Mocks/Waher.Mock)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
