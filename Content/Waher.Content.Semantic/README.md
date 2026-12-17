# Waher.Content.Semantic

Read and write Semantic Web data, including Turtle, RDF/XML and SPARQL results. The library defines extensible literal types and semantic cube interfaces for programmatic access to triples.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Semantic
```

## Usage

Parse a Turtle document directly when working with text. The resulting document is an in-memory semantic cube, so it can be passed to code expecting `ISemanticCube`.

```csharp
using Waher.Content.Semantic;

var graph = new TurtleDocument("<urn:room> <urn:label> \"Kitchen\" .");
ISemanticCube cube = graph;
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Semantic)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Semantic.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
