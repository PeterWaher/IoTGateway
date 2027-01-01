# Waher.Networking.XMPP.Software

List, manage and download software packages and updates over XMPP using the [Neuro-Foundation](https://neuro-foundation.io/) software update protocol.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Software
```

## Initializing the type inventory

The library uses `XmppClient` in `Waher.Networking.XMPP`, which finds alternative transports through `Waher.Runtime.Inventory`, and downloads packages with `InternetContent`, which finds URI scheme handlers the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.XMPP.Software.SoftwareUpdateClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Configure the update component address and a local package folder. List the available packages before choosing which updates to follow.

```csharp
using Waher.Networking.XMPP.Software;

var updates = new SoftwareUpdateClient(client, "updates.example.org",
    System.IO.Path.GetFullPath("packages"));
var available = await updates.GetPackagesAsync();
```

## Validating packages

The library does not know how packages are signed. Validate the signature in the `OnSoftwareValidation` event, and throw an exception if it is not valid. All packages are accepted, if there is no event handler. `PublicKey` in the example is the public key of the one who publishes the package, and `Edwards448` is in `Waher.Security.EllipticCurves`.

```csharp
updates.OnSoftwareValidation += (_, e) =>
{
    using var file = System.IO.File.OpenRead(e.LocalFileName);

    if (!new Edwards448().Verify(file, PublicKey, e.Package.Signature))
        throw new System.Exception("Invalid signature.");

    return System.Threading.Tasks.Task.CompletedTask;
};
```

`e.LocalFileName` is a temporary file, with the same name as the package. It replaces an earlier version in the package folder when it has been validated, and is deleted if it is not valid. This is also the case for packages downloaded using `DownloadPackageAsync`, which throws an exception if the package is not valid.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Software)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
