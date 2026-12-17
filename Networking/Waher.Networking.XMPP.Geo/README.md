# Waher.Networking.XMPP.Geo

Publish and subscribe to geospatial objects over XMPP.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.XMPP.Geo
```

## Usage

Use an `XmppClient` from `Waher.Networking.XMPP` as `client` in the example.

Give `GeoClient` the address of your geospatial component. Use `Search` for a query or `SubscribeAsync` to follow a region over time.

```csharp
using Waher.Networking.XMPP.Geo;

var geo = new GeoClient(client, "geo.example.org");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Geo)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
