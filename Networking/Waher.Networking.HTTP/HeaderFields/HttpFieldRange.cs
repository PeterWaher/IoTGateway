namespace Waher.Networking.HTTP.HeaderFields
{
	/// <summary>
	/// Range HTTP Field header. (RFC 2616, §14.35)
	/// </summary>
	public class HttpFieldRange : HttpField
	{
		/// <summary>
		/// Maximum number of intervals in a request. If more intervals are requested, the entire resource is returned instead.
		/// (RFC 9110, §14.2)
		/// </summary>
		public const int MaxIntervals = 200;

		private ByteRangeInterval firstInterval = null;

		/// <summary>
		/// Range HTTP Field header. (RFC 2616, §14.35)
		/// </summary>
		/// <param name="Key">HTTP Field Name</param>
		/// <param name="Value">HTTP Field Value</param>
		public HttpFieldRange(string Key, string Value)
			: base(Key, Value)
		{
		}

		/// <summary>
		/// First byte range interval. If byte ranges are invalid, null is returned.
		/// </summary>
		public ByteRangeInterval FirstInterval
		{
			get
			{
				if (!(this.firstInterval is null))
					return this.firstInterval;

				string s = this.Value;
				if (!s.StartsWith("bytes="))
					return null;

				string[] Parts = s.Substring(6).Split(',');
				int i, j, c = Parts.Length;
				long? First;
				long? Last;
				long l;
				ByteRangeInterval Prev = null;
				ByteRangeInterval Interval;
				ByteRangeInterval FirstInterval = null;

				for (i = 0; i < c; i++)
				{
					s = Parts[i].Trim();
					j = s.IndexOf('-');
					if (j < 0)
						return null;

					if (j == 0)
						First = null;
					else if (TryParse(s.Substring(0, j), out l))
						First = l;
					else
						return null;

					if (j == s.Length - 1)
					{
						if (!First.HasValue)
							return null;

						Last = null;
					}
					else if (TryParse(s.Substring(j + 1), out l))
					{
						Last = l;

						if (First.HasValue && First.Value > l)
							return null;
					}
					else
						return null;

					Interval = new ByteRangeInterval(First, Last);
					if (!(Prev is null))
						Prev.Next = Interval;
					else
						FirstInterval = Interval;

					Prev = Interval;
				}

				this.firstInterval = FirstInterval;

				return FirstInterval;
			}
		}

		/// <summary>
		/// Parses a number of bytes. A number that is too large is after the end of any resource, and is replaced by the largest number.
		/// </summary>
		private static bool TryParse(string s, out long Value)
		{
			Value = 0;

			s = s.Trim();
			if (string.IsNullOrEmpty(s))
				return false;

			foreach (char ch in s)
			{
				if (ch < '0' || ch > '9')
					return false;
			}

			if (!long.TryParse(s, out Value))
				Value = long.MaxValue;

			return true;
		}

		/// <summary>
		/// If more intervals are requested than <see cref="MaxIntervals"/>.
		/// </summary>
		public bool TooManyIntervals
		{
			get
			{
				int NrIntervals = 1;

				foreach (char ch in this.Value)
				{
					if (ch == ',' && ++NrIntervals > MaxIntervals)
						return true;
				}

				return false;
			}
		}

	}
}
