using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// WITH COMPONENTS (X.680, §51.8)
	/// </summary>
	public class Asn1WithComponents : Asn1Restriction
	{
		private readonly Asn1NamedConstraint[] constraints;
		private readonly bool partial;

		/// <summary>
		/// WITH COMPONENTS (X.680, §51.8)
		/// </summary>
		/// <param name="Constraints">Constraints on named components.</param>
		/// <param name="Partial">If the specification is partial (starting with ...).</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1WithComponents(Asn1NamedConstraint[] Constraints, bool Partial,
			Asn1Document Document)
			: base(Document)
		{
			this.constraints = Constraints;
			this.partial = Partial;

			this.SetAsChild(this.constraints);
		}

		/// <summary>
		/// Constraints on named components.
		/// </summary>
		public Asn1NamedConstraint[] Constraints => this.constraints;

		/// <summary>
		/// If the specification is partial (starting with ...).
		/// </summary>
		public bool Partial => this.partial;

		/// <summary>
		/// If the restriction can be checked by generated code. Presence constraints on
		/// optional components of SEQUENCE and SET types are checked. Other constraints
		/// are ignored.
		/// </summary>
		public override bool Checkable
		{
			get
			{
				if (!(GetComponents(this.Parent) is Asn1List Components))
					return false;

				foreach (Asn1NamedConstraint Constraint in this.constraints)
				{
					if (IsCheckable(Constraint, Components, out _))
						return true;
				}

				return false;
			}
		}

		private static Asn1List GetComponents(Asn1Node Node)
		{
			while (!(Node is null) && !(Node is Asn1Type))
				Node = Node.Parent;

			while (true)
			{
				if (Node is Asn1Sequence Sequence)
					return Sequence;
				else if (Node is Asn1Set Set)
					return Set;
				else if (Node is Asn1TypeDefinition TypeDef)
					Node = TypeDef.Definition;
				else if (Node is Asn1TypeReference Reference &&
					Reference.Document.TryGetNamedNode(Reference.Identifier, out Asn1Type Referenced))
				{
					Node = Referenced;
				}
				else
					return null;
			}
		}

		private static bool IsCheckable(Asn1NamedConstraint Constraint, Asn1List Components,
			out Asn1FieldDefinition Field)
		{
			Field = null;

			if (Constraint.Presence != Asn1Presence.Present &&
				Constraint.Presence != Asn1Presence.Absent)
			{
				return false;
			}

			foreach (Asn1Node Node in Components.Nodes)
			{
				if (Node is Asn1FieldDefinition FieldDef && FieldDef.Name == Constraint.Identifier)
				{
					if (!(FieldDef.Optional ?? false))
						return false;

					Field = FieldDef;
					return true;
				}
			}

			return false;
		}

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
			Asn1List Components = GetComponents(this.Parent);
			bool First = true;

			foreach (Asn1NamedConstraint Constraint in this.constraints)
			{
				if (!IsCheckable(Constraint, Components, out Asn1FieldDefinition Field))
					continue;

				if (First)
					First = false;
				else
					Output.Append(" && ");

				if (Constraint.Presence == Asn1Presence.Present)
					Output.Append("!(");

				Output.Append(VariableName);
				Output.Append('.');
				Output.Append(ToCSharp(Field.Name));
				Output.Append(" is null");

				if (Constraint.Presence == Asn1Presence.Present)
					Output.Append(')');
			}

			if (First)
				Output.Append("true");

			return Task.CompletedTask;
		}
	}
}
