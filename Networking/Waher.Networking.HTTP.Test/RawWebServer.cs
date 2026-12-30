using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Web server that sends what the test tells it to, for instance responses that break off, or that arrive in pieces.
	/// </summary>
	internal sealed class RawWebServer : IDisposable
	{
		private readonly TcpListener listener = new(IPAddress.Loopback, 0);
		private readonly Func<string, NetworkStream, Task> handler;

		/// <summary>
		/// Web server that sends what the test tells it to.
		/// </summary>
		/// <param name="Handler">Is called for each request, with its header, and the connection to the client. The connection is closed
		/// afterwards.</param>
		public RawWebServer(Func<string, NetworkStream, Task> Handler)
		{
			this.handler = Handler;
			this.listener.Start();
			Task.Run(this.Accept);
		}

		public int Port => ((IPEndPoint)this.listener.LocalEndpoint).Port;

		public void Dispose() => this.listener.Dispose();

		/// <summary>
		/// Sends text to the client.
		/// </summary>
		public static Task Send(NetworkStream Stream, string Text)
		{
			return Stream.WriteAsync(Encoding.ASCII.GetBytes(Text)).AsTask();
		}

		private async Task Accept()
		{
			try
			{
				while (true)
				{
					TcpClient Client = await this.listener.AcceptTcpClientAsync();
					_ = Task.Run(() => this.Process(Client));
				}
			}
			catch (Exception)
			{
				// Closed.
			}
		}

		private async Task Process(TcpClient Client)
		{
			using (Client)
			{
				try
				{
					NetworkStream Stream = Client.GetStream();
					StringBuilder Header = new();
					byte[] Buffer = new byte[1];

					while (!Header.ToString().EndsWith("\r\n\r\n"))
					{
						if (await Stream.ReadAsync(Buffer) == 0)
							return;

						Header.Append((char)Buffer[0]);
					}

					await this.handler(Header.ToString(), Stream);
				}
				catch (Exception)
				{
					// Disconnected.
				}
			}
		}
	}
}
