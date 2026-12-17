# Waher.Script.Xml

Parse XML in Waher Script and work with elements, attributes and text.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Xml
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Xml.Functions.InnerText).Assembly);
```

### Waher Script example

For an XML node supplied by the host as `node`, use `InnerText` to read its text. Related functions include `GetElement` and `GetAttribute`.

```text
InnerText(node)
```

## Documentation and feedback

- [XML syntax](https://waher.se/Script.md#xml)
- [XML functions](https://waher.se/Script.md#xmlRelatedFunctionsWaherScriptXml)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Xml)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
