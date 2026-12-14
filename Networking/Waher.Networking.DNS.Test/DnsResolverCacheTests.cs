using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;
using Waher.Persistence;
using Waher.Persistence.Filters;

namespace Waher.Networking.DNS.Test
{
	/// <summary>
	/// Base class for resolver tests that run without network access. Each test stores responses in the
	/// resolver's cache, under names of its own, and removes what is stored under those names afterwards.
	/// Name servers that referrals point to answer in-process (see <see cref="TestNameServer"/>).
	/// </summary>
	public abstract class DnsResolverCacheTests
	{
		private readonly List<string> names = [];

		[TestCleanup]
		public async Task TestCleanup()
		{
			foreach (string Name in this.names)
				await Database.FindDelete<DnsResponse>(new FilterFieldEqualTo("Name", Name));
		}

		protected static string NewZone()
		{
			return Guid.NewGuid().ToString("N") + ".test";
		}

		protected Task Cache(string Name, QTYPE Type, ResourceRecord[] Answer = null,
			ResourceRecord[] Authority = null, ResourceRecord[] Additional = null)
		{
			if (!this.names.Contains(Name))
				this.names.Add(Name);

			return Database.Insert(new DnsResponse()
			{
				Name = Name,
				Type = Type,
				Class = QCLASS.IN,
				Answer = Answer,
				Authority = Authority,
				Additional = Additional,
				Raw = [0],
				Expires = DateTime.Now.AddHours(1)
			});
		}

		// An A record, or an AAAA record for an IPv6 address.
		protected static ResourceRecord Address(string Name, string Ip)
		{
			IPAddress Parsed = IPAddress.Parse(Ip);

			if (Parsed.AddressFamily == AddressFamily.InterNetworkV6)
			{
				return new AAAA()
				{
					Name = Name,
					Type = TYPE.AAAA,
					Class = CLASS.IN,
					Ttl = 3600,
					Address = Parsed
				};
			}
			else
			{
				return new A()
				{
					Name = Name,
					Type = TYPE.A,
					Class = CLASS.IN,
					Ttl = 3600,
					Address = Parsed
				};
			}
		}

		protected static CNAME Alias(string Name, string Target)
		{
			return new CNAME()
			{
				Name = Name,
				Type = TYPE.CNAME,
				Class = CLASS.IN,
				Ttl = 3600,
				Name2 = Target
			};
		}

		protected static NS NameServer(string Zone, string Server)
		{
			return new NS()
			{
				Name = Zone,
				Type = TYPE.NS,
				Class = CLASS.IN,
				Ttl = 3600,
				Name2 = Server
			};
		}

		protected static MX MailExchange(string Zone, ushort Preference, string Exchange)
		{
			return new MX()
			{
				Name = Zone,
				Type = TYPE.MX,
				Class = CLASS.IN,
				Ttl = 3600,
				Preference = Preference,
				Exchange = Exchange
			};
		}

		protected static SOA ZoneAuthority(string Zone)
		{
			return new SOA()
			{
				Name = Zone,
				Type = TYPE.SOA,
				Class = CLASS.IN,
				Ttl = 3600,
				MName = "ns1." + Zone,
				RName = "hostmaster." + Zone,
				Serial = 1,
				Refresh = 3600,
				Retry = 600,
				Expire = 86400,
				Minimum = 60
			};
		}

		/// <summary>
		/// A name server for referrals to point to. While it exists, it stands in for the resolver's UDP
		/// client (a private field), and answers the questions sent to its own address in-process: with an
		/// IPv4 address, with no records, with an error, or not at all. It counts them. Questions to other
		/// addresses are sent as usual.
		/// </summary>
		protected sealed class TestNameServer : DnsUdpClient
		{
			private static readonly FieldInfo resolverClient =
				typeof(DnsResolver).GetField("udpClient", BindingFlags.NonPublic | BindingFlags.Static) ??
				throw new MissingFieldException(nameof(DnsResolver), "udpClient");

			private readonly IPEndPoint endpoint;
			private readonly RCode? code;
			private readonly IPAddress answer;
			private readonly DnsUdpClient replaced;
			private int nrQueries = 0;

			/// <summary>
			/// Answers with an A record, or, if <paramref name="Answer"/> is null, not at all.
			/// </summary>
			public TestNameServer(string Ip, string Answer)
				: this(Ip, Answer is null ? (RCode?)null : RCode.NoError, Answer)
			{
			}

			/// <summary>
			/// Answers with no records, and the code given: <see cref="RCode.NoError"/> says that the name
			/// exists, but has no records of the type asked for (NODATA).
			/// </summary>
			public TestNameServer(string Ip, RCode Code)
				: this(Ip, Code, null)
			{
			}

			private TestNameServer(string Ip, RCode? Code, string Answer)
				: base()
			{
				this.endpoint = new IPEndPoint(IPAddress.Parse(Ip), DnsResolver.DefaultDnsPort);
				this.code = Code;
				this.answer = Answer is null ? null : IPAddress.Parse(Answer);
				this.replaced = (DnsUdpClient)resolverClient.GetValue(null);

				resolverClient.SetValue(null, this);
			}

			public int NrQueries => Volatile.Read(ref this.nrQueries);

			protected override Task SendAsync(bool ConstantBuffer, byte[] Message, IPEndPoint Destination)
			{
				if (!this.endpoint.Equals(Destination))
					return base.SendAsync(ConstantBuffer, Message, Destination);

				Interlocked.Increment(ref this.nrQueries);

				if (this.code.HasValue)
				{
					DnsMessage Response = new(Respond(Message, this.code.Value, this.answer));
					_ = Task.Run(() => this.ProcessIncomingMessage(Response));  // Arrives afterwards, as over a network.
				}

				return Task.CompletedTask;
			}

			public override void Dispose()
			{
				resolverClient.SetValue(null, this.replaced);
				base.Dispose();
			}

			// The query's header and question, made into an authoritative response with the code given, and
			// an A record as its answer, if one is given.
			private static byte[] Respond(byte[] Query, RCode Code, IPAddress Answer)
			{
				int QuestionEnd = 12;

				while (Query[QuestionEnd] != 0)
					QuestionEnd += Query[QuestionEnd] + 1;

				QuestionEnd += 5;   // The root label, the type and the class.

				using MemoryStream Response = new();

				Response.Write(Query, 0, 2);                                            // ID
				Response.Write([(byte)(0x84 | (Query[2] & 0x01)), (byte)Code]);         // Authoritative response, and its code.
				Response.Write([0, 1, 0, (byte)(Answer is null ? 0 : 1), 0, 0, 0, 0]);  // One question, and the answers.
				Response.Write(Query, 12, QuestionEnd - 12);                            // The question.

				if (!(Answer is null))
				{
					Response.Write([0xc0, 12, 0, 1, 0, 1, 0, 0, 0, 60, 0, 4]);  // The question's name, A, IN, 60 s, 4 bytes.
					Response.Write(Answer.GetAddressBytes());
				}

				return Response.ToArray();
			}
		}
	}
}
