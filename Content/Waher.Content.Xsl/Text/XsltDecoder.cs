using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Xsl;
using Waher.Runtime.Inventory;
using Waher.Script;

namespace Waher.Content.Xsl.Text
{
	/// <summary>
	/// XSLT decoder.
	/// </summary>
	public class XsltDecoder : IContentDecoder
	{
		private const string xsltNamespace = "http://www.w3.org/1999/XSL/Transform";
		private const int maxNrInstructions = 1000;

		/// <summary>
		/// XSLT decoder.
		/// </summary>
		public XsltDecoder()
		{
		}

		/// <summary>
		/// XML content types.
		/// </summary>
		public static readonly string[] XmlContentTypes = new string[]
		{
			"text/xsl",
			"application/xslt+xml"
		};

		/// <summary>
		/// XML file extensions.
		/// </summary>
		public static readonly string[] XmlFileExtensions = new string[]
		{
			"xsl",
			"xslt"
		};

		/// <summary>
		/// Supported content types.
		/// </summary>
		public string[] ContentTypes => XmlContentTypes;

		/// <summary>
		/// Supported file extensions.
		/// </summary>
		public string[] FileExtensions => XmlFileExtensions;

		/// <summary>
		/// If the decoder decodes an object with a given content type.
		/// </summary>
		/// <param name="ContentType">Content type to decode.</param>
		/// <param name="Grade">How well the decoder decodes the object.</param>
		/// <returns>If the decoder can decode an object with the given type.</returns>
		public bool Decodes(string ContentType, out Grade Grade)
		{
			if (Array.IndexOf(XmlContentTypes, ContentType) >= 0)
			{
				Grade = Grade.Excellent;
				return true;
			}
			else
			{
				Grade = Grade.NotAtAll;
				return false;
			}
		}

		/// <summary>
		/// Decodes an object.
		/// </summary>
		/// <param name="ContentType">Internet Content Type.</param>
		/// <param name="Data">Encoded object.</param>
		/// <param name="Encoding">Any encoding specified. Can be null if no encoding specified.</param>
		/// <param name="Fields">Any content-type related fields and their corresponding values.</param>
		///	<param name="BaseUri">Base URI, if any. If not available, value is null.</param>
		/// <param name="Progress">Optional progress reporting of encoding/decoding. Can be null.</param>
		/// <returns>Decoded object.</returns>
		public Task<ContentResponse> DecodeAsync(string ContentType, byte[] Data, Encoding Encoding,
			KeyValuePair<string, string>[] Fields, Uri BaseUri, ICodecProgress Progress)
		{
			CheckComplexity(Data);

			using (Stream f = new MemoryStream(Data))
			{
				using (XmlReader r = XmlReader.Create(f))
				{
					XslCompiledTransform Xslt = new XslCompiledTransform();
					Xslt.Load(r);

					return Task.FromResult(new ContentResponse(ContentType, Xslt, Data));
				}
			}
		}

		/// <summary>
		/// .NET compiles transforms recursively, and a stack overflow ends the process. Nested elements and parentheses add
		/// levels to the recursion, but so do operators and location steps in expressions, and instructions and declarations
		/// that follow or refer to each other.
		/// </summary>
		/// <param name="Data">Encoded XSLT document.</param>
		private static void CheckComplexity(byte[] Data)
		{
			int NrInstructions = 0;

			using (Stream f = new MemoryStream(Data))
			{
				using (XmlReader r = XmlReader.Create(f))
				{
					while (r.Read())
					{
						if (r.NodeType != XmlNodeType.Element)
							continue;

						if (r.Depth >= Expression.MaxNestingDepth)
							throw new Exception("XSLT nested too deeply.");

						bool IsInstruction = r.NamespaceURI == xsltNamespace;

						if (IsInstruction && ++NrInstructions > maxNrInstructions)
							throw new Exception("XSLT contains too many instructions.");

						while (r.MoveToNextAttribute())
						{
							// Attributes of other elements only contain expressions within braces.

							if ((IsInstruction || r.Value.IndexOf('{') >= 0) &&
								CountOperators(r.Value) > Expression.MaxNestingDepth)
							{
								throw new Exception("XSLT expression too complex.");
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// Counts everything in an expression that can add a level to the recursion.
		/// </summary>
		/// <param name="Text">Expression, or attribute containing expressions.</param>
		/// <returns>Number of parentheses, brackets, location steps and operators.</returns>
		private static int CountOperators(string Text)
		{
			int Result = 0;
			int i = 0;
			int c = Text.Length;

			while (i < c)
			{
				char ch = Text[i];

				if (char.IsLetter(ch) || ch == '_')
				{
					int Start = i++;

					while (i < c && (char.IsLetterOrDigit(ch = Text[i]) || ch == '_' || ch == '-' || ch == '.'))
						i++;

					switch (Text.Substring(Start, i - Start))
					{
						case "and":
						case "or":
						case "div":
						case "mod":
							Result++;
							break;
					}
				}
				else
				{
					i++;

					if ("([/|+-*=<>!".IndexOf(ch) >= 0)
						Result++;
				}
			}

			return Result;
		}

		/// <summary>
		/// Tries to get the content type of an item, given its file extension.
		/// </summary>
		/// <param name="FileExtension">File extension.</param>
		/// <param name="ContentType">Content type.</param>
		/// <returns>If the extension was recognized.</returns>
		public bool TryGetContentType(string FileExtension, out string ContentType)
		{
			switch (FileExtension.ToLower())
			{
				case "xsl":
				case "xslt":
					ContentType = "application/xslt+xml";
					return true;

				default:
					ContentType = string.Empty;
					return false;
			}
		}

		/// <summary>
		/// Tries to get the file extension of an item, given its Content-Type.
		/// </summary>
		/// <param name="ContentType">Content type.</param>
		/// <param name="FileExtension">File extension.</param>
		/// <returns>If the Content-Type was recognized.</returns>
		public bool TryGetFileExtension(string ContentType, out string FileExtension)
		{
			switch (ContentType.ToLower())
			{
				case "application/xslt+xml":
					FileExtension = "xslt";
					return true;

				default:
					FileExtension = string.Empty;
					return false;
			}
		}

	}
}
