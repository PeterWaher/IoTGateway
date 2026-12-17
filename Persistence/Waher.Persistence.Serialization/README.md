# Waher.Persistence.Serialization

Serialize objects to binary data using class metadata. This package creates serializers dynamically and shares a binary format with `Waher.Persistence.Serialization.Compiled`. The compiled variant adds runtime code compilation.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.Serialization
```

## Usage

Use `BinarySerializer` and `BinaryDeserializer` when working with the binary format directly. Write and read values in the same order using the same encoding.

```csharp
using Waher.Persistence.Serialization;

var writer = new BinarySerializer("Readings", System.Text.Encoding.UTF8);
writer.Write("kitchen");
byte[] bytes = writer.GetSerialization();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.Serialization)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
