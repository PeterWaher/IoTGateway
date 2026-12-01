using System.Collections.Generic;
using System.Text;
using Waher.Content.Asn1.Model;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// C# export state
	/// </summary>
	public class CSharpExportState
	{
		/// <summary>
		/// C# export settings.
		/// </summary>
		public CSharpExportSettings Settings;

		internal int ExportingValuesIndent = 0;
		internal bool ExportingValues = false;

		private readonly Dictionary<string, Asn1Node> variables = new Dictionary<string, Asn1Node>();

		/// <summary>
		/// C# export state
		/// </summary>
		/// <param name="Settings">Export settings.</param>
		public CSharpExportState(CSharpExportSettings Settings)
		{
			this.Settings = Settings;
		}

		/// <summary>
		/// Registers a variable that is exported. Variables defined by nodes that are
		/// referenced from multiple places are only exported once.
		/// </summary>
		/// <param name="Name">Name of variable.</param>
		/// <param name="Node">Node defining the variable.</param>
		/// <returns>If the variable has not been exported before.</returns>
		internal bool RegisterVariable(string Name, Asn1Node Node)
		{
			if (this.variables.TryGetValue(Name, out Asn1Node Prev) && Prev == Node)
				return false;

			this.variables[Name] = Node;
			return true;
		}

		/// <summary>
		/// Close pending actions
		/// </summary>
		/// <param name="Output">C# Output</param>
		public void ClosePending(StringBuilder Output)
		{
			this.ClosePendingValues(Output);
		}

		/// <summary>
		/// Close pending value actions
		/// </summary>
		/// <param name="Output">C# Output</param>
		public void ClosePendingValues(StringBuilder Output)
		{
			if (this.ExportingValues)
			{
				this.ExportingValues = false;

				JSON.Indent(Output, this.ExportingValuesIndent - 1);
				Output.AppendLine("}");
				Output.AppendLine();
			}
		}
	}
}
