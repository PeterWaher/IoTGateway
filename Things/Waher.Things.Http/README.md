# Waher.Things.Http

Represent external devices that report sensor data to the gateway over HTTP.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Http
```

## Usage

Configure a `LocalWebServerNode` and add an `ExternalWebNode` for each reporting device. The `SensorDataReceptorResource` receives readings that the external node can expose during readout.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Http)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
