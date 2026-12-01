using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Information object used as a value, for instance as the setting of an object
	/// field, when the information object is defined inline, or by instantiating a
	/// parameterized information object.
	/// </summary>
	public class Asn1ClassInstanceValue : Asn1Value
	{
		private readonly Asn1ClassInstance instance;

		/// <summary>
		/// Information object used as a value, for instance as the setting of an object
		/// field, when the information object is defined inline, or by instantiating a
		/// parameterized information object.
		/// </summary>
		/// <param name="Instance">Information object.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassInstanceValue(Asn1ClassInstance Instance, Asn1Document Document)
			: base(Document)
		{
			this.instance = Instance;
		}

		/// <summary>
		/// Information object.
		/// </summary>
		public Asn1ClassInstance Instance => this.instance;

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType => this.instance.Class?.CSharpType ?? "object";

		/// <inheritdoc/>
		public override string ToString() => this.instance.ToString();

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override async Task ExportCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
				await this.ExportValueCSharp(Output, State, Indent, null);
			else if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
				await this.instance.ExportCSharp(Output, State, Indent, Pass);
		}

		/// <summary>
		/// Exports the value to C#, as a value of a given type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value.</param>
		public override Task ExportValueCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, Asn1Type Type)
		{
			// Information objects are exported as classes.

			Output.Append("new ");
			Output.Append(ToCSharp(State, this.instance, this.instance.Name));
			Output.Append("()");

			return Task.CompletedTask;
		}
	}
}
