using System;

namespace Waher.Networking.HTTP
{
	/// <summary>
	/// Represents a range in a ranged HTTP request or response.
	/// </summary>
	public class ByteRangeInterval
	{
		private readonly long? first;
		private readonly long? last;
		private ByteRangeInterval next;

		/// <summary>
		/// Represents a range interval in a ranged HTTP request or response.
		/// </summary>
		/// <param name="First">First byte of interval, if provided. If not provided, the interval represents the last <paramref name="Last"/>
		/// number of bytes of the resource.</param>
		/// <param name="Last">Last byte of interval, inclusive, if provided. If not provided, the interval ends at the end of the resource.</param>
		public ByteRangeInterval(long? First, long? Last)
		{
			this.first = First;
			this.last = Last;
			this.next = null;
		}

		/// <summary>
		/// First byte of interval, if provided. If not provided, the interval represents the last <see cref="Last"/>
		/// number of bytes of the resource.
		/// </summary>
		public long? First => this.first;

		/// <summary>
		/// Last byte of interval, inclusive, if provided. If not provided, the interval ends at the end of the resource.
		/// </summary>
		public long? Last => this.last;

		/// <summary>
		/// Next segment.
		/// </summary>
		public ByteRangeInterval Next
		{
			get => this.next;
			internal set => this.next = value;
		}

		/// <summary>
		/// Calculates the number of bytes spanned by the interval.
		/// </summary>
		/// <param name="TotalLength">Total number of bytes of content entity.</param>
		/// <returns>Number of bytes spanned by interval.</returns>
		public long GetIntervalLength(long TotalLength)
		{
			if (!this.first.HasValue)
				return Math.Min(this.last.Value, TotalLength);
			else if (!this.last.HasValue)
				return TotalLength - this.first.Value;
			else
				return this.last.Value - this.first.Value + 1;
		}

		/// <summary>
		/// If the interval, together with the intervals that follow, contain more bytes than the content entity. Then, some intervals
		/// overlap, and it is better to return the entire content entity, instead of the intervals. (RFC 9110, §14.2)
		/// </summary>
		/// <param name="TotalLength">Total number of bytes of content entity.</param>
		/// <returns>If more bytes are requested than the content entity contains.</returns>
		public bool ExceedsLength(long TotalLength)
		{
			ByteRangeInterval Interval = this;
			long Sum = 0;

			while (!(Interval is null))
			{
				long First = Interval.first ?? Math.Max(TotalLength - Interval.last.Value, 0);
				long Last = Interval.first.HasValue && Interval.last < TotalLength ? Interval.last.Value : TotalLength - 1;

				if (Last >= First)
				{
					Sum += Last - First + 1;
					if (Sum > TotalLength)
						return true;
				}

				Interval = Interval.next;
			}

			return false;
		}

	}
}
