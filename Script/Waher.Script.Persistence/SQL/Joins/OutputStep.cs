using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;

namespace Waher.Script.Persistence.SQL.Joins
{
	/// <summary>
	/// Last step in the search for rows of a joined source. Sorts the rows if necessary, and reports the ones asked for.
	/// </summary>
	internal class OutputStep : JoinStep
	{
		private readonly JoinRow row;
		private readonly JoinPart part;
		private readonly IProcessor<object> processor;
		private readonly bool isAsynchronous;
		private readonly string[] order = null;
		private readonly RowSorter sorter = null;
		private int offset;
		private int top;
		private bool cancelled = false;

		/// <summary>
		/// Last step in the search for rows of a joined source. Sorts the rows if necessary, and reports the ones asked for.
		/// </summary>
		/// <param name="Row">Row</param>
		/// <param name="Part">The joined source.</param>
		/// <param name="Processor">Receives the rows.</param>
		/// <param name="Offset">Number of rows to skip.</param>
		/// <param name="Top">Maximum number of rows to report.</param>
		/// <param name="Order">Order of rows. Null if the rows are found in order, or if the order is of no importance.</param>
		public OutputStep(JoinRow Row, JoinPart Part, IProcessor<object> Processor, int Offset, int Top,
			KeyValuePair<VariableReference, bool>[] Order)
		{
			this.row = Row;
			this.part = Part;
			this.processor = Processor;
			this.isAsynchronous = Processor.IsAsynchronous;
			this.offset = Offset;
			this.top = Top;

			int i, c = Order?.Length ?? 0;

			if (c > 0)
			{
				ScriptNode[] Nodes = new ScriptNode[c];
				bool[] Ascending = new bool[c];

				this.order = new string[c];

				for (i = 0; i < c; i++)
				{
					Nodes[i] = Order[i].Key;
					Ascending[i] = Order[i].Value;
					this.order[i] = Order[i].Key.VariableName;
				}

				this.sorter = new RowSorter(Nodes, Ascending);
			}
		}

		/// <inheritdoc/>
		public override Task<bool> Execute()
		{
			if (this.sorter is null)
				return this.Report(null);

			object Object = this.row.GetPart(this.part);
			int i, c = this.order.Length;
			IElement[] Keys = new IElement[c];

			for (i = 0; i < c; i++)
			{
				try
				{
					if (ObjectMembers.TryGetValue(Object, this.order[i], out object Value))
						Keys[i] = Expression.Encapsulate(Value);
				}
				catch (ScriptAbortedException)
				{
					throw;
				}
				catch (Exception)
				{
					Keys[i] = null;     // Sorted as a missing value.
				}
			}

			this.sorter.Add(Object, Keys);

			return Task.FromResult(true);
		}

		private async Task<bool> Report(object Object)
		{
			if (this.top <= 0)
				return false;

			if (this.offset > 0)
			{
				this.offset--;
				return true;
			}

			if (Object is null)
				Object = this.row.GetPart(this.part);

			bool Continue;

			if (this.isAsynchronous)
				Continue = await this.processor.ProcessAsync(Object);
			else
				Continue = this.processor.Process(Object);

			if (!Continue)
			{
				this.cancelled = true;
				return false;
			}

			return --this.top > 0;
		}

		/// <summary>
		/// Called when the search has ended.
		/// </summary>
		/// <returns>If the search was completed (true) or cancelled by the receiver of the rows (false).</returns>
		public async Task<bool> Close()
		{
			if (!(this.sorter is null) && this.top > 0)
			{
				foreach (object Object in this.sorter.Sort())
				{
					if (!await this.Report(Object))
						break;
				}
			}

			if (this.cancelled)
				return false;
			else if (this.isAsynchronous)
				return await this.processor.FlushAsync();
			else
				return this.processor.Flush();
		}
	}
}
