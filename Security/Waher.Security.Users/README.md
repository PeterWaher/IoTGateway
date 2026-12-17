# Waher.Security.Users

Persist users, roles and privileges through `Waher.Persistence`. Roles can allow or prohibit individual privileges or whole branches of a privilege tree. Each user can have multiple roles. The library supports hash-based credential verification.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.Users
```

## Usage

Configure a database provider and the application's credential hashing method. Look up an existing user with creation disabled, then check the privilege needed for the operation.

```csharp
using Waher.Security.Users;

var user = await Users.GetUser("operator", false);
bool allowed = user != null && user.HasPrivilege("Sensors.Read");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.Users)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
