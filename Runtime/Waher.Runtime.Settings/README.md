# Waher.Runtime.Settings

Persist settings for the runtime, for a specific host or for an individual user.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Settings
```

## Usage

Configure a database provider first. Use `RuntimeSettings` for application-wide values, `HostSettings` for per-host values and `UserSettings` for user preferences.

```csharp
using Waher.Runtime.Settings;

await RuntimeSettings.SetAsync("Station.Name", "Kitchen");
string name = await RuntimeSettings.GetAsync("Station.Name", "Unknown");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Settings)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Settings.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
