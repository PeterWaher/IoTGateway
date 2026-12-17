# Waher.Networking.HTTP.Brotli

Add Brotli response compression to a `Waher.Networking.HTTP` server. Static and dynamic compression can be configured separately.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.Brotli
```

## Usage

Include the Brotli assembly in the server's type inventory. Supply an application data directory to `BrotliContentEncoding.Init`. A client can request the encoding with `Accept-Encoding: br`.

```csharp
using Waher.Networking.HTTP.Brotli;

Waher.Runtime.Inventory.Types.Initialize(typeof(BrotliContentEncoding).Assembly);
BrotliContentEncoding.Init(System.IO.Path.GetFullPath("data"));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.Brotli)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
