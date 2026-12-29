using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Networking.WHOIS;
using Waher.Persistence;
using Waher.Persistence.Filters;
using Waher.Runtime.Inventory;
using Waher.Runtime.IO;

namespace Waher.Security.LoginMonitor
{
	/// <summary>
	/// Class that monitors login events, and help applications determine malicious intent. 
	/// Register instance of class with <see cref="Log.Register(IEventSink)"/> to activate it.
	/// Call its <see cref="GetEarliestLoginOpportunity(string, string)"/> method to get information about 
	/// when a remote endpoint can login.
	/// 
	/// Stream of events are analyzed, to detect events with Event ID "LoginSuccessful" and "LoginFailure". Individual state objects 
	/// are maintained for each remote endpoint, allowing services to query the LoginAuditor class (using its 
	/// <see cref="GetEarliestLoginOpportunity(string, string)"/> method) about the current state of each remote endpoint trying to login.
	/// </summary>
	public class LoginAuditor : EventSink, ILoginAuditor
	{
		private static LoginAuditor instance = null;

		private readonly Dictionary<string, RemoteEndpoint> states = new Dictionary<string, RemoteEndpoint>();
		private readonly Dictionary<string, RemoteEndpointIntervals> endpointIntervals = new Dictionary<string, RemoteEndpointIntervals>();
		private readonly RemoteEndpointIntervals[] ipRangesIntervals;
		private readonly LoginInterval[] defaultIntervals;
		private readonly int defaultNrIntervals;
		private CaseInsensitiveString domain;

		/// <summary>
		/// Class that monitors login events, and help applications determine malicious intent. 
		/// Register instance of class with <see cref="Log.Register(IEventSink)"/> to activate it.
		/// Call its <see cref="GetEarliestLoginOpportunity(string, string)"/> method to get information about 
		/// when a remote endpoint can login.
		/// 
		/// Stream of events are analyzed, to detect events with Event ID "LoginSuccessful" and "LoginFailure". Individual state objects 
		/// are maintained for each remote endpoint, allowing services to query the LoginAuditor class (using its 
		/// <see cref="GetEarliestLoginOpportunity(string, string)"/> method) about the current state of each remote endpoint trying to login.
		/// </summary>
		/// <param name="ObjectID">Log Object ID</param>
		/// <param name="LoginIntervals">Number of login attempts possible during given time period. Numbers must be positive, and
		/// interval ascending. If continually failing past accepted intervals, remote endpoint will be registered as malicious.</param>
		public LoginAuditor(string ObjectID, params LoginInterval[] LoginIntervals)
			: this(ObjectID, null, LoginIntervals)
		{
		}

		/// <summary>
		/// Class that monitors login events, and help applications determine malicious intent. 
		/// Register instance of class with <see cref="Log.Register(IEventSink)"/> to activate it.
		/// Call its <see cref="GetEarliestLoginOpportunity(string, string)"/> method to get information about 
		/// when a remote endpoint can login.
		/// 
		/// Stream of events are analyzed, to detect events with Event ID "LoginSuccessful" and "LoginFailure". Individual state objects 
		/// are maintained for each remote endpoint, allowing services to query the LoginAuditor class (using its 
		/// <see cref="GetEarliestLoginOpportunity(string, string)"/> method) about the current state of each remote endpoint trying to login.
		/// </summary>
		/// <param name="ObjectID">Log Object ID</param>
		/// <param name="EndpointIntervals">Intervals specific for given endpoints.</param>
		/// <param name="DefaultLoginIntervals">Default number of login attempts possible during given time period. Numbers must be positive, and
		/// interval ascending. If continually failing past accepted intervals, remote endpoint will be registered as malicious.</param>
		public LoginAuditor(string ObjectID, RemoteEndpointIntervals[] EndpointIntervals, params LoginInterval[] DefaultLoginIntervals)
			: base(ObjectID)
		{
			this.defaultIntervals = DefaultLoginIntervals;
			this.defaultNrIntervals = this.defaultIntervals.Length;

			if (EndpointIntervals is null)
				this.ipRangesIntervals = null;
			else
			{
				List<RemoteEndpointIntervals> IpRanges = new List<RemoteEndpointIntervals>();

				foreach (RemoteEndpointIntervals Intervals in EndpointIntervals)
				{
					if (Intervals.IsIpRange)
						IpRanges.Add(Intervals);
					else
						this.endpointIntervals[Intervals.Endpoint] = Intervals;
				}

				this.ipRangesIntervals = IpRanges.ToArray();
			}
		}

		/// <summary>
		/// Main Domain the auditor operates on.
		/// </summary>
		public CaseInsensitiveString Domain
		{
			get => this.domain;
			set => this.domain = value;
		}

		/// <summary>
		/// Queues an event to be output.
		/// </summary>
		/// <param name="Event">Event to queue.</param>
		public override Task Queue(Event Event)
		{
			switch (Event.EventId)
			{
				case "LoginFailure":
					string Protocol = this.FindProtocol(Event);
					string Message;

					if (Protocol.StartsWith("TLS"))
						Message = "Repeatedly failing TLS handshakes.";
					else
						Message = "Repeatedly failing login attempts.";

					if (this.TryFindResource(Event, out string Resource))
					{
						return this.ProcessLoginFailure(Event.Actor, Protocol, 
							Event.Timestamp, Message, Resource);
					}
					else
					{
						return this.ProcessLoginFailure(Event.Actor, Protocol,
							Event.Timestamp, Message);
					}

				case "LoginSuccessful":
					return this.ProcessLoginSuccessful(Event.Actor, this.FindProtocol(Event));

				default:
					return Task.CompletedTask;
			}
		}

		private string FindProtocol(Event Event)
		{
			if (Event.Tags is null)
				return string.Empty;

			foreach (KeyValuePair<string, object> Tag in Event.Tags)
			{
				if (Tag.Key == "Protocol")
					return Tag.Value?.ToString();
			}

			return string.Empty;
		}

		private bool TryFindResource(Event Event, out string Resource)
		{
			if (!(Event.Tags is null))
			{
				foreach (KeyValuePair<string, object> Tag in Event.Tags)
				{
					if (Tag.Key == "Resource")
					{
						Resource = Tag.Value?.ToString();
						return true;
					}
				}
			}

			Resource = string.Empty;
			return false;
		}

		/// <summary>
		/// Gets an annotated Remote endpoint state object, if one is available.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote Endpoint.</param>
		/// <returns>Annotated state object, if available. Null otherwise.</returns>
		public Task<RemoteEndpoint> GetAnnotatedStateObject(string RemoteEndPoint)
		{
			return this.GetAnnotatedStateObject(RemoteEndPoint, false);
		}

		/// <summary>
		/// Gets an annotated Remote endpoint state object, if one is available.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote Endpoint.</param>
		/// <param name="CreateNew">If a new object can be created if none exists.</param>
		/// <returns>Annotated state object, if available. Null otherwise.</returns>
		public async Task<RemoteEndpoint> GetAnnotatedStateObject(string RemoteEndPoint, bool CreateNew)
		{
			string s = RemoteEndPoint.RemovePortNumber();
			RemoteEndpoint EP = await this.GetStateObject(s, string.Empty, CreateNew);
			if (EP is null)
				return null;

			if (string.IsNullOrEmpty(EP.WhoIs))
			{
				if (IPAddress.TryParse(ForwardedLogin.GetRemoteEndPoint(s), out IPAddress Address) && !IPAddress.IsLoopback(Address))
					EP.WhoIs = await WhoIsClient.Query(Address);

				await EP.Annotate();
				await Database.Update(EP);
			}

			return EP;
		}

		private async Task<RemoteEndpoint> GetStateObject(string RemoteEndPoint, string Protocol, bool CreateNew)
		{
			RemoteEndpoint EP;
			RemoteEndpointIntervals Intervals;

			RemoteEndPoint = RemoteEndPoint.RemovePortNumber();

			string Client = ForwardedLogin.GetRemoteEndPoint(RemoteEndPoint);

			lock (this.states)
			{
				if (this.states.TryGetValue(RemoteEndPoint, out EP))
					return EP;

				if (!this.endpointIntervals.TryGetValue(RemoteEndPoint, out Intervals) &&
					!this.endpointIntervals.TryGetValue(Client, out Intervals))
				{
					Intervals = null;

					if (!(this.ipRangesIntervals is null) &&
						IPAddress.TryParse(Client.RemovePortNumber(), out IPAddress Address))
					{
						foreach (RemoteEndpointIntervals Range in this.ipRangesIntervals)
						{
							if (Range.IpRange.Matches(Address))
							{
								Intervals = Range;
								break;
							}
						}
					}
				}
			}

			int NrIntervals = Intervals?.NrIntervals ?? this.defaultNrIntervals;
			bool Created = false;
			bool Updated = false;

			EP = await Database.FindFirstIgnoreRest<RemoteEndpoint>(new FilterFieldEqualTo("Endpoint", RemoteEndPoint), "Created");

			if (EP is null)
			{
				if (!CreateNew)
					return null;

				EP = new RemoteEndpoint()
				{
					Endpoint = RemoteEndPoint,
					LastProtocol = Protocol,
					Created = DateTime.Now,
					Blocked = false,
					State = new int[NrIntervals],
					Timestamps = new DateTime[NrIntervals],
					Domain = this.domain
				};

				EP.Reset(false);
				Created = true;
			}
			else
			{
				if (EP.State is null || EP.State.Length != NrIntervals)
				{
					EP.State = new int[NrIntervals];
					EP.Timestamps = new DateTime[NrIntervals];

					EP.Reset(false);
					Updated = true;
				}
			}

			if (Created)
				await Database.Insert(EP);
			else if (Updated)
				await Database.Update(EP);

			RemoteEndpoint ToDelete = null;

			lock (this.states)
			{
				if (this.states.TryGetValue(RemoteEndPoint, out RemoteEndpoint EP2))
				{
					// Another thread was first. Everyone must use the same object, or failures would not be counted.

					if (Created && EP2.ObjectId != EP.ObjectId)
						ToDelete = EP;

					EP = EP2;
				}
				else
				{
					EP.Intervals = Intervals;
					this.states[RemoteEndPoint] = EP;
				}
			}

			if (!(ToDelete is null))
				await Database.Delete(ToDelete);

			return EP;
		}

		/// <summary>
		/// Clears the cache of remote endpoint states. States will be loaded from the database again, when needed.
		/// </summary>
		public void ClearCache()
		{
			lock (this.states)
			{
				this.states.Clear();
			}
		}

		/// <summary>
		/// Processes a successful login attempt.
		/// 
		/// NOTE: Typically, logins are audited by listening on logged events.
		/// This method should only be called directly when such events are not logged.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="Protocol">Protocol used to log in.</param>
		public async Task ProcessLoginSuccessful(string RemoteEndPoint, string Protocol)
		{
			RemoteEndpoint EP = await this.GetStateObject(RemoteEndPoint, Protocol, true);
			if (EP.LastProtocol == Protocol && !EP.LastFailed)
				return;

			EP.LastProtocol = Protocol;

			lock (this.states)
			{
				EP.Reset(false);
			}

			await Database.Update(EP);
		}

		/// <summary>
		/// Processes a failed login attempt.
		/// 
		/// NOTE: Typically, logins are audited by listening on logged events.
		/// This method should only be called directly when such events are not logged.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="Protocol">Protocol used to log in.</param>
		/// <param name="Timestamp">Timestamp of event. If <see cref="DateTime.Kind"/> is not specified, local time is assumed.</param>
		/// <param name="Reason">Reason for the failure. Will be logged with the state object, in case the remote endpoint
		/// gets blocked.</param>
		/// <returns>If the remote endpoint was or has been blocked as a result of the failure.</returns>
		public Task<bool> ProcessLoginFailure(string RemoteEndPoint, string Protocol,
			DateTime Timestamp, string Reason)
		{
			return this.ProcessLoginFailure(RemoteEndPoint, Protocol, Timestamp, Reason, string.Empty);
		}

		/// <summary>
		/// Processes a failed login attempt.
		/// 
		/// NOTE: Typically, logins are audited by listening on logged events.
		/// This method should only be called directly when such events are not logged.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="Protocol">Protocol used to log in.</param>
		/// <param name="Timestamp">Timestamp of event. If <see cref="DateTime.Kind"/> is not specified, local time is assumed.</param>
		/// <param name="Reason">Reason for the failure. Will be logged with the state object, in case the remote endpoint
		/// gets blocked.</param>
		/// <param name="LastResource">Last resource where login failure was detected.</param>
		/// <returns>If the remote endpoint was or has been blocked as a result of the failure.</returns>
		public async Task<bool> ProcessLoginFailure(string RemoteEndPoint, string Protocol,
			DateTime Timestamp, string Reason, string LastResource)
		{
			RemoteEndpoint EP = await this.GetStateObject(RemoteEndPoint, Protocol, true);

			if (EP.Blocked)
				return true;

			if (!this.CountFailure(EP, Timestamp.ToUniversalTime()))
			{
				await this.Block(EP, Reason, Protocol, LastResource);
				return true;
			}

			await Database.Update(EP);

			return EP.Blocked;
		}

		/// <summary>
		/// Counts a failed login attempt.
		/// </summary>
		/// <param name="EP">Remote endpoint.</param>
		/// <param name="Timestamp">Timestamp of failure, in UTC.</param>
		/// <returns>If the failure is within the limits (true), or if the endpoint should be blocked (false).</returns>
		private bool CountFailure(RemoteEndpoint EP, DateTime Timestamp)
		{
			LoginInterval[] Intervals = EP.Intervals?.Intervals ?? this.defaultIntervals;
			int NrIntervals = EP.Intervals?.NrIntervals ?? this.defaultNrIntervals;
			int i;

			lock (this.states)  // Failures can be reported in parallel.
			{
				// All failures are counted, also if the endpoint is temporarily blocked. Such a failure can begin new intervals,
				// but must not end the block.

				this.UpdateBlockedUntil(EP);

				if (EP.LastFailed)
				{
					i = 0;

					while (i < NrIntervals)
					{
						if (EP.State[i] < Intervals[i].NrAttempts)
						{
							EP.State[i]++;
							break;
						}
						else
						{
							EP.State[i] = 1;
							EP.Timestamps[i] = Timestamp;

							i++;
							if (i >= NrIntervals)
								return false;
						}
					}
				}
				else
				{
					for (i = 0; i < NrIntervals; i++)
					{
						EP.State[i] = 1;
						EP.Timestamps[i] = Timestamp;
					}
				}

				this.UpdateBlockedUntil(EP);
			}

			return true;
		}

		private void UpdateBlockedUntil(RemoteEndpoint EP)
		{
			DateTime BlockedUntil = this.GetBlockedUntil(EP);

			if (BlockedUntil < DateTime.MaxValue)
				EP.BlockedUntil = BlockedUntil;
		}

		/// <summary>
		/// Blocks and endpoint.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote Endpoint to block.</param>
		/// <param name="Protocol">Protocol used.</param>
		/// <param name="Reason">Reason for blocking the endpoint.</param>
		/// <returns>If the endpoint was blocked as a result of the call (true), 
		/// or if the endpoint was already blocked (false).</returns>
		public Task<bool> BlockEndpoint(string RemoteEndPoint, string Protocol, string Reason)
		{
			return this.BlockEndpoint(RemoteEndPoint, Protocol, Reason, string.Empty);
		}

		/// <summary>
		/// Blocks and endpoint.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote Endpoint to block.</param>
		/// <param name="Protocol">Protocol used.</param>
		/// <param name="Reason">Reason for blocking the endpoint.</param>
		/// <param name="LastResource">Last resource where login failure was detected.</param>
		/// <returns>If the endpoint was blocked as a result of the call (true), 
		/// or if the endpoint was already blocked (false).</returns>
		public async Task<bool> BlockEndpoint(string RemoteEndPoint, string Protocol, 
			string Reason, string LastResource)
		{
			RemoteEndpoint EP = await this.GetStateObject(RemoteEndPoint, Protocol, true);
			if (EP.Blocked)
				return false;
			else
			{
				await this.Block(EP, Reason, Protocol, LastResource);
				return true;
			}
		}

		/// <summary>
		/// Checks when a remote endpoint can login.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="Protocol">Protocol used to log in.</param>
		/// <returns>When the remote endpoint is allowed to login:
		/// 
		/// null = Remote endpoint can login now.
		/// <see cref="DateTime.MaxValue"/> = Remote endpoint has been blocked and cannot login.
		/// Other <see cref="DateTime"/> values indicate when, at the earliest, the remote endpoint
		/// is allowed to login again, in local time.
		/// </returns>
		public async Task<DateTime?> GetEarliestLoginOpportunity(string RemoteEndPoint, string Protocol)
		{
			if (string.IsNullOrEmpty(RemoteEndPoint))
				return null;

			RemoteEndpoint EP = await this.GetStateObject(RemoteEndPoint, Protocol, true);

			if (EP.Blocked)
				return DateTime.MaxValue;

			if (!EP.LastFailed)
				return null;

			return this.GetEarliestLoginOpportunity(EP);
		}

		/// <summary>
		/// Gets the earliest next login opportunity for a remote endpoint, given its states and timetamps.
		/// </summary>
		/// <param name="Endpoint">Remote endpoint.</param>
		/// <returns>Earliest login opportunity, in local time.</returns>
		public DateTime? GetEarliestLoginOpportunity(RemoteEndpoint Endpoint)
		{
			DateTime Next;

			lock (this.states)
			{
				Next = this.GetBlockedUntil(Endpoint);
			}

			if (Next == DateTime.MaxValue)
				return Next;
			else if (Next <= DateTime.UtcNow)
				return null;
			else
				return Next.ToLocalTime();
		}

		/// <summary>
		/// Gets until when a remote endpoint is blocked, given its states and timestamps.
		/// </summary>
		/// <param name="Endpoint">Remote endpoint.</param>
		/// <returns>Time, in UTC. If the time has passed, the endpoint can login. <see cref="DateTime.MaxValue"/> is returned
		/// if the endpoint has reached the last limit.</returns>
		private DateTime GetBlockedUntil(RemoteEndpoint Endpoint)
		{
			int[] States = Endpoint.State;
			DateTime[] Timestamps = Endpoint.Timestamps;
			LoginInterval[] Intervals = Endpoint.Intervals?.Intervals ?? this.defaultIntervals;
			int NrIntervals = Intervals.Length;
			int i = 0;
			int c = Math.Min(Math.Min(States.Length, Timestamps.Length), NrIntervals);
			DateTime BlockedUntil = Endpoint.BlockedUntil.ToUniversalTime();

			while (i < c && States[i] >= Intervals[i].NrAttempts)
				i++;

			if (i == 0)
				return BlockedUntil;

			if (i >= c)
				return DateTime.MaxValue;

			DateTime Next = Intervals[i - 1].AddIntervalTo(Timestamps[i - 1].ToUniversalTime());
			return Next > BlockedUntil ? Next : BlockedUntil;
		}

		/// <summary>
		/// Gets a message explaining to the user why a login is refused, if the remote endpoint has to wait before it can try to
		/// login again, or if it has been blocked.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="EarliestLogin">When the remote endpoint can login, as returned by
		/// <see cref="GetEarliestLoginOpportunity(string, string)"/>.</param>
		/// <returns>Message. The time includes its time zone, since the user may be in another time zone than the server.</returns>
		public static string GetRefusalMessage(string RemoteEndPoint, DateTime EarliestLogin)
		{
			return GetRefusalMessage(RemoteEndPoint, EarliestLogin, "login attempts");
		}

		/// <summary>
		/// Gets a message explaining to the user why a request is refused, if the remote endpoint has to wait before it can try
		/// again, or if it has been blocked.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="EarliestLogin">When the remote endpoint can login, as returned by
		/// <see cref="GetEarliestLoginOpportunity(string, string)"/>.</param>
		/// <param name="Attempts">What has failed, in plural, as shown to the user. Example: <c>login attempts</c>.</param>
		/// <returns>Message. The time includes its time zone, since the user may be in another time zone than the server.</returns>
		public static string GetRefusalMessage(string RemoteEndPoint, DateTime EarliestLogin, string Attempts)
		{
			StringBuilder sb = new StringBuilder();

			if (EarliestLogin == DateTime.MaxValue)
			{
				sb.Append("This endpoint (");
				sb.Append(RemoteEndPoint);
				sb.Append(") has been blocked from the system.");
			}
			else
			{
				sb.Append("Too many failed ");
				sb.Append(Attempts);
				sb.Append(" in a row registered. Try again after ");
				sb.Append(GetEarliestLoginText(EarliestLogin));
				sb.Append(". Remote Endpoint: ");
				sb.Append(RemoteEndPoint);
			}

			return sb.ToString();
		}

		/// <summary>
		/// Gets a text telling the user when a remote endpoint can login. Examples: <c>18:46:03 (UTC-03:00)</c> and
		/// <c>18:46:03 tomorrow (UTC-03:00)</c>.
		/// </summary>
		/// <param name="EarliestLogin">When the remote endpoint can login, as returned by
		/// <see cref="GetEarliestLoginOpportunity(string, string)"/>.</param>
		/// <returns>Local time on the server, and the day, if not today. The time zone is included, since the user may be in another
		/// time zone than the server.</returns>
		public static string GetEarliestLoginText(DateTime EarliestLogin)
		{
			if (EarliestLogin.Kind == DateTimeKind.Utc)
				EarliestLogin = EarliestLogin.ToLocalTime();

			StringBuilder sb = new StringBuilder();
			DateTime Today = DateTime.Today;
			TimeSpan Offset = TimeZoneInfo.Local.GetUtcOffset(EarliestLogin);

			sb.Append(EarliestLogin.ToLongTimeString());

			if (EarliestLogin.Date != Today)
			{
				if (EarliestLogin.Date == Today.AddDays(1))
					sb.Append(" tomorrow");
				else
				{
					sb.Append(", ");
					sb.Append(EarliestLogin.ToShortDateString());
				}
			}

			sb.Append(" (UTC");

			if (Offset != TimeSpan.Zero)
			{
				sb.Append(Offset < TimeSpan.Zero ? '-' : '+');
				sb.Append(Offset.ToString("hh\\:mm"));
			}

			sb.Append(')');

			return sb.ToString();
		}

		private async Task Block(RemoteEndpoint EP, string Reason, string Protocol,
			string LastResource)
		{
			if (!EP.Blocked)
			{
				EP.Blocked = true;
				EP.Reason = Reason;

				KeyValuePair<string, object>[] Tags = await EP.Annotate(
					new KeyValuePair<string, object>("Reason", Reason),
					new KeyValuePair<string, object>("Protocol", Protocol),
					new KeyValuePair<string, object>("LastResource", LastResource));
				StringBuilder sb = new StringBuilder();

				sb.Append("Remote endpoint blocked.");
				EP.WhoIs = await AppendWhoIsInfo(sb, EP.Endpoint);

				Log.Alert(sb.ToString(), EP.Endpoint, this.ObjectID, "RemoteEndpointBlocked", EventLevel.Major, Tags);

				await Database.Update(EP);
			}
		}

		/// <summary>
		/// Appends WHOIS information to a Markdown document.
		/// </summary>
		/// <param name="Markdown">Markdown being built.</param>
		/// <param name="RemoteEndPoint">Remote Endpoint.</param>
		/// <returns>WHOIS information found, or <see cref="string.Empty"/> if no information found.</returns>
		public static async Task<string> AppendWhoIsInfo(StringBuilder Markdown, string RemoteEndPoint)
		{
			if (IPAddress.TryParse(ForwardedLogin.GetRemoteEndPoint(RemoteEndPoint), out IPAddress Address))
			{
				try
				{
					string s = await WhoIsClient.Query(Address);

					Markdown.AppendLine();
					Markdown.AppendLine();
					Markdown.AppendLine("WHOIS Information:");
					Markdown.AppendLine();
					Markdown.AppendLine("```");
					Markdown.AppendLine(s);
					Markdown.AppendLine("```");

					return s;
				}
				catch (Exception ex)
				{
					Log.Exception(ex);
				}
			}

			return string.Empty;
		}

		/// <summary>
		/// Annotates a remote endpoint.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="Tags">Predefined tags.</param>
		/// <returns>Tags, including tags provided by external annotation.</returns>
		public static async Task<KeyValuePair<string, object>[]> Annotate(string RemoteEndPoint, params KeyValuePair<string, object>[] Tags)
		{
			AnnotateEndpointEventArgs e = new AnnotateEndpointEventArgs(ForwardedLogin.GetRemoteEndPoint(RemoteEndPoint));

			foreach (KeyValuePair<string, object> Tag in Tags)
				e.AddTag(Tag.Key, Tag.Value);

			await AnnotateEndpoint.Raise(null, e, false);

			return e.GetTags();
		}

		/// <summary>
		/// Event raised when an endpoint is to be annotated. Can be used to add additional information about an endpoint.
		/// </summary>
		public static event EventHandlerAsync<AnnotateEndpointEventArgs> AnnotateEndpoint = null;

		/// <summary>
		/// Unblocks a remote endpoint and resets counters for it.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		public Task UnblockAndReset(string RemoteEndPoint)
		{
			return this.UnblockAndReset(RemoteEndPoint, string.Empty);
		}

		/// <summary>
		/// Unblocks a remote endpoint and resets counters for it.
		/// </summary>
		/// <param name="RemoteEndPoint">String-representation of remote endpoint.</param>
		/// <param name="Protocol">Protocol used to log in.</param>
		public async Task UnblockAndReset(string RemoteEndPoint, string Protocol)
		{
			RemoteEndpoint EP = await this.GetStateObject(RemoteEndPoint, Protocol, true);

			if (!string.IsNullOrEmpty(Protocol))
				EP.LastProtocol = Protocol;

			lock (this.states)
			{
				EP.Reset(true);
			}

			await Database.Update(EP);

			lock (tlsHackEndpoints)
			{
				tlsHackEndpoints.Remove(RemoteEndPoint);
			}
		}

		/// <summary>
		/// Handles a failed login attempt.
		/// </summary>
		/// <param name="Message">Log message</param>
		/// <param name="UserName">Attempted user name.</param>
		/// <param name="RemoteEndPoint">String representation of remote endpoint</param>
		/// <param name="Protocol">Protocol</param>
		public static void Fail(string Message, string UserName, string RemoteEndPoint,
			string Protocol)
		{
			Fail(Message, UserName, RemoteEndPoint, Protocol,
				Array.Empty<KeyValuePair<string, object>>());
		}

		/// <summary>
		/// Handles a failed login attempt.
		/// </summary>
		/// <param name="Message">Log message</param>
		/// <param name="UserName">Attempted user name.</param>
		/// <param name="RemoteEndPoint">String representation of remote endpoint</param>
		/// <param name="Protocol">Protocol</param>
		/// <param name="Resource">Resource where login failure was detected.</param>
		public static void Fail(string Message, string UserName, string RemoteEndPoint,
			string Protocol, string Resource)
		{
			if (string.IsNullOrEmpty(Resource))
			{
				Fail(Message, UserName, RemoteEndPoint, Protocol,
					Array.Empty<KeyValuePair<string, object>>());
			}
			else
				Fail(Message, UserName, RemoteEndPoint, Protocol, ResourceTag(Resource));
		}

		/// <summary>
		/// Creates a resource tag, to be used when logging a failed login attempt.
		/// </summary>
		/// <param name="Resource">Resource</param>
		/// <returns>Key-value pair representing the resource tag.</returns>
		public static KeyValuePair<string, object> ResourceTag(string Resource)
		{
			return new KeyValuePair<string, object>("Resource", Resource);
		}

		/// <summary>
		/// Handles a failed login attempt.
		/// </summary>
		/// <param name="Message">Log message</param>
		/// <param name="UserName">Attempted user name.</param>
		/// <param name="RemoteEndPoint">String representation of remote endpoint</param>
		/// <param name="Protocol">Protocol</param>
		/// <param name="Tags">Any informative tags.</param>
		public static async void Fail(string Message, string UserName, string RemoteEndPoint,
			string Protocol, params KeyValuePair<string, object>[] Tags)
		{
			try
			{
				Tags = await Annotate(RemoteEndPoint, Protocol, Tags);
				Log.Notice(Message, UserName, RemoteEndPoint, "LoginFailure", Tags);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private static async Task<KeyValuePair<string, object>[]> Annotate(string RemoteEndPoint, string Protocol,
			params KeyValuePair<string, object>[] Tags)
		{
			int c = Tags?.Length ?? 0;
			if (c == 0)
				Tags = new KeyValuePair<string, object>[1];
			else
				Array.Resize(ref Tags, c + 1);

			Tags[c] = new KeyValuePair<string, object>("Protocol", Protocol);
			return await Annotate(RemoteEndPoint, Tags);
		}

		/// <summary>
		/// Handles a successful login attempt.
		/// </summary>
		/// <param name="Message">Log message</param>
		/// <param name="UserName">Attempted user name.</param>
		/// <param name="RemoteEndPoint">String representation of remote endpoint</param>
		/// <param name="Protocol">Protocol</param>
		/// <param name="Resource">Resource where login success was detected.</param>
		public static void Success(string Message, string UserName, 
			string RemoteEndPoint, string Protocol, string Resource)
		{
			if (string.IsNullOrEmpty(Resource))
			{
				Success(Message, UserName, RemoteEndPoint, Protocol,
					Array.Empty<KeyValuePair<string, object>>());
			}
			else
				Success(Message, UserName, RemoteEndPoint, Protocol, ResourceTag(Resource));
		}

		/// <summary>
		/// Handles a successful login attempt.
		/// </summary>
		/// <param name="Message">Log message</param>
		/// <param name="UserName">Attempted user name.</param>
		/// <param name="RemoteEndPoint">String representation of remote endpoint</param>
		/// <param name="Protocol">Protocol</param>
		/// <param name="Tags">Any informative tags.</param>
		public static async void Success(string Message, string UserName, string RemoteEndPoint, string Protocol,
			params KeyValuePair<string, object>[] Tags)
		{
			try
			{
				Tags = await Annotate(RemoteEndPoint, Protocol, Tags);
				Log.Informational(Message, UserName, RemoteEndPoint, "LoginSuccessful", Tags);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Login Auditor instance used by runtime environment. If none is defined
		/// as a module parameter, null is returned.
		/// </summary>
		public static LoginAuditor Instance
		{
			get
			{
				if (instance is null)
				{
					if (Types.TryGetModuleParameter("LoginAuditor", out LoginAuditor Instance))
						instance = Instance;
				}

				return instance;
			}
		}

		/// <summary>
		/// Handles a successful login attempt silently. This means an entry is logged
		/// only if it is necessary to clear any previous failed login attempts.
		/// </summary>
		/// <param name="Message">Log message</param>
		/// <param name="UserName">Attempted user name.</param>
		/// <param name="RemoteEndPoint">String representation of remote endpoint</param>
		/// <param name="Protocol">Protocol</param>
		/// <param name="Tags">Any informative tags.</param>
		public static async Task SilentSuccess(string Message, string UserName, string RemoteEndPoint, string Protocol,
			params KeyValuePair<string, object>[] Tags)
		{
			LoginAuditor Auditor = Instance;
			if (Auditor is null)
				return;

			string s = RemoteEndPoint.RemovePortNumber();
			RemoteEndpoint EP = await Auditor.GetStateObject(s, Protocol, false);
			if (EP is null)
				return;

			if (!EP.LastFailed)
				return;

			Success(Message, UserName, RemoteEndPoint, Protocol, Tags);
		}

		/// <summary>
		/// Reports a TLS hacking attempt from an endpoint. Can be used to deny TLS negotiation to proceed, and conserving resources
		/// through use of <see cref="CanStartTls(string)"/>.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote endpoint performing the attack.</param>
		/// <param name="Message">Message to log.</param>
		/// <param name="Protocol">Protocol used.</param>
		public static void ReportTlsHackAttempt(string RemoteEndPoint, string Message, string Protocol)
		{
			lock (tlsHackEndpoints)
			{
				tlsHackEndpoints[RemoteEndPoint] = DateTime.Now;
			}

			Fail(Message, string.Empty, RemoteEndPoint, Protocol);
		}

		private static readonly Dictionary<string, DateTime> tlsHackEndpoints = new Dictionary<string, DateTime>();

		/// <summary>
		/// Checks if TLS negotiation can start, for a given endpoint. If the endpoint has tries a TLS hack attempt during the
		/// last hour, the answer will be no.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote endpoint wishing to start TLS.</param>
		/// <returns>If TLS-negotiation can proceed.</returns>
		public static bool CanStartTls(string RemoteEndPoint)
		{
			lock (tlsHackEndpoints)
			{
				if (tlsHackEndpoints.TryGetValue(RemoteEndPoint, out DateTime TP))
				{
					if (DateTime.Now.Subtract(TP).TotalHours < 1)
						return false;

					tlsHackEndpoints.Remove(RemoteEndPoint);
					return true;
				}
				else
					return true;
			}
		}

	}
}
