# Waher.Things.Ip

Monitor IP hosts from a metering topology, including reachability checks using ICMP ping.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Ip
```

## Usage

Use `IpHost` for a host address and `IpHostPort` when the service port matters. Request a sensor readout to collect results. ICMP monitoring requires a network and host that permit ping.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Ip)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
