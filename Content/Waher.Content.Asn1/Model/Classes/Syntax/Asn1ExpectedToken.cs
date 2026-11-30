using System.Collections.Generic;
using Waher.Content.Asn1.Exceptions;

namespace Waher.Content.Asn1.Model.Classes.Syntax
{
	/// <summary>
	/// Defines an expected token in a syntax declaration.
	/// </summary>
	public class Asn1ExpectedToken : Asn1SyntaxNode
	{
		private readonly string token;

		/// <summary>
		/// Defines an expected token in a syntax declaration.
		/// </summary>
		/// <param name="Token">Token</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1ExpectedToken(string Token, Asn1Document Document)
			: base(Document)
		{
			this.token = Token;
		}

		/// <summary>
		/// Expected token.
		/// </summary>
		public string Token => this.token;

		/// <inheritdoc/>
		public override string ToString() => this.token;

		/// <summary>
		/// If the syntax node matches the current position.
		/// </summary>
		/// <param name="Properties">Properties parsed.</param>
		/// <param name="DefaultTags">How tags are encoded by default.</param>
		/// <returns>If the node matches the current position.</returns>
		public override bool MatchesNext(Dictionary<string, Asn1Node> Properties,
			Asn1Tags? DefaultTags)
		{
			if (this.Document.PeekNextToken() == this.token)
			{
				this.Document.pos += this.token.Length;
				return true;
			}
			else
				return false;
		}

		/// <summary>
		/// Gets a syntax error exception object.
		/// </summary>
		/// <returns>Exception object.</returns>
		public override Asn1SyntaxException GetException()
		{
			return this.Document.SyntaxError("Expected " + this.token);
		}
	}
}
