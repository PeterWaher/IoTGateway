using System;
using System.Collections.Generic;
using Waher.Runtime.IO;

namespace Waher.Security.LoginMonitor
{
	/// <summary>
	/// Represents a login that a service makes on behalf of a client, for instance using credentials that a person has entered
	/// in a form. The server being logged in to sees the address of the service, not the address of the client.
	///
	/// The service sets <see cref="ConnectionId"/> when the connection has been opened, before it logs in. If the server runs
	/// in the same process, it calls <see cref="TryGetSource(string, out string)"/> to find out who is trying to log in, and
	/// counts failed attempts for this source. They then do not affect the service, or others that use the address of the
	/// service.
	/// </summary>
	/// <remarks>
	/// Failed attempts must always be counted for the source. Do not exempt connections from being audited because they are
	/// found here. If the service has connected to a server that is not to be trusted, the server can have returned the
	/// identity of another connection.
	/// </remarks>
	public class ForwardedLogin
	{
		private static readonly Dictionary<string, ForwardedLogin> logins = new Dictionary<string, ForwardedLogin>();

		private readonly string source;
		private string connectionId = null;

		/// <summary>
		/// Represents a login that a service makes on behalf of a client, for instance using credentials that a person has entered
		/// in a form. The server being logged in to sees the address of the service, not the address of the client.
		/// </summary>
		/// <param name="RemoteEndPoint">Remote endpoint of the client. The port number is not used.</param>
		/// <param name="Service">Name of the service that logs in.</param>
		public ForwardedLogin(string RemoteEndPoint, string Service)
		{
			this.source = RemoteEndPoint.RemovePortNumber() + " (" + Service + ")";
		}

		/// <summary>
		/// Who the login is made for: the remote endpoint of the client, followed by the name of the service within parentheses.
		///
		/// The attempts are counted separately from other logins made by the client. Its other successful logins, for instance
		/// each use of a valid access token, would otherwise give it more attempts. The client can also have the same address as
		/// the service.
		/// </summary>
		public string Source => this.source;

		/// <summary>
		/// Identity of the current connection. It must be a random identity, only known to the service and the server. Set the
		/// property to null when the login has been completed, or the connection has been closed.
		/// </summary>
		public string ConnectionId
		{
			get => this.connectionId;
			set
			{
				lock (logins)
				{
					if (!(this.connectionId is null) &&
						logins.TryGetValue(this.connectionId, out ForwardedLogin Login) &&
						Login == this)
					{
						logins.Remove(this.connectionId);
					}

					this.connectionId = string.IsNullOrEmpty(value) ? null : value;

					// The identity of a connection cannot be taken over by somebody else.

					if (!(this.connectionId is null) && !logins.ContainsKey(this.connectionId))
						logins[this.connectionId] = this;
				}
			}
		}

		/// <summary>
		/// Tries to get who is trying to log in, if the connection has been made by a service in the same process, on behalf
		/// of a client.
		/// </summary>
		/// <param name="ConnectionId">Identity of connection.</param>
		/// <param name="Source">Who the login is made for, if found, null otherwise.</param>
		/// <returns>If the connection has been made on behalf of a client.</returns>
		public static bool TryGetSource(string ConnectionId, out string Source)
		{
			if (!string.IsNullOrEmpty(ConnectionId))
			{
				lock (logins)
				{
					if (logins.TryGetValue(ConnectionId, out ForwardedLogin Login))
					{
						Source = Login.source;
						return true;
					}
				}
			}

			Source = null;
			return false;
		}

		/// <summary>
		/// Gets the remote endpoint of the client, from the source of a login. The limits defined for a client, and the
		/// information available about it, refer to its remote endpoint.
		/// </summary>
		/// <param name="Source">Source of a login. If the client has logged in itself, it is the remote endpoint.</param>
		/// <returns>Remote endpoint of the client.</returns>
		public static string GetRemoteEndPoint(string Source)
		{
			if (!string.IsNullOrEmpty(Source) && Source[Source.Length - 1] == ')')
			{
				int i = Source.LastIndexOf(" (", StringComparison.Ordinal);
				if (i > 0)
					return Source.Substring(0, i);
			}

			return Source;
		}
	}
}