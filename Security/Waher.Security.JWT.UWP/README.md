# Waher.Security.JWT.UWP

Create and validate JSON Web Tokens (JWTs) according to RFC 7519.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Security.JWT.UWP
```

## Usage

For an HMAC-SHA-256 token, configure a factory with the application's shared secret bytes and default issuer. Parse the encoded token and validate it with that factory. Apply the issuer, audience and authorization requirements of the application.

```csharp
using Waher.Security.JWT;

using var factory = JwtFactory.CreateHmacSha256(secret, issuer);
var token = new JwtToken(encodedToken);
bool valid = factory.IsValid(token);
```

## Documentation and feedback

- [UWP project](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWT.UWP)
- [Shared source code](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWT)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWT.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
