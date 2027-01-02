using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Waher.Persistence.Exceptions;
using Waher.Persistence.Files.Statistics;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;

#if !LW
namespace Waher.Persistence.Files.Test
#else
using Waher.Persistence.Files;

namespace Waher.Persistence.FilesLW.Test
#endif
{
	/// <summary>
	/// Tests repairs of collections with damaged objects. Objects that are not damaged must not be lost.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesRepairTests
	{
		private const string Folder = "DataRepair";
		private const string Collection = "Repaired";

		/// <summary>
		/// Number of objects in most tests. They have the numbers 1, 2, ..., and are stored in this order, in the same block.
		/// </summary>
		private const int NrObjects = 8;

		private FilesProvider provider;
		private ObjectBTreeFile file;

		[TestInitialize]
		public async Task TestInitialize()
		{
			DeleteFolder();
			await this.Open(1024);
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

		private async Task Open(int BlockSize)
		{
#if !LW
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", BlockSize, 10000, 8192, Encoding.UTF8, 10000, false, true);
#else
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", BlockSize, 10000, 8192, Encoding.UTF8, 10000);
#endif
			this.file = await this.provider.GetFile(Collection);
			await this.provider.GetIndexFile(this.file, RegenerationOptions.RegenerateIfIndexNotInstantiated, "Nr");
		}

		private async Task Reopen(int BlockSize)
		{
			await this.provider.DisposeAsync();
			DeleteFolder();
			await this.Open(BlockSize);
		}

		#region Tests

		/// <summary>
		/// Kinds of damage, and the numbers of the objects that are damaged.
		/// </summary>
		public static IEnumerable<object[]> DamagedObjects
		{
			get
			{
				foreach (string Kind in new string[] { "Contents", "TypeName", "End", "Longer", "Shorter", "NegativeBlob", "ObjectId", "Zeros", "Ones" })
				{
					foreach (string Damaged in new string[] { "1", "4", "8", "3, 4", "1, 2, 3", "7, 8" })
						yield return new object[] { Kind, Damaged };
				}

				// An object between two damaged objects is found, if it is known where it begins.

				yield return new object[] { "Contents", "2, 4, 6" };
				yield return new object[] { "TypeName", "1, 3, 5, 7" };
				yield return new object[] { "TypeName, Contents", "3, 5" };
				yield return new object[] { "Contents, TypeName", "3, 5" };
			}
		}

		/// <summary>
		/// Repairs a collection with damaged objects.
		/// </summary>
		/// <param name="Kind">How the objects are damaged. If there are several kinds, they are used in turn.</param>
		/// <param name="Damaged">Numbers of the damaged objects.</param>
		[TestMethod]
		[DynamicData(nameof(DamagedObjects))]
		public async Task DBFiles_Repair_01_DamagedObjects(string Kind, string Damaged)
		{
			int[] Numbers = [.. Damaged.Split(", ").Select(int.Parse)];
			string[] Kinds = Kind.Split(", ");

			await this.CreateObjects(NrObjects);
			await this.ChangeBlock(0, (Block) =>
			{
				Record[] Records = GetRecords(Block);

				for (int i = 0; i < Numbers.Length; i++)
					Damage(Block, Records[Numbers[i] - 1], Kinds[i % Kinds.Length]);
			});

			string Report = await this.Repair();

			await this.AssertObjects(Enumerable.Range(1, NrObjects).Except(Numbers));

			if (Kinds.All((s) => s == "Contents" || s == "TypeName" || s == "End"))
			{
				foreach (int Nr in Numbers)
					Assert.Contains("Unable to recover object with Object ID " + CreateId(Nr).ToString(), Report);
			}
		}

		/// <summary>
		/// Repairs a collection, where bytes have been added to, or removed from, an object, so that the objects after it have moved.
		/// </summary>
		/// <param name="Nr">Number of the object.</param>
		/// <param name="NrBytes">Number of bytes added. If negative, bytes are removed.</param>
		[TestMethod]
		[DataRow(1, 1)]
		[DataRow(1, -1)]
		[DataRow(4, 1)]
		[DataRow(4, 13)]
		[DataRow(4, 40)]
		[DataRow(4, -1)]
		[DataRow(4, -13)]
		[DataRow(4, -40)]
		[DataRow(7, 5)]
		[DataRow(7, -5)]
		public async Task DBFiles_Repair_02_MovedObjects(int Nr, int NrBytes)
		{
			await this.CreateObjects(NrObjects);
			await this.ChangeBlock(0, (Block) =>
			{
				Record[] Records = GetRecords(Block);
				int From = Records[Nr - 1].Contents + 1;
				int End = Records[^1].End;

				if (NrBytes > 0)
				{
					Assert.IsLessThanOrEqualTo(Block.Length, End + NrBytes);
					Array.Copy(Block, From, Block, From + NrBytes, End - From);
				}
				else
				{
					Array.Copy(Block, From - NrBytes, Block, From, End - From + NrBytes);
					Array.Clear(Block, End + NrBytes, -NrBytes);
				}
			});

			await this.Repair();
			await this.AssertObjects(Enumerable.Range(1, NrObjects).Except([Nr]));
		}

		/// <summary>
		/// Repairs a collection with many blocks, where an object is damaged in each block.
		/// </summary>
		/// <param name="Kind">How the objects are damaged.</param>
		[TestMethod]
		[DataRow("Contents")]
		[DataRow("TypeName")]
		[DataRow("Longer")]
		[DataRow("Ones")]
		[DataRow("Link")]
		public async Task DBFiles_Repair_03_ManyBlocks(string Kind)
		{
			const int Count = 1000;
			List<int> Left = [.. Enumerable.Range(1, Count)];

			await this.CreateObjects(Count);

			uint NrBlocks = (uint)(new FileInfo(this.file.FileName).Length / this.file.BlockSize);
			Assert.IsGreaterThan(50u, NrBlocks);

			for (uint i = 0; i < NrBlocks; i++)
			{
				await this.ChangeBlock(i, (Block) =>
				{
					Record[] Records = GetRecords(Block);
					Record Object = Records[Records.Length / 2];

					Damage(Block, Object, Kind);

					if (Kind != "Link")     // The object itself is not damaged.
						Left.Remove(GetNumber(Object.ObjectId));
				});
			}

			await this.Repair();
			await this.AssertObjects(Left);
		}

		/// <summary>
		/// Repairs a collection with a large object, which is stored in a file of its own.
		/// </summary>
		/// <param name="Kind">What is damaged.</param>
		/// <param name="Damaged">Number of the damaged object. Object 4 is the large object.</param>
		[TestMethod]
		[DataRow("Contents", 3)]
		[DataRow("Shorter", 3)]
		[DataRow("Ones", 3)]
		[DataRow("Longer", 4)]
		[DataRow("Shorter", 4)]
		[DataRow("HugeLength", 4)]
		[DataRow("BlobBlock", 4)]
		[DataRow("Ones", 4)]
		public async Task DBFiles_Repair_04_LargeObject(string Kind, int Damaged)
		{
			for (int Nr = 1; Nr <= NrObjects; Nr++)
				await this.provider.Insert(CreateObject(Nr, Nr == 4 ? new string('a', 20000) : GetText(Nr)));

			await this.ChangeBlock(0, (Block) => Damage(Block, GetRecords(Block)[Damaged - 1], Kind));

			long Allocated = GC.GetTotalAllocatedBytes(true);
			await this.Repair();
			Allocated = GC.GetTotalAllocatedBytes(true) - Allocated;

			await this.AssertObjects(Enumerable.Range(1, NrObjects).Except([Damaged]), 4);
			Assert.IsLessThan(500000000L, Allocated, "Memory was allocated, using the damaged length.");
		}

		/// <summary>
		/// Repairs a collection with a damaged object that contains a copy of another object, and bytes that look like empty objects.
		/// These are not objects in the collection.
		/// </summary>
		/// <param name="Kind">How the object is damaged.</param>
		[TestMethod]
		[DataRow("Contents")]
		[DataRow("TypeName")]
		[DataRow("Longer")]
		[DataRow("Shorter")]
		[DataRow("ObjectId")]
		public async Task DBFiles_Repair_05_ObjectInObject(string Kind)
		{
			await this.provider.Insert(CreateObject(99, "Copied"));

			byte[] Data = await this.file.LoadBlock(0);
			Record Copied = GetRecords(Data)[0];

			// An empty object consists of an Object ID, the length, and contents without type name and properties. Before each object, there is
			// a link to a block. Only the first empty object has a link that is not valid.

			byte[] Empty = [.. Enumerable.Repeat((byte)7, 16), 2, 0, 0];
			Data = [1, 2, 3, .. Data[Copied.Start..Copied.End], 255, 255, 255, 255, .. Empty, 0, 0, 0, 0, .. Empty, 0, 0, 0, 0, .. Empty, 255, 255, 255, 255];

			await this.Reopen(1024);

			for (int Nr = 1; Nr <= NrObjects; Nr++)
			{
				GenericObject Object = CreateObject(Nr, GetText(Nr));

				if (Nr == 4)
					Object["Data"] = Data;

				await this.provider.Insert(Object);
			}

			await this.ChangeBlock(0, (Block) =>
			{
				Record Object = GetRecords(Block)[3];

				if (Kind == "Contents")
					Object.End = Object.Contents + 4;

				Damage(Block, Object, Kind);
			});

			await this.Repair();
			await this.AssertObjects(Enumerable.Range(1, NrObjects).Except([4]));
		}

		/// <summary>
		/// Repairs a collection, where an object has been replaced by a copy of the object before it.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Repair_06_ObjectOccursTwice()
		{
			await this.CreateObjects(NrObjects);
			await this.ChangeBlock(0, (Block) =>
			{
				Record[] Records = GetRecords(Block);

				Assert.AreEqual(Records[3].End - Records[3].Start, Records[4].End - Records[4].Start);
				Array.Copy(Block, Records[3].Start, Block, Records[4].Start, Records[3].End - Records[3].Start);
			});

			string Report = await this.Repair();

			await this.AssertObjects(Enumerable.Range(1, NrObjects).Except([5]));
			Assert.Contains("Object with Object ID " + CreateId(4).ToString() + " occurred multiple times.", Report);
		}

		/// <summary>
		/// Repairs a collection, where a damaged object, or the contents after it, look like arrays in arrays, in thousands of levels.
		/// </summary>
		/// <param name="Kind">How the object is damaged.</param>
		[TestMethod]
		[DataRow("TypeName")]
		[DataRow("Shorter")]
		public async Task DBFiles_Repair_07_ManyLevels(string Kind)
		{
			await this.Reopen(8192);

			for (uint i = 0; i < 100; i++)
				await this.provider.GetFieldCode(null, "Name" + i.ToString());

			for (int Nr = 1; Nr <= NrObjects; Nr++)
				await this.provider.Insert(CreateObject(Nr, Nr == 4 ? new string('^', 3900) : GetText(Nr)));

			await this.ChangeBlock(0, (Block) =>
			{
				Record Object = GetRecords(Block)[3];

				if (Kind == "Shorter")
				{
					Block[Object.Length] = 0xe4;
					Block[Object.Length + 1] = 0;       // The length is 100, so the next object should begin inside the text.
				}
				else
					Array.Fill(Block, (byte)'^', Object.Contents, 100);     // The contents begin with the text.
			});

			await this.Repair();
			await this.AssertObjects(Enumerable.Range(1, NrObjects).Except([4]));
		}

		/// <summary>
		/// Computes statistics of a collection with damaged objects. This must not stop at the first one.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Repair_08_Statistics()
		{
			await this.CreateObjects(NrObjects);
			await this.ChangeBlock(0, (Block) =>
			{
				Record[] Records = GetRecords(Block);

				Damage(Block, Records[1], "Contents");
				Damage(Block, Records[4], "Contents");
			});

			KeyValuePair<FileStatistics, Dictionary<Guid, bool>> Result = await this.file.ComputeStatistics();

			Assert.IsTrue(Result.Key.IsCorrupt);
			Assert.AreEqual((uint)NrObjects, Result.Key.NrObjects);
			Assert.HasCount(2, Result.Key.Comments, string.Join("\r\n", Result.Key.Comments));

			for (int Nr = 1; Nr <= NrObjects; Nr++)
				Assert.IsTrue(Result.Value.ContainsKey(CreateId(Nr)), Nr.ToString());
		}

		/// <summary>
		/// A damaged object can refer to a collection that does not exist. The collection must not be created when reading the object.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Repair_09_UnknownCollection()
		{
			await Assert.ThrowsExactlyAsync<InconsistencyException>(() => this.provider.GetFieldName("Unknown", 1));

			Assert.DoesNotContain("Unknown", await this.provider.GetCollections());
			Assert.IsEmpty(Directory.GetFiles(Folder, "Unknown.*"));

			// The names of a collection are still available, if the collection has been dropped.

			ulong Code = await this.provider.GetFieldCode("Dropped", "Name");
			await this.provider.DropCollection("Dropped");
			Assert.AreEqual("Name", await this.provider.GetFieldName("Dropped", Code));

			await this.provider.DisposeAsync();
			await this.Open(1024);
			Assert.AreEqual("Name", await this.provider.GetFieldName("Dropped", Code));
		}

		/// <summary>
		/// Repairs a collection, where the contents of a block have been overwritten, from the middle of an object to the end of the block.
		/// </summary>
		/// <param name="Nr">Number of the first damaged object.</param>
		/// <param name="Value">Value of the bytes.</param>
		[TestMethod]
		[DataRow(1, 255)]
		[DataRow(4, 255)]
		[DataRow(8, 255)]
		[DataRow(4, 128)]
		[DataRow(8, 128)]
		[DataRow(4, 1)]
		[DataRow(8, 1)]
		[DataRow(4, 0)]
		[DataRow(8, 0)]
		public async Task DBFiles_Repair_10_EndOfBlock(int Nr, int Value)
		{
			await this.CreateObjects(NrObjects);
			await this.ChangeBlock(0, (Block) =>
			{
				int From = GetRecords(Block)[Nr - 1].Contents + 4;
				Array.Fill(Block, (byte)Value, From, Block.Length - From);
			});

			await this.Repair();
			await this.AssertObjects(Enumerable.Range(1, Nr - 1));
		}

		/// <summary>
		/// Repairs a collection, where the unused bytes of a block have been overwritten, so that the block seems to end in the middle of
		/// an object.
		/// </summary>
		/// <param name="NrBytes">Number of bytes of the last object that seem to be in the block.</param>
		[TestMethod]
		[DataRow(3)]
		[DataRow(4)]
		[DataRow(19)]
		[DataRow(20)]       // The length would begin after the end of the block.
		[DataRow(22)]       // The length would continue after the end of the block.
		[DataRow(26)]
		public async Task DBFiles_Repair_11_ObjectAfterEndOfBlock(int NrBytes)
		{
			await this.CreateObjects(NrObjects);
			await this.ChangeBlock(0, (Block) => EndInObject(Block, GetRecords(Block)[^1].End, NrBytes));

			await this.Repair();
			await this.AssertObjects(Enumerable.Range(1, NrObjects));
		}

		/// <summary>
		/// Computes statistics of a collection with many blocks, where a block seems to end in the middle of an object. The other blocks
		/// must be checked too.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Repair_12_StatisticsOfOtherBlocks()
		{
			const int Count = 100;
			Record[] Records;
			uint BlockIndex = 0;

			await this.CreateObjects(Count);

			while ((Records = GetRecords(await this.file.LoadBlock(BlockIndex)))[0].ObjectId != CreateId(1))
				BlockIndex++;

			// The last three objects in the first block are overwritten.

			await this.ChangeBlock(BlockIndex, (Block) => EndInObject(Block, Records[^3].Start, 22));

			KeyValuePair<FileStatistics, Dictionary<Guid, bool>> Result = await this.file.ComputeStatistics();

			Assert.IsTrue(Result.Key.IsCorrupt);

			foreach (int Nr in Enumerable.Range(1, Count).Except(Records[^3..].Select((Object) => GetNumber(Object.ObjectId))))
				Assert.IsTrue(Result.Value.ContainsKey(CreateId(Nr)), Nr.ToString());
		}

		#endregion

		#region Help methods

		/// <summary>
		/// Where an object is stored in a block.
		/// </summary>
		private class Record
		{
			/// <summary>
			/// Object ID
			/// </summary>
			public Guid ObjectId;

			/// <summary>
			/// Position of the block link, before the object.
			/// </summary>
			public int Start;

			/// <summary>
			/// Position of the length, after the Object ID.
			/// </summary>
			public int Length;

			/// <summary>
			/// Position of the contents.
			/// </summary>
			public int Contents;

			/// <summary>
			/// Position after the object.
			/// </summary>
			public int End;
		}

		/// <summary>
		/// Finds the objects in an undamaged block.
		/// </summary>
		/// <param name="Block">Block</param>
		/// <returns>Where the objects are stored.</returns>
		private static Record[] GetRecords(byte[] Block)
		{
			List<Record> Result = [];
			int Pos = 14;

			while (Pos + 21 <= Block.Length)
			{
				Record Object = new()
				{
					ObjectId = new Guid(Block.AsSpan(Pos + 4, 16)),
					Start = Pos,
					Length = Pos + 20
				};

				if (Object.ObjectId == Guid.Empty)
					break;

				int Length = 0;
				int Offset = 0;
				byte b;

				Pos = Object.Length;
				do
				{
					b = Block[Pos++];
					Length |= (b & 127) << Offset;
					Offset += 7;
				}
				while (b >= 128);

				Object.Contents = Pos;

				bool Large = Pos - Object.Start - 4 + Length > (Block.Length - 14) / 2 - 4;
				Pos += Large ? 4 : Length;

				Object.End = Pos;
				Result.Add(Object);
			}

			return [.. Result];
		}

		/// <summary>
		/// Damages an object.
		/// </summary>
		/// <param name="Block">Block</param>
		/// <param name="Object">Where the object is stored.</param>
		/// <param name="Kind">How the object is damaged.</param>
		private static void Damage(byte[] Block, Record Object, string Kind)
		{
			switch (Kind)
			{
				case "Contents":
					Array.Fill(Block, (byte)255, Object.Contents, Object.End - Object.Contents);
					break;

				case "TypeName":
					Block[Object.Contents] = 127;   // There is no such name. Only the repair notices this, ...
					Block[0] = Block[1] = 1;        // ... so the number of used bytes is changed too, to get the collection repaired.
					break;

				case "End":
					Block[Object.End - 1] = 127;
					break;

				case "Longer":
					Block[Object.Length] += 3;
					break;

				case "Shorter":
					Block[Object.Length] -= 3;
					break;

				case "NegativeBlob":
				case "HugeLength":
					Block[Object.Length] = 255;
					Block[Object.Length + 1] = 255;
					Block[Object.Length + 2] = 255;
					Block[Object.Length + 3] = 255;
					Block[Object.Length + 4] = (byte)(Kind == "HugeLength" ? 3 : 15);
					break;

				case "BlobBlock":
					Block[Object.Contents + 1] = 255;
					break;

				case "Link":
					Array.Clear(Block, Object.Start, 4);
					Block[Object.Start] = 1;
					break;

				case "ObjectId":
					Array.Clear(Block, Object.Start + 4, 16);
					break;

				case "Zeros":
					Array.Clear(Block, Object.Start, Object.End - Object.Start);
					break;

				case "Ones":
					Array.Fill(Block, (byte)255, Object.Start, Object.End - Object.Start);
					break;

				default:
					Assert.Fail("Unknown damage: " + Kind);
					break;
			}
		}

		/// <summary>
		/// Overwrites the end of a block with two objects that are damaged. The last one seems to continue after the end of the block.
		/// </summary>
		/// <param name="Block">Block</param>
		/// <param name="From">Where the two objects begin.</param>
		/// <param name="NrBytes">Number of bytes of the last object that seem to be in the block.</param>
		private static void EndInObject(byte[] Block, int From, int NrBytes)
		{
			int Length = Block.Length - From - 22 - NrBytes;

			Assert.IsGreaterThan(127, Length);

			Array.Fill(Block, (byte)255, From, Block.Length - From);
			Block[From + 20] = (byte)(Length | 128);
			Block[From + 21] = (byte)(Length >> 7);
		}

		private async Task ChangeBlock(uint BlockIndex, Action<byte[]> Change)
		{
			byte[] Block = (byte[])(await this.file.LoadBlock(BlockIndex)).Clone();
			Change(Block);
			await this.file.SaveBlock(BlockIndex, Block);
		}

		private static Guid CreateId(int Nr)
		{
			return new Guid(Nr, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1);
		}

		private static int GetNumber(Guid ObjectId)
		{
			return BitConverter.ToInt32(ObjectId.ToByteArray(), 0);
		}

		private static string GetText(int Nr)
		{
			return "This is the text of object number " + Nr.ToString("D4");
		}

		private static GenericObject CreateObject(int Nr, string Text)
		{
			return new GenericObject(Collection, "RepairedObject", CreateId(Nr),
				new KeyValuePair<string, object>("Nr", Nr),
				new KeyValuePair<string, object>("Text", Text));
		}

		private async Task CreateObjects(int Count)
		{
			for (int Nr = 1; Nr <= Count; Nr++)
				await this.provider.Insert(CreateObject(Nr, GetText(Nr)));
		}

		/// <summary>
		/// Repairs the database. Errors must be found in the collection, but not after the repair.
		/// </summary>
		/// <returns>Report of the repair.</returns>
		private async Task<string> Repair()
		{
			string Report = await this.Analyze(true, Collection);
			await this.Analyze(false);

			return Report;
		}

		private async Task<string> Analyze(bool Repair, params string[] Expected)
		{
			StringBuilder Report = new();
			string[] Found;

			using (XmlWriter Output = XmlWriter.Create(Report))
			{
				Found = await this.provider.Analyze(Output, string.Empty, Folder, false, Repair);
			}

			Assert.AreEqual(string.Join(", ", Expected), string.Join(", ", Found), Report.ToString());

			return Report.ToString();
		}

		/// <summary>
		/// Checks what objects there are in the collection, and in its index.
		/// </summary>
		/// <param name="Expected">Numbers of the objects.</param>
		/// <param name="Large">Number of the large object, if any.</param>
		private async Task AssertObjects(IEnumerable<int> Expected, int Large = 0)
		{
			string Numbers = string.Join(", ", Expected);

			foreach (bool UseIndex in new bool[] { false, true })
			{
				IEnumerable<GenericObject> Objects = UseIndex
					? await this.provider.Find<GenericObject>(Collection, 0, int.MaxValue, new FilterFieldGreaterThan("Nr", 0), "Nr")
					: await this.provider.Find<GenericObject>(Collection, 0, int.MaxValue, null);
				List<int> Found = [];

				foreach (GenericObject Object in Objects)
				{
					Assert.IsInstanceOfType<int>(Object["Nr"], "Object that was never stored: " + Object.ObjectId.ToString());

					int Nr = (int)Object["Nr"];

					Assert.AreEqual(CreateId(Nr), Object.ObjectId);
					Assert.AreEqual(Nr == Large ? new string('a', 20000) : GetText(Nr), Object["Text"]);
					Found.Add(Nr);
				}

				Assert.AreEqual(Numbers, string.Join(", ", Found));
			}

			Assert.AreEqual((ulong)Expected.Count(), await this.file.CountAsync);
			Assert.IsEmpty((await this.provider.GetCollections()).Except([Collection, "Default"]));
		}

		#endregion
	}
}
