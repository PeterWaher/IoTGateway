using System;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Defines a property name and value reference in a class instance definition.
	/// </summary>
	public class Asn1PropertyTypeReference : Asn1Node
	{
		private readonly string name;
		private readonly Asn1Type type;
		private Func<string, bool, Asn1Type> parser = null;

		/// <summary>
		/// Defines a property name and value reference in a class instance definition.
		/// </summary>
		/// <param name="Name">Property value.</param>
		/// <param name="Type">Type</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1PropertyTypeReference(string Name, Asn1Type Type, Asn1Document Document)
			: base(Document)
		{
			this.name = Name;
			this.type = Type;
		}

		/// <summary>
		/// Property name
		/// </summary>
		public string Name => this.name;

		/// <summary>
		/// Type reference
		/// </summary>
		public Asn1Type Type => this.type;

		/// <summary>
		/// Method that parses the type again, in the context where it was defined, given
		/// a name for the type, and if it is defined by a type definition. Used when the
		/// type is referenced from other definitions (X.681, §15: TypeFromObject).
		/// </summary>
		internal Func<string, bool, Asn1Type> Parser
		{
			get => this.parser;
			set => this.parser = value;
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(this.name);
			sb.Append(": ");
			sb.Append(this.type.ToString());

			return sb.ToString();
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
			if (Pass == CSharpExportPass.Explicit)
			{
				JSON.Indent(Output, Indent);
				Output.Append("this.");
				Output.Append(ToCSharp(this.name));

				if (this.type.ConstructedType)
				{
					Output.Append(" = new ");
					await this.type.ExportCSharp(Output, State, Indent, Pass);
					Output.Append("()");
				}
				else
				{
					Output.Append(" = default(");
					Output.Append(await Asn1Value.GetCSharpTypeName(this.type, State, Indent));
					Output.Append(')');
				}

				Output.AppendLine(";");
			}
			else
			{
				// Enumerated types defined inline in type field settings are nested in the
				// classes generated for the information objects, and cannot be referenced
				// from the restrictions exported with the module. (Restrictions of types
				// set in type fields are not checked when values are decoded.)

				if ((Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables) &&
					!(this.type is Asn1Enumeration))
				{
					await this.type.ExportRestrictionCSharp(Output, State, Indent,
						ToCSharp(this.name), Pass);
				}

				await this.type.ExportCSharp(Output, State, Indent, Pass);
			}
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override async Task ExportReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			string Name = MemberOf + "." + ToCSharp(this.name);

			if (this.type.Optional ?? false)
			{
				await this.ExportTryReadCSharp(Output, State, Indent, string.Empty,
					Name, Name, Index, Tags);
			}
			else
			{
				JSON.Indent(Output, Indent);
				Output.Append(Name);
				Output.Append(" = ");

				await this.type.ExportReadCSharp(Output, State, Indent + 1, string.Empty,
					Index, Tags);

				Output.AppendLine(";");
			}
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="VariableName">Name of variable to check.</param>
		public override async Task ExportRestrictionCheck(StringBuilder Output,
			CSharpExportState State, int Indent, string VariableName)
		{
			StringBuilder Temp = new StringBuilder();
			string Name = VariableName + "." + ToCSharp(this.name);

			if (this.type.Optional ?? false)
				await this.type.ExportRestrictionCheck(Temp, State, Indent + 1, Name);
			else
				await this.type.ExportRestrictionCheck(Temp, State, Indent, Name);

			string Check = Temp.ToString();

			if (!string.IsNullOrWhiteSpace(Check))
			{
				if (this.type.Optional ?? false)
				{
					JSON.Indent(Output, Indent);
					Output.Append("if (!(");
					Output.Append(Name);
					Output.AppendLine(" is null))");

					if (Check.IndexOfAny(CommonTypes.CRLF) >= 0)
					{
						JSON.Indent(Output, Indent);
						Output.AppendLine("{");

						Output.Append(Check);

						JSON.Indent(Output, Indent);
						Output.AppendLine("}");
					}
					else
						Output.Append(Check);
				}
				else
					Output.Append(Check);
			}
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="DefaultName">Name of default value.</param>
		/// <param name="ItemName">Name of item variable.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override async Task ExportTryReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, string DefaultName,
			string ItemName, int Index, Asn1Tags? Tags)
		{
			JSON.Indent(Output, Indent);

			if (string.IsNullOrEmpty(ItemName))
			{
				await this.type.ExportTryReadCSharp(Output, State, Indent, string.Empty,
					null, MemberOf + "." + ToCSharp(this.name), Index, Tags);
			}
			else
			{
				await this.type.ExportTryReadCSharp(Output, State, Indent, string.Empty,
					DefaultName, ItemName, Index, Tags);

				if (!string.IsNullOrEmpty(MemberOf))
				{
					Output.AppendLine(";");

					JSON.Indent(Output, Indent);
					Output.Append(MemberOf);
					Output.Append('.');
					Output.Append(ToCSharp(this.name));
					Output.Append(" = ");
					Output.Append(ItemName);
				}
			}

			Output.AppendLine(";");
		}

		/// <summary>
		/// Exports write logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override async Task ExportWriteCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, int Index,
			Asn1Tags? Tags)
		{
			string Name = MemberOf + "." + ToCSharp(this.name);

			JSON.Indent(Output, Indent);

			if (this.Optional ?? this.type.Optional ?? false)
			{
				Output.Append("if (");

				if (this.type.ByReference)
				{
					Output.Append("!(");
					Output.Append(ToCSharp(Name));
					Output.AppendLine(" is null))");
				}
				else
				{
					Output.Append(ToCSharp(Name));
					Output.AppendLine(".HasValue)");
				}

				JSON.Indent(Output, Indent + 1);

				if (this.type.ByReference)
				{
					await this.type.ExportWriteCSharp(Output, State, Indent + 1,
						Name, Index, Tags);
				}
				else
				{
					await this.type.ExportWriteCSharp(Output, State, Indent + 1,
						Name + ".Value", Index, Tags);
				}
			}
			else
				await this.type.ExportWriteCSharp(Output, State, Indent, Name, Index, Tags);

			Output.AppendLine(";");
		}
	}
}
