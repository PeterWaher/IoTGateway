# Waher.WebService.Tesseract

Provide a web interface to the Tesseract OCR engine running on the same machine as the IoT Gateway.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Tesseract
```

## Initializing the type inventory

The IoT Gateway finds `TesseractApi`, a configurable module, and the implementations it uses, through `Waher.Runtime.Inventory`. `Gateway.Start` initializes the inventory implicitly when the gateway starts, using `Waher.Runtime.Inventory.Loader`. It includes the assemblies loaded into the gateway, the assemblies they reference, and the assemblies in the gateway's installation folder. Make sure the assemblies of this package are in that folder, for example by referencing the package from the project hosting the gateway. Explicit initialization is not needed.

## Usage

Install Tesseract and the required language data on the gateway host. Configure the installation paths through `TesseractApi` and load the module. The API resource accepts POST requests at `/Tesseract/Api`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Tesseract)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Tesseract.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
