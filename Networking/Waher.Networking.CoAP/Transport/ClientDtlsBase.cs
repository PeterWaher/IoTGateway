using System;
using System.Net;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Security.DTLS;
using Waher.Security.DTLS.Events;

namespace Waher.Networking.CoAP.Transport
{
	internal abstract class ClientDtlsBase : ClientBase
	{
		public DtlsOverUdp Dtls;

		public override void Dispose()
		{
			if (!(this.Dtls is null))
			{
				this.Dtls.Dispose();
				this.Dtls = null;
			}
		}

		public override bool IsEncrypted => true;

		public override void BeginReceive()
		{
			this.Dtls.OnDatagramReceived += this.Dtls_OnDatagramReceived;
			this.Dtls.DTLS.OnRemoteEndpointChanged += this.Dtls_OnRemoteEndpointChanged;
		}

		private async Task Dtls_OnRemoteEndpointChanged(object Sender, RemoteEndpointChangedEventArgs e)
		{
			try
			{
				if (e.OldRemoteEndpoint is IPEndPoint From && e.RemoteEndpoint is IPEndPoint To)
					await this.Endpoint.RemoteEndpointChanged(this, From, To, e);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private async Task Dtls_OnDatagramReceived(object Sender, UdpDatagramEventArgs e)
		{
			try
			{
				await this.Endpoint.Decode(e.DtlsOverUdp.Tag as ClientBase, e.Datagram, 
					e.RemoteEndpoint, e);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		public override async void BeginTransmit(Message Message)
		{
			try
			{
				await this.Dtls.Send(Message.encoded, Message.destination, Message.credentials,
					this.HandshakeCompleted, Message);
			}
			catch (Exception ex)
			{
				Log.Exception(ex);
			}
		}

		private async Task HandshakeCompleted(object Sender, UdpTransmissionEventArgs e)
		{
			if (!e.Successful)
				await this.Endpoint.Fail(this, (Message)e.State);
		}
	}
}
