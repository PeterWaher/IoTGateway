using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Waher.Events.Syslog.Test
{
	/// <summary>
	/// Minimal syslog receiver (RFC 6587, TCP, LF or CRLF-separated events), so the tests
	/// do not depend on an external syslog server, and can check what was received.
	/// </summary>
	internal sealed class SyslogTestServer : IDisposable
	{
		private readonly TcpListener listener;
		private readonly CancellationTokenSource cancel = new();
		private readonly List<string> received = [];
		private readonly SemaphoreSlim newEvent = new(0);

		private SyslogTestServer(TcpListener Listener)
		{
			this.listener = Listener;
			_ = this.AcceptLoop();
		}

		/// <summary>
		/// Starts a receiver on the given port, on all IPv4 and IPv6 loopback addresses.
		/// Returns null if the port is already in use (for instance by a real syslog server).
		/// </summary>
		public static SyslogTestServer? TryStart(int Port)
		{
			TcpListener Listener = new(IPAddress.IPv6Any, Port);
			Listener.Server.DualMode = true;

			try
			{
				Listener.Start();
			}
			catch (SocketException)
			{
				return null;
			}

			return new SyslogTestServer(Listener);
		}

		private async Task AcceptLoop()
		{
			try
			{
				while (!this.cancel.IsCancellationRequested)
				{
					TcpClient Client = await this.listener.AcceptTcpClientAsync(this.cancel.Token);
					_ = this.ReadLoop(Client);
				}
			}
			catch (Exception)
			{
				// Stopped.
			}
		}

		private async Task ReadLoop(TcpClient Client)
		{
			using (Client)
			{
				try
				{
					using StreamReader Reader = new(Client.GetStream(), Encoding.UTF8);
					string? Line;

					while ((Line = await Reader.ReadLineAsync(this.cancel.Token)) is not null)
					{
						if (string.IsNullOrEmpty(Line))
							continue;

						lock (this.received)
						{
							this.received.Add(Line.Replace("﻿", string.Empty));  // Values are BOM-prefixed UTF-8.
						}

						this.newEvent.Release();
					}
				}
				catch (Exception)
				{
					// Connection closed or server stopped.
				}
			}
		}

		/// <summary>
		/// Waits for an event containing all the given strings.
		/// </summary>
		public async Task<string?> WaitFor(TimeSpan Timeout, params string[] Contains)
		{
			DateTime Until = DateTime.UtcNow + Timeout;

			while (true)
			{
				lock (this.received)
				{
					foreach (string Line in this.received)
					{
						if (Contains.All(Line.Contains))
							return Line;
					}
				}

				TimeSpan Left = Until - DateTime.UtcNow;
				if (Left <= TimeSpan.Zero)
					return null;

				await this.newEvent.WaitAsync(Left);
			}
		}

		public void Dispose()
		{
			this.cancel.Cancel();
			this.listener.Stop();
			this.cancel.Dispose();
		}
	}
}
