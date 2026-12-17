# Waher.Events.Files

Write logged events to files or text writers in text or XML form.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Events.Files
```

## Usage

For an application that owns a `TextWriter`, pass it to `TextWriterEventSink`. For file-based logging, choose `TextFileEventSink` or `XmlFileEventSink` and configure the output path.

```csharp
using Waher.Events.Files;
using Waher.Events;

var buffer = new System.IO.StringWriter();
var sink = new TextWriterEventSink("capture", buffer);
Log.Register(sink);
```

When the sink is no longer needed, call `Log.Unregister(sink)`.

## Documentation and feedback

- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Events/Waher.Events.Files)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
