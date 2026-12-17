# Waher.Security.SPF

Evaluate Sender Policy Framework (SPF) records as defined in RFC 7208.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.SPF
```

## Usage

Use `SpfResolver.CheckHost` with the sending IP address, domain, envelope sender, greeting domain and receiving host domain. The result pairs an `SpfResult` with an explanation. The resolver needs access to DNS.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.SPF)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.SPF.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
