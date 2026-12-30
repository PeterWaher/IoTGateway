# Waher.Runtime.Queue

Pass work between tasks using an asynchronous FIFO queue with multiple producers and consumers. `AsyncProcessor` provides a worker-based alternative for processing tasks.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Queue
```

## Usage

Use `Queue` to enqueue a reference type and `Wait` to asynchronously take the next item. A waiting consumer can receive `null` when the queue is disposed.

```csharp
using Waher.Runtime.Queue;

using var queue = new AsyncQueue<string>();
queue.Queue("sample");
string item = await queue.Wait();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Queue)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Queue.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
