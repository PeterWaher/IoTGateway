# Waher.IoTGateway

Host the IoT Gateway runtime in a .NET application. The gateway provides the framework for the console application and Windows service.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.IoTGateway
```

## Initializing the type inventory

The gateway finds modules, web services, content encodings, system configurations and many other implementations through `Waher.Runtime.Inventory`. The first time `Gateway.Start` is called, it initializes the inventory implicitly, using `Waher.Runtime.Inventory.Loader`. It includes the assemblies loaded into the application, the assemblies they reference, and the assemblies in the folder containing `Waher.IoTGateway.dll`. Reference the packages of the modules the gateway should host from the host project, so that their assemblies are copied to that folder.

The host does not need to initialize the inventory itself. If it uses libraries that need the inventory before it calls `Gateway.Start`, initialize the inventory implicitly first. The gateway adds the remaining assemblies when it starts.

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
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
