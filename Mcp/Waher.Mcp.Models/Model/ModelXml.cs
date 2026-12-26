using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Xml;
using Waher.Events.XMPP;
using Waher.Mcp.Models.Model.Arguments;
using Waher.Networking.HTTP.Mcp.Model;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Reads information from model files.
	/// </summary>
	internal static class ModelXml
	{
		// Characters allowed in names of tools, according to the MCP specification.
		private static readonly Regex methodName = new Regex(@"^[A-Za-z0-9_\-.]{1,128}\z",
			RegexOptions.CultureInvariant);

		/// <summary>
		/// Gets the name of a tool or prompt.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <returns>Name</returns>
		public static string GetMethodName(XmlElement Xml)
		{
			string Name = XML.Attribute(Xml, "name");

			if (!methodName.IsMatch(Name))
			{
				throw new Exception("Names of tools and prompts can only contain letters A-Z, digits, " +
					"underscores, hyphens and periods: " + Name);
			}

			return Name;
		}

		/// <summary>
		/// Gets the name of the method of the MCP server, that returns the icons of a tool or 
		/// prompt.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <returns>Name of method, or empty string if not defined.</returns>
		public static string GetIconsMethod(XmlElement Xml)
		{
			string Name = XML.Attribute(Xml, "iconsMethod");
			if (string.IsNullOrEmpty(Name))
				return Name;

			Type? ReturnType = typeof(McpServerModel).GetMethod(Name, BindingFlags.Static |
				BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy,
				null, Type.EmptyTypes, null)?.ReturnType;

			if (ReturnType != typeof(Icon) && ReturnType != typeof(Icon[]) && ReturnType != typeof(Icons) &&
				ReturnType != typeof(Task<Icon>) && ReturnType != typeof(Task<Icon[]>) &&
				ReturnType != typeof(Task<Icons>))
			{
				throw new Exception("There is no method returning icons with the name " + Name + ".");
			}

			return Name;
		}

		/// <summary>
		/// Gets the text of an element. Rows can be indented in the file. The indentation all 
		/// rows have in common is removed.
		/// </summary>
		/// <param name="Xml">XML element</param>
		/// <returns>Text</returns>
		public static string GetText(XmlElement Xml)
		{
			string[] Rows = Xml.InnerText.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
			int i, c = Rows.Length;
			int Indentation = int.MaxValue;

			for (i = 0; i < c; i++)
			{
				string Row = Rows[i] = Rows[i].TrimEnd();

				// The first row begins directly after the start tag.

				if (i > 0 && !string.IsNullOrEmpty(Row))
					Indentation = Math.Min(Indentation, Row.Length - Row.TrimStart().Length);
			}

			for (i = 1; i < c; i++)
			{
				if (!string.IsNullOrEmpty(Rows[i]))
					Rows[i] = Rows[i].Substring(Indentation);
			}

			return string.Join("\n", Rows).Trim();
		}

		/// <summary>
		/// Gets the text of an element, on one row.
		/// </summary>
		/// <param name="Xml">XML element</param>
		/// <returns>Text</returns>
		public static string GetRow(XmlElement Xml)
		{
			return string.Join(" ", Xml.InnerText.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
		}

		/// <summary>
		/// Gets a required privilege.
		/// </summary>
		/// <param name="Xml">XML element</param>
		/// <returns>Privilege</returns>
		public static string GetPrivilege(XmlElement Xml)
		{
			string Privilege = Xml.InnerText.Trim();

			if (string.IsNullOrEmpty(Privilege))
				throw new Exception("A required privilege is empty.");

			return Privilege;
		}

		/// <summary>
		/// Gets an absolute URI.
		/// </summary>
		/// <param name="Xml">XML element</param>
		/// <returns>URI</returns>
		public static Uri GetUri(XmlElement Xml)
		{
			string s = Xml.InnerText.Trim();

			if (!UriArgument.TryParseUri(s, out Uri? Result))
				throw new Exception(Xml.LocalName + " is not an absolute URI: " + s);

			return Result;
		}

		/// <summary>
		/// Gets a meta-data value.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		/// <returns>Name and value.</returns>
		public static KeyValuePair<string, object> GetMetaData(XmlElement Xml)
		{
			string Name = XML.Attribute(Xml, "name");
			string Value = XML.Attribute(Xml, "value");
			string Type = XML.Attribute(Xml, "type");

			if (string.IsNullOrEmpty(Type))
				return new KeyValuePair<string, object>(Name, Value);

			if (!XmppEventReceptor.TryParse(Value, Type, out object Parsed))
				throw new Exception("Value of meta-data " + Name + " is not of type " + Type + ": " + Value);

			return new KeyValuePair<string, object>(Name, OutputValue.Normalize(Parsed) ?? Value);
		}
	}
}
