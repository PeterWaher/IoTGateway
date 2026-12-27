using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Events;

namespace Waher.Security.LoginMonitor.Test
{
	/// <summary>
	/// Tests that login attempts are refused for the right amount of time, whatever time zone the computer uses, and whether failed login attempts
	/// are reported in UTC, as events are, or in local time.
	/// </summary>
	[TestClass]
	public class LoginAuditorTimeZoneTests
	{
		private const string remoteEndpoint = "TestTimeZoneEP";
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
				new LoginInterval(5, TimeSpan.FromHours(1)),    // Maximum 5 failed login attempts in an hour
				new LoginInterval(2, TimeSpan.FromDays(1)),     // Maximum 2x5 failed login attempts in a day
				new LoginInterval(2, TimeSpan.FromDays(7)),     // Maximum 2x2x5 failed login attempts in a week
				new LoginInterval(2, TimeSpan.MaxValue));       // Maximum 2x2x2x5 failed login attempts in total, then blocked.
		}

		[TestInitialize]
		public async Task TestInitialize()
		{
			await auditor.UnblockAndReset(remoteEndpoint, protocol);
			Assert.IsNull(await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		[DataRow(DateTimeKind.Unspecified)]
		public async Task Test_01_RefusedForOneHour(DateTimeKind Kind)
		{
			DateTime First = await Fail(5, TimeSpan.Zero, Kind);
			AssertRefusedUntil(First.AddHours(1), await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		[DataRow(DateTimeKind.Unspecified)]
		public async Task Test_02_RefusedInLastMinutes(DateTimeKind Kind)
		{
			DateTime First = await Fail(5, TimeSpan.FromMinutes(55), Kind);
			AssertRefusedUntil(First.AddHours(1), await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		[DataRow(DateTimeKind.Unspecified)]
		public async Task Test_03_AcceptedAfterOneHour(DateTimeKind Kind)
		{
			await Fail(5, TimeSpan.FromMinutes(61), Kind);
			Assert.IsNull(await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		[DataRow(DateTimeKind.Unspecified)]
		public async Task Test_04_RefusedForOneDay(DateTimeKind Kind)
		{
			DateTime First = await Fail(10, TimeSpan.Zero, Kind);
			AssertRefusedUntil(First.AddDays(1), await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		public async Task Test_05_LoggedEvents()
		{
			DateTime Before = DateTime.UtcNow;
			int i;

			for (i = 0; i < 5; i++)
			{
				Assert.IsNull(await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));

				await auditor.Queue(new Event(EventType.Notice, "Login failed.", "User", remoteEndpoint, "LoginFailure", EventLevel.Minor,
					string.Empty, string.Empty, string.Empty, new KeyValuePair<string, object>("Protocol", protocol)));
			}

			DateTime After = DateTime.UtcNow;
			DateTime? Next = await auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol);

			Assert.IsNotNull(Next, "Login attempts are not refused.");
			Assert.AreEqual(DateTimeKind.Local, Next.Value.Kind, "Users of the class expect local time.");

			TimeSpan Refused = Next.Value.ToUniversalTime() - Before;

			Assert.IsTrue(Refused >= TimeSpan.FromHours(1), "Refused for too short a time: " + Refused.ToString());
			Assert.IsTrue(Refused <= After - Before + TimeSpan.FromHours(1), "Refused for too long a time: " + Refused.ToString());
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		public async Task Test_06_StateFromDatabase(DateTimeKind Kind)
		{
			DateTime First = await Fail(5, TimeSpan.Zero, Kind);

			// A new instance, as after a restart, has to load the state from the database.

			AssertRefusedUntil(First.AddHours(1), await CreateAuditor().GetEarliestLoginOpportunity(remoteEndpoint, protocol));
		}

		[TestMethod]
		[DataRow(DateTimeKind.Utc)]
		[DataRow(DateTimeKind.Local)]
		public void Test_07_StateFromEarlierVersions(DateTimeKind Kind)
		{
			// Earlier versions stored time as reported, i.e. in UTC or in local time.

			DateTime First = DateTime.UtcNow;
			DateTime Timestamp = ToKind(First, Kind);
			RemoteEndpoint Endpoint = new()
			{
				Endpoint = remoteEndpoint,
				State = [5, 1, 1, 1],
				Timestamps = [Timestamp, Timestamp, Timestamp, Timestamp]
			};

			AssertRefusedUntil(First.AddHours(1), auditor.GetEarliestLoginOpportunity(Endpoint));
		}

		/// <summary>
		/// Reports failed login attempts.
		/// </summary>
		/// <param name="Nr">Number of failed login attempts.</param>
		/// <param name="Age">How long ago the attempts were made.</param>
		/// <param name="Kind">Kind of time to report.</param>
		/// <returns>When the attempts were made, in UTC.</returns>
		private static async Task<DateTime> Fail(int Nr, TimeSpan Age, DateTimeKind Kind)
		{
			DateTime Utc = DateTime.UtcNow.Subtract(Age);
			DateTime Timestamp = ToKind(Utc, Kind);
			int i;

			for (i = 0; i < Nr; i++)
				await auditor.ProcessLoginFailure(remoteEndpoint, protocol, Timestamp, "Test");

			return Utc;
		}

		private static DateTime ToKind(DateTime Utc, DateTimeKind Kind)
		{
			if (Kind == DateTimeKind.Utc)
				return Utc;
			else
				return DateTime.SpecifyKind(Utc.ToLocalTime(), Kind);
		}

		private static void AssertRefusedUntil(DateTime ExpectedUtc, DateTime? Next)
		{
			Assert.IsNotNull(Next, "Login attempts are not refused.");
			Assert.AreEqual(ExpectedUtc, Next.Value.ToUniversalTime(), "Login attempts are refused until the wrong time.");
			Assert.AreEqual(DateTimeKind.Local, Next.Value.Kind, "Users of the class expect local time.");
		}
	}
}
