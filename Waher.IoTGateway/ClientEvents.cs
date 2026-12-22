using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Waher.Content;
using Waher.Content.Json;
using Waher.Content.Text;
using Waher.Events;
using Waher.Networking.HTTP;
using Waher.Networking.HTTP.HTTP2;
using Waher.Networking.HTTP.WebSockets;
using Waher.Persistence.Serialization;
using Waher.Runtime.Cache;
using Waher.Runtime.Threading;
using Waher.Script;
using Waher.Script.Abstraction.Elements;
using Waher.Security;

namespace Waher.IoTGateway
{
	/// <summary>
	/// The ClientEvents class allows applications to push information asynchronously to web clients connected to the server.
	/// It keeps track of all open web clients that have the Events.js JavaScript file loaded. When Events.js is loaded, it
	/// creates a unique Tab ID which it reports back to the ClientEvents resource. There, it is paired with the current resource
	/// being displayed, including any query parameters. Any application can then use ClientEvents to push information, either
	/// text strings or JSON objects, to any JavaScript function currently loaded by the client. Subsets of connected web clients
	/// can be made, either on resource or query string parameters.
	/// 
	/// Note: The use of Tab IDs allows you to uniquely identify each open tab, even when multiple tabs are open at the same time in
	/// the same browser.
	/// 
	/// Static methods of interest:
	/// 
	/// GetOpenLocations() allows you to get a list of resources currently being viewed.
	/// 
	/// GetTabIDsForLocation() allows you to get the set of Tab IDs viewing a particular resource, optionally filtered by query parameters.
	/// 
	/// GetTabIDsForLocations() allows you to get the set of Tab IDs viewing a set of resources.
	/// 
	/// GetTabIDs() returns the set of Tab IDs fr all open web clients.
	/// 
	/// GetTabIDInformation() allows you to get available information about a specific Tab.
	/// 
	/// PushEvent() allows you to push information to a set of clients, identified by their Tab IDs. Events.js performs constant long-polling
	/// of the server, to retrieve any events it might push to the client. Events include a Type and a Data element. The Type is translated into
	/// a JavaScript function name. Data is passed to the function, as a parameter. The Data parameter can be either a string, or a JSON object.
	/// You can use the static JSON class available in the Waher.Content library to encode and decode JSON.
	/// 
	/// ReportAsynchronousResult() allows you to report asynchronously evaluated results back to clients.
	/// </summary>
	public class ClientEvents : HttpAsynchronousResource, IHttpGetMethod, IHttpPostMethod
	{
		/// <summary>
		/// Number of seconds before a Tab ID is purged, unless references or kept alive.
		/// </summary>
		public const int TabIdCacheTimeoutSeconds = 60;

		/// <summary>
		/// Half of <see cref="TabIdCacheTimeoutSeconds"/>.
		/// </summary>
		public const int TabIdCacheTimeoutSecondsHalf = TabIdCacheTimeoutSeconds / 2;

		/// <summary>
		/// Resource managing asynchronous events to web clients.
		/// </summary>
		public ClientEvents()
			: base("/ClientEvents")
		{
		}

		/// <summary>
		/// If the resource handles sub-paths.
		/// </summary>
		public override bool HandlesSubPaths => true;

		/// <summary>
		/// If the resource uses user sessions.
		/// </summary>
		public override bool UserSessions => true;

		/// <summary>
		/// If the GET method is allowed.
		/// </summary>
		public bool AllowsGET => true;

		/// <summary>
		/// If the POST method is allowed.
		/// </summary>
		public bool AllowsPOST => true;

		/// <summary>
		/// Executes the POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public async Task GET(HttpRequest Request, HttpResponse Response)
		{
			if (string.IsNullOrEmpty(Request.SubPath))
			{
				await Response.SendResponse(new BadRequestException("Sub-path missing."));
				return;
			}

			string Id = Request.SubPath[1..];
			string ContentType;
			byte[] Content;
			bool ConstantBuffer;
			bool More;

			lock (requestsByContentID)
			{
				if (requestsByContentID.TryGetValue(Id, out ContentQueue Queue))
				{
					if (Queue.Content is null)
					{
						Queue.Response = Response;
						return;
					}

					More = Queue.More;
					ConstantBuffer = Queue.ConstantBuffer;
					Content = Queue.Content;
					ContentType = Queue.ContentType;

					if (More)
					{
						Queue.More = false;
						Queue.ConstantBuffer = false;
						Queue.Content = null;
						Queue.ContentType = null;
					}
					else
						requestsByContentID.Remove(Id);
				}
				else
				{
					requestsByContentID[Id] = new ContentQueue(Id)
					{
						Response = Response
					};

					return;
				}
			}

			SetTransparentCorsHeaders(this, Request, Response);

			Response.SetHeader("X-More", More ? "1" : "0");
			Response.ContentType = ContentType;
			await Response.Write(ConstantBuffer, Content, 0, Content.Length);
			await Response.SendResponse();
		}

		/// <summary>
		/// Executes the POST method on the resource.
		/// </summary>
		/// <param name="Request">HTTP Request</param>
		/// <param name="Response">HTTP Response</param>
		/// <exception cref="HttpException">If an error occurred when processing the method.</exception>
		public async Task POST(HttpRequest Request, HttpResponse Response)
		{
			if (!Request.HasData || Request.Session is null)
			{
				await Response.SendResponse(new BadRequestException("POST request missing data."));
				return;
			}

			// TODO: Check User authenticated

			ContentResponse Content = await Request.DecodeDataAsync();
			if (Content.HasError || !(Content.Decoded is string Location))
			{
				await Response.SendResponse(new BadRequestException("Expected location."));
				return;
			}

			string TabID = Request.Header["X-TabID"];
			if (string.IsNullOrEmpty(TabID))
			{
				await Response.SendResponse(new BadRequestException("Expected X-TabID header."));
				return;
			}

			TabQueue Queue = Register(Request, Response, Location, TabID);
			StringBuilder Json = null;
			bool OutOfSync = Request.Header["X-PageOutOfSync"] == "1";

			SetTransparentCorsHeaders(this, Request, Response);

			Response.ContentType = JsonCodec.DefaultContentType;

			if (!await Queue.TryBeginWrite())
			{
				await Response.SendResponse(new InternalServerErrorException("Unable to get access to queue."));
				return;
			}

			try
			{
				Queue.WebSocket = null;		// Tab uses long-polling, or is about to be reloaded.

				if (OutOfSync)
				{
					// The client reloads the page when it receives the response. Queued events
					// are kept, and returned to the reloaded page when it registers. Events
					// pushed until then are queued.

					Json = new StringBuilder("[");
					Queue.Response = null;
					timeoutByTabID.Remove(TabID);
				}
				else if (!(Queue.Queue.First is null))
				{
					foreach (string Event in Queue.Queue)
					{
						if (Json is null)
							Json = new StringBuilder("[");
						else
							Json.Append(',');

						Json.Append(Event);
					}

					Queue.Queue.Clear();
					Queue.Response = null;
					timeoutByTabID.Remove(TabID);
				}
				else
				{
					Queue.Response = Response;
					Queue.ResponseOverTcp = !(Response.ClientConnection is null);
					timeoutByTabID[TabID] = Queue;
				}
			}
			finally
			{
				await Queue.EndWrite();
			}

			if (!(Json is null))
			{
				Json.Append(']');
				await Response.Write(Json.ToString());
				await Response.SendResponse();
				await Response.DisposeAsync();
			}
		}

		private static TabQueue Register(HttpRequest Request, HttpResponse Response, string Location, string TabID)
		{
			Uri Uri = new Uri(Location);
			string Resource = Uri.LocalPath;
			(string, string, string)[] Query = null;
			string HttpSessionID = GetSessionId(Request, Response);
			SessionVariables Session = Request.Server?.GetSession(HttpSessionID, false) ?? Request.Session;
			string s;

			if (!string.IsNullOrEmpty(Uri.Query))
			{
				s = Uri.Query;
				if (s.StartsWith("?"))
					s = s[1..];

				string[] Parts = s.Split('&');
				Query = new (string, string, string)[Parts.Length];
				int i, j = 0;

				foreach (string Part in Parts)
				{
					i = Part.IndexOf('=');
					if (i < 0)
						Query[j++] = (Part, string.Empty, string.Empty);
					else
					{
						string s2 = Part[(i + 1)..];
						Query[j++] = (Part[..i], s2, System.Net.WebUtility.UrlDecode(s2));
					}
				}
			}

			TabQueue Queue;
			bool Created;
			string PrevResource;
			Type UserType;
			object UserObject;
			object PrevUserObject;

			if (Session is null ||
				!Session.TryGetVariable(" User ", out Variable UserVariable) ||
				(UserObject = UserId(UserVariable.ValueObject)) is null)
			{
				UserObject = null;
			}

			lock (eventsByTabID)	// Registrations and removals of tabs are synchronized. See Remove().
			{
				Created = !eventsByTabID.TryGetValue(TabID, out Queue) || Queue.SyncObj is null;

				if (Created)
				{
					Queue = new TabQueue(TabID, HttpSessionID, Session, false);
					eventsByTabID[TabID] = Queue;
				}
				else
					Queue.LastActivity = DateTime.Now;

				lock (locationByTabID)
				{
					if (!locationByTabID.TryGetValue(TabID, out PrevResource) || PrevResource == Resource)
						PrevResource = null;

					locationByTabID[TabID] = Resource;
				}

				lock (tabIdsByLocation)
				{
					Dictionary<string, (string, string, string)[]> TabIds;

					if (!(PrevResource is null) &&
						tabIdsByLocation.TryGetValue(PrevResource, out TabIds) &&
						TabIds.Remove(TabID) && TabIds.Count == 0)
					{
						tabIdsByLocation.Remove(PrevResource);
					}

					if (!tabIdsByLocation.TryGetValue(Resource, out TabIds))
					{
						TabIds = new Dictionary<string, (string, string, string)[]>();
						tabIdsByLocation[Resource] = TabIds;
					}

					TabIds[TabID] = Query;
				}

				lock (usersByTabID)
				{
					if (!usersByTabID.TryGetValue(TabID, out PrevUserObject) || PrevUserObject.Equals(UserObject))
						PrevUserObject = null;

					if (UserObject is null)
						usersByTabID.Remove(TabID);
					else
						usersByTabID[TabID] = UserObject;
				}

				if (!(PrevUserObject is null))
					RemoveUserTab(PrevUserObject, TabID);	// Only this tab is removed from the user. Other tabs of the same user remain.

				if (!(UserObject is null))
				{
					UserType = UserObject.GetType();

					lock (tabIdsByUser)
					{
						if (!tabIdsByUser.TryGetValue(UserType, out Dictionary<object, Dictionary<string, (string, string, string)[]>> UserObjects))
						{
							UserObjects = new Dictionary<object, Dictionary<string, (string, string, string)[]>>();
							tabIdsByUser[UserType] = UserObjects;
						}

						if (!UserObjects.TryGetValue(UserObject, out Dictionary<string, (string, string, string)[]> TabIds))
						{
							TabIds = new Dictionary<string, (string, string, string)[]>();
							UserObjects[UserObject] = TabIds;
						}

						TabIds[TabID] = Query;
					}
				}
			}

			if (!Created)
			{
				// Upgrades queues created by KeepTabAlive(), and follows sessions that have been
				// recreated (for instance after a timeout, or after sessions have been cleared).
				// Events already in the queue are kept.

				Queue.SetSession(HttpSessionID, Session);
			}

			Queue.Uri = Uri;
			Queue.Query = Query;

			return Queue;
		}

		private static object UserId(object User)
		{
			if (User is IUser User2)
				return User2.UserName;
			else if (User is GenericObject GenObj)
			{
				if (GenObj.TryGetFieldValue("UserName", out object UserName))
					return UserName;
				else
					return GenObj.ObjectId;
			}
			else if (User is Dictionary<string, IElement> ScriptObj)
			{
				if (ScriptObj.TryGetValue("UserName", out IElement UserName))
					return UserName.AssociatedObjectValue;
				else
					return User;
			}
			else if (User is Dictionary<string, object> JsonObj)
			{
				if (JsonObj.TryGetValue("UserName", out object UserName))
					return UserName;
				else
					return User;
			}
			else
				return User;
		}

		internal static async Task RegisterWebSocket(WebSocket Socket, string Location, string TabID)
		{
			TabQueue Queue = Register(Socket.HttpRequest, Socket.HttpResponse, Location, TabID);

			if (!await Queue.TryBeginWrite())
				throw new InternalServerErrorException("Unable to get access to queue.");

			try
			{
				// Queued events are sent before the web socket is assigned to the queue, so that
				// events pushed concurrently are not delivered before them.

				while (!(Queue.Queue.First is null))
				{
					if (!await Socket.Send(Queue.Queue.First.Value, 4096))
						break;

					Queue.Queue.RemoveFirst();
				}

				if (Queue.Queue.First is null)
				{
					Queue.WebSocket = Socket;
					StartWebSocketKeepAliveLocked(Queue);
				}
				else if (Queue.WebSocket == Socket)
					Queue.WebSocket = null;		// Web socket closed. Remaining events are kept in the queue.
			}
			finally
			{
				await Queue.EndWrite();
			}
		}

		/// <summary>
		/// Registers activity from a tab connected through a web socket.
		/// </summary>
		/// <param name="TabID">Tab ID</param>
		/// <returns>If the tab has a connection on which it receives events. If false,
		/// the tab needs to be registered again.</returns>
		internal static bool Ping(string TabID)
		{
			if (!eventsByTabID.TryGetValue(TabID, out TabQueue Queue) || Queue.SyncObj is null)
				return false;

			Queue.LastActivity = DateTime.Now;
			Queue.Ping();

			return !(Queue.WebSocket is null) || !(Queue.Response is null);
		}

		internal static async Task UnregisterWebSocket(WebSocket Socket, string TabID)
		{
			if (!eventsByTabID.TryGetValue(TabID, out TabQueue Queue) || !await Queue.TryBeginWrite())
				return;

			try
			{
				// Only the current web socket of the tab is unregistered. An older web socket can be
				// closed after the tab has registered a new one, for instance after a reload.
				//
				// The tab itself remains registered until it registers again, or until its queue times
				// out. Events pushed in the meantime (for instance while the page is reloaded) are
				// queued, and delivered when the tab registers again.

				if (Queue.WebSocket == Socket)
				{
					Queue.WebSocket = null;
					Queue.LastActivity = DateTime.Now;
				}
			}
			finally
			{
				await Queue.EndWrite();
			}
		}

		/// <summary>
		/// Number of seconds a client connected through a web socket can be silent, before the
		/// server checks the connection by sending an empty event (NOP) to it.
		/// </summary>
		private const int WebSocketProbeIntervalSeconds = 5 * TabIdCacheTimeoutSeconds;

		private static void StartWebSocketKeepAliveLocked(TabQueue Queue)
		{
			if (!Queue.WebSocketKeepAlive)
			{
				Queue.WebSocketKeepAlive = Gateway.ScheduleEvent(KeepWebSocketAlive,
					DateTime.Now.AddSeconds(TabIdCacheTimeoutSecondsHalf), Queue) != DateTime.MinValue;
			}
		}

		/// <summary>
		/// Keeps the queue of a tab alive while the tab is connected through a web socket, even if
		/// the client does not ping the server, for instance because the browser throttles timers
		/// in hidden tabs, or has frozen the page.
		/// </summary>
		/// <param name="State">Tab queue.</param>
		private static async Task KeepWebSocketAlive(object State)
		{
			if (!(State is TabQueue Queue))
				return;

			try
			{
				DateTime Now = DateTime.Now;
				WebSocket Socket;

				if (!await Queue.TryBeginWrite())
				{
					if (!(Queue.SyncObj is null))
						Gateway.ScheduleEvent(KeepWebSocketAlive, Now.AddSeconds(TabIdCacheTimeoutSecondsHalf), Queue);

					return;
				}

				try
				{
					Socket = Queue.WebSocket;

					if (Socket is null)
						Queue.WebSocketKeepAlive = false;
				}
				finally
				{
					await Queue.EndWrite();
				}

				if (Socket is null ||
					!eventsByTabID.TryGetValue(Queue.TabID, out TabQueue Queue2) ||	// Keeps the queue alive.
					Queue2 != Queue)
				{
					return;
				}

				Queue.Ping();

				if (Now.Subtract(Queue.LastActivity).TotalSeconds >= WebSocketProbeIntervalSeconds &&
					Now.Subtract(Queue.LastProbe).TotalSeconds >= WebSocketProbeIntervalSeconds)
				{
					// If the connection has been lost without being closed, sending data
					// to it eventually fails, and the web socket is closed.

					Queue.LastProbe = Now;
					await Socket.Send("{\"type\":\"NOP\"}", 4096);
				}

				Gateway.ScheduleEvent(KeepWebSocketAlive, Now.AddSeconds(TabIdCacheTimeoutSecondsHalf), Queue);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		/// <summary>
		/// Keeps a Tab alive, even though it might be temporarily offline or disconnected.
		/// </summary>
		/// <param name="TabID">Tab ID identifying the tab.</param>
		/// <param name="KeepAliveUntil">Keep the tab alive at least until this 
		/// point in time, unless it reconnects again.</param>
		public static void KeepTabAlive(string TabID, DateTime KeepAliveUntil)
		{
			TabQueue Queue;

			lock (eventsByTabID)	// Registrations and removals of tabs are synchronized. See Remove().
			{
				if (!eventsByTabID.TryGetValue(TabID, out Queue) || Queue.SyncObj is null)
				{
					Queue = new TabQueue(TabID, string.Empty, new SessionVariables(), true);
					eventsByTabID[TabID] = Queue;
				}
				else
					Queue.LastActivity = DateTime.Now;	// Events pushed to the tab are queued, at least until the queue times out.
			}

			DateTime Now = DateTime.Now;

			if (KeepAliveUntil >= Now.AddSeconds(TabIdCacheTimeoutSeconds))
			{
				DateTime CurrentKeepAliveTime = Queue.KeepAliveUntil;

				if (CurrentKeepAliveTime < KeepAliveUntil)
				{
					Queue.KeepAliveUntil = KeepAliveUntil;

					if (CurrentKeepAliveTime == DateTime.MinValue)
						Gateway.ScheduleEvent(KeepTabAlive, Now.AddSeconds(TabIdCacheTimeoutSecondsHalf), TabID);
				}
			}
		}

		private static void KeepTabAlive(object State)
		{
			if (State is string TabID &&
				eventsByTabID.TryGetValue(TabID, out TabQueue Queue))
			{
				DateTime Now = DateTime.Now;

				if (Queue.KeepAliveUntil < Now)
					Queue.KeepAliveUntil = DateTime.MinValue;
				else
					Gateway.ScheduleEvent(KeepTabAlive, Now.AddSeconds(TabIdCacheTimeoutSecondsHalf), TabID);
			}
		}

		private static readonly Cache<string, TabQueue> eventsByTabID = GetTabQueueCache();
		private static readonly Cache<string, TabQueue> timeoutByTabID = GetTabTimeoutCache();
		private static readonly Cache<string, ContentQueue> requestsByContentID = GetContentCache();
		private static readonly Dictionary<string, string> locationByTabID = new Dictionary<string, string>();
		private static readonly Dictionary<string, object> usersByTabID = new Dictionary<string, object>();
		private static readonly Dictionary<string, Dictionary<string, (string, string, string)[]>> tabIdsByLocation =
			new Dictionary<string, Dictionary<string, (string, string, string)[]>>(StringComparer.OrdinalIgnoreCase);
		private static readonly Dictionary<Type, Dictionary<object, Dictionary<string, (string, string, string)[]>>> tabIdsByUser =
			new Dictionary<Type, Dictionary<object, Dictionary<string, (string, string, string)[]>>>();

		private static Cache<string, TabQueue> GetTabTimeoutCache()
		{
			Cache<string, TabQueue> Result = new Cache<string, TabQueue>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.FromSeconds(20), true);
			Result.Removed += TimeoutCacheItem_Removed;
			return Result;
		}

		private static async Task TimeoutCacheItem_Removed(object Sender, CacheItemEventArgs<string, TabQueue> e)
		{
			if (e.Reason == RemovedReason.NotUsed)
			{
				TabQueue Queue = e.Value;
				HttpResponse Response;
				bool Locked = await Queue.TryBeginWrite();	// Avoids writing to a response, to which an event is being written.

				try
				{
					Response = Queue.Response;
					Queue.Response = null;
				}
				finally
				{
					if (Locked)
						await Queue.EndWrite();
				}

				if (!(Response is null))
				{
					try
					{
						await Response.Write("[{\"type\":\"NOP\"}]");
						await Response.SendResponse();
					}
					catch (Exception)
					{
						// Ignore
					}
					finally
					{
						await Response.DisposeAsync();
					}
				}
			}
		}

		private static Cache<string, TabQueue> GetTabQueueCache()
		{
			Cache<string, TabQueue> Result = new Cache<string, TabQueue>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.FromSeconds(TabIdCacheTimeoutSeconds), true);
			Result.Removed += QueueCacheItem_Removed;
			return Result;
		}

		private static async Task QueueCacheItem_Removed(object Sender, CacheItemEventArgs<string, TabQueue> e)
		{
			TabQueue Queue = e.Value;

			Remove(Queue);
			await Queue.DisposeAsync();
		}

		private static void Remove(TabQueue Queue)
		{
			string TabID = Queue.TabID;
			string Location;
			object User;

			lock (eventsByTabID)	// Registrations and removals of tabs are synchronized. See Register().
			{
				if (eventsByTabID.TryGetValue(TabID, out TabQueue Queue2) && Queue2 != Queue)
					return;		// Tab has registered again, using a new queue.

				lock (locationByTabID)
				{
					if (locationByTabID.TryGetValue(TabID, out Location))
						locationByTabID.Remove(TabID);
					else
						Location = null;
				}

				if (!(Location is null))
				{
					lock (tabIdsByLocation)
					{
						if (tabIdsByLocation.TryGetValue(Location, out Dictionary<string, (string, string, string)[]> TabIDs))
						{
							if (TabIDs.Remove(TabID) && TabIDs.Count == 0)
								tabIdsByLocation.Remove(Location);
						}
					}
				}

				lock (usersByTabID)
				{
					if (usersByTabID.TryGetValue(TabID, out User))
						usersByTabID.Remove(TabID);
					else
						User = null;
				}

				if (!(User is null))
					RemoveUserTab(User, TabID);
			}
		}

		private static void RemoveUserTab(object User, string TabID)
		{
			Type UserType = User.GetType();

			lock (tabIdsByUser)
			{
				if (tabIdsByUser.TryGetValue(UserType, out Dictionary<object, Dictionary<string, (string, string, string)[]>> UserObjects) &&
					UserObjects.TryGetValue(User, out Dictionary<string, (string, string, string)[]> TabIDs))
				{
					if (TabIDs.Remove(TabID) && TabIDs.Count == 0 &&
						UserObjects.Remove(User) && UserObjects.Count == 0)
					{
						tabIdsByUser.Remove(UserType);
					}
				}
			}
		}

		private static Cache<string, ContentQueue> GetContentCache()
		{
			Cache<string, ContentQueue> Result = new Cache<string, ContentQueue>(int.MaxValue, TimeSpan.MaxValue, TimeSpan.FromSeconds(90), true);
			Result.Removed += ContentCacheItem_Removed;
			return Result;
		}

		private static async Task ContentCacheItem_Removed(object Sender, CacheItemEventArgs<string, ContentQueue> e)
		{
			if (e.Reason != RemovedReason.Manual)
			{
				try
				{
					HttpResponse Response = e.Value.Response;

					if (!(Response is null))
					{
						Response.ContentType = PlainTextCodec.DefaultContentType;
						await Response.Write("Request took too long to complete.");
						await Response.SendResponse();
					}
				}
				catch (Exception)
				{
					// Ignore
				}
			}
		}

		/// <summary>
		/// Reports asynchronously evaluated result back to a client.
		/// </summary>
		/// <param name="Id">Content ID</param>
		/// <param name="ContentType">Content-Type of result.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Result">Binary encoding of result.</param>
		public static Task ReportAsynchronousResult(string Id, string ContentType,
			bool ConstantBuffer, byte[] Result)
		{
			return ReportAsynchronousResult(Id, ContentType, ConstantBuffer, Result, false);
		}

		/// <summary>
		/// Reports asynchronously evaluated result back to a client.
		/// </summary>
		/// <param name="Id">Content ID</param>
		/// <param name="ContentType">Content-Type of result.</param>
		/// <param name="ConstantBuffer">If the contents of the buffer remains constant (true),
		/// or if the contents in the buffer may change after the call (false).</param>
		/// <param name="Result">Binary encoding of result.</param>
		/// <param name="More">If more responses for this ID is expected.</param>
		public static async Task ReportAsynchronousResult(string Id, string ContentType, 
			bool ConstantBuffer, byte[] Result, bool More)
		{
			try
			{
				HttpResponse Response;

				lock (requestsByContentID)
				{
					if (requestsByContentID.TryGetValue(Id, out ContentQueue Queue))
					{
						if (Queue.Response is null)
						{
							Queue.ContentType = ContentType;
							Queue.ConstantBuffer = ConstantBuffer;
							Queue.Content = Result;
							Queue.More = More;
							return;
						}

						Response = Queue.Response;

						if (More)
							Queue.Response = null;
						else
							requestsByContentID.Remove(Id);
					}
					else
					{
						Queue = new ContentQueue(Id)
						{
							ContentType = ContentType,
							ConstantBuffer = ConstantBuffer,
							Content = Result,
							More = More
						};

						requestsByContentID[Id] = Queue;
						return;
					}
				}

				Response.SetHeader("X-More", More ? "1" : "0");
				Response.ContentType = ContentType;
				await Response.Write(ConstantBuffer, Result, 0, Result.Length);
				await Response.SendResponse();
			}
			catch (Exception)
			{
				// Ignore
			}
		}

		/// <summary>
		/// Returns a list of resources that are currently open.
		/// </summary>
		/// <returns>List of resources that are currently open.</returns>
		public static string[] GetOpenLocations()
		{
			string[] Result;

			lock (tabIdsByLocation)
			{
				Result = new string[tabIdsByLocation.Count];
				tabIdsByLocation.Keys.CopyTo(Result, 0);
			}

			return Result;
		}

		/// <summary>
		/// Returns a list of active users
		/// </summary>
		/// <returns>List of active users.</returns>
		public static object[] GetActiveUsers()
		{
			List<object> Result = new List<object>();

			lock (tabIdsByUser)
			{
				foreach (KeyValuePair<Type, Dictionary<object, Dictionary<string, (string, string, string)[]>>> P in tabIdsByUser)
					Result.AddRange(P.Value.Keys);
			}

			return Result.ToArray();
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location)
		{
			return GetTabIDsForLocation(Location, Array.Empty<KeyValuePair<string, string>>());
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location, string QueryParameter1, string QueryParameterValue1)
		{
			return GetTabIDsForLocation(Location, new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <param name="QueryParameter2">Name of query parameter 2 in query filter.</param>
		/// <param name="QueryParameterValue2">Value of query parameter 2 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location, string QueryParameter1, string QueryParameterValue1,
			string QueryParameter2, string QueryParameterValue2)
		{
			return GetTabIDsForLocation(Location,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1),
				new KeyValuePair<string, string>(QueryParameter2, QueryParameterValue2));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <param name="QueryFilter">Query parameter filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location, params KeyValuePair<string, string>[] QueryFilter)
		{
			return GetTabIDsForLocation(Location, false, QueryFilter);
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location, bool IgnoreCase,
			string QueryParameter1, string QueryParameterValue1)
		{
			return GetTabIDsForLocation(Location, IgnoreCase, new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <param name="QueryParameter2">Name of query parameter 2 in query filter.</param>
		/// <param name="QueryParameterValue2">Value of query parameter 2 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location, bool IgnoreCase,
			string QueryParameter1, string QueryParameterValue1,
			string QueryParameter2, string QueryParameterValue2)
		{
			return GetTabIDsForLocation(Location, IgnoreCase,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1),
				new KeyValuePair<string, string>(QueryParameter2, QueryParameterValue2));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a particular resource.
		/// </summary>
		/// <param name="Location">Resource.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryFilter">Query parameter filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocation(string Location, bool IgnoreCase, params KeyValuePair<string, string>[] QueryFilter)
		{
			lock (tabIdsByLocation)
			{
				if (tabIdsByLocation.TryGetValue(Location, out Dictionary<string, (string, string, string)[]> TabIDs))
					return ProcessQueryFilterLocked(TabIDs, QueryFilter, IgnoreCase);
			}

			if (eventsByTabID.TryGetValue(Location, out TabQueue Queue))
			{
				return ProcessQueryFilterLocked(new Dictionary<string, (string, string, string)[]>()
				{
					{ Location, Queue.Query }
				}, QueryFilter, IgnoreCase);
			}
			else
				return Array.Empty<string>();
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User)
		{
			return GetTabIDsForUser(User, null, false, Array.Empty<KeyValuePair<string, string>>());
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="QueryFilter">Query parameter filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, params KeyValuePair<string, string>[] QueryFilter)
		{
			return GetTabIDsForUser(User, null, false, QueryFilter);
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, bool IgnoreCase,
			string QueryParameter1, string QueryParameterValue1)
		{
			return GetTabIDsForUser(User, IgnoreCase, new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <param name="QueryParameter2">Name of query parameter 2 in query filter.</param>
		/// <param name="QueryParameterValue2">Value of query parameter 2 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, bool IgnoreCase,
			string QueryParameter1, string QueryParameterValue1,
			string QueryParameter2, string QueryParameterValue2)
		{
			return GetTabIDsForUser(User, IgnoreCase,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1),
				new KeyValuePair<string, string>(QueryParameter2, QueryParameterValue2));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryFilter">Query parameter filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, bool IgnoreCase, params KeyValuePair<string, string>[] QueryFilter)
		{
			return GetTabIDsForUser(User, null, IgnoreCase, QueryFilter);
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location)
		{
			return GetTabIDsForUser(User, Location, Array.Empty<KeyValuePair<string, string>>());
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location,
			string QueryParameter1, string QueryParameterValue1)
		{
			return GetTabIDsForUser(User, Location,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <param name="QueryParameter2">Name of query parameter 2 in query filter.</param>
		/// <param name="QueryParameterValue2">Value of query parameter 2 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location,
			string QueryParameter1, string QueryParameterValue1,
			string QueryParameter2, string QueryParameterValue2)
		{
			return GetTabIDsForUser(User, Location,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1),
				new KeyValuePair<string, string>(QueryParameter2, QueryParameterValue2));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <param name="QueryFilter">Query parameter filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location, params KeyValuePair<string, string>[] QueryFilter)
		{
			return GetTabIDsForUser(User, Location, false, QueryFilter);
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location, bool IgnoreCase,
			string QueryParameter1, string QueryParameterValue1)
		{
			return GetTabIDsForUser(User, Location, IgnoreCase,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryParameter1">Name of query parameter 1 in query filter.</param>
		/// <param name="QueryParameterValue1">Value of query parameter 1 in query filter.</param>
		/// <param name="QueryParameter2">Name of query parameter 2 in query filter.</param>
		/// <param name="QueryParameterValue2">Value of query parameter 2 in query filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location, bool IgnoreCase,
			string QueryParameter1, string QueryParameterValue1,
			string QueryParameter2, string QueryParameterValue2)
		{
			return GetTabIDsForUser(User, Location, IgnoreCase,
				new KeyValuePair<string, string>(QueryParameter1, QueryParameterValue1),
				new KeyValuePair<string, string>(QueryParameter2, QueryParameterValue2));
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that a specific user views.
		/// </summary>
		/// <param name="User">User object.</param>
		/// <param name="Location">If restricting the tabs to a given location.</param>
		/// <param name="IgnoreCase">If tag values are case insensitive.</param>
		/// <param name="QueryFilter">Query parameter filter.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForUser(object User, string Location, bool IgnoreCase, params KeyValuePair<string, string>[] QueryFilter)
		{
			User = UserId(User);
			Type T = User.GetType();
			string[] Result;

			lock (tabIdsByUser)
			{
				if (tabIdsByUser.TryGetValue(T, out Dictionary<object, Dictionary<string, (string, string, string)[]>> UserObjects) &&
					UserObjects.TryGetValue(User, out Dictionary<string, (string, string, string)[]> TabIDs))
				{
					Result = ProcessQueryFilterLocked(TabIDs, QueryFilter, IgnoreCase);
				}
				else
					return Array.Empty<string>();
			}

			if (string.IsNullOrEmpty(Location))
				return Result;

			List<string> Result2 = new List<string>();

			lock (tabIdsByLocation)
			{
				if (tabIdsByLocation.TryGetValue(Location, out Dictionary<string, (string, string, string)[]> TabIDs))
				{
					foreach (string TabID in Result)
					{
						if (TabIDs.ContainsKey(TabID))
							Result2.Add(TabID);
					}
				}
			}

			return Result2.ToArray();
		}

		private static string[] ProcessQueryFilterLocked(Dictionary<string, (string, string, string)[]> TabIDs,
			KeyValuePair<string, string>[] QueryFilter, bool IgnoreCase)
		{
			string[] Result;

			if (QueryFilter is null || QueryFilter.Length == 0)
			{
				Result = new string[TabIDs.Count];
				TabIDs.Keys.CopyTo(Result, 0);
			}
			else
			{
				List<string> Match = new List<string>();
				bool Found;
				bool IsMatch;

				foreach (KeyValuePair<string, (string, string, string)[]> P in TabIDs)
				{
					IsMatch = true;

					foreach (KeyValuePair<string, string> Q in QueryFilter)
					{
						if (Q.Value is null)
						{
							Found = true;

							if (!(P.Value is null))
							{
								foreach ((string, string, string) Q2 in P.Value)
								{
									if (Q2.Item1 == Q.Key)
									{
										Found = false;
										break;
									}
								}
							}

							if (!Found)
							{
								IsMatch = false;
								break;
							}
						}
						else
						{
							Found = false;

							if (!(P.Value is null))
							{
								foreach ((string, string, string) Q2 in P.Value)
								{
									if (Q2.Item1 == Q.Key &&
										(string.Compare(Q2.Item2, Q.Value, IgnoreCase) == 0 ||
										string.Compare(Q2.Item3, Q.Value, IgnoreCase) == 0))
									{
										Found = true;
										break;
									}
								}
							}

							if (!Found)
							{
								IsMatch = false;
								break;
							}
						}
					}

					if (IsMatch)
						Match.Add(P.Key);
				}

				Result = Match.ToArray();
			}

			return Result;
		}

		/// <summary>
		/// Gets the Tab IDs of all tabs that display a set of resources.
		/// </summary>
		/// <param name="Locations">Resources.</param>
		/// <returns>Tab IDs</returns>
		public static string[] GetTabIDsForLocations(params string[] Locations)
		{
			switch (Locations.Length)
			{
				case 0:
					return Array.Empty<string>();

				case 1:
					return GetTabIDsForLocation(Locations[0]);

				default:
					Dictionary<string, bool> Result = new Dictionary<string, bool>();

					lock (tabIdsByLocation)
					{
						foreach (string Location in Locations)
						{
							if (tabIdsByLocation.TryGetValue(Location, out Dictionary<string, (string, string, string)[]> TabIDs))
							{
								foreach (string TabID in TabIDs.Keys)
									Result[TabID] = true;
							}
						}
					}

					string[] Result2 = new string[Result.Count];
					Result.Keys.CopyTo(Result2, 0);

					return Result2;
			}
		}

		/// <summary>
		/// Gets all open Tab IDs.
		/// </summary>
		/// <returns>Tab IDs.</returns>
		public static string[] GetTabIDs()
		{
			string[] Result;

			lock (locationByTabID)
			{
				Result = new string[locationByTabID.Count];
				locationByTabID.Keys.CopyTo(Result, 0);
			}

			return Result;
		}

		/// <summary>
		/// Gets all open Tab IDs for logged in users.
		/// </summary>
		/// <returns>Tab IDs.</returns>
		public static string[] GetTabIDsForUsers()
		{
			Dictionary<string, bool> Result = new Dictionary<string, bool>();

			lock (tabIdsByUser)
			{
				foreach (Dictionary<object, Dictionary<string, (string, string, string)[]>> P in tabIdsByUser.Values)
				{
					foreach (Dictionary<string, (string, string, string)[]> P2 in P.Values)
					{
						foreach (string TabID in P2.Keys)
							Result[TabID] = true;
					}
				}
			}

			string[] Result2 = new string[Result.Count];
			Result.Keys.CopyTo(Result2, 0);
			return Result2;
		}

		/// <summary>
		/// Gets information about a Tab, given its ID.
		/// </summary>
		/// <param name="TabID">Tab ID</param>
		/// <returns>Tab information, if found, null otherwise.</returns>
		public static TabInformation GetTabIDInformation(string TabID)
		{
			if (eventsByTabID.TryGetValue(TabID, out TabQueue Queue))
			{
				Queue.RefreshSession();
				return new TabInformation(Queue);
			}
			else
				return null;
		}

		/// <summary>
		/// Information about a tab.
		/// </summary>
		public class TabInformation
		{
			/// <summary>
			/// Information about a tab.
			/// </summary>
			/// <param name="Queue">Queue object.</param>
			internal TabInformation(TabQueue Queue)
			{
				this.TabID = Queue.TabID;
				this.SessionID = Queue.SessionID;
				this.Session = Queue.Session;
				this.Uri = Queue.Uri;

				this.Query = new Dictionary<string, string>();

				if (!(Queue.Query is null))
				{
					foreach ((string, string, string) Rec in Queue.Query)
						this.Query[Rec.Item1] = Rec.Item3;
				}
			}

			/// <summary>
			/// Tab ID
			/// </summary>
			public string TabID { get; }

			/// <summary>
			/// Session ID
			/// </summary>
			public string SessionID { get; }

			/// <summary>
			/// Session variables
			/// </summary>
			public SessionVariables Session { get; }

			/// <summary>
			/// URI being viewed
			/// </summary>
			public Uri Uri { get; }

			/// <summary>
			/// Query parameters.
			/// </summary>
			public Dictionary<string, string> Query { get; }
		}

		internal class TabQueue : IDisposableAsync
		{
			private WebSocket webSocket;

			public string TabID;
			public string SessionID;
			public SessionVariables Session;
			public MultiReadSingleWriteObject SyncObj;
			public LinkedList<string> Queue = new LinkedList<string>();
			public HttpResponse Response = null;
			public bool ResponseOverTcp = false;	// If Response is sent over a TCP connection (and not over HTTPX, for instance).
			public Uri Uri = null;
			public DateTime KeepAliveUntil = DateTime.MinValue;
			public DateTime LastActivity = DateTime.Now;	// Last registration, poll or ping from the client, or when its web socket was closed.
			public DateTime LastProbe = DateTime.MinValue;
			public bool WebSocketKeepAlive = false;
			public (string, string, string)[] Query = null;
			private bool disposeSession;

			public TabQueue(string ID, string SessionID, SessionVariables Session, bool DisposeSession)
			{
				this.SyncObj = new MultiReadSingleWriteObject(this);
				this.TabID = ID;
				this.SessionID = SessionID;
				this.Session = Session;
				this.disposeSession = DisposeSession;
			}

			/// <summary>
			/// Sets the session of the tab.
			/// </summary>
			/// <param name="SessionID">Session ID</param>
			/// <param name="Session">Session variables.</param>
			public void SetSession(string SessionID, SessionVariables Session)
			{
				if (Session is null || (Session == this.Session && SessionID == this.SessionID))
					return;

				SessionVariables Prev = this.disposeSession ? this.Session : null;

				this.SessionID = SessionID;
				this.Session = Session;
				this.disposeSession = false;

				Prev?.Dispose();
			}

			/// <summary>
			/// Updates the reference to the session, if the session has been recreated under the
			/// same session ID, for instance after a timeout, or after sessions have been cleared.
			/// </summary>
			/// <returns>If the reference was updated.</returns>
			public bool RefreshSession()
			{
				if (this.disposeSession || string.IsNullOrEmpty(this.SessionID))
					return false;

				SessionVariables Session = Gateway.HttpServer?.GetSession(this.SessionID, false);
				if (Session is null || Session == this.Session)
					return false;

				this.Session = Session;
				return true;
			}

			/// <summary>
			/// Tries to get exclusive access to the queue.
			/// </summary>
			/// <returns>If access was granted. False is returned if the queue has been disposed,
			/// or if access could not be granted in time.</returns>
			public async Task<bool> TryBeginWrite()
			{
				MultiReadSingleWriteObject Obj = this.SyncObj;

				if (Obj is null)
					return false;

				try
				{
					return await Obj.TryBeginWrite(10000);
				}
				catch (ObjectDisposedException)
				{
					return false;
				}
			}

			/// <summary>
			/// Ends exclusive access to the queue.
			/// </summary>
			public async Task EndWrite()
			{
				MultiReadSingleWriteObject Obj = this.SyncObj;

				if (!(Obj is null))
				{
					try
					{
						await Obj.EndWrite();
					}
					catch (ObjectDisposedException)
					{
						// Queue has been disposed.
					}
				}
			}

			public WebSocket WebSocket
			{
				get => this.webSocket;
				set
				{
					if (this.webSocket != value)
					{
						if (!(this.webSocket is null))
							this.webSocket.Heartbeat -= this.Ping;

						this.webSocket = value;

						if (!(this.webSocket is null))
							this.webSocket.Heartbeat += this.Ping;
					}
				}
			}

			[Obsolete("Use DisposeAsync instead.")]
			public void Dispose()
			{
				this.DisposeAsync().Wait();
			}

			public async Task DisposeAsync()
			{
				this.WebSocket = null;

				await this.TryBeginWrite();

				this.SyncObj?.Dispose();
				this.SyncObj = null;

				if (this.disposeSession)
				{
					this.Session?.Dispose();
					this.Session = null;
				}

				this.Queue?.Clear();
			}

			private Task Ping(object Sender, WebSocketEventArgs e)
			{
				eventsByTabID.Ping(this.TabID);
				this.LastActivity = DateTime.Now;
				this.Ping();
				return Task.CompletedTask;
			}

			/// <summary>
			/// Keeps the session of the tab alive.
			/// </summary>
			public void Ping()
			{
				this.RefreshSession();	// Getting the session keeps it alive.
			}
		}

		private class ContentQueue
		{
			public string ContentID;
			public string ContentType;
			public HttpResponse Response = null;
			public bool ConstantBuffer;
			public byte[] Content = null;
			public bool More = false;

			public ContentQueue(string ID)
			{
				this.ContentID = ID;
			}
		}

		/// <summary>
		/// Puses an event to a set of Tabs, given their Tab IDs.
		/// </summary>
		/// <param name="TabIDs">Tab IDs.</param>
		/// <param name="Type">Event Type.</param>
		/// <param name="Data">Event Data.</param>
		/// <returns>Number of tabs event is actually sent to.</returns>
		public static Task<int> PushEvent(string[] TabIDs, string Type, object Data)
		{
			if (Data is string s)
				return PushEvent(TabIDs, Type, s, false, null, null);
			else
			{
				s = JSON.Encode(Data, false);
				return PushEvent(TabIDs, Type, s, true, null, null);
			}
		}

		/// <summary>
		/// Puses an event to a set of Tabs, given their Tab IDs.
		/// </summary>
		/// <param name="TabIDs">Tab IDs.</param>
		/// <param name="Type">Event Type.</param>
		/// <param name="Data">Event Data (as plain text).</param>
		/// <returns>Number of tabs event is actually sent to.</returns>
		public static Task<int> PushEvent(string[] TabIDs, string Type, string Data)
		{
			return PushEvent(TabIDs, Type, Data, false, null, null);
		}

		/// <summary>
		/// Puses an event to a set of Tabs, given their Tab IDs.
		/// </summary>
		/// <param name="TabIDs">Tab IDs.</param>
		/// <param name="Type">Event Type.</param>
		/// <param name="Data">Event Data (as plain text, or as JSON).</param>
		/// <param name="DataIsJson">If <paramref name="Data"/> is JSON or plain text.</param>
		/// <returns>Number of tabs event is actually sent to.</returns>
		public static Task<int> PushEvent(string[] TabIDs, string Type, string Data, bool DataIsJson)
		{
			return PushEvent(TabIDs, Type, Data, DataIsJson, null, null);
		}

		/// <summary>
		/// Puses an event to a set of Tabs, given their Tab IDs.
		/// </summary>
		/// <param name="TabIDs">Tab IDs.</param>
		/// <param name="Type">Event Type.</param>
		/// <param name="Data">Event Data (as plain text, or as JSON).</param>
		/// <param name="DataIsJson">If <paramref name="Data"/> is JSON or plain text.</param>
		/// <param name="UserVariable">Optional user variable. If provided, event is only pushed to clients with a session contining a variable 
		/// named <paramref name="UserVariable"/> having a value derived from <see cref="IUser"/>.</param>
		/// <param name="Privileges">Optional privileges. If provided, event is only pushed to clients with a user variable having
		/// the following set of privileges.</param>
		/// <returns>Number of tabs event is actually sent to.</returns>
		public static async Task<int> PushEvent(string[] TabIDs, string Type, string Data, bool DataIsJson, string UserVariable, params string[] Privileges)
		{
			int Result = 0;

			try
			{
				StringBuilder Json = new StringBuilder();

				Json.Append("{\"type\":\"");
				Json.Append(Type);
				Json.Append("\",\"data\":");

				if (DataIsJson)
					Json.Append(Data);
				else
				{
					Json.Append('"');
					Json.Append(JSON.Encode(Data));
					Json.Append('"');
				}

				Json.Append('}');

				string s = Json.ToString();

				TabIDs ??= eventsByTabID.GetKeys();

				foreach (string TabID in TabIDs)
				{
					if (TabID is null || !eventsByTabID.TryGetValue(TabID, out TabQueue Queue))
						continue;

					try
					{
						if (await PushEvent(Queue, s, UserVariable, Privileges))
							Result++;
					}
					catch (Exception ex)
					{
						Log.Exception(ex);	// Event is still pushed to the remaining tabs.
					}
				}
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}

			return Result;
		}

		private static async Task<bool> PushEvent(TabQueue Queue, string Event, string UserVariable, string[] Privileges)
		{
			if (!string.IsNullOrEmpty(UserVariable) &&
				!HasUser(Queue.Session, UserVariable, Privileges) &&
				!(Queue.RefreshSession() && HasUser(Queue.Session, UserVariable, Privileges)))
			{
				return false;
			}

			if (!await Queue.TryBeginWrite())
				return !(Queue.SyncObj is null);

			bool Expired = false;

			try
			{
				WebSocket Socket = Queue.WebSocket;
				HttpResponse Response;

				if (!(Socket is null))
				{
					if (!await Socket.Send(Event, 4096))
					{
						// Web socket closed. Event is delivered when the tab registers again.

						Queue.WebSocket = null;
						Queue.LastActivity = DateTime.Now;
						Queue.Queue.AddLast(Event);
					}
				}
				else if (!((Response = Queue.Response) is null))
				{
					Queue.Response = null;
					timeoutByTabID.Remove(Queue.TabID);

					try
					{
						if (HasDisconnected(Queue, Response))
							Queue.Queue.AddLast(Event);	// Event is returned when the tab polls again.
						else
						{
							await Response.Write("[" + Event + "]");
							await Response.SendResponse();
						}
					}
					catch (Exception)
					{
						Queue.Queue.AddLast(Event);	// Event is returned when the tab polls again.
					}
					finally
					{
						await Response.DisposeAsync();
					}
				}
				else
				{
					lock (eventsByTabID)	// Registrations and removals of tabs are synchronized. See Register().
					{
						if (Queue.KeepAliveUntil < DateTime.Now &&
							DateTime.Now.Subtract(Queue.LastActivity).TotalSeconds >= TabIdCacheTimeoutSeconds)
						{
							// The tab has not been heard from, and is not kept alive. Pushing events to
							// it does not keep it alive.

							eventsByTabID.Remove(new KeyValuePair<string, TabQueue>(Queue.TabID, Queue));
							Expired = true;
						}
						else
							Queue.Queue.AddLast(Event);
					}
				}
			}
			finally
			{
				await Queue.EndWrite();
			}

			return !Expired;
		}

		/// <summary>
		/// Checks if the client waiting for a long-polling response is known to have disconnected,
		/// for instance after leaving the page.
		/// </summary>
		/// <param name="Queue">Tab queue.</param>
		/// <param name="Response">Pending response.</param>
		/// <returns>If the client has disconnected.</returns>
		private static bool HasDisconnected(TabQueue Queue, HttpResponse Response)
		{
			if (Response.Request?.Http2Stream?.State == StreamState.Closed)
				return true;	// HTTP/2 stream reset by the client.

			return Queue.ResponseOverTcp && !(Response.ClientConnection?.Connected ?? false);
		}

		private static bool HasUser(SessionVariables Session, string UserVariable, string[] Privileges)
		{
			if (Session is null ||
				!Session.TryGetVariable(UserVariable, out Variable v) ||
				!(v.ValueObject is IUser User))
			{
				return false;
			}

			if (!(Privileges is null))
			{
				foreach (string Privilege in Privileges)
				{
					if (!User.HasPrivilege(Privilege))
						return false;
				}
			}

			return true;
		}

	}
}
