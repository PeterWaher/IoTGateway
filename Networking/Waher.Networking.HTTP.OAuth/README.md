# Waher.Networking.HTTP.OAuth

Add OAuth 2.0 and 2.1 support to `Waher.Networking.HTTP`. The implementation covers authorization server and protected resource metadata, token refresh, dynamic client registration and device authorization.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Networking.HTTP.OAuth
```

## Usage

Configure an `OAuth2Environment` for the host and register the resources required for the chosen flow. For device authorization, review `OAuthDeviceAuthorizationResource` together with the token endpoint.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.HTTP.OAuth)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
