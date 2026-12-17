# Waher.Script.Content

Load, fetch, encode and process content from Waher Script.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Content
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Content.Functions.Encoding.Base64Encode).Assembly);
```

### Waher Script example

Use `Base64Encode` on a byte array. The example decodes a Base64 value and encodes the bytes again.

```text
Base64Encode(Base64Decode("SGVsbG8="))
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#contentRelatedFunctionsWaherScriptContent)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Content)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
