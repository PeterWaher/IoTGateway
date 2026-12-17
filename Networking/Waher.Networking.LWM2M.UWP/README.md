# Waher.Networking.LWM2M.UWP

Build Lightweight Machine-to-Machine (LwM2M) clients on top of `Waher.Networking.CoAP.UWP`.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.LWM2M.UWP
```

## Usage

Create a `CoapEndpoint` and the `Lwm2mObject` instances representing the device. Pass them to `Lwm2mClient.Create` with an endpoint name. Configure the server or perform bootstrap before registration.

```csharp
using Waher.Networking.LWM2M;

var device = await Lwm2mClient.Create("station-42", coapEndpoint, objects);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.LWM2M.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.LWM2M)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
