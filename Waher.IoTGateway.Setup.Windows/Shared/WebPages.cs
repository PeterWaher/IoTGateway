using System;
using System.Linq;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.IoTGateway.Setup.Windows.Shared
{
	/// <summary>
	/// Checks if pages of instances on this computer can be opened.
	/// </summary>
	public static class WebPages
	{
		private const int timeout = 30;		// Seconds to wait for a response.

		/// <summary>
		/// Checks if a page can be opened in the browser.
		/// </summary>
		/// <param name="Page">URL of the page.</param>
		/// <param name="Cancel">Cancels the check.</param>
		/// <returns>Reason why the page cannot be opened, or null if it can be opened.</returns>
		public static Task<string?> Check(Uri Page, CancellationToken Cancel)
		{
			return Task.Run(async () =>
			{
				try
				{
					if (!IsPortOpen(Page.Port))
						return "Port number " + Page.Port.ToString() + " has not been opened.";

					// The service may log the user in, and redirect the browser. This only works if cookies are returned. The handler does this.

					using HttpClientHandler Handler = new() { UseProxy = false };
					using HttpClient Client = new(Handler) { Timeout = TimeSpan.FromSeconds(timeout) };

					Client.DefaultRequestHeaders.Accept.ParseAdd("text/html, */*;q=0.1");

					using HttpResponseMessage Response = await Client.GetAsync(Page, Cancel);

					return Response.IsSuccessStatusCode ? null : ((int)Response.StatusCode).ToString() + " " + Response.ReasonPhrase;
				}
				catch (Exception ex)
				{
					return ex.Message;
				}
			});
		}

		/// <summary>
		/// Checks if a port has been opened on this computer. It takes several seconds to find out that it has not, by trying to connect to it.
		/// </summary>
		private static bool IsPortOpen(int PortNumber)
		{
			try
			{
				return IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners().Any(EndPoint => EndPoint.Port == PortNumber);
			}
			catch (NetworkInformationException)
			{
				return true;		// Not known. The response of the service shows it.
			}
		}
	}
}
