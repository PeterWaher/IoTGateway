# Waher.Runtime.ServiceRegistration

Register an application with an XMPP service registry such as the IoT Broker.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.ServiceRegistration
```

## Initializing the type inventory

The client stores its registration in the object database (`Waher.Persistence`), whose providers find persisted classes through `Waher.Runtime.Inventory`, and uses `XmppClient`, which finds alternative transports the same way. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Runtime.ServiceRegistration.ServiceRegistrationClient).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Script.Expression).Assembly);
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

Provide the application's XMPP client and the JID of the registry. Use `CheckRegistration` for the application's registration information.

```csharp
using Waher.Runtime.ServiceRegistration;

var registry = new ServiceRegistrationClient(client, "registry.example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.ServiceRegistration)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
