using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Content.Html.Test
{
	/// <summary>
	/// Pages from others can contain any number of nested levels. Recursive processing would exhaust the stack, which
	/// terminates the process.
	/// </summary>
	[TestClass]
	public class HtmlNestingTests
	{
		private const int Many = 50000;

		private static string Nest(string Before, string Inner, string After, int Levels)
		{
			StringBuilder sb = new();

			sb.Insert(0, Before, Levels);
			sb.Append(Inner);
			sb.Insert(sb.Length, After, Levels);

			return sb.ToString();
		}

		[TestMethod]
		public void Test_01_InnerText()
		{
			HtmlDocument Doc = new("<html><body><p>a<b>b<i>c</i>d<br/><i></i></b>e &amp; f<![CDATA[g]]><!-- h --></p><p>i</p></body></html>");

			Assert.AreEqual("abcde & fgi", Doc.Body.InnerText);
			Assert.AreEqual("abcde & fg", ((HtmlElement)Doc.Body.Children.First()).InnerText);
		}

		[TestMethod]
		public void Test_02_InnerText_Nested()
		{
			HtmlDocument Doc = new("<html><head><title>" + Nest("<b>x", "y", "z</b>", Many) + "</title></head><body>" +
				Nest("<div>", "a", "</div>", Many) + "</body></html>");

			Assert.AreEqual(new string('x', Many) + "y" + new string('z', Many), Doc.Title.InnerText);
			Assert.AreEqual(Doc.Title.InnerText, Doc.GetMetaData().Title);
			Assert.AreEqual("a", Doc.Body.InnerText);
		}

		[TestMethod]
		public void Test_03_Export()
		{
			string Max = Nest("<a>", "b", "</a>", Expression.MaxNestingDepth);
			HtmlDocument Doc = new(Max);
			StringBuilder sb = new();

			Doc.Export(sb);
			Assert.AreEqual(Max, sb.ToString(), true);
			XML.ParseXml(sb.ToString(), true);

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
			{
				Doc = new HtmlDocument(Nest("<a>", "b", "</a>", Levels));
				Assert.ThrowsExactly<XmlNestingDepthException>(() => Doc.Export(new StringBuilder()));

				using XmlWriter Output = XmlWriter.Create(new StringBuilder());
				Assert.ThrowsExactly<XmlNestingDepthException>(() => Doc.Root.Export(Output, new Dictionary<string, string>()));
			}
		}
	}
}
