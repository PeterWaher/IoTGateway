using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Abstract base class for input arguments.
	/// </summary>
	public abstract class Argument
	{
		/// <summary>
		/// Abstract base class for input arguments.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public Argument(XmlElement Xml)
		{
			this.Name = XML.Attribute(Xml, "name");
			this.Optional = XML.Attribute(Xml, "optional", false);
			this.Title = XML.Attribute(Xml, "title");
			this.Description = XML.Attribute(Xml, "description");
		}

		/// <summary>
		/// Name of argument
		/// </summary>
		public string Name { get; }

		/// <summary>
		/// If argument is optional
		/// </summary>
		public bool Optional { get; }

		/// <summary>
		/// Title of argument
		/// </summary>
		public string Title { get; }

		/// <summary>
		/// Description of argument
		/// </summary>
		public string Description { get; }
	}
}
