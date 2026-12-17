# Waher.Runtime.HashStore

Keep persistent hash receipts in separate realms and verify whether a hash has been recorded. The architecture also supports distributing hashes through a ledger.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.HashStore
```

## Usage

Set up persistence and use the same realm when adding and checking a hash. The example assumes `digest` contains the hash bytes.

```csharp
using Waher.Runtime.HashStore;

await PersistedHashes.AddHash("receipts", digest);
bool recorded = await PersistedHashes.VerifyHash("receipts", digest);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.HashStore)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
