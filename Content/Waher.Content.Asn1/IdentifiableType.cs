using System.Formats.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Content.Asn1
{
	/// <summary>
	/// Abstract base class for identifiable types.
	/// </summary>
	public abstract class IdentifiableType : Construct, IIdentifiableType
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
		/// Creates an identifiable type, given its Object Identifier. The type best
		/// supporting the Object Identifier is selected, among the types implementing
		/// <typeparamref name="T"/>, in the inventory of types maintained by
		/// <see cref="Types"/>.
		/// </summary>
		/// <typeparam name="T">Expected base type</typeparam>
		/// <param name="Oid">Object Identifier.</param>
		/// <param name="Reader">ASN.1 reader, positioned at the encoded value.</param>
		/// <returns>Object instance with decoded information, or the default value of
		/// <typeparamref name="T"/> (null), if no type supporting the Object Identifier
		/// was found, or if the inventory of types has not been initialized.</returns>
		public static T Create<T>(ObjectId Oid, AsnReader Reader)
			where T : IIdentifiableType
		{
			if (Oid is null || !Types.IsInitialized)
				return default;

			T Type = Types.FindBest<T, ObjectId>(Oid);
			if (Type == null)
				return default;

			return (T)Type.CreateInstance(Reader);
		}
	}
}
