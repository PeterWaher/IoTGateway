using System.Collections;
using System.Collections.Generic;
using Waher.Things.DisplayableParameters;

namespace Waher.Client.WPF.Model
{
	/// <summary>
	/// Set of displayable parameters of a node. Parameters can be updated from other threads than the GUI thread showing them.
	/// </summary>
	public class DisplayableParameters : IEnumerable<Parameter>
	{
		private readonly Dictionary<string, Parameter> parameters = [];
		private Parameter[] ordered = null;

		/// <summary>
		/// Set of displayable parameters of a node. Parameters can be updated from other threads than the GUI thread showing them.
		/// </summary>
		/// <param name="Parameters">Parameters</param>
		public DisplayableParameters(Parameter[] Parameters)
		{
			this.AddRange(Parameters);
		}

		/// <summary>
		/// Adds a parameter to the set. If a parameter with the same ID is available, it is replaced.
		/// </summary>
		/// <param name="Parameter">Parameter</param>
		public void Add(Parameter Parameter)
		{
			lock (this.parameters)
			{
				this.parameters[Parameter.Id] = Parameter;
				this.ordered = null;
			}
		}

		/// <summary>
		/// Adds a range of parameters to the set. Available parameters with the same IDs are replaced.
		/// </summary>
		/// <param name="Parameters">Parameters</param>
		public void AddRange(IEnumerable<Parameter> Parameters)
		{
			lock (this.parameters)
			{
				foreach (Parameter P in Parameters)
					this.parameters[P.Id] = P;

				this.ordered = null;
			}
		}

		/// <summary>
		/// Clears the set.
		/// </summary>
		public void Clear()
		{
			lock (this.parameters)
			{
				this.parameters.Clear();
				this.ordered = null;
			}
		}

		/// <inheritdoc/>
		public IEnumerator<Parameter> GetEnumerator()
		{
			return ((IEnumerable<Parameter>)this.Ordered).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.Ordered.GetEnumerator();
		}

		/// <summary>
		/// Parameters, in the order they were added.
		/// </summary>
		public Parameter[] Ordered
		{
			get
			{
				lock (this.parameters)
				{
					if (this.ordered is null)
					{
						Parameter[] Ordered = new Parameter[this.parameters.Count];
						this.parameters.Values.CopyTo(Ordered, 0);
						this.ordered = Ordered;
					}

					return this.ordered;
				}
			}
		}

		/// <summary>
		/// Gets the value of a parameter, as a string.
		/// </summary>
		/// <param name="ParameterId">Parameter ID</param>
		/// <returns>Parameter value, if exists, or <see cref="string.Empty"/> if not.</returns>
		public string this[string ParameterId]
		{
			get
			{
				Parameter Parameter;

				lock (this.parameters)
				{
					if (!this.parameters.TryGetValue(ParameterId, out Parameter))
						return string.Empty;
				}

				return Parameter.UntypedValue?.ToString() ?? string.Empty;
			}
		}
	}
}
