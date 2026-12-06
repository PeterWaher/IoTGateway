using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Benchmark")]
	[DoNotParallelize]
	public class PersistenceBenchmarkTests : PersistenceTestBase
	{
		private const int BatchSize = 100;

		public TestContext TestContext { get; set; }

		[TestInitialize]
		public void EnableBenchmarks()
		{
			if (Environment.GetEnvironmentVariable("MONGODB_TEST_BENCHMARKS") != "1")
				Assert.Inconclusive("Set MONGODB_TEST_BENCHMARKS=1 to run the persistence benchmarks.");
		}

		[TestMethod]
		public async Task Test_01_Insert_10000()
		{
			Guid[] Ids = await this.InsertObjects(10000);
			await this.VerifyObjects(Ids, false, false);
		}

		[TestMethod]
		public async Task Test_02_Insert_100000()
		{
			Guid[] Ids = await this.InsertObjects(100000);
			await this.VerifyObjects(Ids, false, false);
		}

		[TestMethod]
		public async Task Test_03_Insert_1000000()
		{
			Guid[] Ids = await this.InsertObjects(1000000);
			await this.VerifyObjects(Ids, false, false);
		}

		[TestMethod]
		public async Task Test_04_Update_10000()
		{
			await this.UpdateObjects(10000, false);
		}

		[TestMethod]
		public async Task Test_05_Update_100000()
		{
			await this.UpdateObjects(100000, false);
		}

		[TestMethod]
		public async Task Test_06_Delete_10000()
		{
			await this.DeleteObjects(10000, false);
		}

		[TestMethod]
		public async Task Test_07_Delete_100000()
		{
			await this.DeleteObjects(100000, false);
		}

		[TestMethod]
		public async Task Test_08_IndexedUpdate_10000()
		{
			await this.UpdateObjects(10000, true);
		}

		[TestMethod]
		public async Task Test_09_IndexedUpdate_100000()
		{
			await this.UpdateObjects(100000, true);
		}

		[TestMethod]
		public async Task Test_10_IndexedDelete_10000()
		{
			await this.DeleteObjects(10000, true);
		}

		[TestMethod]
		public async Task Test_11_IndexedDelete_100000()
		{
			await this.DeleteObjects(100000, true);
		}

		private async Task<Guid[]> InsertObjects(int Count)
		{
			Guid[] Ids = new Guid[Count];
			Stopwatch Watch = Stopwatch.StartNew();

			await this.Provider.StartBulk();
			try
			{
				for (int i = 0; i < Count; i += BatchSize)
				{
					Simple[] Batch = new Simple[Math.Min(BatchSize, Count - i)];
					for (int j = 0; j < Batch.Length; j++)
					{
						Simple Obj = this.CreateSimple(this.MaxStringLength);
						Obj.Int = i + j;
						Obj.Byte = (byte)(i + j);
						Batch[j] = Obj;
					}

					await this.Provider.Insert(Batch);

					for (int j = 0; j < Batch.Length; j++)
						Ids[i + j] = Batch[j].ObjectId;
				}
			}
			finally
			{
				await this.Provider.EndBulk();
			}

			this.Report("Insert", Count, Watch);
			return Ids;
		}

		private async Task UpdateObjects(int Count, bool Indexed)
		{
			if (Indexed)
				await this.CreateIndices();

			Guid[] Ids = await this.InsertObjects(Count);
			Stopwatch Watch = Stopwatch.StartNew();

			for (int i = 0; i < Count; i++)
			{
				Simple Obj = this.CreateSimple(this.MaxStringLength);
				Obj.ObjectId = Ids[i];
				Obj.Int = ~i;
				Obj.Byte = (byte)(i + 1);
				await this.Provider.Update(Obj);
			}

			this.Report("Update", Count, Watch);
			await this.VerifyObjects(Ids, true, Indexed);
		}

		private async Task DeleteObjects(int Count, bool Indexed)
		{
			if (Indexed)
				await this.CreateIndices();

			Guid[] Ids = await this.InsertObjects(Count);
			new Random(1793).Shuffle(Ids);
			Stopwatch Watch = Stopwatch.StartNew();

			foreach (Guid Id in Ids)
				await this.Provider.Delete(new Simple() { ObjectId = Id });

			this.Report("Delete", Count, Watch);
			Assert.IsEmpty(await this.Provider.Find<Simple>(0, 1));
			if (Indexed)
				Assert.IsEmpty(await this.Provider.Find<Simple>(0, 1, "Byte", "-DateTime"));
		}

		private async Task VerifyObjects(Guid[] Ids, bool Updated, bool Indexed)
		{
			string[] Order = Indexed ? ["Byte", "-DateTime"] : ["ObjectId"];
			bool[] Seen = new bool[Ids.Length];
			int Count = 0;
			Simple Previous = null;
			Stopwatch Watch = Stopwatch.StartNew();
			IPage<Simple> Page = await this.Provider.FindFirst<Simple>(1000, Order);

			while (true)
			{
				foreach (Simple Obj in Page.Items)
				{
					int i = Updated ? ~Obj.Int : Obj.Int;
					Assert.IsTrue(i >= 0 && i < Ids.Length);
					Assert.IsFalse(Seen[i]);
					Assert.AreEqual(Ids[i], Obj.ObjectId);
					Assert.AreEqual((byte)(Updated ? i + 1 : i), Obj.Byte);

					if (Indexed && Previous is not null)
					{
						Assert.IsTrue(Previous.Byte < Obj.Byte ||
							(Previous.Byte == Obj.Byte && Previous.DateTime >= Obj.DateTime));
					}

					Seen[i] = true;
					Previous = Obj;
					Count++;
				}

				if (!Page.More)
					break;

				Page = await this.Provider.FindNext(Page);
			}

			Assert.AreEqual(Ids.Length, Count);
			this.Report("Read", Count, Watch);
		}

		private void Report(string Operation, int Count, Stopwatch Watch)
		{
			Watch.Stop();
			this.TestContext.WriteLine("{0} processed {1} objects in {2:F3} s ({3:F0} objects/s).",
				Operation, Count, Watch.Elapsed.TotalSeconds, Count / Watch.Elapsed.TotalSeconds);
		}
	}
}
