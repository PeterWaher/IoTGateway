using System;
using System.Collections.Generic;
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
		/// <see cref="Types"/>. (See <see cref="FindBest{T}(ObjectId)"/>.)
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
			T Type = FindBest<T>(Oid);
			if (Type == null)
				return default;

			return (T)Type.CreateInstance(Reader);
		}

		/// <summary>
		/// Finds the type best supporting an Object Identifier, among the types implementing
		/// <typeparamref name="T"/>, in the inventory of types maintained by
		/// <see cref="Types"/>.
		/// </summary>
		/// <remarks>
		/// Candidates are instantiated when searched. Only types with a public parameterless
		/// constructor are therefore considered. (See <see cref="GetInstantiableTypes(Type)"/>.)
		/// Types requiring arguments to be created, such as algorithms created with keys or
		/// parameters, can implement <see cref="IIdentifiableType"/>, but are not found by
		/// Object Identifier.
		/// </remarks>
		/// <typeparam name="T">Expected base type</typeparam>
		/// <param name="Oid">Object Identifier.</param>
		/// <returns>New instance of the type best supporting the Object Identifier, or the
		/// default value of <typeparamref name="T"/> (null), if no type supporting the Object
		/// Identifier was found, or if the inventory of types has not been initialized.</returns>
		public static T FindBest<T>(ObjectId Oid)
			where T : IIdentifiableType
		{
			if (Oid is null || !Types.IsInitialized)
				return default;

			return Types.FindBest<T, ObjectId>(Oid, GetInstantiableTypes(typeof(T)));
		}

		/// <summary>
		/// Gets the types implementing an interface, in the inventory of types maintained by
		/// <see cref="Types"/>, that have a public parameterless constructor, and can
		/// therefore be instantiated when searched.
		/// </summary>
		/// <remarks>
		/// <see cref="Types"/> creates other types using the first constructor it finds,
		/// creating missing arguments the same way. Such types are not searched, as creating
		/// them can have unintended effects, or never end.
		/// </remarks>
		/// <param name="Interface">Interface.</param>
		/// <returns>Types that can be instantiated.</returns>
		public static Type[] GetInstantiableTypes(Type Interface)
		{
			Type[] Candidates = Types.GetTypesImplementingInterface(Interface);
			int i, c = Candidates.Length;

			for (i = 0; i < c; i++)
			{
				if (Types.GetDefaultConstructor(Candidates[i]) is null)
					break;
			}

			if (i == c)
				return Candidates;

			List<Type> Result = new List<Type>();

			foreach (Type Candidate in Candidates)
			{
				if (!(Types.GetDefaultConstructor(Candidate) is null))
					Result.Add(Candidate);
			}

			return Result.ToArray();
		}
	}
}
