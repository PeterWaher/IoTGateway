# Waher.WebService.Queue

Expose local persistent queues through a REST service on the IoT Gateway. For general script execution, use the separate `Waher.WebService.Script` package.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Queue
```

## Usage

Configure persistent queue storage and load `QueueServiceModule`. It registers `/Queues`. Authorized callers can enqueue with PUT and dequeue with POST. Access depends on the queue name and operation, for example `Admin.Queues.readings.Enqueue`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Queue)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Queue.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
