using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Set of classes.
	/// </summary>
	public class Asn1ClassSet : Asn1Type, INamedNode
	{
		private readonly Asn1ClassInstanceElement[] classes;
		private readonly Asn1ClassDefinition @class;
		private readonly string className;
		private readonly string name;
		private readonly bool extensible;
		private string classReference = null;
		private bool template = false;

		/// <summary>
		/// Set of classes.
		/// </summary>
		/// <param name="Name">Class set name.</param>
		/// <param name="Class">Class definition</param>
		/// <param name="Classes">Class instance elements.</param>
		/// <param name="Extensible">If the class set is extensible.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassSet(string Name, Asn1ClassDefinition Class,
			Asn1ClassInstanceElement[] Classes, bool Extensible, Asn1Document Document)
			: base(Document)
		{
			this.name = Name;
			this.@class = Class;
			this.className = Class.Name;
			this.classes = Classes;
			this.extensible = Extensible;
		}

		/// <summary>
		/// Set of classes.
		/// </summary>
		/// <param name="Name">Class set name.</param>
		/// <param name="ClassName">Class name.</param>
		/// <param name="Classes">Class instance elements.</param>
		/// <param name="Extensible">If the class set is extensible.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ClassSet(string Name, string ClassName,
			Asn1ClassInstanceElement[] Classes, bool Extensible, Asn1Document Document)
			: base(Document)
		{
			this.name = Name;
			this.@class = null;
			this.className = ClassName;
			this.classes = Classes;
			this.extensible = Extensible;
		}

		/// <summary>
		/// Class instance name
		/// </summary>
		public string Name => this.name;

		/// <summary>
		/// Class definition.
		/// </summary>
		public Asn1ClassDefinition Class => this.@class;

		/// <summary>
		/// Class name.
		/// </summary>
		public string ClassName => this.className;

		/// <summary>
		/// Class instance elements.
		/// </summary>
		public Asn1ClassInstanceElement[] Classes => this.classes;

		/// <summary>
		/// If the class set is extensible.
		/// </summary>
		public bool Extensible => this.extensible;

		/// <summary>
		/// If the information object set is a parameterized information object set
		/// (X.683), that is instantiated where it is referenced, using actual parameters.
		/// Such information object sets are not exported.
		/// </summary>
		public bool Template
		{
			get => this.template;
			internal set => this.template = value;
		}

		/// <summary>
		/// Reference to the class used when defining the information object set, if
		/// available. It may be an alias of the class (X.681, §9.1), naming a class of
		/// information objects of its own.
		/// </summary>
		public string ClassReference
		{
			get => this.classReference;
			internal set => this.classReference = value;
		}

		/// <inheritdoc/>
		public override string ToString() => this.Name;

		/// <summary>
		/// If the named element must be qualified.
		/// </summary>
		public bool MustBeQualified => false;

		/// <summary>
		/// If the named node represents a type.
		/// </summary>
		public bool IsType => true;

		/// <summary>
		/// Gets the fully qualified name, in reverse order.
		/// </summary>
		public void GetFullyQualifiedName(ChunkedList<string> Fqn)
		{
			Fqn.Add(this.Name);

			if (this.TryGetAncestor(out INamedNode Container))
				Container.GetFullyQualifiedName(Fqn);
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
			if (this.template)
				return;

			if (Pass == CSharpExportPass.Preprocess)
			{
				foreach (Asn1ClassInstance Instance in Asn1ClassInstanceExclusion.GetInstances(this.classes))
					await Instance.ExportCSharp(Output, State, Indent, Pass);
			}
			else if (Pass == CSharpExportPass.Variables)
			{
				foreach (Asn1ClassInstance Instance in Asn1ClassInstanceExclusion.GetInstances(this.classes))
					await Instance.ExportCSharp(Output, State, Indent, Pass);

				if (!State.ExportingValues)
				{
					State.ExportingValues = true;

					JSON.Indent(Output, Indent);
					Output.Append("public static partial class ");
					Output.AppendLine(Asn1FieldValueDefinition.DefinedValues);

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					State.ExportingValuesIndent = Indent + 1;
				}

				Indent++;

				string ClassName;

				if (!(this.@class is null))
					ClassName = ToCSharp(State, this.@class, this.@class.Name);
				else if (this.Document.TryGetNamedNode(this.className, out Asn1ClassDefinition Class))
					ClassName = ToCSharp(State, Class, Class.Name);   // Class defined after set.
				else
					ClassName = ToCSharp(State, this, this.className);

				JSON.Indent(Output, Indent);
				Output.Append("public static ");
				Output.Append(ClassName);
				Output.Append("[] ");
				Output.Append(ToCSharp(this.name));
				Output.Append(" = new ");
				Output.Append(ClassName);
				Output.AppendLine("[]");

				JSON.Indent(Output, Indent);
				Output.AppendLine("{");

				Indent++;

				if (!await ExportElementsCSharp(Output, State, Indent, Pass,
					Asn1ClassInstanceExclusion.GetObjects(this.classes)))
				{
					Output.AppendLine();
				}

				Indent--;

				JSON.Indent(Output, Indent);
				Output.AppendLine("};");
			}
			else if (Pass == CSharpExportPass.Explicit)
			{
				foreach (Asn1ClassInstance Instance in Asn1ClassInstanceExclusion.GetInstances(this.classes))
					await Instance.ExportCSharp(Output, State, Indent, Pass);
			}
		}

		/// <summary>
		/// Exports the information objects of the set.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		/// <param name="Elements">Information objects to export.</param>
		/// <returns>If no elements were exported.</returns>
		private static async Task<bool> ExportElementsCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, CSharpExportPass Pass,
			Asn1ClassInstanceElement[] Elements)
		{
			bool First = true;

			foreach (Asn1ClassInstanceElement Element in Elements)
			{
				if (First)
					First = false;
				else
					Output.AppendLine(",");

				JSON.Indent(Output, Indent);

				if (Element is Asn1ClassInstance Instance)
				{
					Output.Append("new ");
					Output.Append(Instance.ToCSharpReference(State));
					Output.Append("()");
				}
				else
					await Element.ExportCSharp(Output, State, Indent, Pass);
			}

			return First;
		}
	}
}
