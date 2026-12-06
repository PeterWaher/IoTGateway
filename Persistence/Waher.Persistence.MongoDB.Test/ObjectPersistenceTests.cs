using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Persistence.MongoDB.Test.Classes;
using Waher.Persistence.Serialization;
using Waher.Security;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class ObjectPersistenceTests : PersistenceTestBase
	{
		[TestMethod]
		public async Task Test_01_InsertAssignsObjectId()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			Assert.AreNotEqual(Guid.Empty, Obj.ObjectId);
			Assert.HasCount(1, await this.Provider.Find<Simple>(0, int.MaxValue));
		}

		[TestMethod]
		public async Task Test_02_RejectDuplicateInsert()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			await Assert.ThrowsAsync<Exception>(() => this.Provider.Insert(Obj));
			Assert.HasCount(1, await this.Provider.Find<Simple>(0, 2));
		}

		[TestMethod]
		public async Task Test_03_LoadByCollectionAndId()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			object Loaded = await this.Provider.TryLoadObject("Default", Obj.ObjectId);
			Assert.IsNotNull(Loaded);
			GenericObject GenObj = await this.Provider.Generalize(Loaded);

			await this.AssertGeneralizedSimple(Obj, GenObj);
			AssertEqual(Obj, Assert.IsInstanceOfType<Simple>(await this.Provider.Specialize(GenObj)));
		}

		[TestMethod]
		public async Task Test_04_LoadByTypeAndId()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			AssertEqual(Obj, await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
		}

		[TestMethod]
		public async Task Test_05_LoadGenericObject()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			GenericObject Loaded = await this.Provider.TryLoadObject<GenericObject>("Default", Obj.ObjectId);
			Assert.IsNotNull(Loaded);
			await this.AssertGeneralizedSimple(Obj, Loaded);
			AssertEqual(Obj, Assert.IsInstanceOfType<Simple>(await this.Provider.Specialize(Loaded)));
		}

		[TestMethod]
		public async Task Test_06_InsertThreeObjects()
		{
			await this.TestSaveMultiple(3, 1);
		}

		[TestMethod]
		public async Task Test_07_InsertOneHundredObjects()
		{
			await this.TestSaveMultiple(100, 1);
		}

		[TestMethod]
		public async Task Test_08_InsertOneThousandObjectsInBatches()
		{
			await this.TestSaveMultiple(1000, 100);
		}

		private async Task TestSaveMultiple(int Count, int BatchSize)
		{
			Simple[] Objects = await this.InsertObjects(Count, BatchSize);
			Assert.HasCount(Count, await this.Provider.Find<Simple>(0, int.MaxValue));
			foreach (Simple Obj in Objects)
				AssertEqual(Obj, await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
		}

		private async Task<Simple[]> InsertObjects(int Count, int BatchSize)
		{
			Simple[] Objects = new Simple[Count];
			for (int i = 0; i < Count; i++)
				Objects[i] = this.CreateSimple(this.MaxStringLength);

			if (BatchSize == 1)
			{
				foreach (Simple Obj in Objects)
					await this.Provider.Insert(Obj);

				return Objects;
			}

			await this.Provider.StartBulk();
			try
			{
				foreach (Simple[] Batch in Objects.Chunk(BatchSize))
					await this.Provider.Insert(Batch);
			}
			finally
			{
				await this.Provider.EndBulk();
			}
			return Objects;
		}

		[TestMethod]
		public async Task Test_09_LookupDistinguishesStoredAndMissingObjects()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			Simple Other = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj, Other);
			await this.Provider.Delete(Other);
			Assert.IsNotNull(await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
			Assert.IsNull(await this.Provider.TryLoadObject<Simple>(Other.ObjectId));
		}

		[TestMethod]
		public async Task Test_10_CountInsertedObjects()
		{
			await this.Provider.Insert(this.CreateSimple(this.MaxStringLength));
			Assert.HasCount(1, await this.Provider.Find<Simple>(0, int.MaxValue));
		}

		[TestMethod]
		public async Task Test_11_ClearCollection()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			Assert.IsNotNull(await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
			await this.Provider.Clear("Default");
			Assert.IsNull(await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
		}

		[TestMethod]
		public async Task Test_12_EnumerateByCollection()
		{
			await this.TestEnumeration(false, false);
		}

		[TestMethod]
		public async Task Test_13_EnumerateByType()
		{
			await this.TestEnumeration(true, false);
		}

		[TestMethod]
		public async Task Test_14_EnumerateInDescendingOrder()
		{
			await this.TestEnumeration(true, true);
		}

		private async Task TestEnumeration(bool Typed, bool Backwards)
		{
			Simple[] Objects = await this.InsertObjects(1000, 100);
			Guid[] Expected = Objects.Select(Obj => Obj.ObjectId).OrderBy(Id => Id).ToArray();
			if (Backwards)
				Array.Reverse(Expected);
			string Order = Backwards ? "-ObjectId" : "ObjectId";
			IEnumerable<Simple> Result = Typed ? await this.Provider.Find<Simple>(0, int.MaxValue, Order) :
				(await this.Provider.Find("Default", 0, int.MaxValue, Order)).Cast<Simple>();
			CollectionAssert.AreEqual(Expected, Result.Select(Obj => Obj.ObjectId).ToArray());
		}

		[TestMethod]
		public async Task Test_15_ReadSortedWindows()
		{
			Simple[] Objects = await this.InsertObjects(1000, 100);
			Simple[] Ordered = Objects.OrderBy(Obj => Obj.ObjectId).ToArray();
			await this.AssertObjectWindows(Ordered, "ObjectId");
		}

		[TestMethod]
		public async Task Test_16_RejectUpdateWithoutId()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await Assert.ThrowsAsync<Exception>(() => this.Provider.Update(Obj));
			Assert.IsEmpty(await this.Provider.Find<Simple>(0, 1));
		}

		[TestMethod]
		public async Task Test_17_RejectUpdateAfterDelete()
		{
			Simple Obj = this.CreateSimple(this.MaxStringLength);
			await this.Provider.Insert(Obj);
			await this.Provider.Delete(Obj);
			await Assert.ThrowsAsync<Exception>(() => this.Provider.Update(Obj));
			Assert.IsNull(await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
		}

		[TestMethod]
		public async Task Test_18_UpdateOneObject()
		{
			await this.TestUpdateObjects(1);
		}

		[TestMethod]
		public async Task Test_19_UpdateOneThousandObjects()
		{
			await this.TestUpdateObjects(1000);
		}

		private async Task TestUpdateObjects(int Count)
		{
			Simple[] Objects = await this.InsertObjects(Count, 100);
			for (int i = 0; i < Count; i++)
			{
				Simple New = this.CreateSimple(this.MaxStringLength);
				New.ObjectId = Objects[i].ObjectId;
				await this.Provider.Update(New);
				Objects[i] = New;
				AssertEqual(New, await this.Provider.TryLoadObject<Simple>(New.ObjectId));
			}
			foreach (Simple Obj in Objects)
				AssertEqual(Obj, await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
		}

		[TestMethod]
		public async Task Test_20_DeleteThreeObjects()
		{
			await this.TestDeleteObjects(3, true);
		}

		[TestMethod]
		public async Task Test_21_DeleteOneHundredObjects()
		{
			await this.TestDeleteObjects(100, true);
		}

		[TestMethod]
		public async Task Test_22_DeleteOneThousandObjects()
		{
			await this.TestDeleteObjects(1000, false);
		}

		private async Task TestDeleteObjects(int Count, bool CheckRemaining)
		{
			Random Random = new(1793);
			List<Simple> Objects = (await this.InsertObjects(Count, CheckRemaining ? 1 : 100)).ToList();
			while (Objects.Count > 0)
			{
				int i = Random.Next(Objects.Count);
				await this.Provider.Delete(Objects[i]);
				Objects.RemoveAt(i);
				if (CheckRemaining)
				{
					foreach (Simple Obj in Objects)
						AssertEqual(Obj, await this.Provider.TryLoadObject<Simple>(Obj.ObjectId));
				}
			}
			Assert.IsEmpty(await this.Provider.Find<Simple>(0, int.MaxValue));
		}

		[TestMethod]
		public async Task Test_23_UpdateBinaryProperty()
		{
			DockerBlob Obj = new() { AccountName = "Some user", FileName = "Some file" };
			await this.Provider.Insert(Obj);
			Assert.IsFalse(string.IsNullOrEmpty(Obj.ObjectId));
			Obj.Function = HashFunction.SHA256;
			Obj.Digest = Hashes.ComputeSHA256Hash(Encoding.UTF8.GetBytes("Hello World."));
			await this.Provider.Update(Obj);
			DockerBlob Loaded = await this.Provider.TryLoadObject<DockerBlob>(Obj.ObjectId);
			Assert.AreEqual(Obj.ObjectId, Loaded.ObjectId);
			Assert.AreEqual(Obj.Function, Loaded.Function);
			CollectionAssert.AreEqual(Obj.Digest, Loaded.Digest);
			Assert.AreEqual(Obj.FileName, Loaded.FileName);
			Assert.AreEqual(Obj.AccountName, Loaded.AccountName);
		}
	}
}
