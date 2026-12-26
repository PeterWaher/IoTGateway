using System;
using System.Collections.Generic;
using System.Xml;
using Waher.Mcp.Models.Model.Arguments;
using Waher.Networking.HTTP.JsonRpc.Methods;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Represents the input of an MCP tool or prompt.
	/// </summary>
	public class Input
	{
		private readonly Argument[] arguments;

		/// <summary>
		/// Represents the input of an MCP tool or prompt.
		/// </summary>
		public Input()
		{
			this.arguments = Array.Empty<Argument>();
		}

		/// <summary>
		/// Represents the input of an MCP tool or prompt.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public Input(XmlElement Xml)
		{
			ChunkedList<Argument> Arguments = new ChunkedList<Argument>();
			HashSet<string> Names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			int Position = McpVariables.NrSpecialArguments;

			foreach (XmlNode N in Xml.ChildNodes)
			{
				if (!(N is XmlElement E))
					continue;

				Argument Argument = CreateArgument(E, Position++);

				if (!Names.Add(Argument.Name))
					throw new Exception("Argument defined more than once: " + Argument.Name);

				Arguments.Add(Argument);
			}

			this.arguments = Arguments.ToArray();
		}

		private static Argument CreateArgument(XmlElement Xml, int Position)
		{
			return Xml.LocalName switch
			{
				nameof(DateArgument) => new DateArgument(Xml, Position),
				nameof(DateTimeArgument) => new DateTimeArgument(Xml, Position),
				nameof(EMailArgument) => new EMailArgument(Xml, Position),
				nameof(EnumArgument) => new EnumArgument(Xml, Position),
				nameof(FileUploadArgument) => new FileUploadArgument(Xml, Position),
				nameof(FloatingPointArgument) => new FloatingPointArgument(Xml, Position),
				nameof(IntegerArgument) => new IntegerArgument(Xml, Position),
				nameof(BooleanArgument) => new BooleanArgument(Xml, Position),
				nameof(MultiSelectArgument) => new MultiSelectArgument(Xml, Position),
				nameof(PasswordArgument) => new PasswordArgument(Xml, Position),
				nameof(StringArgument) => new StringArgument(Xml, Position),
				nameof(UriArgument) => new UriArgument(Xml, Position),
				_ => throw new Exception("Unrecognized argument type: " + Xml.LocalName)
			};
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
		/// Gets the parameters of a method having this input. The special arguments come 
		/// first.
		/// </summary>
		/// <returns>Array of parameters.</returns>
		internal IProtectedParameterInfo[] GetParameters()
		{
			int c = this.arguments.Length;
			IProtectedParameterInfo[] Parameters = new IProtectedParameterInfo[c +
				McpVariables.NrSpecialArguments];

			McpVariables.SetSpecialArguments(Parameters);
			Array.Copy(this.arguments, 0, Parameters, McpVariables.NrSpecialArguments, c);

			return Parameters;
		}

		/// <summary>
		/// Sets the arguments of the input.
		/// </summary>
		/// <param name="Variables">Variables</param>
		/// <param name="Parameters">Values of the parameters of the method, including the 
		/// special arguments that come first.</param>
		public void SetArguments(McpVariables Variables, object?[] Parameters)
		{
			int i, c = this.arguments.Length;

			if (Parameters.Length != c + McpVariables.NrSpecialArguments)
				throw new ArgumentException("Unexpected number of parameters.", nameof(Parameters));

			for (i = 0; i < c; i++)
			{
				this.arguments[i].SetArgument(Variables,
					Parameters[i + McpVariables.NrSpecialArguments]);
			}
		}
	}
}
