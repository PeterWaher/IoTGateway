using System.Xml;
using Waher.Content.Xml;

namespace Waher.Mcp.Models.Model
{
	/// <summary>
	/// Camera capture enumeration
	/// </summary>
	public enum CaptureDirection
	{
		/// <summary>
		/// Capture user
		/// </summary>
		User,

		/// <summary>
		/// Capture environment
		/// </summary>
		Environment
	}

	/// <summary>
	/// Represents a file upload input argument.
	/// </summary>
	public class FileUploadArgument : Argument
	{
		/// <summary>
		/// Represents a file upload input argument.
		/// </summary>
		/// <param name="Xml">XML definition</param>
		public FileUploadArgument(XmlElement Xml)
			: base(Xml)
		{
			this.Accept = Xml.HasAttribute("accept") 
				? XML.Attribute(Xml, "accept")
				: (string?)null;

			this.Capture = Xml.HasAttribute("capture")
				? XML.Attribute(Xml, "capture", CaptureDirection.Environment)
				: (CaptureDirection?)null;
		}

		/// <summary>
		/// Internet-Content Type(s) to accept.
		/// </summary>
		public string? Accept { get; }

		/// <summary>
		/// Camera capture direction.
		/// </summary>
		public CaptureDirection? Capture { get; }
	}
}
