using System.Threading.Tasks;
using Waher.Content.Text;
using Waher.Networking.HTTP;

namespace Waher.IoTGateway.WebResources
{
	/// <summary>
	/// Aborts a backup or export in process.
	/// </summary>
	public class AbortExport : HttpSynchronousResource, IHttpPostMethod
	{
		/// <summary>
		/// Aborts a backup or export in process.
		/// </summary>
		public AbortExport()
			: base("/AbortExport")
		{
		}

		/// <summary>
		/// If the resource handles sub-paths.
		/// </summary>
		public override bool HandlesSubPaths => false;

		/// <summary>
		/// If the resource uses user sessions.
		/// </summary>
		public override bool UserSessions => true;

		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		/// <summary>
		/// Executes the POST method on the resource. Returns 1 if a backup or export was aborted, or 0 if there was none to abort.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public async Task POST(HttpRequest Request, HttpResponse Response)
		{
			Gateway.AssertUserAuthenticated(Request, "Admin.Data.Backup");

			Task<bool> Abort = StartExport.AbortBackup();

			while (await Task.WhenAny(Abort, Task.Delay(30000)) != Abort)
				Request.Ping();		// A collection is being repaired, which must be completed first.

			bool Aborted = await Abort;

			Response.StatusCode = 200;
			Response.StatusMessage = "OK";
			Response.ContentType = PlainTextCodec.DefaultContentType;
			await Response.Write(Aborted ? "1" : "0");
		}

	}
}
