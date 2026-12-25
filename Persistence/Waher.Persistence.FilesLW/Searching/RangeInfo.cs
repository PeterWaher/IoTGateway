using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Waher.Persistence.Filters;

namespace Waher.Persistence.Files.Searching
{
	/// <summary>
	/// Contains information about a range in a search operation.
	/// </summary>
	public class RangeInfo : IEnumerable<Filter>
	{
		private readonly string fieldName;
		private LinkedList<Filter> filters = null;
		private object min;
		private object max;
		private object point;
		private bool hasMin;
		private bool hasMax;
		private bool minInclusive;
		private bool maxInclusive;
		private bool isRange;
		private bool isPoint;

		/// <summary>
		/// Contains information about a range in a search operation.
		/// </summary>
		/// <param name="FieldName">Field name being searched.</param>
		public RangeInfo(string FieldName)
		{
			this.fieldName = FieldName;
			this.filters = new LinkedList<Filter>();
		}

		/// <summary>
		/// Contains information about a range in a search operation.
		/// </summary>
		/// <param name="FieldName">Field name being searched.</param>
		/// <param name="Filters">Filter references</param>
		public RangeInfo(string FieldName, LinkedList<Filter> Filters)
		{
			this.fieldName = FieldName;
			this.filters = Filters;
		}

		/// <summary>
		/// Field Name
		/// </summary>
		public string FieldName => this.fieldName;

		/// <summary>
		/// Minimum endpoint, if a range.
		/// </summary>
		public object Min => this.min;

		/// <summary>
		/// Maximum endpoint, if a range.
		/// </summary>
		public object Max => this.max;

		/// <summary>
		/// Point value, if not a range.
		/// </summary>
		public object Point => this.point;

		/// <summary>
		/// If the minimum endpoint is included in the range.
		/// </summary>
		public bool MinInclusive => this.minInclusive;

		/// <summary>
		/// If the maximum endpoint is included in the range.
		/// </summary>
		public bool MaxInclusive => this.maxInclusive;

		/// <summary>
		/// If the object specifies a range (true) or a single point (false).
		/// </summary>
		public bool IsRange => this.isRange;

		/// <summary>
		/// If the object specifies a point (true) or a range (false).
		/// </summary>
		public bool IsPoint => this.isPoint;

		/// <summary>
		/// If the range is open-ended.
		/// </summary>
		public bool IsOpenEndedRange
		{
			get { return this.IsRange && (!this.hasMin || !this.hasMax); }
		}

		/// <summary>
		/// If the range has a minimum endpoint. The endpoint can be null, which is lesser than all other values.
		/// </summary>
		public bool HasMin
		{
			get { return (this.isRange && this.hasMin) || this.isPoint; }
		}

		/// <summary>
		/// If the range has a maximum endpoint. The endpoint can be null, which is lesser than all other values.
		/// </summary>
		public bool HasMax
		{
			get { return (this.isRange && this.hasMax) || this.isPoint; }
		}

		/// <summary>
		/// If range has associated filters.
		/// </summary>
		public bool HasFilters => !(this.filters is null);

		/// <summary>
		/// Adds a reference to a filter.
		/// </summary>
		/// <param name="Filter">Filter reference.</param>
		public void AddFilterReference(Filter Filter)
		{
			if (this.filters is null)
				this.filters = new LinkedList<Filter>();

			this.filters.AddLast(Filter);
		}

		/// <summary>
		/// Range consists of a single point value.
		/// </summary>
		/// <param name="Value">Point value.</param>
		/// <returns>If range is consistent.</returns>
		public bool SetPoint(object Value)
		{
			int? i;

			if (this.isRange)
			{
				if (this.hasMin)
				{
					i = Comparison.Compare(this.min, Value);

					if (!i.HasValue || i.Value > 0 || (i.Value == 0 && !this.minInclusive))
						return false;

					this.min = null;
					this.hasMin = false;
				}

				if (this.hasMax)
				{
					i = Comparison.Compare(this.max, Value);

					if (!i.HasValue || i.Value < 0 || (i.Value == 0 && !this.maxInclusive))
						return false;

					this.max = null;
					this.hasMax = false;
				}

				this.point = Value;
				this.isRange = false;
				this.isPoint = true;
				return true;
			}
			else if (this.isPoint)
			{
				i = Comparison.Compare(this.point, Value);
				return (i.HasValue && i.Value == 0);
			}
			else
			{
				this.isPoint = true;
				this.point = Value;
				return true;
			}
		}

		/// <summary>
		/// Sets minimum endpoint of range.
		/// </summary>
		/// <param name="Value">Endpoint value.</param>
		/// <param name="Inclusive">If endpoint is included in range or not.</param>
		/// <param name="Smaller">If the range became smaller.</param>
		/// <returns>If range is consistent.</returns>
		public bool SetMin(object Value, bool Inclusive, out bool Smaller)
		{
			int? i;

			Smaller = false;

			if (this.isRange)
			{
				if (this.hasMin)
				{
					i = Comparison.Compare(this.min, Value);

					if (!i.HasValue)
						return false;

					if (i.Value < 0)
					{
						Smaller = true;

						if (!this.minInclusive && Inclusive)
						{
							if (Comparison.Increment(ref this.min))
							{
								i = Comparison.Compare(this.min, Value);
								if (i.HasValue && i.Value == 0)
									Smaller = false;
							}
						}

						this.min = Value;
						this.minInclusive = Inclusive;
					}
					else if (i.Value == 0)
					{
						if (!Inclusive && this.minInclusive)
						{
							this.minInclusive = false;
							Smaller = true;
						}
					}
				}
				else
				{
					this.min = Value;
					this.hasMin = true;
					this.minInclusive = Inclusive;
					Smaller = true;
				}

				if (this.hasMax)
				{
					i = Comparison.Compare(this.max, this.min);
					if (!i.HasValue || i.Value < 0)
						return false;
					else if (i.Value == 0)
					{
						if (!(this.minInclusive && this.maxInclusive))
							return false;

						this.point = Value;
                        this.isPoint = true;
						this.isRange = false;
						this.min = null;
						this.max = null;
						this.hasMin = false;
						this.hasMax = false;
					}
				}

				return true;
			}
			else if (this.isPoint)
			{
				i = Comparison.Compare(this.point, Value);

				if (Inclusive)
					return i.HasValue && i.Value >= 0;
				else
					return i.HasValue && i.Value > 0;
			}
			else
			{
				this.min = Value;
				this.hasMin = true;
				this.minInclusive = Inclusive;
				this.isRange = true;
				Smaller = true;
				return true;
			}
		}

		/// <summary>
		/// Sets maximum endpoint of range.
		/// </summary>
		/// <param name="Value">Endpoint value.</param>
		/// <param name="Inclusive">If endpoint is included in range or not.</param>
		/// <param name="Smaller">If the range became smaller.</param>
		/// <returns>If range is consistent.</returns>
		public bool SetMax(object Value, bool Inclusive, out bool Smaller)
		{
			int? i;

			Smaller = false;

			if (this.isRange)
			{
				if (this.hasMax)
				{
					i = Comparison.Compare(this.max, Value);

					if (!i.HasValue)
						return false;

					if (i.Value > 0)
					{
						Smaller = true;

						if (!this.maxInclusive && Inclusive)
						{
							if (Comparison.Decrement(ref this.max))
							{
								i = Comparison.Compare(this.max, Value);
								if (i.HasValue && i.Value == 0)
									Smaller = false;
							}
						}

						this.max = Value;
						this.maxInclusive = Inclusive;
					}
					else if (i.Value == 0)
					{
						if (!Inclusive && this.maxInclusive)
						{
							this.maxInclusive = false;
							Smaller = true;
						}
					}
				}
				else
				{
					this.max = Value;
					this.hasMax = true;
					this.maxInclusive = Inclusive;
					Smaller = true;
				}

				if (this.hasMin)
				{
					i = Comparison.Compare(this.max, this.min);
					if (!i.HasValue || i.Value < 0)
						return false;
					else if (i.Value == 0)
					{
						if (!(this.minInclusive && this.maxInclusive))
							return false;

						this.point = Value;
                        this.isPoint = true;
						this.isRange = false;
						this.min = null;
						this.max = null;
						this.hasMin = false;
						this.hasMax = false;
					}
				}

				return true;
			}
			else if (this.isPoint)
			{
				i = Comparison.Compare(this.point, Value);

				return !(!i.HasValue || i.Value > 0 || (i.Value == 0 && !Inclusive));
			}
			else
			{
				this.max = Value;
				this.hasMax = true;
				this.maxInclusive = Inclusive;
				this.isRange = true;
				Smaller = true;
				return true;
			}
		}

		/// <summary>
		/// Compares a value to the range.
		/// </summary>
		/// <param name="Value">Value to compare.</param>
		/// <param name="CheckMin">If the minimum value of the range, if any, is to be considered.</param>
		/// <param name="CheckMax">If the maximum value of the range, if any, is to be considered.</param>
		/// <returns>Zero if the value lies inside the range, lesser than zero if it is too small, greater than zero if it
		/// is too large, or null if the value cannot be compared to the range.</returns>
		public int? Compare(object Value, bool CheckMin, bool CheckMax)
		{
			int? i;

			if (this.isPoint)
				return Comparison.Compare(Value, this.point);

			if (CheckMin && this.hasMin)
			{
				i = Comparison.Compare(Value, this.min);

				if (!i.HasValue)
					return null;
				else if (i.Value < 0 || (i.Value == 0 && !this.minInclusive))
					return -1;
			}

			if (CheckMax && this.hasMax)
			{
				i = Comparison.Compare(Value, this.max);

				if (!i.HasValue)
					return null;
				else if (i.Value > 0 || (i.Value == 0 && !this.maxInclusive))
					return 1;
			}

			return 0;
		}

		/// <summary>
		/// Creates a copy of the range information.
		/// </summary>
		/// <returns>Copy</returns>
		public RangeInfo Copy()
		{
			RangeInfo Result = new RangeInfo(this.fieldName, this.filters);
			this.CopyTo(Result);
			return Result;
		}

		/// <summary>
		/// Copies the range information to another range object.
		/// </summary>
		/// <param name="Destination">Destination object.</param>
		public void CopyTo(RangeInfo Destination)
		{ 
			Destination.min = this.min;
			Destination.max = this.max;
			Destination.point = this.point;
			Destination.hasMin = this.hasMin;
			Destination.hasMax = this.hasMax;
			Destination.minInclusive = this.minInclusive;
			Destination.maxInclusive = this.maxInclusive;
			Destination.isRange = this.isRange;
			Destination.isPoint = this.isPoint;
		}

		/// <summary>
		/// Gets an enumerator of associated fields.
		/// </summary>
		/// <returns>Enumerator</returns>
		public IEnumerator<Filter> GetEnumerator()
		{
			if (this.filters is null)
				return (IEnumerator<Filter>)Array.Empty<Filter>().GetEnumerator();
			else
				return this.filters.GetEnumerator();
		}

		/// <summary>
		/// Gets an enumerator of associated fields.
		/// </summary>
		/// <returns>Enumerator</returns>
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		/// <inheritdoc/>
		public override string ToString()
		{
			StringBuilder sb = new StringBuilder();

			if (this.isPoint)
			{
				sb.Append(this.fieldName);
				sb.Append('=');
				sb.Append(this.point?.ToString());
			}
			else if (this.isRange)
			{
				sb.Append(this.min?.ToString());

				if (this.minInclusive)
					sb.Append('≤');
				else
					sb.Append('<');

				sb.Append(this.fieldName);

				if (this.maxInclusive)
					sb.Append('≤');
				else
					sb.Append('<');

				sb.Append(this.max?.ToString());
			}
			else
				sb.Append(this.fieldName);

			return sb.ToString();
		}
	}
}
