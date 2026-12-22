using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.DNS.Communication;
using Waher.Networking.DNS.Enumerations;
using Waher.Networking.DNS.ResourceRecords;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Runtime.Profiling;

namespace Waher.Networking.DNS
{
	/// <summary>
	/// DNS resolver, as defined in:
	/// 
	/// RFC 1034: https://tools.ietf.org/html/rfc1034: DOMAIN NAMES - CONCEPTS AND FACILITIES
	/// RFC 1035: https://tools.ietf.org/html/rfc1035: DOMAIN NAMES - IMPLEMENTATION AND SPECIFICATION
	/// RFC 2782: https://tools.ietf.org/html/rfc2782: A DNS RR for specifying the location of services (DNS SRV)
	/// RFC 3225: https://tools.ietf.org/html/rfc3225: Indicating Resolver Support of DNSSEC
	/// RFC 3596: https://tools.ietf.org/html/rfc3596: DNS Extensions to Support IP Version 6
	/// RFC 4034: https://tools.ietf.org/html/rfc4034: Resource Records for the DNS Security Extensions
	/// RFC 4035: https://tools.ietf.org/html/rfc4035: Protocol Modifications for the DNS Security Extensions
	/// RFC 5321: https://tools.ietf.org/html/rfc5321: Simple Mail Transfer Protocol (section 5.1: Locating the Target Host)
	/// RFC 5782: https://tools.ietf.org/html/rfc5782: DNS Blacklists and Whitelists
	/// RFC 6698: https://tools.ietf.org/html/rfc6698: The DNS-Based Authentication of Named Entities (DANE) Transport Layer Security (TLS) Protocol: TLSA
	/// RFC 6891: https://tools.ietf.org/html/rfc6891: Extension Mechanisms for DNS (EDNS(0))
	/// RFC 7208: https://tools.ietf.org/html/rfc7208: Sender Policy Framework (SPF) for Authorizing Use of Domains in Email, Version 1
	/// RFC 8484: https://tools.ietf.org/html/rfc8484: DNS Queries over HTTPS (DoH)
	/// </summary>
	public static class DnsResolver
	{
		/// <summary>
		/// 53
		/// </summary>
		public const int DefaultDnsPort = 53;

		private static readonly Regex arpanetHostName = new Regex(@"^[a-zA-Z]([a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?([.][a-zA-Z]([a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$", RegexOptions.Compiled | RegexOptions.Singleline);
		private static readonly object synchObject = new object();
		private static readonly Random rnd = new Random();
		private static ushort nextId = 0;
		private static DnsHttpsClient httpsClient = null;
		private static DnsUdpClient udpClient = null;
		private static bool networkChanged = false;
		private static int nestingDepth = 0;

		// Limits for one resolution, including the look-ups of name server addresses it starts when it
		// follows referrals. Without them, a referral cycle recurses, or loops, without end.
		private const int MaxReferralDepth = 7;             // Nested name server address look-ups (as in BIND).
		private const int MaxQueriesPerResolution = 32;     // Queries in total, answered from the cache or not.

		private class QueryBudget
		{
			public int QueriesLeft = MaxQueriesPerResolution;
		}

		// Why a resolution found no answer.
		private class ResolutionStatus
		{
			// A server answered that the name exists, but has no records of the type asked for (NODATA,
			// RFC 2308, section 2.2). Not set if the name does not exist, or the look-up failed.
			public bool NoData = false;
		}

		static DnsResolver()
		{
			try
			{
				NetworkChange.NetworkAddressChanged += (Sender, e) => networkChanged = true;
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// URI used in DNS over HTTPS (DoH) requests. Setting the property to null disables DNS over HTTPS (DoH).
		/// </summary>
		public static Uri DnsOverHttpsUri
		{
			get => httpsClient?.Uri;
			set
			{
				if (value is null)
				{
					httpsClient?.Dispose();
					httpsClient = null;
				}
				else if (httpsClient is null)
					httpsClient = new DnsHttpsClient(value);
				else
					httpsClient.Uri = value;
			}
		}

		/// <summary>
		/// Available DNS Server Addresses.
		/// </summary>
		public static IPAddress[] DnsServerAddresses
		{
			get
			{
				List<IPAddress> Addresses = new List<IPAddress>();

				NetworkInterface[] Interfaces = NetworkInterface.GetAllNetworkInterfaces();
				foreach (NetworkInterface Interface in Interfaces)
				{
					if (Interface.OperationalStatus == OperationalStatus.Up)
					{
						foreach (IPAddress Address in Interface.GetIPProperties().DnsAddresses)
						{
							if (!Addresses.Contains(Address))
								Addresses.Add(Address);
						}
					}
				}

				return Addresses.ToArray();
			}
		}

		/// <summary>
		/// Checks if a host name is a valid ARPHANET host name.
		/// </summary>
		/// <param name="HostName">Host Name</param>
		/// <returns>If <paramref name="HostName"/> is a valid ARPHANET host name.</returns>
		public static bool IsValidArpanetHostName(string HostName)
		{
			if (HostName.Length > 255)
				return false;

			Match M;

			lock (arpanetHostName)
			{
				M = arpanetHostName.Match(HostName);
			}

			return (M.Success && M.Index == 0 && M.Length == HostName.Length);
		}

		/// <summary>
		/// Next Message ID
		/// </summary>
		internal static ushort NextID
		{
			get
			{
				lock (synchObject)
				{
					return nextId++;
				}
			}
		}

		/// <summary>
		/// Resolves a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static Task<ResourceRecord[]> Resolve(string Name, QTYPE TYPE, QCLASS CLASS)
		{
			return Resolve(Name, TYPE, null, CLASS, null);
		}

		/// <summary>
		/// Resolves a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static Task<ResourceRecord[]> Resolve(string Name, QTYPE TYPE, QCLASS CLASS, ProfilerThread Thread)
		{
			return Resolve(Name, TYPE, null, CLASS, Thread);
		}

		/// <summary>
		/// Resolves a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="ExceptionType">If no answer of type <paramref name="TYPE"/> is found, records of this type can also be accepted.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static Task<ResourceRecord[]> Resolve(string Name, QTYPE TYPE, TYPE? ExceptionType, QCLASS CLASS)
		{
			return Resolve(Name, TYPE, ExceptionType, CLASS, null);
		}

		/// <summary>
		/// Resolves a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="ExceptionType">If no answer of type <paramref name="TYPE"/> is found, records of this type can also be accepted.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<ResourceRecord[]> Resolve(string Name, QTYPE TYPE, TYPE? ExceptionType, QCLASS CLASS, ProfilerThread Thread)
		{
			return Resolve(Name, TYPE, ExceptionType, CLASS, Thread, 0, new QueryBudget());
		}

		private static async Task<ResourceRecord[]> Resolve(string Name, QTYPE TYPE, TYPE? ExceptionType, QCLASS CLASS, ProfilerThread Thread,
			int Depth, QueryBudget Budget)
		{
			ResourceRecord[] Result = await TryResolve(Name, TYPE, ExceptionType, CLASS, Thread, Depth, Budget)
				?? throw UnableToResolve(Name, TYPE, CLASS);

			return Result;
		}

		private static GenericException UnableToResolve(string Name, QTYPE TYPE, QCLASS CLASS)
		{
			return new GenericException("Unable to resolve DNS query: " + Name,
				null, Name, null, null, null, null, null,
				new KeyValuePair<string, object>("Name", Name),
				new KeyValuePair<string, object>("TYPE", TYPE),
				new KeyValuePair<string, object>("CLASS", CLASS));
		}

		/// <summary>
		/// Tries to resolve a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<ResourceRecord[]> TryResolve(string Name, QTYPE TYPE, QCLASS CLASS)
		{
			return TryResolve(Name, TYPE, null, CLASS, null);
		}

		/// <summary>
		/// Tries to resolve a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<ResourceRecord[]> TryResolve(string Name, QTYPE TYPE, QCLASS CLASS, ProfilerThread Thread)
		{
			return TryResolve(Name, TYPE, null, CLASS, Thread);
		}

		/// <summary>
		/// Tries to resolve a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="ExceptionType">If no answer of type <paramref name="TYPE"/> is found, records of this type can also be accepted.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<ResourceRecord[]> TryResolve(string Name, QTYPE TYPE, TYPE? ExceptionType, QCLASS CLASS)
		{
			return TryResolve(Name, TYPE, ExceptionType, CLASS, null);
		}

		/// <summary>
		/// Tries to resolve a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="ExceptionType">If no answer of type <paramref name="TYPE"/> is found, records of this type can also be accepted.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<ResourceRecord[]> TryResolve(string Name, QTYPE TYPE, TYPE? ExceptionType, QCLASS CLASS, ProfilerThread Thread)
		{
			return TryResolve(Name, TYPE, ExceptionType, CLASS, Thread, 0, new QueryBudget());
		}

		// Depth: how many name server address look-ups this resolution is nested in.
		// Budget: queries left for the whole resolution, shared with the look-ups nested in it.
		// Status: if given, it tells why the resolution found no answer. It is not shared with nested look-ups.
		private static async Task<ResourceRecord[]> TryResolve(string Name, QTYPE TYPE, TYPE? ExceptionType, QCLASS CLASS, ProfilerThread Thread,
			int Depth, QueryBudget Budget, ResolutionStatus Status = null)
		{
			if (Depth > MaxReferralDepth)
				return null;

			LinkedList<KeyValuePair<string, IPEndPoint>> Backup = null;
			TYPE? ExpectedType;
			IPEndPoint Destination = null;
			int Timeout = 5000;     // Local timeout

			if (Enum.TryParse(TYPE.ToString(), out TYPE T))
				ExpectedType = T;
			else
				ExpectedType = null;

			Thread?.NewState("Client");

			lock (synchObject)
			{
				if (nestingDepth == 0 && networkChanged)
				{
					networkChanged = false;
					udpClient?.Dispose();
					udpClient = null;
				}

				if (udpClient is null)
					udpClient = new DnsUdpClient();

				nestingDepth++;
			}

			try
			{
				while (true)
				{
					if (--Budget.QueriesLeft < 0)
						return null;

					Thread?.NewState("Query");

					DnsResponse Response = await TryQuery(Name, TYPE, CLASS, Timeout, Destination, false, false, Thread);
					string CName = null;

					if (Response is null)
					{
						Destination = await NextDestination(Backup, Depth, Budget);
						if (Destination is null)
							return null;

						continue;   // Check an alternative
					}

					if (!(Response.Answer is null))
					{
						if (!ExpectedType.HasValue)
							return Response.Answer;

						foreach (ResourceRecord RR in Response.Answer)
						{
							if (RR.Type == ExpectedType.Value)
								return Response.Answer;

							if (CName is null && RR.Type == Enumerations.TYPE.CNAME && RR is CNAME CNAME)
								CName = CNAME.Name2;
						}

						if (ExceptionType.HasValue)
						{
							foreach (ResourceRecord RR in Response.Answer)
							{
								if (RR.Type == ExceptionType.Value)
									return Response.Answer;
							}
						}

						if (!(CName is null))
						{
							Name = CName;
							Backup = null;
							Destination = null;     // The new name is looked up from the start: the cache, then the default server.

							if (!(Status is null))
								Status.NoData = false;  // Only what is found out about the new name counts.

							continue;
						}
					}

					if (IsReferral(Response))
					{
						foreach (ResourceRecord RR in Response.Authority)
						{
							if (RR is NS NS)
							{
								string Authority = NS.Name2;
								IPAddress AuthorityAddress = FindGlue(Response.Additional, Authority);

								if (Backup is null)
									Backup = new LinkedList<KeyValuePair<string, IPEndPoint>>();

								if (AuthorityAddress is null)
									Backup.AddLast(new KeyValuePair<string, IPEndPoint>(Authority, null));
								else
									Backup.AddLast(new KeyValuePair<string, IPEndPoint>(null, new IPEndPoint(AuthorityAddress, DefaultDnsPort)));
							}
						}
					}
					else if (!(Status is null))
						Status.NoData = true;   // An answer (no error) without the records asked for, and without name servers to ask instead.

					Destination = await NextDestination(Backup, Depth, Budget);
					if (Destination is null)
						return null;

					Timeout = 5000;
				}
			}
			catch (Exception)
			{
				return null;
			}
			finally
			{
				lock (synchObject)
				{
					nestingDepth--;
				}
			}
		}

		/// <summary>
		/// Queries a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static Task<DnsResponse> Query(string Name, QTYPE TYPE, QCLASS CLASS)
		{
			return Query(Name, TYPE, CLASS, null);
		}

		/// <summary>
		/// Queries a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static Task<DnsResponse> Query(string Name, QTYPE TYPE, QCLASS CLASS, ProfilerThread Thread)
		{
			return Query(Name, TYPE, CLASS, false, Thread);
		}

		/// <summary>
		/// Queries a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="DnsSecOk">If DNSSEC records (signatures) are wanted in the response, and the default DNS
		/// server is asked to report if it validated the response. See <see cref="DnsResponse.AuthenticData"/>.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static Task<DnsResponse> Query(string Name, QTYPE TYPE, QCLASS CLASS, bool DnsSecOk)
		{
			return Query(Name, TYPE, CLASS, DnsSecOk, null);
		}

		/// <summary>
		/// Queries a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="DnsSecOk">If DNSSEC records (signatures) are wanted in the response, and the default DNS
		/// server is asked to report if it validated the response. See <see cref="DnsResponse.AuthenticData"/>.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query</returns>
		/// <exception cref="IOException">If the domain name could not be resolved for the TYPE and CLASS provided.</exception>
		public static async Task<DnsResponse> Query(string Name, QTYPE TYPE, QCLASS CLASS, bool DnsSecOk, ProfilerThread Thread)
		{
			DnsResponse Result = await TryQuery(Name, TYPE, CLASS, DnsSecOk, Thread)
				?? throw new GenericException("Domain name not found: " + Name,
				null, Name, null, null, null, null, null,
				new KeyValuePair<string, object>("Name", Name),
				new KeyValuePair<string, object>("TYPE", TYPE),
				new KeyValuePair<string, object>("CLASS", CLASS));

			return Result;
		}

		/// <summary>
		/// Tries to query a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<DnsResponse> TryQuery(string Name, QTYPE TYPE, QCLASS CLASS)
		{
			return TryQuery(Name, TYPE, CLASS, null);
		}

		/// <summary>
		/// Tries to query a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<DnsResponse> TryQuery(string Name, QTYPE TYPE, QCLASS CLASS, ProfilerThread Thread)
		{
			return TryQuery(Name, TYPE, CLASS, false, Thread);
		}

		/// <summary>
		/// Tries to query a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="DnsSecOk">If DNSSEC records (signatures) are wanted in the response, and the default DNS
		/// server is asked to report if it validated the response. See <see cref="DnsResponse.AuthenticData"/>.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<DnsResponse> TryQuery(string Name, QTYPE TYPE, QCLASS CLASS, bool DnsSecOk)
		{
			return TryQuery(Name, TYPE, CLASS, DnsSecOk, null);
		}

		/// <summary>
		/// Tries to query a DNS name.
		/// </summary>
		/// <param name="Name">Domain Name to resolve</param>
		/// <param name="TYPE">Resource Record Type of interest.</param>
		/// <param name="CLASS">Resource Record Class of interest.</param>
		/// <param name="DnsSecOk">If DNSSEC records (signatures) are wanted in the response, and the default DNS
		/// server is asked to report if it validated the response. See <see cref="DnsResponse.AuthenticData"/>.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Answer to the query, if able, null otherwise.</returns>
		public static Task<DnsResponse> TryQuery(string Name, QTYPE TYPE, QCLASS CLASS, bool DnsSecOk, ProfilerThread Thread)
		{
			lock (synchObject)
			{
				if (nestingDepth == 0 && networkChanged)
				{
					networkChanged = false;
					udpClient?.Dispose();
					udpClient = null;
				}

				if (udpClient is null)
					udpClient = new DnsUdpClient();

				nestingDepth++;
			}

			try
			{
				return TryQuery(Name, TYPE, CLASS, 2000, null, true, DnsSecOk, Thread);
			}
			finally
			{
				lock (synchObject)
				{
					nestingDepth--;
				}
			}
		}

		private static async Task<DnsResponse> TryQuery(string Name, QTYPE TYPE, QCLASS CLASS, int Timeout, IPEndPoint Destination,
			bool ReturnRaw, bool DnsSecOk, ProfilerThread Thread)
		{
			DnsResponse Response;
			DnsMessage Message;

			// A question to a given name server, when following a referral, needs that server's response, not
			// what the cache holds for the question: that may be the referral itself.
			if (Database.HasProvider && Destination is null)
			{
				try
				{
					Thread?.NewState("Search");

					Response = await Database.FindFirstDeleteRest<DnsResponse>(QuestionFilter(Name, TYPE, CLASS));

					if (!(Response is null) && (Response.Expires <= DateTime.Now || Response.Raw is null))
					{
						await Database.Delete(Response);
						Response = null;
					}
					else if (!(Response is null) && DnsSecOk && !Response.DnsSecOk)
						Response = null;    // Asked without DNSSEC: no signatures, and not validated. Replaced below.
				}
				catch (Exception ex)
				{
					Thread?.Exception(ex);

					// Some inconsistency in database. Clear collection to get fresh set of DNS entries.
					await Database.Clear("DnsCache");
					Response = null;
				}
			}
			else
				Response = null;

			if (Response is null)
			{
				bool Save = true;
				DnsClient Client;

				if (Destination is null)
				{
					Client = httpsClient;
					if (Client is null)
					{
						Client = udpClient;
						Thread?.NewState("UDP");
					}
					else
						Thread?.NewState("HTTPS");
				}
				else
				{
					Client = udpClient;
					Thread?.NewState("UDP");
				}

				Client.Thread = Thread;

				try
				{
					Message = await Client.SendRequestAsync(OpCode.Query, true, DnsSecOk, new Question[]
					{
						new Question(Name, TYPE, CLASS)
					}, Destination, Timeout);

					switch (Message.RCode)
					{
						case RCode.NXDomain:
							if (ReturnRaw)
								Save = false;
							else
								return null;
							break;
					}
				}
				catch (TimeoutException ex)
				{
					Thread?.Exception(ex);
					Message = null;
				}
				finally
				{
					Client.Thread = null;
				}

				if (Message is null || Message.RCode != RCode.NoError)
				{
					if (ReturnRaw)
						Save = false;
					else
						return null;
				}

				uint Ttl = 60 * 60 * 24 * 30;       // Maximum TTL = 30 days

				Response = new DnsResponse()
				{
					Name = Name,
					Type = TYPE,
					Class = CLASS,
					Answer = CheckTtl(ref Ttl, Message?.Answer),
					Authority = CheckTtl(ref Ttl, Message?.Authority),
					Additional = CheckTtl(ref Ttl, Message?.Additional),
					Raw = Message?.Binary,
					Expires = DateTime.Now.AddSeconds(Ttl),
					DnsSecOk = DnsSecOk,

					// Only the default server is trusted to validate. Any server can set the flag, such as an
					// authoritative server met when following a referral. A truncated response may lack records.
					AuthenticData = Destination is null && !(Message is null) && Message.AuthenticData && !Message.Truncation
				};

				if (Save && Database.HasProvider)
				{
					Thread?.NewState("Store");
					try
					{
						// The response replaces what is stored for the question, such as the referral that led to it.
						await Database.FindDelete<DnsResponse>(QuestionFilter(Name, TYPE, CLASS));
						await Database.Insert(Response);
					}
					catch (Exception ex)
					{
						Log.Exception(ex);
					}
				}
			}

			return Response;
		}

		private static async Task<IPEndPoint> NextDestination(LinkedList<KeyValuePair<string, IPEndPoint>> Backup, int Depth, QueryBudget Budget)
		{
			IPEndPoint Destination = null;

			while (Destination is null && !(Backup?.First is null))
			{
				KeyValuePair<string, IPEndPoint> P = Backup.First.Value;
				Backup.RemoveFirst();

				Destination = P.Value;

				if (Destination is null)
				{
					IPAddress[] Addresses;

					try
					{
						Addresses = await LookupIP4Addresses(P.Key, true, Depth + 1, Budget);
					}
					catch (Exception)
					{
						Addresses = null;
					}

					if (Addresses is null || Addresses.Length == 0)
					{
						try
						{
							Addresses = await LookupIP6Addresses(P.Key, true, Depth + 1, Budget);
						}
						catch (Exception)
						{
							Addresses = null;
						}
					}

					if (!(Addresses is null))
					{
						foreach (IPAddress Address in Addresses)
						{
							IPEndPoint EP = new IPEndPoint(Address, DefaultDnsPort);

							if (Destination is null)
								Destination = EP;
							else
							{
								if (Backup is null)
									Backup = new LinkedList<KeyValuePair<string, IPEndPoint>>();

								Backup.AddLast(new KeyValuePair<string, IPEndPoint>(null, EP));
							}
						}
					}
				}
			}

			return Destination;
		}

		private static Filter QuestionFilter(string Name, QTYPE TYPE, QCLASS CLASS)
		{
			return new FilterAnd(
				new FilterFieldEqualTo("Name", Name),
				new FilterFieldEqualTo("Type", TYPE),
				new FilterFieldEqualTo("Class", CLASS));
		}

		// A referral has no answer, and names the name servers to ask instead. A negative answer (NODATA)
		// has no answer either, but has an SOA record in its authority section (RFC 2308, section 2.2).
		private static bool IsReferral(DnsResponse Response)
		{
			if ((Response.Answer?.Length ?? 0) > 0 || Response.Authority is null)
				return false;

			bool NameServers = false;

			foreach (ResourceRecord RR in Response.Authority)
			{
				if (RR is SOA)
					return false;

				if (RR is NS)
					NameServers = true;
			}

			return NameServers;
		}

		// The address of a name server, if the referral gives it in its additional section (glue). IPv4 comes
		// first, as when the resolver looks the address up itself.
		private static IPAddress FindGlue(ResourceRecord[] Additional, string NameServer)
		{
			IPAddress IPv6 = null;

			if (!(Additional is null))
			{
				foreach (ResourceRecord RR in Additional)
				{
					if (!string.Equals(RR.Name, NameServer, StringComparison.OrdinalIgnoreCase))
						continue;

					if (RR is A A)
						return A.Address;

					if (IPv6 is null && RR is AAAA AAAA)
						IPv6 = AAAA.Address;
				}
			}

			return IPv6;
		}

		private static ResourceRecord[] CheckTtl(ref uint Ttl, ResourceRecord[] Records)
		{
			if (!(Records is null))
			{
				foreach (ResourceRecord RR in Records)
				{
					if (RR.Ttl < Ttl)
						Ttl = RR.Ttl;
				}
			}

			return Records;
		}

		/// <summary>
		/// Looks up the IPv4 addresses related to a given domain name.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <returns>IPv4 address found related to the domain name.</returns>
		/// <exception cref="ArgumentException">If the name does not exist.</exception>
		/// <exception cref="IOException">If the name could not be resolved.</exception>
		public static Task<IPAddress[]> LookupIP4Addresses(string DomainName)
		{
			return LookupIP4Addresses(DomainName, false, 0, new QueryBudget());
		}

		/// <summary>
		/// Tries to look up the IPv4 addresses related to a given domain name.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <returns>IPv4 address found related to the domain name, or null if not found.</returns>
		public static Task<IPAddress[]> TryLookupIP4Addresses(string DomainName)
		{
			return LookupIP4Addresses(DomainName, true, 0, new QueryBudget());
		}

		private static async Task<IPAddress[]> LookupIP4Addresses(string DomainName, bool Try, int Depth, QueryBudget Budget)
		{
			ResourceRecord[] Records;

			if (Try)
			{
				Records = await TryResolve(DomainName, QTYPE.A, null, QCLASS.IN, null, Depth, Budget);
				if (Records is null)
					return null;
			}
			else
				Records = await Resolve(DomainName, QTYPE.A, null, QCLASS.IN, null, Depth, Budget);

			List<IPAddress> Result = new List<IPAddress>();

			foreach (ResourceRecord RR in Records)
			{
				if (RR is A A)
					Result.Add(A.Address);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Looks up the IPv6 addresses related to a given domain name.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <returns>IPv6 address found related to the domain name.</returns>
		/// <exception cref="ArgumentException">If the name does not exist.</exception>
		/// <exception cref="IOException">If the name could not be resolved.</exception>
		public static Task<IPAddress[]> LookupIP6Addresses(string DomainName)
		{
			return LookupIP6Addresses(DomainName, false, 0, new QueryBudget());
		}

		/// <summary>
		/// Tries to look up the IPv6 addresses related to a given domain name.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <returns>IPv6 address found related to the domain name, or null if not found.</returns>
		public static Task<IPAddress[]> TryLookupIP6Addresses(string DomainName)
		{
			return LookupIP6Addresses(DomainName, true, 0, new QueryBudget());
		}

		private static async Task<IPAddress[]> LookupIP6Addresses(string DomainName, bool Try, int Depth, QueryBudget Budget)
		{
			ResourceRecord[] Records;

			if (Try)
			{
				Records = await TryResolve(DomainName, QTYPE.AAAA, null, QCLASS.IN, null, Depth, Budget);
				if (Records is null)
					return null;
			}
			else
				Records = await Resolve(DomainName, QTYPE.AAAA, null, QCLASS.IN, null, Depth, Budget);

			List<IPAddress> Result = new List<IPAddress>();

			foreach (ResourceRecord RR in Records)
			{
				if (RR is AAAA AAAA)
					Result.Add(AAAA.Address);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Looks up the Mail Exchanges related to a given domain name. If the domain has no MX records, but
		/// has an address, the domain itself is returned: mail to it goes to that address (implicit MX,
		/// RFC 5321, section 5.1).
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <returns>Mail Exchanges found related to the domain name, most preferred first.</returns>
		/// <exception cref="ArgumentException">If the name does not exist.</exception>
		/// <exception cref="IOException">If the name could not be resolved.</exception>
		public static Task<string[]> LookupMailExchange(string DomainName)
		{
			return LookupMailExchange(DomainName, true, false);
		}

		/// <summary>
		/// Looks up the Mail Exchanges related to a given domain name.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ImplicitMx">If the domain itself is returned when it has no MX records, but has an
		/// address: mail to it goes to that address (implicit MX, RFC 5321, section 5.1). The mx mechanism
		/// of SPF does without it (RFC 7208, section 5.4).</param>
		/// <returns>Mail Exchanges found related to the domain name, most preferred first.</returns>
		/// <exception cref="ArgumentException">If the name does not exist.</exception>
		/// <exception cref="IOException">If the name could not be resolved.</exception>
		public static Task<string[]> LookupMailExchange(string DomainName, bool ImplicitMx)
		{
			return LookupMailExchange(DomainName, ImplicitMx, false);
		}

		/// <summary>
		/// Tries to look up the Mail Exchanges related to a given domain name. If the domain has no MX records,
		/// but has an address, the domain itself is returned: mail to it goes to that address (implicit MX,
		/// RFC 5321, section 5.1).
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <returns>Mail Exchanges found related to the domain name, most preferred first, or null if not found.</returns>
		public static Task<string[]> TryLookupMailExchange(string DomainName)
		{
			return LookupMailExchange(DomainName, true, true);
		}

		/// <summary>
		/// Tries to look up the Mail Exchanges related to a given domain name.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ImplicitMx">If the domain itself is returned when it has no MX records, but has an
		/// address: mail to it goes to that address (implicit MX, RFC 5321, section 5.1). The mx mechanism
		/// of SPF does without it (RFC 7208, section 5.4).</param>
		/// <returns>Mail Exchanges found related to the domain name, most preferred first, or null if not found.</returns>
		public static Task<string[]> TryLookupMailExchange(string DomainName, bool ImplicitMx)
		{
			return LookupMailExchange(DomainName, ImplicitMx, true);
		}

		private static async Task<string[]> LookupMailExchange(string DomainName, bool ImplicitMx, bool Try)
		{
			ResolutionStatus Status = new ResolutionStatus();
			ResourceRecord[] RRs = await TryResolve(DomainName, QTYPE.MX, null, QCLASS.IN, null, 0, new QueryBudget(), Status);

			if (RRs is null)
			{
				// Only if the domain exists and has no MX records. Not if the look-up failed: the domain may
				// have MX records that could not be fetched.

				if (ImplicitMx && Status.NoData && await HasAddress(DomainName))
					return new string[] { DomainName };

				if (Try)
					return null;
				else
					throw UnableToResolve(DomainName, QTYPE.MX, QCLASS.IN);
			}

			// Most preferred first: the lowest preference value. Mail exchanges with the same preference come
			// in random order, to spread the load among them (RFC 5321, section 5.1).

			List<KeyValuePair<MX, int>> Records = new List<KeyValuePair<MX, int>>();

			lock (rnd)
			{
				foreach (ResourceRecord RR in RRs)
				{
					if (RR is MX MX)
						Records.Add(new KeyValuePair<MX, int>(MX, rnd.Next()));
				}
			}

			Records.Sort((r1, r2) =>
			{
				int d = r1.Key.Preference - r2.Key.Preference;
				return d != 0 ? d : r1.Value.CompareTo(r2.Value);
			});

			int i, c = Records.Count;
			string[] Result = new string[c];

			for (i = 0; i < c; i++)
				Result[i] = Records[i].Key.Exchange;

			return Result;
		}

		private static async Task<bool> HasAddress(string DomainName)
		{
			IPAddress[] Addresses = await TryLookupIP4Addresses(DomainName);

			if ((Addresses?.Length ?? 0) == 0)
				Addresses = await TryLookupIP6Addresses(DomainName);

			return (Addresses?.Length ?? 0) > 0;
		}

		/// <summary>
		/// Converts an IP Address to a domain name for reverse IP lookup, or DNSBL lookup.
		/// </summary>
		/// <param name="Address">IP Address</param>
		/// <param name="IP4DomainName">IP4 Domain Name</param>
		/// <param name="IP6DomainName">IP6 Domain Name</param>
		/// <returns>Domain Name representing IP address.</returns>
		/// <exception cref="ArgumentOutOfRangeException">If Address Type does not have a corresponding domain name.</exception>
		public static string AddressToName(IPAddress Address, string IP4DomainName, string IP6DomainName)
		{
			byte[] Bin = Address.GetAddressBytes();

			switch (Bin.Length)
			{
				case 4:
					if (string.IsNullOrEmpty(IP4DomainName))
						throw new ArgumentOutOfRangeException("IPv4 addresses not supported.");

					StringBuilder sb = new StringBuilder();
					int i;

					for (i = 3; i >= 0; i--)
					{
						sb.Append(Bin[i].ToString());
						sb.Append('.');
					}

					sb.Append(IP4DomainName);

					return sb.ToString();

				case 16:
					if (string.IsNullOrEmpty(IP6DomainName))
						throw new ArgumentOutOfRangeException("IPv6 addresses not supported.");

					byte b, b2;

					sb = new StringBuilder();

					for (i = 15; i >= 0; i--)
					{
						b = Bin[i];
						b2 = (byte)(b & 15);
						if (b2 < 10)
							sb.Append((char)('0' + b2));
						else
							sb.Append((char)('A' + b2 - 10));

						sb.Append('.');

						b2 = (byte)(b >> 4);
						if (b2 < 10)
							sb.Append((char)('0' + b2));
						else
							sb.Append((char)('A' + b2 - 10));

						sb.Append('.');
					}

					sb.Append(IP6DomainName);

					return sb.ToString();

				default:
					throw new ArgumentOutOfRangeException("Unrecognized IP address.", nameof(Address));
			}
		}

		/// <summary>
		/// Looks up the domain name pointing to a specific IP address.
		/// 
		/// Note: The response is not necessarily unique or authoritative.
		/// </summary>
		/// <param name="Address">IP Address</param>
		/// <returns>Domain Name pointing to the address</returns>
		public static Task<string[]> LookupDomainName(IPAddress Address)
		{
			return LookupDomainName(Address, false);
		}

		/// <summary>
		/// Tries to look up the domain name pointing to a specific IP address.
		/// 
		/// Note: The response is not necessarily unique or authoritative.
		/// </summary>
		/// <param name="Address">IP Address</param>
		/// <returns>Domain Name pointing to the address, or null if not found.</returns>
		public static Task<string[]> TryLookupDomainName(IPAddress Address)
		{
			return LookupDomainName(Address, true);
		}

		private static async Task<string[]> LookupDomainName(IPAddress Address, bool Try)
		{
			string Name = AddressToName(Address, "IN-ADDR.ARPA", "IP6.ARPA");
			ResourceRecord[] Records;

			if (Try)
			{
				Records = await TryResolve(Name, QTYPE.PTR, QCLASS.IN);
				if (Records is null)
					return null;
			}
			else
				Records = await Resolve(Name, QTYPE.PTR, QCLASS.IN);

			List<string> Result = new List<string>();

			foreach (ResourceRecord RR in Records)
			{
				if (RR is PTR PTR)
					Result.Add(PTR.Name2);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Looks up text (TXT) records for a name.
		/// </summary>
		/// <param name="Name">Domain name.</param>
		/// <returns>Available text.</returns>
		public static Task<string[]> LookupText(string Name)
		{
			return LookupText(Name, false);
		}

		/// <summary>
		/// Tries to look up text (TXT) records for a name.
		/// </summary>
		/// <param name="Name">Domain name.</param>
		/// <returns>Available text, or null if not found..</returns>
		public static Task<string[]> TryLookupText(string Name)
		{
			return LookupText(Name, true);
		}

		private static async Task<string[]> LookupText(string Name, bool Try)
		{
			ResourceRecord[] Records;

			if (Try)
			{
				Records = await TryResolve(Name, QTYPE.TXT, QCLASS.IN);
				if (Records is null)
					return null;
			}
			else
				Records = await Resolve(Name, QTYPE.TXT, QCLASS.IN);

			List<string> Result = new List<string>();

			foreach (ResourceRecord RR in Records)
			{
				if (RR is TXT TXT)
					Result.AddRange(TXT.Text);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Looks up an IP Address in a DNS Block List.
		/// </summary>
		/// <param name="Address">IP Address</param>
		/// <param name="BlackListDomainName">Black List Domain Name.</param>
		/// <returns>null, if IP Address is NOT on list. Otherwise, it contains the reasons why it is on the list.</returns>
		public static async Task<string[]> LookupBlackList(IPAddress Address, string BlackListDomainName)
		{
			string Name = AddressToName(Address, BlackListDomainName, null);
			ResourceRecord[] As;

			As = await TryResolve(Name, QTYPE.A, QCLASS.IN);
			if (As is null)
				return null;

			List<string> Result = null;

			ResourceRecord[] Records = await TryResolve(Name, QTYPE.TXT, QCLASS.IN);
			if (!(Records is null))
			{
				foreach (ResourceRecord RR in Records)
				{
					if (RR is TXT TXT)
					{
						if (Result is null)
							Result = new List<string>();

						Result.AddRange(TXT.Text);
					}
				}
			}

			if (!(Result is null))
				return Result.ToArray();

			foreach (ResourceRecord RR in As)
			{
				if (RR is A A)
				{
					if (Result is null)
						Result = new List<string>();

					Result.Add(A.Address.ToString());
				}
			}

			return Result?.ToArray();
		}

		/// <summary>
		/// Looks up a service endpoint for a domain. If multiple are available,
		/// an appropriate one is selected as defined by RFC 2782.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ServiceName">Service name.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <returns>Service Endpoint for service.</returns>
		/// <exception cref="IOException">If service endpoint could not be resolved.</exception>
		public static Task<SRV> LookupServiceEndpoint(string DomainName, string ServiceName, string Protocol)
		{
			return LookupServiceEndpoint(DomainName, ServiceName, Protocol, null, false);
		}

		/// <summary>
		/// Looks up a service endpoint for a domain. If multiple are available,
		/// an appropriate one is selected as defined by RFC 2782.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ServiceName">Service name.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Service Endpoint for service.</returns>
		/// <exception cref="IOException">If service endpoint could not be resolved.</exception>
		public static Task<SRV> LookupServiceEndpoint(string DomainName, string ServiceName, string Protocol, ProfilerThread Thread)
		{
			return LookupServiceEndpoint(DomainName, ServiceName, Protocol, Thread, false);
		}

		/// <summary>
		/// Tries to look up a service endpoint for a domain. If multiple are available,
		/// an appropriate one is selected as defined by RFC 2782.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ServiceName">Service name.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <returns>Service Endpoint for service, or null if not found.</returns>
		public static Task<SRV> TryLookupServiceEndpoint(string DomainName, string ServiceName, string Protocol)
		{
			return LookupServiceEndpoint(DomainName, ServiceName, Protocol, null, true);
		}

		/// <summary>
		/// Tries to look up a service endpoint for a domain. If multiple are available,
		/// an appropriate one is selected as defined by RFC 2782.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ServiceName">Service name.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <param name="Thread">Optional profiling thread.</param>
		/// <returns>Service Endpoint for service, or null if not found.</returns>
		public static Task<SRV> TryLookupServiceEndpoint(string DomainName, string ServiceName, string Protocol, ProfilerThread Thread)
		{
			return LookupServiceEndpoint(DomainName, ServiceName, Protocol, Thread, true);
		}

		private static async Task<SRV> LookupServiceEndpoint(string DomainName, string ServiceName, string Protocol, ProfilerThread Thread, bool Try)
		{
			Thread?.NewState("Resolve");

			string Name = "_" + ServiceName + "._" + Protocol.ToLower() + "." + DomainName;
			ResourceRecord[] Records;

			if (Try)
			{
				Records = await TryResolve(Name, QTYPE.SRV, QCLASS.IN, Thread);
				if (Records is null)
					return null;
			}
			else
				Records = await Resolve(Name, QTYPE.SRV, QCLASS.IN, Thread);

			SortedDictionary<ushort, List<SRV>> ServicesByPriority = new SortedDictionary<ushort, List<SRV>>();
			List<SRV> SamePriority;

			foreach (ResourceRecord RR in Records)
			{
				if (RR is SRV SRV)
				{
					if (!ServicesByPriority.TryGetValue(SRV.Priority, out SamePriority))
					{
						SamePriority = new List<SRV>();
						ServicesByPriority[SRV.Priority] = SamePriority;
					}

					SamePriority.Add(SRV);
				}
			}

			Thread?.NewState("Select");

			while (true)
			{
				ushort? FirstKey = null;

				SamePriority = null;
				foreach (KeyValuePair<ushort, List<SRV>> P in ServicesByPriority)
				{
					FirstKey = P.Key;
					SamePriority = P.Value;
					break;
				}

				if (!FirstKey.HasValue)
					throw new IOException("Service Endpoint not found.");

				int TotWeight = 0;
				int i;

				foreach (SRV SRV in SamePriority)
					TotWeight += SRV.Weight;

				SRV Selected = null;

				if (TotWeight > 0)
				{
					lock (rnd)
					{
						i = rnd.Next(TotWeight);
					}

					foreach (SRV SRV in SamePriority)
					{
						if (i < SRV.Weight)
						{
							Selected = SRV;
							SamePriority.Remove(SRV);
							if (SamePriority.Count == 0)
								ServicesByPriority.Remove(FirstKey.Value);
							break;
						}
						else
							i -= SRV.Weight;
					}
				}
				else
				{
					foreach (SRV SRV in SamePriority)
					{
						Selected = SRV;
						SamePriority.Remove(SRV);
						if (SamePriority.Count == 0)
							ServicesByPriority.Remove(FirstKey.Value);
						break;
					}
				}

				// TODO: Check host availability on the given port... If not available, continue with next.

				if (Selected is null)
					ServicesByPriority.Remove(FirstKey.Value);
				else if (Selected.TargetHost != ".")
					return Selected;
			}
		}

		/// <summary>
		/// Looks up a available service endpoints for a domain.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ServiceName">Service name.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <returns>Service Endpoints for service.</returns>
		/// <exception cref="IOException">If service endpoint could not be resolved.</exception>
		public static Task<SRV[]> LookupServiceEndpoints(string DomainName, string ServiceName, string Protocol)
		{
			return LookupServiceEndpoints(DomainName, ServiceName, Protocol, false);
		}

		/// <summary>
		/// Tries to look up available service endpoints for a domain.
		/// </summary>
		/// <param name="DomainName">Domain name.</param>
		/// <param name="ServiceName">Service name.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <returns>Service Endpoints for service, or null if not found.</returns>
		public static Task<SRV[]> TryLookupServiceEndpoints(string DomainName, string ServiceName, string Protocol)
		{
			return LookupServiceEndpoints(DomainName, ServiceName, Protocol, true);
		}

		private static async Task<SRV[]> LookupServiceEndpoints(string DomainName, string ServiceName, string Protocol, bool Try)
		{
			string Name = "_" + ServiceName + "._" + Protocol.ToLower() + "." + DomainName;
			List<SRV> Result = new List<SRV>();

			foreach (ResourceRecord RR in await Resolve(Name, QTYPE.SRV, QCLASS.IN))
			{
				if (RR is SRV SRV)
					Result.Add(SRV);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Looks up the TLSA records of a TLS service, for DANE (RFC 6698, RFC 7671). Only records that the default
		/// DNS server (or the DNS over HTTPS server, if one is used) validated with DNSSEC are returned: records that
		/// are not validated must not be used (RFC 6698, section 4.1). Validation can only be trusted as far as that
		/// server, and the channel to it, can.
		/// </summary>
		/// <param name="HostName">Host name of the server.</param>
		/// <param name="Port">Port number of the service.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <returns>Validated TLSA records. Empty if there are none that can be used: the name has none, or the
		/// response was not validated (the zone is not signed, or the server does not validate).</returns>
		/// <exception cref="IOException">If the look-up failed. The server may have found the records bogus: a
		/// DANE client must then not connect (RFC 7671, section 4).</exception>
		public static async Task<TLSA[]> LookupTlsa(string HostName, int Port, string Protocol)
		{
			return await TryLookupTlsa(HostName, Port, Protocol)
				?? throw new IOException("Unable to look up TLSA records for port " + Port.ToString() + " of " + HostName + ".");
		}

		/// <summary>
		/// Tries to look up the TLSA records of a TLS service, for DANE (RFC 6698, RFC 7671). Only records that the
		/// default DNS server (or the DNS over HTTPS server, if one is used) validated with DNSSEC are returned:
		/// records that are not validated must not be used (RFC 6698, section 4.1). Validation can only be trusted
		/// as far as that server, and the channel to it, can.
		/// </summary>
		/// <param name="HostName">Host name of the server.</param>
		/// <param name="Port">Port number of the service.</param>
		/// <param name="Protocol">Protocol name. Example: "tcp", "udp", etc.</param>
		/// <returns>Validated TLSA records. Empty if there are none that can be used: the name has none, or the
		/// response was not validated (the zone is not signed, or the server does not validate). Null if the look-up
		/// failed. The server may have found the records bogus: a DANE client must then not connect (RFC 7671,
		/// section 4).</returns>
		public static async Task<TLSA[]> TryLookupTlsa(string HostName, int Port, string Protocol)
		{
			string Name = "_" + Port.ToString() + "._" + Protocol.ToLower() + "." + HostName;
			DnsResponse Response;

			try
			{
				Response = await TryQuery(Name, QTYPE.TLSA, QCLASS.IN, true);
			}
			catch (Exception)
			{
				return null;
			}

			if (!IsAnswered(Response))
				return null;

			if (!Response.AuthenticData || Response.Answer is null)
				return Array.Empty<TLSA>();

			List<TLSA> Result = new List<TLSA>();

			foreach (ResourceRecord RR in Response.Answer)
			{
				if (RR is TLSA TLSA)
					Result.Add(TLSA);
			}

			return Result.ToArray();
		}

		// If a server answered the question in full: with records, without them, or saying that the name does not
		// exist. Not if it failed, such as when a validating server finds the records bogus (SERVFAIL), if no
		// response arrived, or if the response was truncated: records may be missing, and are not fetched over TCP.
		private static bool IsAnswered(DnsResponse Response)
		{
			byte[] Raw = Response?.Raw;
			if (Raw is null || Raw.Length < 4)
				return false;

			if ((Raw[2] & 2) != 0)	// TC
				return false;

			RCode Code = (RCode)(Raw[3] & 15);

			return Code == RCode.NoError || Code == RCode.NXDomain;
		}

		/// <summary>
		/// Returns a non-negative random integer that is less than the specified maximum.
		/// </summary>
		/// <param name="MaxValue">The exclusive upper bound of the random number to be generated. maxValue must
		/// be greater than or equal to 0.</param>
		/// <returns>A 32-bit signed integer that is greater than or equal to 0, and less than maxValue;
		/// that is, the range of return values ordinarily includes 0 but not maxValue. However,
		/// if maxValue equals 0, maxValue is returned.</returns>
		/// <exception cref="ArgumentOutOfRangeException">maxValue is less than 0</exception>
		public static int Next(int MaxValue)
		{
			lock (rnd)
			{
				return rnd.Next(MaxValue);
			}
		}

		/// <summary>
		/// Performs a reverse DNS lookup of an IP address.
		/// </summary>
		/// <param name="Address">IP Address</param>
		/// <returns>Names associated with IP Address.</returns>
		public static Task<string[]> ReverseDns(IPAddress Address)
		{
			return ReverseDns(Address, false);
		}

		/// <summary>
		/// Tries to perform a reverse DNS lookup of an IP address.
		/// </summary>
		/// <param name="Address">IP Address</param>
		/// <returns>Names associated with IP Address, or null if not found.</returns>
		public static Task<string[]> TryReverseDns(IPAddress Address)
		{
			return ReverseDns(Address, true);
		}

		private static async Task<string[]> ReverseDns(IPAddress Address, bool Try)
		{
			StringBuilder sb = new StringBuilder();
			byte[] Bytes = Address.GetAddressBytes();
			int i = Bytes.Length;

			if (Address.AddressFamily == AddressFamily.InterNetwork)
			{
				while (i-- > 0)
				{
					sb.Append(Bytes[i].ToString());
					sb.Append('.');
				}

				sb.Append("in-addr.arpa");
			}
			else if (Address.AddressFamily == AddressFamily.InterNetworkV6)
			{
				Address.GetAddressBytes();

				while (i-- > 0)
				{
					byte b = Bytes[i];

					sb.Append((b & 15).ToString("x1"));
					sb.Append('.');

					sb.Append((b >> 4).ToString("x1"));
					sb.Append('.');
				}

				sb.Append("ip6.arpa");
			}
			else
				throw new ArgumentException("Unsupported address family.", nameof(Address));

			ResourceRecord[] Records;
			
			if (Try)
			{
				Records = await TryResolve(sb.ToString(), QTYPE.PTR, QCLASS.IN);
				if (Records is null)
					return null;
			}
			else
				Records = await Resolve(sb.ToString(), QTYPE.PTR, QCLASS.IN);

			List<string> Names = new List<string>();

			foreach (ResourceRecord Rec in Records)
			{
				if (Rec is PTR PtrRecord)
					Names.Add(PtrRecord.Name2);
			}

			return Names.ToArray();
		}

	}
}
