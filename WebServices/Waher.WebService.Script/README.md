# Waher.WebService.Script

Execute Waher Script through an HTTP service hosted by the IoT Gateway.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Script
```

## Initializing the type inventory

The IoT Gateway finds `ScriptServiceModule`, and the implementations it uses, through `Waher.Runtime.Inventory`. `Gateway.Start` initializes the inventory implicitly when the gateway starts, using `Waher.Runtime.Inventory.Loader`. It includes the assemblies loaded into the gateway, the assemblies they reference, and the assemblies in the gateway's installation folder. Make sure the assemblies of this package are in that folder, for example by referencing the package from the project hosting the gateway. Explicit initialization is not needed.

## Usage

Load `ScriptServiceModule` in the gateway. Submit the script in a POST request to `/Evaluate` from an authenticated session. The service checks `Admin.Lab.Script` and privileges for the script nodes used.

```text
2 + 3
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Script)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
