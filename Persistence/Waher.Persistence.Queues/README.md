# Waher.Persistence.Queues

Keep objects in persistent first-in, first-out (FIFO) queues backed by local files. Class metadata drives serialization, including support for dynamically compiled serializers. Queues inherit the file provider's AES-256 encryption setting.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Queues
```

## Usage

Use a `Waher.Persistence.Files` provider. Include `FileQueueCollection` in the type inventory and request a named queue after registering the provider.

```csharp
using Waher.Persistence.Queues;

Waher.Runtime.Inventory.Types.Initialize(typeof(FileQueueCollection).Assembly);
var queue = await Waher.Persistence.Database.GetQueue("readings");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Queues)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Queues.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
