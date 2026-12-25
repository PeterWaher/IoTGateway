using System;
using Waher.Events;

namespace Waher.Networking.XMPP.Software
{
	/// <summary>
	/// Event arguments for events raised when a software package could not be downloaded, and a new attempt will be made later.
	/// </summary>
	public class PackageRetryEventArgs : EventArgs
	{
		private readonly Package package;
		private readonly GenericException error;
		private readonly TimeSpan delay;

		/// <summary>
		/// Event arguments for events raised when a software package could not be downloaded, and a new attempt will be made later.
		/// </summary>
		/// <param name="Package">Package information object.</param>
		/// <param name="Error">Why the package could not be downloaded.</param>
		/// <param name="Delay">Time until the next attempt.</param>
		public PackageRetryEventArgs(Package Package, GenericException Error, TimeSpan Delay)
		{
			this.package = Package;
			this.error = Error;
			this.delay = Delay;
		}

		/// <summary>
		/// Package information object.
		/// </summary>
		public Package Package => this.package;

		/// <summary>
		/// Why the package could not be downloaded. The tags contain the message, and the status code, if the server returned an error.
		/// </summary>
		public GenericException Error => this.error;

		/// <summary>
		/// Time until the next attempt.
		/// </summary>
		public TimeSpan Delay => this.delay;
	}
}
