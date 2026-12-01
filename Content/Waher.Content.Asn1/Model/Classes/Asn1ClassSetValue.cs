using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Value of an object set field in a class instance: a set of class instances.
	/// </summary>
	public class Asn1ClassSetValue : Asn1Value
	{
		private readonly Asn1ClassInstanceElement[] elements;
		private readonly bool extensible;

		/// <summary>
		/// Value of an object set field in a class instance: a set of class instances.
		/// </summary>
		/// <param name="Elements">Class instance elements.</param>
		/// <param name="Extensible">If the set is extensible.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassSetValue(Asn1ClassInstanceElement[] Elements, bool Extensible,
			Asn1Document Document)
			: base(Document)
		{
			this.elements = Elements;
			this.extensible = Extensible;

			this.SetAsChild(this.elements);
		}

		/// <summary>
		/// Class instance elements.
		/// </summary>
		public Asn1ClassInstanceElement[] Elements => this.elements;

		/// <summary>
		/// If the set is extensible.
		/// </summary>
		public bool Extensible => this.extensible;

		/// <summary>
		/// Class instances defined inside the set.
		/// </summary>
		public IEnumerable<Asn1ClassInstance> Instances
		{
			get
			{
				foreach (Asn1ClassInstanceElement Element in this.elements)
				{
					if (Element is Asn1ClassInstance Instance)
						yield return Instance;
				}
			}
		}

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
			if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
			{
				foreach (Asn1ClassInstance Instance in this.Instances)
					await Instance.ExportCSharp(Output, State, Indent, Pass);
			}
			else
				await base.ExportCSharp(Output, State, Indent, Pass);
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
			if (GetDefinition(Type) is Asn1SequenceOf)
			{
				Output.Append("new ");
				Output.Append(await GetCSharpTypeName(Type, State, Indent));
				Output.Append(" {");

				this.ExportElementsCSharp(Output, State, this.elements, true);

				Output.Append(" }");
			}
			else
				await base.ExportValueCSharp(Output, State, Indent, Type);
		}

		private bool ExportElementsCSharp(StringBuilder Output, CSharpExportState State,
			Asn1ClassInstanceElement[] Elements, bool First)
		{
			foreach (Asn1ClassInstanceElement Element in Elements)
			{
				if (Element is Asn1ClassInstanceReference Reference &&
					this.Document.TryGetNamedNode(Reference.Name, out Asn1ClassSet Set))
				{
					First = this.ExportElementsCSharp(Output, State, Set.Classes, First);
					continue;
				}

				if (First)
					First = false;
				else
					Output.Append(',');

				Output.Append(" new ");

				if (Element is Asn1ClassInstance Instance)
					Output.Append(ToCSharp(State, Instance, Instance.Name));
				else if (Element is Asn1ClassInstanceReference Reference2)
					Output.Append(ToCSharp(State, Reference2, Reference2.Name));

				Output.Append("()");
			}

			return First;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			bool First = true;

			sb.Append("{ ");

			foreach (Asn1ClassInstanceElement Element in this.elements)
			{
				if (First)
					First = false;
				else
					sb.Append(" | ");

				sb.Append(Element.ToString());
			}

			sb.Append(" }");

			return sb.ToString();
		}
	}
}
