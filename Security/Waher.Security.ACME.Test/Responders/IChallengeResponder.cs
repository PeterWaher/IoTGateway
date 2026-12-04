using System.Threading.Tasks;

namespace Waher.Security.ACME.Test.Responders
{
	/// <summary>
	/// Interface for objects that publish responses to ACME challenges, so that the ACME server
	/// can validate control of identifiers, without the unit tests having to publish a web server
	/// or DNS server of their own.
	/// </summary>
	internal interface IChallengeResponder
	{
		/// <summary>
		/// Publishes the response to one of the challenges of an authorization.
		/// </summary>
		/// <param name="Authorization">Authorization.</param>
		/// <returns>Challenge whose response has been published, and that can be acknowledged,
		/// or null, if the authorization has no challenge the responder can respond to.</returns>
		Task<AcmeChallenge> Publish(AcmeAuthorization Authorization);

		/// <summary>
		/// Removes published responses.
		/// </summary>
		Task Clear();
	}
}
