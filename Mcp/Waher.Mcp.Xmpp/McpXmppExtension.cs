using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Waher.Networking.HTTP.JsonRpc;
using Waher.Networking.HTTP.JsonRpc.Transports;
using Waher.Networking.HTTP.OAuth;
using Waher.Networking.XMPP;
using Waher.Networking.XMPP.Events;
using Waher.Runtime.Cache;
using Waher.Runtime.Collections;

namespace Waher.Mcp.Xmpp
{
	/// <summary>
	/// Contains information about an MCP XMPP session.
	/// </summary>
	public class McpXmppExtension : IXmppExtension
	{
		private readonly IJsonRpcCall firstCall;
		private readonly Dictionary<string, long> sessionIds = new Dictionary<string, long>();
		private readonly Cache<string, IJsonRpcCall> lastCalls = new Cache<string, IJsonRpcCall>(100,
			TimeSpan.MaxValue, TimeSpan.FromHours(1));
		private long nrCalls = 0;
		private readonly Dictionary<string, PresenceEventArgs> subscriptionRequests =
			new Dictionary<string, PresenceEventArgs>(StringComparer.InvariantCultureIgnoreCase);
		private readonly Dictionary<string,  MessageRec> messagesById =
			new Dictionary<string, MessageRec>();
		private readonly ChunkedList<MessageRec> messages = new ChunkedList<MessageRec>();

		/// <summary>
		/// Contains information about an MCP XMPP session.
		/// </summary>
		/// <param name="Call">Request that generated the connection.</param>
		/// <param name="SessionId">Session creating the object.</param>
		public McpXmppExtension(IJsonRpcCall Call, string SessionId)
		{
			this.firstCall = Call;
			this.Register(Call, SessionId);
		}

		/// <summary>
		/// Implemented extensions.
		/// </summary>
		public string[] Extensions => new string[] { "MCP" };

		/// <summary>
		/// First call that generated the connection.
		/// </summary>
		public IJsonRpcCall FirstCall => this.firstCall;

		/// <summary>
		/// Registered session IDs. The most recently used session comes first.
		/// </summary>
		public string[] SessionIds
		{
			get
			{
				lock (this.sessionIds)
				{
					string[] Result = new string[this.sessionIds.Count];
					long[] LastCalls = new long[Result.Length];

					this.sessionIds.Keys.CopyTo(Result, 0);
					this.sessionIds.Values.CopyTo(LastCalls, 0);

					Array.Sort(LastCalls, Result);
					Array.Reverse(Result);

					return Result;
				}
			}
		}

		/// <summary>
		/// <see cref="IDisposable.Dispose()"/>
		/// </summary>
		public void Dispose()
		{
			this.lastCalls.Dispose();
		}

		/// <summary>
		/// Registers an MCP Session ID using the connection.
		/// </summary>
		/// <param name="SessionId">MCP Session ID</param>
		public void Register(string SessionId)
		{
			lock (this.sessionIds)
			{
				this.sessionIds[SessionId] = ++this.nrCalls;
			}
		}

		/// <summary>
		/// Registers a call made in an MCP Session using the connection.
		/// </summary>
		/// <param name="Call">JSON-RPC call. Can be null, if there is no call.</param>
		/// <param name="SessionId">MCP Session ID</param>
		public void Register(IJsonRpcCall? Call, string SessionId)
		{
			this.Register(SessionId);

			if (!(Call is null))
				this.lastCalls[SessionId] = Call;
		}

		/// <summary>
		/// Gets a call that can be used to send requests to the MCP client of a session.
		/// </summary>
		/// <param name="SessionId">MCP Session ID</param>
		/// <returns>Last call made in the session, if available, or the first call
		/// that generated the connection. Sessions can belong to different MCP servers.
		/// A session can only be reached using the MCP server it belongs to.</returns>
		public IJsonRpcCall GetCall(string SessionId)
		{
			return this.lastCalls.TryGetValue(SessionId, out IJsonRpcCall Call) ? Call : this.firstCall;
		}

		/// <summary>
		/// If an MCP Session ID has been registered using the connection.
		/// </summary>
		/// <param name="Session">JSON-RPC Session</param>
		public bool IsRegistered(IJsonRpcSession? Session)
		{
			if (Session is null)
				return false;
			else
				return this.IsRegistered(Session.SessionId);
		}

		/// <summary>
		/// If an MCP Session ID has been registered using the connection.
		/// </summary>
		/// <param name="SessionId">MCP Session ID</param>
		public bool IsRegistered(string SessionId)
		{
			lock (this.sessionIds)
			{
				return this.sessionIds.ContainsKey(SessionId);
			}
		}

		/// <summary>
		/// Adds a presence subscription request.
		/// </summary>
		/// <param name="e">Event arguments.</param>
		public void Add(PresenceEventArgs e)
		{
			lock (this.subscriptionRequests)
			{
				this.subscriptionRequests[e.FromBareJID] = e;
			}
		}

		/// <summary>
		/// Tries to get a pending presence subscription request for a given bare JID. 
		/// If found, the request is removed from the pending requests.
		/// </summary>
		/// <param name="BareJid">The bare JID of the presence subscription request.</param>
		/// <param name="e">The event arguments of the presence subscription request.</param>
		/// <returns>True if a pending presence subscription request was found; otherwise, 
		/// false.</returns>
		public bool TryGetPresenceSubscriptionRequest(string BareJid,
			[NotNullWhen(true)] out PresenceEventArgs? e)
		{
			lock (this.subscriptionRequests)
			{
				if (this.subscriptionRequests.TryGetValue(BareJid, out e))
				{
					this.subscriptionRequests.Remove(BareJid);
					return true;
				}
				else
					return false;
			}
		}

		/// <summary>
		/// Registers a new incoming message.
		/// </summary>
		/// <param name="Message">Message received.</param>
		/// <returns>Message ID</returns>
		public string Register(MessageEventArgs Message)
		{
			lock (this.messages)
			{
				string Id;

				do
				{
					Id = OAuth2Environment.GenerateRandomCode(16);
				}
				while (this.messagesById.ContainsKey(Id));

				MessageRec Rec = new MessageRec(Id, Message);

				this.messagesById[Id] = Rec;
				this.messages.Add(Rec);

				return Id;
			}
		}

		private class MessageRec
		{
			public MessageRec(string MessageId, MessageEventArgs Message)
			{
				this.MessageId = MessageId;
				this.Message = Message;
			}

			public MessageEventArgs Message;
			public string MessageId;

			public override bool Equals(object Obj)
			{
				return Obj is MessageRec Rec && this.MessageId.Equals(Rec.MessageId);
			}

			public override int GetHashCode()
			{
				return this.MessageId.GetHashCode();
			}
		}

		/// <summary>
		/// Tries to retrieve a message associated with a specified message identifier.
		/// </summary>
		/// <param name="MessageId">The identifier of the message to retrieve.</param>
		/// <param name="Pop">If the message should be removed, if found.</param>
		/// <returns>The message event arguments if found; otherwise, null.</returns>
		public MessageEventArgs? TryGetMessage(string MessageId, bool Pop)
		{
			lock (this.messages)
			{
				if (this.messagesById.TryGetValue(MessageId, out MessageRec? Rec))
				{
					if (Pop)
					{
						this.messagesById.Remove(MessageId);
						this.messages.Remove(Rec);
					}

					return Rec.Message;
				}
				else
					return null;
			}
		}

		/// <summary>
		/// Tries to retrieve the first message in the queue.
		/// </summary>
		/// <param name="Pop">If the message should be removed, if found.</param>
		/// <returns>The message event arguments if found; otherwise, null.</returns>
		public MessageEventArgs? TryGetFirstMessage(bool Pop)
		{
			lock (this.messages)
			{
				if (!this.messages.HasFirstItem)
					return null;

				if (!Pop)
					return this.messages.FirstItem.Message;
				else
				{
					MessageRec? Rec = this.messages.RemoveFirst();

					this.messagesById.Remove(Rec.MessageId);
					this.messages.Remove(Rec);
				
					return Rec.Message;
				}
			}
		}

		/// <summary>
		/// Gets the message identifiers of all registered messages, in order of reception.
		/// </summary>
		/// <returns>Message IDs in order of reception.</returns>
		public string[] GetMessageIds()
		{
			lock (this.messages)
			{
				int i, c = this.messages.Count;
				string[] Result = new string[c];

				for (i = 0; i < c; i++)
					Result[i] = this.messages[i].MessageId;

				return Result;
			}
		}
	}
}
