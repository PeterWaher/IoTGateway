using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Waher.Security.ACME
{
	/// <summary>
	/// Abstract base class for all ACME resources.
	/// </summary>
    public abstract class AcmeResource : AcmeObject
    {
		private static readonly TimeSpan defaultPollingInterval = TimeSpan.FromSeconds(2);
		private static readonly TimeSpan minimumPollingInterval = TimeSpan.FromSeconds(1);

		private readonly Uri accountLocation;
		private Uri location = null;

		/// <summary>
		/// Abstract base class for all ACME objects.
		/// </summary>
		/// <param name="Client">ACME client.</param>
		/// <param name="AccountLocation">Account resource location.</param>
		/// <param name="Location">ACME resource location.</param>
		public AcmeResource(AcmeClient Client, Uri AccountLocation, Uri Location)
			: base(Client)
		{
			this.accountLocation = AccountLocation;
			this.location = Location;
		}

		/// <summary>
		/// Account location.
		/// </summary>
		public Uri AccountLocation => this.accountLocation;

		/// <summary>
		/// Location of resource.
		/// </summary>
		public Uri Location
		{
			get => this.location;
			protected set => this.location = value;
		}

		/// <summary>
		/// Waits before polling a resource again. If the server has requested the client to
		/// wait until a given point in time, using the Retry-After header, it is respected.
		/// The client always waits at least a second, but never beyond a deadline.
		/// </summary>
		/// <param name="RetryAfter">Point in time (in UTC) requested by the server, if any.</param>
		/// <param name="Deadline">Deadline (in UTC).</param>
		/// <returns>If the resource can be polled again, i.e. if the deadline had not been
		/// reached when the method was called.</returns>
		protected static async Task<bool> WaitBeforePolling(DateTime? RetryAfter, DateTime Deadline)
		{
			DateTime Now = DateTime.UtcNow;

			if (Now >= Deadline)
				return false;

			DateTime Next = RetryAfter ?? Now + defaultPollingInterval;

			if (Next < Now + minimumPollingInterval)
				Next = Now + minimumPollingInterval;

			if (Next > Deadline)
				Next = Deadline;

			if (Next > Now)
				await Task.Delay(Next - Now);

			return true;
		}
	}
}
