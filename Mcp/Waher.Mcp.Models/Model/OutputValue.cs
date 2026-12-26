using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Reflection;
using System.Xml;
using Waher.Content;
using Waher.Content.Xml;
using Waher.Persistence;
using Waher.Persistence.Serialization;
using Waher.Runtime.Collections;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Objects.Matrices;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Converts values calculated by script to values that can be returned to clients as JSON.
	/// </summary>
	internal static class OutputValue
	{
		/// <summary>
		/// Gets the value contained in a script element.
		/// </summary>
		/// <param name="Value">Value, or script element containing a value.</param>
		/// <returns>Value</returns>
		public static object? Unwrap(object? Value)
		{
			while (Value is IElement Element)
			{
				object? Contained = Element.AssociatedObjectValue;
				if (ReferenceEquals(Contained, Value))
					break;

				Value = Contained;
			}

			return Value;
		}

		/// <summary>
		/// Converts a value to strings, numbers, Boolean values, null, arrays of values, and
		/// dictionaries of values. Timestamps are converted to strings.
		/// </summary>
		/// <param name="Value">Value to convert.</param>
		/// <returns>Converted value.</returns>
		public static object? Normalize(object? Value)
		{
			return Normalize(Value, 0);
		}

		private static object? Normalize(object? Value, int Level)
		{
			if (Level > Expression.MaxNestingDepth)
				throw new Exception("The output contains too many nested objects.");

			Value = Unwrap(Value);

			if (Value is null || TryGetSimple(Value, out Value))
				return Value;

			if (TryGetProperties(Value!, out Dictionary<string, object?>? Properties))
			{
				Dictionary<string, object?> Result = new Dictionary<string, object?>();

				foreach (KeyValuePair<string, object?> P in Properties!)
					Result[P.Key] = Normalize(P.Value, Level + 1);

				return Result;
			}

			if (!IsCollection(Value!))
			{
				throw new Exception("Objects of type " + Value!.GetType().FullName +
					" can only be returned if the properties to return are defined in the output.");
			}

			ChunkedList<object?> Items = new ChunkedList<object?>();

			foreach (object? Item in GetItems(Value))
				Items.Add(Normalize(Item, Level + 1));

			return Items.ToArray();
		}

		/// <summary>
		/// Converts a value to a string. Objects and collections are converted to JSON.
		/// </summary>
		/// <param name="Value">Value to convert.</param>
		/// <returns>String representation.</returns>
		public static string ToText(object? Value)
		{
			Value = Normalize(Value);

			if (Value is null)
				return string.Empty;
			else if (Value is string s)
				return s;
			else
				return JSON.Encode(Value, false);
		}

		/// <summary>
		/// Encodes a timestamp as a string, in UTC.
		/// </summary>
		/// <param name="Timestamp">Timestamp. If the time zone is not known, local time is 
		/// assumed.</param>
		/// <returns>String representation, or null if the timestamp is not set.</returns>
		public static string? ToText(DateTime Timestamp)
		{
			if (Timestamp == DateTime.MinValue)
				return null;
			else
				return XML.Encode(Timestamp.ToUniversalTime());
		}

		/// <summary>
		/// Converts a value to a string, number, Boolean value or null, if it represents one 
		/// value.
		/// </summary>
		/// <param name="Value">Value to convert.</param>
		/// <param name="Simple">Converted value, or the original value, if not converted.</param>
		/// <returns>If the value represents one value.</returns>
		private static bool TryGetSimple(object Value, out object? Simple)
		{
			Simple = Value;

			if (Value is string || Value is bool)
				return true;

			if (Value is DateTime TP)
				Simple = ToText(TP);
			else if (Value is DateTimeOffset TPO)
				Simple = ToText(TPO.UtcDateTime);
			else if (Value is Uri Uri)
				Simple = Uri.OriginalString;
			else if (Value is byte[] Bin)
				Simple = Convert.ToBase64String(Bin);
			else if (Value is XmlNode Xml)
				Simple = Xml.OuterXml;
			else if (Value is Enum || Value is CaseInsensitiveString)
				Simple = Value.ToString();
			else if (ModelNumber.TryGetInteger(Value, out BigInteger i))
				Simple = ModelNumber.ToJson(i);
			else if (Value is double || Value is float)
				Simple = ModelNumber.TryGetDouble(Value, out double d) ? (object)d : null;
			else if (Value is decimal)
				return true;
			else if (Value is IElement Element)
			{
				if (!Element.IsScalar)
					return false;

				Simple = Value.ToString();
			}
			else if (Value.GetType().IsValueType)
				Simple = Value.ToString();
			else
				return false;

			return true;
		}

		private static bool TryGetProperties(object Value, out Dictionary<string, object?>? Properties)
		{
			Properties = null;

			// Database objects can contain information not meant for clients. The properties to 
			// return have to be defined in the output.

			if (Value is GenericObject)
				return false;

			if (Value is IEnumerable<KeyValuePair<string, IElement>> Elements)
			{
				Properties = new Dictionary<string, object?>();

				foreach (KeyValuePair<string, IElement> P in Elements)
					Properties[P.Key] = P.Value;
			}
			else if (Value is IEnumerable<KeyValuePair<string, object?>> Objects)
			{
				Properties = new Dictionary<string, object?>();

				foreach (KeyValuePair<string, object?> P in Objects)
					Properties[P.Key] = P.Value;
			}
			else if (Value is IDictionary Dictionary)
			{
				Properties = new Dictionary<string, object?>();

				foreach (DictionaryEntry P in Dictionary)
					Properties[P.Key.ToString() ?? string.Empty] = P.Value;
			}

			return !(Properties is null);
		}

		private static bool IsCollection(object Value)
		{
			return Value is IVector || (Value is IEnumerable && !(Value is GenericObject));
		}

		/// <summary>
		/// Gets the items of a collection.
		/// </summary>
		/// <param name="Value">Collection of items, or a single item.</param>
		/// <returns>Items of the collection. A value that is not a collection is returned as 
		/// one item. Rows of matrices with names for the columns are returned as objects.</returns>
		public static ChunkedList<object?> GetItems(object? Value)
		{
			ChunkedList<object?> Result = new ChunkedList<object?>();

			Value = Unwrap(Value);

			if (Value is null)
				return Result;

			if (Value is ObjectMatrix Matrix && Matrix.HasColumnNames)
			{
				string[] Names = Matrix.ColumnNames;
				int Row, Column;

				for (Row = 0; Row < Matrix.Rows; Row++)
				{
					Dictionary<string, object?> Item = new Dictionary<string, object?>();

					for (Column = 0; Column < Matrix.Columns; Column++)
						Item[Names[Column]] = Matrix.GetElement(Column, Row);

					Result.Add(Item);
				}
			}
			else if (Value is IVector Vector)
			{
				foreach (IElement Element in Vector.VectorElements)
					Result.Add(Element);
			}
			else if (Value is IEnumerable Items && IsCollection(Value) && !(Value is string) &&
				!(Value is byte[]) && !(Value is CaseInsensitiveString) && !(Value is XmlNode) &&
				!TryGetProperties(Value, out _))
			{
				foreach (object? Item in Items)
					Result.Add(Item);
			}
			else
				Result.Add(Value);

			return Result;
		}

		/// <summary>
		/// Tries to get a member of an object.
		/// </summary>
		/// <param name="Object">Object</param>
		/// <param name="Name">Name of member.</param>
		/// <param name="Value">Value of member.</param>
		/// <returns>If the object has a public member with the given name.</returns>
		public static bool TryGetMember(object Object, string Name, out object? Value)
		{
			if (TryGetProperties(Object, out Dictionary<string, object?>? Properties))
				return Properties!.TryGetValue(Name, out Value);

			if (Object is GenericObject GenericObject && GenericObject.TryGetFieldValue(Name, out Value))
				return true;

			Type T = Object.GetType();
			PropertyInfo? Property = T.GetRuntimeProperty(Name);

			if (!(Property is null) &&
				(Property.GetMethod?.IsPublic ?? false) &&
				Property.GetIndexParameters().Length == 0)
			{
				Value = Property.GetValue(Object);
				return true;
			}

			FieldInfo? Field = T.GetRuntimeField(Name);

			if (Field?.IsPublic ?? false)
			{
				Value = Field.GetValue(Object);
				return true;
			}

			Value = null;
			return false;
		}
	}
}
