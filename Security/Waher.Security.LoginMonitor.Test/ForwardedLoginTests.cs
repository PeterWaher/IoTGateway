using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Security.LoginMonitor.Test
{
	/// <summary>
	/// Tests that servers can find out who a service logs in for, and that failed attempts are limited in the same way as when the client logs in
	/// itself.
	/// </summary>
	[TestClass]
	public class ForwardedLoginTests
	{
		private const string protocol = "Test";

		[TestMethod]
		public void Test_01_ConnectionFound()
		{
			ForwardedLogin Login = new("203.0.113.1:50000", "Test");

			Assert.IsFalse(ForwardedLogin.TryGetSource("Connection1", out string Source));
			Assert.IsNull(Source);

			Login.ConnectionId = "Connection1";

			Assert.IsTrue(ForwardedLogin.TryGetSource("Connection1", out Source));
			Assert.AreEqual("203.0.113.1 (Test)", Source);
			Assert.IsFalse(ForwardedLogin.TryGetSource("connection1", out _));

			Login.ConnectionId = null;

			Assert.IsFalse(ForwardedLogin.TryGetSource("Connection1", out _));
		}

		[TestMethod]
		public void Test_02_Reconnected()
		{
			ForwardedLogin Login = new("203.0.113.2", "Test")
			{
				ConnectionId = "Connection2a"
			};

			Login.ConnectionId = "Connection2b";

			Assert.IsFalse(ForwardedLogin.TryGetSource("Connection2a", out _));
			Assert.IsTrue(ForwardedLogin.TryGetSource("Connection2b", out string Source));
			Assert.AreEqual(Login.Source, Source);

			Login.ConnectionId = "Connection2b";	// The same identity can be used when the stream is restarted.

			Assert.IsTrue(ForwardedLogin.TryGetSource("Connection2b", out _));

			Login.ConnectionId = null;

			Assert.IsFalse(ForwardedLogin.TryGetSource("Connection2b", out _));
		}

		[TestMethod]
		[DataRow(null)]
		[DataRow("")]
		public void Test_03_NoConnectionId(string ConnectionId)
		{
			ForwardedLogin Login = new("203.0.113.3", "Test")
			{
				ConnectionId = ConnectionId
			};

			Assert.IsNull(Login.ConnectionId);
			Assert.IsFalse(ForwardedLogin.TryGetSource(ConnectionId, out _));
		}

		/// <summary>
		/// A server that is not to be trusted can return the identity of a connection that belongs to somebody else.
		/// </summary>
		[TestMethod]
		public void Test_04_ConnectionOfSomebodyElse()
		{
			ForwardedLogin First = new("203.0.113.4", "Test")
			{
				ConnectionId = "Connection4"
			};

			ForwardedLogin Second = new("203.0.113.5", "Test")
			{
				ConnectionId = "Connection4"
			};

			Assert.IsTrue(ForwardedLogin.TryGetSource("Connection4", out string Source));
			Assert.AreEqual(First.Source, Source);

			Second.ConnectionId = null;

			Assert.IsTrue(ForwardedLogin.TryGetSource("Connection4", out Source));
			Assert.AreEqual(First.Source, Source);

			First.ConnectionId = null;

			Assert.IsFalse(ForwardedLogin.TryGetSource("Connection4", out _));
		}

		[TestMethod]
		[DataRow("203.0.113.7:50000", "203.0.113.7 (Test)", "203.0.113.7")]
		[DataRow("203.0.113.7", "203.0.113.7 (Test)", "203.0.113.7")]
		[DataRow("[2001:db8::7]:50000", "[2001:db8::7] (Test)", "[2001:db8::7]")]
		[DataRow("[2001:db8::7]", "[2001:db8::7] (Test)", "[2001:db8::7]")]
		[DataRow("partner.example.org", "partner.example.org (Test)", "partner.example.org")]
		public void Test_05_Source(string RemoteEndPoint, string Source, string Client)
		{
			Assert.AreEqual(Source, new ForwardedLogin(RemoteEndPoint, "Test").Source);
			Assert.AreEqual(Client, ForwardedLogin.GetRemoteEndPoint(Source));
			Assert.AreEqual(RemoteEndPoint, ForwardedLogin.GetRemoteEndPoint(RemoteEndPoint));
		}

		[TestMethod]
		[DataRow(null)]
		[DataRow("")]
		[DataRow(")")]
		[DataRow(" (Test)")]
		[DataRow("Test(1)")]
		public void Test_06_NoClient(string Source)
		{
			Assert.AreEqual(Source, ForwardedLogin.GetRemoteEndPoint(Source));
		}

		/// <summary>
		/// The attempts have a counter of their own. Other successful logins from the address do not give the client more attempts, and other logins
		/// from the address are not refused.
		/// </summary>
		[TestMethod]
		[DataRow("203.0.113.7:50000")]
		[DataRow("[2001:db8::7]:50000")]
		public async Task Test_07_SeparateCounter(string RemoteEndPoint)
		{
			LoginAuditor Auditor = new("Login Auditor", CreateIntervals(5));
			string Source = new ForwardedLogin(RemoteEndPoint, "Test").Source;

			await Auditor.UnblockAndReset(Source, protocol);
			await Auditor.UnblockAndReset(RemoteEndPoint, protocol);

			for (int i = 0; i < 5; i++)
			{
				Assert.IsNull(await Auditor.GetEarliestLoginOpportunity(Source, protocol));

				await Auditor.ProcessLoginFailure(Source, protocol, DateTime.UtcNow, "Test");
				await Auditor.ProcessLoginSuccessful(RemoteEndPoint, protocol);
			}

			Assert.IsNotNull(await Auditor.GetEarliestLoginOpportunity(Source, protocol));
			Assert.IsNull(await Auditor.GetEarliestLoginOpportunity(RemoteEndPoint, protocol));

			await Auditor.UnblockAndReset(Source, protocol);
		}

		/// <summary>
		/// Limits defined for a client, or for its network, also apply when a service logs in for the client.
		/// </summary>
		[TestMethod]
		[DataRow("203.0.113.9", "203.0.113.9", 2)]
		[DataRow("203.0.113.0/24", "203.0.113.10", 2)]
		[DataRow("[2001:db8::9]", "[2001:db8::9]", 2)]
		[DataRow("partner.example.org", "partner.example.org", 2)]
		[DataRow("203.0.113.11 (Test)", "203.0.113.11", 2)]
		[DataRow("203.0.113.9", "203.0.113.12", 5)]
		[DataRow("198.51.100.0/24", "203.0.113.13", 5)]
		public async Task Test_08_Exceptions(string Exception, string RemoteEndPoint, int NrAttempts)
		{
			LoginAuditor Auditor = new("Login Auditor", [new(Exception, CreateIntervals(2))], CreateIntervals(5));
			string Source = new ForwardedLogin(RemoteEndPoint, "Test").Source;

			await Auditor.UnblockAndReset(Source, protocol);

			for (int i = 0; i < NrAttempts; i++)
			{
				Assert.IsNull(await Auditor.GetEarliestLoginOpportunity(Source, protocol));
				await Auditor.ProcessLoginFailure(Source, protocol, DateTime.UtcNow, "Test");
			}

			Assert.IsNotNull(await Auditor.GetEarliestLoginOpportunity(Source, protocol));

			await Auditor.UnblockAndReset(Source, protocol);
		}

		private static LoginInterval[] CreateIntervals(int NrAttempts)
		{
			return
			[
				new LoginInterval(NrAttempts, TimeSpan.FromHours(1)),
				new LoginInterval(2, TimeSpan.FromDays(1))
			];
		}

		/// <summary>
		/// Information about clients, for instance where they are, is found using their addresses.
		/// </summary>
		[TestMethod]
		[DataRow("203.0.113.14 (Test)", "203.0.113.14")]
		[DataRow("203.0.113.14:50000", "203.0.113.14:50000")]
		public async Task Test_09_Annotation(string Source, string Expected)
		{
			static Task Annotate(object Sender, AnnotateEndpointEventArgs e)
			{
				e.AddTag("Found", e.RemoteEndPoint);
				return Task.CompletedTask;
			}

			LoginAuditor.AnnotateEndpoint += Annotate;
			try
			{
				KeyValuePair<string, object>[] Tags = await LoginAuditor.Annotate(Source);

				Assert.HasCount(1, Tags);
				Assert.AreEqual("Found", Tags[0].Key);
				Assert.AreEqual(Expected, Tags[0].Value);
			}
			finally
			{
				LoginAuditor.AnnotateEndpoint -= Annotate;
			}
		}
	}
}