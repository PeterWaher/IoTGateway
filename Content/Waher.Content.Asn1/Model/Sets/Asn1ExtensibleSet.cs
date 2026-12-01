using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Sets
{
	/// <summary>
	/// Extensible set of values: Root, ... [, Additional]
	/// </summary>
	public class Asn1ExtensibleSet : Asn1SetOfValues
	{
		private readonly Asn1SetOfValues root;
		private readonly Asn1SetOfValues additional;

		/// <summary>
		/// Extensible set of values: Root, ... [, Additional]
		/// </summary>
		/// <param name="Root">Root set of values.</param>
		/// <param name="Additional">Optional additional set of values.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ExtensibleSet(Asn1SetOfValues Root, Asn1SetOfValues Additional,
			Asn1Document Document)
			: base(Document)
		{
			this.root = Root;
			this.additional = Additional;

			this.SetAsChild(this.root);
			this.SetAsChild(this.additional);
		}

		/// <summary>
		/// Root set of values.
		/// </summary>
		public Asn1SetOfValues Root => this.root;

		/// <summary>
		/// Optional additional set of values.
		/// </summary>
		public Asn1SetOfValues Additional => this.additional;

		/// <summary>
		/// Exports the set definition to C#.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		public override Task ExportSetDefinitionCSharp(StringBuilder Output,
			CSharpExportState State, int Indent)
		{
			// Values outside of the root and additional sets may be defined in later
			// versions of the specification, and must be accepted.

			Output.Append("new Asn1.Construct.AllValues()");
			return Task.CompletedTask;
		}
	}
}
