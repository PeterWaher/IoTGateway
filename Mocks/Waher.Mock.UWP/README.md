# Waher.Mock.UWP

Build small networked applications using helpers for XMPP client configuration and component connections.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Mock.UWP
```

## Initializing the type inventory

The library uses `XmppClient` in `Waher.Networking.XMPP.UWP`, which finds alternative transports, such as BOSH and web sockets, through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Mock.SimpleXmppConfiguration).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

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
