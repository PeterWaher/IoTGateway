# Waher.Security.CallStack

Restrict the callers of methods and properties by inspecting the call stack. The checks help detect unintended access to information within the same process.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Security.CallStack
```

## Usage

Place an assertion at the entry point being guarded. Use `Assert.CallFromClass` for an allowlist of types or `Assert.CallFromAssembly` for assemblies. Review the call paths exercised by the host before enabling checks.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Security/Waher.Security.CallStack)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
