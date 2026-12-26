using System;
using System.Globalization;
using System.Text;
using Waher.Runtime.Inventory;

namespace Waher.Content.Json.ValueTypes
{
	/// <summary>
	/// Encodes <see cref="double"/> values.
	/// </summary>
	public class DoubleEncoder : IJsonEncoder
	{
		/// <summary>
		/// Encodes <see cref="double"/> values.
		/// </summary>
		public DoubleEncoder()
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
			double Value = (double)Object;

			if (double.IsNaN(Value) || double.IsInfinity(Value))
			{
				Json.Append("null");    // Cannot be represented in JSON.
				return;
			}

			string s = Value.ToString(CultureInfo.InvariantCulture);

			Json.Append(s);

			if (s.IndexOf('.') < 0 && s.IndexOf('E') < 0)
				Json.Append(".0");
		}

		/// <summary>
		/// How well the JSON encoder encodes objects of type <paramref name="ObjectType"/>.
		/// </summary>
		/// <param name="ObjectType">Type of object to encode.</param>
		/// <returns>How well objects of the given type are encoded.</returns>
		public Grade Supports(Type ObjectType)
		{
			return ObjectType == typeof(double) ? Grade.Excellent : Grade.NotAtAll;
		}
	}
}
