using System.Threading.Tasks;
using Waher.Networking.HTTP;

namespace Waher.IoTGateway.WebResources
{
	/// <summary>
	/// Logs the user out from the gateway.
	/// </summary>
	public class Logout : HttpSynchronousResource, IHttpGetMethod, IHttpPostMethod
	{
		/// <summary>
		/// Logs the user out from the gateway.
		/// </summary>
		public Logout()
			: base("/Logout")
		{
		}

		/// <summary>
		/// If the resource handles sub-paths.
		/// </summary>
		public override bool HandlesSubPaths
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// If the resource uses user sessions.
		/// </summary>
		public override bool UserSessions
		{
			get
			{
				return true;
			}
		}

		/// <summary>
		/// If the GET method is allowed.
		/// </summary>
		public bool AllowsGET => true;

		/// <summary>
		/// Executes the GET method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task GET(HttpRequest Request, HttpResponse Response)
		{
			if (IsEmbedded(Request))
				throw new ForbiddenException(Request, "Items embedded in a page cannot log out the user.");

			LogOut(Request);
			return Task.CompletedTask;
		}

		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		/// <summary>
		/// Executes the POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public Task POST(HttpRequest Request, HttpResponse Response)
		{
			LogOut(Request);
			return Task.CompletedTask;
		}

		private static void LogOut(HttpRequest Request)
		{
			if (Request.Session is null)
				throw new BadRequestException();

			Request.Session.Remove("User");
			Request.Session.Remove("LoginError");

			if (Gateway.TryGetDefaultPage(Request, out string DefaultPage))
				throw new SeeOtherException(DefaultPage);
		}

		/// <summary>
		/// Checks if a browser requests the resource because a page contains it, for instance as a picture, and not because the user
		/// navigates to it. Pages can show texts written by others, and these must not be able to log out the user.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <returns>If the resource is embedded in a page.</returns>
		private static bool IsEmbedded(HttpRequest Request)
		{
			HttpRequestHeader Header = Request.Header;

			if (Header.TryGetHeaderField("Sec-Fetch-Dest", out HttpField Destination))
			{
				switch (Destination.Value)
				{
					case "document":
					case "empty":		// Script calling the resource.
						return false;

					case "iframe":
					case "frame":
					case "object":
					case "embed":
						// The user can navigate inside a frame also, by clicking on a link in it. Browsers based on Chromium, and Firefox,
						// tell if this is the case. Other browsers (Safari) do not.

						string UserAgent = Header.UserAgent?.Value ?? string.Empty;

						return !Header.TryGetHeaderField("Sec-Fetch-User", out _) &&
							(UserAgent.Contains("Chrome/") || UserAgent.Contains("Firefox/"));

					default:
						return true;
				}
			}
			else
			{
				// Browsers only send Sec-Fetch-Dest if the address uses https, or refers to the local machine. In other cases, pictures
				// are recognized by the content types requested. When navigating, browsers request text/html.

				string Accept = Header.Accept?.Value ?? string.Empty;

				return Accept.Contains("image/") && !Accept.Contains("text/html");
			}
		}

	}
}
