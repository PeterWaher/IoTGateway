# Waher.Runtime.Cache

Keep objects in a bounded in-memory cache with limits on age and idle time.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Cache
```

## Usage

Set the maximum number of entries, maximum lifetime and maximum time since last use. A lookup can miss after eviction, so check the return value.

```csharp
using Waher.Runtime.Cache;

using var cache = new Cache<string, string>(100,
    System.TimeSpan.FromHours(1), System.TimeSpan.FromMinutes(5));
cache.Add("sensor-1", "Kitchen");
bool found = cache.TryGetValue("sensor-1", out var name);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Cache)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
