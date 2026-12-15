using System;
using System.Collections.Generic;
using Waher.Content.Asn1;
using Waher.Runtime.Inventory;

namespace Waher.Security.PKCS
{
	/// <summary>
	/// Contains static functions used by different algorithms.
	/// </summary>
	public static class Primitives
	{
		/// <summary>
		/// Finds the algorithm best supporting an Object Identifier, among the types
		/// implementing an interface, in the inventory of types maintained by
		/// <see cref="Types"/>. Algorithms not supported by the operating system are not
		/// found.
		/// </summary>
		/// <remarks>
		/// Candidates are instantiated when searched. Only types with a public parameterless
		/// constructor are therefore considered. Types implementing the interface, that
		/// require parameters to be created, can be used directly, but are not found by Object
		/// Identifier. (See <see cref="IdentifiableType.FindBest{T}(ObjectId)"/>.)
		/// </remarks>
		/// <typeparam name="T">Interface implemented by the algorithms.</typeparam>
		/// <param name="AlgorithmOID">Object Identity of the algorithm.</param>
		/// <param name="Algorithm">Algorithm, if found.</param>
		/// <returns>If an algorithm was found. No algorithm is found if the inventory of types
		/// has not been initialized.</returns>
		public static bool TryFindAlgorithm<T>(ObjectId AlgorithmOID, out T Algorithm)
			where T : class, IIdentifiableType
		{
			Algorithm = IdentifiableType.FindBest<T>(AlgorithmOID);
			return !(Algorithm is null);
		}

		/// <summary>
		/// Concatenates a series of octet strings.
		/// </summary>
		/// <param name="OctetStrings">Octet strings to concatenate.</param>
		/// <returns>Concatenated octet string.</returns>
		public static byte[] CONCAT(params byte[][] OctetStrings)
		{
			int c = 0;

			foreach (byte[] A in OctetStrings)
				c += A.Length;

			byte[] Result = new byte[c];
			int i = 0;

			foreach (byte[] A in OctetStrings)
			{
				c = A.Length;
				Buffer.BlockCopy(A, 0, Result, i, c);
				i += c;
			}

			return Result;
		}
	}
}
