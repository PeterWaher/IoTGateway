# Waher.WebService.Queue

Expose local persistent queues through a REST service on the IoT Gateway. For general script execution, use the separate `Waher.WebService.Script` package.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Queue
```

## Initializing the type inventory

The IoT Gateway finds `QueueServiceModule`, and the implementations it uses, through `Waher.Runtime.Inventory`. `Gateway.Start` initializes the inventory implicitly when the gateway starts, using `Waher.Runtime.Inventory.Loader`. It includes the assemblies loaded into the gateway, the assemblies they reference, and the assemblies in the gateway's installation folder. Make sure the assemblies of this package are in that folder, for example by referencing the package from the project hosting the gateway. Explicit initialization is not needed.

## Usage

Configure persistent queue storage and load `QueueServiceModule`. It registers `/Queues`. Authorized callers can enqueue with PUT and dequeue with POST. Access depends on the queue name and operation, for example `Admin.Queues.readings.Enqueue`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Queue)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Queue.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
