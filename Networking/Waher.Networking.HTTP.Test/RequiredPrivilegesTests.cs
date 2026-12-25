using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Waher.Networking.HTTP.Authentication;
using Waher.Security;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Tests that the requirements of authentication schemes are respected, when the schemes are embedded in <see cref="RequiredPrivileges"/>.
	/// </summary>
	[TestClass]
	public class RequiredPrivilegesTests : HttpServerTestsBase
	{
		private const string Unencrypted = "http://localhost:8081/Protected";
		private const string Encrypted = "https://localhost:8088/Protected";

		public TestContext TestContext { get; set; }

		private class Users : IUserSource
		{
			public Task<IUser> TryGetUser(string UserName)
			{
				return Task.FromResult<IUser>(UserName switch
				{
					"Reader" => new User(UserName, "Password", ["Read"]),
					"Other" => new User(UserName, "Password", ["Write"]),
					_ => null
				});
			}
		}

		[TestInitialize]
		public void TestInitialize()
		{
			this.Setup(true, "RequiredPrivileges." + this.TestContext.TestName + ".xml", false, false, false, false);
		}

		[TestCleanup]
		public Task TestCleanup()
		{
			return this.Cleanup();
		}

		private void Register(bool RequireEncryption, int MinStrength)
		{
			this.server.Register("/Protected", (Request, Response) => Response.Return("Hello"),
				new RequiredPrivileges([new BasicAuthentication(RequireEncryption, MinStrength, "Test", new Users())], "Read"));
		}

		private static async Task<HttpResponseMessage> Get(string Uri, string UserName)
		{
			using HttpClient Client = new(new HttpClientHandler()
			{
				ServerCertificateCustomValidationCallback = (_, _, _, _) => true	// Test certificate
			}, true);

			if (!string.IsNullOrEmpty(UserName))
			{
				Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic",
					Convert.ToBase64String(Encoding.UTF8.GetBytes(UserName + ":Password")));
			}

			return await Client.GetAsync(Uri);
		}

		private static async Task AssertGranted(string Uri)
		{
			using HttpResponseMessage Response = await Get(Uri, "Reader");
			Assert.AreEqual(HttpStatusCode.OK, Response.StatusCode);
		}

		private static async Task AssertDenied(string Uri, string UserName, bool PasswordRequested)
		{
			using HttpResponseMessage Response = await Get(Uri, UserName);
			Assert.AreEqual(HttpStatusCode.Unauthorized, Response.StatusCode);

			if (PasswordRequested)
				Assert.IsNotEmpty(Response.Headers.WwwAuthenticate);
			else
				Assert.IsEmpty(Response.Headers.WwwAuthenticate);
		}

		[TestMethod]
		[DataRow(Unencrypted)]
		[DataRow(Encrypted)]
		public async Task RequiredPrivileges_Test_01_EncryptionNotRequired(string Uri)
		{
			this.Register(false, 0);

			await AssertDenied(Uri, null, true);
			await AssertDenied(Uri, "Other", true);
			await AssertGranted(Uri);
		}

		[TestMethod]
		public async Task RequiredPrivileges_Test_02_EncryptionRequired_NotEncrypted()
		{
			this.Register(true, 0);

			await AssertDenied(Unencrypted, null, false);
			await AssertDenied(Unencrypted, "Reader", false);
		}

		[TestMethod]
		public async Task RequiredPrivileges_Test_03_EncryptionRequired_Encrypted()
		{
			this.Register(true, 0);

			await AssertDenied(Encrypted, null, true);
			await AssertDenied(Encrypted, "Other", true);
			await AssertGranted(Encrypted);
		}

		[TestMethod]
		public async Task RequiredPrivileges_Test_04_MinStrength()
		{
			this.Register(true, 100000);

			await AssertDenied(Encrypted, null, false);
			await AssertDenied(Encrypted, "Reader", false);
		}
	}
}
