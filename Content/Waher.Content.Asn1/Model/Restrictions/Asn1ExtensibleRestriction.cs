using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// Extensible restriction: (Root, ... [, Additional])
	/// </summary>
	public class Asn1ExtensibleRestriction : Asn1Restriction
	{
		private readonly Asn1Restriction root;
		private readonly Asn1Restriction additional;

		/// <summary>
		/// Extensible restriction: (Root, ... [, Additional])
		/// </summary>
		/// <param name="Root">Root restriction.</param>
		/// <param name="Additional">Optional additional restriction.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ExtensibleRestriction(Asn1Restriction Root, Asn1Restriction Additional,
			Asn1Document Document)
			: base(Document)
		{
			this.root = Root;
			this.additional = Additional;

			this.SetAsChild(this.root);
			this.SetAsChild(this.additional);
		}

		/// <summary>
		/// Root restriction.
		/// </summary>
		public Asn1Restriction Root => this.root;

		/// <summary>
		/// Optional additional restriction.
		/// </summary>
		public Asn1Restriction Additional => this.additional;

		/// <summary>
		/// If the restriction can be checked by generated code.
		/// </summary>
		public override bool Checkable => false;

		/// <summary>
		/// Gets checks to perform.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="VariableName">Variable being checked.</param>
		/// <param name="Type">Data type.</param>
		public override Task RenderChecks(StringBuilder Output,
			CSharpExportState State, string VariableName, Asn1Type Type)
		{
			// Values not conforming to the root and additional restrictions may be
			// permitted in later versions of the specification, and must be accepted.

			Output.Append("true");
			return Task.CompletedTask;
		}
	}
}
