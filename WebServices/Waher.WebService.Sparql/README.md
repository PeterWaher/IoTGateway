# Waher.WebService.Sparql

Run SPARQL queries on the gateway and federate queries across network resources.

## Getting started

This package targets .NET Standard 2.1 (`netstandard2.1`). Run the following command in your project directory.

```shell
dotnet add package Waher.WebService.Sparql
```

## Usage

Load `SparqlServiceModule` to register `/sparql` and `/rdf-graph-store`. Send a query to the SPARQL endpoint with the configured authentication. The example requests up to ten triples from the default graph.

```sparql
SELECT ?s ?p ?o WHERE { ?s ?p ?o } LIMIT 10
```

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/WebServices/Waher.WebService.Sparql)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
