# Waher.Security.JWT

Create and validate JSON Web Tokens (JWTs) according to RFC 7519. The library includes definitions for OpenID claims.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.JWT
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

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWT)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWT.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
