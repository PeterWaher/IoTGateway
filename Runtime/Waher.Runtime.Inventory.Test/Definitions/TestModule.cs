using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public abstract class TestModule : IModule
	{
		private static readonly List<string> events = new List<string>();

		public static List<string> Events => events;

		public static event EventHandler Starting = null;

		public Task Start()
		{
			events.Add("Start " + this.GetType().Name);
			Starting?.Invoke(this, EventArgs.Empty);
			return Task.CompletedTask;
		}

		public Task Stop()
		{
			events.Add("Stop " + this.GetType().Name);
			return Task.CompletedTask;
		}
	}
}
