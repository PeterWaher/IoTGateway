# Waher.Content.Markdown.GraphViz

Generate Graphviz diagrams as part of Markdown rendering. The host needs a local [Graphviz](https://graphviz.org/) installation.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.GraphViz
```

## Usage

Include the extension assembly in the type inventory. Point `GraphViz.SetInstallationFolder` at the directory containing the Graphviz executables, then call `GraphViz.Init` with the content root. Put the following graph inside a fenced Markdown block labeled `dot`.

```dot
digraph { Sensor -> Gateway -> Dashboard }
```

## Documentation and feedback

- [Graphviz examples](https://waher.se/Markdown.md#graphvizDiagrams)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.GraphViz)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
