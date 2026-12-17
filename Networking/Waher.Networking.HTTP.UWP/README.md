# Waher.Networking.HTTP.UWP

Host dynamic content and services over HTTP or HTTPS. The server supports HTTP/1.1, HTTP/2, WebSockets and authentication with application-defined users and privileges.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Networking.HTTP.UWP
```

## Usage

Choose an available port and keep the server alive while handling requests. This example registers a GET handler at `/status`. Use a certificate and an HTTPS port when configuring HTTPS.

```csharp
using Waher.Networking.HTTP;

var server = new HttpServer(8080);
server.Register("/status", (request, response) => response.Return("OK"));
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
