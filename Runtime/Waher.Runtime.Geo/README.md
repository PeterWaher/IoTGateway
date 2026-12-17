# Waher.Runtime.Geo

Work with geographical positions, collections of points and bounding boxes, and real-time geospatial events.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Geo
```

## Usage

Supply latitude first and longitude second. Use `GeoPositionCollection` for multiple positions and `GeoBoxCollection` for regions.

```csharp
using Waher.Runtime.Geo;

var position = new GeoPosition(-33.45, -70.67);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Geo)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Geo.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
