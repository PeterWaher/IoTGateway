using System;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Represents an ASN.1 value reference.
	/// </summary>
	public class Asn1ValueReference : Asn1Value
	{
		private readonly string identifier;

		/// <summary>
		/// Represents an ASN.1 value reference.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <param name="Document">ASN.1 Document containing the reference</param>
		public Asn1ValueReference(string Identifier, Asn1Document Document)
			: base(Document)
		{
			this.identifier = Identifier;
		}

		/// <summary>
		/// Identifier
		/// </summary>
		public string Identifier => this.identifier;

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public override Task ExportCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
				Output.Append(ToCSharp(State, this, this.identifier));

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports the value to C#, as a value of a given type.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Type">Type of value.</param>
		public override async Task ExportValueCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, Asn1Type Type)
		{
			Asn1Node Definition = GetDefinition(Type);

			if (Definition is Asn1Enumeration Enumeration)
			{
				if (IsEnumerationItem(Enumeration, this.identifier))
				{
					Output.Append(await GetCSharpTypeName(Type, State, Indent));
					Output.Append('.');
					Output.Append(ToCSharp(this.identifier));
				}
				else
				{
					// Reference to an integer value, used as a value of an enumerated
					// type (INTEGER with named numbers).

					Output.Append('(');
					Output.Append(await GetCSharpTypeName(Type, State, Indent));
					Output.Append(")(int)");
					await base.ExportValueCSharp(Output, State, Indent, Type);
				}
			}
			else if (Definition is Asn1ClassDefinition &&
				this.Document.TryGetNamedNode(this.identifier, out Asn1ClassInstance Instance))
			{
				// Class instances are exported as classes.

				Output.Append("new ");
				Output.Append(ToCSharp(State, Instance, Instance.Name));
				Output.Append("()");
			}
			else
				await base.ExportValueCSharp(Output, State, Indent, Type);
		}

		private static bool IsEnumerationItem(Asn1Enumeration Enumeration, string Identifier)
		{
			foreach (Asn1Node Node in Enumeration.Nodes)
			{
				if (Node is Asn1ValueReference Item && Item.identifier == Identifier)
					return true;
			}

			return false;
		}

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags
		{
			get
			{
				if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
					return Node.AcceptedTags;
				else
					return base.AcceptedTags;
			}
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (this.Document.TryGetNamedNode(this.identifier, out Asn1Node Node))
				{
					if (Node is Asn1Value Value)
						return Value.CSharpType;
					else if (Node is Asn1FieldValueDefinition FieldValueDef)
						return FieldValueDef.Value.CSharpType;
				}

				if (this.TryGetAncestor(out Asn1TypeReference TypeReference))
					return TypeReference.Identifier;

				throw new NotImplementedException("Support for value type " +
					this.GetType().FullName + " not implemented.");
			}
		}

		/// <inheritdoc/>
		public override string ToString() => this.identifier;
	}
}
