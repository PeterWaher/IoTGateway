using System;
using System.Xml;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents the input of an MCP tool
	/// </summary>
	public class Input
	{
		private readonly Argument[] arguments;

		/// <summary>
		/// Represents the input of an MCP tool
		/// </summary>
		public Input()
		{
			this.arguments = Array.Empty<Argument>();
		}

		/// <summary>
		/// Represents the input of an MCP tool
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public Input(XmlElement Xml)
		{
			ChunkedList<Argument> Arguments = new ChunkedList<Argument>();

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case "DateArgument":
						Arguments.Add(new DateArgument(E));
						break;

					case "DateTimeArgument":
						Arguments.Add(new DateTimeArgument(E));
						break;

					case "EMailArgument":
						Arguments.Add(new EMailArgument(E));
						break;

					case "EnumArgument":
						Arguments.Add(new EnumArgument(E));
						break;

					case "FileUploadArgument":
						Arguments.Add(new FileUploadArgument(E));
						break;

					case "FloatingPointArgument":
						Arguments.Add(new FloatingPointArgument(E));
						break;

					case "IntegerArgument":
						Arguments.Add(new IntegerArgument(E));
						break;

					case "MetaDataArgument":
						Arguments.Add(new MetaDataArgument(E));
						break;

					case "MultiSelectArgument":
						Arguments.Add(new MultiSelectArgument(E));
						break;

					case "PasswordArgument":
						Arguments.Add(new PasswordArgument(E));
						break;

					case "StringArgument":
						Arguments.Add(new StringArgument(E));
						break;

					case "UriArgument":
						Arguments.Add(new UriArgument(E));
						break;

					default:
						throw new Exception("Unrecognized argument type: " + E.LocalName);
				}
			}

			this.arguments = Arguments.ToArray();
		}
	}
}
