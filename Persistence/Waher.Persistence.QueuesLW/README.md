# Waher.Persistence.QueuesLW

Keep objects in persistent first-in, first-out (FIFO) queues backed by files. The lightweight implementation creates serializers dynamically from class metadata.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.QueuesLW
```

## Usage

Register a `Waher.Persistence.FilesLW` provider first. Include the queue assembly in the type inventory before opening a named queue.

```csharp
using Waher.Persistence.Queues;

Waher.Runtime.Inventory.Types.Initialize(typeof(FileQueueCollection).Assembly);
var queue = await Waher.Persistence.Database.GetQueue("readings");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.QueuesLW)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.QueuesLW.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
