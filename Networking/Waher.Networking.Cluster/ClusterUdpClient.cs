using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Waher.Events;

namespace Waher.Networking.Cluster
{
	internal class ClusterUdpClient : IDisposable
	{
		private readonly ClusterEndpoint endpoint;
		private readonly Queue<(byte[] Message, IPEndPoint Destination)> outputQueue =
			new Queue<(byte[], IPEndPoint)>();
		private readonly IPAddress localAddress;
		private readonly byte[] ivTx = new byte[16];
		private readonly byte[] ivRx = new byte[16];
		private HMACSHA1 hmac;
		private UdpClient client;
		private bool isWriting = false;
		private TaskCompletionSource<bool> writesClosed;
		private volatile bool disposed = false;

		internal ClusterUdpClient(ClusterEndpoint Endpoint, UdpClient Client, IPAddress LocalAddress)
		{
			this.endpoint = Endpoint;
			this.client = Client;
			this.localAddress = LocalAddress;
			this.EndPoint = Client.Client.LocalEndPoint as IPEndPoint;

			if (LocalAddress is null)
				this.hmac = null;
			else
			{
				byte[] A = LocalAddress.GetAddressBytes();
				Buffer.BlockCopy(A, 0, this.ivTx, 8, 4);

				this.hmac = new HMACSHA1(A);
			}
		}

		internal IPAddress Address => this.localAddress;
		internal IPEndPoint EndPoint { get; }

		internal bool IsEndpoint(string AddressString, int Port)
		{
			return this.EndPoint?.Port == Port && this.EndPoint.Address.ToString() == AddressString;
		}

		public void Dispose()
		{
			this.disposed = true;

			this.client?.Dispose();
			this.client = null;

			this.hmac?.Dispose();
			this.hmac = null;
		}

		internal async void BeginReceive()  // Starts parallel task
		{
			try
			{
				while (!this.disposed)
				{
					UdpReceiveResult Data = await this.client.ReceiveAsync();
					if (this.disposed)
						return;

					IPEndPoint From = Data.RemoteEndPoint;

					if (this.endpoint.IsEcho(From))
					{
						if (this.endpoint.HasSniffers)
							this.endpoint.Information("Echo received from " + From.ToString());

						continue;
					}
					
					try
					{
						byte[] Datagram = Data.Buffer;
						int i, c = Datagram.Length - 12;

						if (this.endpoint.HasSniffers)
							this.endpoint.Information(Datagram.Length.ToString() + " bytes received from " + From.ToString());

						if (c <= 0 || (c & 15) != 0)
						{
							this.endpoint.Error("Invalid packet length.");
							continue;
						}

						long Ticks = BitConverter.ToInt64(Datagram, 0);
						DateTime TP = new DateTime(Ticks, DateTimeKind.Utc);
						if (Math.Abs((DateTime.UtcNow - TP).TotalSeconds) >= 10)  // Margin for unsynchronized clocks.
						{
							this.endpoint.Error("Clock not synchronized. Ignoring packet.");
							continue;
						}

						Buffer.BlockCopy(Datagram, 0, this.ivRx, 0, 8);
						Buffer.BlockCopy(Datagram, 8, this.ivRx, 12, 4);

						byte[] A = Data.RemoteEndPoint.Address.GetAddressBytes();
						Buffer.BlockCopy(A, 0, this.ivRx, 8, 4);

						int FragmentNr = this.ivRx[13];
						bool LastFragment = (FragmentNr & 0x80) != 0;
						FragmentNr &= 0x7f;
						FragmentNr <<= 8;
						FragmentNr |= this.ivRx[12];

						int Padding = this.ivRx[14] >> 4;

						using ICryptoTransform Decryptor = this.endpoint.aes.CreateDecryptor(this.endpoint.key, this.ivRx);
						byte[] Decrypted = Decryptor.TransformFinalBlock(Datagram, 12, Datagram.Length - 12);

						using HMACSHA1 HMAC = new HMACSHA1(A);
						c = Decrypted.Length - 20 - Padding;

						byte[] MAC = HMAC.ComputeHash(Decrypted, 20, c);

						for (i = 0; i < 20; i++)
						{
							if (MAC[i] != Decrypted[i])
								break;
						}

						if (i < 20)
						{
							this.endpoint.Error("MAC invalid.");
							continue;
						}

						byte[] Received = new byte[c];
						Buffer.BlockCopy(Decrypted, 20, Received, 0, c);

						if (LastFragment && FragmentNr == 0)
							this.endpoint.DataReceived(true, Received, Data.RemoteEndPoint);
						else
						{
							string Key = Data.RemoteEndPoint.ToString() + " " + Ticks.ToString();

							if (!this.endpoint.currentStatus.TryGetValue(Key, out object Obj) ||
								!(Obj is Fragments Fragments))
							{
								Fragments = new Fragments()
								{
									Source = Data.RemoteEndPoint,
									Timestamp = Ticks
								};

								this.endpoint.currentStatus[Key] = Fragments;
							}

							Fragments.Parts[FragmentNr] = Received;

							if (LastFragment)
							{
								Fragments.Done = true;
								Fragments.NrParts = FragmentNr + 1;
							}

							if (Fragments.Done &&
								Fragments.NrParts == Fragments.Parts.Count)
							{
								this.endpoint.currentStatus.Remove(Key);
								this.endpoint.DataReceived(true, Fragments.ToByteArray(), Fragments.Source);
							}
						}
					}
					catch (Exception ex)
					{
						this.endpoint.Exception(ex);
						Log.Exception(ex);
					}
				}
			}
			catch (ObjectDisposedException)
			{
				// Closed.
			}
			catch (SocketException)
			{
				// Closed.
			}
			catch (Exception ex)
			{
				this.endpoint.Exception(ex);
			}
		}

		internal Task CloseForWrites()
		{
			lock (this.outputQueue)
			{
				// Stop accepting messages before checking whether a send is still in progress.
				this.writesClosed ??= new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
				if (!this.isWriting)
					this.writesClosed.TrySetResult(true);

				return this.writesClosed.Task;
			}
		}

		internal void BeginTransmit(bool ConstantBuffer, byte[] Message, IPEndPoint Destination)
		{
			lock (this.outputQueue)
			{
				if (this.disposed || !(this.writesClosed is null))
					return;

				if (this.isWriting)
				{
					this.outputQueue.Enqueue((ConstantBuffer ? Message : (byte[])Message.Clone(), Destination));
					return;
				}

				this.isWriting = true;
			}

			_ = this.TransmitAsync(Message, Destination);
		}

		private void WriterStoppedLocked()
		{
			this.isWriting = false;
			this.writesClosed?.TrySetResult(true);
		}

		private async Task TransmitAsync(byte[] Message, IPEndPoint Destination)
		{
			try
			{
				while (true)
				{
					int Len = Message.Length;
					int NrFragments = (Len + 32767) >> 15;
					int FragmentNr;
					int Pos = 0;

					if (NrFragments >= 32768)
						throw new ArgumentOutOfRangeException("Message too big.", nameof(Message));

					byte[] TP = BitConverter.GetBytes(DateTime.UtcNow.Ticks);
					Buffer.BlockCopy(TP, 0, this.ivTx, 0, 8);

					for (FragmentNr = 0; FragmentNr < NrFragments; FragmentNr++, Pos += 32768)
					{
						int FragmentSize = Math.Min(32768, Len - (FragmentNr << 15));
						int Padding = (-(20 + FragmentSize)) & 15;
						byte[] Datagram = new byte[32 + FragmentSize + Padding];

						this.ivTx[12] = (byte)FragmentNr;
						this.ivTx[13] = (byte)(FragmentNr >> 8);

						if (FragmentNr == NrFragments - 1)
							this.ivTx[13] |= 0x80;

						this.ivTx[14] = (byte)((this.ivTx[14] & 0x0f) | (Padding << 4));

						Buffer.BlockCopy(this.ivTx, 0, Datagram, 0, 8);
						Buffer.BlockCopy(this.ivTx, 12, Datagram, 8, 4);

						byte[] MAC = this.hmac.ComputeHash(Message, Pos, FragmentSize);

						Buffer.BlockCopy(MAC, 0, Datagram, 12, 20);
						Buffer.BlockCopy(Message, Pos, Datagram, 32, FragmentSize);

						using (ICryptoTransform Encryptor = this.endpoint.aes.CreateEncryptor(this.endpoint.key, this.ivTx))
						{
							byte[] Encrypted = Encryptor.TransformFinalBlock(Datagram, 12, Datagram.Length - 12);
							Buffer.BlockCopy(Encrypted, 0, Datagram, 12, Encrypted.Length);
						}

						if (++this.ivTx[15] == 0)
							++this.ivTx[14];

						if (this.endpoint.HasSniffers)
						{
							this.endpoint.Information("Transmitting " + Datagram.Length.ToString() + " bytes to " +
								Destination + " from " + this.EndPoint);
						}

						await this.client.SendAsync(Datagram, Datagram.Length, Destination).ConfigureAwait(false);
					}

					lock (this.outputQueue)
					{
						if (this.outputQueue.Count == 0)
						{
							this.WriterStoppedLocked();
							return;
						}

						(Message, Destination) = this.outputQueue.Dequeue();
					}
				}
			}
			catch (Exception ex)
			{
				try
				{
					this.endpoint.Exception(ex.Message + " (" + this.EndPoint + ")");
				}
				finally
				{
					lock (this.outputQueue)
					{
						this.outputQueue.Clear();
						this.WriterStoppedLocked();
					}
				}
			}
		}
	}
}
