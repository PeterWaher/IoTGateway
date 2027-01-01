using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using Waher.Script;
using Waher.Script.Exceptions;
using Waher.Script.Objects;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Collection of session variables.
	/// </summary>
	public class SessionVariables : Variables, IDisposable
	{
		private const int maxPendingPosts = 10;		// Clients do not have to request the pages they are redirected to.
		private const int maxPendingMinutes = 5;

		private static readonly Variables globalVariables = new Variables();
		private static readonly ObjectValue globalVariablesElement = new ObjectValue(globalVariables);

		private readonly SemaphoreSlim semaphore = new SemaphoreSlim(1);
		private List<PendingPost> pendingPosts = null;
		private PostedInformation lastPost = null;
		private HttpRequest currentRequest = null;
		private HttpResponse currentResponse = null;
		private Variables currentPageVariables = null;
		private ObjectValue currentPageVariablesElement = ObjectValue.Null;
		private string currentPageUrl = null;
		private bool locked = false;
		private bool disposed = false;

		/// <summary>
		/// Collection of session variables.
		/// </summary>
		public SessionVariables(params Variable[] Variables)
			: base(Variables)
		{
		}

		/// <summary>
		/// Reference to global collection of variables.
		/// </summary>
		public static Variables GlobalVariables => globalVariables;

		/// <summary>
		/// Script element with reference to global collection of variables.
		/// </summary>
		public static ObjectValue GlobalVariablesElement => globalVariablesElement;

		/// <summary>
		/// Information about content posted to the resource being requested, or null if none.
		/// If the client is redirected to the page it posted the content to (the PRG pattern),
		/// the content is available when the client requests the page.
		///
		/// Note: This value is only valid during the execution of the resource verb handler
		/// method. If the resource is asynchronous and continues returning the response
		/// after the method returns, the property will be null or contain a reference to
		/// content posted in another request.
		/// </summary>
		public PostedInformation LastPost
		{
			get => this.lastPost;
			set => this.lastPost = value;
		}

		/// <summary>
		/// Keeps content posted to a page, until the client requests the page it is redirected to (the PRG pattern).
		///
		/// Note: The collection must be locked when this method is called.
		/// </summary>
		/// <param name="Posted">Posted content.</param>
		/// <param name="LoggedIn">If the client had logged in when the content was posted.</param>
		internal void AddPendingPost(PostedInformation Posted, bool LoggedIn)
		{
			string Query = Posted.Referer;
			int i = Query.IndexOf('#');
			if (i >= 0)
				Query = Query.Substring(0, i);

			i = Query.IndexOf('?');
			Query = i < 0 ? string.Empty : Query.Substring(i + 1);

			// If the user clicks twice on a button, the form is posted twice, but must only be processed once.

			this.RemovePendingPost(Posted.Resource, Query, out _);

			if (this.pendingPosts is null)
				this.pendingPosts = new List<PendingPost>();
			else if (this.pendingPosts.Count >= maxPendingPosts)
				this.pendingPosts.RemoveAt(0);

			this.pendingPosts.Add(new PendingPost()
			{
				Posted = Posted,
				Query = NormalizeQuery(Query),
				LoggedIn = LoggedIn,
				Created = DateTime.UtcNow
			});
		}

		/// <summary>
		/// Gets content posted to a page, when the client requests the page. The content is only returned once.
		///
		/// Note: The collection must be locked when this method is called.
		/// </summary>
		/// <param name="Resource">Requested resource.</param>
		/// <param name="Query">Query string of the request. It can define what the page changes, and must therefore be the
		/// same as when the content was posted.</param>
		/// <param name="LoggedIn">If the client had logged in when the content was posted.</param>
		/// <returns>Posted content, or null if none.</returns>
		internal PostedInformation RemovePendingPost(string Resource, string Query, out bool LoggedIn)
		{
			PostedInformation Result = null;

			LoggedIn = false;

			if (this.pendingPosts is null)
				return Result;

			DateTime Now = DateTime.UtcNow;
			int i = this.pendingPosts.Count;

			Query = NormalizeQuery(Query);

			while (--i >= 0)
			{
				PendingPost Pending = this.pendingPosts[i];

				if (Math.Abs((Now - Pending.Created).TotalMinutes) >= maxPendingMinutes)
					this.pendingPosts.RemoveAt(i);
				else if (Pending.Query == Query && string.Compare(Pending.Posted.Resource, Resource, true) == 0)
				{
					this.pendingPosts.RemoveAt(i);
					Result = Pending.Posted;
					LoggedIn = Pending.LoggedIn;
				}
			}

			if (this.pendingPosts.Count == 0)
				this.pendingPosts = null;

			return Result;
		}

		/// <summary>
		/// Encodes the parameters of a query string in the same way. Clients can encode them differently when they are redirected.
		/// </summary>
		/// <param name="Query">Query string.</param>
		/// <returns>Normalized query string.</returns>
		private static string NormalizeQuery(string Query)
		{
			string[] Parameters = Query.Split('&');
			int i, c = Parameters.Length;

			for (i = 0; i < c; i++)
				Parameters[i] = HttpUtility.UrlEncode(HttpUtility.UrlDecode(Parameters[i]));

			return string.Join("&", Parameters);
		}

		private class PendingPost
		{
			public PostedInformation Posted;
			public string Query;
			public bool LoggedIn;
			public DateTime Created;
		}

		/// <summary>
		/// Reference to current request. 
		/// 
		/// Note: This value is only valid during the execution of the resource verb handler 
		/// method. If the resource is asynchronous and continues returning the response 
		/// after the method returns, the property will be null or contain a reference to 
		/// another request.
		/// </summary>
		public HttpRequest CurrentRequest
		{
			get => this.currentRequest;
			set => this.currentRequest = value;
		}

		/// <summary>
		/// Reference to current response.
		/// 
		/// Note: This value is only valid during the execution of the resource verb handler 
		/// method. If the resource is asynchronous and continues returning the response 
		/// after the method returns, the property will be null or contain a reference to 
		/// another request.
		/// </summary>
		public HttpResponse CurrentResponse
		{
			get => this.currentResponse;
			set => this.currentResponse = value;
		}

		/// <summary>
		/// Reference to current page collection of variables.
		/// </summary>
		public Variables CurrentPageVariables
		{
			get => this.currentPageVariables;
			set
			{
				this.currentPageVariables = value;
				this.currentPageVariablesElement = this.currentPageVariables is null ?
					ObjectValue.Null : new ObjectValue(this.currentPageVariables);
			}
		}

		/// <summary>
		/// If the session variables are currently locked.
		/// </summary>
		public bool Locked => this.locked;

		/// <summary>
		/// Script element with reference to current page collection of variables.
		/// </summary>
		public ObjectValue CurrentPageVariablesElement => this.currentPageVariablesElement;

		/// <summary>
		/// URL of current page.
		/// </summary>
		public string CurrentPageUrl
		{
			get => this.currentPageUrl;
			set => this.currentPageUrl = value;
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose"/>
		/// </summary>
		public void Dispose()
		{
			if (!this.disposed)
			{
				this.disposed = true;
				this.semaphore.Dispose();
			}
		}

		/// <summary>
		/// Locks the collection. The collection is by default thread safe. But if longer transactions require unique access,
		/// this method can be used to aquire such unique access. This works, as long as all callers that affect the corresponding
		/// state call this method also.
		/// 
		/// Each successful call to this method must be followed by exacty one call to <see cref="Release"/>.
		/// </summary>
		/// <exception cref="TimeoutException">If access to the collection was not granted in the alotted time</exception>
		public async Task LockAsync()
		{
			await this.LockAsync(30000);
		}

		/// <summary>
		/// Locks the collection. The collection is by default thread safe. But if longer transactions require unique access,
		/// this method can be used to aquire such unique access. This works, as long as all callers that affect the corresponding
		/// state call this method also.
		/// 
		/// Each successful call to this method must be followed by exacty one call to <see cref="Release"/>.
		/// </summary>
		/// <param name="Timeout">Timeout, in milliseconds. Default timeout is 30000 milliseconds (30 s).</param>
		/// <exception cref="TimeoutException">If access to the collection was not granted in the alotted time</exception>
		public async Task LockAsync(int Timeout)
		{
			if (this.Aborted)
				throw new ScriptAbortedException();

			if (this.disposed)
				throw new ObjectDisposedException(nameof(SessionVariables));

			if (!await this.semaphore.WaitAsync(Timeout))
				throw new TimeoutException("Unique access to variables connection was not granted.");

			this.locked = true;
		}

		/// <summary>
		/// Releases the collection, previously locked through a call to <see cref="LockAsync()"/>.
		/// </summary>
		public void Release()
		{
			if (this.disposed)
				throw new ObjectDisposedException(nameof(SessionVariables));

			this.semaphore.Release();
			this.locked = false;
		}

		/// <summary>
		/// Tries to get a variable object, given its name.
		/// </summary>
		/// <param name="Name">Variable name.</param>
		/// <param name="Variable">Variable, if found, or null otherwise.</param>
		/// <returns>If a variable with the corresponding name was found.</returns>
		public override bool TryGetVariable(string Name, out Variable Variable)
		{
			if (this.disposed)
			{
				Variable = null;
				return false;
			}

			if (base.TryGetVariable(Name, out Variable))
				return true;
			else
				return globalVariables.TryGetVariable(Name, out Variable);
		}

		/// <summary>
		/// If the collection contains a variable with a given name.
		/// </summary>
		/// <param name="Name">Variable name.</param>
		/// <returns>If a variable with that name exists.</returns>
		public override bool ContainsVariable(string Name)
		{
			if (this.disposed)
				return false;

			if (base.ContainsVariable(Name))
				return true;
			else
				return globalVariables.ContainsVariable(Name);
		}
	}
}
