# Waher.Content

Encode and decode Internet content by media type. Built-in support covers text, JSON, CSV, binary data, forms, multipart bodies and common data types. Other assemblies can supply additional codecs.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content
```

## Usage

Use `JSON.Parse` for a string you already know is JSON. For a response with a media type and raw bytes, use `InternetContent.DecodeAsync` and include the codec assemblies in `Waher.Runtime.Inventory.Types.Initialize`.

```csharp
using Waher.Content;

object data = JSON.Parse("{\"sensor\":\"outside\",\"value\":18}");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
