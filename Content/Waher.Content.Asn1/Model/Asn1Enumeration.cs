using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Waher.Content.Asn1.Model.Types;
using Waher.Content.Asn1.Model.Values;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// ENUMERATED
	/// </summary>
	public class Asn1Enumeration : Asn1List, INamedNode
	{
		private readonly Asn1Node baseType;
		private readonly bool flags;

		/// <summary>
		/// ENUMERATED
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Flags">If the enumeration lists options that can be combined.
		/// <see cref="FlagsAttribute"/>.</param>
		/// <param name="BaseType">Base type of enumeration.</param>
		/// <param name="Nodes">Nodes</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Enumeration(string Name, bool TypeDef, bool Flags, Asn1Node BaseType,
			Asn1Node[] Nodes, Asn1Document Document)
			: base(Name, TypeDef, Nodes, Document)
		{
			this.baseType = BaseType;
			this.flags = Flags;

			this.SetAsChild(this.baseType);

			foreach (Asn1Node Node in Nodes)
			{
				if (Node is Asn1NamedValue NamedValue)
					NamedValue.EnumeratedValue = true;

				if (Flags && Node is Asn1Value Value)
					Value.TwosPower();
			}
		}

		/// <summary>
		/// If the type is a constructed type.
		/// </summary>
		public override bool ConstructedType => false;

		/// <summary>
		/// If the type is passed by reference.
		/// </summary>
		public override bool ByReference => false;

		/// <summary>
		/// Base type.
		/// </summary>
		public Asn1Node BaseType => this.baseType;

		/// <summary>
		/// If the enumeration represents a <see cref="FlagsAttribute"/> enumeration.
		/// </summary>
		public bool Flags => this.flags;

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
		/// If the named element must be qualified.
		/// </summary>
		public bool MustBeQualified => false;

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public override string CSharpType
		{
			get
			{
				string s;

				if (this.TypeDefinition)
					s = this.ToQualifiedCSharp(this.Name);
				else
					s = ToCSharp(this.Name) + "Enum";

				if (this.Optional ?? false)
					s += "?";

				return s;
			}
		}

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public override Asn1Tag[] AcceptedTags
		{
			get
			{
				if (this.baseType is null)
					return acceptedTags;
				else
					return this.baseType.AcceptedTags;
			}
		}

		private static readonly Asn1Tag[] acceptedTags = new Asn1Tag[]
		{
			new Asn1Tag(UniversalTagNumber.Enumerated)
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
			if (Pass == CSharpExportPass.Implicit)
			{
				State.ClosePending(Output);

				foreach (Asn1Node Node in this.Nodes)
					await Node.ExportCSharp(Output, State, Indent, Pass);

				this.ExportAttributesCSharp(Output, Indent);

				JSON.Indent(Output, Indent);
				Output.Append("public enum ");
				Output.Append(ToCSharp(this.Name));
				if (!this.TypeDefinition)
					Output.Append("Enum");
				this.ExportUnderlyingTypeCSharp(Output);
				Output.AppendLine();

				JSON.Indent(Output, Indent);
				Output.AppendLine("{");

				Indent++;

				await this.ExportItemsCSharp(Output, State, Indent);

				Indent--;

				Output.AppendLine();
				JSON.Indent(Output, Indent);
				Output.AppendLine("}");
				Output.AppendLine();
			}
			else if (Pass == CSharpExportPass.Explicit)
			{
				if (this.TypeDefinition)
				{
					State.ClosePending(Output);

					this.ExportAttributesCSharp(Output, Indent);

					JSON.Indent(Output, Indent);
					Output.Append("public enum ");
					Output.Append(ToCSharp(this.Name));
					this.ExportUnderlyingTypeCSharp(Output);
					Output.AppendLine();

					JSON.Indent(Output, Indent);
					Output.AppendLine("{");

					Indent++;

					foreach (Asn1Node Node in this.Nodes)
						await Node.ExportCSharp(Output, State, Indent, CSharpExportPass.Implicit);

					if (await this.ExportItemsCSharp(Output, State, Indent))
						Output.AppendLine();

					Indent--;

					JSON.Indent(Output, Indent);
					Output.AppendLine("}");
					Output.AppendLine();
				}
				else
				{
					Output.Append(ToCSharp(State, this, this.Name));
					Output.Append("Enum");
				}
			}
		}

		/// <summary>
		/// Exports the underlying type of the enumeration, if flags representing
		/// named bits do not fit in an int, or if the enumeration represents an INTEGER
		/// type with named numbers.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		private void ExportUnderlyingTypeCSharp(StringBuilder Output)
		{
			if (this.baseType is Asn1Integer)
			{
				// INTEGER types can have values other than the named numbers.

				Output.Append(" : long");
				return;
			}

			if (!this.flags)
				return;

			foreach (Asn1Node Node in this.Nodes)
			{
				if (Node is Asn1NamedValue NamedValue &&
					NamedValue.Value is Asn1IntegerValue Value &&
					Value.Value > int.MaxValue)
				{
					Output.Append(" : ulong");
					return;
				}
			}
		}

		/// <summary>
		/// Exports attributes of the enumeration to C#.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="Indent">Indentation</param>
		private void ExportAttributesCSharp(StringBuilder Output, int Indent)
		{
			if (this.flags)
			{
				JSON.Indent(Output, Indent);
				Output.AppendLine("[System.Flags]");
			}

			if (this.Extensible || this.baseType is Asn1Integer)   // INTEGER types can have values other than the named numbers.
			{
				JSON.Indent(Output, Indent);
				Output.AppendLine("[Asn1.Extensible]");
			}
		}

		/// <summary>
		/// Exports the enumeration items to C#.
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <returns>If any items were exported.</returns>
		private async Task<bool> ExportItemsCSharp(StringBuilder Output,
			CSharpExportState State, int Indent)
		{
			Dictionary<Asn1Node, BigInteger> Values = this.GetImplicitValues();
			bool First = true;

			foreach (Asn1Node Node in this.Nodes)
			{
				if (Node is Asn1Extension)
					continue;

				if (First)
					First = false;
				else
					Output.AppendLine(",");

				JSON.Indent(Output, Indent);
				await Node.ExportCSharp(Output, State, Indent, CSharpExportPass.Explicit);

				if (Values.TryGetValue(Node, out BigInteger Value))
				{
					Output.Append(" = ");
					Output.Append(Value.ToString());
				}
			}

			return !First;
		}

		/// <summary>
		/// Gets the values of enumeration items without explicit values, where they differ
		/// from the values implicitly assigned by C#. According to X.680, items in the root
		/// are assigned the smallest non-negative values not used by other items in the
		/// root. Extension additions are assigned the smallest values not used by items in
		/// the root, that are larger than the values of previous additions.
		/// </summary>
		/// <returns>Values of items, where they differ from values assigned by C#.</returns>
		private Dictionary<Asn1Node, BigInteger> GetImplicitValues()
		{
			Dictionary<Asn1Node, BigInteger> Result = new Dictionary<Asn1Node, BigInteger>();
			HashSet<BigInteger> RootValues = new HashSet<BigInteger>();
			bool Addition = false;

			if (this.flags)
				return Result;

			foreach (Asn1Node Node in this.Nodes)
			{
				if (Node is Asn1Extension)
					Addition = true;
				else if (Node is Asn1NamedValue NamedValue)
				{
					if (!(NamedValue.Value is Asn1IntegerValue IntegerValue))
						return Result;

					if (!Addition)
						RootValues.Add(IntegerValue.Value);
				}
			}

			BigInteger CSharpValue = BigInteger.Zero;
			BigInteger? PrevAddition = null;
			BigInteger Value;

			Addition = false;

			foreach (Asn1Node Node in this.Nodes)
			{
				if (Node is Asn1Extension)
				{
					Addition = true;
					continue;
				}
				else if (Node is Asn1NamedValue NamedValue)
					Value = ((Asn1IntegerValue)NamedValue.Value).Value;
				else if (Node is Asn1ValueReference)
				{
					if (Addition)
						Value = PrevAddition.HasValue ? PrevAddition.Value + 1 : BigInteger.Zero;
					else
						Value = BigInteger.Zero;

					while (RootValues.Contains(Value))
						Value++;

					if (!Addition)
						RootValues.Add(Value);

					if (Value != CSharpValue)
						Result[Node] = Value;
				}
				else
					continue;

				if (Addition)
					PrevAddition = Value;

				CSharpValue = Value + 1;
			}

			return Result;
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
		public override Task ExportReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			Output.Append("ReadEnumeration");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('<');
			Output.Append(ToCSharp(State, this, this.Name));
			if (!this.TypeDefinition)
				Output.Append("Enum");
			Output.Append(">(Reader");

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			Output.Append(')');

			return Task.CompletedTask;
		}

		/// <summary>
		/// Exports optional read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="DefaultName">Name of default value.</param>
		/// <param name="ItemName">Name of item variable.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		public override Task ExportTryReadCSharp(StringBuilder Output,
			CSharpExportState State, int Indent, string MemberOf, string DefaultName,
			string ItemName, int Index, Asn1Tags? Tags)
		{
			Output.Append("TryReadEnumeration");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append('<');
			Output.Append(ToCSharp(State, this, this.Name));
			if (!this.TypeDefinition)
				Output.Append("Enum");
			Output.Append(">(Reader");

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}
			else
			{
				// Only values of the type used to encode the enumeration are read.

				Output.Append(", Asn1F.UniversalTagNumber.");

				if (this.baseType is Asn1Integer)
					Output.Append("Integer");
				else if (this.baseType is Asn1BitString)
					Output.Append("BitString");
				else
					Output.Append("Enumerated");
			}

			if (string.IsNullOrEmpty(ItemName))
				Output.Append(", default, out var _Item) ? _Item : null");
			else
			{
				Output.Append(", ");
				Output.Append(DefaultName ?? "default");
				Output.Append(", out ");
				Output.Append(ItemName);
				Output.Append(')');
			}

			return Task.CompletedTask;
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
		public override Task ExportWriteCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			bool AsInteger = this.baseType is Asn1Integer;
			bool AsBitString = this.baseType is Asn1BitString;

			if (AsInteger)
				Output.Append("WriteInteger");
			else if (AsBitString)
				Output.Append("WriteBitString");
			else
				Output.Append("WriteEnumeration");

			if (Tags.HasValue)
				Output.Append(Tags.Value.ToString());

			Output.Append("(Writer");

			if (Tags.HasValue)
			{
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
			}

			Output.Append(", ");
			if (AsInteger)
				Output.Append("(long)");

			Output.Append(MemberOf);
			Output.Append(')');

			return Task.CompletedTask;
		}

		/// <summary>
		/// Gets the components associated with the node.
		/// </summary>
		/// <returns>Array of components.</returns>
		public override Asn1Node[] GetComponents()
		{
			return new Asn1Node[] { this };
		}

	}
}
