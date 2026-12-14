using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Console;

namespace Waher.Runtime.Threading.Test
{
	[TestClass]
	public class AccessTests
	{
		[TestMethod]
		public async Task Test_01_Read()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Assert.AreEqual(0, obj.NrReaders);

			await obj.BeginRead();
			Assert.AreEqual(1, obj.NrReaders);
			Assert.AreEqual(Token + 1, obj.Token);
			CheckLockStackTrace(obj);

			await obj.EndRead();
			Assert.AreEqual(0, obj.NrReaders);
			Assert.AreEqual(Token + 2, obj.Token);
			CheckLockStackTrace(obj);
		}

		private static void CheckCreatorStackTrace(MultiReadSingleWriteObject obj)
		{
#if DEBUG
			Assert.IsFalse(string.IsNullOrEmpty(obj.CreatorStackTrace));
#else
			Assert.IsTrue(string.IsNullOrEmpty(obj.CreatorStackTrace));
#endif

			Assert.IsTrue(string.IsNullOrEmpty(obj.LockStackTrace));
		}

		private static void CheckLockStackTrace(MultiReadSingleWriteObject obj)
		{
			if (obj.NrReaders > 0 || obj.IsWriting)
			{
#if DEBUG
				Assert.IsFalse(string.IsNullOrEmpty(obj.LockStackTrace));
#else
				Assert.IsTrue(string.IsNullOrEmpty(obj.LockStackTrace));
#endif
			}
			else
				Assert.IsTrue(string.IsNullOrEmpty(obj.LockStackTrace));
		}

		[TestMethod]
		public async Task Test_02_Write()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Assert.IsFalse(obj.IsWriting);

			await obj.BeginWrite();
			Assert.IsTrue(obj.IsWriting);
			Assert.AreEqual(Token + 1, obj.Token);
			CheckLockStackTrace(obj);

			await obj.EndWrite();
			Assert.IsFalse(obj.IsWriting);
			Assert.AreEqual(Token + 2, obj.Token);
			CheckLockStackTrace(obj);
		}

		[TestMethod]
		public async Task Test_03_MultiRead()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Assert.AreEqual(0, obj.NrReaders);

			await obj.BeginRead();
			Assert.AreEqual(1, obj.NrReaders);
			Assert.AreEqual(Token + 1, obj.Token);
			CheckLockStackTrace(obj);

			await obj.BeginRead();
			Assert.AreEqual(2, obj.NrReaders);
			Assert.AreEqual(Token + 1, obj.Token);
			CheckLockStackTrace(obj);

			await obj.EndRead();
			Assert.AreEqual(1, obj.NrReaders);
			Assert.AreEqual(Token + 1, obj.Token);
			CheckLockStackTrace(obj);

			await obj.EndRead();
			Assert.AreEqual(0, obj.NrReaders);
			Assert.AreEqual(Token + 2, obj.Token);
			CheckLockStackTrace(obj);
		}

		private static Task StartWorker(Func<Task> Worker)
		{
			// These workers deliberately sleep while holding locks. Start each on a dedicated thread.
			return Task.Factory.StartNew(Worker, CancellationToken.None,
				TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
		}

		[TestMethod]
		public async Task Test_04_ReadWrite()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Task Reader = StartWorker(async () =>
			{
				Assert.AreEqual(0, obj.NrReaders);

				await obj.BeginRead();
				try
				{
					Assert.AreEqual(1, obj.NrReaders);
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.AreEqual(1, obj.NrReaders);
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndRead();
				}

				Assert.AreEqual(0, obj.NrReaders);
				CheckLockStackTrace(obj);
			});

			Task Writer = StartWorker(async () =>
			{
				Thread.Sleep(1000);
				Assert.AreEqual(1, obj.NrReaders);
				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);

				await obj.BeginWrite();
				try
				{
					Assert.AreEqual(0, obj.NrReaders);
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(Token + 3, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.AreEqual(0, obj.NrReaders);
					Assert.IsTrue(obj.IsWriting);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndWrite();
				}

				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);
			});

			await Task.WhenAll(Reader, Writer);
			Assert.AreEqual(Token + 4, obj.Token);
		}

		[TestMethod]
		public async Task Test_05_WriteRead()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Task Writer = StartWorker(async () =>
			{
				Assert.IsFalse(obj.IsWriting);

				await obj.BeginWrite();
				try
				{
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(0, obj.NrReaders);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(0, obj.NrReaders);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndWrite();
				}

				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);
			});

			Task Reader = StartWorker(async () =>
			{
				Thread.Sleep(1000);
				Assert.IsTrue(obj.IsWriting);
				Assert.AreEqual(0, obj.NrReaders);
				CheckLockStackTrace(obj);

				await obj.BeginRead();
				try
				{
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(1, obj.NrReaders);
					Assert.AreEqual(Token + 3, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(1, obj.NrReaders);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndRead();
				}

				Assert.AreEqual(0, obj.NrReaders);
				CheckLockStackTrace(obj);
			});

			await Task.WhenAll(Writer, Reader);
			Assert.AreEqual(Token + 4, obj.Token);
		}

		[TestMethod]
		public async Task Test_06_WriteWrite()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Task FirstWriter = StartWorker(async () =>
			{
				Assert.IsFalse(obj.IsWriting);

				await obj.BeginWrite();
				try
				{
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(0, obj.NrReaders);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(0, obj.NrReaders);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndWrite();
				}

				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);
			});

			Task SecondWriter = StartWorker(async () =>
			{
				Thread.Sleep(1000);
				Assert.IsTrue(obj.IsWriting);
				Assert.AreEqual(0, obj.NrReaders);
				CheckLockStackTrace(obj);

				await obj.BeginWrite();
				try
				{
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(0, obj.NrReaders);
					Assert.AreEqual(Token + 3, obj.Token);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndWrite();
				}

				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);
			});

			await Task.WhenAll(FirstWriter, SecondWriter);
			Assert.AreEqual(Token + 4, obj.Token);
		}

		[TestMethod]
		public async Task Test_07_ReadReadWrite()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			long Token = obj.Token;

			Task Reader = StartWorker(async () =>
			{
				Assert.AreEqual(0, obj.NrReaders);

				await obj.BeginRead();
				try
				{
					Assert.AreEqual(1, obj.NrReaders);
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);

					await obj.BeginRead();
					try
					{
						Assert.AreEqual(2, obj.NrReaders);
						Assert.IsFalse(obj.IsWriting);
						Assert.AreEqual(Token + 1, obj.Token);
						CheckLockStackTrace(obj);

						Thread.Sleep(2000);
						Assert.AreEqual(2, obj.NrReaders);
						Assert.IsFalse(obj.IsWriting);
						Assert.AreEqual(Token + 1, obj.Token);
						CheckLockStackTrace(obj);
					}
					finally
					{
						await obj.EndRead();
					}

					Assert.AreEqual(1, obj.NrReaders);
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.AreEqual(1, obj.NrReaders);
					Assert.IsFalse(obj.IsWriting);
					Assert.AreEqual(Token + 1, obj.Token);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndRead();
				}

				Assert.AreEqual(0, obj.NrReaders);
				CheckLockStackTrace(obj);
			});

			Task Writer = StartWorker(async () =>
			{
				Thread.Sleep(1000);
				Assert.AreEqual(2, obj.NrReaders);
				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);

				await obj.BeginWrite();
				try
				{
					Assert.AreEqual(0, obj.NrReaders);
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(Token + 3, obj.Token);
					CheckLockStackTrace(obj);

					Thread.Sleep(2000);
					Assert.AreEqual(0, obj.NrReaders);
					Assert.IsTrue(obj.IsWriting);
					Assert.AreEqual(Token + 3, obj.Token);
					CheckLockStackTrace(obj);
				}
				finally
				{
					await obj.EndWrite();
				}

				Assert.IsFalse(obj.IsWriting);
				CheckLockStackTrace(obj);
			});

			await Task.WhenAll(Reader, Writer);
			Assert.AreEqual(Token + 4, obj.Token);
		}

		[TestMethod]
		public async Task Test_08_RandomLoad()
		{
			using MultiReadSingleWriteObject obj = new();
			CheckCreatorStackTrace(obj);

			Task[] Tasks = new Task[100];
			Random rnd = new();
			int NrReads = 0;
			int NrWrites = 0;
			long ExpectedToken = obj.Token;

			// Count both transitions on entry. A waiter can acquire the next lock
			// before EndRead or EndWrite returns to the releasing worker.
			long BeginLockCycle() => Interlocked.Add(ref ExpectedToken, 2) - 1;

			for (int i = 0; i < Tasks.Length; i++)
			{
				Tasks[i] = StartWorker(async () =>
				{
					DateTime Start = DateTime.Now;
					int j;

					while ((DateTime.Now - Start).TotalSeconds < 30)
					{
						lock (rnd)
						{
							j = rnd.Next(1, 200);
						}

						if (j > 100)
						{
							await obj.BeginWrite();
							try
							{
								long WriteToken = BeginLockCycle();
								Assert.AreEqual(0, obj.NrReaders);
								Assert.IsTrue(obj.IsWriting);
								Assert.AreEqual(WriteToken, obj.Token);
								CheckLockStackTrace(obj);
								NrWrites++;

								Thread.Sleep(10);
								Assert.AreEqual(0, obj.NrReaders);
								Assert.IsTrue(obj.IsWriting);
								Assert.AreEqual(WriteToken, obj.Token);
								CheckLockStackTrace(obj);
							}
							finally
							{
								await obj.EndWrite();
							}

							Thread.Sleep(j - 100);
						}
						else
						{
							int NrReaders = await obj.BeginRead();
							long ReadToken;
							try
							{
								Assert.IsFalse(obj.IsWriting);
								Assert.IsTrue(NrReaders > 0);

								// A later reader can resume before the first has updated ExpectedToken.
								ReadToken = obj.Token;
								if (NrReaders == 1)
									Assert.AreEqual(BeginLockCycle(), ReadToken);

								Interlocked.Increment(ref NrReads);
								Thread.Sleep(10);
								Assert.IsFalse(obj.IsWriting);
								Assert.IsTrue(obj.NrReaders > 0);
								Assert.AreEqual(ReadToken, obj.Token);
							}
							finally
							{
								NrReaders = await obj.EndRead();
							}

							if (NrReaders == 0)
								Assert.IsTrue(obj.Token > ReadToken);

							Thread.Sleep(j);
						}
					}
				});
			}

			await Task.WhenAll(Tasks);

			ConsoleOut.WriteLine("Nr reads: " + NrReads.ToString());
			ConsoleOut.WriteLine("Nr writes: " + NrWrites.ToString());
			Assert.AreEqual(ExpectedToken, obj.Token);
		}
	}
}
