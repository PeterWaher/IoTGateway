using Waher.Networking.XMPP.Events;

namespace Waher.Networking.XMPP.MUC
{
	/// <summary>
	/// Message from a MUC room occupant.
	/// </summary>
	public class RoomOccupantMessageEventArgs : RoomMessageEventArgs
	{
		private readonly string nickName;
		private readonly string realJid;

		/// <summary>
		/// Message from a MUC room occupant.
		/// </summary>
		/// <param name="e">Message event arguments.</param>
		/// <param name="RoomId">Room ID</param>
		/// <param name="Domain">Domain hosting the room.</param>
		/// <param name="NickName">Nick-name of occupant.</param>
		public RoomOccupantMessageEventArgs(MessageEventArgs e, string RoomId, 
			string Domain, string NickName)
			: this(e, RoomId, Domain, NickName, string.Empty)
		{
		}

		/// <summary>
		/// Message from a MUC room occupant.
		/// </summary>
		/// <param name="e">Message event arguments.</param>
		/// <param name="RoomId">Room ID</param>
		/// <param name="Domain">Domain hosting the room.</param>
		/// <param name="NickName">Nick-name of occupant.</param>
		/// <param name="RealJid">Real address of occupant, or the empty string if not known.</param>
		public RoomOccupantMessageEventArgs(MessageEventArgs e, string RoomId,
			string Domain, string NickName, string RealJid)
			: base(e, RoomId, Domain)
		{
			this.nickName = NickName;
			this.realJid = RealJid;
		}

		/// <summary>
		/// Nick-name of occupant.
		/// </summary>
		public string NickName => this.nickName;

		/// <summary>
		/// Real address of the occupant who sent the message, or the empty string, if it is not known who that is. It is the address the room has
		/// announced for the one who had the nick-name when the message was received. If the message states that it comes from someone else, the
		/// address is empty, since anyone can state anything in a message. It is also empty for errors, and for messages that have been
		/// delayed, such as those from the history of the room, since the nick-name can have belonged to someone else at the time. If it is not
		/// known which one of the occupant's connections sent the message, it is a Bare JID.
		/// </summary>
		public string RealJid => this.realJid;
	}
}
