using System;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public class SelfReferencing
	{
		private readonly int n;
		private readonly bool copied;

		public SelfReferencing(SelfReferencing Copy)
		{
			this.n = Copy.n;
			this.copied = true;
		}

		public SelfReferencing(int N)
		{
			this.n = N;
			this.copied = false;
		}

		public int N => this.n;
		public bool Copied => this.copied;
	}
}
