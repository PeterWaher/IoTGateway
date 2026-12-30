using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.HTTP.HTTP2;

namespace Waher.Networking.HTTP.Test
{
	/// <summary>
	/// HTTP/2 client that sends the frames the test tells it to. HttpClient always behaves in the same way, and hides what happens on the
	/// connection.
	/// </summary>
	internal sealed class RawHttp2Connection : IDisposable
	{
		public const byte EndStream = 1;
		public const byte EndHeaders = 4;
		public const byte Padded = 8;

		private readonly TcpClient client = new() { NoDelay = true };
		private readonly CancellationTokenSource timeout = new(15000);
		private readonly Dictionary<int, RawHttp2Stream> streams = [];
		private readonly HeaderWriter headerWriter = new(16384, 4096);
		private readonly HeaderReader headerReader = new([], 4096);
		private int nrReceived = 0;

		private RawHttp2Connection()
		{
		}

		/// <summary>
		/// What has been received on a stream.
		/// </summary>
		public RawHttp2Stream this[int StreamId]
		{
			get
			{
				if (!this.streams.TryGetValue(StreamId, out RawHttp2Stream Stream))
					this.streams[StreamId] = Stream = new RawHttp2Stream();

				return Stream;
			}
		}

		/// <summary>
		/// Number of bytes the server has permitted the client to send on the connection, apart from the first 65535.
		/// </summary>
		public long NrBytesPermitted { get; private set; }

		/// <summary>
		/// The client permits the server to send more data on a stream or on the connection, when it has received this number of bytes. By
		/// default, it does so only when the test calls <see cref="Permit"/>.
		/// </summary>
		public int PermitAfter { get; set; } = int.MaxValue;

		/// <summary>
		/// Connects to the server.
		/// </summary>
		/// <param name="Settings">Settings of the client: identifiers, each one followed by its value.</param>
		public static async Task<RawHttp2Connection> Connect(params int[] Settings)
		{
			RawHttp2Connection Result = new();
			byte[] Payload = new byte[Settings.Length * 3];

			for (int i = 0; i < Settings.Length; i += 2)
			{
				BinaryPrimitives.WriteInt16BigEndian(Payload.AsSpan(i * 3), (short)Settings[i]);
				BinaryPrimitives.WriteInt32BigEndian(Payload.AsSpan(i * 3 + 2), Settings[i + 1]);
			}

			await Result.client.ConnectAsync(IPAddress.Loopback, 8081);
			await Result.Send(Encoding.ASCII.GetBytes("PRI * HTTP/2.0\r\n\r\nSM\r\n\r\n"));
			await Result.SendFrame(FrameType.Settings, 0, 0, Payload);

			return Result;
		}

		private async Task Send(byte[] Data)
		{
			await this.client.GetStream().WriteAsync(Data, this.timeout.Token);
		}

		/// <summary>
		/// Sends a frame.
		/// </summary>
		public Task SendFrame(FrameType Type, byte Flags, int StreamId, params byte[] Payload)
		{
			byte[] Frame = new byte[9 + Payload.Length];

			BinaryPrimitives.WriteInt32BigEndian(Frame, (Payload.Length << 8) | (int)Type);
			Frame[4] = Flags;
			BinaryPrimitives.WriteInt32BigEndian(Frame.AsSpan(5), StreamId);
			Payload.CopyTo(Frame, 9);

			return this.Send(Frame);
		}

		/// <summary>
		/// Sends a GET request.
		/// </summary>
		/// <param name="StreamId">ID of stream.</param>
		/// <param name="Path">Local part of URL.</param>
		/// <param name="Headers">Other headers: names, each one followed by its value.</param>
		public Task SendGet(int StreamId, string Path, params string[] Headers)
		{
			return this.SendHeaders(StreamId, EndStream, "GET", Path, Headers);
		}

		/// <summary>
		/// Starts a POST request. The content is sent afterwards, in DATA frames.
		/// </summary>
		/// <param name="StreamId">ID of stream.</param>
		/// <param name="Path">Local part of URL.</param>
		public Task SendPost(int StreamId, string Path)
		{
			return this.SendHeaders(StreamId, 0, "POST", Path, "content-type", "application/octet-stream");
		}

		private Task SendHeaders(int StreamId, byte Flags, string Method, string Path, params string[] Headers)
		{
			this.headerWriter.Reset();
			this.Write(":method", Method);
			this.Write(":scheme", "http");
			this.Write(":authority", "localhost:8081");
			this.Write(":path", Path);

			for (int i = 0; i < Headers.Length; i += 2)
				this.Write(Headers[i], Headers[i + 1]);

			return this.SendFrame(FrameType.Headers, (byte)(Flags | EndHeaders), StreamId, this.headerWriter.ToArray());
		}

		private void Write(string Name, string Value)
		{
			// The value is added to the header table of the connection. Later requests with the same value only refer to it.

			Assert.IsTrue(this.headerWriter.WriteHeader(Name, Value, IndexMode.Indexed, false));
		}

		/// <summary>
		/// Permits the server to send more data.
		/// </summary>
		/// <param name="StreamId">ID of stream, or 0 for the connection.</param>
		/// <param name="NrBytes">Number of bytes.</param>
		public Task Permit(int StreamId, int NrBytes)
		{
			byte[] Payload = new byte[4];
			BinaryPrimitives.WriteInt32BigEndian(Payload, NrBytes);

			return this.SendFrame(FrameType.WindowUpdate, 0, StreamId, Payload);
		}

		/// <summary>
		/// Receives frames until a condition is met.
		/// </summary>
		public async Task WaitFor(Func<bool> Condition, [CallerArgumentExpression(nameof(Condition))] string Text = null)
		{
			try
			{
				while (!Condition())
					await this.ReceiveFrame();
			}
			catch (OperationCanceledException)
			{
				Assert.Fail("The server did not send what the test waits for: " + Text);
			}
			catch (IOException ex)
			{
				Assert.Fail("Disconnected (" + ex.Message + "), while waiting for: " + Text);
			}
		}

		private async Task ReceiveFrame()
		{
			byte[] Header = new byte[9];
			await this.client.GetStream().ReadExactlyAsync(Header, this.timeout.Token);

			byte[] Payload = new byte[(Header[0] << 16) | (Header[1] << 8) | Header[2]];
			await this.client.GetStream().ReadExactlyAsync(Payload, this.timeout.Token);

			FrameType Type = (FrameType)Header[3];
			int StreamId = BinaryPrimitives.ReadInt32BigEndian(Header.AsSpan(5));
			RawHttp2Stream Stream = this[StreamId];

			switch (Type)
			{
				case FrameType.Headers:
					Assert.AreEqual(EndHeaders, Header[4] & EndHeaders);
					this.headerReader.Reset(Payload);

					while (this.headerReader.HasMore)
					{
						Assert.IsTrue(this.headerReader.ReadHeader(out string Name, out string Value, out _));

						if (Name == ":status")
							Stream.StatusCode = int.Parse(Value);
					}
					break;

				case FrameType.Data:
					Stream.Content.Write(Payload);
					Stream.NrReceived += Payload.Length;
					this.nrReceived += Payload.Length;

					if (this.nrReceived >= this.PermitAfter)
					{
						await this.Permit(0, this.nrReceived);
						this.nrReceived = 0;
					}

					if (Stream.NrReceived >= this.PermitAfter && (Header[4] & EndStream) == 0)
					{
						await this.Permit(StreamId, Stream.NrReceived);
						Stream.NrReceived = 0;
					}
					break;

				case FrameType.ResetStream:
					Stream.Error = (Http2Error)BinaryPrimitives.ReadInt32BigEndian(Payload);
					Stream.Ended = true;
					return;

				case FrameType.Settings:
					if ((Header[4] & 1) == 0)
						await this.SendFrame(FrameType.Settings, 1, 0);     // Acknowledgement
					return;

				case FrameType.WindowUpdate:
					if (StreamId == 0)
						this.NrBytesPermitted += BinaryPrimitives.ReadInt32BigEndian(Payload);
					return;

				case FrameType.GoAway:
					Assert.Fail("The server closes the connection: " + (Http2Error)BinaryPrimitives.ReadInt32BigEndian(Payload.AsSpan(4)) + " " +
						Encoding.UTF8.GetString(Payload, 8, Payload.Length - 8));
					return;

				default:
					return;
			}

			if ((Header[4] & EndStream) != 0)
				Stream.Ended = true;
		}

		public void Dispose()
		{
			this.client.Dispose();
			this.timeout.Dispose();
		}
	}

	/// <summary>
	/// What a <see cref="RawHttp2Connection"/> has received on a stream.
	/// </summary>
	internal sealed class RawHttp2Stream
	{
		public MemoryStream Content { get; } = new MemoryStream();
		public string Text => Encoding.UTF8.GetString(this.Content.ToArray());

		/// <summary>
		/// If the response is complete, or if the stream has been reset.
		/// </summary>
		public bool Ended { get; set; }

		/// <summary>
		/// If the stream has been reset, the reason given by the server.
		/// </summary>
		public Http2Error? Error { get; set; }

		/// <summary>
		/// Number of bytes received, since the server was permitted to send more.
		/// </summary>
		public int NrReceived { get; set; }

		/// <summary>
		/// Status code of the response, or 0 if it has not been received.
		/// </summary>
		public int StatusCode { get; set; }
	}
}
