using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// SIZE()
	/// </summary>
	public class Asn1Size : Asn1SetRestriction
	{
		/// <summary>
		/// SIZE()
		/// </summary>
		/// <param name="Set">Set</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Size(Asn1SetOfValues Set, Asn1Document Document)
			: base(Set, Document)
		{
		}

		/// <summary>
		/// If the restriction can be checked by generated code. Restrictions that
		/// cannot be checked are ignored. The size of named bit lists represented by
		/// flags in enumerations cannot be checked.
		/// </summary>
		public override bool Checkable =>
			!(this.Parent is Asn1Type Type && Asn1Value.GetDefinition(Type) is Asn1Enumeration);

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
			if (Asn1Value.GetDefinition(Type) is Asn1BitString)
				Output.Append("Asn1.Construct.CheckBitStringSize(");    // Size of bit strings is measured in bits.
			else
				Output.Append("Asn1.Construct.CheckSize(");
			Output.Append(VariableName);
			Output.Append(", ");
			Output.Append(this.Set.GetSetName(VariableName, State));
			Output.Append(')');

			return Task.CompletedTask;
		}
	}
}
