# Waher.Things.Ieee1451

Represent transducers and process messages in the IEEE 1451 family of standards. The package includes MQTT topic nodes for network-capable application processors, transducer interface modules and channels.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Ieee1451
```

## Initializing the type inventory

The metering topology in `Waher.Things.Metering` finds the node types of this library through `Waher.Runtime.Inventory`, and the library finds IEEE 1451 field types (`IFieldType` implementations) the same way. Nodes are stored in the object database (`Waher.Persistence`), whose providers also find persisted classes through the inventory. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Things.Ieee1451.Ieee1451Parser).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.DNS.DnsResolver).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Networking.XMPP.PEP.PepClient).Assembly,
    typeof(Waher.Networking.XMPP.Provisioning.ProvisioningClient).Assembly,
    typeof(Waher.Networking.XMPP.Sensor.SensorClient).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Runtime.Language.Translator).Assembly,
    typeof(Waher.Runtime.Settings.RuntimeSettings).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.JWS.JwsAlgorithm).Assembly,
    typeof(Waher.Security.JWT.JwtToken).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly,
    typeof(Waher.Security.Users.Users).Assembly,
    typeof(Waher.Things.ThingReference).Assembly,
    typeof(Waher.Things.Ip.IpHost).Assembly,
    typeof(Waher.Things.Metering.MeteringTopology).Assembly,
    typeof(Waher.Things.Mqtt.MqttBrokerNode).Assembly,
    typeof(Waher.Things.Virtual.VirtualNode).Assembly);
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

For an MQTT integration, begin with the NCAP, TIM and channel topic nodes. For a raw message, pass the received bytes as `data` to the parser and check the result before processing it.

```csharp
using Waher.Things.Ieee1451;

var message = Ieee1451Parser.TryParseMessage(data);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Ieee1451)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
