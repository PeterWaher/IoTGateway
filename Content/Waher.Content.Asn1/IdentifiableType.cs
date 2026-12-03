using System.Formats.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Abstract base class for identifiable types.
	/// </summary>
	public abstract class IdentifiableType : IIdentifiableType
	{
		/// <summary>
		/// How well the type supports an Object Identifier
		/// </summary>
		/// <param name="Oid">Object Identifier</param>
		/// <returns>How well the type supports the Object Identifier</returns>
		public abstract Grade Supports(ObjectId Oid);

		/// <summary>
		/// Creates a new object instance of the same type, and decodes its associated
		/// ASN.1 encoded data.
		/// </summary>
		/// <param name="Reader">ASN.1 reader</param>
		/// <returns>New object instance with decoded information.</returns>
		public abstract IIdentifiableType CreateInstance(AsnReader Reader);

		/// <summary>
		/// Creates an identifiable type, given its Object Identifier
		/// </summary>
		/// <typeparam name="T">Expected base type</typeparam>
		/// <param name="Oid"></param>
		/// <param name="Reader"></param>
		/// <returns></returns>
		public static T Create<T>(ObjectId Oid, AsnReader Reader)
			where T : IIdentifiableType
		{
			T Type = Types.FindBest<T, ObjectId>(Oid);
			return (T)Type.CreateInstance(Reader);
		}
	}
}
