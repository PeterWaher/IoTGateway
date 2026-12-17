# Waher.Groups.Metering

Group metering nodes so they can be addressed together through `Waher.Groups`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Groups.Metering
```

## Usage

Include the group and metering modules in the host. Create a `MeteringGroup`, add a `MeteringNodeReference` per device and use `MeteringGroupReference` to refer to another group.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Groups/Waher.Groups.Metering)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
