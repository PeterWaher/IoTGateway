# Waher.Runtime.Language

Localize applications using languages, namespaces and translatable strings.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Language
```

## Usage

Configure persistence and import the application's language data. Retrieve the language by code, then use the namespaces associated with that language.

```csharp
using Waher.Runtime.Language;

await Translator.ImportAsync("Application.en.lng");
var english = await Translator.GetLanguageAsync("en");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Language)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Language.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
