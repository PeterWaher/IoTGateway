namespace Waher.Content.Asn1.Model.Types
{
	/// <summary>
	/// References the components of a complex type.
	/// </summary>
	public class Asn1ComponentsOf : Asn1Type
	{
		private readonly string identifier;

		/// <summary>
		/// References the components of a complex type.
		/// </summary>
		/// <param name="Identifier">Identifier</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ComponentsOf(string Identifier, Asn1Document Document)
			: base(Document)
		{
			this.identifier = Identifier;
		}

		/// <summary>
		/// Identifier
		/// </summary>
		public string Identifier => this.identifier;

		/// <inheritdoc/>
		public override string ToString()
		{
			return "Components of: " + this.identifier;
		}

		/// <summary>
		/// Gets the components associated with the node.
		/// </summary>
		/// <returns>Array of components.</returns>
		public override Asn1Node[] GetComponents()
		{
			Asn1Document Document = this.Document;
			string Identifier = this.identifier;
			int Depth = 0;

			while (Depth++ < 16 &&
				Document.TryGetNamedNode(Identifier, out Asn1TypeDefinition TypeDef) &&
				!(TypeDef.Parser is null))
			{
				// The type is parsed again, so that the components included belong to
				// the type including them. (Types defined by the components are
				// generated as part of the class generated for the including type.)

				Asn1Type Type = TypeDef.Parser(TypeDef.Name, true);

				if (Type is Asn1TypeReference Reference)
				{
					Document = Reference.Document;
					Identifier = Reference.Identifier;
				}
				else if (Type is Asn1ComplexType ComplexType)
				{
					Asn1Node[] Components = ComplexType.GetComponents();

					if (!(this.Parent is null))
					{
						foreach (Asn1Node Component in Components)
							Component.SetParentNode(this.Parent);
					}

					return Components;
				}
				else
					break;
			}

			if (!this.Document.TryGetNamedNode(this.identifier, out Asn1ComplexType Type2))
				throw this.Document.SyntaxError("Did not find complex type named " + this.identifier);

			return Type2.GetComponents();
		}
	}
}
