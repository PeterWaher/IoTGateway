# Waher.Content.Zip

Create and export ZIP archives through the `Waher.Content` architecture. Password-protected archives can use legacy ZipCrypto or AES with AE-1 and AE-2 support, 128-, 192- or 256-bit keys and HMAC options.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Zip
```

## Initializing the type inventory

`InternetContent` in `Waher.Content` finds the ZIP codec and converter of this library through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Zip.ZipCodec).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Script.Expression).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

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
