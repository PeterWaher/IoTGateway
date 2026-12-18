# Waher.Networking.LWM2M

Build Lightweight Machine-to-Machine (LwM2M) clients on top of `Waher.Networking.CoAP`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.LWM2M
```

## Initializing the type inventory

The client communicates through `Waher.Networking.CoAP`, which finds content formats and options through `Waher.Runtime.Inventory`, and stores access control objects and settings in the object database (`Waher.Persistence`), whose providers find persisted classes the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Networking.LWM2M.Lwm2mClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.CoAP.CoapEndpoint).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.DTLS.DtlsEndpoint).Assembly);
```

When a database provider is registered with `Waher.Persistence`, also include its assemblies and the assemblies containing your persisted classes. For `Waher.Persistence.Files`, add `typeof(Waher.Persistence.Files.FilesProvider).Assembly` and `typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly`.

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Create a `CoapEndpoint` and the `Lwm2mObject` instances representing the device. Pass them to `Lwm2mClient.Create` with an endpoint name. Configure the server or perform bootstrap before registration.

```csharp
using Waher.Networking.LWM2M;

var device = await Lwm2mClient.Create("station-42", coapEndpoint, objects);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.LWM2M)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
