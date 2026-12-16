using System;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public class OnlySelfReferencing
	{
		private readonly OnlySelfReferencing parent;

		public OnlySelfReferencing(OnlySelfReferencing Parent)
		{
			this.parent = Parent;
		}

		public OnlySelfReferencing Parent => this.parent;
	}
}
