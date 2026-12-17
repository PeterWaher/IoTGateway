# Waher.WebService.Tesseract

Provide a web interface to the Tesseract OCR engine running on the same machine as the IoT Gateway.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Tesseract
```

## Usage

Install Tesseract and the required language data on the gateway host. Configure the installation paths through `TesseractApi` and load the module. The API resource accepts POST requests at `/Tesseract/Api`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Tesseract)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Tesseract.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
