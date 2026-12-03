using System.Formats.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Interface for identifiable types
	/// </summary>
	public interface IIdentifiableType : IProcessingSupport<ObjectId>
	{
		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated
		/// ASN.1 encoded data.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>New object instance with decoded information.</returns>
		IIdentifiableType CreateInstance(AsnReader Reader);
	}
}
