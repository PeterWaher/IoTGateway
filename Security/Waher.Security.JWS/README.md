# Waher.Security.JWS

Encode, decode and validate JSON Web Signatures (JWS) as specified in RFC 7515.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.JWS
```

## Usage

Initialize the type inventory with the algorithm assembly. Inspect available algorithm names, then use the implementation required by the application for `Sign` or `IsValid`.

```csharp
using Waher.Security.JWS;

Waher.Runtime.Inventory.Types.Initialize(typeof(JwsAlgorithm).Assembly);
string[] algorithms = JwsAlgorithm.GetAlgorithmNames();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.JWS)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
