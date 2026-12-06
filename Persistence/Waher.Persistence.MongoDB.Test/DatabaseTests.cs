using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class DatabaseTests : PersistenceTestBase
	{
		private IDatabaseProvider previous;

		[TestInitialize]
		public void RegisterProvider()
		{
			this.previous = Database.Provider;
			Database.Register(this.Provider, false);
		}

		[TestCleanup]
		public void RestoreProvider()
		{
			Database.Register(this.previous, false);
		}

		[TestMethod]
		public async Task Test_01_InsertObjects()
		{
			int i;

			for (i = 1; i <= 5; i++)
			{
				await Database.Insert(new StringFields()
				{
					A = string.Empty,
					B = i.ToString(),
					C = null
				});
			}
		}

		[TestMethod]
		public async Task Test_02_FindAll()
		{
			SortedDictionary<Guid, StringFields> Expected = await this.CreateObjects(5);
			foreach (StringFields Obj in await Database.Find<StringFields>())
				Assert.IsTrue(Expected.Remove(Obj.ObjectId));
			Assert.IsEmpty(Expected);
		}

		[TestMethod]
		public async Task Test_03_PaginateWithoutExplicitSort()
		{
			await Database.Clear("StringFields");

			SortedDictionary<Guid, StringFields> Objects = await this.CreateObjects(100);

			await AssertAllEnumerated(await Database.Enumerate<StringFields>(20), Objects);
		}

		[TestMethod]
		public async Task Test_04_PaginateByAAscending()
		{
			await Database.Clear("StringFields");

			SortedDictionary<Guid, StringFields> Objects = await this.CreateObjects(100);

			await AssertAllEnumerated(await Database.Enumerate<StringFields>(20, "A"), Objects);
		}

		[TestMethod]
		public async Task Test_05_PaginateByBAscending()
		{
			await Database.Clear("StringFields");

			SortedDictionary<Guid, StringFields> Objects = await this.CreateObjects(100);

			await AssertAllEnumerated(await Database.Enumerate<StringFields>(20, "B"), Objects);
		}

		[TestMethod]
		public async Task Test_06_PaginateByADescending()
		{
			await Database.Clear("StringFields");

			SortedDictionary<Guid, StringFields> Objects = await this.CreateObjects(100);

			await AssertAllEnumerated(await Database.Enumerate<StringFields>(20, "-A"), Objects);
		}

		[TestMethod]
		public async Task Test_07_PaginateByBDescending()
		{
			await Database.Clear("StringFields");

			SortedDictionary<Guid, StringFields> Objects = await this.CreateObjects(100);

			await AssertAllEnumerated(await Database.Enumerate<StringFields>(20, "-B"), Objects);
		}

		private static async Task AssertAllEnumerated(PaginatedEnumerator<StringFields> e,
			SortedDictionary<Guid, StringFields> Objects)
		{
			while (await e.MoveNextAsync())
			{
				Assert.IsTrue(Objects.Remove(e.Current.ObjectId), "Object not found or has been earlier removed.");
			}

			Assert.IsEmpty(Objects);
		}

		private async Task<SortedDictionary<Guid, StringFields>> CreateObjects(int NrObjects)
		{
			SortedDictionary<Guid, StringFields> Result = [];

			await Database.StartBulk();
			try
			{
				while (NrObjects > 0)
				{
					StringFields Obj = new()
					{
						A = this.GenerateRandomString(10),
						B = this.GenerateRandomString(10),
						C = this.GenerateRandomString(10)
					};

					await Database.Insert(Obj);
					Result[Obj.ObjectId] = Obj;
					NrObjects--;
				}
			}
			finally
			{
				await Database.EndBulk();
			}

			return Result;
		}
	}
}
