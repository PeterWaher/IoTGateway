using System.Formats.Asn1;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Represents an ASN.1 Object ID
	/// </summary>
	public class Asn1Oid : Asn1Value
	{
		private readonly Asn1Node[] values;

		/// <summary>
		/// Represents an ASN.1 Object ID
		/// </summary>
		/// <param name="Values">OID values.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Oid(Asn1Node[] Values, Asn1Document Document) 
			: base(Document)
		{
			this.values = Values;
			this.SetAsChild(this.values);
		}

		/// <summary>
		/// OID values.
		/// </summary>
		public Asn1Node[] Values => this.values;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.ObjectIdentifier)
		};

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
			{
				int? Root = null;
				int i, c = this.values.Length;

				Output.Append("new Asn1.ObjectId(");

				for (i = 0; i < c; i++)
				{
					Asn1Node Node = this.values[i];

					if (i > 0)
						Output.Append(", ");

					if (i < 2 &&
						Node is Asn1ValueReference Ref &&
						!(Ref is Asn1NamedValue) &&
						!(Ref is Asn1RestrictedValueReference) &&
						!this.Document.TryGetNamedNode(Ref.Identifier, out Asn1Node _) &&
						TryGetWellKnownArc(i, Ref.Identifier, Root, out int Arc))
					{
						// Names of well-known arcs (X.660, Annex A)

						Output.Append(Arc.ToString());
						Output.Append(" /* ");
						Output.Append(ToCSharp(Ref.Identifier));
						Output.Append(" */");

						if (i == 0)
							Root = Arc;
					}
					else
					{
						await Node.ExportCSharp(Output, State, Indent, Pass);

						if (i == 0)
						{
							if (Node is Asn1IntegerValue Integer && Integer.Value <= 2)
								Root = (int)Integer.Value;
							else if (Node is Asn1NamedValue Named &&
								Named.Value is Asn1IntegerValue Integer2 &&
								Integer2.Value <= 2)
							{
								Root = (int)Integer2.Value;
							}
						}
					}
				}

				Output.Append(')');
			}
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
			// A SEQUENCE or SET value with one component, { identifier value }, has the
			// same syntax as an OBJECT IDENTIFIER value with two components.

			if (this.values.Length == 2 &&
				this.values[0] is Asn1ValueReference Ref &&
				!(Ref is Asn1NamedValue) &&
				!(Ref is Asn1RestrictedValueReference) &&
				this.values[1] is Asn1Value Value &&
				Asn1SequenceValue.TryGetList(Type, out _))
			{
				return Asn1SequenceValue.ExportValueCSharp(Output, State, Indent, Type,
					new string[] { Ref.Identifier }, new Asn1Value[] { Value });
			}
			else
				return base.ExportValueCSharp(Output, State, Indent, Type);
		}

		/// <summary>
		/// Tries to evaluate the arcs of the object identifier, resolving references
		/// to other object identifier values, and names of well-known arcs.
		/// </summary>
		/// <param name="Arcs">Arcs are added to this list.</param>
		/// <param name="Depth">Recursion depth.</param>
		/// <returns>If the arcs could be evaluated.</returns>
		internal bool TryGetArcs(ChunkedList<BigInteger> Arcs, int Depth)
		{
			if (Depth > 16)
				return false;

			int? Root = null;
			int i, c = this.values.Length;

			for (i = 0; i < c; i++)
			{
				Asn1Node Node = this.values[i];

				if (Node is Asn1IntegerValue Integer)
					Arcs.Add(Integer.Value);
				else if (Node is Asn1NamedValue Named)
				{
					if (Named.Value is Asn1IntegerValue Integer2)
						Arcs.Add(Integer2.Value);
					else
						return false;
				}
				else if (Node is Asn1ValueReference Ref &&
					!(Ref is Asn1RestrictedValueReference))
				{
					if (this.Document.TryGetNamedNode(Ref.Identifier, out Asn1FieldValueDefinition Definition))
					{
						Asn1Value Value = ResolveReferences(Definition.Value, Depth);

						if (Value is Asn1Oid Oid)
						{
							if (!Oid.TryGetArcs(Arcs, Depth + 1))
								return false;
						}
						else if (Value is Asn1IntegerValue Integer3)
							Arcs.Add(Integer3.Value);
						else
							return false;
					}
					else if (i < 2 && TryGetWellKnownArc(i, Ref.Identifier, Root, out int Arc))
						Arcs.Add(Arc);
					else
						return false;
				}
				else
					return false;

				if (i == 0 && Arcs.Count > 0 && Arcs[0] <= 2)
					Root = (int)Arcs[0];
			}

			return true;
		}

		/// <summary>
		/// Resolves values defined as references to other values, for instance
		/// id-ce ID ::= certificateExtension.
		/// </summary>
		/// <param name="Value">Value.</param>
		/// <param name="Depth">Recursion depth.</param>
		/// <returns>Value referenced, or the value itself, if not a reference.</returns>
		private static Asn1Value ResolveReferences(Asn1Value Value, int Depth)
		{
			while (Value is Asn1ValueReference Ref &&
				!(Ref is Asn1NamedValue) &&
				!(Ref is Asn1RestrictedValueReference) &&
				Depth++ <= 16 &&
				Ref.Document.TryGetNamedNode(Ref.Identifier, out Asn1FieldValueDefinition Definition))
			{
				Value = Definition.Value;
			}

			return Value;
		}

		/// <summary>
		/// Tries to get the value of an arc of an object identifier, given the name
		/// of a well-known arc (X.660, Annex A).
		/// </summary>
		/// <param name="Index">Index of arc in object identifier.</param>
		/// <param name="Identifier">Name of arc.</param>
		/// <param name="Root">Value of root arc, if known.</param>
		/// <param name="Arc">Value of arc, if found.</param>
		/// <returns>If the name is the name of a well-known arc.</returns>
		private static bool TryGetWellKnownArc(int Index, string Identifier, int? Root,
			out int Arc)
		{
			if (Index == 0)
			{
				switch (Identifier)
				{
					case "itu-t":
					case "ccitt":
						Arc = 0;
						return true;

					case "iso":
						Arc = 1;
						return true;

					case "joint-iso-itu-t":
					case "joint-iso-ccitt":
						Arc = 2;
						return true;
				}
			}
			else if (Index == 1 && Root.HasValue)
			{
				switch (Root.Value)
				{
					case 0:
						switch (Identifier)
						{
							case "recommendation":
								Arc = 0;
								return true;

							case "question":
								Arc = 1;
								return true;

							case "administration":
								Arc = 2;
								return true;

							case "network-operator":
								Arc = 3;
								return true;

							case "identified-organization":
								Arc = 4;
								return true;
						}
						break;

					case 1:
						switch (Identifier)
						{
							case "standard":
								Arc = 0;
								return true;

							case "registration-authority":
								Arc = 1;
								return true;

							case "member-body":
								Arc = 2;
								return true;

							case "identified-organization":
								Arc = 3;
								return true;
						}
						break;
				}
			}

			Arc = 0;
			return false;
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType => "Asn1.ObjectId";

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			bool First = true;

			foreach (Asn1Node Value in this.values)
			{
				if (First)
					First = false;
				else
					sb.Append('.');

				sb.Append(Value.ToString());
			}

			return sb.ToString();
		}
	}
}
