using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Waher.Runtime.Console;

namespace Waher.Runtime.Threading.Test
{
	[TestClass]
	public class AccessTests
	{
		private static readonly TimeSpan maxWait = TimeSpan.FromSeconds(10);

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

				Assert.IsTrue(obj.IsWriting, "The lock was not handed over to the second writer.");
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

					Thread.Sleep(1000);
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

		/// <summary>
		/// The one that ends a lock must not have to wait for the next in line, who might be waiting for something that
		/// the one ending the lock is about to do.
		/// </summary>
		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_09_EndDoesNotWaitForNext(bool Read)
		{
			using MultiReadSingleWriteObject obj = new();
			using ManualResetEventSlim Ended = new(false);

			if (Read)
				await obj.BeginRead();
			else
				await obj.BeginWrite();

			async Task<bool> Next()
			{
				await obj.BeginWrite();
				try
				{
					return Ended.Wait(3000);
				}
				finally
				{
					await obj.EndWrite();
				}
			}

			Task<bool> Waiting = Next();

			if (Read)
				await obj.EndRead();
			else
				await obj.EndWrite();

			Ended.Set();

			Assert.IsTrue(await Waiting, "The lock was not ended until the next in line had finished.");
		}

		/// <summary>
		/// The lock is given to the one that has waited the longest, even if the one that had it asks for it again at once.
		/// </summary>
		[TestMethod]
		public async Task Test_10_InOrder()
		{
			using MultiReadSingleWriteObject obj = new();

			await obj.BeginWrite();
			Task First = obj.BeginWrite();

			for (int i = 0; i < 1000; i++)
			{
				await obj.EndWrite();
				Task Second = obj.BeginWrite();

				await First.WaitAsync(maxWait);
				Assert.IsFalse(Second.IsCompleted);
				Assert.AreEqual(1, obj.QueueSize);
				CheckLockStackTrace(obj);

				First = Second;
			}

			await obj.EndWrite();
			await First.WaitAsync(maxWait);
			await obj.EndWrite();

			Assert.IsFalse(obj.IsWriting);
			Assert.AreEqual(0, obj.QueueSize);
		}

		[TestMethod]
		public async Task Test_11_WaitingReadersTogether()
		{
			using MultiReadSingleWriteObject obj = new();

			await obj.BeginWrite();
			Task<int> Reader1 = obj.BeginRead();
			Task Writer = obj.BeginWrite();
			Task<int> Reader2 = obj.BeginRead();
			Assert.AreEqual(3, obj.QueueSize);

			await obj.EndWrite();
			Assert.AreEqual(1, await Reader1.WaitAsync(maxWait));
			Assert.AreEqual(2, await Reader2.WaitAsync(maxWait));
			Assert.AreEqual(2, obj.NrReaders);
			Assert.AreEqual(1, obj.QueueSize);
			CheckLockStackTrace(obj);

			await obj.EndRead();
			Assert.IsFalse(obj.IsWriting);

			await obj.EndRead();
			await Writer.WaitAsync(maxWait);
			Assert.IsTrue(obj.IsWriting);
			Assert.AreEqual(0, obj.NrReaders);
			Assert.AreEqual(0, obj.QueueSize);

			await obj.EndWrite();
			Assert.IsFalse(obj.IsWriting);
			CheckLockStackTrace(obj);
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_12_StopWaiting(bool Cancel)
		{
			using MultiReadSingleWriteObject obj = new();
			using CancellationTokenSource Source = new(500);

			await obj.BeginWrite();
			Task<bool> Writer = Cancel ? obj.TryBeginWrite(Source.Token) : obj.TryBeginWrite(500);
			Task<bool> Reader = Cancel ? obj.TryBeginRead(Source.Token) : obj.TryBeginRead(500);

			Assert.IsFalse(await Writer.WaitAsync(maxWait));
			Assert.IsFalse(await Reader.WaitAsync(maxWait));
			Assert.IsTrue(obj.IsWriting);
			Assert.AreEqual(0, obj.QueueSize);

			// The lock must not be given to those that no longer wait for it.
			await obj.EndWrite();
			Assert.IsFalse(obj.IsWriting);
			Assert.AreEqual(0, obj.NrReaders);

			Assert.IsTrue(await obj.TryBeginWrite(0));
			await obj.EndWrite();
		}

		/// <summary>
		/// The time to wait is not extended when the lock is given to someone else.
		/// </summary>
		[TestMethod]
		public async Task Test_13_Timeout()
		{
			using MultiReadSingleWriteObject obj = new();

			await obj.BeginWrite();
			Task First = obj.BeginWrite();
			Stopwatch Watch = Stopwatch.StartNew();
			Task<bool> Second = obj.TryBeginWrite(2000);

			await Task.Delay(1000);
			await obj.EndWrite();
			await First.WaitAsync(maxWait);

			Assert.IsFalse(await Second.WaitAsync(maxWait));
			Assert.IsTrue(Watch.ElapsedMilliseconds < 2700, "Waited " + Watch.ElapsedMilliseconds.ToString() + " ms.");

			await obj.EndWrite();
		}

		[TestMethod]
		public async Task Test_14_Unlock()
		{
			using MultiReadSingleWriteObject obj = new();

			await obj.BeginWrite();
			Task Writer = obj.BeginWrite();
			Task<bool> TryWriter = obj.TryBeginWrite(5000);

			await obj.Unlock();
			await Writer.WaitAsync(maxWait);
			Assert.IsTrue(obj.IsWriting);
			Assert.IsFalse(await TryWriter.WaitAsync(maxWait));
			Assert.AreEqual(0, obj.QueueSize);

			await obj.EndWrite();
			Assert.IsFalse(obj.IsWriting);
		}

		/// <summary>
		/// Those waiting for an object that is disposed are not left waiting.
		/// </summary>
		[TestMethod]
		public async Task Test_15_Dispose()
		{
			MultiReadSingleWriteObject obj = new();

			await obj.BeginWrite();
			Task[] Waiting = [obj.BeginWrite(), obj.BeginWrite(), obj.BeginRead()];
			obj.Dispose();

			foreach (Task T in Waiting)
				await Assert.ThrowsExactlyAsync<ObjectDisposedException>(() => T.WaitAsync(maxWait));
		}
	}
}
