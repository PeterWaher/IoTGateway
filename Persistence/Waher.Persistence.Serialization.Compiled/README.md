# Waher.Persistence.Serialization.Compiled

Serialize objects to binary data using dynamically generated serializers with runtime compilation support. The format is compatible with `Waher.Persistence.Serialization` and uses metadata from the class definitions.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Serialization.Compiled
```

## Usage

Use the shared `Waher.Persistence.Serialization` namespace. The example writes a string using the binary format. Read the values in the same order with `BinaryDeserializer`.

```csharp
using Waher.Persistence.Serialization;

var writer = new BinarySerializer("Readings", System.Text.Encoding.UTF8);
writer.Write("kitchen");
byte[] bytes = writer.GetSerialization();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Serialization.Compiled)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
