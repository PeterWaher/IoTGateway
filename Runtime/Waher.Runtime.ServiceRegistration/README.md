# Waher.Runtime.ServiceRegistration

Register an application with an XMPP service registry such as the IoT Broker.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.ServiceRegistration
```

## Usage

Provide the application's XMPP client and the JID of the registry. Use `CheckRegistration` for the application's registration information.

```csharp
using Waher.Runtime.ServiceRegistration;

var registry = new ServiceRegistrationClient(client, "registry.example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.ServiceRegistration)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
