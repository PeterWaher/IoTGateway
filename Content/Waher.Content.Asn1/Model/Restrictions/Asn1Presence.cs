namespace Waher.Content.Asn1.Model.Restrictions
{
	/// <summary>
	/// Presence constraint on a component (X.680, §51.8).
	/// </summary>
	public enum Asn1Presence
	{
		/// <summary>
		/// No presence constraint.
		/// </summary>
		Unspecified,

		/// <summary>
		/// Component must be present.
		/// </summary>
		Present,

		/// <summary>
		/// Component must be absent.
		/// </summary>
		Absent,

		/// <summary>
		/// Component may be present or absent.
		/// </summary>
		Optional
	}
}
