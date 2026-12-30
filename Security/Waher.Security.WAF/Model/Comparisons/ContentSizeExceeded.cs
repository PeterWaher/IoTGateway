using System.Threading.Tasks;
using System.Xml;
using Waher.Networking.HTTP.Interfaces;

namespace Waher.Security.WAF.Model.Comparisons
{
	/// <summary>
	/// Checks if the content size of the current request exceeds a limit.
	/// </summary>
	public class ContentSizeExceeded : LimitComparison
	{
		/// <summary>
		/// Checks if the content size of the current request exceeds a limit.
		/// </summary>
		public ContentSizeExceeded()
			: base()
		{
		}

		/// <summary>
		/// Checks if the content size of the current request exceeds a limit.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		/// <param name="Parent">Parent node.</param>
		/// <param name="Document">Document hosting the Web Application Firewall action.</param>
		public ContentSizeExceeded(XmlElement Xml, WafAction Parent, WebApplicationFirewall Document)
			: base(Xml, Parent, Document)
		{
		}

		/// <summary>
		/// XML Local Name for the XML element defining the action.
		/// </summary>
		public override string LocalName => nameof(ContentSizeExceeded);

		/// <summary>
		/// Creates a WAF action from its XML definition.
		/// </summary>
		/// <param name="Xml">XML definition.</param>
		/// <param name="Parent">Parent node.</param>
		/// <param name="Document">Document hosting the Web Application Firewall action.</param>
		/// <returns>Created action object.</returns>
		public override WafAction Create(XmlElement Xml, WafAction Parent, WebApplicationFirewall Document) => new ContentSizeExceeded(Xml, Parent, Document);

		/// <summary>
		/// Reviews the processing state, and returns a WAF result, if any.
		/// </summary>
		/// <param name="State">Current state.</param>
		/// <returns>Result to return, if any.</returns>
		public override Task<WafResult?> Review(ProcessingState State)
		{
			long Size = State.Request.ContentSize;	// Includes content the server has refused to store.

			if (Size > 0 || State.Request.HasData)
				return this.Review(State, Size);
			else
				return Task.FromResult<WafResult?>(null);
		}
	}
}
