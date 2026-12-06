using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class LargeObjectQueryTests : IndexedQueryTests
	{
		protected override int MaxStringLength => LargeObjectMaxStringLength;
	}
}
