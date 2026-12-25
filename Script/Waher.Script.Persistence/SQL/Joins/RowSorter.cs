using System;
using System.Runtime.ExceptionServices;
using Waher.Runtime.Collections;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Objects;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Sorts rows. Missing values come first, if the order is ascending. Rows with the same values keep their order.
	/// </summary>
	internal class RowSorter
	{
		private readonly ChunkedList<Row> rows = new ChunkedList<Row>();
		private readonly ScriptNode[] order;
		private readonly bool[] ascending;
		private readonly bool[] ignoreCase;
		private readonly int count;

		/// <summary>
		/// Sorts rows. Missing values come first, if the order is ascending. Rows with the same values keep their order.
		/// </summary>
		/// <param name="Order">What the rows are sorted by.</param>
		/// <param name="Ascending">If the corresponding order is ascending (true) or descending (false).</param>
		public RowSorter(ScriptNode[] Order, bool[] Ascending)
		{
			this.order = Order;
			this.ascending = Ascending;
			this.count = Order.Length;
			this.ignoreCase = new bool[this.count];
		}

		/// <summary>
		/// Number of rows added.
		/// </summary>
		public int Count => this.rows.Count;

		/// <summary>
		/// Adds a row.
		/// </summary>
		/// <param name="Object">Object representing the row.</param>
		/// <param name="Keys">Values to sort the row by. Values can be null, if missing.</param>
		public void Add(object Object, IElement[] Keys)
		{
			for (int i = 0; i < this.count; i++)
			{
				IElement Key = Keys[i];

				if (!(Key is null))
				{
					Key = JoinValues.Normalize(Key);

					if (Key.AssociatedObjectValue is null || Key.AssociatedObjectValue is Exception)
						Key = null;     // Missing, or could not be calculated.
					else if (Key is StringValue Text && Text.CaseInsensitive)
						this.ignoreCase[i] = true;

					Keys[i] = Key;
				}
			}

			this.rows.Add(new Row()
			{
				Object = Object,
				Keys = Keys,
				Index = this.rows.Count
			});
		}

		/// <summary>
		/// Sorts the rows.
		/// </summary>
		/// <returns>Objects representing the rows, in order.</returns>
		public object[] Sort()
		{
			Row[] Rows = this.rows.ToArray();

			try
			{
				Array.Sort(Rows, this.Compare);
			}
			catch (InvalidOperationException ex)
			{
				if (!(ex.InnerException is null))
					ExceptionDispatchInfo.Capture(ex.InnerException).Throw();

				throw;
			}

			int i, c = Rows.Length;
			object[] Result = new object[c];

			for (i = 0; i < c; i++)
				Result[i] = Rows[i].Object;

			return Result;
		}

		private int Compare(Row x, Row y)
		{
			int i, j;

			for (i = 0; i < this.count; i++)
			{
				j = this.Compare(x.Keys[i], y.Keys[i], i);
				if (j != 0)
					return this.ascending[i] ? j : -j;
			}

			// Texts that only differ in case, for instance. Keeps rows with exactly the same values together.

			for (i = 0; i < this.count; i++)
			{
				if (x.Keys[i] is StringValue s1 && y.Keys[i] is StringValue s2)
				{
					j = string.CompareOrdinal(s1.Value, s2.Value);
					if (j != 0)
						return j;
				}
			}

			return x.Index - y.Index;
		}

		private int Compare(IElement x, IElement y, int Index)
		{
			int Kind = GetKind(x);
			int j = Kind - GetKind(y);

			if (j != 0 || Kind == 0)
				return j;
			else if (x is StringValue s1 && y is StringValue s2)
				return string.Compare(s1.Value, s2.Value, this.ignoreCase[Index]);
			else if (JoinValues.TryCompare(x, y, out int Result))
				return Result;
			else
				throw new ScriptRuntimeException("Result not member of an ordered set.", this.order[Index]);
		}

		/// <summary>
		/// Values of different kinds are not compared with each other. Instead, each kind has its place.
		/// </summary>
		private static int GetKind(IElement Key)
		{
			if (Key is null)
				return 0;
			else if (Key is BooleanValue)
				return 1;
			else if (JoinValues.TryGetNumber(Key, out double _))
				return 2;
			else if (Key is DateTimeValue)
				return 3;
			else if (Key is StringValue)
				return 4;
			else
				return 5;
		}

		private class Row
		{
			public object Object;
			public IElement[] Keys;
			public int Index;
		}
	}
}
