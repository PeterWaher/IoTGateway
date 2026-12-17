# Waher.Script.System

Launch an operating system process from Waher Script using `ShellExecute`.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Script.System
```

## Using the extension

In a standalone host, include the extension assembly in the type inventory before parsing the first script. If the host already loads the module, use the script example directly.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.System.Functions.ShellExecute).Assembly);
```

### Waher Script example

Use this extension only with scripts trusted to run programs on the host. Provide the executable, arguments and working folder as host variables. The optional fourth argument is the timeout in milliseconds.

```text
ShellExecute(fileName, arguments, workFolder, 5000)
```

## Documentation and feedback

- [Script reference](https://waher.se/Script.md#systemRelatedFunctionsWaherScriptSystem)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Script/Waher.Script.System)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
