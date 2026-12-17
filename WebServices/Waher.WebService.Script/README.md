# Waher.WebService.Script

Execute Waher Script through an HTTP service hosted by the IoT Gateway.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Script
```

## Usage

Load `ScriptServiceModule` in the gateway. Submit the script in a POST request to `/Evaluate` from an authenticated session. The service checks `Admin.Lab.Script` and privileges for the script nodes used.

```text
2 + 3
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Script)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
