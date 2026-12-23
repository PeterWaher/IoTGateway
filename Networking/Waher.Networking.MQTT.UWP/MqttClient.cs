using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Events;
using Waher.Networking.Sniffers;
using Waher.Security;


#if WINDOWS_UWP
using Windows.Networking.Sockets;
using Windows.Security.Cryptography.Certificates;
#else
using System.Security.Cryptography.X509Certificates;
#endif

namespace Waher.Networking.MQTT
{
    /// <summary>
    /// Manages an MQTT connection. Implements MQTT v3.1.1, as defined in
    /// http://docs.oasis-open.org/mqtt/mqtt/v3.1.1/os/mqtt-v3.1.1-os.html
    /// </summary>
    public class MqttClient : CommunicationLayer, IDisposableAsync, IHostReference
#if !WINDOWS_UWP
		, ITlsCertificateEndpoint
#endif
	{
		private const int KeepAliveTimeSeconds = 30;

#if !WINDOWS_UWP
		private X509Certificate clientCertificate = null;
#endif
		private readonly SortedDictionary<DateTime, OutputRecord> packetByTimeout = new SortedDictionary<DateTime, OutputRecord>();
		private readonly SortedDictionary<int, DateTime> timeoutByPacketIdentifier = new SortedDictionary<int, DateTime>();
		private readonly Random rnd = new Random();
		private readonly object synchObj = new object();
		private readonly Dictionary<ushort, MqttContent> contentCache = new Dictionary<ushort, MqttContent>();
		private readonly string clientId = Guid.NewGuid().ToString().Substring(0, 23);
		private MqttConnection connection;
		private readonly byte[] willData = null;
		private Timer secondTimer = null;
		private DateTime nextPing = DateTime.MinValue;
		private readonly MqttQualityOfService willQoS = MqttQualityOfService.AtMostOnce;
		private readonly string host;
		private readonly string userName;
		private readonly string password;
		private readonly string willTopic = null;
		private readonly int port;
		private int keepAliveSeconds;
		private MqttState state;
		private readonly bool tls;
		private bool trustServer = false;
		private readonly bool will = false;
		private readonly bool willRetain = false;

#if !WINDOWS_UWP
		/// <summary>
		/// Manages an MQTT connection. Implements MQTT v3.1.1, as defined in
		/// http://docs.oasis-open.org/mqtt/mqtt/v3.1.1/os/mqtt-v3.1.1-os.html
		/// </summary>
		/// <param name="Host">Host name or IP address of MQTT server.</param>
		/// <param name="Port">Port to connect to.</param>
		/// <param name="ClientCertificate">Client certificate.</param>
		/// <param name="Sniffers">Sniffers to use.</param>
		public MqttClient(string Host, int Port, X509Certificate ClientCertificate, params ISniffer[] Sniffers)
			: this(Host, Port, ClientCertificate, null, MqttQualityOfService.AtMostOnce, false, null, Sniffers)
		{
		}
#endif

		/// <summary>
		/// Manages an MQTT connection. Implements MQTT v3.1.1, as defined in
		/// http://docs.oasis-open.org/mqtt/mqtt/v3.1.1/os/mqtt-v3.1.1-os.html
		/// </summary>
		/// <param name="Host">Host name or IP address of MQTT server.</param>
		/// <param name="Port">Port to connect to.</param>
		/// <param name="Tls">If TLS is used to encrypt communication.</param>
		/// <param name="UserName">User Name</param>
		/// <param name="Password">Password</param>
		/// <param name="Sniffers">Sniffers to use.</param>
		public MqttClient(string Host, int Port, bool Tls, string UserName, string Password, params ISniffer[] Sniffers)
			: this(Host, Port, Tls, UserName, Password, null, MqttQualityOfService.AtMostOnce, false, null, Sniffers)
		{
		}

#if !WINDOWS_UWP
		/// <summary>
		/// Manages an MQTT connection. Implements MQTT v3.1.1, as defined in
		/// http://docs.oasis-open.org/mqtt/mqtt/v3.1.1/os/mqtt-v3.1.1-os.html
		/// </summary>
		/// <param name="Host">Host name or IP address of MQTT server.</param>
		/// <param name="Port">Port to connect to.</param>
		/// <param name="ClientCertificate">Client certificate.</param>
		/// <param name="WillTopic">Topic to publish the last will and testament, in case the connection drops unexpectedly.</param>
		/// <param name="WillQoS">Quality of Service of last will and testament, in case the connection drops unexpectedly.</param>
		/// <param name="WillRetain">If last will and testament should be retained, in case the connection drops unexpectedly.</param>
		/// <param name="WillData">Data of last will and testament, in case the connection drops unexpectedly.</param>
		/// <param name="Sniffers">Sniffers to use.</param>
		public MqttClient(string Host, int Port, X509Certificate ClientCertificate, string WillTopic,
			MqttQualityOfService WillQoS, bool WillRetain, byte[] WillData, params ISniffer[] Sniffers)
			: base(true, Sniffers)
		{
			this.host = Host;
			this.port = Port;
			this.tls = true;
			this.userName = string.Empty;
			this.password = string.Empty;
			this.clientCertificate = ClientCertificate;
			this.state = MqttState.Offline;
			this.will = !string.IsNullOrEmpty(WillTopic) && !(WillData is null);
			this.willTopic = WillTopic;
			this.willQoS = WillQoS;
			this.willRetain = WillRetain;
			this.willData = WillData;

			if (this.will && this.willData.Length > 65535)
				throw new ArgumentException("Will data too large.", nameof(WillData));

			MqttConnection Connection = this.connection = new MqttConnection(this.DecoupledEvents);
			Task.Run(() => this.BeginConnect(Connection));
		}
#endif

		/// <summary>
		/// Manages an MQTT connection. Implements MQTT v3.1.1, as defined in
		/// http://docs.oasis-open.org/mqtt/mqtt/v3.1.1/os/mqtt-v3.1.1-os.html
		/// </summary>
		/// <param name="Host">Host name or IP address of MQTT server.</param>
		/// <param name="Port">Port to connect to.</param>
		/// <param name="Tls">If TLS is used to encrypt communication.</param>
		/// <param name="UserName">User Name</param>
		/// <param name="Password">Password</param>
		/// <param name="WillTopic">Topic to publish the last will and testament, in case the connection drops unexpectedly.</param>
		/// <param name="WillQoS">Quality of Service of last will and testament, in case the connection drops unexpectedly.</param>
		/// <param name="WillRetain">If last will and testament should be retained, in case the connection drops unexpectedly.</param>
		/// <param name="WillData">Data of last will and testament, in case the connection drops unexpectedly.</param>
		/// <param name="Sniffers">Sniffers to use.</param>
		public MqttClient(string Host, int Port, bool Tls, string UserName, string Password, string WillTopic,
			MqttQualityOfService WillQoS, bool WillRetain, byte[] WillData, params ISniffer[] Sniffers)
			: base(true, Sniffers)
		{
			this.host = Host;
			this.port = Port;
			this.tls = Tls;
			this.userName = UserName;
			this.password = Password;
#if !WINDOWS_UWP
			this.clientCertificate = null;
#endif
			this.state = MqttState.Offline;
			this.will = !string.IsNullOrEmpty(WillTopic) && !(WillData is null);
			this.willTopic = WillTopic;
			this.willQoS = WillQoS;
			this.willRetain = WillRetain;
			this.willData = WillData;

			if (this.will && this.willData.Length > 65535)
				throw new ArgumentException("Will data too large.", nameof(WillData));

			MqttConnection Connection = this.connection = new MqttConnection(this.DecoupledEvents);
			Task.Run(() => this.BeginConnect(Connection));
		}

		private class OutputRecord
		{
			public byte[] Packet;
			public int PacketIdentifier;
			public EventHandlerAsync<DeliveryEventArgs> Callback;
			public object State;
			public bool ConstantBuffer;
		}

		/// <summary>
		/// Contains what belongs to one connection to the server. A new object is created each time a connection is made. What
		/// still happens on an old connection, when a new one is being made, therefore does not affect the new one.
		/// </summary>
		private class MqttConnection
		{
			public readonly BinaryTcpClient Client;
			public readonly TaskCompletionSource<bool> Closed = new TaskCompletionSource<bool>();	// By the server, or by an error.
			public MemoryStream InputPacket = null;
			public MqttControlPacketType InputPacketType;
			public int InputState = 0;
			public int InputRemainingLength;
			public int InputOffset;
			public Task ConnectSent = null;     // CONNECT must be the first packet.
			public Task DisconnectSent = null;  // DISCONNECT must be the last packet.

			public MqttConnection(bool DecoupledEvents)
			{
				this.Client = new BinaryTcpClient(DecoupledEvents);
			}
		}

		private async Task BeginConnect(MqttConnection Connection)
		{
			try
			{
				this.Information("Connecting to " + this.Host + ":" + this.Port.ToString());

				await this.SetState(Connection, MqttState.Connecting);
				await Connection.Client.ConnectAsync(this.Host, this.Port, this.tls);

				if (this.connection != Connection)
					return;     // The client has been reconnected, or closed, while connecting.

				if (this.tls)
				{
					await this.SetState(Connection, MqttState.StartingEncryption);
#if WINDOWS_UWP
					await Connection.Client.UpgradeToTlsAsClient(SocketProtectionLevel.Tls12, this.trustServer);
#else
					await Connection.Client.UpgradeToTlsAsClient(this.clientCertificate, Crypto.SecureTls, this.trustServer, "mqtt");
#endif
					Connection.Client.Continue();
				}

				Connection.Client.OnSent += this.Client_OnSent;
				Connection.Client.OnReceived += this.Client_OnReceived;
				Connection.Client.OnDisconnected += this.Client_OnDisconnected;
				Connection.Client.OnError += this.Client_OnError;

				await this.CONNECT(Connection, KeepAliveTimeSeconds);
			}
			catch (Exception ex)
			{
				await this.ConnectionError(Connection, ex);
			}
		}

		/// <summary>
		/// Reconnects a client after an error or if it's offline. Reconnecting, instead of creating a completely new connection,
		/// saves time. If the client is connected, that connection is closed first.
		/// </summary>
		public async Task Reconnect()
		{
			MqttConnection Connection = this.connection;

			await this.EndSession(Connection);

			MqttConnection NewConnection = new MqttConnection(this.DecoupledEvents);

			if (await this.ReplaceConnection(Connection, NewConnection))
				await this.BeginConnect(NewConnection);
			else
				await NewConnection.Client.DisposeAsync();  // Already reconnected, or closed, by an event handler, for instance.
		}

		/// <summary>
		/// Replaces the current connection, and closes it. From then on, it does not affect the client.
		/// </summary>
		/// <param name="Connection">Connection to replace, or null if there is none.</param>
		/// <param name="NewConnection">New connection, or null if the client is to have none.</param>
		/// <returns>If the connection was replaced. If not, it was not the current connection any more.</returns>
		private async Task<bool> ReplaceConnection(MqttConnection Connection, MqttConnection NewConnection)
		{
			lock (this.synchObj)
			{
				if (this.connection != Connection)
					return false;

				this.connection = NewConnection;

				this.secondTimer?.Dispose();
				this.secondTimer = null;
			}

			if (!(Connection is null))
			{
				try
				{
					await Connection.Client.DisposeAsync();
				}
				catch (Exception)
				{
					// Ignore
				}
			}

			return true;
		}

		/// <summary>
		/// Checks if an event has been raised by the current connection.
		/// </summary>
		/// <param name="Sender">TCP client raising the event.</param>
		/// <param name="Connection">Current connection.</param>
		/// <returns>If the event has been raised by the current connection.</returns>
		private bool IsCurrent(object Sender, out MqttConnection Connection)
		{
			Connection = this.connection;
			return !(Connection is null) && Sender == Connection.Client;
		}

		private async Task Client_OnError(object Sender, Exception ex)
		{
			if (this.IsCurrent(Sender, out MqttConnection Connection))
			{
				await this.ConnectionError(Connection, ex);
				Connection.Closed.TrySetResult(true);
			}
		}

		private async Task ConnectionError(MqttConnection Connection, Exception ex)
		{
			if (this.connection != Connection || !(Connection.DisconnectSent is null))
				return;     // Not an error, if the connection has been replaced, or is being closed.

			await this.OnConnectionError.Raise(this, ex);
			await this.Error(ex);

			await this.SetState(Connection, MqttState.Error);
		}

		private async Task CONNECT(MqttConnection Connection, int KeepAliveSeconds)
		{
			await this.SetState(Connection, MqttState.Authenticating);

			BinaryOutput Payload = new BinaryOutput();
			Payload.WriteString16BitLen("MQTT");
			Payload.WriteByte(4);   // v3.1.1

			byte b = 2;     // Clean session.

			if (this.will)
			{
				b |= 4;
				b |= (byte)(((int)this.willQoS) << 3);

				if (this.willRetain)
					b |= 32;
			}

			if (!string.IsNullOrEmpty(this.userName))
			{
				b |= 128;

				if (!string.IsNullOrEmpty(this.password))
					b |= 64;
			}

			Payload.WriteByte(b);

			Payload.WriteByte((byte)(KeepAliveSeconds >> 8));
			Payload.WriteByte((byte)KeepAliveSeconds);

			Payload.WriteString16BitLen(this.clientId);

			if (this.will)
			{
				Payload.WriteString16BitLen(this.willTopic);

				int l = this.willData.Length;

				Payload.WriteByte((byte)(l >> 8));
				Payload.WriteByte((byte)l);
				Payload.WriteRaw(this.willData);
			}

			if (!string.IsNullOrEmpty(this.userName))
			{
				Payload.WriteString16BitLen(this.userName);

				if (!string.IsNullOrEmpty(this.password))
					Payload.WriteString16BitLen(this.password);
			}

			byte[] PayloadData = Payload.ToArray();

			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.CONNECT << 4);
			Packet.WriteVarLenUInt((uint)PayloadData.Length);
			Packet.WriteRaw(PayloadData);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.CONNECT");

			lock (this.synchObj)
			{
				if (this.connection != Connection || !(Connection.DisconnectSent is null))
					return;     // The client has been reconnected, or closed, while connecting.

				this.keepAliveSeconds = KeepAliveSeconds;
				this.nextPing = DateTime.Now.AddMilliseconds(KeepAliveSeconds * 500);
				this.secondTimer = new Timer(this.SecondTimer_Elapsed, null, 1000, 1000);

				Connection.ConnectSent = Task.Run(() => Connection.Client.SendAsync(true, PacketData, null, null));
			}

			await Connection.ConnectSent;
		}

		private Task Write(bool ConstantBuffer, byte[] Packet, int PacketIdentifier, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			return this.Write(this.connection, ConstantBuffer, Packet, PacketIdentifier, Callback, State);
		}

		private async Task Write(MqttConnection Connection, bool ConstantBuffer, byte[] Packet, int PacketIdentifier, EventHandlerAsync<DeliveryEventArgs> Callback, object State)
		{
			if (Connection is null)
				return;

			if (PacketIdentifier != 0 && ((Packet[0] >> 1) & 3) > 0)
			{
				DateTime Timeout = DateTime.Now.AddSeconds(2);
				lock (this.synchObj)
				{
					while (this.packetByTimeout.ContainsKey(Timeout))
						Timeout = Timeout.AddTicks(this.rnd.Next(1, 10));

					this.packetByTimeout[Timeout] = new OutputRecord()
					{
						Packet = Packet,
						PacketIdentifier = PacketIdentifier,
						Callback = Callback,
						State = State,
						ConstantBuffer = ConstantBuffer
					};

					this.timeoutByPacketIdentifier[PacketIdentifier] = Timeout;
				}
			}

			if (Connection.ConnectSent is null)
				return;

			await Connection.ConnectSent;

			if (!(Connection.DisconnectSent is null))
				return;

			// TODO: Handle response from SendAsync
			await Connection.Client.SendAsync(ConstantBuffer, Packet, Callback, State);
			this.nextPing = DateTime.Now.AddMilliseconds(this.keepAliveSeconds * 500);
		}

		private async Task Client_OnDisconnected(object Sender, EventArgs e)
		{
			if (this.IsCurrent(Sender, out MqttConnection Connection))
			{
				if (this.state != MqttState.Error)
					await this.SetState(Connection, MqttState.Offline);

				Connection.Closed.TrySetResult(true);
			}
		}

		private Task<bool> Client_OnSent(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			if (this.HasSniffers)
				this.TransmitBinary(ConstantBuffer, Buffer, Offset, Count);

			return Task.FromResult(true);
		}

		private async Task<bool> Client_OnReceived(object Sender, bool ConstantBuffer, byte[] Buffer, int Offset, int Count)
		{
			if (!this.IsCurrent(Sender, out MqttConnection Connection))
				return true;

			if (this.HasSniffers)
				this.ReceiveBinary(ConstantBuffer, Buffer, Offset, Count);

			byte b;
			bool Result = true;

			while (Count-- > 0)
			{
				b = Buffer[Offset++];

				switch (Connection.InputState)
				{
					case 0:
						Connection.InputPacket = new MemoryStream();
						Connection.InputPacket.WriteByte(b);
						Connection.InputPacketType = (MqttControlPacketType)(b >> 4);
						Connection.InputRemainingLength = 0;
						Connection.InputOffset = 0;
						Connection.InputState++;
						break;

					case 1:
						Connection.InputRemainingLength |= ((b & 127) << Connection.InputOffset);
						Connection.InputOffset += 7;

						Connection.InputPacket.WriteByte(b);
						if ((b & 128) == 0)
						{
							switch (Connection.InputPacketType)
							{
								case MqttControlPacketType.CONNECT:
								case MqttControlPacketType.CONNACK:
								case MqttControlPacketType.PINGREQ:
								case MqttControlPacketType.PINGRESP:
								case MqttControlPacketType.DISCONNECT:
								case MqttControlPacketType.PUBLISH:
								default:
									if (Connection.InputRemainingLength == 0)
									{
										Connection.InputState = 0;
										if (!await this.ProcessInputPacket(Connection))
											Result = false;
									}
									else
										Connection.InputState += 3;
									break;

								case MqttControlPacketType.PUBACK:
								case MqttControlPacketType.PUBREC:
								case MqttControlPacketType.PUBREL:
								case MqttControlPacketType.PUBCOMP:
								case MqttControlPacketType.SUBSCRIBE:
								case MqttControlPacketType.SUBACK:
								case MqttControlPacketType.UNSUBSCRIBE:
								case MqttControlPacketType.UNSUBACK:
									Connection.InputState++;
									break;
							}

						}
						break;

					case 2:
						Connection.InputPacket.WriteByte(b);
						Connection.InputState++;
						Connection.InputRemainingLength--;
						break;

					case 3:
						Connection.InputPacket.WriteByte(b);
						Connection.InputRemainingLength--;

						if (Connection.InputRemainingLength == 0)
						{
							Connection.InputState = 0;
							if (!await this.ProcessInputPacket(Connection))
								Result = false;
						}
						else
							Connection.InputState++;

						break;

					case 4:
						Connection.InputPacket.WriteByte(b);
						Connection.InputRemainingLength--;

						if (Connection.InputRemainingLength == 0)
						{
							Connection.InputState = 0;
							if (!await this.ProcessInputPacket(Connection))
								Result = false;
						}
						break;
				}
			}

			return Result;
		}

		private void PacketDelivered(int PacketIdentifier)
		{
			lock (this.synchObj)
			{
				if (this.timeoutByPacketIdentifier.TryGetValue(PacketIdentifier, out DateTime TP))
				{
					this.timeoutByPacketIdentifier.Remove(PacketIdentifier);
					this.packetByTimeout.Remove(TP);
				}
			}
		}

		private async void SecondTimer_Elapsed(object State)
		{
			DateTime Now = DateTime.Now;

			try
			{
				if (Now >= this.nextPing)
				{
					await this.PING();
					this.nextPing = Now.AddMilliseconds(this.keepAliveSeconds * 500);
				}

				LinkedList<KeyValuePair<DateTime, OutputRecord>> Resend = null;

				lock (this.synchObj)
				{
					foreach (KeyValuePair<DateTime, OutputRecord> P in this.packetByTimeout)
					{
						if (Now < P.Key)
							break;

						if (Resend is null)
							Resend = new LinkedList<KeyValuePair<DateTime, OutputRecord>>();

						Resend.AddLast(P);
					}

					if (!(Resend is null))
					{
						foreach (KeyValuePair<DateTime, OutputRecord> P in Resend)
						{
							this.packetByTimeout.Remove(P.Key);
							this.timeoutByPacketIdentifier.Remove(P.Value.PacketIdentifier);
						}
					}
				}

				if (!(Resend is null))
				{
					foreach (KeyValuePair<DateTime, OutputRecord> P in Resend)
					{
						await this.Write(P.Value.ConstantBuffer, P.Value.Packet,
							P.Value.PacketIdentifier, P.Value.Callback, P.Value.State);
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private async Task<bool> ProcessInputPacket(MqttConnection Connection)
		{
			try
			{
				BinaryInput Packet = new BinaryInput(Connection.InputPacket);
				MqttHeader Header = MqttHeader.Parse(Packet);

				switch (Header.ControlPacketType)
				{
					case MqttControlPacketType.CONNECT:
					default:
						if (this.HasSniffers)
							this.Information("Rx.CONNECT");

						throw new Exception("Received command from server that is not handled: " + Header.ControlPacketType.ToString());

					case MqttControlPacketType.CONNACK:
						if (this.HasSniffers)
							this.Information("Rx.CONNACK");

						bool SessionPresent = (Packet.ReadByte() & 1) != 0;
						byte ReturnCode = Packet.ReadByte();

						try
						{
							switch (ReturnCode)
							{
								case 0:
									if (Connection.DisconnectSent is null)      // If not being closed already.
										await this.SetState(Connection, MqttState.Connected);

									this.nextPing = DateTime.Now.AddMilliseconds(this.keepAliveSeconds * 500);
									break;

								case 1:
									throw new IOException("Connection Refused, unacceptable protocol version.");

								case 2:
									throw new IOException("Connection Refused, identifier rejected.");

								case 3:
									throw new IOException("Connection Refused, Server unavailable.");

								case 4:
									throw new IOException("Connection Refused, bad user name or password.");

								case 5:
									throw new IOException("Connection Refused, not authorized.");

								default:
									throw new IOException("Unrecognized error code returned: " + ReturnCode.ToString());
							}
						}
						catch (Exception ex)
						{
							await this.ConnectionError(Connection, ex);
							await this.ReplaceConnection(Connection, null);
							return false;
						}
						break;

					case MqttControlPacketType.PINGREQ:
						if (this.HasSniffers)
							this.Information("Rx.PINGREQ");

						await this.PINGRESP(Connection);
						break;

					case MqttControlPacketType.PINGRESP:
						if (this.HasSniffers)
							this.Information("Rx.PINGRESP");

						await this.OnPingResponse.Raise(this, EventArgs.Empty);
						break;

					case MqttControlPacketType.PUBLISH:
						string Topic = Packet.ReadString16BitLen();

						if (this.HasSniffers)
							this.Information("Rx.PUBLISH(" + Header.QualityOfService.ToString() + ":" + Topic + ")");

						if (Header.QualityOfService > MqttQualityOfService.AtMostOnce)
							Header.PacketIdentifier = Packet.ReadUInt16();
						else
							Header.PacketIdentifier = 0;

						int c = Packet.BytesLeft;
						byte[] Data = Packet.ReadRaw(c);
						MqttContent Content = new MqttContent(Header, Topic, Data, this);

						switch (Header.QualityOfService)
						{
							case MqttQualityOfService.AtMostOnce:
								await this.ContentReceived(Content);
								break;

							case MqttQualityOfService.AtLeastOnce:
								await this.PUBACK(Connection, Header.PacketIdentifier);
								await this.ContentReceived(Content);
								break;

							case MqttQualityOfService.ExactlyOnce:
								lock (this.synchObj)
								{
									this.contentCache[Header.PacketIdentifier] = Content;
								}
								await this.PUBREC(Connection, Header.PacketIdentifier);
								break;
						}
						break;

					case MqttControlPacketType.PUBACK:
						if (this.HasSniffers)
							this.Information("Rx.PUBACK");

						this.PacketDelivered(Header.PacketIdentifier);
						await this.OnPublished.Raise(this, Header.PacketIdentifier);
						break;

					case MqttControlPacketType.PUBREC:
						if (this.HasSniffers)
							this.Information("Rx.PUBREC");

						this.PacketDelivered(Header.PacketIdentifier);
						await this.PUBREL(Connection, Header.PacketIdentifier);
						break;

					case MqttControlPacketType.PUBREL:
						if (this.HasSniffers)
							this.Information("Rx.PUBREL");

						lock (this.synchObj)
						{
							if (this.contentCache.TryGetValue(Header.PacketIdentifier, out Content))
								this.contentCache.Remove(Header.PacketIdentifier);
							else
								Content = null;
						}
						await this.PUBCOMP(Connection, Header.PacketIdentifier);

						if (!(Content is null))
							await this.ContentReceived(Content);
						break;

					case MqttControlPacketType.PUBCOMP:
						if (this.HasSniffers)
							this.Information("Rx.PUBCOMP");

						this.PacketDelivered(Header.PacketIdentifier);
						await this.OnPublished.Raise(this, Header.PacketIdentifier);
						break;

					case MqttControlPacketType.SUBACK:
						if (this.HasSniffers)
							this.Information("Rx.SUBACK");

						this.PacketDelivered(Header.PacketIdentifier);
						await this.OnSubscribed.Raise(this, Header.PacketIdentifier);
						break;

					case MqttControlPacketType.UNSUBACK:
						if (this.HasSniffers)
							this.Information("Rx.UNSUBACK");

						this.PacketDelivered(Header.PacketIdentifier);
						await this.OnUnsubscribed.Raise(this, Header.PacketIdentifier);
						break;
				}
			}
			catch (Exception ex)
			{
				await this.Error(ex);
			}

			return true;
		}

		private Task Error(Exception ex)
		{
			return this.OnError.Raise(this, ex);
		}

		/// <summary>
		/// Sends a PING message to the server. This is automatically done to keep the connection alive. Only call this method
		/// if you want to send additional PING messages, apart from the ones sent to keep the connection alive.
		/// </summary>
		public async Task PING()
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.PINGREQ << 4);
			Packet.WriteVarLenUInt(0);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.PING");

			await this.Write(true, PacketData, 0, null, null);

			await this.OnPing.Raise(this, EventArgs.Empty);
		}

		private async Task PINGRESP(MqttConnection Connection)
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.PINGRESP << 4);
			Packet.WriteVarLenUInt(0);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.PINGRESP");

			await this.Write(Connection, true, PacketData, 0, null, null);
		}

		/// <summary>
		/// Event raised when a connection to a broker could not be made.
		/// </summary>
		public event EventHandlerAsync<Exception> OnConnectionError = null;

		/// <summary>
		/// Event raised when an error was encountered.
		/// </summary>
		public event EventHandlerAsync<Exception> OnError = null;

		/// <summary>
		/// Event raised whenever a ping message is sent, i.e. when connection is idle.
		/// </summary>
		public event EventHandlerAsync OnPing = null;

		/// <summary>
		/// Event raised whenever a ping response is received, i.e. when connection is kept active, while idle.
		/// </summary>
		public event EventHandlerAsync OnPingResponse = null;

		/// <summary>
		/// Host or IP address of MQTT server.
		/// </summary>
		public string Host => this.host;

		/// <summary>
		/// Port number to connect to.
		/// </summary>
		public int Port => this.port;

		/// <summary>
		/// If encryption is to be used or not.
		/// </summary>
		public bool Tls => this.tls;

		/// <summary>
		/// If server should be trusted, regardless if the operating system could validate its certificate or not.
		/// </summary>
		public bool TrustServer
		{
			get => this.trustServer;
			set => this.trustServer = value;
		}

		/// <summary>
		/// Client ID
		/// </summary>
		public string ClientId => this.clientId;

		/// <summary>
		/// Certificate used by the server.
		/// </summary>
#if WINDOWS_UWP
		public Certificate ServerCertificate
#else
		public X509Certificate ServerCertificate
#endif
		{
			get { return this.connection?.Client.RemoteCertificate; }
		}

		/// <summary>
		/// If the server certificate is valid.
		/// </summary>
		public bool ServerCertificateValid => this.connection?.Client.RemoteCertificateValid ?? false;

		/// <summary>
		/// Current state of connection.
		/// </summary>
		public MqttState State => this.state;

#if !WINDOWS_UWP
		/// <summary>
		/// Updates the certificate used in mTLS negotiation.
		/// </summary>
		/// <param name="Certificate">Updated Certificate</param>
		public void UpdateCertificate(X509Certificate Certificate)
		{
			this.clientCertificate = Certificate;
		}

		/// <summary>
		/// If the client uses a client certificate.
		/// </summary>
		public bool HasClientCertificate => !(this.clientCertificate is null);
#endif

		private async Task SetState(MqttConnection Connection, MqttState NewState)
		{
			lock (this.synchObj)
			{
				if (this.connection != Connection || this.state == NewState)
					return;

				this.state = NewState;
			}

			if (this.HasSniffers)
			{
				try
				{
					this.Information("Switching state to " + NewState.ToString());
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			await this.OnStateChanged.Raise(this, NewState);
		}

		/// <summary>
		/// Event raised whenever the internal state of the connection changes.
		/// </summary>
		public event EventHandlerAsync<MqttState> OnStateChanged = null;

		private ushort packetIdentifier = 0;

		/// <summary>
		/// Publishes information on a topic.
		/// </summary>
		/// <param name="Topic">Topic name</param>
		/// <param name="QoS">Quality of service</param>
		/// <param name="Retain">If topic should retain information.</param>
		/// <param name="Data">Binary data to send.</param>
		/// <returns>Packet identifier assigned to data.</returns>
		public Task<ushort> PUBLISH(string Topic, MqttQualityOfService QoS, bool Retain, byte[] Data)
		{
			return this.PUBLISH(Topic, QoS, Retain, false, Data);
		}

		/// <summary>
		/// Publishes information on a topic.
		/// </summary>
		/// <param name="Topic">Topic name</param>
		/// <param name="QoS">Quality of service</param>
		/// <param name="Retain">If topic should retain information.</param>
		/// <param name="Data">Binary data to send.</param>
		/// <returns>Packet identifier assigned to data.</returns>
		public Task<ushort> PUBLISH(string Topic, MqttQualityOfService QoS, bool Retain, BinaryOutput Data)
		{
			return this.PUBLISH(Topic, QoS, Retain, false, Data.ToArray());
		}

		private async Task<ushort> PUBLISH(string Topic, MqttQualityOfService QoS, bool Retain, bool Duplicate, byte[] Data)
		{
			BinaryOutput Payload = new BinaryOutput();
			ushort PacketIdentifier;

			Payload.WriteString16BitLen(Topic);

			if (QoS > MqttQualityOfService.AtMostOnce)
			{
				PacketIdentifier = this.packetIdentifier++;
				if (PacketIdentifier == 0)
					PacketIdentifier = this.packetIdentifier++;

				Payload.WriteUInt16(PacketIdentifier);
			}
			else
				PacketIdentifier = 0;

			Payload.WriteRaw(Data);

			byte[] PayloadData = Payload.ToArray();

			BinaryOutput Packet = new BinaryOutput();
			byte b = (byte)((int)MqttControlPacketType.PUBLISH << 4);
			if (Duplicate)
				b |= 8;

			b |= (byte)((int)QoS << 1);

			if (Retain)
				b |= 1;

			Packet.WriteByte(b);
			Packet.WriteVarLenUInt((uint)PayloadData.Length);
			Packet.WriteRaw(PayloadData);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.PUBLISH(" + QoS.ToString() + ":" + Topic + ")");

			await this.Write(true, PacketData, PacketIdentifier, null, null);

			return PacketIdentifier;
		}

		/// <summary>
		/// Event raised when data has been successfully published.
		/// </summary>
		public event EventHandlerAsync<ushort> OnPublished = null;

		/// <summary>
		/// Event raised when subscription has been successfully received.
		/// </summary>
		public event EventHandlerAsync<ushort> OnSubscribed = null;

		private Task PUBACK(MqttConnection Connection, ushort PacketIdentifier)
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.PUBACK << 4);
			Packet.WriteVarLenUInt(2);
			Packet.WriteUInt16(PacketIdentifier);

			byte[] PacketData = Packet.ToArray();

			return this.Write(Connection, true, PacketData, 0, null, null);
		}

		private async Task PUBREC(MqttConnection Connection, ushort PacketIdentifier)
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.PUBREC << 4);
			Packet.WriteVarLenUInt(2);
			Packet.WriteUInt16(PacketIdentifier);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.PUBREC");

			await this.Write(Connection, true, PacketData, 0, null, null);
		}

		private async Task PUBREL(MqttConnection Connection, ushort PacketIdentifier)
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)(((int)MqttControlPacketType.PUBREL << 4) | 2));
			Packet.WriteVarLenUInt(2);
			Packet.WriteUInt16(PacketIdentifier);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.PUBREL");

			await this.Write(Connection, true, PacketData, PacketIdentifier, null, null);
		}

		private async Task PUBCOMP(MqttConnection Connection, ushort PacketIdentifier)
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.PUBCOMP << 4);
			Packet.WriteVarLenUInt(2);
			Packet.WriteUInt16(PacketIdentifier);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
				this.Information("Tx.PUBCOMP");

			await this.Write(Connection, true, PacketData, 0, null, null);
		}

		/// <summary>
		/// Subscribes to information from a topic. Topics can include wildcards.
		/// </summary>
		/// <param name="Topic">Topic string.</param>
		/// <param name="QoS">Quality of Service.</param>
		/// <returns>Packet identifier assigned to subscription.</returns>
		public Task<ushort> SUBSCRIBE(string Topic, MqttQualityOfService QoS)
		{
			return this.SUBSCRIBE(new KeyValuePair<string, MqttQualityOfService>(Topic, QoS));
		}

		/// <summary>
		/// Subscribes to information from a set of topics. Topics can include wildcards.
		/// </summary>
		/// <param name="Topics">Topics</param>
		/// <returns>Packet identifier assigned to subscription.</returns>
		public Task<ushort> SUBSCRIBE(params string[] Topics)
		{
			return this.SUBSCRIBE(MqttQualityOfService.ExactlyOnce, Topics);
		}

		/// <summary>
		/// Subscribes to information from a set of topics. Topics can include wildcards.
		/// </summary>
		/// <param name="QoS">Quality of Service.</param>
		/// <param name="Topics">Topics</param>
		/// <returns>Packet identifier assigned to subscription.</returns>
		public Task<ushort> SUBSCRIBE(MqttQualityOfService QoS, params string[] Topics)
		{
			int i, c = Topics.Length;
			KeyValuePair<string, MqttQualityOfService>[] Topics2 = new KeyValuePair<string, MqttQualityOfService>[c];

			for (i = 0; i < c; i++)
				Topics2[i] = new KeyValuePair<string, MqttQualityOfService>(Topics[i], QoS);

			return this.SUBSCRIBE(Topics2);
		}

		/// <summary>
		/// Subscribes to information from a set of topics. Topics can include wildcards.
		/// </summary>
		/// <param name="Topics">Topics together with Quality of Service levels for each topic.</param>
		/// <returns>Packet identifier assigned to subscription.</returns>
		public async Task<ushort> SUBSCRIBE(params KeyValuePair<string, MqttQualityOfService>[] Topics)
		{
			BinaryOutput Payload = new BinaryOutput();
			ushort PacketIdentifier;

			PacketIdentifier = this.packetIdentifier++;
			if (PacketIdentifier == 0)
				PacketIdentifier = this.packetIdentifier++;

			Payload.WriteUInt16(PacketIdentifier);

			foreach (KeyValuePair<string, MqttQualityOfService> Pair in Topics)
			{
				Payload.WriteString16BitLen(Pair.Key);
				Payload.WriteByte((byte)Pair.Value);
			}

			byte[] PayloadData = Payload.ToArray();

			BinaryOutput Packet = new BinaryOutput();
			byte b = (byte)((int)MqttControlPacketType.SUBSCRIBE << 4);
			b |= 2;

			Packet.WriteByte(b);
			Packet.WriteVarLenUInt((uint)PayloadData.Length);
			Packet.WriteRaw(PayloadData);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
			{
				StringBuilder sb = new StringBuilder();
				bool First = true;

				sb.Append("Tx.SUBSCRIBE(");

				foreach (KeyValuePair<string, MqttQualityOfService> P in Topics)
				{
					if (First)
						First = false;
					else
						sb.Append(", ");

					sb.Append(P.Value.ToString());
					sb.Append(':');
					sb.Append(P.Key);
				}

				sb.Append(')');

				this.Information(sb.ToString());
			}

			await this.Write(true, PacketData, PacketIdentifier, null, null);

			return PacketIdentifier;
		}

		private Task ContentReceived(MqttContent Content)
		{
			return this.OnContentReceived.Raise(this, Content);
		}

		/// <summary>
		/// Event raised when new content has been received.
		/// </summary>
		public event EventHandlerAsync<MqttContent> OnContentReceived = null;

		/// <summary>
		/// Unsubscribes from information earlier subscribed to. Topics can include wildcards.
		/// </summary>
		/// <param name="Topics">Topics</param>
		/// <returns>Packet identifier assigned to unsubscription.</returns>
		public async Task<ushort> UNSUBSCRIBE(params string[] Topics)
		{
			BinaryOutput Payload = new BinaryOutput();
			ushort PacketIdentifier;

			PacketIdentifier = this.packetIdentifier++;
			if (PacketIdentifier == 0)
				PacketIdentifier = this.packetIdentifier++;

			Payload.WriteUInt16(PacketIdentifier);

			foreach (string Topic in Topics)
				Payload.WriteString16BitLen(Topic);

			byte[] PayloadData = Payload.ToArray();

			BinaryOutput Packet = new BinaryOutput();
			byte b = (byte)((int)MqttControlPacketType.UNSUBSCRIBE << 4);
			b |= 2;

			Packet.WriteByte(b);
			Packet.WriteVarLenUInt((uint)PayloadData.Length);
			Packet.WriteRaw(PayloadData);

			byte[] PacketData = Packet.ToArray();

			if (this.HasSniffers)
			{
				StringBuilder sb = new StringBuilder();
				bool First = true;

				sb.Append("Tx.UNSUBSCRIBE(");

				foreach (string Topic in Topics)
				{
					if (First)
						First = false;
					else
						sb.Append(", ");

					sb.Append(Topic);
				}

				sb.Append(')');

				this.Information(sb.ToString());
			}
			await this.Write(true, PacketData, PacketIdentifier, null, null);

			return PacketIdentifier;
		}

		/// <summary>
		/// Event raised when unsubscription has been successfully received.
		/// </summary>
		public event EventHandlerAsync<ushort> OnUnsubscribed = null;

		/// <summary>
		/// Closes the connection and disposes of all resources.
		/// </summary>
		[Obsolete("Use the DisposeAsync() method.")]
		public void Dispose()
		{
			Task.Run(() => this.DisposeAsync()).Wait();    // On another thread, to avoid a deadlock if called from a UI thread.
		}

		/// <summary>
		/// Closes the connection and disposes of all resources.
		/// </summary>
		public async Task DisposeAsync()
		{
			MqttConnection Connection;

			do
			{
				Connection = this.connection;
				await this.EndSession(Connection);
			}
			while (!await this.ReplaceConnection(Connection, null));    // If reconnected at the same time.

			lock (this.synchObj)
			{
				this.packetByTimeout?.Clear();
				this.timeoutByPacketIdentifier?.Clear();
				this.contentCache?.Clear();
			}

			if (this.state != MqttState.Error)
				await this.SetState(null, MqttState.Offline);
		}

		/// <summary>
		/// Tells the server the connection will be closed. If not told, it publishes the last will and testament.
		/// </summary>
		/// <param name="Connection">Connection, or null if there is none.</param>
		/// <returns>Task completed when the server has been told, or if there is no need to tell it.</returns>
		private Task EndSession(MqttConnection Connection)
		{
			lock (this.synchObj)
			{
				if (Connection is null)
					return Task.CompletedTask;

				if (Connection.DisconnectSent is null)
				{
					if (Connection.ConnectSent is null || this.state == MqttState.Offline || this.state == MqttState.Error)
						Connection.DisconnectSent = Task.CompletedTask;
					else
						Connection.DisconnectSent = Task.Run(() => this.DISCONNECT(Connection));
				}

				return Connection.DisconnectSent;
			}
		}

		private async Task DISCONNECT(MqttConnection Connection)
		{
			BinaryOutput Packet = new BinaryOutput();
			Packet.WriteByte((byte)MqttControlPacketType.DISCONNECT << 4);
			Packet.WriteVarLenUInt(0);

			byte[] PacketData = Packet.ToArray();

			try
			{
				await Connection.ConnectSent;

				if (this.HasSniffers)
					this.Information("Tx.DISCONNECT");

				// The time is limited, as the packet cannot be sent if the server has stopped reading.
				await Task.WhenAny(Connection.Client.SendAsync(true, PacketData, null, null), Task.Delay(10000));
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			await this.SetState(Connection, MqttState.Offline);

			// The server closes the connection when it receives the packet. If closed here while messages are being received,
			// the connection would be reset, and the server might not receive the packet.
			await Task.WhenAny(Connection.Closed.Task, Task.Delay(1000));
		}

	}
}
