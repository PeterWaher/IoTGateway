# Waher.Content.Asn1

Parse Abstract Syntax Notation One (ASN.1) definitions and generate C# source from them.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Asn1
```

## Usage

Pass the source file and the directories containing its imports to `Asn1Document.FromFile`. To generate code, pass your `CSharpExportSettings` to the resulting document's `ExportCSharp` method.

```csharp
using Waher.Content.Asn1;

var schema = await Asn1Document.FromFile("Example.asn", new[] { "schemas" });
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Asn1)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Asn1.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
