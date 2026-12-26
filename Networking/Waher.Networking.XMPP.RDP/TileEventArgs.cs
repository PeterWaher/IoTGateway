using System;

namespace Waher.Networking.XMPP.RDP
{
	/// <summary>
	/// Event arguments for tile events.
	/// </summary>
	public class TileEventArgs : EventArgs
	{
		private readonly RemoteDesktopSession session;
		private readonly int x;
		private readonly int y;
		private string tileBase64;
		private byte[] tile;

		/// <summary>
		/// Event arguments for tile events.
		/// </summary>
		/// <param name="Session">Remote Desktop session.</param>
		/// <param name="X">Tile X-coordinate of remote desktop screen.</param>
		/// <param name="Y">Tile Y-coordinate of remote desktop screen.</param>
		/// <param name="TileBase64">PNG of tile being updated, base64-encoded.</param>
		public TileEventArgs(RemoteDesktopSession Session, int X, int Y, string TileBase64)
		{
			this.session = Session;
			this.x = X;
			this.y = Y;
			this.tileBase64 = TileBase64;
		}

		/// <summary>
		/// Event arguments for tile events.
		/// </summary>
		/// <param name="Session">Remote Desktop session.</param>
		/// <param name="X">Tile X-coordinate of remote desktop screen.</param>
		/// <param name="Y">Tile Y-coordinate of remote desktop screen.</param>
		/// <param name="Tile">PNG of tile being updated.</param>
		public TileEventArgs(RemoteDesktopSession Session, int X, int Y, byte[] Tile)
		{
			this.session = Session;
			this.x = X;
			this.y = Y;
			this.tile = Tile;
		}

		/// <summary>
		/// Remote Desktop session.
		/// </summary>
		public RemoteDesktopSession Session => this.session;

		/// <summary>
		/// PNG of tile being updated.
		/// </summary>
		public byte[] Tile => this.tile ??= Convert.FromBase64String(this.tileBase64);

		/// <summary>
		/// PNG of tile being updated, base64-encoded.
		/// </summary>
		public string TileBase64 => this.tileBase64 ??= Convert.ToBase64String(this.tile);

		/// <summary>
		/// Tile X-coordinate of remote desktop screen.
		/// </summary>
		public int X => this.x;

		/// <summary>
		/// Tile Y-coordinate of remote desktop screen.
		/// </summary>
		public int Y => this.y;
	}
}
