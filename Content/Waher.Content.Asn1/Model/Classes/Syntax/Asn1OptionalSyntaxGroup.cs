using System.Collections.Generic;
using Waher.Content.Asn1.Exceptions;

namespace Waher.Content.Asn1.Model.Classes.Syntax
{
	/// <summary>
	/// Optional syntax group
	/// </summary>
	public class Asn1OptionalSyntaxGroup : Asn1SyntaxNode 
	{
		private readonly Asn1SyntaxNode[] syntax;

		/// <summary>
		/// Optional syntax group
		/// </summary>
		/// <param name="Syntax">Optional syntax.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1OptionalSyntaxGroup(Asn1SyntaxNode[] Syntax, Asn1Document Document)
			: base(Document)
		{
			this.syntax = Syntax;
		}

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
			Dictionary<string, Asn1Node> Properties2 = new Dictionary<string, Asn1Node>();
			int Bak = Document.pos;

			foreach (Asn1SyntaxNode SyntaxNode in this.syntax)
			{
				if (!SyntaxNode.MatchesNext(Document, Properties2, DefaultTags))
				{
					Document.pos = Bak;
					return true;
				}
			}

			foreach (KeyValuePair<string, Asn1Node> P in Properties2)
				Properties[P.Key] = P.Value;

			return true;
		}

		/// <summary>
		/// Gets a syntax error exception object.
		/// </summary>
		/// <param name="Document">ASN.1 document being parsed.</param>
		/// <returns>Exception object.</returns>
		public override Asn1SyntaxException GetException(Asn1Document Document)
		{
			foreach (Asn1SyntaxNode SyntaxNode in this.syntax)
				return SyntaxNode.GetException(Document);

			return Document.SyntaxError("Optional syntax empty.");
		}
	}
}
