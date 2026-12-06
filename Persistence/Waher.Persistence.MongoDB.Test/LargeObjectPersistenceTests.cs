using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Waher.Persistence.MongoDB.Test
{
	[TestClass]
	[TestCategory("Persistence")]
	[DoNotParallelize]
	public class LargeObjectPersistenceTests : ObjectPersistenceTests
	{
		protected override int MaxStringLength => LargeObjectMaxStringLength;
	}
}
