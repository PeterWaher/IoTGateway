using System;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public class CircularB
	{
		private readonly CircularA a;

		public CircularB(CircularA A)
		{
			this.a = A;
		}

		public CircularA A => this.a;
	}
}
