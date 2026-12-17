# Waher.Content.Emoji.Emoji1

Use locally stored Emoji One artwork from [Emoji One](https://emojione.com/) with the `Waher.Content.Emoji` interfaces. The provider supports PNG and SVG files.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Emoji.Emoji1
```

## Usage

Supply the path to your Emoji One archive and a writable application data directory. Choose the source format separately from the display dimensions. Keep the provider alive while rendering and dispose it afterwards.

```csharp
using Waher.Content.Emoji.Emoji1;

using var images = new Emoji1LocalFiles(Emoji1SourceFileType.Png64, 24, 24,
    System.IO.Path.GetFullPath("Emoji1.zip"), System.IO.Path.GetFullPath("data"));
bool ready = images.WaitUntilInitialized(5000);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Emoji.Emoji1)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
