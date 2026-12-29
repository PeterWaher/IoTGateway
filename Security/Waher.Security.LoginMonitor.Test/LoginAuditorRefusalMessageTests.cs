using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Security.LoginMonitor.Test
{
	/// <summary>
	/// Tests the message telling the user when to try again. The user can be in another time zone than the server.
	/// </summary>
	[TestClass]
	public class LoginAuditorRefusalMessageTests
	{
		private const string remoteEndpoint = "203.0.113.8";
		private const string protocol = "Test";

		[TestMethod]
		public void Test_01_Today()
		{
			DateTime TP = DateTime.Today.AddHours(12);

			AssertMessage(TP, TP.ToLongTimeString());
		}

		[TestMethod]
		public void Test_02_Tomorrow()
		{
			DateTime TP = DateTime.Today.AddDays(1).AddHours(12);

			AssertMessage(TP, TP.ToLongTimeString() + " tomorrow");
		}

		/// <summary>
		/// Time zones can change between winter and summer time before the time is up.
		/// </summary>
		[TestMethod]
		[DataRow(2)]
		[DataRow(7)]
		[DataRow(91)]
		[DataRow(182)]
		[DataRow(273)]
		public void Test_03_Later(int Days)
		{
			DateTime TP = DateTime.Today.AddDays(Days).AddHours(12);

			AssertMessage(TP, TP.ToLongTimeString() + ", " + TP.ToShortDateString());
		}

		[TestMethod]
		public void Test_04_Utc()
		{
			DateTime TP = DateTime.Today.AddDays(2).AddHours(12);

			Assert.AreEqual(LoginAuditor.GetRefusalMessage(remoteEndpoint, TP),
				LoginAuditor.GetRefusalMessage(remoteEndpoint, TP.ToUniversalTime()));
		}

		[TestMethod]
		public void Test_05_Blocked()
		{
			Assert.AreEqual("This endpoint (" + remoteEndpoint + ") has been blocked from the system.",
				LoginAuditor.GetRefusalMessage(remoteEndpoint, DateTime.MaxValue));
		}

		[TestMethod]
		public async Task Test_06_FailedLogins()
		{
			LoginAuditor Auditor = new("Login Auditor",
				new LoginInterval(5, TimeSpan.FromHours(1)),
				new LoginInterval(2, TimeSpan.FromDays(1)));

			await Auditor.UnblockAndReset(remoteEndpoint, protocol);

			for (int i = 0; i < 5; i++)
			{
				Assert.IsNull(await Auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol));
				await Auditor.ProcessLoginFailure(remoteEndpoint, protocol, DateTime.UtcNow, "Test");
			}

			DateTime? Next = await Auditor.GetEarliestLoginOpportunity(remoteEndpoint, protocol);
			Assert.IsNotNull(Next);

			string Time = Next.Value.ToLongTimeString();

			if (Next.Value.Date != DateTime.Today)
				Time += " tomorrow";

			AssertMessage(Next.Value, Time);

			await Auditor.UnblockAndReset(remoteEndpoint, protocol);
		}

		private static void AssertMessage(DateTime EarliestLogin, string ExpectedTime)
		{
			string Offset = EarliestLogin.ToString("zzz");

			if (Offset == "+00:00")
				Offset = string.Empty;

			Assert.AreEqual("Too many failed login attempts in a row registered. Try again after " + ExpectedTime + " (UTC" + Offset +
				"). Remote Endpoint: " + remoteEndpoint, LoginAuditor.GetRefusalMessage(remoteEndpoint, EarliestLogin));
		}
	}
}