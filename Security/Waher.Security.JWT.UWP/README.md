# Waher.Security.JWT.UWP

Create and validate JSON Web Tokens (JWTs) according to RFC 7519.

## Getting started

In Visual Studio, select the Universal Windows Platform (UWP) project in the NuGet Package Manager Console. The library project targets Windows 10 with a minimum version of 10.0.16299.0.

```powershell
Install-Package Waher.Security.JWT.UWP
```

## Initializing the type inventory

The library finds signature algorithms through `Waher.Security.JWS`, and `InternetContent` in `Waher.Content` finds the JWT codec of this library, both through `Waher.Runtime.Inventory`. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Security.JWT.JwtToken).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Networking.HTTP.HttpServer).Assembly,
    typeof(Waher.Persistence.Database).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Security.JWS.JwsAlgorithm).Assembly,
    typeof(Waher.Security.LoginMonitor.LoginAuditor).Assembly,
    typeof(Waher.Security.PKCS.CertificateRequest).Assembly,
    typeof(Waher.Security.SHA3.SHA3_256).Assembly);
```

When a database provider is registered with `Waher.Persistence`, also include its assemblies and the assemblies containing your persisted classes. For `Waher.Persistence.Files`, add `typeof(Waher.Persistence.Files.FilesProvider).Assembly` and `typeof(Waher.Persistence.Serialization.ObjectSerializer).Assembly`.

**Implicit initialization:** `Waher.Runtime.Inventory.Loader` finds assemblies by enumerating the assemblies loaded into the application and reading the assembly files in the application folder, which UWP apps restrict. In a UWP app, list the assemblies explicitly, as shown above.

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
