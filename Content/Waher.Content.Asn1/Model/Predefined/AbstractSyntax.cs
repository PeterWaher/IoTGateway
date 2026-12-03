using System;
using Waher.Content.Asn1.Model.Classes;
using Waher.Content.Asn1.Model.Classes.Syntax;
using Waher.Content.Asn1.Model.Types;

namespace Waher.Content.Asn1.Model.Predefined
{
	/// <summary>
	/// Predefined ABSTRACT-SYNTAX class definition, defined in X.681, Annex B
	/// </summary>
	public class AbstractSyntax : Asn1ClassDefinition
	{
		/// <summary>
		/// ABSTRACT-SYNTAX
		/// </summary>
		public const string Identifier = "ABSTRACT-SYNTAX";

		/// <summary>
		/// Predefined ABSTRACT-SYNTAX class definition, defined in X.681, Annex B
		/// </summary>
		public AbstractSyntax(Asn1Document Document)
			: base(Identifier,
				Array.Empty<Asn1TypeDeclaration>(), null,
				new Asn1PropertyDefinition[]
				{
					new Asn1PropertyDefinition("id", new Asn1ObjectIdentifier(false, Document) { Unique = true }, Document),
					new Asn1PropertyDefinition("Type", new Asn1Any(Document), Document),
					new Asn1PropertyDefinition("property", new Asn1BitString(Document), Document)
				}, Document)
		{
			this.Syntax = new Asn1SyntaxNode[]
			{
				new Asn1ExpectedToken("{", Document),
				new Asn1PropertyReference("Type", Document),
				new Asn1ExpectedToken("IDENTIFIED", Document),
				new Asn1ExpectedToken("BY", Document),
				new Asn1PropertyReference("id", Document),
				new Asn1OptionalSyntaxGroup(new Asn1SyntaxNode[]
				{
					new Asn1ExpectedToken("HAS", Document),
					new Asn1ExpectedToken("PROPERTY", Document),
					new Asn1PropertyReference("property", Document)
				}, Document),
				new Asn1ExpectedToken("}", Document)
			};
		}
	}
}
