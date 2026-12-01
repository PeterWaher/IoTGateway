using System.Collections.Generic;
using Waher.Content.Asn1.Exceptions;
using Waher.Content.Asn1.Model.Values;

namespace Waher.Content.Asn1.Model.Classes.Syntax
{
	/// <summary>
	/// Defines an reference to a class property.
	/// </summary>
	public class Asn1PropertyReference : Asn1SyntaxNode
	{
		private readonly string property;
		private readonly bool isTypeReference;
		private readonly Asn1ClassDefinition @class;

		/// <summary>
		/// Defines an reference to a class property.
		/// </summary>
		/// <param name="Property">Property</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1PropertyReference(string Property, Asn1Document Document)
			: this(Property, null, Document)
		{
		}

		/// <summary>
		/// Defines an reference to a class property.
		/// </summary>
		/// <param name="Property">Property</param>
		/// <param name="Class">Class definition defining the property.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1PropertyReference(string Property, Asn1ClassDefinition Class,
			Asn1Document Document)
			: base(Document)
		{
			this.property = Property;
			this.@class = Class;
			this.isTypeReference = char.IsUpper(Property[0]);
		}

		/// <summary>
		/// Expected token.
		/// </summary>
		public string Property => this.property;

		/// <summary>
		/// If the reference is a type reference.
		/// </summary>
		public bool IsTypeReference => this.isTypeReference;

		/// <inheritdoc/>
		public override string ToString() => this.property;

		/// <summary>
		/// If the syntax node matches the current position.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed. Classes can be defined
		/// in other documents.</param>
		/// <param name="Properties">Properties parsed.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>If the node matches the current position.</returns>
		public override bool MatchesNext(Asn1Document Document,
			Dictionary<string, Asn1Node> Properties, Asn1Tags? DefaultTags)
		{
			if (this.isTypeReference)
			{
				Asn1PropertyDefinition Property = null;
				Asn1ClassDefinition Class = null;

				if (this.@class is null ?
					Document.PeekNextToken() == "{" :
					this.@class.TryGetProperty(this.property, out Property) &&
					Property.IsObjectSetField(out Class))
				{
					Properties[this.property] = new Asn1PropertyValue(this.property,
						Document.ParseClassSetValue(Class), Document);
				}
				else if (!(Property is null) &&
					Property.IsValueSetField &&
					Document.PeekNextToken() == "{")
				{
					Properties[this.property] = new Asn1PropertyValue(this.property,
						Document.ParseValueSet(), Document);
				}
				else
				{
					Asn1Type Type = Document.ParseType(this.property, false, DefaultTags, false);
					Properties[this.property] = new Asn1PropertyTypeReference(this.property, 
						Type, Document);
				}
			}
			else
			{
				Asn1Value Value = Document.ParseValue();

				if (Value is Asn1ValueReference ValueRef &&
					Document.PeekNextToken() == ".")
				{
					Document.pos++;
					Document.AssertNextToken("&");

					string PropertyName = Document.ParseIdentifier();

					Properties[this.property] = new Asn1PropertyValueReference(this.property,
						ValueRef.Identifier, PropertyName, Document);
				}
				else
				{
					Properties[this.property] = new Asn1PropertyValue(this.property,
						Value, Document);
				}
			}

			return true;
		}

		/// <summary>
		/// Gets a syntax error exception object.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed.</param>
		/// <returns>Exception object.</returns>
		public override Asn1SyntaxException GetException(Asn1Document Document)
		{
			return Document.SyntaxError("Expected value for property: " + this.property);
		}

	}
}
