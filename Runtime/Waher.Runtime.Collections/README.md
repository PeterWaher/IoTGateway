# Waher.Runtime.Collections

Work with specialized collections designed for performance. `ChunkedList<T>` implements `IList<T>` and stores its elements in chunks.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Collections
```

## Usage

Use normal list operations for individual items. For larger workloads, see the [ChunkedList design and benchmarks](https://lab.tagroot.io/Community/Post/ChunkedList).

```csharp
using Waher.Runtime.Collections;

var readings = new ChunkedList<double> { 18.5, 19.0 };
readings.Add(19.5);
double first = readings[0];
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Collections)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Collections.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
