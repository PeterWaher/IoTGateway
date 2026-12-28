using System;

namespace Waher.Networking.XMPP.MUC
{
	/// <summary>
	/// Event arguments for events about a MUC room.
	/// </summary>
	public class RoomEventArgs : EventArgs
	{
		private readonly string roomId;
		private readonly string domain;

		/// <summary>
		/// Event arguments for events about a MUC room.
		/// </summary>
		/// <param name="RoomId">Room ID</param>
		/// <param name="Domain">Domain hosting the room.</param>
		public RoomEventArgs(string RoomId, string Domain)
		{
			this.roomId = RoomId;
			this.domain = Domain;
		}

		/// <summary>
		/// Room ID
		/// </summary>
		public string RoomId => this.roomId;

		/// <summary>
		/// Domain hosting the room.
		/// </summary>
		public string Domain => this.domain;

		/// <summary>
		/// Address of the room.
		/// </summary>
		public string RoomJid => this.roomId + "@" + this.domain;
	}
}
