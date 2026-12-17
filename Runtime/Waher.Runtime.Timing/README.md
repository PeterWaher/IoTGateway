# Waher.Runtime.Timing

Schedule callbacks for specific times in a running application.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Timing
```

## Usage

Keep a `Scheduler` alive for the duration of the scheduled work. Save the time returned by `Add` so the event can be removed if necessary.

```csharp
using Waher.Runtime.Timing;

var scheduler = new Scheduler();
var when = scheduler.Add(System.DateTime.Now.AddMinutes(1),
    state => System.Console.WriteLine(state), "Sample due");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Timing)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
