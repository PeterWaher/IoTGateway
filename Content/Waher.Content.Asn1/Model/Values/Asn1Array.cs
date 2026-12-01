using System;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Values
{
	/// <summary>
	/// Array of values
	/// </summary>
	public class Asn1Array : Asn1Value
	{
		private readonly Asn1Value[] values;
		private Asn1TypeReference typeReference;
		private Asn1Node type;
		private bool? isFlagsEnum;

		/// <summary>
		/// Array of values
		/// </summary>
		/// <param name="Values">Values</param>
		/// <param name="Document">ASN.1 document reference</param>
		public Asn1Array(Asn1Value[] Values, Asn1Document Document)
			: base(Document)
		{
			this.values = Values;
			this.SetAsChild(this.values);
		}

		/// <summary>
		/// Value
		/// </summary>
		public Asn1Value[] Values => this.values;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags => acceptedTags;

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.SequenceOf)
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
				bool First = true;

				if (this.IsFlagsEnum)
				{
					foreach (Asn1Value Value in this.values)
					{
						if (First)
							First = false;
						else
							Output.Append(" | ");

						Output.Append(this.typeReference.Identifier);
						Output.Append('.');
						await Value.ExportCSharp(Output, State, Indent, Pass);
					}
				}
				else
				{
					Output.Append("new ");
					Output.Append(this.CSharpType);
					Output.Append(" { ");

					foreach (Asn1Value Value in this.values)
					{
						if (First)
							First = false;
						else
							Output.Append(", ");

						await Value.ExportCSharp(Output, State, Indent, Pass);
					}

					Output.Append(" }");
				}
			}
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
			bool First = true;

			if (TryGetElementType(Definition, out Asn1Type ElementType))
			{
				// SEQUENCE OF or SET OF value: { value1, value2, ... }

				Output.Append("new ");
				Output.Append(await GetCSharpTypeName(Type, State, Indent));
				Output.Append(" {");

				foreach (Asn1Value Value in this.values)
				{
					if (First)
						First = false;
					else
						Output.Append(',');

					Output.Append(' ');
					await Value.ExportValueCSharp(Output, State, Indent, ElementType);
				}

				Output.Append(" }");
			}
			else if (Definition is Asn1Enumeration Enumeration && Enumeration.Flags)
			{
				// BIT STRING value with named bits: { bit1, bit2, ... }

				if (this.values.Length == 0)
				{
					Output.Append('(');
					Output.Append(await GetCSharpTypeName(Type, State, Indent));
					Output.Append(")0");
				}
				else
				{
					foreach (Asn1Value Value in this.values)
					{
						if (First)
							First = false;
						else
							Output.Append(" | ");

						await Value.ExportValueCSharp(Output, State, Indent, Type);
					}
				}
			}
			else if (this.values.Length == 0 && Asn1SequenceValue.TryGetList(Type, out _))
			{
				// SEQUENCE or SET value without components: { }

				await Asn1SequenceValue.ExportValueCSharp(Output, State, Indent, Type,
					Array.Empty<string>(), Array.Empty<Asn1Value>());
			}
			else
				await base.ExportValueCSharp(Output, State, Indent, Type);
		}

		private static bool TryGetElementType(Asn1Node Definition, out Asn1Type ElementType)
		{
			if (Definition is Asn1SequenceOf SequenceOf)
			{
				ElementType = SequenceOf.ElementType;
				return true;
			}
			else if (Definition is Asn1SetOf SetOf)
			{
				ElementType = SetOf.Type;
				return true;
			}
			else
			{
				ElementType = null;
				return false;
			}
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();
			bool First = true;

			sb.Append('[');

			foreach (Asn1Value Value in this.values)
			{
				if (First)
					First = false;
				else
					sb.Append(", ");
			}

			sb.Append(']');

			return sb.ToString();
		}

		/// <summary>
		/// If the array represents a <see cref="FlagsAttribute"/> enumeration value.
		/// </summary>
		public bool IsFlagsEnum
		{
			get
			{
				if (!this.isFlagsEnum.HasValue)
					this.isFlagsEnum = this.CalcIsFlagsEnum();
				
				return this.isFlagsEnum.Value;
			}
		}

		private bool CalcIsFlagsEnum()
		{
			if (!this.TryGetAncestor(out this.typeReference))
				return false;

			if (!this.Document.TryGetNamedNode(this.typeReference.Identifier, out this.type))
				return false;

			if (this.type is Asn1TypeDefinition TypeDefinition)
				this.type = TypeDefinition.Definition;

			return this.type is Asn1Enumeration Enumeration && Enumeration.Flags;
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				if (this.IsFlagsEnum)
					return this.typeReference.Identifier;
				
				string CommonTypeName = null;

				foreach (Asn1Value Value in this.values)
				{
					if (CommonTypeName is null)
						CommonTypeName = Value.CSharpType;
					else if (CommonTypeName != Value.CSharpType)
						return "object[]";
				}

				return (CommonTypeName ?? "object") + "[]";
			}
		}

	}
}
