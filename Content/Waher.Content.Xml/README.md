# Waher.Content.Xml

Encode and decode XML and integrate XML media types with `Waher.Content`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Xml
```

## Usage

Use `XML.Encode` to escape text before inserting it into XML. For a complete encoded document, use the content codecs.

```csharp
using Waher.Content.Xml;

string escaped = XML.Encode("Temperature & humidity");
string element = "<label>" + escaped + "</label>";
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Xml)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
