# Waher.Security

Define users, roles and privilege checks for applications and libraries. The interfaces let components check permissions without binding to a particular user database.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security
```

## Usage

Use `IHasPrivileges` where the component needs only a privilege decision. Pass the current principal as `user` and use the privilege names defined by the application.

```csharp
using Waher.Security;

bool canRead = user.HasPrivilege("Sensors.Read");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
