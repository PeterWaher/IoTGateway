# Waher.Persistence.XmlLedger

Record database changes in XML ledger files and control how long files are retained. The ledger handles new, updated and deleted entries and cleared collections.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Persistence.XmlLedger
```

## Usage

Choose a file path in the program data directory and specify the retention period in days. Register the ledger with the persistence layer and enable recording of database events in the host. The example uses a relative path.

```csharp
using Waher.Persistence.XmlLedger;

var ledger = new XmlFileLedger("changes.xml", 30);
Waher.Persistence.Ledger.Register(ledger);
Waher.Persistence.Ledger.StartListeningToDatabaseEvents();
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.XmlLedger)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Persistence/Waher.Persistence.XmlLedger.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
