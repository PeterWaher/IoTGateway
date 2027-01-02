using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Waher.Persistence.Files.Storage.PrimaryKeys;
using Waher.Persistence.Filters;
using Waher.Persistence.Serialization;
using Waher.Script;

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
	/// Tests operations that load objects by their Object IDs, while they have locked the collection for writing. Such an operation must
	/// not lock the collection again, since it would wait for itself.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesWriteLockTests
	{
		private const string Folder = "DataWriteLock";

		/// <summary>
		/// Time limit of each operation. It is shorter than the time limit of the database. An operation that waits for itself can
		/// otherwise end as if there were no objects to find.
		/// </summary>
		private const int TimeLimitMilliseconds = 5000;

		private FilesProvider provider;

		[TestInitialize]
		public async Task TestInitialize()
		{
			DeleteFolder();
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 1024, 10000, 8192, Encoding.UTF8, 2 * TimeLimitMilliseconds);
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
		/// Deletes objects by their Object IDs, represented in different ways.
		/// </summary>
		/// <param name="Type">Type of objects. Generic objects are deleted using the name of the collection.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject))]
		[DataRow(typeof(ObjectIdString))]
		[DataRow(typeof(ObjectIdByteArray))]
		[DataRow(typeof(GenericObject))]
		public async Task DBFiles_WriteLock_01_DeleteByObjectId(Type Type)
		{
			await this.CreateObjects(Type, 1, 2, 3, 4, 5);

			await this.AssertDeleted(Type, new FilterFieldEqualTo("ObjectId", CreateId(2)), 2);
			await this.AssertDeleted(Type, new FilterFieldEqualTo("ObjectId", CreateId(5).ToString()), 5);
			await this.AssertDeleted(Type, new FilterFieldEqualTo("ObjectId", CreateId(1).ToByteArray()), 1);

			await this.AssertUsable(Type, 3, 4);
		}

		/// <summary>
		/// Tries to delete an object that does not exist.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject))]
		[DataRow(typeof(ObjectIdString))]
		[DataRow(typeof(ObjectIdByteArray))]
		[DataRow(typeof(GenericObject))]
		public async Task DBFiles_WriteLock_02_UnknownObjectId(Type Type)
		{
			await this.CreateObjects(Type, 1, 2, 3);
			await this.AssertDeleted(Type, HasId(4));
			await this.AssertUsable(Type, 1, 2, 3);
		}

		/// <summary>
		/// Combines conditions on the Object ID with other conditions.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		[TestMethod]
		[DataRow(typeof(SlowObject))]
		[DataRow(typeof(ObjectIdString))]
		[DataRow(typeof(ObjectIdByteArray))]
		[DataRow(typeof(GenericObject))]
		public async Task DBFiles_WriteLock_03_OtherConditions(Type Type)
		{
			await this.CreateObjects(Type, 1, 2, 3, 4, 5, 6);

			await this.AssertDeleted(Type, new FilterAnd(HasId(2), new FilterFieldNotEqualTo("Value", 2)));
			await this.AssertDeleted(Type, new FilterAnd(HasId(2), new FilterFieldNotEqualTo("Value", 3)), 2);
			await this.AssertDeleted(Type, new FilterAnd(new FilterFieldEqualTo("Value", 3), HasId(4)));
			await this.AssertDeleted(Type, new FilterAnd(new FilterFieldEqualTo("Value", 3), HasId(3)), 3);
			await this.AssertDeleted(Type, new FilterOr(HasId(1), HasId(5), HasId(7)), 1, 5);

			await this.AssertUsable(Type, 4, 6);
		}

		/// <summary>
		/// Requests that objects are deleted at the next opportunity. If the collection is locked, the one who ends the lock deletes them.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Write">If the collection is locked for writing (true), for reading (false), or not locked (null).</param>
		[TestMethod]
		[DataRow(typeof(SlowObject), null)]
		[DataRow(typeof(SlowObject), false)]
		[DataRow(typeof(SlowObject), true)]
		[DataRow(typeof(GenericObject), null)]
		[DataRow(typeof(GenericObject), false)]
		[DataRow(typeof(GenericObject), true)]
		public async Task DBFiles_WriteLock_04_DeleteLazy(Type Type, bool? Write)
		{
			await this.CreateObjects(Type, 1, 2, 3, 4, 5);

			ObjectBTreeFile File = await this.provider.GetFile(GetCollection(Type));
			List<object> Deleted = [];

			if (Write == true)
				await File.BeginWrite();
			else if (Write == false)
				await File.BeginRead();

			await InTime(DeleteLazy(HasId(2)));
			await InTime(DeleteLazy(HasId(6)));
			await InTime(DeleteLazy(new FilterAnd(HasId(3), new FilterFieldNotEqualTo("Value", 3))));
			await InTime(DeleteLazy(new FilterAnd(HasId(4), new FilterFieldNotEqualTo("Value", 3))));

			if (Write == true)
				await InTime(File.EndWrite());
			else if (Write == false)
				await InTime(File.EndRead());

			AssertValues([2, 4], Deleted);
			await this.AssertUsable(Type, 1, 3, 5);

			Task DeleteLazy(Filter Filter)
			{
				return Type == typeof(SlowObject) ?
					this.provider.DeleteLazy<SlowObject>(0, int.MaxValue, Filter, [], Deleted.AddRange) :
					this.provider.DeleteLazy(GetCollection(Type), 0, int.MaxValue, Filter, [], Deleted.AddRange);
			}
		}

		/// <summary>
		/// Deletes an object using script.
		/// </summary>
		/// <param name="Script">Script</param>
		[TestMethod]
		[DataRow("delete from Slow where ObjectId=Id")]
		[DataRow("delete from SlowObject where ObjectId=Id")]
		[DataRow("delete lazy from Slow where ObjectId=Id")]
		[DataRow("delete lazy from SlowObject where ObjectId=Id")]
		public async Task DBFiles_WriteLock_05_Script(string Script)
		{
			await this.CreateObjects(typeof(SlowObject), 1, 2, 3);

			Database.Register(this.provider, false);
			try
			{
				await InTime(Expression.EvalAsync(Script, new Variables() { ["Id"] = CreateId(2).ToString() }));
			}
			finally
			{
				Database.Register(new NullDatabaseProvider(), false);
			}

			await this.AssertUsable(typeof(SlowObject), 1, 3);
		}

		/// <summary>
		/// Gets the positions of objects in an index that is sorted in the opposite order of the Object IDs.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_WriteLock_06_RankInIndex()
		{
			for (int Nr = 1; Nr <= 5; Nr++)
				await this.provider.Insert(CreateObject(typeof(SlowObject), Nr, 5 - Nr));

			ObjectBTreeFile File = await this.provider.GetFile(GetCollection(typeof(SlowObject)));
			IndexBTreeFile Index = File.Indices.Single();

			await File.BeginWrite();
			try
			{
				for (int Nr = 1; Nr <= 5; Nr++)
					Assert.AreEqual((ulong)(5 - Nr), await InTime(Index.GetRankLocked(new GuidPrimaryKey(CreateId(Nr)))));
			}
			finally
			{
				await File.EndWrite();
			}
		}

		/// <summary>
		/// Waits for an operation to complete.
		/// </summary>
		/// <param name="Operation">Operation</param>
		private static async Task InTime(Task Operation)
		{
			if (await Task.WhenAny(Operation, Task.Delay(TimeLimitMilliseconds)) != Operation)
				Assert.Fail("The operation was not completed within " + TimeLimitMilliseconds + " ms.");

			await Operation;
		}

		/// <summary>
		/// Waits for an operation to complete.
		/// </summary>
		/// <typeparam name="T">Type of result.</typeparam>
		/// <param name="Operation">Operation</param>
		/// <returns>Result of operation.</returns>
		private static async Task<T> InTime<T>(Task<T> Operation)
		{
			await InTime((Task)Operation);
			return await Operation;
		}

		/// <summary>
		/// Creates objects with given numbers. The numbers are also the values of the objects.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Numbers">Object numbers.</param>
		private async Task CreateObjects(Type Type, params int[] Numbers)
		{
			foreach (int Nr in Numbers)
				await this.provider.Insert(CreateObject(Type, Nr, Nr));
		}

		private static object CreateObject(Type Type, int Nr, int Value)
		{
			Guid ObjectId = CreateId(Nr);

			return Type.Name switch
			{
				nameof(ObjectIdString) => new ObjectIdString() { ObjectId = ObjectId.ToString(), Value = Value },
				nameof(ObjectIdByteArray) => new ObjectIdByteArray() { ObjectId = ObjectId.ToByteArray(), Value = Value },
				nameof(SlowObject) => new SlowObject() { ObjectId = ObjectId, Value = Value },
				_ => new GenericObject(GetCollection(Type), string.Empty, ObjectId, new KeyValuePair<string, object>("Value", Value))
			};
		}

		private static string GetCollection(Type Type)
		{
			return Type.Name switch
			{
				nameof(SlowObject) => "Slow",
				nameof(GenericObject) => "Objects",
				_ => "Default"
			};
		}

		private static Guid CreateId(int Nr)
		{
			return new Guid(1, 0, (short)Nr, 0, 0, 0, 0, 0, 0, 0, 1);
		}

		private static FilterFieldEqualTo HasId(int Nr)
		{
			return new FilterFieldEqualTo("ObjectId", CreateId(Nr));
		}

		/// <summary>
		/// Deletes objects, and checks which ones were deleted.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Filter">Filter</param>
		/// <param name="Expected">Values of the objects expected to be deleted.</param>
		private async Task AssertDeleted(Type Type, Filter Filter, params int[] Expected)
		{
			AssertValues(Expected, Type.Name switch
			{
				nameof(SlowObject) => await InTime(this.provider.FindDelete<SlowObject>(0, int.MaxValue, Filter)),
				nameof(ObjectIdString) => await InTime(this.provider.FindDelete<ObjectIdString>(0, int.MaxValue, Filter)),
				nameof(ObjectIdByteArray) => await InTime(this.provider.FindDelete<ObjectIdByteArray>(0, int.MaxValue, Filter)),
				_ => await InTime(this.provider.FindDelete(GetCollection(Type), 0, int.MaxValue, Filter))
			});
		}

		/// <summary>
		/// Checks which objects are left in the collection, and that objects can be saved, changed, found and deleted.
		/// </summary>
		/// <param name="Type">Type of objects.</param>
		/// <param name="Expected">Values of the objects expected to be left.</param>
		private async Task AssertUsable(Type Type, params int[] Expected)
		{
			AssertValues(Expected, await Find(null));

			await InTime(this.provider.Insert(CreateObject(Type, 10, 20)));
			AssertValues([.. Expected, 20], await Find(null));

			await InTime(this.provider.Update(CreateObject(Type, 10, 30)));
			AssertValues([], await Find(new FilterFieldEqualTo("Value", 20)));
			AssertValues([30], await Find(new FilterFieldEqualTo("Value", 30)));
			AssertValues([30], await Find(HasId(10)));

			await InTime(this.provider.Delete(CreateObject(Type, 10, 30)));
			AssertValues(Expected, await Find(null));

			Task<IEnumerable<object>> Find(Filter Filter)
			{
				return InTime(this.provider.Find(GetCollection(Type), 0, int.MaxValue, Filter));
			}
		}

		private static void AssertValues(int[] Expected, IEnumerable<object> Objects)
		{
			CollectionAssert.AreEquivalent(Expected, Objects.Select(Object => Object switch
			{
				SlowObject o => o.Value,
				ObjectIdString o => o.Value,
				ObjectIdByteArray o => o.Value,
				_ => (int)((GenericObject)Object)["Value"]
			}).ToArray());
		}
	}
}
