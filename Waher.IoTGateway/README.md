# Waher.IoTGateway

Host the IoT Gateway runtime in a .NET application. The gateway provides the framework for the console application and Windows service.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.IoTGateway
```

## Hosting the gateway

Configure the host's data folder, modules and database provider before startup. Check the result of `Gateway.Start` and call `Gateway.Stop` during shutdown.

Two projects show how to host the framework.

* The [Waher.IoTGateway.Console](https://github.com/PeterWaher/IoTGateway/tree/master/Waher.IoTGateway.Console) embodies the **IoT Gateway** as a Console Application.
* The [Waher.IoTGateway.Svc](https://github.com/PeterWaher/IoTGateway/tree/master/Waher.IoTGateway.Svc) embodies the **IoT Gateway** as a Windows Service.

The **IoT Gateway** is &copy; [Waher Data AB](http://waher.se/) 2016-2026. All rights reserved.

[![](https://raw.githubusercontent.com/PeterWaher/IoTGateway/master/Waher.IoTGateway.Resources/Root/Images/logo-WaherDataAB-300x58.png)](http://waher.se/)

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Waher.IoTGateway)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
