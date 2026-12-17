# Waher.Content.Dsn

Read delivery status notifications (DSNs) and handle multipart mail reports as described by RFC 3462 and RFC 3464. The report codec handles multipart encoding and decoding.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Dsn
```

## Usage

Decode the `message/delivery-status` part of a report with `DeliveryStatusDecoder`. Inspect `PerMessage` once and `PerRecipients` for the outcome at each address.

```csharp
using Waher.Content.Dsn;

var decoder = new DeliveryStatusDecoder();
bool supported = decoder.Decodes("message/delivery-status", out var grade);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Dsn)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
