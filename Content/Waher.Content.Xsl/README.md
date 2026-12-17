# Waher.Content.Xsl

Validate XML against embedded schemas and transform documents using embedded XSLT stylesheets.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Xsl
```

## Usage

Set the schema and stylesheet build action to `Embedded Resource`. Pass their manifest names and the assembly containing them to `XSL.LoadSchema` and `XSL.LoadTransform`. Use `XmlValidator` to check documents against the schema.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Xsl)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
