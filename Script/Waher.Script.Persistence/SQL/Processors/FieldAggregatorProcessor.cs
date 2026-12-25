using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Waher.Events;
using Waher.Persistence;
using Waher.Persistence.Serialization;
using Waher.Script.Abstraction.Elements;
using Waher.Script.Model;
using Waher.Script.Objects;
using Waher.Script.Persistence.SQL.Groups;

namespace Waher.Script.Persistence.SQL.Processors
{
	/// <summary>
	/// Processor that adds fields to processed items.
	/// </summary>
	public class FieldAggregatorProcessor : IProcessor<object>
	{
		private readonly string[] names;
		private readonly ScriptNode[] scripts;
		private readonly bool[] scriptAsynchronous;
		private readonly RowExceptions exceptions;
		private readonly IProcessor<object> processor;
		private readonly Variables variables;
		private readonly int count;
		private readonly bool isAsynchronous;
		private ObjectProperties objectVariables = null;

		/// <summary>
		/// Processor that adds fields to processed items.
		/// </summary>
		/// <param name="Processor">Inner processor.</param>
		/// <param name="Variables">Current set of variables</param>
		/// <param name="AdditionalFields">Fields to add to processed items.</param>
		/// <param name="Columns">Columns to select.</param>
		public FieldAggregatorProcessor(IProcessor<object> Processor, Variables Variables,
			KeyValuePair<string, int>[] AdditionalFields, ScriptNode[] Columns)
		{
			this.processor = Processor;
			this.variables = Variables;

			this.count = AdditionalFields.Length;

			this.names = new string[this.count];
			this.scripts = new ScriptNode[this.count];
			this.scriptAsynchronous = new bool[this.count];
			this.isAsynchronous = Processor.IsAsynchronous;

			for (int i = 0; i < this.count; i++)
			{
				KeyValuePair<string, int> P = AdditionalFields[i];
				ScriptNode Node = Columns[P.Value];

				this.names[i] = P.Key;
				this.scripts[i] = Node;

				if (this.scriptAsynchronous[i] = Node.IsAsynchronous)
					this.isAsynchronous = true;
			}

			this.exceptions = new RowExceptions(this.scripts);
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
			if (this.objectVariables is null)
				this.objectVariables = new ObjectProperties(Object, this.variables);
			else
				this.objectVariables.Object = Object;

			int i;

			if (Object is GenericObject GenObj)
			{
				for (i = 0; i < this.count; i++)
					GenObj[this.names[i]] = this.Evaluate(i);
			}
			else if (Object is GroupObject GroupObj)
			{
				for (i = 0; i < this.count; i++)
					GroupObj[this.names[i]] = this.Evaluate(i);
			}
			else
			{
				GroupObject Obj = this.CreateRow(Object);

				for (i = 0; i < this.count; i++)
					Obj[this.names[i]] = this.Evaluate(i);

				Object = Obj;
			}

			return this.processor.Process(Object);
		}

		private GroupObject CreateRow(object Object)
		{
			// The values of the object are needed later also, when other objects are being processed.

			return new GroupObject(Array.Empty<object>(), Array.Empty<IElement>(), Array.Empty<ScriptNode>(),
				new ObjectProperties(Object, this.variables))
			{
				Row = Object
			};
		}

		private IElement Evaluate(int Index)
		{
			try
			{
				IElement Result = this.scripts[Index].Evaluate(this.objectVariables);
				this.exceptions.Evaluated(Index);
				return Result;
			}
			catch (Exception ex)
			{
				return this.NotEvaluated(Index, ex);
			}
		}

		private async Task<IElement> EvaluateAsync(int Index)
		{
			if (!this.scriptAsynchronous[Index])
				return this.Evaluate(Index);

			try
			{
				IElement Result = await this.scripts[Index].EvaluateAsync(this.objectVariables);
				this.exceptions.Evaluated(Index);
				return Result;
			}
			catch (Exception ex)
			{
				return this.NotEvaluated(Index, ex);
			}
		}

		/// <summary>
		/// If a column cannot be calculated on a row, it gets the same value as if the column would not have been needed for
		/// sorting.
		/// </summary>
		private IElement NotEvaluated(int Index, Exception Exception)
		{
			this.exceptions.NotEvaluated(Index, this.objectVariables, Exception);

			if (RowExceptions.IsMissing(this.scripts[Index], this.objectVariables, Exception))
				return ObjectValue.Null;
			else
				return Expression.Encapsulate(Log.UnnestException(Exception));
		}

		/// <summary>
		/// Processes an object asynchronously.
		/// </summary>
		/// <param name="Object">Object to process.</param>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public async Task<bool> ProcessAsync(object Object)
		{
			if (this.objectVariables is null)
				this.objectVariables = new ObjectProperties(Object, this.variables);
			else
				this.objectVariables.Object = Object;

			int i;

			if (Object is GenericObject GenObj)
			{
				for (i = 0; i < this.count; i++)
					GenObj[this.names[i]] = await this.EvaluateAsync(i);
			}
			else if (Object is GroupObject GroupObj)
			{
				for (i = 0; i < this.count; i++)
					GroupObj[this.names[i]] = await this.EvaluateAsync(i);
			}
			else
			{
				GroupObject Obj = this.CreateRow(Object);

				for (i = 0; i < this.count; i++)
					Obj[this.names[i]] = await this.EvaluateAsync(i);

				Object = Obj;
			}

			return await this.processor.ProcessAsync(Object);
		}

		/// <summary>
		/// Called at the end of processing, to allow for flushing of buffers, etc.
		/// </summary>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public bool Flush()
		{
			this.exceptions.Check();
			return this.processor.Flush();
		}

		/// <summary>
		/// Called at the end of processing, to allow for flushing of buffers, etc.
		/// </summary>
		/// <returns>If processing should continue (true), or be cancelled (false).</returns>
		public Task<bool> FlushAsync()
		{
			this.exceptions.Check();
			return this.processor.FlushAsync();
		}
	}
}
