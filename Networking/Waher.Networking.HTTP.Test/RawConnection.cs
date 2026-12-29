using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// Sends text and reads HTTP/1.1 responses over a TCP connection, with or without TLS.
	/// </summary>
	internal sealed class RawConnection : IDisposable
	{
		private readonly TcpClient client;
		private readonly Stream stream;
		private readonly CancellationTokenSource timeout = new(10000);
		private readonly List<byte> received = [];

		private RawConnection(TcpClient Client, Stream Stream)
		{
			this.client = Client;
			this.stream = Stream;
		}

		/// <summary>
		/// Header of the last response read.
		/// </summary>
		public string LastHeader { get; private set; }

		public static async Task<RawConnection> Connect(int Port, bool Tls = false)
		{
			TcpClient Client = new() { NoDelay = true };
			await Client.ConnectAsync(IPAddress.Loopback, Port);

			if (!Tls)
				return new RawConnection(Client, Client.GetStream());

			SslStream Stream = new(Client.GetStream(), false, (_, _, _, _) => true);
			await Stream.AuthenticateAsClientAsync("localhost");
			return new RawConnection(Client, Stream);
		}

		public async Task Send(string Text)
		{
			await this.stream.WriteAsync(Encoding.ASCII.GetBytes(Text), this.timeout.Token);
		}

		/// <summary>
		/// Reads the next response.
		/// </summary>
		/// <returns>Status code and content.</returns>
		public async Task<KeyValuePair<int, string>> ReadResponse()
		{
			int i;

			while ((i = this.IndexOfEmptyLine()) < 0)
				await this.Receive();

			this.LastHeader = Encoding.ASCII.GetString(this.received.GetRange(0, i).ToArray());

			string[] Rows = this.LastHeader.Split("\r\n");
			int StatusCode = int.Parse(Rows[0].Split(' ')[1]);
			int ContentLength = 0;

			foreach (string Row in Rows)
			{
				if (Row.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
					ContentLength = int.Parse(Row[15..].Trim());
			}

			if (StatusCode < 200)
				ContentLength = 0;  // 1xx responses have no content.

			i += 4;

			while (this.received.Count < i + ContentLength)
				await this.Receive();

			string Content = Encoding.UTF8.GetString(this.received.GetRange(i, ContentLength).ToArray());
			this.received.RemoveRange(0, i + ContentLength);

			return new KeyValuePair<int, string>(StatusCode, Content);
		}

		/// <summary>
		/// Reads the header of a response without content, for instance a response to a HEAD request.
		/// </summary>
		/// <param name="StatusCode">Expected status code.</param>
		public async Task AssertHeaderReceived(int StatusCode)
		{
			int i;

			while ((i = this.IndexOfEmptyLine()) < 0)
				await this.Receive();

			this.LastHeader = Encoding.ASCII.GetString(this.received.GetRange(0, i).ToArray());
			this.received.RemoveRange(0, i + 4);

			Assert.StartsWith("HTTP/1.1 " + StatusCode.ToString() + " ", this.LastHeader);
		}

		/// <summary>
		/// Reads a response that ends when the server closes the connection.
		/// </summary>
		/// <returns>Everything received after the header.</returns>
		public async Task<byte[]> ReadUntilClosed()
		{
			int i;

			while ((i = this.IndexOfEmptyLine()) < 0)
				await this.Receive();

			this.LastHeader = Encoding.ASCII.GetString(this.received.GetRange(0, i).ToArray());

			try
			{
				while (true)
					await this.Receive();
			}
			catch (IOException)
			{
				// Closed by the server.
			}

			return this.received.GetRange(i + 4, this.received.Count - i - 4).ToArray();
		}

		/// <summary>
		/// Reads responses until a final one, which must be 200 OK.
		/// </summary>
		/// <returns>Content of final response.</returns>
		public async Task<string> ReadFinalContent()
		{
			KeyValuePair<int, string> Response;

			do
			{
				Response = await this.ReadResponse();
			}
			while (Response.Key < 200);

			Assert.AreEqual(200, Response.Key);

			return Response.Value;
		}

		/// <summary>
		/// Asserts that the server closes the connection, without sending anything more.
		/// </summary>
		public async Task AssertClosed()
		{
			try
			{
				while (this.received.Count == 0)
					await this.Receive();
			}
			catch (IOException)
			{
				return;     // Closed, or reset, by the server.
			}
			catch (TimeoutException)
			{
				Assert.Fail("The server did not close the connection.");
			}

			Assert.Fail("Received, instead of the connection being closed: " + Encoding.ASCII.GetString(this.received.ToArray()));
		}

		/// <summary>
		/// Asserts that nothing is received within a given time.
		/// </summary>
		/// <param name="Milliseconds">Time to wait, in milliseconds.</param>
		public async Task AssertNothingReceived(int Milliseconds)
		{
			await Task.Delay(Milliseconds);

			if (this.client.Available > 0)
			{
				await this.Receive();
				Assert.Fail("Received: " + Encoding.ASCII.GetString(this.received.ToArray()));
			}
		}

		private async Task Receive()
		{
			byte[] Buffer = new byte[1024];
			int NrRead;

			try
			{
				NrRead = await this.stream.ReadAsync(Buffer, this.timeout.Token);
			}
			catch (OperationCanceledException)
			{
				throw new TimeoutException("No response from the server.");
			}

			if (NrRead <= 0)
				throw new IOException("Connection closed by the server.");

			this.received.AddRange(new ArraySegment<byte>(Buffer, 0, NrRead));
		}

		private int IndexOfEmptyLine()
		{
			int c = this.received.Count - 3;

			for (int i = 0; i < c; i++)
			{
				if (this.received[i] == '\r' && this.received[i + 1] == '\n' &&
					this.received[i + 2] == '\r' && this.received[i + 3] == '\n')
				{
					return i;
				}
			}

			return -1;
		}

		public void Dispose()
		{
			this.client.Dispose();
			this.timeout.Dispose();
		}
	}
}
