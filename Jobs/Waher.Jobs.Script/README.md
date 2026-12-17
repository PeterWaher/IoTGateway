# Waher.Jobs.Script

Run Waher Script as a job task using `Waher.Jobs`.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.Jobs.Script
```

## Usage

Add a `ScriptExecutionTaskNode` to a job and assign the lines of the script to its `Script` property. The host controls the functions available to the script.

```csharp
using Waher.Jobs.Script.NodeTypes;

var task = new ScriptExecutionTaskNode { Script = new[] { "2 + 3" } };
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Jobs/Waher.Jobs.Script)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
