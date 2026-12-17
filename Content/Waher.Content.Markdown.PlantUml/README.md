# Waher.Content.Markdown.PlantUml

Generate [PlantUML](https://plantuml.com/) diagrams while rendering Markdown. Install Java and the PlantUML JAR on the host.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown.PlantUml
```

## Usage

Include the extension assembly in the type inventory. Use `PlantUml.SetPath` with the JAR and Java executable paths and call `PlantUml.Init` with the content root. Place the following sequence in a fenced Markdown block labeled `plantuml`.

```text
@startuml
Sensor -> Gateway: Reading
@enduml
```

## Documentation and feedback

- [PlantUML examples](https://waher.se/Markdown.md#umlWithPlantuml)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.PlantUml)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)
- [License](https://github.com/PeterWaher/IoTGateway/blob/master/LICENSE.txt)
