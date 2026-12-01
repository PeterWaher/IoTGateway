using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Classes
{
	/// <summary>
	/// Defines a property name and type in a class definition.
	/// </summary>
	public class Asn1PropertyDefinition : Asn1Node
	{
		private readonly Asn1Type type;
		private readonly string name;

		/// <summary>
		/// Defines a property name and type in a class definition.
		/// </summary>
		/// <param name="Name">Property name.</param>
		/// <param name="Type">Type definition.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1PropertyDefinition(string Name, Asn1Type Type, Asn1Document Document)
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
		/// Property type
		/// </summary>
		public Asn1Type Type => this.type;

		/// <inheritdoc/>
		public override string ToString() => this.name + ": " + this.type.ToString();

		/// <summary>
		/// Checks if the property is an object set field, containing a set of class
		/// instances.
		/// </summary>
		/// <param name="Class">Class of instances in the set, if defined.</param>
		/// <returns>If the property is an object set field.</returns>
		public bool IsObjectSetField(out Asn1ClassDefinition Class)
		{
			if (this.type is Asn1SequenceOf SequenceOf &&
				SequenceOf.ElementType is Asn1TypeReference Reference &&
				IsClassReference(Reference.Identifier))
			{
				Reference.Document.TryGetClass(Reference.Identifier, out Class);
				return true;
			}
			else
			{
				Class = null;
				return false;
			}
		}

		/// <summary>
		/// If the property is an object field, referring to an information object.
		/// </summary>
		/// <param name="Class">Class of information object, if found.</param>
		/// <returns>If the property is an object field.</returns>
		public bool IsObjectField(out Asn1ClassDefinition Class)
		{
			if (this.type is Asn1TypeReference Reference &&
				!char.IsUpper(this.Name[0]) &&
				IsClassReference(Reference.Identifier) &&
				Reference.Document.TryGetClass(Reference.Identifier, out Class))
			{
				return true;
			}
			else
			{
				Class = null;
				return false;
			}
		}

		/// <summary>
		/// If the property is a value set field, containing a set of values.
		/// </summary>
		public bool IsValueSetField => this.type is Asn1SequenceOf && !this.IsObjectSetField(out _);

		/// <summary>
		/// Checks if an identifier is a class reference. Class references consist of
		/// upper case letters, digits and hyphens.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <returns>If the identifier is a class reference.</returns>
		private static bool IsClassReference(string Identifier)
		{
			foreach (char ch in Identifier)
			{
				if (char.IsLower(ch))
					return false;
			}

			return true;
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
				Output.Append("public ");

				if (this.type is Asn1TypeReference TypeRef)
					Output.Append(await TypeRef.GetCSharpIdentifier(State));
				else
					Output.Append(this.type.CSharpType);

				if (!this.type.ByReference &&
					(this.Optional ?? false) &&
					!(this.type.Optional ?? false))
				{
					Output.Append('?');
				}

				Output.Append(' ');
				Output.Append(ToCSharp(this.name));

				if (!(this.type.Default is null))
				{
					Output.Append(" = ");

					if (this.type.Default is Asn1Value Value)
						await Value.ExportValueCSharp(Output, State, Indent, this.type);
					else
						await this.type.Default.ExportCSharp(Output, State, Indent, Pass);
				}

				Output.AppendLine(";");
			}
			else
			{
				if (Pass == CSharpExportPass.Preprocess || Pass == CSharpExportPass.Variables)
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
					Output.Append(" is null)");
				}
				else
				{
					Output.Append(ToCSharp(Name));
					Output.Append(".HasValue");
				}

				if (this.type.Default is Asn1Value Default)
				{
					// Values equal to the default value are not encoded (X.690, clause 11.5).

					if (this.type.ByReference)
					{
						Output.Append(" && !AreEqual(");
						Output.Append(ToCSharp(Name));
						Output.Append(", ");
					}
					else
					{
						Output.Append(" && !");
						Output.Append(ToCSharp(Name));
						Output.Append(".Value.Equals(");
					}

					await Default.ExportValueCSharp(Output, State, Indent, this.type);
					Output.Append(')');
				}

				Output.AppendLine(")");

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
