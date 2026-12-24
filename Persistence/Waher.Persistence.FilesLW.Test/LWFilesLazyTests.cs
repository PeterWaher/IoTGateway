using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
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
	/// Tests lazy operations that are requested while the collection is locked, and others are waiting for access to it.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesLazyTests
	{
		private const string Folder = "DataLazy";

		private readonly List<object> affected = [];
		private SlowObject[] objects;
		private FilesProvider provider;

		[TestInitialize]
		public async Task TestInitialize()
		{
			DeleteFolder();

			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 8192, 10000, 8192, Encoding.UTF8, 10000);
			this.objects = [.. Enumerable.Range(0, 5).Select(i => new SlowObject() { Value = i })];

			foreach (SlowObject Object in this.objects)
				await this.provider.Insert(Object);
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

		private void Callback(object Object) => this.affected.Add(Object);
		private void Callback(IEnumerable<object> Objects) => this.affected.AddRange(Objects);

		/// <summary>
		/// Requests lazy operations while the collection is locked, and others are waiting in line for it. The operations must be
		/// performed by the first one that ends a write lock, and not have to wait until the line is empty.
		/// </summary>
		/// <param name="Collection">Collection to lock.</param>
		/// <param name="Write">If the collection is locked for writing or reading.</param>
		/// <param name="ExpectedAffected">Number of objects the operations are expected to affect.</param>
		/// <param name="Operations">Lazy operations.</param>
		private async Task WhileLocked(string Collection, bool Write, int ExpectedAffected, params Func<Task>[] Operations)
		{
			ObjectBTreeFile File = await this.provider.GetFile(Collection);

			if (Write)
				await File.BeginWrite();
			else
				await File.BeginRead();

			Task[] InLine = [File.BeginWrite(), File.BeginWrite()];

			foreach (Func<Task> Operation in Operations)
				await Operation();

			int WhenRequested = this.affected.Count;

			if (Write)
				await File.EndWrite();
			else
				await File.EndRead();

			await InLine[0];
			int WhenFirstInLine = this.affected.Count;

			await File.EndWrite();
			await InLine[1];
			int WhenSecondInLine = this.affected.Count;

			await File.EndWrite();

			Assert.AreEqual(0, WhenRequested, "Operations performed while the collection was locked.");

			if (Write)
				Assert.AreEqual(ExpectedAffected, WhenFirstInLine, "Operations not performed when the first in line got access.");

			Assert.AreEqual(ExpectedAffected, WhenSecondInLine, "Operations not performed when the second in line got access.");
			Assert.HasCount(ExpectedAffected, this.affected, "Operations performed more than once.");
		}

		private async Task AssertValues(params int[] Expected)
		{
			SlowObject[] Found = [.. await this.provider.Find<SlowObject>(0, int.MaxValue, "Value")];
			CollectionAssert.AreEqual(Expected, Found.Select(Object => Object.Value).ToArray());
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_01_Insert(bool Write)
		{
			SlowObject[] Many = [new SlowObject() { Value = 11 }, new SlowObject() { Value = 12 }];

			await this.WhileLocked("Slow", Write, 3,
				() => this.provider.InsertLazy(new SlowObject() { Value = 10 }, this.Callback),
				() => this.provider.InsertLazy(Many, this.Callback));

			await this.AssertValues(0, 1, 2, 3, 4, 10, 11, 12);
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_02_Update(bool Write)
		{
			this.objects[2].Value = 10;

			await this.WhileLocked("Slow", Write, 1,
				() => this.provider.UpdateLazy(this.objects[2], this.Callback));

			await this.AssertValues(0, 1, 3, 4, 10);
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_03_Delete(bool Write)
		{
			await this.WhileLocked("Slow", Write, 1,
				() => this.provider.DeleteLazy(this.objects[2], this.Callback));

			await this.AssertValues(0, 1, 3, 4);
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_04_FindDelete(bool Write)
		{
			await this.WhileLocked("Slow", Write, 2,
				() => this.provider.DeleteLazy<SlowObject>(0, int.MaxValue, new FilterFieldGreaterThan("Value", 2), [], this.Callback));

			await this.AssertValues(0, 1, 2);
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_05_FindDelete_Collection(bool Write)
		{
			await this.WhileLocked("Slow", Write, 2,
				() => this.provider.DeleteLazy("Slow", 0, int.MaxValue, new FilterFieldLesserThan("Value", 2), [], this.Callback));

			await this.AssertValues(2, 3, 4);
		}

		/// <summary>
		/// An operation that fails must not affect other operations, nor the one that happens to have the lock.
		/// </summary>
		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_06_Error(bool Write)
		{
			SlowObject NotSaved = new() { ObjectId = Guid.NewGuid(), Value = 10 };

			await this.WhileLocked("Slow", Write, 1,
				() => this.provider.UpdateLazy(NotSaved, this.Callback),
				() => this.provider.InsertLazy(new SlowObject() { Value = 11 }, this.Callback));

			await this.AssertValues(0, 1, 2, 3, 4, 11);
		}

		[TestMethod]
		[DataRow(true)]
		[DataRow(false)]
		public async Task DBFiles_Lazy_07_NestedObject(bool Write)
		{
			await this.WhileLocked("SlowReferences", Write, 1,
				() => this.provider.InsertLazy(new SlowReference() { Reference = new SlowObject() { Value = 10 } }, this.Callback));

			await this.AssertValues(0, 1, 2, 3, 4, 10);
			Assert.AreEqual(10, (await this.provider.Find<SlowReference>(0, int.MaxValue)).Single().Reference.Value);
		}

		/// <summary>
		/// Each object requests that the next one is saved, while it is being saved itself. The length of the sequence must not be
		/// limited by the size of the stack.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Lazy_08_Sequence()
		{
			const int Count = 2000;
			List<Task> Requests = [];
			SlowObject First = null;

			for (int i = Count; i > 0; i--)
			{
				SlowObject Object = new() { Value = 10 + i };
				SlowObject Next = First;

				Object.ReadingValue = () =>
				{
					Object.ReadingValue = null;     // The property is read more than once.
					RuntimeHelpers.EnsureSufficientExecutionStack();

					if (Next is not null)
						Requests.Add(this.provider.InsertLazy(Next, this.Callback));
				};

				First = Object;
			}

			await this.provider.StartBulk();    // Postpones writing to disk. The stack is released each time something is written.
			try
			{
				await this.provider.InsertLazy(First, this.Callback);
				await Task.WhenAll(Requests);
			}
			finally
			{
				await this.provider.EndBulk();
			}

			Assert.HasCount(Count, this.affected);
		}
	}
}