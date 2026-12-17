# Waher.Script.Threading

Run scripts in parallel or serialize access to shared work. The package provides background execution, semaphores and timing functions.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.Threading
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Threading.Functions.Sleep).Assembly);
```

### Waher Script example

Use `Parallel` to group independent work and `Semaphore` for serialized access. `Sleep` accepts a delay in milliseconds.

```text
Sleep(100)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#threadingRelatedFunctionsWaherScriptThreading)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.Threading)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
