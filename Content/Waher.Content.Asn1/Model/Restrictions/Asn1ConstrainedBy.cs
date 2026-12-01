using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Values;

namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// CONSTRAINED BY
	/// </summary>
	public class Asn1ConstrainedBy : Asn1ValueRestriction
	{
		private readonly string comment;
		private readonly string identifier;

		/// <summary>
		/// CONSTRAINED BY
		/// </summary>
		/// <param name="Comment">Comment for user-defined constrain.</param>
		/// <param name="Identifier">Optional identifier.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ConstrainedBy(string Comment, string Identifier, Asn1Document Document) 
			: base(new Asn1StringValue(Comment, Document), Document)
		{
			this.comment = Comment;
			this.identifier = Identifier;
		}

		/// <summary>
		/// Comment for user-defined constrain.
		/// </summary>
		public string Comment => this.comment;

		/// <summary>
		/// Optional identifier.
		/// </summary>
		public string Identifier => this.identifier;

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
			Output.Append("/* ");
			Output.Append(this.comment);

			if (!string.IsNullOrEmpty(this.identifier))
			{
				if (this.comment.TrimEnd() == this.comment)
					Output.Append(' ');

				Output.Append(this.identifier);
			}

			Output.Append(" */");

			return Task.CompletedTask;
		}
	}
}
