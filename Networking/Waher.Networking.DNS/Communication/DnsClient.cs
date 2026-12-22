using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;
using Waher.Runtime.Profiling;
using Waher.Runtime.Timing;

namespace Waher.Networking.DNS.Communication
{
    /// <summary>
    /// Abstract base class for DNS clients.
    /// </summary>
    public abstract class DnsClient : CommunicationLayer, IDisposable
	{
		/// <summary>
		/// Default Timeout, in milliseconds (30000 ms)
		/// </summary>
		public const int DefaultTimeout = 30000;

		/// <summary>
		/// If the object has been disposed
		/// </summary>
		protected bool disposed = false;

		private static object idnMapping = null;
		private static MethodInfo getAscii = null;
		private static MethodInfo getUnicode = null;
		private static bool initialized = false;

		// A valid name has at most 127 labels, and needs at most one compression pointer per label.
		private const int MaxNameCompressionPointers = 128;

		private readonly Dictionary<ushort, Rec> outgoingMessages = new Dictionary<ushort, Rec>();
		private readonly LinkedList<KeyValuePair<byte[], IPEndPoint>> outputQueue = new LinkedList<KeyValuePair<byte[], IPEndPoint>>();
		private ProfilerThread thread = null;
		private Scheduler scheduler;
		private bool isWriting = false;

		private class Rec
		{
			public ushort ID;
			public bool ConstantBuffer;
			public byte[] Output;
			public IPEndPoint Destination;
			public EventHandlerAsync<DnsMessageEventArgs> Callback;
			public object State;
		}

		/// <summary>
		/// Abstract base class for DNS clients.
		/// </summary>
		public DnsClient()
			: base(false)
		{
		}

		/// <summary>
		/// Called when DNS client is ready to be initialized.
		/// </summary>
		protected virtual void Init()
		{
			this.scheduler = new Scheduler();
		}

		/// <summary>
		/// Optional thread for profiling.
		/// </summary>
		public ProfilerThread Thread
		{
			get => this.thread;
			set => this.thread = value;
		}

		/// <summary>
		/// Sends a message to a DNS server.
		/// </summary>
		/// <param name="ID">Message ID</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Message">Encoded message</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Callback">method to call when a response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		protected async Task BeginTransmit(ushort ID, bool ConstantBuffer, byte[] Message, IPEndPoint Destination,
			EventHandlerAsync<DnsMessageEventArgs> Callback, object State)
		{
			if (this.disposed)
				return;

			if (!(Callback is null))
			{
				Rec Rec = new Rec()
				{
					ID = ID,
					ConstantBuffer = ConstantBuffer,
					Output = Message,
					Destination = Destination,
					Callback = Callback,
					State = State
				};

				lock (this.outgoingMessages)
				{
					this.outgoingMessages[ID] = Rec;
				}

				this.scheduler.Add(DateTime.Now.AddSeconds(2), this.CheckRetry, Rec);
			}

			await this.Transmit(ConstantBuffer, Message, Destination);
		}

		private async Task Transmit(bool ConstantBuffer, byte[] Message, IPEndPoint Destination)
		{
			lock (this.outputQueue)
			{
				if (this.isWriting)
				{
					this.outputQueue.AddLast(new KeyValuePair<byte[], IPEndPoint>(Message, Destination));
					return;
				}
				else
					this.isWriting = true;
			}

			while (!(Message is null))
			{
				try
				{
					this.thread?.Event("Tx");
					this.TransmitBinary(ConstantBuffer, Message);

					await this.SendAsync(ConstantBuffer, Message, Destination);
				}
				catch (Exception ex)
				{
					// The messages after it are still sent.
					await this.TransmissionFailed(Message, ex);
				}

				if (this.disposed)
					return;

				lock (this.outputQueue)
				{
					if (this.outputQueue.First is null)
					{
						this.isWriting = false;
						Message = null;
					}
					else
					{
						Message = this.outputQueue.First.Value.Key;
						Destination = this.outputQueue.First.Value.Value;
						this.outputQueue.RemoveFirst();
					}
				}
			}
		}

		/// <summary>
		/// Logs a message that could not be sent. If it is a request, the request fails at once, instead of when
		/// it times out.
		/// </summary>
		/// <param name="Message">Encoded message.</param>
		/// <param name="ex">Exception raised when sending it.</param>
		private async Task TransmissionFailed(byte[] Message, Exception ex)
		{
			try
			{
				ex = Log.UnnestException(ex);
				this.thread?.Exception(ex);
				this.Exception(ex);

				if (Message.Length < 2)
					return;

				ushort ID = (ushort)((Message[0] << 8) | Message[1]);
				bool IsRequest;

				lock (this.outgoingMessages)
				{
					IsRequest = this.outgoingMessages.TryGetValue(ID, out Rec Rec) && Rec.Output == Message;
				}

				if (IsRequest)
					await this.ProcessMessageFailure(ID);
			}
			catch (Exception ex2)
			{
				Log.Exception(ex2);
			}
		}

		/// <summary>
		/// Sends a message to a destination.
		/// </summary>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Message">Message</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		protected abstract Task SendAsync(bool ConstantBuffer, byte[] Message, IPEndPoint Destination);

		private Task CheckRetry(object P)
		{
			Rec Rec = (Rec)P;

			// A request is sent again until it is no longer registered: when it is answered, when it fails, or
			// when nobody waits for its response any longer. Retries also stop if a newer request takes its ID.
			// The record is not registered anew for each retry, so removing it stops the retries at any time.
			lock (this.outgoingMessages)
			{
				if (!this.outgoingMessages.TryGetValue(Rec.ID, out Rec Registered) ||
					Registered != Rec)
				{
					return Task.CompletedTask;
				}
			}

			if (this.disposed)
				return Task.CompletedTask;

			this.scheduler?.Add(DateTime.Now.AddSeconds(2), this.CheckRetry, Rec);

			return this.Transmit(Rec.ConstantBuffer, Rec.Output, Rec.Destination);
		}

		/// <summary>
		/// Forgets a request nobody waits for any longer, so it is not sent again.
		/// </summary>
		/// <param name="ID">Request ID.</param>
		/// <param name="State">State object of the request, to make sure a newer request with the same ID
		/// is not forgotten.</param>
		private void Forget(ushort ID, object State)
		{
			lock (this.outgoingMessages)
			{
				if (this.outgoingMessages.TryGetValue(ID, out Rec Rec) &&
					Rec.State == State)
				{
					this.outgoingMessages.Remove(ID);
				}
			}
		}

		/// <summary>
		/// Processes an incoming message.
		/// </summary>
		/// <param name="Message">DNS Message</param>
		protected virtual async Task ProcessIncomingMessage(DnsMessage Message)
		{
			this.thread?.Event("Rx");

			if (Message.Response)
			{
				Rec Rec;

				lock (this.outgoingMessages)
				{
					if (this.outgoingMessages.TryGetValue(Message.ID, out Rec))
						this.outgoingMessages.Remove(Message.ID);
					else
						return;
				}

				await Rec.Callback.Raise(this, new DnsMessageEventArgs(Message, Rec.State));
			}
		}

		/// <summary>
		/// Request resulted in a failure.
		/// </summary>
		/// <param name="ID">Original request ID.</param>
		protected virtual async Task ProcessMessageFailure(ushort ID)
		{
			Rec Rec;

			lock (this.outgoingMessages)
			{
				if (this.outgoingMessages.TryGetValue(ID, out Rec))
					this.outgoingMessages.Remove(ID);
				else
					return;
			}

			// The request, with its ID and questions, made into a response. (It has no other records.)
			byte[] Response = (byte[])Rec.Output.Clone();
			Response[2] |= 0x80;					// Response
			Response[3] = (byte)RCode.ServFail;

			DnsMessage Message = new DnsMessage(Response);

			await Rec.Callback.Raise(this, new DnsMessageEventArgs(Message, Rec.State));
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public virtual void Dispose()
		{
			this.disposed = true;

			this.scheduler?.Dispose();
			this.scheduler = null;
		}

		/// <summary>
		/// Sends a DNS Request
		/// </summary>
		/// <param name="OpCode">OpCode</param>
		/// <param name="Recursive">If recursive evaluation is desired.
		/// (Recursive evaluation is optional on behalf of the DNS server.</param>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task SendRequest(OpCode OpCode, bool Recursive, Question[] Questions,
			IPEndPoint Destination, EventHandlerAsync<DnsMessageEventArgs> Callback, object State)
		{
			return this.SendRequest(OpCode, Recursive, false, Questions, Destination, Callback, State);
		}

		/// <summary>
		/// Sends a DNS Request
		/// </summary>
		/// <param name="OpCode">OpCode</param>
		/// <param name="Recursive">If recursive evaluation is desired.
		/// (Recursive evaluation is optional on behalf of the DNS server.</param>
		/// <param name="DnsSecOk">If DNSSEC records are wanted in the response. The request then carries an EDNS(0)
		/// record with the DNSSEC OK (DO) bit set (RFC 3225), and a validating resolver reports, in
		/// <see cref="DnsMessage.AuthenticData"/>, if it validated the response.</param>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public Task SendRequest(OpCode OpCode, bool Recursive, bool DnsSecOk, Question[] Questions,
			IPEndPoint Destination, EventHandlerAsync<DnsMessageEventArgs> Callback, object State)
		{
			byte[] Packet = EncodeRequest(OpCode, Recursive, DnsSecOk, Questions, out ushort ID);

			return this.BeginTransmit(ID, true, Packet, Destination, Callback, State);
		}

		/// <summary>
		/// Largest UDP payload, in bytes, announced in EDNS(0) requests. 1232 bytes avoids IP fragmentation on
		/// most networks (DNS Flag Day 2020).
		/// </summary>
		public const ushort EdnsUdpPayloadSize = 1232;

		private static byte[] EncodeRequest(OpCode OpCode, bool Recursive, bool DnsSecOk, Question[] Questions, out ushort ID)
		{
			using MemoryStream Request = new MemoryStream();
			ID = DnsResolver.NextID;

			WriteUInt16(ID, Request);

			byte b = (byte)((int)OpCode << 3);
			if (Recursive)
				b |= 1;

			Request.WriteByte(b);
			Request.WriteByte((byte)RCode.NoError);

			int c = Questions.Length;
			if (c == 0)
				throw new ArgumentException("No questions included in request.", nameof(Questions));

			if (c > ushort.MaxValue)
				throw new ArgumentException("Too many questions in request.", nameof(Questions));

			WriteUInt16((ushort)c, Request);    // Query Count
			WriteUInt16(0, Request);            // Answer Count
			WriteUInt16(0, Request);            // Authoritative Count
			WriteUInt16(DnsSecOk ? (ushort)1 : (ushort)0, Request);  // Additional Count

			Dictionary<string, ushort> NamePositions = new Dictionary<string, ushort>();

			foreach (Question Q in Questions)
			{
				WriteName(Q.QNAME, Request, NamePositions);
				WriteUInt16((ushort)Q.QTYPE, Request);
				WriteUInt16((ushort)Q.QCLASS, Request);
			}

			if (DnsSecOk)
			{
				// OPT pseudo-record (RFC 6891, section 6.1.2): root name, type, UDP payload size in place of the
				// class, then extended response code (0), version (0) and flags in place of the time to live,
				// and no options.

				Request.WriteByte(0);
				WriteUInt16((ushort)TYPE.OPT, Request);
				WriteUInt16(EdnsUdpPayloadSize, Request);
				Request.WriteByte(0);
				Request.WriteByte(0);
				WriteUInt16(OPT.DnsSecOkFlag, Request);
				WriteUInt16(0, Request);
			}

			return Request.ToArray();
		}

		/// <summary>
		/// Sends a DNS Request
		/// </summary>
		/// <param name="OpCode">OpCode</param>
		/// <param name="Recursive">If recursive evaluation is desired.
		/// (Recursive evaluation is optional on behalf of the DNS server.</param>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		public Task<DnsMessage> SendRequestAsync(OpCode OpCode, bool Recursive,
			Question[] Questions, IPEndPoint Destination, int Timeout)
		{
			return this.SendRequestAsync(OpCode, Recursive, false, Questions, Destination, Timeout);
		}

		/// <summary>
		/// Sends a DNS Request
		/// </summary>
		/// <param name="OpCode">OpCode</param>
		/// <param name="Recursive">If recursive evaluation is desired.
		/// (Recursive evaluation is optional on behalf of the DNS server.</param>
		/// <param name="DnsSecOk">If DNSSEC records are wanted in the response. The request then carries an EDNS(0)
		/// record with the DNSSEC OK (DO) bit set (RFC 3225), and a validating resolver reports, in
		/// <see cref="DnsMessage.AuthenticData"/>, if it validated the response.</param>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		public async Task<DnsMessage> SendRequestAsync(OpCode OpCode, bool Recursive, bool DnsSecOk,
			Question[] Questions, IPEndPoint Destination, int Timeout)
		{
			TaskCompletionSource<DnsMessage> Result = new TaskCompletionSource<DnsMessage>();
			DateTime TP = DateTime.MinValue;
			byte[] Packet = EncodeRequest(OpCode, Recursive, DnsSecOk, Questions, out ushort ID);

			await this.BeginTransmit(ID, true, Packet, Destination, (Sender, e) =>
			{
				this.scheduler?.Remove(TP);
				((TaskCompletionSource<DnsMessage>)e.State).TrySetResult(e.Message);
				return Task.CompletedTask;
			}, Result);

			if (!Result.Task.IsCompleted)	// A request that could not be sent has already failed.
			{
				TP = DateTime.Now.AddMilliseconds(Timeout);
				TP = this.scheduler.Add(TP, (P) =>
				{
					this.Forget(ID, P);

					((TaskCompletionSource<DnsMessage>)P).TrySetException(
						new TimeoutException("No DNS response returned within the given time."));
				}, Result);
			}

			return await Result.Task;
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="QNAME">Query Name</param>
		/// <param name="QTYPE">Query Type</param>
		/// <param name="QCLASS">Query Class</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public void Query(string QNAME, QTYPE QTYPE, QCLASS QCLASS, IPEndPoint Destination, EventHandlerAsync<DnsMessageEventArgs> Callback, object State)
		{
			this.Query(new Question[] { new Question(QNAME, QTYPE, QCLASS) }, Destination, Callback, State);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="QNAME">Query Name</param>
		/// <param name="QTYPEs">Query Types</param>
		/// <param name="QCLASS">Query Class</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public void Query(string QNAME, QTYPE[] QTYPEs, QCLASS QCLASS, IPEndPoint Destination, EventHandlerAsync<DnsMessageEventArgs> Callback, object State)
		{
			this.Query(ToQuestions(QNAME, QTYPEs, QCLASS), Destination, Callback, State);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Callback">Method to call when response is returned.</param>
		/// <param name="State">State object to pass on to callback method.</param>
		public void Query(Question[] Questions, IPEndPoint Destination, EventHandlerAsync<DnsMessageEventArgs> Callback, object State)
		{
			// Recursion desired: without it, a recursive resolver, such as the default destination, answers from its cache only.
			this.SendRequest(OpCode.Query, true, Questions, Destination, Callback, State);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="QNAME">Query Name</param>
		/// <param name="QTYPE">Query Type</param>
		/// <param name="QCLASS">Query Class</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		public Task<DnsMessage> QueryAsync(string QNAME, QTYPE QTYPE, QCLASS QCLASS, IPEndPoint Destination)
		{
			return this.QueryAsync(new Question[] { new Question(QNAME, QTYPE, QCLASS) }, Destination);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="QNAME">Query Name</param>
		/// <param name="QTYPEs">Query Type</param>
		/// <param name="QCLASS">Query Class</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		public Task<DnsMessage> QueryAsync(string QNAME, QTYPE[] QTYPEs, QCLASS QCLASS, IPEndPoint Destination)
		{
			return this.QueryAsync(ToQuestions(QNAME, QTYPEs, QCLASS), Destination);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		public Task<DnsMessage> QueryAsync(Question[] Questions, IPEndPoint Destination)
		{
			return this.QueryAsync(Questions, Destination, DefaultTimeout);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		public Task<DnsMessage> QueryAsync(Question[] Questions, IPEndPoint Destination, int Timeout)
		{
			return this.QueryAsync(Questions, Destination, Timeout, false);
		}

		/// <summary>
		/// Execute a DNS query.
		/// </summary>
		/// <param name="Questions">Questions</param>
		/// <param name="Destination">Destination. If null, default destination is assumed.</param>
		/// <param name="Timeout">Timeout, in milliseconds.</param>
		/// <param name="DnsSecOk">If DNSSEC records are wanted in the response, and the DNSSEC OK (DO) bit is set
		/// in the request (RFC 3225).</param>
		public Task<DnsMessage> QueryAsync(Question[] Questions, IPEndPoint Destination, int Timeout, bool DnsSecOk)
		{
			// Recursion desired: without it, a recursive resolver, such as the default destination, answers from its cache only.
			return this.SendRequestAsync(OpCode.Query, true, DnsSecOk, Questions, Destination, Timeout);
		}

		private static Question[] ToQuestions(string QNAME, QTYPE[] QTYPEs, QCLASS QCLASS)
		{
			int i, c = QTYPEs.Length;
			Question[] Questions = new Question[c];

			for (i = 0; i < c; i++)
				Questions[i] = new Question(QNAME, QTYPEs[i], QCLASS);

			return Questions;
		}

		internal static uint ReadUInt32(Stream Data)
		{
			uint Result = ReadUInt16(Data);
			Result <<= 16;
			Result |= ReadUInt16(Data);

			return Result;
		}

		internal static ushort ReadUInt16(Stream Data)
		{
			ushort Result = (byte)Data.ReadByte();
			Result <<= 8;
			Result |= (byte)Data.ReadByte();

			return Result;
		}

		/// <summary>
		/// Reads the rest of the data of a resource record.
		/// </summary>
		/// <param name="Data">Message, positioned in the data of the record.</param>
		/// <param name="EndPos">Where the data of the record ends.</param>
		/// <returns>The bytes left of the record.</returns>
		/// <exception cref="IOException">If the fields read so far went past the end of the record.</exception>
		internal static byte[] ReadBytes(Stream Data, long EndPos)
		{
			long c = EndPos - Data.Position;
			if (c < 0)
				throw new IOException("Resource record data shorter than its fields.");

			byte[] Result = new byte[c];
			Data.ReadAll(Result, 0, (int)c);

			return Result;
		}

		/// <summary>
		/// Reads a time stamp, in seconds since 1970-01-01 UTC, as in RRSIG records (RFC 4034, section 3.1.5).
		/// </summary>
		/// <param name="Data">Message.</param>
		/// <returns>Time stamp, in UTC.</returns>
		internal static DateTime ReadTimestamp(Stream Data)
		{
			return unixEpoch.AddSeconds(ReadUInt32(Data));
		}

		private static readonly DateTime unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		internal static string ReadName(Stream Data)
		{
			if (!initialized)
				Initialize();

			StringBuilder sb = null;
			string s;
			long ResumePosition = -1;
			long PointerLimit = 0;
			int NrPointers = 0;

			while (true)
			{
				int Len = Data.ReadByte();
				if (Len == 0)
					break;

				if (Len < 0)
					throw new IOException("Unexpected end of stream.");

				switch (Len & 192)
				{
					case 0:
						byte[] Bin = new byte[Len];
						Data.ReadAll(Bin, 0, Len);

						s = Encoding.ASCII.GetString(Bin);

						if (!(getUnicode is null))
							s = (string)getUnicode.Invoke(idnMapping, new object[] { s });

						if (sb is null)
							sb = new StringBuilder();
						else
							sb.Append('.');

						sb.Append(s);
						break;

					case 192:
						int b = Data.ReadByte();
						if (b < 0)
							throw new IOException("Unexpected end of stream.");

						int Offset = ((Len & 63) << 8) | b;

						if (ResumePosition < 0)
						{
							ResumePosition = Data.Position;
							PointerLimit = ResumePosition - 2;	// Position of the first pointer.
						}

						// A pointer must point to a prior occurrence of a name (RFC 1035, section 4.1.4).
						// Requiring each pointer to point before the previous one means pointers cannot
						// form a loop, so the name always ends.

						if (Offset >= PointerLimit)
							throw new IOException("Invalid DNS name compression pointer.");

						if (++NrPointers > MaxNameCompressionPointers)
							throw new IOException("Too many DNS name compression pointers.");

						PointerLimit = Offset;
						Data.Position = Offset;
						break;

					default:
						throw new NotSupportedException("Unsupported Label Type.");
				}
			}

			if (ResumePosition >= 0)
				Data.Position = ResumePosition;

			return sb?.ToString() ?? string.Empty;
		}

		internal static string ReadString(Stream Data)
		{
			int Len = Data.ReadByte();
			if (Len == 0)
				return string.Empty;

			byte[] Bin = new byte[Len];
			Data.ReadAll(Bin, 0, Len);

			return Encoding.ASCII.GetString(Bin);
		}

		internal static ResourceRecord[] ReadResourceRecords(Stream Data, ushort Count)
		{
			List<ResourceRecord> Result = new List<ResourceRecord>();
			ResourceRecord Rec;

			while (Count-- > 0)
			{
				Rec = ResourceRecord.Create(Data);

				if (!(Rec is null))
					Result.Add(Rec);
			}

			return Result.ToArray();
		}

		internal static void WriteName(string Name, Stream Output,
			Dictionary<string, ushort> NamePositions)
		{
			if (!initialized)
				Initialize();

			while (!string.IsNullOrEmpty(Name))
			{
				if (NamePositions.TryGetValue(Name, out ushort Pos))
				{
					byte b = (byte)(Pos >> 8);
					b |= 0xc0;

					Output.WriteByte(b);
					Output.WriteByte((byte)(Pos & 0xff));
					return;
				}
				else
				{
					NamePositions[Name] = (ushort)Output.Position;

					int i = Name.IndexOf('.');
					string Label;

					if (i < 0)
					{
						Label = Name;
						Name = string.Empty;
					}
					else
					{
						Label = Name.Substring(0, i);
						Name = Name.Substring(i + 1);
					}

					if (!(getAscii is null))
						Label = (string)getAscii.Invoke(idnMapping, new object[] { Label });

					Output.WriteByte((byte)Label.Length);

					byte[] Bin = Encoding.ASCII.GetBytes(Label);
					Output.Write(Bin, 0, Bin.Length);
				}
			}

			Output.WriteByte(0);
		}

		internal static void WriteUInt16(ushort Value, Stream Output)
		{
			Output.WriteByte((byte)(Value >> 8));
			Output.WriteByte((byte)Value);
		}

		private static void Initialize()
		{
			initialized = true;
			Type T = Types.GetType("System.Globalization.IdnMapping");
			if (T is null)
			{
				idnMapping = null;
				getAscii = null;
				getUnicode = null;
			}
			else
			{
				Type[] Parameters = new Type[] { typeof(string) };

				idnMapping = Types.Instantiate(T);
				getAscii = T.GetRuntimeMethod("GetAscii", Parameters);
				getUnicode = T.GetRuntimeMethod("GetUnicode", Parameters);
			}
		}

	}
}
