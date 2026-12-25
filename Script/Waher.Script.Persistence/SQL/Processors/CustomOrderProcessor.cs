using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Waher.Persistence;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Exceptions;
using Waher.Script.Model;
using Waher.Script.Persistence.SQL.Joins;

namespace Waher.Script.Persistence.SQL.Processors
{
	/// <summary>
	/// Processor that reorders a sequence of items.
	/// </summary>
	public class CustomOrderProcessor : IProcessor<object>
	{
		private readonly IProcessor<object> processor;
		private readonly bool isAsynchronous;
		private readonly ScriptNode[] order;
		private readonly bool[] orderAsynchronous;
		private readonly RowExceptions exceptions;
		private readonly RowSorter sorter;
		private readonly Variables variables;
		private readonly int count;
		private ObjectProperties properties = null;

		/// <summary>
		/// Processor that reorders a sequence of items.
		/// </summary>
		/// <param name="Processor">Inner processor.</param>
		/// <param name="Variables">Current set of variables.</param>
		/// <param name="Order">Custom order.</param>
		public CustomOrderProcessor(IProcessor<object> Processor,
			Variables Variables, KeyValuePair<ScriptNode, bool>[] Order)
		{
			this.processor = Processor;
			this.variables = Variables;
			this.isAsynchronous = Processor.IsAsynchronous;
			this.count = Order.Length;
			this.order = new ScriptNode[this.count];
			this.orderAsynchronous = new bool[this.count];

			bool[] Ascending = new bool[this.count];

			for (int i = 0; i < this.count; i++)
			{
				KeyValuePair<ScriptNode, bool> P = Order[i];

				this.order[i] = P.Key;
				Ascending[i] = P.Value;

				if (this.orderAsynchronous[i] = P.Key.IsAsynchronous)
					this.isAsynchronous = true;
			}

			this.exceptions = new RowExceptions(this.order);
			this.sorter = new RowSorter(this.order, Ascending);
		}

		/// <summary>
		/// If the processor operates asynchronously.
		/// </summary>
		public bool IsAsynchronous => this.isAsynchronous;

		/// <summary>
		/// Processes an object synchronously.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public bool Process(object Object)
		{
			IElement[] Keys = new IElement[this.count];

			if (this.Prepare(Object))
			{
				for (int i = 0; i < this.count; i++)
				{
					try
					{
						Keys[i] = JoinValues.KeepCaseInsensitive(this.order[i], Object, this.order[i].Evaluate(this.properties));
						this.exceptions.Evaluated(i);
					}
					catch (Exception ex)
					{
						this.KeyNotEvaluated(i, ex);
					}
				}
			}

			this.sorter.Add(Object, Keys);

			return true;
		}

		/// <summary>
		/// Processes an object asynchronously.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public async Task<bool> ProcessAsync(object Object)
		{
			IElement[] Keys = new IElement[this.count];

			if (this.Prepare(Object))
			{
				for (int i = 0; i < this.count; i++)
				{
					try
					{
						IElement Key;

						if (this.orderAsynchronous[i])
							Key = await this.order[i].EvaluateAsync(this.properties);
						else
							Key = this.order[i].Evaluate(this.properties);

						Keys[i] = JoinValues.KeepCaseInsensitive(this.order[i], Object, Key);
						this.exceptions.Evaluated(i);
					}
					catch (Exception ex)
					{
						this.KeyNotEvaluated(i, ex);
					}
				}
			}

			this.sorter.Add(Object, Keys);

			return true;
		}

		private bool Prepare(object Object)
		{
			if (Object is null)
				return false;

			if (this.properties is null)
				this.properties = new ObjectProperties(Object, this.variables);
			else
				this.properties.Object = Object;

			return true;
		}

		/// <summary>
		/// If what to sort by cannot be evaluated for an item, the item is sorted as if the result was missing.
		/// </summary>
		private void KeyNotEvaluated(int Index, Exception Exception)
		{
			if (Exception is ScriptAbortedException)
				ExceptionDispatchInfo.Capture(Exception).Throw();

			if (!(this.order[Index] is VariableReference))	// A generic object can lack a property.
				this.exceptions.NotEvaluated(Index, this.properties, Exception);
		}

		private object[] Sort()
		{
			if (this.sorter.Count > 1)
				this.exceptions.Check();

			return this.sorter.Sort();
		}

		/// <summary>
		/// Called at the end of processing, to allow for flushing of buffers, etc.
		/// </summary>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public bool Flush()
		{
			foreach (object Item in this.Sort())
			{
				if (!this.processor.Process(Item))
					return false;
			}

			return this.processor.Flush();
		}

		/// <summary>
		/// Called at the end of processing, to allow for flushing of buffers, etc.
		/// </summary>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public async Task<bool> FlushAsync()
		{
			foreach (object Item in this.Sort())
			{
				if (!await this.processor.ProcessAsync(Item))
					return false;
			}

			return await this.processor.FlushAsync();
		}
	}
}
