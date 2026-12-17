# Waher.Runtime.Text

Compare text, documents or sequences of symbols and map strings to a common set of tokens.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Runtime.Text
```

## Usage

Compare characters with `AnalyzeStrings` and whole lines with `AnalyzeRows`. Both methods return edit scripts. For consistent token mappings, use `HarmonizedTextMap`.

```csharp
using Waher.Runtime.Text;

var edits = Difference.AnalyzeStrings("colour", "color");
var rows = Difference.AnalyzeRows("a\nb", "a\nc");
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Text)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Runtime/Waher.Runtime.Text.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
