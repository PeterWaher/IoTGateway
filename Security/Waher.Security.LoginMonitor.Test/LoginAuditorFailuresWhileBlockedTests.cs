using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Security.LoginMonitor.Test
{
	/// <summary>
	/// Tests that a temporarily blocked endpoint remains blocked, also if more failures are reported in the meantime, and that all failures are
	/// counted. Applications do not permit logins from a blocked endpoint, but it can fail in other ways, for instance during a TLS handshake.
	/// </summary>
	[TestClass]
	public class LoginAuditorFailuresWhileBlockedTests
	{
		private const string remoteEndpoint = "TestBlockedEP";
		private const string partnerEndpoint = "partner.example.org";
		private const string protocol = "Test";
		private static LoginAuditor auditor = null;

		[ClassInitialize]
		public static void ClassInitialize(TestContext _)
		{
			auditor = CreateAuditor();
		}

		private static LoginAuditor CreateAuditor()
		{
			return new LoginAuditor("Login Auditor",
				[
					new RemoteEndpointIntervals(partnerEndpoint,
						new LoginInterval(100, TimeSpan.FromHours(1)),      // Maximum 100 failed login attempts in an hour
						new LoginInterval(1000000, TimeSpan.MaxValue))      // In practice never blocked permanently.
				],
				new LoginInterval(5, TimeSpan.FromHours(1)),    // Maximum 5 failed login attempts in an hour
				new LoginInterval(2, TimeSpan.FromDays(1)),     // Maximum 2x5 failed login attempts in a day
				new LoginInterval(2, TimeSpan.FromDays(7)),     // Maximum 2x2x5 failed login attempts in a week
				new LoginInterval(2, TimeSpan.MaxValue));       // Maximum 2x2x2x5 failed login attempts in total, then blocked.
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			await auditor.UnblockAndReset(remoteEndpoint, protocol);
			await auditor.UnblockAndReset(partnerEndpoint, protocol);
		}

		[TestMethod]
		[DataRow(5, 1)]
		[DataRow(6, 1)]
		[DataRow(9, 1)]
		[DataRow(10, 24)]
		[DataRow(11, 24)]
		[DataRow(15, 24)]
		[DataRow(16, 24)]
		[DataRow(19, 24)]
		[DataRow(20, 7 * 24)]
		[DataRow(21, 7 * 24)]
		[DataRow(30, 7 * 24)]
		[DataRow(39, 7 * 24)]
		public async Task Test_01_RemainsBlocked(int NrFailures, int ExpectedHours)
		{
			DateTime Now = DateTime.UtcNow;

			await Fail(remoteEndpoint, NrFailures, Now);
			await AssertBlockedUntil(remoteEndpoint, Now.AddHours(ExpectedHours));
		}

		[TestMethod]
		public async Task Test_02_FailuresNeverShortenBlock()
		{
			DateTime Now = DateTime.UtcNow;
			DateTime Last = DateTime.MinValue;
			int i;

			for (i = 1; i <= 40; i++)
			{
				await Fail(remoteEndpoint, 1, Now.AddMinutes(i - 40));

				DateTime? Next = await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol);

				if (i < 5)
					Assert.IsNull(Next, "Blocked after " + i.ToString() + " failures.");
				else
				{
					Assert.IsNotNull(Next, "Not blocked after " + i.ToString() + " failures.");
					Assert.IsTrue(Next.Value >= Last, "Block is shorter after " + i.ToString() + " failures.");

					Last = Next.Value;
				}
			}

			Assert.AreEqual(DateTime.MaxValue, Last);
		}

		[TestMethod]
		public async Task Test_03_PermanentlyBlocked()
		{
			DateTime Now = DateTime.UtcNow;
			int i;

			for (i = 1; i <= 40; i++)
			{
				Assert.IsFalse(await auditor.ProcessLoginFailure(remoteEndpoint, protocol, Now, "Test"),
					"Permanently blocked after " + i.ToString() + " failures.");
			}

			Assert.IsTrue(await auditor.ProcessLoginFailure(remoteEndpoint, protocol, Now, "Test"), "Not permanently blocked.");
			Assert.AreEqual(DateTime.MaxValue, await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		public async Task Test_04_AcceptedAfterBlock()
		{
			DateTime Now = DateTime.UtcNow;

			await Fail(remoteEndpoint, 5, Now.AddMinutes(-70));		// Blocked until ten minutes ago.
			await Fail(remoteEndpoint, 2, Now.AddMinutes(-30));

			Assert.IsNull(await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));

			await Fail(remoteEndpoint, 3, Now);
			await AssertBlockedUntil(remoteEndpoint, Now.AddMinutes(-70).AddDays(1));
		}

		[TestMethod]
		[DataRow(100)]
		[DataRow(101)]
		[DataRow(1000)]
		[DataRow(1001)]
		public async Task Test_05_BlockDoesNotGrow(int NrFailures)
		{
			// A program that continues to fail when it is blocked can login again, an hour after it has been corrected.

			DateTime Now = DateTime.UtcNow;

			await Fail(partnerEndpoint, NrFailures, Now);
			await AssertBlockedUntil(partnerEndpoint, Now.AddHours(1));
		}

		[TestMethod]
		public async Task Test_06_StateFromDatabase()
		{
			DateTime Now = DateTime.UtcNow;

			await Fail(remoteEndpoint, 6, Now);

			// A new instance, as after a restart, has to load the state from the database.

			LoginAuditor Restarted = CreateAuditor();
			DateTime? Next = await Restarted.GetEarliestLoginOpportunity(remoteEndpoint, protocol);

			Assert.IsNotNull(Next, "Not blocked after a restart.");
			Assert.AreEqual(Now.AddHours(1), Next.Value.ToUniversalTime());
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		public async Task Test_07_StateFromEarlierVersions(DateTimeKind Kind)
		{
			// Earlier versions did not store until when the endpoint is blocked.

			DateTime Now = DateTime.UtcNow;
			DateTime Timestamp = Kind == DateTimeKind.Utc ? Now : Now.ToLocalTime();
			RemoteEndpoint Endpoint = await auditor.GetAnnotatedStateObject(remoteEndpoint, true);

			Endpoint.State = [5, 1, 1, 1];
			Endpoint.Timestamps = [Timestamp, Timestamp, Timestamp, Timestamp];

			await Fail(remoteEndpoint, 1, Now);
			await AssertBlockedUntil(remoteEndpoint, Now.AddHours(1));
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_08_Reset(bool Unblock)
		{
			await Fail(remoteEndpoint, 6, DateTime.UtcNow);

			if (Unblock)
				await auditor.UnblockAndReset(remoteEndpoint, protocol);
			else
				await auditor.ProcessLoginSuccessful(remoteEndpoint, protocol);

			Assert.IsNull(await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));

			await Fail(remoteEndpoint, 4, DateTime.UtcNow);
			Assert.IsNull(await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_09_SimultaneousFailures(bool NewEndpoint)
		{
			const int NrFailures = 16;
			int i, j;

			for (i = 0; i < 25; i++)
			{
				string Endpoint = NewEndpoint ? Guid.NewGuid().ToString() : remoteEndpoint;
				DateTime Now = DateTime.UtcNow;
				Task[] Tasks = new Task[NrFailures];

				if (!NewEndpoint)
					await auditor.UnblockAndReset(Endpoint, protocol);

				using (Barrier Start = new(NrFailures))
				{
					for (j = 0; j < NrFailures; j++)
					{
						Tasks[j] = Task.Factory.StartNew(() =>
						{
							Start.SignalAndWait();
							return auditor.ProcessLoginFailure(Endpoint, protocol, Now, "Test");
						}, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default).Unwrap();
					}

					await Task.WhenAll(Tasks);
				}

				RemoteEndpoint State = await auditor.GetAnnotatedStateObject(Endpoint);

				CollectionAssert.AreEqual(new int[] { 1, 2, 2, 1 }, State.State, "All failures have not been counted.");
				await AssertBlockedUntil(Endpoint, Now.AddDays(1));
			}
		}

		private static async Task Fail(string Endpoint, int Nr, DateTime Timestamp)
		{
			int i;

			for (i = 0; i < Nr; i++)
				await auditor.ProcessLoginFailure(Endpoint, protocol, Timestamp, "Test");
		}

		private static async Task AssertBlockedUntil(string Endpoint, DateTime ExpectedUtc)
		{
			DateTime? Next = await auditor.GetEarliestLoginOpportunity(Endpoint, protocol);

			Assert.IsNotNull(Next, "Not blocked.");
			Assert.AreEqual(ExpectedUtc, Next.Value.ToUniversalTime(), "Blocked until the wrong time.");
		}
	}
}