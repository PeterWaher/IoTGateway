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
		/// Calculates the number of bytes spanned by the interval. Bytes after the end of the content entity are not included.
		/// </summary>
		/// <param name="TotalLength">Total number of bytes of content entity.</param>
		/// <returns>Number of bytes spanned by interval.</returns>
		public long GetIntervalLength(long TotalLength)
		{
			if (!this.first.HasValue)
				return Math.Min(this.last.Value, TotalLength);

			long Last = this.last.HasValue && this.last.Value < TotalLength ? this.last.Value : TotalLength - 1;

			return Math.Max(Last - this.first.Value + 1, 0);
		}

		/// <summary>
		/// Limits the interval, and the intervals that follow, to the bytes that exist in the content entity. Intervals that do not contain
		/// any such bytes are left out. (RFC 9110, §14.1.2)
		/// </summary>
		/// <param name="TotalLength">Total number of bytes of content entity.</param>
		/// <returns>First interval that remains, or null, if none does. Both <see cref="First"/> and <see cref="Last"/> are provided in the
		/// intervals that remain.</returns>
		public ByteRangeInterval LimitTo(long TotalLength)
		{
			ByteRangeInterval Result = null;
			ByteRangeInterval Prev = null;
			ByteRangeInterval Interval = this;

			while (!(Interval is null))
			{
				long Length = Interval.GetIntervalLength(TotalLength);

				if (Length > 0)
				{
					long First = Interval.first ?? TotalLength - Length;
					ByteRangeInterval Limited = new ByteRangeInterval(First, First + Length - 1);

					if (Prev is null)
						Result = Limited;
					else
						Prev.next = Limited;

					Prev = Limited;
				}

				Interval = Interval.next;
			}

			return Result;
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
				Sum += Interval.GetIntervalLength(TotalLength);
				if (Sum > TotalLength)
					return true;

				Interval = Interval.next;
			}

			return false;
		}

	}
}
