namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// Constraint on a named component, as part of a WITH COMPONENTS constraint
	/// (X.680, §51.8).
	/// </summary>
	public class Asn1NamedConstraint : Asn1Node
	{
		private readonly string identifier;
		private readonly Asn1Restriction restriction;
		private readonly Asn1Presence presence;

		/// <summary>
		/// Constraint on a named component, as part of a WITH COMPONENTS constraint
		/// (X.680, §51.8).
		/// </summary>
		/// <param name="Identifier">Identifier of component.</param>
		/// <param name="Restriction">Optional value constraint.</param>
		/// <param name="Presence">Presence constraint.</param>
		/// <param name="Document">ASN.1 document hosting the node.</param>
		public Asn1NamedConstraint(string Identifier, Asn1Restriction Restriction,
			Asn1Presence Presence, Asn1Document Document)
			: base(Document)
		{
			this.identifier = Identifier;
			this.restriction = Restriction;
			this.presence = Presence;

			this.SetAsChild(this.restriction);
		}

		/// <summary>
		/// Identifier of component.
		/// </summary>
		public string Identifier => this.identifier;

		/// <summary>
		/// Optional value constraint.
		/// </summary>
		public Asn1Restriction Restriction => this.restriction;

		/// <summary>
		/// Presence constraint.
		/// </summary>
		public Asn1Presence Presence => this.presence;

		/// <inheritdoc/>
		public override string ToString()
		{
			if (this.presence == Asn1Presence.Unspecified)
				return this.identifier;
			else
				return this.identifier + " " + this.presence.ToString().ToUpper();
		}
	}
}
