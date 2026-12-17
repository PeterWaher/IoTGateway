using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Text;
using System.Threading.Tasks;
using Waher.Runtime.Collections;

namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Defines different C# export passes.
	/// </summary>
	public enum CSharpExportPass
	{
		/// <summary>
		/// Preprocessing
		/// </summary>
		Preprocess,

		/// <summary>
		/// Preprocessing
		/// </summary>
		Variables,

		/// <summary>
		/// Implicit definitions
		/// </summary>
		Implicit,

		/// <summary>
		/// Explicit definitions
		/// </summary>
		Explicit
	}

	/// <summary>
	/// Base class for all ASN.1 nodes.
	/// </summary>
	public abstract class Asn1Node
	{
		private Asn1Document document;
		private Asn1Node parent;
		private ChunkedList<Asn1Node> children = null;
		private bool? optional;

		/// <summary>
		/// Base class for all ASN.1 nodes.
		/// </summary>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1Node(Asn1Document Document)
		{
			this.document = Document;
		}

		/// <summary>
		/// ASN.1 document hosting the node.
		/// </summary>
		public Asn1Document Document
		{
			get => this.document;
			protected set => this.document = value;
		}

		/// <summary>
		/// Parent node.
		/// </summary>
		public Asn1Node Parent => this.parent;

		/// <summary>
		/// If the node is optional
		/// </summary>
		public virtual bool? Optional => this.optional;

		/// <summary>
		/// Accepted ASN.1 tags
		/// </summary>
		public virtual Asn1Tag[] AcceptedTags => Array.Empty<Asn1Tag>();

		/// <summary>
		/// If the node represents an untagged CHOICE type or an untagged open type. Tags
		/// applied to such types are always explicit.
		/// </summary>
		public virtual bool UntaggedChoiceOrOpenType => false;
		
		/// <summary>
		/// Sets the <see cref="Optional"/> flag of the type.
		/// </summary>
		/// <param name="Value">Value</param>
		internal virtual void SetOptional(bool? Value)
		{
			this.optional = Value;
		}

		/// <summary>
		/// Sets the parent reference.
		/// </summary>
		/// <param name="Parent"></param>
		internal void SetParentNode(Asn1Node Parent)
		{
			this.parent?.children?.Remove(this);
			this.parent = Parent;

			if (!(this.parent is null))
			{
				if (this.parent.children is null)
					this.parent.children = new ChunkedList<Asn1Node>();

				this.parent.children.Add(this);
			}
		}

		/// <summary>
		/// Defines a node as a child node of the current node.
		/// </summary>
		/// <param name="Child">Child node.</param>
		internal void SetAsChild(Asn1Node Child)
		{
			Child?.SetParentNode(this);
		}

		/// <summary>
		/// Defines a node as a child node of the current node.
		/// </summary>
		/// <param name="Children">Child nodes.</param>
		internal void SetAsChild(IEnumerable<Asn1Node> Children)
		{
			if (!(Children is null))
			{
				foreach (Asn1Node Child in Children)
					Child.SetParentNode(this);
			}
		}

		/// <summary>
		/// Executes a callback method for each ASN.1 node in the syntax tree.
		/// </summary>
		/// <param name="Callback">Callback method.</param>
		/// <returns>If the callback method was called on all nodes in the ASN.1 syntax
		/// tree (true), or if the procedure was cancelled (false).</returns>
		public bool ForEach(Predicate<Asn1Node> Callback)
		{
			if (!Callback.Invoke(this))
				return false;

			if (!(this.children is null))
			{
				foreach (Asn1Node Child in this.children)
				{
					if (!Child.ForEach(Callback))
						return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Tries to get an ancestor node of a given type.
		/// </summary>
		/// <typeparam name="T">Type of ancestor to search for.</typeparam>
		/// <param name="Result">Ancestor, if found.</param>
		/// <returns>If an ancestor of the given type was found.</returns>
		public bool TryGetAncestor<T>(out T Result)
		{
			Asn1Node Loop = this.Parent;
			while (!(Loop is null))
			{
				if (Loop is T Typed)
				{
					Result = Typed;
					return true;
				}

				Loop = Loop.Parent;
			}

			Result = default;
			return false;
		}

		/// <summary>
		/// Corresponding C# type.
		/// </summary>
		public virtual string CSharpType
		{
			get
			{
				throw new NotImplementedException("C# Type name for type " +
					this.GetType().FullName + " not implemented.");
			}
		}

		/// <summary>
		/// Exports to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="Pass">Export pass</param>
		public virtual Task ExportCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, CSharpExportPass Pass)
		{
			if (Pass == CSharpExportPass.Explicit)
			{
				throw new NotImplementedException("Support for exporting objects of type " +
					this.GetType().FullName + " not implemented.");
			}

			return Task.CompletedTask;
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
		public virtual Task ExportReadCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			throw new NotImplementedException("Read operation for objects of type " +
				this.GetType().FullName + " not implemented.");
		}

		/// <summary>
		/// Exports read logic to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="VariableName">Name of variable to check.</param>
		public virtual Task ExportRestrictionCheck(StringBuilder Output, 
			CSharpExportState State, int Indent, string VariableName)
		{
			throw new NotImplementedException("Restriction check for objects of type " +
				this.GetType().FullName + " not implemented.");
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
		public virtual Task ExportTryReadCSharp(StringBuilder Output, 
			CSharpExportState State, int Indent, string MemberOf, string DefaultName, 
			string ItemName, int Index, Asn1Tags? Tags)
		{
			throw new NotImplementedException("Optional read operation for objects of type " +
				this.GetType().FullName + " not implemented.");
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
		public virtual Task ExportWriteCSharp(StringBuilder Output, CSharpExportState State,
			int Indent, string MemberOf, int Index, Asn1Tags? Tags)
		{
			throw new NotImplementedException("Write operation for objects of type " +
				this.GetType().FullName + " not implemented.");
		}

		/// <summary>
		/// Converts a tag index to C#.
		/// </summary>
		/// <param name="Index">Tag index, as defined by <see cref="Construct.ToTag(int)"/>.</param>
		/// <returns>C# representation of tag index.</returns>
		internal static string TagIndexToCSharp(int Index)
		{
			Asn1Tag Tag = Construct.ToTag(Index);

			switch (Tag.TagClass)
			{
				case TagClass.Application:
					return "ApplicationTag(" + Tag.TagValue.ToString() + ")";

				case TagClass.Private:
					return "PrivateTag(" + Tag.TagValue.ToString() + ")";

				case TagClass.Universal:
					return "UniversalTag(" + Tag.TagValue.ToString() + ")";

				default:
					return Tag.TagValue.ToString();
			}
		}

		/// <summary>
		/// Converts an ASN.1 tag to C#.
		/// </summary>
		/// <param name="Tag">ASN.1 tag.</param>
		/// <returns>C# representation of ASN.1 tag.</returns>
		internal static string TagToCSharp(Asn1Tag Tag)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append("new Asn1F.Asn1Tag(Asn1F.TagClass.");
			sb.Append(Tag.TagClass.ToString());
			sb.Append(", ");
			sb.Append(Tag.TagValue.ToString());

			if (Tag.IsConstructed)
				sb.Append(", true");

			sb.Append(')');

			return sb.ToString();
		}

		/// <summary>
		/// Gets the accepted tags of a tagged encoding.
		/// </summary>
		/// <param name="AcceptedTags">Accepted tags of the encoding before tagging.</param>
		/// <param name="Index">Tag index.</param>
		/// <param name="Tags">How the tag is encoded.</param>
		/// <returns>Accepted tags of the tagged encoding.</returns>
		internal static Asn1Tag[] ApplyTag(Asn1Tag[] AcceptedTags, int Index,
			Asn1Tags Tags)
		{
			bool Primitive = false;
			bool Constructed = false;

			if (Tags == Asn1Tags.Explicit)
				Constructed = true;
			else if (AcceptedTags.Length == 0)
				Primitive = Constructed = true;
			else
			{
				foreach (Asn1Tag Tag in AcceptedTags)
				{
					if (Tag.IsConstructed)
						Constructed = true;
					else
						Primitive = true;
				}
			}

			ChunkedList<Asn1Tag> Result = new ChunkedList<Asn1Tag>();

			if (Primitive)
				Result.Add(Construct.ToTag(Index, false));

			if (Constructed)
				Result.Add(Construct.ToTag(Index, true));

			return Result.ToArray();
		}

		/// <summary>
		/// Exports read logic of a construct to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="TypeName">C# type name of construct.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		internal static void ExportConstructReadCSharp(StringBuilder Output,
			CSharpExportState State, string TypeName, int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
			{
				Output.Append("ReadConstruct");
				Output.Append(Tags.Value.ToString());
				Output.Append('<');
				Output.Append(TypeName);
				Output.Append(">(");
				Output.Append(State.Reader);
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
				Output.Append(')');
			}
			else
			{
				Output.Append(TypeName);
				Output.Append(".Create(");
				Output.Append(State.Reader);
				Output.Append(')');
			}
		}

		/// <summary>
		/// Exports optional read logic of a construct to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="TypeName">C# type name of construct.</param>
		/// <param name="DefaultName">Name of default value.</param>
		/// <param name="ItemName">Name of item variable.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		internal static void ExportConstructTryReadCSharp(StringBuilder Output,
			CSharpExportState State, string TypeName, string DefaultName, string ItemName,
			int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
			{
				Output.Append("TryReadConstruct");
				Output.Append(Tags.Value.ToString());
				Output.Append('<');
				Output.Append(TypeName);
				Output.Append(">(");
				Output.Append(State.Reader);
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));

				if (string.IsNullOrEmpty(ItemName))
					Output.Append(", default, out var _Item) ? _Item : default");
				else
				{
					Output.Append(", ");
					Output.Append(DefaultName ?? "default");
					Output.Append(", out ");
					Output.Append(ItemName);
					Output.Append(')');
				}
			}
			else
			{
				Output.Append(TypeName);
				Output.Append(".TryCreate(");
				Output.Append(State.Reader);

				if (string.IsNullOrEmpty(ItemName))
					Output.Append(", out var _Item) ? _Item : default");
				else
				{
					Output.Append(", out ");
					Output.Append(ItemName);
					Output.Append(')');
				}
			}
		}

		/// <summary>
		/// Exports write logic of a construct to C#
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="State">C# export state.</param>
		/// <param name="MemberOf">Member of statement.</param>
		/// <param name="Index">Item index.</param>
		/// <param name="Tags">How to encode tags.</param>
		internal static void ExportConstructWriteCSharp(StringBuilder Output,
			CSharpExportState State, string MemberOf, int Index, Asn1Tags? Tags)
		{
			if (Tags.HasValue)
			{
				Output.Append("WriteConstruct");
				Output.Append(Tags.Value.ToString());
				Output.Append('(');
				Output.Append(State.Writer);
				Output.Append(", ");
				Output.Append(TagIndexToCSharp(Index));
				Output.Append(", ");
				Output.Append(MemberOf);
				Output.Append(')');
			}
			else
			{
				Output.Append(MemberOf);
				Output.Append(".Write(");
				Output.Append(State.Writer);
				Output.Append(')');
			}
		}

		/// <summary>
		/// Gets the C# name of a type defined in a module. If the type is not accessible
		/// by name in the document being exported (for instance, when exporting types
		/// instantiated from parameterized types defined in other modules), or if types
		/// with the same name are defined in multiple modules, the name is qualified
		/// using the namespace of the module defining the type.
		/// </summary>
		/// <param name="Name">Name of type.</param>
		/// <returns>C# name of type.</returns>
		internal string ToQualifiedCSharp(string Name)
		{
			string s = ToCSharp(Name);
			CSharpExportState State = CSharpExportState.Current;

			if (State?.Document is null || this.Document is null)
				return s;

			if (TryGetReusedClass(State, this, out string Reused))
				return Reused;

			// Types defined in multiple modules, whose namespaces are all referenced
			// by the code being generated, are ambiguous if not qualified.

			if (!State.Settings.ContainsMultipleDefinitions(Name) &&
				(this.Document == State.Document ||
				this.Document.RefersToSameNode(Name, State.Document)))
			{
				return s;
			}

			string[] Fqn = this.Document.GetFullyQualifiedName(State.Settings, Name);

			return Fqn.Length > 1 ? ToCSharp(Fqn) : s;
		}

		internal static string ToCSharp(CSharpExportState State, Asn1Node Node,
			string Identifier)
		{
			if (TryGetReusedClass(State, Node, out string Reused))
				return Reused;
			else if (State?.Settings.ContainsMultipleDefinitions(Identifier) ?? false)
				return ToCSharp(Node.Document.GetFullyQualifiedName(State.Settings, Identifier));
			else if (!(State?.Document is null) &&
				!(Node?.Document is null) &&
				Node.Document != State.Document &&
				!Node.Document.RefersToSameNode(Identifier, State.Document))
			{
				// Nodes defined in other documents (for instance, when instantiating
				// parameterized definitions) may refer to identifiers that are not
				// accessible in the document being exported.

				return ToCSharp(Node.Document.GetFullyQualifiedName(State.Settings, Identifier));
			}
			else
			{
				string s = ToCSharp(Identifier);

				if (Node is Asn1Type &&
					!(Node.Document is null) &&
					!(State?.MemberNames is null) &&
					State.MemberNames.ContainsKey(s))
				{
					// Members of classes being generated hide types with the same name,
					// in expressions.

					string[] Fqn = Node.Document.GetFullyQualifiedName(State.Settings, Identifier);

					if (Fqn.Length > 1)
						s = ToCSharp(Fqn);
				}

				return s;
			}
		}

		/// <summary>
		/// Checks if no class is generated for a type, as it is identical to an older type
		/// identified by the same Object Identifiers, defined in an imported module (or a
		/// module used as a reference). The class of the older type is used instead.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <param name="Node">Node defining the type.</param>
		/// <param name="Reference">Fully qualified C# reference to the class of the older
		/// type, if reused.</param>
		/// <returns>If the class of an older type is used for the type.</returns>
		private static bool TryGetReusedClass(CSharpExportState State, Asn1Node Node,
			out string Reference)
		{
			if (!(State is null) &&
				(Node is Asn1List || Node is Asn1TypeDefinition) &&
				State.Settings.IdentifiableTypes.TryGetReusedClass(Node, out Asn1TypeDefinition TypeDef))
			{
				Reference = ToCSharp(TypeDef.Document.GetFullyQualifiedName(State.Settings,
					TypeDef.Name));
				return true;
			}
			else
			{
				Reference = null;
				return false;
			}
		}

		private static string CheckKeyword(string Identifier)
		{
			switch (Identifier)
			{
				case "abstract":
				case "as":
				case "base":
				case "bool":
				case "break":
				case "byte":
				case "case":
				case "catch":
				case "char":
				case "checked":
				case "class":
				case "const":
				case "continue":
				case "decimal":
				case "default":
				case "delegate":
				case "do":
				case "double":
				case "else":
				case "enum":
				case "event":
				case "explicit":
				case "extern":
				case "false":
				case "finally":
				case "fixed":
				case "float":
				case "for":
				case "foreach":
				case "goto":
				case "if":
				case "implicit":
				case "in":
				case "int":
				case "interface":
				case "internal":
				case "is":
				case "lock":
				case "long":
				case "namespace":
				case "new":
				case "null":
				case "object":
				case "operator":
				case "out":
				case "override":
				case "params":
				case "private":
				case "protected":
				case "public":
				case "readonly":
				case "ref":
				case "return":
				case "sbyte":
				case "sealed":
				case "short":
				case "sizeof":
				case "stackalloc":
				case "static":
				case "string":
				case "struct":
				case "switch":
				case "this":
				case "throw":
				case "true":
				case "try":
				case "typeof":
				case "uint":
				case "ulong":
				case "unchecked":
				case "unsafe":
				case "ushort":
				case "using":
				case "virtual":
				case "void":
				case "add":
				case "alias":
				case "ascending":
				case "async":
				case "await":
				case "by":
				case "descending":
				case "dynamic":
				case "equals":
				case "from":
				case "get":
				case "global":
				case "group":
				case "into":
				case "join":
				case "let":
				case "nameof":
				case "on":
				case "orderby":
				case "partial":
				case "remove":
				case "select":
				case "set":
				case "value":
				case "var":
				case "when":
				case "where":
				case "yield":
				case "volatile":
					return "@" + Identifier;

				default:
					return Identifier;
			}
		}

		internal static string ToCSharp(params string[] Identifier)
		{
			int i, c = Identifier.Length;
			StringBuilder sb = new StringBuilder();

			for (i = 0; i < c; i++)
			{
				if (i > 0)
					sb.Append('.');

				sb.Append(CheckKeyword(Identifier[i]).Replace('-', '_'));
			}

			return sb.ToString();
		}

		/// <summary>
		/// Exports a statement to the Equals method of a generated class, delegating the
		/// comparison to objects of classes derived from the class, as they may know about
		/// components added by newer types. Must follow the check that the object is an
		/// instance of the class.
		///
		/// Only instances of the class itself delegate the comparison. Instances of derived
		/// classes, calling the method of the class, compare the components declared by the
		/// class. (Otherwise instances of derived classes not overriding the method would
		/// delegate the comparison to each other indefinitely.)
		/// </summary>
		/// <param name="Output">C# Output.</param>
		/// <param name="Indent">Indentation</param>
		/// <param name="TypeName">C# name of the class.</param>
		internal static void ExportEqualsDelegationCSharp(StringBuilder Output, int Indent,
			string TypeName)
		{
			JSON.Indent(Output, Indent);
			Output.Append("if (this.GetType() == typeof(");
			Output.Append(TypeName);
			Output.Append(") && Object.GetType() != typeof(");
			Output.Append(TypeName);
			Output.AppendLine(")) return Object.Equals(this);");
		}

		/// <summary>
		/// Tries to get a typed node from the node.
		/// </summary>
		/// <typeparam name="T">Type of node to get.</typeparam>
		/// <param name="Result">Typed result, if successful.</param>
		/// <returns>If a typed node of the specific type could be retrieved.</returns>
		public virtual bool TryGetType<T>(out T Result)
			where T : class
		{
			if (this is T Typed)
			{
				Result = Typed;
				return true;
			}

			Result = null;
			return false;
		}

		/// <summary>
		/// Gets the components associated with the node.
		/// </summary>
		/// <returns>Array of components.</returns>
		public virtual Asn1Node[] GetComponents() => new Asn1Node[] { this };
	}
}
