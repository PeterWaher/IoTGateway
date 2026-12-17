# Waher.Networking.LWM2M

Build Lightweight Machine-to-Machine (LwM2M) clients on top of `Waher.Networking.CoAP`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.LWM2M
```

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
