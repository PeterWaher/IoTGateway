using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Waher.Persistence.Files.Statistics;
using Waher.Persistence.Filters;

#if !LW
using Waher.Persistence.Files.Test.Classes;

namespace Waher.Persistence.Files.Test
#else
using Waher.Persistence.Files;
using Waher.Persistence.FilesLW.Test.Classes;

namespace Waher.Persistence.FilesLW.Test
#endif
{
	/// <summary>
	/// Tests that files and indices have a correct structure after different sequences of operations. Blocks are small compared
	/// to the objects, so they are split and merged often.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesStructureTests
	{
		private const string Folder = "DataStructure";

		private FilesProvider provider;
		private ObjectBTreeFile file;
		private IndexBTreeFile index;

		[TestInitialize]
		public async Task TestInitialize()
		{
			DeleteFolder();

			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, 10000);
			this.file = await this.provider.GetFile("SizedObjects");
			this.index = await this.provider.GetIndexFile(this.file, RegenerationOptions.DontRegenerate, "Text");
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			await this.provider.DisposeAsync();
			DeleteFolder();
		}

		private static void DeleteFolder()
		{
			if (Directory.Exists(Folder))
				Directory.Delete(Folder, true);
		}

		/// <summary>
		/// Blocks are split when a replacement for the deleted object is searched for (operation 383).
		/// </summary>
		[TestMethod]
		public Task DBFiles_Structure_01_BlocksAddedWhenDeleting()
		{
			return this.TestObjectsOfAllSizes(1002212);
		}

		/// <summary>
		/// The deleted object is surrounded by blocks with one object each, and the three objects do not fit in one block
		/// (operation 60).
		/// </summary>
		[TestMethod]
		public Task DBFiles_Structure_02_BlocksCannotBeMerged()
		{
			return this.TestObjectsOfAllSizes(7003231);
		}

		/// <summary>
		/// The root block is replaced by its only child (operation 390), whose block is then reused.
		/// </summary>
		[TestMethod]
		public Task DBFiles_Structure_03_RootBlockReplaced()
		{
			return this.TestObjectsOfAllSizes(6005561);
		}

		[TestMethod]
		public Task DBFiles_Structure_04_LargeObjects()
		{
			return this.TestManySequences(250, 472, false);     // One to three objects per block.
		}

		[TestMethod]
		public Task DBFiles_Structure_05_LargeObjects_RandomOrder()
		{
			return this.TestManySequences(250, 472, true);
		}

		[TestMethod]
		public Task DBFiles_Structure_06_SimilarObjects()
		{
			return this.TestManySequences(290, 345, false);     // Three objects per block, if they fit.
		}

		[TestMethod]
		public Task DBFiles_Structure_07_SimilarObjects_RandomOrder()
		{
			return this.TestManySequences(290, 345, true);
		}

		/// <summary>
		/// Objects are not included in an index, if their values are too large. Values can become too large, and vice versa.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Structure_08_IndexedValueTooLarge()
		{
			string Large = new('x', 1000);
			SizedObject A = new() { ObjectId = CreateId(1), Text = "A" };
			SizedObject B = new() { ObjectId = CreateId(2), Text = Large };

			await this.provider.Insert(A, B);
			await this.AssertCorrect([A, B], "Inserted");

			A.Text = Large;
			await this.provider.Update(A);
			await this.AssertCorrect([A, B], "Value has become too large");

			B.Text = "B";
			await this.provider.Update(B);
			await this.AssertCorrect([A, B], "Value is no longer too large");

			Assert.HasCount(1, await this.provider.Find<SizedObject>(0, int.MaxValue, new FilterFieldEqualTo("Text", "B")));

			await this.provider.Delete(A, B);
			await this.AssertCorrect([], "Deleted");
		}

		/// <summary>
		/// An index is created, when there are objects in the collection whose values are too large for it.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Structure_09_IndexCreatedAfterwards()
		{
			List<SizedObject> Objects = [];

			for (int i = 1; i <= 100; i++)
			{
				Objects.Add(new SizedObject()
				{
					ObjectId = CreateId(i),
					Text = new string('x', i % 10 == 0 ? 1000 : i)
				});
			}

			await this.provider.Insert(Objects);

			this.index = await this.provider.GetIndexFile(this.file, RegenerationOptions.RegenerateIfFileNotFound, "-Text");
			await this.AssertCorrect(Objects, "Index created");
		}

		/// <summary>
		/// Performs a sequence of operations on objects of all sizes, one object at a time.
		/// </summary>
		/// <param name="Seed">Identifies the sequence of operations.</param>
		private async Task TestObjectsOfAllSizes(int Seed)
		{
			Random Random = new(Seed);
			List<SizedObject> Objects = [];
			int NrCreated = 0;

			for (int i = 1; i <= 400; i++)
			{
				int Operation = Random.Next(10);

				if (Operation < 6 || Objects.Count < 24)
				{
					SizedObject Object = new()
					{
						ObjectId = CreateId(++NrCreated),
						Text = CreateText()
					};

					Objects.Add(Object);
					await this.provider.Insert(Object);
				}
				else
				{
					SizedObject Object = Objects[Random.Next(Objects.Count)];

					if (Operation < 9)
					{
						Object.Text = CreateText();
						await this.provider.Update(Object);
					}
					else
					{
						Objects.Remove(Object);
						await this.provider.Delete(Object);
					}
				}
			}

			await this.AssertCorrect(Objects, "Seed " + Seed);

			string CreateText()
			{
				char ch = (char)('a' + Random.Next(26));
				return new string(ch, Random.Next(20) == 0 ? Random.Next(2000, 9000) : Random.Next(20, 400));
			}
		}

		/// <summary>
		/// Performs random sequences of operations on one or more objects at a time.
		/// </summary>
		/// <param name="MinSize">Smallest number of characters in an object.</param>
		/// <param name="MaxSize">Largest number of characters in an object, plus one.</param>
		/// <param name="RandomOrder">If objects should be inserted in random order (true), or be sorted (false).</param>
		private async Task TestManySequences(int MinSize, int MaxSize, bool RandomOrder)
		{
			for (int Seed = 1; Seed <= 50; Seed++)
			{
				Random Random = new(Seed);
				List<SizedObject> Objects = [];
				HashSet<int> Used = [];

				await this.file.ClearAsync();

				for (int i = 1; i <= 200; i++)
				{
					int Operation = Random.Next(10);
					int NrObjects = Random.Next(4) == 0 ? Random.Next(2, 9) : 1;

					if (Operation < 5 || Objects.Count < 24)
					{
						SizedObject[] New = new SizedObject[NrObjects];

						for (int j = 0; j < NrObjects; j++)
						{
							New[j] = new SizedObject()
							{
								ObjectId = CreateId(CreateNr()),
								Text = CreateText()
							};
						}

						Objects.AddRange(New);
						await this.provider.Insert(New);
					}
					else
					{
						int First = Random.Next(Objects.Count);
						SizedObject[] Selected = [.. Objects.Skip(First).Take(NrObjects)];

						if (Operation < 7)
						{
							foreach (SizedObject Object in Selected)
								Object.Text = CreateText();

							await this.provider.Update(Selected);
						}
						else
						{
							Objects.RemoveRange(First, Selected.Length);
							await this.provider.Delete(Selected);
						}
					}
				}

				await this.AssertCorrect(Objects, "Seed " + Seed);

				int CreateNr()
				{
					int Nr;

					do
					{
						Nr = RandomOrder ? Random.Next(1, 1000000) : Used.Count + 1;
					}
					while (!Used.Add(Nr));

					return Nr;
				}

				string CreateText()
				{
					return new string((char)('a' + Random.Next(26)), Random.Next(MinSize, MaxSize));
				}
			}
		}

		/// <summary>
		/// Creates an Object ID. Object IDs are sorted in the same order as the numbers.
		/// </summary>
		/// <param name="Nr">Object number.</param>
		/// <returns>Object ID</returns>
		private static Guid CreateId(int Nr)
		{
			return new Guid(1, (short)(Nr >> 16), (short)Nr, 0, 0, 0, 0, 0, 0, 0, 1);
		}

		/// <summary>
		/// Checks the structure of the file and its index, and that they contain the expected objects.
		/// </summary>
		private async Task AssertCorrect(List<SizedObject> Objects, string Message)
		{
			KeyValuePair<FileStatistics, Dictionary<Guid, bool>> File;
			FileStatistics Index;

			await this.file.BeginWrite();
			try
			{
				File = await this.file.ComputeStatisticsLocked();
				Index = await this.index.ComputeStatisticsLocked(File.Value);
			}
			finally
			{
				await this.file.EndWrite();
			}

			AssertCorrect(File.Key, Objects.Count, Message);
			AssertCorrect(Index, Objects.Count(Object => Object.Text.Length < 480), Message + " (index)");

			foreach (SizedObject Object in Objects)
			{
				SizedObject Object2 = await this.provider.TryLoadObject<SizedObject>(Object.ObjectId);

				Assert.IsNotNull(Object2, Message + ": Object not found: " + Object.ObjectId);
				Assert.AreEqual(Object.Text, Object2.Text, Message);
			}
		}

		private static void AssertCorrect(FileStatistics Statistics, int ExpectedNrObjects, string Message)
		{
			Assert.IsFalse(Statistics.HasComments, Message + ": " + string.Join(Environment.NewLine, Statistics.Comments));
			Assert.AreEqual((uint)ExpectedNrObjects, Statistics.NrObjects, Message);
		}
	}
}
