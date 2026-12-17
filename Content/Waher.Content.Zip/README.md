# Waher.Content.Zip

Create and export ZIP archives through the `Waher.Content` architecture. Password-protected archives can use legacy ZipCrypto or AES with AE-1 and AE-2 support, 128-, 192- or 256-bit keys and HMAC options.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Zip
```

## Usage

Create a single-entry archive entirely in memory. The filename becomes the entry name inside the ZIP file.

```csharp
using Waher.Content.Zip;

byte[] contents = System.Text.Encoding.UTF8.GetBytes("Sensor online");
byte[] archive = await Zip.CreateZipFile("status.txt", contents);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Zip)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Zip.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
