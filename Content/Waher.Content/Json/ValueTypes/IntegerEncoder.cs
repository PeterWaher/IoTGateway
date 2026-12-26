using System;
using System.Globalization;
using System.Text;
using Waher.Runtime.Inventory;

namespace Waher.Content.Json.ValueTypes
{
	/// <summary>
	/// Encodes <see cref="double"/> values.
	/// </summary>
	public class IntegerEncoder : IJsonEncoder
	{
		/// <summary>
		/// Encodes <see cref="double"/> values.
		/// </summary>
		public IntegerEncoder()
		{
		}

		/// <summary>
		/// Encodes the <paramref name="Object"/> to JSON.
		/// </summary>
		/// <param name="Object">Object to encode.</param>
		/// <param name="Indent">Any indentation to apply.</param>
		/// <param name="Json">JSON output.</param>
		public void Encode(object Object, int? Indent, StringBuilder Json)
		{
			Json.Append(Convert.ToString(Object, CultureInfo.InvariantCulture));
		}

		/// <summary>
		/// How well the JSON encoder encodes objects of type <paramref name="ObjectType"/>.
		/// </summary>
		/// <param name="ObjectType">Type of object to encode.</param>
		/// <returns>How well objects of the given type are encoded.</returns>
		public Grade Supports(Type ObjectType)
		{
			return 
				ObjectType == typeof(int) || 
				ObjectType == typeof(long) || 
				ObjectType == typeof(short) || 
				ObjectType == typeof(byte) ||
				ObjectType == typeof(uint) || 
				ObjectType == typeof(ulong) || 
				ObjectType == typeof(ushort) || 
				ObjectType == typeof(sbyte) ? Grade.Excellent : Grade.NotAtAll;
		}
	}
}
