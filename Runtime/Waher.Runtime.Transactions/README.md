# Waher.Runtime.Transactions

Coordinate transactions across asynchronous or distributed operations. The transaction model separates preparation, execution, commit and rollback to help preserve data integrity.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Transactions
```

## Usage

Implement `ITransaction` or derive from `Transaction` to define each stage. Use `CompositeTransaction` to group related operations. Decide which changes each operation must undo if a later stage fails.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Transactions)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
