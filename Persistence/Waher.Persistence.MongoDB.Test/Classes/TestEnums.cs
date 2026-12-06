using System;

namespace Waher.Persistence.MongoDB.Test.Classes
{
	public enum NormalEnum
	{
		Option1,
		Option2,
		Option3,
		Option4
	}

	[Flags]
	public enum FlagsEnum
	{
		Option1 = 1,
		Option2 = 2,
		Option3 = 4,
		Option4 = 8
	}
}
