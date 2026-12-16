using System;

namespace Waher.Runtime.Inventory.Test.Definitions
{
	public class GradedDefault : IGraded
	{
		public GradedDefault()
		{
		}

		public Grade Supports(int Object)
		{
			return Object > 0 ? Grade.Ok : Grade.NotAtAll;
		}
	}
}
