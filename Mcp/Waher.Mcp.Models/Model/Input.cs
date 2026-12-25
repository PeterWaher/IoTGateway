using System;
using System.Xml;
using Waher.Mcp.Models.Model.Arguments;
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
			int Position = McpVariables.NrSpecialArguments;

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				switch (E.LocalName)
				{
					case nameof(DateArgument):
						Arguments.Add(new DateArgument(E, Position));
						break;

					case nameof(DateTimeArgument):
						Arguments.Add(new DateTimeArgument(E, Position));
						break;

					case nameof(EMailArgument):
						Arguments.Add(new EMailArgument(E, Position));
						break;

					case nameof(EnumArgument):
						Arguments.Add(new EnumArgument(E, Position));
						break;

					case nameof(FileUploadArgument):
						Arguments.Add(new FileUploadArgument(E, Position));
						break;

					case nameof(FloatingPointArgument):
						Arguments.Add(new FloatingPointArgument(E, Position));
						break;

					case nameof(IntegerArgument):
						Arguments.Add(new IntegerArgument(E, Position));
						break;

					case nameof(BooleanArgument):
						Arguments.Add(new BooleanArgument(E, Position));
						break;

					case nameof(MultiSelectArgument):
						Arguments.Add(new MultiSelectArgument(E, Position));
						break;

					case nameof(PasswordArgument):
						Arguments.Add(new PasswordArgument(E, Position));
						break;

					case nameof(StringArgument):
						Arguments.Add(new StringArgument(E, Position));
						break;

					case nameof(UriArgument):
						Arguments.Add(new UriArgument(E, Position));
						break;

					default:
						throw new Exception("Unrecognized argument type: " + E.LocalName);
				}

				Position++;
			}

			this.arguments = Arguments.ToArray();
		}

		/// <summary>
		/// Number of arguments.
		/// </summary>
		public int Count => this.arguments.Length;

		/// <summary>
		/// Array of arguments.
		/// </summary>
		public Argument[] Arguments => this.arguments;

		/// <summary>
		/// Sets the arguments of the input.
		/// </summary>
		/// <param name="Variables">Variables</param>
		/// <param name="Parameters">Parameters. The special arguments, processed by <see cref="McpVariables"/>, come first.</param>
		public void SetArguments(McpVariables Variables, object?[] Parameters)
		{
			int c = Parameters.Length - McpVariables.NrSpecialArguments;
			int i;

			if (c > this.arguments.Length)
				throw new ArgumentException("Too many parameters.", nameof(Parameters));

			for (i = 0; i < c; i++)
				this.arguments[i].SetArgument(Variables, Parameters[i + McpVariables.NrSpecialArguments]);
		}
	}
}
