using System;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public class CircularA
	{
		private readonly CircularB b;

		public CircularA(CircularB B)
		{
			this.b = B;
		}

		public CircularB B => this.b;
	}
}
