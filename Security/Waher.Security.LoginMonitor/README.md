# Waher.Security.LoginMonitor

Track login activity and restrict further attempts from endpoints with repeated failures.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.LoginMonitor
```

## Usage

Configure persistence and register a `LoginAuditor` as an event sink. Supply the login intervals appropriate to the service. Use `GetEarliestLoginOpportunity` when deciding whether to accept another attempt.

```csharp
using Waher.Security.LoginMonitor;

var interval = new LoginInterval(5, System.TimeSpan.FromMinutes(1));
var auditor = new LoginAuditor("login", interval);
Waher.Events.Log.Register(auditor);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.LoginMonitor)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.LoginMonitor.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
