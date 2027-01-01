using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Waher.Content;
using Waher.Runtime.Inventory;
using Waher.Security.JWS;

namespace Waher.Security.JWT.Test
{
	[TestClass]
	public class JwtTests
	{
		[AssemblyInitialize]
		public static void AssemblyInitialize(TestContext _)
		{
			Types.Initialize(
				typeof(IJwsAlgorithm).Assembly,
				typeof(JSON).Assembly);
		}

		[TestMethod]
		public void JWT_Test_01_Parse_Secure()
		{
			JwtToken Token = new("eyJ0eXAiOiJKV1QiLA0KICJhbGciOiJIUzI1NiJ9.eyJpc3MiOiJqb2UiLA0KICJleHAiOjEzMDA4MTkzODAsDQogImh0dHA6Ly9leGFtcGxlLmNvbS9pc19yb290Ijp0cnVlfQ.dBjftJeZ4CVP-mB92K27uhbUJU1p1r_wW1gFWFOEjXk");

			Assert.AreEqual("JWT", Token.Type);
			Assert.IsTrue(Token.Algorithm is HmacSha256);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.Issuer, out object Issuer));
			Assert.AreEqual("joe", Issuer);
			Assert.AreEqual("joe", Token.Issuer);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.ExpirationTime, out object Expires));
			Assert.AreEqual(1300819380, Expires);
			Assert.AreEqual(new DateTime(2011, 3, 22, 18, 43, 0, DateTimeKind.Utc), Token.Expiration);

			Assert.AreEqual(true, Token.TryGetClaim("http://example.com/is_root", out object IsRoot));
			Assert.AreEqual(true, IsRoot);
		}

		[TestMethod]
		public void JWT_Test_02_Parse_Unsecure()
		{
			JwtToken Token = new("eyJhbGciOiJub25lIn0.eyJpc3MiOiJqb2UiLA0KICJleHAiOjEzMDA4MTkzODAsDQogImh0dHA6Ly9leGFtcGxlLmNvbS9pc19yb290Ijp0cnVlfQ.");

			Assert.IsNull(Token.Algorithm);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.Issuer, out object Issuer));
			Assert.AreEqual("joe", Issuer);
			Assert.AreEqual("joe", Token.Issuer);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.ExpirationTime, out object Expires));
			Assert.AreEqual(1300819380, Expires);
			Assert.AreEqual(new DateTime(2011, 3, 22, 18, 43, 0, DateTimeKind.Utc), Token.Expiration);

			Assert.AreEqual(true, Token.TryGetClaim("http://example.com/is_root", out object IsRoot));
			Assert.AreEqual(true, IsRoot);
		}

		[TestMethod]
		public void JWT_Test_03_Validate_ValidToken()
		{
			JwtToken Token = new("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiYWRtaW4iOnRydWV9.TJVA95OrM7E2cBab30RMHrHDcEfxjoYZgeFONFh7HgQ");

			Assert.AreEqual("JWT", Token.Type);
			Assert.IsTrue(Token.Algorithm is HmacSha256);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.Subject, out object Subject));
			Assert.AreEqual("1234567890", Subject);
			Assert.AreEqual("1234567890", Token.Subject);

			Assert.AreEqual(true, Token.TryGetClaim("name", out object Name));
			Assert.AreEqual("John Doe", Name);

			Assert.AreEqual(true, Token.TryGetClaim("admin", out object Admin));
			Assert.AreEqual(true, Admin);

			using JwtFactory Factory = JwtFactory.CreateHmacSha256(Encoding.ASCII.GetBytes("secret"), "Test");
			Assert.AreEqual(true, Factory.IsValid(Token));
		}

		[TestMethod]
		public void JWT_Test_04_Validate_InvalidToken()
		{
			JwtToken Token = new("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiYWRtaW4iOnRydWV9.TJVA95OrM7E2cBab30RMHrHDcEfxjoYZgeFONFh7HgQ");

			Assert.AreEqual("JWT", Token.Type);
			Assert.IsTrue(Token.Algorithm is HmacSha256);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.Subject, out object Subject));
			Assert.AreEqual("1234567890", Subject);
			Assert.AreEqual("1234567890", Token.Subject);

			Assert.AreEqual(true, Token.TryGetClaim("name", out object Name));
			Assert.AreEqual("John Doe", Name);

			Assert.AreEqual(true, Token.TryGetClaim("admin", out object Admin));
			Assert.AreEqual(true, Admin);

			using JwtFactory Factory = JwtFactory.CreateHmacSha256(Encoding.ASCII.GetBytes("wrong secret"), "Test");
			Assert.AreEqual(false, Factory.IsValid(Token));
		}

		[TestMethod]
		public void JWT_Test_05_CreateToken_HS256()
		{
			using JwtFactory Factory = JwtFactory.CreateHmacSha256("Test");
			DateTime Expires = DateTime.Today.ToUniversalTime().AddDays(2);
			string TokenStr = Factory.Create(
				new KeyValuePair<string, object>(JwtClaims.Subject, "test user"),
				new KeyValuePair<string, object>(JwtClaims.ExpirationTime, Expires));
			JwtToken Token = new(TokenStr);

			Assert.AreEqual("JWT", Token.Type);
			Assert.IsTrue(Token.Algorithm is HmacSha256);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.Subject, out object Subject));
			Assert.AreEqual("test user", Subject);
			Assert.AreEqual("test user", Token.Subject);

			Assert.AreEqual(Expires, Token.Expiration);

			Assert.AreEqual(true, Factory.IsValid(Token));
		}

		[TestMethod]
		public void JWT_Test_06_CreateToken_RS256()
		{
			using JwtFactory Factory = JwtFactory.CreateRsa256("Test");
			DateTime Expires = DateTime.Today.ToUniversalTime().AddDays(2);
			string TokenStr = Factory.Create(
				new KeyValuePair<string, object>(JwtClaims.Subject, "test user"),
				new KeyValuePair<string, object>(JwtClaims.ExpirationTime, Expires));
			JwtToken Token = new(TokenStr);

			Assert.AreEqual("JWT", Token.Type);
			Assert.IsTrue(Token.Algorithm is RsaSsaPkcsSha256);

			Assert.AreEqual(true, Token.TryGetClaim(JwtClaims.Subject, out object Subject));
			Assert.AreEqual("test user", Subject);
			Assert.AreEqual("test user", Token.Subject);

			Assert.AreEqual(Expires, Token.Expiration);

			Assert.AreEqual(true, Factory.IsValid(Token));
		}

		/// <summary>
		/// A user authenticated using a token with a scope only has the privileges included in the scope, and only if the user itself
		/// has them.
		/// </summary>
		/// <param name="Scope">Scope of token.</param>
		/// <param name="Privilege">Privilege</param>
		/// <param name="Expected">If the user is expected to have the privilege.</param>
		[TestMethod]
		[DataRow("MCP:Calendar:Tools", "OAUTH.Scope.MCP.Calendar.Tools", true)]
		[DataRow("MCP:Calendar:Tools", "OAUTH.Scope.MCP.Calendar.Tools.DaysBetween", true)]
		[DataRow("MCP:Calendar:Tools", "OAUTH.Scope.MCP.Calendar.ToolsForAll", false)]
		[DataRow("MCP:Calendar:Tools", "OAUTH.Scope.MCP.Calendar.Prompts", false)]
		[DataRow("MCP:Calendar:Tools", "OAUTH.Scope.MCP.Calendar", false)]
		[DataRow("MCP:Calendar:Tools", "OAUTH.Scope.", false)]
		[DataRow("MCP:Calendar:Tools", "Admin.Users", false)]
		[DataRow("MCP:Calendar:Tools", "", true)]
		[DataRow("mcp:calendar:tools", "OAUTH.Scope.MCP.Calendar.Tools", false)]
		[DataRow(" MCP:Calendar:Tools  MCP:Calendar:Prompts ", "OAUTH.Scope.MCP.Calendar.Prompts", true)]
		[DataRow("MCP:Calendar:Tools MCP:Mail:Tools", "OAUTH.Scope.MCP.Mail.Tools", false)]
		[DataRow("", "OAUTH.Scope.MCP.Calendar.Tools", false)]
		[DataRow("", "Admin.Users", false)]
		public void JWT_Test_07_Privileges_Of_Limited_User(string Scope, string Privilege, bool Expected)
		{
			IUser User = new TestUser("Alice", "", "Admin.Users", "OAUTH.Scope.", "OAUTH.Scope.MCP.Calendar",
				"OAUTH.Scope.MCP.Calendar.Tools", "OAUTH.Scope.MCP.Calendar.Tools.DaysBetween", "OAUTH.Scope.MCP.Calendar.ToolsForAll",
				"OAUTH.Scope.MCP.Calendar.Prompts");
			IUser Limited = ScopedUser.Create(User, Scope);

			Assert.AreEqual(Expected, Limited.HasPrivilege(Privilege));
			Assert.AreEqual("Alice", Limited.UserName);
			Assert.AreSame(User, ScopedUser.GetUser(Limited));
			Assert.AreSame(User, ScopedUser.GetUser(User));
			Assert.IsNull(ScopedUser.GetUser(null));
		}

		/// <summary>
		/// Tokens created for a limited user must not give access to more than the token used to authenticate the user.
		/// </summary>
		/// <param name="RequestedScope">Requested scope, or null if none is requested.</param>
		/// <param name="Expected">Scope of the new token, or null if no token is expected.</param>
		[TestMethod]
		[DataRow(null, "MCP:Calendar MCP:Mail:Tools")]
		[DataRow("MCP:Mail:Tools", "MCP:Mail:Tools")]
		[DataRow("MCP:Calendar:Tools", "MCP:Calendar:Tools")]
		[DataRow("MCP:Mail", null)]
		[DataRow("MCP:Mail:Tools MCP:Files:Tools", null)]
		public async Task JWT_Test_08_Tokens_Of_Limited_User(string RequestedScope, string Expected)
		{
			using JwtFactory Factory = JwtFactory.CreateHmacSha256("Test");
			ScopedUserWithClaims User = (ScopedUserWithClaims)ScopedUser.Create(new TestUser("Alice"), "MCP:Calendar MCP:Mail:Tools");
			KeyValuePair<string, object>[] Claims = RequestedScope is null ? [] : [new(JwtClaims.Scope, RequestedScope)];
			string TokenStr = await User.CreateToken(Factory, true, Claims);

			if (Expected is null)
				Assert.IsNull(TokenStr);
			else
			{
				JwtToken Token = new(TokenStr);

				Assert.AreEqual("Alice", Token.Subject);
				Assert.IsTrue(Token.TryGetClaim(JwtClaims.Scope, out object Scope));
				Assert.AreEqual(Expected, Scope);
			}

			Dictionary<string, object> ClaimsOfUser = new(await User.CreateClaims(true));
			Assert.AreEqual("Alice", ClaimsOfUser[JwtClaims.Subject]);
			Assert.AreEqual("MCP:Calendar MCP:Mail:Tools", ClaimsOfUser[JwtClaims.Scope]);
		}

		/// <summary>
		/// A client that lacks a privilege must be told a scope it can request.
		/// </summary>
		/// <param name="Privilege">Missing privilege</param>
		/// <param name="Expected">Scope the client needs, or null if no scope includes the privilege.</param>
		[TestMethod]
		[DataRow("OAUTH.Scope.MCP.Files.Resources.List", "MCP:Files:Resources")]
		[DataRow("OAUTH.Scope.MCP.Files.Resources", "MCP:Files:Resources")]
		[DataRow("OAUTH.Scope.MCP.Files.ResourcesOfOthers", "MCP:Files")]
		[DataRow("OAUTH.Scope.MCP.Mail.Tools", "MCP:Mail:Tools")]
		[DataRow("Admin.Users", null)]
		[DataRow("OAUTH.Scope.", null)]
		[DataRow("", null)]
		[DataRow(null, null)]
		public void JWT_Test_09_Scope_That_Includes_Privilege(string Privilege, string Expected)
		{
			string[] SupportedScopes = ["MCP:Files", "MCP:Files:Resources", "MCP:Files:Tools"];

			Assert.AreEqual(Expected is not null, ScopedUser.TryGetScope(Privilege, SupportedScopes, out string Scope));
			Assert.AreEqual(Expected, Scope);

			Assert.AreEqual(Expected is not null, ScopedUser.TryGetScope(Privilege, null, out Scope));
			Assert.AreEqual(Expected is null ? null : Privilege["OAUTH.Scope.".Length..].Replace('.', ':'), Scope);
		}

		/// <summary>
		/// User with a list of privileges.
		/// </summary>
		private class TestUser(string UserName, params string[] Privileges) : IUserWithClaims
		{
			public string UserName { get; } = UserName;
			public string FederatedUserName => this.UserName + "@example.org";
			public string FriendlyName => this.UserName;
			public string PasswordHash => string.Empty;
			public string PasswordHashType => string.Empty;
			public bool HasPrivilege(string Privilege) => Array.IndexOf(Privileges, Privilege) >= 0;

			public Task<IEnumerable<KeyValuePair<string, object>>> CreateClaims(bool Encrypted)
			{
				return Task.FromResult<IEnumerable<KeyValuePair<string, object>>>([new(JwtClaims.Subject, this.UserName)]);
			}

			public async Task<string> CreateToken(JwtFactory Factory, bool Encrypted, params KeyValuePair<string, object>[] AdditionalClaims)
			{
				return Factory.Create([.. await this.CreateClaims(Encrypted), .. AdditionalClaims]);
			}
		}
	}
}
