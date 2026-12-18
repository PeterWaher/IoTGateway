# Waher.Content.Markdown

Parse Markdown in C# and render HTML, plain text or portable Markdown. Compare two documents to create a Markdown description of the edits between them. Applications can supply custom renderers. Additional packages provide formats such as WPF XAML. The same document model works in client applications and server-side content management systems.

## Getting started

This package targets .NET Standard 2.0 (`netstandard2.0`). Run the following command in your project directory.

```shell
dotnet add package Waher.Content.Markdown
```

## Initializing the type inventory

The library finds renderers for code blocks, multimedia and XML content through `Waher.Runtime.Inventory`. Extension libraries, such as `Waher.Content.Markdown.GraphViz` or `Waher.Content.Markdown.Layout2D`, add features when their assemblies are part of the inventory. Initialize the inventory once, when the application starts, before using the library. Until then, these lookups throw an exception saying that the inventory engine is not initialized properly. Implementations in assemblies that are not part of the inventory are not found.

**Explicit initialization:** list the assemblies to include. The following example includes this library and the libraries it uses that contain implementations. Add your own assemblies that contain implementations as well.

```csharp
Waher.Runtime.Inventory.Types.Initialize(
    typeof(Waher.Content.Markdown.MarkdownDocument).Assembly,
    typeof(Waher.Content.InternetContent).Assembly,
    typeof(Waher.Content.Html.HtmlDocument).Assembly,
    typeof(Waher.Content.Xml.XML).Assembly,
    typeof(Waher.Script.Expression).Assembly,
    typeof(Waher.Script.Graphs.Graph).Assembly);
```

**Implicit initialization:** add the `Waher.Runtime.Inventory.Loader` package, and let it include all assemblies loaded into the application, the assemblies they reference, and the assemblies in the application folder.

```shell
dotnet add package Waher.Runtime.Inventory.Loader
```

```csharp
Waher.Runtime.Inventory.Loader.TypesLoader.Initialize();
```

Code running in the IoT Gateway does not need to initialize the inventory: `Gateway.Start` initializes it implicitly with the assemblies in the gateway's installation folder.

## Usage

Parse once and reuse the document for different outputs.

```csharp
using Waher.Content.Markdown;

var document = await MarkdownDocument.CreateAsync("# Status\n\nAll sensors online.");
string html = await document.GenerateHTML();
string text = await document.GeneratePlainText();
```

### WPF and emoji

To produce XAML, reference [Waher.Content.Markdown.Wpf](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Wpf) and call `await document.GenerateXAML()` with its extension namespace imported. For emoji, see [Waher.Content.Emoji](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Emoji) and the [Emoji One provider](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Emoji.Emoji1).

The [WPF client](https://github.com/PeterWaher/IoTGateway/tree/master/Clients/Waher.Client.WPF) can display a chat with the [mock temperature sensor](https://github.com/PeterWaher/IoTGateway/tree/master/Mocks/Waher.Mock.Temperature) using the [IoT chat extension](https://github.com/PeterWaher/IoTGateway/tree/master/Networking/Waher.Networking.XMPP.Chat).

## Documentation and feedback

- [Markdown syntax](https://waher.se/Markdown.md)
- [Project source](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown)
- [Tests and examples](https://github.com/PeterWaher/IoTGateway/tree/master/Content/Waher.Content.Markdown.Test)
- [Report an issue](https://github.com/PeterWaher/IoTGateway/issues)

## License

You should carefully read the following terms and conditions before using this software. Your use of this software indicates
your acceptance of this license agreement and warranty. If you do not agree with the terms of this license, or if the terms of this
license contradict with your local laws, you must remove any files from the **IoT Gateway** from your storage devices and cease to use it.
The terms of this license are subjects of changes in future versions of the **IoT Gateway**.

You may not use, copy, emulate, clone, rent, lease, sell, modify, decompile, disassemble, otherwise reverse engineer, or transfer the
licensed program, or any subset of the licensed program, except as provided for in this agreement.  Any such unauthorised use shall
result in immediate and automatic termination of this license and may result in criminal and/or civil prosecution.

The [source code](https://github.com/PeterWaher/IoTGateway) and libraries provided in this repository is provided open for the following uses:

* For **Personal evaluation**. Personal evaluation means evaluating the code, its libraries and underlying technologies, including learning
	about underlying technologies.

* For **Academic use**. If you want to use the following code for academic use, all you need to do is to inform the author of who you are, what
	academic institution you work for (or study for), and in what projects you intend to use the code. All I ask in return is for an
	acknowledgement and visible attribution to this repository, including a link, and that you do not redistribute the source code, or parts thereof
	in the solutions you develop. Any solutions developed for academic use, that become commercial, require a commercial license.

* For **Security analysis**. If you perform any security analysis on the code, to see what security aspects the code might have, all that is
	asked of you, is that you inform the author of any findings at least forty-five days before publication of the findings, so that any vulnerabilities
	might be addressed. Such contributions are much appreciated and will be acknowledged.
	Check the [Security Policy](https://github.com/PeterWaher/IoTGateway/blob/master/SECURITY.md) for information on how to report vulnerabilities.

Commercial use of the code, in part or in full, in compiled binary form, or its source code, requires
a **Commercial License**. Contact the author for details.

**Note**: Distribution of code in source or compiled form, for purposes other than mentioned
above, is not considered personal use and requires a commercial license, even if distribution
is made under an apparently free license. It facilitates the development of competing
software, without the investment in actually performing the corresponding coding. It also
can make the use of the original libraries obsolete, as free code apparently doing the same,
based on the original libraries, would be available under an apparently free license. (Thus,
making distribution free does not mitigate this effect.) Developers using the libraries to
enhance their own projects (brands, offerings or businesses, even if the software itself is
free), should therefore consider sponsoring the development of such software. It is the
express intent of the developer of these libraries to create libraries that facilitate the
development of great software for IoT. Also, the commercial license includes options to
request customizations of the libraries.

All rights to the source code are reserved and exclusively owned by [Waher Data AB](http://waher.se/).
Any contributions made to the **IoT Gateway** repository become the intellectual property of [Waher Data AB](http://waher.se/).
If you're interested in using the source code, as a whole, or in part, you need a license agreement
with the author. You can contact him through [Waher Data AB](https://waher.se/).

This software is provided by the copyright holder and contributors "as is" and any express or implied warranties, including, but not limited to,
the implied warranties of merchantability and fitness for a particular purpose are disclaimed. In no event shall the copyright owner or contributors
be liable for any direct, indirect, incidental, special, exemplary, or consequential damages (including, but not limited to, procurement of substitute
goods or services; loss of use, data, or profits; or business interruption) however caused and on any theory of liability, whether in contract, strict
liability, or tort (including negligence or otherwise) arising in any way out of the use of this software, even if advised of the possibility of such
damage.

The **IoT Gateway** is &copy; [Waher Data AB](http://waher.se/) 2016-2026. All rights reserved.

[![](https://raw.githubusercontent.com/PeterWaher/IoTGateway/master/Waher.IoTGateway.Resources/Root/Images/logo-WaherDataAB-300x58.png)](http://waher.se/)
