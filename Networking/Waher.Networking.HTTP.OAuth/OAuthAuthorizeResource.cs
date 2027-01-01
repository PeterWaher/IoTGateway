using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Waher.Content;
using Waher.Content.Html;
using Waher.Content.Markdown;
using Waher.Events;
using Waher.Networking.HTTP.Authentication;
using Waher.Networking.HTTP.OAuth.Clients;
using Waher.Networking.HTTP.OAuth.Events;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Runtime.Collections;
using Waher.Script;
using Waher.Security.JWT;
using Waher.Security.LoginMonitor;
using Waher.Security.Users;

namespace Waher.Networking.HTTP.OAuth
{
	/// <summary>
	/// OAUTH authorize resource, as defined in RFC 6749.
	/// https://datatracker.ietf.org/doc/html/rfc6749
	/// </summary>
	public class OAuthAuthorizeResource : OAuthResource, IHttpGetMethod, IHttpPostMethod
	{
		/// <summary>
		/// Default authorize resource path: /oauth/authorize
		/// </summary>
		public const string DefaultResourcePath = "/oauth/authorize";

		private static readonly string[] webSchemes = new string[] { "https", "http" };
		private static readonly string[] contactSchemes = new string[] { "mailto", "tel", "https", "http" };

		/// <summary>
		/// OAUTH authorize resource, as defined in RFC 6749.
		/// </summary>
		/// <param name="Environment">OAuth2 environment.</param>
		public OAuthAuthorizeResource(OAuth2Environment Environment)
			: this(Environment, DefaultResourcePath)
		{
		}

		/// <summary>
		/// OAUTH authorize resource, as defined in RFC 6749.
		/// </summary>
		/// <param name="Environment">OAuth2 environment.</param>
		/// <param name="ResourceName">Resource name.</param>
		public OAuthAuthorizeResource(OAuth2Environment Environment, string ResourceName)
			: base(Environment, ResourceName)
		{
			Environment.Register(this);
		}

		/// <summary>
		/// If the GET method is allowed.
		/// </summary>
		public bool AllowsGET => true;

		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		/// <summary>
		/// Executes the GET method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public async Task GET(HttpRequest Request, HttpResponse Response)
		{
			if (HasDuplicateQueryParameters(Request))
			{
				await BadRequest(Response, "invalid_request",
						"Duplicate query parameters.");
				return;
			}

			if (!Request.Header.TryGetQueryParameter("response_type", out string ResponseType))
			{
				await BadRequest(Response, "invalid_request",
						"Missing response_type parameter.");
				return;
			}

			await this.PrepareForm(ResponseType, Request.Header.QueryParametersPerName,
				Request, Response);
		}

		private static bool HasDuplicateQueryParameters(HttpRequest Request)
		{
			KeyValuePair<string, string>[]? QueryParameters = Request.Header.QueryParameters;
			if (QueryParameters is null)
				return false;

			HashSet<string> Parameters = new HashSet<string>();

			foreach (KeyValuePair<string, string> P in QueryParameters)
			{
				if (Parameters.Contains(P.Key))
					return true;
				else
					Parameters.Add(P.Key);
			}

			return false;
		}

		private async Task PrepareForm(string ResponseType, IDictionary<string, string> Form,
			HttpRequest Request, HttpResponse Response)
		{
			if (!Form.TryGetValue("state", out string State))
				State = string.Empty;

			if (!Form.TryGetValue("scope", out string Scope))
				Scope = string.Empty;
			else if (!IsValidScope(Scope))
			{
				await BadRequest(Response, "invalid_scope", "Invalid scope parameter.");
				return;
			}

			switch (ResponseType)
			{
				case "code":        // Authorization Code
					if (!Form.TryGetValue("client_id", out string ClientId))
						ClientId = string.Empty;

					if (!Form.TryGetValue("redirect_uri", out string RedirectUri) ||
						string.IsNullOrEmpty(RedirectUri))
					{
						await BadRequest(Response, "invalid_request",
							"Missing or empty redirect_uri parameter.");
						return;
					}

					if (!TryParseRedirectUri(RedirectUri, out Uri? RedirectUri2))
					{
						await BadRequest(Response, "invalid_redirect_uri",
							"Invalid redirection URI.");
						return;
					}

					if (!RedirectUri.StartsWith("https://") && !IsLoopback(RedirectUri2))
					{
						await BadRequest(Response, "invalid_request",
							"Callback URIs must use HTTPS URI scheme (unless localhost) to ensure secure communication.");
						return;
					}

					OAuthClientInformation? Client = await TryGetClient(ClientId);
					string UserName = ClientId;

					if (Client is null)
						ClientId = string.Empty;
					else
					{
						UserName = string.Empty;

						if (!IsRegistered(RedirectUri, RedirectUri2, Client))
						{
							await BadRequest(Response, "invalid_redirect_uri",
								"Redirection URI not registered for the client.");
							return;
						}
					}

					if (!Form.TryGetValue("code_challenge", out string CodeChallenge))
						CodeChallenge = string.Empty;

					if (!Form.TryGetValue("code_challenge_method", out string CodeChallengeMethod) ||
						string.IsNullOrEmpty(CodeChallengeMethod))
					{
						CodeChallengeMethod = "plain";
					}

					if (CodeChallengeMethod != "plain" && CodeChallengeMethod != "S256")
					{
						await BadRequest(Response, "invalid_request",
							"Unsupported code_challenge_method: " + CodeChallengeMethod);
						return;
					}

					Response.SetHeader("Cache-Control", "max-age=0, no-cache, no-store");
					Response.SetHeader("Pragma", "no-cache");

					await Response.Return(await this.GenerateLoginForm(Response, ClientId,
						UserName, RedirectUri, State, Scope, CodeChallenge, CodeChallengeMethod,
						string.Empty, RedirectUri));
					return;

				case "token":       // Implicit
					ImplicitAuthenticationEventArgs e = new ImplicitAuthenticationEventArgs(Request);
					await this.ImplicitAuthenticationRequest.Raise(this, e);

					IUserWithClaims? User = e.User;

					if (User is null &&
						(e.PermitWwwAuthentication || e.PermitMtlsAuthentication) &&
						Request.User is IUserWithClaims UserWithClaims)
					{
						User = UserWithClaims;
					}

					if (!(User is null))
					{
						if (Form.TryGetValue("client_id", out ClientId) &&
							ClientId != User.UserName)
						{
							LoginAuditor.Fail("Credentials mismatch. User name in request: " +
								ClientId + ", user name in authenticated user: " + User.UserName,
								User.UserName, Request.RemoteEndPoint, "OAUTH",
								LoginAuditor.ResourceTag(Request.Header.ResourcePart));

							await Forbidden(Response, "invalid_request", "Invalid credentials.");
							return;
						}

						// A client using a token with a limited scope to request a new token, gets a
						// token with the same scope, unless it requests a more limited one.

						if (string.IsNullOrEmpty(Scope) && User is ScopedUser LimitedUser)
							Scope = LimitedUser.Scope;

						if (!HasScopePrivileges(Scope, User, out string? MissingPrivilege))
						{
							await Forbidden(Response, "access_denied",
								"User lacks privilege: " + MissingPrivilege);
							return;
						}

						Response.SetHeader("Cache-Control", "max-age=0, no-cache, no-store");
						Response.SetHeader("Pragma", "no-cache");

						string? Token = await OAuthTokenResource.CreateToken(User,
							Request.Encrypted, this.JwtFactory, Scope);

						if (string.IsNullOrEmpty(Token))
						{
							await Forbidden(Response, "access_denied",
								"Unable to create an access token. The account might not be enabled.");
							return;
						}

						await Response.Return(this.Environment.TokenResource.TokenResponse(Token, State,
							3600, Scope, this.JwtFactory.HasIssuer ? GetIssuer(Request) : null, false, User, Request));
						return;
					}

					if (!this.InitAuthentication())
					{
						await ServiceUnavailable(Response, "server_error",
							"Authentication not enabled.");
					}
					else
					{
						ChunkedList<string>? Challenges = null;

						foreach (HttpAuthenticationScheme AuthenticationScheme in this.AuthenticationSchemes!)
						{
							if (AuthenticationScheme is MutualTlsAuthentication)
							{
								if (!e.PermitMtlsAuthentication)
									continue;
							}
							else
							{
								if (!e.PermitWwwAuthentication)
									continue;
							}

							Challenges ??= new ChunkedList<string>();
							Challenges.AddRange(AuthenticationScheme.GetChallenges(Request));
						}

						if (Challenges is null)
							await Forbidden(Response, "access_denied", "Access denied");
						else
						{
							await Unauthorized(Response, "access_denied", "Access denied",
								Challenges.ToArray());
						}
					}
					return;

				default:
					if (string.IsNullOrEmpty(ResponseType))
					{
						await BadRequest(Response, "invalid_request",
							"Empty response_type.");
						return;
					}
					else
					{
						await BadRequest(Response, "unsupported_response_type",
							"Unsupported response_type parameter: " + ResponseType);
					}
					return;
			}
		}

		/// <summary>
		/// Checks if a redirection URI points to the local machine.
		/// </summary>
		/// <param name="RedirectUri">Redirection URI.</param>
		/// <returns>If the URI points to the local machine.</returns>
		private static bool IsLoopback(Uri RedirectUri)
		{
			return !string.IsNullOrEmpty(RedirectUri.Host) && RedirectUri.IsLoopback;
		}

		/// <summary>
		/// Checks if a redirection URI has been registered by a client. If the URI points to the
		/// local machine, the port number can differ from the registered one, as described in
		/// RFC 8252, §7.3.
		/// </summary>
		/// <param name="RedirectUri">Redirection URI, as provided in the request.</param>
		/// <param name="ParsedUri">Parsed redirection URI.</param>
		/// <param name="Client">Registered client.</param>
		/// <returns>If the URI has been registered by the client.</returns>
		private static bool IsRegistered(string RedirectUri, Uri ParsedUri,
			OAuthClientInformation Client)
		{
			if (Client.RedirectUris is null)
				return false;

			if (Array.IndexOf(Client.RedirectUris, RedirectUri) >= 0)
				return true;

			if (!IsLoopback(ParsedUri))
				return false;

			string WithoutPort = RemovePort(ParsedUri);

			foreach (string RegisteredUri in Client.RedirectUris)
			{
				if (TryParseRedirectUri(RegisteredUri, out Uri? ParsedRegisteredUri) &&
					RemovePort(ParsedRegisteredUri) == WithoutPort)
				{
					return true;
				}
			}

			return false;
		}

		private static string RemovePort(Uri Uri)
		{
			return Uri.GetComponents(UriComponents.AbsoluteUri & ~UriComponents.Port,
				UriFormat.UriEscaped);
		}

		/// <summary>
		/// Tries to get information about the registered client that uses a redirection URI.
		/// </summary>
		/// <param name="RedirectUri">Redirection URI.</param>
		/// <returns>Information about the client, if one, and only one, client has registered
		/// the URI, null otherwise.</returns>
		private static async Task<OAuthClientInformation?> TryGetClientFromRedirectUri(
			string RedirectUri)
		{
			string? ClientId = null;
			int i = RedirectUri.IndexOf('?');

			foreach (OAuthRedirectUri RegisteredUri in await Database.Find<OAuthRedirectUri>(
				0, 2, new FilterFieldEqualTo("Uri", i > 0 ? RedirectUri[..i] : RedirectUri)))
			{
				if (!(ClientId is null))
					return null;

				ClientId = RegisteredUri.ClientId;
			}

			return ClientId is null ? null : await TryGetClient(ClientId);
		}

		/// <summary>
		/// Event raised when an implicit authentication request is received.
		/// </summary>
		public event EventHandlerAsync<ImplicitAuthenticationEventArgs>? ImplicitAuthenticationRequest = null;

		/// <summary>
		/// Generates the login form.
		/// </summary>
		/// <param name="Response">HTTP Response</param>
		/// <param name="ClientId">Client ID, if the client is registered. If not registered,
		/// the string is empty.</param>
		/// <param name="UserName">User name.</param>
		/// <param name="From">Redirection URI.</param>
		/// <param name="State">State, as provided by the client.</param>
		/// <param name="Scope">Requested scope.</param>
		/// <param name="CodeChallenge">Code challenge.</param>
		/// <param name="CodeChallengeMethod">Code challenge method.</param>
		/// <param name="ErrorMessage">Any error message to present.</param>
		/// <param name="RedirectUri">Redirection URI.</param>
		/// <returns>HTML document containing the form.</returns>
		private async Task<HtmlDocument> GenerateLoginForm(HttpResponse Response, string ClientId,
			string UserName, string From, string State, string Scope, string CodeChallenge,
			string CodeChallengeMethod, string ErrorMessage, string RedirectUri)
		{
			StringBuilder Markdown = new StringBuilder();

			Markdown.AppendLine("Title: Login");
			Markdown.AppendLine("Description: OAUTH login page.");

			if (this.Environment.HasLoginMasterFileName)
			{
				Markdown.Append("Master: ");
				Markdown.AppendLine(this.Environment.LoginMasterFileName);
			}

			Markdown.Append("Date: ");
			Markdown.AppendLine(CommonTypes.EncodeRfc822(DateTime.UtcNow));
			Markdown.AppendLine();
			Markdown.AppendLine(new string('=', 40));
			Markdown.AppendLine();

			Markdown.AppendLine("Login");
			Markdown.AppendLine("========");
			Markdown.AppendLine();

			string? Host = null;
			string? Origin = null;

			// Note: The host is taken from the parsed URI. The user information part of the URI can
			// contain any text, for instance the name of another host.

			if (TryParseRedirectUri(RedirectUri, out Uri? ParsedUri) &&
				!string.IsNullOrEmpty(ParsedUri.Host))
			{
				Host = ParsedUri.Authority;
				Origin = ParsedUri.Scheme + "://" + (ParsedUri.HostNameType == UriHostNameType.IPv6 ?
					ParsedUri.Host : ParsedUri.IdnHost);

				if (!ParsedUri.IsDefaultPort)
					Origin += ":" + ParsedUri.Port.ToString();
			}

			OAuthClientInformation? ClientInfo = await TryGetClient(ClientId) ??
				await TryGetClientFromRedirectUri(RedirectUri);

			if (!(ClientInfo is null))
			{
				if (PageEncoder.TryEncodeLink(ClientInfo.LogoUri, out string? LogoLink, webSchemes))
				{
					Markdown.Append("![](");
					Markdown.Append(LogoLink);
					Markdown.AppendLine(")");
				}

				Markdown.AppendLine();
				Markdown.Append("You have been requested to log in by ");

				if (!string.IsNullOrWhiteSpace(ClientInfo.ClientName))
				{
					string ClientName = PageEncoder.EncodeText(ClientInfo.ClientName.Trim());

					if (PageEncoder.TryEncodeLink(ClientInfo.ClientUri, out string? ClientLink, webSchemes))
					{
						Markdown.Append("[*");
						Markdown.Append(ClientName);
						Markdown.Append("*](");
						Markdown.Append(ClientLink);
						Markdown.Append(')');
					}
					else
					{
						Markdown.Append('*');
						Markdown.Append(ClientName);
						Markdown.Append('*');
					}
				}
				else
					Markdown.Append("a remote service");

				// Note: Clients choose their own names. The host shows where the login is sent.

				if (!string.IsNullOrEmpty(Host))
				{
					Markdown.Append(" at <code>");
					Markdown.Append(PageEncoder.EncodeText(Host));
					Markdown.Append("</code>");
				}

				Markdown.Append(". ");
			}
			else if (!string.IsNullOrEmpty(Host))
			{
				Markdown.Append("You have been requested to log in by an **unregistered** ");
				Markdown.Append("remote service at <code>");
				Markdown.Append(PageEncoder.EncodeText(Host));
				Markdown.Append("</code>. ");
			}
			else
			{
				Markdown.Append("You have been requested to log in to an **unregistered** ");
				Markdown.Append("remote service. ");
			}

			Markdown.Append("If you trust this service, please log in below. ");
			Markdown.AppendLine("Otherwise, close the window and ignore the request.");
			Markdown.AppendLine();

			string ParametersToken = this.JwtFactory.Create(
				new KeyValuePair<string, object>("client_id", ClientId),
				new KeyValuePair<string, object>("redirect_uri", From),
				new KeyValuePair<string, object>("state", State),
				new KeyValuePair<string, object>("scope", Scope),
				new KeyValuePair<string, object>("code_challenge", CodeChallenge),
				new KeyValuePair<string, object>("code_challenge_method", CodeChallengeMethod));

			Markdown.Append("<form id='LoginForm' action='");
			Markdown.Append(this.ResourceName);
			Markdown.Append("' method='post'>");
			Markdown.Append("<input type='hidden' name='p' value='");
			Markdown.Append(PageEncoder.EncodeAttribute(ParametersToken));
			Markdown.AppendLine("'/>");
			Markdown.AppendLine();

			Markdown.AppendLine("<p>");
			Markdown.AppendLine("<label for='client_id'>User Name:</label>  ");
			Markdown.Append("<input id='client_id' name='client_id' type='text' autofocus autocomplete='username");

			if (!string.IsNullOrEmpty(UserName))
			{
				Markdown.Append("' value='");
				Markdown.Append(PageEncoder.EncodeAttribute(UserName));
			}

			Markdown.AppendLine("'/>");
			Markdown.AppendLine("</p>");
			Markdown.AppendLine();

			Markdown.AppendLine("<p>");
			Markdown.AppendLine("<label for='client_secret'>Password:</label>  ");
			Markdown.Append("<input id='client_secret' name='client_secret' type='password' ");
			Markdown.AppendLine("autocomplete='current-password'/>");
			Markdown.AppendLine("</p>");
			Markdown.AppendLine();

			if (!string.IsNullOrEmpty(ErrorMessage))
			{
				Markdown.AppendLine("<p>");
				Markdown.Append("<strong id='errorMessage'>");
				Markdown.Append(PageEncoder.EncodeText(ErrorMessage));
				Markdown.AppendLine("</strong>");
				Markdown.AppendLine("</p>");
				Markdown.AppendLine();
			}

			Markdown.AppendLine("<button type='submit'>Login</button>");
			Markdown.AppendLine("</form>");
			Markdown.AppendLine();

			if (PageEncoder.TryEncodeLink(ClientInfo?.TosUri, out string? TosLink, webSchemes))
			{
				Markdown.Append("[Terms of Service](");
				Markdown.Append(TosLink);
				Markdown.AppendLine(")");
			}

			if (PageEncoder.TryEncodeLink(ClientInfo?.PolicyUri, out string? PolicyLink, webSchemes))
			{
				Markdown.Append("[Privacy Policy](");
				Markdown.Append(PolicyLink);
				Markdown.AppendLine(")");
			}

			if ((ClientInfo?.Contacts?.Length ?? 0) > 0)
			{
				foreach (string Contact in ClientInfo?.Contacts ?? Array.Empty<string>())
				{
					if (!string.IsNullOrEmpty(Contact))
					{
						string ContactUri = Contact;

						if (Contact.IndexOf(':') < 0)
						{
							if (Contact.Contains('@'))
								ContactUri = "mailto:" + Contact;
							else
								ContactUri = "tel:" + Contact;
						}

						if (PageEncoder.TryEncodeLink(ContactUri, out string? ContactLink, contactSchemes))
						{
							Markdown.Append("[Contact](");
							Markdown.Append(ContactLink);
							Markdown.AppendLine(")");
						}
					}
				}
			}

			string Markdown2 = await this.Environment.RaiseCustomizeLoginForm(Markdown.ToString());

			MarkdownDocument Doc = await MarkdownDocument.CreateAsync(Markdown2,
				new MarkdownSettings()
				{
					Variables = new Variables()
				});

			string Html = await Doc.GenerateHTML();

			Response.SetHeader("X-Frame-Options", "DENY");
			Response.SetHeader("Content-Security-Policy", "frame-ancestors 'none'; " +
				"default-src 'self'; script-src 'self'; object-src 'none'; " +
				"base-uri 'none'; form-action 'self'" +
				(string.IsNullOrEmpty(Origin) ? string.Empty : " " + Origin));

			return new HtmlDocument(Html);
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
				await BadRequest(Response, "invalid_request", "Missing payload.");
				return;
			}

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is Dictionary<string, string> Form))
			{
				await BadRequest(Response, "invalid_request",
					"Expected URL-encoded WWW form.");
				return;
			}

			if (Form.TryGetValue("response_type", out string ResponseType))
			{
				await this.PrepareForm(ResponseType, Form, Request, Response);
				return;
			}

			if (!Form.TryGetValue("client_id", out string UserName) ||
				!Form.TryGetValue("client_secret", out string Password) ||
				!Form.TryGetValue("p", out string ParametersToken) ||
				string.IsNullOrEmpty(ParametersToken) ||
				!JwtToken.TryParse(ParametersToken, out JwtToken? Parameters) ||
				!this.JwtFactory.IsValid(Parameters) ||
				!Parameters.TryGetClaim("redirect_uri", out object Obj) || !(Obj is string RedirectUri) ||
				!Parameters.TryGetClaim("state", out Obj) || !(Obj is string State) ||
				!Parameters.TryGetClaim("scope", out Obj) || !(Obj is string Scope) ||
				!Parameters.TryGetClaim("code_challenge", out Obj) || !(Obj is string CodeChallenge))
			{
				await BadRequest(Response, "invalid_request", "Invalid form.");
				return;
			}

			if (!Parameters.TryGetClaim("client_id", out Obj) || !(Obj is string ClientId))
				ClientId = string.Empty;

			if (!Parameters.TryGetClaim("code_challenge_method", out Obj) ||
				!(Obj is string CodeChallengeMethod) ||
				string.IsNullOrWhiteSpace(CodeChallengeMethod))
			{
				CodeChallengeMethod = "plain";
			}

			if (CodeChallengeMethod != "plain" && CodeChallengeMethod != "S256")
			{
				await BadRequest(Response, "invalid_request",
					"Unsupported code_challenge_method: " + CodeChallengeMethod);
				return;
			}

			if (string.IsNullOrEmpty(RedirectUri))
			{
				await BadRequest(Response, "invalid_request",
					"Missing or empty redirect_uri parameter.");
				return;
			}

			this.InitAuthentication();

			LoginResult? LoginResult = await OAuthTokenResource.DoLogin(UserName, Password,
				this.Users!, Request, this.Realm ?? string.Empty);

			if (LoginResult is null)
			{
				await Forbidden(Response, "access_denied",
					"User cannot authenticate via this interface.");
				return;
			}

			switch (LoginResult.Type)
			{
				case LoginResultType.Success:
					Request.User = LoginResult.User;

					if (!(LoginResult.User is IUserWithClaims UserWithClaims))
					{
						await Response.Return(await this.GenerateLoginForm(Response, ClientId,
							UserName, RedirectUri, State, Scope, CodeChallenge,
							CodeChallengeMethod, "User cannot be used with OAUTH login.",
							RedirectUri));
						return;
					}

					if (!string.IsNullOrEmpty(Scope) &&
						!HasScopePrivileges(Scope, LoginResult.User, out string? _))
					{
						await Response.Return(await this.GenerateLoginForm(Response, ClientId,
							UserName, RedirectUri, State, Scope, CodeChallenge,
							CodeChallengeMethod, "User does not have sufficient privileges to complete the request.",
							RedirectUri));
						return;
					}

					// Note: Clients that are not registered use the user name as Client ID.

					string? Code = await this.Environment.TokenResource.GenerateTokenCode(UserWithClaims,
						Request.Encrypted, string.IsNullOrEmpty(ClientId) ? UserWithClaims.UserName : ClientId,
						CodeChallenge, CodeChallengeMethod, RedirectUri, Scope);

					if (Code is null)
					{
						await Response.Return(await this.GenerateLoginForm(Response, ClientId,
							UserName, RedirectUri, State, Scope, CodeChallenge,
							CodeChallengeMethod, "Unable to log in. The account might not be enabled.",
							RedirectUri));
						return;
					}

					if (RedirectUri.Contains('?'))
						RedirectUri += "&code=" + HttpUtility.UrlEncode(Code);
					else
						RedirectUri += "?code=" + HttpUtility.UrlEncode(Code);

					if (!string.IsNullOrEmpty(State))
						RedirectUri += "&state=" + HttpUtility.UrlEncode(State);

					if (this.JwtFactory.HasIssuer)
						RedirectUri += "&iss=" + HttpUtility.UrlEncode(GetIssuer(Request));

					await Response.SendResponse(new SeeOtherException(RedirectUri));
					break;

				case LoginResultType.InvalidCredentials:
				default:
					await Response.Return(await this.GenerateLoginForm(Response, ClientId, UserName,
						RedirectUri, State, Scope, CodeChallenge, CodeChallengeMethod,
						"Invalid user name or password.", RedirectUri));
					return;

				case LoginResultType.NoPassword:
					await Forbidden(Response, "access_denied", "Password empty.");
					return;

				case LoginResultType.TemporarilyBlocked:
					await Response.Return(await this.GenerateLoginForm(Response, ClientId, UserName,
						RedirectUri, State, Scope, CodeChallenge, CodeChallengeMethod,
						"You are temporarily blocked. Try again after: " +
						LoginAuditor.GetEarliestLoginText(LoginResult.Next!.Value), RedirectUri));
					return;

				case LoginResultType.PermanentlyBlocked:
					await Response.Return(await this.GenerateLoginForm(Response, ClientId, UserName,
						RedirectUri, State, Scope, CodeChallenge, CodeChallengeMethod,
						"You are permanently blocked.", RedirectUri));
					return;
			}
		}

	}
}
