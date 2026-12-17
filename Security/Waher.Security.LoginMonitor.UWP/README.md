# Waher.Security.LoginMonitor.UWP

Track login activity and restrict further attempts from endpoints with repeated failures.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Security.LoginMonitor.UWP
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

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.LoginMonitor.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.LoginMonitor)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.LoginMonitor.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
