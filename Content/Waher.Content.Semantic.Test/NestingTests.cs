using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text;
using Waher.Content.Xml;
using Waher.Script;

namespace Waher.Content.Semantic.Test
{
	/// <summary>
	/// The parsers are recursive, and documents are received from others. Without a limit, a short document with many nested
	/// levels, or one that refers to itself, exhausts the stack, which terminates the process.
	/// </summary>
	[TestClass]
	public class NestingTests
	{
		private const int Many = 50000;
		private const string RdfStart = "<r:RDF xmlns:r=\"http://www.w3.org/1999/02/22-rdf-syntax-ns#\" xmlns:x=\"http://x/\">";
		private const string RdfEnd = "</r:RDF>";

		private static string Nest(string Before, string Inner, string After, int Levels)
		{
			StringBuilder sb = new();

			sb.Insert(0, Before, Levels);
			sb.Append(Inner);
			sb.Insert(sb.Length, After, Levels);

			return sb.ToString();
		}

		private static void AssertTooDeep(Exception ex)
		{
			Assert.IsTrue(ex.Message.Contains("nested too deeply"), ex.Message);
		}

		[DataTestMethod]
		[DataRow("(", "1", ")", "")]
		[DataRow("[<http://x/c> ", "1", "]", "")]
		[DataRow("<<<http://x/a> <http://x/b> ", "1", ">>", "")]
		[DataRow("{| <http://x/c> 1 ", "", " |}", "1 ")]
		public void Test_01_Turtle(string Before, string Inner, string After, string Prefix)
		{
			Prefix = "<http://x/a> <http://x/b> " + Prefix;

			TurtleDocument Doc = new(Prefix + Nest(Before, Inner, After, 50) + " .");
			Assert.IsTrue(Doc.Any());

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
				AssertTooDeep(Assert.ThrowsException<ParsingException>(() => new TurtleDocument(Prefix + Nest(Before, Inner, After, Levels) + " .")));
		}

		[TestMethod]
		public void Test_02_Turtle_NotNested()
		{
			TurtleDocument Doc = new(Nest("[<http://x/c> (1 2)] . ", string.Empty, string.Empty, 1000));
			Assert.AreEqual(5000, Doc.Count());
		}

		[DataTestMethod]
		[DataRow("<x:p><r:Description>", "</r:Description></x:p>")]
		[DataRow("<x:p r:parseType=\"Resource\">", "</x:p>")]
		[DataRow("<x:p r:parseType=\"Collection\"><r:Description>", "</r:Description></x:p>")]
		public void Test_03_RDF(string Before, string After)
		{
			RdfDocument Doc = new(RdfStart + "<r:Description>" + Nest(Before, string.Empty, After, 40) + "</r:Description>" + RdfEnd);
			Assert.IsTrue(Doc.Any());

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
			{
				AssertTooDeep(Assert.ThrowsException<XmlNestingDepthException>(() =>
					new RdfDocument(RdfStart + "<r:Description>" + Nest(Before, string.Empty, After, Levels) + "</r:Description>" + RdfEnd)));
			}
		}

		[TestMethod]
		public void Test_04_RDF_RefersToItself()
		{
			AssertTooDeep(Assert.ThrowsException<Exception>(() => new RdfDocument(RdfStart +
				"<r:Description r:aboutEach=\"#a\"><r:Description r:ID=\"a\"><x:q>1</x:q></r:Description></r:Description>" +
				"<r:Description r:ID=\"a\"><x:q>1</x:q></r:Description>" + RdfEnd, new Uri("http://x/"))));
		}

		[DataTestMethod]
		[DataRow("[", "", "]", "", "")]
		[DataRow("{\"http://x/a\":", "1", "}", "", "")]
		[DataRow("[", "\"http://x/a\"", "]", "{\"@type\":", "}")]
		[DataRow("[", "{\"a\":\"http://x/a\"}", "]", "{\"@context\":", "}")]
		public async Task Test_05_JsonLd(string Before, string Inner, string After, string Prefix, string Suffix)
		{
			Assert.IsNotNull(await JsonLdDocument.CreateAsync(Prefix + Nest(Before, Inner, After, 50) + Suffix));

			foreach (int Levels in new int[] { Expression.MaxNestingDepth + 1, Many })
			{
				AssertTooDeep(await Assert.ThrowsExceptionAsync<Exception>(() =>
					JsonLdDocument.CreateAsync(Prefix + Nest(Before, Inner, After, Levels) + Suffix)));
			}
		}

		[DataTestMethod]
		[DataRow("{\"@context\":{\"a\":\"a\"},\"@type\":\"a\"}")]
		[DataRow("{\"@context\":{\"a\":{\"@id\":\"a\"}},\"@type\":\"a\"}")]
		[DataRow("{\"@context\":{\"x\":\"x:\"},\"@type\":\"x:a\"}")]
		public async Task Test_06_JsonLd_RefersToItself(string Json)
		{
			AssertTooDeep(await Assert.ThrowsExceptionAsync<Exception>(() => JsonLdDocument.CreateAsync(Json)));
		}

		[DataTestMethod]
		[DataRow("<uri>")]
		[DataRow("<literal>")]
		[DataRow("<triple><subject>")]
		public void Test_07_SparqlResultsXml(string Before)
		{
			string After = Before == "<triple><subject>" ? "</subject></triple>" : Before.Insert(1, "/");
			string Prefix = "<sparql xmlns=\"" + SparqlResultSet.Namespace + "\"><head><variable name=\"a\"/></head><results><result><binding name=\"a\">";
			string Suffix = "</binding></result></results></sparql>";

			AssertTooDeep(Assert.ThrowsException<XmlNestingDepthException>(() => new SparqlResultSet(Prefix + Nest(Before, "1", After, Many) + Suffix)));

			Prefix = "<sparql xmlns=\"" + SparqlResultSet.Namespace + "\"><head/><boolean>";
			Suffix = "</boolean></sparql>";

			AssertTooDeep(Assert.ThrowsException<XmlNestingDepthException>(() => new SparqlResultSet(Prefix + Nest(Before, "1", After, Many) + Suffix)));
			Assert.AreEqual(true, new SparqlResultSet(Prefix + "true" + Suffix).BooleanResult);
		}
	}
}
