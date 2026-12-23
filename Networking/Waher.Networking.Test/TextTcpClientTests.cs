using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Waher.Security;

namespace Waher.Networking.Test
{
	[TestClass]
	public sealed class TextTcpClientTests
	{
		private static async Task<(TcpClient, TextTcpClient)> Connect(CancellationToken Cancel)
		{
			using TcpListener Listener = new(IPAddress.Loopback, 0);
			Listener.Start();

			TcpClient Peer = new()
			{
				NoDelay = true
			};

			await Peer.ConnectAsync((IPEndPoint)Listener.LocalEndpoint, Cancel);

			TextTcpClient Client = new(await Listener.AcceptTcpClientAsync(Cancel), Encoding.UTF8, false);
			Client.Bind(true);

			return (Peer, Client);
		}

		[TestMethod]
		public async Task Test_01_CharactersDividedBetweenReads()
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			(TcpClient Peer, TextTcpClient Client) = await Connect(Timeout.Token);
			using TcpClient _ = Peer;
			await using TextTcpClient __ = Client;

			string Text = "abc \u00e5\u00e4\u00f6 \u20ac \U0001f600";
			TaskCompletionSource<string> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);
			StringBuilder sb = new();

			Client.OnTextReceived += (Sender, s) =>
			{
				sb.Append(s);
				if (sb.Length >= Text.Length)
					Received.TrySetResult(sb.ToString());

				return Task.FromResult(true);
			};

			Client.Continue();

			foreach (byte b in Encoding.UTF8.GetBytes(Text))
			{
				await Peer.GetStream().WriteAsync(new byte[] { b }, Timeout.Token);
				await Task.Delay(1, Timeout.Token);
			}

			Assert.AreEqual(Text, await Received.Task.WaitAsync(Timeout.Token));
		}

		[TestMethod]
		[DataRow(1)]
		[DataRow(5)]
		[DataRow(100)]
		[DataRow(int.MaxValue)]
		public async Task Test_02_TlsHandshakeDirectlyAfterText(int NrBytes)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			using X509Certificate2 Certificate = CreateCertificate();
			(TcpClient Peer, TextTcpClient Client) = await Connect(Timeout.Token);
			using TcpClient _ = Peer;
			await using TextTcpClient __ = Client;

			TaskCompletionSource<string> First = new(TaskCreationOptions.RunContinuationsAsynchronously);
			TaskCompletionSource<string> Second = new(TaskCreationOptions.RunContinuationsAsynchronously);

			Client.DetectTlsHandshake = true;
			Client.OnTextReceived += (Sender, s) => Task.FromResult(!First.TrySetResult(s) && Second.TrySetResult(s));
			Client.OnPaused += async (Sender, e) =>
			{
				await Client.UpgradeToTlsAsServer(Certificate, Crypto.SecureTls, ClientCertificates.NotUsed);
				Client.Continue();
			};

			Client.Continue();

			await using SslStream Stream = new(new TextFirstStream(Peer.Client, "<start/>", NrBytes), false, (_, _, _, _) => true);
			await Stream.AuthenticateAsClientAsync(new SslClientAuthenticationOptions()
			{
				TargetHost = "localhost",
				EnabledSslProtocols = Crypto.SecureTls
			}, Timeout.Token);
			await Stream.WriteAsync(Encoding.UTF8.GetBytes("<encrypted/>"), Timeout.Token);

			Assert.AreEqual("<start/>", await First.Task.WaitAsync(Timeout.Token));
			Assert.AreEqual("<encrypted/>", await Second.Task.WaitAsync(Timeout.Token));
		}

		[TestMethod]
		[DataRow(false)]
		[DataRow(true)]
		public async Task Test_03_NoTlsHandshakeAfterText(bool Pause)
		{
			using CancellationTokenSource Timeout = new(TimeSpan.FromSeconds(10));
			(TcpClient Peer, TextTcpClient Client) = await Connect(Timeout.Token);
			using TcpClient _ = Peer;
			await using TextTcpClient __ = Client;

			string Text = "abc\u0016def";
			TaskCompletionSource<string> Received = new(TaskCreationOptions.RunContinuationsAsynchronously);
			StringBuilder sb = new();

			Client.DetectTlsHandshake = true;
			Client.OnTextReceived += (Sender, s) =>
			{
				sb.Append(s);
				if (sb.Length >= Text.Length)
					Received.TrySetResult(sb.ToString());

				return Task.FromResult(!Pause);
			};

			Client.OnPaused += (Sender, e) =>
			{
				Client.Continue();
				return Task.CompletedTask;
			};

			Client.Continue();

			await Peer.GetStream().WriteAsync(Encoding.UTF8.GetBytes(Text), Timeout.Token);

			Assert.AreEqual(Text, await Received.Task.WaitAsync(Timeout.Token));
		}

		private static X509Certificate2 CreateCertificate()
		{
			using RSA Key = RSA.Create(2048);
			CertificateRequest Request = new("CN=localhost", Key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
			using X509Certificate2 Certificate = Request.CreateSelfSigned(DateTimeOffset.Now.AddDays(-1), DateTimeOffset.Now.AddDays(1));

			return new X509Certificate2(Certificate.Export(X509ContentType.Pfx));   // Servers cannot use temporary keys on Windows.
		}

		/// <summary>
		/// Sends text, together with the first bytes written to the stream.
		/// </summary>
		private sealed class TextFirstStream(Socket Socket, string Text, int NrBytes) : NetworkStream(Socket)
		{
			private byte[]? text = Encoding.UTF8.GetBytes(Text);

			public override async ValueTask WriteAsync(ReadOnlyMemory<byte> Buffer, CancellationToken Cancel = default)
			{
				if (this.text is not null)
				{
					int c = Math.Min(NrBytes, Buffer.Length);
					byte[] Data = new byte[this.text.Length + c];

					this.text.CopyTo(Data, 0);
					Buffer.Slice(0, c).CopyTo(Data.AsMemory(this.text.Length));
					this.text = null;

					await base.WriteAsync(Data, Cancel);
					await Task.Delay(50, Cancel);

					Buffer = Buffer.Slice(c);
				}

				if (!Buffer.IsEmpty)
					await base.WriteAsync(Buffer, Cancel);
			}
		}
	}
}
