using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Waher.Runtime.Collections;
using Waher.Runtime.Text;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Objects.Matrices;
using Waher.Script.Operators.Matrices;

namespace Waher.Content.Xml
{
	/// <summary>
	/// Helps with common XML-related tasks.
	/// </summary>
	public static class XML
	{
		#region Encoding

		/// <summary>
		/// Encodes a string for use in XML.
		/// </summary>
		/// <param name="s">String</param>
		/// <returns>XML-encoded string.</returns>
		public static string Encode(string s)
		{
			return CommonTypes.Escape(s, specialCharacters, specialCharacterEncodings);
		}

		private static readonly char[] specialCharacters = new char[]
		{
			'<',
			'>',
			'&',
			'"',
			'\'',
			'\x00',
			'\x01',
			'\x02',
			'\x03',
			'\x04',
			'\x05',
			'\x06',
			'\x07',
			'\x08',
			//'\x09',
			//'\x0a',
			'\x0b',
			'\x0c',
			//'\x0d',
			'\x0e',
			'\x0f',
			'\x10',
			'\x11',
			'\x12',
			'\x13',
			'\x14',
			'\x15',
			'\x16',
			'\x17',
			'\x18',
			'\x19',
			'\x1a',
			'\x1b',
			'\x1c',
			'\x1d',
			'\x1e',
			'\x1f'
		};

		private static readonly string[] specialCharacterEncodings = new string[]
		{
			"&lt;",
			"&gt;",
			"&amp;",
			"&quot;",
			"&apos;",
			"&#00;",
			"&#01;",
			"&#02;",
			"&#03;",
			"&#04;",
			"&#05;",
			"&#06;",
			"&#07;",
			"&#08;",
			//"&#09;",
			//"&#10;",
			"&#11;",
			"&#12;",
			//"&#13;",
			"&#14;",
			"&#15;",
			"&#16;",
			"&#17;",
			"&#18;",
			"&#19;",
			"&#20;",
			"&#21;",
			"&#22;",
			"&#23;",
			"&#24;",
			"&#25;",
			"&#26;",
			"&#27;",
			"&#28;",
			"&#29;",
			"&#30;",
			"&#31;"
		};

		/// <summary>
		/// Differs from <see cref="Encode(String)"/>, in that it does not encode the aposotrophe.
		/// </summary>
		/// <param name="s">String to encode.</param>
		/// <returns>Encoded string</returns>
		public static string HtmlAttributeEncode(string s)
		{
			return CommonTypes.Escape(s, specialAttributeCharacters, specialAttributeEncodings);
		}

		private static readonly char[] specialAttributeCharacters = new char[]
		{
			'<',
			'>',
			'&',
			'"',
			'\x00',
			'\x01',
			'\x02',
			'\x03',
			'\x04',
			'\x05',
			'\x06',
			'\x07',
			'\x08',
			'\x09',
			'\x0a',
			'\x0b',
			'\x0c',
			'\x0d',
			'\x0e',
			'\x0f',
			'\x10',
			'\x11',
			'\x12',
			'\x13',
			'\x14',
			'\x15',
			'\x16',
			'\x17',
			'\x18',
			'\x19',
			'\x1a',
			'\x1b',
			'\x1c',
			'\x1d',
			'\x1e',
			'\x1f'
		};

		private static readonly string[] specialAttributeEncodings = new string[]
		{
			"&lt;",
			"&gt;",
			"&amp;",
			"&quot;",
			"&#00;",
			"&#01;",
			"&#02;",
			"&#03;",
			"&#04;",
			"&#05;",
			"&#06;",
			"&#07;",
			"&#08;",
			"&#09;",
			"&#10;",
			"&#11;",
			"&#12;",
			"&#13;",
			"&#14;",
			"&#15;",
			"&#16;",
			"&#17;",
			"&#18;",
			"&#19;",
			"&#20;",
			"&#21;",
			"&#22;",
			"&#23;",
			"&#24;",
			"&#25;",
			"&#26;",
			"&#27;",
			"&#28;",
			"&#29;",
			"&#30;",
			"&#31;"
		};

		/// <summary>
		/// Differs from <see cref="Encode(String)"/>, in that it does not encode the aposotrophe or the quote.
		/// </summary>
		/// <param name="s">String to encode.</param>
		/// <returns>Encoded string</returns>
		public static string HtmlValueEncode(string s)
		{
			return CommonTypes.Escape(s, specialValueCharacters, specialValueEncodings);
		}

		private static readonly char[] specialValueCharacters = new char[]
		{
			'<',
			'>',
			'&'
		};

		private static readonly string[] specialValueEncodings = new string[]
		{
			"&lt;",
			"&gt;",
			"&amp;"
		};

		/// <summary>
		/// Encodes a <see cref="DateTime"/> for use in XML.
		/// </summary>
		/// <param name="DT">Value to encode.</param>
		/// <returns>XML-encoded value.</returns>
		public static string Encode(DateTime DT)
		{
			return Encode(DT, false);
		}

		/// <summary>
		/// Encodes a <see cref="DateTime"/> for use in XML.
		/// </summary>
		/// <param name="DT">Value to encode.</param>
		/// <param name="DateOnly">If only the date should be encoded (true), or both date and time (false).</param>
		/// <returns>XML-encoded value.</returns>
		public static string Encode(DateTime DT, bool DateOnly)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(DT.Year.ToString("D4"));
			sb.Append('-');
			sb.Append(DT.Month.ToString("D2"));
			sb.Append('-');
			sb.Append(DT.Day.ToString("D2"));

			if (!DateOnly)
			{
				sb.Append('T');
				sb.Append(DT.Hour.ToString("D2"));
				sb.Append(':');
				sb.Append(DT.Minute.ToString("D2"));
				sb.Append(':');
				sb.Append(DT.Second.ToString("D2"));
				sb.Append('.');
				sb.Append(DT.Millisecond.ToString("D3"));

				if (DT.Kind == DateTimeKind.Utc)
					sb.Append('Z');
			}

			return sb.ToString();
		}

		/// <summary>
		/// Encodes a <see cref="DateTimeOffset"/> for use in XML.
		/// </summary>
		/// <param name="DTO">Value to encode.</param>
		/// <returns>XML-encoded value.</returns>
		public static string Encode(DateTimeOffset DTO)
		{
			StringBuilder sb = new StringBuilder();

			sb.Append(DTO.Year.ToString("D4"));
			sb.Append('-');
			sb.Append(DTO.Month.ToString("D2"));
			sb.Append('-');
			sb.Append(DTO.Day.ToString("D2"));
			sb.Append('T');
			sb.Append(DTO.Hour.ToString("D2"));
			sb.Append(':');
			sb.Append(DTO.Minute.ToString("D2"));
			sb.Append(':');
			sb.Append(DTO.Second.ToString("D2"));
			sb.Append('.');
			sb.Append(DTO.Millisecond.ToString("D3"));

			TimeSpan TS = DTO.Offset;
			if (TS < TimeSpan.Zero)
			{
				sb.Append('-');
				TS = -TS;
			}
			else
				sb.Append('+');

			sb.Append(TS.Hours.ToString("D2"));
			sb.Append(':');
			sb.Append(TS.Minutes.ToString("D2"));

			return sb.ToString();
		}

		/// <summary>
		/// Encodes a named dictionary as XML.
		/// </summary>
		/// <param name="Object">Object.</param>
		public static string Encode(NamedDictionary<string, object> Object)
		{
			return Encode(Object, null);
		}

		/// <summary>
		/// Encodes a named dictionary as XML.
		/// </summary>
		/// <param name="Object">Object.</param>
		/// <param name="Indent">If XML should be indented.</param>
		public static string Encode(NamedDictionary<string, object> Object, int? Indent)
		{
			StringBuilder sb = new StringBuilder();
			Encode(Object, Indent, sb);
			return sb.ToString();
		}

		/// <summary>
		/// Encodes a named dictionary as XML.
		/// </summary>
		/// <param name="Object">Object.</param>
		/// <param name="Indent">If XML should be indented.</param>
		/// <param name="Xml">XML Output.</param>
		public static void Encode(NamedDictionary<string, object> Object, int? Indent, StringBuilder Xml)
		{
			Encode(Object, Object.LocalName, Object.Namespace, Indent, Xml);
		}

		/// <summary>
		/// Encodes a named dictionary as XML.
		/// </summary>
		/// <param name="Object">Object.</param>
		/// <param name="LocalName">Local Name of XML Element to encode the object.</param>
		/// <param name="Namespace">Namespace of XML Element to encode the object.</param>
		/// <param name="Indent">If XML should be indented.</param>
		/// <param name="Xml">XML Output.</param>
		private static void Encode(IEnumerable<KeyValuePair<string, object>> Object,
			string LocalName, string Namespace, int? Indent, StringBuilder Xml)
		{
			Xml.Append('<');
			Xml.Append(LocalName);

			if (!string.IsNullOrEmpty(Namespace))
			{
				Xml.Append(" xmlns='");
				Xml.Append(Namespace);
				Xml.Append('\'');
			}

			bool HasChildren = false;

			foreach (KeyValuePair<string, object> Member in Object)
			{
				if (!EncodeAttribute(Member.Key, Member.Value, Xml))
					HasChildren = true;
			}

			if (HasChildren)
			{
				Xml.Append('>');

				if (Indent.HasValue)
					Indent++;

				foreach (KeyValuePair<string, object> Member in Object)
					EncodeChildElement(Member.Key, Member.Value, false, Indent, Xml);

				if (Indent.HasValue)
				{
					Indent--;
					Xml.AppendLine();
					JSON.Indent(Xml, Indent.Value);
				}

				Xml.Append("</");
				Xml.Append(LocalName);
				Xml.Append('>');
			}
			else
				Xml.Append("/>");
		}

		/// <summary>
		/// Encodes a property as an XML attribute.
		/// </summary>
		/// <param name="Key">Parameter key.</param>
		/// <param name="Value">Parameter value.</param>
		/// <param name="Xml">XML Output.</param>
		/// <returns>If value was encoded.</returns>
		private static bool EncodeAttribute(string Key, object Value, StringBuilder Xml)
		{
			if (Value is null)
				return false;

			string ValueString = EncodeValue(Value);
			if (ValueString is null)
				return false;

			Xml.Append(' ');
			Xml.Append(Key);
			Xml.Append("='");
			Xml.Append(ValueString);
			Xml.Append('\'');

			return true;
		}

		private static string EncodeValue(object Value)
		{
			Type T = Value.GetType();
			TypeInfo TI = T.GetTypeInfo();

			if (TI.IsValueType)
			{
				if (Value is bool b)
					return CommonTypes.Encode(b);
				else if (Value is char ch)
					return Encode(new string(ch, 1));
				else if (Value is double dbl)
					return CommonTypes.Encode(dbl);
				else if (Value is float fl)
					return CommonTypes.Encode(fl);
				else if (Value is decimal dec)
					return CommonTypes.Encode(dec);
				else if (TI.IsEnum)
					return Encode(Value.ToString());
				else if (Value is DateTime TP)
					return Encode(TP);
				else if (Value is DateTimeOffset TPO)
					return Encode(TPO);
				else if (Value is int || Value is long || Value is short || Value is byte ||
					Value is uint || Value is ulong || Value is ushort || Value is sbyte)
				{
					return Value.ToString();
				}
				else
					return Encode(Value.ToString());
			}
			else if (Value is string s)
				return Encode(s);
			else
				return null;
		}

		/// <summary>
		/// Encodes a property as an XML attribute.
		/// </summary>
		/// <param name="Key">Parameter key.</param>
		/// <param name="Value">Parameter value.</param>
		/// <param name="EncodeValues">If values should be encoded.</param>
		/// <param name="Indent">If XML should be indented.</param>
		/// <param name="Xml">XML Output.</param>
		/// <returns>If value was encoded.</returns>
		private static bool EncodeChildElement(string Key, object Value, bool EncodeValues,
			int? Indent, StringBuilder Xml)
		{
			if (Value is null)
				return false;

			if (Value is IToMatrix ToMatrix)
				Value = ToMatrix.ToMatrix();

			Type T = Value.GetType();
			TypeInfo TI = T.GetTypeInfo();

			if (TI.IsValueType || Value is string)
			{
				if (EncodeValues)
				{
					string s = EncodeValue(Value);
					if (s is null)
						return false;

					Xml.Append('<');
					Xml.Append(Key);
					Xml.Append('>');
					Xml.Append(s);
					Xml.Append("</");
					Xml.Append(Key);
					Xml.Append('>');

					return true;
				}
				else
					return false;
			}

			if (Indent.HasValue)
			{
				Xml.AppendLine();
				JSON.Indent(Xml, Indent.Value);
			}

			if (Value is byte[] ByteArray)
			{
				Xml.Append('<');
				Xml.Append(Key);
				Xml.Append('>');
				Xml.Append(Convert.ToBase64String(ByteArray));
				Xml.Append("</");
				Xml.Append(Key);
				Xml.Append('>');
			}
			else if (Value is IEnumerable<KeyValuePair<string, object>> Obj)
				Encode(Obj, Key, null, Indent, Xml);
			else if (Value is IEnumerable<KeyValuePair<string, IElement>> Obj2)
				Encode(NamedDictionary<string, object>.ToNamedDictionary(Obj2), Key, null, Indent, Xml);
			else if (Value is ObjectMatrix M && !(M.ColumnNames is null))
			{
				string[] Names = M.ColumnNames;
				int Rows = M.Rows;
				int Columns = M.Columns;
				int x, y;

				Xml.Append('<');
				Xml.Append(Key);
				Xml.Append('>');

				if (Indent.HasValue)
					Indent++;

				for (y = 0; y < Rows; y++)
				{
					if (Indent.HasValue)
					{
						Xml.AppendLine();
						JSON.Indent(Xml, Indent.Value);
						Indent++;
					}

					Xml.Append("<Record>");

					for (x = 0; x < Columns; x++)
					{
						if (Indent.HasValue)
						{
							Xml.AppendLine();
							JSON.Indent(Xml, Indent.Value);
						}

						EncodeChildElement(Encode(Names[x]), M.GetElement(x, y).AssociatedObjectValue, true, Indent, Xml);
					}

					if (Indent.HasValue)
					{
						Indent--;
						Xml.AppendLine();
						JSON.Indent(Xml, Indent.Value);
					}

					Xml.Append("</Record>");
				}

				if (Indent.HasValue)
				{
					Indent--;

					if (Rows > 0 && Columns > 0)
					{
						Xml.AppendLine();
						JSON.Indent(Xml, Indent.Value);
					}
				}

				Xml.Append("</");
				Xml.Append(Key);
				Xml.Append('>');
			}
			else if (Value is IVector V)
			{
				bool HashItems = false;

				Xml.Append('<');
				Xml.Append(Key);
				Xml.Append('>');

				if (Indent.HasValue)
					Indent++;

				foreach (IElement Element in V.VectorElements)
				{
					HashItems = true;

					if (Indent.HasValue)
					{
						Xml.AppendLine();
						JSON.Indent(Xml, Indent.Value);
					}

					object Obj3 = Element.AssociatedObjectValue;

					if (Obj3 is NamedDictionary<string, object> Named)
						Encode(Named, Indent, Xml);
					else
						EncodeChildElement("Item", Obj3, true, Indent, Xml);
				}

				if (HashItems && Indent.HasValue)
				{
					Indent--;
					Xml.AppendLine();
					JSON.Indent(Xml, Indent.Value);
				}

				Xml.Append("</");
				Xml.Append(Key);
				Xml.Append('>');
			}
			else if (Value is IDictionary Dictionary)
			{
				ChunkedList<KeyValuePair<string, object>> Properties = new ChunkedList<KeyValuePair<string, object>>();

				foreach (object Key2 in Dictionary.Keys)
					Properties.Add(new KeyValuePair<string, object>(Key2.ToString(), Dictionary[Key]));

				Encode(Properties, Key, null, Indent, Xml);
			}
			else if (Value is XmlDocument Doc)
			{
				if (!(Doc.DocumentElement is null))
					Xml.Append(Doc.DocumentElement.OuterXml);
			}
			else if (Value is XmlElement E2)
				Xml.Append(E2.OuterXml);
			else if (Value is IEnumerable E)
			{
				IEnumerator e = E.GetEnumerator();
				bool HashItems = false;

				Xml.Append('<');
				Xml.Append(Key);
				Xml.Append('>');

				if (Indent.HasValue)
					Indent++;

				while (e.MoveNext())
				{
					HashItems = true;

					if (Indent.HasValue)
					{
						Xml.AppendLine();
						JSON.Indent(Xml, Indent.Value);
					}

					object Obj3 = e.Current;

					if (Obj3 is NamedDictionary<string, object> Named)
						Encode(Named, Indent, Xml);
					else
						EncodeChildElement("Item", Obj3, true, Indent, Xml);
				}

				if (HashItems && Indent.HasValue)
				{
					Indent--;
					Xml.AppendLine();
					JSON.Indent(Xml, Indent.Value);
				}

				Xml.Append("</");
				Xml.Append(Key);
				Xml.Append('>');
			}
			else
			{
				ChunkedList<KeyValuePair<string, object>> Properties = new ChunkedList<KeyValuePair<string, object>>();

				foreach (FieldInfo FI in T.GetRuntimeFields())
				{
					if (FI.IsPublic && !FI.IsStatic)
						Properties.Add(new KeyValuePair<string, object>(FI.Name, FI.GetValue(Value)));
				}

				foreach (PropertyInfo PI in T.GetRuntimeProperties())
				{
					if (PI.CanRead && PI.GetMethod.IsPublic && PI.GetIndexParameters().Length == 0)
						Properties.Add(new KeyValuePair<string, object>(PI.Name, PI.GetValue(Value, null)));
				}

				Encode(Properties, Key, null, Indent, Xml);
			}

			return true;
		}

		#endregion

		#region Parsing

		/// <summary>
		/// Parses an XML Document from its string representation.
		/// </summary>
		/// <param name="Xml">XML string</param>
		/// <returns>Parsed XML Document.</returns>
		public static XmlDocument ParseXml(string Xml)
		{
			return ParseXml(Xml, false);
		}

		/// <summary>
		/// Parses an XML Document from its string representation.
		/// </summary>
		/// <param name="Xml">XML string</param>
		/// <param name="PreserveWhitespace">If whitespace should be preserved.</param>
		/// <returns>Parsed XML Document.</returns>
		/// <exception cref="XmlNestingDepthException">If elements are nested in more than
		/// <see cref="Expression.MaxNestingDepth"/> levels.</exception>
		public static XmlDocument ParseXml(string Xml, bool PreserveWhitespace)
		{
			XmlDocument Doc = new XmlDocument()
			{
				PreserveWhitespace = PreserveWhitespace
			};

			Doc.XmlResolver = null;

			if (string.IsNullOrEmpty(Xml))
				return Doc;

			using (StringReader r = new StringReader(Xml))
			{
				XmlReaderSettings Settings = new XmlReaderSettings()
				{
					CheckCharacters = false,
					ConformanceLevel = ConformanceLevel.Document,
					DtdProcessing = DtdProcessing.Ignore,
					IgnoreComments = true,
					IgnoreProcessingInstructions = true,
					IgnoreWhitespace = !PreserveWhitespace
				};

				if (PreserveWhitespace)
				{
					// XmlReader over StringReader normalizes CRLF and CR to LF.
					// If we want to preserve whitespace properly, we need to use
					// XmlTextReader instead, and disable normalization.

					using (XmlTextReader r2 = new XmlTextReader(r)
					{
						Normalization = false,
						WhitespaceHandling = WhitespaceHandling.All,
						DtdProcessing = DtdProcessing.Ignore
					})
					{
						r2.XmlResolver = null;

						using (XmlReader xr = XmlReader.Create(r2, Settings))
						{
							Doc.Load(xr);
						}
					}
				}
				else
				{
					using (XmlReader xr = XmlReader.Create(r, Settings))
					{
						Doc.Load(xr);
					}
				}
			}

			AssertNestingDepth(Doc);

			return Doc;
		}

		/// <summary>
		/// Checks that elements in an XML document are not nested too deeply. Methods processing XML are often recursive,
		/// including methods in .NET, such as <see cref="XmlNode.InnerText"/>. If elements are nested too deeply, they exhaust
		/// the stack, which terminates the process. <see cref="ParseXml(string, bool)"/> performs this check. Call this method
		/// if XML from an external source is loaded in another way.
		/// </summary>
		/// <param name="Xml">XML Document.</param>
		/// <exception cref="XmlNestingDepthException">If elements are nested in more than
		/// <see cref="Expression.MaxNestingDepth"/> levels.</exception>
		public static void AssertNestingDepth(XmlDocument Xml)
		{
			if (IsNestedTooDeeply(Xml.DocumentElement))
				throw new XmlNestingDepthException();
		}

		/// <summary>
		/// Checks if elements in an XML element are nested too deeply, i.e. in more than <see cref="Expression.MaxNestingDepth"/>
		/// levels. Methods that parse XML elements recursively, and that can be given XML that has not been loaded using
		/// <see cref="ParseXml(string, bool)"/>, should call this method first. See <see cref="AssertNestingDepth(XmlDocument)"/>.
		/// </summary>
		/// <param name="Xml">XML Element. It counts as the first level.</param>
		/// <returns>If elements are nested too deeply.</returns>
		public static bool IsNestedTooDeeply(XmlElement Xml)
		{
			XmlNode Root = Xml;
			XmlNode Node = Root;
			int Depth = 1;

			while (!(Node is null))
			{
				if (Depth > Expression.MaxNestingDepth && Node is XmlElement)
					return true;

				XmlNode Next = Node.FirstChild;

				if (!(Next is null))
					Depth++;
				else
				{
					while (Node != Root && (Next = Node.NextSibling) is null)
					{
						Node = Node.ParentNode;
						Depth--;
					}
				}

				Node = Next;
			}

			return false;
		}

		/// <summary>
		/// Decodes a string used in XML.
		/// </summary>
		/// <param name="s">String</param>
		/// <returns>XML-decoded string.</returns>
		public static string DecodeString(string s)
		{
			int i = s.IndexOf('&');
			if (i < 0)
				return s;

			int j = s.IndexOf(';', i + 1);
			if (j < 0)
				return s;

			StringBuilder Result = new StringBuilder();
			int Pos = 0;
			string Entity;

			while (i >= 0 && j > i)
			{
				Entity = s.Substring(i + 1, j - i - 1);

				Result.Append(s.Substring(Pos, i - Pos));

				switch (Entity.ToLower())
				{
					case "apos":
						Result.Append('\'');
						break;

					case "quot":
						Result.Append('"');
						break;

					case "lt":
						Result.Append('<');
						break;

					case "gt":
						Result.Append('>');
						break;

					case "amp":
						Result.Append('&');
						break;

					default:
						if (Entity.StartsWith("#x") && int.TryParse(Entity.Substring(2), NumberStyles.HexNumber,
							NumberFormatInfo.InvariantInfo, out i))
						{
							Result.Append((char)i);
						}
						else if (Entity.StartsWith("#") && int.TryParse(Entity.Substring(1),
							NumberStyles.Number, NumberFormatInfo.InvariantInfo, out i))
						{
							Result.Append((char)i);
						}
						else
						{
							Result.Append('&');
							Result.Append(Entity);
							Result.Append(';');
						}
						break;
				}

				Pos = j + 1;
				i = s.IndexOf('&', Pos);
				if (i < 0)
					break;

				j = s.IndexOf(';', i + 1);
			}

			if (Pos < s.Length)
				Result.Append(s.Substring(Pos));

			return Result.ToString();
		}

		/// <summary>
		/// Reencodes an encoded string.
		/// </summary>
		/// <param name="Encoded">Encoded string.</param>
		/// <returns>Reencoded string.</returns>
		public static string Reencode(string Encoded)
		{
			return Encode(DecodeString(Encoded));
		}

		/// <summary>
		/// Parses a <see cref="DateTime"/> from a string.
		/// </summary>
		/// <param name="s">String-representation of <see cref="DateTime"/>.</param>
		/// <returns>Parsed value.</returns>
		/// <exception cref="ArgumentException">If unable to parse value.</exception>
		public static DateTime ParseDateTime(string s)
		{
			if (TryParse(s, out DateTime Result))
				return Result;
			else
				throw new ArgumentException("Unable to parse DateTime: " + s, nameof(s));
		}

		/// <summary>
		/// Tries to decode a string encoded DateTime.
		/// </summary>
		/// <param name="s">Encoded value.</param>
		/// <param name="Value">Decoded value.</param>
		/// <returns>If the value could be decoded.</returns>
		public static bool TryParse(string s, out DateTime Value)
		{
			int i = s.IndexOf('T');

			if (i == 10 || s.Length == 10)
			{
				if (!int.TryParse(s.Substring(0, 4), out int Year) ||
					!int.TryParse(s.Substring(5, 2), out int Month) ||
					!int.TryParse(s.Substring(8, 2), out int Day))
				{
					Value = DateTime.MinValue;
					return false;
				}

				if (Year < 1 || Year > 9999 || Month < 1 || Month > 12 || Day < 1 || Day > DateTime.DaysInMonth(Year, Month))
				{
					Value = DateTime.MinValue;
					return false;
				}

				if (i == 10)
				{
					TimeSpan Offset = TimeSpan.Zero;
					char ch;

					s = s.Substring(11);
					i = s.IndexOfAny(plusMinusZ);

					if (i < 0)
						Value = new DateTime(Year, Month, Day);
					else
					{
						ch = s[i];
						if (ch == 'z' || ch == 'Z')
							Offset = TimeSpan.Zero;
						else if (!TryParseOffset(s.Substring(i + 1), out Offset))
						{
							Value = new DateTime(Year, Month, Day);
							return false;
						}

						if (ch == '-')
							Offset = -Offset;

						s = s.Substring(0, i);

						Value = new DateTime(Year, Month, Day, 0, 0, 0, DateTimeKind.Utc);
					}

					return TryParseTime(s, out TimeSpan TS) && TryAdd(ref Value, TS - Offset);
				}
				else
				{
					Value = new DateTime(Year, Month, Day);
					return true;
				}
			}

			Value = DateTime.MinValue;
			return false;
		}

		/// <summary>
		/// Parses a <see cref="DateTimeOffset"/> from a string.
		/// </summary>
		/// <param name="s">String-representation of <see cref="DateTimeOffset"/>.</param>
		/// <returns>Parsed value.</returns>
		/// <exception cref="ArgumentException">If unable to parse value.</exception>
		public static DateTimeOffset ParseDateTimeOffset(string s)
		{
			if (TryParse(s, out DateTimeOffset Result))
				return Result;
			else
				throw new ArgumentException("Unable to parse DateTimeOffset: " + s, nameof(s));
		}

		/// <summary>
		/// Tries to decode a string encoded DateTimeOffset.
		/// </summary>
		/// <param name="s">Encoded value.</param>
		/// <param name="Value">Decoded value.</param>
		/// <returns>If the value could be decoded.</returns>
		public static bool TryParse(string s, out DateTimeOffset Value)
		{
			int i = s.IndexOf('T');

			if (i == 10 || s.Length == 10)
			{
				if (!int.TryParse(s.Substring(0, 4), out int Year) ||
					!int.TryParse(s.Substring(5, 2), out int Month) ||
					!int.TryParse(s.Substring(8, 2), out int Day))
				{
					Value = DateTimeOffset.MinValue;
					return false;
				}

				if (Year < 1 || Year > 9999 || Month < 1 || Month > 12 || Day < 1 || Day > DateTime.DaysInMonth(Year, Month))
				{
					Value = DateTimeOffset.MinValue;
					return false;
				}

				if (i == 10)
				{
					DateTime DT;
					TimeSpan Offset;
					char ch;

					s = s.Substring(11);
					i = s.IndexOfAny(plusMinusZ);

					if (i < 0)
					{
						DT = new DateTime(Year, Month, Day);
						Offset = TimeSpan.Zero;
					}
					else
					{
						ch = s[i];
						if (ch == 'z' || ch == 'Z')
							Offset = TimeSpan.Zero;
						else if (!TryParseOffset(s.Substring(i + 1), out Offset) ||
							Offset.Ticks % TimeSpan.TicksPerMinute != 0)	// DateTimeOffset only supports whole minutes.
						{
							Value = DateTimeOffset.MinValue;
							return false;
						}

						if (ch == '-')
							Offset = -Offset;

						s = s.Substring(0, i);

						DT = new DateTime(Year, Month, Day, 0, 0, 0);
					}

					DateTime Utc = DT;

					if (!TryParseTime(s, out TimeSpan TS) || !TryAdd(ref DT, TS) || !TryAdd(ref Utc, TS - Offset))
					{
						Value = DateTimeOffset.MinValue;
						return false;
					}

					Value = new DateTimeOffset(DT, Offset);

					return true;
				}
				else
				{
					Value = new DateTime(Year, Month, Day);
					return true;
				}
			}

			Value = DateTimeOffset.MinValue;
			return false;
		}

		/// <summary>
		/// Tries to parse a time of day: hh:mm:ss, with or without decimals, hh:mm or hh. The end of the day can be written 24:00:00. If
		/// there is no time, it is midnight.
		/// </summary>
		/// <param name="s">String</param>
		/// <param name="Time">Parsed time.</param>
		/// <returns>If successful or not.</returns>
		private static bool TryParseTime(string s, out TimeSpan Time)
		{
			// TimeSpan.TryParse interprets a number without a colon, and hours greater than 23, as days. It does not accept all numbers of
			// decimals.

			if (s.IndexOf(':') >= 0 && TimeSpan.TryParse(s, out Time) && Time.Days == 0)
				return true;

			Match M = timeOfDay.Match(s);

			if (!M.Success)
			{
				Time = TimeSpan.Zero;
				return string.IsNullOrWhiteSpace(s);
			}

			int.TryParse(M.Groups["Hours"].Value, out int Hours);
			int.TryParse(M.Groups["Minutes"].Value, out int Minutes);
			int.TryParse(M.Groups["Seconds"].Value, out int Seconds);
			decimal.TryParse("0." + M.Groups["Decimals"].Value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal Fraction);

			Time = new TimeSpan(Hours, Minutes, Seconds) +
				new TimeSpan((long)Math.Round(Fraction * TimeSpan.TicksPerSecond, MidpointRounding.AwayFromZero));

			return Minutes < 60 && Seconds < 60 && Time.Ticks <= TimeSpan.TicksPerDay;
		}

		/// <summary>
		/// Adds a time to a date, if the result can be represented by a <see cref="DateTime"/>.
		/// </summary>
		/// <param name="Value">Date and time.</param>
		/// <param name="Time">Time to add. Can be negative.</param>
		/// <returns>If the time could be added.</returns>
		private static bool TryAdd(ref DateTime Value, TimeSpan Time)
		{
			if (Time < DateTime.MinValue - Value || Time > DateTime.MaxValue - Value)
				return false;

			Value += Time;

			return true;
		}

		/// <summary>
		/// Tries to parse the offset of a time zone from universal time: hh:mm, hhmm or hh.
		/// </summary>
		/// <param name="s">String, without sign.</param>
		/// <param name="Offset">Parsed offset.</param>
		/// <returns>If successful or not.</returns>
		private static bool TryParseOffset(string s, out TimeSpan Offset)
		{
			s = s.Trim();

			if (s.Length <= 4 && int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int i))
			{
				if (s.Length <= 2)
					i *= 100;

				if (i % 100 >= 60)
				{
					Offset = default;
					return false;
				}

				Offset = new TimeSpan(i / 100, i % 100, 0);
			}
			else if (!TimeSpan.TryParse(s, out Offset))
				return false;

			return Offset >= TimeSpan.Zero && Offset <= maxOffset;
		}

		private static readonly Regex timeOfDay = new Regex(@"^\s*(?'Hours'[0-9]{1,2})(:(?'Minutes'[0-9]{1,2})(:(?'Seconds'[0-9]{1,2})([.,](?'Decimals'[0-9]+))?)?)?\s*$", RegexOptions.ExplicitCapture);
		private static readonly TimeSpan maxOffset = new TimeSpan(14, 0, 0);
		private static readonly char[] plusMinusZ = new char[] { '+', '-', 'z', 'Z' };

		#endregion

		#region XML Attributes

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <returns>Value of attribute, if found, or the empty string, if not found.</returns>
		public static string Attribute(XmlElement E, string Name)
		{
			if (E.HasAttribute(Name))
				return E.GetAttribute(Name);
			else
				return string.Empty;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static string Attribute(XmlElement E, string Name, string DefaultValue)
		{
			if (E.HasAttribute(Name))
				return E.GetAttribute(Name);
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static bool Attribute(XmlElement E, string Name, bool DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (CommonTypes.TryParse(E.GetAttribute(Name), out bool Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static int Attribute(XmlElement E, string Name, int DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (int.TryParse(E.GetAttribute(Name), out int Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static long Attribute(XmlElement E, string Name, long DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (long.TryParse(E.GetAttribute(Name), out long Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static BigInteger Attribute(XmlElement E, string Name, BigInteger DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (BigInteger.TryParse(E.GetAttribute(Name), out BigInteger Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static double Attribute(XmlElement E, string Name, double DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (double.TryParse(E.GetAttribute(Name), NumberStyles.Float, CultureInfo.InvariantCulture, out double Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static decimal Attribute(XmlElement E, string Name, decimal DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (decimal.TryParse(E.GetAttribute(Name), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static DateTime Attribute(XmlElement E, string Name, DateTime DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (TryParse(E.GetAttribute(Name), out DateTime Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static DateTimeOffset Attribute(XmlElement E, string Name, DateTimeOffset DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (TryParse(E.GetAttribute(Name), out DateTimeOffset Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		[Obsolete("Use generic overload of this method: Attribute<T>")]
		public static Enum Attribute(XmlElement E, string Name, Enum DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				try
				{
					return (Enum)Enum.Parse(DefaultValue.GetType(), E.GetAttribute(Name));
				}
				catch (Exception)
				{
					return DefaultValue;
				}
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static T Attribute<T>(XmlElement E, string Name, T DefaultValue)
			where T : Enum
		{
			if (E.HasAttribute(Name))
			{
				try
				{
					return (T)Enum.Parse(DefaultValue.GetType(), E.GetAttribute(Name));
				}
				catch (Exception)
				{
					return DefaultValue;
				}
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="IgnoreCase">If case should be ignored.</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static T Attribute<T>(XmlElement E, string Name, bool IgnoreCase, T DefaultValue)
			where T : Enum
		{
			if (E.HasAttribute(Name))
			{
				try
				{
					return (T)Enum.Parse(DefaultValue.GetType(), E.GetAttribute(Name), IgnoreCase);
				}
				catch (Exception)
				{
					return DefaultValue;
				}
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static Duration Attribute(XmlElement E, string Name, Duration DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (Duration.TryParse(E.GetAttribute(Name), out Duration Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		/// <summary>
		/// Gets the value of an XML attribute.
		/// </summary>
		/// <param name="E">XML Element</param>
		/// <param name="Name">Name of attribute</param>
		/// <param name="DefaultValue">Default value.</param>
		/// <returns>Value of attribute, if found, or the default value, if not found.</returns>
		public static TimeSpan Attribute(XmlElement E, string Name, TimeSpan DefaultValue)
		{
			if (E.HasAttribute(Name))
			{
				if (TimeSpan.TryParse(E.GetAttribute(Name), out TimeSpan Result))
					return Result;
				else
					return DefaultValue;
			}
			else
				return DefaultValue;
		}

		#endregion

		#region Settings

		/// <summary>
		/// Gets an XML writer settings object.
		/// </summary>
		/// <param name="Indent">If output should be indented.</param>
		/// <param name="OmitXmlDeclaration">If the XML declaration should be omitted.</param>
		/// <returns>Settings object.</returns>
		public static XmlWriterSettings WriterSettings(bool Indent, bool OmitXmlDeclaration)
		{
			return WriterSettings(Indent, OmitXmlDeclaration, Encoding.UTF8);
		}

		/// <summary>
		/// Gets an XML writer settings object.
		/// </summary>
		/// <param name="Indent">If output should be indented.</param>
		/// <param name="OmitXmlDeclaration">If the XML declaration should be omitted.</param>
		/// <param name="Encoding">Character encoding</param>
		/// <returns>Settings object.</returns>
		public static XmlWriterSettings WriterSettings(bool Indent, bool OmitXmlDeclaration, Encoding Encoding)
		{
			XmlWriterSettings Settings = new XmlWriterSettings()
			{
				CloseOutput = false,
				ConformanceLevel = ConformanceLevel.Document,
				Encoding = Encoding
			};

			if (Indent)
			{
				Settings.Indent = true;
				Settings.IndentChars = "\t";
				Settings.NewLineChars = "\r\n";
				Settings.NewLineHandling = NewLineHandling.Replace;
			}
			else
				Settings.Indent = false;

			Settings.NewLineOnAttributes = false;
			Settings.OmitXmlDeclaration = OmitXmlDeclaration;

			return Settings;
		}

		#endregion

		#region Validation

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml)
		{
			return IsValidXml(Xml, true, true, false, false, false, false);
		}

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <param name="Comments">If comments are allowed. (Default=true)</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml, bool Comments)
		{
			return IsValidXml(Xml, Comments, true, false, false, false, false);
		}

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <param name="Comments">If comments are allowed. (Default=true)</param>
		/// <param name="CDATA">If CDATA sections are allowed. (Default=true)</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml, bool Comments, bool CDATA)
		{
			return IsValidXml(Xml, Comments, CDATA, false, false, false, false);
		}

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <param name="Comments">If comments are allowed. (Default=true)</param>
		/// <param name="CDATA">If CDATA sections are allowed. (Default=true)</param>
		/// <param name="Empty">If empty XML (or an empty string) is acceptable. (Default=false)</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml, bool Comments, bool CDATA, bool Empty)
		{
			return IsValidXml(Xml, Comments, CDATA, Empty, false, false, false);
		}

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <param name="Comments">If comments are allowed. (Default=true)</param>
		/// <param name="CDATA">If CDATA sections are allowed. (Default=true)</param>
		/// <param name="Empty">If empty XML (or an empty string) is acceptable. (Default=false)</param>
		/// <param name="Fragment">If XML fragments are allowed. (Default=false)</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml, bool Comments, bool CDATA, bool Empty, bool Fragment)
		{
			return IsValidXml(Xml, Comments, CDATA, Empty, Fragment, false, false);
		}

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <param name="Comments">If comments are allowed. (Default=true)</param>
		/// <param name="CDATA">If CDATA sections are allowed. (Default=true)</param>
		/// <param name="Empty">If empty XML (or an empty string) is acceptable. (Default=false)</param>
		/// <param name="Fragment">If XML fragments are allowed. (Default=false)</param>
		/// <param name="ProcessingInstructions">If processing instructions are allowed. (Default=false)</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml, bool Comments, bool CDATA, bool Empty, bool Fragment, bool ProcessingInstructions)
		{
			return IsValidXml(Xml, Comments, CDATA, Empty, Fragment, ProcessingInstructions, false);
		}

		/// <summary>
		/// Checks if a string is valid XML
		/// </summary>
		/// <param name="Xml">String with possible XML.</param>
		/// <param name="Comments">If comments are allowed. (Default=true)</param>
		/// <param name="CDATA">If CDATA sections are allowed. (Default=true)</param>
		/// <param name="Empty">If empty XML (or an empty string) is acceptable. (Default=false)</param>
		/// <param name="Fragment">If XML fragments are allowed. (Default=false)</param>
		/// <param name="ProcessingInstructions">If processing instructions are allowed. (Default=false)</param>
		/// <param name="DTD">If DTD processing is allowed. (Default=false)</param>
		/// <returns>If <paramref name="Xml"/> is valid XML.</returns>
		public static bool IsValidXml(string Xml, bool Comments, bool CDATA, bool Empty, bool Fragment, bool ProcessingInstructions, bool DTD)
		{
			try
			{
				if (string.IsNullOrEmpty(Xml.Trim()))
					return Empty;

				if (Fragment)
					Xml = "<Root>" + Xml + "</Root>";

				XmlDocument Doc = new XmlDocument();
				using (StringReader r = new StringReader(Xml))
				{
					XmlReaderSettings Settings = new XmlReaderSettings()
					{
						CheckCharacters = true,
						ConformanceLevel = ConformanceLevel.Document,
						DtdProcessing = DTD ? DtdProcessing.Ignore : DtdProcessing.Prohibit,
						IgnoreComments = false,
						IgnoreProcessingInstructions = false,
						IgnoreWhitespace = true
					};

					using (XmlReader xr = XmlReader.Create(r, Settings))
					{
						Doc.Load(xr);

						if (Doc.DocumentElement is null)
							return Empty;

						AssertNestingDepth(Doc);

						if (!Comments || !ProcessingInstructions)
						{
							ChunkedList<XmlNode> Nodes = new ChunkedList<XmlNode>
							{
								Doc.DocumentElement
							};

							while (Nodes.HasFirstItem)
							{
								XmlNode N = Nodes.RemoveFirst();

								if (N is XmlComment Comment)
								{
									if (!Comments)
										return false;
								}
								else if (N is XmlProcessingInstruction PI)
								{
									if (!ProcessingInstructions)
										return false;
								}
								else if (N is XmlCDataSection)
								{
									if (!CDATA)
										return false;
								}
								else if (N is XmlElement E)
								{
									foreach (XmlNode N2 in E.ChildNodes)
										Nodes.Add(N2);
								}
							}
						}
					}
				}

				return true;
			}
			catch (Exception)
			{
				return false;
			}
		}

		#endregion

		#region Normalization

		/// <summary>
		/// Normalizes XML in string form.
		/// </summary>
		/// <param name="Xml">XML to normalize</param>
		/// <returns>Normalized XML</returns>
		public static string NormalizeXml(string Xml)
		{
			XmlDocument Doc = ParseXml(Xml);
			return NormalizeXml(Doc.DocumentElement);
		}

		/// <summary>
		/// Normalizes a list of XML nodes.
		/// </summary>
		/// <param name="Xml">XML to normalize</param>
		/// <returns>Normalized XML</returns>
		public static string NormalizeXml(XmlNodeList Xml)
		{
			return NormalizeXml(Xml, false);
		}

		/// <summary>
		/// Normalizes a list of XML nodes.
		/// </summary>
		/// <param name="Xml">XML to normalize</param>
		/// <param name="IsElementContents">If Node List is contents of element.</param>
		/// <returns>Normalized XML</returns>
		public static string NormalizeXml(XmlNodeList Xml, bool IsElementContents)
		{
			XmlNormalizationState State = new XmlNormalizationState();
			NormalizeXml(Xml, IsElementContents, string.Empty, State);
			return State.ToString();
		}

		/// <summary>
		/// Normalizes an XML element.
		/// </summary>
		/// <param name="Xml">XML to normalize</param>
		/// <returns>Normalized XML</returns>
		public static string NormalizeXml(XmlElement Xml)
		{
			XmlNormalizationState State = new XmlNormalizationState();
			NormalizeXml(Xml, string.Empty, State);
			return State.ToString();
		}

		/// <summary>
		/// Normalizes a list of XML nodes.
		/// </summary>
		/// <param name="Xml">XML to normalize</param>
		/// <param name="IsElementContents">If Node List is contents of element.</param>
		/// <param name="CurrentNamespace">Namespace at the encapsulating entity.</param>
		/// <param name="State">Normalization State</param>
		/// <returns>If content was output</returns>
		public static bool NormalizeXml(XmlNodeList Xml, bool IsElementContents, string CurrentNamespace, XmlNormalizationState State)
		{
			bool HasContent = false;

			foreach (XmlNode N in Xml)
			{
				if (N is XmlElement E)
				{
					if (!HasContent)
					{
						HasContent = true;

						if (IsElementContents)
							State.Append('>');
					}

					NormalizeXml(E, CurrentNamespace, State);
				}
				else if (N is XmlText || N is XmlCDataSection || N is XmlSignificantWhitespace)
				{
					if (!HasContent)
					{
						HasContent = true;

						if (IsElementContents)
							State.Append('>');
					}

					State.Append(Encode(N.InnerText));
				}
			}

			return HasContent;
		}

		/// <summary>
		/// Normalizes an XML element.
		/// </summary>
		/// <param name="Xml">XML element to normalize</param>
		/// <param name="CurrentNamespace">Namespace at the encapsulating entity.</param>
		/// <param name="State">Normalization State</param>
		/// <exception cref="XmlNestingDepthException">If elements are nested in more than <see cref="Expression.MaxNestingDepth"/>
		/// levels.</exception>
		public static void NormalizeXml(XmlElement Xml, string CurrentNamespace, XmlNormalizationState State)
		{
			if (State.NestingDepth >= Expression.MaxNestingDepth)
				throw new XmlNestingDepthException();

			State.NestingDepth++;
			State.Append('<');

			SortedDictionary<string, string> Attributes = null;
			string TagName = Xml.LocalName;
			bool DoPopPrefixes = false;

			if (!string.IsNullOrEmpty(Xml.Prefix))
			{
				TagName = Xml.Prefix + ":" + TagName;

				State.PushPrefixes();
				DoPopPrefixes = true;

				if (State.RegisterPrefix(Xml.Prefix, Xml.NamespaceURI))
				{
					if (Attributes is null)
						Attributes = new SortedDictionary<string, string>();

					Attributes["xmlns:" + Xml.Prefix] = Xml.NamespaceURI;
				}
			}

			State.Append(TagName);

			foreach (XmlAttribute Attr in Xml.Attributes)
			{
				if (Attributes is null)
					Attributes = new SortedDictionary<string, string>();

				Attributes[Attr.Name] = Attr.Value;
			}

			if (Xml.NamespaceURI != CurrentNamespace && string.IsNullOrEmpty(Xml.Prefix))
			{
				if (!string.IsNullOrEmpty(Xml.NamespaceURI))
				{
					if (Attributes is null)
						Attributes = new SortedDictionary<string, string>();

					Attributes["xmlns"] = Xml.NamespaceURI;
				}

				CurrentNamespace = Xml.NamespaceURI;
			}
			else
				Attributes?.Remove("xmlns");

			if (!(Attributes is null))
			{
				foreach (KeyValuePair<string, string> Attr in Attributes)
				{
					State.Append(' ');
					State.Append(Attr.Key);
					State.Append("=\"");
					State.Append(Encode(Attr.Value));
					State.Append('"');
				}
			}

			if (NormalizeXml(Xml.ChildNodes, true, CurrentNamespace, State))
			{
				State.Append("</");
				State.Append(TagName);
				State.Append('>');
			}
			else
				State.Append("/>");

			if (DoPopPrefixes)
				State.PopPrefixes();

			State.NestingDepth--;
		}

		#endregion

		#region Pretty XML

		/// <summary>
		/// Reformats XML to make it easier to read.
		/// </summary>
		/// <param name="Xml">XML</param>
		/// <returns>Reformatted XML.</returns>
		public static string PrettyXml(string Xml)
		{
			XmlDocument Doc = ParseXml(Xml, true);

			return PrettyXml(Doc);
		}

		/// <summary>
		/// Reformats XML to make it easier to read.
		/// </summary>
		/// <param name="Xml">XML</param>
		/// <returns>Reformatted XML.</returns>
		public static string PrettyXml(XmlNode Xml)
		{
			StringBuilder sb = new StringBuilder();

			using (XmlWriter w = XmlWriter.Create(sb, WriterSettings(true, true)))
			{
				Xml.WriteTo(w);
			}

			return sb.ToString();
		}

		/// <summary>
		/// Creates a new XML Exception object, with reference to the source XML file, for information.
		/// </summary>
		/// <param name="ex">XML Exception object.</param>
		public static XmlException AnnotateException(XmlException ex)
		{
			return AnnotateException(ex, null);
		}

		/// <summary>
		/// Creates a new XML Exception object, with reference to the source XML file, for information.
		/// </summary>
		/// <param name="ex">XML Exception object.</param>
		/// <param name="Xml">Original XML</param>
		public static XmlException AnnotateException(XmlException ex, string Xml)
		{
			if (ex.LineNumber == 0 && ex.LinePosition == 0)
				return ex;

			StringBuilder sb = new StringBuilder();

			sb.AppendLine(ex.Message);
			sb.AppendLine();
			sb.Append("Line Number: ");
			sb.AppendLine(ex.LineNumber.ToString());
			sb.Append("Line Position: ");
			sb.AppendLine(ex.LinePosition.ToString());

			if (!string.IsNullOrEmpty(Xml))
			{
				string Row = Xml.GetRow(ex.LineNumber);
				if (!string.IsNullOrEmpty(Row))
				{
					sb.Append("Row: ");
					sb.AppendLine(Row);
				}
			}

			return new XmlException(sb.ToString(), ex.InnerException, ex.LineNumber, ex.LinePosition);
		}

		#endregion

		#region Loading

		/// <summary>
		/// Loads an XML document from a file.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <returns>Parsed XML Document.</returns>
		public static XmlDocument LoadFromFile(string FileName)
		{
			return LoadFromFile(FileName, false);
		}

		/// <summary>
		/// Loads an XML document from a file.
		/// </summary>
		/// <param name="FileName">File Name</param>
		/// <param name="PreserveWhitespace">If whitespace should be preserved.</param>
		/// <returns>Parsed XML Document.</returns>
		public static XmlDocument LoadFromFile(string FileName, bool PreserveWhitespace)
		{
			XmlDocument Xml = new XmlDocument()
			{
				PreserveWhitespace = PreserveWhitespace
			};

			Xml.Load(FileName);

			return Xml;
		}

		#endregion

		#region Repairing XML

		/// <summary>
		/// Repairs broker XML by reencoding any illegal characters.
		/// </summary>
		/// <param name="Xml">Broker XML</param>
		/// <returns>Repaired XML</returns>
		public static string RepairXml(string Xml)
		{
			if (string.IsNullOrEmpty(Xml))
				return Xml;

			StringBuilder Output = new StringBuilder();
			StringBuilder Value = new StringBuilder();
			int State = 0;
			int Depth = 0;
			bool HasValue = false;

			foreach (char ch in Xml)
			{
				switch (State)
				{
					case 0:     // Waiting for first <
						if (ch == '<')
						{
							Output.Append(ch);
							State++;
						}
						break;

					case 1:     // Waiting for ? or >
						Output.Append(ch);
						if (ch == '?')
							State++;
						else if (ch == '>')
						{
							State = 5;
							Depth = 1;
						}
						break;

					case 2:     // In processing instruction. Waiting for ?>
						Output.Append(ch);
						if (ch == '>')
							State++;
						break;

					case 3:     // Waiting for <stream
						if (ch == '<')
						{
							Output.Append(ch);
							State++;
						}
						else if (char.IsWhiteSpace(ch))
							Output.Append(ch);
						break;

					case 4:     // Waiting for >
						Output.Append(ch);
						if (ch == '>')
						{
							State++;
							Depth = 1;
						}
						break;

					case 5: // Waiting for start element.
						if (ch == '<')
						{
							if (HasValue)
							{
								Output.Append(Reencode(Value.ToString()));
								Value.Clear();
								HasValue = false;
							}

							Output.Append(ch);
							State++;
						}
						else if (Depth > 1)
						{
							Value.Append(ch);
							HasValue = true;
						}
						else if (char.IsWhiteSpace(ch))
							Output.Append(ch);
						break;

					case 6: // Second character in tag
						Output.Append(ch);
						if (ch == '/')
							State++;
						else if (ch == '!')
							State = 13;
						else
							State += 2;
						break;

					case 7: // Waiting for end of closing tag
						Output.Append(ch);
						if (ch == '>')
						{
							Depth--;
							if (Depth < 1)
								return Output.ToString();

							State = 5;
						}
						break;

					case 8: // Wait for end of start tag
						Output.Append(ch);
						if (ch == '>')
						{
							Depth++;
							State = 5;
						}
						else if (ch == '/')
							State++;
						else if (ch <= ' ')
							State += 2;
						break;

					case 9: // Check for end of childless tag.
						Output.Append(ch);
						if (ch == '>')
							State = 5;
						else
							State--;
						break;

					case 10:    // Check for attributes.
						Output.Append(ch);
						if (ch == '>')
						{
							Depth++;
							State = 5;
						}
						else if (ch == '/')
							State--;
						else if (ch == '"')
							State++;
						else if (ch == '\'')
							State += 2;
						break;

					case 11:    // Double quote attribute.
						if (ch == '"')
						{
							if (HasValue)
							{
								Output.Append(Reencode(Value.ToString()));
								Value.Clear();
								HasValue = false;
							}

							Output.Append('"');
							State--;
						}
						else
						{
							Value.Append(ch);
							HasValue = true;
						}
						break;

					case 12:    // Single quote attribute.
						if (ch == '\'')
						{
							if (HasValue)
							{
								Output.Append(Reencode(Value.ToString()));
								Value.Clear();
								HasValue = false;
							}

							Output.Append('\'');
							State -= 2;
						}
						else
						{
							Value.Append(ch);
							HasValue = true;
						}
						break;

					case 13:    // Third character in start of comment
						Output.Append(ch);
						if (ch == '-')
							State++;
						else if (ch == '[')
							State = 18;
						else
						{
							Output.Append("-- -->");
							State = 5;
						}
						break;

					case 14:    // Fourth character in start of comment
						Output.Append(ch);
						if (ch == '-')
							State++;
						else
						{
							Output.Append("- -->");
							State = 5;
						}
						break;

					case 15:    // In comment
						Output.Append(ch);
						if (ch == '-')
							State++;
						break;

					case 16:    // Second character in end of comment
						Output.Append(ch);
						if (ch == '-')
							State++;
						else
							State--;
						break;

					case 17:    // Third character in end of comment
						Output.Append(ch);
						if (ch == '>')
							State = 5;
						else
							State -= 2;
						break;

					case 18:    // Fourth character in start of CDATA
						Output.Append(ch);
						if (ch == 'C')
							State++;
						else
						{
							Output.Append("CDATA[]]>");
							State = 5;
						}
						break;

					case 19:    // Fifth character in start of CDATA
						Output.Append(ch);
						if (ch == 'D')
							State++;
						else
						{
							Output.Append("DATA[]]>");
							State = 5;
						}
						break;

					case 20:    // Sixth character in start of CDATA
						Output.Append(ch);
						if (ch == 'A')
							State++;
						else
						{
							Output.Append("ATA[]]>");
							State = 5;
						}
						break;

					case 21:    // Seventh character in start of CDATA
						Output.Append(ch);
						if (ch == 'T')
							State++;
						else
						{
							Output.Append("TA[]]>");
							State = 5;
						}
						break;

					case 22:    // Eighth character in start of CDATA
						Output.Append(ch);
						if (ch == 'A')
							State++;
						else
						{
							Output.Append("A[]]>");
							State = 5;
						}
						break;

					case 23:    // Ninth character in start of CDATA
						Output.Append(ch);
						if (ch == '[')
							State++;
						else
						{
							Output.Append("[]]>");
							State = 5;
						}
						break;

					case 24:    // In CDATA
						Output.Append(ch);
						if (ch == ']')
							State++;
						break;

					case 25:    // Second character in end of CDATA
						Output.Append(ch);
						if (ch == ']')
							State++;
						else
							State--;
						break;

					case 26:    // Third character in end of CDATA
						Output.Append(ch);
						if (ch == '>')
							State = 5;
						else if (ch != ']')
							State -= 2;
						break;

					default:
						break;
				}
			}

			return Output.ToString();
		}

		#endregion
	}
}
