using Waher.Networking.Sniffers;

namespace Waher.Networking.Test
{
	/// <summary>
	/// Tests that discriminators, which can be names provided by clients, do not give access to other folders than
	/// the one for log files of that discriminator. When a log file is created, old files in its folder, and in the
	/// subfolders of that folder, are deleted.
	/// </summary>
	[TestClass]
	public sealed class XmlFileSnifferSetTests
	{
		private string folder = string.Empty;
		private string logFolder = string.Empty;
		private string oldFile = string.Empty;
		private string oldLogFile = string.Empty;
		private XmlFileSnifferSet? sniffers;

		[TestInitialize]
		public void TestInitialize()
		{
			this.folder = Path.Combine(Path.GetTempPath(), "XmlFileSnifferSetTests " + Guid.NewGuid().ToString());
			this.logFolder = Path.Combine(this.folder, "Logs");
			this.oldFile = CreateOldFile(this.folder, "Database");
			this.oldLogFile = CreateOldFile(this.logFolder, "other");

			this.sniffers = new XmlFileSnifferSet(this.logFolder, "Log.xml", TimeSpan.FromHours(1), 7,
				BinaryPresentationMethod.ByteCount);
		}

		private static string CreateOldFile(string Folder, string SubFolder)
		{
			DateTime Old = DateTime.Now.AddDays(-30);
			string FileName = Path.Combine(Folder, SubFolder, "Old.xml");

			Directory.CreateDirectory(Path.Combine(Folder, SubFolder));
			File.WriteAllText(FileName, "Old file.");
			File.SetCreationTime(FileName, Old);
			File.SetLastWriteTime(FileName, Old);
			File.SetLastAccessTime(FileName, Old);

			return FileName;
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			if (this.sniffers is not null)
			{
				foreach (XmlFileSniffer Sniffer in this.sniffers.Sniffers)
					await Sniffer.DisposeAsync();

				this.sniffers.Dispose();
				this.sniffers = null;
			}

			Directory.Delete(this.folder, true);
		}

		private async Task Log(string Discriminator)
		{
			this.sniffers!.Information(Discriminator, "Test");

			foreach (XmlFileSniffer Sniffer in this.sniffers.Sniffers)
				await Sniffer.FlushAsync();
		}

		private string[] GetNewFiles()
		{
			List<string> Result = [];

			foreach (string FileName in Directory.GetFiles(this.folder, "*.*", SearchOption.AllDirectories))
			{
				if (FileName != this.oldFile && FileName != this.oldLogFile)
					Result.Add(Path.GetRelativePath(this.folder, FileName));
			}

			return [.. Result];
		}

		[TestMethod]
		[DataRow("user")]
		[DataRow("first.last")]
		[DataRow("Not Authenticated")]
		public async Task Test_01_Name(string Discriminator)
		{
			await this.Log(Discriminator);

			CollectionAssert.AreEqual(new string[] { Path.Combine("Logs", Discriminator, "Log.xml") }, this.GetNewFiles());
			Assert.IsTrue(File.Exists(this.oldFile), "File outside of the folder for log files deleted.");
			Assert.IsTrue(File.Exists(this.oldLogFile), "Log file of other user deleted.");
		}

		[TestMethod]
		public async Task Test_02_OldFilesOfSameName()
		{
			await this.Log("other");

			Assert.IsTrue(File.Exists(this.oldFile), "File outside of the folder for log files deleted.");
			Assert.IsFalse(File.Exists(this.oldLogFile), "Old log file not deleted.");
		}

		[TestMethod]
		[DataRow(".")]
		[DataRow("..")]
		[DataRow("../Database")]
		[DataRow("..\\Database")]
		[DataRow("x/../..")]
		[DataRow("other.")]
		public async Task Test_03_NameOfOtherFolder(string Discriminator)
		{
			await this.Log(Discriminator);

			Assert.IsTrue(File.Exists(this.oldFile), "File outside of the folder for log files deleted.");
			Assert.IsTrue(File.Exists(this.oldLogFile), "Log file of other user deleted.");
			CollectionAssert.AreEqual(new string[] { Path.Combine("Logs", "Invalid Names", "Log.xml") }, this.GetNewFiles());
		}

		[TestMethod]
		public async Task Test_04_SeveralInvalidNames()
		{
			await this.Log("..");
			await this.Log("../Database");

			Assert.IsTrue(File.Exists(this.oldFile), "File outside of the folder for log files deleted.");
			Assert.IsTrue(File.Exists(this.oldLogFile), "Log file of other user deleted.");
			Assert.HasCount(2, this.GetNewFiles());
		}
	}
}
