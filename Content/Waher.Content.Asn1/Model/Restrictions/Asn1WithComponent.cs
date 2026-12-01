using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// WITH COMPONENT (X.680, §51.8), constraining the elements of SEQUENCE OF or SET OF
	/// types.
	/// </summary>
	public class Asn1WithComponent : Asn1Restriction
	{
		private readonly Asn1Restriction restriction;

		/// <summary>
		/// WITH COMPONENT (X.680, §51.8), constraining the elements of SEQUENCE OF or
		/// SET OF types.
		/// </summary>
		/// <param name="Restriction">Constraint on elements.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1WithComponent(Asn1Restriction Restriction, Asn1Document Document)
			: base(Document)
		{
			this.restriction = Restriction;
			this.SetAsChild(this.restriction);
		}

		/// <summary>
		/// Constraint on elements.
		/// </summary>
		public Asn1Restriction Restriction => this.restriction;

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
			Output.Append("true");
			return Task.CompletedTask;
		}
	}
}
