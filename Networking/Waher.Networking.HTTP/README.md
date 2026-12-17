# Waher.Networking.HTTP

Host dynamic content and services over HTTP or HTTPS. The server supports HTTP/1.1, HTTP/2, WebSockets and authentication with application-defined users and privileges.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP
```

## Usage

Choose an available port and keep the server alive while handling requests. This example registers a GET handler at `/status`. Use a certificate and an HTTPS port when configuring HTTPS.

```csharp
using Waher.Networking.HTTP;

var server = new HttpServer(8080);
server.Register("/status", (request, response) => response.Return("OK"));
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
