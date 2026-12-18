# Waher.Things.Matter

Integrate Matter devices as sensors and actuators in the IoT Gateway. The controller supports on-network commissioning with PASE, attestation, operational credentials, CASE sessions, DNS-SD discovery, onboarding payloads and Interaction Model reads, writes, invocations and subscriptions.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Matter
```

## Initializing the type inventory

The metering topology in `Waher.Things.Metering` finds the node types of this library through `Waher.Runtime.Inventory`, and the library finds Matter cluster handlers (`IClusterHandler` implementations) the same way. Nodes are stored in the object database (`Waher.Persistence`), whose providers also find persisted classes through the inventory. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well. Because the library uses many such libraries, implicit initialization is often simpler.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Things.Matter.MatterModule).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Images.ImageCodec).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.DNS.DnsResolver).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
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
    typeof(Waher.Things.Metering.MeteringTopology).Assembly);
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

## Commissioning

Start with a device already on the IP network and a gateway with the metering module. The commissioning steps, supported clusters and current limitations are described below.

Metering nodes
-----------------

| Node                    | Base class                 | Description |
|-------------------------|----------------------------|-------------|
| `MatterControllerNode`  | `ProvisionedMeteringNode`  | A Matter controller with its own fabric. The fabric is created automatically. Private keys are stored as encrypted properties. The node is sniffable. |
| `MatterDeviceNode`      | `IpHost`                   | A commissioned Matter device (operational node). Reports device information, power source and diagnostics, and optionally the values of all its endpoints. |
| `MatterEndpointNode`    | `ProvisionedMeteringNode`  | An endpoint on a device (sensor and/or actuator). Created automatically when a device is commissioned or scanned. |

Typical use:

1. Add a *Matter Controller* node to the topology.
2. Execute the *Commission device...* command, and enter the pairing code (QR code payload `MT:...` or manual
   pairing code) of the device. Devices already in another ecosystem (Apple Home, Google Home, Amazon Alexa,
   SmartThings, etc.) can be shared with the gateway, using the *share* or *pairing mode* feature of that ecosystem.
3. A *Matter Device* node is created, with one *Matter Endpoint* node for each application endpoint on the device.
   Endpoints can be read (sensor data), controlled (control parameters) and receive commands. Changes are
   subscribed to, and reported as momentary values.

Other commands include *Find commissionable devices*, *Scan fabric...*, *Scan endpoints*, *Read all attributes*,
*Read events*, *Share with another ecosystem...* (opens a commissioning window), *Identify...*, cluster-specific
commands (for instance *Toggle*, *Lock*, *Open*), and *Remove device from fabric*.

Clusters
-----------

Clusters are mapped to fields, control parameters and commands by *cluster handlers*, implementing `IClusterHandler`.
Built-in handlers exist for On/Off, Level Control, Color Control, Temperature, Humidity, Pressure, Flow, Illuminance,
Occupancy, Boolean State, Concentration Measurement, Air Quality, Power Source, Electrical Power and Energy
Measurement, Thermostat, Fan Control, Window Covering, Door Lock, Switch (incl. events), Mode Select and Mode Base
derived clusters, Valve, Basic Information, Bridged Device Basic Information and diagnostics clusters. Other clusters
are handled by a generic handler, using metadata of the Matter data model (generated from the Matter SDK), presenting
scalar attributes as fields, writable attributes as control parameters, and commands without mandatory arguments as
commands. Handlers can be added or overridden by implementing `IClusterHandler` in another module.

Protocol stack
-----------------

| Namespace           | Contents |
|---------------------|----------|
| `Tlv`               | Matter TLV encoding and decoding. |
| `Crypto`            | P-256, ECDSA, ECDH, SPAKE2+, AES-CCM, HKDF, PBKDF2. |
| `Messaging`         | Message layer, sessions, exchanges, Message Reliability Protocol (MRP), UDP transport (IPv6 and IPv4). |
| `SecureChannel`     | PASE and CASE session establishment, including CASE session resumption. |
| `Certificates`      | Matter operational certificates (TLV and X.509), certificate authority functions. |
| `Attestation`       | Device attestation, certification declarations, and trusted PAA certificates (production and development). |
| `Fabric`            | Fabric management (root CA, NOC issuance, IPK, compressed fabric ID). |
| `Commissioning`     | On-network commissioning flow. |
| `InteractionModel`  | Read, write, invoke, subscribe, timed interactions, chunking, events. |
| `Discovery`         | mDNS / DNS-SD discovery of commissionable and operational nodes. |
| `Onboarding`        | QR code and manual pairing code payloads. |
| `Controller`        | High-level controller (`MatterController`) and node (`MatterNode`) API. |
| `DataModel`         | Cluster, attribute, command, event, data type and device type metadata. |

Limitations
--------------

* Commissioning is performed on the IP network. Devices must already be connected to the network (for instance by
  sharing them from another ecosystem, or because they use Ethernet). Commissioning over Bluetooth LE, and
  provisioning of Wi-Fi or Thread network credentials, are not supported.
* Group communication, OTA software updates and check-in registration of Long Idle Time (LIT) intermittently
  connected devices are not supported.

Unit tests
-------------

The unit tests in **Waher.Things.Matter.Test** run against Matter test devices based on the open-source
[matter.js](https://github.com/project-chip/matter.js) reference implementation, using the public test credentials
of the Matter SDK. Node.js (v20 or later) must be installed. The matter.js packages are installed using `npm` the
first time the tests are run. Tests requiring test devices are reported as inconclusive if Node.js is not available.
Optionally, the environment variable `MATTER_TEST_PAIRING_CODE` can be set to the pairing code of a physical device,
to run additional tests against it.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Matter)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Matter.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
