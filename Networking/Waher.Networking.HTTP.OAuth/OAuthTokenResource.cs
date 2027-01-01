using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Events;
using Waher.Networking.HTTP.Authentication;
using Waher.Networking.HTTP.OAuth.Clients;
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;
using Waher.Runtime.IO;
using Waher.Security;
using Waher.Security.JWT;
using Waher.Security.LoginMonitor;
using Waher.Security.Users;

namespace Waher.Networking.HTTP.OAuth
{
	/// <summary>
	/// OAUTH token resource, as defined in RFC 6749.
	/// https://datatracker.ietf.org/doc/html/rfc6749
	/// </summary>
	public class OAuthTokenResource : OAuthResource, IHttpPostMethod
	{
		/// <summary>
		/// Default token resource path: /oauth/token
		/// </summary>
		public const string DefaultResourcePath = "/oauth/token";

		private static readonly Cache<string, TokenRef> codes = new Cache<string, TokenRef>(int.MaxValue, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));
		private static readonly Cache<string, TokenFamily> refreshTokens = new Cache<string, TokenFamily>(int.MaxValue, TimeSpan.FromHours(1), TimeSpan.FromHours(1));
		private static readonly Cache<string, TokenFamily> usedRefreshTokens = new Cache<string, TokenFamily>(int.MaxValue, TimeSpan.FromHours(1), TimeSpan.FromHours(1));

		/// <summary>
		/// OAUTH token resource, as defined in RFC 6749.
		/// </summary>
		/// <param name="Environment">OAuth2 environment.</param>
		public OAuthTokenResource(OAuth2Environment Environment)
			: this(Environment, DefaultResourcePath)
		{
		}

		/// <summary>
		/// OAUTH token resource, as defined in RFC 6749.
		/// </summary>
		/// <param name="Environment">OAuth2 environment.</param>
		/// <param name="ResourceName">Resource name.</param>
		public OAuthTokenResource(OAuth2Environment Environment, string ResourceName)
			: base(Environment, ResourceName)
		{
			Environment.Register(this);
		}


		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		internal async Task<string?> GenerateTokenCode(IUserWithClaims User, bool Encrypted,
			string ClientId, string CodeChallenge, string CodeChallengeMethod,
			string RedirectUri, string Scope)
		{
			string? Token = await this.CreateToken(User, Encrypted, Scope);
			if (string.IsNullOrEmpty(Token))
				return null;

			string Code = this.GenerateRandomCode();

			codes[Code] = new TokenRef(Token, User, ClientId, CodeChallenge,
				CodeChallengeMethod, RedirectUri, 3600, Scope);

			return Code;
		}

		/// <summary>
		/// Generates a random unique code.
		/// </summary>
		/// <returns>Random unique code.</returns>
		private string GenerateRandomCode()
		{
			string Code;

			do
			{
				Code = OAuth2Environment.GenerateRandomCode(64);
			}
			while (
				codes.ContainsKey(Code) ||
				refreshTokens.ContainsKey(Code) ||
				usedRefreshTokens.ContainsKey(Code));

			return Code;
		}

		private class TokenRef
		{
			public TokenRef(string Token, IUserWithClaims User, string ClientId,
				string CodeChallenge, string CodeChallengeMethod, string RedirectUri,
				int ExpiresIn, string Scope)
			{
				this.Token = Token;
				this.User = User;
				this.ClientId = ClientId;
				this.CodeChallenge = CodeChallenge;
				this.CodeChallengeMethod = CodeChallengeMethod;
				this.RedirectUri = RedirectUri;
				this.ExpiresIn = ExpiresIn;
				this.Scope = Scope;
			}

			public string Token;
			public string ClientId;
			public string CodeChallenge;
			public string CodeChallengeMethod;
			public string RedirectUri;
			public string Scope;
			public IUserWithClaims User;
			public int ExpiresIn;

			public async Task<bool> Check(string CodeVerifier, HttpResponse Response)
			{
				switch (this.CodeChallengeMethod)
				{
					case "plain":
						if (CodeVerifier != this.CodeChallenge)
						{
							await BadRequest(Response, "invalid_grant",
								"Invalid code_verifier.");
							return false;
						}
						break;

					case "S256":
						string ExpectedCodeChallenge = Base64Url.Encode(
							Hashes.ComputeSHA256Hash(Encoding.UTF8.GetBytes(CodeVerifier)));

						if (ExpectedCodeChallenge != this.CodeChallenge)
						{
							await BadRequest(Response, "invalid_grant",
								"Invalid code_verifier.");
							return false;
						}
						break;

					default:
						await BadRequest(Response, "invalid_request",
							"Unsupported code_challenge_method: " + this.CodeChallengeMethod);
						return false;
				}

				return true;
			}
		}


		/// <summary>
		/// Executes the POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public async Task POST(HttpRequest Request, HttpResponse Response)
		{
			if (!Request.HasData)
			{
				await BadRequest(Response, "invalid_request", "No payload in request.");
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is Dictionary<string, string> Form))
			{
				await BadRequest(Response, "invalid_request",
					"Expected URL-encoded WWW form.");
				return;
			}

			if (!Form.TryGetValue("grant_type", out string GrantType))
			{
				await BadRequest(Response, "invalid_request", "Missing grant_type.");
				return;
			}

			if (!Form.TryGetValue("scope", out string Scope))
				Scope = string.Empty;
			else if (!IsValidScope(Scope))
			{
				await BadRequest(Response, "invalid_scope", "Invalid scope parameter.");
				return;
			}

			string ClientId;
			string? Token;
			IUserWithClaims User;
			TokenFamily? TokenFamily = null;
			bool IssueRefreshToken = true;

			switch (GrantType)
			{
				case "authorization_code":
					if (!Form.TryGetValue("code", out string Code))
					{
						await BadRequest(Response, "invalid_request", "Missing code.");
						return;
					}

					if (!codes.TryGetValue(Code, out TokenRef Ref))
					{
						await BadRequest(Response, "invalid_grant", "Invalid code.");
						return;
					}

					if (!Form.TryGetValue("redirect_uri", out string RedirectUri))
					{
						await BadRequest(Response, "invalid_request", "Missing redirect_uri.");
						return;
					}

					if (!TryGetClientId(Request, Form, out ClientId))
					{
						await BadRequest(Response, "invalid_request", "Missing client_id.");
						return;
					}

					if (ClientId != Ref.ClientId)
					{
						await BadRequest(Response, "invalid_grant", "Code was issued to another client.");
						return;
					}

					if (Ref.RedirectUri != RedirectUri)
					{
						await BadRequest(Response, "invalid_grant", "Code was issued for another redirect_uri.");
						return;
					}

					if (!await this.CheckClientAuthentication(ClientId, Form, Request, Response))
						return;

					if (!string.IsNullOrEmpty(Ref.CodeChallenge))
					{
						if (!Form.TryGetValue("code_verifier", out string CodeVerifier))
						{
							await BadRequest(Response, "invalid_request", "Missing code_verifier.");
							return;
						}

						if (!await Ref.Check(CodeVerifier, Response))
							return;
					}
					else if (Form.TryGetValue("code_verifier", out string UnexpectedVerifier) &&
						!string.IsNullOrEmpty(UnexpectedVerifier))	// RFC 9700, §2.1.1
					{
						await BadRequest(Response, "invalid_grant", "Code was issued without code_challenge.");
						return;
					}

					codes.Remove(Code);
					Token = Ref.Token;
					User = Ref.User;
					Scope = Ref.Scope;
					break;

				case "client_credentials":
				case "password":
					string ClientSecret = string.Empty;
					string InvalidGrantCode;
					bool HasCredentials;
					bool IsAuthenticated = false;

					if (GrantType == "password")
					{
						InvalidGrantCode = "invalid_grant";
						HasCredentials = Form.TryGetValue("username", out ClientId) &&
							Form.TryGetValue("password", out ClientSecret);
					}
					else
					{
						InvalidGrantCode = "invalid_client";
						IssueRefreshToken = false;

						if (Request.User is null)
						{
							HasCredentials = Form.TryGetValue("client_id", out ClientId) &&
								Form.TryGetValue("client_secret", out ClientSecret);
						}
						else
						{
							if (Form.ContainsKey("client_id") ||
								Form.ContainsKey("client_secret"))
							{
								await BadRequest(Response, "invalid_request",
									"Invalid request parameters.");
								return;
							}

							ClientId = Request.User.UserName;
							HasCredentials = true;
							IsAuthenticated = true;
						}
					}

					if (!HasCredentials)
					{
						await BadRequest(Response, "invalid_request",
							"Missing credentials.");
						return;
					}

					if (!IsAuthenticated)
					{
						IUser? LoggedInUser = await this.Login(ClientId, ClientSecret,
							InvalidGrantCode, Request, Response);

						if (LoggedInUser is null)
							return;

						Request.User = LoggedInUser;
					}

					if (!(Request.User is IUserWithClaims UserWithClaims))
					{
						await Response.SendResponse(ForbiddenException.AccessDenied(
							this.ResourceName, Request.RemoteEndPoint));
						return;
					}

					User = UserWithClaims;

					// A client using a token with a limited scope to request a new token, gets a
					// token with the same scope, unless it requests a more limited one.

					if (string.IsNullOrEmpty(Scope) && User is ScopedUser LimitedUser)
						Scope = LimitedUser.Scope;

					if (!HasScopePrivileges(Scope, User, out string? MissingPrivilege))
					{
						await BadRequest(Response, "invalid_scope",
							"User lacks privilege: " + MissingPrivilege);
						return;
					}

					Token = await this.CreateToken(User, Request.Encrypted, Scope);
					break;

				case "refresh_token":
					if (!Form.TryGetValue("refresh_token", out string RefreshToken))
					{
						await BadRequest(Response, "invalid_request",
							"Missing refresh_token.");
						return;
					}

					if (!refreshTokens.TryGetValue(RefreshToken, out TokenFamily))
					{
						if (usedRefreshTokens.TryGetValue(RefreshToken, out TokenFamily))
						{
							string Message = "Attempt to reuse refresh token. Has the token leaked? Deprecating all associated tokens.";

							LoginAuditor.Fail(Message, TokenFamily.User.UserName,
								Request.RemoteEndPoint, "OAUTH",
								LoginAuditor.ResourceTag(Request.Header.ResourcePart));

							Log.Alert(Message, TokenFamily.User.UserName,
								Request.RemoteEndPoint, "TokenLeakage",
								await LoginAuditor.Annotate(Request.RemoteEndPoint));

							foreach (string Token2 in TokenFamily.Tokens)
							{
								if (JwtToken.TryParse(Token2, out JwtToken ParsedToken))
									JwtFactory.Deprecate(ParsedToken);
							}

							usedRefreshTokens.Remove(RefreshToken);
						}

						await BadRequest(Response, "invalid_grant",
							"Invalid refresh_token.");
						return;
					}

					if (!TryGetClientId(Request, Form, out ClientId))
					{
						await BadRequest(Response, "invalid_request", "Missing client_id.");
						return;
					}

					if (!TokenFamily.CanUseRefreshToken(ClientId, Request))
					{
						await BadRequest(Response, "invalid_grant",
							"Refresh token cannot be used by this client.");
						return;
					}

					if (!await this.CheckClientAuthentication(ClientId, Form, Request, Response))
						return;

					if (string.IsNullOrEmpty(Scope))
						Scope = (TokenFamily.Scopes?.Length ?? 0) == 0 ? string.Empty : string.Join(' ', TokenFamily.Scopes);
					else
					{
						string[] NewScopes = Scope.Split(' ', StringSplitOptions.RemoveEmptyEntries);

						foreach (string Scope2 in NewScopes)
						{
							if (Array.IndexOf(TokenFamily.Scopes, Scope2) < 0)
							{
								await BadRequest(Response, "invalid_scope",
									"Not permitted to escalate scope.");
								return;
							}
						}
					}

					refreshTokens.Remove(RefreshToken);
					usedRefreshTokens.Add(RefreshToken, TokenFamily);

					User = TokenFamily.User;
					Token = await this.CreateToken(User, Request.Encrypted, Scope);
					break;

				case OAuthDeviceAuthorizationResource.GrantType:
					if (!this.Environment.HasDeviceAuthorizationResource)
					{
						await ServiceUnavailable(Response, "server_error",
							"Device authorization not configured.");
						return;
					}

					if (!Form.TryGetValue("device_code", out string DeviceCode))
					{
						await BadRequest(Response, "invalid_request", "Missing device_code.");
						return;
					}

					if (!TryGetClientId(Request, Form, out ClientId))
					{
						await BadRequest(Response, "invalid_request", "Missing client_id.");
						return;
					}

					if (!this.Environment.DeviceAuthorizationResource.TryGetDeviceReference(
						DeviceCode, out OAuthDeviceAuthorizationResource.DeviceRef? DeviceReference))
					{
						await BadRequest(Response, "expired_token", "Invalid device_code, or token has expired.");
						return;
					}

					if (ClientId != DeviceReference.Device.UserName)
					{
						await BadRequest(Response, "invalid_grant", "Device code was issued to another client.");
						return;
					}

					DateTime TP = DateTime.UtcNow;

					if (DeviceReference.LastPoll.HasValue &&
						TP.Subtract(DeviceReference.LastPoll.Value).TotalSeconds <
						OAuthDeviceAuthorizationResource.MinimumIntervalSeconds)
					{
						await BadRequest(Response, "slow_down", "Polling too fast. Slow down.");
						return;
					}

					DeviceReference.LastPoll = TP;

					if (!DeviceReference.Result.HasValue)
					{
						await BadRequest(Response, "authorization_pending", "Authorization has not yet been granted by owner.");
						return;
					}

					if (!DeviceReference.Result.Value)
					{
						await BadRequest(Response, "access_denied", "Access has been denied by owner.");
						return;
					}

					User = DeviceReference.Device;
					Scope = DeviceReference.Scope;

					if (!HasScopePrivileges(Scope, DeviceReference.Owner, out MissingPrivilege))
					{
						await BadRequest(Response, "access_denied",
							"Owner lacks privilege: " + MissingPrivilege);
						return;
					}

					Token = await this.CreateToken(User, Request.Encrypted, Scope);

					DeviceReference.Remove();
					break;

				default:
					await BadRequest(Response, "unsupported_grant_type",
						"Unsupported grant_type: " + GrantType);
					return;
			}

			if (string.IsNullOrEmpty(Token))
			{
				await BadRequest(Response,
					GrantType == "client_credentials" ? "unauthorized_client" : "invalid_grant",
					"Unable to create an access token. The account might not be enabled.");
				return;
			}

			Response.SetHeader("Cache-Control", "max-age=0, no-cache, no-store");
			Response.SetHeader("Pragma", "no-cache");

			await Response.Return(this.TokenResponse(Token, null, 3600,
				Scope, this.JwtFactory.Issuer, IssueRefreshToken, User, ClientId,
				Request, TokenFamily));
		}

		/// <summary>
		/// Checks that a client that has been registered with a secret, has authenticated itself,
		/// in accordance with RFC 6749, §3.2.1. If not, an error is returned to the client.
		/// </summary>
		/// <param name="ClientId">Client ID</param>
		/// <param name="Form">Form in request.</param>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <returns>If the request can be processed.</returns>
		private async Task<bool> CheckClientAuthentication(string ClientId,
			Dictionary<string, string> Form, HttpRequest Request, HttpResponse Response)
		{
			OAuthClientInformation? Client = await TryGetClient(ClientId);

			if (Client is null || Client.TokenEndpointAuthMethod == PublicClientAuthMethod)
				return true;

			if (!(Request.User is null))	// Credentials in header have already been checked.
			{
				if (Request.User.UserName == ClientId)
					return true;

				await BadRequest(Response, "invalid_request",
					"client_id does not correspond to the authenticated client.");
				return false;
			}

			if (!Form.TryGetValue("client_secret", out string ClientSecret))
			{
				await BadRequest(Response, "invalid_client", "Client must authenticate itself.");
				return false;
			}

			return !(await this.Login(ClientId, ClientSecret, "invalid_client",
				Request, Response) is null);
		}

		/// <summary>
		/// Checks credentials in a request. If they cannot be used, an error is returned to
		/// the client.
		/// </summary>
		/// <param name="UserName">User name.</param>
		/// <param name="Password">Password.</param>
		/// <param name="InvalidCode">Error code to return, if the credentials are not valid.</param>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <returns>User, if the credentials are valid, null otherwise.</returns>
		private async Task<IUser?> Login(string UserName, string Password, string InvalidCode,
			HttpRequest Request, HttpResponse Response)
		{
			if (!Request.Encrypted && (Request.Server.OpenHttpsPorts?.Length ?? 0) > 0)
			{
				await BadRequest(Response, "invalid_request",
					"Request must be performed over an encrypted connection.");
				return null;
			}

			if (Request.Encrypted && Request.CipherStrength < 128)
			{
				await BadRequest(Response, "invalid_request",
					"Cipher strength too weak.");
				return null;
			}

			this.InitAuthentication();

			LoginResult? LoginResult = await DoLogin(UserName, Password,
				this.Users!, Request, this.Realm ?? string.Empty);

			if (LoginResult is null)
			{
				await BadRequest(Response, InvalidCode,
					"User cannot authenticate via this interface.");
				return null;
			}

			switch (LoginResult.Type)
			{
				case LoginResultType.Success:
					return LoginResult.User;

				case LoginResultType.InvalidCredentials:
				default:
					await BadRequest(Response, InvalidCode,
						"Invalid client_id or client_secret.");
					return null;

				case LoginResultType.NoPassword:
					await BadRequest(Response, InvalidCode,
						"No or empty client_secret.");
					return null;

				case LoginResultType.TemporarilyBlocked:
					await BadRequest(Response, InvalidCode,
						"Temporarily blocked. Try again after: " +
						LoginAuditor.GetEarliestLoginText(LoginResult.Next!.Value));
					return null;

				case LoginResultType.PermanentlyBlocked:
					await BadRequest(Response, InvalidCode,
						"Permanently blocked.");
					return null;
			}
		}

		private static bool TryGetClientId(HttpRequest Request, Dictionary<string, string> Form,
			out string ClientId)
		{
			if (Form.TryGetValue("client_id", out ClientId))
				return true;

			string s;

			if (!(Request.Header.Authorization is null) &&
				(s = Request.Header.Authorization.Value).StartsWith("Basic "))
			{
				s = Encoding.UTF8.GetString(Convert.FromBase64String(s[6..]));
				int i = s.IndexOf(':');
				if (i > 0)
				{
					ClientId = s[..i];
					return true;
				}
			}

			ClientId = string.Empty;
			return false;
		}

		private async Task<string?> CreateToken(IUserWithClaims User, bool Encrypted,
			string Scope)
		{
			return await CreateToken(User, Encrypted, this.JwtFactory, Scope);
		}

		internal static async Task<string?> CreateToken(IUserWithClaims User, bool Encrypted,
			JwtFactory JwtFactory, string Scope)
		{
			if (string.IsNullOrEmpty(Scope))
				return await User.CreateToken(JwtFactory, Encrypted);
			else
			{
				return await User.CreateToken(JwtFactory, Encrypted,
					new KeyValuePair<string, object>(JwtClaims.Scope, Scope));
			}
		}

		internal static async Task<LoginResult?> DoLogin(string UserName, string Password,
			IUserSource Users, HttpRequest Request, string Realm)
		{
			if (string.IsNullOrEmpty(Password))
				return new LoginResult();

			if (!(Request.Server.LoginAuditor is null))
			{
				DateTime? Next = await Request.Server.LoginAuditor.GetEarliestLoginOpportunity(
					Request.RemoteEndPoint, "OAUTH");

				if (Next.HasValue)
					return new LoginResult(Next.Value);
			}

			IUser User = await Users.TryGetUser(UserName);
			if (User is null)
			{
				LoginAuditor.Fail("Login attempt using invalid user name.", UserName, Request.RemoteEndPoint, "OAUTH",
					new KeyValuePair<string, object>("UserName", UserName),
					LoginAuditor.ResourceTag(Request.Header.ResourcePart));
				return new LoginResult(User);
			}

			if (IsPassword(User, UserName, Password, Realm))
			{
				LoginAuditor.Success("Login successful.", UserName, Request.RemoteEndPoint, 
					"HTTP", Request.Header.ResourcePart);

				return new LoginResult(User);
			}
			else
			{
				LoginAuditor.Fail("Login attempt failed.", UserName, Request.RemoteEndPoint, 
					"HTTP", Request.Header.ResourcePart);

				return new LoginResult(null);
			}
		}

		/// <summary>
		/// Checks if a password is the password of a user.
		/// </summary>
		/// <param name="User">User</param>
		/// <param name="UserName">User name, as provided in the request.</param>
		/// <param name="Password">Password to check.</param>
		/// <param name="Realm">Realm</param>
		/// <returns>If the password is the password of the user.</returns>
		internal static bool IsPassword(IUser User, string UserName, string Password, string Realm)
		{
			string? PasswordHash = BasicAuthentication.ComputePasswordHash(UserName,
				Realm, Password, User.PasswordHashType, out byte? HashBytes);

			if (PasswordHash is null)
				return false;

			string ExpectedHash = User.PasswordHash;
			if (HashBytes.HasValue)
				ExpectedHash = DigestAuthentication.EnsureHex(ExpectedHash, HashBytes.Value);

			return PasswordHash == ExpectedHash;
		}

		internal Dictionary<string, object> TokenResponse(string Token,
			string? State, int ExpiresIn, string Scope, string? Issuer,
			bool IssueRefreshToken, IUserWithClaims User, HttpRequest Request)
		{
			return this.TokenResponse(Token, State, ExpiresIn, Scope, Issuer,
				IssueRefreshToken, User, User.UserName, Request, null);
		}

		private Dictionary<string, object> TokenResponse(string Token,
			string? State, int ExpiresIn, string Scope, string? Issuer,
			bool IssueRefreshToken, IUserWithClaims User, string ClientId,
			HttpRequest Request, TokenFamily? TokenFamily)
		{
			Dictionary<string, object> Result = new Dictionary<string, object>()
			{
				{ "access_token", Token },
				{ "token_type", "Bearer" },
				{ "expires_in", ExpiresIn }
			};

			if (!string.IsNullOrEmpty(State))
				Result["state"] = State;

			if (!string.IsNullOrEmpty(Issuer))
				Result["iss"] = Issuer;

			string[] Scopes;

			if (string.IsNullOrEmpty(Scope))
				Scopes = Array.Empty<string>();
			else
			{
				Result["scope"] = Scope;
				Scopes = Scope.Split(' ', StringSplitOptions.RemoveEmptyEntries);
			}

			if (IssueRefreshToken)
			{
				if (TokenFamily is null)
					TokenFamily = new TokenFamily(Token, Scopes, User, ClientId, Request);
				else if (!TokenFamily.CanUseRefreshToken(ClientId, Request))
					throw new ForbiddenException();
				else
					TokenFamily.Add(Token);

				string RefreshToken = this.GenerateRandomCode();
				refreshTokens[RefreshToken] = TokenFamily;

				Result["refresh_token"] = RefreshToken;
			}

			return Result;
		}

		private class TokenFamily
		{
			private readonly ChunkedList<string> tokens;

			public IEnumerable<string> Tokens => this.tokens;
			public IUserWithClaims User { get; }
			public string ClientId { get; }
			public HttpRequest FirstRequest { get; }
			public string[] Scopes { get; }
			public bool HasRemoteCertificate { get; }
			public string RemoteEndpoint { get; }
			public string RemoteCertificateSerialNumber { get; }

			public TokenFamily(string Token, string[] Scopes, IUserWithClaims User,
				string ClientId, HttpRequest FirstRequest)
			{
				this.User = User;
				this.ClientId = ClientId;
				this.tokens = new ChunkedList<string>() { Token };
				this.FirstRequest = FirstRequest;
				this.Scopes = Scopes;
				this.HasRemoteCertificate = !(this.FirstRequest.RemoteCertificate is null);
				this.RemoteEndpoint = this.FirstRequest.RemoteEndPoint.RemovePortNumber();
				this.RemoteCertificateSerialNumber =
					this.FirstRequest.RemoteCertificate?.GetSerialNumberString()
					?? string.Empty;
			}

			public void Add(string Token) => this.tokens.Add(Token);

			public bool CanUseRefreshToken(string ClientId, HttpRequest Request)
			{
				if (ClientId != this.ClientId)
					return false;

				if (this.HasRemoteCertificate)
				{
					if (Request.RemoteCertificate is null)
						return false;

					if (Request.RemoteCertificate.GetSerialNumberString() !=
						this.RemoteCertificateSerialNumber)
					{
						return false;
					}
				}
				else
				{
					if (this.RemoteEndpoint != Request.RemoteEndPoint.RemovePortNumber())
						return false;
				}

				return true;
			}
		}

		/// <summary>
		/// Tries to get the type of a token.
		/// </summary>
		/// <param name="Token">Token</param>
		/// <returns>The type of token, if it could be found, and the parsed JWT Token,
		/// if applicable.</returns>
		public async Task<KeyValuePair<OAuthTokenType?, JwtToken?>> TryGetTokenType(string Token)
		{
			if (refreshTokens.ContainsKey(Token))
				return new KeyValuePair<OAuthTokenType?, JwtToken?>(OAuthTokenType.RefreshToken, null);
			else if (usedRefreshTokens.ContainsKey(Token))
				return new KeyValuePair<OAuthTokenType?, JwtToken?>(OAuthTokenType.ExpiredRefreshToken, null);
			else if (codes.ContainsKey(Token))
				return new KeyValuePair<OAuthTokenType?, JwtToken?>(OAuthTokenType.AccessCode, null);
			else if (JwtToken.TryParse(Token, out JwtToken ParsedToken))
			{
				if (this.Environment.JwtFactory.IsValid(ParsedToken, out Reason Reason))
				{
					if (!string.IsNullOrEmpty(ParsedToken.Subject) &&
						!(this.Users is null) &&
						await this.Users.TryGetUser(ParsedToken.Subject) is null)
					{
						return new KeyValuePair<OAuthTokenType?, JwtToken?>(OAuthTokenType.ExpiredAccessToken, null);
					}
					else
						return new KeyValuePair<OAuthTokenType?, JwtToken?>(OAuthTokenType.AccessToken, ParsedToken);
				}
				else if (Reason == Reason.Expired || Reason == Reason.Deprecated)
				{
					return new KeyValuePair<OAuthTokenType?, JwtToken?>(OAuthTokenType.ExpiredAccessToken, null);
				}
				else
					return new KeyValuePair<OAuthTokenType?, JwtToken?>(null, null);
			}
			else
				return new KeyValuePair<OAuthTokenType?, JwtToken?>(null, null);
		}
	}
}
