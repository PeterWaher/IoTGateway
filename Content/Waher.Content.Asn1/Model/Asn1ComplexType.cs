namespace Waher.Content.Asn1.Model
{
	/// <summary>
	/// Abstract base class for complex types.
	/// </summary>
	public abstract class Asn1ComplexType : Asn1Type
	{
		private readonly bool typeDef;
		private string name;

		/// <summary>
		/// Abstract base class for complex types.
		/// </summary>
		/// <param name="Name">Optional field or type name.</param>
		/// <param name="TypeDef">If construct is part of a type definition.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ComplexType(string Name, bool TypeDef, Asn1Document Document)
			: base(Document)
		{
			this.name = Name;
			this.typeDef = TypeDef;
		}

		/// <summary>
		/// Optional field or type name.
		/// </summary>
		public string Name
		{
			get => this.name;
			internal set => this.name = value;
		}

		/// <summary>
		/// If construct is part of a type definition.
		/// </summary>
		public bool TypeDefinition => this.typeDef;

		/// <summary>
		/// Gets the C# name of the class generated for the type, as referenced from
		/// generated code.
		/// </summary>
		/// <param name="State">C# export state.</param>
		/// <param name="InlineSuffix">Suffix appended to the field name, if the type is
		/// an inline type (i.e. not part of a type definition).</param>
		/// <returns>C# type name.</returns>
		internal string ToCSharpTypeName(CSharpExportState State, string InlineSuffix)
		{
			if (this.typeDef)
				return ToCSharp(State, this, this.name);
			else
			{
				// Inline types are generated as nested classes, named after the fields
				// defining them, and are only referenced from the classes in which they
				// are nested, or from the nested classes themselves. Field names are not
				// references to definitions, and must not be qualified, even if they
				// coincide with identifiers defined in other documents (for instance,
				// when parameterized types defined in other documents are instantiated).

				return ToCSharp(this.name) + InlineSuffix;
			}
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			return this.name;
		}

		/// <summary>
		/// Gets the components associated with the node.
		/// </summary>
		/// <returns>Array of components.</returns>
		public abstract override Asn1Node[] GetComponents();

	}
}
