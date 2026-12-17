# Waher.Script.Cryptography

Use cryptographic functions in Waher Script, including random byte generation and elliptic curve operations.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Cryptography
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Cryptography.Functions.RandomBytes).Assembly);
```

### Waher Script example

The argument to `RandomBytes` specifies the number of bytes to generate.

```text
RandomBytes(32)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#cryptographyRelatedFunctionsWaherScriptCryptography)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Cryptography)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
