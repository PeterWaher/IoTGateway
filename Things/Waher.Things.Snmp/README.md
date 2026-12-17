# Waher.Things.Snmp

Work with SNMP messages and management information for devices on a local network. This package contains C# definitions generated from SNMPv1 and SNMPv2 ASN.1 modules.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Things.Snmp
```

## Usage

Choose the `Waher.Things.Snmp.Snmp1` or `Waher.Things.Snmp.Snmp2` namespace tree for your protocol version. Start with `RFC1157_SNMP` or `SNMPv2_PDU` for message types. The current project provides protocol definitions. A metering node and transport must be supplied separately.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Things/Waher.Things.Snmp)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
