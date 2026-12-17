# Waher.Content.Toon

Encode data in Token-Oriented Object Notation (TOON). This compact format can reduce the token count when sending structured information to AI agents.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Toon
```

## Usage

Register the encoder assembly in the type inventory, then encode a value. The second argument controls indentation.

```csharp
using Waher.Content.Toon;

Waher.Runtime.Inventory.Types.Initialize(typeof(TOON).Assembly);
string text = TOON.Encode(new[] { 12, 14, 19 }, true);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Toon)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Toon.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
