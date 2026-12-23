using System;
using System.Threading.Tasks;

namespace Waher.Networking.XMPP
{
	/// <summary>
	/// Inteface to internal properties of the <see cref="XmppClient"/>, for use by instantiated alternative transports.
	/// </summary>
    public class XmppBindingInterface
    {
		private readonly XmppClient client;
		private readonly XmppConnection connection;

		internal XmppBindingInterface(XmppClient Client, XmppConnection Connection)
		{
			this.client = Client;
			this.connection = Connection;
		}

		/// <summary>
		/// Stream header string.
		/// </summary>
		public string StreamHeader
		{
			get { return this.client.StreamHeader; }
			set
			{
				if (this.client.IsCurrent(this.connection))
					this.client.StreamHeader = value;
			}
		}

		/// <summary>
		/// Stream Footer string.
		/// </summary>
		public string StreamFooter
		{
			get { return this.client.StreamFooter; }
			set
			{
				if (this.client.IsCurrent(this.connection))
					this.client.StreamFooter = value;
			}
		}

		/// <summary>
		/// When next ping is due.
		/// </summary>
		public DateTime NextPing
		{
			get { return this.client.NextPing; }
			set
			{
				if (this.client.IsCurrent(this.connection))
					this.client.NextPing = value;
			}
		}

		/// <summary>
		/// Report an error on the connection. If the client has closed the connection, or made a new one, the error is
		/// ignored.
		/// </summary>
		/// <param name="ex">Exception causing the error.</param>
		public Task ConnectionError(Exception ex)
		{
			return this.client.ConnectionError(this.connection, ex);
		}

	}
}
