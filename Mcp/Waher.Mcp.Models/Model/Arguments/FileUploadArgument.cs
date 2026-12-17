using System;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Mcp.Models.Model.Arguments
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
		/// <param name="Position">Argument position.</param>
		public FileUploadArgument(XmlElement Xml, int Position)
			: base(Xml, Position)
		{
			this.Accept = Xml.HasAttribute("accept") 
				? XML.Attribute(Xml, "accept")
				: (string?)null;

			this.Capture = Xml.HasAttribute("capture")
				? XML.Attribute(Xml, "capture", CaptureDirection.Environment)
				: (CaptureDirection?)null;
		}

		/// <summary>
		/// Type of argument
		/// </summary>
		public override Type ParameterType => typeof(object);

		/// <summary>
		/// Internet-Content Type(s) to accept.
		/// </summary>
		public string? Accept { get; }

		/// <summary>
		/// Camera capture direction.
		/// </summary>
		public CaptureDirection? Capture { get; }

		/// <summary>
		/// If argument has a default value.
		/// </summary>
		public override bool HasDefaultValue => false;

		/// <summary>
		/// Default value of argument.
		/// </summary>
		public override object? DefaultValue => null;

		/// <summary>
		/// Sets the value of the argument in a set of variables.
		/// </summary>
		public override void SetArgument(McpVariables Variables, object? Value)
		{
			Variables[this.Name] = Value;
		}
	}
}
