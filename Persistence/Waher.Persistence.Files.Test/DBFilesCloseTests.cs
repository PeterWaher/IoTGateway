using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;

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
	/// Tests closing the database, while it is being used.
	/// </summary>
	[TestClass]
	[DoNotParallelize]
	public class DBFilesCloseTests
	{
		private const string Folder = "DataClose";
		private const string StartFileName = Folder + "\\Start.txt";
		private const string StopFileName = Folder + "\\Stop.txt";
		private const string ReportFolder = Folder + "\\AutoRepair";

		private readonly ManualResetEventSlim paused = new(false);
		private readonly ManualResetEventSlim proceed = new(false);
		private FilesProvider provider;

		[TestInitialize]
		public Task TestInitialize()
		{
			DeleteFolder();
			return this.Open(10000);
		}

		[TestCleanup]
		public async Task TestCleanup()
		{
			this.proceed.Set();

			await this.provider.DisposeAsync();
			DeleteFolder();
		}

		private static void DeleteFolder()
		{
			if (Directory.Exists(Folder))
				Directory.Delete(Folder, true);
		}

		private async Task Open(int TimeoutMilliseconds)
		{
			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 8192, 10000, 8192, Encoding.UTF8, TimeoutMilliseconds);
			await this.provider.RepairIfInproperShutdown(string.Empty);
			await this.provider.Start();
		}

		private static bool IsProperlyClosed()
		{
			return File.Exists(StopFileName) &&
				long.Parse(File.ReadAllText(StopFileName)) >= long.Parse(File.ReadAllText(StartFileName));
		}

		/// <summary>
		/// Starts saving an object, and pauses when the object has been added to the collection, but not to its index.
		/// </summary>
		/// <returns>Task that saves the object. It proceeds when <see cref="proceed"/> is set.</returns>
		private async Task<Task> SaveHalf()
		{
			int NrReads = 0;

			await this.provider.Insert(new SlowObject()
			{
				ReadingValue = () => NrReads++
			});

			SlowObject Object = new()
			{
				ReadingValue = () =>
				{
					if (--NrReads == 0)     // The last time, the value is read for the index.
						this.Pause();
				}
			};

			Task Result = Task.Run(() => this.provider.Insert(Object));
			Assert.IsTrue(this.paused.Wait(10000));

			return Result;
		}

		private void Pause()
		{
			this.paused.Set();
			this.proceed.Wait();
		}

		private static async Task AssertWaiting(Task Task)
		{
			await Task.Delay(200);
			Assert.IsFalse(Task.IsCompleted, "Database closed while it was being used.");
		}

		/// <summary>
		/// Checks that the database was properly closed, that it has no errors, and the number of objects in it.
		/// </summary>
		private async Task AssertSaved(int ExpectedNrObjects)
		{
			Assert.IsTrue(IsProperlyClosed());

			await this.Open(10000);
			await this.AssertNoErrors();

			Assert.AreEqual(ExpectedNrObjects, (await this.provider.Find<SlowObject>(0, int.MaxValue, "Value")).Count());
		}

		private async Task AssertNoErrors()
		{
			StringBuilder Report = new();
			using XmlWriter Output = XmlWriter.Create(Report);

			string[] Collections = await this.provider.Analyze(Output, string.Empty, Folder, false);
			Output.Flush();

			Assert.IsEmpty(Collections, Report.ToString());
		}

		[TestMethod]
		public async Task DBFiles_Close_01_DisposeAsync()
		{
			Task Save = await this.SaveHalf();
			Task Close = this.provider.DisposeAsync();

			await AssertWaiting(Close);

			this.proceed.Set();
			await Save;
			await Close;

			await this.AssertSaved(2);
		}

		[TestMethod]
		public async Task DBFiles_Close_02_Stop()
		{
			await this.provider.GetFile("Slow");
			ObjectBTreeFile Other = await this.provider.GetFile("Other");

			await Other.BeginWrite();
			Task Stop = this.provider.Stop();		// Has saved the first collection, and waits for the second.
			Task Save = await this.SaveHalf();		// Uses the first collection again.
			await Other.EndWrite();

			await AssertWaiting(Stop);

			this.proceed.Set();
			await Save;
			await Stop;

			await this.AssertSaved(2);
		}

		[TestMethod]
		public async Task DBFiles_Close_03_NestedObject()
		{
			await this.provider.Insert(new SlowObject());

			SlowReference Object = new()
			{
				Reference = new SlowObject(),
				ReadingReference = this.Pause
			};

			Task Save = Task.Run(() => this.provider.Insert(Object));
			Assert.IsTrue(this.paused.Wait(10000));

			Task Close = this.provider.DisposeAsync();
			await AssertWaiting(Close);

			this.proceed.Set();
			await Save;		// Needs access to a second collection, to be able to complete.
			await Close;

			await this.AssertSaved(2);
			Assert.AreEqual(1, (await this.provider.Find<SlowReference>(0, int.MaxValue)).Count());
		}

		[TestMethod]
		public Task DBFiles_Close_04_DisposeAsync_Timeout()
		{
			return this.TestTimeout(() => this.provider.DisposeAsync());
		}

		[TestMethod]
		public Task DBFiles_Close_05_Stop_Timeout()
		{
			return this.TestTimeout(() => this.provider.Stop());
		}

		private async Task TestTimeout(Func<Task> Close)
		{
			await Close();
			Assert.IsTrue(IsProperlyClosed());

			await this.Open(1000);
			int NrReports = Directory.GetFiles(ReportFolder).Length;

			Task Save = await this.SaveHalf();
			await Close();

			Assert.IsFalse(IsProperlyClosed());
			Assert.Contains("Slow", Database.GetFlaggedCollectionNames());

			this.proceed.Set();
			await Assert.ThrowsAsync<Exception>(() => Save);

			await this.Open(10000);
			Assert.HasCount(NrReports + 1, Directory.GetFiles(ReportFolder), "Database not checked for errors.");
			Assert.IsEmpty(Database.GetFlaggedCollectionNames());
			await this.AssertNoErrors();
		}

		[TestMethod]
		public async Task DBFiles_Close_06_BulkMode()
		{
			await this.provider.StartBulk();

			for (int i = 0; i < 1000; i++)
				await this.provider.Insert(new SlowObject() { Value = i });

			await this.provider.DisposeAsync();

			await this.AssertSaved(1000);
		}

		[TestMethod]
		public async Task DBFiles_Close_07_LazyOperation()
		{
			Task Save = await this.SaveHalf();
			await this.provider.InsertLazy(new SlowObject(), null);		// Waits for the first object to be saved.
			Task Close = this.provider.DisposeAsync();

			this.proceed.Set();
			await Save;
			await Close;

			await this.AssertSaved(3);
		}

		[TestMethod]
		public async Task DBFiles_Close_08_CheckInterrupted()
		{
			ObjectBTreeFile File = await this.provider.GetFile("Slow");

			await File.BeginWrite();
			Task Close = this.provider.DisposeAsync();
			Task<string[]> Check = this.provider.RepairIfInproperShutdown(string.Empty);

			await AssertWaiting(Close);
			await File.EndWrite();

			await Close;
			await Assert.ThrowsAsync<Exception>(() => Check);

			Assert.IsFalse(IsProperlyClosed(), "The database has not been checked completely.");
		}

		[TestMethod]
		public async Task DBFiles_Close_09_OpeningCollections()
		{
			for (int i = 0; i < 10; i++)
			{
				string Prefix = "Collection" + i.ToString() + "_";
				Task[] Tasks = [.. Enumerable.Range(0, 10).Select(j => Task.Run(() => this.provider.GetFile(Prefix + j.ToString())))];

				await Task.Delay(2 * i);
				await this.provider.DisposeAsync();

				try
				{
					await Task.WhenAll(Tasks);
				}
				catch (Exception)
				{
					// Collections cannot be opened when the database has been closed.
				}

				foreach (string FileName in Directory.GetFiles(Folder))
				{
					using FileStream fs = File.Open(FileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None);    // Throws an exception, if the file is still open.
				}

				await this.Open(10000);
			}
		}

		[TestMethod]
		public async Task DBFiles_Close_10_Twice()
		{
			Task Save = await this.SaveHalf();
			Task Close = Task.WhenAll(this.provider.DisposeAsync(), this.provider.DisposeAsync());

			this.proceed.Set();
			await Save;
			await Close;

			string Stopped = File.ReadAllText(StopFileName);
			await Task.Delay(100);

			await this.provider.Stop();
			await this.provider.Flush();
			await this.provider.DisposeAsync();

			Assert.AreEqual(Stopped, File.ReadAllText(StopFileName));
			await this.AssertSaved(2);
		}

		[TestMethod]
		public async Task DBFiles_Close_11_ManyOperations()
		{
			List<Task> Tasks = [];

			for (int i = 0; i < 10; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					int Value = j;
					FilesProvider Provider = this.provider;

					Tasks.Add(Task.Run(() => SaveUntilClosed(Provider, Value)));
				}

				await Task.Delay(100 + 10 * i);
				await this.provider.Stop();

				Assert.IsTrue(IsProperlyClosed());
				await this.Open(10000);
				await this.AssertNoErrors();
			}

			await Task.WhenAll(Tasks);
		}

		private static async Task SaveUntilClosed(FilesProvider Provider, int Value)
		{
			try
			{
				while (true)
				{
					SlowObject Object = new() { Value = Value };

					await Provider.Insert(Object);
					await Provider.Insert(new SlowReference() { Reference = new SlowObject() { Value = Value } });

					Object.Value += 8;
					await Provider.Update(Object);

					if ((++Value & 3) == 0)
						await Provider.Delete(Object);
				}
			}
			catch (Exception)
			{
				// Database has been closed.
			}
		}

		[TestMethod]
		public async Task DBFiles_Close_12_Reading()
		{
			await this.provider.Insert(new SlowObject());
			ObjectBTreeFile File = await this.provider.GetFile("Slow");

			await File.BeginRead();
			Task Stop = this.provider.Stop();

			await AssertWaiting(Stop);
			await File.EndRead();
			await Stop;

			await this.AssertSaved(1);
		}

		[TestMethod]
		public async Task DBFiles_Close_13_Reading_Timeout()
		{
			await this.provider.DisposeAsync();
			await this.Open(1000);

			await this.provider.Insert(new SlowObject());
			ObjectBTreeFile File = await this.provider.GetFile("Slow");

			await File.BeginRead();
			await this.provider.Stop();		// Reading is interrupted, without having to check the database for errors.

			await this.AssertSaved(1);
		}

		/// <summary>
		/// Closing the database does not take a long time, even if operations are allowed to wait for a long time.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Close_14_LongTimeout()
		{
			await this.provider.DisposeAsync();
			await this.Open(3600000);

			await this.provider.Insert(new SlowObject());
			ObjectBTreeFile File = await this.provider.GetFile("Slow");

			await File.BeginRead();

			Task Stop = this.provider.Stop();
			bool Closed = await Task.WhenAny(Stop, Task.Delay(20000)) == Stop;

			if (!Closed)
				await File.EndRead();

			await Stop;

			Assert.IsTrue(Closed, "Database not closed within a reasonable time.");
			await this.AssertSaved(1);
		}

		/// <summary>
		/// Operations that wait for access when the database is closed fail at once, even if they are allowed to wait for a long time.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Close_15_WaitingOperations()
		{
			await this.provider.DisposeAsync();
			await this.Open(3600000);

			await this.provider.Insert(new SlowObject());
			ObjectBTreeFile File = await this.provider.GetFile("Slow");

			await File.BeginWrite();

			Task Stop = this.provider.Stop();
			await Task.Delay(100);

			Task[] Saves = new Task[5];     // Wait for access after the database, which therefore is closed first.

			for (int i = 0; i < Saves.Length; i++)
				Saves[i] = this.provider.Insert(new SlowObject());

			await Task.Delay(100);
			await File.EndWrite();
			await Stop;

			Task All = Task.WhenAll(Saves);
			await Task.WhenAny(All, Task.Delay(10000));

			foreach (Task Save in Saves)
				Assert.IsTrue(Save.IsFaulted, "Operation still waiting for access to the closed database.");

			await this.AssertSaved(1);
		}

		/// <summary>
		/// A database that was not properly closed must be checked for errors, even if it has been opened and closed by another program
		/// that does not check it.
		/// </summary>
		[TestMethod]
		public async Task DBFiles_Close_16_NotChecked()
		{
			await this.provider.DisposeAsync();
			File.Delete(StopFileName);

			int NrReports = Directory.GetFiles(ReportFolder).Length;

			this.provider = await FilesProvider.CreateAsync(Folder, "Default", 8192, 10000, 8192, Encoding.UTF8, 10000);
			await this.provider.DisposeAsync();

			Assert.IsFalse(IsProperlyClosed());

			await this.Open(10000);
			Assert.HasCount(NrReports + 1, Directory.GetFiles(ReportFolder), "Database not checked for errors.");

			await this.provider.DisposeAsync();
			Assert.IsTrue(IsProperlyClosed());
		}
	}
}
