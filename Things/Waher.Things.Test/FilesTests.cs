using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Waher.Runtime.IO;

namespace Waher.Things.Test
{
	/// <summary>
	/// Tests that names from external sources cannot be used to refer to other files and folders than the ones
	/// with those names.
	/// </summary>
	[TestClass]
	public class FilesTests
	{
		private string folder;

		[TestInitialize]
		public void TestInitialize()
		{
			this.folder = Path.Combine(Path.GetTempPath(), "FilesTests " + Guid.NewGuid().ToString());
			Directory.CreateDirectory(this.folder);
			this.folder = Path.GetFullPath(this.folder);
		}

		[TestCleanup]
		public void TestCleanup()
		{
			Directory.Delete(this.folder, true);
		}

		[TestMethod]
		[DataRow("a")]
		[DataRow("a.txt")]
		[DataRow("a b.txt")]
		[DataRow("a..b.txt")]
		[DataRow("a~1.txt")]
		[DataRow(".a")]
		[DataRow("\u00E5\u00E4\u00F6.txt")]
		public void Test_01_Name(string Name)
		{
			string Expected = Path.Combine(this.folder, Name);

			Assert.IsTrue(Files.TryGetPath(this.folder, Name, out string FullPath));
			Assert.AreEqual(Expected, FullPath);

			Assert.IsTrue(Files.TryGetPath(this.folder + Path.DirectorySeparatorChar, Name, out FullPath));
			Assert.AreEqual(Expected, FullPath);

			// The name of an existing file

			File.WriteAllText(Expected, "Test");

			Assert.IsTrue(Files.TryGetPath(this.folder, Name, out FullPath));
			Assert.AreEqual(Expected, FullPath);
		}

		[TestMethod]
		public void Test_02_NameInSubfolder()
		{
			Assert.IsTrue(Files.TryGetPath(this.folder, ["a", "b c", "d.txt"], out string FullPath));
			Assert.AreEqual(Path.Combine(this.folder, "a", "b c", "d.txt"), FullPath);
		}

		[TestMethod]
		[DataRow(null)]
		[DataRow("")]
		[DataRow(".")]
		[DataRow("..")]
		[DataRow("a/b")]
		[DataRow("/a")]
		[DataRow("../a")]
		[DataRow("a/../../b")]
		public void Test_03_NotAName(string Name)
		{
			this.AssertNotAccepted(Name);
		}

		[TestMethod]
		[DataRow("a\\b")]
		[DataRow("\\a")]
		[DataRow("..\\a")]
		[DataRow("C:a")]
		[DataRow("C:\\a")]
		[DataRow("a.txt:b")]
		[DataRow("a.txt::$DATA")]
		[DataRow("a.txt.")]
		[DataRow("a.txt ")]
		[DataRow("a.txt. .")]
		[DataRow("...")]
		[DataRow(" ")]
		public void Test_04_NotAName_Windows(string Name)
		{
			if (Path.DirectorySeparatorChar != '\\')
				Assert.Inconclusive("Only applies to Windows.");

			this.AssertNotAccepted(Name);
		}

		private void AssertNotAccepted(string Name)
		{
			Assert.IsFalse(Files.TryGetPath(this.folder, Name, out string FullPath));
			Assert.IsNull(FullPath);

			Assert.IsFalse(Files.TryGetPath(this.folder, ["a", Name], out FullPath));
			Assert.IsNull(FullPath);

			Assert.IsFalse(Files.TryGetPath(this.folder, [Name, "a"], out FullPath));
			Assert.IsNull(FullPath);
		}

		[TestMethod]
		public void Test_05_ShortName_Windows()
		{
			const string LongName = "Long file name.text";
			const string ShortName = "LONGFI~1.TEX";

			File.WriteAllText(Path.Combine(this.folder, LongName), "Test");

			if (!File.Exists(Path.Combine(this.folder, ShortName)))
				Assert.Inconclusive("Short file names are not used on this volume.");

			Assert.IsTrue(Files.TryGetPath(this.folder, LongName, out _));
			Assert.IsFalse(Files.TryGetPath(this.folder, ShortName, out _));
		}

		[TestMethod]
		[DataRow("a")]
		[DataRow("first.last")]
		[DataRow(".a")]
		[DataRow("a b")]
		[DataRow("a@b")]
		[DataRow("a~b")]
		[DataRow("a~")]
		[DataRow("\u00E5\u00E4\u00F6")]
		[DataRow("console")]
		[DataRow("com")]
		[DataRow("com10")]
		[DataRow("a.con")]
		public void Test_06_SafeName(string Name)
		{
			Assert.IsTrue(Files.IsSafeName(Name));
			Assert.IsTrue(Files.TryGetPath(this.folder, Name, out string FullPath));
			Assert.AreEqual(Path.Combine(this.folder, Name), FullPath);
		}

		[TestMethod]
		[DataRow(null)]
		[DataRow("")]
		[DataRow(" ")]
		[DataRow(".")]
		[DataRow("..")]
		[DataRow("...")]
		[DataRow("a.")]
		[DataRow("a ")]
		[DataRow("a..b")]
		[DataRow("a/b")]
		[DataRow("a\\b")]
		[DataRow("../a")]
		[DataRow("..\\a")]
		[DataRow("C:a")]
		[DataRow("a::$DATA")]
		[DataRow("a%2Fb")]
		[DataRow("a%00")]
		[DataRow("a\0b")]
		[DataRow("a\nb")]
		[DataRow("a*")]
		[DataRow("a?")]
		[DataRow("a<b")]
		[DataRow("a>b")]
		[DataRow("a|b")]
		[DataRow("a\"b")]
		[DataRow("LONGFI~1")]
		[DataRow("LONGFI~1.TEX")]
		[DataRow("con")]
		[DataRow("NUL")]
		[DataRow("Aux.txt")]
		[DataRow("prn .txt")]
		[DataRow("CONIN$")]
		[DataRow("com1")]
		[DataRow("LPT9.a.b")]
		[DataRow("com\u00B2")]
		public void Test_07_NotSafeName(string Name)
		{
			// The result is the same in all operating systems.

			Assert.IsFalse(Files.IsSafeName(Name));
		}
	}
}
