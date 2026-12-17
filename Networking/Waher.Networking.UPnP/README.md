# Waher.Networking.UPnP

Discover Universal Plug and Play (UPnP) devices on the local network and interact with their services.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.UPnP
```

## Usage

Subscribe to `OnDeviceFound` before calling `StartSearch`. Use the returned location to retrieve the device description with `GetDeviceAsync`, then inspect its services and actions.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.UPnP)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
