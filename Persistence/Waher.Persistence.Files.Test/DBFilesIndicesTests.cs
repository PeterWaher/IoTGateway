using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Waher.Persistence.Files.Statistics;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;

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
	/// Tests adding and removing indices, and dropping collections.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesIndicesTests
	{
		private const string Folder = "DataIndices";
		private const string Collection = "Objects";

		private FilesProvider provider;
		private int nrObjects;

		[TestInitialize]
		public Task TestInitialize()
		{
			DeleteFolder();
			return this.Open();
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

		private async Task Open()
		{
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, 10000);
		}

		private async Task Restart()
		{
			await this.provider.DisposeAsync();
			await this.Open();
		}

		/// <summary>
		/// Removes one of two indices.
		/// </summary>
		/// <param name="Index">Field names of index, separated by space.</param>
		[TestMethod]
		[DataRow("A")]
		[DataRow("-A")]
		[DataRow("A B")]
		[DataRow("-B A")]
		public async Task DBFiles_Indices_01_Remove(string Index)
		{
			await this.provider.AddIndex(Collection, Index.Split(' '));
			await this.provider.AddIndex(Collection, ["B"]);
			await this.Insert(20);
			await this.AssertIndices(Collection, 20, Index, "B");

			await this.provider.RemoveIndex(Collection, Index.Split(' '));
			await this.AssertIndices(Collection, 20, "B");

			await this.Insert(5);
			await this.AssertIndices(Collection, 25, "B");

			await this.Restart();
			await this.AssertIndices(Collection, 25, "B");
		}

		[TestMethod]
		public async Task DBFiles_Indices_02_RemoveUnknown()
		{
			await this.provider.AddIndex(Collection, ["A"]);
			await this.provider.AddIndex(Collection, ["-B", "A"]);
			await this.Insert(5);

			await this.provider.RemoveIndex(Collection, ["-A"]);
			await this.provider.RemoveIndex(Collection, ["B", "A"]);
			await this.provider.RemoveIndex(Collection, ["-B"]);
			await this.provider.RemoveIndex(Collection, ["C"]);
			await this.AssertIndices(Collection, 5, "A", "-B A");

			await this.provider.RemoveIndex("OtherObjects", ["A"]);
			CollectionAssert.DoesNotContain(await this.provider.GetCollections(), "OtherObjects");
		}

		/// <summary>
		/// Objects are saved when there is no index.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Indices_03_RemoveAndAddAgain()
		{
			await this.provider.AddIndex(Collection, ["A"]);
			await this.Insert(10);
			await this.provider.RemoveIndex(Collection, ["A"]);
			await this.Insert(10);
			await this.provider.AddIndex(Collection, ["A"]);
			await this.AssertIndices(Collection, 20, "A");

			await this.Restart();
			await this.AssertIndices(Collection, 20, "A");
		}

		/// <summary>
		/// An index is created, when there already is a file with that name. It does not contain all objects.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Indices_04_OldIndexFile()
		{
			await this.provider.AddIndex(Collection, ["A"]);
			await this.Insert(10);

			string FileName = this.provider.GetIndexFileName(await this.provider.GetFile(Collection), "A");

			await this.provider.DisposeAsync();
			byte[] Index = await File.ReadAllBytesAsync(FileName);
			await this.Open();

			await this.provider.RemoveIndex(Collection, ["A"]);
			Assert.IsFalse(File.Exists(FileName));

			await this.Insert(10);
			await File.WriteAllBytesAsync(FileName, Index);
			await this.provider.AddIndex(Collection, ["A"]);
			await this.AssertIndices(Collection, 20, "A");
		}

		[TestMethod]
		public async Task DBFiles_Indices_05_GetIndices()
		{
			await this.provider.AddIndex(Collection, ["A"]);
			await this.provider.AddIndex(Collection, ["-A", "B"]);
			await this.provider.AddIndex(Collection, ["B", "-A"]);
			await this.AssertIndices(Collection, 0, "A", "-A B", "B -A");

			Assert.IsEmpty(await this.provider.GetIndices("OtherObjects"));
			CollectionAssert.DoesNotContain(await this.provider.GetCollections(), "OtherObjects");
		}

		/// <summary>
		/// The class declares two indices, which are created again when the collection is used again.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Indices_06_DropCollection()
		{
			await InsertStringFields(10);
			await this.provider.AddIndex("StringFields", ["-C"]);
			await this.AssertIndices("StringFields", 10, "A B", "B A", "-C");

			await this.provider.DropCollection("StringFields");
			await this.provider.DropCollection("StringFields");

			CollectionAssert.DoesNotContain(await this.provider.GetCollections(), "StringFields");
			Assert.IsEmpty(Directory.GetFiles(Folder, "StringFields*.btree"));
			Assert.IsEmpty(Directory.GetFiles(Folder, "StringFields*.blob"));
			Assert.IsEmpty(Directory.GetFiles(Folder, "StringFields*.index"));

			await InsertStringFields(5);
			await this.AssertIndices("StringFields", 5, "A B", "B A");

			await this.Restart();
			await this.AssertIndices("StringFields", 5, "A B", "B A");

			async Task InsertStringFields(int Count)
			{
				for (int i = 0; i < Count; i++)
					await this.provider.Insert(new StringFields() { A = "A" + i, B = "B" + i });
			}
		}

		[TestMethod]
		public async Task DBFiles_Indices_07_DropDefaultCollection()
		{
			await this.provider.AddIndex(string.Empty, ["A"]);
			await this.provider.Insert(new GenericObject(string.Empty, string.Empty, Guid.Empty, new KeyValuePair<string, object>("A", 1)));
			await this.provider.DropCollection(string.Empty);
			await this.provider.Insert(new GenericObject(string.Empty, string.Empty, Guid.Empty, new KeyValuePair<string, object>("A", 2)));

			GenericObject Object = (await this.provider.Find<GenericObject>("Default", 0, 10, (Filter)null)).Single();
			Assert.AreEqual(2, Object["A"]);
		}

		/// <summary>
		/// Fields are stored using numbers, which are used by serializers, and by objects embedded in other collections. They must
		/// not change, when a collection is dropped and used again.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Indices_08_FieldNamesAfterDroppingCollection()
		{
			// Fields get their numbers in another order than in the class.

			await this.provider.Insert(new GenericObject("OrderLines", string.Empty, Guid.Empty,
				new KeyValuePair<string, object>("Size", "S"),
				new KeyValuePair<string, object>("Color", "Red"),
				new KeyValuePair<string, object>("Product", "Hat")));

			await this.provider.Insert(new Order() { Line = CreateOrderLine() });
			await this.provider.Insert(CreateOrderLine());

			await this.provider.DropCollection("OrderLines");
			await AssertCorrect(false);

			await this.provider.Insert(CreateOrderLine());
			await AssertCorrect(true);

			await this.Restart();
			await AssertCorrect(true);

			static OrderLine CreateOrderLine()
			{
				return new OrderLine() { Product = "Shoe", Color = "Blue", Size = "XL" };
			}

			async Task AssertCorrect(bool HasOrderLine)
			{
				string Expected = CreateOrderLine().ToString();

				Order Order = (await this.provider.Find<Order>(0, 10)).Single();
				Assert.AreEqual(Expected, Order.Line.ToString());

				GenericObject Generic = (await this.provider.Find<GenericObject>("Orders", 0, 10, (Filter)null)).Single();
				Generic = (GenericObject)Generic["Line"];
				Assert.AreEqual("Shoe", Generic["Product"]);
				Assert.AreEqual("Blue", Generic["Color"]);
				Assert.AreEqual("XL", Generic["Size"]);

				if (HasOrderLine)
				{
					OrderLine Line = (await this.provider.Find<OrderLine>(0, 10)).Single();
					Assert.AreEqual(Expected, Line.ToString());
				}
			}
		}

		/// <summary>
		/// Objects are saved, found and deleted, while indices are added and removed, and the collection is dropped.
		/// </summary>
		/// <param name="Drop">If the collection is to be dropped.</param>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task DBFiles_Indices_09_ChangedWhileInUse(bool Drop)
		{
			string[][] Indices = [["A"], ["-B"], ["B", "A"]];
			Random Random = new(1);

			await this.provider.AddIndex(Collection, ["A", "B"]);

			Task Work = Task.WhenAll(Enumerable.Range(1, 4).Select(i => Task.Run(() => Use(new Random(i)))));

			while (!Work.IsCompleted)
			{
				string[] Index = Indices[Random.Next(Indices.Length)];

				if (Drop && Random.Next(5) == 0)
					await this.provider.DropCollection(Collection);
				else if (Random.Next(2) == 0)
					await this.provider.AddIndex(Collection, Index);
				else
					await this.provider.RemoveIndex(Collection, Index);

				await Task.Delay(Random.Next(5));
			}

			await Work;

			int NrObjects = (await this.provider.Find<GenericObject>(Collection, 0, int.MaxValue, (Filter)null)).Count();
			string[] Remaining = [.. (await this.provider.GetIndices(Collection)).Select(Index => string.Join(" ", Index))];

			await this.AssertIndices(Collection, NrObjects, Remaining);
			await this.Restart();
			await this.AssertIndices(Collection, NrObjects, Remaining);

			async Task Use(Random Random)
			{
				for (int i = 0; i < 300; i++)
				{
					try
					{
						int A = Random.Next(20);

						switch (Random.Next(4))
						{
							case 0:
								foreach (object Object in await this.provider.Find(Collection, 0, 10, new FilterFieldEqualTo("A", A)))
									Assert.AreEqual(A, ((GenericObject)Object)["A"]);
								break;

							case 1:
								await this.provider.FindDelete(Collection, 0, 1, new FilterFieldEqualTo("A", A));
								break;

							default:
								await this.provider.Insert(CreateObject(A, Random.Next(1000)));
								break;
						}
					}
					catch (ObjectDisposedException) when (Drop)
					{
						// Collection was dropped, when waiting for access to it.
					}
				}
			}
		}

		/// <summary>
		/// A collection that cannot be dropped, can be used and dropped later.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Indices_10_FileCannotBeDeleted()
		{
			if (!OperatingSystem.IsWindows())
				Assert.Inconclusive("Files that are read-only can be deleted.");

			await this.provider.AddIndex(Collection, ["A"]);
			await this.Insert(10);

			string FileName = (await this.provider.GetFile(Collection)).FileName;

			File.SetAttributes(FileName, FileAttributes.ReadOnly);
			try
			{
				await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => this.provider.DropCollection(Collection));
				await Assert.ThrowsExactlyAsync<UnauthorizedAccessException>(() => this.Insert(1));
			}
			finally
			{
				File.SetAttributes(FileName, FileAttributes.Normal);
			}

			await this.Insert(1);
			await this.AssertIndices(Collection, 11);

			await this.provider.DropCollection(Collection);
			Assert.IsFalse(File.Exists(FileName));
		}

		private async Task Insert(int Count)
		{
			for (int i = 0; i < Count; i++)
			{
				await this.provider.Insert(CreateObject(this.nrObjects % 7, this.nrObjects));
				this.nrObjects++;
			}
		}

		private static GenericObject CreateObject(int A, int B)
		{
			return new GenericObject(Collection, string.Empty, Guid.Empty,
				new KeyValuePair<string, object>("A", A),
				new KeyValuePair<string, object>("B", B));
		}

		/// <summary>
		/// Checks that a collection has the expected indices, and that each one contains all objects.
		/// </summary>
		/// <param name="CollectionName">Name of collection.</param>
		/// <param name="NrObjects">Expected number of objects.</param>
		/// <param name="Indices">Expected indices. Field names are separated by space.</param>
		private async Task AssertIndices(string CollectionName, int NrObjects, params string[] Indices)
		{
			ObjectBTreeFile File = await this.provider.GetFile(CollectionName);
			string[][] Found = await this.provider.GetIndices(CollectionName);

			CollectionAssert.AreEquivalent(Indices, Found.Select(Index => string.Join(" ", Index)).ToArray());
			Assert.HasCount(Indices.Length, Directory.GetFiles(Folder, CollectionName + ".*.index"));

			await File.BeginWrite();
			try
			{
				KeyValuePair<FileStatistics, Dictionary<Guid, bool>> P = await File.ComputeStatisticsLocked();
				AssertCorrect(P.Key, NrObjects, CollectionName);

				foreach (IndexBTreeFile Index in File.Indices)
					AssertCorrect(await Index.ComputeStatisticsLocked(P.Value), NrObjects, string.Join(" ", Index.FieldNames));
			}
			finally
			{
				await File.EndWrite();
			}
		}

		private static void AssertCorrect(FileStatistics Statistics, int ExpectedNrObjects, string Message)
		{
			Assert.IsFalse(Statistics.HasComments, Message + ": " + string.Join(Environment.NewLine, Statistics.Comments));
			Assert.AreEqual((uint)ExpectedNrObjects, Statistics.NrObjects, Message);
		}
	}
}
