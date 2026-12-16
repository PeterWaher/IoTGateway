using System;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public class GradedWithArgument : IGraded
	{
		private static int nrCreated = 0;
		private readonly int n;

		public GradedWithArgument(int N)
		{
			this.n = N;
			nrCreated++;
		}

		public static int NrCreated => nrCreated;
		public int N => this.n;

		public Grade Supports(int Object)
		{
			return Grade.Perfect;
		}
	}
}
