# Waher.Networking.Cluster

Coordinate applications over a UDP multicast channel using AES-256 encrypted datagrams and a shared secret. Cluster members can exchange unacknowledged, acknowledged or assured messages, execute request/response commands, serialize objects and lock shared resources.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.Cluster
```

## Usage

Configure each `ClusterEndpoint` with the same multicast address, port and shared secret. Register the assemblies containing your messages with the type inventory. Choose `SendMessageAcknowledgedAsync` when the sender needs acknowledgments.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Cluster)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.Cluster.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
