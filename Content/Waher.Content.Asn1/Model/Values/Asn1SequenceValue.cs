using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Represents a SEQUENCE or SET value, consisting of named component values.
	/// </summary>
	public class Asn1SequenceValue : Asn1Value
	{
		private readonly Asn1NamedValue[] components;

		/// <summary>
		/// Represents a SEQUENCE or SET value, consisting of named component values.
		/// </summary>
		/// <param name="Components">Named component values.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1SequenceValue(Asn1NamedValue[] Components, Asn1Document Document)
			: base(Document)
		{
			this.components = Components;
			this.SetAsChild(this.components);
		}

		/// <summary>
		/// Named component values.
		/// </summary>
		public Asn1NamedValue[] Components => this.components;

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
			if (Type is null)
				return base.ExportValueCSharp(Output, State, Indent, Type);

			int i, c = this.components.Length;
			string[] Identifiers = new string[c];
			Asn1Value[] Values = new Asn1Value[c];

			for (i = 0; i < c; i++)
			{
				Identifiers[i] = this.components[i].Identifier;
				Values[i] = this.components[i].Value;
			}

			return ExportValueCSharp(Output, State, Indent, Type, Identifiers, Values);
		}

		/// <summary>
		/// Exports a SEQUENCE or SET value to C#.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value.</param>
		/// <param name="Identifiers">Identifiers of components.</param>
		/// <param name="Values">Values of components.</param>
		internal static async Task ExportValueCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, Asn1Type Type, string[] Identifiers,
			Asn1Value[] Values)
		{
			int i, c = Identifiers.Length;

			TryGetList(Type, out Asn1List List);

			Output.Append("new ");
			Output.Append(await GetCSharpTypeName(Type, State, Indent));
			Output.Append("() {");

			for (i = 0; i < c; i++)
			{
				if (i > 0)
					Output.Append(',');

				Output.Append(' ');

				if (TryGetField(List, Identifiers[i], out Asn1FieldDefinition Field))
				{
					if (State.Settings.IdentifiableTypes.TryGetIdentifiedContent(Field,
						out IdentifiedContent Content))
					{
						// Content identified by an Object Identifier: Decoded value, or
						// encoded value.

						await State.Settings.IdentifiableTypes.ExportValueCSharp(Output,
							State, Indent, Content, Values[i]);
					}
					else
					{
						Output.Append(ToCSharp(Identifiers[i]));
						Output.Append(" = ");

						await Values[i].ExportValueCSharp(Output, State, Indent, Field.Type);
					}
				}
				else
				{
					Output.Append(ToCSharp(Identifiers[i]));
					Output.Append(" = ");

					await Values[i].ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);
				}
			}

			Output.Append(" }");
		}

		/// <summary>
		/// Tries to get the SEQUENCE or SET definition of a type.
		/// </summary>
		/// <param name="Type">Type</param>
		/// <param name="List">SEQUENCE or SET definition, if found.</param>
		/// <returns>If a SEQUENCE or SET definition was found.</returns>
		internal static bool TryGetList(Asn1Type Type, out Asn1List List)
		{
			Asn1Node Definition = GetDefinition(Type);

			if (Definition is Asn1Sequence || Definition is Asn1Set)
			{
				List = (Asn1List)Definition;
				return true;
			}
			else
			{
				List = null;
				return false;
			}
		}

		private static bool TryGetField(Asn1List List, string Identifier,
			out Asn1FieldDefinition Field)
		{
			if (!(List is null))
			{
				foreach (Asn1Node Node in List.Nodes)
				{
					if (Node is Asn1FieldDefinition FieldDefinition &&
						FieldDefinition.Name == Identifier)
					{
						Field = FieldDefinition;
						return true;
					}
				}
			}

			Field = null;
			return false;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			bool First = true;

			sb.Append("{ ");

			foreach (Asn1NamedValue Component in this.components)
			{
				if (First)
					First = false;
				else
					sb.Append(", ");

				sb.Append(Component.Identifier);
				sb.Append(' ');
				sb.Append(Component.Value.ToString());
			}

			sb.Append(" }");

			return sb.ToString();
		}
	}
}
