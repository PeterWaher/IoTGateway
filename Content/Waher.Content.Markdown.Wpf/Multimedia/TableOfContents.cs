using System.Threading.Tasks;
using System.Xml;
using Waher.Content.Markdown.Model;
using Waher.Content.Markdown.Model.BlockElements;
using Waher.Runtime.Collections;

namespace Waher.Content.Markdown.Wpf.Multimedia
{
	/// <summary>
	/// Table of Contents.
	/// </summary>
	public class TableOfContents : Model.Multimedia.TableOfContents, IMultimediaWpfXamlRenderer
	{
		/// <summary>
		/// Table of Contents.
		/// </summary>
		public TableOfContents()
		{
		}

		/// <summary>
		/// Generates WPF XAML for the multimedia content.
		/// </summary>
		/// <param name="Renderer">Renderer.</param>
		/// <param name="Items">Multimedia items.</param>
		/// <param name="ChildNodes">Child nodes.</param>
		/// <param name="AloneInParagraph">If the element is alone in a paragraph.</param>
		/// <param name="Document">Markdown document containing element.</param>
		public async Task RenderWpfXaml(WpfXamlRenderer Renderer, MultimediaItem[] Items, ChunkedList<MarkdownElement> ChildNodes, bool AloneInParagraph,
			MarkdownDocument Document)
		{
			if (!Document.BeginTableOfContents())
			{
				await Renderer.Render(ChildNodes);
				return;
			}

			try
			{
				XmlWriter Output = Renderer.XmlOutput;
				XamlSettings Settings = Renderer.XamlSettings;
				Header[] Headers = Document.Headers;
				int NrLevel1 = 0;
				int MaxLevel = 0;
				int i;

				foreach (Header Header in Headers)
				{
					if (Header.Level == 1)
						NrLevel1++;

					if (Header.Level > MaxLevel)
						MaxLevel = Header.Level;
				}

				int FirstLevel = NrLevel1 == 1 ? 2 : 1;		// A single level 1 header is the title of the document.
				int[] Numbers = new int[MaxLevel + 1];

				Output.WriteStartElement("Border");
				Output.WriteAttributeString("BorderThickness", CommonTypes.Encode(Settings.SectionBorderThickness));
				Output.WriteAttributeString("Margin", Settings.ParagraphMargins);
				Output.WriteAttributeString("Padding", Settings.SectionPadding.ToString());
				Output.WriteAttributeString("HorizontalAlignment", Renderer.Alignment.ToString());
				Output.WriteAttributeString("BorderBrush", Settings.TableOfContentsBorderColor);

				if (!string.IsNullOrEmpty(Settings.TableOfContentsBackgroundColor))
					Output.WriteAttributeString("Background", Settings.TableOfContentsBackgroundColor);

				Output.WriteStartElement("StackPanel");

				if (ChildNodes.HasFirstItem)
				{
					Output.WriteStartElement("TextBlock");
					Output.WriteAttributeString("TextWrapping", "Wrap");
					Output.WriteAttributeString("Margin", Settings.ParagraphMargins);
					Output.WriteAttributeString("TextAlignment", "Center");
					Output.WriteAttributeString("FontSize", Settings.HeaderFontSize[1].ToString());
					Output.WriteAttributeString("Foreground", Settings.HeaderForegroundColor[1]);

					await Renderer.Render(ChildNodes);

					Output.WriteEndElement();
				}

				foreach (Header Header in Headers)
				{
					if (Header.Level < FirstLevel)
						continue;

					Numbers[Header.Level]++;

					for (i = Header.Level + 1; i <= MaxLevel; i++)
						Numbers[i] = 0;

					Output.WriteStartElement("TextBlock");
					Output.WriteAttributeString("TextWrapping", "Wrap");
					Output.WriteAttributeString("Margin", ((Header.Level - FirstLevel) * Settings.TableOfContentsIndentation).ToString() + ",0,0,0");

					if (Renderer.Alignment != TextAlignment.Left)
						Output.WriteAttributeString("TextAlignment", "Left");	// Text alignment is inherited.

					for (i = FirstLevel; i <= Header.Level; i++)
					{
						if (Numbers[i] == 0)
							Numbers[i] = 1;		// Header levels can be skipped.

						Output.WriteValue(Numbers[i].ToString());
						Output.WriteValue(i < Header.Level ? "." : " ");
					}

					await Renderer.Render("#" + await Renderer.GetName(Header), null, Header.Children, Document);

					Output.WriteEndElement();
				}

				Output.WriteEndElement();
				Output.WriteEndElement();
			}
			finally
			{
				Document.EndTableOfContents();
			}
		}
	}
}
