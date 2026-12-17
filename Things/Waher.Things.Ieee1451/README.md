# Waher.Things.Ieee1451

Represent transducers and process messages in the IEEE 1451 family of standards. The package includes MQTT topic nodes for network-capable application processors, transducer interface modules and channels.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Ieee1451
```

## Usage

For an MQTT integration, begin with the NCAP, TIM and channel topic nodes. For a raw message, pass the received bytes as `data` to the parser and check the result before processing it.

```csharp
using Waher.Things.Ieee1451;

var message = Ieee1451Parser.TryParseMessage(data);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Ieee1451)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
