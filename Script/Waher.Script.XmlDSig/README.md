# Waher.Script.XmlDSig

Sign XML documents and verify signatures with XML Digital Signature (XMLDSIG) functions in Waher Script.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.XmlDSig
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.XmlDSig.Functions.VerifyXml).Assembly);
```

### Waher Script example

Use `SignXml` to sign a document. To verify a signed document, supply the public key and XML through the host variables `publicKey` and `signedXml`.

```text
VerifyXml(publicKey, signedXml)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.XmlDSig)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
