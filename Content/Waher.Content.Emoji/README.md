# Waher.Content.Emoji

Look up emoji by short name and supply images through a common interface. Applications can choose their own image source.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Emoji
```

## Usage

Use `EmojiUtilities` to resolve a name before rendering it. Implement `IEmojiSource` to supply images, or use the local file provider from `Waher.Content.Emoji.Emoji1`.

```csharp
using Waher.Content.Emoji;

bool found = EmojiUtilities.TryGetEmoji(":smile:", out var emoji);
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Emoji)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
